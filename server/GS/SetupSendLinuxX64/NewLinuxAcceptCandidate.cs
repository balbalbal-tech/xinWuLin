using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Buffers.Binary;

[assembly: InternalsVisibleTo("GsFoundation.AcceptCandidate.Tests")]
namespace Jianxia2.Server.GS;

/// <summary>NEW split result. Candidate is actual ownership of one accepted connection,
/// not original4ab4e6 success, setup completion, epoll registration or Async installation.</summary>
public enum NewAcceptCandidateStatus { NativeError = -1, WouldBlock = -2, Candidate = 1 }

public static class NewLinuxAcceptCandidate
{
    /// <summary>Accept one real own-loopback candidate. Original EINTR retries and
    /// errno11/other-error distinctions apply. NEW metadata/managed failures throw.
    /// Candidate lifetime is independent of the listening acceptor after publication.</summary>
    public static NewAcceptCandidateStatus TryAccept(Recovered_KG_SocketServerAcceptor acceptor,
        out NewLinuxAcceptedCandidate? candidate, out int nativeError)
    {
        ArgumentNullException.ThrowIfNull(acceptor);
        return acceptor.New_AcceptCandidate(out candidate, out nativeError, null);
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    internal NewAcceptCandidateStatus New_AcceptCandidate(out NewLinuxAcceptedCandidate? candidate,
        out int nativeError, NewAcceptCandidateProbe? observation)
    {
        candidate = null; nativeError = 0;
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed, this);
            NewRequireNoEventBorrow(); // NEW exclusive event scope, before native accept.
            if (listener is null) throw new InvalidOperationException("No owned listener.");
            NewPinnedSystemLibc.EnsureAcceptExport(); // Same held verified libc, no new resolver.
            NewNativeAccept.ValidateAbi();
            var listenerHandle = listener.NewBorrowedSocket.SafeHandle;
            bool held = false;
            try
            {
                listenerHandle.DangerousAddRef(ref held);
                observation?.Record(NewAcceptCandidateStep.ListenerRetained);
                int descriptor = checked((int)listenerHandle.DangerousGetHandle());
                return NewLinuxAcceptedCandidate.Acquire(descriptor, field18 ?? throw new InvalidOperationException("Unknown source setup mode."), field0c ?? throw new InvalidOperationException("Unknown receive size."), field10 ?? throw new InvalidOperationException("Unknown send size."), field1c ?? throw new InvalidOperationException("Unknown identify mode."), out candidate, out nativeError, observation);
            }
            finally
            {
                if (held) { listenerHandle.DangerousRelease(); observation?.Record(NewAcceptCandidateStep.ListenerReleased); }
            }
        }
    }
}

/// <summary>NEW exclusive owner of a native-accepted connection. Public access is
/// copied endpoints and Dispose only; the separate fixed setup service can send. No registration, stream install,
/// socket/fd borrowing, callback, replacement handle or readiness authority.</summary>
public sealed partial class NewLinuxAcceptedCandidate : IDisposable
{
    private readonly object gate = new();
    private readonly SafeSocketHandle handle = new(); // Owning, invalid -1, before accept.
    private readonly NewAcceptCandidateProbe? observation;
    private readonly int sourceSetupMode, sourceReceiveBytes, sourceSendBytes, sourceIdentifyMode;
    private NewNativePeer? sourcePeer;
    private Socket? socket;
    private IPEndPoint? local, peer;
    private bool closed;
    private NewLinuxAcceptedCandidate(int sourceSetupMode, int receiveBytes, int sendBytes, int identifyMode, NewAcceptCandidateProbe? observation)
    { this.sourceSetupMode = sourceSetupMode; sourceReceiveBytes = receiveBytes; sourceSendBytes = sendBytes; sourceIdentifyMode = identifyMode; this.observation = observation; }

