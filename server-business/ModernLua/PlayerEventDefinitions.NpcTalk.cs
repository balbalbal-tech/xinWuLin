using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class PlayerEventDefinitions
{
    private bool _npcTalkRunning,_npcTalkPrepared;
    private IntPtr _npcTalkToken;
    internal void RequireNpcTalkNative()
    {
        lock(_gate)
        {
            Guard();
            try{if(NpcTalkNative.Abi()!=1)throw new InvalidOperationException("npc_talk_native_abi");}
            catch(EntryPointNotFoundException e){throw new InvalidOperationException("npc_talk_native_abi_missing",e);}
        }
    }
    internal void PrepareNpcTalk(string directory)
    {
        lock(_gate)
        {
            RequireNpcTalkNative();
            if(!_originalInitializationCompleted||_npcTalkPrepared)throw new InvalidOperationException("npc_talk_prepare_stage");
            byte[] source=VerifiedOriginalNpcTalkEntry.Read(directory);
            Check(NpcTalkNative.Prepare(_handle,source,(nuint)source.Length));_npcTalkPrepared=true;
        }
    }
    internal void RequireNpcTalkAdmission()
    {
        lock(_gate)
        {
            Guard();if(!_npcTalkPrepared||!_originalInitializationCompleted)throw new InvalidOperationException("npc_talk_not_prepared");
            PlayerEventDefinition definition=Inspect().Single(x=>x.Name=="event_npc_talk");
            int[] fields=new int[7];Check(Native.Inspect(_handle,"event_npc_talk",fields));
            if(definition.FilterKeys!=2||definition.TeamEvent||definition.PlayerSwitchType!=0||
               (definition.PlayerSwitchIndex??0)>0||fields[4]!=0||InspectInitCounts()["event_npc_talk"]!=1)
                throw new NotSupportedException("npc_talk_registration_domain");
        }
    }
    internal NpcTalkExecutionResult ExecuteNpcTalk(NpcTalkPlayerLease player,NpcTalkTargetLease target,NpcTalkExecutionRoutes routes)
    {
        ArgumentNullException.ThrowIfNull(player);ArgumentNullException.ThrowIfNull(target);ArgumentNullException.ThrowIfNull(routes);
        lock(_gate)
        {
            RequireNpcTalkAdmission();
            player.ValidateLive();target.ValidateLive();
            int playerIndex=player.ReadPlayerIndex(),npcIndex=target.ReadNpcIndex();
            if(playerIndex<=0||playerIndex>=1800||npcIndex<=0)throw new InvalidOperationException("npc_talk_live_indices");
            Exception? failure=null;VerifiedNpcScriptIdentity? selected=null;
            NpcTalkCallback cb=(context,token,remaining,validator,op,a,b,c,p,pn,q,qn,t,tn,output,capacity,outn,values)=>
            {
                try
                {
                    if(context!=IntPtr.Zero||!_npcTalkRunning||token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero)
                        throw new InvalidOperationException("npc_talk_callback_owner");
                    if(_npcTalkToken==IntPtr.Zero)_npcTalkToken=token;
                    if(_npcTalkToken!=token)throw new InvalidOperationException("npc_talk_callback_token");
                    player.ValidateLive();target.ValidateLive();
                    if(player.ReadPlayerIndex()!=playerIndex||target.ReadNpcIndex()!=npcIndex)throw new InvalidOperationException("npc_talk_callback_identity");
                    long[] result=new long[3];byte[] bytes=[];
                    byte[] Read(IntPtr ptr,nuint length)
                    {if(length>16384||(length!=0&&ptr==IntPtr.Zero))throw new InvalidOperationException("npc_talk_callback_bytes");byte[] raw=new byte[checked((int)length)];if(raw.Length!=0)Marshal.Copy(ptr,raw,0,raw.Length);return raw;}
                    void TargetIndex(){if(a!=npcIndex)throw new InvalidOperationException("npc_talk_foreign_target");}
                    switch(op)
                    {
                        case 0: routes.PhaseChanged(token,remaining,(NpcTalkPhase)a,b,validator);break;
                        case 1: TargetIndex();bytes=target.ReadNameBytes().ToArray();break;
                        case 2: TargetIndex();var pos=target.ReadWorldPosition();result=[pos.MapId,pos.X,pos.Y];break;
                        case 3: result[0]=target.ResolveSubWorldIndex(a);break;
                        case 4: result[0]=target.ReadMapTemplate(a);break;
                        case 5: if(a is not (2913 or 3123)||b!=playerIndex)throw new NotSupportedException("npc_talk_task_read_domain");result[0]=player.ReadTask(a);break;
                        case 6: if(a!=3123||c!=11)throw new NotSupportedException("npc_talk_task_write_domain");player.WriteTask(a,b,c);break;
                        case 7: result[0]=player.ReadTeamSize();break;
                        case 8: TargetIndex();result[0]=routes.TriggerMission(Read(p,pn),Read(q,qn),a,Read(t,tn),token,remaining);break;
                        case 9: TargetIndex();selected=target.ReadScript();if(selected is null)result[0]=0;else{selected.ValidateLive();bytes=selected.PathBytes.ToArray();result[0]=1;}break;
                        case 10:
                            if(selected is null||!Read(p,pn).AsSpan().SequenceEqual(selected.PathBytes.Span))throw new InvalidOperationException("npc_talk_script_selection");
                            player.SetCurrentNpcScript(selected);break;
                        case 11: result[0]=routes.SendScript(Read(p,pn),Read(q,qn),token,remaining);break;
                        case 12: result[0]=routes.FireNewDayCheck(a,b,token,remaining);break;
                        default: throw new NotSupportedException("npc_talk_callback_operation");
                    }
                    player.ValidateLive();target.ValidateLive();
                    if((nuint)bytes.Length>capacity||bytes.AsSpan().IndexOf((byte)0)>=0)throw new InvalidOperationException("npc_talk_callback_output");
                    if(bytes.Length!=0)Marshal.Copy(bytes,0,output,bytes.Length);
                    Marshal.WriteInt64(outn,bytes.Length);Marshal.Copy(result,0,values,3);return 0;
                }
                catch(Exception e){failure??=e;return 1;}
            };
            _npcTalkRunning=true;
            try
            {
                int status=NpcTalkNative.Execute(_handle,playerIndex,player.ReadPlayerIdSigned(),player.ReadSubWorldIndex(),npcIndex,cb,IntPtr.Zero);
                return new(status,failure);
            }
            finally{_npcTalkRunning=false;_npcTalkToken=IntPtr.Zero;GC.KeepAlive(cb);}
        }
    }
    private void RequireNpcTalkToken(IntPtr token)
    {if(!Monitor.IsEntered(_gate)||_disposed||!_npcTalkRunning||token==IntPtr.Zero||token!=_npcTalkToken)throw new InvalidOperationException("npc_talk_nested_token");}
    internal int EnterNpcTalkNewDayCheck(IntPtr token,int today,int oldDate)
    {
        lock(_gate)
        {
            RequireNpcTalkToken(token);int[] fields=new int[5];Check(NpcTalkNative.NewDayGate(_handle,token,fields));
            if(!_registrations.TryGetValue("event_player_new_day_check",out var registered)||fields[0]!=registered.Id||
               fields[1]!=0||fields[2]!=4||fields[3]!=0||fields[4]!=4||registered.CurrentWatchCount!=4||(registered.SwitchIndex??0)>0)
                throw new NotSupportedException("npc_talk_newday_actual_dispatch_domain");
            // D6DA36: actual positive count, switch-index <=0 early -1; no
            // Player switch-vector read. Caller records D6EC60(0) after return.
            return NpcTalkNative.NewDay(_handle,token,today,oldDate);
        }
    }
    internal void EnterNpcTalkModule(IntPtr token,int moduleId,IntPtr moduleOwner)
    {lock(_gate){RequireNpcTalkToken(token);if(NpcTalkNative.Module(_handle,token,moduleId,moduleOwner)!=0)throw new InvalidOperationException("npc_talk_module_enter");}}
    internal void LeaveNpcTalkModule(IntPtr token)
    {lock(_gate){RequireNpcTalkToken(token);if(NpcTalkNative.Module(_handle,token,0,IntPtr.Zero)!=0)throw new InvalidOperationException("npc_talk_module_leave");}}
    internal void EnterNpcTalkTarget(IntPtr token,int moduleId,IntPtr loaderOwner)
    {lock(_gate){RequireNpcTalkToken(token);if(NpcTalkNative.Target(_handle,token,moduleId,loaderOwner)!=0)throw new InvalidOperationException("npc_talk_target_enter");}}
    internal void LeaveNpcTalkTarget(IntPtr token)
    {lock(_gate){RequireNpcTalkToken(token);if(NpcTalkNative.Target(_handle,token,0,IntPtr.Zero)!=0)throw new InvalidOperationException("npc_talk_target_leave");}}
    internal int ReadNpcTalkTaskChangeWatchCount(IntPtr token)
    {lock(_gate){RequireNpcTalkToken(token);Check(NpcTalkNative.TaskCount(_handle,token,out int id,out int count));
        if(!_registrations.TryGetValue("event_player_taskvalue_change",out var actual)||actual.Id!=id||actual.CurrentWatchCount!=count)
            throw new InvalidOperationException("npc_talk_taskchange_definition_identity");return count;}}
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int NpcTalkCallback(IntPtr context,IntPtr token,IntPtr remaining,IntPtr validator,int op,int a,int b,int c,IntPtr p,nuint pn,IntPtr q,nuint qn,IntPtr t,nuint tn,IntPtr output,nuint capacity,IntPtr outn,IntPtr values);
    private static class NpcTalkNative
    {
        const string Lib="business_lua";
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_abi",CallingConvention=CallingConvention.Cdecl)]internal static extern int Abi();
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_prepare",CallingConvention=CallingConvention.Cdecl)]internal static extern int Prepare(Handle r,byte[] source,nuint length);
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_execute",CallingConvention=CallingConvention.Cdecl)]internal static extern int Execute(Handle r,int player,int playerId,int world,int npc,NpcTalkCallback callback,IntPtr context);
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_newday_gate",CallingConvention=CallingConvention.Cdecl)]internal static extern int NewDayGate(Handle r,IntPtr token,[Out] int[] fields5);
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_new_day",CallingConvention=CallingConvention.Cdecl)]internal static extern int NewDay(Handle r,IntPtr token,int today,int oldDate);
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_module",CallingConvention=CallingConvention.Cdecl)]internal static extern int Module(Handle r,IntPtr token,int moduleId,IntPtr moduleOwner);
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_target",CallingConvention=CallingConvention.Cdecl)]internal static extern int Target(Handle r,IntPtr token,int moduleId,IntPtr loaderOwner);
        [DllImport(Lib,EntryPoint="event_lua_npc_talk_task_count",CallingConvention=CallingConvention.Cdecl)]internal static extern int TaskCount(Handle r,IntPtr token,out int id,out int count);
    }
}
