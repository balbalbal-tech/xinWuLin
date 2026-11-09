using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
 private readonly NewPlayerHealthClientState playerHealth=new();private NewPlayerHealthView? playerHealthView;private double playerHealthJoinedAt,playerHealthEntryWaitAt;private bool playerHealthAwaitingReviveEntry;
 private readonly NewPlayerHealthRosterAcknowledgement playerHealthRosterAck=new();
 private bool HasPlayerHealthRosterAck=>position is{} p&&playerHealthRosterAck.Matches(generation,connection,p.MapEpoch);
 private void BeginPlayerHealthRosterEntry(){BeginOrdinaryLifeRosterEntry();if(PlayerHealthEnabled&&playerHealth.Active&&position is{} p)playerHealthRosterAck.Bind(generation,connection,p.MapEpoch);}
 private void CompletePlayerHealthRosterAck(int own,object transport,long epoch){if(PlayerHealthEnabled&&playerHealthRosterAck.Complete(own,transport,epoch))ObservePlayerHealthWorld();}
 private bool PlayerHealthEnabled=>options?.PlayerHealthEnabled==true;
 private bool playerHealthTransferNegotiated;
 private bool PlayerHealthTransferRequested=>PlayerHealthEnabled&&options?.FieldAiV4Enabled==true;
 private bool PlayerHealthTransferEnabled=>PlayerHealthTransferRequested&&playerHealthTransferNegotiated;
 private bool MapOwnedPlayerHealthEnabled=>PlayerHealthEnabled&&options?.FieldAiV4Enabled==true;
 private string ExpectedPlayerHealthMode=>MapOwnedPlayerHealthEnabled?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode;
 private bool PlayerHealthAllowsAction=>OrdinaryPlayerLifeAllowsAction&&(!PlayerHealthEnabled||HasPlayerHealthRosterAck&&playerHealth.CanAct&&playerHealth.State is{} s&&position is{} p&&s.Scope.MapEpoch==p.MapEpoch&&s.Scope.MapId==p.ClientMapId&&s.WorldRevision<=p.Revision&&all31Scope?.MapEpoch==p.MapEpoch&&s.Scope.InstanceId==all31Client.InstanceId);
 private bool PlayerHealthHeroDead=>OrdinaryPlayerLifeHeroDead||PlayerHealthEnabled&&(playerHealth.IsDead||playerHealthAwaitingReviveEntry);
 private string FieldMapRestrictionNotice=>PlayerHealthEnabled?"NEW map3实验：会话生命100 / 接触伤害10；跨图已禁用":"NEW map3实验：跨图已禁用；当前测试未启用受伤";
 private void CreatePlayerHealthView(CanvasLayer canvas,Theme? theme)
 {CreateOrdinaryPlayerLifeView(canvas,theme);playerHealthView=new();canvas.AddChild(playerHealthView);playerHealthView.Configure(theme,RequestPlayerRevive);}
 private bool windupFeedbackNegotiated,windupPresentationNegotiated;
 private void RetirePlayerHealthSession()
 {all31Client.RetireWindupFeedback();RetireOrdinaryPlayerLifeSession();windupFeedbackNegotiated=false;if(windupPresentationNegotiated)ClearFieldAiV4Map();windupPresentationNegotiated=false;playerHealthTransferNegotiated=false;playerHealthRosterAck.Clear();playerHealth.Invalidate();playerHealthAwaitingReviveEntry=false;playerHealthView?.Present(false,null,false,false,false);}
 private void AdmitPlayerHealthJoin(NewConfiguredWorldJoinResult joined)
 {
  AdmitOrdinaryPlayerLifeJoin(joined);
  if(joined.WindupPresentationMode!=(options?.WindupPresentationEnabled==true?NewFieldWindupPresentation.Mode:null))throw new InvalidDataException("windup_presentation_join_not_mutual");
  windupPresentationNegotiated=options?.WindupPresentationEnabled==true;
  if(joined.WindupFeedbackMode!=(options?.WindupFeedbackEnabled==true?NewFieldWindupFeedback.Mode:null))throw new InvalidDataException("windup_feedback_join_not_mutual");
  windupFeedbackNegotiated=options?.WindupFeedbackEnabled==true;
  bool wanted=PlayerHealthEnabled;
  if((joined.PlayerHealthMode??"")!=(wanted?ExpectedPlayerHealthMode:""))throw new InvalidDataException("player_health_join_not_mutually_negotiated");
  if(joined.PlayerHealthTransferEnabled!=(PlayerHealthTransferRequested?(bool?)true:null))throw new InvalidDataException("player_health_transfer_join_not_mutual");
  playerHealthTransferNegotiated=PlayerHealthTransferRequested;
  if(!wanted){playerHealth.Invalidate();playerHealthAwaitingReviveEntry=false;return;}
  if(options?.FieldAiEnabled!=true||joined.FieldAiConnectionGeneration is not >0||joined.Position is null||joined.All31CombatInstanceId is null)throw new InvalidDataException("player_health_join_requires_field_owner");
  var p=joined.Position;playerHealth.Join(generation,new(joined.FieldAiConnectionGeneration.Value,p.ClientMapId,p.RuntimeMapId,p.MapEpoch,joined.All31CombatInstanceId),p.Revision,MapOwnedPlayerHealthEnabled,PlayerHealthTransferEnabled?fieldAiV4Bundle:null,PlayerHealthTransferEnabled?connection:null);playerHealthJoinedAt=playerHealthEntryWaitAt=FieldAiNow;playerHealthAwaitingReviveEntry=false;
 }
 private void ObservePlayerHealthWorld()
 {
  ObserveOrdinaryPlayerLifeWorld();
  if(!PlayerHealthEnabled||!playerHealth.Active||position is null||all31Scope is null||all31Scope.MapEpoch!=position.MapEpoch||!all31Client.HasPublished)return;
  var current=new NewPlayerHealthScope(fieldAiServerGeneration,position.ClientMapId,position.RuntimeMapId,position.MapEpoch,all31Client.InstanceId);
  // A positive revive proof can arrive before the matching real entry; do not re-feed the old mounted world as a new admission.
  if(playerHealth.State is{} accepted&&current.MapEpoch<accepted.Scope.MapEpoch)return;
  playerHealth.ObserveWorld(generation,current,position.Revision,ready&&all31Client.HasPublished&&HasPlayerHealthRosterAck);if(playerHealth.WorldAdmitted)playerHealthAwaitingReviveEntry=false;ApplyPlayerHealthVisual();
 }
 private void ApplyPlayerHealthVisual()
 {
  if(!PlayerHealthEnabled||playerHealth.State is null||hero is null||map is null||position is null)return;
  if(!PlayerHealthHeroDead&&hero.Dead==false)return;
  // Existing position/map renderer remains the only source of displayed coordinates.
  hero.UpdateState(map.RenderConfiguredActorPosition(position.X,position.Z),false,PlayerHealthHeroDead,snap:PlayerHealthHeroDead);
 }
 private void RetirePlayerGameplayForDeath()
 {
  all31Client.RetireWindupFeedback();
  RetireTaskTracker();defaultGenericView?.Invalidate(false);defaultKillView?.Invalidate(false);defaultGuide1206View?.Invalidate(false);
  CancelNpcApproach();
  ClearBasicAttackSelection();
  pendingPortal=null;queuedMove=null;commandRevision=null;travelSent=false;worldMap?.Close();CloseReadOnlyNpc();
  manualLevel?.Cancel(false);guide1203?.Cancel(false);questClient?.Invalidate(false);quest1202?.Invalidate();
  ClearFieldAiMap();ClearAll31Motion(); // Retire receipt samplers before authoritative death pose.
 }
 private void AcceptPlayerHealth(NewPlayerHealthMessage message)
 {
  if(!PlayerHealthEnabled||!playerHealth.Active)throw new InvalidDataException("player_health_without_negotiation");
  bool wasDead=playerHealth.IsDead;var update=playerHealth.Accept(generation,message);if(update is null)return;
  if(update.Revived||update.Transferred){all31Client.RetireWindupFeedback();if(windupPresentationNegotiated)ClearFieldAiV4Map();}
  if(update.Revived){playerHealthAwaitingReviveEntry=true;playerHealthEntryWaitAt=FieldAiNow;}
  if(update.Transferred)playerHealthEntryWaitAt=FieldAiNow;
  if(update.State.Hp==0&&!wasDead)RetirePlayerGameplayForDeath();
  ObservePlayerHealthWorld();ApplyPlayerHealthVisual();
  if(update.ContactDamageObserved)ObserveFieldReceivedNumber(update.State);
  // A genuine HP event can update the NEW UI; ordinary field cues never reach this path.
  if(update.ContactDamageObserved&&update.State.Hp>0&&hero is not null&&position is{} visible&&mountedEpoch==visible.MapEpoch&&all31Scope?.MapEpoch==visible.MapEpoch&&all31Client.HasPublished&&update.State.Scope==new NewPlayerHealthScope(fieldAiServerGeneration,visible.ClientMapId,visible.RuntimeMapId,visible.MapEpoch,all31Client.InstanceId))
  {CancelSourceMotion();try{if(MapOwnedPlayerHealthEnabled)hero.TryPlayNewMapOwnedPlayerHealthContact(generation,update.State);else hero.TryPlayNewPlayerHealthContact(generation,update.State);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){SetMeta("new_player_health_visual_fallback",e.GetType().Name);}}
  RefreshPlayerHealthView();
 }
 private bool BeginPlayerHealthTravel(NewConfiguredPortal portal)
 {
  if(OrdinaryPlayerLifeEnabled)return BeginOrdinaryPlayerLifeTravel(portal);
  if(!PlayerHealthTransferEnabled)return BeginFieldManualTravel();
  if(position is null||fieldAiV4Bundle is null||!fieldAiV4Bundle.Maps.TryGetValue(portal.TargetClientMapId,out var target)||!playerHealth.CanBeginTransfer(generation,connection,position.Revision,portal,target))return false;
  if(!BeginFieldManualTravel())return false;
  if(!playerHealth.BeginTransfer(generation,connection,position.Revision,portal,target))throw new InvalidDataException("player_health_transfer_arm_race");
  all31Client.RetireWindupFeedback();if(windupPresentationNegotiated)ClearFieldAiV4Map();playerHealthEntryWaitAt=FieldAiNow;RefreshPlayerHealthView();return true;
 }
 private void ObservePlayerHealthPosition(NewConfiguredWorldPosition value)
 {if(PlayerHealthTransferEnabled)playerHealth.ObserveTransferPosition(generation,connection,value);}
 private void ObservePlayerHealthTravelRejection(NewConfiguredWorldRejected value)
 {
  RejectOrdinaryPlayerLifeTravel(value);
  if(!PlayerHealthTransferEnabled||value.NpcRequestId is not null||playerHealth.State is not{} state||value.MapEpoch!=state.Scope.MapEpoch)return;
  playerHealth.RejectTransfer(generation,connection,state.Scope,value.Revision,value.Code);
 }
 private async void RequestPlayerRevive()
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  if(!PlayerHealthEnabled||!HasPlayerHealthRosterAck||position is null)return;var request=playerHealth.BeginRevive(generation,position.Revision,FieldAiNow);if(request is null)return;
  int own=generation;var transport=connection;RefreshPlayerHealthView();
  try{await transport.SendAsync(NewConfiguredPlayerHealthProtocol.ReviveRequest,request);}
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){if(own==generation&&ReferenceEquals(transport,connection))Fail("NEW复活发送未确认；不自动重试，请显式重连核对："+e.Message);}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_RequestPlayerRevive_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void RefreshPlayerHealthView()
 {playerHealthView?.Present(PlayerHealthEnabled,playerHealth.State,playerHealth.WorldAdmitted&&HasPlayerHealthRosterAck,playerHealth.RevivePending,playerHealth.RevivePending&&playerHealth.ReviveUnconfirmed(FieldAiNow),PlayerHealthTransferEnabled);}
 private void TickPlayerHealth()
 {
  TickOrdinaryPlayerLife();
  if(!PlayerHealthEnabled)return;
  if(PlayerHealthEnabled&&playerHealth.Active&&playerHealth.State is null&&FieldAiNow-playerHealthJoinedAt>30000){Fail("NEW会话生命初始状态未确认；没有解锁行动，请显式重连");return;}
  if(playerHealth.Active&&playerHealth.State is{Hp:>0}&&!playerHealth.WorldAdmitted&&FieldAiNow-playerHealthEntryWaitAt>30000){Fail("NEW生命状态已收到，但真实地图/实体/健康快照未完成；未解锁行动，请显式重连");return;}
  RefreshPlayerHealthView();
 }
}

