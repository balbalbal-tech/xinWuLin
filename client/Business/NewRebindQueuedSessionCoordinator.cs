using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// First composition step: consumes an actually authenticated lobby selection,
// owns its one-way queued handoff and its sole Pump. No socket/login credentials,
// alternate reader or default Host/Main registration. Guide capability is explicit opt-in.
internal sealed class NewRebindQueuedSessionCoordinator:IDisposable,INewRebindTaskPresentation
{
 readonly NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff handoff;readonly object gate=new();
 readonly SemaphoreSlim presentations=new(1,1);
 NewRebindTaskFormAdapter? tasks;NewRebindTaskSessionLifetime? guide;readonly bool enableGuide;int closed;
 NewRebindQueuedSessionCoordinator(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff handoff,bool enableGuide)
 {this.handoff=handoff;this.enableGuide=enableGuide;Ready=InitializeAsync();}
 internal static async Task<NewRebindQueuedSessionCoordinator> SelectAsync(NewRebindTaskTlsLobbyClient lobby,NewRebindTaskTlsLobbyClient.Listing listing,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop,bool enableGuide=false)
 {
  ArgumentNullException.ThrowIfNull(lobby);
  var handoff=await lobby.BeginQueuedUnifiedAsync(listing,character,unifiedIdentity,taskIdentity,movementIdentity,stop);
  return new(handoff,enableGuide);
 }
 internal Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot> Ready{get;}
 async Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot> InitializeAsync()
 {
  try
  {
   var ready=await handoff.Ready;
   lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);if(enableGuide){guide=new(new NewRebindQueuedGuideExchange(handoff));tasks=guide.Tasks;}else tasks=new(new NewRebindQueuedTaskReadSource(handoff));}
   return ready;
  }
  catch{Dispose();throw;}
 }
 internal NewRebindTaskFormAdapter Tasks
 {get{lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);return tasks??throw new InvalidOperationException("queued_session_not_ready");}}}
 internal NewRebindTaskSessionLifetime GuideSession{get{lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);return guide??throw new InvalidOperationException("queued_guide_not_enabled_or_ready");}}}
 NewRebindTaskFormAdapter INewRebindTaskPresentation.Tasks=>Tasks;
 async Task INewRebindTaskPresentation.ShowTasksAsync(uint quest,CancellationToken stop,Func<bool>? presentationCurrent)
 {
  if(enableGuide){await GuideSession.ShowTasksAsync(quest,stop,presentationCurrent);return;}
  await presentations.WaitAsync(stop);
  try
  {
   if(presentationCurrent is not null&&!presentationCurrent())return;
   var display=Tasks;await display.Pending;
   if(presentationCurrent is not null&&!presentationCurrent())return;
   _=Tasks; // Recheck retirement after an existing request completes.
   await display.ShowAsync(quest,stop);
  }
  finally{presentations.Release();}
 }
 internal bool IsCurrent(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot value)
 {if(Volatile.Read(ref closed)!=0)return false;try{return handoff.IsCurrent(value);}catch{Dispose();throw;}}
 internal bool IsRetired=>Volatile.Read(ref closed)!=0;
 internal void Pump()
 {
  if(Volatile.Read(ref closed)!=0)return;
  try{handoff.Pump();if(handoff.IsRetired)Dispose();}catch{Dispose();throw;}
 }
 public void Dispose()
 {
  NewRebindTaskFormAdapter? display;
  lock(gate){if(Interlocked.Exchange(ref closed,1)!=0)return;display=tasks;}
  try{display?.RetirePresentation();}finally{try{guide?.Dispose();}finally{handoff.Dispose();}}
 }
}
