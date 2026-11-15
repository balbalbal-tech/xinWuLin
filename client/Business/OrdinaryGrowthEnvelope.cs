using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Separate ordinary-player wire boundary. Never accepts isolated-QA aliases.
internal static class OrdinaryGrowthEnvelope
{
    internal static bool TryReply(Packet packet, out OrdinaryGrowthReply reply)
    {
        reply = null!;
        try
        {
            using var document = JsonDocument.Parse(packet.Payload); var root = document.RootElement;
            if (!AdventureEnvelope.Object(root, "version", "requestId", "requestOpcode", "accepted", "saved", "wasReplay", "code", "state")) return false;
            var wireState = root.GetProperty("state");
            if (wireState.ValueKind != JsonValueKind.Null && !AdventureEnvelope.Object(wireState,
                "characterId", "generation", "actorRevision", "playerRevision", "level", "experience", "potential", "nextCost", "canUpgrade", "code", "pendingTimer", "timerDueUnixMs")) return false;
            var parsed = packet.Json<OrdinaryGrowthReply>();
            if (parsed.Version is not (1 or 2) || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 ||
                parsed.RequestOpcode is not (OrdinaryGrowthOp.StateRequest or OrdinaryGrowthOp.Upgrade or OrdinaryGrowthOp.Changed) ||
                parsed.Accepted && parsed.State is null) return false;
            if (packet.Opcode == OrdinaryGrowthOp.Changed && (parsed.RequestOpcode != OrdinaryGrowthOp.Changed || parsed.RequestId.Length != 0 || parsed.WasReplay || parsed.State is null)) return false;
            if (packet.Opcode == OrdinaryGrowthOp.Reply && (parsed.RequestOpcode == OrdinaryGrowthOp.Changed || parsed.RequestId.Length == 0)) return false;
            if (parsed.State is { } state && !Valid(state, OrdinaryGrowthWire.MaximumLevel(parsed.Version))) return false;
            reply = parsed; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    internal static bool Valid(OrdinaryGrowthState state, int maximumLevel = OrdinaryGrowthWire.LegacyMaximumLevel) => state.CharacterId > 0 && state.Generation > 0 && state.ActorRevision >= 0 && state.PlayerRevision > 0 &&
        state.Level >= 1 && (maximumLevel == OrdinaryGrowthWire.LegacyMaximumLevel || state.Level <= maximumLevel) && state.Experience >= 0 && state.Potential >= 0 && state.Code is { Length: <= 256 } &&
        (state.Level < maximumLevel ? state.NextCost is > 0 : state.NextCost is null) &&
        (!state.CanUpgrade || !state.PendingTimer && state.Level < maximumLevel && state.NextCost is > 0 && state.Experience >= state.NextCost.Value) &&
        (state.PendingTimer ? state.TimerDueUnixMs > 0 && !state.CanUpgrade : state.TimerDueUnixMs >= 0);
}
