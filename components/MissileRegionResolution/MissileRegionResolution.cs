namespace Jianxia2.SourceComponents;
public readonly record struct RegionNeighborKey(int Region,int Offset);
public enum RegionResolutionBoundary { MissingObservation, ReturnZero, CommitFieldsBoundary }
public readonly record struct RegionResolutionResult(RegionResolutionBoundary Boundary,
    MissileCellFields? CommitFields,RegionNeighborKey? RequiredObservation);
/// <summary>e26eb3..e27053 normal-position branch. Explicit neighbor read observations;
/// no world table, object mutation or region-list ownership is created.</summary>
public static class MissileRegionResolution
{
    public static RegionResolutionResult Inspect(MissileCellFields locals,
        IReadOnlyDictionary<RegionNeighborKey,int> observedNeighbors)
    {
        ArgumentNullException.ThrowIfNull(observedNeighbors);
        int region=locals.Region90,x=locals.Cell94,y=locals.Cell98;
        if(region<0)return new(RegionResolutionBoundary.ReturnZero,null,null);
        unchecked
        {
            if(x<0||x>15)
            {
                var key=new RegionNeighborKey(region,x<0?0x130:0x140);
                if(!observedNeighbors.TryGetValue(key,out region))return new(RegionResolutionBoundary.MissingObservation,null,key);
                x+=x<0?16:-16;
            }
            if(region<0)return new(RegionResolutionBoundary.ReturnZero,null,null);
            if(y<0||y>31)
            {
                // Source reads the local region AFTER the X transition, not original+90.
                var key=new RegionNeighborKey(region,y<0?0x138:0x128);
                if(!observedNeighbors.TryGetValue(key,out region))return new(RegionResolutionBoundary.MissingObservation,null,key);
                y+=y<0?32:-32;
            }
            if(region<0)return new(RegionResolutionBoundary.ReturnZero,null,null);
            return new(RegionResolutionBoundary.CommitFieldsBoundary,
                new(region,x,y,locals.Fraction9c,locals.FractionA0),null);
        }
    }
}
