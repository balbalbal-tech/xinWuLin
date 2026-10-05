using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.SetupSend.LinuxX64")]
[assembly: InternalsVisibleTo("GsFoundation.AsyncInitResources.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.EpollRegistration.Tests")]

namespace Jianxia2.Server.GS;

internal sealed class NewOriginalSymbolIdentity
{
    internal string Name { get; }
    internal ulong SourceAddress { get; }
    private NewOriginalSymbolIdentity(string name, ulong address) { Name = name; SourceAddress = address; }
    internal static readonly NewOriginalSymbolIdentity Encode = new("_Z13KSG_EncodeBufmPhPj", 0x4ad166);
    internal static readonly NewOriginalSymbolIdentity Decode = new("_Z13KSG_DecodeBufmPhPj", 0x4ad130);
    internal static readonly NewOriginalSymbolIdentity Verify = new("_Z22KSG_VerifyIdentifyCodePhPj", 0x4ad3a6);
    internal static void Preflight() { _ = Encode; _ = Decode; _ = Verify; }
}
internal enum NewAsyncResourcePhase { Fresh, Attempting, Failed, Initialized, Uninitializing, Uninitialized }
internal readonly record struct NewAsyncInitInputs(ulong PeerLow, ulong PeerHigh, int ReceiveBytes, int SendBytes,
    uint Outgoing, uint Incoming, int Mode, int Identify);

internal sealed partial class KG_AsyncSocketStream
{
    // NEW actual ownership and pairing. Source scalar fields never authorize release.
    internal NewAsyncResourcePhase NewResourcePhase;
    internal object? NewInitCandidateIdentity;
    internal Recovered_KgBufferReference? NewOwnedReceiveBuffer;

    internal void NewBeginSourceInit(object candidate, NewAsyncInitInputs input)
    {
        NewInitCandidateIdentity = candidate;
        NewResourcePhase = NewAsyncResourcePhase.Attempting;
        Recovered_PeerLowAt40 = input.PeerLow; Wrote(0x40, 8, input.PeerLow);
        Recovered_PeerHighAt48 = input.PeerHigh; Wrote(0x48, 8, input.PeerHigh);
        Recovered_ValueAt30 = -1; Wrote(0x30, 8, ulong.MaxValue);
        Recovered_ValueAt38 = -1; Wrote(0x38, 8, ulong.MaxValue);
        Recovered_ConsumedAt70 = 0; Wrote(0x70, 4, 0);
        Recovered_ReceivedAt74 = 0; Wrote(0x74, 4, 0);
        Recovered_TransformOutStateAt78 = input.Outgoing; Wrote(0x78, 4, input.Outgoing);
        Recovered_TransformInStateAt7c = input.Incoming; Wrote(0x7c, 4, input.Incoming);
        Recovered_IdentifyOutStateAt18 = input.Outgoing; Wrote(0x18, 4, input.Outgoing);
        Recovered_IdentifyInStateAt1c = input.Incoming; Wrote(0x1c, 4, input.Incoming);
    }
    internal void NewStoreBuffer(Recovered_KgBufferReference reference)
    {
        NewOwnedReceiveBuffer = reference;
        Recovered_BufferAt58 = reference;
        WroteBinding(0x58, NewSourceValueKind.ManagedBinding, reference, null);
    }
    internal void NewStoreSize(uint size) { m_uRecvBufferSize = size; Wrote(0x60, 4, size); }
    internal void NewStoreData(object identity)
    { Recovered_DataAt68 = identity; WroteBinding(0x68, NewSourceValueKind.ManagedBinding, identity, null); }
    internal void NewStoreOriginalSymbols()
    {
        Recovered_TransformOutAt80 = NewOriginalSymbolIdentity.Encode;
        WroteBinding(0x80, NewSourceValueKind.OriginalSymbol, null, NewOriginalSymbolIdentity.Encode);
        Recovered_TransformInAt88 = NewOriginalSymbolIdentity.Decode;
        WroteBinding(0x88, NewSourceValueKind.OriginalSymbol, null, NewOriginalSymbolIdentity.Decode);
        Recovered_IdentifyOutAt08 = null; Wrote(0x08, 8, 0);
        Recovered_IdentifyInAt10 = NewOriginalSymbolIdentity.Verify;
        WroteBinding(0x10, NewSourceValueKind.OriginalSymbol, null, NewOriginalSymbolIdentity.Verify);
    }
    internal void NewCommitSourceInit(int actualDescriptor)
    {
        Recovered_DescriptorAt28 = actualDescriptor; Wrote(0x28, 4, unchecked((uint)actualDescriptor));
        Recovered_ValueAt98 = 0; Wrote(0x98, 4, 0);
        NewResourcePhase = NewAsyncResourcePhase.Initialized;
    }
    internal void NewReleaseActualBuffer(Recovered_KgBufferAllocator allocator)
    {
        if (NewOwnedReceiveBuffer is not null)
        {
            // Actual allocator Release before the source owner-null store.
            var released = allocator.NewRelease(NewOwnedReceiveBuffer);
            if (released.Status != Recovered_KgBufferReleaseStatus.ReferenceReleased)
                throw new InvalidOperationException("The actual stream buffer reference was not released.");
            NewOwnedReceiveBuffer = null;
            Recovered_BufferAt58 = null; Wrote(0x58, 8, 0);
        }
        m_uRecvBufferSize = 0; Wrote(0x60, 4, 0);
        Recovered_DataAt68 = null; Wrote(0x68, 8, 0);
    }
    internal void NewBeginSourceUnInit()
    {
        NewResourcePhase = NewAsyncResourcePhase.Uninitializing;
        Recovered_TransformOutStateAt78 = 0; Wrote(0x78, 4, 0);
        Recovered_TransformInStateAt7c = 0; Wrote(0x7c, 4, 0);
        Recovered_TransformOutAt80 = null; Wrote(0x80, 8, 0);
        Recovered_TransformInAt88 = null; Wrote(0x88, 8, 0);
        Recovered_IdentifyOutAt08 = null; Wrote(0x08, 8, 0);
        Recovered_IdentifyInAt10 = null; Wrote(0x10, 8, 0);
        Recovered_IdentifyOutStateAt18 = 0; Wrote(0x18, 4, 0);
        Recovered_IdentifyInStateAt1c = 0; Wrote(0x1c, 4, 0);
    }
    internal void NewClearSourceCursors()
    {
        Recovered_ConsumedAt70 = 0; Wrote(0x70, 4, 0);
        Recovered_ReceivedAt74 = 0; Wrote(0x74, 4, 0);
    }
    internal void NewFinishSourceUnInit(bool actuallyRetiredDescriptor)
    {
        if (actuallyRetiredDescriptor) { Recovered_DescriptorAt28 = -1; Wrote(0x28, 4, uint.MaxValue); }
        Recovered_ValueAt98 = 0; Wrote(0x98, 4, 0);
        NewResourcePhase = NewAsyncResourcePhase.Uninitialized;
    }
}

