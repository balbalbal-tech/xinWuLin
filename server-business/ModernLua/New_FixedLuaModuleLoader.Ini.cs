using System.Runtime.InteropServices;
using System.Text;
using Recovered.GS.Configuration;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private IniCallback? _iniCallback;
    private New_VnChangeIniCache? _iniCache;
    // Shared cache is borrowed. Closing one Lua VM does not unload other VMs' entries.
    public void EnableVerifiedIni(New_VnChangeIniCache cache)
    {
        ArgumentNullException.ThrowIfNull(cache);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted||_iniCallback!=null||Native.Count(_handle)!=0)throw new InvalidOperationException("module_ini_install_phase");
            _iniCache=cache;_iniCallback=AccessIni;
            if(InstallIni(_handle,_iniCallback,IntPtr.Zero)!=0){_faulted=true;throw new InvalidOperationException("module_ini_install_failed");}
        }
    }
    private int AccessIni(IntPtr context,int operation,IntPtr path,nuint pathLength,IntPtr section,nuint sectionLength,IntPtr key,nuint keyLength,IntPtr output,nuint capacity,out nuint written,out int result)
    {
        written=0;result=0;
        try
        {
            if(context!=IntPtr.Zero||!_active||_handle==IntPtr.Zero||_iniCache==null)throw new InvalidOperationException("module_ini_owner");
            byte[] pathBytes=ReadBytes(path,pathLength,511);
            if(pathBytes.Any(b=>b==0||b>127))throw new NotSupportedException("module_ini_path_domain");
            string name=Encoding.ASCII.GetString(pathBytes);
            if(operation==0){result=_iniCache.Load(name);return 0;}
            if(operation==1){result=_iniCache.Unload(name);return 0;}
            if(operation!=2)throw new InvalidOperationException("module_ini_operation");
            byte[] value=_iniCache.GetData(name,ReadBytes(section,sectionLength,1023),ReadBytes(key,keyLength,1023));
            if((nuint)value.Length>capacity||value.Length>1023||output==IntPtr.Zero)throw new InvalidDataException("module_ini_value_budget");
            Marshal.Copy(value,0,output,value.Length);written=(nuint)value.Length;return 0;
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    private static byte[] ReadBytes(IntPtr value,nuint length,int limit)
    {
        if(length>(nuint)limit||(length>0&&value==IntPtr.Zero))throw new NotSupportedException("module_ini_argument_domain");
        byte[] bytes=new byte[(int)length];if(bytes.Length>0)Marshal.Copy(value,bytes,0,bytes.Length);return bytes;
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int IniCallback(IntPtr context,int operation,IntPtr path,nuint pathLength,IntPtr section,nuint sectionLength,IntPtr key,nuint keyLength,IntPtr output,nuint capacity,out nuint written,out int result);
    [DllImport("fixed_module_lua",EntryPoint="module_loader_install_ini",CallingConvention=CallingConvention.Cdecl)]private static extern int InstallIni(IntPtr owner,IniCallback callback,IntPtr context);
}
