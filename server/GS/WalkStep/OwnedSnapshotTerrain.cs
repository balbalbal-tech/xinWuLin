using Jianxia2.Server.GS.MovementProbe;
using Jianxia2.Server.GS.MovementOccupancy;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>Shared immutable-world/shadow-occupancy adapter for source-backed reads.</summary>
internal sealed class OwnedSnapshotTerrain(WalkWorldSnapshot world,New_OwnedOccupancyState occupancy):IReadOnlyMovementTerrain
{
    public int RegionCount=>world.RegionCount;
    public Observed<int> ReadNeighbor(int regionIndex,NeighborAxis axis)=>Observed<int>.Unknown;
    public Observed<uint> ReadStaticCell(int regionIndex,int gridX,int gridY)
    { uint? value=world.Static(gridX,gridY); return regionIndex==world.Region && value.HasValue?Observed<uint>.Known(value.Value):Observed<uint>.Unknown; }
    public Observed<byte> ReadOverlay1170(int regionIndex,int gridX,int gridY)=>Overlay(0x1170,regionIndex,gridX,gridY);
    public Observed<byte> ReadOverlay1570(int regionIndex,int gridX,int gridY)=>Overlay(0x1570,regionIndex,gridX,gridY);
    private Observed<byte> Overlay(int plane,int regionIndex,int gridX,int gridY)
    { byte? value=occupancy.CopyPlane(plane)[gridY*16+gridX]; return regionIndex==world.Region && value.HasValue?Observed<byte>.Known(value.Value):Observed<byte>.Unknown; }
}
