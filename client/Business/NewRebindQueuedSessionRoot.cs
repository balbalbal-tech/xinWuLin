using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Mount exactly once beneath the authenticated selection's scene owner.
// The caller must retire this node before replacing character/map/epoch scope.
// This node is the sole queued Pump; it neither opens a socket nor authenticates.
internal sealed partial class NewRebindQueuedSessionRoot:Node
{
 NewRebindQueuedSessionRoot(){}
 NewRebindQueuedSessionCoordinator coordinator=null!;bool retired;
 internal Exception? Failure{get;private set;}
 internal static async Task<NewRebindQueuedSessionRoot> SelectAsync(NewRebindTaskTlsLobbyClient lobby,NewRebindTaskTlsLobbyClient.Listing listing,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop)
 {
  var owner=await NewRebindQueuedSessionCoordinator.SelectAsync(lobby,listing,character,unifiedIdentity,taskIdentity,movementIdentity,stop);
  return new(){coordinator=owner};
 }
 internal Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot> SelectionReady=>coordinator.Ready;
 internal NewRebindTaskFormAdapter Tasks=>coordinator.Tasks;
 internal bool IsCurrent(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot value)=>!retired&&coordinator.IsCurrent(value);
 public override void _Process(double delta)
 {
  if(retired)return;
  try{coordinator.Pump();}catch(Exception error){Failure=error;Retire();}
 }
 internal void Retire()
 {
  if(retired)return;retired=true;
  try{coordinator.Dispose();}catch(Exception error){Failure??=error;}
 }
 public override void _ExitTree()=>Retire();
}
