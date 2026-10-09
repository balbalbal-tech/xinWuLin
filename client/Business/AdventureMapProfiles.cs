using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW GS/Q16 -> original-client presentation bindings. These are not
// recovered original GS coordinate transforms or authorization to change maps.
internal sealed record AdventureMapProfile(int GsMap, int ClientMap, string Name, string Policy,
    int Version, string NavigationHash, string MapPath, double AnchorX, double AnchorZ, int AnchorGsX, int AnchorGsY);

internal static class AdventureMapProfiles
{
    internal static readonly AdventureMapProfile Quanzhou = new(100, 10025, "泉州",
        "new-quanzhou-gs100-unity10025-v1", 1, "ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293",
        "res://assets/maps/10025_quanzhou/map.json", 125.55599975585938, 52.40060043334961, 1607, 2970);
    internal static readonly AdventureMapProfile Shaolin = new(204, 10007, "少林",
        "new-shaolin-gs204-unity10007-v1", 1, "f55e803a812f1482dfdb624461bbac72542724b37661b5af85592751c5a5a0be",
        "res://assets/maps/10007_shaolin/map.json", 102.88800048828125, 70.89469909667969, 1599, 3182);
    internal static AdventureMapProfile? Find(int gsMap, int clientMap) => (gsMap, clientMap) switch
    { (100, 10025) => Quanzhou, (204, 10007) => Shaolin, _ => null };
    internal static bool Matches(int gsMap, int clientMap, string policy, int version, string navigation) =>
        Find(gsMap, clientMap) is { } profile && profile.Policy == policy && profile.Version == version && profile.NavigationHash == navigation;
    internal static bool Same(AdventureMovementState a, AdventureMovementState b) => a.GsMap == b.GsMap && a.ClientMap == b.ClientMap &&
        a.PolicyId == b.PolicyId && a.PolicyVersion == b.PolicyVersion && a.NavigationSha256 == b.NavigationSha256;
    internal static bool Matches(AdventureWorldState world, AdventureMovementState movement) =>
        world.GsMap == movement.GsMap && world.ClientMap == movement.ClientMap && world.PolicyId == movement.PolicyId &&
        world.PolicyVersion == movement.PolicyVersion && world.NavigationSha256 == movement.NavigationSha256;
    internal static bool ProjectedPosition(AdventureMovementState state)
    {
        if (Find(state.GsMap, state.ClientMap) is not { } map) return false;
        double x = map.AnchorX + .32 * (state.XQ16 / 65536d - map.AnchorGsX);
        double z = map.AnchorZ - .16 * (state.YQ16 / 65536d - map.AnchorGsY);
        return Math.Abs(state.Position.X - x) < .0001 && Math.Abs(state.Position.Z - z) < .0001 && state.Position.Y == 0 &&
            state.Destination.Y == 0 && (state.Moving || state.Destination == state.Position);
    }
}