public sealed partial class NewUnpublishedAsyncArena
{
    private int newActiveResourceSessions;
    private Recovered_KgBufferAllocator? newResourceBuffers;
    internal NewAsyncResourceSession NewBorrowForResources(NewUnpublishedAsyncObject owner)
        => NewAsyncResourceSession.Acquire(this, owner);

    // This is a production ownership interface, not the old test body getter.
    internal sealed partial class NewAsyncResourceSession : IDisposable
    {
        private readonly NewUnpublishedAsyncArena arena;
        private readonly KG_AsyncSocketStream body;
        private readonly NewUnpublishedAsyncObject owner;
        private readonly Recovered_KgBufferAllocator buffers;
        private readonly int threadId = Environment.CurrentManagedThreadId;
        private bool ended;
        private NewAsyncResourceSession(NewUnpublishedAsyncArena arena, NewUnpublishedAsyncObject owner, KG_AsyncSocketStream body, Recovered_KgBufferAllocator buffers)
        { this.arena = arena; this.owner = owner; this.body = body; this.buffers = buffers; }
        internal static NewAsyncResourceSession Acquire(NewUnpublishedAsyncArena arena, NewUnpublishedAsyncObject owner, NewInstalledAsyncOwnership? authority = null)
        {
            Monitor.Enter(arena.gate);
            try
            {
                KG_AsyncSocketStream body = arena.RequireLive(owner);
                NewRequireOwnership(body, arena, owner, authority);
                if (arena.newActiveResourceSessions != 0) throw new InvalidOperationException("Only one synchronous resource session per arena.");
                arena.newResourceBuffers ??= new(new(payloadBytes: 65536, storageBytes: 2 * 1024 * 1024,
                    buffers: arena.ObjectLimit, references: arena.ObjectLimit));
                var session = new NewAsyncResourceSession(arena, owner, body, arena.newResourceBuffers);
                arena.newActiveResourceSessions++;
                return session;
            }
            catch { Monitor.Exit(arena.gate); throw; }
        }
        private void RequireThread()
        { NewRequireCreatingThread(); if (newTransferredAway) throw new InvalidOperationException("Resource session transferred its authority."); }
        private void RequireActive()
        { RequireThread(); ObjectDisposedException.ThrowIf(ended || body.NewOwnershipDropped, this); }
        internal object ActualBodyIdentity { get { RequireActive(); return body; } }
        internal NewAsyncResourcePhase Phase { get { RequireActive(); return body.NewResourcePhase; } }
        internal int SourceDescriptor { get { RequireActive(); return body.Recovered_DescriptorAt28; } }
        internal void RequireFresh()
        {
            RequireActive();
            if (body.NewResourcePhase != NewAsyncResourcePhase.Fresh || body.NewInitCandidateIdentity is not null)
                throw new InvalidOperationException("NEW resource Init permits one admitted attempt per actual body.");
            RequireResourceEmpty(body);
        }
        internal void BeginInit(object candidate, NewAsyncInitInputs inputs)
        { RequireFresh(); body.NewBeginSourceInit(candidate, inputs); }
        internal void AllocateBuffer(int bytes) { RequireActive(); body.NewStoreBuffer(buffers.NewAllocate(bytes)); }
        internal void ReadAndStoreSize() { RequireActive(); body.NewStoreSize(buffers.Recovered_GetSize(body.NewOwnedReceiveBuffer!)); }
        internal void ReadAndStoreData() { RequireActive(); body.NewStoreData(buffers.NewGetDataIdentity(body.NewOwnedReceiveBuffer!)); }
        internal void StoreSymbols() { RequireActive(); body.NewStoreOriginalSymbols(); }
        internal void CommitInit(int descriptor) { RequireActive(); body.NewCommitSourceInit(descriptor); }
        internal void FailInit()
        {
            RequireActive();
            body.NewReleaseActualBuffer(buffers);
            body.NewResourcePhase = NewAsyncResourcePhase.Failed;
        }
        internal void RequireUnInitPair(object candidate)
        {
            RequireActive();
            if (!ReferenceEquals(body.NewInitCandidateIdentity, candidate)) throw new InvalidOperationException("Foreign candidate cannot uninitialize this actual body.");
            if (body.NewResourcePhase is not (NewAsyncResourcePhase.Initialized or NewAsyncResourcePhase.Uninitializing or NewAsyncResourcePhase.Uninitialized))
                throw new InvalidOperationException("Full UnInit requires an actual completed Init.");
        }
        internal void BeginUnInit(object candidate)
        {
            RequireUnInitPair(candidate);
            body.NewBeginSourceUnInit();
            body.NewReleaseActualBuffer(buffers);
            body.NewClearSourceCursors();
        }
        internal void FinishUnInit(bool actualRetirement) { RequireActive(); body.NewFinishSourceUnInit(actualRetirement); }
        public void Dispose()
        {
            NewRequireCreatingThread(); if (ended) return;
            ended = true; arena.newActiveResourceSessions--; Monitor.Exit(arena.gate);
        }
        // Observation only. No production initializer uses any test getter.
        internal Recovered_FreshAsyncStreamState NewSnapshotForTest { get { RequireActive(); return body.Snapshot(); } }
        internal byte[] NewKnownnessForTest { get { RequireActive(); return body.NewCopyKnownness(); } }
        internal Recovered_KgBufferUsage NewBufferUsageForTest { get { RequireActive(); return buffers.NewUsage; } }
        internal object? NewBufferIdentityForTest { get { RequireActive(); return body.NewOwnedReceiveBuffer; } }
        internal object? NewDataIdentityForTest { get { RequireActive(); return body.Recovered_DataAt68; } }
        internal NewDataInspection NewBorrowDataForTest()
        {
            RequireActive();
            var identity = buffers.NewGetDataIdentity(body.NewOwnedReceiveBuffer!);
            if (!ReferenceEquals(identity, body.Recovered_DataAt68)) throw new InvalidOperationException("Data binding differs from actual owned buffer.");
            return new(identity.NewBorrow());
        }
        internal sealed class NewDataInspection : IDisposable
        {
            private readonly Recovered_KgBufferAllocator.NewBufferDataIdentity.NewBufferDataBorrow borrow;
            internal NewDataInspection(Recovered_KgBufferAllocator.NewBufferDataIdentity.NewBufferDataBorrow borrow) => this.borrow = borrow;
            internal Span<byte> Bytes => borrow.Bytes;
            public void Dispose() => borrow.Dispose();
        }
    }
}
