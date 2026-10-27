using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal static class FactionTravelEnvelope
{
    internal static bool IsRequest(ushort op) => op is FactionTravelOp.StateRequest or FactionTravelOp.Open or FactionTravelOp.Commit or FactionTravelOp.Ready;
    internal static bool Hex(string? value, int length) => value is not null && value.Length == length && value.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    private static bool Shape(JsonElement state) => AdventureEnvelope.Object(state,
        "characterId", "generation", "playerRevision", "actorRevision", "enabled", "saved", "policy", "phase", "code", "gsMap", "clientMap",
        "profileId", "profileRevision", "profileSemanticSha256", "navigationSha256", "mapEpoch", "movementSession", "mapLoadToken",
        "away", "recoveryReturnAllowed", "journeyId", "lastOperationId", "lastReceiptSha256", "queriedOperationId", "queriedOperationCommitted",
        "queriedOperationAction", "queriedReceiptSha256", "menu") &&
        (state.GetProperty("menu").ValueKind == JsonValueKind.Null || AdventureEnvelope.Object(state.GetProperty("menu"), "token", "npcKey", "action", "expiresUnixMs"));
    internal static bool TryReply(Packet packet, out FactionTravelReply reply)
    {
        reply = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (packet.Opcode != FactionTravelOp.Reply || !AdventureEnvelope.Object(root, "version", "requestId", "requestOpcode", "accepted", "saved", "wasReplay", "code", "state")) return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null && !Shape(state)) return false;
            var parsed = packet.Json<FactionTravelReply>();
            if (parsed.Version != 1 || !Hex(parsed.RequestId, 32) || !IsRequest(parsed.RequestOpcode) || parsed.Code is null ||
                parsed.State is { } s && !StateValid(s) || parsed.Accepted && (parsed.State is null || parsed.RequestOpcode != FactionTravelOp.StateRequest && (!parsed.Saved || !parsed.State.Saved))) return false;
            reply = parsed; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    internal static bool TryChanged(Packet packet, out FactionTravelState state)
    {
        state = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (packet.Opcode != FactionTravelOp.Changed || !AdventureEnvelope.Object(root, "version", "requestId", "state") || !Shape(root.GetProperty("state"))) return false;
            var parsed = packet.Json<FactionTravelChanged>();
            if (parsed.Version != 1 || parsed.RequestId != "" || !StateValid(parsed.State)) return false;
            state = parsed.State; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    internal static bool StateValid(FactionTravelState s)
    {
        if (s.CharacterId == 0 || s.Generation < 1 || s.PlayerRevision is < 1 or > 1_000_000_000 || s.ActorRevision < 1 ||
            s.Policy != FactionTravelContract.Policy || s.Code is null || s.Phase is not ("disabled" or "loading" or "ready" or "reconnect") ||
            s.Enabled == (s.Phase == "disabled") || !AdventureMapProfiles.Matches(s.GsMap, s.ClientMap, s.ProfileId, s.ProfileRevision, s.NavigationSha256) ||
            s.ProfileSemanticSha256 != (s.GsMap == 100 ? FactionTravelContract.QuanzhouSemanticSha256 : s.GsMap == 105 ? LegacyCombatNavigationSnapshot.SemanticForNavigationIdentity(s.NavigationSha256) : FactionTravelContract.ShaolinSemanticSha256) ||
            !Hex(s.MovementSession, 32) || s.MapEpoch != (s.LastReceiptSha256 == "" ? "initial" : s.LastReceiptSha256) ||
            s.MapLoadToken != "" && !Hex(s.MapLoadToken, 64) || s.Phase == "loading" && !Hex(s.MapLoadToken, 64) ||
            s.JourneyId != "" && !Hex(s.JourneyId, 32) || s.LastOperationId != "" && !Hex(s.LastOperationId, 32) ||
            s.LastReceiptSha256 != "" && !Hex(s.LastReceiptSha256, 64) || s.QueriedOperationId != "" && !Hex(s.QueriedOperationId, 32) ||
            s.Away != (s.GsMap == 204) || s.Away && (!Hex(s.JourneyId, 32) || !Hex(s.LastOperationId, 32) || !Hex(s.LastReceiptSha256, 64)) ||
            s.RecoveryReturnAllowed && (!s.Enabled || !s.Away || s.Phase != "loading" || !s.Saved) ||
            s.QueriedOperationCommitted && (!Hex(s.QueriedOperationId, 32) || !Hex(s.QueriedReceiptSha256, 64) || s.QueriedOperationAction is not (FactionTravelContract.Depart or FactionTravelContract.Return)) ||
            !s.QueriedOperationCommitted && (s.QueriedOperationAction != "" || s.QueriedReceiptSha256 != "")) return false;
        if (s.Menu is { } menu && (!s.Enabled || s.Phase != "ready" || !Hex(menu.Token, 64) || menu.ExpiresUnixMs <= 0 ||
            (s.GsMap, menu.NpcKey, menu.Action) is not ((100, FactionTravelContract.Guide, FactionTravelContract.Depart) or (204, FactionTravelContract.JingYuan, FactionTravelContract.Return)))) return false;
        return true;
    }
    internal static bool Matches(FactionTravelState state, AdventureMovementState movement) => state.CharacterId == movement.CharacterId &&
        state.Generation == movement.CharacterGeneration && state.MovementSession == movement.Session && state.GsMap == movement.GsMap &&
        state.ClientMap == movement.ClientMap && state.ProfileId == movement.PolicyId && state.ProfileRevision == movement.PolicyVersion && state.NavigationSha256 == movement.NavigationSha256;
}
