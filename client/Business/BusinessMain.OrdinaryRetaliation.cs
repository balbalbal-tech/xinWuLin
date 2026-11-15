using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinaryRetaliationState? _retaliationState;
 private PracticeRetaliationPresentation? _retaliationView;
 private long _retaliationClientEpoch,_retaliationViewRevision,_retaliationControlSequence;
 private GameConnection? _retaliationControlTransport;
 private bool _retaliationShownReady,_retaliationShownFresh;
 private (uint Character,int Generation,string Movement,int Map)? _retaliationScope;
 private sealed record RetaliationIntent(uint Character,int Generation,ushort Op,OrdinaryRetaliationMutationRequest Request);
 private sealed record RetaliationControlUnknown(uint Character,int Generation,string Session,GameConnection Transport);
 private sealed class RetaliationPending
 {
  internal required string Id;internal required ushort Op;internal required Versioned Request;
  internal required uint Character;internal required int Generation;internal required long Epoch,Connection,Authentication;
  internal required GameConnection Transport;internal required Pending Registration;internal required string Movement;internal required int Map;
  internal required ulong SentAt;internal RetaliationIntent? Intent;internal long HideTicket;internal bool Sent;
 }
 private RetaliationPending? _retaliationPending;
 private RetaliationIntent? _retaliationUnknown;
 private RetaliationControlUnknown? _retaliationControlUnknown;
 private bool RetaliationOwner=>LegacyGameplayEnabled&&OrdinaryCombatOwner&&!_combatTestMode&&_ui.Page=="adventure"&&_connection.Connected&&_authenticated&&!_leaving&&_adventureMovement is{GsMap:100 or 204};
 private bool RetaliationReady=>RetaliationOwner&&AdventureGameplayReady&&_pendingAdventureMovement is null&&_adventureMovement is{Saved:true,Moving:false}&&_cachedBusinessState is not null;
 private bool RetaliationPauseReady=>RetaliationOwner&&_retaliationPending is null&&_retaliationUnknown is null&&_retaliationControlUnknown is null&&_retaliationState is{} pause&&RetaliationStateOwner(pause)&&pause.CanPause&&pause.SessionId.Length>0&&pause.ActiveSessionId==pause.SessionId;
 private bool RetaliationFresh=>RetaliationReady&&_retaliationState is{} s&&RetaliationStateOwner(s)&&s.Saved&&s.PlayerRevision==_adventureMovement!.PositionRevision&&s.ActorRevision==_cachedBusinessState!.Revision;
 private bool RetaliationUnknownHere=>_retaliationUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private bool RetaliationControlUnknownHere=>_retaliationControlUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private bool RetaliationStateOwner(OrdinaryRetaliationState s)=>s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&s.MovementSession==_adventureMovement?.Session&&s.GsMap==_adventureMovement?.GsMap;
 private void InitializeOrdinaryRetaliation()
 {
  _ui.OrdinaryPracticeRetaliationReadRequested+=v=>{if(ReferenceEquals(v,_retaliationView))ReadOrdinaryRetaliation();};
  _ui.OrdinaryPracticeRetaliationStartRequested+=v=>MutateOrdinaryRetaliation(v,false);
  _ui.OrdinaryPracticeRetaliationEndRequested+=v=>MutateOrdinaryRetaliation(v,true);
  _ui.OrdinaryPracticeRetaliationResumeRequested+=v=>ControlOrdinaryRetaliation(v,false,0);
  _ui.OrdinaryPracticeRetaliationPauseRequested+=(v,ticket)=>ControlOrdinaryRetaliation(v,true,ticket);
  _ui.OrdinaryPracticeRetaliationReconcileRequested+=v=>{if(ReferenceEquals(v,_retaliationView))ReconcileOrdinaryRetaliation();};
 }
 private void RetireOrdinaryRetaliation()
 {
  if(_retaliationPending is{} p)
  {
   RemoveRetaliationRegistration(p);
   if(p.Sent&&p.Intent is not null)_retaliationUnknown=p.Intent;
   if(p.Sent&&p.Request is OrdinaryRetaliationControlRequest c)_retaliationControlUnknown=new(p.Character,p.Generation,c.SessionId,p.Transport);
   if(p.Sent&&p.Op==OrdinaryRetaliationOp.Read&&_retaliationControlUnknown is null&&_retaliationState is{} held&&
    held.CharacterId==p.Character&&held.Generation==p.Generation&&OrdinaryRetaliationEnvelope.Id(held.SessionId))
    _retaliationControlUnknown=new(p.Character,p.Generation,held.SessionId,p.Transport);
  }
  ++_retaliationClientEpoch;_retaliationPending=null;_retaliationState=null;_retaliationView=null;_retaliationScope=null;
  _ui?.ResetOrdinaryPracticeRetaliation();
 }
 private void PublishOrdinaryRetaliation(string notice)
 {
  if(!RetaliationOwner||_cachedBusinessState is not{} a||_adventureMovement is not{} m)return;
  _retaliationShownReady=RetaliationReady;_retaliationShownFresh=RetaliationFresh;
  var s=_retaliationState;bool busy=_retaliationPending is not null,unknown=_retaliationUnknown is not null||_retaliationControlUnknown is not null;
  bool fresh=RetaliationFresh&&!busy&&!unknown;
  bool unknownHere=RetaliationUnknownHere||RetaliationControlUnknownHere;
  if(unknown&&!unknownHere)notice="另一角色有未确认反击操作，请回原角色核对；此处仅可读取，不会覆盖原请求。\n"+notice;
  var status=unknownHere?PracticeRetaliationDisplayStatus.Unknown:s?.Status switch
  {"active"=>PracticeRetaliationDisplayStatus.Active,"paused"=>PracticeRetaliationDisplayStatus.Paused,"exhausted"=>PracticeRetaliationDisplayStatus.Exhausted,"closed"=>PracticeRetaliationDisplayStatus.Closed,_=>PracticeRetaliationDisplayStatus.None};
  var view=new PracticeRetaliationPresentation(_selected,a.Generation,m.Session,m.GsMap,++_retaliationViewRevision,
   s?.SessionId??_retaliationControlUnknown?.Session??"",s?.Target is{} target?$"练功兔 {target.LocalId}（NEW）":"尚未确认可用目标；请确认已选中当前轮存活的技能练功兔，靠近后显式读取资格",status,
   s?.PlayerHp??0,s?.PlayerMaxHp??100,s?.HitCount??0,16,busy,RetaliationReady&&!busy&&!unknownHere,
   fresh&&s!.CanStart,RetaliationPauseReady,fresh&&s!.CanResume,fresh&&s!.CanClose,
   !busy&&RetaliationReady&&(RetaliationUnknownHere||RetaliationControlUnknownHere),notice);
  _retaliationView=view;_ui.ShowOrdinaryPracticeRetaliation(view);
 }
 private void ReadOrdinaryRetaliation()
 {
  if(!RetaliationReady||_retaliationPending is not null||RetaliationUnknownHere||RetaliationControlUnknownHere){PublishOrdinaryRetaliation("请先核对未确认操作；未自动发送。");return;}
  SendOrdinaryRetaliation(OrdinaryRetaliationOp.Read,new OrdinaryRetaliationReadRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=_cachedBusinessState!.Generation,MovementSession=_adventureMovement!.Session,SessionId=_retaliationState is{Status:not "closed"} existing?existing.SessionId:"",Target=_ordinaryPracticeSkillSelection},null,0);
 }
 private void MutateOrdinaryRetaliation(PracticeRetaliationPresentation view,bool close)
 {
  if(!ReferenceEquals(view,_retaliationView))return;
  if(!RetaliationFresh||_retaliationPending is not null||_retaliationUnknown is not null||_retaliationControlUnknown is not null||_retaliationState is not{} s||!(close?s.CanClose:s.CanStart)){PublishOrdinaryRetaliation("状态变化，请显式读取或核对原请求。");return;}
  if(!close&&s.Target!=_ordinaryPracticeSkillSelection){PublishOrdinaryRetaliation("目标选择已改变，请显式重新读取。");return;}
  ushort op=close?OrdinaryRetaliationOp.Close:OrdinaryRetaliationOp.Start;
  var q=new OrdinaryRetaliationMutationRequest{RequestId=Guid.NewGuid().ToString("N"),AdmissionToken=s.AdmissionToken,Command=new(){Generation=s.Generation,MovementSession=s.MovementSession,PlayerBefore=s.PlayerRevision,ActorBefore=s.ActorRevision,PositionRevision=s.PositionRevision,SessionId=close?s.SessionId:"",Target=close?null:s.Target}};
  if(!OrdinaryRetaliationEnvelope.Command(q.Command,op))return;
  SendOrdinaryRetaliation(op,q,new(_selected,s.Generation,op,q),0);
 }
 private void ControlOrdinaryRetaliation(PracticeRetaliationPresentation view,bool pause,long hideTicket)
 {
  if(!ReferenceEquals(view,_retaliationView))return;
  if(!(pause?RetaliationPauseReady:RetaliationFresh)||_retaliationPending is not null||_retaliationUnknown is not null||_retaliationControlUnknown is not null||_retaliationState is not{} s||!(pause?s.CanPause:s.CanResume)){PublishOrdinaryRetaliation("状态变化，请显式读取或核对原请求。");return;}
  if(_retaliationControlSequence==long.MaxValue){PublishOrdinaryRetaliation("当前连接控制序列已用尽，请暂停后手动重新登录。");return;}
  var q=new OrdinaryRetaliationControlRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=s.Generation,MovementSession=s.MovementSession,SessionId=s.SessionId,ControlSequence=++_retaliationControlSequence,PlayerBefore=s.PlayerRevision,ActorBefore=s.ActorRevision,PositionRevision=s.PositionRevision};
  SendOrdinaryRetaliation(pause?OrdinaryRetaliationOp.Pause:OrdinaryRetaliationOp.Resume,q,null,hideTicket);
 }
 private void ReconcileOrdinaryRetaliation()
 {
  if(!RetaliationReady||_retaliationPending is not null)return;
  if(RetaliationUnknownHere&&_retaliationUnknown is{} old)
  {
   var q=new OrdinaryRetaliationCheckRequest{RequestId=Guid.NewGuid().ToString("N"),OriginalRequestId=old.Request.RequestId,OriginalOp=old.Op,AdmissionToken=old.Request.AdmissionToken,Command=old.Request.Command};
   SendOrdinaryRetaliation(OrdinaryRetaliationOp.Check,q,old,0);
  }
  else if(RetaliationControlUnknownHere&&_retaliationControlUnknown is{} control&&!ReferenceEquals(control.Transport,_connection))
   SendOrdinaryRetaliation(OrdinaryRetaliationOp.Read,new OrdinaryRetaliationReadRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=control.Generation,MovementSession=_adventureMovement!.Session,SessionId=control.Session,Target=null},null,0);
  else PublishOrdinaryRetaliation("须在原连接停止后手动登录，再读取当前会话；不会自动恢复攻击。");
 }
 private bool RetaliationCurrent(RetaliationPending p)=>ReferenceEquals(_connection,p.Transport)&&p.Transport.Connected&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_retaliationClientEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.Movement==_adventureMovement?.Session&&p.Map==_adventureMovement?.GsMap;
 private bool RetaliationRegistered(RetaliationPending p)=>Match(p.Id,p.Op,out var row)&&ReferenceEquals(row,p.Registration);
 private void RemoveRetaliationRegistration(RetaliationPending p){if(_pending.TryGetValue(p.Id,out var row)&&ReferenceEquals(row,p.Registration))_pending.Remove(p.Id);}
 private void SendOrdinaryRetaliation(ushort op,Versioned request,RetaliationIntent? intent,long hideTicket)
 {
  if(!(op==OrdinaryRetaliationOp.Pause?RetaliationPauseReady:RetaliationReady)||_retaliationPending is not null||_pending.Count>=32){PublishOrdinaryRetaliation("当前无法发送；未自动重试。");return;}
  if(FrameCodec.EncodeJson(op,request).Length-4>OrdinaryRetaliationContract.RequestBytes){PublishOrdinaryRetaliation("请求超出边界，未发送。");return;}
  var movement=_adventureMovement;var actor=_cachedBusinessState;var state=_retaliationState;var selected=_ordinaryPracticeSkillSelection;
  var p=new RetaliationPending{Id=request.RequestId,Op=op,Request=request,Character=_selected,Generation=actor!.Generation,Epoch=_retaliationClientEpoch,Transport=_connection,Connection=_connectionGeneration,Authentication=_authenticationGeneration,Movement=movement!.Session,Map=movement.GsMap,Registration=new(op,_connectionGeneration,_authenticationGeneration,_selected),SentAt=Time.GetTicksMsec(),Intent=intent,HideTicket=hideTicket};
  _retaliationPending=p;_pending.Add(p.Id,p.Registration);PublishOrdinaryRetaliation(op==OrdinaryRetaliationOp.Check?"只读核对原请求，不会重新提交。":"等待服务器确认；不会自动继续攻击。");
  if(!ReferenceEquals(_retaliationPending,p))return;
  if(!RetaliationCurrent(p)||!RetaliationRegistered(p)||!ReferenceEquals(state,_retaliationState)||op!=OrdinaryRetaliationOp.Pause&&(!ReferenceEquals(movement,_adventureMovement)||!ReferenceEquals(actor,_cachedBusinessState)||_pendingAdventureMovement is not null||_adventureMovement is not{Saved:true,Moving:false})||op==OrdinaryRetaliationOp.Start&&selected!=_ordinaryPracticeSkillSelection)
  {RemoveRetaliationRegistration(p);_retaliationPending=null;if(RetaliationCurrent(p))PublishOrdinaryRetaliation("确认期间状态改变，尚未发送，请重新读取。");return;}
  p.Sent=true;_=ObserveRetaliationSend(p.Transport.SendAsync(op,request));
 }
 private static async System.Threading.Tasks.Task ObserveRetaliationSend(System.Threading.Tasks.Task send)
 {try{await send.ConfigureAwait(false);}catch(Exception){/* Only main-thread timeout/retirement determines unknown. Never retry. */}}
 private void UnknownOrdinaryRetaliation(RetaliationPending p)
 {
  if(!ReferenceEquals(_retaliationPending,p))return;
  RemoveRetaliationRegistration(p);_retaliationPending=null;
  if(p.Intent is not null)_retaliationUnknown=p.Intent;
  if(p.Request is OrdinaryRetaliationControlRequest c)_retaliationControlUnknown=new(p.Character,p.Generation,c.SessionId,p.Transport);
  // A read timeout is not evidence that the prior runtime lease stopped. Preserve
  // its exact known session for an explicit read on a new physical connection.
  if(p.Op==OrdinaryRetaliationOp.Read&&_retaliationControlUnknown is null&&_retaliationState is{} held&&
   held.CharacterId==p.Character&&held.Generation==p.Generation&&OrdinaryRetaliationEnvelope.Id(held.SessionId))
   _retaliationControlUnknown=new(p.Character,p.Generation,held.SessionId,p.Transport);
  _retaliationState=null;PublishOrdinaryRetaliation("结果未确认，将停止本连接；请手动登录后核对，不会自动重发或继续。");
  if(RetaliationCurrent(p))RetireUnknownLegacyMove(p.Transport,p.Connection,p.Authentication,message:"NEW反击操作结果未确认。请手动登录后核对原会话，不会自动继续攻击。");
 }
 private bool HandleOrdinaryRetaliation(Packet packet)
 {
  if(packet.Opcode==OrdinaryRetaliationOp.Changed)
  {
   if(!RetaliationOwner||_retaliationUnknown is not null||_retaliationControlUnknown is not null||_retaliationPending is not null||!OrdinaryRetaliationEnvelope.TryChanged(packet,out var changed)||!RetaliationStateOwner(changed)||!OrdinaryRetaliationEnvelope.Follows(changed,_retaliationState))return true;
   _retaliationState=changed;_retaliationControlSequence=Math.Max(_retaliationControlSequence,changed.ControlHighWater);PublishOrdinaryRetaliation(changed.Code);return true;
  }
  if(_retaliationPending is not{} p||!RetaliationCurrent(p)||!RetaliationRegistered(p))return packet.Opcode==OrdinaryRetaliationOp.Reply;
  if(packet.Opcode==Op.Result&&TryDecodeWantedLifecycleAction(packet,out var failure)&&!failure.Success&&failure.RequestId==p.Id&&failure.RequestOpcode==p.Op)
  {
   if(failure.Error is "authentication_required" or "session_expired_or_revoked"){HandleAction(failure);return true;}
   // A generic failure is not a durable receipt or proof that a submitted command was absent.
   if(p.Intent is not null||p.Request is OrdinaryRetaliationControlRequest){UnknownOrdinaryRetaliation(p);return true;}
   RemoveRetaliationRegistration(p);_retaliationPending=null;PublishOrdinaryRetaliation(failure.Error);return true;
  }
  if(packet.Opcode!=OrdinaryRetaliationOp.Reply)return false;
  if(!OrdinaryRetaliationEnvelope.TryReply(packet,out var r)||r.RequestId!=p.Id||r.RequestOp!=p.Op)return true;
  if(r.Outcome=="unknown"||!r.Saved&&p.Op is OrdinaryRetaliationOp.Start or OrdinaryRetaliationOp.Close or OrdinaryRetaliationOp.Check){UnknownOrdinaryRetaliation(p);return true;}
  var state=r.State;
  if(state is not null&&(!RetaliationStateOwner(state)||!OrdinaryRetaliationEnvelope.Follows(state,_retaliationState)))return true;
  if(r.Outcome is "committed" or "not_committed")
  {
   if(p.Intent is not{} original||r.Acknowledgement is not{} ack||ack.OriginalRequestId!=original.Request.RequestId||ack.OriginalOp!=original.Op||ack.AdmissionToken!=original.Request.AdmissionToken||ack.Command!=original.Request.Command)return true;
   if(r.Outcome=="committed"&&(state is null||state.PlayerRevision<=ack.Command.PlayerBefore||state.ActorRevision<=ack.Command.ActorBefore||state.SessionId!=ack.SessionId||original.Op==OrdinaryRetaliationOp.Start&&state.Target!=ack.Command.Target||original.Op==OrdinaryRetaliationOp.Close&&state.Status!="closed"))return true;
   if(p.Op==OrdinaryRetaliationOp.Check)_retaliationUnknown=null;
  }
  if(r.Outcome=="control"&&(p.Request is not OrdinaryRetaliationControlRequest c||r.ControlSequence!=c.ControlSequence||r.RequestedSessionId!=c.SessionId||state?.SessionId!=c.SessionId||r.RequestedSessionStopped&&state.ActiveSessionId==c.SessionId))return true;
  if(p.Op==OrdinaryRetaliationOp.Read&&r.Outcome=="read"&&_retaliationControlUnknown is{} old&&old.Character==p.Character&&old.Generation==p.Generation&&!ReferenceEquals(old.Transport,p.Transport)&&state?.SessionId==old.Session&&state.ActiveSessionId!=old.Session)_retaliationControlUnknown=null;
  RemoveRetaliationRegistration(p);_retaliationPending=null;_retaliationState=state;
  if(state is not null)_retaliationControlSequence=Math.Max(_retaliationControlSequence,state.ControlHighWater);
  PublishOrdinaryRetaliation(r.Outcome=="committed"?(p.Intent?.Op==OrdinaryRetaliationOp.Start?"会话已保存，尚未激活；继续须另行明确点击。":"会话已持久关闭，不会再次恢复。"):r.Code);
  if(p.HideTicket>0&&r.RequestedSessionStopped&&RetaliationCurrent(p)&&_retaliationPending is null&&ReferenceEquals(_retaliationState,state)&&_retaliationView is{} view)_ui.CompleteOrdinaryPracticeRetaliationPause(p.HideTicket,view,true);
  return true;
 }
 private bool ProcessOrdinaryRetaliation()
 {
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;uint owner=_selected;int generation=_cachedBusinessState?.Generation??0;
  bool FrameCurrent()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&owner==_selected&&generation==(_cachedBusinessState?.Generation??0);
  bool physicalChanged=!ReferenceEquals(_retaliationControlTransport,transport);
  if(physicalChanged){_retaliationControlTransport=transport;_retaliationControlSequence=0;}
  var scope=RetaliationOwner&&_cachedBusinessState is{} a&&_adventureMovement is{} m?(_selected,a.Generation,m.Session,m.GsMap):((uint,int,string,int)?)null;
  if(physicalChanged||_retaliationScope!=scope)
  {
   long retiringEpoch=_retaliationClientEpoch;RetireOrdinaryRetaliation();
   if(_retaliationClientEpoch!=retiringEpoch+1||_retaliationScope is not null||_retaliationState is not null||!ReferenceEquals(transport,_connection)||connection!=_connectionGeneration||authentication!=_authenticationGeneration)return false;
   _retaliationScope=scope;long shownEpoch=_retaliationClientEpoch;
   if(scope.HasValue)PublishOrdinaryRetaliation("NEW非致死反击练功：先显式读取，开始只保存会话，继续需另行确认。");
   if(!FrameCurrent()||shownEpoch!=_retaliationClientEpoch)return false;
  }
  if(_retaliationPending is{} p)
  {
   if(!RetaliationCurrent(p)){RetireOrdinaryRetaliation();return false;}
   ulong now=Time.GetTicksMsec();if(now>=p.SentAt&&now-p.SentAt>=10000){UnknownOrdinaryRetaliation(p);if(!FrameCurrent())return false;}
  }
  if(RetaliationOwner&&(_retaliationShownReady!=RetaliationReady||_retaliationShownFresh!=RetaliationFresh))PublishOrdinaryRetaliation("资格来自上次服务器确认；状态变化后请显式重新读取。");
  return FrameCurrent();
 }
}
