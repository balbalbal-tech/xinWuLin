using System.Text;
using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace XinWuLin.NewQuest1201;

// This model has no host, engine, account, network, clock, filesystem or old-save dependency.
public enum QuestAction { Unknown, Accept, Talk, Submit }
public enum QuestPhase { NotAccepted, Active, Ready, Completed }
public enum Failure { None, InvalidRequest, WrongQuest, PolicyMismatch, WrongWorld, StaleWorld,
    WrongNpc, TooFar, InvalidContext, InvalidInventory, ReplayConflict, StaleRevision, WrongPhase,
    LevelRequirement, CareerRequirement, InventoryFull, ExperienceOverflow, SnapshotTooLarge }
public readonly record struct Position([property: JsonRequired] double X,[property: JsonRequired] double Y,[property: JsonRequired] double Z)
{
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}
public sealed record NpcIdentity([property: JsonRequired] long EntityId,[property: JsonRequired] uint SpawnId,[property: JsonRequired] uint PrototypeId,[property: JsonRequired] int MapId,[property: JsonRequired] string SourceRecordSha256,[property: JsonRequired] Position Position);
// A Talk request is a future adapter-validated dialogue-completion event, not a menu click.
// No client capability/nonce/UI completion authenticator is implemented in this pure model.
public sealed record Request
{
    public required int SchemaVersion { get; init; }
    public required uint QuestId { get; init; }
    public required QuestAction Action { get; init; }
    public required string OperationId { get; init; }
    public required long ExpectedRevision { get; init; }
    public required int MapId { get; init; }
    public required long Epoch { get; init; }
    public required long Generation { get; init; }
    public required long EntityId { get; init; }
    public required uint SpawnId { get; init; }
    public required uint PrototypeId { get; init; }
    public required string SourceRecordSha256 { get; init; }
    public required int ConditionIndex { get; init; }
    public required uint DialogueGroupId { get; init; }
}
// Never deserialize this context from an untrusted client request. A future host supplies it.
public sealed record TrustedWorldContext([property: JsonRequired] int MapId,[property: JsonRequired] long Epoch,[property: JsonRequired] long Generation,[property: JsonRequired] Position PlayerPosition,[property: JsonRequired] NpcIdentity Npc,[property: JsonRequired] ImmutableSortedDictionary<string, int> Inventory);
public sealed record CharacterFixture([property: JsonRequired] string Name,[property: JsonRequired] int Level,[property: JsonRequired] int CareerEnum,[property: JsonRequired] int Sect,[property: JsonRequired] long InitialExperience,[property: JsonRequired] ImmutableSortedDictionary<string, int> Inventory);
public sealed record Receipt([property: JsonRequired] long Sequence,[property: JsonRequired] Request Request,[property: JsonRequired] TrustedWorldContext Context,[property: JsonRequired] string PayloadSha256,[property: JsonRequired] string InventorySha256,[property: JsonRequired] int InventoryEntryCount,[property: JsonRequired] string CapacityDecision,[property: JsonRequired] QuestPhase From,[property: JsonRequired] QuestPhase To,[property: JsonRequired] long ExperienceDelta,[property: JsonRequired] string BeforeCheckpoint,[property: JsonRequired] string AfterContentSha256,[property: JsonRequired] string PreviousReceiptSha256,[property: JsonRequired] string Sha256);

