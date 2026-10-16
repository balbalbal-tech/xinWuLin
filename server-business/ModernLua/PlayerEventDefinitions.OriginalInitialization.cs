using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    private bool _originalInitializationRunning,_originalInitializationCompleted;
    private string? _originalTarget;
    internal void RunOriginalCenter(byte[] source,Func<string,byte[],IntPtr,long> send,Func<long> date,Action<string> print,int instructionBudget)
    {
        lock(_gate)
        {
            Guard();if(_isolateListLoaded||_originalInitializationRunning||_originalInitializationCompleted)throw new InvalidOperationException("original_center_already_owned");
            Check(OriginalNative.Support(_handle,source,(nuint)source.Length));
            Exception? failure=null;
            OriginalCallback callback=(IntPtr context,int operation,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr budget,out long result)=>
            {
                result=0;
                try
                {
                    if(context!=IntPtr.Zero||!_originalInitializationRunning||an>8192||bn>8192||budget==IntPtr.Zero)throw new InvalidOperationException("original_center_callback_lease");
                    string text=Marshal.PtrToStringUTF8(a,checked((int)an))!;
                    if(operation==1)
                    {
                        if(_originalTarget!=null||b==IntPtr.Zero)throw new InvalidOperationException("original_center_send_reentry");
                        byte[] code=new byte[checked((int)bn)];Marshal.Copy(b,code,0,code.Length);_originalTarget=text;
                        try{result=send(text,code,budget);}finally{_originalTarget=null;}
                    }
                    else if(operation==2){if(_originalTarget!=null||text!="%Y%m%d")throw new InvalidOperationException("original_center_date_phase");result=date();}
                    else if(operation==3){if(_originalTarget!=null)throw new InvalidOperationException("original_center_print_phase");print(text);}
                    else throw new NotSupportedException("original_center_callback_operation");
                    return 0;
                }
                catch(Exception ex){failure=ex;return 1;}
            };
            _originalInitializationRunning=true;
            try
            {
                int status=OriginalNative.Run(_handle,callback,IntPtr.Zero,instructionBudget);
                if(failure!=null)throw new InvalidOperationException("original_center_provider_failed",failure);
                Check(status);
            }
            finally{_originalInitializationRunning=false;_originalTarget=null;GC.KeepAlive(callback);}
            int[] values=InspectOriginalCenter();
            if(values[0]<=0||values[1]!=4||values[2]!=4||values[3]!=1||values.Skip(4).Any(x=>x!=values[0]))throw new InvalidOperationException("original_center_source_completion");
            _originalInitializationCompleted=true;_isolateListLoaded=true;_isolateListSorted=true;_isolateListCount=4;_isolateLoadAttempts=4;_isolateInitReturns=4;
        }
    }
    internal int[] InspectOriginalCenter()
    {lock(_gate){Guard();if(_originalInitializationRunning)throw new InvalidOperationException("original_center_active_inspect");int[] values=new int[8];Check(OriginalNative.Snapshot(_handle,values));return values;}}
    internal void AddOriginalModule(string path,int priority,string name,byte[] view,int talk,int begin,int end)
    {
        lock(_gate){Guard();if(!_originalInitializationRunning||_originalTarget!=path||view.Length!=256||Array.IndexOf(view,(byte)0)<0)throw new InvalidOperationException("original_center_module_lease");Check(OriginalNative.Add(_handle,path,priority,name,view,talk,begin,end));}
    }
    private void OriginalWatch(string name,string file,string function,string? parameter,int count,int p0,int p1)
    {if(_originalTarget==null)throw new InvalidOperationException("original_center_watch_lease");Check(OriginalNative.Watch(_handle,_originalTarget,name,file,function,parameter,count,p0,p1));}
    private void OriginalSet(bool data,string name,string value,string access)
    {if(_originalTarget==null)throw new InvalidOperationException("original_center_set_lease");Check(OriginalNative.Set(_handle,_originalTarget,data?1:0,name,value,access));}
    private byte[] OriginalGet(string name,string path)
    {
        if(_originalTarget!=path)throw new InvalidOperationException("original_center_get_lease");byte[] code=new byte[8192];Check(OriginalNative.Get(_handle,path,name,code,(nuint)code.Length,out nuint n));
        if(n>(nuint)code.Length)throw new InvalidDataException("original_center_get_length");return code.AsSpan(0,(int)n).ToArray();
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int OriginalCallback(IntPtr context,int operation,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr budget,out long result);
    private static class OriginalNative
    {
        private const string Lib="business_lua";
        [DllImport(Lib,EntryPoint="event_lua_original_init_support",CallingConvention=CallingConvention.Cdecl)]internal static extern int Support(Handle vm,byte[] code,nuint length);
        [DllImport(Lib,EntryPoint="event_lua_original_init",CallingConvention=CallingConvention.Cdecl)]internal static extern int Run(Handle vm,OriginalCallback callback,IntPtr context,int instructionBudget);
        [DllImport(Lib,EntryPoint="event_lua_original_snapshot",CallingConvention=CallingConvention.Cdecl)]internal static extern int Snapshot(Handle vm,[Out]int[] values);
        [DllImport(Lib,EntryPoint="event_lua_original_add",CallingConvention=CallingConvention.Cdecl)]internal static extern int Add(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string target,int priority,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,byte[] view,int talk,int begin,int end);
        [DllImport(Lib,EntryPoint="event_lua_original_watch",CallingConvention=CallingConvention.Cdecl)]internal static extern int Watch(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string target,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string file,[MarshalAs(UnmanagedType.LPUTF8Str)]string function,[MarshalAs(UnmanagedType.LPUTF8Str)]string? parameter,int count,int p0,int p1);
        [DllImport(Lib,EntryPoint="event_lua_original_set",CallingConvention=CallingConvention.Cdecl)]internal static extern int Set(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string target,int data,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string value,[MarshalAs(UnmanagedType.LPUTF8Str)]string access);
        [DllImport(Lib,EntryPoint="event_lua_original_get",CallingConvention=CallingConvention.Cdecl)]internal static extern int Get(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string target,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[Out]byte[] code,nuint capacity,out nuint length);
    }
}
