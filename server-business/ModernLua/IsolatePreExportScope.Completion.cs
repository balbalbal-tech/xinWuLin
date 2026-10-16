using System.Globalization;
using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed record IsolateCompletionWatch(Guid Vm,string Event,string Path,string Function,IReadOnlyList<int> Parameters);
public sealed record IsolateCompletionReceipt(Guid Owner,Guid Vm,string Path,int Step,string LocalDate,IsolateOpenTimeUpdate OpenTime);
public sealed record IsolateCompletionSnapshot(IReadOnlyList<IsolateCompletionReceipt> Completed,IReadOnlyList<IsolateCompletionWatch> Watches,
    IReadOnlyDictionary<string,int> Counts,bool Faulted,bool FirstThreeCompleted,bool ModulesCompleted);

public sealed partial class IsolatePreExportScope
{
    private readonly bool _phase3Capable;
    private readonly List<IsolateCompletionReceipt> _completionReceipts=[];
    private readonly List<IsolateCompletionWatch> _completionWatches=[];
    private readonly Dictionary<Module,CompletionCallback> _completionCallbacks=[];
    private readonly Dictionary<Module,string> _completionDates=[];
    private readonly Dictionary<Module,IsolateOpenTimeUpdate> _completionUpdates=[];
    private readonly HashSet<Module> _completionLogs=[];
    private IsolatePhase3Host? _phase3Host;
    private bool _completing,_firstThreeCompleted;

    // After validation succeeds this scope owns host, including failure cleanup.
    // Four actual step2 receipts are mandatory. This preserves the first-three
    // boundary; CompleteOldSysModule separately adopts the eight real targets.
    public void CompleteFirstThreeModules(IsolatePhase3Host host)
    {
        ArgumentNullException.ThrowIfNull(host);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(!_phase3Capable||!_importsCompleted||_importSteps.Count!=4||_phaseFaulted||_completing||_phase3Host!=null)
                throw new InvalidOperationException("isolate_phase3_prerequisites");
            _phase3Host=host;_completing=true;
            try
            {
                foreach(Module m in _modules.Take(3))
                {
                    CompletionCallback callback=(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr c,nuint cn,int count,int p0,int p1,out long result)=>OnCompletion(m,context,op,a,an,b,bn,c,cn,count,p0,p1,out result);
                    _completionCallbacks.Add(m,callback);_current=m;
                    Check(m,CompletionNative.Callback(m.Handle,callback,IntPtr.Zero));Check(m,StepNative.Step(m.Handle,3));
                    Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));
                    if(step!=3||imports!=1||!_completionDates.ContainsKey(m)||!_completionUpdates.ContainsKey(m)||!_completionLogs.Contains(m))
                        throw new InvalidOperationException("isolate_phase3_receipt_prefix");
                    _completionReceipts.Add(new(_identity,m.Identity,m.Path,3,_completionDates[m],_completionUpdates[m]));
                }
                _firstThreeCompleted=true;
            }
            catch{_phaseFaulted=true;throw;}
            finally{_completing=false;_current=null;GC.KeepAlive(_completionCallbacks);}
        }
    }
    private int OnCompletion(Module m,IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr c,nuint cn,int count,int p0,int p1,out long result)
    {
        result=0;
        try
        {
            GuardReceipts();
            if(context!=IntPtr.Zero||_disposed||!_completing||_phaseFaulted||_current!=m||(m.Id>3&&!(_oldSysCompleting&&m.Id==4))||m.Handle.IsClosed||_phase3Host==null)
                throw new InvalidOperationException("isolate_phase3_owner_lifetime");
            string A=Text(a,an),B=Text(b,bn),C=Text(c,cn);
            if(op==1)
            {
                if((m.Id!=4&&B!=m.Path)||count<0||count>2||_completionDates.ContainsKey(m))throw new InvalidOperationException("isolate_phase3_watch_order");
                int[] parameters=count switch{0=>[],1=>[p0],_=>[p0,p1]};
                FixedLuaFunctionReference? route=m.Id==4?ValidateOldSysWatch(A,B,C,parameters):null;
                _center!.RegisterPhase3Watch(A,B,C,parameters);m.WatchCount++;
                if(m.Id==4){_oldSysWatchCount++;if(route!=null)_externalRoutes.Add(route);}
                _completionWatches.Add(new(m.Identity,A,B,C,Array.AsReadOnly(parameters)));result=1;return 0;
            }
            if(op==2)
            {
                if((m.Id==4&&_oldSysWatchCount!=12)||A!="%Y%m%d"||count!=0||_completionDates.ContainsKey(m))throw new InvalidOperationException("isolate_phase3_date_order");
                string date=_phase3Host.DateYmd();
                if(date.Length!=8||date.Any(x=>x<'0'||x>'9'))throw new NotSupportedException("isolate_phase3_local_date_domain");
                result=long.Parse(date,CultureInfo.InvariantCulture);_completionDates.Add(m,date);return 0;
            }
            if(op==3)
            {
                if(A!=m.Path||count!=0||p0!=0||!_completionDates.ContainsKey(m)||_completionUpdates.ContainsKey(m))throw new InvalidOperationException("isolate_phase3_open_time_order");
                result=_phase3Host.UpdateOpenTime(A,0)?1:0;
                IsolateOpenTimeUpdate update=_phase3Host.LastUpdate??throw new InvalidOperationException("isolate_phase3_update_receipt");
                if(update.Path!=m.Path||update.BeginDate!=0)throw new InvalidOperationException("isolate_phase3_update_identity");
                _completionUpdates.Add(m,update);return 0;
            }
            if(op==4)
            {
                if(p0!=6||p1!=0||count!=0||!_completionUpdates.ContainsKey(m)||_completionLogs.Contains(m))throw new InvalidOperationException("isolate_phase3_log_order");
                string expected=$"[Isolate] {{{m.Id}:{m.Path}}} init ok";
                if(A!=expected)throw new InvalidOperationException("isolate_phase3_log_identity");
                _phase3Host.WriteGsLog(p0,A,p1);_completionLogs.Add(m);return 0;
            }
            throw new NotSupportedException("isolate_phase3_operation");
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    public IsolateCompletionSnapshot InspectCompletion()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(_completing||_importing||_exporting)throw new InvalidOperationException("isolate_phase_active");
            foreach(var receipt in _completionReceipts)
            {
                Module m=_modules.Single(x=>x.Identity==receipt.Vm);
                if(receipt.Owner!=_identity||receipt.Path!=m.Path||receipt.Step!=3||(m.Id>3&&!_oldSysCompleted))throw new InvalidOperationException("isolate_completion_receipt_identity");
                Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));if(step!=3||imports!=1)throw new InvalidOperationException("isolate_completion_state");
            }
            if(_oldSysCompleted)ValidateExternalRoutes();
            foreach(var watch in _completionWatches)_center!.CheckPhase3Watch(watch.Event,watch.Path,watch.Function,watch.Parameters);
            return new(_completionReceipts.ToArray(),_completionWatches.ToArray(),_center!.InspectInitCounts(),_phaseFaulted,_firstThreeCompleted,_oldSysCompleted);
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int CompletionCallback(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr c,nuint cn,int count,int p0,int p1,out long result);
    private static class CompletionNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_phase3_enable",CallingConvention=CallingConvention.Cdecl)]internal static extern int Enable(Vm vm);
        [DllImport("business_lua",EntryPoint="isolate_init_phase3_callback",CallingConvention=CallingConvention.Cdecl)]internal static extern int Callback(Vm vm,CompletionCallback callback,IntPtr context);
    }
}
