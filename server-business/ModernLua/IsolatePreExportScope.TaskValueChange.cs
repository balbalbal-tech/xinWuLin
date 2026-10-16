using Jianxia2.Gs.EventCenterStatistics;
namespace Jianxia2.BusinessScripts;

public sealed record TaskValueChangeFilteredReceipt(Guid Owner,int EventId,int WatchCount,
    int Key,int OldValue,int RequestedValue,EventCenterStatisticsSnapshot StatisticsBefore,
    EventCenterStatisticsSnapshot StatisticsAfter);

public sealed partial class IsolatePreExportScope
{
    // Called synchronously by the real task setter's event sink after its write/
    // mission prefix. The caller retains the actual Player lease. D6D774's zero
    // watch return precedes all Player/context reads, so none are invented here.
    public TaskValueChangeFilteredReceipt DispatchTaskValueChangeFiltered(int key,int oldValue,int requested) =>
        DispatchTaskValueChangeZeroWatch("sddd","event_player_taskvalue_change",key,oldValue,requested);

    internal TaskValueChangeFilteredReceipt DispatchTaskValueChangeZeroWatch(string format,string name,
        int key,int oldValue,int requested)
        =>DispatchTaskValueChangeZeroWatch(format,name,key,oldValue,requested,null);

    private TaskValueChangeFilteredReceipt DispatchTaskValueChangeZeroWatch(string format,string name,
        int key,int oldValue,int requested,PlayerBitWriteBorrow? bitWrite)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(!_originalInitializationQualified||!_completed||!_oldSysCompleted||_phaseFaulted||
               _originalInitializing||(_current!=null&&(bitWrite==null||!ReferenceEquals(bitWrite,_playerBitWriteBorrow)||!ReferenceEquals(_current,bitWrite.Target)||!bitWrite.Writing))||_importing||_exporting||_completing||_oldSysCompleting||
               _diagnosticRunning||_calendarAdvancing||_newdayFiring||_newdayLifecycle)
                throw new InvalidOperationException("taskvalue_change_incomplete_or_busy_scope");
            if(format!="sddd"||name!="event_player_taskvalue_change")
                throw new NotSupportedException("taskvalue_change_event_contract");
            GuardReceipts();ValidateExternalRoutes();
            if(_phase3Host==null)throw new InvalidOperationException("taskvalue_change_phase_host_missing");
            _=_phase3Host.LastUpdate;
            foreach(Module module in _modules)
            {
                // This exact active module was validated before the original Lua call,
                // and is checked again after unwind. Never reenter its Lua VM here.
                if(bitWrite!=null&&ReferenceEquals(module,bitWrite.Target))continue;
                Check(module,Native.Inspect(module.Handle,out int count,out _));
                if(count!=module.WatchCount)throw new InvalidOperationException("taskvalue_change_module_watch_identity");
            }
            // Inspect validates the managed registry against the live native
            // event definitions; the ID is resolved, never hard-coded as 17.
            PlayerEventDefinition definition=_center!.Inspect().Single(x=>x.Name==name);
            int watches=_center.InspectInitCounts()[name];
            if(watches!=0)throw new NotSupportedException("taskvalue_change_positive_watch_context_unavailable");
            EventCenterStatisticsSnapshot before=_statistics.Snapshot();
            // D6D8BA..D6D8E5: exactly zero records D6EC60(1), then returns.
            // No Lua Fire and no Lua fire_cnt ledger increment occurs here.
            _statistics.Record(1);
            return new(_identity,definition.Id,watches,key,oldValue,requested,before,_statistics.Snapshot());
        }
    }
}
