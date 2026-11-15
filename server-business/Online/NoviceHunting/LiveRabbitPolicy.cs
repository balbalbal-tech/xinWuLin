using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.NoviceHunting;

// Durable, additive live adapter. The frozen proposal policy remains a reference;
// its inventory/practice freeze is deliberately NOT used as a runtime validator.
internal sealed class StoredLiveRabbitCombat
{
    [JsonRequired] public int Version { get; set; } = 2;
    [JsonRequired] public string PolicyId { get; set; } = RabbitCombatPolicy.Policy;
    [JsonRequired, JsonConverter(typeof(LiveRabbitPromotionJson))] public RabbitPromotion Promotion { get; set; } = null!;
    [JsonRequired] public long PromotionRevision { get; set; }
    [JsonRequired] public StoredAdventurePlayer PrefixPlayer { get; set; } = null!;
    [JsonRequired] public LearningActor PrefixActor { get; set; } = null!;
    [JsonRequired] public StoredActiveSkillOwner PrefixOwner { get; set; } = null!;
    [JsonRequired] public string PrefixPlayerSha256 { get; set; } = "";
    [JsonRequired] public string PrefixActorSha256 { get; set; } = "";
    [JsonRequired] public string PrefixOwnerSha256 { get; set; } = "";
    [JsonRequired, JsonConverter(typeof(LiveRabbitReceiptListJson))] public List<RabbitDamageReceipt> Receipts { get; set; } = [];
    [JsonRequired] public Dictionary<int, StoredRabbitCombatFacet> Targets { get; set; } = [];
}

// HP, death, loot and EXP remain solely in StoredRabbit/the adventure player.
// This facet is only the active-combat concurrency and transient status domain.
internal sealed class StoredRabbitCombatFacet
{
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public List<StoredFetterApplication> Fetters { get; set; } = [];
    [JsonRequired] public int FetterCount { get; set; }
    [JsonRequired] public int StateFlags { get; set; }
    [JsonRequired] public long FetterDeadlineMs { get; set; }
}

// Property-scoped strict readers preserve the frozen standalone receipt types
// byte-for-byte while making every constructor member mandatory in live v2.
// A missing zero/null member is not a permission to synthesize an old default.
internal static class LiveRabbitRequiredJson
{
    internal static void Check(Type type, JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object) throw new JsonException("live_rabbit_record_object_required");
        var names = value.EnumerateObject().Select(p => p.Name).ToArray();
        if (names.Distinct(StringComparer.Ordinal).Count() != names.Length) throw new JsonException("live_rabbit_duplicate_member");
        foreach (var member in type.GetProperties().Where(p => p.SetMethod is not null))
        {
            if (!value.TryGetProperty(member.Name, out var child))
            {
                // Only this additive NEW field may be absent in old receipts.
                if(type==typeof(RabbitDamageReceipt)&&member.Name==nameof(RabbitDamageReceipt.HeadgearFocus))continue;
                throw new JsonException("live_rabbit_required_" + member.Name);
            }
            Type childType = Nullable.GetUnderlyingType(member.PropertyType) ?? member.PropertyType;
            if (child.ValueKind != JsonValueKind.Null && childType != typeof(string) && !childType.IsPrimitive && !childType.IsEnum)
                Check(childType, child);
        }
        // This computed member is emitted by the frozen source receipt. Treat
        // its persisted claim as mandatory evidence, never silently ignore or
        // canonicalize a missing/forged identifier during deserialization.
        if (type == typeof(RabbitSourceReceipt))
        {
            if (!value.TryGetProperty(nameof(RabbitSourceReceipt.ImpactId), out var impactId) || impactId.ValueKind != JsonValueKind.String ||
                !value.TryGetProperty(nameof(RabbitSourceReceipt.Cast), out var cast) || cast.ValueKind != JsonValueKind.Object ||
                !cast.TryGetProperty(nameof(RabbitCastAuthorization.CastId), out var castId) || castId.ValueKind != JsonValueKind.String ||
                !value.TryGetProperty(nameof(RabbitSourceReceipt.Slot), out var slot) || slot.ValueKind != JsonValueKind.Number || !slot.TryGetInt32(out int number) ||
                impactId.GetString() != castId.GetString() + ":" + number.ToString(System.Globalization.CultureInfo.InvariantCulture))
                throw new JsonException("live_rabbit_source_impact_id");
        }
    }
}
internal sealed class LiveRabbitPromotionJson : JsonConverter<RabbitPromotion>
{
    public override RabbitPromotion Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        LiveRabbitRequiredJson.Check(typeof(RabbitPromotion), document.RootElement);
        return document.RootElement.Deserialize<RabbitPromotion>(options)!;
    }
    public override void Write(Utf8JsonWriter writer, RabbitPromotion value, JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value, options);
}
internal sealed class LiveRabbitReceiptListJson : JsonConverter<List<RabbitDamageReceipt>>
{
    public override List<RabbitDamageReceipt> Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        if (document.RootElement.ValueKind != JsonValueKind.Array || document.RootElement.GetArrayLength() > RabbitCombatPolicy.MaximumReceipts)
            throw new JsonException("live_rabbit_receipt_array_required");
        foreach (var receipt in document.RootElement.EnumerateArray()) LiveRabbitRequiredJson.Check(typeof(RabbitDamageReceipt), receipt);
        return document.RootElement.Deserialize<List<RabbitDamageReceipt>>(options)!;
    }
    public override void Write(Utf8JsonWriter writer, List<RabbitDamageReceipt> value, JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value, options);
}

