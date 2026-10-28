using System.Runtime.InteropServices;
using GsAiStaticRecovery.Approach;

// Optional TEST helper loader. CLI must explicitly name the separately compiled
// tests/mxcsr_probe.c library; no auto-download, install or default native library.
sealed class NativeMxcsrProbe:ICurrentThreadMxcsr,IDisposable
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate uint ReadFn();
    readonly nint handle;readonly ReadFn read;
    public int Reads;
    public NativeMxcsrProbe(string path)
    {handle=NativeLibrary.Load(Path.GetFullPath(path));read=Marshal.GetDelegateForFunctionPointer<ReadFn>(NativeLibrary.GetExport(handle,"gs_ai_test_read_mxcsr"));}
    public uint ReadCurrentThreadMxcsr(){Reads++;return read();}
    public void Dispose()=>NativeLibrary.Free(handle);
}
