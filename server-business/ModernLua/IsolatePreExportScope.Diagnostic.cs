using System.Runtime.InteropServices;
using Jianxia2.Gs.EventCenterStatistics;
namespace Jianxia2.BusinessScripts;
public sealed record IsolateDiagnosticLog(string Kind,int Level,ReadOnlyMemory<byte> Bytes);
public sealed record IsolateDiagnosticResult(int DispatchAttempts,int TargetErrors,int ShowEventCalls,int ShowIsolateCalls,EventCenterStatisticsSnapshot Statistics);
public sealed partial class IsolatePreExportScope
{
    private bool _diagnosticPrepared,_diagnosticRunning;
    private Exception? _diagnosticProviderFailure;
    private Module? _diagnosticTarget;
    private Func<IsolateDiagnosticLog,long>? _diagnosticLog;
    private Action<EventCenterStatisticsSnapshot>? _diagnosticStatistics;
    private PlayerEventDefinitions.DiagnosticCallback? _diagnosticRoute;
    private DiagnosticShowCallback? _diagnosticShow;
    private int _diagnosticAttempts,_diagnosticErrors,_diagnosticShowEvent,_diagnosticShowIsolate;

    // Explicit finite diagnostics only. Does not mark oldSys/general Fire ready.
    public IsolateDiagnosticResult RunFiveHourDiagnostics(string verifiedResourceDirectory,
        Func<IsolateDiagnosticLog,long> writeLog,Action<EventCenterStatisticsSnapshot> writeStatistics)
    {
        ArgumentNullException.ThrowIfNull(writeLog);ArgumentNullException.ThrowIfNull(writeStatistics);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(!_firstThreeCompleted||_phaseFaulted||_diagnosticRunning||_current!=null||_importing||_exporting||_completing)
                throw new InvalidOperationException("diagnostic_scope_stage");
            var watches=_completionWatches.Where(x=>x.Event=="event_server_time").ToArray();
            Module target=_modules.Single(x=>x.Id==2);
            if(watches.Length!=1||watches[0].Vm!=target.Identity||watches[0].Path!=VerifiedBaseHandlerRegistrationEntry.ModulePath||watches[0].Function!="handle_event_5h"||!watches[0].Parameters.SequenceEqual([5,0]))
                throw new InvalidOperationException("diagnostic_exact_watch_required");
            _center!.CheckPhase3Watch(watches[0].Event,target.Path,watches[0].Function,watches[0].Parameters);
            if(_center.InspectInitCounts()["event_server_time"]!=1)throw new InvalidOperationException("diagnostic_extra_watch");
            Check(target,Native.Inspect(target.Handle,out int count,out _));if(count!=target.WatchCount)throw new InvalidOperationException("diagnostic_target_watch_count");
            _diagnosticTarget=target;
            if(!_diagnosticPrepared){_diagnosticRoute=OnDiagnostic;_diagnosticShow=OnDiagnosticShow;_center.PrepareFiveHourDiagnostic(verifiedResourceDirectory,_diagnosticRoute);_diagnosticPrepared=true;}
            _diagnosticLog=writeLog;_diagnosticStatistics=writeStatistics;_diagnosticAttempts=_diagnosticErrors=_diagnosticShowEvent=_diagnosticShowIsolate=0;_diagnosticProviderFailure=null;_diagnosticRunning=true;
            try
            {
                _center.RunFiveHourDiagnostic();_statistics.Record(0);
                return new(_diagnosticAttempts,_diagnosticErrors,_diagnosticShowEvent,_diagnosticShowIsolate,_statistics.Snapshot());
            }
            finally{_diagnosticRunning=false;_diagnosticLog=null;_diagnosticStatistics=null;_diagnosticTarget=null;_current=null;GC.KeepAlive(_diagnosticRoute);GC.KeepAlive(_diagnosticShow);}
        }
    }
    private int OnDiagnostic(IntPtr context,int op,IntPtr text,nuint length,long arg,IntPtr budget,out long result)
    {
        result=0;
        try
        {
            if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||!_diagnosticRunning||_disposed||_diagnosticTarget is not Module target||target.Handle.IsClosed||budget==IntPtr.Zero)
                throw new InvalidOperationException("diagnostic_callback_owner");
            if(op==4){if(_current!=target)throw new InvalidOperationException("diagnostic_clock_target");result=_center!.ReadDiagnosticTime();return 0;}
            if(length>16384||(text==IntPtr.Zero&&length!=0))throw new InvalidDataException("diagnostic_callback_length");
            byte[] bytes=new byte[(int)length];if(bytes.Length!=0)Marshal.Copy(text,bytes,0,bytes.Length);
            if(op==1)
            {
                if(_current!=null||arg!=0||bytes.Length==0)throw new InvalidOperationException("diagnostic_target_entry");
                _diagnosticAttempts++;_current=target;
                try
                {
                    if(_newdayFiring){ExecuteOriginalDayHandler(target,bytes,budget);result=1;return 0;}
                    int status=DiagnosticTargetNative.Execute(target.Handle,bytes,length,_diagnosticShow!,IntPtr.Zero,budget);
                    if(status!=0)
                    {
                        _diagnosticErrors++;
                        byte[] error=System.Text.Encoding.UTF8.GetBytes(Marshal.PtrToStringUTF8(Native.Error(target.Handle))??"diagnostic_target_error");
                        _diagnosticLog!(new("target-error",0,error));return 0;
                    }
                    result=1;return 0;
                }
                finally{_current=null;}
            }
            if(_current!=target||(op!=2&&op!=3))throw new InvalidOperationException("diagnostic_log_target");
            result=_diagnosticLog!(new(op==2?"gs-log":"print",checked((int)arg),bytes));return 0;
        }
        catch(Exception ex){_failure=ex;_diagnosticProviderFailure=ex;return 1;}
    }
    private int OnDiagnosticShow(IntPtr context,int kind)
    {
        try
        {
            if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||!_diagnosticRunning||_current!=_diagnosticTarget||_current==null||_disposed)throw new InvalidOperationException("diagnostic_show_owner");
            var outcome=_center!.ShowReachedDiagnostic(kind);
            if(outcome.Status!=0)
            {
                if(_diagnosticProviderFailure!=null)throw new InvalidOperationException("diagnostic_mandatory_provider_failed",_diagnosticProviderFailure);
                _diagnosticLog!(new("center-error",0,System.Text.Encoding.UTF8.GetBytes(outcome.Error)));
            }
            if(kind==1){_diagnosticShowEvent++;_diagnosticStatistics!(_statistics.Snapshot());}
            else if(kind==2)_diagnosticShowIsolate++;
            else throw new InvalidOperationException("diagnostic_show_kind");
            return 0;
        }
        catch(Exception ex){_failure=ex;_diagnosticProviderFailure=ex;return 1;}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int DiagnosticShowCallback(IntPtr context,int kind);
    private static class DiagnosticTargetNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_diagnostic_execute",CallingConvention=CallingConvention.Cdecl)]internal static extern int Execute(Vm vm,byte[] code,nuint length,DiagnosticShowCallback callback,IntPtr context,IntPtr sharedBudget);
    }
}
