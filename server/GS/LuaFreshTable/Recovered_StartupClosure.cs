using System.Buffers.Binary;
using System.Runtime.CompilerServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableOwner
{
    internal void Recovered_ClosureChargeAtF89d68() => _b0 = unchecked(_b0 + 32UL);
}
public enum New_ClosureByteKind : byte { Unknown, SourceScalar, SourceNullPointer, ManagedReference, SymbolicFunction }
public readonly record struct New_ClosureByteObservation(byte? Value, New_ClosureByteKind Kind);
public enum Recovered_StartupFunctionIdentity { ErrorReporterAtF8e328, BaseAlertAtF950f4, BaseErrorMessageAtF95143, BaseCallAtF95ce0, BaseCollectGarbageAtF95a5a, BaseCopyTagMethodsAtF956f1, BaseDoFileAtF95c7e, BaseDoStringAtF95bdd, BaseErrorAtF95559, BaseForEachAtF96181, BaseForEachIAtF9609b, BaseGcInfoAtF959d5, BaseGetGlobalAtF955e5, BaseGetTagMethodAtF95951, BaseGlobalsAtF95754, BaseNewTagAtF956c2, BaseNextAtF95aef, BasePrintAtF952cf, BaseRawGetAtF957bc, BaseRawSetAtF95807, BaseSetGlobalAtF95599, BaseSetTagAtF95665, BaseSetTagMethodAtF95863, BaseTagAtF95620, BaseToNumberAtF953e8, BaseToStringAtF95ebd, BaseTypeAtF95a98, BaseAssertAtF9625f, BaseGetNAtF962d1, BaseSortAtF96a7e, BaseTInsertAtF9631b, BaseTRemoveAtF96428, BaseUsePackAtF96539, BaseCurPackAtF965c4, CompatibilityDeprecatedAtF96b0c, HostErrorMessageAtF98d65, HostClockAtF9887e, HostDateAtF98ad8, HostDebugAtF98cb1, HostExecuteAtF98725, HostExitAtF98c7a, HostGetEnvAtF9883b, HostRemoveAtF98766, HostRenameAtF987a8, HostSetLocaleAtF98bce, HostTmpNameAtF9880c, UserdataAppendToAtF97c97, UserdataCloseFileAtF97973, UserdataFlushAtF9867e, UserdataOpenFileAtF97a65, UserdataReadAtF98157, UserdataReadFromAtF97c4b, UserdataSeekAtF9855b, UserdataWriteAtF983fa, UserdataWriteToAtF97c71 }
public readonly record struct New_ClosureRootObservation(bool IsKnown, Recovered_ClosureAtF89ce4? Closure, uint? SourceStoreAddress);
public readonly record struct New_StackClosureObservation(bool IsKnown, Recovered_ClosureAtF89ce4? Closure);

/// <summary>Actual 32-byte zero-upvalue closure. Source function identity is data; no executable delegate exists.</summary>
public sealed partial class Recovered_ClosureAtF89ce4
{
    private byte[]? _bytes, _known;
    private Recovered_ClosureAtF89ce4? _next, _mark;
    private Recovered_StartupFunctionIdentity? _function;
    internal Recovered_ClosureAtF89ce4() { _bytes = new byte[32]; _known = new byte[32]; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => (_bytes?.LongLength ?? 0) + (_known?.LongLength ?? 0) + NewOneUpvalueReferenceBackingBytes + NewUserdataUpvalueReferenceBackingBytes;
    public Recovered_ClosureAtF89ce4? NextAt08 { get { RequireLive(); return _next; } }
    public Recovered_ClosureAtF89ce4? MarkAt10 { get { RequireLive(); return _mark; } }
    public Recovered_StartupFunctionIdentity? FunctionAt00 { get { RequireLive(); return _function; } }
    public ushort? KindAt18 => ReadWord(24);
    public ushort? UpvalueCountAt1A => ReadWord(26);
    public New_ClosureByteObservation ObserveByte(int offset)
    {
        RequireLive(); if (offset < 0 || offset >= _bytes!.Length) throw new ArgumentOutOfRangeException(nameof(offset));
        var kind = (New_ClosureByteKind)_known![offset];
        return new(kind is New_ClosureByteKind.SourceScalar or New_ClosureByteKind.SourceNullPointer ? _bytes![offset] : null, kind);
    }
    private ushort? ReadWord(int offset)
    { RequireLive(); return _known![offset] == (byte)New_ClosureByteKind.SourceScalar ? BinaryPrimitives.ReadUInt16LittleEndian(_bytes!.AsSpan(offset)) : null; }
    internal void Recovered_SetNextAtF89d29(Recovered_ClosureAtF89ce4? next)
    {
        _next = next;
        if (next is null) _bytes!.AsSpan(8, 8).Clear();
        Array.Fill(_known!, (byte)(next is null ? New_ClosureByteKind.SourceNullPointer : New_ClosureByteKind.ManagedReference), 8, 8);
    }
    internal void Recovered_MarkAtF89d41() { _mark = this; Array.Fill(_known!, (byte)New_ClosureByteKind.ManagedReference, 16, 8); }
    internal void Recovered_ZeroUpvaluesAtF89d4e() => WriteWord(26, 0);
    internal void Recovered_FunctionAtF924c8()
    { _function = Recovered_StartupFunctionIdentity.ErrorReporterAtF8e328; Array.Fill(_known!, (byte)New_ClosureByteKind.SymbolicFunction, 0, 8); }
    internal void Recovered_KindAtF924cf() => WriteWord(24, 1);
    private void WriteWord(int offset, ushort value)
    { BinaryPrimitives.WriteUInt16LittleEndian(_bytes!.AsSpan(offset), value); Array.Fill(_known!, (byte)New_ClosureByteKind.SourceScalar, offset, 2); }
    private void RequireLive() { if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_ClosureAtF89ce4)); }
    internal void NewRelease() { NewReleaseOneUpvalue(); NewReleaseUserdataUpvalue(); _bytes = null; _known = null; _next = null; _mark = null; _function = null; }
}

