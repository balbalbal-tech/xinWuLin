using Jianxia2.Server.GS.Maps;
namespace Jianxia2.Server.GS.RegionTopology;

// Managed identity binding for the already recovered, nonwrapping native
// coordinate subset. Not a native allocation, terrain availability or AOI claim.
public sealed record Recovered_NativeRegionLocation(object World, object RegionArray,
    object Region, int RegionArrayIndex, uint PackedRegionIdentity,
    int CellX, int CellY, int OffsetXQ10, int OffsetYQ10)
{
    public long NativeRegionArrayByteOffset => (long)RegionArrayIndex*0x1f88;

    public static Recovered_NativeRegionLocation? Resolve(
        Recovered_RectangularRegionTopology topology, object actualWorld, int nativeX, int nativeY)
    {
        ArgumentNullException.ThrowIfNull(topology);
        // Validate owner even for an out-of-map point; foreign owners are NEW
        // API misuse, not an original coordinate miss.
        object array=topology.ReadRegionArray(actualWorld);
        var located=Recovered_RegionGrid.LocateGsPoint(topology.Rect,nativeX,nativeY);
        if(located.Status==Recovered_GsGridLocationStatus.OutsideMap)return null;
        if(located.Status!=Recovered_GsGridLocationStatus.InRange || located.RegionArrayIndex is not{} index)
            throw new NotSupportedException("native_region_location_outside_qualified_source_domain");
        // 6CDE00 stores X low16 | Y<<16 at region+4 and X<<9/Y<<10
        // at +168/+16C. Grid's cell/remainder matches those exact origins.
        uint packed=unchecked((uint)(ushort)located.Region.X|((uint)located.Region.Y<<16));
        return new(actualWorld,array,topology.ResolveRegion(array,index),index,packed,
            located.CellX,located.CellY,checked(located.WithinCellX<<10),checked(located.WithinCellY<<10));
    }
}
