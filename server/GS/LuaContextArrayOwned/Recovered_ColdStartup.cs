using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_ColdStartupPhase
{
    ColdStoresCompleted, FixedManagedCallbackRunning, InitialContextStopped, StackStopped,
    BucketsStopped, StringRepresentationStopped, KeywordsStopped, TagsStopped,
    ReferenceTableStopped, ReferenceRecordStopped, ClosureStopped, GlobalInternStopped,
    GlobalContextUnsupported, GlobalLookupUnsupported, GlobalTagUnsupported, GlobalNodeStopped,
    GlobalPopStopped, ManagedExceptionStopped, BorrowedStateUnavailable,
    NormalStartupEffectsCompleted
}
public readonly record struct New_StartupControlWord(int Value, uint Address);
public readonly record struct New_StartupStep(uint Address, string Operation);
public sealed record New_ColdStartupLimits
{
    public New_ColdStorageLimits Storage { get; init; } = new();
    public New_ContextArrayLimits Context { get; init; } = new();
    public long MaximumStackTableReferenceBytes { get; init; } = 16 * 1024 * 1024;
    public long MaximumNodeReferenceBytes { get; init; } = 4 * 1024 * 1024;
    internal void Validate()
    {
        Context.Validate();
        if (MaximumStackTableReferenceBytes is < 0 or > 64 * 1024 * 1024 || MaximumNodeReferenceBytes is < 0 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_ColdStartupLimits));
    }
}

/// <summary>NEW held recovery-frame identity. No native jmp_buf bytes, native jump, delegate or ready token.</summary>
public sealed class New_StartupRecoveryFrame
{
    internal New_StartupRecoveryFrame() { }
    public New_StartupRecoveryFrame? Previous { get; internal set; }
    public bool PreviousKnown { get; internal set; }
    public int? StatusAtD0 { get; internal set; }
    public New_StackPositionObservation SavedTop { get; internal set; }
    public New_StackPositionObservation SavedCbase { get; internal set; }
    public int? SavedAllowHooks { get; internal set; }
    public bool ResetAuxOnNormalReturn { get; internal set; }
    public bool NewActive { get; internal set; }
    public bool NewReleased { get; internal set; }
}

/// <summary>
/// Fixed cold startup normal effects with a separately labelled NEW managed control/lifetime boundary.
/// The only callback body is the concrete method below; no original GS/Lua or error reporter executes.
/// Non-normal component results keep their exact held prefix and active frame until NEW disposal.
/// </summary>
public sealed class Recovered_ColdStartup : IDisposable
{
    private readonly New_ColdStartupLimits _limits;
    private readonly int _stackArgument;
    private readonly List<New_StartupStep> _trace = new(64);
    private bool _disposed, _entered;
    private readonly New_StartupRecoveryFrame _frame = new();
    public Recovered_ColdStorage Storage { get; }
    public Recovered_ContextSelectionFragment Selection { get; }
    public New_StartupControlWord AllowHooksAtD0 { get; private set; }
    public New_StartupControlWord AuxiliaryAtE8 { get; private set; }
    public New_StartupRecoveryFrame? RecoveryAt28 { get; private set; }
    public uint RecoveryStoreAddress { get; private set; }
    public New_StartupRecoveryFrame Frame => _frame;
    public New_ColdStartupPhase Phase { get; private set; }
    public bool NewDisposed => _disposed;
    public bool NewManagedNormalControlBoundaryEntered { get; private set; }
    public bool FixedInitializerActuallyInvoked { get; private set; }
    public bool NativeExecutionOccurred => false;
    public int? OriginalProtectedReturn => null;
    public ulong? OriginalReceiverPointerReturn => null;
    public string? NewManagedExceptionType { get; private set; }
    public uint? UnreachedSourceAddress { get; private set; }
    public New_InitialContextOperation? InitialContext { get; private set; }
    public Recovered_ContextArrayOwner? Context => InitialContext?.CompletedArrayOwner;
    public New_StackInitializationResult? StackResult { get; private set; }
    public New_BucketInitialization? BucketOperation { get; private set; }
    public New_KeywordInitializationResult? KeywordResult { get; private set; }
    public New_TagResult? TagResult { get; private set; }
    public New_StackTablePushResult? ReferenceTableResult { get; private set; }
    public New_ReferenceSaveResult? ReferenceResult { get; private set; }
    public New_StartupClosureResult? ClosureResult { get; private set; }
    public New_StringInternResult? GlobalInternResult { get; private set; }
    public New_StringResizeOperation? GlobalResize { get; private set; }
    public New_TableNodeResult? GlobalNodeResult { get; private set; }
    public Recovered_TableAtF8f6e8? GlobalTable { get; private set; }
    public Recovered_StringAtF8ed61? GlobalKey { get; private set; }
    public New_StackPosition? CapturedGlobalTop { get; private set; }
    public bool GlobalPopped { get; private set; }
    public New_StartupStep[] NewCopyTrace() => _trace.ToArray();
    public long NewOwnedBackingBytes => Storage.NewOwnedBackingBytes + Storage.Tables.NewDetachedNodeMetadataBytes + (Context?.NewOwnedArrayBackingBytes ?? InitialContext?.NewOwnedArrayBackingBytes ?? 0) +
        (GlobalTable is { NewStorageReleased: false } table ? (table.NodesAt00?.NewStringValueReferenceBackingBytes ?? 0) + (table.NodesAt00?.NewNodeLinkBackingBytes ?? 0) : 0);

