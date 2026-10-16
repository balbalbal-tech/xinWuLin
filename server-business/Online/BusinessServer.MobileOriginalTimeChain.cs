using Jianxia2.BusinessScripts;
using Jianxia2.Gs.EventCenterStatistics;
namespace Jianxia2.BusinessHost;

internal sealed record MobileOriginalMidnightProgress(long SampleCount,long TaskInvocations,long CalendarInvocations,long? LastFull,uint Frame,IReadOnlyList<string> LastOrdering,bool Faulted,bool Disposed);

public sealed partial class BusinessServer
{
    private OriginalMidnightTestOwner? _mobileOriginalTimeChain;
    // No default option/CLI enables this finite integration domain. Installation
    // transfers the successfully created calendar/scope and task driver to Host.
    internal void InstallOriginalMidnightTestWindow(IsolatePreExportScope scope,string resourceDirectory,
        string announcementDirectory,string exactTaskTable,TimeZoneInfo zone,
        Func<IsolateDiagnosticLog,long> writeLog,Action<EventCenterStatisticsSnapshot> writeStatistics)
    {
        ArgumentNullException.ThrowIfNull(scope);ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(writeLog);ArgumentNullException.ThrowIfNull(writeStatistics);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(!_started||!MobileMetricEnabled||_mobileCore==null||_mobileOriginalTimeChain!=null||_unpublishedRecoveryRequired)
                throw new InvalidOperationException("original_midnight_test_install_state");
            bool ready=_peers.Values.Any(peer=>peer.MobileWorld is{Ready:true,PlayerConnection:{} lease}&&
                MobileAuthority(peer)&&TryValidateMobilePlayerSender(lease,out var actual)&&ReferenceEquals(actual,peer));
            if(!ready)throw new InvalidOperationException("original_midnight_test_live_ready_player_required");
            var receipt=scope.InspectOriginalInitialization();
            if(!receipt.Finished||receipt.Modules.Count!=4||scope.InspectCompletion().Watches.Count!=18)
                throw new InvalidOperationException("original_midnight_test_completed_owner_required");
            var tasks=CreateScheduledAnnouncementTestDriver(announcementDirectory,exactTaskTable);
            try
            {
                // This actual API validates same-scope refs. A pre-admission
                // rejection leaves the caller's existing scope owned by caller;
                // a failure after its own mutation already retires that scope.
                var calendar=scope.CreateOriginalCalendar(resourceDirectory,zone,writeLog,writeStatistics);
                _mobileOriginalTimeChain=new(this,scope,calendar,tasks,zone);
            }
            catch{tasks.Dispose();throw;}
        }
    }
    internal MobileOriginalMidnightProgress? InspectOriginalMidnightTestWindow()
    {lock(_gate)return _mobileOriginalTimeChain?.Inspect();}

    private sealed class OriginalMidnightTestOwner(BusinessServer host,IsolatePreExportScope scope,
        New_DefinitionsCalendarStage calendar,ScheduledAnnouncementTestDriver tasks,TimeZoneInfo zone):IDisposable
    {
        private bool disposed,busy,faulted;
        private DateOnly? firstDate;
        private long samples,taskCalls,calendarCalls;
        private long? lastFull;
        private uint lastFrame;
        private readonly List<string> order=[];
        internal MobileOriginalMidnightProgress Inspect()=>new(samples,taskCalls,calendarCalls,lastFull,lastFrame,order.ToArray(),faulted,disposed);
        internal void Advance(long savedFullTime,uint frame)
        {
            if(!Monitor.IsEntered(host._gate)||host._mobileCore==null||frame!=host._mobileCore.Frame||(frame&15)!=0)
                throw new InvalidOperationException("original_midnight_test_source_frame");
            ObjectDisposedException.ThrowIf(disposed,this);
            if(busy||faulted)throw new InvalidOperationException("original_midnight_test_owner_busy_or_faulted");
            busy=true;
            try
            {
                // Global raw24/full sample has already been committed by the
                // original prefix. This finite-domain preflight cannot roll it back.
                var utc=DateTimeOffset.FromUnixTimeSeconds(savedFullTime);
                long ticks=checked(utc.UtcTicks+zone.GetUtcOffset(utc).Ticks);
                if(ticks<DateTime.MinValue.Ticks||ticks>DateTime.MaxValue.Ticks)throw new ArgumentOutOfRangeException(nameof(savedFullTime));
                var local=new DateTime(ticks,DateTimeKind.Unspecified);var date=DateOnly.FromDateTime(local);
                if(firstDate is not {} start)
                {
                    if(local.Hour!=23||local.Minute!=59)throw new NotSupportedException("original_midnight_test_requires_first_sample_2359");
                    start=date;
                }
                if(!(date==start&&local.Hour==23&&local.Minute==59||date==start.AddDays(1)&&local.Hour==0&&local.Minute==0)||
                   lastFull is {} previous&&savedFullTime<previous)
                    throw new NotSupportedException("original_midnight_test_window_ended_or_clock_regressed");
                firstDate=start;samples++;lastFull=savedFullTime;lastFrame=frame;order.Clear();
                // Original WorldSet order. One intact persistent scheduler, not
                // a fresh scheduler/current-minute filter for each sample.
                order.Add("task-enter");taskCalls++;tasks.Advance(local.Hour,local.Minute);order.Add("task-return");
                order.Add("calendar-enter");calendarCalls++;calendar.AdvanceOriginal(savedFullTime);order.Add("calendar-return");
                // The existing Core MainLoop resumes its ordinary map visits
                // only after this method returns successfully.
            }
            catch
            {
                faulted=true;
                // Mandatory provider failure is a NEW fail-closed Host boundary,
                // distinct from the unpublished-save recovery latch.
                try{foreach(var peer in host._peers.Values)peer.Close(MobileCloseReason.ServiceStop);}
                finally{try{host._stop.Cancel();}finally{host._listener.Stop();}}
                throw;
            }
            finally
            {
                busy=false;
                if(faulted)Dispose();
            }
        }
        public void Dispose()
        {
            lock(host._gate)
            {
                if(disposed)return;
                if(busy)throw new InvalidOperationException("original_midnight_test_active_dispose");
                // Each owner is released once, after native/managed task unwind.
                // Scope owns its stage, Phase3Host and external targets.
                try{tasks.Dispose();}finally{try{scope.Dispose();}finally{disposed=true;}}
            }
        }
    }
}
