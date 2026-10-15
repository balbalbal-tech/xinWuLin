using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private LocalSecondsCallback? _localSeconds;
    // Fixed floyd.lua construction capability, installed before any root loads.
    public void EnableVerifiedLocalSeconds()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted||_localSeconds!=null||Native.Count(_handle)!=0)
                throw new InvalidOperationException("module_seconds_install_phase");
            _localSeconds=ReadLocalSeconds;_active=true;
            try
            {
                if(InstallLocalSeconds(_handle,_localSeconds,IntPtr.Zero)!=0)
                { _faulted=true;throw new InvalidOperationException("module_seconds_install_failed"); }
            }
            finally{_active=false;GC.KeepAlive(_localSeconds);}
        }
    }
    private int ReadLocalSeconds(IntPtr context,out int second)
    {
        second=0;
        try
        {
            if(context!=IntPtr.Zero||!_active||_handle==IntPtr.Zero)throw new InvalidOperationException("module_seconds_owner");
            second=TimeZoneInfo.ConvertTime(_clock.GetUtcNow(),_zone).Second;return 0;
        }
        catch(Exception ex){_failure=ex;return -1;}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int LocalSecondsCallback(IntPtr context,out int second);
    [DllImport("fixed_module_lua",EntryPoint="module_loader_install_local_seconds",CallingConvention=CallingConvention.Cdecl)]
    private static extern int InstallLocalSeconds(IntPtr owner,LocalSecondsCallback callback,IntPtr context);
}