public sealed partial class Recovered_StackCells
{
    private Recovered_ClosureAtF89ce4?[]? _closureReferences;
    public long NewStackClosureReferenceBackingBytes => (_closureReferences?.LongLength ?? 0) * IntPtr.Size;
    public New_StackClosureObservation NewObserveClosureReference(int cell)
    { Check(cell); return _cellWriteKinds is not null && (_cellWriteKinds[cell] & 4) != 0 ? new(true, _closureReferences![cell]) : new(false, null); }
    internal void NewAllocateClosureReferenceBacking()
    {
        Check(0); if (_closureReferences is not null) return;
        // Front-load every required allocation before native-order object publication and charge.
        var references = new Recovered_ClosureAtF89ce4?[Capacity];
        NewAllocateTableReferenceBacking(); _closureReferences = references;
    }
    private void NewDropClosureReferenceForTableWrite(int cell)
    { if (_closureReferences is not null) _closureReferences[cell] = null; if (_cellWriteKinds is not null) _cellWriteKinds[cell] &= unchecked((byte)~4); }
    private void NewReleaseStackClosureReferences() => _closureReferences = null;
    internal void Recovered_StoreClosureAtF92445(int cell, Recovered_ClosureAtF89ce4 closure)
    { NewDropUserdataReferenceForOtherWrite(cell); NewDropStringReferenceForOtherWrite(cell); _tableReferences![cell] = null; _closureReferences![cell] = closure; _cellWriteKinds![cell] = (byte)((_cellWriteKinds[cell] & ~33) | 4); }
    internal void Recovered_StoreClosureTypeAtF92450(int cell)
    { BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(cell * 16), 5); _cellWriteKinds![cell] |= 2; }
}

public enum New_StartupClosureOutcome
{
    NormalClosurePushEffectsCompleted, RootNotInitialized, SharedOwnerUnavailable,
    StackUnavailable, PreviousCallIncomplete, ClosureBudgetRejected, MetadataBudgetRejected,
    ManagedAllocationFailed, SharedStateChanged, PendingOriginalErrorAtF89a38,
    PendingOriginalErrorAtF89a75, UnsupportedStackStateAfterPublication
}
public readonly record struct New_StartupClosureResult(New_StartupClosureOutcome Outcome,
    Recovered_ClosureAtF89ce4? Closure, bool RootPublished, bool CounterWritten,
    bool TopMinusZeroWritten, bool PayloadWritten, bool TypeWritten, bool LimitWritten,
    bool TopAdvanced, bool FunctionWritten, bool KindWritten)
{
    public bool NativeExecutionOccurred => false;
    public ulong? OriginalPointerReturn => null;
}
public sealed record New_StartupClosureLimits
{
    public int MaximumHeldClosures { get; init; } = 4096;
    public long MaximumOwnedBackingBytes { get; init; } = 1024 * 1024;
    public long MaximumStackReferenceBackingBytes { get; init; } = 16 * 1024 * 1024;
    internal void Validate()
    {
        if (MaximumHeldClosures is < 1 or > 65536 || MaximumOwnedBackingBytes is < 0 or > 16 * 1024 * 1024 ||
            MaximumStackReferenceBackingBytes is < 0 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_StartupClosureLimits));
    }
}

