using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_BaseOpenTailPhase
{
    NotEntered, Running, BorrowedPrefixUnavailable, VersionPushStopped, KeyInternStopped,
    ContextUnsupported, LookupUnsupported, TagUnsupported, NodeStopped, PopStopped,
    CompatibilityNamePushStopped, PendingOneUpvalueClosureAtF96b99, ManagedExceptionStopped, NewDisposed
}
public sealed class Recovered_BaseOpenTailPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_BaseOpenTailPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_BaseRegistrationPrefix? _registration;
    private readonly long _stackStringBudget, _nodeStringBudget, _nodeReferencesBudget, _nodeLinksBudget;
    private readonly List<uint> _trace = new(20);
    private bool _entered;
    public New_BaseOpenTailPhase Phase { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public New_StringPushResult? VersionPush { get; private set; }
    public New_StringInternResult? VersionKeyIntern { get; private set; }
    public Recovered_StringAtF8ed61? VersionKey { get; private set; }
    public New_StringResizeOperation? PendingInternOperation { get; private set; }
    public New_TableNodeResult? VersionLookup { get; private set; }
    public int? VersionActualTag { get; private set; }
    public New_TableNodeResult? VersionWrite { get; private set; }
    public New_StackPosition? CapturedGlobalTop { get; private set; }
    public bool VersionPopped { get; private set; }
    public New_StringPushResult? CompatibilityNamePush { get; private set; }
    public bool OriginalBaseLibraryReturnedNormally => false;
    public bool NativeFunctionBodyExecuted => false;
    public uint[] NewCopyTrace() => _trace.ToArray();
    public Recovered_BaseOpenTailPrefix(Recovered_ColdStartup startup, Recovered_BaseRegistrationPrefix registration,
        long maximumStackStringReferenceBytes = 16 * 1024 * 1024, long maximumNodeStringReferenceBytes = 4 * 1024 * 1024,
        long maximumNodeKeyValueReferenceBytes = 4 * 1024 * 1024, long maximumNodeLinkBytes = 4 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(registration);
        foreach (long budget in new[] { maximumStackStringReferenceBytes, maximumNodeStringReferenceBytes, maximumNodeKeyValueReferenceBytes, maximumNodeLinkBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumStackStringReferenceBytes));
        _startup = startup; _registration = registration;
        _stackStringBudget = maximumStackStringReferenceBytes; _nodeStringBudget = maximumNodeStringReferenceBytes;
        _nodeReferencesBudget = maximumNodeKeyValueReferenceBytes; _nodeLinksBudget = maximumNodeLinkBytes;
        lock (ClaimLock)
        {
            if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot base tail already claimed.");
            Claims.Add(startup, this);
        }
    }
    internal bool NewStoppedForOneUpvalue(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && _registration is not null && _registration.NewReturnedFor(startup) &&
           Phase == New_BaseOpenTailPhase.PendingOneUpvalueClosureAtF96b99 && VersionPopped &&
           CompatibilityNamePush is { Outcome: New_StringPushOutcome.NormalStringPushEffectsCompleted };
    private New_BaseOpenTailPhase Stop(New_BaseOpenTailPhase phase, uint address)
    { StoppedBeforeAddress = address; return Phase = phase; }
    public New_BaseOpenTailPhase Run()
    {
        if (_entered || Phase == New_BaseOpenTailPhase.NewDisposed) throw new InvalidOperationException("NEW terminal tail cannot be retried.");
        _entered = true; var startup = _startup!;
        try
        {
            if (!_registration!.NewReturnedFor(startup) || startup.NewDisposed || !startup.Storage.NewAllResourcesLive ||
                startup.Context is not { NewDisposed: false } || startup.Phase != New_ColdStartupPhase.NormalStartupEffectsCompleted ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null)
                return Stop(New_BaseOpenTailPhase.BorrowedPrefixUnavailable, 0xf96c02);
            Phase = New_BaseOpenTailPhase.Running;
            var storage = startup.Storage;
            VersionPush = storage.Stack.Recovered_PushStringAtF85aec(storage.Buckets, "Lua 4.0\0"u8, _stackStringBudget);
            PendingInternOperation = VersionPush.Value.PendingIntern; _trace.Add(0xf96c02);
            if (VersionPush.Value.Outcome != New_StringPushOutcome.NormalStringPushEffectsCompleted)
                return Stop(New_BaseOpenTailPhase.VersionPushStopped, VersionPush.Value.StoppedBeforeAddress ?? 0xf96c02);
            var top = storage.Stack.PositionAt00;
            if (!top.IsKnown || top.Position is not { } captured || captured.CellIndex < 1)
                return Stop(New_BaseOpenTailPhase.PopStopped, 0xf86237);
            CapturedGlobalTop = captured; _trace.Add(0xf86237);
            var begin = storage.Buckets.NewBeginStringAtF8ed61("_VERSION"u8);
            PendingInternOperation = begin.Operation;
            var intern = begin.Operation?.NewAdvance(storage.Buckets) ?? begin.Result;
            VersionKeyIntern = intern; VersionKey = intern.ManagedNormalReturn ?? begin.Operation?.InsertedObject; _trace.Add(0xf8624c);
            if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned))
                return Stop(New_BaseOpenTailPhase.KeyInternStopped, 0xf86251);
            var context = startup.Context;
            if (startup.Selection.SelectionAtD8.Observe().Value != 0 || startup.AuxiliaryAtE8.Value > 0 ||
                !ReferenceEquals(context.Selection, startup.Selection))
                return Stop(New_BaseOpenTailPhase.ContextUnsupported, 0xf929d3);
            _trace.Add(0xf929fd);
            var global = context.ArrayAtE0.ObserveTableAt00(0);
            if (!global.IsKnown || global.Table is null || !ReferenceEquals(global.Table, startup.InitialContext!.ProducedTable))
                return Stop(New_BaseOpenTailPhase.ContextUnsupported, 0xf928c1);
            var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(storage.Tables, global.Table, VersionKey!);
            VersionLookup = lookup; _trace.Add(0xf928ce);
            int tag;
            if (lookup.ReturnsOriginalNilSingleton)
            {
                for (int i = 8; i < 16; i++)
                    if (context.ArrayAtE0.ObserveByte(0, i) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero))
                        return Stop(New_BaseOpenTailPhase.ContextUnsupported, 0xf9293e);
                tag = 1;
            }
            else if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned && lookup.Node is { } node &&
                node.Storage.TryReadNodeType(node.Index, 16, out int type) && type is 1 or 3 or 5)
            {
                if (type == 3 && node.Storage.NewObserveStringValue(node.Index).Reference is not { NewStorageReleased: false } ||
                    type == 5 && node.Storage.NewObserveClosureValue(node.Index).Reference is not { NewStorageReleased: false })
                    return Stop(New_BaseOpenTailPhase.LookupUnsupported, 0xf928e2);
                tag = type;
            }
            else return Stop(New_BaseOpenTailPhase.LookupUnsupported, 0xf928e2);
            VersionActualTag = tag;
            var tags = storage.Tags.ObservedTableAt88;
            if (startup.TagResult?.Outcome != New_TagOutcome.NormalInitializationCompleted || tags is null || storage.Tags.NewColdNullTableStore != 0xf8e660)
                return Stop(New_BaseOpenTailPhase.TagUnsupported, 0xf92c74);
            for (int i = 32; i < 40; i++)
                if (tags.ObserveByte(tag, i) != new New_TagByteObservation(0, New_TagByteKind.SourceNull))
                    return Stop(New_BaseOpenTailPhase.TagUnsupported, 0xf92c91);
            _trace.Add(0xf92c91);
            if (startup.Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(context.ArrayAtE0.ObserveTableAt00(0).Table, global.Table))
                return Stop(New_BaseOpenTailPhase.ContextUnsupported, 0xf92cb5);
            var write = Recovered_TableNodeStrings.Recovered_WriteStringAtF92d36(storage.Tables, global.Table, VersionKey!, storage.Closures,
                lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? lookup.Node : null, _nodeStringBudget, _nodeReferencesBudget, _nodeLinksBudget);
            VersionWrite = write; _trace.Add(lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned ? 0xf92cc2U : 0xf92d36U);
            if (!write.ValueFirstWordWritten || !write.ValueReferenceWritten)
                return Stop(New_BaseOpenTailPhase.NodeStopped, write.StoppedBeforeAddress ?? 0xf92d3b);
            if (!storage.Stack.Recovered_GlobalPopAtF8626f(captured)) return Stop(New_BaseOpenTailPhase.PopStopped, 0xf8626f);
            VersionPopped = true; _trace.Add(0xf8626f); _trace.Add(0xf96c21);
            // f96b4b reads only record0.name at1c1dd40; its +8 old function is NOT this call's target.
            CompatibilityNamePush = storage.Stack.Recovered_PushStringAtF85aec(storage.Buckets, "foreachvar\0"u8, _stackStringBudget);
            PendingInternOperation = CompatibilityNamePush.Value.PendingIntern; _trace.Add(0xf96b81);
            if (CompatibilityNamePush.Value.Outcome != New_StringPushOutcome.NormalStringPushEffectsCompleted)
                return Stop(New_BaseOpenTailPhase.CompatibilityNamePushStopped, CompatibilityNamePush.Value.StoppedBeforeAddress ?? 0xf96b81);
            return Stop(New_BaseOpenTailPhase.PendingOneUpvalueClosureAtF96b99, 0xf96b99);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_BaseOpenTailPhase.ManagedExceptionStopped; }
    }
    public void Dispose()
    {
        if (Phase == New_BaseOpenTailPhase.NewDisposed) return;
        _startup = null; _registration = null; VersionPush = null; VersionKey = null; VersionKeyIntern = null;
        PendingInternOperation = null; VersionLookup = null; VersionWrite = null; CapturedGlobalTop = null;
        CompatibilityNamePush = null; _trace.Clear(); Phase = New_BaseOpenTailPhase.NewDisposed;
        // NEW receipt disposal never removes actual owner-held strings, references, stack, nodes or source effects.
    }
}
