using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaFreshTable;

namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_ContextByteKind : byte { Unknown, ObservedByte, ObservedNull, SourceZero, SourceNull, ManagedTable }
public readonly record struct New_ContextByteObservation(byte? Value, New_ContextByteKind Kind);
public readonly record struct New_ContextTableObservation(bool IsKnown, Recovered_TableAtF8f6e8? Table);
/// <summary>Explicit +08..+17 observations and a typed +00 observation. Arrays are copied on import.</summary>
public sealed record New_ContextSlotObservation(ReadOnlyMemory<byte> BytesAt08, ReadOnlyMemory<byte> KnownAt08,
    bool TableIsKnown, Recovered_TableAtF8f6e8? Table);
public sealed record New_ContextArrayLimits
{
    public int MaximumCapacity { get; init; } = 65536;
    public long MaximumBackingBytes { get; init; } = 8 * 1024 * 1024;
    public long MaximumGrowthPeakBytes { get; init; } = 16 * 1024 * 1024;
    internal void Validate()
    {
        if (MaximumCapacity is < 1 or > 1048576 || MaximumBackingBytes is < 0 or > 128 * 1024 * 1024 ||
            MaximumGrowthPeakBytes < MaximumBackingBytes || MaximumGrowthPeakBytes > 256 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_ContextArrayLimits));
    }
}

/// <summary>Actual 24-byte entries, byte evidence, and managed table identities. No native addresses.</summary>
public sealed class Recovered_ContextArrayBuffer
{
    private byte[]? _bytes, _kinds;
    private Recovered_TableAtF8f6e8?[]? _tables;
    internal Recovered_ContextArrayBuffer(int capacity)
    {
        Capacity = capacity; _bytes = new byte[checked(capacity * 24)]; _kinds = new byte[_bytes.Length];
        _tables = new Recovered_TableAtF8f6e8?[capacity];
    }
    public int Capacity { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => _bytes is null ? 0 : BackingFor(Capacity);
    public static long BackingFor(int capacity)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        return checked((48L + IntPtr.Size) * capacity);
    }
    public New_ContextByteObservation ObserveByte(int index, int offset)
    {
        Check(index, offset); var kind = (New_ContextByteKind)_kinds![index * 24 + offset];
        return new(kind is New_ContextByteKind.Unknown or New_ContextByteKind.ManagedTable ? null : _bytes![index * 24 + offset], kind);
    }
    public New_ContextTableObservation ObserveTableAt00(int index)
    {
        Check(index, 0); return new(_kinds![index * 24] != 0, _tables![index]);
    }
    internal void Import(int index, New_ContextSlotObservation observation)
    {
        observation.BytesAt08.Span.CopyTo(_bytes!.AsSpan(index * 24 + 8, 16));
        for (int i = 0; i < 16; i++) if (observation.KnownAt08.Span[i] != 0)
            _kinds![index * 24 + 8 + i] = (byte)New_ContextByteKind.ObservedByte;
        if (observation.TableIsKnown) SetTable(index, observation.Table, New_ContextByteKind.ObservedNull);
    }
    internal void CopyPrefixFrom(Recovered_ContextArrayBuffer old, int count)
    {
        old._bytes!.AsSpan(0, checked(count * 24)).CopyTo(_bytes);
        old._kinds!.AsSpan(0, checked(count * 24)).CopyTo(_kinds);
        Array.Copy(old._tables!, _tables!, count);
    }
    internal void SetTable(int index, Recovered_TableAtF8f6e8? table, New_ContextByteKind nullKind = New_ContextByteKind.SourceNull)
    {
        Check(index, 0); _tables![index] = table;
        if (table is null) _bytes!.AsSpan(index * 24, 8).Clear();
        Array.Fill(_kinds!, (byte)(table is null ? nullKind : New_ContextByteKind.ManagedTable), index * 24, 8);
    }
    internal void SourceZero(int index, int offset, int size)
    {
        Check(index, offset); _bytes!.AsSpan(index * 24 + offset, size).Clear();
        Array.Fill(_kinds!, (byte)New_ContextByteKind.SourceZero, index * 24 + offset, size);
    }
    private void Check(int index, int offset)
    {
        if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_ContextArrayBuffer));
        if (index < 0 || index >= Capacity || offset < 0 || offset >= 24) throw new ArgumentOutOfRangeException();
    }
    internal void NewRelease() { _bytes = null; _kinds = null; _tables = null; }
}

