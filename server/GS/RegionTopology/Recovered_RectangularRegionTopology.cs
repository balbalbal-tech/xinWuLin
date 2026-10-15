using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionReceivers;

namespace Jianxia2.Server.GS.RegionTopology;

/// <summary>Qualified immutable slot topology from 6da5a6/6cde00. No terrain,
/// membership, native allocation, world loading or visibility policy is synthesized.</summary>
public sealed class Recovered_RectangularRegionTopology : IRegionReceiverTopology
{
    private static readonly (int X,int Y)[] Deltas =
        [(0,1),(-1,1),(-1,0),(-1,-1),(0,-1),(1,-1),(1,0),(1,1)];
    private readonly object _world;
    private readonly object _arrayIdentity = new();
    private readonly object[] _regions;
    private readonly Dictionary<object,int> _indexes = new(ReferenceEqualityComparer.Instance);
    private readonly int[,] _neighbors;
    public Recovered_RegionRect Rect { get; }
    public int Count => _regions.Length;

    // Each slot identity must be supplied by the owning runtime, including slots
    // whose Region_S open failed. A PAK member miss cannot prove an open failure.
    // NEW safe subset avoids original 16-bit wrapping and unbounded allocation.
    public Recovered_RectangularRegionTopology(object world, Recovered_RegionRect rect,
        IReadOnlyList<object> explicitlyOwnedRegionSlots)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(explicitlyOwnedRegionSlots);
        if (rect.Left < 1 || rect.Top < 1 || rect.Right > 65534 || rect.Bottom > 65534 ||
            rect.Right < rect.Left || rect.Bottom < rect.Top ||
            rect.Width > short.MaxValue || rect.Height > short.MaxValue ||
            (long)rect.Width * rect.Height > Recovered_MapInputs.MaxRegions)
            throw new ArgumentOutOfRangeException(nameof(rect), "outside qualified nonwrapping source rectangle");
        if (explicitlyOwnedRegionSlots.Count != rect.Count)
            throw new ArgumentException("all rectangle slots required", nameof(explicitlyOwnedRegionSlots));
        _world = world; Rect = rect; _regions = new object[rect.Count];
        _neighbors = new int[rect.Count,8];
        for (int i=0;i<_regions.Length;i++)
        {
            object region = explicitlyOwnedRegionSlots[i] ?? throw new ArgumentException("unknown region slot");
            if (!_indexes.TryAdd(region,i)) throw new ArgumentException("region identities must be distinct");
            _regions[i]=region;
            int x=rect.Left+i%rect.Width, y=rect.Top+i/rect.Width;
            for (int n=0;n<8;n++)
            {
                var (dx,dy)=Deltas[n];
                // Reuse the recovered signed source-coordinate/index implementation.
                var location=Recovered_RegionGrid.LocateGsPoint(rect,checked((x+dx)*512),checked((y+dy)*1024));
                _neighbors[i,n]=location.Status switch
                {
                    Recovered_GsGridLocationStatus.InRange => location.RegionArrayIndex!.Value,
                    Recovered_GsGridLocationStatus.OutsideMap => -1,
                    _ => throw new InvalidOperationException("unsupported source region delta")
                };
            }
        }
    }
    public object ReadRegionArray(object world)
    {
        if (!ReferenceEquals(world,_world)) throw new InvalidOperationException("foreign world identity");
        return _arrayIdentity;
    }
    public object ResolveRegion(object regionArray,int regionIndex)
    {
        if (!ReferenceEquals(regionArray,_arrayIdentity)) throw new InvalidOperationException("foreign region array");
        if (regionIndex<0 || regionIndex>=Count) throw new ArgumentOutOfRangeException(nameof(regionIndex));
        return _regions[regionIndex];
    }
    public int ReadNeighborIndexAt128(object region,int ordinal)
    {
        if (ordinal<0 || ordinal>=8) throw new ArgumentOutOfRangeException(nameof(ordinal));
        if (!_indexes.TryGetValue(region,out int index)) throw new InvalidOperationException("foreign region identity");
        return _neighbors[index,ordinal];
    }
}
