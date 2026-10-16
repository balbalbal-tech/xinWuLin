using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    private bool _originalDayRunning,_originalDayLifecycle;
    internal void PrepareOriginalDay(byte[] source)
    {lock(_gate){Guard();if(!_originalInitializationCompleted)throw new InvalidOperationException("original_day_requires_full_init");Check(DayNative.Prepare(_handle,source,(nuint)source.Length));}}
    internal void RunOriginalDay(int day,Func<string,byte[],IntPtr,long> send,Func<long> date,Action<string> print)
    {
        lock(_gate)
        {
            Guard();if(!_originalInitializationCompleted||_originalDayRunning)throw new InvalidOperationException("original_day_owner");
            Exception? failure=null;
            OriginalCallback callback=(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr budget,out long result)=>
            {
                result=0;
                try
                {
                    if(context!=IntPtr.Zero||!_originalDayRunning||!_originalDayLifecycle||an>8192||bn>8192||budget==IntPtr.Zero)throw new InvalidOperationException("original_day_callback_lease");
                    string text=Marshal.PtrToStringUTF8(a,checked((int)an))!;
                    if(op==1)
                    {
                        if(_originalTarget!=null||b==IntPtr.Zero)throw new InvalidOperationException("original_day_send_reentry");
                        byte[] code=new byte[checked((int)bn)];Marshal.Copy(b,code,0,code.Length);_originalTarget=text;
                        try{result=send(text,code,budget);}finally{_originalTarget=null;}
                    }
                    else if(op==2){if(_originalTarget!=null||text!="%Y%m%d")throw new InvalidOperationException("original_day_date_phase");result=date();}
                    else if(op==3){if(_originalTarget!=null)throw new InvalidOperationException("original_day_print_phase");print(text);}
                    else throw new NotSupportedException("original_day_operation");
                    return 0;
                }
                catch(Exception ex){failure=ex;return 1;}
            };
            _originalDayRunning=true;
            try
            {
                int status=DayNative.Fire(_handle,day,callback,IntPtr.Zero);
                if(failure!=null)throw new InvalidOperationException("original_day_provider_failed",failure);
                Check(status);
            }
            finally{_originalDayRunning=false;_originalDayLifecycle=false;_originalTarget=null;GC.KeepAlive(callback);}
        }
    }
    internal void EnterOriginalDay(byte[] code)
    {
        lock(_gate)
        {
            Guard();if(!_originalDayRunning||_originalDayLifecycle||_originalTarget!=null)throw new InvalidOperationException("original_day_nested_center_lease");
            _originalDayLifecycle=true;try{Check(DayNative.Enter(_handle,code,(nuint)code.Length));}finally{_originalDayLifecycle=false;}
        }
    }
    internal void AddRetainedOriginalModule(string path,int priority,string name,byte[] view,int talk,int begin,int end)
    {lock(_gate){Guard();if(!_originalDayLifecycle||_originalTarget!=path)throw new InvalidOperationException("original_day_retained_module_lease");Check(OriginalNative.Add(_handle,path,priority,name,view,talk,begin,end));}}
    internal void EnableOriginalModule(string path)
    {lock(_gate){Guard();if(!_originalDayLifecycle||_originalTarget!=path)throw new InvalidOperationException("original_day_enable_lease");Check(DayNative.Enable(_handle,path));}}
    internal void NotifyOriginalEventDate(string path,int day)
    {lock(_gate){Guard();if(!_originalDayLifecycle||_originalTarget!=path)throw new InvalidOperationException("original_day_notify_lease");Check(DayNative.Notify(_handle,path,day));}}
    internal int InspectOriginalEventDate()
    {lock(_gate){Guard();if(_originalDayRunning)throw new InvalidOperationException("original_day_active_inspect");Check(DayNative.Date(_handle,out int date));return date;}}
    internal void RunOriginalCalendarTime(int hour,int minute)
    {lock(_gate){Guard();Check(DayNative.Time(_handle,hour,minute));}}
    private static class DayNative
    {
        private const string Lib="business_lua";
        [DllImport(Lib,EntryPoint="event_lua_original_day_prepare",CallingConvention=CallingConvention.Cdecl)]internal static extern int Prepare(Handle vm,byte[] source,nuint length);
        [DllImport(Lib,EntryPoint="event_lua_original_day_fire",CallingConvention=CallingConvention.Cdecl)]internal static extern int Fire(Handle vm,int day,OriginalCallback callback,IntPtr context);
        [DllImport(Lib,EntryPoint="event_lua_original_day_enter",CallingConvention=CallingConvention.Cdecl)]internal static extern int Enter(Handle vm,byte[] code,nuint length);
        [DllImport(Lib,EntryPoint="event_lua_original_day_enable",CallingConvention=CallingConvention.Cdecl)]internal static extern int Enable(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string path);
        [DllImport(Lib,EntryPoint="event_lua_original_day_notify",CallingConvention=CallingConvention.Cdecl)]internal static extern int Notify(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,int day);
        [DllImport(Lib,EntryPoint="event_lua_original_day_event_date",CallingConvention=CallingConvention.Cdecl)]internal static extern int Date(Handle vm,out int date);
        [DllImport(Lib,EntryPoint="event_lua_original_calendar_time",CallingConvention=CallingConvention.Cdecl)]internal static extern int Time(Handle vm,int hour,int minute);
    }
}
