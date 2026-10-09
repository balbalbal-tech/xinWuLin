using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.FactionTravel;

// Presence only. Original GS identity is proved by the retained maps_s.pak
// section2 record0 at member44bceec6/offset2112 and its greeting-only script.
// Original client spawn15285 supplies the visual placement. Its NEW profile
// inverse is not a recovered conversion of original GS raw (49358,100913).
internal static class XuanmingPresence
{
    internal const string Key = "xuan-ming";
    internal const uint SourceSpawnId = 15285, SourceEntryId = 1240, SourceModelId = 4082;
    internal const string OriginalGsTemplate = "少林首座";
    internal const string OriginalGsScript = @"\script\中原一区\少林\npc\玄明.lua";
    internal const int OriginalGsRawX = 49358, OriginalGsRawY = 100913;
    internal const uint OriginalGsRegionMemberId = 0x44bceec6;
    internal const int OriginalGsRecordOffset = 2112;
    // NEW Shaolin profile inverse of the original client point, rounded to Q16;
    // documentation/test witness only. It cannot create contact or task authority.
    internal const long NewProfileXQ16 = 101070930, NewProfileYQ16 = 206649261;
    internal static AdventureVisibleNpc Visible { get; } = new(Key, "玄明", "npc_10052",
        new(84.71839904785156f, 0, 75.4999008178711f), 180, false, false);
}
