using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Jianxia2.Server.GS;

// NEW host profile: the already installed, statically inspected Debian glibc2.41.
// No caller path, project search, download, original GS library or fallback loader.
internal sealed class NewPinnedSystemLibc
{
    internal const string SystemPath = "/lib/x86_64-linux-gnu/libc.so.6";
    internal const string Sha256 = "9792e3cbb541c8f44c7acf5f14f4022ea62998ecc787d326bed4d8b6547dfd92";
    private static readonly Lazy<NewPinnedSystemLibc> Bound = new(Bind, LazyThreadSafetyMode.ExecutionAndPublication);
    private readonly nint handle;
    private static int openedCount, failedFreedCount, successfulCount;
    internal static bool NewFailAfterLoadForTest;
    internal static (int Opened, int FailedFreed, int Successful) NewCountsForTest => (openedCount, failedFreedCount, successfulCount);
    internal static bool NewOtherNamesUseDefaultForTest => Bound.Value.Resolve("NEW_UNRELATED_TEST_NAME") == 0;
    private NewPinnedSystemLibc(nint handle) => this.handle = handle;
    internal static void EnsureBound() => _ = Bound.Value;
    // Binding/resolving an IFUNC may run its system resolver; this does not call
    // time(NULL) to sample an epoch value. Reuse the existing process-held handle.
    internal static void EnsureTimeExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "time");
    // Reuse the successful process-held handle; no second owner or resolver.
    internal static void EnsureAcceptorExports()
    {
        _ = NativeLibrary.GetExport(Bound.Value.handle, "epoll_create");
        _ = NativeLibrary.GetExport(Bound.Value.handle, "close");
    }
    internal static void EnsureAcceptExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "accept");
    internal static void EnsureAsyncResourceExports()
    {
        _ = NativeLibrary.GetExport(Bound.Value.handle, "fcntl");
        _ = NativeLibrary.GetExport(Bound.Value.handle, "setsockopt");
    }
    internal static void EnsureEpollControlExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "epoll_ctl");
    internal static void EnsureEpollWaitExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "epoll_wait");
    private nint Resolve(string name) => name == "libc.so.6" ? handle : 0;

    private static NewPinnedSystemLibc Bind()
    {
        nint opened = 0;
        try
        {
            byte[] bytes = File.ReadAllBytes(SystemPath);
            if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != Sha256 ||
                bytes.Length < 20 || !bytes.AsSpan(0,6).SequenceEqual(new byte[]{0x7f,0x45,0x4c,0x46,2,1}) || bytes[18] != 62 || bytes[19] != 0)
                throw new PlatformNotSupportedException("The installed system libc does not match the verified Linux x64 glibc profile.");
            opened = NativeLibrary.Load(SystemPath);
            Interlocked.Increment(ref openedCount);
            if (NewFailAfterLoadForTest) throw new InvalidOperationException("NEW injected failure after actual system-libc load.");
            _ = NativeLibrary.GetExport(opened, "poll");
            _ = NativeLibrary.GetExport(opened, "send");
            var result = new NewPinnedSystemLibc(opened);
            NativeLibrary.SetDllImportResolver(typeof(NewPinnedSystemLibc).Assembly, (name, _, _) => result.Resolve(name));
            Interlocked.Increment(ref successfulCount);
            // Process-lifetime ownership is intentional: successful cached P/Invoke
            // entry points must never outlive this handle. OS process exit reclaims it.
            return result;
        }
        catch (Exception error)
        {
            if (opened != 0) { NativeLibrary.Free(opened); Interlocked.Increment(ref failedFreedCount); }
            throw new PlatformNotSupportedException("Verified system libc poll/send binding unavailable before producer execution.", error);
        }
    }
}