    internal static NewAcceptCandidateStatus Acquire(int listenerDescriptor, int sourceSetupMode, int receiveBytes, int sendBytes, int identifyMode, out NewLinuxAcceptedCandidate? published,
        out int nativeError, NewAcceptCandidateProbe? observation)
    {
        published = null; nativeError = 0;
        var owned = new NewLinuxAcceptedCandidate(sourceSetupMode, receiveBytes, sendBytes, identifyMode, observation);
        bool transferred = false;
        try
        {
            while (true)
            {
                NewNativeAccept.Reset(out var address, out uint length);
                observation?.RecordAttempt(address, length);
                observation?.Inject(NewAcceptCandidateFault.BeforeAccept);
                // NO observer, allocation, validation or fallible bookkeeping
                // between the real returned fd/error and installation below.
                int descriptor = NewNativeAccept.Accept(listenerDescriptor, ref address, ref length);
                int error = Marshal.GetLastPInvokeError();
                if (descriptor != -1) Marshal.InitHandle(owned.handle, (nint)descriptor);
                if (descriptor == -1)
                {
                    observation?.RecordError(error);
                    var disposition = NewNativeAccept.ClassifyError(error);
                    if (disposition == NewAcceptErrorDisposition.Retry) continue;
                    nativeError = error;
                    return disposition == NewAcceptErrorDisposition.WouldBlock ? NewAcceptCandidateStatus.WouldBlock : NewAcceptCandidateStatus.NativeError;
                }
                // All subsequent exceptions converge on Dispose of this same handle.
                observation?.AfterInstallation(owned.handle, address, length);
                observation?.Inject(NewAcceptCandidateFault.AfterInstall);
                var checkedAddress = address;
                uint checkedLength = length;
                observation?.ApplyNewMetadataFault(ref checkedAddress, ref checkedLength);
                IPEndPoint expectedPeer = NewNativeAccept.ParsePeer(checkedAddress, checkedLength);
                observation?.Inject(NewAcceptCandidateFault.BeforeSocketWrapper);
                owned.socket = new Socket(owned.handle);
                observation?.AfterWrapper(owned.socket);
                observation?.Inject(NewAcceptCandidateFault.AfterSocketWrapper);
                if (owned.socket.AddressFamily != AddressFamily.InterNetwork || owned.socket.SocketType != SocketType.Stream ||
                    owned.socket.ProtocolType != ProtocolType.Tcp || owned.socket.LocalEndPoint is not IPEndPoint actualLocal ||
                    owned.socket.RemoteEndPoint is not IPEndPoint actualPeer || !IsOwnLoopback(actualLocal) || !IsOwnLoopback(actualPeer) ||
                    !actualPeer.Equals(expectedPeer))
                    throw new InvalidOperationException("NEW accepted Socket metadata did not match actual IPv4 loopback peer; no candidate published.");
                owned.local = Copy(actualLocal); owned.peer = Copy(actualPeer);
                owned.sourcePeer = address; // Preserve the actual returned 16B, including its final QWORD.
                observation?.Inject(NewAcceptCandidateFault.BeforePublication);
                published = owned; transferred = true;
                observation?.Record(NewAcceptCandidateStep.Published);
                return NewAcceptCandidateStatus.Candidate;
            }
        }
        finally { if (!transferred) owned.Dispose(); }
    }

    private static bool IsOwnLoopback(IPEndPoint endpoint) => endpoint.Port > 0 &&
        endpoint.Address.AddressFamily == AddressFamily.InterNetwork && endpoint.Address.GetAddressBytes()[0] == 127;
    private static IPEndPoint Copy(IPEndPoint endpoint) => new(new IPAddress(endpoint.Address.GetAddressBytes()), endpoint.Port);
    public IPEndPoint CopyLocalEndPoint() { lock (gate) { ObjectDisposedException.ThrowIf(closed, this); return Copy(local!); } }
    public IPEndPoint CopyPeerEndPoint() { lock (gate) { ObjectDisposedException.ThrowIf(closed, this); return Copy(peer!); } }

    public void Dispose()
    {
        lock (gate)
        {
            if (newActiveAsyncAccess != 0) throw new InvalidOperationException("Cannot dispose candidate while Async resource access is active.");
            if (!closed && newInstalledOwnership is not null) throw new InvalidOperationException("Candidate public close authority has transferred.");
            NewDisposeOwnedUnderGate();
        }
    }
    private void NewDisposeOwnedUnderGate()
    {
        if (closed) return;
        closed = true;
        try
        {
            if (socket is not null)
            {
                // Existing source normal-domain linger(1,0) then close policy.
                // A constructor-failure path has only the owning SafeSocketHandle;
                // its framework ReleaseHandle takes the abortive cleanup path.
                try { socket.SetRawSocketOption(1, 13, [1, 0, 0, 0, 0, 0, 0, 0]); }
                catch (SocketException) { }
                catch (ObjectDisposedException) { }
                finally { socket.Dispose(); }
            }
        }
        finally
        {
            // Socket uses this SAME handle object. This is idempotent, never
            // a second raw close, even if Socket construction itself failed.
            handle.Dispose();
            observation?.RecordDisposed(handle);
            GC.SuppressFinalize(this);
        }
    }
    ~NewLinuxAcceptedCandidate() { try { Dispose(); } catch { /* SafeHandle retains finalization responsibility. */ } }
}

