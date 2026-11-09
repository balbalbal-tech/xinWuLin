using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Optional queued capability. No legacy selected-client or extra receive owner.
internal interface INewRebindCompletionExchange
{
 bool CanConfirmCompletion(NewRebindGuideObservation expected);
 bool IsVerifier1267(NewRebindNpcRoleActions actions,NewRebindNpcRoleActions.Selection selection);
 Task<NewRebindGuideReply> BeginSubmit1267BoundAsync(long entity,long expected,CancellationToken stop);
 Task<NewRebindGuideReply> Submit1267BoundAsync(long expected,CancellationToken stop);
}
internal sealed partial class NewRebindTaskSessionLifetime
{
 internal sealed class CompletionConfirmation
 {
  internal CompletionConfirmation(object owner,long generation,NewRebindGuideObservation observation){Owner=owner;Generation=generation;Observation=observation;}
  internal object Owner{get;}internal long Generation{get;}internal NewRebindGuideObservation Observation{get;}
 }
 CompletionConfirmation? completion,inFlightCompletion;long completionGeneration;
 internal NewRebindGuideReply? AuthoritativeCompletionReply{get;private set;}
 sealed record CompletionOutcome(long Generation,NewRebindGuideReply Reply);
 CompletionOutcome? completionOutcome;
 internal NewRebindGuideReply? LastCompletionReply=>completionOutcome is{} value&&value.Generation==Volatile.Read(ref completionGeneration)&&Volatile.Read(ref retired)==0&&(value.Reply.Code!=NewRebindGuideCode.SubmitReady||Completion is not null)?value.Reply:null;
 internal CompletionConfirmation? Completion=>completion is{} value&&IsCurrent(value)?value:null;
 internal bool IsCurrent(CompletionConfirmation? value)
 {
  if(value is null||!ReferenceEquals(value,completion)||!ReferenceEquals(value.Owner,this)||value.Generation!=Volatile.Read(ref completionGeneration)||Volatile.Read(ref retired)!=0)return false;
  try{return client.Current==value.Observation;}catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}
 }
 // Dismiss only this presentation; an already issued transaction still settles.
 internal void DismissCompletion(CompletionConfirmation? expected=null)
 {
  if(expected is not null&&!ReferenceEquals(expected,completion)&&!ReferenceEquals(expected,inFlightCompletion))return;
  Interlocked.Increment(ref completionGeneration);completion=null;completionOutcome=null;
 }
 static bool CompletionPresentationCurrent(Func<bool>? current)
 {try{return current is null||current();}catch{return false;}}
 internal async Task<bool> BeginCompletion1267Async(NewRebindNpcRoleActions actions,NewRebindNpcRoleActions.Selection selection,CancellationToken stop,Func<bool>? presentationCurrent=null)
 {
  if(client is not INewRebindCompletionExchange exchange)throw new InvalidOperationException("queued_completion_not_available");
  if(!CompletionPresentationCurrent(presentationCurrent)||!exchange.IsVerifier1267(actions,selection))return false;
  await transitions.WaitAsync(stop);
  try
  {
   Require();if(!CompletionPresentationCurrent(presentationCurrent)||!exchange.IsVerifier1267(actions,selection))return false;
   DismissCompletion();long own=Volatile.Read(ref completionGeneration);completionOutcome=null;
   HideTasks();await Tasks.Pending;Require();
   if(!CompletionPresentationCurrent(presentationCurrent)||!exchange.IsVerifier1267(actions,selection))return false;
   if(dialogue.Current is not null)await dialogue.CloseAsync(stop);
   Require();if(own!=Volatile.Read(ref completionGeneration)||!CompletionPresentationCurrent(presentationCurrent)||!exchange.IsVerifier1267(actions,selection))return false;
   var reply=await exchange.BeginSubmit1267BoundAsync(selection.Row.Entity.EntityId,client.Current.RequestId,stop);
   Require();AuthoritativeCompletionReply=reply;
   if(reply.Code!=NewRebindGuideCode.SubmitReady||own!=Volatile.Read(ref completionGeneration)||!CompletionPresentationCurrent(presentationCurrent)||!exchange.IsVerifier1267(actions,selection))return false;
   completionOutcome=new(own,reply);completion=new(this,own,client.Current);return true;
  }
  catch{Dispose();throw;}finally{transitions.Release();}
 }
 internal async Task<bool> ConfirmCompletion1267Async(CompletionConfirmation expected,CancellationToken stop,Func<bool>? presentationCurrent=null)
 {
  if(!IsCurrent(expected)||!CompletionPresentationCurrent(presentationCurrent)||client is not INewRebindCompletionExchange sender||!sender.CanConfirmCompletion(expected.Observation))return false;
  await transitions.WaitAsync(stop);
  try
  {
   Require();if(!IsCurrent(expected)||!CompletionPresentationCurrent(presentationCurrent)||!sender.CanConfirmCompletion(expected.Observation))return false;
   if(client is not INewRebindCompletionExchange exchange)throw new InvalidOperationException("queued_completion_not_available");
   inFlightCompletion=expected;completion=null;completionOutcome=null;
   var reply=await exchange.Submit1267BoundAsync(expected.Observation.RequestId,stop);
   Require();AuthoritativeCompletionReply=reply;
   if(expected.Generation!=Volatile.Read(ref completionGeneration)||!CompletionPresentationCurrent(presentationCurrent))return false;
   completionOutcome=new(expected.Generation,reply);return reply.Code==NewRebindGuideCode.Submitted;
  }
  catch{Dispose();throw;}finally{if(ReferenceEquals(inFlightCompletion,expected))inFlightCompletion=null;transitions.Release();}
 }
}
