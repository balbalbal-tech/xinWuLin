namespace Jianxia2.Shared.ConfiguredWorld;

// Explicit NEW launch choice. Default remains native-only; this option is NOT production/engine acceptance.
public enum NewConfiguredWorldNavigationUse { NativeOnly=0, IsolatedMap168PointRoadTest=1 }
public static class NewConfiguredWorldNavigationUseParser
{
    public const string Option="--configured-world-navigation";
    public const string Native="native-only";
    public const string RoadTest="NEW-map168-point-agent-isolated-test-v1";
    public static NewConfiguredWorldNavigationUse Parse(string? value)=>value switch
    {
        null or Native=>NewConfiguredWorldNavigationUse.NativeOnly,
        RoadTest=>NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest,
        _=>throw new InvalidDataException("configured_world_explicit_navigation_choice")
    };
}
public readonly record struct NewConfiguredWorldPathPoint(double X,double Y,double Z);
