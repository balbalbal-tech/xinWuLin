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
 NewTalkFamilyDisplayNpc? ResolveRecordedTaskNavigationTarget(NewRecordedQuestLogRow row,out string source)
 {
  source="";NewTalkFamilyDisplayNpc? npc=null;
  if((row.QuestId is 1205 or 1206 or 1208 or 1209)&&row.Category=="Accepted")return null;
  if(defaultGuide1206Binding is not{} binding)return null;
  if(row.QuestId is 1204 or 1207){var d=binding.FourTaskPresentation.TalkInput.Definitions.SingleOrDefault(x=>x.QuestId==row.QuestId);if(d is not null){source=d.SourceSha256;npc=d.Verifier;}}
  else if(row.QuestId is 1205 or 1208){var d=binding.FourTaskPresentation.KillDefinitions.SingleOrDefault(x=>x.QuestId==row.QuestId);if(d is not null){source=d.SourceSha256;npc=d.Verifier;}}
  else if(NewReviewedGuideTaskPolicy.IsGuide(row.QuestId)){var d=NewReviewedGuideClientSelection.Resolve(binding,row.QuestId,row.DefinitionSourceSha256);if(d is not null){source=d.SourceSha256;npc=d.Verifier;}}
  if(npc is null||!NewRecordedTaskNavigationIntent.Row(row,source)||npc.MapId!=1)return null;
  // Exact compiled source verifiers, not a prototype-only target or task authority.
  return row.QuestId switch
  {
   1204 or 1205 when npc is{EntityId:100013421,SpawnId:13421,PrototypeId:1003,SourceSha256:"5b0f13baf1c6ff6fd3c7534e6d85d0a3616033a5b3e2a76fde0ed018deb5d762"}=>npc,
   1206 or 1209 when npc is{EntityId:100013548,SpawnId:13548,PrototypeId:1067,SourceSha256:"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94"}=>npc,
   1207 or 1208 when npc is{EntityId:100013422,SpawnId:13422,PrototypeId:1004,SourceSha256:"dca16f42426c2d869d30af10d40f00f0456e2fb669eda83ba31ed2915cb09b65"}=>npc,
   _=>null
  };
 }
 bool CanNavigateRecordedTask(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(RecordedQuestJournalContext is not{} owner||!ReferenceEquals(recordedQuestLog.Display(owner),reply)||!reply.Rows.Contains(row)||recordedQuestLog.Pending||DefaultGenericMutationUnknown||trainingEquipment.OutcomeUnknown||trainingEquipment.MutationPending||trainingEquipment.Faulted||GenericTalkOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||npcClient.Pending is not null||commandRevision is not null||queuedMove is not null||defaultGuide1206Binding is null)return false;
  return (ResolveRecordedTaskNavigationTarget(row,out _) is not null||IsRecordedGuideLandmark(row)||IsRecordedKillTarget(row))&&reply.Scope?.DeploymentSha256==defaultGuide1206Binding.DeploymentIdentity;
 }
 void StartRecordedTaskNavigation(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(!CanNavigateRecordedTask(reply,row)||RecordedQuestJournalContext is not{} owner||position is not{} p)return;
  var target=ResolveRecordedTaskNavigationTarget(row,out string sourceSha);bool landmark=IsRecordedGuideLandmark(row),kill=IsRecordedKillTarget(row);if(target is null&&!landmark&&!kill)return;if(landmark)sourceSha=NewReviewedGuideClientSelection.Resolve(defaultGuide1206Binding,row.QuestId,row.DefinitionSourceSha256)!.SourceSha256;if(kill)sourceSha=defaultGuide1206Binding!.FourTaskPresentation.KillDefinitions.Single(d=>d.QuestId==row.QuestId).SourceSha256;
  var choices=portals.Where(x=>x.Available&&x.Portal.SourceClientMapId==p.ClientMapId&&x.Portal.TargetClientMapId==1&&x.Portal.Rule=="NEW-configured-map-guide-network-v1"&&FieldPortalMemberAllowed(x.Portal)).ToArray();
  if(p.ClientMapId!=1&&choices.Length!=1){status.Text="NEW任务导航：当前没有唯一已准入的来源引路人；未发送传送。";return;}
  CancelRecordedTaskNavigation();
  if(!taskNavigation.Start(owner,reply,sourceSha,defaultGuide1206Binding!.DeploymentIdentity,p.ClientMapId==1?"":choices[0].Portal.Key,row.QuestId))return;
  taskNavigationTarget=target;
  taskNavigationOwnCall++;
  try
  {
   CloseRecordedQuestJournal(false);CancelClickAttack();ClearBasicAttackSelection();CancelNpcApproach();CloseNpc();
   if(p.ClientMapId!=1){var portal=choices[0].Portal;SelectPortal(new(portal.Key,portal.SourceClientMapId,portal.SpawnId,p.MapEpoch));if(pendingPortal!=portal.Key){CancelRecordedTaskNavigation();return;}}
  }
  finally{taskNavigationOwnCall--;}
  status.Text=(kill?"NEW任务导航：仅靠近来源怪物，不自动攻击或追击；可能遭到原怪物反击。":landmark?"NEW任务导航：前往来源地点，服务器可能自然记录进度；不自动核验、提交或发奖。":"NEW任务导航：仅前往来源NPC，不执行任务。")+"60秒内未到达即停止续行；新点击/Esc取消后续步骤，已启动的行走或原传送流程仍继续处理。";
 }
 void CancelRecordedTaskNavigation()
 {
  bool ownApproach=taskNavigationApproachId!=0;
  bool hidden=recordedQuestLog.HasContext&&!recordedQuestLog.IsOpen;
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.GuideApproach&&pendingPortal==taskNavigation.PortalKey&&!travelSent)pendingPortal=null;
  CancelRecordedGuideNavigation();recordedKillApproach.Cancel();taskNavigation.Cancel();taskNavigationTarget=null;taskNavigationNpc=null;taskNavigationApproachId=0;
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
  var stopReason=NewRecordedTaskNavigationIntent.StopReason.ScopeChanged;
  if(TaskNavigationLifecycle is not{} lifecycle||!taskNavigation.Tick(lifecycle,out stopReason))
  {
   CancelRecordedTaskNavigation();
   status.Text=(stopReason switch
   {
    NewRecordedTaskNavigationIntent.StopReason.DeadlineExpired=>"NEW任务导航：60秒期限已到，已停止本地续行。",
    NewRecordedTaskNavigationIntent.StopReason.ClockUnconfirmed=>"NEW任务导航：计时未确认，已停止本地续行。",
    _=>"NEW任务导航：当前角色、生命或地图范围已变化，已停止本地续行。"
   })+"已发送的移动或原传送流程仍继续，不撤回、不自动重试。";return;
  }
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
   if(recordedQuestLog.Display(owner) is{} atTarget&&taskNavigation.GuideLandmark&&RecordedGuideAtExactTarget()){FinishRecordedGuideObservation(atTarget);return;}
   if(recordedQuestLog.Display(owner) is not{} reply||!taskNavigation.AcceptRead(reply)){CancelRecordedTaskNavigation();status.Text="NEW任务导航：新地图任务记录未确认或已变化，已停止续行。";return;}
   recordedQuestLog.Close();if(taskNavigation.GuideLandmark)BeginRecordedGuideApproach();else if(taskNavigation.KillTarget)BeginRecordedKillApproach();else BeginRecordedTaskNpcApproach();return;
  }
  if(taskNavigation.Stage==NewRecordedTaskNavigationIntent.Phase.KillApproach){TickRecordedKillApproach(owner);return;}
  if(taskNavigation.Stage is NewRecordedTaskNavigationIntent.Phase.LandmarkApproach or NewRecordedTaskNavigationIntent.Phase.ArrivalRead){TickRecordedGuideApproach(owner);return;}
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
