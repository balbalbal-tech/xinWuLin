using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindTaskSessionLifetime
{
 internal sealed record RestoreIntent(object Owner,long ReplyId,long Revision,string RootSha256);
 RestoreIntent? restoreIntent;
 internal NewRebindGuideCode? LastRestoreOutcome{get;private set;}
 internal RestoreIntent PrepareRestore()
 {
  Require();if(dialogue.Current is not null||!Tasks.Pending.IsCompleted)throw new InvalidOperationException("task_restore_presentation_busy");
  var current=client.Current;LastRestoreOutcome=null;
  return restoreIntent=new(this,current.RequestId,current.StoreRevision,current.RootSha256);
 }
 internal bool IsCurrent(RestoreIntent expected)
 {
  try{Require();var current=client.Current;return ReferenceEquals(expected,restoreIntent)&&ReferenceEquals(expected.Owner,this)&&current.RequestId==expected.ReplyId&&current.StoreRevision==expected.Revision&&current.RootSha256==expected.RootSha256;}
  catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}
 }
 internal void DismissRestore(RestoreIntent expected){if(ReferenceEquals(expected,restoreIntent))restoreIntent=null;}
 internal async Task<bool> RestoreAsync(RestoreIntent expected,CancellationToken stop)
 {
  Require();if(!IsCurrent(expected))return false;
  await transitions.WaitAsync(stop);
  try
  {
   Require();if(!IsCurrent(expected))return false;restoreIntent=null;LastRestoreOutcome=null;DismissCompletion();
   HideTasks();await Tasks.Pending;Require();
   var reply=await client.RestoreBoundAsync(expected.ReplyId,stop);LastRestoreOutcome=reply.Code;
   if(reply.Code==NewRebindGuideCode.OutcomeUnknown)Dispose();
   return reply.Code==NewRebindGuideCode.Restored;
  }
  catch(NewRebindGuideStaleIntentException){LastRestoreOutcome=null;return false;}
  catch{Dispose();throw;}finally{transitions.Release();}
 }
}
