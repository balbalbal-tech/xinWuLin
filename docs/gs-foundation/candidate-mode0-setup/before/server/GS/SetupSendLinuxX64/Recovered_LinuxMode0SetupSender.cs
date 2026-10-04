using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: InternalsVisibleTo("GsFoundation.SetupSend.LinuxX64.Tests")]
namespace Jianxia2.Server.GS;

/// <summary>
/// Source mode0 setup memory/send/release composition for own IPv4 loopback peers.
/// Linux x64 glibc only; explicit-clock producer, NEW serialized lifetime and
/// ignored-SIGPIPE precondition. Does not implement original accept, Async init,
/// process-global clock state, authentication or readiness publication.
/// The caller keeps exclusive socket ownership; no concurrent signal writers.
/// </summary>
public static class Recovered_LinuxMode0SetupSender
{
    public static int Recovered_SetupMode0(Socket socket, Recovered_Mode0SetupProducer producer,
        ref Recovered_SetupStatePair outputs) => Setup(socket, producer, ref outputs, null);

    private static int Setup(Socket socket, Recovered_Mode0SetupProducer producer,
        ref Recovered_SetupStatePair outputs, NewSetupSendProbe? probe)
    {
        ValidatePlatform();
        ArgumentNullException.ThrowIfNull(producer);
        ValidateOwnLoopbackSocket(socket);
        if (probe?.RejectSigIgnObservation == true) throw new InvalidOperationException("NEW injected unavailable SIGPIPE observation; no send permitted.");
        RequireIgnoredSigPipe(); // Real own-process read, always before Produce.
        using var borrow = producer.NewProduceAndBorrowForSetup(ref outputs, probe?.Borrow);
        var handle = socket.SafeHandle;
        bool held = false;
        try
        {
            handle.DangerousAddRef(ref held);
            probe?.Record(NewSendLifetime.HandleRetained);
            if (probe?.FailAfterHandleReference == true) throw new NewSetupSendInjectedException();
            int descriptor = checked((int)handle.DangerousGetHandle());
            if (descriptor < 0) throw new ObjectDisposedException(nameof(Socket));
            return NewLinuxSend44.Run(descriptor, borrow.Bytes, probe?.Trace, null, probe?.Borrow.CapturedStorage) == 1 ? 1 : 0;
        }
        finally
        {
            if (held) { handle.DangerousRelease(); probe?.Record(NewSendLifetime.HandleReleased); }
            // The using scope next ends allocator borrowing, releases the actual
            // temporary payload, then exits the producer lock. No descriptor close.
        }
    }

    private static void ValidatePlatform()
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || !BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException("This source-bounded libc ABI requires Linux x64 little-endian.");
        if (Marshal.SizeOf<NewLinuxSend44.PollFd>() != 8 || Marshal.OffsetOf<NewLinuxSend44.PollFd>(nameof(NewLinuxSend44.PollFd.Events)).ToInt32() != 4 || Marshal.OffsetOf<NewLinuxSend44.PollFd>(nameof(NewLinuxSend44.PollFd.Returned)).ToInt32() != 6)
            throw new PlatformNotSupportedException("Unexpected pollfd ABI layout.");
        NewPinnedSystemLibc.EnsureBound(); // Identity, exports and actual binding precede Produce/ref output changes.
    }

    private static void ValidateOwnLoopbackSocket(Socket socket)
    {
        ArgumentNullException.ThrowIfNull(socket);
        ObjectDisposedException.ThrowIf(socket.SafeHandle.IsClosed || socket.SafeHandle.IsInvalid, socket);
        if (socket.AddressFamily != AddressFamily.InterNetwork || socket.SocketType != SocketType.Stream || socket.ProtocolType != ProtocolType.Tcp ||
            !IsLoopbackEndpoint(socket.LocalEndPoint) || !IsLoopbackEndpoint(socket.RemoteEndPoint))
            throw new ArgumentException("NEW profile requires both endpoints of an existing own IPv4 loopback TCP connection.", nameof(socket));
    }
    private static bool IsLoopbackEndpoint(EndPoint? endpoint) => endpoint is IPEndPoint ip && ip.Port > 0 &&
        ip.Address.AddressFamily == AddressFamily.InterNetwork && ip.Address.GetAddressBytes()[0] == 127;

    private static void RequireIgnoredSigPipe()
    {
        string status;
        try { status = File.ReadAllText("/proc/self/status"); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        { throw new InvalidOperationException("Own-process SIGPIPE disposition could not be observed; raw flags0 send refused.", e); }
        if (!NewSigIgnHasPipeIgnore(status))
            throw new InvalidOperationException("Own-process SigIgn does not prove ignored SIGPIPE; raw flags0 send refused.");
    }
    internal static bool NewSigIgnHasPipeIgnore(string status)
    {
        string[] matches = status.Split('\n').Where(x => x.StartsWith("SigIgn:", StringComparison.Ordinal)).ToArray();
        return matches.Length == 1 && ulong.TryParse(matches[0].AsSpan(7).Trim(), NumberStyles.AllowHexSpecifier,
            CultureInfo.InvariantCulture, out ulong mask) && (mask & 0x1000UL) != 0;
    }
    internal static int NewRunForTest(Socket socket, Recovered_Mode0SetupProducer producer, ref Recovered_SetupStatePair outputs, NewSetupSendProbe probe)
        => Setup(socket, producer, ref outputs, probe);
}

internal enum NewSendLifetime { HandleRetained, HandleReleased }
internal sealed class NewSetupSendProbe
{
    internal readonly NewSetupBorrowProbe Borrow = new();
    internal readonly NewSendTrace Trace = new();
    internal bool RejectSigIgnObservation;
    internal bool FailAfterHandleReference;
    internal readonly NewSendLifetime[] Lifetime = new NewSendLifetime[2];
    internal int LifetimeCount;
    internal bool LifetimeOverflow;
    internal void Record(NewSendLifetime step)
    { if (LifetimeCount == Lifetime.Length) { LifetimeOverflow = true; return; } Lifetime[LifetimeCount++] = step; }
}
internal sealed class NewSetupSendInjectedException : Exception { }
