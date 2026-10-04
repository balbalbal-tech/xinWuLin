using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: InternalsVisibleTo("GsFoundation.SocketStartup.Tests")]
namespace Jianxia2.Server.GS;

/// <summary>
/// Actual owned listener for a narrow valid-domain subset of factory0x4a7f5d and
/// following nonblocking helper0x4a6fd6. NEW restriction: canonical dotted-decimal
/// IPv4 loopback only, with an explicitly representable port. Not native accept,
/// accepted-peer setup, event-pump startup, authentication or server readiness.
/// </summary>
public sealed class Recovered_LinuxX64LoopbackListener : IDisposable
{
    private readonly object _gate = new();
    private readonly Socket _socket;
    private Action<Socket>? _newBeforeCloseObserver;
    private bool _disposed;
    public const int SourceListenBacklogArgument = 8;

    private Recovered_LinuxX64LoopbackListener(Socket socket, Action<Socket>? newBeforeCloseObserver)
    { _socket = socket; _newBeforeCloseObserver = newBeforeCloseObserver; }

    /// <summary>
    /// Borrowed actual Socket for the own-peer probe. This owner retains exclusive
    /// lifetime responsibility. Do not close it, change its options or register it
    /// with another owner. The caller's accept operation remains a NEW probe step.
    /// </summary>
    public Socket NewBorrowedSocket
    {
        get { lock (_gate) { ObjectDisposedException.ThrowIf(_disposed, this); return _socket; } }
    }

    public static Recovered_LinuxX64LoopbackListener Recovered_Create(string numericLoopbackAddress, int port)
        => CreateCore(numericLoopbackAddress, port, NewListenerFailurePoint.None, null, null);

    private static IPAddress ValidateEndpoint(string numericLoopbackAddress, int port)
    {
        if (port < 0 || port > ushort.MaxValue) throw new ArgumentOutOfRangeException(nameof(port), "NEW policy refuses native low16 port truncation.");
        ArgumentNullException.ThrowIfNull(numericLoopbackAddress);
        if (numericLoopbackAddress.Length is < 9 or > 15)
            throw new ArgumentException("Canonical IPv4 loopback text must be9..15 ASCII characters.", nameof(numericLoopbackAddress));
        // inet_addr accepts historical abbreviated/octal forms and maps invalid
        // input to all-interfaces in the source caller. Neither route is inferred here.
        string[] pieces = numericLoopbackAddress.Split('.');
        if (pieces.Length != 4) throw new ArgumentException("Only canonical dotted-decimal IPv4 loopback is supported.", nameof(numericLoopbackAddress));
        var octets = new byte[4];
        for (int i = 0; i < pieces.Length; i++)
        {
            string piece = pieces[i];
            if (piece.Length is < 1 or > 3 || (piece.Length > 1 && piece[0] == '0'))
                throw new ArgumentException("Only canonical dotted-decimal IPv4 loopback is supported.", nameof(numericLoopbackAddress));
            int value = 0;
            foreach (char c in piece)
            {
                if (c < '0' || c > '9') throw new ArgumentException("Only ASCII decimal IPv4 octets are supported.", nameof(numericLoopbackAddress));
                value = value * 10 + c - '0';
            }
            if (value > byte.MaxValue) throw new ArgumentException("IPv4 octet exceeds255.", nameof(numericLoopbackAddress));
            octets[i] = (byte)value;
        }
        if (octets[0] != 127) throw new ArgumentException("NEW policy restricts the listener to IPv4 loopback.", nameof(numericLoopbackAddress));
        return new IPAddress(octets);
    }