public sealed class PinnedPolicy
{
    // Historical NEW-v1 logic/save compatibility identifier, NOT the digest of loaded bytes.
    public const string RequiredSha256 = "84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7";
    public const uint OnlyQuestId = 1201;
    public NpcIdentity Publisher { get; }
    public NpcIdentity Verifier { get; }
    public ImmutableArray<string> AcceptDialogue { get; }
    public ImmutableArray<string> TalkDialogue { get; }
    public int InventoryEntryCapacity => 4096;
    public double ContactRangeXZ => 1.5;
    public long RewardExperience => 70;
    // Kept stable so text reformatting never changes existing save/receipt identities.
    public string Sha256 => RequiredSha256;
    [System.Text.Json.Serialization.JsonIgnore]
    public string ActualFileSha256 { get; }
    private PinnedPolicy(JsonElement root, string actualFileSha256)
    {
        ActualFileSha256 = actualFileSha256;
        Publisher = ReadNpc(root.GetProperty("publisher"));
        Verifier = ReadNpc(root.GetProperty("verifier"));
        AcceptDialogue = ReadDialogue(root.GetProperty("sourceDialogues").GetProperty("accept"));
        TalkDialogue = ReadDialogue(root.GetProperty("sourceDialogues").GetProperty("talk"));
    }
    public static PinnedPolicy Load(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length is < 1 or > 65536) throw new InvalidDataException("quest1201_policy_budget");
        var actualFileSha256 = Codec.Hash(bytes); // diagnostic only, never a required source pin
        if (bytes.StartsWith(new byte[] { 0xef, 0xbb, 0xbf })) bytes = bytes[3..];
        using var doc = JsonDocument.Parse(bytes.ToArray(), new JsonDocumentOptions { MaxDepth = 32 });
        Unique(doc.RootElement);
        ValidateContract(doc.RootElement);
        return new PinnedPolicy(doc.RootElement, actualFileSha256);
    }
    private static void Unique(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in e.EnumerateObject())
            { if (!seen.Add(p.Name)) throw new InvalidDataException("quest1201_duplicate_key"); Unique(p.Value); }
        }
        else if (e.ValueKind == JsonValueKind.Array) foreach (var v in e.EnumerateArray()) Unique(v);
    }
    private static void ValidateContract(JsonElement root)
    {
        // Validate the supported NEW logic explicitly instead of using a file digest as a parser.
        // Descriptive source hashes/revisions/text are provenance, not authenticity or entitlement.
        if (root.GetProperty("schemaVersion").GetInt32() != 1 ||
            root.GetProperty("profile").GetString() != "NEW-worlddb-quest1201-pure-model-v1" ||
            root.GetProperty("source").GetProperty("questId").GetUInt32() != OnlyQuestId)
            throw new InvalidDataException("quest1201_policy_schema");
        var q = root.GetProperty("sourceQuest");
        if (q.GetProperty("questTypeID").GetUInt32() != OnlyQuestId ||
            q.GetProperty("questReqMinLv").GetInt32() != 1 || q.GetProperty("questReqCareer").GetInt32() != 2)
            throw new InvalidDataException("quest1201_logic_contract");
        foreach (var name in new[] { "questReqMaxLv", "questReqSect", "questReqGender", "questReqCamp",
            "questReferActvt", "questTimeMax", "questSameAsID", "questRepeatType", "questRepeatMax", "questLimitMapType", "questLimitMapID" })
            if (q.GetProperty(name).GetInt32() != 0) throw new InvalidDataException("quest1201_unsupported_rule");
        foreach (var name in new[] { "questReqQuests", "questReqItems", "questReqCheques", "questInitItems", "questInitCheques", "questRewardItems" })
        { var e = q.GetProperty(name); if (e.ValueKind != JsonValueKind.Null && (e.ValueKind != JsonValueKind.Array || e.GetArrayLength() != 0)) throw new InvalidDataException("quest1201_unsupported_rule"); }
        foreach (var name in new[] { "questReqExtra", "questInitExtra", "questRewardExtra", "questSubmitTest", "questSubmitRevise", "questWatchPlay" })
        { var e = q.GetProperty(name); foreach (var n in new[] { "scriptIDs", "scriptArgs" }) { var v = e.GetProperty(n); if (v.ValueKind != JsonValueKind.Null && (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() != 0)) throw new InvalidDataException("quest1201_unsupported_script"); } }
        foreach (var script in q.GetProperty("questScripts").EnumerateArray())
            foreach (var n in new[] { "scriptIDs", "scriptArgs" })
            { var v = script.GetProperty(n); if (v.ValueKind != JsonValueKind.Null && (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() != 0)) throw new InvalidDataException("quest1201_unsupported_script"); }
        var sourceConditions = q.GetProperty("questConditions");
        if (sourceConditions.GetArrayLength() != 1) throw new InvalidDataException("quest1201_condition_contract");
        var sc = sourceConditions[0];
        if (sc.GetProperty("conditionType").GetInt32() != 1 || sc.GetProperty("conditionNum").GetInt32() != 1 ||
            sc.GetProperty("conditionIds").GetArrayLength() != 1 || sc.GetProperty("conditionIds")[0].GetUInt32() != ReadNpc(root.GetProperty("verifier")).PrototypeId ||
            sc.GetProperty("conditionArgs").GetArrayLength() != 2 || sc.GetProperty("conditionArgs")[0].GetInt32() != 4 || sc.GetProperty("conditionArgs")[1].GetUInt32() != 1201200 ||
            sc.GetProperty("conditionFlags").GetArrayLength() != 2 || sc.GetProperty("conditionFlags").EnumerateArray().Any(x => x.GetBoolean()) ||
            sc.GetProperty("forNavInfo").GetProperty("objType").GetInt32() != 0 || sc.GetProperty("forNavInfo").GetProperty("objID").GetUInt32() != 0)
            throw new InvalidDataException("quest1201_condition_contract");
        var rewards = q.GetProperty("questRewardCheques");
        if (rewards.GetArrayLength() != 1 || rewards[0].GetProperty("chequeType").GetInt32() != 1 ||
            rewards[0].GetProperty("chequeValue").GetInt64() != 70 || rewards[0].GetProperty("chance").GetDouble() != 0 || rewards[0].GetProperty("isExtra").GetBoolean())
            throw new InvalidDataException("quest1201_reward_contract");
        // Structural contract for the already-reviewed NEW policy, not inferred original flag semantics.
        string[] flagNames=["isAnyCondition","isAnyReqQuest","isAutoAccept","isAutoSubmit","isCancelFailed","isCantAcceptChequeFullable","isCantAcceptFullable","isCantArchive","isCantCancel","isCantSfxHint","isCantSubmitFullable","isCheckOnlyActvtJoinable","isCycleRemove","isDescForever","isEnterSceneAeap","isHeadless","isHideTracker","isLeaveSceneAeap","isMapLimitHave","isNeedJoinGuild","isPendReqQuest","isPrivate","isReferActvtWhenSubmit","isRemoveFailed","isShowSubmit","isSkippable","isStoryMode","isWatchStatus"];
        if(q.GetProperty("questFlags").ValueKind!=JsonValueKind.Object||!q.GetProperty("questFlags").EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal).SequenceEqual(flagNames))
            throw new InvalidDataException("quest1201_flag_schema");
        foreach (var flag in q.GetProperty("questFlags").EnumerateObject())
            if (flag.Value.ValueKind is not (JsonValueKind.True or JsonValueKind.False) || flag.Value.GetBoolean() != (flag.Name is "isWatchStatus" or "isCantAcceptFullable" or "isCantSubmitFullable"))
                throw new InvalidDataException("quest1201_flag_contract");
        var condition = root.GetProperty("condition");
        if (condition.GetProperty("index").GetInt32() != 0 || condition.GetProperty("type").GetInt32() != 1 ||
            condition.GetProperty("objectType").GetInt32() != 4 || condition.GetProperty("requiredCount").GetInt32() != 1 ||
            condition.GetProperty("dialogueGroupId").GetUInt32() != 1201200 || condition.GetProperty("flags").GetArrayLength() != 2 ||
            condition.GetProperty("flags").EnumerateArray().Any(x => x.GetBoolean()))
            throw new InvalidDataException("quest1201_condition_contract");
        var policy = root.GetProperty("newPolicy");
        if (policy.GetProperty("inventoryEntryCapacity").GetInt32() != 4096 || policy.GetProperty("contactRangeXZ").GetDouble() != 1.5)
            throw new InvalidDataException("quest1201_logic_contract");
        foreach (var name in new[] { "levelUpEnabled", "cancelEnabled", "repeatEnabled", "scriptExecutionEnabled", "inventoryMutationEnabled", "originalServerSemanticsRecovered" })
            if (policy.GetProperty(name).GetBoolean()) throw new InvalidDataException("quest1201_unsupported_rule");
        foreach (var name in new[] { "publisher", "verifier" })
        {
            var npc = ReadNpc(root.GetProperty(name)); var binding = q.GetProperty(name == "publisher" ? "questPublisher" : "questVerifier");
            if (binding.GetProperty("objType").GetInt32() != 2 || binding.GetProperty("objID").GetUInt32() != npc.SpawnId)
                throw new InvalidDataException("quest1201_npc_binding");
        }
        if (condition.GetProperty("objectIds").GetArrayLength() != 1 || condition.GetProperty("objectIds")[0].GetUInt32() != ReadNpc(root.GetProperty("verifier")).PrototypeId)
            throw new InvalidDataException("quest1201_condition_target");
        if (root.GetProperty("sourceDialogues").GetProperty("accept").GetProperty("groupId").GetUInt32() != 1201100 ||
            root.GetProperty("sourceDialogues").GetProperty("talk").GetProperty("groupId").GetUInt32() != 1201200)
            throw new InvalidDataException("quest1201_dialogue_group");
    }
    private static NpcIdentity ReadNpc(JsonElement e)
    {
        var p = e.GetProperty("sourcePosition");
        var npc = new NpcIdentity(e.GetProperty("entityId").GetInt64(), e.GetProperty("spawnId").GetUInt32(),
            e.GetProperty("prototypeId").GetUInt32(), e.GetProperty("mapId").GetInt32(),
            e.GetProperty("sourceRecordSha256").GetString()!,
            new(p.GetProperty("x").GetDouble(), p.GetProperty("y").GetDouble(), p.GetProperty("z").GetDouble()));
        if (npc.SpawnId == 0 || npc.PrototypeId == 0 || npc.MapId != 1 || npc.EntityId != 100_000_000L + npc.SpawnId ||
            !npc.Position.IsFinite || !Codec.IsHash(npc.SourceRecordSha256)) throw new InvalidDataException("quest1201_npc_schema");
        return npc;
    }
    private static ImmutableArray<string> ReadDialogue(JsonElement e)
    {
        var rows = e.GetProperty("rows");
        if (rows.GetArrayLength() is < 1 or > 64) throw new InvalidDataException("quest1201_dialogue_budget");
        var text = rows.EnumerateArray().Select(x => x.GetProperty("text").GetString()!).ToImmutableArray();
        if (text.Any(x => string.IsNullOrWhiteSpace(x) || x.Length > 4096 || !Codec.IsWellFormedText(x)))
            throw new InvalidDataException("quest1201_dialogue_text");
        return text;
    }
}

