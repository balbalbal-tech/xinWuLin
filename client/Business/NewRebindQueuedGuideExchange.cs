using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// A single lifetime claim, shared with readonly sources. Never opens a reader.
internal sealed class NewRebindQueuedGuideExchange:INewRebindGuideExchange,INewRebindCompletionExchange
{
 readonly NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff client;
 readonly NewRebindQueuedTaskReadSource reads;int closed;
 internal NewRebindQueuedGuideExchange(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff client)
 {ArgumentNullException.ThrowIfNull(client);reads=new(client);this.client=client;}
 void Require()=>ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);
 public NewRebindGuideObservation Current{get{Require();var o=client.ConfirmedObservation;return new(o.Sequence,o.StoreRevision,o.RootSha256);}}
 async Task<NewRebindGuideReply> Send(long expected,CancellationToken stop,Func<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot,Task<NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.GuideReading>> action)
 {
  Require();stop.ThrowIfCancellationRequested();var observation=client.CurrentObservation;
  if(observation.Sequence!=expected)throw new NewRebindGuideStaleIntentException();
  return (await action(observation)).Reply;
 }
 public Task<NewRebindGuideReply> BeginBoundAsync(uint q,long entity,long expected,CancellationToken stop)=>Send(expected,stop,o=>client.BeginDialogueAsync(o,q,entity,stop));
 public Task<NewRebindGuideReply> AcknowledgeBoundAsync(int page,long expected,CancellationToken stop)=>Send(expected,stop,o=>client.AcknowledgeDialogueAsync(o,page,stop));
 public Task<NewRebindGuideReply> AcceptBoundAsync(uint q,long expected,CancellationToken stop)=>Send(expected,stop,o=>client.AcceptDialogueAsync(o,q,stop));
 public Task<NewRebindGuideReply> CancelBoundAsync(long expected,CancellationToken stop)=>Send(expected,stop,o=>client.CancelDialogueAsync(o,stop));
 public bool CanConfirmCompletion(NewRebindGuideObservation expected)
 {try{var o=client.CurrentObservation;return o.Sequence==expected.RequestId&&o.StoreRevision==expected.StoreRevision&&o.RootSha256==expected.RootSha256;}catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}}
 public bool IsVerifier1267(NewRebindNpcRoleActions actions,NewRebindNpcRoleActions.Selection selection)
  =>selection.Row.Quest==1267&&selection.Row.Role==NewRebindNpcRole.Verifier&&actions.IsCurrent(selection)&&client.IsCurrent(selection.Snapshot,selection.Row,NewRebindNpcRole.Verifier,1267);
 public Task<NewRebindGuideReply> BeginSubmit1267BoundAsync(long entity,long expected,CancellationToken stop)=>Send(expected,stop,o=>client.BeginSubmit1267Async(o,entity,stop));
 public Task<NewRebindGuideReply> Submit1267BoundAsync(long expected,CancellationToken stop)=>Send(expected,stop,o=>client.Submit1267Async(o,stop));
 public Task<NewRebindGuideReply> RestoreBoundAsync(long expected,CancellationToken stop)=>Send(expected,stop,o=>client.RestoreBoundAsync(o,stop));
 public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop){Require();return reads.ReadTasksAsync(stop);}
 public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>Volatile.Read(ref closed)==0&&reads.IsCurrent(value);
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)client.Dispose();}
}
