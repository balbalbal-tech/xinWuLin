using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// NEW optional completion controls. Read-only task rows are never capabilities.
// Borrows the existing unified receiver; no stream, reconnect or automatic reward.
internal sealed class NewRebindGuideCompletionController(NewRebindUnifiedSelectedClient client)
{
 internal sealed record Intent(object Owner,NewRebindUnifiedSelectedClient.Observation Observation,uint Quest,long Entity,NewRebindGuideOperation Operation);
 Intent? current;int pending;long generation;
 internal NewRebindGuideReply? LastReply{get;private set;}
 internal Intent? Confirmation=>current is{} value&&IsSubmit(value.Operation)&&IsCurrent(value)?value:null;
 internal Intent PrepareVisit(uint quest)=>Prepare(quest,0,quest switch{1267=>NewRebindGuideOperation.Visit1267,1268=>NewRebindGuideOperation.Visit1268,1269=>NewRebindGuideOperation.Visit1269,_=>throw new ArgumentOutOfRangeException(nameof(quest))});
 internal Intent PrepareSubmission(uint quest,long entity)
 {
  if(entity<=0)throw new ArgumentOutOfRangeException(nameof(entity));
  return Prepare(quest,entity,quest switch{1267=>NewRebindGuideOperation.BeginSubmit1267,1268=>NewRebindGuideOperation.BeginSubmit1268,1269=>NewRebindGuideOperation.BeginSubmit1269,_=>throw new ArgumentOutOfRangeException(nameof(quest))});
 }
 Intent Prepare(uint quest,long entity,NewRebindGuideOperation operation)
 {
  if(Volatile.Read(ref pending)!=0)throw new InvalidOperationException("completion_pending");
  LastReply=null;generation++;return current=new(this,client.Current,quest,entity,operation);
 }
 internal bool IsCurrent(Intent value)
 {
  try{return Volatile.Read(ref pending)==0&&ReferenceEquals(value,current)&&ReferenceEquals(value.Owner,this)&&ReferenceEquals(value.Observation,client.Current);}
  catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}
 }
 internal Task<bool> ExecuteAsync(Intent value,CancellationToken stop)=>IsSubmit(value.Operation)?Task.FromResult(false):Send(value,stop);
 internal Task<bool> ConfirmAsync(Intent value,CancellationToken stop)=>IsSubmit(value.Operation)?Send(value,stop):Task.FromResult(false);
 async Task<bool> Send(Intent value,CancellationToken stop)
 {
  if(!IsCurrent(value)||Interlocked.CompareExchange(ref pending,1,0)!=0)return false;
  current=null;LastReply=null;long own=generation;
  try
  {
   var reply=await client.TaskAsync(value.Observation,value.Operation,value.Entity,stop);
   if(own!=generation)return false;
   LastReply=reply;
   if(reply.Code==NewRebindGuideCode.SubmitReady)
    current=new(this,client.Current,value.Quest,0,value.Quest switch{1267=>NewRebindGuideOperation.Submit1267,1268=>NewRebindGuideOperation.Submit1268,_=>NewRebindGuideOperation.Submit1269});
   return reply.Code is NewRebindGuideCode.Visited or NewRebindGuideCode.SubmitReady or NewRebindGuideCode.Submitted;
  }
  catch(NewRebindUnifiedSelectedClient.StaleIntentException){return false;}
  finally{Volatile.Write(ref pending,0);}
 }
 internal void Dismiss()
 {
  generation++;current=null;LastReply=null;
  // A cosmetic dismissal cannot declare an in-flight payout unsent.
  if(Volatile.Read(ref pending)!=0)client.Dispose();
 }
 static bool IsSubmit(NewRebindGuideOperation operation)=>operation is NewRebindGuideOperation.Submit1267 or NewRebindGuideOperation.Submit1268 or NewRebindGuideOperation.Submit1269;
}
