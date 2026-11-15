using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private OrdinarySparringState? _sparringState;
 private long _sparringEpoch;
 private sealed record SparringPending(string Id,ushort Op,OrdinarySparringRequest Intent,long Epoch,uint Character,GameConnection Transport,long Connection,long Authentication,ulong SentAt);
 private SparringPending? _sparringPending;
 private bool SparringOwner=>LegacyGameplayEnabled&&QuanzhouGameplayReady&&OrdinaryCombatOwner&&!_combatTestMode&&!OrdinaryCombatDeathBlocked&&_ui.Page=="adventure";
 private bool CanSparringRead=>SparringOwner&&_connection.Connected&&_sparringPending is null&&_pendingAdventureMovement is null&&_adventureMovement is{Moving:false,Saved:true} movement&&
  (_sparringState is not{} held||held.PositionRevision<=movement.PositionRevision&&held.ActorRevision<=_cachedBusinessState!.Revision);
 private void InitializeOrdinarySparring()
 {
  _ui.OrdinarySparringOpenRequested+=OpenOrdinarySparring;
  _ui.OrdinarySparringRefreshRequested+=RefreshOrdinarySparring;
  _ui.OrdinarySparringBeginRequested+=BeginOrdinarySparring;
  _ui.OrdinarySparringAttackRequested+=AttackOrdinarySparring;
 }
 private void RetireOrdinarySparring()
 {
  _sparringEpoch++;if(_sparringPending is{} pending)_pending.Remove(pending.Id);_sparringPending=null;_sparringState=null;
  long retired=_sparringEpoch;var view=_adventure;
  _ui?.ResetOrdinarySparringUi();
  if(retired==_sparringEpoch&&_sparringState is null&&_sparringPending is null&&ReferenceEquals(view,_adventure))view?.ClearOrdinarySparring();
 }
 private void OpenOrdinarySparring(StarterStoryMenu menu)
 {
  if(!CanSparringRead||!CurrentStarterMenuMatches(menu)||menu.NpcKey!="martial-teacher"){RestoreSparringUi();return;}
  SendOrdinarySparring(OrdinarySparringOp.Read);
 }
 private void RefreshOrdinarySparring(OrdinarySparringState shown)
 {
  if(!ReferenceEquals(shown,_sparringState)||!shown.Enrolled||!shown.Saved||!CanSparringRead){SparringNotice("状态已变化，请重新查看对练");return;}
  SendOrdinarySparring(OrdinarySparringOp.Read);
 }
 private void BeginOrdinarySparring(OrdinarySparringState shown)=>ActOrdinarySparring(shown,OrdinarySparringOp.Begin);
 private void AttackOrdinarySparring(OrdinarySparringState shown)=>ActOrdinarySparring(shown,OrdinarySparringOp.Attack);
 private void ActOrdinarySparring(OrdinarySparringState shown,ushort op)
 {
  if(!ReferenceEquals(shown,_sparringState)||!CanSparringRead||!shown.Saved||(op==OrdinarySparringOp.Begin?!shown.CanBegin:!shown.CanAttack)||
   _cachedBusinessState?.Revision!=shown.ActorRevision||_adventureMovement!.PositionRevision!=shown.PositionRevision||_adventureMovement.Session!=shown.MovementSession||
   _pendingActiveSkill is not null||_activeSkillState?.PendingCastId is{Length:>0}||_ordinaryCombatState?.Combat?.PendingCastId is{Length:>0})
  {SparringNotice("请停止行走并手动刷新当前对练状态；不会自动攻击");return;}
  SendOrdinarySparring(op);
 }
 private void RestoreSparringUi()
 {
  var state=_sparringState;var menu=_starterStoryReply?.Menu;long epoch=_sparringEpoch;uint owner=_selected;var connection=_connection;
  if(state is not null){_ui.ObserveOrdinarySparring(state,_sparringPending is not null,"请等待当前同步或重新查看");return;}
  _ui.ResetOrdinarySparringUi();
  if(epoch==_sparringEpoch&&owner==_selected&&ReferenceEquals(connection,_connection)&&SparringOwner&&menu is not null&&CurrentStarterMenuMatches(menu))_ui.ObserveOrdinarySparringMenu(menu);
 }
 private void SparringNotice(string notice)
 {if(_sparringState is{} state)_ui.ObserveOrdinarySparring(state,_sparringPending is not null,notice);}
 private void SendOrdinarySparring(ushort op)
 {
  if(!CanSparringRead||_pending.Count>=32||_adventureMovement is not{} m||_cachedBusinessState is not{} actor){RestoreSparringUi();return;}
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_sparringEpoch;uint owner=_selected;
  var q=new OrdinarySparringRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=actor.Generation,MovementSession=m.Session,PositionRevision=m.PositionRevision,
   ExpectedActorRevision=actor.Revision,ExpectedPlayerRevision=m.PositionRevision,EncounterId=op==OrdinarySparringOp.Begin?"":_sparringState?.Target?.EncounterId??"",ExpectedHitCount=op==OrdinarySparringOp.Begin?0:_sparringState?.HitCount??0};
  var pending=new SparringPending(q.RequestId,op,q,epoch,owner,transport,connection,authentication,Time.GetTicksMsec());
  _sparringPending=pending;_pending.Add(q.RequestId,new(op,connection,authentication,owner));
  if(_sparringState is{} state)_ui.ObserveOrdinarySparring(state,true,"等待权威对练结果；不会自动重试攻击");
  if(!CurrentSparringPending(pending)||!ReferenceEquals(_sparringPending,pending)||!Match(q.RequestId,op,out var found)||found.Character!=owner)return;
  if(!SparringOwner||_pendingAdventureMovement is not null||!ReferenceEquals(m,_adventureMovement)||m.Moving||!m.Saved||m.Session!=q.MovementSession||m.PositionRevision!=q.PositionRevision||_cachedBusinessState?.Revision!=q.ExpectedActorRevision)
  {_pending.Remove(pending.Id);_sparringPending=null;RestoreSparringUi();return;}
  _=transport.SendAsync(op,q);
 }
 private bool CurrentSparringPending(SparringPending p)=>ReferenceEquals(p.Transport,_connection)&&p.Transport.Connected&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&p.Epoch==_sparringEpoch&&p.Character==_selected&&p.Intent.Generation==_cachedBusinessState?.Generation;
 private void HandleOrdinarySparring(Packet packet)
 {
  if(_sparringPending is not{} pending||!CurrentSparringPending(pending)||!OrdinarySparringEnvelope.TryRead(packet,out var reply)||reply is null||
   reply.RequestId!=pending.Id||reply.RequestOp!=pending.Op||!Match(pending.Id,pending.Op,out var matched)||matched.Character!=pending.Character)return;
  if(!reply.Saved||reply.Code is "sparring_save_unknown" or "sparring_recovery_required")
  {RetireSparringUnknown(pending);return;}
  if(reply.State is not{} state||state.CharacterId!=pending.Character||state.Generation!=pending.Intent.Generation||state.MovementSession!=pending.Intent.MovementSession||!OrdinarySparringEnvelope.Follows(state,_sparringState))return;
  bool own=reply.Accepted&&!reply.WasReplay&&pending.Op!=OrdinarySparringOp.Read;
  if(own&&(state.ActorRevision!=pending.Intent.ExpectedActorRevision+1||state.PlayerRevision!=pending.Intent.ExpectedPlayerRevision+1||state.PositionRevision!=pending.Intent.PositionRevision+1||
   pending.Op==OrdinarySparringOp.Begin&&(!state.Enrolled||state.HitCount!=0)||pending.Op==OrdinarySparringOp.Attack&&(state.Target?.EncounterId!=pending.Intent.EncounterId||state.HitCount!=pending.Intent.ExpectedHitCount+1)))return;
  if(!own&&_adventureMovement is{} m&&state.PositionRevision!=m.PositionRevision)return;
  _pending.Remove(pending.Id);_sparringPending=null;_sparringState=state;
  long epoch=_sparringEpoch;
  bool Current()=>epoch==_sparringEpoch&&ReferenceEquals(_sparringState,state)&&SparringOwner&&ReferenceEquals(_connection,pending.Transport)&&_connectionGeneration==pending.Connection&&_authenticationGeneration==pending.Authentication;
  _ui.ObserveOrdinarySparring(state,false,reply.Accepted?"已确认；仅手动攻击，下一次需刷新权威状态":reply.Code);if(!Current())return;
  _adventure.ObserveOrdinarySparring(state);if(!Current())return;
 }
 private void RetireSparringUnknown(SparringPending pending)
 {
  if(!ReferenceEquals(_sparringPending,pending)||!CurrentSparringPending(pending))return;
  RetireUnknownLegacyMove(pending.Transport,pending.Connection,pending.Authentication,message:"对练操作结果尚未确认，已停止本连接。请手动重新登录核对；不会自动重新报名或攻击。");
 }
 private OrdinarySparringState? _sparringInvalidatedProjection;
 private void InvalidateStaleSparringProjection()
 {
  var state=_sparringState;var actor=_cachedBusinessState;var movement=_adventureMovement;
  if(state is null||ReferenceEquals(state,_sparringInvalidatedProjection)||actor is null||movement is null||!SparringOwner||_sparringPending is not null||!movement.Saved||
   state.CharacterId!=_selected||state.Generation!=actor.Generation||state.MovementSession!=movement.Session||actor.Revision<state.ActorRevision||movement.PositionRevision<state.PositionRevision||
   actor.Revision==state.ActorRevision&&movement.PositionRevision==state.PositionRevision)return;
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_sparringEpoch;
  bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&epoch==_sparringEpoch&&
   ReferenceEquals(state,_sparringState)&&ReferenceEquals(actor,_cachedBusinessState)&&ReferenceEquals(movement,_adventureMovement)&&state.CharacterId==_selected&&_sparringPending is null&&SparringOwner;
  if(_ui.InvalidateOrdinarySparringProjection(state,Current)&&Current())_sparringInvalidatedProjection=state;
 }
 private bool ProcessOrdinarySparring()
 {
  if(_sparringPending is{} p)
  {
   if(!CurrentSparringPending(p)){RetireOrdinarySparring();return false;}
   ulong now=Time.GetTicksMsec();if(now>=p.SentAt&&now-p.SentAt>=10000){RetireSparringUnknown(p);return false;}
  }
  var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_sparringEpoch;uint owner=_selected;
  if(_sparringState is{} state&&SparringOwner&&_adventureMovement is{} movement&&movement.Session==state.MovementSession&&movement.PositionRevision>=state.PositionRevision)
   _adventure.ObserveOrdinarySparring(state); // local marker rebind after World readiness; no request/authority advance
  if(!ReferenceEquals(transport,_connection)||connection!=_connectionGeneration||authentication!=_authenticationGeneration||epoch!=_sparringEpoch||owner!=_selected)return false;
  InvalidateStaleSparringProjection();
  return ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&epoch==_sparringEpoch&&owner==_selected;
 }
}
