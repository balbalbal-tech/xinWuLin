using Jianxia2.Shared.ConfiguredWorld;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.Business;
// Optional single-client presentation owner. Panel switching is not connection
// disposal: a live dialogue is cancelled before any task inspection is sent.
internal sealed partial class NewRebindTaskSessionLifetime:IDisposable,INewRebindTaskPresentation
{
 static readonly ConditionalWeakTable<INewRebindGuideExchange,object> owners=new();
 readonly INewRebindGuideExchange client;
 readonly NewRebindGuideDialogueController dialogue;
 readonly SemaphoreSlim transitions=new(1,1);
 int retired;
 internal NewRebindTaskSessionLifetime(INewRebindGuideExchange client)
 {ArgumentNullException.ThrowIfNull(client);lock(owners){if(owners.TryGetValue(client,out _))throw new InvalidOperationException("task_session_already_owned");owners.Add(client,new());}this.client=client;dialogue=new(client);Tasks=new(client);}
 internal NewRebindTaskFormAdapter Tasks{get;}
 NewRebindTaskFormAdapter INewRebindTaskPresentation.Tasks=>Tasks;
 Task INewRebindTaskPresentation.ShowTasksAsync(uint quest,CancellationToken stop,Func<bool>? presentationCurrent)=>ShowTasksAsync(quest,stop,presentationCurrent);
 internal NewRebindGuideDialogueController PresentationDialogue{get{Require();return dialogue;}}
 internal NewRebindDialogueDisplay? Dialogue{get{Require();return dialogue.Current;}}
 internal NewRebindGuideCode? LastDialogueOutcome=>dialogue.LastOutcome;
 void Require(){if(Volatile.Read(ref retired)!=0)throw new ObjectDisposedException(nameof(NewRebindTaskSessionLifetime));_=client.Current;}
 void HideTasks(){if(Tasks.Current is{} display)Tasks.Dismiss(display);}
 internal async Task ShowTasksAsync(uint quest,CancellationToken stop,Func<bool>? presentationCurrent=null)
 {
  await transitions.WaitAsync(stop);
  try
  {
   if(presentationCurrent is not null&&!presentationCurrent())return;
   Require();DismissCompletion();if(dialogue.Current is not null)await dialogue.CloseAsync(stop);
   if(presentationCurrent is not null&&!presentationCurrent())return;
   Require();await Tasks.Pending;if(presentationCurrent is not null&&!presentationCurrent())return;Require();await Tasks.ShowAsync(quest,stop);Require();
  }
  catch{Dispose();throw;}finally{transitions.Release();}
 }
 internal async Task<bool> BeginDialogueAsync(uint quest,long entity,CancellationToken stop,Func<bool>? presentationCurrent=null,Func<Task<bool>>? prepare=null)
 {
  await transitions.WaitAsync(stop);
  try
  {
   if(presentationCurrent is not null&&!presentationCurrent())return false;
   Require();DismissCompletion();HideTasks();await Tasks.Pending;if(presentationCurrent is not null&&!presentationCurrent())return false;Require();
   if(dialogue.Current is not null)await dialogue.CloseAsync(stop);
   if(presentationCurrent is not null&&!presentationCurrent())return false;
   Require();if(prepare is not null&&!await prepare())return false;
   if(presentationCurrent is not null&&!presentationCurrent())return false;
   Require();return await dialogue.BeginAsync(quest,entity,stop);
  }
  catch{Dispose();throw;}finally{transitions.Release();}
 }
 internal async Task<bool> ConfirmDialogueAsync(NewRebindDialogueDisplay expected,CancellationToken stop,Func<bool>? presentationCurrent=null)
 {
  bool Current(){try{return presentationCurrent?.Invoke()??true;}catch{return false;}}
  if(!Current())return false;
  Require();if(!dialogue.IsCurrent(expected))return false;
  await transitions.WaitAsync(stop);
  try{if(!Current())return false;Require();if(!dialogue.IsCurrent(expected))return false;DismissCompletion();return await dialogue.ConfirmAsync(expected,stop);}
  catch{Dispose();throw;}finally{transitions.Release();}
 }
 internal async Task CloseDialogueAsync(NewRebindDialogueDisplay? expected,CancellationToken stop)
 {
  await transitions.WaitAsync(stop);
  try
  {
   if(expected is null||dialogue.Current is not{} current||!ReferenceEquals(expected.Owner,current.Owner)||!ReferenceEquals(expected.Conversation,current.Conversation))return;
   Require();DismissCompletion();await dialogue.CloseAsync(stop);Require();
  }
  catch{Dispose();throw;}finally{transitions.Release();}
 }
 internal async Task CloseDialogueAsync(CancellationToken stop)
 {
  await transitions.WaitAsync(stop);
  try{Require();DismissCompletion();await dialogue.CloseAsync(stop);Require();}
  catch{Dispose();throw;}finally{transitions.Release();}
 }
 public void Dispose()
 {
  if(Interlocked.Exchange(ref retired,1)!=0)return;
  HideTasks();dialogue.Dispose();client.Dispose();
 }
}
