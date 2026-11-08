using Jianxia2.Server.GS.Maps;
namespace Jianxia2.SourceComponents;
/// <summary>NEW immutable bridge: recovered loaded raw grid plus explicit nullable overlays.
/// Does not infer world slot mapping, region activation or dynamic occupancy from PAK data.</summary>
public sealed class MissileLoadedRegionTerrain
{
    private readonly Recovered_RegionGridSnapshot grid;
    private readonly byte?[] first,second;
    private readonly int region;
    public MissileLoadedRegionTerrain(int observedRegionIndex,Recovered_RegionGridSnapshot loadedGrid,
        ReadOnlySpan<byte?> observed1570,ReadOnlySpan<byte?> observed1170)
    {
        ArgumentNullException.ThrowIfNull(loadedGrid);
        if(observedRegionIndex<0||observed1570.Length!=512||observed1170.Length!=512)throw new ArgumentException("Explicit region and two complete nullable planes required");
        region=observedRegionIndex;grid=loadedGrid;first=observed1570.ToArray();second=observed1170.ToArray();
    }
    public MissileCellLayerObservation Observe(MissileCellQuery query)
    {
        if(query.Region!=region||query.CellX<0||query.CellX>=16||query.CellY<0||query.CellY>=32)return new(null,null,null);
        int overlayIndex=query.CellY*16+query.CellX;
        return new(unchecked((int)grid.ReadBarrierRaw(query.CellX,query.CellY)),first[overlayIndex],second[overlayIndex]);
    }
}
