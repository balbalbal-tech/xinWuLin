namespace Jianxia2.Shared.ConfiguredWorld;

// Explicit NEW launch choice. Default remains native-only; this option is NOT production/engine acceptance.
public enum NewConfiguredWorldNavigationUse { NativeOnly=0, IsolatedMap168PointRoadTest=1, IsolatedMap168And170PointRoadTest=2 }
public static class NewConfiguredWorldNavigationUseParser
{
    public const string Option="--configured-world-navigation";
    public const string Native="native-only";
    public const string RoadTest="NEW-map168-point-agent-isolated-test-v1";
    public const string Road168And170Test="NEW-map168-map170-point-agent-isolated-test-v1";
    public static bool AllowsRoadMap(NewConfiguredWorldNavigationUse use,uint map)=>use switch
    {NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest=>map==168,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest=>map is 168 or 170,_=>false};
    public static IReadOnlyList<uint> RequiredRoadMapIds(NewConfiguredWorldNavigationUse use)=>use switch
    {NewConfiguredWorldNavigationUse.NativeOnly=>Array.Empty<uint>(),NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest=>Array.AsReadOnly(new uint[]{168}),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest=>Array.AsReadOnly(new uint[]{168,170}),_=>throw new InvalidDataException("configured_world_navigation_use")};
    public static NewConfiguredWorldNavigationUse Parse(string? value)=>value switch
    {
        null or Native=>NewConfiguredWorldNavigationUse.NativeOnly,
        RoadTest=>NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest,
        Road168And170Test=>NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,
        _=>throw new InvalidDataException("configured_world_explicit_navigation_choice")
    };
}
public readonly record struct NewConfiguredWorldPathPoint(double X,double Y,double Z);
