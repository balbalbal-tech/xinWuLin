using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// First composition step: consumes an actually authenticated lobby selection,
// owns its one-way queued handoff and its sole Pump. No socket/login credentials,
// alternate reader, guide mutation capability, or default Host/Main registration.
internal sealed class NewRebindQueuedSessionCoordinator:IDisposable
{
 readonly NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff handoff;readonly object gate=new();
 NewRebindTaskFormAdapter? tasks;int closed;
 NewRebindQueuedSessionCoordinator(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff handoff)
 {this.handoff=handoff;Ready=InitializeAsync();}
 internal static async Task<NewRebindQueuedSessionCoordinator> SelectAsync(NewRebindTaskTlsLobbyClient lobby,NewRebindTaskTlsLobbyClient.Listing listing,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(lobby);
  var handoff=await lobby.BeginQueuedUnifiedAsync(listing,character,unifiedIdentity,taskIdentity,movementIdentity,stop);
  return new(handoff);
 }
 internal Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot> Ready{get;}
 async Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot> InitializeAsync()
 {
  try
  {
   var ready=await handoff.Ready;
   lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);tasks=new(new NewRebindQueuedTaskReadSource(handoff));}
   return ready;
  }
  catch{Dispose();throw;}
 }
 internal NewRebindTaskFormAdapter Tasks
 {get{lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);return tasks??throw new InvalidOperationException("queued_session_not_ready");}}}
 internal bool IsCurrent(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot value)
 {if(Volatile.Read(ref closed)!=0)return false;try{return handoff.IsCurrent(value);}catch{Dispose();throw;}}
 internal void Pump()
 {
  if(Volatile.Read(ref closed)!=0)return;
  try{handoff.Pump();if(handoff.IsRetired)Dispose();}catch{Dispose();throw;}
 }
 public void Dispose()
 {
  NewRebindTaskFormAdapter? display;
  lock(gate){if(Interlocked.Exchange(ref closed,1)!=0)return;display=tasks;}
  try{display?.RetirePresentation();}finally{handoff.Dispose();}
 }
}
