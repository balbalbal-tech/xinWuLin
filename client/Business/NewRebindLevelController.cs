using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// UI-facing quote controller only. No default scene, automatic confirmation or retry.
internal sealed class NewRebindLevelController(NewRebindUnifiedSelectedClient client)
{
 internal sealed record Display(NewRebindUnifiedSelectedClient.Observation Observation,int FromLevel,int ToLevel,long ExperienceCost,long AvailableExperience)
 {internal string Text=>$"等级 {FromLevel} → {ToLevel}，消耗经验 {ExperienceCost}，当前可用经验 {AvailableExperience}。确认升级？";}
 Display? display;long generation;
 internal Display? Current{get{try{return display is not null&&ReferenceEquals(display.Observation,client.Current)?display:null;}catch(InvalidOperationException){return null;}}}
 internal NewRebindLevelReply? LastOutcome{get;private set;}
 internal async Task<bool> PrepareAsync(CancellationToken stop)
 {
  long request=Interlocked.Increment(ref generation);display=null;LastOutcome=null;var before=client.Current;
  try{var reply=await client.LevelAsync(before,NewRebindLevelOperation.Prepare,stop);if(request!=Volatile.Read(ref generation))return false;LastOutcome=reply;if(reply.Code!=NewRebindLevelCode.Prepared)return false;display=new(client.Current,reply.Level,checked(reply.Level+1),reply.ExperienceCost,reply.AvailableExperience);return true;}
  catch(NewRebindUnifiedSelectedClient.StaleIntentException){return false;}
 }
 internal async Task<bool> ConfirmAsync(Display expected,CancellationToken stop)
 {
  if(expected is null||!ReferenceEquals(expected,Current))return false;Interlocked.Increment(ref generation);display=null;LastOutcome=null;
  try{var reply=await client.LevelAsync(expected.Observation,NewRebindLevelOperation.Confirm,stop);LastOutcome=reply;return reply.Code==NewRebindLevelCode.Confirmed;}
  catch(NewRebindUnifiedSelectedClient.StaleIntentException){return false;}
 }
 internal async Task CloseAsync(CancellationToken stop)
 {
  Interlocked.Increment(ref generation);var shown=Current;display=null;LastOutcome=null;if(shown is null)return;
  try{LastOutcome=await client.LevelAsync(shown.Observation,NewRebindLevelOperation.Cancel,stop);}
  catch(NewRebindUnifiedSelectedClient.StaleIntentException){}
 }
}
