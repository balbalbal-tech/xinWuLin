using Jianxia2.Server.GS.EventCenterCalendar;

namespace Jianxia2.BusinessScripts;

/// <summary>Same real definitions owner and caller-owned process state. General Fire
/// remains unavailable; initialization watch counts never authorize this stage.</summary>
public sealed class New_DefinitionsCalendarStage
{
    private readonly PlayerEventDefinitions definitions;
    private readonly Recovered_EventCenterCalendar calendar;
    private readonly IsolatePreExportScope? daytimeScope;
    private readonly TimeZoneInfo? daytimeZone;
    private readonly bool originalMode;
    private DateOnly? admittedDate;
    private long? lastFullTime;
    private DateTime? lastLocalTime;
    internal New_DefinitionsCalendarStage(IsolatePreExportScope scope,PlayerEventDefinitions definitions,
        Recovered_EventCalendarProcessState process,TimeZoneInfo timeZone,bool originalMode=false)
    {
        daytimeScope=scope;daytimeZone=timeZone;this.definitions=definitions;this.originalMode=originalMode;
        calendar=new(process,new DaytimeDispatch(scope,originalMode));
    }
    // Input is the exact saved WorldSet time_t, never a fresh clock read.
    // NEW immutable observed-tm domain: one date, non-midnight, no backward time.
    public void AdvanceDaytime(long savedFullTime)
    {
        if(originalMode)throw new NotSupportedException("original_calendar_requires_original_entry");
        AdvanceOwned(savedFullTime);
    }
    public void AdvanceOriginal(long savedFullTime)
    {
        if(!originalMode)throw new NotSupportedException("calendar_not_original_scope");
        AdvanceOwned(savedFullTime);
    }
    private void AdvanceOwned(long savedFullTime)
    {
        var scope=daytimeScope??throw new NotSupportedException("calendar_not_daytime_scope");
        scope.AdvanceOwnedDaytimeCalendar(this,()=>
        {
            var utc=DateTimeOffset.FromUnixTimeSeconds(savedFullTime);
            // ConvertTime clamps at managed range edges; explicit checked projection must reject instead.
            long localTicks=checked(utc.UtcTicks+daytimeZone!.GetUtcOffset(utc).Ticks);
            if(localTicks<DateTime.MinValue.Ticks||localTicks>DateTime.MaxValue.Ticks)
                throw new ArgumentOutOfRangeException(nameof(savedFullTime),"calendar_local_time_outside_managed_range");
            var local=new DateTime(localTicks,DateTimeKind.Unspecified);
            DateOnly date=DateOnly.FromDateTime(local);
            if(!originalMode&&local.Hour==0)throw new NotSupportedException("calendar_midnight_not_restored");
            if(admittedDate is {} previous&&previous!=date&&(!originalMode||local.Hour!=0))throw new NotSupportedException("calendar_date_change_requires_original_midnight");
            if(lastFullTime is {} t&&savedFullTime<t||lastLocalTime is {} l&&local<l)
                throw new NotSupportedException("calendar_backward_time_not_restored");
            scope.RequireDaytimeCalendarDispatch();
            // All rejecting input/owner checks precede these domain and source writes.
            admittedDate=date;lastFullTime=savedFullTime;lastLocalTime=local;
            try{calendar.AdvanceAtD6ec8a(new DaytimeView(local));}
            catch{scope.RetireFaultedDaytimeCalendar();throw;}
        });
    }
    private sealed class DaytimeView(DateTime local):IExternal_LocalTimeView
    {
        public int ReadInt32(int offset)=>offset switch
        {
            0=>local.Second,4=>local.Minute,8=>local.Hour,12=>local.Day,
            16=>local.Month-1,20=>local.Year-1900,24=>(int)local.DayOfWeek,28=>local.DayOfYear-1,
            _=>throw new ArgumentOutOfRangeException(nameof(offset))
        };
    }
    private sealed class DaytimeDispatch(IsolatePreExportScope scope,bool original):IExternal_EventCalendarDispatch
    {
        public void RequireGeneralFireReady()=>scope.RequireDaytimeCalendarDispatch();
        public void ResolveAndFire(string name,ReadOnlySpan<int> args){if(original)scope.DispatchOriginalCalendar(name,args);else scope.DispatchDaytimeCalendar(name,args);}
    }
    private static readonly HashSet<string> Names = new(StringComparer.Ordinal)
    {
        "event_server_tick", "event_server_tick_minute", "event_server_tick_hour", "event_server_time",
        "event_server_new_day", "event_server_new_week", "event_server_new_month", "event_server_new_year"
    };
    public New_DefinitionsCalendarStage(PlayerEventDefinitions definitions, Recovered_EventCalendarProcessState process)
    {
        this.definitions = definitions ?? throw new ArgumentNullException(nameof(definitions));
        calendar = new(process, new Dispatch(this));
    }
    public PlayerEventDefinition ResolveCurrentDefinition(string name)
    {
        if (!Names.Contains(name)) throw new ArgumentOutOfRangeException(nameof(name));
        // Inspect revalidates this actual initialized VM/registry, including ID agreement.
        return definitions.Inspect().Single(x => x.Name == name);
    }
    public (uint Time,uint Date,uint TickChanges) Inspect()
    {
        if(daytimeScope is {} scope)return scope.InspectOwnedDaytimeCalendar(this,calendar.Inspect);
        return calendar.Inspect();
    }
    public void Advance(IExternal_LocalTimeView originalTm)
    {
        if(daytimeScope!=null)throw new NotSupportedException("daytime_calendar_requires_saved_full_time");
        calendar.AdvanceAtD6ec8a(originalTm);
    }
    private void RequireReady()
    {
        if (!definitions.WatchersLoaded)
            throw new NotSupportedException("Calendar requires the complete same-owner watcher/module graph.");
        throw new NotSupportedException("General D6D774 dispatch is not restored; calendar cannot run in Host.");
    }
    private sealed class Dispatch(New_DefinitionsCalendarStage stage) : IExternal_EventCalendarDispatch
    {
        public void RequireGeneralFireReady() => stage.RequireReady();
        public void ResolveAndFire(string eventName, ReadOnlySpan<int> rawArguments)
        {
            stage.RequireReady();
            _ = stage.ResolveCurrentDefinition(eventName);
            throw new NotSupportedException("General D6D774 executor is mandatory.");
        }
    }
}
