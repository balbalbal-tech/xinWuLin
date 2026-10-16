using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    internal void RequireDaytimeCalendarNative()
    {
        lock(_gate)
        {
            Guard();
            try { if(CalendarNative.Version()!=1)throw new InvalidOperationException("calendar_native_version"); }
            catch(EntryPointNotFoundException ex){throw new NotSupportedException("calendar_native_rebuild_required",ex);}
        }
    }
    internal void RunDaytimeCalendarTime(int hour,int minute)
    {
        lock(_gate)
        {
            Guard();
            if(_diagnosticCallback==null||_diagnosticActive||hour is <1 or >23||minute is <0 or >59)
                throw new InvalidOperationException("calendar_time_scope");
            _diagnosticActive=true;
            try{Check(CalendarNative.FireTime(_handle,hour,minute));}
            finally{_diagnosticActive=false;GC.KeepAlive(_diagnosticCallback);}
        }
    }
    private static class CalendarNative
    {
        [DllImport("business_lua",EntryPoint="event_lua_calendar_version",CallingConvention=CallingConvention.Cdecl)]internal static extern int Version();
        [DllImport("business_lua",EntryPoint="event_lua_calendar_time",CallingConvention=CallingConvention.Cdecl)]internal static extern int FireTime(Handle vm,int hour,int minute);
    }
}
