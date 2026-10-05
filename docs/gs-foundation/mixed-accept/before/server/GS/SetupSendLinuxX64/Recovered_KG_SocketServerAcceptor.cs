using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Net.Sockets;

[assembly: InternalsVisibleTo("GsFoundation.AcceptorStartup.Tests")]
namespace Jianxia2.Server.GS;

/// <summary>
/// Fresh owned startup subset of KG_SocketServerAcceptor: numeric IPv4 loopback
/// listener, nonblocking, Clear, epoll_create(256), and ordered UnInit. NEW policy
/// observes self SigIgn instead of changing signal disposition. No accept,
/// registration, Async installation, setup send, authentication or readiness.
/// Parameter names retain source offsets whose full semantics are not established.
/// </summary>
public sealed partial class Recovered_KG_SocketServerAcceptor : IDisposable
{
    private readonly object gate = new();
    private readonly NewListenerSourceFdSlot listenerSlot;
    private readonly NewAcceptorContainer container = new();
    private readonly NewAcceptorProbe? probe;
    private Recovered_LinuxX64LoopbackListener? listener;
    private NewOwnedEpoll? epoll;
    private IPEndPoint? endpoint;
    private bool closed;
    // The source constructor proves no initial fd/scalar values. Null is Unknown,
    // separate from actual ownership (the two resource references above).
    private int? field08, field0c, field10, field18, field1c, field20, field40;

    private Recovered_KG_SocketServerAcceptor(NewAcceptorProbe? probe)
    { this.probe = probe; listenerSlot = probe?.Listener ?? new(); }

    public static int Recovered_Init(string numericLoopbackAddress, int port,
        int parameter08, int parameter0c, int parameter10, int mode18, int mode1c,
        out Recovered_KG_SocketServerAcceptor? owner)
        => Init(numericLoopbackAddress, port, parameter08, parameter0c, parameter10, mode18, mode1c, out owner, null);

    private static int Init(string address, int port, int p08, int p0c, int p10, int m18, int m1c,
        out Recovered_KG_SocketServerAcceptor? owner, NewAcceptorProbe? probe)
    {
        owner = null;
        // NEW refusals are exceptions, never advertised as original OS failure0.
        if (p08 <= 0 || p0c <= 0 || p10 <= 0) throw new ArgumentOutOfRangeException(nameof(p08), "The three source positive parameters must be positive.");
        if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || !BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException("The acceptor requires the verified Linux x64 little-endian profile.");
        NewPinnedSystemLibc.EnsureAcceptorExports();
        var candidate = new Recovered_KG_SocketServerAcceptor(probe);
        if (probe is not null) probe.Candidate = candidate;
        try
        {
            candidate.field08 = p08; candidate.field0c = p0c; candidate.field10 = p10;
            candidate.listenerSlot.WriteInitialZero();
            candidate.field18 = m18; candidate.field1c = m1c;
            // Factory writes the real listener fd before nonblocking. Its sealed
            // slot preserves factory-failure versus caller-failure write prefixes.
            candidate.listener = Recovered_LinuxX64LoopbackListener.New_CreateForAcceptor(address, port, candidate.listenerSlot);
            candidate.field20 = -1;
            candidate.container.Clear();
            probe?.Record(NewAcceptorStep.Clear);
            // Source calls signal(13,1) here. NEW read-only refusal is deliberately
            // different: no signal/sigaction import, setting or restoration.
            string status = File.ReadAllText("/proc/self/status");
            if (probe?.RejectSigIgn == true || !Recovered_LinuxMode0SetupSender.NewSigIgnHasPipeIgnore(status))
                throw new InvalidOperationException("NEW self-SigIgn check did not prove ignored SIGPIPE; acceptor startup refused without changing signals.");
            probe?.Record(NewAcceptorStep.SigIgnObserved);
            var bound = (IPEndPoint)candidate.listener.NewBorrowedSocket.LocalEndPoint!;
            candidate.endpoint = new IPEndPoint(new IPAddress(bound.Address.GetAddressBytes()), bound.Port);
            probe?.Inject(NewAcceptorFailure.BeforeEpollAcquire);
            candidate.epoll = NewOwnedEpoll.Acquire(probe, out int actualFd, out int error);
            candidate.field20 = actualFd;
            if (probe is not null) { probe.EpollDescriptor = actualFd; probe.CreateError = error; }
            probe?.Record(NewAcceptorStep.EpollReturned);
            if (actualFd == -1) { candidate.Recovered_UnInit(); return 0; }
            probe?.Inject(NewAcceptorFailure.AfterEpollAcquire);
            candidate.field40 = 0; // Source writes only after real epoll success.
            probe?.Record(NewAcceptorStep.Field40Zero);
            probe?.Inject(NewAcceptorFailure.BeforePublication);
            owner = candidate;
            probe?.Record(NewAcceptorStep.Published);
            return 1;
        }
        catch (SocketException)
        {
            candidate.Recovered_UnInit();
            return 0; // Actual framework OS socket acquisition/option/bind/listen failure.
        }
        catch
        {
            candidate.Recovered_UnInit();
            throw; // NEW managed/injected/refusal failures are never fabricated0.
        }
    }

