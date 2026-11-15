using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinaryEarlyGasState? _earlyGasState;
 private EarlyGasPresentation? _earlyGasView;
 private long _earlyGasEpoch,_earlyGasViewRevision;
 private (uint Character,int Generation,string Movement,int Map)? _earlyGasScope;
 private GameConnection? _earlyGasTransport;
 private bool _earlyGasShownRead,_earlyGasShownFresh;
 private sealed record EarlyGasIntent(uint Character,int Generation,OrdinaryEarlyGasRecoverRequest Request);
 private sealed record EarlyGasBarrier(GameConnection Transport,long Connection,long Authentication,uint Character,int Generation,string Movement,int Map,long Player,long Actor);
 private EarlyGasBarrier? _earlyGasBarrier;
 private EarlyGasIntent? _earlyGasUnknown;
 private sealed class EarlyGasPending
 {
  internal required string Id;internal required ushort Op;internal required Versioned Request;
  internal required uint Character;internal required int Generation;internal required long Epoch,Connection,Authentication;
  internal required string Movement;internal required int Map;internal required GameConnection Transport;internal required Pending Registration;
  internal required ulong SentAt;internal EarlyGasIntent? Intent;internal bool Sent;
 }
 private EarlyGasPending? _earlyGasPending;
 private bool EarlyGasOwner=>LegacyGameplayEnabled&&OrdinaryCombatOwner&&!_combatTestMode&&_connection.Connected&&_adventureMovement is{GsMap:100 or 204};
 private bool EarlyGasReadReady=>EarlyGasOwner&&!TravelGeometrySuppressed&&!PathConnectionFaulted&&_travelState is{Phase:"ready" or "disabled"} t&&_adventureMovement is{} m&&FactionTravelEnvelope.Matches(t,m)&&(!t.Enabled||_adventure.ReadyFor(m,_authenticationGeneration,t.MapEpoch));
 private bool EarlyGasStateOwner(OrdinaryEarlyGasState s)=>s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&s.MovementSession==_adventureMovement?.Session&&s.GsMap==_adventureMovement?.GsMap;
 private bool EarlyGasFresh=>EarlyGasReadReady&&_earlyGasState is{Saved:true} s&&EarlyGasStateOwner(s)&&_pendingAdventureMovement is null&&_pendingActiveSkill is null&&_pendingOrdinaryCombat is null&&_adventureMovement is{Moving:false,Saved:true} m&&s.PositionRevision==m.PositionRevision&&s.PlayerRevision==_cachedBusinessState?.Adventure?.Revision&&s.ActorRevision==_cachedBusinessState.Revision;
 private bool EarlyGasUnknownHere=>_earlyGasUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private bool OrdinaryEarlyGasActionBlocked
 {
  get
  {
   if(!EarlyGasOwner)return false;
   if(EarlyGasUnknownHere||_earlyGasPending is{Sent:true,Intent:not null})return true;
   if(_earlyGasBarrier is not{} b||!ReferenceEquals(b.Transport,_connection)||b.Connection!=_connectionGeneration||b.Authentication!=_authenticationGeneration||b.Character!=_selected||b.Generation!=_cachedBusinessState?.Generation||b.Movement!=_adventureMovement?.Session||b.Map!=_adventureMovement?.GsMap)return false;
   var a=_cachedBusinessState;var m=_adventureMovement;var w=_adventureWorld;
   return !(a?.Adventure is{} player&&a.Revision>=b.Actor&&player.Revision>=b.Player&&m is{Saved:true}&&m.PositionRevision>=b.Player&&w is{Saved:true}&&w.CharacterId==b.Character&&w.CharacterGeneration==b.Generation&&w.Self.Revision>=b.Player&&w.Movement is{} wm&&wm.Session==b.Movement&&wm.CharacterId==b.Character&&wm.CharacterGeneration==b.Generation&&AdventureMapProfiles.Same(wm,m)&&wm.PositionRevision==m.PositionRevision&&wm.Position==m.Position);
  }
 }
 private void InitializeOrdinaryEarlyGas()
 {
  _ui.OrdinaryEarlyGasReadRequested+=v=>{if(ReferenceEquals(v,_earlyGasView))ReadOrdinaryEarlyGas();};
  _ui.OrdinaryEarlyGasRecoverRequested+=RecoverOrdinaryEarlyGas;
  _ui.OrdinaryEarlyGasCheckRequested+=v=>{if(ReferenceEquals(v,_earlyGasView))CheckOrdinaryEarlyGas();};
 }
 private void RemoveEarlyGasRegistration(EarlyGasPending p){if(_pending.TryGetValue(p.Id,out var row)&&ReferenceEquals(row,p.Registration))_pending.Remove(p.Id);}
 private void RetireOrdinaryEarlyGas()
 {
  if(_earlyGasPending is{} p){RemoveEarlyGasRegistration(p);if(p.Sent&&p.Intent is not null)_earlyGasUnknown=p.Intent;}
  ++_earlyGasEpoch;_earlyGasPending=null;_earlyGasState=null;_earlyGasView=null;_earlyGasScope=null;_ui?.ResetOrdinaryEarlyGas();
 }
 private void PublishOrdinaryEarlyGas(string notice)
 {
  if(!EarlyGasOwner||_cachedBusinessState is not{} a||_adventureMovement is not{} m)return;
  bool busy=_earlyGasPending is not null;_earlyGasShownRead=EarlyGasReadReady;_earlyGasShownFresh=EarlyGasFresh;
  var s=_earlyGasState;bool unknown=_earlyGasUnknown is not null;
  if(unknown)notice=(EarlyGasUnknownHere?"原恢复结果未确认，请显式核对；不会重发。":"另一角色有未确认恢复，请回原角色核对。")+"\n"+notice;
  string text=s is null?"尚未读取已确认资格。":$"上次确认：气{s.Gas}/{s.MaxGas}，{(s.Used?"唯一机会已使用":"尚未使用")}，修订{s.PlayerRevision}。\n上次资格说明：{EarlyGasNotice(s.Code)}";
  var view=new EarlyGasPresentation(_selected,a.Generation,m.Session,m.GsMap,++_earlyGasViewRevision,busy,EarlyGasUnknownHere,EarlyGasReadReady&&!busy&&!EarlyGasUnknownHere,EarlyGasFresh&&!busy&&!unknown&&s?.CanRecover==true&&!OrdinaryLethalActionBlocked,EarlyGasReadReady&&!busy&&EarlyGasUnknownHere,text+"\n"+notice);
  _earlyGasView=view;_ui.ShowOrdinaryEarlyGas(view);
 }
 private void ReadOrdinaryEarlyGas()
 {
  if(!EarlyGasReadReady||_earlyGasPending is not null||EarlyGasUnknownHere)return;
  SendOrdinaryEarlyGas(OrdinaryEarlyGasOp.Read,new OrdinaryEarlyGasReadRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=_cachedBusinessState!.Generation,MovementSession=_adventureMovement!.Session},null);
 }
 private void RecoverOrdinaryEarlyGas(EarlyGasPresentation view)
 {
  if(!ReferenceEquals(view,_earlyGasView))return;
  if(!EarlyGasFresh||!view.CanRecover||_earlyGasUnknown is not null||_earlyGasPending is not null||OrdinaryLethalActionBlocked||_earlyGasState is not{CanRecover:true,Command:{} command} s)return;
  var request=new OrdinaryEarlyGasRecoverRequest{RequestId=Guid.NewGuid().ToString("N"),AdmissionToken=s.AdmissionToken,Command=command};
  SendOrdinaryEarlyGas(OrdinaryEarlyGasOp.Recover,request,new(_selected,s.Generation,request));
 }
 private void CheckOrdinaryEarlyGas()
 {
  if(!EarlyGasReadReady||_earlyGasPending is not null||!EarlyGasUnknownHere||_earlyGasUnknown is not{} old)return;
  SendOrdinaryEarlyGas(OrdinaryEarlyGasOp.Check,new OrdinaryEarlyGasCheckRequest{RequestId=Guid.NewGuid().ToString("N"),OriginalRequestId=old.Request.RequestId,AdmissionToken=old.Request.AdmissionToken,Command=old.Request.Command},old);
 }
 private bool EarlyGasCurrent(EarlyGasPending p)=>ReferenceEquals(_connection,p.Transport)&&p.Transport.Connected&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_earlyGasEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.Movement==_adventureMovement?.Session&&p.Map==_adventureMovement?.GsMap;
 private bool EarlyGasRegistered(EarlyGasPending p)=>Match(p.Id,p.Op,out var row)&&ReferenceEquals(row,p.Registration);
 private void SendOrdinaryEarlyGas(ushort op,Versioned request,EarlyGasIntent? intent)
 {
  if(!EarlyGasReadReady||_earlyGasPending is not null||_pending.Count>=32||op==OrdinaryEarlyGasOp.Recover&&(!EarlyGasFresh||_earlyGasUnknown is not null||OrdinaryLethalActionBlocked))return;
  if(FrameCodec.EncodeJson(op,request).Length-4>OrdinaryEarlyGasContract.RequestBytes){PublishOrdinaryEarlyGas("请求超出边界，未发送。");return;}
  var movement=_adventureMovement;var actor=_cachedBusinessState;var state=_earlyGasState;
  var p=new EarlyGasPending{Id=request.RequestId,Op=op,Request=request,Character=_selected,Generation=actor!.Generation,Epoch=_earlyGasEpoch,Connection=_connectionGeneration,Authentication=_authenticationGeneration,Transport=_connection,Movement=movement!.Session,Map=movement.GsMap,Registration=new(op,_connectionGeneration,_authenticationGeneration,_selected),SentAt=Time.GetTicksMsec(),Intent=intent};
  _earlyGasPending=p;_pending.Add(p.Id,p.Registration);PublishOrdinaryEarlyGas(op==OrdinaryEarlyGasOp.Check?"只读核对原请求，不重发恢复。":"等待服务器确认。");
  if(!ReferenceEquals(_earlyGasPending,p))return;
  if(!EarlyGasCurrent(p)||!EarlyGasRegistered(p)||!EarlyGasReadReady||!ReferenceEquals(state,_earlyGasState)||op==OrdinaryEarlyGasOp.Recover&&(!ReferenceEquals(movement,_adventureMovement)||!ReferenceEquals(actor,_cachedBusinessState)||!EarlyGasFresh||OrdinaryLethalActionBlocked))
  {RemoveEarlyGasRegistration(p);_earlyGasPending=null;if(EarlyGasCurrent(p))PublishOrdinaryEarlyGas("确认期间状态变化，未发送，请重新读取。");return;}
  p.Sent=true;_=ObserveEarlyGasSend(p.Transport.SendAsync(op,request));
 }
 private static async System.Threading.Tasks.Task ObserveEarlyGasSend(System.Threading.Tasks.Task task){try{await task.ConfigureAwait(false);}catch(Exception){/* Main-thread timeout/retirement retains intent. */}}
 private void UnknownOrdinaryEarlyGas(EarlyGasPending p)
 {
  if(!ReferenceEquals(_earlyGasPending,p))return;
  RemoveEarlyGasRegistration(p);_earlyGasPending=null;if(p.Sent&&p.Intent is not null)_earlyGasUnknown=p.Intent;_earlyGasState=null;
  PublishOrdinaryEarlyGas(p.Intent is null?"读取未确认，可显式重新读取。":"结果未确认；只能核对原请求，移动或收起不代表取消。");
 }
 private bool HandleOrdinaryEarlyGas(Packet packet)
 {
  if(_earlyGasPending is not{} p||!EarlyGasCurrent(p)||!EarlyGasRegistered(p))return packet.Opcode==OrdinaryEarlyGasOp.Reply;
  if(packet.Opcode==Op.Result&&TryDecodeWantedLifecycleAction(packet,out var failure)&&!failure.Success&&failure.RequestId==p.Id&&failure.RequestOpcode==p.Op)
  {
   if(failure.Error is "authentication_required" or "session_expired_or_revoked"){HandleAction(failure);return true;}
   UnknownOrdinaryEarlyGas(p);return true;
  }
  if(packet.Opcode!=OrdinaryEarlyGasOp.Reply)return false;
  if(!OrdinaryEarlyGasEnvelope.TryReply(packet,out var r)||r.RequestId!=p.Id||r.RequestOp!=p.Op)return true;
  if(r.State is{} s&&(!EarlyGasStateOwner(s)||!OrdinaryEarlyGasEnvelope.Follows(s,_earlyGasState)))return true;
  if(p.Intent is{} original)
  {
   if(r.Outcome is not("committed" or "not_committed")||!r.Saved){UnknownOrdinaryEarlyGas(p);return true;}
   var ack=r.Acknowledgement;if(ack is null||ack.OriginalRequestId!=original.Request.RequestId||ack.OriginalOp!=OrdinaryEarlyGasOp.Recover||ack.AdmissionToken!=original.Request.AdmissionToken||ack.Command!=original.Request.Command)return true;
   if(r.Outcome=="committed")
   {
    if(r.State is not{Used:true} after||after.PlayerRevision<=ack.Command.ExpectedPlayerRevision||after.ActorRevision<=ack.Command.ExpectedActorRevision||after.CombatRevision<=ack.Command.ExpectedCombatRevision)return true;
    _earlyGasBarrier=new(_connection,_connectionGeneration,_authenticationGeneration,after.CharacterId,after.Generation,after.MovementSession,after.GsMap,after.PlayerRevision,after.ActorRevision);
   }
   if(p.Op==OrdinaryEarlyGasOp.Check&&ReferenceEquals(_earlyGasUnknown,original))_earlyGasUnknown=null;
  }
  RemoveEarlyGasRegistration(p);_earlyGasPending=null;_earlyGasState=r.State;
  PublishOrdinaryEarlyGas(r.Outcome=="committed"?"恢复收据已确认；须等待权威人物与世界同步，不重置施放次数。":r.Outcome=="not_committed"?"原请求确认未执行；如需恢复，请另行读取资格。":EarlyGasNotice(r.Code));
  return true;
 }
 private static string EarlyGasNotice(string code)=>code switch
 {
  ""=>"资格已读取；是否可以恢复以当前服务器确认按钮为准。",
  "early_gas_level_one_required"=>"此NEW机会仅在罗汉拳1级、尚未升级时可用；历史结果仍可核对。",
  "early_gas_already_used"=>"一生一次的早期调息已使用，不会再次恢复。",
  "early_gas_not_empty"=>"当前气不为0，不能使用这次恢复。",
  "early_gas_cast_capacity"=>"已达到32次总施放上限；调息不重置次数。",
  "early_gas_wait"=>"尚未满足最后完整施放后的服务器等待时间或时间边界，请稍后显式读取。",
  "early_gas_training_location_required"=>"请在泉州走近原训练木桩后显式读取。",
  "early_gas_target_unavailable"=>"原训练目标当前不符合条件，请核对训练状态。",
  "active_cast_pending"=>"仍有未结束的施放或束缚，请待服务器确认后再读取。",
  "early_gas_movement_authority_stale"=>"移动权威尚未对齐，请停止移动并在同步后显式读取。",
  "early_gas_admission_stale" or "early_gas_read_stale" or "gas_revision_stale"=>"资格或状态已变化，请显式读取；未确认的恢复仍须核对原请求。",
  "active_save_pending" or "ordinary_combat_save_pending"=>"状态尚未确认保存；不会自动恢复，请稍后核对。",
  "ordinary_combat_movement_active"=>"服务器确认仍在移动或尚未完全停下；停步同步后请显式读取。",
  "ordinary_combat_movement_session_required"=>"尚无可用的移动会话，请等待人物入场同步后显式读取。",
  "ordinary_combat_cast_pending"=>"服务器仍有待完成的技能施放，请待结束后显式读取。",
  "ordinary_combat_other_action_pending"=>"服务器仍有制作或成长操作待完成，请完成后显式读取。",
  "ordinary_practice_growth_pending"=>"成长操作尚未完成，请完成后显式读取。",
  "ordinary_practice_craft_pending"=>"制作操作尚未完成，请完成后显式读取。",
  "ordinary_practice_rest_pending"=>"休息操作尚未完成，请完成后显式读取。",
  "ordinary_combat_other_interaction_active"=>"当前仍有NPC交互，请结束交互后显式读取。",
  "ordinary_combat_transition_pending"=>"服务器仍有场景转换待处理，请完成后显式读取。",
  "ordinary_combat_actor_unavailable"=>"当前人物生命或战斗状态不允许调息；调息不能治疗或复活。",
  "ordinary_combat_complete273_first"=>"请先完成现有273入门训练。",
  "ordinary_combat_equipment_unsupported"=>"当前装备不符合普通技能训练要求。",
  "ordinary_combat_not_enabled"=>"当前服务未启用普通技能训练。",
  "ordinary_combat_male1_only"=>"当前角色不符合本普通技能训练的性别、外观或创建规则。",
  "ordinary_combat_profile_unsupported"=>"当前角色训练配置不在支持范围。",
  "ordinary_combat_growth_history_unknown"=>"当前成长历史不符合普通训练要求。",
  "ordinary_combat_clock_invalid"=>"服务器时间未通过训练校验，不能据本地计时判断资格。",
  "early_gas_owner_required" or "ordinary_combat_owner_required"=>"当前人物身份或训练来源不符合资格。",
  "early_gas_owner_unavailable"=>"当前人物或服务状态不可用于调息，请核对服务器状态。",
  "early_gas_revision_capacity"=>"当前记录修订余量不足，不能接受本次调息。",
  _=>"服务器返回："+code
 };
 private bool ProcessOrdinaryEarlyGas()
 {
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;uint owner=_selected;int generation=_cachedBusinessState?.Generation??0;
  bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&owner==_selected&&generation==(_cachedBusinessState?.Generation??0);
  var scope=EarlyGasOwner&&_adventureMovement is{} m?(_selected,generation,m.Session,m.GsMap):((uint,int,string,int)?)null;
  if(!ReferenceEquals(_earlyGasTransport,transport)||_earlyGasScope!=scope)
  {
   _earlyGasTransport=transport;long expected=_earlyGasEpoch+1;RetireOrdinaryEarlyGas();if(!Current()||_earlyGasEpoch!=expected||_earlyGasScope is not null)return false;
   _earlyGasScope=scope;if(scope.HasValue)PublishOrdinaryEarlyGas("请显式读取服务器资格；不会自动调息。");if(!Current())return false;
  }
  if(_earlyGasPending is{} p)
  {
   if(!EarlyGasCurrent(p)){RetireOrdinaryEarlyGas();return false;}
   if(Time.GetTicksMsec()>=p.SentAt&&Time.GetTicksMsec()-p.SentAt>=10000){UnknownOrdinaryEarlyGas(p);if(!Current())return false;}
  }
  if(EarlyGasOwner&&(_earlyGasShownRead!=EarlyGasReadReady||_earlyGasShownFresh!=EarlyGasFresh))PublishOrdinaryEarlyGas("状态变化后请显式重新读取资格。");
  return Current();
 }
}
