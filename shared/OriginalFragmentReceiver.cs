using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace Jianxia2.Shared;

/// <summary>
/// NEW representation: an opcode and caller-owned application bytes only.
/// It does not reproduce original NetPacket identity, buffer prefix, GetSize or rpos.
/// </summary>
public readonly record struct OriginalFragmentMessage(ushort Opcode, byte[] Payload);

/// <summary>
/// NEW, mandatory, inclusive limits; there are no production defaults or unbounded mode.
/// Byte limits count exact owned byte[] capacities, not CLR metadata or process/GC memory.
/// See docs/ORIGINAL_FRAGMENT_RECEIVER.md for transient allocation and ownership rules.
/// </summary>
public sealed class OriginalFragmentLimits
{
    public int MaxPendingGroups { get; }
    public int MaxGroupAggregateBytes { get; }
    public long MaxPendingBufferBytes { get; }
    public long MaxLiveBufferBytes { get; }

    public OriginalFragmentLimits(int maxPendingGroups, int maxGroupAggregateBytes,
        long maxPendingBufferBytes, long maxLiveBufferBytes)
    {
        if (maxPendingGroups < 0) throw new ArgumentOutOfRangeException(nameof(maxPendingGroups));
        if (maxGroupAggregateBytes < 0 || maxGroupAggregateBytes > Array.MaxLength)
            throw new ArgumentOutOfRangeException(nameof(maxGroupAggregateBytes));
        if (maxPendingBufferBytes < 0) throw new ArgumentOutOfRangeException(nameof(maxPendingBufferBytes));
        if (maxLiveBufferBytes < 0) throw new ArgumentOutOfRangeException(nameof(maxLiveBufferBytes));
        MaxPendingGroups = maxPendingGroups;
        MaxGroupAggregateBytes = maxGroupAggregateBytes;
        MaxPendingBufferBytes = maxPendingBufferBytes;
        MaxLiveBufferBytes = maxLiveBufferBytes;
    }
}

/// <summary>All error types are NEW; the first five preserve source protocol failure stages.</summary>
public enum OriginalFragmentFailure
{
    ShortGroupId,
    ShortAggregateLength,
    ShortAggregateOpcode,
    AggregateLengthBelowHeader,
    AggregateLengthMismatch,
    BodyExceedsOrdinaryFrame,
    PendingGroupLimit,
    GroupByteLimit,
    PendingByteLimit,
    LiveBufferByteLimit,
    LengthOverflow
}

/// <summary>
/// NEW controlled classification, with no implied close/reset/retry policy.
/// OriginalPacketReadPosition is source evidence (0,4,8,10), not this API's cursor.
/// CLR allocation failures are not converted into a guarantee of graceful recovery.
/// </summary>
public sealed class OriginalFragmentException : Exception
{
    public OriginalFragmentFailure Failure { get; }
    public uint? GroupId { get; }
    public int? OriginalPacketReadPosition { get; }
    public bool IsSourceProtocolFailure => Failure is OriginalFragmentFailure.ShortGroupId
        or OriginalFragmentFailure.ShortAggregateLength or OriginalFragmentFailure.ShortAggregateOpcode
        or OriginalFragmentFailure.AggregateLengthBelowHeader or OriginalFragmentFailure.AggregateLengthMismatch;

    internal OriginalFragmentException(OriginalFragmentFailure failure, uint? groupId = null,
        int? originalPacketReadPosition = null) : base($"Original fragment receive failure: {failure}")
    {
        Failure = failure;
        GroupId = groupId;
        OriginalPacketReadPosition = originalPacketReadPosition;
    }
}

/// <summary>
/// Isolated receive core for already decoded, caller-admitted ordinary frame bodies.
/// Source: jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8,
/// Session.cs:160-199, NetPacket.cs:50-58, NetBuffer.cs:230-243,361-425.
/// Explicit LE matches the original native-endian implementation only in its LE domain.
/// Single-owner serial calls, including Reset, are required. No Session/generation state,
/// transport, queue, timeout, sender, ACK, deduplication, or business opcode mapping lives here.
/// </summary>
public sealed class OriginalFragmentReceiver
{
    public const ushort FragmentOpcode = 65535;
    public const int MaxOrdinaryBodyBytes = 65531;
    private readonly OriginalFragmentLimits _limits;
    private readonly Dictionary<uint, byte[]> _groups = new();
    private long _pendingBufferBytes;

    public OriginalFragmentReceiver(OriginalFragmentLimits limits) =>
        _limits = limits ?? throw new ArgumentNullException(nameof(limits));

    public int PendingGroupCount => _groups.Count;
    public long PendingBufferBytes => _pendingBufferBytes;

    public bool TryGetPendingAggregateBytes(uint groupId, out int bytes)
    {
        if (_groups.TryGetValue(groupId, out byte[]? aggregate))
        {
            bytes = aggregate.Length;
            return true;
        }
        bytes = 0;
        return false;
    }

