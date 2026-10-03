namespace Jianxia2.Server.GS.Actors;

/// <summary>Fresh zero-element local 0x58af20 constructor with explicitly NEW owned managed
/// allocation/release. This is neither native allocator equivalence nor NPC/pool readiness.</summary>
public sealed class Recovered_Ef8ManagedStorage : IDisposable
{
    public const int RepresentedChildPrefix = 0x160; // Not recovered native sizeof.
    private readonly Recovered_Ef8OwnedArena arena;
    private readonly Recovered_Ef8EmptyHeader held12, held20;
    private readonly byte?[] scalar = new byte?[0xc0];
    private bool disposed;
    private readonly int normalEventCount;
    private Recovered_Ef8ManagedStorage(Recovered_Ef8OwnedArena arena, Recovered_Ef8EmptyHeader first, Recovered_Ef8EmptyHeader second)
    {
        this.arena = arena; held12 = first; held20 = second;
        // Both temporary destructors have returned before these final source stores.
        Array.Fill<byte?>(scalar, 0, 0xa8, 8);
        arena.Log(new(Recovered_Ef8LifetimeAction.RootScalarZero, null, null, 0, 0x58afee, 0xa8));
        Array.Fill<byte?>(scalar, 0, 0xb0, 8);
        arena.Log(new(Recovered_Ef8LifetimeAction.RootScalarZero, null, null, 0, 0x58b000, 0xb0));
        NormalConstructionAudit = arena.Audit();
        normalEventCount = NormalConstructionAudit.CopyEvents().Length;
    }
    public Recovered_Ef8Audit NormalConstructionAudit { get; }
    public Recovered_Ef8EmptyHeader HeldHeaderAtC0 { get { lock (arena.Sync) { RequireAlive(); return held12; } } }
    public Recovered_Ef8EmptyHeader HeldHeaderAt110 { get { lock (arena.Sync) { RequireAlive(); return held20; } } }
    public bool IsManagedDisposed { get { lock (arena.Sync) return disposed; } }

    /// <summary>No external input object, mutation callback or claimed-fresh token. Failed
    /// construction publishes only an owned audit; all acquired logical storage is released.</summary>
    public static Recovered_Ef8ConstructionResult Recovered_ConstructEmptyAt58af20(Recovered_Ef8ManagedLimits? limits = null)
    {
        var arena = new Recovered_Ef8OwnedArena(limits ?? new());
        bool published = false;
        try
        {
            var temporary12 = Construct(arena, 12, false, Recovered_Ef8AllocationRole.Temporary12);
            var first = CopyEmpty(arena, temporary12, Recovered_Ef8AllocationRole.Held12);
            DestroyTemporary(arena, temporary12);
            var temporary20 = Construct(arena, 20, false, Recovered_Ef8AllocationRole.Temporary20);
            var second = CopyEmpty(arena, temporary20, Recovered_Ef8AllocationRole.Held20);
            DestroyTemporary(arena, temporary20);
            var state = new Recovered_Ef8ManagedStorage(arena, first, second);
            var result = new Recovered_Ef8ConstructionResult(state, Recovered_Ef8Failure.None, state.NormalConstructionAudit);
            published = true;
            return result;
        }
        catch (Recovered_Ef8AllocationStopped ex)
        {
            arena.CleanupFailure();
            return new(null, ex.Failure, arena.Audit());
        }
        finally
        {
            // Also covers unexpected managed exceptions before result publication. Reporting
            // an actual process-wide OOM is not guaranteed, but acquired regions are unowned.
            if (!published) arena.CleanupFailure();
        }
    }
    private static Recovered_Ef8EmptyHeader Construct(Recovered_Ef8OwnedArena arena, int width, bool copied, Recovered_Ef8AllocationRole role)
    {
        var map = (Recovered_Ef8MapRegion)arena.Allocate(true, width, role);
        var node = (Recovered_Ef8NodeRegion)arena.Allocate(false, width, role);
        map.KnownSlot3 = node; // Actual local map store; seven other slots remain unknown.
        return new(width, copied, map, node);
    }
    private static Recovered_Ef8EmptyHeader CopyEmpty(Recovered_Ef8OwnedArena arena, Recovered_Ef8EmptyHeader source, Recovered_Ef8AllocationRole role)
    {
        arena.RequireLive(source.MapAt00); arena.RequireLive(source.StartAt10.CurrentAt00.Region);
        // Internally produced empty relations only. No nonempty payload copy API.
        if (source.StartAt10.CurrentAt00 != source.FinishAt30.CurrentAt00 ||
            source.StartAt10.MapPositionAt18 != source.FinishAt30.MapPositionAt18)
            throw new InvalidOperationException("Only internally constructed empty storage is supported.");
        return Construct(arena, source.ElementWidth, true, role);
    }
    private static void DestroyTemporary(Recovered_Ef8OwnedArena arena, Recovered_Ef8EmptyHeader header)
    {
        bool first = header.ElementWidth == 12;
        arena.Release(header.StartAt10.FirstAt08.Region, Recovered_Ef8LifetimeAction.NormalTemporaryRelease, first ? 0x593bd5 : 0x593dd1);
        arena.Release(header.MapAt00, Recovered_Ef8LifetimeAction.NormalTemporaryRelease, first ? 0x59362b : 0x5939cf);
    }
    private void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(Recovered_Ef8ManagedStorage)); }
    public byte?[] CopySourceScalarObservations()
    { lock (arena.Sync) { RequireAlive(); return (byte?[])scalar.Clone(); } }
    public Recovered_Ef8MapSlotObservation ReadMapSlot(Recovered_Ef8MapRegion map, int slot)
    {
        lock (arena.Sync)
        {
            RequireAlive(); arena.RequireLive(map);
            if (slot is < 0 or >= 8) throw new ArgumentOutOfRangeException(nameof(slot));
            return slot == 3 ? new(true, map.KnownSlot3!) : new(false, null);
        }
    }
    public byte? ReadNodeSourceByte(Recovered_Ef8NodeRegion node, int offset)
    {
        lock (arena.Sync)
        {
            RequireAlive(); arena.RequireLive(node);
            if (offset < 0 || offset >= node.LogicalByteCount) throw new ArgumentOutOfRangeException(nameof(offset));
            return null; // Physical CLR zero-fill supplies no source initialization evidence.
        }
    }
    public byte?[] CopyNodeSourceObservations(Recovered_Ef8NodeRegion node)
    { lock (arena.Sync) { RequireAlive(); arena.RequireLive(node); return new byte?[node.LogicalByteCount]; } }
    public Recovered_Ef8Counters ReadManagedCounters() { lock (arena.Sync) return arena.Counters; }
    public Recovered_Ef8LifetimeEvent[] CopyNewOwnerDisposalEvents()
    { lock (arena.Sync) return arena.CopyEventsFrom(normalEventCount); }

    /// <summary>NEW reverse held-order cleanup, NOT the unreviewed original outer destructor.
    /// A second Dispose is explicitly rejected by the NEW double-release guard.</summary>
    public void Dispose()
    {
        lock (arena.Sync)
        {
            RequireAlive();
            arena.Release(held20.StartAt10.FirstAt08.Region, Recovered_Ef8LifetimeAction.NewOwnerDisposal);
            arena.Release(held20.MapAt00, Recovered_Ef8LifetimeAction.NewOwnerDisposal);
            arena.Release(held12.StartAt10.FirstAt08.Region, Recovered_Ef8LifetimeAction.NewOwnerDisposal);
            arena.Release(held12.MapAt00, Recovered_Ef8LifetimeAction.NewOwnerDisposal);
            disposed = true;
        }
    }
}