/// <summary>NEW exclusive ownership of the actual +48 chain. It borrows the same stack/TableOwner accounting.</summary>
public sealed partial class Recovered_StartupClosureOwner : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_TableOwner, Recovered_StartupClosureOwner> Claims = new();
    private readonly New_StartupClosureLimits _limits;
    private bool _disposed, _rootKnown, _stopped;
    private Recovered_ClosureAtF89ce4? _head;
    private uint? _rootStore;
    private int _count;
    private Recovered_StartupClosureOwner(Recovered_StackStorageOwner stack, New_StartupClosureLimits limits) { Stack = stack; _limits = limits; }
    public Recovered_StackStorageOwner Stack { get; }
    public Recovered_TableOwner Tables => Stack.Tables;
    public New_ClosureRootObservation RootAt48 { get { RequireLive(); return new(_rootKnown, _head, _rootStore); } }
    public long NewOwnedBackingBytes => _disposed ? 0 : NewSumHeldClosureBacking();
    public int NewHeldClosureCount => _disposed ? 0 : _count;
    public bool NewDisposed => _disposed;
    public static Recovered_StartupClosureOwner NewUninitialized(Recovered_StackStorageOwner stack, New_StartupClosureLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(stack); limits ??= new(); limits.Validate();
        if (stack.NewDisposed || stack.Tables.NewTagMutationUnavailable) throw new InvalidOperationException("Borrowed state is unavailable.");
        var result = new Recovered_StartupClosureOwner(stack, limits);
        lock (ClaimLock) { if (Claims.TryGetValue(stack.Tables, out _)) throw new InvalidOperationException("NEW exclusive closure fragment already held."); Claims.Add(stack.Tables, result); }
        return result;
    }
    /// <summary>Execute precisely the proved receiver +48 null producer. Other receiver initialization is not implied.</summary>
    public void Recovered_InitializeAtF8e648()
    {
        RequireLive(); if (Stack.NewDisposed || Tables.NewTagMutationUnavailable) throw new InvalidOperationException("Borrowed state is unavailable.");
        if (_rootKnown) throw new InvalidOperationException("NEW fresh-only initialization admission.");
        _head = null; _rootKnown = true; _rootStore = 0xf8e648;
    }
    /// <summary>Only the actual startup n=0 / fixed f8e328 identity. No executable or caller-provided function token.</summary>
    public New_StartupClosureResult Recovered_PushErrorReporterAtF85b35()
    {
        RequireLive();
        if (_stopped) return Result(New_StartupClosureOutcome.PreviousCallIncomplete);
        if (Stack.NewDisposed || Tables.NewTagMutationUnavailable) return Result(New_StartupClosureOutcome.SharedOwnerUnavailable);
        if (!_rootKnown) return Result(New_StartupClosureOutcome.RootNotInitialized);
        if (!Stack.NewClosureStackAdmission(out var initial)) return Result(New_StartupClosureOutcome.StackUnavailable);
        if (_count >= _limits.MaximumHeldClosures || NewOwnedBackingBytes + 64 > _limits.MaximumOwnedBackingBytes)
            return Result(New_StartupClosureOutcome.ClosureBudgetRejected);
        long referenceBytes = checked((long)initial.Storage.Capacity * (2 * IntPtr.Size + 1));
        if (referenceBytes > _limits.MaximumStackReferenceBackingBytes) return Result(New_StartupClosureOutcome.MetadataBudgetRejected);
        ulong priorB0 = Tables.LastSourceAccountedAtB0; var priorTableRoot = Tables.RootAt50;
        Recovered_ClosureAtF89ce4 closure;
        try { initial.Storage.NewAllocateClosureReferenceBacking(); closure = new(); }
        catch (OutOfMemoryException) { return Result(New_StartupClosureOutcome.ManagedAllocationFailed); }
        if (Stack.NewDisposed || Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != priorB0 ||
            !ReferenceEquals(Tables.RootAt50, priorTableRoot) || !Stack.NewClosureStackAdmission(out var current) || current != initial)
        { closure.NewRelease(); return Result(New_StartupClosureOutcome.SharedStateChanged); }
        // f89ce4(0): real 32-byte object. No GC call; no required allocation follows this publication.
        closure.Recovered_SetNextAtF89d29(_head);
        _head = closure; _rootStore = 0xf89d35; _count++;
        closure.Recovered_MarkAtF89d41(); closure.Recovered_ZeroUpvaluesAtF89d4e();
        Tables.Recovered_ClosureChargeAtF89d68();
        var push = Stack.Recovered_PushZeroUpvalueClosureAtF923d3(closure);
        if (push.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted)
        { _stopped = true; return push; }
        // The wrapper writes these ONLY after f923ae has returned normally.
        closure.Recovered_FunctionAtF924c8(); closure.Recovered_KindAtF924cf();
        return push with { FunctionWritten = true, KindWritten = true };
    }
    private static New_StartupClosureResult Result(New_StartupClosureOutcome outcome) => new(outcome, null, false, false, false, false, false, false, false, false, false);
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_StartupClosureOwner)); }
    public void Dispose()
    {
        if (_disposed) return;
        var node = _head;
        while (node is not null) { var next = node.NextAt08; node.NewRelease(); node = next; }
        _head = null; _count = 0; _disposed = true;
        lock (ClaimLock) Claims.Remove(Tables);
        // NEW own-buffer disposal. Stack references can still identify released objects; borrowed tables/accounting survive.
    }
}

