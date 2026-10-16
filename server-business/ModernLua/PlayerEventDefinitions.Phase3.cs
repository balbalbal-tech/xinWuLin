using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    internal void RegisterPhase3Watch(string name,string path,string function,int[] parameters)
    {
        lock(_gate)
        {
            Guard();if(!_watchSupport||_registeringWatch||parameters.Length>2)throw new InvalidOperationException("phase3_watch_stage");
            _registeringWatch=true;
            try{if(_originalInitializationRunning)OriginalWatch(name,path,function,null,parameters.Length,parameters.ElementAtOrDefault(0),parameters.ElementAtOrDefault(1));else Check(Phase3Native.Register(_handle,name,path,function,parameters.Length,parameters.ElementAtOrDefault(0),parameters.ElementAtOrDefault(1)));}
            finally{_registeringWatch=false;}
            if(!_originalInitializationRunning)CheckPhase3Watch(name,path,function,parameters);
        }
    }
    internal void CheckPhase3Watch(string name,string path,string function,IReadOnlyList<int> parameters)
    {
        lock(_gate)
        {
            Guard();if(parameters.Count>2)throw new InvalidOperationException("phase3_watch_parameter_domain");
            Check(Phase3Native.Inspect(_handle,name,path,function,parameters.Count,parameters.ElementAtOrDefault(0),parameters.ElementAtOrDefault(1)));
        }
    }
    private static class Phase3Native
    {
        [DllImport("business_lua",EntryPoint="event_lua_register_integer_watch",CallingConvention=CallingConvention.Cdecl)]internal static extern int Register(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,[MarshalAs(UnmanagedType.LPUTF8Str)]string function,int count,int p0,int p1);
        [DllImport("business_lua",EntryPoint="event_lua_inspect_integer_watch",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inspect(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,[MarshalAs(UnmanagedType.LPUTF8Str)]string function,int count,int p0,int p1);
    }
}