public sealed class QuestState
{
    public string PolicySha256 { get; }
    public CharacterFixture Genesis { get; }
    public long Revision { get; }
    public QuestPhase Phase { get; }
    public long Experience { get; }
    public ImmutableArray<Receipt> Receipts { get; }
    public string ContentSha256 { get; }
    public string CheckpointSha256 { get; }
    internal QuestState(CharacterFixture genesis, long revision, QuestPhase phase, long experience,
        ImmutableArray<Receipt> receipts)
    {
        PolicySha256 = PinnedPolicy.RequiredSha256;
        Genesis = genesis; Revision = revision; Phase = phase; Experience = experience; Receipts = receipts;
        ContentSha256 = ContentHash(genesis, revision, phase, experience);
        CheckpointSha256 = Codec.HashObject(new { SchemaVersion = 1, PolicySha256,
            ContentSha256, ReceiptHeadSha256 = receipts.IsEmpty ? Codec.ZeroHash : receipts[^1].Sha256 });
    }
    internal static string ContentHash(CharacterFixture g, long revision, QuestPhase phase, long experience) =>
        Codec.HashObject(new { SchemaVersion = 1, PolicySha256 = PinnedPolicy.RequiredSha256,
            Genesis = g, Revision = revision, Phase = phase, Experience = experience });
}
public sealed record ApplyResult(bool Success, Failure Failure, bool WasReplay,
    QuestState State, string ExpectedCheckpointSha256, string? ExpectedInventorySha256, Receipt? Receipt)
{
    // State is a proposal on success, never a persistence acknowledgement.
    internal static ApplyResult Reject(Failure failure, QuestState state) =>
        new(false, failure, false, state, state.CheckpointSha256, null, null);
}

