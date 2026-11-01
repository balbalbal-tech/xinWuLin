using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 readonly NewRecordedTaskNavigationIntent taskNavigation=new();
 NewTalkFamilyDisplayNpc? taskNavigationTarget;
 NewConfiguredEntityState? taskNavigationNpc;
 long taskNavigationApproachId;
 int taskNavigationOwnCall;
 NewRecordedQuestJournalContext? TaskNavigationLifecycle
 {
  get
  {
   if(exiting||!connection.Connected||position is not{} p||ordinaryLife.State is not{Hp:>0} life||lobbyAdmittedCharacter is not{} c||c.CharacterId!=ordinaryLifeCharacter||life.Scope.CharacterId!=c.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration)return null;
   var lease=connection.CaptureReceiveLease();return lease.CanDrain?new(connection,generation,lease.Generation,new(c.CharacterId,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision,life.LifeSequence)):null;
  }
 }
 bool CanNavigateRecordedTask(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(RecordedQuestJournalContext is not{} owner||!ReferenceEquals(recordedQuestLog.Display(owner),reply)||recordedQuestLog.Pending||DefaultGenericMutationUnknown||trainingEquipment.OutcomeUnknown||trainingEquipment.MutationPending||trainingEquipment.Faulted||GenericTalkOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||npcClient.Pending is not null||commandRevision is not null||queuedMove is not null||defaultGuide1206Binding is null)return false;
  var definition=defaultGuide1206Binding.FourTaskPresentation.TalkInput.Definitions.SingleOrDefault(x=>x.QuestId==1204);
  return definition is not null&&NewRecordedTaskNavigationIntent.Row(row,definition.SourceSha256)&&definition.Verifier is{MapId:1,EntityId:100013421,SpawnId:13421,PrototypeId:1003,SourceSha256:"5b0f13baf1c6ff6fd3c7534e6d85d0a3616033a5b3e2a76fde0ed018deb5d762"}&&reply.Scope?.DeploymentSha256==defaultGuide1206Binding.DeploymentIdentity;
 }
 void StartRecordedTaskNavigation(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(!CanNavigateRecordedTask(reply,row)||RecordedQuestJournalContext is not{} owner||position is not{} p)return;
  var definition=defaultGuide1206Binding!.FourTaskPresentation.TalkInput.Definitions.Single(x=>x.QuestId==1204);
  var choices=portals.Where(x=>x.Available&&x.Portal.SourceClientMapId==p.ClientMapId&&x.Portal.TargetClientMapId==1&&x.Portal.Rule=="NEW-configured-map-guide-network-v1"&&FieldPortalMemberAllowed(x.Portal)).ToArray();
  if(p.ClientMapId!=1&&choices.Length!=1){status.Text="NEW任务导航：当前没有唯一已准入的来源引路人；未发送传送。";return;}
  CancelRecordedTaskNavigation();
  if(!taskNavigation.Start(owner,reply,definition.SourceSha256,defaultGuide1206Binding.DeploymentIdentity,p.ClientMapId==1?"":choices[0].Portal.Key))return;
  taskNavigationTarget=definition.Verifier;
  taskNavigationOwnCall++;
  try
  {
   CloseRecordedQuestJournal(false);CancelClickAttack();ClearBasicAttackSelection();CancelNpcApproach();CloseNpc();
   if(p.ClientMapId!=1){var portal=choices[0].Portal;SelectPortal(new(portal.Key,portal.SourceClientMapId,portal.SpawnId,p.MapEpoch));if(pendingPortal!=portal.Key){CancelRecordedTaskNavigation();return;}}
  }
  finally{taskNavigationOwnCall--;}
  status.Text="NEW任务导航：仅前往来源NPC，不执行任务；60秒内未到达即停止续行。新点击/Esc取消后续导航，已启动的行走或原传送流程仍继续处理。";
 }
 void CancelRecordedTaskNavigation()
 {
  bool ownApproach=taskNavigationApproachId!=0;
  bool hidden=recordedQuestLog.HasContext&&!recordedQuestLog.IsOpen;
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.GuideApproach&&pendingPortal==taskNavigation.PortalKey&&!travelSent)pendingPortal=null;
  taskNavigation.Cancel();taskNavigationTarget=null;taskNavigationNpc=null;taskNavigationApproachId=0;
  if(ownApproach){npcApproach.Cancel();npcApproachEntityId=0;}
  if(hidden)recordedQuestLog.Close();
 }
 void ObserveTaskNavigationInput(InputEvent input)
 {
  if(!taskNavigation.Active)return;
  if(input is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left or MouseButton.Right or MouseButton.Middle}||input is InputEventScreenTouch{Pressed:true}||input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape or Key.Space or Key.M or Key.Key1 or Key.Kp1})
  {CancelRecordedTaskNavigation();status.Text="已取消后续任务导航；已启动的行走或原传送流程仍继续，不会回滚。";}
 }
 bool ObserveTaskNavigationPosition(NewConfiguredWorldPosition next)
 {
  if(!taskNavigation.Active)return false;
  if(TaskNavigationLifecycle is not{} old){CancelRecordedTaskNavigation();return false;}
  var owner=old with{Owner=old.Owner with{MapId=next.ClientMapId,MapEpoch=next.MapEpoch,WorldRevision=next.Revision}};
  if(!taskNavigation.Arrive(owner)){CancelRecordedTaskNavigation();return false;}return true;
 }
 void TickRecordedTaskNavigation()
 {
  if(!taskNavigation.Active)return;
  if(TaskNavigationLifecycle is not{} lifecycle||!taskNavigation.Tick(lifecycle)){CancelRecordedTaskNavigation();status.Text="NEW任务导航已结束：身份/生命/范围变化或60秒期限已到；不追加步骤，已启动的原传送流程仍继续。";return;}
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.GuideApproach)
  {if(!travelSent&&pendingPortal!=taskNavigation.PortalKey)CancelRecordedTaskNavigation();return;}
  if(taskNavigation.Stage is NewRecordedTaskNavigationIntent.Phase.TravelStarted or NewRecordedTaskNavigationIntent.Phase.TravelAttempted)return;
  if(RecordedQuestJournalContext is not{} owner||!NpcApproachAdmitted)return;
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.AwaitEntry)
  {
   recordedQuestLog.Activate(owner,NewRecordedQuestLogProtocol.Mode,defaultGuide1206Binding!.DeploymentIdentity,RecordedQuestJournalDefinitions(),show:false);
   var request=recordedQuestLog.Read(owner);
   if(request is null||!taskNavigation.BindRead(request)){CancelRecordedTaskNavigation();return;}
   _=SendRecordedQuestJournal(owner,request);return;
  }
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.FreshRead)
  {
   recordedQuestLog.Tick(owner);
   if(recordedQuestLog.Pending)return;
   if(recordedQuestLog.Display(owner) is not{} reply||!taskNavigation.AcceptRead(reply)){CancelRecordedTaskNavigation();status.Text="NEW任务导航：新地图任务记录未确认或已变化，已停止续行。";return;}
   recordedQuestLog.Close();BeginRecordedTaskNpcApproach();return;
  }
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.NpcApproach&&(!TaskNavigationNpcCurrent()||taskNavigationApproachId!=0&&!npcApproach.HasPending))CancelRecordedTaskNavigation();
 }
 bool TaskNavigationNpcCurrent()=>taskNavigation.Active&&taskNavigationTarget is{} source&&taskNavigationNpc is{} held&&roster.Any(x=>x.Alive&&x.Generation==held.Generation&&x.Entity==held.Entity&&TaskNavigationNpcMatches(source,x));
 static bool TaskNavigationNpcMatches(NewTalkFamilyDisplayNpc s,NewConfiguredEntityState n)
 {var e=n.Entity;return n.Alive&&n.Generation>0&&e.IsNpc&&e.EntityId==s.EntityId&&e.SourceId==s.SpawnId&&e.PrototypeId==s.PrototypeId&&e.ClientMapId==s.MapId&&e.SourceRecordSha256==s.SourceSha256&&e.Name==s.Name&&e.X==s.X&&e.Y==s.Y&&e.Z==s.Z&&e.Heading==s.Heading;}
 void BeginRecordedTaskNpcApproach()
 {
  if(taskNavigationTarget is not{} source||position is not{} p||map is null||commandRevision is not null||queuedMove is not null||CurrentNpcApproachOwner() is not{} owner){CancelRecordedTaskNavigation();return;}
  var matches=roster.Where(x=>TaskNavigationNpcMatches(source,x)).ToArray();
  if(matches.Length!=1){CancelRecordedTaskNavigation();return;}var target=matches[0];taskNavigationNpc=target;
  double dx=p.X-target.Entity.X,dz=p.Z-target.Entity.Z;
  if(dx*dx+dz*dz<=1.5*1.5){if(!ordinaryMotionWire.Negotiated||GuideDestinationMotionSettled(p))CompleteRecordedTaskNavigation();else{CancelRecordedTaskNavigation();status.Text="NEW任务导航：已在来源NPC附近但现有行走尚未停稳；不追加任务操作。";}return;}
  if(!map.TryConfiguredNpcApproachWithinContact(p,target,1.5,out var plan)){CancelRecordedTaskNavigation();status.Text="NEW任务导航：来源导航没有有界可达路线；请手动前往。";return;}
  var issued=npcApproach.Begin(owner,p,target,plan);if(issued is null){CancelRecordedTaskNavigation();return;}
  taskNavigationApproachId=issued.IntentId;npcApproachEntityId=target.Entity.EntityId;
  queuedMove=(issued.Request.TargetX,issued.Request.TargetZ);FlushMove();
  if(commandEpoch!=issued.Request.MapEpoch||commandRevision!=issued.Request.Revision||queuedMove is not null)CancelRecordedTaskNavigation();
 }
 void CompleteRecordedTaskNavigation()
 {CancelRecordedTaskNavigation();status.Text="NEW已到来源任务NPC附近；导航结束。未核验、对白、接取或提交任务，请自行选择后续操作。";}
}