    /// <summary>
    /// Input is borrowed only for this call and must remain stable until it returns.
    /// A null result means a full fragment was retained. Every non-null result owns
    /// its application array; no receiver state refers to that output array.
    /// </summary>
    public OriginalFragmentMessage? Receive(ushort outerOpcode, ReadOnlySpan<byte> body)
    {
        // NEW API-domain guard. The source only receives genuine ordinary bodies <=65531.
        if (body.Length > MaxOrdinaryBodyBytes)
            throw new OriginalFragmentException(OriginalFragmentFailure.BodyExceedsOrdinaryFrame);

        if (outerOpcode != FragmentOpcode)
        {
            RequireLiveBytes(checked(_pendingBufferBytes + body.Length), null);
            return new OriginalFragmentMessage(outerOpcode, body.ToArray());
        }

        // Source Session:178 reads ID before dictionary lookup/mutation.
        if (body.Length < 4)
            throw new OriginalFragmentException(OriginalFragmentFailure.ShortGroupId, originalPacketReadPosition: 0);
        uint groupId = BinaryPrimitives.ReadUInt32LittleEndian(body);
        byte[] aggregate = AppendOwned(groupId, body[4..]);

        // Source Session:188 tests incoming body length, not declared/accumulated size.
        if (body.Length == MaxOrdinaryBodyBytes) return null;

        // Source Session:190 removes the group BEFORE either header field is read.
        _groups.Remove(groupId);
        _pendingBufferBytes -= aggregate.Length;
        if (aggregate.Length < 4)
            throw new OriginalFragmentException(OriginalFragmentFailure.ShortAggregateLength, groupId, 4);
        uint declared = BinaryPrimitives.ReadUInt32LittleEndian(aggregate);
        if (aggregate.Length < 6)
            throw new OriginalFragmentException(OriginalFragmentFailure.ShortAggregateOpcode, groupId, 8);
        ushort innerOpcode = BinaryPrimitives.ReadUInt16LittleEndian(aggregate.AsSpan(4));
        if (declared < 6)
            throw new OriginalFragmentException(OriginalFragmentFailure.AggregateLengthBelowHeader, groupId, 10);
        if (declared != (uint)aggregate.Length)
            throw new OriginalFragmentException(OriginalFragmentFailure.AggregateLengthMismatch, groupId, 10);

        // NEW output representation/allocation. This local aggregate is still live even
        // though removed from the dictionary, so count it alongside all other groups.
        int applicationLength = aggregate.Length - 6;
        RequireLiveBytes(checked(_pendingBufferBytes + aggregate.Length + applicationLength), groupId);
        byte[] application = aggregate.AsSpan(6).ToArray();
        // Source's else-if enqueues this once; innerOpcode=65535 is never reprocessed.
        return new OriginalFragmentMessage(innerOpcode, application);
    }

    // Keep the old-array local in a distinct, non-inlined frame. On return there is
    // no receiver-held reference to the superseded array, before output allocation.
    // This is a reachable-buffer budget, not a promise about garbage collection timing.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private byte[] AppendOwned(uint groupId, ReadOnlySpan<byte> suffix)
    {
        bool exists = _groups.TryGetValue(groupId, out byte[]? previous);
        int previousLength = previous?.Length ?? 0;
        int nextLength = CheckedAggregateLength(previousLength, suffix.Length, groupId);
        if (!exists && _groups.Count >= _limits.MaxPendingGroups)
            throw new OriginalFragmentException(OriginalFragmentFailure.PendingGroupLimit, groupId);
        if (nextLength > _limits.MaxGroupAggregateBytes)
            throw new OriginalFragmentException(OriginalFragmentFailure.GroupByteLimit, groupId);
        long nextPendingBytes = checked(_pendingBufferBytes - previousLength + nextLength);
        if (nextPendingBytes > _limits.MaxPendingBufferBytes)
            throw new OriginalFragmentException(OriginalFragmentFailure.PendingByteLimit, groupId);

        // Source Append(count=0) is a no-op. In particular ID-only terminators must
        // not incur a fictitious second aggregate allocation at this stage.
        if (exists && suffix.IsEmpty) return previous!;

        // NEW exact-capacity replacement: count old pending buffers plus new array
        // simultaneously BEFORE allocation, copying, or mutating the dictionary.
        RequireLiveBytes(checked(_pendingBufferBytes + nextLength), groupId);
        byte[] aggregate = nextLength == 0 ? Array.Empty<byte>() : new byte[nextLength];
        if (previous is not null) previous.AsSpan().CopyTo(aggregate);
        suffix.CopyTo(aggregate.AsSpan(previousLength));
        if (exists) _groups[groupId] = aggregate;
        else _groups.Add(groupId, aggregate);
        _pendingBufferBytes = nextPendingBytes;
        return aggregate;
    }

    internal static int CheckedAggregateLength(int previousLength, int suffixLength, uint groupId)
    {
        try { return checked(previousLength + suffixLength); }
        catch (OverflowException)
        {
            throw new OriginalFragmentException(OriginalFragmentFailure.LengthOverflow, groupId);
        }
    }

    private void RequireLiveBytes(long bytes, uint? groupId)
    {
        if (bytes > _limits.MaxLiveBufferBytes)
            throw new OriginalFragmentException(OriginalFragmentFailure.LiveBufferByteLimit, groupId);
    }

    /// <summary>Clears only this receiver's groups/accounting. It has no session/connection side effects.</summary>
    public void Reset()
    {
        _groups.Clear();
        _pendingBufferBytes = 0;
    }
}
