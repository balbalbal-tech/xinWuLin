using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_UserdataLibraryPhase
{
    NotEntered, Running, BorrowedInitializationUnavailable, CopyStopped, ClosureStopped, KeyInternStopped,
    ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped, InputPushStopped,
    PendingStringReferenceAtF99293, ManagedExceptionStopped, NewDisposed
}
public readonly record struct New_UserdataLibraryReceipt(int Index, New_UserdataCopyResult? Copy,
    New_UserdataClosureResult? ClosurePush, Recovered_StringAtF8ed61? Key, New_StringInternResult? Intern,
    New_TableNodeResult? Lookup, int? ActualTag, New_TableNodeResult? Write, New_StackPosition? CapturedTop, bool Popped);
public readonly record struct New_UserdataLibraryStep(int Entry, uint Address);
public sealed class Recovered_UserdataLibraryRegistrationPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_UserdataLibraryRegistrationPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_UserdataInitializationPrefix? _initialization;
    private readonly New_UserdataLibraryReceipt[] _entries = new New_UserdataLibraryReceipt[9];
    private readonly List<New_UserdataLibraryStep> _trace = new(150);
    private readonly long _nodeReferenceBudget, _nodeLinkBudget, _stringReferenceBudget;
    private bool _entered;
    public New_UserdataLibraryPhase Phase { get; private set; }
    public int CompletedEntries { get; private set; }
    public int CurrentEntry { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public New_StringResizeOperation? PendingInternOperation { get; private set; }
    public New_StringPushResult? InputPush { get; private set; }
    public bool OriginalRegistrationLoopReturnedNormally => CompletedEntries == 9;
    public bool OriginalLibraryReturnedNormally => false;
    public bool NativeFunctionBodyExecuted => false;
    public bool OriginalGcReleaseExecuted => false;
    public New_UserdataLibraryReceipt ObserveEntry(int index)
    { if (Phase == New_UserdataLibraryPhase.NewDisposed) throw new ObjectDisposedException(nameof(Recovered_UserdataLibraryRegistrationPrefix)); if (index is < 0 or >= 9) throw new ArgumentOutOfRangeException(nameof(index)); return _entries[index]; }
    public New_UserdataLibraryStep[] NewCopyTrace() => _trace.ToArray();
    public Recovered_UserdataLibraryRegistrationPrefix(Recovered_ColdStartup startup, Recovered_UserdataInitializationPrefix initialization,
        long maximumNodeReferenceBytes = 8 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024,
        long maximumStringReferenceBytes = 16 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(initialization);
        foreach (long budget in new[] { maximumNodeReferenceBytes, maximumNodeLinkBytes, maximumStringReferenceBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumNodeReferenceBytes));
        _startup = startup; _initialization = initialization; _nodeReferenceBudget = maximumNodeReferenceBytes; _nodeLinkBudget = maximumNodeLinkBytes; _stringReferenceBudget = maximumStringReferenceBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot fixed userdata registration already claimed."); Claims.Add(startup, this); }
    }
    internal New_UserdataPayloadView? NewPayloadForStringReferences(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && _initialization is not null && _initialization.NewStoppedForUserdataLibrary(startup) &&
           Phase == New_UserdataLibraryPhase.PendingStringReferenceAtF99293 && CompletedEntries == 9 && InputPush?.TopAdvanced == true
           ? _initialization.Payload : null;
    private void Step(uint at) => _trace.Add(new(CurrentEntry, at));
    private New_UserdataLibraryPhase Stop(New_UserdataLibraryPhase phase, uint at)
    { StoppedBeforeAddress = at; return Phase = phase; }
    public New_UserdataLibraryPhase Run()
    {
        if (_entered || Phase == New_UserdataLibraryPhase.NewDisposed) throw new InvalidOperationException("NEW terminal userdata registration cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            if (!_initialization!.NewStoppedForUserdataLibrary(startup) || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null)
                return Stop(New_UserdataLibraryPhase.BorrowedInitializationUnavailable, 0xf99210);
            var top = startup.Storage.Stack.PositionAt00;
            var value = _initialization.Producer!.Object!;
            if (!top.IsKnown || top.Position is not { CellIndex: 1 } actual ||
                actual.Storage.NewObserveUserdataReference(0).Object != value || !startup.Storage.Buckets.NewOwnsLiveUserdata(value))
                return Stop(New_UserdataLibraryPhase.BorrowedInitializationUnavailable, 0xf99210);
            Phase = New_UserdataLibraryPhase.Running;
            for (CurrentEntry = 0; CurrentEntry < 9; CurrentEntry++)
            {
                ref var receipt = ref _entries[CurrentEntry]; receipt = new(CurrentEntry, null, null, null, null, null, null, null, null, false);
                Step(0xf9926b);
                var copy = startup.Storage.Stack.Recovered_DuplicateUserdataAtF85365(startup.Storage.Buckets, value);
                receipt = receipt with { Copy = copy }; Step(0xf99210);
                if (copy.Phase != New_UserdataCopyPhase.NormalReturn) return Stop(New_UserdataLibraryPhase.CopyStopped, copy.StoppedBeforeAddress ?? 0xf99215);
                var push = startup.Storage.Closures.Recovered_PushUserdataClosureAtF9923c(CurrentEntry, startup.Storage.Buckets, value);
                receipt = receipt with { ClosurePush = push }; Step(0xf9923c);
                if (push.Phase != New_UserdataClosurePhase.NormalReturn) return Stop(New_UserdataLibraryPhase.ClosureStopped, push.StoppedBeforeAddress ?? 0xf99241);
                if (!AssignGlobal(startup, ref receipt)) return Phase;
                CompletedEntries++; Step(0xf99267);
            }
            Step(0xf9926b); Step(0xf99271);
            InputPush = startup.Storage.Stack.Recovered_PushStringAtF85aec(startup.Storage.Buckets, "_INPUT\0"u8, _stringReferenceBudget); Step(0xf99282);
            if (InputPush.Value.Outcome != New_StringPushOutcome.NormalStringPushEffectsCompleted)
                return Stop(New_UserdataLibraryPhase.InputPushStopped, InputPush.Value.StoppedBeforeAddress ?? 0xf99287);
            return Stop(New_UserdataLibraryPhase.PendingStringReferenceAtF99293, 0xf99293);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_UserdataLibraryPhase.ManagedExceptionStopped; }
    }
    private bool AssignGlobal(Recovered_ColdStartup startup, ref New_UserdataLibraryReceipt receipt)
    {
        var storage = startup.Storage; var observed = storage.Stack.PositionAt00;
        if (!observed.IsKnown || observed.Position is not { } captured || captured.CellIndex < 1) { Stop(New_UserdataLibraryPhase.PopStopped, 0xf86237); return false; }
        receipt = receipt with { CapturedTop = captured }; Step(0xf86237);
        var begin = storage.Buckets.NewBeginStringAtF8ed61(Recovered_UserdataEntriesAt1c1e140.Name(CurrentEntry)); PendingInternOperation = begin.Operation;
        var intern = begin.Operation?.NewAdvance(storage.Buckets) ?? begin.Result;
        var key = intern.ManagedNormalReturn ?? begin.Operation?.InsertedObject;
        receipt = receipt with { Key = key, Intern = intern }; Step(0xf8624c);
        if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned)) { Stop(New_UserdataLibraryPhase.KeyInternStopped, 0xf86251); return false; }
        var context = startup.Context!;
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 || !ReferenceEquals(context.Selection, startup.Selection))
        { Stop(New_UserdataLibraryPhase.ContextUnsupported, 0xf929d3); return false; }
        Step(0xf929fd); var table = context.ArrayAtE0.ObserveTableAt00(0);
        if (!table.IsKnown || table.Table is null || !ReferenceEquals(table.Table, startup.InitialContext!.ProducedTable)) { Stop(New_UserdataLibraryPhase.ContextUnsupported, 0xf928c1); return false; }
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, table.Table, key!); receipt = receipt with { Lookup = lookup }; Step(0xf928ce);
        int tag;
        if (lookup.ReturnsOriginalNilSingleton)
        {
            for (int i = 8; i < 16; i++) if (context.ArrayAtE0.ObserveByte(0, i) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero)) { Stop(New_UserdataLibraryPhase.ContextUnsupported, 0xf9293e); return false; }
            tag = 1;
        }
        else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } node && node.Storage.TryReadNodeType(node.Index, 16, out int type) && type is 1 or 3 or 5)
        {
            if (type == 3 && node.Storage.NewObserveStringValue(node.Index).Reference is not { NewStorageReleased: false } || type == 5 && node.Storage.NewObserveClosureValue(node.Index).Reference is not { NewStorageReleased: false })
            { Stop(New_UserdataLibraryPhase.LookupUnsupported, 0xf928e2); return false; }
            tag = type;
        }
        else { Stop(New_UserdataLibraryPhase.LookupUnsupported, 0xf928e2); return false; }
        receipt = receipt with { ActualTag = tag }; var tags = storage.Tags.ObservedTableAt88;
        if (startup.TagResult?.Outcome != New_TagOutcome.NormalInitializationCompleted || tags is null || storage.Tags.NewColdNullTableStore != 0xf8e660) { Stop(New_UserdataLibraryPhase.TagUnsupported, 0xf92c74); return false; }
        for (int i = 32; i < 40; i++) if (tags.ObserveByte(tag, i) != new New_TagByteObservation(0, New_TagByteKind.SourceNull)) { Stop(New_UserdataLibraryPhase.TagUnsupported, 0xf92c91); return false; }
        Step(0xf92c91);
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, table.Table)) { Stop(New_UserdataLibraryPhase.ContextUnsupported, 0xf92cb5); return false; }
        var write = Recovered_TableNodeStrings.Recovered_WriteUserdataClosureAtF92d36(storage.Tables, table.Table, key!, storage.Closures, lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? lookup.Node : null, _nodeReferenceBudget, _nodeLinkBudget);
        receipt = receipt with { Write = write }; Step(lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? 0xf92cc2U : 0xf92d36U);
        if (!write.ValueFirstWordWritten || !write.ValueReferenceWritten) { Stop(New_UserdataLibraryPhase.NodeStopped, write.StoppedBeforeAddress ?? 0xf92d3b); return false; }
        if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured)) { Stop(New_UserdataLibraryPhase.PopStopped, 0xf8626f); return false; }
        receipt = receipt with { Popped = true }; Step(0xf8626f); return true;
    }
    public void Dispose()
    {
        if (Phase == New_UserdataLibraryPhase.NewDisposed) return;
        _startup = null; _initialization = null; Array.Clear(_entries); _trace.Clear(); PendingInternOperation = null; InputPush = null; Phase = New_UserdataLibraryPhase.NewDisposed;
        // NEW receipts only. Real closures and userdata remain with their original owners.
    }
}
