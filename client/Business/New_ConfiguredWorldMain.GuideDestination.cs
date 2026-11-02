using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewConfiguredGuideDestinationIntent guideDestination=new();
 private NewSourceTaskTrackerSnapshot? guideDestinationRow;
 private readonly NewConfiguredGuideDestinationReadGate guideDestinationRead=new();
 private NewConfiguredGuideDestinationOwner? GuideDestinationOwner(NewSourceTaskTrackerSnapshot row)
 {
  // Admission captured the authenticated identity. A later ordinary self-Move
  // may advance world revision before the manual ledger refreshes; that is not
  // transport/character/life retirement and must not manufacture a new owner.
  if(defaultGuide1206AdmittedOwner is not{} admitted||!defaultGenericNegotiated||!combatJoined||world is null||
   !connection.Connected||!ReferenceEquals(admitted.Transport,connection)||admitted.ConnectionGeneration!=guideServerGeneration||
   !connection.IsReceiveGeneration(admitted.TransportGeneration)||!OrdinaryLifeWorldCurrent||
   ordinaryLife.State is not{Hp:>0} life||!ordinaryLife.CanAct||life.Scope.CharacterId!=admitted.CharacterId||life.Scope.ConnectionGeneration!=admitted.ConnectionGeneration)return null;
  return new(admitted.Transport,admitted.TransportGeneration,generation,admitted.ConnectionGeneration,world,admitted.CharacterId,life.LifeSequence,row.DisplayOwner,life.Scope);
 }
 private bool GuideDestinationAvailable(NewSourceTaskTrackerSnapshot row)=>row is{Phase:"Active"}&&taskTrackerAdapter?.IsCurrent(row)==true&&
  defaultGenericNegotiated&&defaultGuide1206Binding is{} binding&&NewReviewedGuideClientSelection.Resolve(binding,row.QuestId,row.DefinitionSourceSha256) is{} definition&&position is{} p&&p.ClientMapId==definition.Target.MapId&&
  NpcApproachAdmitted&&OrdinaryLifeWorldCurrent&&ordinaryLife.CanAct&&!DefaultGenericMutationUnknown&&!NpcApproachModalOpen&&!InventoryOpen&&
  !travelSent&&pendingPortal is null&&npcClient.Pending is null&&GuideDestinationOwner(row) is not null;
 private bool CanGuideDestination(NewSourceTaskTrackerSnapshot row)=>DefaultGuide1206Context is{CanInteract:true}&&
  !guideDestination.HasPending&&commandRevision is null&&queuedMove is null&&GuideDestinationAvailable(row);
 private void RequestGuideDestination(NewSourceTaskTrackerSnapshot row)
 {
  if(!CanGuideDestination(row))return;
  // Retire old local interactions before capturing the new single ordinary Move.
  CloseNpc();CancelClickAttack();pendingPortal=null;
  if(!CanGuideDestination(row)||position is null||map is null||defaultGuide1206Binding is null||GuideDestinationOwner(row) is not{} owner)return;
  if(!map.TryConfiguredGuideDestination(defaultGuide1206Binding,row.QuestId,row.DefinitionSourceSha256,position,out var plan))
  {status.Text="任务地点没有当前同地图合法有界路线，或已在准确终点；未移动、未核验或提交任务。";return;}
  var issued=guideDestination.Begin(owner,position,plan,true);if(issued is null)return;guideDestinationRow=row;
  queuedMove=(issued.Request.TargetX,issued.Request.TargetZ);FlushMove();
  if(commandEpoch!=issued.Request.MapEpoch||commandRevision!=issued.Request.Revision||queuedMove is not null){CancelGuideDestination();return;}
  status.Text="NEW 正在步行前往来源任务地点；到达由服务器核验，不自动接取、提交或发奖。Esc/新输入仅取消本地意图，不停止已发送步行。";
 }
 private void CancelGuideDestination(){guideDestination.Cancel();guideDestinationRow=null;}
 private void ObserveGuideDestinationInput(InputEvent input)
 {
  if(!guideDestination.HasPending)return;
  bool cancel=input is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left or MouseButton.Right or MouseButton.Middle}||input is InputEventScreenTouch{Pressed:true}||
   input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape or Key.Space or Key.M or Key.Key1 or Key.Kp1};
  if(!cancel)return;CancelGuideDestination();
  if(input is InputEventKey{Keycode:Key.Escape or Key.Space})status.Text="已取消地点步行的本地意图；已发送步行仍由服务器处理，不会自动提交任务。";
 }
 private bool GuideDestinationMotionSettled(NewConfiguredWorldPosition p)=>ordinaryMotionWire.Negotiated&&ordinaryMotionWire.Matches(MotionReceiveLease())&&ordinaryMotionWire.Owner is{} motionOwner&&
  ReferenceEquals(ordinaryMotionActor,hero)&&ordinaryMotionActor is not null&&GodotObject.IsInstanceValid(ordinaryMotionActor)&&ordinaryMotionActor.AuthoritativeMotionArrivedAt(motionOwner,p.Revision,p.X,p.Z);
 private void RefreshGuideDestinationLedger()
 {
  if(taskTrackerAdapter?.Current is not{Phase:"Active"} row||position is not{} p||GuideDestinationOwner(row) is not{} owner)
  {guideDestinationRead.Retire();return;}
  bool eligible=GuideDestinationAvailable(row)&&commandRevision is null&&queuedMove is null;
  if(guideDestinationRead.TryRequest(owner,defaultGuide1206Binding,p,eligible,GuideDestinationMotionSettled(p),manualLevel.AuthenticatedCharacterId is null))manualLevel.RequestRefresh();
 }
 private void TickGuideDestination()
 {
  RefreshGuideDestinationLedger();
  if(!guideDestination.HasPending){guideDestinationRow=null;return;}
  if(guideDestinationRow is not{} row||position is not{} p||GuideDestinationOwner(row) is not{} owner){CancelGuideDestination();return;}
  bool settled=GuideDestinationMotionSettled(p);
  if(guideDestination.Observe(owner,defaultGuide1206Binding,p,GuideDestinationAvailable(row),commandRevision is not null||queuedMove is not null,settled))
  { // The separately owned settled gate may refresh only the readonly ledger.
   status.Text="已走到来源任务地点；进度仍以服务器核验为准。请显式回访任务NPC核验和提交，未自动发奖。";}
  if(!guideDestination.HasPending)guideDestinationRow=null;
 }
}
