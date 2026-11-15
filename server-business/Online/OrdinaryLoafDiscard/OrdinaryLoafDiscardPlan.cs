using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
// Arithmetic only: caller must authenticate owner, source, full root and current cell.
internal static class OrdinaryLoafDiscardPlan
{
 internal const string Policy="new-ordinary-recipe1-discard-after282-v1";
 internal const int MaximumReceipts=128,MaximumBagCells=64;
 internal sealed record Change(long PlayerAfter,long ActorAfter,int DiscardRevisionAfter,long NextInstanceId);
 internal static bool TryPlan(OrdinaryLoafDiscardCommand? q,long player,long actor,int receipts,
  long nextInstanceId,long maximumPlayerRevision,long reservedCommands,out Change? change)
 {
  change=null;
  if(q is null||q.Generation<=0||q.ItemGeneration!=1||q.InstanceId<=0||q.InstanceId>=nextInstanceId||
   q.BagCell is <0 or >=MaximumBagCells||receipts is <0 or >=MaximumReceipts||q.ExpectedDiscardRevision!=receipts||
   player<=0||actor<=0||q.ExpectedPlayerRevision!=player||q.ExpectedActorRevision!=actor||
   reservedCommands<0||reservedCommands>=maximumPlayerRevision||player>=maximumPlayerRevision-reservedCommands||
   actor>=long.MaxValue-reservedCommands)return false;
  change=new(player+1,actor+1,receipts+1,nextInstanceId);return true;
 }
}
