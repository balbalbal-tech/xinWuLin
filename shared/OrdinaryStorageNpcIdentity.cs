namespace Jianxia2.Shared;

// NEW bounded service identity, not an original GS spawn/template mapping.
// Display evidence: pinned Unity export, explicitly named north24852/2319 and east24866/1445.
// GS100 npc_search hints are locators only; use the exact display anchors.
public static class OrdinaryStorageNpcIdentity
{
    public const string WestKey = "storage", NorthKey = "storage-north", EastKey = "storage-east";
    public const string NorthName = "物品保管人（北）", Model = "npc_10076";
    public const uint NorthSpawnId = 24852, NorthEntryId = 2319;
    public const int GsHintX = 1518, GsHintY = 2869, MaximumVisibleNpcs = 17;
    public const string EastName = "物品保管人（东）";
    public const uint EastSpawnId = 24866, EastEntryId = 1445;
    public const int EastGsHintX = 1554, EastGsHintY = 3075;
    public static readonly Vec3 EastPosition = new(108.71700286865234f, 0, 36.324798583984375f);
    public const float Heading = 180;
    public static readonly Vec3 NorthPosition = new(98.1864013671875f, 0, 69.3291015625f);
    public static bool IsKeeperKey(string key) => key is WestKey or NorthKey or EastKey;
    public static bool IsEastDisplay(AdventureVisibleNpc npc) => npc.Key == EastKey &&
        npc.Name == EastName && npc.ModelResource == Model && npc.Position == EastPosition && npc.HeadingDegrees == Heading;
    public static bool IsNorthDisplay(AdventureVisibleNpc npc) => npc.Key == NorthKey &&
        npc.Name == NorthName && npc.ModelResource == Model && npc.Position == NorthPosition && npc.HeadingDegrees == Heading;
}
