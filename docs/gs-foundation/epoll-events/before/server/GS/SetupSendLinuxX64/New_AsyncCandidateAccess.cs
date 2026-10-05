using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
[assembly: InternalsVisibleTo("GsFoundation.AsyncInitResources.Tests")]

namespace Jianxia2.Server.GS;

public sealed partial class NewLinuxAcceptedCandidate
{
    private int newActiveAsyncAccess;
    private object? newAsyncBodyIdentity;
    internal NewAsyncCandidateAccess NewBorrowForAsyncResources() => NewAsyncCandidateAccess.Acquire(this);

    // Actual private candidate access. No test getter or caller fd supplies authority.
    internal sealed partial class NewAsyncCandidateAccess : IDisposable
    {
        private readonly NewLinuxAcceptedCandidate candidate;
        private readonly int threadId = Environment.CurrentManagedThreadId;
        private bool ended;
        private NewAsyncCandidateAccess(NewLinuxAcceptedCandidate candidate) => this.candidate = candidate;
        internal static NewAsyncCandidateAccess Acquire(NewLinuxAcceptedCandidate candidate, NewInstalledAsyncOwnership? authority = null)
        {
            Monitor.Enter(candidate.gate);
            try
            {
                NewRequireInstalledOwnership(candidate, authority);
                // A paired, already-retired candidate remains usable only for matched cleanup.
                ObjectDisposedException.ThrowIf(candidate.closed && candidate.newAsyncBodyIdentity is null, candidate);
                if (candidate.newActiveAsyncAccess != 0) throw new InvalidOperationException("One synchronous Async access per candidate.");
                if (candidate.newSetupResult != 1 || !candidate.newSetupAttempted || candidate.sourcePeer is null || candidate.socket is null)
                    throw new InvalidOperationException("Actual successful mode0 setup and native peer are required.");
                if (candidate.sourceSetupMode != 0 || candidate.sourceIdentifyMode != 2)
                    throw new InvalidOperationException("NEW Async resource profile admits actual source mode0/identify2 only.");
                var result = new NewAsyncCandidateAccess(candidate);
                candidate.newActiveAsyncAccess++;
                return result;
            }
            catch { Monitor.Exit(candidate.gate); throw; }
        }
        private void RequireThread()
        { if (Environment.CurrentManagedThreadId != threadId) throw new InvalidOperationException("Async candidate access belongs to its creating thread."); }
        internal void RequireActive()
        { RequireThread(); ObjectDisposedException.ThrowIf(ended, this); if (newTransferredAway) throw new InvalidOperationException("Candidate access transferred its authority."); }
        internal object ActualCandidateIdentity { get { RequireActive(); return candidate; } }
        internal NewAsyncInitInputs Inputs
        {
            get
            {
                RequireActive(); var peer = candidate.sourcePeer!.Value;
                ulong low = peer.Family | ((ulong)peer.PortNetworkOrder << 16) | ((ulong)peer.AddressNetworkOrder << 32);
                return new(low, peer.Zero, candidate.sourceReceiveBytes, candidate.sourceSendBytes,
                    candidate.newSetupOutputs.Outgoing, candidate.newSetupOutputs.Incoming, candidate.sourceSetupMode, candidate.sourceIdentifyMode);
            }
        }
        internal void RequireCanPair(object body)
        {
            RequireActive(); ObjectDisposedException.ThrowIf(candidate.closed, candidate);
            if (candidate.newAsyncBodyIdentity is not null) throw new InvalidOperationException("Candidate already entered an Async resource attempt.");
        }
        internal void CommitPair(object body) { RequireActive(); candidate.newAsyncBodyIdentity = body; }
        internal void RequirePair(object body)
        {
            RequireActive();
            if (!ReferenceEquals(candidate.newAsyncBodyIdentity, body)) throw new InvalidOperationException("Actual candidate/body pairing differs.");
        }
        internal NewAsyncNonblockResult SetNonBlocking()
        {
            RequireActive(); ObjectDisposedException.ThrowIf(candidate.closed, candidate);
            bool held = false;
            try
            {
                candidate.handle.DangerousAddRef(ref held);
                int fd = checked((int)candidate.handle.DangerousGetHandle());
                return NewNativeAsyncResources.SetNonBlocking(fd);
            }
            finally { if (held) candidate.handle.DangerousRelease(); }
        }
        internal NewAsyncOptionResult SetSendBuffer()
        {
            RequireActive(); ObjectDisposedException.ThrowIf(candidate.closed, candidate);
            bool held = false;
            try
            {
                candidate.handle.DangerousAddRef(ref held);
                int fd = checked((int)candidate.handle.DangerousGetHandle());
                return NewNativeAsyncResources.SetSendBuffer(fd, candidate.sourceSendBytes);
            }
            finally { if (held) candidate.handle.DangerousRelease(); }
        }
        internal void CloseMatchedOwner(object body)
        {
            RequirePair(body);
            // No DangerousAddRef is held here. Public Dispose's reentrancy guard
            // is bypassed only by this matching active, privately created access.
            candidate.NewDisposeOwnedUnderGate();
        }
        internal bool ActualOwnerRetired
        { get { RequireActive(); return candidate.closed && candidate.handle.IsClosed; } }
        public void Dispose()
        {
            RequireThread(); if (ended) return;
            ended = true; candidate.newActiveAsyncAccess--; Monitor.Exit(candidate.gate);
        }
    }
}

internal readonly record struct NewAsyncNonblockResult(int Descriptor, int GetResult, int GetError, int SetResult, int SetError)
{ internal int SourceReturn => SetResult == 0 ? 1 : 0; }
internal readonly record struct NewAsyncOptionResult(int Descriptor, int Result, int Error);
internal static class NewNativeAsyncResources
{
    [DllImport("libc.so.6", EntryPoint = "fcntl", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int Fcntl(int descriptor, int command, int value);
    [DllImport("libc.so.6", EntryPoint = "setsockopt", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int SetSocketOption(int descriptor, int level, int option, ref int value, uint length);
    internal static NewAsyncNonblockResult SetNonBlocking(int descriptor)
    {
        int flags = Fcntl(descriptor, 3, 0);
        int firstError = Marshal.GetLastPInvokeError();
        // The source does not short circuit a failed F_GETFL.
        int result = Fcntl(descriptor, 4, flags | 0x800);
        int secondError = Marshal.GetLastPInvokeError();
        return new(descriptor, flags, firstError, result, secondError);
    }
    internal static NewAsyncOptionResult SetSendBuffer(int descriptor, int bytes)
    {
        int result = SetSocketOption(descriptor, 1, 7, ref bytes, 4);
        int error = Marshal.GetLastPInvokeError();
        return new(descriptor, result, error);
    }
}
