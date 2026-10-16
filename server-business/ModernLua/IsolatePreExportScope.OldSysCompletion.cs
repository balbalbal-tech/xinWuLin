using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    private sealed record OldSysWatch(string Event,string Path,string Function,int[] Parameters);
    private static readonly OldSysWatch[] OldSysWatches=
    [
        new("event_player_login",VerifiedOldSysRegistrationEntry.ModulePath,"_batch_watch_list_handler_1",[1]),
        new("event_player_enter_map",VerifiedOldSysRegistrationEntry.ModulePath,"_batch_watch_list_handler_2",[8899,1]),
        new("event_player_leave_map",VerifiedOldSysRegistrationEntry.ModulePath,"_batch_watch_list_handler_2",[8899,2]),
        new("event_server_start",@"\script\global\autoexec.lua","handle_event",[]),
        new("event_player_login",@"\script\global\playerloginin.lua","handle_event",[]),
        new("event_player_logout",@"\script\global\playerlogout.lua","handle_event",[]),
        new("event_player_start_offline_live",@"\script\global\offlinelive.lua","handle_event",[]),
        new("event_player_death",@"\script\global\player_death_punish.lua","handle_event",[-1]),
        new("event_server_start",@"\script\missions\yp\vn\server_start.lua","on_server_start",[]),
        new("event_player_login",@"\script\missions\yp\vn\player_login.lua","on_player_login",[]),
        new("event_player_logout",@"\script\missions\yp\vn\player_login.lua","on_player_logout",[]),
        new("event_weekly_clear",@"\script\equip_shop\equip_shop.lua","on_weekly_clear",[])
    ];
    private New_IsolateExternalVmTargets? _externalTargets;
    private readonly List<FixedLuaFunctionReference> _externalRoutes=[];
    private int _oldSysWatchCount;
    private bool _oldSysCompleting,_oldSysCompleted;

    // Adopts the complete real target owner after Bind succeeds. Registration
    // is incremental in the original center; failure retires this entire owner.
    // This constructs routes only and does not invoke any business handler.
    public void CompleteOldSysModule(New_IsolateExternalVmTargets targets)
    {
        ArgumentNullException.ThrowIfNull(targets);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(!_firstThreeCompleted||_completionReceipts.Count!=3||!_importsCompleted||_importSteps.Count!=4||
                _phase3Host==null||_phaseFaulted||_completing||_oldSysCompleted||_externalTargets!=null)
                throw new InvalidOperationException("oldsys_completion_prerequisites");
            targets.Bind(_identity);_externalTargets=targets;
            Module m=_modules.Single(x=>x.Id==4);
            _completing=true;_oldSysCompleting=true;_current=m;
            try
            {
                CompletionCallback callback=(IntPtr context,int op,IntPtr a,nuint an,IntPtr b,nuint bn,IntPtr c,nuint cn,int count,int p0,int p1,out long result)=>OnCompletion(m,context,op,a,an,b,bn,c,cn,count,p0,p1,out result);
                _completionCallbacks.Add(m,callback);
                try{Check(m,OldSysNative.Callback(m.Handle,callback,IntPtr.Zero));}
                catch(EntryPointNotFoundException ex){throw new NotSupportedException("oldsys_completion_native_rebuild_required",ex);}
                Check(m,StepNative.Step(m.Handle,3));
                Check(m,StepNative.Inspect(m.Handle,out int step,out int imports));
                if(step!=3||imports!=1||_oldSysWatchCount!=12||_externalRoutes.Count!=9||
                    !_completionDates.ContainsKey(m)||!_completionUpdates.ContainsKey(m)||!_completionLogs.Contains(m))
                    throw new InvalidOperationException("oldsys_completion_receipt");
                ValidateExternalRoutes();
                _completionReceipts.Add(new(_identity,m.Identity,m.Path,3,_completionDates[m],_completionUpdates[m]));
                _oldSysCompleted=true;
            }
            catch
            {
                _phaseFaulted=true;_completing=false;_oldSysCompleting=false;_current=null;
                Dispose();throw;
            }
            finally{_completing=false;_oldSysCompleting=false;_current=null;GC.KeepAlive(_completionCallbacks);}
        }
    }
    private FixedLuaFunctionReference? ValidateOldSysWatch(string name,string path,string function,int[] parameters)
    {
        if(!_oldSysCompleting||_externalTargets==null||_oldSysWatchCount>=OldSysWatches.Length)
            throw new InvalidOperationException("oldsys_watch_phase");
        OldSysWatch expected=OldSysWatches[_oldSysWatchCount];
        if(name!=expected.Event||path!=expected.Path||function!=expected.Function||!parameters.SequenceEqual(expected.Parameters))
            throw new InvalidOperationException("oldsys_watch_order");
        return _oldSysWatchCount<3?null:_externalTargets.Require(_identity,path,function);
    }
    private void ValidateExternalRoutes()
    {
        if(_externalTargets==null||_externalRoutes.Count!=9)throw new InvalidOperationException("oldsys_external_owner");
        for(int i=0;i<9;i++)
        {
            OldSysWatch expected=OldSysWatches[i+3];
            if(!ReferenceEquals(_externalRoutes[i],_externalTargets.Require(_identity,expected.Path,expected.Function)))
                throw new InvalidOperationException("oldsys_external_function_identity");
        }
    }
    private static class OldSysNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_oldsys_phase3_callback",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Callback(Vm vm,CompletionCallback callback,IntPtr context);
    }
}
