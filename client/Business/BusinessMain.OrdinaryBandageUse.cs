using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinaryBandageUseState? _bandageState;
 private long _bandageEpoch;
 private sealed record BandagePending(string Id,ushort Op,OrdinaryBandageUseCommand Command,uint Character,int Generation,long Epoch,GameConnection Transport,long Connection,long Authentication,ulong SentAt);
 private BandagePending? _bandagePending,_bandageUnknown;
 private bool BandageOwner=>LegacyGameplayEnabled&&AdventureGameplayReady&&OrdinaryCombatOwner&&!_combatTestMode&&!OrdinaryCombatDeathBlocked&&_ui.Page=="adventure";
 private bool BandageReady=>BandageOwner&&_connection.Connected&&_authenticated&&!_leaving&&_bandagePending is null&&_pendingAdventureMovement is null&&_adventureMovement is{Saved:true,Moving:false};
 private bool BandageUnknownOwner=>_bandageUnknown is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
 private void InitializeOrdinaryBandageUse()
 {
  _ui.OrdinaryBandageUseOpenRequested+=()=>{if(BandageUnknownOwner){BandageShow("核实原使用请求；不会重新消耗");return;}SendBandageRead();};
  _ui.OrdinaryBandageUseRefreshRequested+=state=>{if(ReferenceEquals(state,_bandageState)&&!BandageUnknownOwner)SendBandageRead();else BandageShow("请重新核实当前状态");};
  _ui.OrdinaryBandageUseRequested+=UseBandage;
  _ui.StarterBandageReadRequested+=ReadBandageFromInventory;
  _ui.OrdinaryBandageUseCheckRequested+=()=>{if(BandageUnknownOwner&&_bandageUnknown is{} original)SendBandage(OrdinaryBandageUseOp.Check,original.Command,original.Id);};
 }
 private void RetireOrdinaryBandageUse()
 {
  _bandageInventorySelection=null;
  RetireOrdinaryBandagePocketDiscard();
  if(_bandagePending is{} p){_pending.Remove(p.Id);if(p.Op==OrdinaryBandageUseOp.Use)_bandageUnknown=p;}
  _bandageEpoch++;_bandagePending=null;_bandageState=null;_ui?.ResetOrdinaryBandageUse();
 }
 private bool BandageFresh=>_bandageState is{} s&&BandageReady&&s.Saved&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&
  s.ActorRevision==_cachedBusinessState.Revision&&s.PositionRevision==_adventureMovement!.PositionRevision&&s.MovementSession==_adventureMovement.Session;
 private void BandageShow(string notice)=>_ui.ShowOrdinaryBandageUse(_bandageState,_bandagePending is not null,BandageFresh,BandageUnknownOwner,notice);
 private void SendBandageRead(BandageInventorySelection? selection=null)
 {
  _bandageInventorySelection=null;
  if(!BandageReady||BandageUnknownOwner||_cachedBusinessState is not{} a||_adventureMovement is not{} m){BandageShow("请停止行走并等待已保存状态");return;}
  SendBandage(OrdinaryBandageUseOp.Read,new(a.Generation,m.Session,a.Revision,m.PositionRevision,m.PositionRevision,0,0,1,0,0,100),selection:selection);
 }
 private void UseBandage(OrdinaryBandageUseState shown,OrdinaryBandageUseItem item)
 {
  if(PocketDiscardBlocksWrites||_pendingOrdinaryStorage is not null||BandageDiscardUnresolved||BagMoveUnresolved||BagEmptyMoveUnresolved){BandageShow("请先核实原物品操作，未发送使用请求");return;}
  if(_bandageUnknown is not null){BandageShow("仍有原角色使用结果未确认，请返回该角色核实；不会覆盖原请求");return;}
  if(!ReferenceEquals(shown,_bandageState)||!BandageFresh||BandageUnknownOwner||!shown.CanUse||!shown.Items.Any(x=>ReferenceEquals(x,item))){BandageShow("物品或状态已变化，请手动刷新");return;}
  SendBandage(OrdinaryBandageUseOp.Use,new(shown.Generation,shown.MovementSession,shown.ActorRevision,shown.PlayerRevision,shown.PositionRevision,shown.UseRevision,item.InstanceId,item.Generation,item.BagCell,shown.Hp,shown.MaxHp));
 }
 private void SendBandage(ushort op,OrdinaryBandageUseCommand command,string? originalId=null,BandageInventorySelection? selection=null)
 {
  if(LoafBlocksItemOpcode(op))return;
  if(LoafBlocksItemOpcode(op)||op==OrdinaryBandageUseOp.Use&&(PocketDiscardBlocksWrites||_pendingOrdinaryStorage is not null||BandageDiscardUnresolved||BagMoveUnresolved||BagEmptyMoveUnresolved)){BandageShow("请先核实原物品操作");return;}
  if(!BandageReady||_pending.Count>=32||op!=OrdinaryBandageUseOp.Check&&BandageUnknownOwner){BandageShow("当前不能发送；未自动重试");return;}
  string id=originalId??Guid.NewGuid().ToString("N");var transport=_connection;
  var sentMovement=_adventureMovement;var sentActor=_cachedBusinessState;var sentState=_bandageState;
  var pending=new BandagePending(id,op,command,_selected,_cachedBusinessState!.Generation,_bandageEpoch,transport,_connectionGeneration,_authenticationGeneration,Time.GetTicksMsec());
  _bandagePending=pending;
  if(op==OrdinaryBandageUseOp.Read&&selection is not null)_bandageInventorySelection=selection with{Pending=pending};
  _pending.Add(id,new(op,pending.Connection,pending.Authentication,pending.Character));BandageShow("等待服务端保存确认");
  if(!ReferenceEquals(_bandagePending,pending)||!CurrentBandagePending(pending)||!Match(id,op,out var tracked)||tracked.Character!=pending.Character)return;
  if(LoafBlocksItemOpcode(op)||op==OrdinaryBandageUseOp.Use&&(PocketDiscardBlocksWrites||_pendingOrdinaryStorage is not null||BandageDiscardUnresolved||BagMoveUnresolved||BagEmptyMoveUnresolved)||!BandageOwner||!ReferenceEquals(sentMovement,_adventureMovement)||!ReferenceEquals(sentActor,_cachedBusinessState)||op==OrdinaryBandageUseOp.Use&&!ReferenceEquals(sentState,_bandageState)||_pendingAdventureMovement is not null||_adventureMovement is not{Saved:true,Moving:false} movement||op!=OrdinaryBandageUseOp.Check&&(movement.Session!=command.MovementSession||movement.PositionRevision!=command.PositionRevision||_cachedBusinessState!.Revision!=command.ExpectedActorRevision))
  {_pending.Remove(id);_bandagePending=null;BandageShow("状态在确认期间改变，未发送");return;}
  if(_bandageInventorySelection is{} hint&&ReferenceEquals(hint.Pending,pending))
   _bandageInventorySelection=hint with{UiTicket=_ui.OrdinaryBandageReadSelectionTicket};
  _=transport.SendAsync(op,new OrdinaryBandageUseRequest{RequestId=id,Command=command});
 }
 private bool CurrentBandagePending(BandagePending p)=>ReferenceEquals(p.Transport,_connection)&&p.Transport.Connected&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_bandageEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation;
 private void HandleOrdinaryBandageUse(Packet packet)
 {
  if(_bandagePending is not{} pending||!CurrentBandagePending(pending)||!OrdinaryBandageUseEnvelope.TryRead(packet,out var reply)||reply.RequestId!=pending.Id||reply.RequestOpcode!=pending.Op||!Match(pending.Id,pending.Op,out var tracked)||tracked.Character!=pending.Character)return;
  if(reply.Outcome=="unknown"||!reply.Saved){BandageUnknown(pending);return;}
  if(reply.State is not{} s||s.CharacterId!=pending.Character||s.Generation!=pending.Generation||s.MovementSession!=_adventureMovement?.Session)return;
  if(_bandageState is{} old&&(s.ActorRevision<old.ActorRevision||s.PlayerRevision<old.PlayerRevision||s.UseRevision<old.UseRevision))return;
  if(reply.Outcome=="committed")
  {
   var ack=reply.Ack!;if(ack.Command!=pending.Command||s.UseRevision<ack.UseRevision||s.PlayerRevision<=pending.Command.ExpectedPlayerRevision||s.ActorRevision<=pending.Command.ExpectedActorRevision||s.Items.Any(i=>i.InstanceId==pending.Command.InstanceId))return;
   if(!reply.WasReplay&&(s.UseRevision!=ack.UseRevision||s.Hp!=ack.HpAfter||s.PlayerRevision!=pending.Command.ExpectedPlayerRevision+1||s.ActorRevision!=pending.Command.ExpectedActorRevision+1||s.Items.Any(i=>i.InstanceId==pending.Command.InstanceId)))return;
  }
  _pending.Remove(pending.Id);_bandagePending=null;_bandageState=s;
  if(pending.Op==OrdinaryBandageUseOp.Check&&reply.Outcome is "committed" or "not_committed")_bandageUnknown=null;
  if(PresentInventoryBandageSelection(pending,reply,s))return;
  BandageShow(reply.Outcome=="committed"?"使用已保存；未自动使用下一件":reply.Outcome=="not_committed"?"原请求确认未提交；如需使用，请重新读取并明确选择":reply.Code);
 }
 private void BandageUnknown(BandagePending pending)
 {
  if(!ReferenceEquals(_bandagePending,pending))return;
  var selection=ReferenceEquals(_bandageInventorySelection?.Pending,pending)?_bandageInventorySelection:null;
  if(selection is not null)_bandageInventorySelection=null;
  _pending.Remove(pending.Id);_bandagePending=null;
  if(pending.Op is OrdinaryBandageUseOp.Use or OrdinaryBandageUseOp.Check)_bandageUnknown=pending;
  if(selection is not null&&(_starterStoryEpoch!=selection.StoryEpoch||_starterStoryView.Length!=0||
   selection.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||!_ui.OrdinaryBandageReadSelectionCurrent(selection.UiTicket)))
  {_ui.DismissOrdinaryBandageReadSelection(selection.UiTicket);return;} // This hint belongs only to a read, never a mutation.
  BandageShow("结果未确认；保留原请求，不自动重发");
  // Retire only the captured connection. A synchronous UI callback may have installed a newer one.
  if(pending.Op is OrdinaryBandageUseOp.Use or OrdinaryBandageUseOp.Check && CurrentBandagePending(pending))
   RetireUnknownLegacyMove(pending.Transport,pending.Connection,pending.Authentication,message:"绷带结果未确认，已停止本连接。请手动重新登录并核实原请求，不会自动重新使用。");
 }
 private OrdinaryBandageUseState? _bandageInvalidatedProjection;
 private void InvalidateStaleBandageProjection()
 {
  var state=_bandageState;var actor=_cachedBusinessState;var movement=_adventureMovement;
  if(state is null||ReferenceEquals(state,_bandageInvalidatedProjection)||actor is null||movement is null||!BandageOwner||_bandagePending is not null||_bandageUnknown is not null||!movement.Saved||
   state.CharacterId!=_selected||state.Generation!=actor.Generation||state.MovementSession!=movement.Session||actor.Revision<state.ActorRevision||movement.PositionRevision<state.PositionRevision||
   actor.Revision==state.ActorRevision&&movement.PositionRevision==state.PositionRevision)return;
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_bandageEpoch;
  bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&epoch==_bandageEpoch&&
   ReferenceEquals(state,_bandageState)&&ReferenceEquals(actor,_cachedBusinessState)&&ReferenceEquals(movement,_adventureMovement)&&state.CharacterId==_selected&&_bandagePending is null&&_bandageUnknown is null&&BandageOwner;
  if(_ui.InvalidateOrdinaryBandageUseProjection(state,Current)&&Current())_bandageInvalidatedProjection=state;
 }
 private bool ProcessOrdinaryBandageUse()
 {
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_bandageEpoch;
  if(_bandagePending is{} pending)
  {
   if(!CurrentBandagePending(pending)){RetireOrdinaryBandageUse();return false;}
   ulong now=Time.GetTicksMsec();if(now>=pending.SentAt&&now-pending.SentAt>=10000)BandageUnknown(pending);
  }
  if(BandageOwner&&_adventureMovement is{Saved:true} movement&&_cachedBusinessState is{} actor)
   _ui.BindOrdinaryBandageUseEntry(_selected,actor.Generation,movement.Session);
  if(!ReferenceEquals(transport,_connection)||connection!=_connectionGeneration||authentication!=_authenticationGeneration||epoch!=_bandageEpoch)return false;
  InvalidateStaleBandageProjection();
  return ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&epoch==_bandageEpoch;
 }
}
