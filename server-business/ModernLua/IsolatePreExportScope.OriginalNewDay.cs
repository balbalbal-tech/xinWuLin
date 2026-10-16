using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Jianxia2.Gs.EventCenterStatistics;
using Jianxia2.Server.GS.EventCenterCalendar;
namespace Jianxia2.BusinessScripts;
public sealed record OriginalIsolateDaySnapshot(int TodayDate,int EventTodayDate,int RetainedLoads,int DailyCalls,int OptionalLookups,IReadOnlyList<int> LoadDates);
public sealed partial class IsolatePreExportScope
{
    private bool _originalCalendar,_newdayFiring,_newdayLifecycle;
    private int _newdayPrior,_newdayObserved,_newdaySourceDate,_newdaySends,_newdayOptional;
    private int[] _newdayLoadDates=[];
    private Action<string>? _originalConsole;
    private const string OriginalCenterPath=@"\settings\static_script\isolate\base\script_data_center.lua";
    public New_DefinitionsCalendarStage CreateOriginalCalendar(string directory,TimeZoneInfo zone,
        Func<IsolateDiagnosticLog,long> writeLog,Action<EventCenterStatisticsSnapshot> writeStatistics)
    {
        ArgumentNullException.ThrowIfNull(zone);ArgumentNullException.ThrowIfNull(writeLog);ArgumentNullException.ThrowIfNull(writeStatistics);
        lock(_gate)
        {
            RequireCalendarOwner();
            if(!_originalInitializationQualified||_originalConsole==null||_daytimeCalendar!=null)throw new InvalidOperationException("original_calendar_full_init_owner_required");
            var watch=_completionWatches.Where(x=>x.Event=="event_server_new_day").ToArray();Module target=_modules.Single(x=>x.Id==2);
            if(watch.Length!=1||watch[0].Vm!=target.Identity||watch[0].Function!="handle_event_new_day"||watch[0].Path!=target.Path||!watch[0].Parameters.SequenceEqual([-1]))throw new InvalidOperationException("original_calendar_newday_watch");
            _center!.CheckPhase3Watch("event_server_new_day",target.Path,"handle_event_new_day",[-1]);
            var counts=_center.InspectInitCounts();
            if(counts["event_server_new_day"]!=1||new[]{"event_server_new_week","event_server_new_month","event_server_new_year"}.Any(k=>counts[k]!=0))throw new NotSupportedException("original_calendar_watch_graph");
            try
            {
                if(!_diagnosticPrepared){_diagnosticRoute=OnDiagnostic;_diagnosticShow=OnDiagnosticShow;_center.PrepareFiveHourDiagnostic(directory,_diagnosticRoute);_diagnosticPrepared=true;}
                _center.PrepareOriginalDay(VerifiedOriginalIsolateNewDay.Center(directory));
                byte[] support=VerifiedOriginalIsolateNewDay.Module(directory);
                foreach(Module m in _modules)Check(m,DayModuleNative.Support(m.Handle,support,(nuint)support.Length));
                _calendarLog=writeLog;_calendarStatistics=writeStatistics;_originalCalendar=true;
                return _daytimeCalendar=new(this,_center,new Recovered_EventCalendarProcessState(),zone,true);
            }
            catch{Dispose();throw;}
        }
    }
    private void RequireOriginalDayDependencies()
    {
        if(!_newdayFiring||!_calendarAdvancing||_disposed||_externalTargets==null||_phase3Host==null)throw new InvalidOperationException("original_day_scope_lease");
        if(_externalTargets.Inspect().Count!=8)throw new InvalidOperationException("original_day_targets_retired");_=_phase3Host.LastUpdate;
    }
    private long ReadOriginalDayDate()
    {
        RequireOriginalDayDependencies();string text=_phase3Host!.DateYmd();RequireOriginalDayDependencies();
        if(text.Length!=8||text.Any(c=>c<'0'||c>'9'))throw new InvalidDataException("original_day_date_domain");
        int date=int.Parse(text,CultureInfo.InvariantCulture);
        if(date<=_newdayPrior||_newdayLoadDates.Contains(date))throw new NotSupportedException("original_day_nonforward_or_init_replay");
        return date;
    }
    private long OriginalDaySend(string path,byte[] code,IntPtr budget)
    {
        RequireOriginalDayDependencies();
        if(!_newdayLifecycle||budget==IntPtr.Zero||_current?.Id!=2||_newdaySends>8)throw new InvalidOperationException("original_day_send_lease");
        if(_newdaySends==8)
        {
            if(path!=OriginalCenterPath||!code.AsSpan().SequenceEqual(Encoding.ASCII.GetBytes($"__event_center_on_new_day__({_newdaySourceDate})")))throw new InvalidOperationException("original_day_notify_order");
            _center!.NotifyOriginalEventDate(path,_newdaySourceDate);_newdaySends++;return 1;
        }
        int phase=_newdaySends/4,index=_newdaySends%4;Module m=_modules[index];
        string prefix=phase==0?"isolate_register_self(":$"__isolate_on_new_day({_newdaySourceDate})";
        if(path!=m.Path||(phase==0?!code.AsSpan().StartsWith(Encoding.ASCII.GetBytes(prefix)):!code.AsSpan().SequenceEqual(Encoding.ASCII.GetBytes(prefix))))throw new InvalidOperationException("original_day_source_order");
        Module? prior=_current;_current=m;
        OriginalModuleCallback registration=(IntPtr context,int op,IntPtr n,nuint nn,IntPtr v,nuint vn,IntPtr p,nuint pn,int priority,int talk,int begin,int end,out long result)=>
        {
            result=0;
            try
            {
                RequireOriginalDayDependencies();if(context!=IntPtr.Zero||_current!=m||phase!=0)throw new InvalidOperationException("original_day_registration_lease");
                if(op==2){result=ReadOriginalDayDate();return 0;}
                if(op!=1||nn>255||vn>255||pn>255)throw new InvalidOperationException("original_day_registration_operation");
                string name=Text(n,nn),target=Text(p,pn);byte[] view=new byte[256];Marshal.Copy(v,view,0,(int)vn);
                var retained=_registeredModules.Single(x=>x.Vm==m.Identity);
                if(target!=m.Path||!view.AsSpan().SequenceEqual(_moduleListViews[m.Identity])||retained.Name!=name||retained.Priority!=priority||talk!=0||begin!=0||end!=0)throw new InvalidOperationException("original_day_changed_registration");
                _center!.AddRetainedOriginalModule(target,priority,name,view,talk,begin,end);return 0;
            }
            catch(Exception ex){_failure=ex;_diagnosticProviderFailure=ex;return 1;}
        };
        DayModuleCallback callback=(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr shared,out long result)=>OnOriginalDayModule(m,phase,context,op,a,an,b,bn,shared,out result);
        try
        {
            Check(m,DayModuleNative.Call(m.Handle,phase,code,(nuint)code.Length,budget,callback,IntPtr.Zero,registration));
            RequireOriginalDayDependencies();_newdaySends++;return 1;
        }
        finally{_current=prior;GC.KeepAlive(callback);GC.KeepAlive(registration);}
    }
    private int OnOriginalDayModule(Module m,int phase,IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr budget,out long result)
    {
        result=0;
        try
        {
            RequireOriginalDayDependencies();if(context!=IntPtr.Zero||_current!=m||budget==IntPtr.Zero||an>8192||bn>8192)throw new InvalidOperationException("original_day_module_owner");
            string text=Text(a,an);
            if(phase==-1&&op==1)
            {
                if(m.Id!=2||_newdayLifecycle||text!=OriginalCenterPath)throw new InvalidOperationException("original_day_base_route");
                byte[] code=new byte[(int)bn];Marshal.Copy(b,code,0,code.Length);
                if(!code.AsSpan().SequenceEqual(Encoding.ASCII.GetBytes($"isolate_center_handle_on_new_day({_newdayObserved})")))throw new InvalidOperationException("original_day_base_code");
                _newdayLifecycle=true;
                try{_center!.EnterOriginalDay(code);}finally{_newdayLifecycle=false;}
                RequireOriginalDayDependencies();result=1;return 0;
            }
            if(phase!=1)throw new InvalidOperationException("original_day_module_phase");
            if(op==5){if(text!="on_new_day")throw new InvalidOperationException("original_day_optional_name");_newdayOptional++;return 0;}
            if(text!=m.Path)throw new InvalidOperationException("original_day_module_path");
            if(op==3){_center!.EnableOriginalModule(m.Path);result=1;}
            else if(op==4){result=_phase3Host!.UpdateOpenTime(m.Path,0)?1:0;}
            else throw new NotSupportedException("original_day_module_operation");
            RequireOriginalDayDependencies();return 0;
        }
        catch(Exception ex){_failure=ex;_diagnosticProviderFailure=ex;return 1;}
    }
    private void ExecuteOriginalDayHandler(Module target,byte[] code,IntPtr budget)
    {
        DayModuleCallback callback=(IntPtr c,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr shared,out long result)=>OnOriginalDayModule(target,-1,c,op,a,an,b,bn,shared,out result);
        try{Check(target,DayModuleNative.Call(target.Handle,-1,code,(nuint)code.Length,budget,callback,IntPtr.Zero,null));}
        finally{GC.KeepAlive(callback);}
    }
    internal void DispatchOriginalCalendar(string name,ReadOnlySpan<int> args)
    {
        RequireDaytimeCalendarDispatch();if(!_originalCalendar)throw new InvalidOperationException("original_calendar_mode");
        if(name is "event_server_tick" or "event_server_tick_minute" or "event_server_tick_hour" or "event_server_new_week" or "event_server_new_month" or "event_server_new_year")
        {if(args.Length!=1||_center!.InspectInitCounts()[name]!=0)throw new InvalidOperationException("original_calendar_filtered_count");_statistics.Record(1);return;}
        bool day=name=="event_server_new_day";
        if(day?args.Length!=1:name!="event_server_time"||args.Length!=2||args[0] is <0 or >23||args[1] is <0 or >59)throw new NotSupportedException("original_calendar_event");
        if(day){int[] prior=_center!.InspectOriginalCenter();_newdayPrior=prior[0];_newdayLoadDates=prior[4..];_newdayObserved=args[0];_newdaySourceDate=0;_newdaySends=_newdayOptional=0;}
        _diagnosticTarget=_modules.Single(x=>x.Id==2);_diagnosticLog=_calendarLog;_diagnosticStatistics=_calendarStatistics;
        _diagnosticProviderFailure=null;_diagnosticRunning=true;_newdayFiring=day;
        try
        {
            if(day)_center!.RunOriginalDay(args[0],OriginalDaySend,()=>{long date=ReadOriginalDayDate();_newdaySourceDate=checked((int)date);return date;},text=>{_originalConsole!(text);RequireOriginalDayDependencies();});
            else _center!.RunOriginalCalendarTime(args[0],args[1]);
            if(_diagnosticProviderFailure is {} failure)throw new InvalidOperationException("original_calendar_provider_failed",failure);
            if(day)
            {
                RequireOriginalDayDependencies();int[] actual=_center!.InspectOriginalCenter();
                bool same=_newdayObserved==_newdayPrior;
                if(same?(_newdaySends!=0||_newdayOptional!=0||actual[0]!=_newdayPrior):(_newdaySends!=9||_newdayOptional!=4||actual[0]!=_newdaySourceDate||actual[1]!=4||actual[2]!=0||actual[3]!=1))throw new InvalidOperationException("original_day_source_receipt");
                if(!actual[4..].SequenceEqual(_newdayLoadDates))throw new InvalidOperationException("original_day_load_dates_changed");
            }
            _statistics.Record(0);
        }
        finally{_newdayFiring=false;_newdayLifecycle=false;_diagnosticRunning=false;_diagnosticLog=null;_diagnosticStatistics=null;_diagnosticTarget=null;_current=null;}
    }
    public OriginalIsolateDaySnapshot InspectOriginalDayLifecycle()
    {
        lock(_gate){RequireCalendarOwner();if(!_originalCalendar||_newdayFiring)throw new InvalidOperationException("original_day_snapshot_owner");int[] source=_center!.InspectOriginalCenter();return new(source[0],_center.InspectOriginalEventDate(),Math.Min(4,_newdaySends),Math.Clamp(_newdaySends-4,0,4),_newdayOptional,Array.AsReadOnly(source[4..]));}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int DayModuleCallback(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr budget,out long result);
    private static class DayModuleNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_original_day_support",CallingConvention=CallingConvention.Cdecl)]internal static extern int Support(Vm vm,byte[] code,nuint length);
        [DllImport("business_lua",EntryPoint="isolate_init_original_day_call",CallingConvention=CallingConvention.Cdecl)]internal static extern int Call(Vm vm,int phase,byte[] code,nuint length,IntPtr budget,DayModuleCallback callback,IntPtr context,OriginalModuleCallback? registration);
    }
}
