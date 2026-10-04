using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_BaseRegistrationPhase
{
    NotEntered, Running, BorrowedStartupUnavailable, ClosureStopped, InternStopped,
    ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped,
    PendingCollisionAtF8fa4f, UnsupportedLaterEntry, ManagedExceptionStopped, NewDisposed, PendingRelocationAtF8fa8a, PendingRehashAtF8fb7a, RegistrationLoopEffectsCompleted
}
public readonly record struct New_BaseRegistrationStep(int Entry, uint Address);
public readonly record struct New_BaseEntryReceipt(int Index, Recovered_ClosureAtF89ce4? Closure,
    New_StartupClosureResult? Push, Recovered_StringAtF8ed61? Key, New_StringInternResult? Intern,
    New_TableNodeResult? Lookup, int? ActualTag, New_TableNodeResult? Write,
    New_StackPosition? CapturedTop, bool Popped);

/// <summary>
/// Actual fixed f9fb53 loop prefix from f96bd0, borrowing one completed cold receiver.
/// NEW one-shot, same-thread exclusive admission; native library bodies/EH/GC are not executed.
/// The original loop count is35. Entries0..31 are evidenced here; rehash stops entry31 before source return.
/// </summary>
public sealed class Recovered_BaseRegistrationPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_BaseRegistrationPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private readonly New_BaseEntryReceipt[] _entries;
    private readonly bool _allowFixedRehash;
    private readonly long _rehashPeakBudget;
    private readonly List<New_BaseRegistrationStep> _trace = new(400);
    private readonly long _nodeReferenceBudget, _nodeLinkBudget;
    private bool _entered;
    public New_BaseRegistrationPhase Phase { get; private set; }
    public int CompletedEntries { get; private set; }
    public int CurrentEntry { get; private set; }
    public uint? UnreachedSourceAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public bool OriginalLoopReturnedNormally => Phase == New_BaseRegistrationPhase.RegistrationLoopEffectsCompleted;
    public New_TableRehashOperation? NodeRehashOperation { get; private set; }
    public bool NativeFunctionBodyExecuted => false;
    public New_StringResizeOperation? PendingInternOperation { get; private set; }
    public New_BaseEntryReceipt ObserveEntry(int index)
    { if (Phase == New_BaseRegistrationPhase.NewDisposed) throw new ObjectDisposedException(nameof(Recovered_BaseRegistrationPrefix)); if (index < 0 || index >= _entries.Length) throw new ArgumentOutOfRangeException(nameof(index)); return _entries[index]; }
    public New_BaseRegistrationStep[] NewCopyTrace() => _trace.ToArray();
    public Recovered_BaseRegistrationPrefix(Recovered_ColdStartup startup, long maximumNodeReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024)
        : this(startup, maximumNodeReferenceBytes, maximumNodeLinkBytes, false, 8 * 1024 * 1024) { }
    public static Recovered_BaseRegistrationPrefix NewWithFixedNodeRehash(Recovered_ColdStartup startup,
        long maximumNodeReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024,
        long maximumRehashPeakBytes = 8 * 1024 * 1024)
        => new(startup, maximumNodeReferenceBytes, maximumNodeLinkBytes, true, maximumRehashPeakBytes);
    private Recovered_BaseRegistrationPrefix(Recovered_ColdStartup startup, long maximumNodeReferenceBytes,
        long maximumNodeLinkBytes, bool allowFixedRehash, long maximumRehashPeakBytes)
    {
        if (maximumRehashPeakBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumRehashPeakBytes));
        _allowFixedRehash = allowFixedRehash; _rehashPeakBudget = maximumRehashPeakBytes;
        _entries = new New_BaseEntryReceipt[allowFixedRehash ? 35 : 32];
        ArgumentNullException.ThrowIfNull(startup);
        if (maximumNodeReferenceBytes is < 0 or > 64 * 1024 * 1024 || maximumNodeLinkBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumNodeReferenceBytes));
        _nodeReferenceBudget = maximumNodeReferenceBytes; _nodeLinkBudget = maximumNodeLinkBytes; _startup = startup;
        lock (ClaimLock)
        {
            if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot fixed library prefix already claimed.");
            Claims.Add(startup, this);
        }
    }
    internal bool NewReturnedFor(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && OriginalLoopReturnedNormally && CompletedEntries == 35 && _allowFixedRehash;
    private void Step(uint address) => _trace.Add(new(CurrentEntry, address));
    private New_BaseRegistrationPhase Stop(New_BaseRegistrationPhase phase, uint address)
    { UnreachedSourceAddress = address; return Phase = phase; }
    public New_BaseRegistrationPhase Run()
    {
        if (_entered || Phase == New_BaseRegistrationPhase.NewDisposed) throw new InvalidOperationException("NEW terminal prefix cannot be retried.");
        _entered = true; var startup = _startup!;
        try
        {
            if (startup.NewDisposed || startup.Phase != New_ColdStartupPhase.NormalStartupEffectsCompleted ||
                !startup.FixedInitializerActuallyInvoked || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.RecoveryAt28 is not null || startup.Frame.NewActive || startup.AuxiliaryAtE8.Value != -1)
                return Stop(New_BaseRegistrationPhase.BorrowedStartupUnavailable, 0xf67f64);
            Phase = New_BaseRegistrationPhase.Running;
            Step(0xf96bef); Step(0xf9fb66);
            for (CurrentEntry = 0; CurrentEntry < 35; CurrentEntry++)
            {
                Step(0xf9fbbd);
                // Later source entries are not silently skipped if edited state avoids the proved entry31 rehash.
                if (CurrentEntry >= _entries.Length) return Stop(New_BaseRegistrationPhase.UnsupportedLaterEntry, 0xf9fb7c);
                ref var receipt = ref _entries[CurrentEntry]; receipt = new(CurrentEntry, null, null, null, null, null, null, null, null, false);
                var push = startup.Storage.Closures.Recovered_PushBaseFunctionAtF9fb8f(CurrentEntry);
                receipt = receipt with { Closure = push.Closure, Push = push }; Step(0xf9fb8f);
                if (push.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted)
                    return Stop(New_BaseRegistrationPhase.ClosureStopped, 0xf9fb94);
                if (!AssignGlobal(startup, ref receipt)) return Phase;
                CompletedEntries++; Step(0xf9fbb3);
            }
            Step(0xf9fbbf); Step(0xf9fbc0);
            UnreachedSourceAddress = 0xf96c02; // caller wrapper next pushes the _VERSION string TValue; still unimplemented
            return Phase = New_BaseRegistrationPhase.RegistrationLoopEffectsCompleted;
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_BaseRegistrationPhase.ManagedExceptionStopped; }
    }
    private bool AssignGlobal(Recovered_ColdStartup startup, ref New_BaseEntryReceipt receipt)
    {
        var storage = startup.Storage;
        var observed = storage.Stack.PositionAt00;
        if (!observed.IsKnown || observed.Position is not { } captured || captured.CellIndex < 1)
        { Stop(New_BaseRegistrationPhase.PopStopped, 0xf86237); return false; }
        receipt = receipt with { CapturedTop = captured }; Step(0xf86237);
        var begin = storage.Buckets.NewBeginStringAtF8ed61(Recovered_BaseEntriesAt1c1dd80.Name(CurrentEntry));
        PendingInternOperation = begin.Operation;
        var intern = begin.Operation is null ? begin.Result : begin.Operation.NewAdvance(storage.Buckets);
        receipt = receipt with { Key = intern.ManagedNormalReturn ?? begin.Operation?.InsertedObject, Intern = intern }; Step(0xf8624c);
        if (intern.Outcome is not (New_StringInternOutcome.NewObjectReturned or New_StringInternOutcome.ExistingObjectReturned))
        { Stop(New_BaseRegistrationPhase.InternStopped, 0xf86251); return false; }
        var key = intern.ManagedNormalReturn!;
        var context = startup.Context;
        // Source f929fd is signed <=0. The actual post-cold -1 skips auxiliary-list insertion; never write e8.
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 || context is null ||
            !ReferenceEquals(context.Selection, startup.Selection))
        { Stop(New_BaseRegistrationPhase.ContextUnsupported, 0xf929d3); return false; }
        Step(0xf929fd);
        var table = context.ArrayAtE0.ObserveTableAt00(0);
        if (!table.IsKnown || table.Table is null || !ReferenceEquals(table.Table, startup.InitialContext!.ProducedTable))
        { Stop(New_BaseRegistrationPhase.ContextUnsupported, 0xf928c1); return false; }
        var global = table.Table;
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, global, key);
        receipt = receipt with { Lookup = lookup }; Step(0xf928ce);
        int tag;
        if (lookup.ReturnsOriginalNilSingleton)
        {
            for (int b = 8; b < 16; b++)
                if (context.ArrayAtE0.ObserveByte(0, b) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero))
                { Stop(New_BaseRegistrationPhase.ContextUnsupported, 0xf9293e); return false; }
            tag = 1;
        }
        else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } found &&
                 found.Storage.TryReadNodeType(found.Index, 16, out int type) && type == 5 &&
                 found.Storage.NewObserveClosureValue(found.Index).Reference is { NewStorageReleased: false }) tag = 5;
        else { Stop(New_BaseRegistrationPhase.LookupUnsupported, 0xf928e2); return false; }
        receipt = receipt with { ActualTag = tag };
        var tags = storage.Tags.ObservedTableAt88;
        if (storage.Tags.NewColdNullTableStore != 0xf8e660 || startup.TagResult?.Outcome != New_TagOutcome.NormalInitializationCompleted || tags is null)
        { Stop(New_BaseRegistrationPhase.TagUnsupported, 0xf92c74); return false; }
        for (int b = 32; b < 40; b++)
            if (tags.ObserveByte(tag, b) != new New_TagByteObservation(0, New_TagByteKind.SourceNull))
            { Stop(New_BaseRegistrationPhase.TagUnsupported, 0xf92c91); return false; }
        Step(0xf92c91);
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, global))
        { Stop(New_BaseRegistrationPhase.ContextUnsupported, 0xf92cb5); return false; }
        New_TableNodeResult write;
        if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned)
        {
            // Found context0 equals current0: source direct TValue copy; no call to luaH_set.
            write = Recovered_TableNodeStrings.Recovered_CopyExistingClosureAtF92cc2(storage.Tables, global, key, lookup.Node!.Value, storage.Closures);
            Step(0xf92cc2);
        }
        else
        {
            if (_allowFixedRehash)
            {
                var result = Recovered_TableNodeStrings.Recovered_WriteWithRehashAtF92d36(storage.Tables, global, key, storage.Closures, _nodeReferenceBudget, _nodeLinkBudget, _rehashPeakBudget);
                write = result.Result;
                if (result.Rehash is not null) NodeRehashOperation = result.Rehash;
            }
            else write = Recovered_TableNodeStrings.Recovered_WriteChainClosureAtF8f9bc(storage.Tables, global, key, storage.Closures, _nodeReferenceBudget, _nodeLinkBudget);
            Step(0xf92d36);
        }
        receipt = receipt with { Write = write };
        if (write.Outcome is not (New_TableNodeOutcome.NormalExistingValueCopied or New_TableNodeOutcome.NormalNilMainValueCopied or New_TableNodeOutcome.NormalChainValueCopied or New_TableNodeOutcome.NormalRelocatedValueCopied or New_TableNodeOutcome.NormalRehashedValueCopied))
        {
            Stop(write.Outcome == New_TableNodeOutcome.RehashUnimplementedAfterKey ? New_BaseRegistrationPhase.PendingRehashAtF8fb7a :
                write.Outcome == New_TableNodeOutcome.RelocationBranchUnimplemented ? New_BaseRegistrationPhase.PendingRelocationAtF8fa8a :
                write.Outcome == New_TableNodeOutcome.CollisionBranchUnimplemented ? New_BaseRegistrationPhase.PendingCollisionAtF8fa4f : New_BaseRegistrationPhase.NodeStopped,
                write.StoppedBeforeAddress ?? 0xf92d3b); return false;
        }
        if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured))
        { Stop(New_BaseRegistrationPhase.PopStopped, 0xf8626f); return false; }
        receipt = receipt with { Popped = true }; Step(0xf8626f); return true;
    }
    public void Dispose()
    {
        if (Phase == New_BaseRegistrationPhase.NewDisposed) return;
        // NEW metadata disposal only. All produced backing belongs to the borrowed cold receiver.
        // Its actual prefix remains, including pending intern/closure/node state; no source rollback or GC is claimed.
        Array.Clear(_entries); PendingInternOperation = null; NodeRehashOperation = null; _startup = null; Phase = New_BaseRegistrationPhase.NewDisposed;
        // Keep the one-shot claim attached to the receiver until that receiver becomes unreachable.
    }
}
