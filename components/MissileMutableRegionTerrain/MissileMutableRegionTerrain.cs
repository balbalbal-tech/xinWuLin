using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.MovementOccupancy;
namespace Jianxia2.SourceComponents;
/// <summary>NEW exclusive finite owner sharing recovered overlay writes with missile reads.
/// Explicit initial observations and raw modes only; not live NPC registration.</summary>
public sealed class MissileMutableRegionTerrain
{
    private readonly object gate=new();
    private readonly New_OwnedOccupancyState occupancy;
    private readonly Recovered_RegionGridSnapshot grid;
    private readonly int region;
    private bool incomplete;
    public MissileMutableRegionTerrain(int observedRegionIndex,Recovered_RegionGridSnapshot loadedGrid,
        ReadOnlySpan<byte?> observed1170,ReadOnlySpan<byte?> observed1370,ReadOnlySpan<byte?> observed1570,string provenance)
    {
        if(observedRegionIndex<0)throw new ArgumentOutOfRangeException(nameof(observedRegionIndex));
        ArgumentNullException.ThrowIfNull(loadedGrid);region=observedRegionIndex;grid=loadedGrid;
        occupancy=new(observed1170,observed1370,observed1570,provenance);
    }
    public bool HasIncompleteMutation {get{lock(gate)return incomplete;}}
    public Recovered_OccupancyResult AddObservedMode(int x,int y,int mode,int value)
        =>Mutate(()=>Recovered_MovementOccupancy.AddAt6cfab6(occupancy,x,y,mode,value));
    public Recovered_OccupancyResult RemoveObservedMode(int x,int y,int mode)
        =>Mutate(()=>Recovered_MovementOccupancy.RemoveAt6d048c(occupancy,x,y,mode));
    private Recovered_OccupancyResult Mutate(Func<Recovered_OccupancyResult> action)
    {
        lock(gate)
        {
            if(incomplete)throw new InvalidOperationException("Incomplete mutation cannot be retried or extended");
            try
            {
                var result=action();
                if(result.Status!=Recovered_OccupancyStatus.SourceReturned)incomplete=true;
                return result;
            }
            catch{incomplete=true;throw;}
        }
    }
    public MissileCellLayerObservation Observe(MissileCellQuery query)
    {
        lock(gate)
        {
            if(incomplete)throw new InvalidOperationException("Incomplete region cannot provide gameplay observations");
            return ReadDiagnostic(query);
        }
    }
    // Exposes actual partial state for diagnosis only; caller must not use it as completion.
    public MissileCellLayerObservation ReadDiagnostic(MissileCellQuery query)
    {
        lock(gate)
        {
            if(query.Region!=region||query.CellX<0||query.CellX>15||query.CellY<0||query.CellY>31)return new(null,null,null);
            int at=query.CellY*16+query.CellX;
            var first=occupancy.CopyPlane(0x1570);var second=occupancy.CopyPlane(0x1170);
            return new(unchecked((int)grid.ReadBarrierRaw(query.CellX,query.CellY)),first[at],second[at]);
        }
    }
}
