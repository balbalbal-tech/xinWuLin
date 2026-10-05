using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;
public enum New_StdioInputPhase
{ NotEntered, Running, BorrowedPrefixUnavailable, ResourceUnavailable, TagUnavailable, UserdataStopped, InternStopped, ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped, FirstInputReturnedAtF992f0, ManagedExceptionStopped, NewDisposed }
/// <summary>First fixed binding only. NEW mapped host identity is borrowed; no resource content or original function body is executed.</summary>
public sealed class Recovered_StdioInputInitializationPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_StdioInputInitializationPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_StringReferenceInitializationPrefix? _prior;
    private New_InputResourceLease? _lease;
    private bool _entered;
    private readonly long _bodyBudget, _bucketPeakBudget, _nodeBudget, _keyValueBudget, _linkBudget;
    private readonly List<uint> _trace = new(16);
    public New_StdioInputPhase Phase { get; private set; }
    public New_StdioUserdataResult? Userdata { get; private set; }
    public Recovered_StringAtF8ed61? InputKey { get; private set; }
    public New_TableNodeResult? Lookup { get; private set; }
    public New_TableNodeResult? Write { get; private set; }
    public New_StackPosition? CapturedGlobalTop { get; private set; }
    public bool GlobalPopped { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public bool OriginalFilePointerObserved => false;
    public bool NativeFunctionBodyExecuted => false;
    public bool OriginalLibraryReturnedNormally => false;
    public uint[] NewCopyTrace() => _trace.ToArray();
    public Recovered_StdioInputInitializationPrefix(Recovered_ColdStartup startup, Recovered_StringReferenceInitializationPrefix prior, New_InputResourceLease lease,
        long maximumExternalBodyBackingBytes = 96, long maximumBucketPeakBackingBytes = 51, long maximumNodeUserdataReferenceBytes = 512,
        long maximumNodeKeyValueReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(prior); ArgumentNullException.ThrowIfNull(lease);
        foreach (long budget in new[] { maximumExternalBodyBackingBytes, maximumBucketPeakBackingBytes, maximumNodeUserdataReferenceBytes, maximumNodeKeyValueReferenceBytes, maximumNodeLinkBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumExternalBodyBackingBytes));
        _startup = startup; _prior = prior; _lease = lease; _bodyBudget = maximumExternalBodyBackingBytes; _bucketPeakBudget = maximumBucketPeakBackingBytes;
        _nodeBudget = maximumNodeUserdataReferenceBytes; _keyValueBudget = maximumNodeKeyValueReferenceBytes; _linkBudget = maximumNodeLinkBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot stdin prefix already claimed."); Claims.Add(startup, this); }
    }
    private New_StdioInputPhase Stop(New_StdioInputPhase phase, uint at) { StoppedBeforeAddress = at; return Phase = phase; }
    public New_StdioInputPhase Run()
    {
        if (_entered || Phase == New_StdioInputPhase.NewDisposed) throw new InvalidOperationException("NEW terminal stdin prefix cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            var payload = _prior!.NewPayloadForStdio(startup);
            if (payload is null || payload.NewStorageReleased || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null || !startup.Storage.Buckets.NewOwnsLiveUserdata(payload.Object))
                return Stop(New_StdioInputPhase.BorrowedPrefixUnavailable, 0xf992cc);
            Phase = New_StdioInputPhase.Running;
            if (!_lease!.NewTryObserveMappedAddress(out _)) return Stop(New_StdioInputPhase.ResourceUnavailable, 0xf992d3);
            _trace.Add(0xf992d3); _trace.Add(0xf992da); // NEW binding supplies identity; original GOT contents stay unknown.
            int tag = 0;
            for (int i = 0; i < 4; i++) { var b = payload.ObserveByte(8 + i); if (b.Kind != New_UserdataByteKind.SourceScalar || b.Value is not byte v) return Stop(New_StdioInputPhase.TagUnavailable, 0xf97831); tag |= v << (8 * i); }
            var storage = startup.Storage;
            if (tag != 6 || storage.Tags.LastAt90.Value is not int last || tag > last) return Stop(New_StdioInputPhase.TagUnavailable, 0xf85b8a);
            Userdata = storage.Buckets.NewBeginStdioUserdata(storage.Stack, _lease, tag, _bodyBudget, _bucketPeakBudget); _trace.Add(0xf97842);
            storage.Buckets.NewRunStdioUserdata();
            if (Userdata.Phase != New_StdioUserdataPhase.NormalReturn) return Stop(New_StdioInputPhase.UserdataStopped, Userdata.StoppedBeforeAddress ?? 0xf85c1b);
            return NewCompleteGlobal(startup);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_StdioInputPhase.ManagedExceptionStopped; }
    }
    private New_StdioInputPhase NewCompleteGlobal(Recovered_ColdStartup startup)
    {
        var storage = startup.Storage;
        if (!storage.Stack.PositionAt00.IsKnown || storage.Stack.PositionAt00.Position is not { } captured || captured.CellIndex < 1) return Stop(New_StdioInputPhase.PopStopped, 0xf86237);
        CapturedGlobalTop = captured; _trace.Add(0xf86237);
        var begin = storage.Buckets.NewBeginStringAtF8ed61("_INPUT"u8);
        var intern = begin.Operation?.NewAdvance(storage.Buckets) ?? begin.Result;
        InputKey = intern.ManagedNormalReturn; _trace.Add(0xf8624c);
        if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned)) return Stop(New_StdioInputPhase.InternStopped, 0xf86251);
        var context = startup.Context!;
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 || !ReferenceEquals(context.Selection, startup.Selection)) return Stop(New_StdioInputPhase.ContextUnsupported, 0xf929d3);
        _trace.Add(0xf929fd);
        var global = context.ArrayAtE0.ObserveTableAt00(0);
        if (!global.IsKnown || global.Table is null || !ReferenceEquals(global.Table, startup.InitialContext!.ProducedTable)) return Stop(New_StdioInputPhase.ContextUnsupported, 0xf928c1);
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, global.Table, InputKey!); Lookup = lookup;
        int tag;
        if (lookup.ReturnsOriginalNilSingleton)
        {
            for (int i = 8; i < 16; i++) if (context.ArrayAtE0.ObserveByte(0, i) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero)) return Stop(New_StdioInputPhase.ContextUnsupported, 0xf9293e);
            tag = 1;
        }
        else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } node && node.Storage.TryReadNodeType(node.Index, 16, out int type))
        {
            if (type == 0)
            {
                var held = node.Storage.NewObserveUserdataValue(node.Index).Reference;
                if (held is null || !storage.Buckets.NewOwnsLiveStdioValue(held) || !held.NewReadTag(out tag)) return Stop(New_StdioInputPhase.LookupUnsupported, 0xf928e2);
            }
            else if (type is 1 or 3 or 5) tag = type;
            else return Stop(New_StdioInputPhase.LookupUnsupported, 0xf928e2);
        }
        else return Stop(New_StdioInputPhase.LookupUnsupported, 0xf928e2);
        var tags = storage.Tags.ObservedTableAt88;
        if (tags is null || tag < 0 || storage.Tags.LastAt90.Value is not int last || tag > last) return Stop(New_StdioInputPhase.TagUnsupported, 0xf92c74);
        for (int i = 32; i < 40; i++) if (tags.ObserveByte(tag, i) != new New_TagByteObservation(0, New_TagByteKind.SourceNull)) return Stop(New_StdioInputPhase.TagUnsupported, 0xf92c91);
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, global.Table)) return Stop(New_StdioInputPhase.ContextUnsupported, 0xf92cb5);
        Write = Recovered_TableNodeStrings.Recovered_WriteUserdataAtF92d36(storage.Tables, global.Table, InputKey!, storage.Closures,
            lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? lookup.Node : null, _nodeBudget, _keyValueBudget, _linkBudget);
        _trace.Add(0xf97855);
        if (!Write.Value.ValueFirstWordWritten || !Write.Value.ValueReferenceWritten) return Stop(New_StdioInputPhase.NodeStopped, Write.Value.StoppedBeforeAddress ?? 0xf92d3b);
        if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured)) return Stop(New_StdioInputPhase.PopStopped, 0xf8626f);
        GlobalPopped = true; _trace.Add(0xf8626f);
        return Stop(New_StdioInputPhase.FirstInputReturnedAtF992f0, 0xf992f0);
    }
    internal Recovered_UserdataAtF8eece? NewInputForOutputAliases(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && Phase == New_StdioInputPhase.FirstInputReturnedAtF992f0 && GlobalPopped &&
           _prior?.NewPayloadForStdio(startup) is not null && Userdata is { Phase: New_StdioUserdataPhase.NormalReturn, Object: { } input } &&
           !input.NewStorageReleased && ReferenceEquals(input, startup.Storage.Buckets.NewOwnedExternalUserdata) ? input : null;
    public void Dispose()
    { _startup = null; _prior = null; _lease = null; Userdata = null; InputKey = null; Lookup = null; Write = null; CapturedGlobalTop = null; _trace.Clear(); Phase = New_StdioInputPhase.NewDisposed; }
}
