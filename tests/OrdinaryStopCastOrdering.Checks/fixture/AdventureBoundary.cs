using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class AdventureEnvelope
{
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
    private static bool Vector(JsonElement value) => Object(value, "x", "y", "z") &&
        value.EnumerateObject().All(p => p.Value.TryGetSingle(out float number) && float.IsFinite(number));
    internal static bool TryMovement(Packet packet, out AdventureMovementReply reply)
    {
        reply = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload);
            var root = doc.RootElement;
            if (!Object(root, "version", "requestId", "requestOpcode", "accepted", "code", "state")) return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null && (!Object(state,
                "characterId", "characterGeneration", "positionRevision", "session", "lastSequence", "policyId", "policyVersion", "navigationSha256",
                "gsMap", "clientMap", "xQ16", "yQ16", "position", "destination", "moving", "saved", "speed", "code") ||
                !Vector(state.GetProperty("position")) || !Vector(state.GetProperty("destination")))) return false;
            var parsed = packet.Json<AdventureMovementReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.Code is null || parsed.RequestOpcode is not
                (AdventureMovementOp.StateRequest or AdventureMovementOp.Move or AdventureMovementOp.Stop or AdventureMovementOp.Changed)) return false;
            if (parsed.State is { } s && !StateValid(s)) return false;
            reply = parsed; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    private static bool Hash(string? hash) => hash is { Length: 64 } && hash.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    internal const string CreationPolicy = "new-quanzhou-player-onboarding-v1";
    internal const string FemaleCreationPolicy = "new-quanzhou-female-onboarding-v2";
    internal static bool AppearanceValid(uint appearance, string gender) => (appearance, gender) is (1011, "male") or (10212, "female");
    private static bool PlayerPolicyValid(AdventurePlayerSummary player) =>
        (player.AppearanceId,player.Gender,player.PolicyId,player.PolicyVersion) is (1011,"male",CreationPolicy,1) or (10212,"female",FemaleCreationPolicy,2);
    internal static bool PlayerValid(AdventurePlayerSummary? player) => player is not null && player.CharacterId != 0 && player.CharacterGeneration > 0 &&
        player.Revision is >= 1 and <= 1_000_000_000 && AppearanceValid(player.AppearanceId,player.Gender) && player.Sect >= 0 && player.Route >= 0 &&
        player.Hp >= 0 && player.MaxHp > 0 && player.Hp <= player.MaxHp && player.Experience >= 0 && PlayerPolicyValid(player) && Hash(player.PolicySha256);
    internal const string MovementPolicy = "new-quanzhou-gs100-unity10025-v1";
    internal const string NavigationHash = "ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293";
    internal static bool StateValid(AdventureMovementState state)
    {
        if (state.CharacterId == 0 || state.CharacterGeneration <= 0 || state.PositionRevision < 1 || state.PositionRevision > 1_000_000_000 ||
            state.Session is not { Length: 32 } || !state.Session.All(char.IsAsciiHexDigit) || state.LastSequence < 0 || state.LastSequence == long.MaxValue ||
            !AdventureMapProfiles.Matches(state.GsMap, state.ClientMap, state.PolicyId, state.PolicyVersion, state.NavigationSha256) || state.Code is null || !state.Position.IsFinite || !state.Destination.IsFinite ||
            state.XQ16 is < 65536 or > 6553600000 || state.YQ16 is < 65536 or > 6553600000 ||
            state.Speed != 4 || state.Moving && !state.Saved) return false;
        return AdventureMapProfiles.ProjectedPosition(state);
    }

}
