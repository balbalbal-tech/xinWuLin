namespace Jianxia2.Shared;

// NEW bounded service identity, not an original GS spawn/template mapping.
// Display evidence: pinned Unity export, explicitly named north keeper24852/2319.
// GS100 npc_search north1518,2869 is only a locator; use this display anchor.
public static class OrdinaryStorageNpcIdentity
{
    public const string WestKey = "storage", NorthKey = "storage-north";
    public const string NorthName = "物品保管人（北）", Model = "npc_10076";
    public const uint NorthSpawnId = 24852, NorthEntryId = 2319;
    public const int GsHintX = 1518, GsHintY = 2869, MaximumVisibleNpcs = 16;
    public const float Heading = 180;
    public static readonly Vec3 NorthPosition = new(98.1864013671875f, 0, 69.3291015625f);
    public static bool IsKeeperKey(string key) => key is WestKey or NorthKey;
    public static bool IsNorthDisplay(AdventureVisibleNpc npc) => npc.Key == NorthKey &&
        npc.Name == NorthName && npc.ModelResource == Model && npc.Position == NorthPosition && npc.HeadingDegrees == Heading;
}