public sealed partial class Recovered_StackStorageOwner
{
    public long NewStackClosureReferenceBackingBytes => _cells?.NewStackClosureReferenceBackingBytes ?? 0;
    internal bool NewClosureStackAdmission(out New_StackPosition position)
    { position = default; return !_disposed && !_newStackPushStopped && TryOwnStackPosition(_position00, out position); }
    internal New_StartupClosureResult Recovered_PushZeroUpvalueClosureAtF923d3(Recovered_ClosureAtF89ce4 closure)
    {
        // f923d3 re-reads actual top after allocation; n=0 still executes the source top-minus-zero store.
        if (!TryOwnStackPosition(_position00, out var top)) return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure);
        _position00 = new(true, top, 0xf923ef);
        // Original descending copy loop has zero iterations for this actual startup call.
        if (!TryOwnStackPosition(_position00, out var payloadTop)) return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure, true);
        payloadTop.Storage.Recovered_StoreClosureAtF92445(payloadTop.CellIndex, closure);
        if (!TryOwnStackPosition(_position00, out var typeTop)) return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure, true, true);
        typeTop.Storage.Recovered_StoreClosureTypeAtF92450(typeTop.CellIndex);
        if (!TryOwnStackPosition(_position00, out var comparedTop) || !TryOwnStackPosition(_limit10, out var limit))
            return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure, true, true, true);
        if (comparedTop == limit)
        {
            // Existing f88cca(1) first-full boundary. It is an error prefix, not successful capacity growth.
            if (_size18.Value is not int size) return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure, true, true, true);
            if (limit.CellIndex > (long)unchecked(size - 1)) return Stop(New_StartupClosureOutcome.PendingOriginalErrorAtF89a75, closure, true, true, true);
            int expanded = checked(limit.CellIndex + 40);
            if (expanded >= _cells!.Capacity) return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure, true, true, true);
            _limit10 = new(true, _cells.GetPosition(expanded), 0xf88d5f);
            return Stop(New_StartupClosureOutcome.PendingOriginalErrorAtF89a38, closure, true, true, true, true);
        }
        // f9247f independently re-reads top before its final +16 store.
        if (!TryOwnStackPosition(_position00, out var finalTop) || finalTop.CellIndex + 1 >= _cells!.Capacity)
            return Stop(New_StartupClosureOutcome.UnsupportedStackStateAfterPublication, closure, true, true, true);
        _position00 = new(true, _cells.GetPosition(finalTop.CellIndex + 1), 0xf9248a);
        return new(New_StartupClosureOutcome.NormalClosurePushEffectsCompleted, closure, true, true, true, true, true, false, true, false, false);
    }
    private New_StartupClosureResult Stop(New_StartupClosureOutcome outcome, Recovered_ClosureAtF89ce4 closure,
        bool minusZero = false, bool payload = false, bool type = false, bool limit = false)
    { _newStackPushStopped = true; return new(outcome, closure, true, true, minusZero, payload, type, limit, false, false, false); }
}
