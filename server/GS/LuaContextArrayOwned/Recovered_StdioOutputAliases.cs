using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;
public enum New_OutputAliasesPhase
{ NotEntered, Running, BorrowedPrefixUnavailable, ResourceUnavailable, TagUnavailable, UserdataStopped, InternStopped, ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped, OutputAliasesReturnedAtF9935c, ManagedExceptionStopped, NewDisposed }
public sealed class New_OutputAliasBinding
{
    internal New_OutputAliasBinding(int index) { Index = index; }
    public int Index { get; }
    public string Name => Index switch { 0 => "_OUTPUT", 1 => "_STDIN", _ => "_STDOUT" };
    public New_OutputUserdataResult? Userdata { get; internal set; }
    public New_StackPosition? CapturedGlobalTop { get; internal set; }
    public Recovered_StringAtF8ed61? InputKey { get; internal set; }
    public New_TableNodeResult? Lookup { get; internal set; }
    public New_TableNodeResult? Write { get; internal set; }
    public bool GlobalPopped { get; internal set; }
    public ulong? CounterAfter { get; internal set; }
    public int? FirstFreeAfter { get; internal set; }
    public long? BackingAfter { get; internal set; }
}
public sealed class Recovered_StdioOutputAliasesPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_StdioOutputAliasesPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_StdioInputInitializationPrefix? _prior;
    private New_InputResourceLease? _outputLease;
    private readonly long _bodyBudget, _ownerPeakBudget, _bucketPeakBudget, _nodeBudget, _keyValueBudget, _linkBudget;
    private readonly List<uint> _trace = new(32);
    private readonly List<New_OutputAliasBinding> _bindings = new(3);
    private bool _entered;
    public New_OutputAliasesPhase Phase { get; private set; }
    public int CompletedBindings { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public bool OriginalFilePointerObserved => false;
    public bool NativeFunctionBodyExecuted => false;
    public bool OriginalLibraryReturnedNormally => false;
    public IReadOnlyList<New_OutputAliasBinding> Bindings => _bindings.AsReadOnly();
    public uint[] NewCopyTrace() => _trace.ToArray();
    private static ReadOnlySpan<byte> NewName(int index) => index switch { 0 => "_OUTPUT"u8, 1 => "_STDIN"u8, 2 => "_STDOUT"u8, _ => throw new ArgumentOutOfRangeException(nameof(index)) };
    public Recovered_StdioOutputAliasesPrefix(Recovered_ColdStartup startup, Recovered_StdioInputInitializationPrefix prior, New_InputResourceLease outputLease,
        long maximumOutputBodyBytes = 88, long maximumOwnerArrayPeakBytes = 24, long maximumBucketPeakBytes = 102,
        long maximumNodeUserdataReferenceBytes = 512, long maximumNodeKeyValueReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(prior); ArgumentNullException.ThrowIfNull(outputLease);
        foreach (long budget in new[] { maximumOutputBodyBytes, maximumOwnerArrayPeakBytes, maximumBucketPeakBytes, maximumNodeUserdataReferenceBytes, maximumNodeKeyValueReferenceBytes, maximumNodeLinkBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumOutputBodyBytes));
        _startup = startup; _prior = prior; _outputLease = outputLease; _bodyBudget = maximumOutputBodyBytes; _ownerPeakBudget = maximumOwnerArrayPeakBytes; _bucketPeakBudget = maximumBucketPeakBytes;
        _nodeBudget = maximumNodeUserdataReferenceBytes; _keyValueBudget = maximumNodeKeyValueReferenceBytes; _linkBudget = maximumNodeLinkBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot output/aliases prefix already claimed."); Claims.Add(startup, this); }
    }
    private New_OutputAliasesPhase Stop(New_OutputAliasesPhase phase, uint at) { StoppedBeforeAddress = at; return Phase = phase; }
    public New_OutputAliasesPhase Run()
    {
        if (_entered || Phase == New_OutputAliasesPhase.NewDisposed) throw new InvalidOperationException("NEW terminal output/aliases prefix cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            var input = _prior!.NewInputForOutputAliases(startup);
            if (input is null || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null)
                return Stop(New_OutputAliasesPhase.BorrowedPrefixUnavailable, 0xf992f0);
            Phase = New_OutputAliasesPhase.Running;
            for (int i = 0; i < 3; i++)
            {
                var row = new New_OutputAliasBinding(i); _bindings.Add(row);
                var storage = startup.Storage;
                // The aliases borrow the actual surviving object lease, never a released original caller lease.
                using var alias = i == 0 ? null : (i == 1 ? input : storage.Buckets.NewOwnedOutputUserdata)?.NewBorrowExternalIdentity(storage.Tables);
                var lease = i == 0 ? _outputLease! : alias;
                var gate = lease?.NewResourceGate;
                if (lease is null || gate is null) return Stop(New_OutputAliasesPhase.ResourceUnavailable, i == 0 ? 0xf992f7U : i == 1 ? 0xf99314U : 0xf99338U);
                int tag = 0; var payload = storage.Buckets.NewOwnedUserdata?.PayloadAt08;
                if (payload is null) return Stop(New_OutputAliasesPhase.TagUnavailable, 0xf97831);
                for (int j = 0; j < 4; j++) { var b = payload.ObserveByte(8 + j); if (b.Kind != New_UserdataByteKind.SourceScalar || b.Value is not byte v) return Stop(New_OutputAliasesPhase.TagUnavailable, 0xf97831); tag |= v << (8 * j); }
                if (tag != 6 || storage.Tags.LastAt90.Value is not int last || tag > last) return Stop(New_OutputAliasesPhase.TagUnavailable, 0xf85b8a);
                row.Userdata = storage.Buckets.NewBeginOutputUserdata(i, storage.Stack, lease, _bodyBudget, _ownerPeakBudget, _bucketPeakBudget);
                storage.Buckets.NewRunOutputUserdata(); _trace.Add(i == 0 ? 0xf9930fU : i == 1 ? 0xf99333U : 0xf99357U);
                if (row.Userdata.Phase != New_OutputUserdataPhase.NormalReturn) return Stop(New_OutputAliasesPhase.UserdataStopped, row.Userdata.StoppedBeforeAddress ?? 0xf85c1b);
                using var valueLease = row.Userdata.Object?.NewBorrowExternalIdentity(storage.Tables);
                if (valueLease is null || valueLease.NewResourceGate != gate) return Stop(New_OutputAliasesPhase.ResourceUnavailable, 0xf97855);
                lock (gate)
                {
                    if (!storage.Buckets.NewValidateOutputGroup(valueLease)) return Stop(New_OutputAliasesPhase.ResourceUnavailable, 0xf97855);
                    if (NewCompleteGlobal(startup, row) != New_OutputAliasesPhase.Running) return Phase;
                }
                row.CounterAfter = storage.Tables.LastSourceAccountedAtB0; row.FirstFreeAfter = startup.GlobalTable!.FirstFreeAt10.Position?.Index; row.BackingAfter = startup.NewOwnedBackingBytes;
                CompletedBindings++;
            }
            return Stop(New_OutputAliasesPhase.OutputAliasesReturnedAtF9935c, 0xf9935c);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_OutputAliasesPhase.ManagedExceptionStopped; }
    }
    private New_OutputAliasesPhase NewCompleteGlobal(Recovered_ColdStartup startup, New_OutputAliasBinding row)
    {
        var storage = startup.Storage;
        if (!storage.Stack.PositionAt00.IsKnown || storage.Stack.PositionAt00.Position is not { } captured || captured.CellIndex < 1) return Stop(New_OutputAliasesPhase.PopStopped, 0xf86237);
        row.CapturedGlobalTop = captured; _trace.Add(0xf86237);
        var begin = storage.Buckets.NewBeginStringAtF8ed61(NewName(row.Index));
        var intern = begin.Operation?.NewAdvance(storage.Buckets) ?? begin.Result;
        row.InputKey = intern.ManagedNormalReturn; _trace.Add(0xf8624c);
        if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned)) return Stop(New_OutputAliasesPhase.InternStopped, 0xf86251);
        var context = startup.Context!;
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 || !ReferenceEquals(context.Selection, startup.Selection)) return Stop(New_OutputAliasesPhase.ContextUnsupported, 0xf929d3);
        _trace.Add(0xf929fd);
        var global = context.ArrayAtE0.ObserveTableAt00(0);
        if (!global.IsKnown || global.Table is null || !ReferenceEquals(global.Table, startup.InitialContext!.ProducedTable)) return Stop(New_OutputAliasesPhase.ContextUnsupported, 0xf928c1);
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, global.Table, row.InputKey!); row.Lookup = lookup;
        int tag;
        if (lookup.ReturnsOriginalNilSingleton)
        {
            for (int i = 8; i < 16; i++) if (context.ArrayAtE0.ObserveByte(0, i) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero)) return Stop(New_OutputAliasesPhase.ContextUnsupported, 0xf9293e);
            tag = 1;
        }
        else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } node && node.Storage.TryReadNodeType(node.Index, 16, out int type))
        {
            if (type == 0)
            {
                var held = node.Storage.NewObserveUserdataValue(node.Index).Reference;
                if (held is null || !storage.Buckets.NewOwnsLiveStdioValue(held) || !held.NewReadTag(out tag)) return Stop(New_OutputAliasesPhase.LookupUnsupported, 0xf928e2);
            }
            else if (type is 1 or 3 or 5) tag = type;
            else return Stop(New_OutputAliasesPhase.LookupUnsupported, 0xf928e2);
        }
        else return Stop(New_OutputAliasesPhase.LookupUnsupported, 0xf928e2);
        var tags = storage.Tags.ObservedTableAt88;
        if (tags is null || tag < 0 || storage.Tags.LastAt90.Value is not int last || tag > last) return Stop(New_OutputAliasesPhase.TagUnsupported, 0xf92c74);
        for (int i = 32; i < 40; i++) if (tags.ObserveByte(tag, i) != new New_TagByteObservation(0, New_TagByteKind.SourceNull)) return Stop(New_OutputAliasesPhase.TagUnsupported, 0xf92c91);
        if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, global.Table)) return Stop(New_OutputAliasesPhase.ContextUnsupported, 0xf92cb5);
        row.Write = Recovered_TableNodeStrings.Recovered_WriteUserdataAtF92d36(storage.Tables, global.Table, row.InputKey!, storage.Closures,
            lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? lookup.Node : null, _nodeBudget, _keyValueBudget, _linkBudget);
        _trace.Add(0xf97855);
        if (!row.Write.Value.ValueFirstWordWritten || !row.Write.Value.ValueReferenceWritten) return Stop(New_OutputAliasesPhase.NodeStopped, row.Write.Value.StoppedBeforeAddress ?? 0xf92d3b);
        if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured)) return Stop(New_OutputAliasesPhase.PopStopped, 0xf8626f);
        row.GlobalPopped = true; _trace.Add(0xf8626f);
        return Phase = New_OutputAliasesPhase.Running;
    }
    public void Dispose()
    { _startup = null; _prior = null; _outputLease = null; _bindings.Clear(); _trace.Clear(); Phase = New_OutputAliasesPhase.NewDisposed; }
}
