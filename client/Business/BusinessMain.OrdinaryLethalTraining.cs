using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinaryLethalTrainingState? _lethalState;
 // A death barrier is separate from the display: later Read/rejected cannot erase it.
 private sealed record LethalDeathBarrier(GameConnection Transport,long Connection,long Authentication,
  uint Character,int Generation,string Movement,int Map,string Encounter,string Death,long Player,long Actor,bool Revived);
 private LethalDeathBarrier? _lethalDeathBarrier;
 private void ObserveLethalDeathBarrier(OrdinaryLethalTrainingState state)
 {
  if(!LethalStateOwner(state)||!state.Saved)return;
  if(state.Status is "dead" or "revived")
   _lethalDeathBarrier=new(_connection,_connectionGeneration,_authenticationGeneration,state.CharacterId,state.Generation,
    state.MovementSession,state.GsMap,state.EncounterId,state.DeathId,state.PlayerRevision,state.ActorRevision,state.Status=="revived");
  RetireLethalMapIntents(state);
  RetireLethalCombatIntents(state);
 }
 private bool LethalDeathBarrierHere(LethalDeathBarrier b)=>ReferenceEquals(b.Transport,_connection)&&b.Connection==_connectionGeneration&&
  b.Authentication==_authenticationGeneration&&b.Character==_selected&&b.Generation==_cachedBusinessState?.Generation&&
  b.Movement==_adventureMovement?.Session&&b.Map==_adventureMovement?.GsMap;
 // Used by ordinary action admission, never by Read/Check/Revive or receipt consumers.
 private bool OrdinaryLethalActionBlocked
 {
  get
  {
   if(!LegacyGameplayEnabled||!OrdinaryCombatOwner||_combatTestMode)return false;
   if(_cachedBusinessState?.Adventure is{Hp:<=0})return true;
   if(LethalUnknownHere||LethalControlUnknownHere)return true;
   if(_lethalDeathBarrier is not{} b||!LethalDeathBarrierHere(b))return false;
   if(!b.Revived)return true;
   var actor=_cachedBusinessState;var movement=_adventureMovement;var world=_adventureWorld;
   bool synchronized=actor?.Adventure is{Hp:>0}&&actor.Revision>=b.Actor&&actor.Adventure.Revision>=b.Player&&
    movement is{Saved:true}&&movement.PositionRevision>=b.Player&&world is{Saved:true}&&
    world.CharacterId==b.Character&&world.CharacterGeneration==b.Generation&&world.Self.Hp>0&&world.Self.Revision>=b.Player&&
    world.Movement is{} wm&&wm.Session==b.Movement&&wm.CharacterId==b.Character&&wm.CharacterGeneration==b.Generation&&
    AdventureMapProfiles.Same(wm,movement)&&wm.PositionRevision==movement.PositionRevision&&wm.Position==movement.Position;
   return !synchronized;
  }
 }

 private LethalTrainingPresentation? _lethalView;
 private long _lethalClientEpoch,_lethalViewRevision,_lethalControlSequence;
 private GameConnection? _lethalControlTransport;
 private bool _lethalShownReady,_lethalShownFresh;
 private (uint Character,int Generation,string Movement,int Map)? _lethalScope;
 private sealed record LethalIntent(uint Character,int Generation,ushort Op,OrdinaryLethalTrainingMutationRequest Request);
 private sealed record LethalControlUnknown(uint Character,int Generation,string Session,GameConnection Transport);
 private sealed class LethalPending
 {
  internal required string Id;internal required ushort Op;internal required Versioned Request;
  internal required uint Character;internal required int Generation;internal required long Epoch,Connection,Authentication;
  internal required GameConnection Transport;internal required Pending Registration;internal required string Movement;internal required int Map;
  internal required ulong SentAt;internal LethalIntent? Intent;internal long HideTicket;internal bool Sent;
 }
 private LethalPending? _lethalPending;
 private LethalIntent? _lethalUnknown;
 private LethalControlUnknown? _lethalControlUnknown;
 private bool LethalOwner=>LegacyGameplayEnabled&&OrdinaryCombatOwner&&!_combatTestMode&&_ui.Page=="adventure"&&_connection.Connected&&_authenticated&&!_leaving&&_adventureMovement is{GsMap:100 or 204};
 // Identity/read readiness deliberately has no HP/alive gate. Dead owners can read/check.
 private bool LethalReadReady=>LethalOwner&&!TravelGeometrySuppressed&&!PathConnectionFaulted&&
  _travelState is {Phase:"ready" or "disabled"} travel&&_adventureMovement is{} move&&FactionTravelEnvelope.Matches(travel,move)&&
  (!travel.Enabled||_adventure.ReadyFor(move,_authenticationGeneration,travel.MapEpoch));
 private bool LethalReady=>LethalReadReady&&_pendingAdventureMovement is null&&_adventureMovement is{Saved:true,Moving:false}&&_cachedBusinessState is not null;
 private bool LethalPauseReady=>LethalOwner&&_lethalPending is null&&_lethalUnknown is null&&_lethalControlUnknown is null&&_lethalState is{} pause&&LethalStateOwner(pause)&&pause.CanPause&&pause.EncounterId.Length>0&&pause.ActiveEncounterId==pause.EncounterId;
 private bool LethalFresh=>LethalReady&&_lethalState is{} s&&LethalStateOwner(s)&&s.Saved&&s.PlayerRevision==_adventureMovement!.PositionRevision&&s.ActorRevision==_cachedBusinessState!.Revision;
 private bool LethalUnknownHere=>_lethalUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private bool LethalControlUnknownHere=>_lethalControlUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private bool LethalStateOwner(OrdinaryLethalTrainingState s)=>s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&s.MovementSession==_adventureMovement?.Session&&s.GsMap==_adventureMovement?.GsMap;
 private void InitializeOrdinaryLethalTraining()
 {
  _ui.OrdinaryLethalTrainingReadRequested+=v=>{if(ReferenceEquals(v,_lethalView))ReadOrdinaryLethalTraining();};
  _ui.OrdinaryLethalTrainingBeginRequested+=v=>MutateOrdinaryLethalTraining(v,OrdinaryLethalTrainingOp.Begin);
  _ui.OrdinaryLethalTrainingEndRequested+=v=>MutateOrdinaryLethalTraining(v,OrdinaryLethalTrainingOp.End);
  _ui.OrdinaryLethalTrainingReviveRequested+=v=>MutateOrdinaryLethalTraining(v,OrdinaryLethalTrainingOp.Revive);
  _ui.OrdinaryLethalTrainingResumeRequested+=v=>ControlOrdinaryLethalTraining(v,false,0);
  _ui.OrdinaryLethalTrainingPauseRequested+=(v,ticket)=>ControlOrdinaryLethalTraining(v,true,ticket);
  _ui.OrdinaryLethalTrainingReconcileRequested+=v=>{if(ReferenceEquals(v,_lethalView))ReconcileOrdinaryLethalTraining();};
 }
 private void RetireOrdinaryLethalTraining()
 {
  if(_lethalPending is{} p)
  {
   RemoveLethalRegistration(p);
   if(p.Sent&&p.Intent is not null)_lethalUnknown=p.Intent;
   if(p.Sent&&p.Request is OrdinaryLethalTrainingControlRequest c)_lethalControlUnknown=new(p.Character,p.Generation,c.EncounterId,p.Transport);
   if(p.Sent&&p.Op==OrdinaryLethalTrainingOp.Read&&_lethalControlUnknown is null&&_lethalState is{} held&&
    held.CharacterId==p.Character&&held.Generation==p.Generation&&OrdinaryLethalTrainingEnvelope.Id(held.EncounterId))
    _lethalControlUnknown=new(p.Character,p.Generation,held.EncounterId,p.Transport);
  }
  ++_lethalClientEpoch;_lethalPending=null;_lethalState=null;_lethalView=null;_lethalScope=null;
  _ui?.ResetOrdinaryLethalTraining();
 }
 private void PublishOrdinaryLethalTraining(string notice)
 {
  if(!LethalOwner||_cachedBusinessState is not{} a||_adventureMovement is not{} m)return;
  _lethalShownReady=LethalReadReady;_lethalShownFresh=LethalFresh;
  var s=_lethalState;bool busy=_lethalPending is not null,unknown=_lethalUnknown is not null||_lethalControlUnknown is not null;
  bool fresh=LethalFresh&&!busy&&!unknown;
  bool unknownHere=LethalUnknownHere||LethalControlUnknownHere;
  if(unknown&&!unknownHere)notice="另一角色有未确认反击操作，请回原角色核对；此处仅可读取，不会覆盖原请求。\n"+notice;
  var status=unknownHere?LethalTrainingDisplayStatus.Unknown:s?.Status switch
  {"active"=>LethalTrainingDisplayStatus.Active,"paused"=>LethalTrainingDisplayStatus.Paused,"exhausted"=>LethalTrainingDisplayStatus.Exhausted,"ended"=>LethalTrainingDisplayStatus.Closed,"dead"=>LethalTrainingDisplayStatus.Dead,"revived"=>LethalTrainingDisplayStatus.Revived,_=>LethalTrainingDisplayStatus.None};
  var view=new LethalTrainingPresentation(_selected,a.Generation,m.Session,m.GsMap,++_lethalViewRevision,
   s?.EncounterId??_lethalControlUnknown?.Session??"",s?.Target is{} target?$"练功兔 {target.LocalId}（NEW）":"尚未确认可用目标；请确认已选中当前轮存活的技能练功兔，靠近后显式读取资格",status,
   s?.PlayerHp??0,s?.PlayerMaxHp??100,s?.HitCount??0,20,busy,LethalReadReady&&!busy&&!unknownHere,
   fresh&&s!.CanBegin,LethalPauseReady,fresh&&s!.CanResume,fresh&&s!.CanEnd,fresh&&s!.CanRevive,
   !busy&&LethalReadReady&&(LethalUnknownHere||LethalControlUnknownHere),notice);
  _lethalView=view;_ui.ShowOrdinaryLethalTraining(view);
 }
 private void ReadOrdinaryLethalTraining()
 {
  if(!LethalReadReady||_lethalPending is not null||LethalUnknownHere||LethalControlUnknownHere){PublishOrdinaryLethalTraining("请先核对未确认操作；未自动发送。");return;}
  SendOrdinaryLethalTraining(OrdinaryLethalTrainingOp.Read,new OrdinaryLethalTrainingReadRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=_cachedBusinessState!.Generation,MovementSession=_adventureMovement!.Session,EncounterId=_lethalState is{Status:not "ended"} existing?existing.EncounterId:"",Target=_ordinaryPracticeSkillSelection},null,0);
 }
 private void MutateOrdinaryLethalTraining(LethalTrainingPresentation view,ushort op)
 {
  bool close=op!=OrdinaryLethalTrainingOp.Begin;
  if(!ReferenceEquals(view,_lethalView))return;
  if(!LethalFresh||_lethalPending is not null||_lethalUnknown is not null||_lethalControlUnknown is not null||_lethalState is not{} s||!(op==OrdinaryLethalTrainingOp.Revive?s.CanRevive:close?s.CanEnd:s.CanBegin)){PublishOrdinaryLethalTraining("状态变化，请显式读取或核对原请求。");return;}
  if(!close&&s.Target!=_ordinaryPracticeSkillSelection){PublishOrdinaryLethalTraining("目标选择已改变，请显式重新读取。");return;}
  var q=new OrdinaryLethalTrainingMutationRequest{RequestId=Guid.NewGuid().ToString("N"),AdmissionToken=s.AdmissionToken,Command=new(){Generation=s.Generation,MovementSession=s.MovementSession,PlayerBefore=s.PlayerRevision,ActorBefore=s.ActorRevision,PositionRevision=s.PositionRevision,EncounterId=close?s.EncounterId:"",LifeSequence=s.LifeSequence,DeathId=op==OrdinaryLethalTrainingOp.Revive?s.DeathId:"",Target=close?null:s.Target}};
  if(!OrdinaryLethalTrainingEnvelope.Command(q.Command,op))return;
  SendOrdinaryLethalTraining(op,q,new(_selected,s.Generation,op,q),0);
 }
 private void ControlOrdinaryLethalTraining(LethalTrainingPresentation view,bool pause,long hideTicket)
 {
  if(!ReferenceEquals(view,_lethalView))return;
  if(!(pause?LethalPauseReady:LethalFresh)||_lethalPending is not null||_lethalUnknown is not null||_lethalControlUnknown is not null||_lethalState is not{} s||!(pause?s.CanPause:s.CanResume)){PublishOrdinaryLethalTraining("状态变化，请显式读取或核对原请求。");return;}
  if(_lethalControlSequence==long.MaxValue){PublishOrdinaryLethalTraining("当前连接控制序列已用尽，请暂停后手动重新登录。");return;}
  var q=new OrdinaryLethalTrainingControlRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=s.Generation,MovementSession=s.MovementSession,EncounterId=s.EncounterId,LifeSequence=s.LifeSequence,ControlSequence=++_lethalControlSequence,PlayerBefore=s.PlayerRevision,ActorBefore=s.ActorRevision,PositionRevision=s.PositionRevision};
  SendOrdinaryLethalTraining(pause?OrdinaryLethalTrainingOp.Pause:OrdinaryLethalTrainingOp.Resume,q,null,hideTicket);
 }
 private void ReconcileOrdinaryLethalTraining()
 {
  if(!LethalReadReady||_lethalPending is not null)return;
  if(LethalUnknownHere&&_lethalUnknown is{} old)
  {
   var q=new OrdinaryLethalTrainingCheckRequest{RequestId=Guid.NewGuid().ToString("N"),OriginalRequestId=old.Request.RequestId,OriginalOp=old.Op,AdmissionToken=old.Request.AdmissionToken,Command=old.Request.Command};
   SendOrdinaryLethalTraining(OrdinaryLethalTrainingOp.Check,q,old,0);
  }
  else if(LethalControlUnknownHere&&_lethalControlUnknown is{} control&&!ReferenceEquals(control.Transport,_connection))
   SendOrdinaryLethalTraining(OrdinaryLethalTrainingOp.Read,new OrdinaryLethalTrainingReadRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=control.Generation,MovementSession=_adventureMovement!.Session,EncounterId=control.Session,Target=null},null,0);
  else PublishOrdinaryLethalTraining("须在原连接停止后手动登录，再读取当前会话；不会自动恢复攻击。");
 }
 private bool LethalCurrent(LethalPending p)=>ReferenceEquals(_connection,p.Transport)&&p.Transport.Connected&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_lethalClientEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.Movement==_adventureMovement?.Session&&p.Map==_adventureMovement?.GsMap;
 private bool LethalRegistered(LethalPending p)=>Match(p.Id,p.Op,out var row)&&ReferenceEquals(row,p.Registration);
 private void RemoveLethalRegistration(LethalPending p){if(_pending.TryGetValue(p.Id,out var row)&&ReferenceEquals(row,p.Registration))_pending.Remove(p.Id);}
 private void SendOrdinaryLethalTraining(ushort op,Versioned request,LethalIntent? intent,long hideTicket)
 {
  if(!(op==OrdinaryLethalTrainingOp.Pause?LethalPauseReady:op is OrdinaryLethalTrainingOp.Read or OrdinaryLethalTrainingOp.Check?LethalReadReady:LethalReady)||_lethalPending is not null||_pending.Count>=32){PublishOrdinaryLethalTraining("当前无法发送；未自动重试。");return;}
  if(FrameCodec.EncodeJson(op,request).Length-4>OrdinaryLethalTrainingContract.RequestBytes){PublishOrdinaryLethalTraining("请求超出边界，未发送。");return;}
  var movement=_adventureMovement;var actor=_cachedBusinessState;var state=_lethalState;var selected=_ordinaryPracticeSkillSelection;
  var p=new LethalPending{Id=request.RequestId,Op=op,Request=request,Character=_selected,Generation=actor!.Generation,Epoch=_lethalClientEpoch,Transport=_connection,Connection=_connectionGeneration,Authentication=_authenticationGeneration,Movement=movement!.Session,Map=movement.GsMap,Registration=new(op,_connectionGeneration,_authenticationGeneration,_selected),SentAt=Time.GetTicksMsec(),Intent=intent,HideTicket=hideTicket};
  _lethalPending=p;_pending.Add(p.Id,p.Registration);PublishOrdinaryLethalTraining(op==OrdinaryLethalTrainingOp.Check?"只读核对原请求，不会重新提交。":"等待服务器确认；不会自动继续攻击。");
  if(!ReferenceEquals(_lethalPending,p))return;
  if(!LethalCurrent(p)||!LethalRegistered(p)||!ReferenceEquals(state,_lethalState)||op is not(OrdinaryLethalTrainingOp.Pause or OrdinaryLethalTrainingOp.Read or OrdinaryLethalTrainingOp.Check)&&(!ReferenceEquals(movement,_adventureMovement)||!ReferenceEquals(actor,_cachedBusinessState)||_pendingAdventureMovement is not null||_adventureMovement is not{Saved:true,Moving:false})||op==OrdinaryLethalTrainingOp.Begin&&selected!=_ordinaryPracticeSkillSelection)
  {RemoveLethalRegistration(p);_lethalPending=null;if(LethalCurrent(p))PublishOrdinaryLethalTraining("确认期间状态改变，尚未发送，请重新读取。");return;}
  p.Sent=true;_=ObserveLethalSend(p.Transport.SendAsync(op,request));
 }
 private static async System.Threading.Tasks.Task ObserveLethalSend(System.Threading.Tasks.Task send)
 {try{await send.ConfigureAwait(false);}catch(Exception){/* Only main-thread timeout/retirement determines unknown. Never retry. */}}
 private void UnknownOrdinaryLethalTraining(LethalPending p)
 {
  if(!ReferenceEquals(_lethalPending,p))return;
  RemoveLethalRegistration(p);_lethalPending=null;
  if(p.Intent is not null)_lethalUnknown=p.Intent;
  if(p.Request is OrdinaryLethalTrainingControlRequest c)_lethalControlUnknown=new(p.Character,p.Generation,c.EncounterId,p.Transport);
  // A read timeout is not evidence that the prior runtime lease stopped. Preserve
  // its exact known session for an explicit read on a new physical connection.
  if(p.Op==OrdinaryLethalTrainingOp.Read&&_lethalControlUnknown is null&&_lethalState is{} held&&
   held.CharacterId==p.Character&&held.Generation==p.Generation&&OrdinaryLethalTrainingEnvelope.Id(held.EncounterId))
   _lethalControlUnknown=new(p.Character,p.Generation,held.EncounterId,p.Transport);
  _lethalState=null;PublishOrdinaryLethalTraining("结果未确认，将停止本连接；请手动登录后核对，不会自动重发或继续。");
  if(LethalCurrent(p))RetireUnknownLegacyMove(p.Transport,p.Connection,p.Authentication,message:"NEW死亡训练操作结果未确认。请手动登录后核对原会话，不会自动继续攻击。");
 }
 private bool HandleOrdinaryLethalTraining(Packet packet)
 {
  if(packet.Opcode==OrdinaryLethalTrainingOp.Changed)
  {
   if(!LethalOwner||!OrdinaryLethalTrainingEnvelope.TryChanged(packet,out var changed)||!LethalStateOwner(changed)||!OrdinaryLethalTrainingEnvelope.Follows(changed,_lethalState))return true;
   _lethalState=changed;ObserveLethalDeathBarrier(changed);_lethalControlSequence=Math.Max(_lethalControlSequence,changed.ControlHighWater);PublishOrdinaryLethalTraining(changed.Code);return true;
  }
  if(_lethalPending is not{} p||!LethalCurrent(p)||!LethalRegistered(p))return packet.Opcode==OrdinaryLethalTrainingOp.Reply;
  if(packet.Opcode==Op.Result&&TryDecodeWantedLifecycleAction(packet,out var failure)&&!failure.Success&&failure.RequestId==p.Id&&failure.RequestOpcode==p.Op)
  {
   if(failure.Error is "authentication_required" or "session_expired_or_revoked"){HandleAction(failure);return true;}
   // A generic failure is not a durable receipt or proof that a submitted command was absent.
   if(p.Intent is not null||p.Request is OrdinaryLethalTrainingControlRequest){UnknownOrdinaryLethalTraining(p);return true;}
   RemoveLethalRegistration(p);_lethalPending=null;PublishOrdinaryLethalTraining(failure.Error);return true;
  }
  if(packet.Opcode!=OrdinaryLethalTrainingOp.Reply)return false;
  if(!OrdinaryLethalTrainingEnvelope.TryReply(packet,out var r)||r.RequestId!=p.Id||r.RequestOp!=p.Op)return true;
  if(r.Outcome=="unknown"||!r.Saved&&p.Op is OrdinaryLethalTrainingOp.Begin or OrdinaryLethalTrainingOp.End or OrdinaryLethalTrainingOp.Revive or OrdinaryLethalTrainingOp.Check){UnknownOrdinaryLethalTraining(p);return true;}
  var state=r.State;
  if(state is not null&&(!LethalStateOwner(state)||!OrdinaryLethalTrainingEnvelope.Follows(state,_lethalState)))return true;
  if(r.Outcome is "committed" or "not_committed")
  {
   if(p.Intent is not{} original||r.Acknowledgement is not{} ack||ack.OriginalRequestId!=original.Request.RequestId||ack.OriginalOp!=original.Op||ack.AdmissionToken!=original.Request.AdmissionToken||ack.Command!=original.Request.Command)return true;
   if(r.Outcome=="committed"&&(state is null||state.PlayerRevision<=ack.Command.PlayerBefore||state.ActorRevision<=ack.Command.ActorBefore||state.EncounterId!=ack.EncounterId||original.Op==OrdinaryLethalTrainingOp.Begin&&state.Target!=ack.Command.Target||original.Op==OrdinaryLethalTrainingOp.End&&state.Status!="ended"||original.Op==OrdinaryLethalTrainingOp.Revive&&(state.Status!="revived"||state.LifeSequence!=2||state.DeathId!=ack.Command.DeathId)))return true;
   if(p.Op==OrdinaryLethalTrainingOp.Check)_lethalUnknown=null;
  }
  if(r.Outcome=="control"&&(p.Request is not OrdinaryLethalTrainingControlRequest c||r.ControlSequence!=c.ControlSequence||r.RequestedEncounterId!=c.EncounterId||state?.EncounterId!=c.EncounterId||r.RequestedEncounterStopped&&state.ActiveEncounterId==c.EncounterId))return true;
  if(p.Op==OrdinaryLethalTrainingOp.Read&&r.Outcome=="read"&&_lethalControlUnknown is{} old&&old.Character==p.Character&&old.Generation==p.Generation&&!ReferenceEquals(old.Transport,p.Transport)&&state?.EncounterId==old.Session&&state.ActiveEncounterId!=old.Session)_lethalControlUnknown=null;
  // A rejected read is not evidence that a runtime lease or durable encounter disappeared.
  state??=_lethalState;
  RemoveLethalRegistration(p);_lethalPending=null;_lethalState=state;
  if(state is not null)ObserveLethalDeathBarrier(state);
  if(state is not null)_lethalControlSequence=Math.Max(_lethalControlSequence,state.ControlHighWater);
  PublishOrdinaryLethalTraining(r.Outcome=="committed"&&p.Intent?.Op==OrdinaryLethalTrainingOp.Revive?"复苏收据已确认，等待权威人物与世界状态同步；未本地恢复移动。":r.Outcome=="committed"?(p.Intent?.Op==OrdinaryLethalTrainingOp.Begin?"会话已保存，尚未激活；继续须另行明确点击。":"会话已持久关闭，不会再次恢复。"):r.Code);
  if(p.HideTicket>0&&r.RequestedEncounterStopped&&LethalCurrent(p)&&_lethalPending is null&&ReferenceEquals(_lethalState,state)&&_lethalView is{} view)_ui.CompleteOrdinaryLethalTrainingPause(p.HideTicket,view,true);
  return true;
 }
 private bool ProcessOrdinaryLethalTraining()
 {
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;uint owner=_selected;int generation=_cachedBusinessState?.Generation??0;
  bool FrameCurrent()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&owner==_selected&&generation==(_cachedBusinessState?.Generation??0);
  bool physicalChanged=!ReferenceEquals(_lethalControlTransport,transport);
  if(physicalChanged){_lethalControlTransport=transport;_lethalControlSequence=0;_lethalDeathBarrier=null;}
  var scope=LethalOwner&&_cachedBusinessState is{} a&&_adventureMovement is{} m?(_selected,a.Generation,m.Session,m.GsMap):((uint,int,string,int)?)null;
  if(physicalChanged||_lethalScope!=scope)
  {
   if(_lethalDeathBarrier is{} barrier&&!LethalDeathBarrierHere(barrier))_lethalDeathBarrier=null;
   long retiringEpoch=_lethalClientEpoch;RetireOrdinaryLethalTraining();
   if(_lethalClientEpoch!=retiringEpoch+1||_lethalScope is not null||_lethalState is not null||!ReferenceEquals(transport,_connection)||connection!=_connectionGeneration||authentication!=_authenticationGeneration)return false;
   _lethalScope=scope;long shownEpoch=_lethalClientEpoch;
   if(scope.HasValue)PublishOrdinaryLethalTraining("NEW一次性死亡训练：先显式读取，开始只保存会话，继续需另行确认。");
   if(!FrameCurrent()||shownEpoch!=_lethalClientEpoch)return false;
  }
  if(_lethalPending is{} p)
  {
   if(!LethalCurrent(p)){RetireOrdinaryLethalTraining();return false;}
   ulong now=Time.GetTicksMsec();if(now>=p.SentAt&&now-p.SentAt>=10000){UnknownOrdinaryLethalTraining(p);if(!FrameCurrent())return false;}
  }
  if(LethalOwner&&(_lethalShownReady!=LethalReadReady||_lethalShownFresh!=LethalFresh))PublishOrdinaryLethalTraining("资格来自上次服务器确认；状态变化后请显式重新读取。");
  return FrameCurrent();
 }
}
