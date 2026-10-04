using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_BaseCompatibilityPhase
{
    NotEntered, Running, BorrowedTailUnavailable, NamePushStopped, ClosureStopped, KeyInternStopped,
    ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped,
    BaseLibraryEffectsReturned, ManagedExceptionStopped, NewDisposed
}
public readonly record struct New_BaseCompatibilityReceipt(int Index, New_StringPushResult? NamePush,
    New_OneUpvalueClosureResult? ClosurePush, Recovered_StringAtF8ed61? Key, New_StringInternResult? Intern,
    New_TableNodeResult? Lookup, int? ActualTag, New_TableNodeResult? Write, New_StackPosition? CapturedTop, bool Popped);
public readonly record struct New_BaseCompatibilityStep(int Entry, uint Address);
public sealed class Recovered_BaseCompatibilityPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_BaseCompatibilityPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_BaseOpenTailPrefix? _tail;
    private readonly New_BaseCompatibilityReceipt[] _entries = new New_BaseCompatibilityReceipt[4];
    private readonly List<New_BaseCompatibilityStep> _trace = new(64);
    private readonly long _stackStringBudget, _nodeReferenceBudget, _nodeLinkBudget;
    private bool _entered;
    public New_BaseCompatibilityPhase Phase { get; private set; }
    public int CompletedEntries { get; private set; }
    public int CurrentEntry { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public New_StringResizeOperation? PendingInternOperation { get; private set; }
    public bool OriginalBaseLibraryReturnedNormally => Phase == New_BaseCompatibilityPhase.BaseLibraryEffectsReturned;
    public bool NativeFunctionBodyExecuted => false;
    public New_BaseCompatibilityReceipt ObserveEntry(int index)
    { if (Phase == New_BaseCompatibilityPhase.NewDisposed) throw new ObjectDisposedException(nameof(Recovered_BaseCompatibilityPrefix)); if (index is < 0 or >= 4) throw new ArgumentOutOfRangeException(nameof(index)); return _entries[index]; }
    public New_BaseCompatibilityStep[] NewCopyTrace() => _trace.ToArray();
    public Recovered_BaseCompatibilityPrefix(Recovered_ColdStartup startup, Recovered_BaseOpenTailPrefix tail,
        long maximumStackStringReferenceBytes = 16 * 1024 * 1024, long maximumNodeReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(tail);
        foreach (long budget in new[] { maximumStackStringReferenceBytes, maximumNodeReferenceBytes, maximumNodeLinkBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumStackStringReferenceBytes));
        _startup = startup; _tail = tail; _stackStringBudget = maximumStackStringReferenceBytes; _nodeReferenceBudget = maximumNodeReferenceBytes; _nodeLinkBudget = maximumNodeLinkBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot compatibility loop already claimed."); Claims.Add(startup, this); }
    }
    internal bool NewBaseReturnedFor(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && _tail is not null && _tail.NewStoppedForOneUpvalue(startup) &&
           OriginalBaseLibraryReturnedNormally && CompletedEntries == 4;
    private static ReadOnlySpan<byte> Name(int index) => index switch
    { 0 => "foreachvar"u8, 1 => "nextvar"u8, 2 => "rawgetglobal"u8, 3 => "rawsetglobal"u8, _ => throw new ArgumentOutOfRangeException(nameof(index)) };
    private static ReadOnlySpan<byte> CString(int index) => index switch
    { 0 => "foreachvar\0"u8, 1 => "nextvar\0"u8, 2 => "rawgetglobal\0"u8, 3 => "rawsetglobal\0"u8, _ => throw new ArgumentOutOfRangeException(nameof(index)) };
    private void Step(uint at) => _trace.Add(new(CurrentEntry, at));
    private New_BaseCompatibilityPhase Stop(New_BaseCompatibilityPhase phase, uint address)
    { StoppedBeforeAddress = address; return Phase = phase; }
    public New_BaseCompatibilityPhase Run()
    {
        if (_entered || Phase == New_BaseCompatibilityPhase.NewDisposed) throw new InvalidOperationException("NEW terminal compatibility prefix cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            if (!_tail!.NewStoppedForOneUpvalue(startup) || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null)
                return Stop(New_BaseCompatibilityPhase.BorrowedTailUnavailable, 0xf96b99);
            var stack = startup.Storage.Stack; var top = stack.PositionAt00;
            if (!top.IsKnown || top.Position is not { } initial || initial.CellIndex < 1 ||
                initial.Storage.NewObserveStringReference(initial.CellIndex - 1).String != _tail.CompatibilityNamePush!.Value.String)
                return Stop(New_BaseCompatibilityPhase.BorrowedTailUnavailable, 0xf96b99);
            Phase = New_BaseCompatibilityPhase.Running;
            for (CurrentEntry = 0; CurrentEntry < 4; CurrentEntry++)
            {
                ref var receipt = ref _entries[CurrentEntry]; receipt = new(CurrentEntry, null, null, null, null, null, null, null, null, false);
                var push = CurrentEntry == 0 ? _tail.CompatibilityNamePush!.Value : stack.Recovered_PushStringAtF85aec(startup.Storage.Buckets, CString(CurrentEntry), _stackStringBudget);
                receipt = receipt with { NamePush = push }; PendingInternOperation = push.PendingIntern;
                if (CurrentEntry != 0) Step(0xf96b81);
                if (push.Outcome != New_StringPushOutcome.NormalStringPushEffectsCompleted) return Stop(New_BaseCompatibilityPhase.NamePushStopped, push.StoppedBeforeAddress ?? 0xf96b81);
                var closure = startup.Storage.Closures.Recovered_PushOneStringClosureAtF96b99(startup.Storage.Buckets);
                receipt = receipt with { ClosurePush = closure }; Step(0xf96b99);
                if (closure.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted)
                    return Stop(New_BaseCompatibilityPhase.ClosureStopped, closure.StoppedBeforeAddress ?? 0xf96b9e);
                if (!AssignGlobal(startup, ref receipt)) return Phase;
                CompletedEntries++; Step(0xf96bc4); Step(0xf96bc8);
            }
            Step(0xf96bcf); Step(0xf96c27);
            return Stop(New_BaseCompatibilityPhase.BaseLibraryEffectsReturned, 0xf67f8c);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_BaseCompatibilityPhase.ManagedExceptionStopped; }
    }
    private bool AssignGlobal(Recovered_ColdStartup startup, ref New_BaseCompatibilityReceipt receipt)
    {
        var storage = startup.Storage; var observed = storage.Stack.PositionAt00;
        if (!observed.IsKnown || observed.Position is not { } captured || captured.CellIndex < 1) { Stop(New_BaseCompatibilityPhase.PopStopped, 0xf86237); return false; }
        receipt = receipt with { CapturedTop = captured }; Step(0xf86237);
        var begin = storage.Buckets.NewBeginStringAtF8ed61(Name(CurrentEntry)); PendingInternOperation = begin.Operation;
        var intern = begin.Operation?.NewAdvance(storage.Buckets) ?? begin.Result;
        var key = intern.ManagedNormalReturn ?? begin.Operation?.InsertedObject;
        receipt = receipt with { Key = key, Intern = intern }; Step(0xf8624c);
        if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned)) { Stop(New_BaseCompatibilityPhase.KeyInternStopped, 0xf86251); return false; }
        var context = startup.Context!;
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 || !ReferenceEquals(context.Selection, startup.Selection))
        { Stop(New_BaseCompatibilityPhase.ContextUnsupported, 0xf929d3); return false; }
        Step(0xf929fd); var table = context.ArrayAtE0.ObserveTableAt00(0);
        if (!table.IsKnown || table.Table is null || !ReferenceEquals(table.Table, startup.InitialContext!.ProducedTable)) { Stop(New_BaseCompatibilityPhase.ContextUnsupported, 0xf928c1); return false; }
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, table.Table, key!); receipt = receipt with { Lookup = lookup }; Step(0xf928ce);
        int tag;
        if (lookup.ReturnsOriginalNilSingleton)
        {
            for (int i = 8; i < 16; i++) if (context.ArrayAtE0.ObserveByte(0, i) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero)) { Stop(New_BaseCompatibilityPhase.ContextUnsupported, 0xf9293e); return false; }
            tag = 1;
        }
        else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } node && node.Storage.TryReadNodeType(node.Index, 16, out int type) && type is 1 or 3 or 5)
        {
            if (type == 3 && node.Storage.NewObserveStringValue(node.Index).Reference is not { NewStorageReleased: false } || type == 5 && node.Storage.NewObserveClosureValue(node.Index).Reference is not { NewStorageReleased: false })
            { Stop(New_BaseCompatibilityPhase.LookupUnsupported, 0xf928e2); return false; }
            tag = type;
        }
        else { Stop(New_BaseCompatibilityPhase.LookupUnsupported, 0xf928e2); return false; }
        receipt = receipt with { ActualTag = tag }; var tags = storage.Tags.ObservedTableAt88;
        if (startup.TagResult?.Outcome != New_TagOutcome.NormalInitializationCompleted || tags is null || storage.Tags.NewColdNullTableStore != 0xf8e660) { Stop(New_BaseCompatibilityPhase.TagUnsupported, 0xf92c74); return false; }
        for (int i = 32; i < 40; i++) if (tags.ObserveByte(tag, i) != new New_TagByteObservation(0, New_TagByteKind.SourceNull)) { Stop(New_BaseCompatibilityPhase.TagUnsupported, 0xf92c91); return false; }
        Step(0xf92c91);
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, table.Table)) { Stop(New_BaseCompatibilityPhase.ContextUnsupported, 0xf92cb5); return false; }
        var write = Recovered_TableNodeStrings.Recovered_WriteCompatibilityClosureAtF92d36(storage.Tables, table.Table, key!, storage.Closures, lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? lookup.Node : null, _nodeReferenceBudget, _nodeLinkBudget);
        receipt = receipt with { Write = write }; Step(lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? 0xf92cc2U : 0xf92d36U);
        if (!write.ValueFirstWordWritten || !write.ValueReferenceWritten) { Stop(New_BaseCompatibilityPhase.NodeStopped, write.StoppedBeforeAddress ?? 0xf92d3b); return false; }
        if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured)) { Stop(New_BaseCompatibilityPhase.PopStopped, 0xf8626f); return false; }
        receipt = receipt with { Popped = true }; Step(0xf8626f); return true;
    }
    public void Dispose()
    {
        if (Phase == New_BaseCompatibilityPhase.NewDisposed) return;
        _startup = null; _tail = null; Array.Clear(_entries); _trace.Clear(); PendingInternOperation = null; Phase = New_BaseCompatibilityPhase.NewDisposed;
        // NEW receipt disposal only. The actual owner chain retains closures/upvalues and every reached prefix.
    }
}
