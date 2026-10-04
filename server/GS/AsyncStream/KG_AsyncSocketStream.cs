namespace Jianxia2.Server.GS;

// Proven original class names. These are managed source-role types, not native ABI
// objects. Source vtable addresses below are inert provenance, never CLR vptrs or
// executable pointers. There is no native callback invocation or installation API.
internal abstract class IUnknown
{
    internal ulong Recovered_SourceVtableAt00;
    private ulong knownLow, knownMiddle, knownHigh;
    protected readonly NewAsyncTestProbe? Probe;

    protected IUnknown(NewAsyncTestProbe? probe)
    {
        Probe = probe;
        Recovered_SourceVtableAt00 = 0x1c20670; // 0x4a3a56: _ZTV8IUnknown +16
        Wrote(0x00, 8, Recovered_SourceVtableAt00);
    }
    protected void Wrote(int offset, int length, ulong value)
    {
        // NEW knownness metadata: only explicitly established source bytes become known.
        for (int i = offset; i < offset + length; i++)
        {
            if (i < 64) knownLow |= 1UL << i;
            else if (i < 128) knownMiddle |= 1UL << (i - 64);
            else knownHigh |= 1UL << (i - 128);
        }
        Probe?.Record(new(offset, length, value));
    }
    protected void WroteBinding(int offset, NewSourceValueKind kind, object? managed, NewOriginalSymbolIdentity? symbol)
    {
        // Actual managed/symbol identity is observed, but the native pointer's
        // numeric bytes are unknown. Retire the constructor's old null mask.
        for (int i = offset; i < offset + 8; i++)
        {
            if (i < 64) knownLow &= ~(1UL << i);
            else if (i < 128) knownMiddle &= ~(1UL << (i - 64));
            else knownHigh &= ~(1UL << (i - 128));
        }
        Probe?.Record(new(offset, 8, null, kind, managed, symbol));
    }
    internal byte[] NewCopyKnownness()
    {
        byte[] result = new byte[0xa0];
        for (int i = 0; i < result.Length; i++)
        {
            ulong word = i < 64 ? knownLow : i < 128 ? knownMiddle : knownHigh;
            result[i] = (byte)((word >> (i % 64)) & 1);
        }
        return result;
    }
}

internal abstract class IKG_SocketStream : IUnknown
{
    internal object? Recovered_IdentifyOutAt08, Recovered_IdentifyInAt10;
    internal uint Recovered_IdentifyOutStateAt18, Recovered_IdentifyInStateAt1c;
    protected IKG_SocketStream(NewAsyncTestProbe? probe) : base(probe)
    {
        Recovered_SourceVtableAt00 = 0x1c20990; // 0x4abc34: _ZTV16IKG_SocketStream +16
        Wrote(0x00, 8, Recovered_SourceVtableAt00);
        Recovered_IdentifyOutAt08 = null; Wrote(0x08, 8, 0);
        Recovered_IdentifyInAt10 = null; Wrote(0x10, 8, 0);
        Recovered_IdentifyOutStateAt18 = 0; Wrote(0x18, 4, 0);
        Recovered_IdentifyInStateAt1c = 0; Wrote(0x1c, 4, 0);
    }
}

internal sealed partial class KG_AsyncSocketStream : IKG_SocketStream
{
    internal int Recovered_ReferenceCountAt20;
    internal int Recovered_DescriptorAt28;
    internal long Recovered_ValueAt30, Recovered_ValueAt38;
    internal ulong Recovered_PeerLowAt40, Recovered_PeerHighAt48, Recovered_UserTagAt50;
    internal object? Recovered_BufferAt58;
    internal uint m_uRecvBufferSize; // Exact name in the native receive assertion; +0x60.
    internal object? Recovered_DataAt68;
    internal uint Recovered_ConsumedAt70, Recovered_ReceivedAt74, Recovered_TransformOutStateAt78, Recovered_TransformInStateAt7c;
    internal object? Recovered_TransformOutAt80, Recovered_TransformInAt88;
    internal ulong Recovered_LengthWidthAt90;
    internal uint? Recovered_ValueAt98; // NEW representation of source-unknown value.
    internal bool NewOwnershipDropped; // NEW managed lifetime only.

