using System.Text;
namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    private bool _npcTalkPrepared;
    internal void RequireOriginalNpcTalkPrepared()
    {
        lock(_gate)
        {
            RequireNpcTalkIdle();
            if(!_npcTalkPrepared)throw new InvalidOperationException("npc_talk_not_prepared");
            _center!.RequireNpcTalkAdmission();
        }
    }
    internal void PrepareOriginalNpcTalk(string directory)
    {
        lock(_gate)
        {
            RequireNpcTalkIdle();
            if(_npcTalkPrepared)throw new InvalidOperationException("npc_talk_prepare_repeated");
            BindNpcTalkRootIdentity(directory);
            _center!.RequireNpcTalkNative();
            try
            {
                PrepareNpcTalkModules(directory);
                // Reuse the existing verified full fire/trigger/serializer setup.
                // This loads definitions only; it does not emit a five-hour event.
                if(!_diagnosticPrepared)
                {
                    _diagnosticRoute=OnDiagnostic;_diagnosticShow=OnDiagnosticShow;
                    _center.PrepareFiveHourDiagnostic(directory,_diagnosticRoute);_diagnosticPrepared=true;
                }
                _center.PrepareNpcTalk(directory);
                _npcTalkPrepared=true;
            }
            catch{Dispose();throw;}
        }
    }
    internal void DispatchNpcTalk(NpcTalkPlayerLease player,NpcTalkTargetLease target,
        Func<byte[],byte[],int,byte[],long> mission)
    {
        ArgumentNullException.ThrowIfNull(player);ArgumentNullException.ThrowIfNull(target);ArgumentNullException.ThrowIfNull(mission);
        lock(_gate)
        {
            RequireNpcTalkIdle();
            if(!_npcTalkPrepared||_npcTalkRootIdentity is not {} root||root.Scope!=_identity||!ReferenceEquals(root.Center,_center))
                throw new InvalidOperationException("npc_talk_root_not_prepared");
            player.ValidateLive();target.ValidateLive();
            _center!.RequireNpcTalkAdmission();
            // D6F71A's actual restriction predicates precede current-script write.
            // Only their unreached global-list branches are outside this domain.
            if(player.ReadRestrictionStateFlag()!=0&&player.ReadRestrictionElapsed()>10800u)
                throw new NotSupportedException("npc_talk_restriction_list_owner_unavailable");
            if(player.ReadRestrictionStateFlag()!=0&&player.ReadRestrictionElapsed()>18000u)
                throw new NotSupportedException("npc_talk_restriction_list_owner_unavailable");
            var borrow=new NpcTalkBorrow(player,target){Active=true};
            NpcTalkScriptBorrow script=player.BorrowCurrentScript(root.ScriptId);
            _npcTalkBorrow=borrow;
            Exception? failure=null;bool ordinaryReturn=false;
            try
            {
                var result=_center.ExecuteNpcTalk(player,target,new(OnNpcTalkPhaseChanged,
                    SendNpcTalkScript,
                    (today,oldDate,token,remaining)=>
                    {
                        RequireNpcTalkCallback(token,remaining,NpcTalkPhase.CenterDate);
                        int status=_center.EnterNpcTalkNewDayCheck(token,today,oldDate);
                        _statistics.Record(0); // Original D6DA36 ordinary return, including Lua status failure.
                        if(status!=0)throw new InvalidOperationException("npc_talk_newday_check_lua_failure: "+status); // NEW mandatory prefix policy.
                        return status;
                    },
                    (name,npcName,index,text,token,remaining)=>
                    {
                        RequireNpcTalkCallback(token,remaining,NpcTalkPhase.Mission);
                        return mission(name,npcName,index,text);
                    }));
                ordinaryReturn=true;
                failure=result.MandatoryFailure??borrow.Failure;
                if(failure is null&&result.NativeStatus!=0)
                    failure=new InvalidOperationException("npc_talk_original_lua_failure: "+result.NativeStatus);
                _statistics.Record(0);
            }
            catch(Exception error){failure=error;}
            finally
            {
                // A returned protected invocation (including Lua error) has already
                // restored the native stack. Restore actual P875 before retirement.
                if(ordinaryReturn)
                {
                    try{script.RestoreAfterOrdinaryReturn();}
                    catch(Exception restore){failure=new AggregateException("npc_talk_script_restore_failed",failure is null?[restore]:[failure,restore]);}
                }
                else failure=new InvalidOperationException("npc_talk_native_return_unverified_player_must_retire",failure);
                borrow.Active=false;_npcTalkBorrow=null;_current=null;
            }
            if(failure is not null)
            {
                // NEW mandatory execution policy. Actual task/path side effects
                // already produced by source are not rolled back.
                Dispose();System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
            }
            RequireNpcTalkIdle();
        }
    }
    private void RequireNpcTalkCallback(IntPtr token,IntPtr remaining,NpcTalkPhase phase)
    {
        if(_npcTalkBorrow is not {Active:true} borrow||borrow.Token!=token||borrow.Remaining!=remaining)
            throw new InvalidOperationException("npc_talk_callback_token_changed");
        _=RequireNpcTalkPlayer(borrow.Player.ReadPlayerIndex(),phase,0);
    }
    private long SendNpcTalkScript(byte[] path,byte[] code,IntPtr token,IntPtr remaining)
    {
        var borrow=_npcTalkBorrow??throw new InvalidOperationException("npc_talk_send_without_borrow");
        if(borrow.Phase==NpcTalkPhase.CenterDate)
        {
            RequireNpcTalkCallback(token,remaining,NpcTalkPhase.CenterDate);
            Module module=_modules.SingleOrDefault(m=>path.AsSpan().SequenceEqual(Encoding.ASCII.GetBytes(m.Path)))
                ??throw new NotSupportedException("npc_talk_newday_module_path");
            if(!code.AsSpan().StartsWith("__event_on_player_new_day_check_tsk_mgr__("u8)||code.AsSpan().IndexOf((byte)0)>=0)
                throw new NotSupportedException("npc_talk_newday_module_code");
            return RunNpcTalkModule(module,code,borrow);
        }
        RequireNpcTalkCallback(token,remaining,NpcTalkPhase.TargetMain);
        VerifiedNpcScriptIdentity script=borrow.Target.ReadScript()??throw new InvalidOperationException("npc_talk_script_missing");
        script.ValidateLive();
        if(!path.AsSpan().SequenceEqual(script.PathBytes.Span)||!code.AsSpan().SequenceEqual("main()"u8))
            throw new NotSupportedException("npc_talk_target_main_code");
        _center!.EnterNpcTalkTarget(token,script.NativeModuleId,script.NativeLoaderHandle);
        try
        {
            var result=script.ExecuteMainWithSayBorrowed(borrow.Player.ReadPlayerIndex(),borrow.Player.ReadSubWorldIndex(),
                token,remaining,borrow.Validator,()=>RequireNpcTalkCallback(token,remaining,NpcTalkPhase.TargetMain),
                borrow.Player.ReadWorldPosition,borrow.Player.ReadTargetNameBytes,borrow.Player.ReadSubSystemOpen,borrow.Player.ReadLifeSkillLevel,borrow.Player.IssueSay);
            if(result.MainEntered&&result.UnsupportedWorldPosition)
                throw new NotSupportedException("npc_talk_target_reader_unavailable: "+result.OrdinaryError);
            if(!result.Succeeded)throw new InvalidOperationException("npc_talk_target_main_execution_failed: "+result.OrdinaryError);
            return 1;
        }
        finally{_center.LeaveNpcTalkTarget(token);}
    }
    internal void DispatchTaskValueChangeFromNpcTalk(NpcTalkPlayerLease player,int key,int oldValue,int requested)
    {
        lock(_gate)
        {
            if(_npcTalkBorrow is not {Active:true} borrow||!ReferenceEquals(borrow.Player,player)||key!=3123)
                throw new InvalidOperationException("npc_talk_task_change_lease");
            _=RequireNpcTalkPlayer(player.ReadPlayerIndex(),NpcTalkPhase.CenterBitWrite,0);
            // Exact typed native query validates actual name/id/registry while
            // center is active. No recursive Inspect or positive-Player Fire.
            if(_center!.ReadNpcTalkTaskChangeWatchCount(borrow.Token)!=0)
                throw new NotSupportedException("npc_talk_task_change_positive_watch");
            _statistics.Record(1);
        }
    }
}
