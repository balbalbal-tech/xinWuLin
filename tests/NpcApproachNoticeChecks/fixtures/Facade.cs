// Facade state/callbacks surround exact complete production method slices.
// There is no real Main, UI, native planner, catalog or network in this assembly.
using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private sealed class Clock:TimeProvider
 {internal long Milliseconds{get;set;} public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Milliseconds;}
 private readonly Clock clock=new();
 private readonly NewConfiguredNpcApproachIntent npcApproach;
 private uint npcApproachEntityId=0;
 private int generation=1;
 private HeaderStatusLabel status=new();
 private partial class HeaderStatusLabel:Label {}
 private NewConfiguredWorldPosition? position=new(1,1000001,2,10,0,0);
 private readonly List<NewConfiguredEntityState> roster=new();
 private readonly NewConfiguredEntityState target=new(new(1,1,1,1,1,"fixture NPC","Npc",10,0,0,0,"controlled-only",false,null,null,null,null,SourceRecordSha256:new string('a',64)),1,true);
 private NewConfiguredNpcApproachOwner? currentOwner;
 private bool NpcApproachAdmitted{get;set;}=true;
 private bool NpcApproachModalOpen{get;set;}
 private bool PlayerHealthAllowsAction{get;set;}=true;
 private bool ready=true,travelSent=false;
 private object? npcSource=new();
 private string? pendingPortal=null;
 private (double X,double Z)? queuedMove=null;
 private long? commandRevision=null;
 private long commandEpoch=0;
 private MapFacade? map=new();
 private readonly TransportFacade connection=new();
 private readonly TrackerFacade trackerApproach=new();
 private readonly NpcClientFacade npcClient=new();
 private readonly ManualFacade manualLevel=new();
 private readonly GuideFacade guideDestination=new();
 private object? guideDestinationRow=null;
 private long taskNavigationApproachId=0;
 private bool InventoryOpen{get;set;}
 private bool NavigationCurrent{get;set;}=true;
 private bool TrackerCurrent{get;set;}=true;
 private bool TrackerSettled{get;set;}=true;
 private bool TrackerCanInspect{get;set;}=true;
 private bool NavigationInputEnabled{get;set;}
 private bool GuideInputEnabled{get;set;}
 private Action? trackerTail;
 private int trackerCancels=0,navigationCancels=0,openCalls=0,trackerCompletes=0,navigationCompletes=0,closeCalls=0;
 private readonly List<string> inputOrder=new();
 private NewConfiguredWorldMain()
 {
  npcApproach=new(clock);roster.Add(target);currentOwner=new(new object(),1,generation,1,new object());
 }
 private sealed class TransportFacade
 {
  internal readonly List<NewConfiguredWorldMoveRequest> Moves=new();
  internal Task SendAsync(ushort opcode,NewConfiguredWorldMoveRequest request)
  {if(opcode!=NewConfiguredWorldContract.MoveRequest)throw new Exception("unexpected opcode");Moves.Add(request);return Task.CompletedTask;}
 }
 private sealed class MapFacade
 {
  internal bool TryConfiguredNpcApproachWithinContact(NewConfiguredWorldPosition p,NewConfiguredEntityState n,double limit,out NewConfiguredNpcApproachPlan? plan)
  {if(limit!=1.8)throw new Exception("unexpected facade contact");plan=new(p,n,9,0);return true;}
 }
 private sealed class TrackerFacade
 {
  internal object? Current{get;set;}
  internal int ReadRequests{get;private set;}
  internal bool TryRequestRead(long revision,bool current,bool clear,bool missing){ReadRequests++;return false;}
 }
 private sealed class NpcClientFacade {internal object? Pending{get;set;}}
 private sealed class ManualFacade
 {internal string? AuthenticatedCharacterId{get;set;}internal int Refreshes{get;private set;}internal void RequestRefresh()=>Refreshes++;}
 private sealed class GuideFacade {internal bool Pending{get;set;}internal int Cancels{get;private set;}internal void Cancel(){Pending=false;Cancels++;}}
 private NewConfiguredNpcApproachOwner? CurrentNpcApproachOwner()=>currentOwner;
 private double NpcInteractionContactLimit(NewConfiguredEntityState value)=>1.8;
 private bool TaskNavigationNpcCurrent()=>NavigationCurrent;
 private bool TaskTrackerApproachCurrent()=>TrackerCurrent;
 private bool TaskTrackerApproachSettled()=>TrackerSettled;
 private bool TaskTrackerCanInspect()=>TrackerCanInspect;
 private void CloseNpc(){closeCalls++;CancelNpcApproach();}
 // Handoff intentionally does not call CloseNpc: this exercises the consumed-record fix.
 private void OpenNpc(uint id){if(id!=target.Entity.EntityId)throw new Exception("unexpected target");openCalls++;}
 private void CancelTaskTrackerApproach()
 {trackerCancels++;trackerApproach.Current=null;var hook=trackerTail;trackerTail=null;hook?.Invoke();}
 private void CancelRecordedTaskNavigation()
 {navigationCancels++;taskNavigationApproachId=0;npcApproach.Cancel();npcApproachEntityId=0;}
 private void CompleteRecordedTaskNavigation(){navigationCompletes++;CancelRecordedTaskNavigation();status.Text="facade navigation completed";}
 private void CompleteTaskTrackerApproach(NewConfiguredNpcApproachOpen open){trackerCompletes++;}
 private static bool IsCancelInput(InputEvent input)=>
  input is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left or MouseButton.Right or MouseButton.Middle}||
  input is InputEventScreenTouch{Pressed:true}||
  input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape or Key.Space or Key.M or Key.Key1 or Key.Kp1};
 private void ObserveTaskNavigationInput(InputEvent input)
 {
  inputOrder.Add("navigation");
  if(NavigationInputEnabled&&IsCancelInput(input)){CancelRecordedTaskNavigation();status.Text="facade task navigation cancelled";}
 }
 private void ObserveGuideDestinationInput(InputEvent input)
 {
  inputOrder.Add("guide");
  if(GuideInputEnabled&&IsCancelInput(input)){CancelGuideDestination();status.Text="facade guide cancelled";}
 }
 // Synthetic setup uses real Begin; it is not a real task/tracker admission or network action.
 private long BeginForFacade(bool registered)
 {
  var issued=npcApproach.Begin(currentOwner!,position!,target,new(position!,target,9,0))??throw new Exception("setup Begin failed");
  npcApproachEntityId=target.Entity.EntityId;
  if(!roster.Contains(target))roster.Add(target);
  if(registered)PresentNpcApproachRunning(issued.IntentId,RunningText);
  return issued.IntentId;
 }
 private string RunningText=>$"NEW 正在靠近 {target.Entity.Name}；真实到达后仅打开来源菜单。Esc/空格/新点击取消，不会自动接取或提交任务";
 private void StartOrdinary()=>RequestNpcInteraction(target.Entity.EntityId);
 private (long? Revision,long Epoch,(double X,double Z)? Queue,int Moves) Bookkeeping=>(commandRevision,commandEpoch,queuedMove,connection.Moves.Count);
 private static InputEvent Right()=>new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Right};
 private static InputEvent KeyInput(Key key)=>new InputEventKey{Pressed=true,Keycode=key};
}