[StructLayout(LayoutKind.Sequential)]
internal struct NewNativePeer
{
    internal ushort Family, PortNetworkOrder;
    internal uint AddressNetworkOrder;
    internal ulong Zero;
}
internal enum NewAcceptErrorDisposition { Retry, WouldBlock, Fatal }
internal static class NewNativeAccept
{
    [DllImport("libc.so.6", EntryPoint = "accept", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int NativeAccept(int descriptor, ref NewNativePeer address, ref uint length);
    internal static int Accept(int descriptor, ref NewNativePeer address, ref uint length) => NativeAccept(descriptor, ref address, ref length);
    internal static void ValidateAbi()
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || !BitConverter.IsLittleEndian ||
            Marshal.SizeOf<NewNativePeer>() != 16 || Marshal.OffsetOf<NewNativePeer>(nameof(NewNativePeer.AddressNetworkOrder)).ToInt32() != 4 ||
            Marshal.OffsetOf<NewNativePeer>(nameof(NewNativePeer.Zero)).ToInt32() != 8)
            throw new PlatformNotSupportedException("NEW native accept profile requires exact Linux x64 sockaddr_in16/socklen_t32 ABI.");
    }
    internal static void Reset(out NewNativePeer address, out uint length) { address = default; length = 16; }
    internal static NewAcceptErrorDisposition ClassifyError(int error) => error == 4 ? NewAcceptErrorDisposition.Retry :
        error == 11 ? NewAcceptErrorDisposition.WouldBlock : NewAcceptErrorDisposition.Fatal;
    internal static IPEndPoint ParsePeer(NewNativePeer address, uint length)
    {
        if (length != 16 || address.Family != 2 || (address.AddressNetworkOrder & 0xff) != 127)
            throw new InvalidOperationException("NEW accept peer metadata refusal: expected exactly16 bytes, AF_INET and loopback.");
        Span<byte> bytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, address.AddressNetworkOrder);
        int port = BinaryPrimitives.ReverseEndianness(address.PortNetworkOrder);
        if (port == 0) throw new InvalidOperationException("NEW accepted peer had no representable active port.");
        return new IPEndPoint(new IPAddress(bytes), port);
    }
}

internal enum NewAcceptCandidateFault { None, BeforeAccept, AfterInstall, BeforeSocketWrapper, AfterSocketWrapper, BeforePublication }
internal enum NewAcceptCandidateStep { ListenerRetained, BeforeAccept, NativeError, Installed, Wrapped, Published, Disposed, ListenerReleased }
internal enum NewAcceptMetadataFault { None, Length, Family, NonLoopback, ZeroPort }
internal sealed class NewAcceptCandidateProbe
{
    internal NewAcceptCandidateFault Fault;
    internal NewAcceptMetadataFault MetadataFault;
    internal SafeSocketHandle? AcceptedHandle;
    internal Socket? WrappedSocket;
    internal NewNativePeer ActualPeer;
    internal uint ActualLength;
    internal int Attempts, LastError, DisposeTransitions;
    internal bool AllAttemptsReset = true, HandleClosed;
    internal readonly NewAcceptCandidateStep[] Steps = new NewAcceptCandidateStep[32];
    internal int Count;
    // Fixed friend-only observation barriers. Tests read actual F_GETFL while
    // the private handle is held here. No callback or synthetic syscall response.
    internal bool PauseAfterInstall, PauseAfterWrapper;
    internal readonly ManualResetEventSlim Installed = new(), ContinueInstall = new(), Wrapped = new(), ContinueWrapper = new();
    internal void Record(NewAcceptCandidateStep step) { if (Count >= 0 && Count < Steps.Length) Steps[Count++] = step; }
    internal void RecordAttempt(NewNativePeer peer, uint length)
    { Attempts++; AllAttemptsReset &= peer.Family == 0 && peer.PortNetworkOrder == 0 && peer.AddressNetworkOrder == 0 && peer.Zero == 0 && length == 16; Record(NewAcceptCandidateStep.BeforeAccept); }
    internal void RecordError(int error) { LastError = error; Record(NewAcceptCandidateStep.NativeError); }
    internal void AfterInstallation(SafeSocketHandle handle, NewNativePeer address, uint length)
    {
        AcceptedHandle = handle; ActualPeer = address; ActualLength = length; Record(NewAcceptCandidateStep.Installed);
        if (PauseAfterInstall) { Installed.Set(); if (!ContinueInstall.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("NEW test observation barrier"); }
    }
    internal void AfterWrapper(Socket socket)
    {
        WrappedSocket = socket; Record(NewAcceptCandidateStep.Wrapped);
        if (PauseAfterWrapper) { Wrapped.Set(); if (!ContinueWrapper.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("NEW test observation barrier"); }
    }
    internal void Inject(NewAcceptCandidateFault point) { if (Fault == point) throw new NewAcceptCandidateInjectedException(point); }
    internal void ApplyNewMetadataFault(ref NewNativePeer peer, ref uint length)
    {
        switch (MetadataFault)
        {
            case NewAcceptMetadataFault.Length: length = 17; break;
            case NewAcceptMetadataFault.Family: peer.Family = 10; break;
            case NewAcceptMetadataFault.NonLoopback: peer.AddressNetworkOrder = 0x0100000a; break;
            case NewAcceptMetadataFault.ZeroPort: peer.PortNetworkOrder = 0; break;
        }
    }
    internal void RecordDisposed(SafeSocketHandle handle) { DisposeTransitions++; HandleClosed = handle.IsClosed; Record(NewAcceptCandidateStep.Disposed); }
}
internal sealed class NewAcceptCandidateInjectedException(NewAcceptCandidateFault point) : Exception("NEW accept candidate failure at " + point) { }
