using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Closed-world decoder for the separately owned 283 projection. It neither
// evaluates source scripts nor extends StarterStory's finite task catalogue.
internal static class Quest283Envelope
{
    // Local strict numeric types; do not change legacy Web wire behavior.
    private static readonly JsonSerializerOptions StrictJson = new(WireJson.Options)
    { NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict };
    internal static readonly string[] AcceptDialogue = [
        "<color=green>野叟<color>：决定好了么？",
        "<color=green>PlayerName<color>：恩，我决定加入少林！",
        "<color=green>野叟<color>：好，难得你有此雄心大志。就祝你在江湖一路顺风了！"
    ];
    internal static bool FatalCode(string code) => code is "quest283_cold_reload_required" or "business_cold_reload_required" or "cold_reload_required";
    internal static bool OwnerLostCode(string code) => code is "authentication_required" or "character_required" or "session_expired_or_revoked" or "not_selected";
    internal static bool IsRequest(ushort op) => op is Quest283Op.StateRequest or Quest283Op.Open or Quest283Op.Commit;
    private static bool Hex(string? value, int length) => FactionTravelEnvelope.Hex(value, length);
    private static bool Code(string? value) => value is { Length: <= 256 };
    private static bool Shape(JsonElement state) => AdventureEnvelope.Object(state,
        "policy", "sourcePrizeSha256", "questId", "enabled", "saved", "characterId", "generation", "actorRevision", "playerRevision",
        "positionRevision", "gsMap", "clientMap", "movementSession", "mapEpoch", "phase", "code", "experience", "sect", "task",
        "acceptanceOperationId", "acceptanceReceiptSha256", "completionOperationId", "completionReceiptSha256", "completionExperience", "menu") &&
        AdventureEnvelope.Object(state.GetProperty("task"), "taskId", "name", "fromNpcKey", "toNpcKey", "accepted", "completed",
            "objectiveMet", "canAccept", "canFinish", "acceptCode", "finishCode", "acceptDialogue", "finishDialogue") &&
        (state.GetProperty("menu").ValueKind == JsonValueKind.Null || AdventureEnvelope.Object(state.GetProperty("menu"),
            "token", "npcKey", "npcName", "sourceSpawnId", "sourceEntryId", "action", "actorRevision", "playerRevision", "positionRevision", "expiresUnixMs"));
    internal static bool TryReply(Packet packet, out Quest283Reply reply)
    {
        reply = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (packet.Opcode != Quest283Op.Reply || !AdventureEnvelope.Object(root, "version", "requestId", "requestOpcode", "accepted", "saved", "wasReplay", "code", "operationId", "state")) return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null && !Shape(state)) return false;
            var parsed = JsonSerializer.Deserialize<Quest283Reply>(packet.Payload, StrictJson) ?? throw new JsonException("quest283_null_reply");
            if (parsed.Version != 1 || !Hex(parsed.RequestId, 32) || !IsRequest(parsed.RequestOpcode) || !Code(parsed.Code) || parsed.Accepted && FatalCode(parsed.Code) ||
                OwnerLostCode(parsed.Code) && (parsed.Accepted || parsed.State is not null || parsed.WasReplay) ||
                parsed.State is { } s && (!StateValid(s) || parsed.Saved != s.Saved) ||
                (parsed.RequestOpcode == Quest283Op.Commit ? !Hex(parsed.OperationId, 32) : parsed.OperationId != "") ||
                parsed.WasReplay && (parsed.RequestOpcode != Quest283Op.Commit || !parsed.Accepted) ||
                parsed.Accepted && (parsed.State is null || parsed.RequestOpcode != Quest283Op.StateRequest && (!parsed.Saved || !parsed.State.Enabled)) ||
                parsed.State?.Menu is not null && (!parsed.Accepted || parsed.RequestOpcode != Quest283Op.Open) ||
                parsed.Accepted && parsed.RequestOpcode == Quest283Op.Open && parsed.State?.Menu is null) return false;
            reply = parsed; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    internal static bool TryChanged(Packet packet, out Quest283State state)
    {
        state = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (packet.Opcode != Quest283Op.Changed || !AdventureEnvelope.Object(root, "version", "requestId", "state") || !Shape(root.GetProperty("state"))) return false;
            var parsed = JsonSerializer.Deserialize<Quest283Changed>(packet.Payload, StrictJson) ?? throw new JsonException("quest283_null_changed");
            if (parsed.Version != 1 || parsed.RequestId != "" || !StateValid(parsed.State) || parsed.State.Menu is not null) return false;
            state = parsed.State; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    internal static bool StateValid(Quest283State s)
    {
        if (s is null || s.Policy != Quest283Contract.Policy || s.SourcePrizeSha256 != Quest283Contract.SourcePrizeSha256 ||
            s.QuestId != 283 || s.CharacterId == 0 || s.Generation < 1 || s.ActorRevision < 1 || s.PlayerRevision is < 1 or > 1_000_000_000 ||
            s.PositionRevision < 1 || AdventureMapProfiles.Find(s.GsMap, s.ClientMap) is null || !Hex(s.MovementSession, 32) ||
            s.MapEpoch != "initial" && !Hex(s.MapEpoch, 64) || !Code(s.Code) || s.Phase is not ("unaccepted" or "accepted" or "completed") ||
            s.Experience is < 0 or > 2_000_000_000 || s.Sect is not (0 or 1) || s.CompletionExperience is < 0 or > 500 || s.Task is not { } t ||
            t.TaskId != 283 || t.Name != Quest283Contract.TaskName || t.FromNpcKey != Quest283Contract.Yesou || t.ToNpcKey != Quest283Contract.XuanCi ||
            t.Accepted != (s.Phase == "accepted") || t.Completed != (s.Phase == "completed") ||
            t.CanAccept && (!s.Enabled || s.Phase != "unaccepted") || t.CanFinish && (!s.Enabled || s.Phase != "accepted" || !t.ObjectiveMet) ||
            !Code(t.AcceptCode) || !Code(t.FinishCode) || t.AcceptDialogue is null || !t.AcceptDialogue.SequenceEqual(AcceptDialogue) ||
            t.FinishDialogue is not { Count: 0 }) return false;
        if (s.Phase == "unaccepted")
        {
            if (s.AcceptanceOperationId != "" || s.AcceptanceReceiptSha256 != "" || s.CompletionOperationId != "" || s.CompletionReceiptSha256 != "" || s.CompletionExperience != 0 || s.Enabled && s.Sect != 0 || t.ObjectiveMet) return false;
        }
        else
        {
            if (!Hex(s.AcceptanceOperationId, 32) || !Hex(s.AcceptanceReceiptSha256, 64)) return false;
            if (s.Phase == "accepted")
            { if (s.CompletionOperationId != "" || s.CompletionReceiptSha256 != "" || s.CompletionExperience != 0 || s.Sect != 0) return false; }
            else if (!Hex(s.CompletionOperationId, 32) || !Hex(s.CompletionReceiptSha256, 64) || s.CompletionOperationId == s.AcceptanceOperationId || s.CompletionReceiptSha256 == s.AcceptanceReceiptSha256 || s.Sect != 1 || !t.ObjectiveMet) return false;
        }
        return s.Menu is not { } m || s.Enabled && s.Saved && Hex(m.Token, 64) && m.ExpiresUnixMs > 0 &&
            m.ActorRevision == s.ActorRevision && m.PlayerRevision == s.PlayerRevision && m.PositionRevision == s.PositionRevision &&
            (m.Action == Quest283Contract.Accept ? s.Task.CanAccept : m.Action == Quest283Contract.Finish && s.Task.CanFinish) &&
            (s.GsMap, m.NpcKey, m.NpcName, m.SourceSpawnId, m.SourceEntryId, m.Action) is
                (100, Quest283Contract.Yesou, "野叟", 24849, 1116, Quest283Contract.Accept) or
                (204, Quest283Contract.XuanCi, "玄慈", 15280, 1252, Quest283Contract.Finish);
    }
    internal static bool Matches(Quest283State state, AdventureMovementState movement, string mapEpoch) =>
        state.CharacterId == movement.CharacterId && state.Generation == movement.CharacterGeneration &&
        state.MovementSession == movement.Session && state.MapEpoch == mapEpoch &&
        state.GsMap == movement.GsMap && state.ClientMap == movement.ClientMap;
    internal static bool NpcContact(AdventureWorldState? world, AdventureMovementState? movement, string key)
    {
        if (world is not { Saved: true, Self.Hp: > 0, Movement: { Saved: true, Moving: false } observed } ||
            movement is not { Saved: true, Moving: false } || world.CharacterId != movement.CharacterId ||
            world.CharacterGeneration != movement.CharacterGeneration || world.Self.CharacterId != movement.CharacterId ||
            world.Self.CharacterGeneration != movement.CharacterGeneration || !AdventureMapProfiles.Matches(world, movement) ||
            observed.CharacterId != movement.CharacterId || observed.CharacterGeneration != movement.CharacterGeneration ||
            !AdventureMapProfiles.Same(observed, movement) || !movement.Position.IsFinite ||
            observed.Session != movement.Session || observed.PositionRevision != movement.PositionRevision ||
            observed.LastSequence != movement.LastSequence || observed.Position != movement.Position ||
            key is not (Quest283Contract.Yesou or Quest283Contract.XuanCi)) return false;
        var matching = world.Npcs.Where(n => n.Key == key).ToArray();
        if (matching.Length != 1) return false;
        var npc = matching[0];
        if (npc is not { CanContact: true, InteractionImplemented: true } || Vec3.Distance(npc.Position, movement.Position) > 1.0001f) return false;
        return key == Quest283Contract.Yesou ? movement.GsMap == 100 && AdventureNpcAssets.NpcValid(npc, 100) :
            movement.GsMap == 204 && npc.Name == "玄慈" && npc.ModelResource == "npc_10018" && npc.HeadingDegrees == 180 &&
            npc.Position == new Vec3(102.88800048828125f, 0, 70.89469909667969f);
    }
}
