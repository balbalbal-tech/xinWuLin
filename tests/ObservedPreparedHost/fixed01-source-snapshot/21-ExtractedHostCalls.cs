using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using static Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldHost;
// These invocation expressions and the committed-effects statement are extracted verbatim from the candidate Host.
// Only surrounding unrelated Host collaborators are explicit counting spies.
static class ExtractedHostCalls
{
 internal sealed class Invalidations {internal int Count;internal void Invalidate()=>Count++;}
 internal static (NewConfiguredAll31AttackResult Result,int Clears,int Invalidations) Attack(object hostGate,INewConfiguredAll31CombatSession all31,NewConfiguredAll31Attack request,NewConfiguredWorldPosition current)
 {
  object? field=null;int clears=0;void ClearPath()=>clears++;
  var spy=new Invalidations();var npc=spy;var quest=spy;var killQuest=spy;var guide=spy;var manual=spy;var generic=spy;var family=spy;var talkKill=spy;var normalGeneric=spy;
  var result=ExecuteOwnedAttack(hostGate,all31,request,field is not null,
                                ()=>{if(request.MapId==current.ClientMapId&&request.MapEpoch==current.MapEpoch&&request.WorldRevision==current.Revision){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();}},
                                ()=>{ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();});return(result,clears,spy.Count);
 }
 internal static (int Clears,int Invalidations) Effects(object hostGate,NewObservedPreparedStrikeRouteEvent observedPreparedEvent)
 {
  int clears=0;void ClearPath()=>clears++;var spy=new Invalidations();var npc=spy;var quest=spy;var killQuest=spy;var guide=spy;var manual=spy;var generic=spy;var family=spy;var talkKill=spy;var normalGeneric=spy;
  if(observedPreparedEvent.RequiresCommittedReconciliation)lock(hostGate){ClearPath();npc?.Invalidate();quest?.Invalidate();killQuest?.Invalidate();guide?.Invalidate();manual?.Invalidate();generic?.Invalidate();family?.Invalidate();talkKill?.Invalidate();normalGeneric?.Invalidate();}
  return(clears,spy.Count);
 }
 internal static Task<bool> Publish(NewObservedPreparedStrikeState state,NewObservedPreparedStrikeRouteReply reply,Stream stream,CancellationToken stop,INewConfiguredAll31CombatSession all31,Action ReconcileOwnedDeaths,Func<Task> Health,Func<Task> Progress,Func<Task> State,Func<Task> OrdinaryReaction)
 =>PublishOwnedAttackAsync(state.Phase,()=>FrameCodec.WriteJsonAsync(stream,NewConfiguredObservedPreparedStrikeRouteProtocol.Reply,reply,stop),()=>all31?.IsFaulted??true,ReconcileOwnedDeaths,Health,Progress,State,state.Phase=="Committed"?OrdinaryReaction:()=>Task.CompletedTask);
 internal static async Task<NewObservedPreparedStrikeRouteEvent?> Tick(object hostGate,NewConfiguredObservedPreparedStrikeRoute? observedPreparedRoute,Func<Task> TickOrdinaryOwner)
 {await TickOrdinaryOwner();return await AdvanceObservedPreparedAfterOrdinaryAsync(()=>Task.CompletedTask,()=>{lock(hostGate)return observedPreparedRoute?.Advance();});}
}
