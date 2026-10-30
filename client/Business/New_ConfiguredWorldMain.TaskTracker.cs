using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewSourceTaskTrackerView? taskTracker;
 private DefaultTaskTrackerAdapter? taskTrackerAdapter;
 private sealed class DefaultTaskTrackerAdapter:INewSourceTaskTrackerAdapter
 {
  internal NewConfiguredEntityState? Npc;internal bool Kill;
  internal Func<bool> OwnerCurrent=()=>false,Allowed=()=>false;internal Action Inspect=()=>{};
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
  taskTracker=new(){ZIndex=1100};canvas.AddChild(taskTracker);taskTrackerAdapter=new(){Allowed=TaskTrackerCanInspect,Inspect=RequestTaskTrackerInspect};
  defaultGenericView.ConfigureTracker((row,npc)=>AdmitTaskTracker(row,npc,false),RetireTrackedQuest,RetryTaskTrackerRead);
  defaultKillView.ConfigureTracker((row,npc)=>AdmitTaskTracker(row,npc,true),RetireTrackedQuest,RetryTaskTrackerRead);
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
 private bool TaskTrackerCanInspect()
 {
  if(taskTrackerAdapter?.Current is not{} row||taskTrackerAdapter.Npc is not{} previous||DefaultGenericContext is not{CanInteract:true} context||
   defaultGenericView.IsOpen||defaultKillView.IsOpen||DefaultGenericMutationUnknown)return false;
  var npc=roster.SingleOrDefault(x=>x.Entity.EntityId==previous.Entity.EntityId&&x.Entity.IsNpc);
  if(npc is null||!npc.Alive||npc.Generation!=previous.Generation||npc.Entity!=previous.Entity||npc.Entity.ClientMapId!=context.Position.ClientMapId)return false;
  double dx=context.Position.X-npc.Entity.X,dz=context.Position.Z-npc.Entity.Z;
  return dx*dx+dz*dz<=1.5*1.5;
 }
 private void RequestTaskTrackerInspect()
 {
  if(taskTrackerAdapter?.Current is not{} row||taskTrackerAdapter.Npc is not{} npc||!TaskTrackerCanInspect())
  {status.Text="请先接近原任务NPC（1.5范围），等待生命和地图准入；仅可只读核验。";return;}
  if(taskTrackerAdapter.Kill){defaultKillOpenedOwner=KillTaskOwner;defaultKillView.Activate(row.QuestId,npc);if(!defaultKillView.IsOpen)defaultKillOpenedOwner=null;}
  else defaultGenericView.Activate(row.QuestId,npc);
 }
 private void RetryTaskTrackerRead(uint quest){taskTrackerAdapter?.ReadRetired(quest);PresentTaskTracker();}
 private void RetireTrackedQuest(uint quest){taskTrackerAdapter?.Completed(quest);PresentTaskTracker();}
 private void RetireTaskTracker(){taskTrackerAdapter?.Retire();taskTracker?.Clear();}
 private void PresentTaskTracker()
 {
  if(exiting||taskTracker is null||!taskTracker.IsInsideTree()||taskTrackerAdapter is null)
  {taskTrackerAdapter?.Retire();return;} // child ExitTree read retirement must not recreate an off-tree HUD
  try{taskTracker.Show(taskTrackerAdapter);}
  catch(NewSourceTaskTrackerResourceException error){taskTracker.Clear();status.Text="任务追踪资源不可用，世界保留；下次合法核验可重试："+error.Message;}
 }
}
