using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 readonly NewRecordedKillNavigationIntent recordedKillApproach=new();
 bool IsRecordedKillTarget(NewRecordedQuestLogRow row)=>row is{QuestId:1205 or 1208,Primitive:"Kill",Category:"Accepted",Progress:>=0 and <3,TargetCount:3,RewardReceiptVerified:false,ExecutionEnabled:false}&&
  defaultGuide1206Binding is{} binding&&binding.FourTaskPresentation.KillDefinitions.Any(d=>d.QuestId==row.QuestId&&d.SourceSha256==row.DefinitionSourceSha256);
 bool RecordedKillMayContinue=>taskNavigation.KillTarget&&NpcApproachAdmitted&&!RecordedQuestJournalOpen&&!NpcApproachModalOpen&&!InventoryOpen&&!DefaultGenericMutationUnknown&&
  !trainingEquipment.OutcomeUnknown&&!trainingEquipment.MutationPending&&!trainingEquipment.Faulted&&!travelSent&&pendingPortal is null&&npcClient.Pending is null&&ordinaryPoseNegotiated&&all31Client.Ready;
 NewRecordedKillCandidate? CurrentRecordedKillCandidate(NewRecordedKillSource source)
 {
  if(position?.ClientMapId!=source.MapId||all31MapRegistry is null||!all31MapRegistry.Candidates.TryGetValue(source.EntityId,out var registered)||
   registered.EntityId!=source.EntityId||registered.SpawnId!=source.SpawnId||registered.MapId!=source.MapId||registered.PrototypeId!=source.PrototypeId||registered.CanonicalDecodedSpawnSha256!=source.SourceSha256||
   !all31Client.Published.TryGetValue(source.EntityId,out var health)||health.Hp<=0||CurrentOrdinaryPoseOwner is not{} poseOwner)return null;
  var matches=roster.Where(r=>r.Entity.EntityId==source.EntityId).ToArray();if(matches.Length!=1)return null;var r=matches[0];var e=r.Entity;
  if(!r.Alive||r.Generation!=health.Generation||!NewRecordedKillNavigationIntent.SourceHashesMatch(source,registered.CanonicalDecodedSpawnSha256,registered.BinarySpawnRowSha256,e.SourceRecordSha256)||!NewAll31ClientSourceMatch.Matches(e,registered)||
   !ordinaryPose.TryPose(poseOwner,source.EntityId,health.Generation,health.TargetRevision,FieldAiNow,out var pose,out _)||pose is null)return null;
  var current=new NewRecordedKillCandidate(source,health.Generation,health.TargetRevision,pose.LifeId,health.Hp,pose.X,pose.Y,pose.Z);return NewRecordedKillNavigationIntent.Valid(current)?current:null;
 }
 void BeginRecordedKillApproach()
 {
  if(!RecordedKillMayContinue||RecordedQuestJournalContext is not{} context||position is not{} p||map is null||defaultGuide1206Binding is null||commandRevision is not null||queuedMove is not null||taskNavigation.SelectedFact is not{} selected||!taskNavigation.BeginKill())
  {CancelRecordedTaskNavigation();return;}
  try
  {
   // Parse only the already compiled/verified deployment, once per explicit navigation.
   var sources=NewRecordedKillNavigationIntent.Sources(defaultGuide1206Binding.DeploymentJson,selected.QuestId,selected.DefinitionSourceSha256);
   var candidates=sources.Select(CurrentRecordedKillCandidate).OfType<NewRecordedKillCandidate>().ToArray();
   if(!recordedKillApproach.Begin(context,p,sources,candidates)){EndRecordedKillNavigation(false);return;}
   status.Text="NEW正在检查本次最多4个来源怪物路线；仅靠近，不自动攻击。可能遭到原怪物反击。";
  }
  catch(Exception e)when(e is InvalidDataException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException)
  {EndRecordedKillNavigation(false);}
 }
 void TickRecordedKillApproach(NewRecordedQuestJournalContext context)
 {
  if(!RecordedKillMayContinue||position is not{} p||map is null){CancelRecordedTaskNavigation();return;}
  if(!recordedKillApproach.Moving)
  {
   if(commandRevision is not null||queuedMove is not null||!recordedKillApproach.TryNext(context,p,out var candidate)||candidate is null){EndRecordedKillNavigation(false);return;}
   // Exactly one native planner invocation per Tick and <=4 candidates total.
   // Never call RequestClickAttack/TickClickAttack; they intentionally attack.
   if(CurrentRecordedKillCandidate(candidate.Source)!=candidate){CancelRecordedTaskNavigation();status.Text="NEW候选怪物状态已变化；已退休导航，不改选目标或追击。";return;}
   if(!map.TryConfiguredClickAttackPath(p,candidate.X,candidate.Z,out double x,out double z))return;
   if(CurrentRecordedKillCandidate(candidate.Source)!=candidate){CancelRecordedTaskNavigation();return;}
   if(x==p.X&&z==p.Z){EndRecordedKillNavigation(GuideDestinationMotionSettled(p));return;} // Already at exact native endpoint: no synthetic Move.
   if(!recordedKillApproach.BindMove(context,p,candidate,x,z)){CancelRecordedTaskNavigation();return;}
   queuedMove=(x,z);FlushMove();
   if(commandEpoch!=p.MapEpoch||commandRevision!=p.Revision||queuedMove is not null){CancelRecordedTaskNavigation();return;}
   status.Text="NEW正在靠近已选来源怪物；不会自动攻击或追击。怪物可能反击；取消只停止后续步骤，不撤回已发移动。";return;
  }
  var selected=recordedKillApproach.Selected;var target=selected is null?null:CurrentRecordedKillCandidate(selected.Source);
  if(recordedKillApproach.Observe(context,p,target,RecordedKillMayContinue,commandRevision is not null||queuedMove is not null,GuideDestinationMotionSettled(p)))
  {EndRecordedKillNavigation(true);return;}
  if(!recordedKillApproach.Active){CancelRecordedTaskNavigation();status.Text="NEW怪物导航已退休：目标、身份、路线或时限变化；不追击、不攻击，已发移动不回滚。";}
 }
 void EndRecordedKillNavigation(bool arrived)
 {CancelRecordedTaskNavigation();status.Text=arrived?"NEW已到所选来源怪物附近；导航结束，未攻击或执行任务。请自行决定后续操作，仍可能受到怪物反击。":"NEW本次有界候选没有确认可达路线；不代表全部来源怪物不可达。未自动攻击，请手动选择。";}
}
