using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.OwnedByteString.Tests")]
namespace Jianxia2.Server.GS.Adaptations;

/// <summary>NEW bounded managed adaptation for the two proved empty-value
/// operations. Callers own this object and serialize its use and disposal.
/// Native string bytes/pointers, capacity and lifetime are not represented.</summary>
public sealed class New_OwnedByteString : IDisposable
{
    private byte[]? _backing;
    private long _managedCommitVersion;
    private readonly New_ByteStringTestFaults? _testFaults;

    private New_OwnedByteString(byte[] backing, New_ByteStringTestFaults? faults)
    {
        _backing = backing;
        _testFaults = faults;
        _managedCommitVersion = 1;
    }

    /// <summary>NEW normal-completion semantics for the import called at
    /// 0x4d90aa. Allocates owned managed storage; never invokes that import.</summary>
    public static New_OwnedByteString New_DefaultAt4d90aa() => Create(null);

    private static New_OwnedByteString Create(New_ByteStringTestFaults? faults)
    {
        byte[] candidate = PrepareEmptyBacking(faults);
        try { return new New_OwnedByteString(candidate, faults); }
        catch { Array.Clear(candidate); throw; }
    }

    /// <summary>NEW separate assignment mapped to 0x4d9b7e. The bounded argument
    /// must contain a zero first byte. Bytes after that terminator are ignored.
    /// Every accepted call prepares a fresh backing before commit and returns
    /// this same object. A nonempty string is outside this adapter profile.</summary>
    public New_OwnedByteString New_AssignEmptyAt4d9b7e(ReadOnlySpan<byte> sourceCString)
    {
        byte[] prior = RequireAlive();
        if (sourceCString.IsEmpty)
            throw new ArgumentException("A bounded C-string terminator is required.", nameof(sourceCString));
        if (sourceCString[0] != New_ByteStringProfile.SourceAssignmentFirstByte)
            throw new NotSupportedException("This explicit profile supports only an empty C-string assignment.");

        long nextVersion = checked(_managedCommitVersion + 1);
        byte[] candidate = PrepareEmptyBacking(_testFaults);
        // No user hooks/callbacks or further allocations between preparation and commit.
        _backing = candidate;
        _managedCommitVersion = nextVersion;
        Array.Clear(prior);
        return this;
    }

    public bool IsDisposed => _backing is null;
    public int ByteLength => RequireAlive().Length - 1;
    public bool IsEmpty => ByteLength == 0;
    /// <summary>NEW physical managed buffer size, including its terminator.
    /// This is not native std::string capacity or sizeof.</summary>
    public int NewManagedBackingByteCount => RequireAlive().Length;
    /// <summary>NEW successful-publication count, never a native readiness check.</summary>
    public long NewManagedCommitVersion { get { RequireAlive(); return _managedCommitVersion; } }
    public byte[] CopyValueBytes()
    {
        byte[] current = RequireAlive();
        byte[] copy = new byte[current.Length - 1];
        current.AsSpan(0, copy.Length).CopyTo(copy);
        return copy;
    }
    public byte[] CopyZeroTerminatedBytes() => (byte[])RequireAlive().Clone();
    public byte ReadValueByte(int index)
    {
        byte[] current = RequireAlive();
        if (index < 0 || index >= current.Length - 1) throw new ArgumentOutOfRangeException(nameof(index));
        return current[index];
    }

    /// <summary>Idempotent NEW managed lifetime policy. It does not invoke or
    /// emulate native _ZNSsD1Ev/unwind/global-refcount cleanup.</summary>
    public void Dispose()
    {
        if (_backing is not { } prior) return;
        _backing = null;
        Array.Clear(prior);
    }
    private byte[] RequireAlive() => _backing ?? throw new ObjectDisposedException(nameof(New_OwnedByteString));
    private static byte[] PrepareEmptyBacking(New_ByteStringTestFaults? faults)
    {
        faults?.Checkpoint(New_ByteStringFailurePoint.BeforeBackingAllocation);
        byte[] candidate = new byte[1];
        try
        {
            faults?.RecordAllocation();
            // Explicit NEW terminator, not original native representation.
            candidate[0] = 0;
            faults?.Checkpoint(New_ByteStringFailurePoint.AfterBackingAllocationBeforeCommit);
            return candidate;
        }
        catch { Array.Clear(candidate); throw; }
    }

    // Internal test-only controls, inaccessible to normal composition callers.
    internal static New_OwnedByteString New_TestDefault(New_ByteStringTestFaults faults) => Create(faults);
    internal object New_TestBackingIdentity => RequireAlive();
}

internal enum New_ByteStringFailurePoint { None, BeforeBackingAllocation, AfterBackingAllocationBeforeCommit }
internal sealed class New_ByteStringInjectedFailureException : Exception
{
    internal New_ByteStringFailurePoint Point { get; }
    internal New_ByteStringInjectedFailureException(New_ByteStringFailurePoint point)
        : base("NEW managed test fault: " + point) { Point = point; }
}
/// <summary>Internal deterministic fault plan, with no arbitrary callback or
/// caller-supplied buffer. It is not a native allocator model.</summary>
internal sealed class New_ByteStringTestFaults
{
    internal New_ByteStringFailurePoint Armed { get; set; }
    internal int AllocationCount { get; private set; }
    internal int CheckpointCount { get; private set; }
    internal void RecordAllocation() => AllocationCount++;
    internal void Checkpoint(New_ByteStringFailurePoint point)
    {
        CheckpointCount++;
        if (Armed != point) return;
        Armed = New_ByteStringFailurePoint.None;
        throw new New_ByteStringInjectedFailureException(point);
    }
}
