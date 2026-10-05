using System.Runtime.InteropServices;

namespace Jianxia2.Server.GS;

// NEW Linux ownership adapter. Only this fixed real syscall can install a handle.
// In particular a source-model scalar, test script or caller integer cannot do so.
internal sealed class NewOwnedEpoll : SafeHandle
{
    private readonly NewAcceptorProbe? probe;
    private NewOwnedEpoll(NewAcceptorProbe? probe) : base(-1, true) => this.probe = probe;
    internal int LastCloseResult, LastCloseError;
    internal bool CloseCallStarted, CloseReturned; // NEW preallocated actual syscall observation.
    public override bool IsInvalid => handle == -1; // fd0 is valid on Linux.

    [DllImport("libc.so.6", EntryPoint = "epoll_create", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int EpollCreate(int size);
    [DllImport("libc.so.6", EntryPoint = "close", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int Close(int descriptor);

    internal static NewOwnedEpoll Acquire(NewAcceptorProbe? probe, out int actualResult, out int error)
    {
        // Allocate the invalid wrapper BEFORE acquiring any native descriptor.
        var owner = new NewOwnedEpoll(probe);
        actualResult = EpollCreate(256);
        error = Marshal.GetLastPInvokeError(); // Capture immediately, before bookkeeping.
        owner.SetHandle(actualResult); // Nonthrowing install of exactly the returned fd.
        if (actualResult != -1) error = 0;
        return owner;
    }

    protected override bool ReleaseHandle()
    {
        int descriptor = checked((int)handle);
        handle = -1; // Permanently retire even if close returns EINTR/other error.
        Volatile.Write(ref CloseCallStarted, true);
        int result = Close(descriptor);
        int error = Marshal.GetLastPInvokeError();
        LastCloseResult = result;
        LastCloseError = result == -1 ? error : 0;
        Volatile.Write(ref CloseReturned, true);
        probe?.RecordClose(descriptor, LastCloseResult, LastCloseError);
        // Returning false must not imply retry authority. This owner is consumed.
        return true;
    }
}
