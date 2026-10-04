using System.Buffers.Binary;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.SetupPayload.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.SetupSend.LinuxX64")]
[assembly: InternalsVisibleTo("GsFoundation.SetupSend.LinuxX64.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.SetupClock.LinuxX64.Tests")]

namespace Jianxia2.Server.GS;

/// <summary>Privately owns its real KG_Buffer reference. Public observations are copied.</summary>
public sealed class Recovered_Mode0SetupPayload : IDisposable
{
    private readonly Recovered_Mode0SetupProducer owner;
    private readonly Recovered_KgBufferReference buffer;
    private readonly Recovered_SetupStatePair states;
    internal Recovered_Mode0SetupPayload(Recovered_Mode0SetupProducer owner, Recovered_KgBufferReference buffer, Recovered_SetupStatePair states)
    { this.owner = owner; this.buffer = buffer; this.states = states; }
    public Recovered_SetupStatePair SourceStateOutputs => owner.NewReadStateOutputs(this);
    public uint ReportedPayloadBytes => owner.NewReadSize(this);
    public byte[] NewCopyPayload() => owner.NewCopyPayload(this);
    public void Dispose() => owner.NewRelease(this);
    internal bool BelongsTo(Recovered_Mode0SetupProducer candidate) => ReferenceEquals(owner, candidate);
    internal byte[] Copy(Recovered_KgBufferAllocator allocator) => allocator.NewCopyPayload(buffer);
    internal uint Size(Recovered_KgBufferAllocator allocator) => allocator.Recovered_GetSize(buffer);
    internal Recovered_SetupStatePair ReadStates() => states;
    internal void ReleaseBuffer() => buffer.Dispose();
    internal void WriteMode0Header(Recovered_KgBufferAllocator allocator) => allocator.Recovered_WriteMode0SetupHeader(buffer);
    internal byte[] CopyHeadroom(Recovered_KgBufferAllocator allocator) => allocator.NewCopyHeadroom(buffer);
    internal Recovered_KgBufferAllocator.NewMode0SetupBufferBorrow BorrowForSend(Recovered_KgBufferAllocator allocator) => allocator.NewBorrowMode0SetupForSend(buffer);
    internal byte[] CaptureBackingForTest(Recovered_KgBufferAllocator allocator) => allocator.NewBackingForTest(buffer);
}

/// <summary>
/// Source mode0 producer over actual owned KG_Buffer storage. NEW isolated serialized
/// owner with an explicitly supplied first-use epoch-seconds scalar by default.
/// A restricted internal clock binding supports the separate Linux process owner;
/// no historical native state or concurrent native races are claimed reproduced.
/// Only source-unwritten ranges [2,8),[12,17),[21,42) get the selected NEW zero policy.
/// A separate fixed mode0 header operation writes the existing buffer headroom.
/// No wire sender, socket or setup-success token exists here.
/// </summary>
public sealed class Recovered_Mode0SetupProducer : IDisposable
{
    private readonly object gate = new();
    private readonly long suppliedFirstUseEpochSeconds;
    private readonly Func<long>? newFirstUseClock; // Internal only; the Linux service fixes its concrete provider.
    private bool newClockObservationActive; // NEW refusal of same-thread provider reentry.
    private readonly Recovered_KgBufferAllocator buffers;
    private readonly HashSet<Recovered_Mode0SetupPayload> active = new(ReferenceEqualityComparer.Instance);
    private bool disposed, clockConsumed;
    private uint state;
    private long advances;
    private int newActiveSetupBorrows; // NEW non-reentrant synchronous setup scope.
    public int NewLiveOutputLimit { get; }
    public Recovered_KgBufferUsage NewBufferUsage { get { lock (gate) return buffers.NewUsage; } }

    public Recovered_Mode0SetupProducer(long suppliedFirstUseEpochSeconds, int liveOutputLimit = 32)
    {
        if (liveOutputLimit < 1 || liveOutputLimit > 32) throw new ArgumentOutOfRangeException(nameof(liveOutputLimit));
        this.suppliedFirstUseEpochSeconds = suppliedFirstUseEpochSeconds;
        NewLiveOutputLimit = liveOutputLimit;
        buffers = new(new(payloadBytes: 42, storageBytes: liveOutputLimit * 50, buffers: liveOutputLimit, references: liveOutputLimit));
    }

