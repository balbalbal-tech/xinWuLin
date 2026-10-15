using System.Runtime.InteropServices;
using Recovered.GS.Configuration;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private New_ServerRealmConfiguration? _realmConfiguration;
    private RealmTypeCallback? _realmTypeCallback;
    // Actual startup snapshot shared by participating VMs; install before roots.
    public void EnableRealmConfiguration(New_ServerRealmConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted||_realmConfiguration!=null||Native.Count(_handle)!=0)
                throw new InvalidOperationException("module_realm_install_phase");
            try
            {
                if(RealmNative.Version()!=1)throw new InvalidOperationException("module_loader_native_realm_version");
                _realmConfiguration=configuration;_realmTypeCallback=ReadRealmType;_active=true;
                if(RealmNative.Install(_handle,_realmTypeCallback,IntPtr.Zero)!=0)
                {
                    _faulted=true;
                    throw new InvalidOperationException("module_realm_install_failed: "+Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                }
            }
            catch(EntryPointNotFoundException ex)
            {
                _faulted=true;
                throw new InvalidOperationException("module_loader_native_realm_required: rebuild fixed_module_lua with matching module_loader_realm_type.inc",ex);
            }
            finally{_active=false;GC.KeepAlive(_realmTypeCallback);}
        }
    }
    private int ReadRealmType(IntPtr context,out int realmType,out int isMatchRealm)
    {
        realmType=0;isMatchRealm=0;
        try
        {
            if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||!_active||_handle==IntPtr.Zero||_realmConfiguration==null)
                throw new InvalidOperationException("module_realm_callback_lifetime");
            (realmType,isMatchRealm)=_realmConfiguration.GetRealmType();return 0;
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int RealmTypeCallback(IntPtr context,out int realmType,out int isMatchRealm);
    private static class RealmNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_realm_type_version",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Version();
        [DllImport("fixed_module_lua",EntryPoint="module_loader_install_realm_type",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Install(IntPtr owner,RealmTypeCallback callback,IntPtr context);
    }
}
