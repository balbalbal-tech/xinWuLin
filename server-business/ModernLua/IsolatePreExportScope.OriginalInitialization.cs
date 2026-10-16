using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;

public sealed record OriginalIsolateInitializationSnapshot(Guid Owner,int TodayDate,int LoadAttempts,int InitializationReturns,bool Finished,
    IReadOnlyList<int> LoadDates,IReadOnlyList<IsolateListEntry> Modules);
public sealed partial class IsolatePreExportScope
{
    private sealed record OriginalInitRequest(IsolatePhase3Host Host,New_IsolateExternalVmTargets Targets,Action<string> Console,int Budget);
    private bool _originalInitializationQualified,_originalInitializing;
    private int _originalSendCount;
    public static IsolatePreExportScope CreateOriginalInitialization(string directory,Func<long> readInitializationTime,
        IsolatePhase3Host host,New_IsolateExternalVmTargets targets,Action<string> writeConsole)
    {
        return CreateOriginalInitializationBounded(directory,readInitializationTime,host,targets,writeConsole,100000);
    }
    internal static IsolatePreExportScope CreateOriginalInitializationBounded(string directory,Func<long> readInitializationTime,
        IsolatePhase3Host host,New_IsolateExternalVmTargets targets,Action<string> writeConsole,int instructionBudget)
    {
        if(instructionBudget<100||instructionBudget>100000)throw new ArgumentOutOfRangeException(nameof(instructionBudget));
        ArgumentNullException.ThrowIfNull(host);ArgumentNullException.ThrowIfNull(targets);ArgumentNullException.ThrowIfNull(writeConsole);
        ArgumentNullException.ThrowIfNull(readInitializationTime);
        // Inspect does not bind or transfer ownership. Bind below validates the
        // complete eight roots/nine functions before source initialization.
        if(targets.Inspect().Count!=8)throw new InvalidOperationException("original_init_complete_targets_required");
        _=host.LastUpdate;
        return new(directory,readInitializationTime,true,true,new(host,targets,writeConsole,instructionBudget));
    }
    private void RunOriginalInitialization(string directory,OriginalInitRequest request)
    {
        request.Targets.Bind(_identity);_externalTargets=request.Targets;_phase3Host=request.Host;_originalConsole=request.Console;
        byte[] support=VerifiedOriginalIsolateInitialization.Registration(directory);
        foreach(Module m in _modules)Check(m,OriginalModuleNative.Support(m.Handle,support,(nuint)support.Length));
        _originalInitializing=true;
        try
        {
            _center!.RunOriginalCenter(VerifiedOriginalIsolateInitialization.Center(directory),OriginalSend,
                ()=>ReadOriginalDate(),text=>{request.Console(text);RequireOriginalDependencies();},request.Budget);
            if(_originalSendCount!=20||_registeredModules.Count!=4||_completionReceipts.Count!=4||_externalRoutes.Count!=9||_oldSysWatchCount!=12)
                throw new InvalidOperationException("original_init_incomplete_source_calls");
            GuardReceipts();ValidateExternalRoutes();
            foreach(Module m in _modules)
            {
                Check(m,Native.Inspect(m.Handle,out int watches,out int executes));
                Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));
                if(watches!=m.WatchCount||executes!=(m.Id==1?3:2)||step!=3||imports!=1)throw new InvalidOperationException("original_init_module_receipt");
                _center.CheckIsolateList(m.Id,m.Path,_moduleListViews[m.Identity]);
            }
            foreach(var watch in _completionWatches)_center.CheckPhase3Watch(watch.Event,watch.Path,watch.Function,watch.Parameters);
            foreach(string key in _filteredKeys)
            {
                var stored=_center.InspectStoredGdata(key);
                if(stored.AccessCode!=_modules[0].Access||stored.Expression.Length==0||stored.Expression.AsSpan().SequenceEqual("nil"u8))throw new InvalidOperationException("original_init_export_storage");
            }
            Check(_modules[0],StepNative.Inherit(_modules[0].Handle));
            RequireOriginalDependencies();_oldSysCompleted=true;_originalInitializationQualified=true;_completed=true;
        }
        catch{_phaseFaulted=true;throw;}
        finally{_originalInitializing=false;_current=null;_exporting=false;_importing=false;_completing=false;_oldSysCompleting=false;}
    }
    private void RequireOriginalDependencies()
    {
        if(!_originalInitializing||_externalTargets==null||_phase3Host==null)throw new InvalidOperationException("original_init_owner_lease");
        if(_externalTargets.Inspect().Count!=8)throw new InvalidOperationException("original_init_targets_retired");
        _=_phase3Host.LastUpdate;
    }
    private long ReadOriginalDate()
    {
        RequireOriginalDependencies();string date=_phase3Host!.DateYmd();RequireOriginalDependencies();
        if(date.Length!=8||date.Any(c=>c<'0'||c>'9'))throw new InvalidDataException("original_init_date_domain");
        return long.Parse(date,CultureInfo.InvariantCulture);
    }
    private long OriginalSend(string path,byte[] code,IntPtr budget)
    {
        RequireOriginalDependencies();
        if(_current!=null||_originalSendCount>=20||budget==IntPtr.Zero)throw new InvalidOperationException("original_init_send_lease");
        int phase=_originalSendCount/4,index=_originalSendCount%4;Module m=_modules[index];
        string prefix=phase switch{0=>"isolate_register_self(",1=>"__on_isolate_init(",_=>"__on_isolate_step_init("};
        if(path!=m.Path||!code.AsSpan().StartsWith(Encoding.ASCII.GetBytes(prefix)))throw new InvalidOperationException("original_init_source_order");
        _current=m;_exporting=phase==2;_importing=phase==3;_completing=phase==4;_oldSysCompleting=phase==4&&m.Id==4;
        try
        {
            if(phase==3)
            {
                GetGdataCallback import=(IntPtr c,IntPtr n,nuint nl,IntPtr p,nuint pl,IntPtr o,nuint cap,out nuint len)=>OnImport(m,c,n,nl,p,pl,o,cap,out len);
                _importCallbacks.Add(m,import);_importRoutes.Add(m,0);Check(m,StepNative.Callback(m.Handle,import,IntPtr.Zero));
            }
            if(phase==4)
            {
                CompletionCallback completion=(IntPtr c,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr d,nuint dn,int count,int p0,int p1,out long result)=>OnCompletion(m,c,op,a,an,b,bn,d,dn,count,p0,p1,out result);
                _completionCallbacks.Add(m,completion);
                Check(m,m.Id==4?OldSysNative.Callback(m.Handle,completion,IntPtr.Zero):CompletionNative.Callback(m.Handle,completion,IntPtr.Zero));
            }
            OriginalModuleCallback callback=(IntPtr context,int op,IntPtr n,nuint nn,IntPtr v,nuint vn,IntPtr p,nuint pn,int priority,int talk,int begin,int end,out long result)=>
            {
                result=0;
                try
                {
                    RequireOriginalDependencies();if(context!=IntPtr.Zero||_current!=m||phase!=0)throw new InvalidOperationException("original_init_module_callback");
                    if(op==2){result=ReadOriginalDate();return 0;}
                    if(op!=1||nn>255||vn>255||pn>255||_moduleListViews.ContainsKey(m.Identity))throw new InvalidOperationException("original_init_registration_once");
                    string name=Text(n,nn),target=Text(p,pn);if(target!=m.Path||name.Any(c=>c>127))throw new InvalidOperationException("original_init_registration_identity");
                    byte[] view=new byte[256];Marshal.Copy(v,view,0,(int)vn);
                    _center!.AddOriginalModule(target,priority,name,view,talk,begin,end);
                    _moduleListViews.Add(m.Identity,view);_registeredModules.Add(new(m.Identity,m.Id,priority,name,target));return 0;
                }
                catch(Exception ex){_failure=ex;return 1;}
            };
            try{Check(m,OriginalModuleNative.Call(m.Handle,m.Id,m.Path,phase,code,(nuint)code.Length,budget,callback,IntPtr.Zero));}
            finally{GC.KeepAlive(callback);}
            RequireOriginalDependencies();
            if(phase==0&&!_moduleListViews.ContainsKey(m.Identity))throw new InvalidOperationException("original_init_registration_missing");
            if(phase==1){m.Initialized=true;_receipts.Add(new(_identity,m.Identity,m.Path,m.Id,m.WatchCount,"PreStep1Registration"));}
            if(phase==2)
            {
                _exportSteps.Add(new(_identity,m.Identity,m.Path,1,null));
                if(index==3){if(!_filteredKeys.SetEquals(["gDebug","gVal2String","gInherit"]))throw new InvalidOperationException("original_init_export_key_set");_fullExportCompleted=true;}
            }
            if(phase==3){if(_importRoutes[m]!=1)throw new InvalidOperationException("original_init_import_count");_importSteps.Add(new(_identity,m.Identity,m.Path,2,"gDebug"));if(index==3)_importsCompleted=true;}
            if(phase==4)
            {
                if(!_completionDates.ContainsKey(m)||!_completionUpdates.ContainsKey(m)||!_completionLogs.Contains(m))throw new InvalidOperationException("original_init_completion_prefix");
                _completionReceipts.Add(new(_identity,m.Identity,m.Path,3,_completionDates[m],_completionUpdates[m]));if(index==2)_firstThreeCompleted=true;
            }
            _originalSendCount++;return 1;
        }
        finally{_current=null;_exporting=false;_importing=false;_completing=false;_oldSysCompleting=false;}
    }
    public OriginalIsolateInitializationSnapshot InspectOriginalInitialization()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);if(!_originalInitializationQualified||_originalInitializing)throw new InvalidOperationException("original_init_not_qualified");
            GuardReceipts();ValidateExternalRoutes();int[] values=_center!.InspectOriginalCenter();
            return new(_identity,values[0],values[1],values[2],values[3]==1,Array.AsReadOnly(values[4..]),_registeredModules.ToArray());
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int OriginalModuleCallback(IntPtr context,int operation,IntPtr name,nuint nameLength,IntPtr view,nuint viewLength,IntPtr path,nuint pathLength,int priority,int talk,int begin,int end,out long result);
    private static class OriginalModuleNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_original_support",CallingConvention=CallingConvention.Cdecl)]internal static extern int Support(Vm vm,byte[] source,nuint length);
        [DllImport("business_lua",EntryPoint="isolate_init_original_call",CallingConvention=CallingConvention.Cdecl)]internal static extern int Call(Vm vm,int id,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,int phase,byte[] source,nuint length,IntPtr budget,OriginalModuleCallback callback,IntPtr context);
    }
}
