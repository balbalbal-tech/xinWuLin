namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW single authoritative managed backing initialized once from host observations.
/// Access is private to the authority and serialized on its root/FIFO gate.</summary>
internal sealed class OwnedWalkWorld
{
    private readonly uint?[] staticCells;
    private readonly int?[] triggerCells;
    private readonly byte?[][] overlays;
    private readonly WalkWorldSnapshot metadata;
    internal long Revision { get; private set; }
    internal OwnedWalkWorld(WalkWorldSnapshot initial)
    {
        if (initial.Revision<0) throw new ArgumentOutOfRangeException(nameof(initial));
        metadata=initial; Revision=initial.Revision;
        staticCells=initial.CopyStaticCells(); triggerCells=initial.CopyTriggerCells();
        overlays=[initial.CopyOverlay(0x1170),initial.CopyOverlay(0x1370),initial.CopyOverlay(0x1570)];
    }
    internal WalkWorldSnapshot Capture()=>new(metadata.Identity,Revision,metadata.Map,metadata.Region,
        metadata.RegionCount,metadata.OriginX,metadata.OriginY,staticCells,triggerCells,
        overlays[0],overlays[1],overlays[2],metadata.Provenance);
    internal bool Matches(WalkWorldSnapshot expected)
    {
        if (Revision!=expected.Revision || metadata.Identity!=expected.Identity || metadata.Provenance!=expected.Provenance ||
            metadata.Map!=expected.Map || metadata.Region!=expected.Region || metadata.RegionCount!=expected.RegionCount ||
            metadata.OriginX!=expected.OriginX || metadata.OriginY!=expected.OriginY) return false;
        return staticCells.SequenceEqual(expected.CopyStaticCells()) && triggerCells.SequenceEqual(expected.CopyTriggerCells()) &&
            overlays[0].SequenceEqual(expected.CopyOverlay(0x1170)) && overlays[1].SequenceEqual(expected.CopyOverlay(0x1370)) &&
            overlays[2].SequenceEqual(expected.CopyOverlay(0x1570));
    }
    internal void ReserveRevision(bool changes) { if(changes && Revision==long.MaxValue) throw new OverflowException("World revision exhausted before commit."); }
    // Called only for validated offsets; these operations neither allocate nor call external code.
    internal void CommitByte(int offset,byte value)
    {
        int plane=(offset-0x1170)/512;
        overlays[plane][offset-(0x1170+plane*512)]=value;
    }
    internal void CommitRevision(bool changes) { if(changes) Revision++; }
}