    private static Recovered_LinuxX64LoopbackListener CreateCore(string address, int port, NewListenerFailurePoint newFailure,
        Action<Socket>? newCreatedObserver, Action<Socket>? newBeforeCloseObserver)
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || !BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException("This source-bounded socket option profile requires Linux x64 little-endian.");
        IPAddress ip = ValidateEndpoint(address, port); // Before socket creation; no DNS or fallback bind.
        Socket? owned = null;
        try
        {
            NewInject(newFailure, NewListenerFailurePoint.BeforeSocketCreate);
            // Source socket(2,1,0) selects TCP for this Linux IPv4 stream domain.
            // NEW managed normalization: explicit TCP preserves correct accepted-Socket
            // metadata; .NET otherwise retains Unspecified despite kernel SO_PROTOCOL=6.
            owned = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            newCreatedObserver?.Invoke(owned); // Internal NEW test observation, never replaces an OS operation.
            NewInject(newFailure, NewListenerFailurePoint.AfterSocketCreate);
            // The portable ReuseAddress enum enables SO_REUSEPORT in the tested runtime.
            // Use the official raw API for exactly source SOL_SOCKET=1/SO_REUSEADDR=2.
            owned.SetRawSocketOption(1, 2, [1, 0, 0, 0]);
            NewInject(newFailure, NewListenerFailurePoint.AfterReuseAddress);
            owned.Bind(new IPEndPoint(ip, port));
            NewInject(newFailure, NewListenerFailurePoint.AfterBind);
            owned.Listen(SourceListenBacklogArgument);
            NewInject(newFailure, NewListenerFailurePoint.AfterListen);
            // Source caller4ab3aa invokes4a6fd6 after listener factory returns.
            // This framework operation preserves the source normal-domain effect;
            // native fcntl error/signed-flag quirks are not reproduced.
            owned.Blocking = false;
            NewInject(newFailure, NewListenerFailurePoint.AfterNonblocking);
            NewInject(newFailure, NewListenerFailurePoint.BeforeOwnershipPublication);
            var result = new Recovered_LinuxX64LoopbackListener(owned, newBeforeCloseObserver);
            owned = null; // Publish only after all operations and owner allocation succeed.
            return result;
        }
        catch
        {
            if (owned is not null) CloseOwnedSocket(owned, newBeforeCloseObserver);
            throw; // Preserve actual SocketException versus explicit NEW injected exception.
        }
    }

    private static void CloseOwnedSocket(Socket socket, Action<Socket>? newBeforeCloseObserver)
    {
        try
        {
            // Source0x4a7086 attempts SO_LINGER(on=1,seconds=0), ignores its return,
            // then closes. Framework exceptions are an explicitly NEW adaptation.
            try { socket.SetRawSocketOption(1, 13, [1, 0, 0, 0, 0, 0, 0, 0]); }
            catch (SocketException) { /* Still close the actual owned resource. */ }
            catch (ObjectDisposedException) { /* Caller violated borrowing; close remains idempotent. */ }
            newBeforeCloseObserver?.Invoke(socket); // NEW tests read actual option before actual Dispose.
        }
        finally { socket.Dispose(); }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            var observer = _newBeforeCloseObserver;
            _newBeforeCloseObserver = null;
            CloseOwnedSocket(_socket, observer);
        }
    }

    // Internal friend-test seam. Failures occur around real operations, never as
    // fabricated successful OS calls or a public listener configuration option.
    internal static Recovered_LinuxX64LoopbackListener New_CreateWithFault(string address, int port,
        NewListenerFailurePoint newFailure, Action<Socket>? newCreatedObserver, Action<Socket>? newBeforeCloseObserver)
        => CreateCore(address, port, newFailure, newCreatedObserver, newBeforeCloseObserver);
    private static void NewInject(NewListenerFailurePoint requested, NewListenerFailurePoint current)
    { if (requested == current) throw new NewInjectedListenerFailure(current); }
}

internal enum NewListenerFailurePoint
{ None, BeforeSocketCreate, AfterSocketCreate, AfterReuseAddress, AfterBind, AfterListen, AfterNonblocking, BeforeOwnershipPublication }
internal sealed class NewInjectedListenerFailure(NewListenerFailurePoint point)
    : Exception("NEW deterministic listener test failure at " + point)
{ internal NewListenerFailurePoint Point { get; } = point; }
