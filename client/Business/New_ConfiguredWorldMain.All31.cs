using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewAll31CombatClientState all31Client=new();
 private All31Registry? all31Registry;private NewAll31ClientMapRegistry? all31MapRegistry;private NewAll31ClientScope? all31Scope;
 private string all31JoinInstance="";private long all31JoinEpoch;private string all31JoinSubset="";
 private bool AnyCombat=>options?.CombatEnabled==true||options?.All31CombatEnabled==true;
 private string ExpectedCombatMode=>options?.All31CombatEnabled==true?NewConfiguredAll31CombatProtocol.Mode:options?.CombatEnabled==true?NewConfiguredCombatProtocol.Mode:"";
 private string ExpectedCombatRegistry=>options?.All31CombatEnabled==true?NewConfiguredAll31CombatProtocol.RegistrySha256:options?.CombatEnabled==true?NewConfiguredCombatProtocol.RegistrySha256:"";
 private string CurrentCombatInstance=>options?.All31CombatEnabled==true?all31Client.InstanceId:combatClient.InstanceId;
 private void BindAll31Map()
 {
  if(position is null||all31Registry is null||presentation is null)throw new InvalidDataException("all31_mount_inputs");
  all31MapRegistry=options?.FieldAiV4Enabled==true?CreateFieldAiV4CombatRegistry():options?.FieldAiV3Enabled==true?CreateFieldAiV3CombatRegistry():options?.FieldAiV2Enabled==true?CreateFieldAiV2CombatRegistry():options?.FieldAiEnabled==true?NewAll31ClientMapRegistry.ForFieldPilot(all31Registry,position.ClientMapId,NewConfiguredFieldAiProtocol.Mode):new(all31Registry,position.ClientMapId);
  var expected=all31MapRegistry.Candidates.Values.Concat(all31MapRegistry.ReadOnly.Values).ToArray();
  foreach(var source in expected)
  {
   var state=roster.SingleOrDefault(r=>r.Entity.EntityId==source.EntityId)??throw new InvalidDataException("all31_roster_missing_source");var e=state.Entity;
   if(!NewAll31ClientSourceMatch.Matches(e,source))throw new InvalidDataException("all31_roster_source_identity");
  }
  string hint=all31JoinEpoch==position.MapEpoch?all31JoinInstance:"";
  if(all31JoinEpoch==position.MapEpoch&&all31JoinSubset!=all31MapRegistry.SubsetSha256)throw new InvalidDataException("all31_join_subset_mismatch");
  all31Scope=new(generation,position.ClientMapId,all31MapRegistry.RuntimeMapId,position.MapEpoch,position.Revision,hint);
  all31Client.Bind(all31Scope,all31MapRegistry,roster.Where(r=>all31MapRegistry.Candidates.ContainsKey(r.Entity.EntityId)).Select(r=>new NewAll31InitialLife(r.Entity.EntityId,r.Generation,r.Alive)));
  presentation.AdmitAll31Combat(all31MapRegistry);combatPendingAt=combatClock.GetTimestamp();
  if(GuideContext is{} guideContext)guide1203.ResumeAuthenticatedMap(guideContext);
 }
 private void AttackAll31Monster(uint entity)
 {
  if(preparedClient.Busy||observedPreparedClient.Busy||!PlayerHealthAllowsAction||!ready||position is null||all31Scope is null||all31MapRegistry is null||presentation is null||travelSent||commandRevision is not null||queuedMove is not null)return;
  if(all31MapRegistry.ReadOnly.ContainsKey(entity)){CloseNpc();status.Text=all31MapRegistry.ReadOnlyReason(entity);return;}
  bool allowed=!worldMap.IsOpen&&!npcView.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen;
  if(!RuntimeAttackPose(entity,out long? runtimePose)){status.Text="NEW野外AI：等待当前生命的最新服务器位置；未发送攻击";return;}
  var request=all31Client.TryAttack(all31Scope,entity,position.Revision,allowed,windupFeedbackNegotiated&&PlayerHealthAllowsAction?playerHealth.State?.LifeSequence??0:0);
  if(request is null){status.Text="NEW全图战斗：等待完整本图状态/上次响应或目标已死亡；未发送攻击";return;}
  request=request with{RuntimePoseRevision=runtimePose};
  CloseNpc();pendingPortal=null;presentation.SelectNewCombatTarget(entity);combatPendingAt=combatClock.GetTimestamp();ObserveAll31MotionIssued(request);ObserveAll31NumberIssued(request);RememberBasicAttackTarget(request);ObserveClickAttackIssued(request);_=connection.SendAsync(NewConfiguredAll31CombatProtocol.Attack,request);
 }
 private void AcceptAll31Health(NewConfiguredAll31HealthPage value)
 {
  if(options?.All31CombatEnabled!=true)throw new InvalidDataException("all31_health_mode");
  if(!ready||all31Scope is null||presentation is null||value.MapId!=all31Scope.MapId||value.MapEpoch!=all31Scope.MapEpoch)return;
  if(!all31Client.WaitingForHealth&&!all31Client.AttackPending)combatPendingAt=combatClock.GetTimestamp();
  long previousCombatRevision=all31Client.PublishedRevision;
  if(all31Client.AcceptHealth(all31Scope,value)){presentation.ApplyAll31CombatSnapshot(all31Scope.MapEpoch,all31Client.Published.Values.ToArray());ObserveAll31NumberHealth(value);ObservePlayerHealthWorld();ObserveFieldAiHealth();ObserveOrdinaryPoseHealth();ObserveAll31MotionHealth(new(value.Version,value.MapId,value.RuntimeMapId,value.MapEpoch,value.WorldRevision,value.CombatInstanceId,value.CombatRevision,value.RegistrySha256,value.MapSubsetSha256,value.Checkpoint,all31Client.Published.Values.OrderBy(r=>r.EntityId).ToArray()));if(all31Client.PublishedRevision>previousCombatRevision){manualLevel?.Cancel(true);manualLevel?.RequestRefresh();}var feedback=all31Client.TakeWindupFeedback(windupFeedbackNegotiated&&PlayerHealthAllowsAction?playerHealth.State?.LifeSequence??0:0);if(feedback is not null)status.Text=NewFieldWindupFeedback.Text(feedback);}
 }
 private void AcceptAll31Result(NewConfiguredAll31AttackResult value)
 {
  if(options?.All31CombatEnabled!=true)throw new InvalidDataException("all31_result_mode");
  if(all31Scope is null)return;if(all31Client.AcceptResult(all31Scope,value,windupFeedbackNegotiated,PlayerHealthAllowsAction?playerHealth.State?.LifeSequence??0:0)){ObserveAll31NumberResult(value);ObserveClickAttackResult(value);ObserveAll31MotionResult(value);status.Text="NEW全图战斗服务器："+(value.SourceDamageOutcome=="miss"?"未命中":value.Code)+"；HP/击杀仅以完整权威快照为准";}
 }
 private void ClearAll31Map(){RetireObservedPreparedStrike();RetirePreparedStrike();ClearOrdinaryPoseMap();ClearOrdinaryReaction();CancelClickAttack();ClearBasicAttackSelection();ClearFieldAiMap();ClearAll31Motion();all31Client.Reset();all31Scope=null;all31MapRegistry=null;}
}