public static class QuestModel
{
    public static QuestState CreateFreshSeed(PinnedPolicy policy) => CreateFreshCharacterSeed(policy,1);

    // Trusted fresh character creation: no arbitrary level, XP, inventory or existing save input.
    public static QuestState CreateFreshCharacterSeed(PinnedPolicy policy,int career=1)
    {
        if(career is not(1 or 2))throw new InvalidDataException("fresh_character_career");
        return CreateSeed(policy,new("新侠客",1,career,0,0,ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal)));
    }

    // NEW named-character policy, not a recovered original naming rule. Never normalize silently.
    public const string FreshNamedCharacterPolicyId="NEW-ordinary-named-character-v1";
    public static string ValidateFreshCharacterName(string name)
    {
        if(string.IsNullOrEmpty(name)||!Codec.IsWellFormedText(name))throw new InvalidDataException("fresh_character_name_text");
        if(!name.IsNormalized(System.Text.NormalizationForm.FormC))throw new InvalidDataException("fresh_character_name_requires_nfc_no_automatic_rename");
        if(name[0]==' '||name[^1]==' '||name.Contains("  ",StringComparison.Ordinal))throw new InvalidDataException("fresh_character_name_whitespace");
        int count=0;
        foreach(var rune in name.EnumerateRunes())
        {
            if(++count>16)throw new InvalidDataException("fresh_character_name_scalar_length_1_16");
            var category=System.Text.Rune.GetUnicodeCategory(rune);
            if(rune.Value!=32&&category is not(System.Globalization.UnicodeCategory.UppercaseLetter or System.Globalization.UnicodeCategory.LowercaseLetter or System.Globalization.UnicodeCategory.TitlecaseLetter or System.Globalization.UnicodeCategory.ModifierLetter or System.Globalization.UnicodeCategory.OtherLetter or System.Globalization.UnicodeCategory.DecimalDigitNumber))
                throw new InvalidDataException("fresh_character_name_letters_digits_internal_space_only");
        }
        return name;
    }
    public static QuestState CreateFreshNamedCharacterSeed(PinnedPolicy policy,string name,int career=1)
    {
        ValidateFreshCharacterName(name);
        if(career is not(1 or 2))throw new InvalidDataException("fresh_character_career");
        return CreateSeed(policy,new(name,1,career,0,0,ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal)));
    }

    // Explicit NEW trusted named-fresh policy. No existing character, gender, model or skill mutation.
    public const string FreshNamedCareersV2PolicyId="NEW-ordinary-fresh-careers-1-2-3-v2";
    public static QuestState CreateFreshNamedCareersV2Seed(PinnedPolicy policy,string name,int career=1)
    {
        ValidateFreshCharacterName(name);
        if(career is not(1 or 2 or 3))throw new InvalidDataException("fresh_character_careers_v2");
        return CreateSeed(policy,new(name,1,career,0,0,ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal)));
    }

    // Test/recovery genesis only: never imports or upgrades a configured-world save.
    public static QuestState CreateIsolatedFixture(PinnedPolicy policy, CharacterFixture fixture) => CreateSeed(policy,fixture);

    private static QuestState CreateSeed(PinnedPolicy policy, CharacterFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(policy); ArgumentNullException.ThrowIfNull(fixture);
        if (string.IsNullOrWhiteSpace(fixture.Name) || fixture.Name.Length > 64 || !Codec.IsWellFormedText(fixture.Name)
            || fixture.Level < 0 || fixture.CareerEnum is < 0 or > 31 || fixture.Sect < 0
            || fixture.InitialExperience < 0 || fixture.Inventory is null || fixture.Inventory.Count > 4096
            || fixture.Inventory.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Key.Length > 128
                || !Codec.IsWellFormedText(x.Key) || x.Value <= 0))
            throw new InvalidDataException("Invalid isolated character fixture.");
        var frozen = fixture with { Inventory = fixture.Inventory.ToImmutableSortedDictionary(StringComparer.Ordinal) };
        return new(frozen, 0, QuestPhase.NotAccepted, fixture.InitialExperience, ImmutableArray<Receipt>.Empty);
    }

    // Caller must authenticate the character and Talk delivery/group completion before invoking.
    // On success the caller must CAS BOTH checkpoint and current inventory digest before acknowledging.
    public static ApplyResult Apply(PinnedPolicy policy, QuestState current, Request request, TrustedWorldContext context)
    {
        ArgumentNullException.ThrowIfNull(policy); ArgumentNullException.ThrowIfNull(current);
        if (current.PolicySha256 != policy.Sha256) return ApplyResult.Reject(Failure.PolicyMismatch, current);
        var error = ValidateRequest(request);
        if (error != Failure.None) return ApplyResult.Reject(error, current);
        error = ValidateWorld(policy, request, context);
        if (error != Failure.None) return ApplyResult.Reject(error, current);
        context = context with { Inventory = context.Inventory.ToImmutableSortedDictionary(StringComparer.Ordinal) };
        var inventoryHash = InventorySha256(context.Inventory);
        var payloadHash = Codec.HashObject(request);
        var replay = current.Receipts.FirstOrDefault(x => x.Request.OperationId == request.OperationId);
        if (replay is not null)
            return replay.PayloadSha256 == payloadHash
                ? new(true, Failure.None, true, current, current.CheckpointSha256, inventoryHash, replay)
                : ApplyResult.Reject(Failure.ReplayConflict, current);
        if (request.ExpectedRevision != current.Revision)
            return ApplyResult.Reject(Failure.StaleRevision, current);
        var expectedPhase = request.Action switch { QuestAction.Accept => QuestPhase.NotAccepted,
            QuestAction.Talk => QuestPhase.Active, QuestAction.Submit => QuestPhase.Ready,
            _ => throw new InvalidOperationException("Validated action") };
        if (current.Phase != expectedPhase) return ApplyResult.Reject(Failure.WrongPhase, current);
        if (current.Genesis.Level < 1) return ApplyResult.Reject(Failure.LevelRequirement, current);
        // Explicit NEW bitmask policy, NOT recovered original server semantics. Zero max level = unlimited.
        if ((2U & (1U << current.Genesis.CareerEnum)) == 0)
            return ApplyResult.Reject(Failure.CareerRequirement, current);
        // Positive-quantity distinct dictionary keys, NOT original inventory slots/weight.
        if (request.Action is QuestAction.Accept or QuestAction.Submit
            && context.Inventory.Count >= policy.InventoryEntryCapacity)
            return ApplyResult.Reject(Failure.InventoryFull, current);
        var nextPhase = request.Action switch { QuestAction.Accept => QuestPhase.Active,
            QuestAction.Talk => QuestPhase.Ready, _ => QuestPhase.Completed };
        var delta = request.Action == QuestAction.Submit ? policy.RewardExperience : 0L;
        long nextExperience;
        try { nextExperience = checked(current.Experience + delta); }
        catch (OverflowException) { return ApplyResult.Reject(Failure.ExperienceOverflow, current); }
        var nextRevision = checked(current.Revision + 1);
        var afterHash = QuestState.ContentHash(current.Genesis, nextRevision, nextPhase, nextExperience);
        var receipt = new Receipt(nextRevision, request, context, payloadHash, inventoryHash, context.Inventory.Count,
            request.Action is QuestAction.Accept or QuestAction.Submit ? "POSITIVE_KEY_COUNT_LT_4096" : "TALK_NO_CAPACITY_GATE",
            current.Phase, nextPhase,
            delta, current.CheckpointSha256, afterHash,
            current.Receipts.IsEmpty ? Codec.ZeroHash : current.Receipts[^1].Sha256, "");
        receipt = receipt with { Sha256 = ReceiptHash(receipt) };
        var proposal = new QuestState(current.Genesis, nextRevision, nextPhase, nextExperience,
            current.Receipts.Add(receipt));
        if (Serialize(proposal).Length > Codec.MaxSnapshotBytes)
            return ApplyResult.Reject(Failure.SnapshotTooLarge, current);
        return new(true, Failure.None, false, proposal, current.CheckpointSha256, inventoryHash, receipt);
    }
    public static string InventorySha256(ImmutableSortedDictionary<string, int> inventory) => Codec.HashObject(inventory);
    private static string ReceiptHash(Receipt r) => Codec.HashObject(r with { Sha256 = "" });
    private static Failure ValidateRequest(Request r)
    {
        if (r is null || r.SchemaVersion != 1 || !Enum.IsDefined(r.Action) || r.Action == QuestAction.Unknown
            || string.IsNullOrEmpty(r.OperationId) || r.OperationId.Length > 96
            || r.OperationId.Any(x => !char.IsAsciiLetterOrDigit(x) && x is not '-' and not '_')
            || r.ExpectedRevision < 0 || r.Epoch <= 0 || r.Generation <= 0)
            return Failure.InvalidRequest;
        if (r.QuestId != 1201) return Failure.WrongQuest;
        if (r.Action == QuestAction.Talk ? r.ConditionIndex != 0 || r.DialogueGroupId != 1201200
            : r.ConditionIndex != -1 || r.DialogueGroupId != 0) return Failure.InvalidRequest;
        return Failure.None;
    }
    private static Failure ValidateWorld(PinnedPolicy p, Request r, TrustedWorldContext w)
    {
        if (w is null || w.Npc is null || !w.PlayerPosition.IsFinite || !w.Npc.Position.IsFinite
            || w.Epoch <= 0 || w.Generation <= 0) return Failure.InvalidContext;
        if (w.Inventory is null || w.Inventory.Count > 4096 || w.Inventory.Any(x =>
            string.IsNullOrWhiteSpace(x.Key) || x.Key.Length > 128 || !Codec.IsWellFormedText(x.Key) || x.Value <= 0))
            return Failure.InvalidInventory;
        if (w.MapId != 1 || r.MapId != w.MapId || w.Npc.MapId != w.MapId) return Failure.WrongWorld;
        if (r.Epoch != w.Epoch || r.Generation != w.Generation) return Failure.StaleWorld;
        var npc = r.Action == QuestAction.Accept ? p.Publisher : p.Verifier;
        // Pinned candidate uses two static source NPCs. No arbitrary/dynamic target coordinates admitted.
        if (w.Npc != npc || r.EntityId != npc.EntityId || r.SpawnId != npc.SpawnId
            || r.PrototypeId != npc.PrototypeId || r.SourceRecordSha256 != npc.SourceRecordSha256)
            return Failure.WrongNpc;
        var dx = w.PlayerPosition.X - npc.Position.X; var dz = w.PlayerPosition.Z - npc.Position.Z;
        var distanceSquared = dx * dx + dz * dz;
        if (!double.IsFinite(distanceSquared) || distanceSquared > p.ContactRangeXZ * p.ContactRangeXZ)
            return Failure.TooFar;
        return Failure.None;
    }

    public static byte[] Serialize(QuestState state) => Codec.Bytes(new Snapshot
    {
        SchemaVersion = 1, PolicySha256 = state.PolicySha256, Genesis = state.Genesis,
        Revision = state.Revision, Phase = state.Phase, Experience = state.Experience,
        CheckpointSha256 = state.CheckpointSha256, Receipts = state.Receipts
    });

    // expectedCheckpointSha256 MUST come from trusted CAS storage, not the same untrusted snapshot.
    public static QuestState Restore(PinnedPolicy policy, ReadOnlySpan<byte> bytes, string expectedCheckpointSha256)
    {
        var snapshot = Codec.Parse<Snapshot>(bytes, Codec.MaxSnapshotBytes);
        if (snapshot.SchemaVersion != 1 || snapshot.PolicySha256 != policy.Sha256
            || snapshot.CheckpointSha256 != expectedCheckpointSha256
            || !Codec.IsHash(expectedCheckpointSha256) || snapshot.Receipts.IsDefault
            || snapshot.Receipts.Length > 3 || snapshot.Genesis is null)
            throw new InvalidDataException("Snapshot identity/checkpoint invalid.");
        var current = CreateIsolatedFixture(policy, snapshot.Genesis);
        foreach (var receipt in snapshot.Receipts)
        {
            if (receipt is null) throw new InvalidDataException("Null receipt.");
            var applied = Apply(policy, current, receipt.Request, receipt.Context);
            if (!applied.Success || applied.WasReplay || applied.Receipt is null
                || !Codec.Bytes(applied.Receipt).AsSpan().SequenceEqual(Codec.Bytes(receipt)))
                throw new InvalidDataException("Receipt chain/replay/transition invalid.");
            current = applied.State;
        }
        if (current.Revision != snapshot.Revision || current.Phase != snapshot.Phase
            || current.Experience != snapshot.Experience || current.CheckpointSha256 != snapshot.CheckpointSha256)
            throw new InvalidDataException("Snapshot content inconsistent with receipt chain.");
        return current;
    }
    private sealed record Snapshot
    {
        public required int SchemaVersion { get; init; }
        public required string PolicySha256 { get; init; }
        public required CharacterFixture Genesis { get; init; }
        public required long Revision { get; init; }
        public required QuestPhase Phase { get; init; }
        public required long Experience { get; init; }
        public required string CheckpointSha256 { get; init; }
        public required ImmutableArray<Receipt> Receipts { get; init; }
    }
}

