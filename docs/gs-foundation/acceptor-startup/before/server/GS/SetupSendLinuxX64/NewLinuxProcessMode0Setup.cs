using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: InternalsVisibleTo("GsFoundation.SetupClock.LinuxX64.Tests")]
namespace Jianxia2.Server.GS;

/// <summary>
/// NEW single-module/process-lifetime owner for the source mode0 state sequence.
/// One private producer persists across connections and send failures. There is
/// no public seed, reset, provider, Dispose/recreate or initialized-stream token.
/// Existing own-loopback, exclusive-socket and observed-SIGPIPE preconditions apply.
/// This does not perform original accept, epoll registration or Async initialization.
/// </summary>
public static class NewLinuxProcessMode0Setup
{
    private static readonly Lazy<Recovered_Mode0SetupProducer> Producer = new(Create,
        LazyThreadSafetyMode.ExecutionAndPublication);

    public static int Recovered_SetupMode0(Socket socket, ref Recovered_SetupStatePair outputs)
        => Recovered_LinuxMode0SetupSender.Recovered_SetupMode0(socket, Producer.Value, ref outputs);

    private static Recovered_Mode0SetupProducer Create()
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || !BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException("The actual first-use time binding requires the verified Linux x64 profile.");
        NewPinnedSystemLibc.EnsureTimeExport(); // No epoch sampling here.
        return Recovered_Mode0SetupProducer.NewWithFirstUseClock(NewLinuxFirstUseTime.Observe, 32);
    }

    // Test observations expose no public reset, provider selection or reference.
    internal static Recovered_Mode0SetupProducer NewProducerForTest => Producer.Value;
    internal static bool NewOwnerCreatedForTest => Producer.IsValueCreated;
}

internal static class NewLinuxFirstUseTime
{
    // time_t is signed long (64 bits) in this pinned Linux x64 system profile.
    // NULL avoids any native output pointer. Source does not branch on errno/-1.
    [DllImport("libc.so.6", EntryPoint = "time", CallingConvention = CallingConvention.Cdecl)]
    private static extern long Time(nint timer);
    private static long returnedObservations, lastSeconds;
    internal static (long ReturnedObservations, long LastSeconds) NewObservationForTest
        => (Interlocked.Read(ref returnedObservations), Interlocked.Read(ref lastSeconds));

    internal static long Observe()
    {
        long seconds = Time(0); // Only called by first Next, after actual buffer allocation.
        Interlocked.Exchange(ref lastSeconds, seconds); // NEW internal test accounting.
        Interlocked.Increment(ref returnedObservations);
        return seconds;
    }
}