    /// <summary>Return an independent endpoint value; no socket, fd or callback is exposed.</summary>
    public IPEndPoint New_CopyLocalEndPoint()
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed, this);
            if (endpoint is null) throw new InvalidOperationException("No successfully published endpoint.");
            return new IPEndPoint(new IPAddress(endpoint.Address.GetAddressBytes()), endpoint.Port);
        }
    }

    public int Recovered_UnInit()
    {
        lock (gate)
        {
            if (newActiveEpollRegistrationSessions != 0 || newActiveAcceptBatchScope is not null) throw new InvalidOperationException("Cannot dispose acceptor while a registration or accept-batch scope is active.");
            if (closed) return 1;
            closed = true;
            newEpollRegistrations?.RetireForEpollShutdown();
            // Own resource references alone authorize closing. Never interpret
            // source Unknown/0/-1 as possession of an OS descriptor.
            try
            {
                if (epoll is not null)
                {
                    epoll.Dispose(); epoll = null;
                    field20 = -1;
                    probe?.Record(NewAcceptorStep.EpollRetired);
                }
            }
            finally
            {
                try
                {
                    if (listener is not null)
                    {
                        probe?.Record(NewAcceptorStep.ListenerCleanup);
                        listener.New_DisposeForAcceptor(listenerSlot); listener = null;
                    }
                }
                finally { GC.SuppressFinalize(this); }
            }
            return 1;
        }
    }
    public void Dispose() => Recovered_UnInit();
    ~Recovered_KG_SocketServerAcceptor()
    { try { Recovered_UnInit(); } catch { /* Last-resort finalizer: owned SafeHandles remain responsible. */ } }

    internal static int New_InitForTest(string address, int port, int p08, int p0c, int p10, int m18, int m1c,
        out Recovered_KG_SocketServerAcceptor? owner, NewAcceptorProbe probe)
        => Init(address, port, p08, p0c, p10, m18, m1c, out owner, probe);
    internal NewAcceptorSnapshot New_SnapshotForTest => new(field08, field0c, field10, listenerSlot.Value, field18, field1c, field20, field40, container.Count, container.Capacity);
    internal static Recovered_KG_SocketServerAcceptor New_ConstructorForTest() => new(null);
}

// Managed representation of the trivial-element vector semantics. Clear moves
// logical end to begin; retained allocation and trivial element bytes stay intact.
internal sealed partial class NewAcceptorContainer
{
    internal NewNativeEpollEvent[] Storage = [];
    internal int Count;
    internal int Capacity => Storage.Length;
    internal void Clear() => Count = 0;
}
internal readonly record struct NewAcceptorSnapshot(int? Field08, int? Field0c, int? Field10, int? Field14,
    int? Field18, int? Field1c, int? Field20, int? Field40, int Count, int Capacity);
internal enum NewAcceptorStep { Clear, SigIgnObserved, EpollReturned, Field40Zero, Published, EpollClosed, EpollRetired, ListenerCleanup }
internal enum NewAcceptorFailure { None, BeforeEpollAcquire, AfterEpollAcquire, BeforePublication }
internal sealed class NewAcceptorProbe
{
    internal readonly NewListenerSourceFdSlot Listener = new();
    internal Recovered_KG_SocketServerAcceptor? Candidate;
    internal NewAcceptorFailure Failure;
    internal bool RejectSigIgn;
    internal int? EpollDescriptor;
    internal int CreateError, CloseError, CloseResult, CloseCalls;
    internal readonly NewAcceptorStep[] Steps = new NewAcceptorStep[32];
    internal int Count;
    internal void Record(NewAcceptorStep step) { if (Count < Steps.Length) Steps[Count++] = step; }
    internal void RecordClose(int descriptor, int result, int error)
    { CloseCalls++; CloseResult = result; CloseError = error; Record(NewAcceptorStep.EpollClosed); }
    internal void Inject(NewAcceptorFailure point) { if (Failure == point) throw new NewAcceptorInjectedException(point); }
}
internal sealed class NewAcceptorInjectedException(NewAcceptorFailure point) : Exception("NEW acceptor fault at " + point) { }
