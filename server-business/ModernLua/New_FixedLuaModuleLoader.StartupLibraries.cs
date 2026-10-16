using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;
public sealed partial class New_FixedLuaModuleLoader
{
    private New_OriginalStartupFunctionLibraries? _startupLibraries;
    private StartupLibraryCallback? _startupLibraryCallback;
    public void EnableOriginalStartupFunctionLibraries(New_OriginalStartupFunctionLibraries owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted||_startupLibraries!=null||Native.Count(_handle)!=0)throw new InvalidOperationException("startup_library_install_phase");
            try
            {
                if(StartupLibraryNative.Version()!=1)throw new InvalidOperationException("startup_library_native_version");
                _startupLibraries=owner;_startupLibraryCallback=LookupStartupLibrary;_active=true;
                if(StartupLibraryNative.Install(_handle,_startupLibraryCallback,IntPtr.Zero)!=0){_faulted=true;throw new InvalidOperationException("startup_library_install_failed",_failure);}
            }
            catch(EntryPointNotFoundException ex){_faulted=true;throw new InvalidOperationException("startup_library_matching_native_required",ex);}
            finally{_active=false;GC.KeepAlive(_startupLibraryCallback);}
        }
    }
    private int LookupStartupLibrary(IntPtr context,IntPtr name,nuint length,out int found)
    {
        found=0;
        try
        {
            if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||!_active||_handle==IntPtr.Zero||_startupLibraries==null||name==IntPtr.Zero||length>255)throw new InvalidOperationException("startup_library_owner_lifetime");
            byte[] bytes=new byte[(int)length];Marshal.Copy(name,bytes,0,bytes.Length);
            if(bytes.Any(b=>b==0||b>127))throw new NotSupportedException("startup_library_name_bytes");
            found=_startupLibraries.Lookup(Encoding.ASCII.GetString(bytes));return 0;
        }
        catch(Exception e){_failure=e;return 1;}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int StartupLibraryCallback(IntPtr context,IntPtr name,nuint length,out int found);
    private static class StartupLibraryNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_startup_library_version",CallingConvention=CallingConvention.Cdecl)]internal static extern int Version();
        [DllImport("fixed_module_lua",EntryPoint="module_loader_install_startup_library",CallingConvention=CallingConvention.Cdecl)]internal static extern int Install(IntPtr vm,StartupLibraryCallback callback,IntPtr context);
    }
}
