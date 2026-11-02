using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Independent UX instance and display token. Never counterfeit a TaskTracker row
 // or relax its IsCurrent/CanInteract checks to obtain a route.
 readonly NewConfiguredGuideDestinationIntent recordedGuideApproach=new();
 readonly NewConfiguredGuideDestinationReadGate recordedGuideLedger=new();
 object? recordedGuideDisplayOwner;
 NewGuide1206BindingInput? recordedGuideBinding;
 NewGuide1206DisplayDefinition? SelectedRecordedGuide()=>taskNavigation.SelectedFact is{} fact?NewReviewedGuideClientSelection.Resolve(defaultGuide1206Binding,fact.QuestId,fact.DefinitionSourceSha256):null;
 bool IsRecordedGuideLandmark(NewRecordedQuestLogRow row)=>row is{Primitive:"Guide",Category:"Accepted",Progress:0,TargetCount:1,RewardReceiptVerified:false,ExecutionEnabled:false}&&NewReviewedGuideClientSelection.Resolve(defaultGuide1206Binding,row.QuestId,row.DefinitionSourceSha256) is not null;
 bool RecordedGuideAtExactTarget()=>SelectedRecordedGuide() is{} definition&&position is{} p&&
  p.ClientMapId==definition.Target.MapId&&p.X==definition.Target.X&&p.Z==definition.Target.Z&&commandRevision is null&&queuedMove is null&&GuideDestinationMotionSettled(p);
 NewConfiguredGuideDestinationOwner? RecordedGuideOwner()
 {
  if(recordedGuideDisplayOwner is null||world is null||RecordedQuestJournalContext is not{} context||ordinaryLife.State is not{Hp:>0} life||!ordinaryLife.CanAct)return null;
  return new(context.Transport,context.ReceiveGeneration,(int)context.LocalGeneration,context.Owner.ConnectionGeneration,world,context.Owner.CharacterId,context.Owner.LifeSequence,recordedGuideDisplayOwner,life.Scope);
 }
 bool RecordedGuideMayContinue=>taskNavigation.GuideLandmark&&NpcApproachAdmitted&&!RecordedQuestJournalOpen&&!NpcApproachModalOpen&&!InventoryOpen&&!DefaultGenericMutationUnknown&&
  !trainingEquipment.OutcomeUnknown&&!trainingEquipment.MutationPending&&!trainingEquipment.Faulted&&!travelSent&&pendingPortal is null&&npcClient.Pending is null;
 void CancelRecordedGuideNavigation(){recordedGuideApproach.Cancel();recordedGuideLedger.Retire();recordedGuideDisplayOwner=null;recordedGuideBinding=null;}
 void BeginRecordedGuideApproach()
 {
  if(!RecordedGuideMayContinue||position is not{} p||map is null||defaultGuide1206Binding is null||commandRevision is not null||queuedMove is not null||!taskNavigation.BeginLandmark())
  {CancelRecordedTaskNavigation();return;}
  recordedGuideDisplayOwner=new();recordedGuideBinding=defaultGuide1206Binding;
  if(RecordedGuideOwner() is not{} owner||taskNavigation.SelectedFact is not{} selected||!map.TryConfiguredGuideDestination(recordedGuideBinding,selected.QuestId,selected.DefinitionSourceSha256,p,out var plan))
  {CancelRecordedTaskNavigation();status.Text="NEW任务地点没有当前合法有界路线，或已在端点但尚未确认；未伪造行走/到达/进度。";return;}
  var issued=recordedGuideApproach.Begin(owner,p,plan,true);
  if(issued is null){CancelRecordedTaskNavigation();return;}
  queuedMove=(issued.Request.TargetX,issued.Request.TargetZ);FlushMove();
  if(commandEpoch!=issued.Request.MapEpoch||commandRevision!=issued.Request.Revision||queuedMove is not null){CancelRecordedTaskNavigation();return;}
  status.Text="NEW正在前往来源任务地点；到达可能由服务器自然记录进度，不自动核验或提交。取消仅停止后续步骤，不撤回已启动行走。";
 }
 void TickRecordedGuideApproach(NewRecordedQuestJournalContext context)
 {
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.ArrivalRead)
  {
   recordedQuestLog.Tick(context);if(recordedQuestLog.Pending)return;
   if(recordedQuestLog.Display(context) is{} reply)FinishRecordedGuideObservation(reply);
   else{CancelRecordedTaskNavigation();status.Text="已到任务地点，但进度读取未确认；请显式刷新日志。不会重试移动或任务操作。";}
   return;
  }
  if(position is not{} p||RecordedGuideOwner() is not{} owner||!ReferenceEquals(recordedGuideBinding,defaultGuide1206Binding)||SelectedRecordedGuide() is null)
  {CancelRecordedTaskNavigation();return;}
  bool settled=GuideDestinationMotionSettled(p);
  if(recordedGuideApproach.Observe(owner,recordedGuideBinding,p,RecordedGuideMayContinue,commandRevision is not null||queuedMove is not null,settled))
  {
   // The existing server may already have atomically recorded GuideVisit before
   // this settled State arrived. A new readonly journal, not visual proximity,
   // establishes what it actually recorded. Exactly one attempt, no retries.
   if(recordedGuideLedger.TryRequest(owner,recordedGuideBinding,p,true,settled,manualLevel.AuthenticatedCharacterId is null))manualLevel.RequestRefresh();
   recordedQuestLog.Activate(context,NewRecordedQuestLogProtocol.Mode,defaultGuide1206Binding!.DeploymentIdentity,RecordedQuestJournalDefinitions(),show:false);
   var request=recordedQuestLog.Read(context);
   if(request is null||!taskNavigation.BindArrivalRead(request)){CancelRecordedTaskNavigation();return;}
   _=SendRecordedQuestJournal(context,request);return;
  }
  if(!recordedGuideApproach.HasPending){CancelRecordedTaskNavigation();status.Text="NEW任务地点导航已退休；未确认到达，不追加任务操作。";}
 }
 void FinishRecordedGuideObservation(NewRecordedQuestLogReply reply)
 {
  // Also handles AlreadyAtTarget using its sole fresh read: never issue a
  // synthetic no-op Move to force a Visit or claim unobserved progress.
  string? result=RecordedGuideAtExactTarget()?taskNavigation.ObserveGuideArrival(reply):null;
  CancelRecordedTaskNavigation();
  status.Text=result=="Ready"?"NEW已到来源任务地点；服务器已确认进度1/1待提交。未自动提交或发奖，请自行选择后续操作。":
   result=="Active"?"NEW已在来源任务地点，但服务器记录仍为进度0/1；到达效果未确认，不自动重试。":
   "NEW任务地点进度未确认或来源状态已变化；已停止续行，请显式刷新日志。";
 }
}
