using System.Buffers.Binary;

namespace Jianxia2.Server.GS;

/// <summary>
/// Single-owner, in-memory RAW envelope splitter, based on a bounded part of
/// KG_AsyncSocketStream::Recv (diagnostic/vtable evidence, entry 0x4aab84).
/// This is not that native class or its complete Recv method. No socket, transform,
/// identify verification, application validation, session, authentication or dispatch.
/// Not thread-safe: callers must serialize access (NEW API contract).
/// </summary>
public sealed class Recovered_EnvelopeBuffer
{
    // NEW managed resource budget, not a recovered GS capacity limit/default.
    public const int NewMaximumCapacity = 16 * 1024 * 1024;
    private readonly byte[] _storage;
    private int _start;
    private int _end;

    public Recovered_EnvelopeBuffer(int capacity, Recovered_EnvelopeMode mode)
    {
        ArgumentNullException.ThrowIfNull(mode);
        if (capacity <= mode.HeaderBytes || capacity > NewMaximumCapacity)
            throw new ArgumentOutOfRangeException(nameof(capacity), "NEW capacity policy: at least header + 1, at most 16 MiB.");
        _storage = new byte[capacity];
        Mode = mode;
    }

    public Recovered_EnvelopeMode Mode { get; private set; }
    public int Capacity => _storage.Length;
    public int BufferedByteCount => _end - _start;
    public int FreeCapacity => Capacity - BufferedByteCount;
    public Recovered_EnvelopeFault Fault { get; private set; }

    /// <summary>
    /// Copies up to FreeCapacity bytes and returns exactly how many were buffered.
    /// A partial count or zero is backpressure; caller retains and retries the rest.
    /// This performs no parsing or verification. NEW API, not native recv semantics.
    /// A sticky length fault throws until explicit Reset; no silent resynchronization.
    /// </summary>
    public int Recovered_Append(ReadOnlySpan<byte> input)
    {
        if (Fault != Recovered_EnvelopeFault.None)
            throw new InvalidOperationException("Raw envelope parser is faulted; explicitly reset or replace it.");
        int count = Math.Min(input.Length, FreeCapacity);
        if (count == 0) return 0;
        if (Capacity - _end < count)
        {
            // NEW eager compaction policy. Native Recv compacts on full storage.
            int remaining = BufferedByteCount;
            _storage.AsSpan(_start, remaining).CopyTo(_storage);
            _start = 0;
            _end = remaining;
        }
        input[..count].CopyTo(_storage.AsSpan(_end));
        _end += count;
        return count;
    }

    /// <summary>
    /// Emits at most one independently owned, UNVERIFIED raw envelope. Only complete
    /// headers are examined, matching 0x4aacb3..0x4aacb9. Incomplete reads do not consume.
    /// Invalid length latches a NEW fault and preserves all buffered bytes until reset.
    /// </summary>
    public Recovered_EnvelopeReadStatus Recovered_Read(out Recovered_UnverifiedRawEnvelope? envelope)
    {
        envelope = null;
        if (Fault != Recovered_EnvelopeFault.None) return Recovered_EnvelopeReadStatus.InvalidLength;
        if (BufferedByteCount < Mode.HeaderBytes) return Recovered_EnvelopeReadStatus.NeedMoreBytes;

        ReadOnlySpan<byte> pending = _storage.AsSpan(_start, BufferedByteCount);
        uint total = Mode.LengthFieldBytes == 2
            ? BinaryPrimitives.ReadUInt16LittleEndian(pending)
            : BinaryPrimitives.ReadUInt32LittleEndian(pending);
        // Native unsigned comparisons: 0x4aad5f..65 and 0x4aada4..aa.
        if (total <= (uint)Mode.HeaderBytes)
        {
            Fault = Recovered_EnvelopeFault.TotalNotGreaterThanHeader;
            return Recovered_EnvelopeReadStatus.InvalidLength;
        }
        if (total > (uint)Capacity)
        {
            Fault = Recovered_EnvelopeFault.TotalExceedsCapacity;
            return Recovered_EnvelopeReadStatus.InvalidLength;
        }
        if (total > (uint)BufferedByteCount) return Recovered_EnvelopeReadStatus.NeedMoreBytes;

        // Cast only after the unsigned capacity check. NEW allocation-before-commit:
        // if allocation throws, cursor state is unchanged. Native advances header
        // before KG_Buffer allocation; full native failure equivalence is not claimed.
        int length = (int)total;
        var result = new Recovered_UnverifiedRawEnvelope(Mode, pending[..length].ToArray());
        _start += length; // Native advances header then payload; their sum is total.
        if (_start == _end) _start = _end = 0;
        envelope = result;
        return Recovered_EnvelopeReadStatus.UnverifiedRawEnvelopeReady;
    }

    /// <summary>
    /// NEW safe switch rule: only empty, unfaulted buffers may change structural mode.
    /// No native negotiation/handshake is inferred. Capacity must still fit header + 1.
    /// A false result changes nothing, including when the requested mode is identical.
    /// </summary>
    public bool Recovered_TryChangeMode(Recovered_EnvelopeMode mode)
    {
        ArgumentNullException.ThrowIfNull(mode);
        if (BufferedByteCount != 0 || Fault != Recovered_EnvelopeFault.None || Capacity <= mode.HeaderBytes)
            return false;
        Mode = mode;
        return true;
    }

    /// <summary>
    /// NEW explicit discard/reset for a caller-owned analysis buffer. Clears bytes
    /// and fault, retaining capacity and structural mode. Does not reset any session
    /// or cryptographic state (none exists), nor invalidate previously copied outputs.
    /// </summary>
    public void Recovered_Reset()
    {
        Array.Clear(_storage);
        _start = _end = 0;
        Fault = Recovered_EnvelopeFault.None;
    }
}
