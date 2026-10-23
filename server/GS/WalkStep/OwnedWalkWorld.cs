using Jianxia2.Server.GS.MovementOccupancy;
namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW single authoritative managed backing initialized once from host observations.
/// Access is private to the authority and serialized on its root/FIFO gate.</summary>
internal sealed class OwnedWalkWorld
{
    private readonly uint?[] staticCells;
    private readonly int?[] triggerCells;
    private readonly byte?[][] overlays;
    private readonly WalkWorldSnapshot metadata;
    private readonly New_OwnedOccupancyState? sourceOccupancy;
    private long revision;
    private readonly OwnedWalkWorld? borrowedBacking;
    private readonly object? borrowedGate;
    private readonly Action? requireBorrowAlive;
    internal long Revision => borrowedBacking?.Revision ?? revision;
    // A borrowed stationary view never owns, copies or writes the region planes.
    // The registering owner must hold its gate before any FIFO/root operation.
    internal OwnedWalkWorld(OwnedWalkWorld backing,object gate,Action requireAlive)
    {
        ArgumentNullException.ThrowIfNull(backing);ArgumentNullException.ThrowIfNull(gate);
        ArgumentNullException.ThrowIfNull(requireAlive);
        if(backing.borrowedBacking is not null)throw new InvalidOperationException("Cannot borrow another borrowed world.");
        if(!Monitor.IsEntered(gate))throw new InvalidOperationException("Shared region owner gate required.");
        requireAlive();borrowedBacking=backing;borrowedGate=gate;requireBorrowAlive=requireAlive;
        metadata=backing.metadata;staticCells=backing.staticCells;triggerCells=backing.triggerCells;overlays=backing.overlays;
    }
    private void RequireBorrow()
    {
        if(borrowedBacking is null)return;
        if(!Monitor.IsEntered(borrowedGate!))throw new InvalidOperationException("Shared region owner gate required before root gate.");
        requireBorrowAlive!();
    }
    private void RequireWriter()
    {
        if(borrowedBacking is not null)throw new InvalidOperationException("Borrowed stationary region cannot mutate occupancy.");
    }
    internal OwnedWalkWorld(WalkWorldSnapshot initial,New_OwnedOccupancyState? sourceOccupancy=null)
    {
        if (initial.Revision<0) throw new ArgumentOutOfRangeException(nameof(initial));
        this.sourceOccupancy=sourceOccupancy;
        metadata=initial; revision=initial.Revision;
        staticCells=initial.CopyStaticCells(); triggerCells=initial.CopyTriggerCells();
        overlays=[initial.CopyOverlay(0x1170),initial.CopyOverlay(0x1370),initial.CopyOverlay(0x1570)];
    }
    internal WalkWorldSnapshot Capture()
    {
        RequireBorrow();
        if(borrowedBacking is not null)return borrowedBacking.Capture();
        var planes=sourceOccupancy is null?overlays:new[]{sourceOccupancy.CopyPlane(0x1170),sourceOccupancy.CopyPlane(0x1370),sourceOccupancy.CopyPlane(0x1570)};
        return new(metadata.Identity,Revision,metadata.Map,metadata.Region,
        metadata.RegionCount,metadata.OriginX,metadata.OriginY,staticCells,triggerCells,
        planes[0],planes[1],planes[2],metadata.Provenance);
    }
    internal bool Matches(WalkWorldSnapshot expected)
    {
        RequireBorrow();
        if(borrowedBacking is not null)return borrowedBacking.Matches(expected);
        if(sourceOccupancy is not null)
        {
            var actual=Capture();
            return actual.Revision==expected.Revision&&actual.Identity==expected.Identity&&actual.Provenance==expected.Provenance&&
                actual.Map==expected.Map&&actual.Region==expected.Region&&actual.RegionCount==expected.RegionCount&&
                actual.OriginX==expected.OriginX&&actual.OriginY==expected.OriginY&&
                actual.CopyStaticCells().SequenceEqual(expected.CopyStaticCells())&&actual.CopyTriggerCells().SequenceEqual(expected.CopyTriggerCells())&&
                actual.CopyOverlay(0x1170).SequenceEqual(expected.CopyOverlay(0x1170))&&actual.CopyOverlay(0x1370).SequenceEqual(expected.CopyOverlay(0x1370))&&actual.CopyOverlay(0x1570).SequenceEqual(expected.CopyOverlay(0x1570));
        }
        if (Revision!=expected.Revision || metadata.Identity!=expected.Identity || metadata.Provenance!=expected.Provenance ||
            metadata.Map!=expected.Map || metadata.Region!=expected.Region || metadata.RegionCount!=expected.RegionCount ||
            metadata.OriginX!=expected.OriginX || metadata.OriginY!=expected.OriginY) return false;
        return staticCells.SequenceEqual(expected.CopyStaticCells()) && triggerCells.SequenceEqual(expected.CopyTriggerCells()) &&
            overlays[0].SequenceEqual(expected.CopyOverlay(0x1170)) && overlays[1].SequenceEqual(expected.CopyOverlay(0x1370)) &&
            overlays[2].SequenceEqual(expected.CopyOverlay(0x1570));
    }
    internal void ReserveRevision(bool changes) { if(changes)RequireWriter(); if(changes && Revision==long.MaxValue) throw new OverflowException("World revision exhausted before commit."); }
    // Called only for validated offsets; these operations neither allocate nor call external code.
    internal void CommitByte(int offset,byte value)
    {
        RequireWriter();
        if(sourceOccupancy is not null)throw new InvalidOperationException("Source occupancy can only be mutated through the source leaf.");
        int plane=(offset-0x1170)/512;
        overlays[plane][offset-(0x1170+plane*512)]=value;
    }
    internal void CommitRevision(bool changes) { if(changes){RequireWriter(); revision++;} }
}