public static class Codec
{
    public const int MaxRequestBytes = 16 * 1024;
    public const int MaxSnapshotBytes = 16 * 1024 * 1024;
    internal const string ZeroHash = "0000000000000000000000000000000000000000000000000000000000000000";
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 32, Converters = { new OrdinalInventoryConverter(), new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, false) }
    };
    public static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static byte[] Bytes<T>(T obj) => JsonSerializer.SerializeToUtf8Bytes(obj, Options);
    internal static string HashObject<T>(T obj) => Hash(Bytes(obj));
    internal static bool IsHash(string text) => text is not null && text.Length == 64
        && text.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static byte[] SerializeRequest(Request request) => Bytes(request);
    public static Request ParseRequest(ReadOnlySpan<byte> bytes) => Parse<Request>(bytes, MaxRequestBytes);
    internal static T Parse<T>(ReadOnlySpan<byte> bytes, int maxBytes)
    {
        if (bytes.Length > maxBytes) throw new InvalidDataException("Input exceeds bounded snapshot size.");
        using var document = JsonDocument.Parse(bytes.ToArray(), new JsonDocumentOptions { MaxDepth = 32 });
        RejectDuplicateProperties(document.RootElement);
        return JsonSerializer.Deserialize<T>(bytes, Options) ?? throw new InvalidDataException("Null JSON input.");
    }
    internal static bool IsWellFormedText(string text)
    {
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsControl(text[i])) return false;
            if (char.IsHighSurrogate(text[i]))
            {
                if (i + 1 >= text.Length || !char.IsLowSurrogate(text[++i])) return false;
            }
            else if (char.IsLowSurrogate(text[i])) return false;
        }
        return true;
    }
    private static void RejectDuplicateProperties(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in e.EnumerateObject())
            {
                if (!names.Add(p.Name)) throw new InvalidDataException("Duplicate JSON property.");
                RejectDuplicateProperties(p.Value);
            }
        }
        else if (e.ValueKind == JsonValueKind.Array)
            foreach (var v in e.EnumerateArray()) RejectDuplicateProperties(v);
    }
}

internal sealed class OrdinalInventoryConverter : JsonConverter<ImmutableSortedDictionary<string, int>>
{
    public override ImmutableSortedDictionary<string, int> Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject) throw new JsonException("Inventory must be an object.");
        var result = ImmutableSortedDictionary.CreateBuilder<string, int>(StringComparer.Ordinal);
        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            if (reader.TokenType != JsonTokenType.PropertyName) throw new JsonException("Inventory key required.");
            var key = reader.GetString()!;
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out var quantity))
                throw new JsonException("Inventory positive int quantity required.");
            if (result.ContainsKey(key)) throw new JsonException("Duplicate inventory key.");
            result.Add(key, quantity);
        }
        if (reader.TokenType != JsonTokenType.EndObject) throw new JsonException("Unclosed inventory.");
        return result.ToImmutable();
    }
    public override void Write(Utf8JsonWriter writer, ImmutableSortedDictionary<string, int> value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        foreach (var item in value.OrderBy(x => x.Key, StringComparer.Ordinal)) writer.WriteNumber(item.Key, item.Value);
        writer.WriteEndObject();
    }
}