    internal static Recovered_Mode0SetupProducer NewWithFirstUseClock(Func<long> clock, int liveOutputLimit = 32)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return new Recovered_Mode0SetupProducer(clock, liveOutputLimit);
    }
    private Recovered_Mode0SetupProducer(Func<long> clock, int liveOutputLimit) : this(0, liveOutputLimit)
        => newFirstUseClock = clock;

    public Recovered_Mode0SetupPayload Recovered_ProduceMode0() => Produce(null);
    private Recovered_Mode0SetupPayload Produce(NewSetupTestProbe? probe)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (newActiveSetupBorrows != 0 || newClockObservationActive) throw new InvalidOperationException("Cannot produce another payload during a synchronous setup borrow.");
            if (active.Count >= NewLiveOutputLimit) throw new InvalidOperationException("NEW live setup-buffer budget exhausted.");
            Fail(probe, NewSetupFault.BeforeAllocation);
            Recovered_KgBufferReference? temporary = null;
            Recovered_Mode0SetupPayload? result = null;
            try
            {
                temporary = buffers.NewAllocate(42); // Actual KG_Buffer allocation precedes any clock/RNG consumption.
                probe?.Record(NewSetupStep.BufferAllocated);
                if (probe?.CaptureAllocationForClockTest == true) probe.NewCapturedAllocation = buffers.NewBackingForTest(temporary);
                Fail(probe, NewSetupFault.AfterAllocation);
                uint first = Next(probe); probe?.Record(NewSetupStep.FirstAdvanced);
                Fail(probe, NewSetupFault.AfterFirstAdvance);
                uint second = Next(probe); probe?.Record(NewSetupStep.SecondAdvanced);
                Fail(probe, NewSetupFault.AfterSecondAdvance);
                buffers.NewWrite(temporary, 0, [0x20]); probe?.Record(NewSetupStep.Byte0Written);
                buffers.NewWrite(temporary, 1, [0]); probe?.Record(NewSetupStep.Byte1Written);
                Span<byte> encoded = stackalloc byte[4];
                BinaryPrimitives.WriteUInt32LittleEndian(encoded, Recovered_Mode0SetupFields.Encode(first));
                buffers.NewWrite(temporary, 17, encoded); probe?.Record(NewSetupStep.FirstAt17Written);
                BinaryPrimitives.WriteUInt32LittleEndian(encoded, Recovered_Mode0SetupFields.Encode(second));
                buffers.NewWrite(temporary, 8, encoded); probe?.Record(NewSetupStep.SecondAt8Written);
                Fail(probe, NewSetupFault.AfterKnownFields);
                if (probe?.SyntheticUnreadFill is byte fill) FillUnread(temporary, fill, null); // NEW own-memory fixture only.
                if (probe is not null) probe.BeforeZeroCopy = buffers.NewCopyPayload(temporary);
                FillUnread(temporary, 0, probe); // Explicit NEW policy, not native heap-content recovery.
                Fail(probe, NewSetupFault.AfterNewZeros);
                result = new(this, temporary, new(first, second));
                Fail(probe, NewSetupFault.BeforePublication);
                active.Add(result);
                Fail(probe, NewSetupFault.AfterMapInsertion);
                temporary = null; // Real owned reference transfers to the private result.
                probe?.Record(NewSetupStep.OwnershipTransferred);
                return result;
            }
            catch
            {
                if (result is not null) active.Remove(result);
                // Keep every already-consumed clock/RNG step; do not invent rollback.
                if (temporary is not null) { temporary.Dispose(); probe?.Record(NewSetupStep.TemporaryReleased); }
                throw;
            }
        }
    }

    private uint Next(NewSetupTestProbe? probe)
    {
        if (!clockConsumed)
        {
            long seconds = suppliedFirstUseEpochSeconds;
            if (newFirstUseClock is not null)
            {
                newClockObservationActive = true;
                try { seconds = newFirstUseClock(); }
                finally { newClockObservationActive = false; }
            }
            state = unchecked((uint)seconds); // Source stores EAX, including time(NULL) returning -1.
            clockConsumed = true;
            probe?.Record(newFirstUseClock is null ? NewSetupStep.ExplicitClockScalarConsumed : NewSetupStep.FirstUseClockObserved);
            Fail(probe, NewSetupFault.AfterClockScalar);
        }
        state = Recovered_Mode0SetupFields.Recovered_StateStep(state);
        advances = unchecked(advances + 1); // NEW observation counter, not source state.
        return state;
    }
    private void FillUnread(Recovered_KgBufferReference buffer, byte value, NewSetupTestProbe? probe)
    {
        Span<byte> bytes = stackalloc byte[21]; bytes.Fill(value);
        buffers.NewWrite(buffer, 2, bytes[..6]); probe?.Record(NewSetupStep.NewRange2To8Filled);
        buffers.NewWrite(buffer, 12, bytes[..5]); probe?.Record(NewSetupStep.NewRange12To17Filled);
        buffers.NewWrite(buffer, 21, bytes); probe?.Record(NewSetupStep.NewRange21To42Filled);
    }

    /// <summary>
    /// Source0x4a78ca..0x4a78dc on this producer's actual privately held buffer.
    /// Does not consume clock/RNG state or transfer/release the owned reference.
    /// This memory operation alone does not perform or complete setup/send.
    /// </summary>
    public void Recovered_WriteMode0SetupHeader(Recovered_Mode0SetupPayload payload)
    {
        lock (gate) { RequireLive(payload); payload.WriteMode0Header(buffers); }
    }

    // NEW internal lifetime composition for the actual source order. Explicit
    // clock consumption remains inside actual Produce. No source setup result is minted.
    internal NewMode0SetupBorrow NewProduceAndBorrowForSetup(ref Recovered_SetupStatePair outputs, NewSetupBorrowProbe? probe = null)
    {
        Monitor.Enter(gate);
        Recovered_Mode0SetupPayload? temporary = null;
        Recovered_KgBufferAllocator.NewMode0SetupBufferBorrow? inner = null;
        try
        {
            if (newActiveSetupBorrows != 0 || newClockObservationActive) throw new InvalidOperationException("Nested synchronous setup borrowing is unsupported.");
            temporary = Produce(null);
            outputs = temporary.ReadStates(); // Source producer commits before header/send; never rolled back.
            temporary.WriteMode0Header(buffers);
            if (probe is not null) probe.CapturedStorage = temporary.CaptureBackingForTest(buffers);
            NewBorrowFail(probe, NewSetupBorrowFault.AfterHeader);
            inner = temporary.BorrowForSend(buffers);
            NewBorrowFail(probe, NewSetupBorrowFault.AfterAllocatorBorrow);
            var result = new NewMode0SetupBorrow(this, gate, temporary, inner);
            NewBorrowFail(probe, NewSetupBorrowFault.BeforeBorrowPublication);
            newActiveSetupBorrows++;
            return result;
        }
        catch
        {
            try { inner?.Dispose(); }
            finally { try { if (temporary is not null) NewRelease(temporary); } finally { Monitor.Exit(gate); } }
            throw;
        }
    }

    internal sealed class NewMode0SetupBorrow : IDisposable
    {
        private readonly Recovered_Mode0SetupProducer owner;
        private readonly object gate;
        private readonly int threadId = Environment.CurrentManagedThreadId;
        private Recovered_Mode0SetupPayload? payload;
        private Recovered_KgBufferAllocator.NewMode0SetupBufferBorrow? inner;
        internal NewMode0SetupBorrow(Recovered_Mode0SetupProducer owner, object gate, Recovered_Mode0SetupPayload payload,
            Recovered_KgBufferAllocator.NewMode0SetupBufferBorrow inner)
        { this.owner = owner; this.gate = gate; this.payload = payload; this.inner = inner; }
        private void RequireThread()
        {
            if (Environment.CurrentManagedThreadId != threadId) throw new InvalidOperationException("Synchronous setup borrow belongs to its creating thread.");
        }
        internal ReadOnlySpan<byte> Bytes
        {
            get { RequireThread(); ObjectDisposedException.ThrowIf(inner is null, this); return inner.Bytes; }
        }
        public void Dispose()
        {
            RequireThread();
            var held = inner;
            if (held is null) return;
            inner = null; // Aliases share this state, so Monitor.Exit cannot happen twice.
            owner.newActiveSetupBorrows--;
            try { held.Dispose(); }
            finally
            {
                try { owner.NewRelease(payload!); }
                finally { payload = null; Monitor.Exit(gate); }
            }
        }
    }

    private static void NewBorrowFail(NewSetupBorrowProbe? probe, NewSetupBorrowFault point)
    { if (probe?.Fault == point) throw new NewSetupBorrowInjectedException(point); }

    public byte[] NewCopyPayload(Recovered_Mode0SetupPayload payload) { lock (gate) { RequireLive(payload); return payload.Copy(buffers); } }
    public Recovered_SetupStatePair NewReadStateOutputs(Recovered_Mode0SetupPayload payload) { lock (gate) { RequireLive(payload); return payload.ReadStates(); } }
    public uint NewReadSize(Recovered_Mode0SetupPayload payload) { lock (gate) { RequireLive(payload); return payload.Size(buffers); } }
    /// <summary>NEW idempotent release; no source setup/send status is returned.</summary>
    public bool NewRelease(Recovered_Mode0SetupPayload payload)
    {
        lock (gate)
        {
            RequireOwner(payload);
            if (newActiveSetupBorrows != 0 || newClockObservationActive) throw new InvalidOperationException("Cannot release outputs during a synchronous setup borrow.");
            if (!active.Remove(payload)) return false;
            payload.ReleaseBuffer();
            return true;
        }
    }
    private void RequireOwner(Recovered_Mode0SetupPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        if (!payload.BelongsTo(this)) throw new ArgumentException("Payload belongs to another producer.", nameof(payload));
    }
    private void RequireLive(Recovered_Mode0SetupPayload payload)
    {
        RequireOwner(payload);
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!active.Contains(payload)) throw new ObjectDisposedException(nameof(Recovered_Mode0SetupPayload));
    }
    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            if (newActiveSetupBorrows != 0 || newClockObservationActive) throw new InvalidOperationException("Cannot dispose producer during a synchronous setup borrow.");
            disposed = true;
            foreach (var payload in active) payload.ReleaseBuffer();
            active.Clear();
            buffers.Dispose();
        }
    }
    private static void Fail(NewSetupTestProbe? probe, NewSetupFault boundary)
    {
        if (probe?.Fault == boundary) throw new NewSetupInjectedException(boundary);
    }
    internal Recovered_Mode0SetupPayload NewProduceForTest(NewSetupTestProbe probe) => Produce(probe);
    internal byte[] NewCopyHeadroomForTest(Recovered_Mode0SetupPayload payload) { lock (gate) { RequireLive(payload); return payload.CopyHeadroom(buffers); } }
    internal (bool ClockConsumed, uint? State, long Advances) NewGeneratorForTest { get { lock (gate) return (clockConsumed, clockConsumed ? state : null, advances); } }
}

