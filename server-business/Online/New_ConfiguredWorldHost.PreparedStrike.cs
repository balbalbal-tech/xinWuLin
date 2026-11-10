using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public static partial class NewConfiguredWorldHost
{
 public const string PreparedStrikeOption="--configured-world-prepared-strike";
 // Actual Host attack dispatch. Never clear a path or revoke UI capabilities for a blocked ordinary request.
 internal static NewConfiguredAll31AttackResult ExecuteOwnedAttack(object hostGate,INewConfiguredAll31CombatSession owner,NewConfiguredAll31Attack request,bool field,Action beforeOrdinary,Action afterField)
 {
  lock(hostGate)
  {
   if(!field&&!(owner is NewConfiguredManualLevelCombatSession ordinary&&(ordinary.PreparedStrikeBlocksOrdinaryAttack||ordinary.ObservedPreparedStrikeBlocksOrdinaryAttack)))beforeOrdinary();
   var result=owner.Attack(request);
   if(field&&result.Code=="Committed")afterField();
   return result;
  }
 }
 // The real ordinary AI/health task is awaited first; prepared work re-reads authority afterward.
 internal static async Task<NewPreparedStrikeRouteEvent?> AdvancePreparedAfterOrdinaryAsync(Func<Task> ordinaryAi,Func<NewPreparedStrikeRouteEvent?> prepared)
 {await ordinaryAi();return prepared();}
 // Used by the actual prepared path, preserving ordinary write/fault/reconcile/state order without refactoring its negotiated Field reply.
 internal static async Task<bool> PublishOwnedAttackAsync(string code,Func<Task> writeResult,Func<bool> faulted,Action reconcile,Func<Task> health,Func<Task> progress,Func<Task> state,Func<Task> reaction)
 {
  await writeResult();if(faulted())return false;
  if(code=="Committed"){reconcile();await health();await progress();}
  await state();await reaction();return true;
 }
}
