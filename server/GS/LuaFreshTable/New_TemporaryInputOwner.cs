using System.Runtime.InteropServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

// Finite, internal NEW allocation fault points. No original allocator/EH is called.
internal enum New_StdioAllocationPoint { None, Lease, ProducerResult, ProducerOperation, OwnerReferences, ExternalBody, UserdataBuckets }
public enum New_TemporaryResourceRole { Input, Output }

/// <summary>NEW test-host resource. The mapped pin address is not a native FILE*, descriptor, or original stdin value.</summary>
public sealed class New_TemporaryInputOwner : IDisposable
{
    private readonly object _sync;
    private readonly Recovered_TableOwner _receiver;
    private FileStream? _input;
    private byte[]? _identity;
    private GCHandle _pin;
    private readonly int _offset;
    private int _borrows;
    private bool _revoked;
    private New_StdioAllocationPoint _newAllocationFailure;
    internal object NewSyncRoot => _sync;
    public New_TemporaryResourceRole NewRole { get; }
    public string NewTemporaryPath { get; }
    public bool NewRevoked { get { lock (_sync) return _revoked; } }
    public bool NewPhysicalResourceReleased { get { lock (_sync) return _input is null; } }
    public bool NewIdentityPinned { get { lock (_sync) return _pin.IsAllocated; } }
    public int NewBorrowCount { get { lock (_sync) return _borrows; } }
    public long NewOwnedIdentityBackingBytes { get { lock (_sync) return _identity?.LongLength ?? 0; } }
    public int NewPhysicalCloseCount { get; private set; }
    // No input read/write methods are exposed to the recovered initializer.
    private New_TemporaryInputOwner(Recovered_TableOwner receiver, int? mappedHashBit)
        : this(receiver, mappedHashBit, New_TemporaryResourceRole.Input, new object()) { }
    private New_TemporaryInputOwner(Recovered_TableOwner receiver, int? residue, New_TemporaryResourceRole role, object groupGate)
    {
        _receiver = receiver; _sync = groupGate; NewRole = role;
        int mask = role == New_TemporaryResourceRole.Input ? 1 : 3;
        if (residue is int selected && (selected < 0 || selected > mask)) throw new ArgumentOutOfRangeException(nameof(residue));
        string label = role == New_TemporaryResourceRole.Input ? "input" : "output";
        NewTemporaryPath = Path.Combine(Path.GetTempPath(), "jianxia2-owned-" + label + "-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            _input = new FileStream(NewTemporaryPath, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
            _identity = new byte[role == New_TemporaryResourceRole.Input ? 24 : 40]; _pin = GCHandle.Alloc(_identity, GCHandleType.Pinned);
            ulong first = unchecked((ulong)_pin.AddrOfPinnedObject().ToInt64());
            int offset = 0;
            if (residue is int wanted) while (((first + (uint)offset) >> 3 & (uint)mask) != (uint)wanted) offset += 8;
            if (offset < 0 || offset + 8 > _identity.Length) throw new InvalidOperationException("Mapped offset outside real backing.");
            _offset = offset;
        }
        catch { if (_pin.IsAllocated) _pin.Free(); _identity = null; _input?.Dispose(); _input = null; throw; }
    }
    public static New_TemporaryInputOwner NewCreateTemporaryInput(Recovered_TableOwner receiver, int? mappedHashBit = null)
    { ArgumentNullException.ThrowIfNull(receiver); if (receiver.NewTagMutationUnavailable) throw new InvalidOperationException("Receiver unavailable.");
      if (mappedHashBit is not null and not (0 or 1)) throw new ArgumentOutOfRangeException(nameof(mappedHashBit));
      return new(receiver, mappedHashBit); }
    /// <summary>A second real resource, explicitly output-role, in the validated input resource group. Initialization never performs content I/O.</summary>
    public static New_TemporaryInputOwner NewCreateTemporaryOutput(Recovered_TableOwner receiver, New_TemporaryInputOwner inputOwner, int? mappedHashResidue = null)
    {
        ArgumentNullException.ThrowIfNull(receiver); ArgumentNullException.ThrowIfNull(inputOwner);
        lock (inputOwner._sync)
        {
            if (inputOwner.NewRole != New_TemporaryResourceRole.Input || !inputOwner.Live(receiver))
                throw new InvalidOperationException("Live same-receiver input group required.");
            return new(receiver, mappedHashResidue, New_TemporaryResourceRole.Output, inputOwner._sync);
        }
    }
    public New_InputResourceLease NewAcquireLease(Recovered_TableOwner receiver)
    {
        lock (_sync)
        {
            if (!Live(receiver)) throw new InvalidOperationException("Foreign receiver or revoked temporary input owner.");
            NewBeforeAllocation(New_StdioAllocationPoint.Lease);
            var lease = new New_InputResourceLease(this, receiver);
            int committed = checked(_borrows + 1); // creation must succeed before any count publication
            _borrows = committed;
            return lease;
        }
    }
    internal void NewBeforeAllocation(New_StdioAllocationPoint point)
    {
        lock (_sync)
        {
            if (_newAllocationFailure != point) return;
            _newAllocationFailure = New_StdioAllocationPoint.None;
            throw new OutOfMemoryException("Injected failure at a NEW owned allocation boundary.");
        }
    }
    private bool Live(Recovered_TableOwner receiver) => ReferenceEquals(receiver, _receiver) && !_revoked && !receiver.NewTagMutationUnavailable && _input is not null && _pin.IsAllocated;
    internal bool TryAddress(Recovered_TableOwner receiver, out ulong address)
    {
        lock (_sync) { address = 0; if (!Live(receiver)) return false; address = unchecked((ulong)_pin.AddrOfPinnedObject().ToInt64()) + (uint)_offset; return true; }
    }
    internal void Release()
    { lock (_sync) { if (_borrows <= 0) throw new InvalidOperationException("Lease released twice."); _borrows--; Cleanup(); } }
    private void Cleanup()
    {
        if (!_revoked || _borrows != 0) return;
        if (_input is not null) { _input.Dispose(); _input = null; NewPhysicalCloseCount++; }
        if (_pin.IsAllocated) _pin.Free(); _identity = null;
    }
    public void Dispose() { lock (_sync) { _revoked = true; Cleanup(); } }
}
public sealed class New_InputResourceLease : IDisposable
{
    private New_TemporaryInputOwner? _owner;
    private readonly Recovered_TableOwner _receiver;
    internal New_InputResourceLease(New_TemporaryInputOwner owner, Recovered_TableOwner receiver) { _owner = owner; _receiver = receiver; }
    public bool NewReleased => _owner is null;
    internal object? NewResourceGate => _owner?.NewSyncRoot;
    internal New_TemporaryResourceRole? NewRole => _owner?.NewRole;
    public bool NewTryObserveMappedAddress(out ulong address)
    { address = 0; return _owner is { } owner && owner.TryAddress(_receiver, out address); }
    internal New_InputResourceLease? NewBorrowFor(Recovered_TableOwner receiver)
    {
        if (!ReferenceEquals(receiver, _receiver) || _owner is not { } owner || !owner.TryAddress(receiver, out _)) return null;
        return owner.NewAcquireLease(receiver);
    }
    internal void NewBeforeProducerAllocation(New_StdioAllocationPoint point)
    {
        var owner = _owner ?? throw new InvalidOperationException("Released preparation lease.");
        owner.NewBeforeAllocation(point);
    }
    internal bool NewSameResource(New_InputResourceLease other) => _owner is not null && ReferenceEquals(_owner, other._owner) && ReferenceEquals(_receiver, other._receiver);
    public void Dispose() { var owner = Interlocked.Exchange(ref _owner, null); owner?.Release(); }
}
