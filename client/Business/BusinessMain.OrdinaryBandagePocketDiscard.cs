using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinaryBandagePocketDiscardState? _pocketDiscardState;
 private long _pocketDiscardEpoch;
 private sealed record PocketDiscardIntent(uint Character,int Generation,OrdinaryBandagePocketDiscardRequest Request);
 private sealed record PocketDiscardPending(string Id,ushort Op,Versioned Request,PocketDiscardIntent? Intent,uint Character,int Generation,long Epoch,GameConnection Transport,long Connection,long Authentication,ulong SentAt);
 private PocketDiscardPending? _pocketDiscardPending;
 private PocketDiscardIntent? _pocketDiscardUnknown;
 private bool PocketDiscardOwner=>BandageOwner&&_adventureMovement is{GsMap:100 or 204};
 private bool PocketDiscardReady=>PocketDiscardOwner&&_connection.Connected&&_authenticated&&!_leaving&&_pocketDiscardPending is null&&_pendingAdventureMovement is null&&_adventureMovement is{Saved:true,Moving:false};
 private bool PocketDiscardUnknownOwner=>_pocketDiscardUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private bool PocketDiscardBlocksWrites=>_pocketDiscardPending is not null||_pocketDiscardUnknown is not null;
 private bool PocketDiscardForeignWrite=>_bandagePending is not null||_bandageUnknown is not null||_pendingOrdinaryStorage is not null||BandageDiscardUnresolved||BagMoveUnresolved||BagEmptyMoveUnresolved;
 private bool PocketDiscardFresh=>_pocketDiscardState is{} s&&PocketDiscardReady&&s.Saved&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&s.ActorRevision==_cachedBusinessState.Revision&&s.PlayerRevision==_adventureMovement!.PositionRevision&&s.PositionRevision==_adventureMovement.PositionRevision&&s.MovementSession==_adventureMovement.Session&&s.GsMap==_adventureMovement.GsMap;
 private void InitializeOrdinaryBandagePocketDiscard()
 {
  _ui.OrdinaryBandagePocketDiscardOpenRequested+=OpenPocketDiscard;
  _ui.OrdinaryBandagePocketDiscardRefreshRequested+=s=>{if(ReferenceEquals(s,_pocketDiscardState))OpenPocketDiscard();};
  _ui.OrdinaryBandagePocketDiscardRequested+=DiscardPocketBandage;
  _ui.OrdinaryBandagePocketDiscardCheckRequested+=()=>
  {
   if(!PocketDiscardUnknownOwner||_pocketDiscardUnknown is not{} old)return;
   var check=new OrdinaryBandagePocketDiscardCheck{RequestId=Guid.NewGuid().ToString("N"),OriginalRequestId=old.Request.RequestId,Command=old.Request.Command};
   SendPocketDiscard(OrdinaryBandagePocketDiscardOp.Check,check,old);
  };
 }
 private void RetireOrdinaryBandagePocketDiscard()
 {
  if(_pocketDiscardPending is{} p){_pending.Remove(p.Id);if(p.Op==OrdinaryBandagePocketDiscardOp.Discard)_pocketDiscardUnknown=p.Intent;}
  _pocketDiscardEpoch++;_pocketDiscardPending=null;_pocketDiscardState=null;_ui?.ResetOrdinaryBandagePocketDiscard();
 }
 private void PocketDiscardShow(string text)
 {
  if(PocketDiscardOwner&&_cachedBusinessState is{} a&&_adventureMovement is{} m)_ui.BindOrdinaryBandagePocketDiscardScope(_selected,a.Generation,m.Session,m.GsMap);
  _ui.ShowOrdinaryBandagePocketDiscard(_pocketDiscardState,_pocketDiscardPending is not null,PocketDiscardFresh&&!PocketDiscardForeignWrite,PocketDiscardUnknownOwner,text);
 }
 private void OpenPocketDiscard()
 {
  if(_pocketDiscardUnknown is not null){PocketDiscardShow(PocketDiscardUnknownOwner?"原丢弃结果未确认，只能核对原请求":"另一角色仍有丢弃结果未确认，请返回该角色核对");return;}
  if(!PocketDiscardReady||PocketDiscardForeignWrite){PocketDiscardShow("请等待原物品操作核实并停止行走；未自动发送");return;}
  SendPocketDiscard(OrdinaryBandagePocketDiscardOp.Open,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")},null);
 }
 private void DiscardPocketBandage(OrdinaryBandagePocketDiscardState state,OrdinaryBandagePocketDiscardItem item)
 {
  if(_pocketDiscardUnknown is not null||PocketDiscardForeignWrite||!PocketDiscardFresh||!ReferenceEquals(state,_pocketDiscardState)||!state.CanDiscard||!state.Items.Any(i=>ReferenceEquals(i,item))){PocketDiscardShow("选择或保存状态已变化，请显式重新读取");return;}
  var q=new OrdinaryBandageDiscardCommand(state.Generation,state.ActorRevision,state.PlayerRevision,state.DiscardRevision,item.BagCell,item.InstanceId,item.Generation);
  if(!OrdinaryBandageDiscardRules.Shape(q))return;
  var request=new OrdinaryBandagePocketDiscardRequest{RequestId=Guid.NewGuid().ToString("N"),Session=state.Session,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision,Command=q};
  SendPocketDiscard(OrdinaryBandagePocketDiscardOp.Discard,request,new(_selected,state.Generation,request));
 }
 private bool PocketDiscardPendingCurrent(PocketDiscardPending p)=>ReferenceEquals(p.Transport,_connection)&&p.Transport.Connected&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_pocketDiscardEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation;
 private void SendPocketDiscard(ushort op,Versioned request,PocketDiscardIntent? intent)
 {
  if(LoafBlocksItemOpcode(op)||!PocketDiscardReady||_pending.Count>=32||op!=OrdinaryBandagePocketDiscardOp.Check&&(PocketDiscardBlocksWrites||PocketDiscardForeignWrite)){PocketDiscardShow("当前不能发送；未自动重试");return;}
  var movement=_adventureMovement;var actor=_cachedBusinessState;var state=_pocketDiscardState;var transport=_connection;
  var pending=new PocketDiscardPending(request.RequestId,op,request,intent,_selected,actor!.Generation,_pocketDiscardEpoch,transport,_connectionGeneration,_authenticationGeneration,Time.GetTicksMsec());
  _pocketDiscardPending=pending;_pending.Add(pending.Id,new(op,pending.Connection,pending.Authentication,pending.Character));
  if(!Match(pending.Id,op,out var registration)){_pocketDiscardPending=null;return;}
  PocketDiscardShow(op==OrdinaryBandagePocketDiscardOp.Check?"只读核对原丢弃请求":"等待服务端保存确认");
  if(!ReferenceEquals(_pocketDiscardPending,pending)||!PocketDiscardPendingCurrent(pending)||!Match(pending.Id,op,out var currentRegistration)||!ReferenceEquals(registration,currentRegistration))return;
  if(LoafBlocksItemOpcode(op)||!PocketDiscardOwner||!ReferenceEquals(movement,_adventureMovement)||!ReferenceEquals(actor,_cachedBusinessState)||_pendingAdventureMovement is not null||_adventureMovement is not{Saved:true,Moving:false}||op==OrdinaryBandagePocketDiscardOp.Discard&&(!ReferenceEquals(state,_pocketDiscardState)||PocketDiscardForeignWrite||state?.Session!=(request as OrdinaryBandagePocketDiscardRequest)?.Session))
  {_pending.Remove(pending.Id);_pocketDiscardPending=null;PocketDiscardShow("确认期间状态改变，未发送");return;}
  _=ObservePocketDiscardSend(transport.SendAsync(op,request));
 }
 private static async System.Threading.Tasks.Task ObservePocketDiscardSend(System.Threading.Tasks.Task send)
 {
  try{await send.ConfigureAwait(false);}
  catch(Exception){/* Observe transport failure only. The retained pending/timeout path owns UI and unknown outcome; never retry here. */}
 }
 private void HandleOrdinaryBandagePocketDiscard(Packet packet)
 {
  if(_pocketDiscardPending is not{} p||!PocketDiscardPendingCurrent(p)||!OrdinaryBandagePocketDiscardEnvelope.TryRead(packet,out var r)||r.RequestId!=p.Id||r.RequestOpcode!=p.Op||!Match(p.Id,p.Op,out var tracked)||tracked.Character!=p.Character)return;
  if(r.Outcome=="unknown"||!r.Saved){PocketDiscardUnknown(p);return;}
  var s=r.State;
  if(s is not null&&(s.CharacterId!=p.Character||s.Generation!=p.Generation||s.MovementSession!=_adventureMovement?.Session||s.GsMap!=_adventureMovement?.GsMap))return;
  if(s is not null&&_pocketDiscardState is{} old&&(s.ActorRevision<old.ActorRevision||s.PlayerRevision<old.PlayerRevision||s.DiscardRevision<old.DiscardRevision))return;
  if(r.Outcome=="committed")
  {
   if(p.Intent is not{} intent||r.Acknowledgement is not{} a||a.RequestId!=intent.Request.RequestId||a.Command!=intent.Request.Command)return;
   if(s is not null&&(s.DiscardRevision<a.DiscardRevision||s.PlayerRevision<=a.Command.ExpectedPlayerRevision||s.ActorRevision<=a.Command.ExpectedActorRevision||s.Items.Any(i=>i.InstanceId==a.Command.InstanceId)))return;
   if(!r.WasReplay&&(s is null||s.DiscardRevision!=a.DiscardRevision||s.PlayerRevision!=a.Command.ExpectedPlayerRevision+1||s.ActorRevision!=a.Command.ExpectedActorRevision+1))return;
  }
  _pending.Remove(p.Id);_pocketDiscardPending=null;_pocketDiscardState=s;
  if(p.Op==OrdinaryBandagePocketDiscardOp.Check&&r.Outcome is "committed" or "not_committed")_pocketDiscardUnknown=null;
  PocketDiscardShow(r.Outcome=="committed"?"原请求已保存：绷带已丢弃，零返还；不代表其它物品当前状态":r.Outcome=="not_committed"?"原请求确认未提交；请重新读取后明确选择，不会自动重发":r.Code);
 }
 private void PocketDiscardUnknown(PocketDiscardPending p)
 {
  if(!ReferenceEquals(_pocketDiscardPending,p))return;
  _pending.Remove(p.Id);_pocketDiscardPending=null;
  if(p.Op is OrdinaryBandagePocketDiscardOp.Discard or OrdinaryBandagePocketDiscardOp.Check)_pocketDiscardUnknown=p.Intent;
  PocketDiscardShow("结果未确认，保留原请求，不会自动重发");
  if(p.Op is OrdinaryBandagePocketDiscardOp.Discard or OrdinaryBandagePocketDiscardOp.Check&&PocketDiscardPendingCurrent(p))RetireUnknownLegacyMove(p.Transport,p.Connection,p.Authentication,message:"随身丢弃结果未确认，已停止本连接。请手动登录后核对原请求。");
 }
 private bool ProcessOrdinaryBandagePocketDiscard()
 {
  var transport=_connection;long generation=_connectionGeneration,authentication=_authenticationGeneration,epoch=_pocketDiscardEpoch;
  if(_pocketDiscardPending is{} p)
  {
   if(!PocketDiscardPendingCurrent(p)){RetireOrdinaryBandagePocketDiscard();return false;}
   ulong now=Time.GetTicksMsec();if(now>=p.SentAt&&now-p.SentAt>=10000)PocketDiscardUnknown(p);
  }
  return ReferenceEquals(transport,_connection)&&generation==_connectionGeneration&&authentication==_authenticationGeneration&&epoch==_pocketDiscardEpoch;
 }
}
