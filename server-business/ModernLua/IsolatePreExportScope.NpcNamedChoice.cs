using System.Runtime.InteropServices;
using System.Runtime.ExceptionServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    internal static int OriginalNpcCallbackId(ReadOnlySpan<byte> name)
    {
        if(name.SequenceEqual("exit_dialog"u8))return 1;
        if(name.SequenceEqual("Info"u8))return 2;
        if(name.SequenceEqual("lifeskill_Info"u8))return 3;
        if(name.SequenceEqual("LearnNo"u8))return 4;
        if(name.SequenceEqual("luaLearnLifeSkill"u8))return 5;
        return 0;
    }
    internal NpcTalkPlayerLease RequireNpcTalkOutputPlayer(int player)
    {
        if(!Monitor.IsEntered(_gate)||_npcTalkBorrow is not {Active:true} borrow||
            borrow.Phase is not (NpcTalkPhase.TargetMain or NpcTalkPhase.NamedChoice))
            throw new InvalidOperationException("npc_talk_output_phase");
        return RequireNpcTalkPlayer(player,borrow.Phase,0);
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcNamedChoiceValidator(IntPtr loader,IntPtr token,int module,int player,int phase);

    // NEW finite continuation admission. The issued-record consumption and source
    // callback selection happen in the real Player owner before this invocation.
    internal void ExecuteOriginalNpcNamed(NpcTalkPlayerLease player,NpcTalkTargetLease target,
        VerifiedNpcScriptIdentity script,ReadOnlyMemory<byte> callback)
    {
        lock(_gate)
        {
            RequireNpcTalkIdle();
            int callbackId=OriginalNpcCallbackId(callback.Span);
            if(!_npcTalkPrepared||callbackId==0)
                throw new NotSupportedException("npc_named_choice_callback_domain");
            player.ValidateLive();target.ValidateLive();script.ValidateLive();
            int playerIndex=player.ReadPlayerIndex(),playerId=player.ReadPlayerIdSigned(),world=player.ReadSubWorldIndex();
            int module=script.NativeModuleId;IntPtr loader=script.NativeLoaderHandle;
            var borrow=new NpcTalkBorrow(player,target){Active=true,Phase=NpcTalkPhase.NamedChoice,ModuleId=0};
            IntPtr remaining=Marshal.AllocHGlobal(sizeof(int));
            GCHandle tokenHandle;
            try{tokenHandle=GCHandle.Alloc(borrow);}
            catch{Marshal.FreeHGlobal(remaining);throw;}
            // NEW bounded invocation budget, shared by every instruction in this
            // one real named callback. It is not a recovered GS constant.
            Marshal.WriteInt32(remaining,100000);
            borrow.Token=GCHandle.ToIntPtr(tokenHandle);borrow.Remaining=remaining;
            Exception? failure=null;bool ordinary=false;
            NpcNamedChoiceValidator validate=(actualLoader,token,actualModule,actualPlayer,phase)=>
            {
                try
                {
                    if(!Monitor.IsEntered(_gate)||_disposed||!ReferenceEquals(_npcTalkBorrow,borrow)||!borrow.Active||
                        actualLoader!=loader||token!=borrow.Token||actualModule!=module||actualPlayer!=playerIndex||
                        phase!=(int)NpcTalkPhase.NamedChoice)
                        throw new InvalidOperationException("npc_named_choice_native_owner");
                    _=RequireNpcTalkPlayer(playerIndex,NpcTalkPhase.NamedChoice,0);
                    return 0;
                }
                catch(Exception error){failure??=error;return 1;}
            };
            borrow.Validator=Marshal.GetFunctionPointerForDelegate(validate);
            NpcTalkScriptBorrow? invocation=null;
            try
            {
                invocation=player.BorrowCurrentScript(script.ScriptId);
                _npcTalkBorrow=borrow;
                var result=script.ExecuteNamedCallbackBorrowed(callbackId,playerIndex,playerId,world,borrow.Token,
                    remaining,borrow.Validator,()=>{player.ValidateLive();target.ValidateLive();},
                    player.ReadLevel,player.IssueSay,player.IssueTalk);
                ordinary=result.ReturnedNormally;
                failure??=result.ValidationFailure;
                if(!result.Succeeded||!result.Entered)
                    failure??=new InvalidOperationException("npc_named_choice_lua_failure: "+result.OrdinaryError);
            }
            catch(Exception error){failure??=error;}
            finally
            {
                if(invocation is not null)
                {
                    if(ordinary)
                    {try{invocation.RestoreAfterOrdinaryReturn();}catch(Exception error){failure=new InvalidOperationException("npc_talk_script_restore_failed",error);}}
                    else failure=new InvalidOperationException("npc_talk_native_return_unverified_player_must_retire",failure);
                }
                borrow.Active=false;_npcTalkBorrow=null;
                GC.KeepAlive(validate);Marshal.FreeHGlobal(remaining);tokenHandle.Free();
            }
            if(failure is not null){Dispose();ExceptionDispatchInfo.Capture(failure).Throw();}
            RequireNpcTalkIdle();
        }
    }
}