internal static class LiveRabbitPolicy
{
    internal const string PolicyId = RabbitCombatPolicy.Policy;
    private static void Require([DoesNotReturnIf(false)] bool value, string code)
    { if (!value) throw new InvalidDataException("live_rabbit_" + code); }
    private static T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json))).ToLowerInvariant();
    private static bool Complete(StoredAdventurePlayer p, int id) => (p.Tasks.GetValueOrDefault(StarterStoryPolicy.CompletionVariable(id)) & StarterStoryPolicy.CompletionMask(id)) != 0;
    private static void ValidateLegacy(StoredAdventurePlayer p) => NovicePolicy.Validate(p, id => Complete(p, id),
        id => Enumerable.Range(2968, 10).FirstOrDefault(slot => p.Tasks.GetValueOrDefault(slot) == id));

    internal static OwnedRabbitTargetRef Reference(StoredAdventurePlayer p, int localId)
    {
        Require(p.NoviceHunting is { } n && n.Acceptances.ContainsKey(279) && localId is >= 1 and <= NovicePolicy.RabbitCount, "reference_owner");
        return new(RabbitCombatPolicy.Scope, "owned-novice-rabbit", p.CharacterId, p.CharacterGeneration,
            p.NoviceHunting!.Acceptances[279], localId, 1, RabbitCombatPolicy.GsMap, RabbitCombatPolicy.ClientMap);
    }
    private static RabbitTargetReference ReceiptReference(StoredAdventurePlayer p, LearningActor a, int localId)
    {
        var t = Reference(p, localId);
        return new(1, t.PolicyId, RabbitTargetKind.OwnedNoviceRabbit, a.Id, a.Generation, t.CharacterId,
            t.CharacterGeneration, t.Admission279Revision, t.LocalId, t.TargetGeneration, t.GsMap, t.ClientMap);
    }

    // Called only on the host's validated detached snapshot, immediately before
    // its first explicitly typed rabbit admission. The admission increments p/a.
    internal static void StagePromotion(OnlineState state, uint id)
    {
        var p = state.AdventurePlayers[id]; var a = state.Gameplay.Actors[id]; var s = state.ActiveSkills[id];
        if (p.NoviceHunting is { Version: 2, Combat: not null }) { ValidateHunting(p); return; }
        Require(p.NoviceHunting is { Version: 1, Combat: null }, "promotion_version");
        var frozen = RabbitCombatPolicy.PreparePromotionFromValidatedOwners(p, a, s);
        var prefixPlayer = frozen.CopyPlayer(); var prefixActor = frozen.CopyActor(); var prefixOwner = frozen.CopyOwner();
        var combat = new StoredLiveRabbitCombat
        {
            Promotion = frozen.Promotion, PromotionRevision = checked(p.Revision + 1),
            PrefixPlayer = prefixPlayer, PrefixActor = prefixActor, PrefixOwner = prefixOwner,
            PrefixPlayerSha256 = Hash(prefixPlayer), PrefixActorSha256 = Hash(prefixActor), PrefixOwnerSha256 = Hash(prefixOwner),
            Targets = Enumerable.Range(1, NovicePolicy.RabbitCount).ToDictionary(x => x, _ => new StoredRabbitCombatFacet())
        };
        p.NoviceHunting!.Combat = combat; p.NoviceHunting.Version = 2; p.NoviceHunting.PolicyId = PolicyId;
    }

    private static void StageOwner(StoredAdventurePlayer p, LearningActor a, StoredActiveSkillOwner s, int localId, long now)
    {
        Require(p.NoviceHunting is { Version: 2, Combat: not null } && p.Hp > 0 &&
            a.Id == p.CharacterId && a.Generation == p.CharacterGeneration && s.CharacterId == p.CharacterId && s.Generation == p.CharacterGeneration &&
            p.Position.Map == RabbitCombatPolicy.GsMap && a.Map == p.Position.Map && a.X == p.Position.ScriptX && a.Y == p.Position.ScriptY &&
            s.OrdinaryTraining is not null && s.Whole is not null && OrdinaryCombatTrainingPolicy.IsProfileValid(s.Whole.Profile) &&
            OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources) &&
            p.Revision < AdventureInitialPolicy.MaximumRevision && a.Revision < AdventureInitialPolicy.MaximumRevision && s.Revision < AdventureInitialPolicy.MaximumRevision,
            "stage_owner");
        Require(localId is >= 1 and <= NovicePolicy.RabbitCount && p.NoviceHunting!.Rabbits.Single(r => r.Id == localId).Hp > 0 &&
            AdventureNavigation.Distance(AdventureNavigation.Project(p.Position), AdventureNavigation.Project(NoviceContacts.RabbitPosition(localId))) <= 1.5, "stage_target");
        Require(now >= p.CreatedUtc.ToUnixTimeMilliseconds() && now <= TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() &&
            now <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - NovicePolicy.CooldownMs &&
            now >= (p.NoviceHunting!.Combat!.Receipts.LastOrDefault()?.UnixMs ?? p.NoviceHunting.Hits.LastOrDefault()?.UnixMs ?? 0) &&
            now >= Quest283SkillCompatibility.LatestQuestTime(p), "stage_time");
        Require(p.NoviceHunting.Combat.Receipts.Count < RabbitCombatPolicy.MaximumReceipts, "stage_capacity");
    }

    internal static RabbitDamageReceipt StageBasicDamage(OnlineState state, uint id, int localId, long now)
    {
        var p = state.AdventurePlayers[id]; var a = state.Gameplay.Actors[id]; var s = state.ActiveSkills[id];
        StageOwner(p, a, s, localId, now); ValidateHunting(p);
        var n = p.NoviceHunting!; var c = n.Combat!;
        Require(s.PendingCastId == "" && now >= n.NextAttackUnixMs &&
            c.Receipts.Count(r => r.Kind == RabbitCombatPolicy.Basic) < c.Promotion.BasicBudget, "basic_admission");
        var headgear=OrdinaryHeadgearDamage.Capture(state,id,s,now);
        return ApplyDamage(p, a, s, localId, now, Math.Min(OrdinaryHeadgearDamage.BasicInput(NovicePolicy.AttackDamage,headgear), n.Rabbits.Single(r => r.Id == localId).Hp), null,headgear);
    }

    internal static RabbitDamageReceipt StageSkillDamage(OnlineState state, uint id, StoredLuohanCast cast, StoredLuohanSlot slot, long now)
    {
        var p = state.AdventurePlayers[id]; var a = state.Gameplay.Actors[id]; var s = state.ActiveSkills[id];
        Require(cast is not null && slot is not null && cast.Intent?.RabbitTarget is { }, "skill_target_required");
        int localId = cast.Intent.RabbitTarget!.LocalId;
        StageOwner(p, a, s, localId, now); ValidateHunting(p);
        Require(s.Whole!.Casts.Any(c => ReferenceEquals(c, cast)) && cast.Slots.Any(x => ReferenceEquals(x, slot)) &&
            cast.Status == "pending" && slot.Status == "pending" && s.PendingCastId == cast.CastId &&
            cast.Intent.RabbitTarget == Reference(p, localId) && cast.Intent.TargetId == localId && cast.Intent.TargetGeneration == 1 &&
            PlayableSkillRegistry.Owned(s,cast.Intent.SkillId,cast.Intent.SkillLevel) && cast.Intent.SkillLevel == OrdinaryCombat.Ordinary35UpgradePolicy.LevelAt(s,cast.Intent.SkillId,cast.Intent.CastSequence) && cast.Intent.CasterGeneration == p.CharacterGeneration &&
            cast.CasterPosition == p.Position && cast.Intent.CastSequence == s.LastCastSequence &&
            cast.CastId == $"{cast.Intent.SkillId}-{id}-{p.CharacterGeneration}-{cast.Intent.CastSequence}" &&
            cast.Intent.PositionRevision + 1 <= p.Revision && cast.Intent.ExpectedRevision + 1 <= s.Revision &&
            cast.RabbitAdmissionActorRevision > p.NoviceHunting!.Combat!.Promotion.ActorRevision && cast.RabbitAdmissionActorRevision <= a.Revision,
            "skill_canonical_membership");
        Require(slot.Slot is 1 or 3 && slot.RequestedSkill == (slot.Slot == 1 ? cast.Intent.SkillId : PlayableSkillRegistry.Child(cast.Intent.SkillId)) &&
            slot.DueMs == checked(cast.AcceptedMs + (slot.Slot == 1 ? PlayableSkillRegistry.Clock(cast.Intent.SkillId,RabbitCombatPolicy.Profile).FirstImpactMs : PlayableSkillRegistry.Clock(cast.Intent.SkillId,RabbitCombatPolicy.Profile).ChildOneMainMs)) &&
            now >= slot.DueMs, "skill_due");
        var prior = p.NoviceHunting!.Combat!.Receipts.Where(r => r.Source?.Cast.CastId == cast.CastId).ToArray();
        Require(slot.Slot == 1 ? prior.Length == 0 : prior.Length == 1 && prior[0].Source!.Slot == 1 &&
            cast.Slots.Single(x => x.Slot == 1).Status == "resolved", "skill_stage_order");
        var auth = new RabbitCastAuthorization(ReceiptReference(p, a, localId), cast.CastId, cast.Intent.CastSequence,
            cast.AcceptedMs, checked(cast.Intent.PositionRevision + 1), cast.RabbitAdmissionActorRevision, checked(cast.Intent.ExpectedRevision + 1));
        var sub = slot.Slot == 3 ? LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(cast.Intent.SkillId), cast.Intent.SkillLevel), RabbitCombatPolicy.Profile, s.Whole.ByteSeed) : null;
        var row = PlayableSkillRegistry.Row(sub?.SelectedSkill ?? cast.Intent.SkillId, cast.Intent.SkillLevel);
        OrdinaryHeadgearDamage.ValidateCast(state,id,s,cast);
        var impact = LuohanSource.Resolve(row, OrdinaryHeadgearDamage.Profile(RabbitCombatPolicy.Profile,cast.HeadgearFocus), p.NoviceHunting.Rabbits.Single(r => r.Id == localId).Hp, s.Whole.ProbabilitySeed);
        var source = new RabbitSourceReceipt(auth, slot.Slot, slot.DueMs, row, sub, impact);
        var receipt = ApplyDamage(p, a, s, localId, now, impact.Damage?.Damage ?? 0, source,cast.HeadgearFocus);
        slot.ResolvedMs = now; slot.Status = "resolved"; slot.StageSkill = row.SkillId; slot.DispatchLevel = cast.Intent.SkillLevel;
        slot.Source = row; slot.Sub = sub; slot.Impact = impact;
        s.Whole.ProbabilitySeed = impact.SeedAfter; if (sub is not null) s.Whole.ByteSeed = sub.SeedAfter;
        return receipt;
    }

    private static RabbitDamageReceipt ApplyDamage(StoredAdventurePlayer p, LearningActor a, StoredActiveSkillOwner s,
        int localId, long now, int damage, RabbitSourceReceipt? source,HeadgearFocus.HeadgearCombatSnapshot? headgear)
    {
        var n = p.NoviceHunting!; var r = n.Rabbits.Single(x => x.Id == localId); var facet = n.Combat!.Targets[localId];
        Require(damage >= 0 && damage <= r.Hp && r.Hp > 0 && r.DeathRevision == 0 && facet.Revision < AdventureInitialPolicy.MaximumRevision, "damage_domain");
        int after = checked(r.Hp - damage); long revision = checked(p.Revision + 1);
        long exp = after == 0 ? Math.Min(StarterStoryPolicy.ExperienceCap, checked(p.Experience + 2)) : p.Experience;
        var receipt = new RabbitDamageReceipt(2, PolicyId, source is null ? RabbitCombatPolicy.Basic : PlayableSkillRegistry.RootOfStage(source.Row.SkillId)==35?RabbitCombatPolicy.Skill:RabbitCombatPolicy.JiayeSkill,
            Guid.NewGuid().ToString("N"), ReceiptReference(p, a, localId),
            new(p.Revision, revision, a.Revision, checked(a.Revision + 1), s.Revision, checked(s.Revision + (source is null ? 0 : 1))),
            now, r.Hp, after, damage, n.NextAttackUnixMs, source is null ? checked(now + NovicePolicy.CooldownMs) : n.NextAttackUnixMs,
            p.Experience, exp, source, after == 0 ? new(revision, p.Experience, exp, r.DropsTail) : null) {HeadgearFocus=headgear};
        r.Hp = after; p.Experience = exp; n.NextAttackUnixMs = receipt.NextBasicAfter;
        if (receipt.Death is { } death) { r.DeathRevision = death.Revision; r.ExperienceBefore = death.ExperienceBefore; r.ExperienceAfter = death.ExperienceAfter; }
        p.Revision = receipt.Revisions.PlayerAfter; a.Revision = receipt.Revisions.ActorAfter; s.Revision = receipt.Revisions.ActiveAfter;
        facet.Revision++; n.Combat.Receipts.Add(receipt);
        return receipt;
    }

    private static StoredLiveRabbitCombat ValidatePrefix(StoredAdventurePlayer p)
    {
        var n = p.NoviceHunting;
        Require(n is { Version: 2, PolicyId: PolicyId, Combat: not null } && n.SourceCatalogSha256 == NoviceCatalog.Sha256 &&
            n.CharacterId == p.CharacterId && n.Generation == p.CharacterGeneration, "schema");
        var c = n.Combat;
        Require(c.Version == 2 && c.PolicyId == PolicyId && c.Promotion is not null && c.PrefixPlayer is not null &&
            c.PrefixActor is not null && c.PrefixOwner is not null && c.Receipts is not null &&
            c.Receipts.Count <= RabbitCombatPolicy.MaximumReceipts && c.Receipts.All(r => r is not null) &&
            c.Targets is { Count: NovicePolicy.RabbitCount } && c.Targets.Keys.Order().SequenceEqual(Enumerable.Range(1, NovicePolicy.RabbitCount)) &&
            c.Targets.Values.All(f => f is not null), "combat_schema");
        var old = c.PrefixPlayer; var frozen = old.NoviceHunting;
        Require(frozen is { Version: 1, PolicyId: NovicePolicy.Id, Combat: null } &&
            c.PrefixPlayerSha256 == Hash(old) && c.PrefixActorSha256 == Hash(c.PrefixActor) && c.PrefixOwnerSha256 == Hash(c.PrefixOwner), "prefix_hash");
        ValidateLegacy(old);
        _ = RabbitCombatPolicy.PreparePromotionFromValidatedOwners(old, c.PrefixActor, c.PrefixOwner);
        Require(AdventureInitialPolicy.ProfileValid(old) && AdventureInitialPolicy.PositionDomain(old.Position) &&
            old.Hp <= old.MaxHp && old.MaxHp == AdventureInitialPolicy.InitialHp &&
            old.MovementProfileId == AdventureInitialPolicy.MovementId && old.MovementProfileRevision == AdventureInitialPolicy.MovementRevision, "prefix_player_domain");
        AdventureCreationService.ValidateInventory(old.Inventory, c.PrefixActor.Level);
        Require(c.Promotion == RabbitCombatPolicy.DescribePromotion(old, c.PrefixActor, c.PrefixOwner) &&
            c.Promotion.Version == 2 && c.Promotion.Policy == PolicyId && c.PromotionRevision == checked(old.Revision + 1) &&
            c.PromotionRevision <= p.Revision && old.CharacterId == p.CharacterId && old.CharacterGeneration == p.CharacterGeneration &&
            old.CreatedUtc == p.CreatedUtc && old.PolicyId == p.PolicyId && old.PolicyVersion == p.PolicyVersion && old.PolicySha256 == p.PolicySha256 &&
            old.Gender == p.Gender && old.AppearanceId == p.AppearanceId && old.Hp > 0 &&
            c.PrefixActor.Id == p.CharacterId && c.PrefixActor.Generation == p.CharacterGeneration &&
            c.PrefixOwner.CharacterId == p.CharacterId && c.PrefixOwner.Generation == p.CharacterGeneration &&
            c.PrefixOwner.PendingCastId == "" && c.PrefixOwner.Whole is not null &&
            OrdinaryCombatTrainingPolicy.IsProfileValid(c.PrefixOwner.Whole.Profile) &&
            c.PrefixOwner.Whole.Casts.Count == c.PrefixOwner.LastCastSequence && c.PrefixOwner.Whole.Casts.All(x => x.Status == "completed"), "prefix_identity");
        Require(n.Hits is not null && n.Hits.SequenceEqual(frozen!.Hits) && n.Rabbits is { Count: NovicePolicy.RabbitCount } &&
            n.Rabbits.All(r => r is not null) && n.Rabbits.Select(r => r.Id).Order().SequenceEqual(Enumerable.Range(1, NovicePolicy.RabbitCount)) &&
            frozen.Acceptances.All(x => n.Acceptances.GetValueOrDefault(x.Key) == x.Value) &&
            frozen.Completions.All(x => n.Completions.TryGetValue(x.Key, out var value) && Hash(value) == Hash(x.Value)) &&
            n.Acceptances.Where(x => !frozen.Acceptances.ContainsKey(x.Key)).All(x => x.Value > old.Revision) &&
            n.Completions.Where(x => !frozen.Completions.ContainsKey(x.Key)).All(x => x.Value.Revision > old.Revision), "immutable_novice_prefix");
        var oldGrowth = old.OrdinaryGrowth?.Receipts ?? [];
        var growth = p.OrdinaryGrowth?.Receipts ?? [];
        Require(growth.Count >= oldGrowth.Count, "growth_prefix_count");
        for (int i = 0; i < oldGrowth.Count; i++)
        {
            // A pre-existing one-shot timer can legitimately complete later.
            var before = Copy(oldGrowth[i]); var after = Copy(growth[i]);
            if (!before.Timer.Completed && after.Timer.Completed) after.Timer = Copy(before.Timer);
            Require(Hash(before) == Hash(after), "growth_prefix");
        }
        return c;
    }

    internal static void ValidateHunting(StoredAdventurePlayer p)
    {
        var c = ValidatePrefix(p); var n = p.NoviceHunting!; var old = c.PrefixPlayer; var frozen = old.NoviceHunting!;
        Require(c.Receipts.Count(x => x.Kind == RabbitCombatPolicy.Basic) <= c.Promotion.BasicBudget &&
            c.Receipts.Count(x => x.Kind is RabbitCombatPolicy.Skill or RabbitCombatPolicy.JiayeSkill) <= RabbitCombatPolicy.MaximumSkillImpacts, "receipt_capacity");
        var hp = frozen.Rabbits.ToDictionary(r => r.Id, r => r.Hp);
        var deaths = frozen.Rabbits.ToDictionary(r => r.Id, r => (r.DeathRevision, r.ExperienceBefore, r.ExperienceAfter));
        long clock = frozen.NextAttackUnixMs, revision = old.Revision, actorRevision = c.PrefixActor.Revision,
            activeRevision = c.PrefixOwner.Revision, time = frozen.Hits.LastOrDefault()?.UnixMs ?? old.CreatedUtc.ToUnixTimeMilliseconds();
        HashSet<string> ids = []; Dictionary<string, RabbitSourceReceipt> roots = []; HashSet<string> children = [];
        foreach (var r in c.Receipts)
        {
            var v = r.Revisions; var target = r.Target;
            Require(target is not null && target.LocalId is >= 1 and <= NovicePolicy.RabbitCount && target == ReceiptReference(p, c.PrefixActor, target.LocalId), "receipt_target");
            Require(r.Version == 2 && r.Policy == PolicyId && Guid.TryParseExact(r.TransitionId, "N", out _) && ids.Add(r.TransitionId) &&
                v is not null && v.PlayerBefore >= Math.Max(revision, c.PromotionRevision) && v.PlayerAfter == checked(v.PlayerBefore + 1) && v.PlayerAfter <= p.Revision &&
                v.ActorBefore >= actorRevision && v.ActorAfter == checked(v.ActorBefore + 1) &&
                v.ActiveBefore >= activeRevision && v.ActiveAfter >= v.ActiveBefore &&
                r.UnixMs >= time && r.UnixMs >= p.CreatedUtc.ToUnixTimeMilliseconds() && r.UnixMs <= TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() &&
                r.UnixMs <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - NovicePolicy.CooldownMs &&
                hp[target.LocalId] > 0 && r.HpBefore == hp[target.LocalId] && r.NextBasicBefore == clock &&
                r.ExperienceBefore is >= 0 and <= StarterStoryPolicy.ExperienceCap, "receipt_fence");
            int damage;
            if (r.Kind == RabbitCombatPolicy.Basic)
            {
                Require(r.Source is null && v.ActiveAfter == v.ActiveBefore && r.UnixMs >= clock &&
                    r.NextBasicAfter == checked(r.UnixMs + NovicePolicy.CooldownMs), "basic_receipt");
                OrdinaryHeadgearDamage.ValidateCut(p,r.HeadgearFocus,v.ActorBefore,v.PlayerBefore,r.UnixMs);
                damage = Math.Min(OrdinaryHeadgearDamage.BasicInput(NovicePolicy.AttackDamage,r.HeadgearFocus), hp[target.LocalId]);
            }
            else
            {
                var source = r.Source;int rootSkill=r.Kind==RabbitCombatPolicy.JiayeSkill?36:35;var sourceClock=PlayableSkillRegistry.Clock(rootSkill,RabbitCombatPolicy.Profile);
                Require(r.Kind is RabbitCombatPolicy.Skill or RabbitCombatPolicy.JiayeSkill && source is not null && source.Cast is not null && source.Cast.Target == target &&
                    source.Cast.Sequence > c.Promotion.FirstCastSequence && source.Cast.Sequence <= RabbitCombatPolicy.MaximumCasts &&
                    source.Cast.CastId == $"{rootSkill}-{p.CharacterId}-{p.CharacterGeneration}-{source.Cast.Sequence}" &&
                    source.Cast.AdmissionPlayerRevision >= c.PromotionRevision && source.Cast.AdmissionPlayerRevision <= v.PlayerBefore &&
                    source.Cast.AdmissionActorRevision > c.Promotion.ActorRevision && source.Cast.AdmissionActorRevision <= v.ActorBefore &&
                    source.Cast.AdmissionActiveRevision > c.Promotion.ActiveRevision && source.Cast.AdmissionActiveRevision <= v.ActiveBefore &&
                    source.Cast.AcceptedMs >= old.CreatedUtc.ToUnixTimeMilliseconds() && source.Cast.AcceptedMs >= (frozen.Hits.LastOrDefault()?.UnixMs ?? 0) &&
                    source.Slot is 1 or 3 && source.DueMs == checked(source.Cast.AcceptedMs + (source.Slot == 1 ? sourceClock.FirstImpactMs : sourceClock.ChildOneMainMs)) &&
                    r.UnixMs >= source.DueMs && v.ActiveAfter == checked(v.ActiveBefore + 1) && r.NextBasicAfter == clock && source.Impact is not null,
                    "skill_receipt");
                if (source.Slot == 1)
                    Require(source.Selection is null && roots.TryAdd(source.Cast.CastId, source), "skill_root");
                else
                {
                    Require(roots.TryGetValue(source.Cast.CastId, out var root) && root.Cast == source.Cast && children.Add(source.Cast.CastId) && source.Selection is not null, "skill_child");
                    Require(source.Selection == LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(rootSkill), (rootSkill==36?(p.Ordinary36Upgrade is{} upgrade36Child&&source.Cast.Sequence>upgrade36Child.CastSequenceCut?2:1):OrdinaryCombat.Ordinary35UpgradePolicy.LevelAt(p.Ordinary35Upgrade,rootSkill,source.Cast.Sequence))), RabbitCombatPolicy.Profile, source.Selection.SeedBefore), "skill_selection");
                }
                var row = PlayableSkillRegistry.Row(source.Selection?.SelectedSkill ?? rootSkill, (rootSkill==36?(p.Ordinary36Upgrade is{} upgrade36At&&source.Cast.Sequence>upgrade36At.CastSequenceCut?2:1):OrdinaryCombat.Ordinary35UpgradePolicy.LevelAt(p.Ordinary35Upgrade,rootSkill,source.Cast.Sequence)));
                OrdinaryHeadgearDamage.ValidateCut(p,r.HeadgearFocus,source.Cast.AdmissionActorRevision-1,source.Cast.AdmissionPlayerRevision-1,source.Cast.AcceptedMs);
                var impact = LuohanSource.Resolve(row, OrdinaryHeadgearDamage.Profile(RabbitCombatPolicy.Profile,r.HeadgearFocus), hp[target.LocalId], source.Impact.SeedBefore);
                Require(source.Row == row && source.Impact == impact, "skill_source_replay");
                damage = impact.Damage?.Damage ?? 0;
            }
            int after = checked(hp[target.LocalId] - damage);
            long exp = after == 0 ? Math.Min(StarterStoryPolicy.ExperienceCap, checked(r.ExperienceBefore + 2)) : r.ExperienceBefore;
            var death = after == 0 ? new RabbitDeathProposal(v.PlayerAfter, r.ExperienceBefore, exp, frozen.Rabbits.Single(x => x.Id == target.LocalId).DropsTail) : null;
            Require(r.Damage == damage && r.HpAfter == after && r.ExperienceAfter == exp && r.Death == death, "damage_replay");
            hp[target.LocalId] = after; if (death is not null) deaths[target.LocalId] = (death.Revision, death.ExperienceBefore, death.ExperienceAfter);
            clock = r.NextBasicAfter; revision = v.PlayerAfter; actorRevision = v.ActorAfter; activeRevision = v.ActiveAfter; time = r.UnixMs;
        }
        Require(n.NextAttackUnixMs == clock, "canonical_clock");
        HashSet<long> instances = [];
        foreach (var rabbit in n.Rabbits)
        {
            var before = frozen.Rabbits.Single(x => x.Id == rabbit.Id);
            Require(rabbit.Hp == hp[rabbit.Id] && (rabbit.DeathRevision, rabbit.ExperienceBefore, rabbit.ExperienceAfter) == deaths[rabbit.Id] &&
                rabbit.DropsTail == before.DropsTail && rabbit.PickupRevision >= 0 && rabbit.PickupRevision <= p.Revision && rabbit.ItemInstance >= 0 &&
                (rabbit.PickupRevision > 0) == (rabbit.ItemInstance > 0) &&
                (before.PickupRevision == 0 || rabbit.PickupRevision == before.PickupRevision && rabbit.ItemInstance == before.ItemInstance) &&
                (rabbit.PickupRevision == 0 || rabbit.DropsTail && rabbit.DeathRevision > 0 && rabbit.PickupRevision > rabbit.DeathRevision &&
                    rabbit.ItemInstance < p.Inventory.NextInstanceId && instances.Add(rabbit.ItemInstance) &&
                    (before.PickupRevision > 0 || rabbit.PickupRevision > old.Revision)), "canonical_rabbit");
            Require(rabbit.ItemInstance == 0 || (p.Inventory.Items.TryGetValue(rabbit.ItemInstance, out var held) ? NovicePolicy.IsTail(held) :
                n.Completions.TryGetValue(279, out var turnIn) && turnIn.Consumed.Any(x => x.InstanceId == rabbit.ItemInstance)), "tail_binding");
            var facet = c.Targets[rabbit.Id];
            Require(facet.Revision >= 1 + c.Receipts.Count(x => x.Target.LocalId == rabbit.Id) && facet.Revision <= AdventureInitialPolicy.MaximumRevision &&
                facet.Fetters is not null && facet.Fetters.Count <= 64 && facet.Fetters.All(f => f is not null) &&
                facet.Fetters.Select(f => f.CastId).Distinct().Count() == facet.Fetters.Count && facet.FetterCount == facet.Fetters.Count &&
                facet.StateFlags == (facet.FetterCount == 0 ? 0 : 2) && facet.FetterDeadlineMs == (facet.FetterCount == 0 ? 0 : facet.Fetters.Max(f => f.DeadlineMs)) &&
                (rabbit.Hp > 0 || facet.FetterCount == 0), "facet_shape");
        }
        var revisions = n.Acceptances.Values.Concat(n.Completions.Values.Select(x => x.Revision)).Concat(n.Hits.Select(x => x.Revision))
            .Concat(n.Rabbits.Where(x => x.PickupRevision > 0).Select(x => x.PickupRevision)).Concat(c.Receipts.Select(x => x.Revisions.PlayerAfter)).ToArray();
        Require(revisions.Distinct().Count() == revisions.Length, "revision_collision");
        ValidateExperience(p, c);
    }

    private static void ValidateExperience(StoredAdventurePlayer p, StoredLiveRabbitCombat c)
    {
        var changes = new List<(long Revision, long? Before, long? After, long Cost)>();
        foreach(var h in OrdinaryPractice.OrdinaryPracticePolicy.Deaths(p).Where(h=>h.ExpectedPlayerRevision>=c.PrefixPlayer.Revision))changes.Add((checked(h.ExpectedPlayerRevision+1),h.ExperienceBefore,h.ExperienceAfter,0));
        if(p.Ordinary35Upgrade is{} upgrade&&upgrade.ExpectedPlayerRevision>=c.PrefixPlayer.Revision)
            changes.Add((checked(upgrade.ExpectedPlayerRevision+1),upgrade.ExperienceBefore,upgrade.ExperienceAfter,0));
        if(p.Ordinary36Upgrade is{} upgrade36&&upgrade36.ExpectedPlayerRevision>=c.PrefixPlayer.Revision)
            changes.Add((checked(upgrade36.ExpectedPlayerRevision+1),upgrade36.ExperienceBefore,upgrade36.ExperienceAfter,0));
        foreach (var r in c.Receipts) changes.Add((r.Revisions.PlayerAfter, r.ExperienceBefore, r.ExperienceAfter, 0));
        foreach (var q in p.NoviceHunting!.Completions.Values.Where(q => q.Revision > c.PrefixPlayer.Revision))
            changes.Add((q.Revision, q.ExpBefore, q.ExpAfter, 0));
        foreach (var g in p.OrdinaryGrowth?.Receipts ?? [])
            if (g.ExpectedPlayerRevision >= c.PrefixPlayer.Revision)
            {
                Require(g.ExpectedPlayerRevision + 1 > c.PromotionRevision && g.ExpectedPlayerRevision < p.Revision && g.TargetLevel is >= 2 and <= OrdinaryGrowthPolicy.MaximumLevel &&
                    g.Cost == OrdinaryGrowthPolicy.Costs[g.TargetLevel], "experience_growth");
                changes.Add((checked(g.ExpectedPlayerRevision + 1), null, null, g.Cost));
            }
        foreach (var q in Quest283SkillCompatibility.Receipts(p).Where(q => q.ChangesExperience && q.PlayerRevision > c.PrefixPlayer.Revision))
            changes.Add((q.PlayerRevision, q.ExperienceBefore, q.ExperienceAfter, 0));
        Require(changes.Select(x => x.Revision).Distinct().Count() == changes.Count, "experience_collision");
        long exp = c.PrefixPlayer.Experience;
        var observed=p.Quest293?.Acceptance.Data;
        var checkpoint=new Quest293Transactions.Quest293BalanceCheckpoint(observed is null?null:(observed.PlayerRevision,observed.ExperienceBefore,observed.ExperienceAfter),c.PrefixPlayer.Revision,p.Revision);
        var observed294=p.Quest294?.Acceptance.Data;
        var checkpoint294=new Quest294Transactions.Quest294BalanceCheckpoint(observed294 is null?null:(observed294.PlayerRevision,observed294.ExperienceBefore,observed294.ExperienceAfter),c.PrefixPlayer.Revision,p.Revision);
        var observed295=p.Quest295?.Acceptance.Data;
        var checkpoint295=new Quest295Transactions.Quest295BalanceCheckpoint(observed295 is null?null:(observed295.PlayerRevision,observed295.ExperienceBefore,observed295.ExperienceAfter),c.PrefixPlayer.Revision,p.Revision);
        foreach (var x in changes.OrderBy(x => x.Revision))
        {
            checkpoint.Before(x.Revision,exp);
            checkpoint294.Before(x.Revision,exp);
            checkpoint295.Before(x.Revision,exp);
            if (x.Before is { } before) { Require(before == exp, "experience_before"); exp = x.After!.Value; }
            else { Require(exp >= x.Cost, "experience_spend"); exp = checked(exp - x.Cost); }
            Require(exp is >= 0 and <= StarterStoryPolicy.ExperienceCap, "experience_domain");
        }
        checkpoint.Complete(exp);
        checkpoint294.Complete(exp);
        checkpoint295.Complete(exp);
        Require(p.Experience == exp, "canonical_experience");
    }

    // Returns the canonical rabbit HP at a historical player fence. It works
    // before promotion too, so admission never trusts an event's HP narrative.
    internal static int HpAtRevision(StoredAdventurePlayer p, int localId, long playerRevision)
    {
        Require(p.NoviceHunting is not null && localId is >= 1 and <= NovicePolicy.RabbitCount && playerRevision >= p.NoviceHunting.Acceptances[279] && playerRevision <= p.Revision, "hp_revision");
        int hp = 50;
        foreach (var hit in p.NoviceHunting.Hits.Where(x => x.Target == localId && x.Revision <= playerRevision)) hp = hit.After;
        if (p.NoviceHunting.Combat is { } c)
            foreach (var hit in c.Receipts.Where(x => x.Target.LocalId == localId && x.Revisions.PlayerAfter <= playerRevision)) hp = hit.HpAfter;
        return hp;
    }

    private static void ValidateCapturedOwners(OnlineState current, uint id, StoredLiveRabbitCombat c)
    {
        // An isolated historical owner view avoids mixing today's other players
        // with this player's earlier graph. No repair, migration or save occurs.
        // Current immutable account/creation anchors authenticate the same owner.
        Require(current.Characters.TryGetValue(id, out var character) && current.Accounts.ContainsKey(character.Account), "prefix_anchor");
        var historical = new OnlineState { NextCharacterId = current.NextCharacterId, ActiveSkillWorld = current.ActiveSkillWorld };
        historical.Accounts.Add(character.Account, current.Accounts[character.Account]);
        historical.Characters.Add(id, character); historical.AdventurePlayers.Add(id, c.PrefixPlayer);
        historical.Gameplay.Actors.Add(id, c.PrefixActor); historical.ActiveSkills.Add(id, c.PrefixOwner);
        foreach (var creation in current.AdventureCreations.Where(x => x.Value.CharacterId == id))
            historical.AdventureCreations.Add(creation.Key, creation.Value);
        // Prefix.Combat was already required null; active replay therefore takes
        // its original practice-only path and cannot recurse into this validator.
        NpcLearningService.Validate(historical.Gameplay, true);
        AdventureCreationService.Validate(historical);
        OrdinaryGrowthService.Validate(historical);
        OrdinaryCrafting.OrdinaryCraftingService.Validate(historical);
        StarterStoryService.Validate(historical);
        OrdinaryStorage.OrdinaryStoragePolicy.Validate(historical);
        Headgear.HeadgearPolicy.Validate(historical);
        Quest293Transactions.Quest293Validation.Validate(historical,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest283Policy.Validate(historical);
        ActiveSkillService.ValidateCapturedWholeOwner(historical, id);
    }

    // Whole-owner replay additionally validates the global practice/rabbit RNG,
    // gas, events, status and terminal histories. This seam binds every rabbit
    // result to an actual retained admitted cast/slot, never to receipt copies.
    internal static void ValidateOwner(OnlineState state, uint id)
    {
        var p = state.AdventurePlayers[id]; var a = state.Gameplay.Actors[id]; var s = state.ActiveSkills[id];
        ValidateHunting(p);
        var c = p.NoviceHunting!.Combat!; var w = s.Whole; var prefix = c.PrefixOwner;
        ValidateCapturedOwners(state, id, c);
        Require(a.Id == p.CharacterId && a.Generation == p.CharacterGeneration && s.CharacterId == p.CharacterId && s.Generation == p.CharacterGeneration &&
            a.Revision >= c.Promotion.ActorRevision + 1 && s.Revision >= c.Promotion.ActiveRevision + 1 &&
            s.OrdinaryTraining is not null && Hash(s.OrdinaryTraining) == c.Promotion.LessonSha256 && w is not null &&
            OrdinaryCombatTrainingPolicy.IsProfileValid(w.Profile) && s.Policy == prefix.Policy && s.Provenance == prefix.Provenance &&
            SecondCombatLessonPolicy.LearnedExtension(s,prefix) && s.InitialGas == prefix.InitialGas &&
            w.InitialProbabilitySeed == prefix.Whole!.InitialProbabilitySeed && w.InitialByteSeed == prefix.Whole.InitialByteSeed &&
            w.Casts.Count >= prefix.Whole.Casts.Count, "owner_prefix");
        for (int i = 0; i < prefix.Whole.Casts.Count; i++)
        {
            var before = prefix.Whole.Casts[i]; var retained = Copy(w.Casts[i]);
            Require(retained.Events.Count >= before.Events.Count && retained.Events.Take(before.Events.Count).SequenceEqual(before.Events) &&
                retained.Events.Skip(before.Events.Count).All(e => e.Kind == "FetterExpired"), "immutable_cast_event_prefix");
            retained.Events = Copy(before.Events);
            Require(Hash(retained) == Hash(before), "immutable_cast_prefix");
        }
        var first = w.Casts.Skip(prefix.Whole.Casts.Count).FirstOrDefault();
        Require(first is not null && first.Intent.RabbitTarget is not null && first.Intent.PositionRevision + 1 == c.PromotionRevision &&
            first.Intent.ExpectedRevision + 1 == c.Promotion.ActiveRevision + 1 && first.RabbitAdmissionActorRevision == c.Promotion.ActorRevision + 1,
            "promotion_admission");
        Require(OrdinaryGasRecoveryPolicy.RetainsPrefix(s.GasRecoveries,prefix.GasRecoveries,c.PrefixActor.Revision,c.PrefixPlayer.Revision,prefix.Revision,first.AcceptedMs),"gas_recovery_prefix");
        Require(OrdinaryEarlyGasRecoveryPolicy.RetainsPrefix(s.EarlyGasRecovery,prefix.EarlyGasRecovery,c.PrefixActor.Revision,c.PrefixPlayer.Revision,prefix.Revision,first.AcceptedMs),"early_gas_prefix");
        Require(OrdinaryDummyRenewalPolicy.RetainsTargetPrefix(s,prefix,c.PrefixActor.Revision,c.PrefixPlayer.Revision,first.AcceptedMs),"dummy_renewal_prefix");
        Require(Quest283SkillCompatibility.LatestQuestTime(c.PrefixPlayer) <= first.AcceptedMs, "quest_prefix_time");
        Quest283SkillCompatibility.RequireRetainedQuestPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,first.AcceptedMs);
        HeadgearFocus.HeadgearFocusHistory.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,first.AcceptedMs);
        OrdinaryStorage.OrdinaryBandageDiscardPolicy.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,c.PrefixPlayer.Revision);
        OrdinaryLoafDiscard.OrdinaryLoafDiscardPolicy.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,c.PrefixPlayer.Revision,first.AcceptedMs);
        OrdinaryStorage.OrdinaryBagEmptyMovePolicy.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,c.PrefixPlayer.Revision);
        OrdinarySparring.OrdinarySparringPolicy.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,first.AcceptedMs);
        OrdinaryRetaliation.OrdinaryRetaliationPrefix.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,first.AcceptedMs);
        OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.RequireRetained(p,c.PrefixPlayer,c.PrefixActor.Revision,first.AcceptedMs);
        OrdinaryBandageUse.OrdinaryBandageUsePolicy.RequireRetainedPrefix(p,c.PrefixPlayer,c.PrefixActor.Revision,first.AcceptedMs);
        var knownPlayerChanges = p.NoviceHunting!.Acceptances.Values.Concat(p.NoviceHunting.Completions.Values.Select(q => q.Revision))
            .Concat(p.NoviceHunting.Rabbits.Where(r => r.PickupRevision > 0).Select(r => r.PickupRevision))
            .Concat((p.OrdinaryGrowth?.Receipts ?? []).Select(g => checked(g.ExpectedPlayerRevision + 1)))
            .Concat((p.OrdinaryGrowth?.Receipts ?? []).Where(g => g.Timer.Completed).Select(g => g.Timer.CompletedPlayerRevision))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Select(r => checked(r.ExpectedPlayerRevision + 1)))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Where(r => r.Status != "pending").Select(r => r.TerminalPlayerRevision))
            .Concat((p.OrdinaryStorage?.Receipts ?? []).Select(r => checked(r.ExpectedPlayerRevision + 1)))
            .Concat(new[] { p.HeadgearUse is { } hat ? checked(hat.ExpectedPlayerRevision + 1) : 0,
                p.OrdinaryProgression is { } progression ? checked(progression.ExpectedPlayerRevision + 1) : 0,
                p.OrdinaryStorage?.AdoptionRevision ?? 0,
                s.SecondLesson is{} lesson?checked(lesson.Receipt.ExpectedPlayerRevision+1):0 });
        var knownActorChanges = (p.OrdinaryGrowth?.Receipts ?? []).Select(g => checked(g.ExpectedActorRevision + 1))
            .Concat((p.OrdinaryGrowth?.Receipts ?? []).Where(g => g.Timer.Completed).Select(g => g.Timer.CompletedActorRevision))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Select(r => checked(r.ExpectedActorRevision + 1)))
            .Concat((p.OrdinaryCrafting?.Receipts ?? []).Where(r => r.Status != "pending").Select(r => r.TerminalActorRevision))
            .Concat((p.OrdinaryStorage?.Receipts ?? []).Select(r => checked(r.ExpectedActorRevision + 1)))
            .Concat(new[] { p.HeadgearUse is { } headgear ? checked(headgear.ExpectedActorRevision + 1) : 0,
                p.OrdinaryProgression is { } profile ? checked(profile.ExpectedActorRevision + 1) : 0,
                s.SecondLesson is{} second?checked(second.Receipt.ExpectedActorRevision+1):0 });
        knownPlayerChanges = knownPlayerChanges.Concat(Quest283SkillCompatibility.Receipts(p).Select(q => q.PlayerRevision));
        knownActorChanges = knownActorChanges.Concat(Quest283SkillCompatibility.Receipts(p).Select(q => q.ActorRevision));
        Require(p.RestCreation==c.PrefixPlayer.RestCreation,"rest_creation_prefix");
        knownPlayerChanges=knownPlayerChanges.Concat(OrdinaryCrafting.OrdinaryCraftingRestHistory.PlayerChanges(p));
        knownActorChanges=knownActorChanges.Concat(OrdinaryCrafting.OrdinaryCraftingRestHistory.ActorChanges(p));
        knownPlayerChanges=knownPlayerChanges.Concat((p.HeadgearFocus?.Receipts??[]).Select(r=>r.PlayerRevisionAfter));
        knownActorChanges=knownActorChanges.Concat((p.HeadgearFocus?.Receipts??[]).Select(r=>r.ActorRevisionAfter));
        if(p.Ordinary35Upgrade is{} upgrade)
        {
            knownPlayerChanges=knownPlayerChanges.Append(checked(upgrade.ExpectedPlayerRevision+1));
            knownActorChanges=knownActorChanges.Append(checked(upgrade.ExpectedActorRevision+1));
        }
        knownActorChanges=knownActorChanges.Concat((a.CashHistory?.Receipts??[]).Select(x=>x.Change.ActorRevisionAfter));
        knownPlayerChanges=knownPlayerChanges.Concat((p.BandageDiscards?.Receipts??[]).Select(r=>checked(r.Command.ExpectedPlayerRevision+1)));
        knownActorChanges=knownActorChanges.Concat((p.BandageDiscards?.Receipts??[]).Select(r=>checked(r.Command.ExpectedActorRevision+1)));
        knownPlayerChanges=knownPlayerChanges.Concat((p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>new[]{checked(r.ExpectedPlayerRevision+1)}.Concat(r.Hits.Select(h=>checked(h.ExpectedPlayerRevision+1))).Concat((r.SkillTimeline?.Impacts??[]).Select(h=>checked(h.ExpectedPlayerRevision+1)))));
        knownActorChanges=knownActorChanges.Concat((p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>new[]{checked(r.ExpectedActorRevision+1)}.Concat(r.Hits.Select(h=>checked(h.ExpectedActorRevision+1))).Concat((r.SkillTimeline?.Impacts??[]).Select(h=>checked(h.ExpectedActorRevision+1)))));
        knownPlayerChanges=knownPlayerChanges.Concat((p.OrdinaryStorage?.EmptyMoves?.Receipts??[]).Select(r=>checked(r.Command.ExpectedPlayerRevision+1)));
        knownActorChanges=knownActorChanges.Concat((p.OrdinaryStorage?.EmptyMoves?.Receipts??[]).Select(r=>checked(r.Command.ExpectedActorRevision+1)));
        knownPlayerChanges=knownPlayerChanges.Concat((p.LoafDiscards?.Receipts??[]).Select(r=>checked(r.Command.ExpectedPlayerRevision+1)));
        knownActorChanges=knownActorChanges.Concat((p.LoafDiscards?.Receipts??[]).Select(r=>checked(r.Command.ExpectedActorRevision+1)));
        var usedPlayer = knownPlayerChanges.Where(r => r >= c.PromotionRevision).ToHashSet();
        var usedActor = knownActorChanges.Where(r => r > c.Promotion.ActorRevision).ToHashSet(); var usedActive = new HashSet<long>();
        foreach(var use in (p.BandageUses?.Receipts??[]).Where(x=>x.Command.ExpectedPlayerRevision+1>=c.PromotionRevision))
            Require(usedPlayer.Add(checked(use.Command.ExpectedPlayerRevision+1))&&usedActor.Add(checked(use.Command.ExpectedActorRevision+1)),"bandage_use_revision_collision");
        foreach(var health in OrdinarySparring.OrdinarySparringPolicy.Changes(p).Where(x=>x.Player>=c.PromotionRevision))
            Require(usedPlayer.Add(health.Player)&&usedActor.Add(health.Actor),"sparring_revision_collision");
        if(p.Ordinary36Upgrade is{} secondUpgrade)
            Require(usedPlayer.Add(checked(secondUpgrade.ExpectedPlayerRevision+1))&&usedActor.Add(checked(secondUpgrade.ExpectedActorRevision+1)),"ordinary36_revision_collision");
        if(p.OrdinaryPractice?.Grant is{} practiceGrant)
            Require(usedPlayer.Add(checked(practiceGrant.ExpectedPlayerRevision+1))&&usedActor.Add(checked(practiceGrant.ExpectedActorRevision+1)),"practice_grant_revision_collision");
        foreach(var impact in (p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>r.SkillTimeline?.Impacts??[]).Where(x=>x.SkillSource is not null))
            Require(usedActive.Add(checked(impact.SkillSource!.CombatRevisionBefore+1)),"practice_skill_active_collision");
        if(s.SecondLesson is{} added&&added.PrefixOwner.Revision>=c.Promotion.ActiveRevision)usedActive.Add(checked(added.PrefixOwner.Revision+1));
        if(s.Ordinary35Upgrade is{} upgraded&&upgraded.ExpectedCombatRevision>=c.Promotion.ActiveRevision)usedActive.Add(checked(upgraded.ExpectedCombatRevision+1));
        if(s.Ordinary36Upgrade is{} upgraded36&&upgraded36.ExpectedCombatRevision>=c.Promotion.ActiveRevision)Require(usedActive.Add(checked(upgraded36.ExpectedCombatRevision+1)),"ordinary36_active_collision");
        foreach(var renewal in OrdinaryDummyRenewalPolicy.Receipts(s).Skip(OrdinaryDummyRenewalPolicy.Count(prefix)))
            Require(usedPlayer.Add(checked(renewal.Intent.ExpectedPlayerRevision+1))&&usedActor.Add(checked(renewal.Intent.ExpectedActorRevision+1))&&usedActive.Add(checked(renewal.Intent.ExpectedCombatRevision+1)),"dummy_renewal_revision_collision");
        foreach(var recovery in OrdinaryGasRecoveryPolicy.Receipts(s.GasRecoveries).Skip(OrdinaryGasRecoveryPolicy.Receipts(prefix.GasRecoveries).Count))
            Require(usedPlayer.Add(checked(recovery.Intent.ExpectedPlayerRevision+1))&&usedActor.Add(checked(recovery.Intent.ExpectedActorRevision+1))&&usedActive.Add(checked(recovery.Intent.ExpectedCombatRevision+1)),"gas_recovery_revision_collision");
        if(prefix.EarlyGasRecovery is null&&s.EarlyGasRecovery is{} early)
            Require(usedPlayer.Add(checked(early.Intent.ExpectedPlayerRevision+1))&&usedActor.Add(checked(early.Intent.ExpectedActorRevision+1))&&usedActive.Add(checked(early.Intent.ExpectedCombatRevision+1)),"early_gas_revision_collision");
        var previousCast = prefix.Whole.Casts.LastOrDefault();
        foreach (var cast in w.Casts.Skip(prefix.Whole.Casts.Count))
        {
            var intent = cast.Intent;
            Require(intent is not null && intent.PositionRevision >= c.PrefixPlayer.Revision && intent.PositionRevision < p.Revision &&
                intent.ExpectedRevision >= c.Promotion.ActiveRevision && intent.ExpectedRevision < s.Revision &&
                usedPlayer.Add(checked(intent.PositionRevision + 1)) && usedActive.Add(checked(intent.ExpectedRevision + 1)) &&
                cast.Events is { Count: > 0 } && cast.Events[0].Revision == intent.ExpectedRevision + 1 &&
                (previousCast is null || previousCast.Status == "completed" && cast.AcceptedMs >= previousCast.CompletedMs &&
                    intent.ExpectedRevision >= previousCast.Events.Last(e => e.Kind == "Completed").Revision), "cast_admission_revision");
            previousCast = cast;
            if(intent.PracticeTarget is not null)
            {
                Require(cast.RabbitAdmissionActorRevision==0&&cast.PracticeAdmissionActorRevision>c.Promotion.ActorRevision&&cast.PracticeAdmissionActorRevision<=a.Revision&&usedActor.Add(cast.PracticeAdmissionActorRevision),"practice_skill_actor_cut");
                continue;
            }
            if (intent.RabbitTarget is null)
            {
                Require(cast.RabbitAdmissionActorRevision == 0, "practice_actor_field");
                if(cast.HeadgearFocus is{} focus)Require(focus.ActorRevision>=c.Promotion.ActorRevision&&focus.ActorRevision<a.Revision&&usedActor.Add(checked(focus.ActorRevision+1)),"practice_headgear_actor_cut");
                continue;
            }
            int localId = intent.RabbitTarget.LocalId;
            Require(intent.RabbitTarget == Reference(p, localId) && intent.TargetId == localId && intent.TargetGeneration == 1 &&
                intent.CastSequence > c.Promotion.FirstCastSequence && cast.RabbitAdmissionActorRevision > c.Promotion.ActorRevision &&
                cast.RabbitAdmissionActorRevision <= a.Revision && usedActor.Add(cast.RabbitAdmissionActorRevision) &&
                cast.AcceptedMs >= (c.PrefixPlayer.NoviceHunting!.Hits.LastOrDefault()?.UnixMs ?? p.CreatedUtc.ToUnixTimeMilliseconds()) &&
                cast.AcceptedMs <= TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() && HpAtRevision(p, localId, intent.PositionRevision) > 0 &&
                cast.Events[0].PlayerRevision == intent.PositionRevision + 1 &&
                intent.TargetRevision == 1 + c.Receipts.Count(r => r.Target.LocalId == localId && r.Revisions.PlayerAfter <= intent.PositionRevision) +
                    w.Casts.SelectMany(x => x.Events).Count(e => e.RabbitTarget?.LocalId == localId && e.Kind == "FetterExpired" && e.PlayerRevision <= intent.PositionRevision && e.Revision <= intent.ExpectedRevision) &&
                AdventureNavigation.Distance(AdventureNavigation.Project(cast.CasterPosition), AdventureNavigation.Project(NoviceContacts.RabbitPosition(localId))) <= 1.5,
                "cast_target");
            foreach (var slot in cast.Slots)
            {
                var matches = c.Receipts.Where(r => r.Source?.Cast.CastId == cast.CastId && r.Source.Slot == slot.Slot).ToArray();
                Require(slot.Status == "resolved" ? matches.Length == 1 : matches.Length == 0, "slot_receipt_bijection");
            }
        }
        foreach (var receipt in c.Receipts)
        {
            var v = receipt.Revisions;
            Require(v.ActorAfter <= a.Revision && v.ActiveAfter <= s.Revision && usedPlayer.Add(v.PlayerAfter) && usedActor.Add(v.ActorAfter), "owner_revision_fence");
            if (receipt.Source is not { } source)
            {
                Require(!w.Casts.Any(x => x.Intent.ExpectedRevision + 1 <= v.ActiveBefore &&
                    (x.Status == "pending" || x.Events.Last(e => e.Kind == "Completed").Revision > v.ActiveBefore ||
                        x.CompletedMs > receipt.UnixMs)), "basic_pending_cast");
                continue;
            }
            Require(usedActive.Add(v.ActiveAfter), "active_revision_collision");
            var cast = w.Casts.SingleOrDefault(x => x.CastId == source.Cast.CastId);
            var slot = cast?.Slots.SingleOrDefault(x => x.Slot == source.Slot);
            Require(cast is not null && slot is not null && cast.Intent.RabbitTarget == Reference(p, receipt.Target.LocalId) &&
                cast.Intent.CastSequence == source.Cast.Sequence && cast.AcceptedMs == source.Cast.AcceptedMs &&
                cast.Intent.PositionRevision + 1 == source.Cast.AdmissionPlayerRevision && cast.Intent.ExpectedRevision + 1 == source.Cast.AdmissionActiveRevision &&
                cast.RabbitAdmissionActorRevision == source.Cast.AdmissionActorRevision && slot.Status == "resolved" &&
                slot.RequestedSkill == (source.Slot == 1 ? cast.Intent.SkillId : PlayableSkillRegistry.Child(cast.Intent.SkillId)) && slot.DueMs == source.DueMs && slot.ResolvedMs == receipt.UnixMs &&
                slot.StageSkill == source.Row.SkillId && slot.DispatchLevel == cast.Intent.SkillLevel && slot.Source == source.Row && slot.Sub == source.Selection && slot.Impact == source.Impact &&
                receipt.HeadgearFocus==cast.HeadgearFocus &&
                cast.Events.Any(e => e.StageSlot == source.Slot && e.Kind is "Damage" or "Miss") &&
                cast.Events.Where(e => e.StageSlot == source.Slot && e.Kind != "FetterExpired").All(e => e.Revision == v.ActiveAfter &&
                    e.PlayerRevision == v.PlayerAfter && e.ServerTimeMs == receipt.UnixMs) &&
                HpAtRevision(p, receipt.Target.LocalId, v.PlayerBefore) == receipt.HpBefore && HpAtRevision(p, receipt.Target.LocalId, v.PlayerAfter) == receipt.HpAfter,
                "retained_cast_slot");
        }
    }
}