public enum New_ContextArrayAdmission
{
    Started, UnobservedCount, CountOutsideManagedArray, AliasedReceiverOutput,
    CapacityBudgetRejected, BackingBudgetRejected, GrowthPeakBudgetRejected, ManagedAllocationFailed,
    AnotherOperationPending, TerminalPrefixCannotRetry, BorrowedTableOwnerUnavailable
}
public enum New_ContextArrayPhase
{
    TableHeaderPending, TableAdmissionUnavailable, TableNodeUnavailable,
    WordObservationUnavailable, DependencyChanged, ManagedNormalCompletion,
    CancelledIncompletePrefix, CancelledByNewDisposal
}
public readonly record struct New_ContextArrayBeginResult(New_ContextArrayAdmission Admission, New_ContextArrayOperation? Operation);
public readonly record struct New_ContextArrayEvent(uint Address, string Effect);

public sealed class New_ContextArrayOperation
{
    internal readonly Recovered_ContextArrayOwner Owner;
    internal readonly New_ObservedContextWord? NewOutput;
    internal readonly List<New_ContextArrayEvent> Events = new(16);
    internal New_FreshTableOperation? TableOperation;
    internal New_WordObservation ExpectedCount, ExpectedSelection;
    internal New_ContextArrayOperation(Recovered_ContextArrayOwner owner, New_ObservedContextWord? newOutput)
    { Owner = owner; NewOutput = newOutput; }
    public New_ContextArrayPhase Phase { get; internal set; }
    public int? OriginalReturn => Phase == New_ContextArrayPhase.ManagedNormalCompletion ? 0 : null;
    public bool NativeExecutionOccurred => false;
    public int? SelectedIndex { get; internal set; }
    public Recovered_ContextWordResult? WordPublication { get; internal set; }
    public Recovered_ContextWordResult? FinalOutput { get; internal set; }
    public New_FreshTableAdmission? TableAdmission { get; internal set; }
    public New_FreshTablePhase? TablePhase => TableOperation?.Phase;
    public Recovered_TableAtF8f6e8? PublishedTable => TableOperation?.Table;
    public IReadOnlyList<New_ContextArrayEvent> Trace => Events.AsReadOnly();
    public New_ContextArrayPhase NewAdvance(Recovered_ContextArrayOwner owner) => owner.Advance(this);
    public void NewCancel(Recovered_ContextArrayOwner owner) => owner.Cancel(this, false);
}

