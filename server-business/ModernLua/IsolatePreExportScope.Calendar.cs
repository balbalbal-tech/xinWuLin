using Jianxia2.Server.GS.EventCenterCalendar;
using Jianxia2.Gs.EventCenterStatistics;
namespace Jianxia2.BusinessScripts;
public sealed partial class IsolatePreExportScope
{
    private New_DefinitionsCalendarStage? _daytimeCalendar;
    private bool _calendarAdvancing;
    private Func<IsolateDiagnosticLog,long>? _calendarLog;
    private Action<EventCenterStatisticsSnapshot>? _calendarStatistics;
    public New_DefinitionsCalendarStage CreateDaytimeCalendar(string verifiedResourceDirectory,TimeZoneInfo timeZone,
        Func<IsolateDiagnosticLog,long> writeLog,Action<EventCenterStatisticsSnapshot> writeStatistics)
    {
        ArgumentNullException.ThrowIfNull(timeZone);ArgumentNullException.ThrowIfNull(writeLog);ArgumentNullException.ThrowIfNull(writeStatistics);
        lock(_gate)
        {
            RequireCalendarOwner();
            if(_daytimeCalendar!=null)throw new InvalidOperationException("calendar_already_owned");
            _center!.RequireDaytimeCalendarNative();
            // Native setup mutates this owned VM; failure retires the whole owner.
            try
            {
                if(!_diagnosticPrepared)
                {
                    _diagnosticRoute=OnDiagnostic;_diagnosticShow=OnDiagnosticShow;
                    _center.PrepareFiveHourDiagnostic(verifiedResourceDirectory,_diagnosticRoute);_diagnosticPrepared=true;
                }
                _calendarLog=writeLog;_calendarStatistics=writeStatistics;
                return _daytimeCalendar=new(this,_center,new Recovered_EventCalendarProcessState(),timeZone);
            }
            catch{Dispose();throw;}
        }
    }
    private void RequireCalendarOwner()
    {
        ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
        if(!_oldSysCompleted||_phaseFaulted||_diagnosticRunning||_current!=null||_importing||_exporting||_completing)
            throw new InvalidOperationException("calendar_incomplete_or_busy_scope");
        ValidateExternalRoutes();
        var watches=_completionWatches.Where(x=>x.Event=="event_server_time").ToArray();
        Module target=_modules.Single(x=>x.Id==2);
        if(watches.Length!=1||watches[0].Vm!=target.Identity||watches[0].Path!=target.Path||
           watches[0].Function!="handle_event_5h"||!watches[0].Parameters.SequenceEqual([5,0]))
            throw new InvalidOperationException("calendar_time_watch_identity");
        _center!.CheckPhase3Watch("event_server_time",target.Path,"handle_event_5h",[5,0]);
        var counts=_center.InspectInitCounts();
        if(counts["event_server_time"]!=1||counts["event_server_tick"]!=0||counts["event_server_tick_minute"]!=0||counts["event_server_tick_hour"]!=0)
            throw new NotSupportedException("calendar_actual_watch_graph_outside_daytime_domain");
        Check(target,Native.Inspect(target.Handle,out int count,out _));
        if(count!=target.WatchCount)throw new InvalidOperationException("calendar_target_watch_count");
    }
    internal void AdvanceOwnedDaytimeCalendar(New_DefinitionsCalendarStage stage,Action advance)
    {
        lock(_gate)
        {
            RequireCalendarOwner();
            if(!ReferenceEquals(stage,_daytimeCalendar)||_calendarAdvancing)throw new InvalidOperationException("calendar_owner_or_reentry");
            _calendarAdvancing=true;
            try{advance();}finally{_calendarAdvancing=false;}
        }
    }
    internal (uint Time,uint Date,uint TickChanges) InspectOwnedDaytimeCalendar(New_DefinitionsCalendarStage stage,
        Func<(uint Time,uint Date,uint TickChanges)> inspect)
    {
        lock(_gate)
        {
            RequireCalendarOwner();
            if(!ReferenceEquals(stage,_daytimeCalendar))throw new InvalidOperationException("calendar_owner");
            return inspect();
        }
    }
    internal void RetireFaultedDaytimeCalendar()
    {
        if(!Monitor.IsEntered(_gate)||!_calendarAdvancing)throw new InvalidOperationException("calendar_fault_scope");
        _phaseFaulted=true;Dispose();
    }
    internal void RequireDaytimeCalendarDispatch()
    {
        if(!Monitor.IsEntered(_gate)||!_calendarAdvancing)throw new InvalidOperationException("calendar_outside_advance");
        RequireCalendarOwner();
    }
    internal void DispatchDaytimeCalendar(string name,ReadOnlySpan<int> arguments)
    {
        RequireDaytimeCalendarDispatch();
        if(name is "event_server_tick" or "event_server_tick_minute" or "event_server_tick_hour")
        {
            if(arguments.Length!=1||_center!.InspectInitCounts()[name]!=0)throw new InvalidOperationException("calendar_zero_watch_domain");
            // D6D774 d6d8ba..d6d8e5: actual zero count records filtered and returns.
            _statistics.Record(1);return;
        }
        if(name!="event_server_time"||arguments.Length!=2||arguments[0] is <1 or >23||arguments[1] is <0 or >59)
            throw new NotSupportedException("calendar_event_outside_daytime_domain");
        _diagnosticTarget=_modules.Single(x=>x.Id==2);
        _diagnosticLog=_calendarLog;_diagnosticStatistics=_calendarStatistics;
        _diagnosticAttempts=_diagnosticErrors=_diagnosticShowEvent=_diagnosticShowIsolate=0;
        _diagnosticProviderFailure=null;_diagnosticRunning=true;
        try
        {
            _center!.RunDaytimeCalendarTime(arguments[0],arguments[1]);
            if(_diagnosticProviderFailure is {} failure)throw new InvalidOperationException("calendar_mandatory_provider_failed",failure);
            _statistics.Record(0);
        }
        finally
        {
            _diagnosticRunning=false;_diagnosticLog=null;_diagnosticStatistics=null;_diagnosticTarget=null;_current=null;
            GC.KeepAlive(_diagnosticRoute);GC.KeepAlive(_diagnosticShow);
        }
    }
}