internal enum NewSetupStep { BufferAllocated, ExplicitClockScalarConsumed, FirstAdvanced, SecondAdvanced, Byte0Written, Byte1Written, FirstAt17Written, SecondAt8Written, NewRange2To8Filled, NewRange12To17Filled, NewRange21To42Filled, OwnershipTransferred, TemporaryReleased, FirstUseClockObserved }
internal enum NewSetupFault { None, BeforeAllocation, AfterAllocation, AfterClockScalar, AfterFirstAdvance, AfterSecondAdvance, AfterKnownFields, AfterNewZeros, BeforePublication, AfterMapInsertion }
internal sealed class NewSetupTestProbe
{
    internal NewSetupFault Fault;
    internal bool CaptureAllocationForClockTest;
    internal byte[]? NewCapturedAllocation;
    internal byte? SyntheticUnreadFill;
    internal byte[]? BeforeZeroCopy;
    internal readonly NewSetupStep[] Steps = new NewSetupStep[32];
    internal int Count;
    internal bool Overflowed;
    internal void Record(NewSetupStep step) { if (Count >= Steps.Length) { Overflowed = true; return; } Steps[Count++] = step; }
}
internal sealed class NewSetupInjectedException(NewSetupFault fault) : Exception("NEW injected managed mode0 producer failure: " + fault);
internal enum NewSetupBorrowFault { None, AfterHeader, AfterAllocatorBorrow, BeforeBorrowPublication }
internal sealed class NewSetupBorrowProbe { internal NewSetupBorrowFault Fault; internal byte[]? CapturedStorage; }
internal sealed class NewSetupBorrowInjectedException(NewSetupBorrowFault fault) : Exception("NEW injected synchronous borrow failure: " + fault);