    internal KG_AsyncSocketStream(NewAsyncTestProbe? probe) : base(probe)
    {
        Recovered_SourceVtableAt00 = 0x1c20790; // 0x4aa182: _ZTV20KG_AsyncSocketStream +16
        Wrote(0x00, 8, Recovered_SourceVtableAt00);
        Recovered_ReferenceCountAt20 = 1; Wrote(0x20, 8, 1);
        Recovered_PeerLowAt40 = 0; Recovered_PeerHighAt48 = 0; Wrote(0x40, 16, 0); // native memset
        Recovered_DescriptorAt28 = -1; Wrote(0x28, 4, uint.MaxValue);
        Recovered_ValueAt30 = -1; Wrote(0x30, 8, ulong.MaxValue);
        Recovered_ValueAt38 = -1; Wrote(0x38, 8, ulong.MaxValue);
        Recovered_UserTagAt50 = 0; Wrote(0x50, 8, 0);
        Recovered_BufferAt58 = null; Wrote(0x58, 8, 0);
        m_uRecvBufferSize = 0; Wrote(0x60, 4, 0);
        Recovered_DataAt68 = null; Wrote(0x68, 8, 0);
        Recovered_ConsumedAt70 = 0; Wrote(0x70, 4, 0);
        Recovered_ReceivedAt74 = 0; Wrote(0x74, 4, 0);
        Recovered_TransformOutStateAt78 = 0; Wrote(0x78, 4, 0);
        Recovered_TransformInStateAt7c = 0; Wrote(0x7c, 4, 0);
        Recovered_TransformOutAt80 = null; Wrote(0x80, 8, 0);
        Recovered_TransformInAt88 = null; Wrote(0x88, 8, 0);
        Recovered_IdentifyOutAt08 = null; Wrote(0x08, 8, 0);
        Recovered_IdentifyInAt10 = null; Wrote(0x10, 8, 0);
        Recovered_IdentifyOutStateAt18 = 0; Wrote(0x18, 4, 0);
        Recovered_IdentifyInStateAt1c = 0; Wrote(0x1c, 4, 0);
        Recovered_LengthWidthAt90 = 4; Wrote(0x90, 8, 4);
        // No source write to +0x98 or padding. CLR defaults are not source evidence.
        if (probe is not null) probe.Captured = this;
    }

    internal static bool Recovered_FinalizeForPostReleaseCount(int postReleaseCount)
        => postReleaseCount == 0; // 0x4aa163: equal-zero, NOT KG_Buffer's <=0 branch.

    internal void Recovered_FreshCleanup()
    {
        // Supported fresh-only domain. No public API can install these resources.
        if (Recovered_BufferAt58 is not null || Recovered_DataAt68 is not null || Recovered_DescriptorAt28 != -1)
            throw new InvalidOperationException("Only actually constructed fresh streams are supported.");
        Recovered_TransformOutStateAt78 = 0; Wrote(0x78, 4, 0);
        Recovered_TransformInStateAt7c = 0; Wrote(0x7c, 4, 0);
        Recovered_TransformOutAt80 = null; Wrote(0x80, 8, 0);
        Recovered_TransformInAt88 = null; Wrote(0x88, 8, 0);
        Recovered_IdentifyOutAt08 = null; Wrote(0x08, 8, 0);
        Recovered_IdentifyInAt10 = null; Wrote(0x10, 8, 0);
        Recovered_IdentifyOutStateAt18 = 0; Wrote(0x18, 4, 0);
        Recovered_IdentifyInStateAt1c = 0; Wrote(0x1c, 4, 0);
        // Null buffer skips virtual Release AND the conditional +0x58 null store.
        m_uRecvBufferSize = 0; Wrote(0x60, 4, 0);
        Recovered_DataAt68 = null; Wrote(0x68, 8, 0);
        Recovered_ConsumedAt70 = 0; Wrote(0x70, 4, 0);
        Recovered_ReceivedAt74 = 0; Wrote(0x74, 4, 0);
        // Descriptor -1 skips close AND its conditional reset store.
        Recovered_ValueAt98 = 0; Wrote(0x98, 4, 0);
        if (Probe is not null)
        {
            Probe.CleanupState = Snapshot(); // Struct observation: no allocation/callback.
            Probe.CleanupObservedBeforeDrop = !NewOwnershipDropped;
        }
        Probe?.Record(new(-1, 0, 1)); // NEW observation: actual cleanup finished.
    }

