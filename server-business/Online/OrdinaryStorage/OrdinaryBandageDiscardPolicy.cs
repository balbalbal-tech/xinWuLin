using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed class StoredBandageDiscards
{
 [JsonRequired] public int Version {get;set;}=1;
 [JsonRequired] public List<BandageDiscardReceipt> Receipts {get;set;}=[];
}
internal sealed record BandageDiscardReceipt([property:JsonRequired]string RequestId,
 [property:JsonRequired]OrdinaryBandageDiscardCommand Command,[property:JsonRequired]StoredAdventureItem Consumed);
internal static class OrdinaryBandageDiscardPolicy
{
 internal static bool Owned(StoredAdventurePlayer p,StoredAdventureItem i)=>i is {Genre:1,Detail:0,Particular:1,Quantity:1,Generation:1,EquipmentSlot:0}&&
  OrdinaryCraftingService.IsOwnedRecipeProduct(p,i)&&p.OrdinaryCrafting!.Receipts.Count(r=>r.Status=="completed"&&r.RecipeId==2&&r.ItemInstanceId==i.InstanceId)==1;
 internal static StoredAdventureItem? Consumed(StoredAdventurePlayer p,long id)=>p.BandageDiscards?.Receipts.SingleOrDefault(r=>r.Command.InstanceId==id)?.Consumed;
 internal static bool Eligible(StoredAdventurePlayer p,long id)=>p.Inventory.Items.TryGetValue(id,out var i)&&Owned(p,i)&&
  p.Inventory.BagSlots.Count(x=>x==id)==1&&!p.Inventory.Equipment.Values.Contains(id)&&p.Inventory.StorageSlots?.Contains(id)!=true&&Consumed(p,id) is null&&OrdinaryBandageUse.OrdinaryBandageUsePolicy.Consumed(p,id) is null;
 internal static void Validate(OnlineState s)
 {
  foreach(var p in s.AdventurePlayers.Values)
  {
   if(p.BandageDiscards is{} shape&&(shape.Version!=1||shape.Receipts is not {Count:>0 and <=OrdinaryBandageDiscardRules.MaximumReceipts}||shape.Receipts.Any(r=>r is null||r.Command is null||r.Consumed is null)))throw Bad("schema");
   // Completed bandages have no task/equipment consumption route. Every issued
   // singleton must remain live or have exactly one retained disposal receipt.
   foreach(var craft in p.OrdinaryCrafting?.Receipts.Where(x=>x.Status=="completed"&&x.RecipeId==2)??[])
   {
    bool live=p.Inventory.Items.ContainsKey(craft.ItemInstanceId);
    int retired=p.BandageDiscards?.Receipts.Count(x=>x.Command.InstanceId==craft.ItemInstanceId)??0;
    retired+=p.BandageUses?.Receipts.Count(x=>x.Command.InstanceId==craft.ItemInstanceId)??0;
    if(live?retired!=0:retired!=1)throw Bad("craft_conservation");
   }
   if(p.BandageDiscards is not{} b)continue;
   if(!OrdinaryBagMovePolicy.OrdinaryOwner(s,p)||!OrdinaryStoragePolicy.Unlocked(p)||b.Version!=1||b.Receipts is not {Count:>0 and <=OrdinaryBandageDiscardRules.MaximumReceipts})throw Bad("schema");
   long lastPlayer=0,lastActor=0;int sequence=0;HashSet<string> requests=[];HashSet<long> consumed=[];
   foreach(var r in b.Receipts)
   {
    if(r is null||!OrdinaryCraftingPolicy.RequestValid(r.RequestId)||!requests.Add(r.RequestId)||!OrdinaryBandageDiscardRules.Shape(r.Command)||r.Consumed is null)throw Bad("shape");
    var q=r.Command;var i=r.Consumed;
    if(q.Generation!=p.CharacterGeneration||q.ExpectedDiscardRevision!=sequence++||q.ExpectedPlayerRevision<=lastPlayer||q.ExpectedActorRevision<=lastActor||
      q.ExpectedPlayerRevision>=p.Revision||q.ExpectedActorRevision>=s.Gameplay.Actors[p.CharacterId].Revision||q.BagCell>=p.Inventory.BagSlots.Count||
      i.InstanceId!=q.InstanceId||i.Generation!=q.ItemGeneration||!consumed.Add(i.InstanceId)||!Owned(p,i)||i.InstanceId>=p.Inventory.NextInstanceId||
      OrdinaryBandageUse.OrdinaryBandageUsePolicy.Consumed(p,i.InstanceId) is not null||p.Inventory.Items.ContainsKey(i.InstanceId)||p.Inventory.BagSlots.Contains(i.InstanceId)||p.Inventory.Equipment.Values.Contains(i.InstanceId)||p.Inventory.StorageSlots?.Contains(i.InstanceId)==true||
      p.NoviceHunting!.Completions.Values.Any(c=>c.Consumed.Any(x=>x.InstanceId==i.InstanceId))||p.HeadgearUse?.Consumed.InstanceId==i.InstanceId)throw Bad("ownership");
    if(p.Revision==q.ExpectedPlayerRevision+1&&p.Inventory.BagSlots[q.BagCell]!=0)throw Bad("current_cell");
    var craft=p.OrdinaryCrafting!.Receipts.Single(c=>c.ItemInstanceId==i.InstanceId);
    if(craft.TerminalPlayerRevision>q.ExpectedPlayerRevision||craft.TerminalActorRevision>q.ExpectedActorRevision)throw Bad("birth_cut");
    bool stored=false;
    foreach(var t in p.OrdinaryStorage?.Receipts??[])
    {
     if(t.RequestId==r.RequestId||t.ExpectedPlayerRevision==q.ExpectedPlayerRevision||t.ExpectedActorRevision==q.ExpectedActorRevision)throw Bad("storage_collision");
     if(t.InstanceId!=i.InstanceId)continue;
     if(t.ExpectedPlayerRevision>=q.ExpectedPlayerRevision||t.ExpectedActorRevision>=q.ExpectedActorRevision)throw Bad("after_consumption");
     stored=t.Deposit;
    }
    if(stored)throw Bad("still_stored");
    foreach(var m in p.OrdinaryStorage?.BagMoves?.Receipts??[])
    {
     var v=m.Command;
     if(m.RequestId==r.RequestId||v.ExpectedPlayerRevision==q.ExpectedPlayerRevision||v.ExpectedActorRevision==q.ExpectedActorRevision)throw Bad("move_collision");
     if((v.SourceInstance==i.InstanceId||v.TargetInstance==i.InstanceId)&&(v.ExpectedPlayerRevision>=q.ExpectedPlayerRevision||v.ExpectedActorRevision>=q.ExpectedActorRevision))throw Bad("move_after_consumption");
    }
    lastPlayer=q.ExpectedPlayerRevision;lastActor=q.ExpectedActorRevision;
   }
   // The existing location replay validates every available withdrawal/swap witness.
   OrdinaryBagMoveReplay.Validate(p);
  }
 }
 internal static void RequireRetainedPrefix(StoredAdventurePlayer p,StoredAdventurePlayer old,long actorCut,long playerCut)
 {
  var before=old.BandageDiscards;var now=p.BandageDiscards;
  if(before is not null&&(now is null||now.Version!=before.Version||now.Receipts.Count<before.Receipts.Count))throw Bad("prefix");
  for(int n=0;n<(before?.Receipts.Count??0);n++)
   if(JsonSerializer.Serialize(before!.Receipts[n],BusinessStore.Json)!=JsonSerializer.Serialize(now!.Receipts[n],BusinessStore.Json))throw Bad("prefix_receipt");
  foreach(var r in (now?.Receipts??[]).Skip(before?.Receipts.Count??0))
   if(r.Command.ExpectedPlayerRevision<=playerCut||r.Command.ExpectedActorRevision<=actorCut)throw Bad("prefix_cut");
 }
 private static InvalidDataException Bad(string why)=>new("bandage_discard_"+why);
}
