using Jianxia2.Server.GS.Maps;
namespace Jianxia2.Server.GS.SourceInitialTerrain;

/// <summary>Caller supplies observed original static cells and occupancy, not a navigation approximation.</summary>
public interface ISourceInitialTerrain
{
    uint? StaticCell(int regionIndex, int cellX, int cellY);
    byte? Overlay1570(int regionIndex, int cellX, int cellY);
    byte? Overlay1170(int regionIndex, int cellX, int cellY);
}
public enum InitialTerrainStatus { SourceReturn, Unknown, UnsupportedCoordinate }
public readonly record struct InitialTerrainResult(InitialTerrainStatus Status, byte? Code, string Evidence);

/// <summary>Finite 6da50a -> 6cf71c query. Unlike movement 6cf854, a shape-masked zero
/// continues to occupancy even when the raw static low nibble was nonzero.</summary>
public static class Recovered_InitialTerrainQuery
{
    public static InitialTerrainResult Query(Recovered_RegionRect rect, int sourceX, int sourceY, ISourceInitialTerrain terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        var p = Recovered_RegionGrid.LocateGsPoint(rect, sourceX, sourceY);
        if (p.Status == Recovered_GsGridLocationStatus.OutsideMap)
            return new(InitialTerrainStatus.SourceReturn, 255, "6da55b_outside");
        if (p.Status != Recovered_GsGridLocationStatus.InRange || p.WithinCellX is <0 or >31 || p.WithinCellY is <0 or >31)
            return new(InitialTerrainStatus.UnsupportedCoordinate, null, "finite_coordinate_domain");
        return QueryCell(p.RegionArrayIndex!.Value, p.CellX, p.CellY, p.WithinCellX, p.WithinCellY, terrain);
    }
    public static InitialTerrainResult QueryCell(int regionIndex, int cellX, int cellY, int withinCellX, int withinCellY,
        ISourceInitialTerrain terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        if (regionIndex < 0 || cellX is <0 or >=16 || cellY is <0 or >=32 ||
            withinCellX is <0 or >31 || withinCellY is <0 or >31)
            return new(InitialTerrainStatus.UnsupportedCoordinate, null, "finite_cell_domain");
        uint? raw=terrain.StaticCell(regionIndex,cellX,cellY);
        if (!raw.HasValue) return new(InitialTerrainStatus.Unknown,null,"static_cell_unknown");
        int result=Recovered_RegionGrid.EvaluateStaticBarrier(raw.Value,withinCellX,withinCellY);
        if(result!=0)return new(InitialTerrainStatus.SourceReturn,(byte)result,"6cf7ec_static");
        byte? first=terrain.Overlay1570(regionIndex,cellX,cellY);
        if(!first.HasValue)return new(InitialTerrainStatus.Unknown,null,"overlay1570_unknown");
        if(first.Value!=0)return new(InitialTerrainStatus.SourceReturn,5,"6cf818_overlay1570");
        byte? second=terrain.Overlay1170(regionIndex,cellX,cellY);
        if(!second.HasValue)return new(InitialTerrainStatus.Unknown,null,"overlay1170_unknown");
        return second.Value!=0?new(InitialTerrainStatus.SourceReturn,4,"6cf846_overlay1170"):
            new(InitialTerrainStatus.SourceReturn,0,"6cf84d_zero");
    }
}