    private Recovered_ColdStartup(int rawStackArgument, New_ColdStartupLimits limits)
    {
        _limits = limits; _stackArgument = rawStackArgument;
        Storage = Recovered_ColdStorage.Recovered_CreateAtF8e5c8(limits.Storage);
        try
        {
            AllowHooksAtD0 = new(1, 0xf8e6f3); Step(0xf8e6f3, "cold allowhooks store");
            RecoveryAt28 = null; RecoveryStoreAddress = 0xf8e701; Step(0xf8e701, "cold recovery null store");
            AuxiliaryAtE8 = new(-1, 0xf8e70d); Step(0xf8e70d, "cold auxiliary store");
            Selection = Recovered_ContextSelectionFragment.Recovered_CreateColdAtF8e71b(); Step(0xf8e71b, "cold current-context store");
            Phase = New_ColdStartupPhase.ColdStoresCompleted;
        }
        catch { Storage.Dispose(); throw; } // NEW metadata-construction cleanup, not original allocator failure.
    }
    public static Recovered_ColdStartup NewCreateCold(int rawStackArgument = 10000, New_ColdStartupLimits? limits = null)
    {
        limits ??= new(); limits.Validate();
        // NEW pre-admission excludes negative raw inputs and nonpositive/wrapped caller-size results.
        // Later logical-size+40 wrap remains in the stack operation, after actual context creation.
        if (rawStackArgument < 0 || Recovered_StackArithmeticAtF88c20.Recovered_CallerSizeAtF8e3ac(rawStackArgument) <= 0)
            throw new ArgumentOutOfRangeException(nameof(rawStackArgument));
        return new(rawStackArgument, limits);
    }
    private void Step(uint address, string operation) => _trace.Add(new(address, operation));
    private bool Stop(New_ColdStartupPhase phase, uint address)
    { Phase = phase; UnreachedSourceAddress = address; return false; }
    public New_ColdStartupPhase NewRunFixedInitializer()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(Recovered_ColdStartup));
        if (_entered || Phase != New_ColdStartupPhase.ColdStoresCompleted) throw new InvalidOperationException("NEW terminal one-shot startup, without retry or callback substitution.");
        _entered = true;
        try
        {
            if (!Storage.NewAllResourcesLive)
            { Stop(New_ColdStartupPhase.BorrowedStateUnavailable, 0xf89bc4); return Phase; }
            _frame.SavedCbase = Storage.Stack.PositionAt20; Step(0xf89bc4, "save actual Cbase knownness");
            _frame.SavedTop = Storage.Stack.PositionAt00; Step(0xf89bd3, "save actual top knownness");
            _frame.ResetAuxOnNormalReturn = false;
            _frame.SavedAllowHooks = AllowHooksAtD0.Value; Step(0xf89be8, "save allowhooks");
            _frame.StatusAtD0 = 0; Step(0xf89bf1, "frame status zero");
            _frame.Previous = RecoveryAt28; _frame.PreviousKnown = true; Step(0xf89bff, "save previous frame identity");
            RecoveryAt28 = _frame; RecoveryStoreAddress = 0xf89c15; _frame.NewActive = true; Step(0xf89c15, "publish actual managed frame");
            if (AuxiliaryAtE8.Value < 0)
            {
                var current = Selection.SelectionAtD8.Observe();
                if (!current.Value.HasValue) { Stop(New_ColdStartupPhase.GlobalContextUnsupported, 0xf89c31); return Phase; }
                AuxiliaryAtE8 = new(current.Value.Value, 0xf89c3e); _frame.ResetAuxOnNormalReturn = true;
                Step(0xf89c31, "reread actual current context"); Step(0xf89c3e, "copy actual current into auxiliary");
            }
            // NEW managed normal control-flow boundary at the original _setjmp site. No fabricated _setjmp result.
            NewManagedNormalControlBoundaryEntered = true; Step(0xf89c55, "NEW managed control boundary; no native setjmp result");
            Phase = New_ColdStartupPhase.FixedManagedCallbackRunning;
            Step(0xf89c79, "invoke fixed implemented f8e38b body");
            if (!FixedInitializerAtF8e38b()) return Phase;
            RecoveryAt28 = _frame.Previous; RecoveryStoreAddress = 0xf89cc4; _frame.NewActive = false;
            Step(0xf89cc4, "restore actual previous frame");
            if (_frame.ResetAuxOnNormalReturn)
            { AuxiliaryAtE8 = new(-1, 0xf89cd5); Step(0xf89cd5, "restore auxiliary sentinel"); }
            Storage.Recovered_FinalThresholdAtF8e766(); Step(0xf8e766, "double same actual accounting into threshold");
            return Phase = New_ColdStartupPhase.NormalStartupEffectsCompleted;
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        {
            NewManagedExceptionType = error.GetType().Name;
            Phase = New_ColdStartupPhase.ManagedExceptionStopped;
            // NEW terminal exception outcome: earlier writes/frame/e8 remain. Original error codes/unwind are not asserted.
            return Phase;
        }
    }
    private bool FixedInitializerAtF8e38b()
    {
        FixedInitializerActuallyInvoked = true;
        int logicalSize = Recovered_StackArithmeticAtF88c20.Recovered_CallerSizeAtF8e3ac(_stackArgument);
        Step(0xf8e3ac, "derive original stack argument");
        InitialContext = Recovered_ContextArrayOwner.NewPrepareColdShared(Storage.Tables, Selection, _limits.Context);
        InitialContext.Begin(); Step(0xf8e3bf, "actual initial context begin");
        if (InitialContext.Phase != New_InitialContextPhase.TableHeaderPending ||
            InitialContext.NewAdvance(Storage.Tables) != New_InitialContextPhase.NormalInitialContextEffectsCompleted)
            return Stop(New_ColdStartupPhase.InitialContextStopped, 0xf8e50c);
        Step(0xf8e502, "actual initial context completed on same words");
        StackResult = Storage.Stack.Recovered_InitializeAtF88c20(logicalSize); Step(0xf8e518, "actual stack initialization");
        if (StackResult.Value.Outcome != New_StackInitializationOutcome.NormalInitializationEffectsCompleted) return Stop(New_ColdStartupPhase.StackStopped, 0xf8e51d);
        BucketOperation = Storage.Buckets.NewBeginAtF8e994(); Step(0xf8e524, "actual buckets initialization");
        if (BucketOperation.Result.Phase != New_BucketOperationPhase.FirstBucketPublished ||
            BucketOperation.NewAdvance(Storage.Buckets).Phase != New_BucketOperationPhase.NormalInitializationEffectsCompleted)
            return Stop(New_ColdStartupPhase.BucketsStopped, 0xf8e529);
        if (Storage.Buckets.NewEnableStringStorage(_limits.Storage.Strings) != New_StringEnableOutcome.Enabled)
            return Stop(New_ColdStartupPhase.StringRepresentationStopped, 0xf8e530);
        KeywordResult = Recovered_KeywordInitializationAtF9d5c4.Apply(Storage.Buckets); Step(0xf8e530, "actual keyword intern and markers");
        if (KeywordResult.Value.Outcome != New_KeywordInitializationOutcome.NormalLoopEffectsCompleted) return Stop(New_ColdStartupPhase.KeywordsStopped, 0xf9d611);
        TagResult = Storage.Tags.Recovered_InitializeAtF8fe40(); Step(0xf8e53c, "actual tag initialization");
        if (TagResult.Value.Outcome != New_TagOutcome.NormalInitializationCompleted) return Stop(New_ColdStartupPhase.TagsStopped, 0xf8e541);
        ReferenceTableResult = Storage.Stack.Recovered_PushNewTableAtF861af(_limits.MaximumStackTableReferenceBytes); Step(0xf8e548, "actual reference table push");
        if (ReferenceTableResult.Value.Outcome != New_StackTablePushOutcome.NormalPushEffectsCompleted) return Stop(New_ColdStartupPhase.ReferenceTableStopped, 0xf8e54d);
        ReferenceResult = Storage.References.Recovered_SaveAtF86477(1); Step(0xf8e559, "actual record zero save and pop");
        if (ReferenceResult.Value.Outcome != New_ReferenceSaveOutcome.NormalRecordSaved || ReferenceResult.Value.OriginalReferenceReturn != 0)
            return Stop(New_ColdStartupPhase.ReferenceRecordStopped, 0xf8e55e);
        ClosureResult = Storage.Closures.Recovered_PushErrorReporterAtF85b35(); Step(0xf8e571, "actual symbolic error-reporter closure push");
        if (ClosureResult.Value.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted) return Stop(New_ColdStartupPhase.ClosureStopped, 0xf8e576);
        Step(0xf8e584, "actual fixed global assignment");
        return FixedGlobalAtF86223();
    }
    private bool FixedGlobalAtF86223()
    {
        if (!ReferenceEquals(RecoveryAt28, _frame) || !_frame.NewActive || !NewManagedNormalControlBoundaryEntered)
            return Stop(New_ColdStartupPhase.GlobalContextUnsupported, 0xf86237);
        var observed = Storage.Stack.PositionAt00;
        if (!observed.IsKnown || observed.Position is not { } captured || captured.CellIndex <= 0)
            return Stop(New_ColdStartupPhase.GlobalPopStopped, 0xf86237);
        CapturedGlobalTop = captured; Step(0xf86237, "capture actual top before intern");
        var start = Storage.Buckets.NewBeginStringAtF8ed61("_ERRORMESSAGE"u8);
        GlobalResize = start.Operation; GlobalInternResult = start.Operation is null ? start.Result : start.Operation.NewAdvance(Storage.Buckets);
        Step(0xf8624c, "actual fixed-name intern and required resize");
        if (GlobalInternResult.Value.Outcome is not (New_StringInternOutcome.NewObjectReturned or New_StringInternOutcome.ExistingObjectReturned))
            return Stop(New_ColdStartupPhase.GlobalInternStopped, 0xf86251);
        GlobalKey = GlobalInternResult.Value.ManagedNormalReturn!;
        if (Selection.SelectionAtD8.Observe().Value != 0 || AuxiliaryAtE8.Value != 0 || Context is null ||
            !ReferenceEquals(Context.Selection, Selection)) return Stop(New_ColdStartupPhase.GlobalContextUnsupported, 0xf929d3);
        var array = Context.ArrayAtE0;
        var table = array.ObserveTableAt00(0);
        if (!table.IsKnown || table.Table is null || !ReferenceEquals(table.Table, InitialContext!.ProducedTable))
            return Stop(New_ColdStartupPhase.GlobalContextUnsupported, 0xf928c1);
        GlobalTable = table.Table;
        var lookup = Recovered_TableNodeStrings.Recovered_LookupAtF8f2c6(Storage.Tables, GlobalTable, GlobalKey);
        if (!lookup.ReturnsOriginalNilSingleton) return Stop(New_ColdStartupPhase.GlobalLookupUnsupported, 0xf928e2);
        // f928fc current0 skips fallback; on miss, f9293e checks the actual dependency pointer before nil return.
        for (int b = 8; b < 16; b++)
            if (array.ObserveByte(0, b) != new New_ContextByteObservation(0, New_ContextByteKind.SourceZero))
                return Stop(New_ColdStartupPhase.GlobalContextUnsupported, 0xf9293e);
        Step(0xf92c67, "actual context-zero lookup returned original nil identity");
        // Actual nil singleton type1 -> tag1. Its method must originate in the actual row-clearing operation.
        var rows = Storage.Tags.ObservedTableAt88;
        if (Storage.Tags.NewColdNullTableStore != 0xf8e660 || TagResult?.Outcome != New_TagOutcome.NormalInitializationCompleted || rows is null)
            return Stop(New_ColdStartupPhase.GlobalTagUnsupported, 0xf92c74);
        for (int b = 32; b < 40; b++)
            if (rows.ObserveByte(1, b) != new New_TagByteObservation(0, New_TagByteKind.SourceNull))
                return Stop(New_ColdStartupPhase.GlobalTagUnsupported, 0xf92c91);
        Step(0xf92c91, "read actual tag1 SourceNull method");
        // Re-read actual selected context/table at the source insertion point, never substitute RootAt50.
        if (Selection.SelectionAtD8.Observe().Value != 0 || !ReferenceEquals(Context.ArrayAtE0.ObserveTableAt00(0).Table, GlobalTable))
            return Stop(New_ColdStartupPhase.GlobalContextUnsupported, 0xf92cf4);
        GlobalNodeResult = Recovered_TableNodeStrings.Recovered_WriteClosureAtF8f9bc(Storage.Tables, GlobalTable, GlobalKey,
            Storage.Closures, _limits.MaximumNodeReferenceBytes);
        if (GlobalNodeResult.Value.Outcome != New_TableNodeOutcome.NormalNilMainValueCopied)
            return Stop(New_ColdStartupPhase.GlobalNodeStopped, GlobalNodeResult.Value.StoppedBeforeAddress ?? 0xf92d36);
        Step(0xf92d50, "actual key and same closure TValue copied");
        if (!Storage.Stack.Recovered_GlobalPopAtF8626f(captured)) return Stop(New_ColdStartupPhase.GlobalPopStopped, 0xf8626f);
        GlobalPopped = true; Step(0xf8626f, "store captured top minus sixteen; retain old cell");
        return true;
    }
    public void Dispose()
    {
        if (_disposed) return;
        // NEW exact ownership cleanup. Tables release first, so incomplete initial-context disposal cannot
        // silently roll accounting back through its optional per-operation Cancel path.
        Storage.Dispose(); InitialContext?.NewArrayOwnerForAggregate?.NewReleaseAfterOwnedTableCleanup(); InitialContext?.Dispose();
        _frame.NewActive = false; _frame.NewReleased = true;
        _disposed = true; // source frame/e8/scalar history is retained, never called original unwind.
    }
}