/// <summary>
/// NEW exclusive owner of an observed context array, borrowing the SAME two-word fragment and
/// table-root/accounting owner. It is neither a Lua receiver constructor nor a VM/registry.
/// External mutation of borrowed dependencies while this fragment is active is unsupported.
/// </summary>
public sealed partial class Recovered_ContextArrayOwner : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ContextSelectionFragment, Recovered_ContextArrayOwner> WordClaims = new();
    private static readonly ConditionalWeakTable<Recovered_TableOwner, Recovered_ContextArrayOwner> TableClaims = new();
    private readonly New_ContextArrayLimits _limits;
    private Recovered_ContextArrayBuffer _array;
    private New_ContextArrayOperation? _active;
    private bool _disposed, _terminal;
    private Recovered_ContextArrayOwner(Recovered_ContextSelectionFragment selection, Recovered_TableOwner tables,
        Recovered_ContextArrayBuffer array, New_ContextArrayLimits limits)
    { Selection = selection; Tables = tables; _array = array; _limits = limits; }
    public Recovered_ContextSelectionFragment Selection { get; }
    public Recovered_TableOwner Tables { get; }
    public Recovered_ContextArrayBuffer ArrayAtE0 { get { RequireLive(); return _array; } }
    public int CapacityAtDc { get { RequireLive(); return _array.Capacity; } }
    public long NewOwnedArrayBackingBytes => _array.NewOwnedBackingBytes;
    public bool NewDisposed => _disposed;
    public bool NewHasTerminalIncompletePrefix => _terminal;

    public static Recovered_ContextArrayOwner NewFromObservedArray(Recovered_ContextSelectionFragment selection,
        Recovered_TableOwner tables, int observedCapacity, IReadOnlyList<New_ContextSlotObservation> observations,
        New_ContextArrayLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(selection); ArgumentNullException.ThrowIfNull(tables); ArgumentNullException.ThrowIfNull(observations);
        limits ??= new(); limits.Validate();
        if (observedCapacity < 0 || observedCapacity > limits.MaximumCapacity || observations.Count != observedCapacity ||
            Recovered_ContextArrayBuffer.BackingFor(observedCapacity) > limits.MaximumBackingBytes)
            throw new ArgumentOutOfRangeException(nameof(observedCapacity));
        // Validate every reference against the actual held chain. A catalog/token/address cannot supply it.
        var owned = new HashSet<Recovered_TableAtF8f6e8>();
        for (var table = tables.RootAt50; table is not null; table = table.NextAt18)
        {
            if (!owned.Add(table) || owned.Count > 4096 || !table.FirstFreeAt10.IsKnown)
                throw new InvalidOperationException("NEW import requires the actual complete, acyclic table-owner chain.");
        }
        foreach (var slot in observations)
        {
            ArgumentNullException.ThrowIfNull(slot);
            if (slot.BytesAt08.Length != 16 || slot.KnownAt08.Length != 16) throw new ArgumentException("Expected sixteen payload bytes and evidence bytes.");
            foreach (byte known in slot.KnownAt08.Span) if (known > 1) throw new ArgumentException("Knownness must be 0 or 1.");
            if (slot.Table is not null && (!slot.TableIsKnown || !owned.Contains(slot.Table)))
                throw new ArgumentException("Table is unknown or belongs to another owner.");
        }
        var array = new Recovered_ContextArrayBuffer(observedCapacity);
        try
        {
            for (int i = 0; i < observedCapacity; i++) array.Import(i, observations[i]);
            var owner = new Recovered_ContextArrayOwner(selection, tables, array, limits);
            lock (ClaimLock)
            {
                if (WordClaims.TryGetValue(selection, out _) || TableClaims.TryGetValue(tables, out _))
                    throw new InvalidOperationException("NEW exclusive fragment ownership is already held.");
                WordClaims.Add(selection, owner);
                try { TableClaims.Add(tables, owner); }
                catch { WordClaims.Remove(selection); throw; }
            }
            return owner;
        }
        catch { array.NewRelease(); throw; }
    }

    public New_ContextArrayBeginResult NewBeginAtF86a67(New_ObservedContextWord? newIndexOutput = null,
        New_ObservedContextWord? oldSelectionOutput = null)
    {
        RequireLive();
        if (_active is not null) return new(New_ContextArrayAdmission.AnotherOperationPending, null);
        if (_terminal) return new(New_ContextArrayAdmission.TerminalPrefixCannotRetry, null);
        if (Tables.NewDisposed || Tables.NewHasPendingTableRehash || (Tables.RootAt50 is not null && !Tables.RootAt50.FirstFreeAt10.IsKnown))
            return new(New_ContextArrayAdmission.BorrowedTableOwnerUnavailable, null);
        if (AliasesReceiver(newIndexOutput) || AliasesReceiver(oldSelectionOutput))
            return new(New_ContextArrayAdmission.AliasedReceiverOutput, null);
        var observedCount = Selection.CountAtD4.Observe().Value;
        if (!observedCount.HasValue) return new(New_ContextArrayAdmission.UnobservedCount, null);
        int count = observedCount.Value, capacity = _array.Capacity;
        if (count < 0 || count > capacity) return new(New_ContextArrayAdmission.CountOutsideManagedArray, null);
        int targetCapacity = capacity;
        if (count == capacity) targetCapacity = unchecked(capacity + capacity / 2 + 1);
        if (targetCapacity < 1 || targetCapacity > _limits.MaximumCapacity)
            return new(New_ContextArrayAdmission.CapacityBudgetRejected, null);
        long targetBytes = Recovered_ContextArrayBuffer.BackingFor(targetCapacity);
        if (targetBytes > _limits.MaximumBackingBytes) return new(New_ContextArrayAdmission.BackingBudgetRejected, null);
        if (count == capacity && targetBytes + _array.NewOwnedBackingBytes > _limits.MaximumGrowthPeakBytes)
            return new(New_ContextArrayAdmission.GrowthPeakBudgetRejected, null);
        New_ContextArrayOperation operation;
        Recovered_ContextArrayBuffer? grown = null;
        try
        {
            operation = new(this, newIndexOutput);
            if (count == capacity) grown = new(targetCapacity);
        }
        catch (OutOfMemoryException) { grown?.NewRelease(); return new(New_ContextArrayAdmission.ManagedAllocationFailed, null); }
        _active = operation;
        if (grown is not null)
        {
            grown.CopyPrefixFrom(_array, count); operation.Events.Add(new(0xf86b40, "copy three QWORDs per counted entry"));
            _array.NewRelease(); operation.Events.Add(new(0xf86b83, "NEW release of old actual array backing"));
            _array = grown; operation.Events.Add(new(0xf86b90, "publish actual array identity"));
            operation.Events.Add(new(0xf86b9e, "publish capacity"));
        }
        var words = Recovered_ContextProducerWords.Recovered_PublishAtF86ba4(Selection, oldSelectionOutput);
        operation.WordPublication = words;
        if (words.OldOutputWritten) operation.Events.Add(new(0xf86bb9, "old selection output"));
        if (words.Outcome != Recovered_ContextWordOutcome.ReachedF86bdc)
        { operation.Phase = New_ContextArrayPhase.WordObservationUnavailable; return new(New_ContextArrayAdmission.Started, operation); }
        operation.Events.Add(new(0xf86bc9, "current assigned from reread count"));
        operation.Events.Add(new(0xf86bd6, "count increment"));
        operation.SelectedIndex = words.SelectedIndex;
        operation.ExpectedCount = Selection.CountAtD4.Observe(); operation.ExpectedSelection = Selection.SelectionAtD8.Observe();
        operation.Events.Add(new(0xf86c11, "fresh table call boundary on the same table owner"));
        var tableBegin = Tables.NewBeginFreshAtF8f6e8(16);
        operation.TableAdmission = tableBegin.Admission; operation.TableOperation = tableBegin.Operation;
        operation.Phase = tableBegin.Operation is null ? New_ContextArrayPhase.TableAdmissionUnavailable : New_ContextArrayPhase.TableHeaderPending;
        return new(New_ContextArrayAdmission.Started, operation);
    }

    internal New_ContextArrayPhase Advance(New_ContextArrayOperation operation)
    {
        ValidateActive(operation);
        if (operation.Phase != New_ContextArrayPhase.TableHeaderPending)
            throw new InvalidOperationException("NEW incomplete boundary is terminal; it cannot be retried as source success.");
        if (Selection.CountAtD4.Observe() != operation.ExpectedCount || Selection.SelectionAtD8.Observe() != operation.ExpectedSelection ||
            Tables.NewDisposed || !ReferenceEquals(Tables.RootAt50, operation.TableOperation!.Table))
            return operation.Phase = New_ContextArrayPhase.DependencyChanged;
        var tablePhase = operation.TableOperation.NewAdvance(Tables);
        if (tablePhase != New_FreshTablePhase.ManagedNormalCompletion) return operation.Phase = New_ContextArrayPhase.TableNodeUnavailable;
        int index = operation.SelectedIndex!.Value;
        _array.SetTable(index, operation.TableOperation.ManagedNormalReturn!); operation.Events.Add(new(0xf86c16, "captured slot table publication"));
        _array.SourceZero(index, 20, 4); operation.Events.Add(new(0xf86c42, "slot +14 DWORD zero"));
        _array.SourceZero(index, 16, 4); operation.Events.Add(new(0xf86c72, "slot +10 DWORD zero"));
        _array.SourceZero(index, 8, 8); operation.Events.Add(new(0xf86ca2, "slot +08 QWORD zero"));
        operation.FinalOutput = Recovered_ContextProducerWords.Recovered_OutputAtF86caa(Selection, operation.NewOutput);
        if (operation.FinalOutput.Value.NewOutputWritten) operation.Events.Add(new(0xf86cbf, "new index output"));
        operation.Events.Add(new(0xf86cc1, "source literal return zero modeled"));
        operation.Phase = New_ContextArrayPhase.ManagedNormalCompletion; _active = null;
        return operation.Phase;
    }
    internal void Cancel(New_ContextArrayOperation operation, bool disposing)
    {
        ValidateActive(operation);
        // Actual pending table resource is released FIRST. A failure retains this operation and array.
        if (operation.TableOperation is not null) operation.TableOperation.NewCancel(Tables);
        operation.Phase = disposing ? New_ContextArrayPhase.CancelledByNewDisposal : New_ContextArrayPhase.CancelledIncompletePrefix;
        _active = null; _terminal = true;
        // Array publication and count/current prefix are deliberately retained, not rolled back.
    }
    private bool AliasesReceiver(New_ObservedContextWord? output) => output is not null &&
        (ReferenceEquals(output, Selection.CountAtD4) || ReferenceEquals(output, Selection.SelectionAtD8));
    private void ValidateActive(New_ContextArrayOperation operation)
    {
        RequireLive();
        if (!ReferenceEquals(operation.Owner, this) || !ReferenceEquals(operation, _active))
            throw new InvalidOperationException("NEW foreign, stale, cancelled or completed operation.");
    }
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_ContextArrayOwner)); }
    public void Dispose()
    {
        if (_disposed) return;
        if (_active is not null) Cancel(_active, true);
        _array.NewRelease(); _disposed = true;
        lock (ClaimLock) { WordClaims.Remove(Selection); TableClaims.Remove(Tables); }
        // Borrowed words/table owner survive. This is NEW array disposal, not VM destruction or GC.
    }
}
