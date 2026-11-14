namespace Jianxia2.Client.UI;
// NEW snapshot metadata filter only. These labels are not travel permission.
public enum WorldMapPortalDirectoryState { All, MarkedAvailable, MarkedRestricted, Unknown }
public static class WorldMapPortalDirectoryStateFilter
{
 public static bool Matches(WorldMapCatalogPortal portal,WorldMapPortalDirectoryState filter)=>filter switch
 {
  WorldMapPortalDirectoryState.All=>true,
  WorldMapPortalDirectoryState.MarkedAvailable=>portal.AvailabilityKnown&&portal.Available,
  WorldMapPortalDirectoryState.MarkedRestricted=>portal.AvailabilityKnown&&!portal.Available,
  WorldMapPortalDirectoryState.Unknown=>!portal.AvailabilityKnown,
  _=>false
 };
}
