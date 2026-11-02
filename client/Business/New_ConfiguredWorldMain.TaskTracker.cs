using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewSourceTaskTrackerView? taskTracker;
 private DefaultTaskTrackerAdapter? taskTrackerAdapter;
 private readonly NewTaskTrackerApproachContinuation trackerApproach=new();
 private sealed class DefaultTaskTrackerAdapter:INewSourceTaskTrackerAdapter,INewSourceTaskDestinationAdapter
 {
  internal NewConfiguredEntityState? Npc;internal bool Kill;
  internal Func<bool> OwnerCurrent=()=>false,Allowed=()=>false;internal Action Inspect=()=>{};
  internal Func<NewSourceTaskTrackerSnapshot,bool> DestinationAllowed=_=>false;internal Action<NewSourceTaskTrackerSnapshot> DestinationRequest=_=>{};
  public bool CanGoToLocation(NewSourceTaskTrackerSnapshot row)=>IsCurrent(row)&&DestinationAllowed(row);
  public void RequestGoToLocation(NewSourceTaskTrackerSnapshot row){if(CanGoToLocation(row))DestinationRequest(row);}
  public NewSourceTaskTrackerSnapshot? Current{get;private set;}
  internal void Admit(NewSourceTaskTrackerSnapshot row,NewConfiguredEntityState npc,bool kill,Func<bool> owner)
  {Current=row with{DisplayOwner=new()};Npc=npc;Kill=kill;OwnerCurrent=owner;}
  public bool IsCurrent(NewSourceTaskTrackerSnapshot row)
  {if(!OwnerCurrent()){Retire();return false;}return ReferenceEquals(Current,row);}
  public bool CanInspect(NewSourceTaskTrackerSnapshot row)=>IsCurrent(row)&&Allowed();
  public void RequestInspect(NewSourceTaskTrackerSnapshot row){if(CanInspect(row))Inspect();}
  internal void ReadRetired(uint quest)
  {if(Current is{} s&&s.QuestId==quest&&IsCurrent(s))Current=s with{DisplayRevision=s.DisplayRevision+1};}
  internal void Completed(uint quest){if(Current?.QuestId==quest)Retire();}
  internal void Retire(){Current=null;Npc=null;OwnerCurrent=()=>false;}
 }
 private void CreateTaskTracker(CanvasLayer canvas)
 {
  taskTracker=new(){ZIndex=1100};canvas.AddChild(taskTracker);taskTrackerAdapter=new(){Allowed=TaskTrackerCanRequest,Inspect=RequestTaskTrackerInspect,DestinationAllowed=CanGuideDestination,DestinationRequest=RequestGuideDestination};
  defaultGenericView.ConfigureTracker((row,npc)=>AdmitTaskTracker(row,npc,false),RetireTrackedQuest,RetryTaskTrackerRead);
  defaultKillView.ConfigureTracker((row,npc)=>AdmitTaskTracker(row,npc,true),RetireTrackedQuest,RetryTaskTrackerRead);
  defaultGuide1206View.ConfigureTracker((row,npc)=>AdmitTaskTracker(row,npc,false),RetireTrackedQuest,RetryTaskTrackerRead);
 }
 private void AdmitTaskTracker(NewSourceTaskTrackerSnapshot row,NewConfiguredEntityState npc,bool kill)
 {
  if(taskTrackerAdapter is null||DefaultGenericContext is not{} context||!context.CanInteract||!ordinaryLife.CanAct||ordinaryLife.State is not{} life)return;
  var heldLifeScope=life.Scope;long heldLifeSequence=life.LifeSequence;
  var transport=context.Transport;int receive=context.TransportGeneration;long server=context.ConnectionGeneration;int own=generation;string character=context.CharacterId;long epoch=context.Position.MapEpoch;uint mapId=context.Position.ClientMapId;
  taskTrackerAdapter.Admit(row,npc,kill,()=>!exiting&&defaultGenericNegotiated&&own==generation&&ReferenceEquals(transport,connection)&&connection.Connected&&connection.IsReceiveGeneration(receive)&&
   ordinaryLife.Matches(own,transport,receive)&&TaskTrackerLifeIdentityCurrent(ordinaryLife.State,heldLifeScope,heldLifeSequence)&&heldLifeScope.CharacterId==character&&guideServerGeneration==server&&position is{} current&&current.MapEpoch==epoch&&current.ClientMapId==mapId&&roster.Any(x=>x.Alive&&x.Generation==npc.Generation&&x.Entity==npc.Entity));
  PresentTaskTracker();
 }
 // Historical display continuity is not the current CAS permission. Movement
 // advances world revision before the new manual ledger arrives; that transient
 // read lag must disable Inspect, not permanently delete the last observation.
 private static bool TaskTrackerLifeIdentityCurrent(NewOrdinaryPlayerLifeState? current,NewOrdinaryPlayerLifeScope owner,long lifeSequence)
 =>current is{Hp:>0}&&current.Scope==owner&&current.LifeSequence==lifeSequence;
 private bool TaskTrackerCanRequest()
 {
  if(taskTrackerAdapter?.Current is not{} row||taskTrackerAdapter.Npc is not{} previous||DefaultGenericContext is not{CanInteract:true} context||
   defaultGenericView.IsOpen||defaultKillView.IsOpen||defaultGuide1206View.IsOpen||InventoryOpen||DefaultGenericMutationUnknown)return false;
  var npc=roster.SingleOrDefault(x=>x.Entity.EntityId==previous.Entity.EntityId&&x.Entity.IsNpc);
  if(npc is null||!npc.Alive||npc.Generation!=previous.Generation||npc.Entity!=previous.Entity||npc.Entity.ClientMapId!=context.Position.ClientMapId)return false;
  return true;
 }
 private bool TaskTrackerCanInspect()
 {
  if(!TaskTrackerCanRequest()||position is not{} p||taskTrackerAdapter?.Npc is not{} npc)return false;
  double dx=p.X-npc.Entity.X,dz=p.Z-npc.Entity.Z;return dx*dx+dz*dz<=1.5*1.5;
 }
 private void OpenTaskTrackerInspect(NewSourceTaskTrackerSnapshot row,NewConfiguredEntityState npc,bool kill)
 {
  if(taskTrackerAdapter is null||!taskTrackerAdapter.IsCurrent(row)||!TaskTrackerCanInspect())return;
  if(NewReviewedGuideTaskPolicy.IsGuide(row.QuestId)){if(NewReviewedGuideClientSelection.Resolve(defaultGuide1206Binding,row.QuestId,row.DefinitionSourceSha256) is null)return;AdmitDefaultGuide1206Owner();defaultGuide1206View.Activate(row.QuestId,npc);}
  else if(kill){defaultKillOpenedOwner=KillTaskOwner;defaultKillView.Activate(row.QuestId,npc);if(!defaultKillView.IsOpen)defaultKillOpenedOwner=null;}
  else defaultGenericView.Activate(row.QuestId,npc);
 }
 private void RequestTaskTrackerInspect()
 {
  if(taskTrackerAdapter?.Current is not{} row||taskTrackerAdapter.Npc is not{} npc||!TaskTrackerCanRequest())return;
  if(TaskTrackerCanInspect()){OpenTaskTrackerInspect(row,npc,taskTrackerAdapter.Kill);return;}
  bool kill=taskTrackerAdapter.Kill;
  CancelNpcApproach();CancelClickAttack();pendingPortal=null;
  if(!NpcApproachAdmitted||position is null||map is null||!TaskTrackerCanRequest()||
   !map.TryConfiguredNpcApproachWithinContact(position,npc,1.5,out var plan)||CurrentNpcApproachOwner() is not{} owner)
  {RetryTaskTrackerRead(row.QuestId);status.Text="任务NPC没有当前同地图合法靠近路线；未发送任务请求。";return;}
  var issued=npcApproach.Begin(owner,position,npc,plan);if(issued is null){RetryTaskTrackerRead(row.QuestId);return;}
  npcApproachEntityId=npc.Entity.EntityId;trackerApproach.Bind(issued.IntentId,row,npc,kill);
  queuedMove=(issued.Request.TargetX,issued.Request.TargetZ);FlushMove();
  if(commandEpoch!=issued.Request.MapEpoch||commandRevision!=issued.Request.Revision||queuedMove is not null){CancelNpcApproach();return;}
  status.Text="正在走近同地图任务NPC；真实到达并完成准入后仅核验进度，不会自动接取或提交。新点击/Esc取消。";
 }
 private bool TaskTrackerApproachCurrent()=>trackerApproach.Current is{} c&&taskTrackerAdapter is not null&&
  trackerApproach.Matches(taskTrackerAdapter.Current,roster.SingleOrDefault(x=>x.Entity.EntityId==c.Npc.Entity.EntityId),taskTrackerAdapter.IsCurrent(c.Row),DefaultGenericMutationUnknown);
 private void CancelTaskTrackerApproach()
 {
  var old=trackerApproach.Cancel();if(old is not null&&taskTrackerAdapter?.IsCurrent(old.Row)==true)RetryTaskTrackerRead(old.Row.QuestId);
 }
 private void CompleteTaskTrackerApproach(NewConfiguredNpcApproachOpen open)
 {
  if(trackerApproach.TryTake(open.IntentId,open.Target,TaskTrackerApproachCurrent(),TaskTrackerCanInspect(),out var selected)&&selected is not null)
   OpenTaskTrackerInspect(selected.Row,selected.Npc,selected.Kill);
  else CancelTaskTrackerApproach();
 }
 private void RetryTaskTrackerRead(uint quest){taskTrackerAdapter?.ReadRetired(quest);PresentTaskTracker();}
 private void RetireTrackedQuest(uint quest){taskTrackerAdapter?.Completed(quest);PresentTaskTracker();}
 private void RetireTaskTracker(){if(trackerApproach.Current is not null){trackerApproach.Cancel();npcApproach.Cancel();npcApproachEntityId=0;}taskTrackerAdapter?.Retire();taskTracker?.Clear();}
 private void PresentTaskTracker()
 {
  if(exiting||taskTracker is null||!taskTracker.IsInsideTree()||taskTrackerAdapter is null)
  {taskTrackerAdapter?.Retire();return;} // child ExitTree read retirement must not recreate an off-tree HUD
  try{taskTracker.Show(taskTrackerAdapter);}
  catch(NewSourceTaskTrackerResourceException error){taskTracker.Clear();status.Text="任务追踪资源不可用，世界保留；下次合法核验可重试："+error.Message;}
 }
}
