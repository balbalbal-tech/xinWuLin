using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_HostLibraryPhase
{
    NotEntered, Running, BorrowedBaseUnavailable, ClosureStopped, KeyInternStopped,
    ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped,
    PendingUserdataAtF991cc, ManagedExceptionStopped, NewDisposed
}
public readonly record struct New_HostLibraryReceipt(int Index, New_StartupClosureResult? ClosurePush,
    Recovered_StringAtF8ed61? Key, New_StringInternResult? Intern, New_TableNodeResult? Lookup,
    int? ActualTag, New_TableNodeResult? Write, New_StackPosition? CapturedTop, bool Popped);
public readonly record struct New_HostLibraryStep(int Entry, uint Address);
public sealed class Recovered_HostLibraryRegistrationPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_HostLibraryRegistrationPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_BaseCompatibilityPrefix? _base;
    private readonly New_HostLibraryReceipt[] _entries = new New_HostLibraryReceipt[11];
    private readonly List<New_HostLibraryStep> _trace = new(150);
    private readonly long _nodeReferenceBudget, _nodeLinkBudget;
    private bool _entered;
    public New_HostLibraryPhase Phase { get; private set; }
    public int CompletedEntries { get; private set; }
    public int CurrentEntry { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public New_StringResizeOperation? PendingInternOperation { get; private set; }
    public bool OriginalRegistrationLoopReturnedNormally => Phase == New_HostLibraryPhase.PendingUserdataAtF991cc;
    public bool OriginalHostLibraryReturnedNormally => false;
    public bool NativeFunctionBodyExecuted => false;
    public New_HostLibraryReceipt ObserveEntry(int index)
    { if (Phase == New_HostLibraryPhase.NewDisposed) throw new ObjectDisposedException(nameof(Recovered_HostLibraryRegistrationPrefix)); if (index is < 0 or >= 11) throw new ArgumentOutOfRangeException(nameof(index)); return _entries[index]; }
    public New_HostLibraryStep[] NewCopyTrace() => _trace.ToArray();
    public Recovered_HostLibraryRegistrationPrefix(Recovered_ColdStartup startup, Recovered_BaseCompatibilityPrefix completedBase,
        long maximumNodeReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(completedBase);
        if (maximumNodeReferenceBytes is < 0 or > 64 * 1024 * 1024 || maximumNodeLinkBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumNodeReferenceBytes));
        _startup = startup; _base = completedBase; _nodeReferenceBudget = maximumNodeReferenceBytes; _nodeLinkBudget = maximumNodeLinkBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot fixed host registration already claimed."); Claims.Add(startup, this); }
    }
    internal bool NewStoppedForUserdata(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && _base is not null && _base.NewBaseReturnedFor(startup) &&
           OriginalRegistrationLoopReturnedNormally && CompletedEntries == 11;
    private void Step(uint at) => _trace.Add(new(CurrentEntry, at));
    private New_HostLibraryPhase Stop(New_HostLibraryPhase phase, uint at)
    { StoppedBeforeAddress = at; return Phase = phase; }
    public New_HostLibraryPhase Run()
    {
        if (_entered || Phase == New_HostLibraryPhase.NewDisposed) throw new InvalidOperationException("NEW terminal host registration cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            if (!_base!.NewBaseReturnedFor(startup) || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null)
                return Stop(New_HostLibraryPhase.BorrowedBaseUnavailable, 0xf67f8c);
            var top = startup.Storage.Stack.PositionAt00;
            if (!top.IsKnown || top.Position is not { CellIndex: 0 }) return Stop(New_HostLibraryPhase.BorrowedBaseUnavailable, 0xf993da);
            Phase = New_HostLibraryPhase.Running; Step(0xf67f8c); Step(0xf993da); Step(0xf9fb66);
            for (CurrentEntry = 0; CurrentEntry < 11; CurrentEntry++)
            {
                ref var receipt = ref _entries[CurrentEntry]; receipt = new(CurrentEntry, null, null, null, null, null, null, null, false);
                Step(0xf9fbbd);
                var push = startup.Storage.Closures.Recovered_PushHostFunctionAtF9fb8f(CurrentEntry);
                receipt = receipt with { ClosurePush = push }; Step(0xf9fb8f);
                if (push.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted)
                    return Stop(New_HostLibraryPhase.ClosureStopped, 0xf9fb94);
                if (!AssignGlobal(startup, ref receipt)) return Phase;
                CompletedEntries++; Step(0xf9fbb3);
            }
            Step(0xf9fbc0); Step(0xf993e6);
            return Stop(New_HostLibraryPhase.PendingUserdataAtF991cc, 0xf991cc);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_HostLibraryPhase.ManagedExceptionStopped; }
    }
    private bool AssignGlobal(Recovered_ColdStartup startup, ref New_HostLibraryReceipt receipt)
    {
        var storage = startup.Storage; var observed = storage.Stack.PositionAt00;
        if (!observed.IsKnown || observed.Position is not { } captured || captured.CellIndex < 1) { Stop(New_HostLibraryPhase.PopStopped, 0xf86237); return false; }
        receipt = receipt with { CapturedTop = captured }; Step(0xf86237);
        var begin = storage.Buckets.NewBeginStringAtF8ed61(Recovered_HostEntriesAt1c1e080.Name(CurrentEntry)); PendingInternOperation = begin.Operation;
        var intern = begin.Operation?.NewAdvance(storage.Buckets) ?? begin.Result;
        var key = intern.ManagedNormalReturn ?? begin.Operation?.InsertedObject;
        receipt = receipt with { Key = key, Intern = intern }; Step(0xf8624c);
        if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned)) { Stop(New_HostLibraryPhase.KeyInternStopped, 0xf86251); return false; }
        var context = startup.Context!;
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 || !ReferenceEquals(context.Selection, startup.Selection))
        { Stop(New_HostLibraryPhase.ContextUnsupported, 0xf929d3); return false; }
        Step(0xf929fd); var table = context.ArrayAtE0.ObserveTableAt00(0);
        if (!table.IsKnown || table.Table is null || !ReferenceEquals(table.Table, startup.InitialContext!.ProducedTable)) { Stop(New_HostLibraryPhase.ContextUnsupported, 0xf928c1); return false; }
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, table.Table, key!); receipt = receipt with { Lookup = lookup }; Step(0xf928ce);
        int tag;
        if (lookup.ReturnsOriginalNilSingleton)
        {
            for (int i = 8; i < 16; i++) if (context.ArrayAtE0.ObserveByte(0, i) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero)) { Stop(New_HostLibraryPhase.ContextUnsupported, 0xf9293e); return false; }
            tag = 1;
        }
        else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } node && node.Storage.TryReadNodeType(node.Index, 16, out int type) && type is 1 or 3 or 5)
        {
            if (type == 3 && node.Storage.NewObserveStringValue(node.Index).Reference is not { NewStorageReleased: false } || type == 5 && node.Storage.NewObserveClosureValue(node.Index).Reference is not { NewStorageReleased: false })
            { Stop(New_HostLibraryPhase.LookupUnsupported, 0xf928e2); return false; }
            tag = type;
        }
        else { Stop(New_HostLibraryPhase.LookupUnsupported, 0xf928e2); return false; }
        receipt = receipt with { ActualTag = tag }; var tags = storage.Tags.ObservedTableAt88;
        if (startup.TagResult?.Outcome != New_TagOutcome.NormalInitializationCompleted || tags is null || storage.Tags.NewColdNullTableStore != 0xf8e660) { Stop(New_HostLibraryPhase.TagUnsupported, 0xf92c74); return false; }
        for (int i = 32; i < 40; i++) if (tags.ObserveByte(tag, i) != new New_TagByteObservation(0, New_TagByteKind.SourceNull)) { Stop(New_HostLibraryPhase.TagUnsupported, 0xf92c91); return false; }
        Step(0xf92c91);
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, table.Table)) { Stop(New_HostLibraryPhase.ContextUnsupported, 0xf92cb5); return false; }
        var write = Recovered_TableNodeStrings.Recovered_WriteHostClosureAtF92d36(storage.Tables, table.Table, key!, storage.Closures, lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? lookup.Node : null, _nodeReferenceBudget, _nodeLinkBudget);
        receipt = receipt with { Write = write }; Step(lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? 0xf92cc2U : 0xf92d36U);
        if (!write.ValueFirstWordWritten || !write.ValueReferenceWritten) { Stop(New_HostLibraryPhase.NodeStopped, write.StoppedBeforeAddress ?? 0xf92d3b); return false; }
        if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured)) { Stop(New_HostLibraryPhase.PopStopped, 0xf8626f); return false; }
        receipt = receipt with { Popped = true }; Step(0xf8626f); return true;
    }
    public void Dispose()
    {
        if (Phase == New_HostLibraryPhase.NewDisposed) return;
        _startup = null; _base = null; Array.Clear(_entries); _trace.Clear(); PendingInternOperation = null; Phase = New_HostLibraryPhase.NewDisposed;
        // NEW receipt disposal only; actual closure, string, node and pending-prefix ownership is retained.
    }
}