    internal void Recovered_Destructor()
    {
        Recovered_SourceVtableAt00 = 0x1c20790; // 0x4aa2ae: only source vtable restoration.
        Wrote(0x00, 8, Recovered_SourceVtableAt00);
    }
    internal void NewDropOwnership()
    {
        // NEW CLR lifetime boundary. Do not scrub unknown source bytes or replace
        // original fresh cleanup with a blanket clear. GC timing is not claimed.
        NewOwnershipDropped = true;
        Probe?.Record(new(-2, 0, 0));
    }
    internal Recovered_FreshAsyncStreamState Snapshot() => new(
        Recovered_ReferenceCountAt20, Recovered_DescriptorAt28, Recovered_ValueAt30, Recovered_ValueAt38,
        Recovered_PeerLowAt40, Recovered_PeerHighAt48, Recovered_UserTagAt50,
        Recovered_BufferAt58 is not null, m_uRecvBufferSize, Recovered_DataAt68 is not null,
        Recovered_ConsumedAt70, Recovered_ReceivedAt74, Recovered_TransformOutStateAt78, Recovered_TransformInStateAt7c,
        Recovered_TransformOutAt80 is not null, Recovered_TransformInAt88 is not null,
        Recovered_IdentifyOutAt08 is not null, Recovered_IdentifyInAt10 is not null,
        Recovered_IdentifyOutStateAt18, Recovered_IdentifyInStateAt1c, Recovered_LengthWidthAt90, Recovered_ValueAt98);
}

public readonly record struct Recovered_FreshAsyncStreamState(int References, int Descriptor,
    long ValueAt30, long ValueAt38, ulong PeerLowAt40, ulong PeerHighAt48, ulong UserTagAt50,
    bool HasBufferAt58, uint m_uRecvBufferSize, bool HasDataAt68, uint ConsumedAt70, uint ReceivedAt74,
    uint TransformOutStateAt78, uint TransformInStateAt7c, bool HasTransformOutAt80, bool HasTransformInAt88,
    bool HasIdentifyOutAt08, bool HasIdentifyInAt10, uint IdentifyOutStateAt18, uint IdentifyInStateAt1c,
    ulong LengthWidthAt90, uint? ValueAt98);

internal enum NewSourceValueKind { RawScalar, ManagedBinding, OriginalSymbol }
internal readonly record struct NewSourceStoreWitness(int Offset, int Length, ulong? Value,
    NewSourceValueKind Kind = NewSourceValueKind.RawScalar, object? ManagedIdentity = null,
    NewOriginalSymbolIdentity? Symbol = null);
internal enum NewAsyncFault { None, BeforeObjectAllocation, AfterConstruction, AfterBodyInsertion, BeforeConstructionPublication, BeforeRetainAllocation, BeforeRetainPublication }
internal sealed class NewAsyncTestProbe
{
    internal readonly NewSourceStoreWitness[] Writes = new NewSourceStoreWitness[64];
    internal int Count;
    internal NewAsyncFault Fault;
    internal KG_AsyncSocketStream? Captured;
    internal Recovered_FreshAsyncStreamState? CleanupState;
    internal bool CleanupObservedBeforeDrop;
    internal bool Overflowed;
    internal void Record(NewSourceStoreWitness value)
    {
        // NEW nonthrowing fixed-capacity observation. It cannot interrupt cleanup.
        if (Count >= Writes.Length) { Overflowed = true; return; }
        Writes[Count++] = value;
    }
}
