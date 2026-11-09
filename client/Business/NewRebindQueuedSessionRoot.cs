using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Mount exactly once beneath the authenticated selection's scene owner.
// The caller must retire this node before replacing character/map/epoch scope.
// This node is the sole queued Pump; it neither opens a socket nor authenticates.
internal sealed partial class NewRebindQueuedSessionRoot:Node
{
 NewRebindQueuedSessionRoot(){}
 NewRebindQueuedSessionCoordinator coordinator=null!;bool retired,showTaskSelector,selectorMounted;NewRebindTaskSelectorView? selector;
 internal Exception? Failure{get;private set;}
 internal static async Task<NewRebindQueuedSessionRoot> SelectAsync(NewRebindTaskTlsLobbyClient lobby,NewRebindTaskTlsLobbyClient.Listing listing,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop,bool showTaskSelector=false,bool enableGuide=false,string? npcIdentity=null)
 {
  var owner=await NewRebindQueuedSessionCoordinator.SelectAsync(lobby,listing,character,unifiedIdentity,taskIdentity,movementIdentity,stop,enableGuide,npcIdentity);
  return new(){coordinator=owner,showTaskSelector=showTaskSelector};
 }
 internal Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot> SelectionReady=>coordinator.Ready;
 internal NewRebindTaskFormAdapter Tasks=>coordinator.Tasks;
 internal bool IsCurrent(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot value)=>!retired&&coordinator.IsCurrent(value);
 public override void _Process(double delta)
 {
  if(retired)return;
  try
  {
   coordinator.Pump();if(coordinator.IsRetired){Retire();return;}
   if(showTaskSelector&&!selectorMounted&&!retired&&!IsQueuedForDeletion()&&IsInsideTree()&&coordinator.Ready.IsCompletedSuccessfully)
   {
    // No await/callback gap: mount once on this root's Godot frame after real Ready.
    _=coordinator.Tasks;selectorMounted=true;selector=new(){Name="NewRebindReadonlyTaskSelector"};AddChild(selector);selector.Bind(coordinator);
   }
  }
  catch(Exception error){Failure=error;Retire();}
 }
 internal void Retire()
 {
  if(retired)return;retired=true;
  try{coordinator.Dispose();}catch(Exception error){Failure??=error;}
  finally{try{RetireNpcActors();}finally{try{RetireGuideView();}finally{try{RetireRoleMenu();}finally{if(selector is not null&&GodotObject.IsInstanceValid(selector)){selector.Hide();selector.QueueFree();}selector=null;}}}}
 }
 public override void _ExitTree()=>Retire();
}
