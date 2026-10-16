using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    private Action? _preExportFiltered;
    private bool _preExportSupport, _preExportSetting;
    internal void PreparePreExport(byte[] source,Action filtered)
    {
        lock(_gate){Guard();if(_gdataSeeded||_preExportSupport)throw new InvalidOperationException("preexport_support_repeated");
            ArgumentNullException.ThrowIfNull(filtered);Check(PreExportNative.Support(_handle,source,(nuint)source.Length));_preExportFiltered=filtered;_preExportSupport=true;}
    }
    internal void RegisterInitWatch(string name,string path,string function,string? parameter)
    {
        lock(_gate){Guard();if(!_watchSupport||_registeringWatch)throw new InvalidOperationException("preexport_watch_stage");
            _registeringWatch=true;try{if(_originalInitializationRunning)OriginalWatch(name,path,function,parameter,-1,0,0);else Check(PreExportNative.Register(_handle,name,path,function,parameter));}finally{_registeringWatch=false;}}
    }
    internal IReadOnlyDictionary<string,int> InspectInitCounts()
    {
        lock(_gate){Guard();_ = Inspect();return _registrations.ToDictionary(x=>x.Key,x=>x.Value.CurrentWatchCount,StringComparer.Ordinal);}
    }
    internal void SetPreExport(bool data,string name,string value,string access)
    {
        lock(_gate){Guard();if(!_preExportSupport||_preExportSetting)throw new InvalidOperationException("preexport_set_stage");
            _preExportSetting=data;try{if(_originalInitializationRunning)OriginalSet(data,name,value,access);else Check(PreExportNative.Set(_handle,data?1:0,name,value,access));}finally{_preExportSetting=false;}}
    }
    private int OnPreExportFire(IntPtr name,nuint length,int id,out long result)
    {
        result=0;Guard();if(!_preExportSupport||!_preExportSetting||length!=18||name==IntPtr.Zero)throw new InvalidOperationException("preexport_fire_stage");
        string key=Marshal.PtrToStringUTF8(name,(int)length)!;
        if(key!="event_gdata_change"||!_registrations.TryGetValue(key,out var entry)||entry.Id!=id||entry.CurrentWatchCount!=0)
            throw new NotSupportedException("preexport_fire_registry_domain");
        // D6DA36's reached zero-watch branch calls D6EC60(1). No Lua fire_event.
        (_preExportFiltered??throw new InvalidOperationException("preexport_statistics_missing"))();return 0;
    }
    internal (string AccessCode,string Expression) InspectPreExport()
    {
        lock(_gate){Guard();if(!_preExportSupport)throw new InvalidOperationException("preexport_support_missing");byte[] access=new byte[128],data=new byte[8192];Check(PreExportNative.Inspect(_handle,access,data));
            return (Encoding.UTF8.GetString(access,0,Array.IndexOf(access,(byte)0)),Encoding.UTF8.GetString(data,0,Array.IndexOf(data,(byte)0)));}
    }
    internal (string AccessCode,byte[] Expression) InspectStoredGdata(string name)
    {
        lock(_gate){Guard();if(!_preExportSupport)throw new InvalidOperationException("preexport_support_missing");byte[] access=new byte[128],data=new byte[8192];Check(PreExportNative.InspectKey(_handle,name,access,data));
            return (Encoding.ASCII.GetString(access,0,Array.IndexOf(access,(byte)0)),data.AsSpan(0,Array.IndexOf(data,(byte)0)).ToArray());}
    }
    internal byte[] GetStoredGdata(string name,string path)
    {
        lock(_gate){Guard();if(!_preExportSupport)throw new InvalidOperationException("preexport_support_missing");
            if(_originalInitializationRunning)return OriginalGet(name,path);
            byte[] expression=InspectStoredGdata(name).Expression,code=new byte[8192];
            Check(GdataNative.Get(_handle,name,path,code,(nuint)code.Length,out nuint length));
            byte[] expected=[..Encoding.ASCII.GetBytes(name+" = "),..expression];
            if(length!=(nuint)expected.Length||!code.AsSpan(0,(int)length).SequenceEqual(expected))throw new InvalidOperationException("gdata_current_storage_disagreement");
            return code.AsSpan(0,(int)length).ToArray();}
    }
    private static class PreExportNative
    {
        [DllImport("business_lua",EntryPoint="event_lua_preexport_inspect_key",CallingConvention=CallingConvention.Cdecl)]internal static extern int InspectKey(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[Out]byte[] access,[Out]byte[] data);
        [DllImport("business_lua",EntryPoint="event_lua_register_string_watch",CallingConvention=CallingConvention.Cdecl)]internal static extern int Register(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,[MarshalAs(UnmanagedType.LPUTF8Str)]string function,[MarshalAs(UnmanagedType.LPUTF8Str)]string? parameter);
        [DllImport("business_lua",EntryPoint="event_lua_preexport_support",CallingConvention=CallingConvention.Cdecl)]internal static extern int Support(Handle vm,byte[] source,nuint length);
        [DllImport("business_lua",EntryPoint="event_lua_preexport_set",CallingConvention=CallingConvention.Cdecl)]internal static extern int Set(Handle vm,int data,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string value,[MarshalAs(UnmanagedType.LPUTF8Str)]string access);
        [DllImport("business_lua",EntryPoint="event_lua_preexport_inspect",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inspect(Handle vm,[Out]byte[] access,[Out]byte[] data);
    }
}
