using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
// Read-only local admission facts, NOT full cold validation. Full-root/source/clock,
// frozen-prefix and inventory replay integration are mandatory before any producer.
internal static partial class OrdinaryLoafDiscardPolicy
{
 internal static string CandidateCode(StoredAdventurePlayer p,StoredLoafDiscards? ledger,OrdinaryLoafDiscardCommand q)
 {
  if(q is null||q.Generation!=p.CharacterGeneration||q.ItemGeneration!=1||q.BagCell<0||q.BagCell>=p.Inventory.BagSlots.Count||
   q.InstanceId<=0||p.Inventory.BagSlots[q.BagCell]!=q.InstanceId||!p.Inventory.Items.TryGetValue(q.InstanceId,out var item))return "loaf_discard_item_stale";
  if(p.NoviceHunting?.Completions.GetValueOrDefault(282) is not{} completion||completion.Task!=282||
   completion.Revision<=0||completion.Revision>q.ExpectedPlayerRevision||
   (p.Tasks.GetValueOrDefault(StarterStoryPolicy.CompletionVariable(282))&StarterStoryPolicy.CompletionMask(282))==0)return "loaf_discard_complete282_first";
  if(item.Generation!=1||item.Quantity!=1||item.Genre!=1||item.Detail!=1||item.Particular!=1||
   !OrdinaryCraftingService.IsOwnedProduct(p,item)||p.OrdinaryCrafting!.Receipts.Count(r=>r.Status=="completed"&&r.RecipeId==1&&r.ItemInstanceId==item.InstanceId)!=1)
   return "loaf_discard_recipe1_required";
  if(p.Inventory.BagSlots.Count(x=>x==item.InstanceId)!=1||p.Inventory.Equipment.Values.Contains(item.InstanceId)||p.Inventory.StorageSlots?.Contains(item.InstanceId)==true||
   p.NoviceHunting.Completions.Values.Any(c=>c.Consumed.Any(i=>i.InstanceId==item.InstanceId))||p.HeadgearUse?.Consumed.InstanceId==item.InstanceId||
   p.BandageDiscards?.Receipts.Any(r=>r.Command.InstanceId==item.InstanceId)==true||p.BandageUses?.Receipts.Any(r=>r.Command.InstanceId==item.InstanceId)==true||
   ledger?.Receipts.Any(r=>r.Command.InstanceId==item.InstanceId)==true)return "loaf_discard_already_referenced";
  var birth=p.OrdinaryCrafting.Receipts.Single(r=>r.Status=="completed"&&r.RecipeId==1&&r.ItemInstanceId==item.InstanceId);
  if(birth.TerminalPlayerRevision>q.ExpectedPlayerRevision||birth.TerminalActorRevision>q.ExpectedActorRevision)return "loaf_discard_birth_cut";
  return "";
 }
}
