using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
internal static partial class OrdinaryLoafDiscardPolicy
{
 // Caller validates ordinary creation, crafting and NoviceCompletion first.
 // This routine never calls full-root, Storage, Headgear or bag location replay.
 internal static void Validate(OnlineState state)
 {
  foreach(var p in state.AdventurePlayers.Values)
  {
   var h=p.LoafDiscards;ValidateShape(h);if(h is null)continue;
   Require(OrdinaryBagMovePolicy.OrdinaryOwner(state,p)&&state.Gameplay.Actors.ContainsKey(p.CharacterId),"owner");
   var actor=state.Gameplay.Actors[p.CharacterId];
   Require(p.NoviceHunting?.Completions.GetValueOrDefault(282) is not null&&
    (p.Tasks.GetValueOrDefault(StarterStoryPolicy.CompletionVariable(282))&StarterStoryPolicy.CompletionMask(282))!=0,"completion_missing");
   var completion=p.NoviceHunting!.Completions[282];
   Require(completion.Task==282&&completion.Revision>0,"completion_shape");
   string completionHash=CompletionHash(completion);
   foreach(var r in h.Receipts)
   {
    var q=r.Command;var item=r.Consumed;
    Require(q.Generation==p.CharacterGeneration&&q.ExpectedPlayerRevision<p.Revision&&q.ExpectedActorRevision<actor.Revision&&
     q.BagCell<p.Inventory.BagSlots.Count&&item.InstanceId<p.Inventory.NextInstanceId,"owner_cut");
    Require(r.Completion282PlayerRevision==completion.Revision&&r.Completion282Sha256==completionHash&&completion.Revision<=q.ExpectedPlayerRevision,"completion_anchor");
    Require(item is{Generation:1,Quantity:1,Genre:1,Detail:1,Particular:1,EquipmentSlot:0}&&
     OrdinaryCraftingService.IsOwnedProduct(p,item),"product");
    var births=p.OrdinaryCrafting!.Receipts.Where(c=>c.Status=="completed"&&c.RecipeId==1&&c.ItemInstanceId==item.InstanceId).ToArray();
    Require(births.Length==1&&births[0].RequestId==r.CraftRequestId,"unique_birth");
    var birth=births[0];
    Require(birth.TerminalPlayerRevision<=q.ExpectedPlayerRevision&&birth.TerminalActorRevision<=q.ExpectedActorRevision&&birth.TerminalUnixMs<=r.AcceptedUnixMs,"birth_cut");
    Require(!p.Inventory.Items.ContainsKey(item.InstanceId)&&!p.Inventory.BagSlots.Contains(item.InstanceId)&&
     !p.Inventory.Equipment.Values.Contains(item.InstanceId)&&p.Inventory.StorageSlots?.Contains(item.InstanceId)!=true&&
     !p.NoviceHunting.Completions.Values.Any(c=>c.Consumed.Any(i=>i.InstanceId==item.InstanceId))&&
     p.HeadgearUse?.Consumed.InstanceId!=item.InstanceId&&p.BandageDiscards?.Receipts.Any(x=>x.Command.InstanceId==item.InstanceId)!=true&&
     p.BandageUses?.Receipts.Any(x=>x.Command.InstanceId==item.InstanceId)!=true,"retired_item");
    if(p.Revision==q.ExpectedPlayerRevision+1)Require(p.Inventory.BagSlots[q.BagCell]==0,"current_cell");
    bool stored=false;
    foreach(var t in p.OrdinaryStorage?.Receipts??[])
    {
     Require(t.RequestId!=r.RequestId,"storage_nonce");
     Order(q.ExpectedPlayerRevision,q.ExpectedActorRevision,r.AcceptedUnixMs,t.ExpectedPlayerRevision,t.ExpectedActorRevision,null);
     if(t.InstanceId!=item.InstanceId)continue;
     Require(t.ExpectedPlayerRevision<q.ExpectedPlayerRevision&&t.ExpectedActorRevision<q.ExpectedActorRevision,"storage_after_consumption");stored=t.Deposit;
    }
    Require(!stored,"still_stored");
    foreach(var m in p.OrdinaryStorage?.BagMoves?.Receipts??[])
    {
     Require(m.RequestId!=r.RequestId,"move_nonce");var v=m.Command;
     Order(q.ExpectedPlayerRevision,q.ExpectedActorRevision,r.AcceptedUnixMs,v.ExpectedPlayerRevision,v.ExpectedActorRevision,null);
     if(v.SourceInstance==item.InstanceId||v.TargetInstance==item.InstanceId)
      Require(v.ExpectedPlayerRevision<q.ExpectedPlayerRevision&&v.ExpectedActorRevision<q.ExpectedActorRevision,"move_after_consumption");
    }
    foreach(var craft in p.OrdinaryCrafting.Receipts)
    {
     Require(craft.RequestId!=r.RequestId&&craft.CancelRequestId!=r.RequestId,"craft_nonce");
     Order(q.ExpectedPlayerRevision,q.ExpectedActorRevision,r.AcceptedUnixMs,craft.ExpectedPlayerRevision,craft.ExpectedActorRevision,craft.StartedUnixMs);
     if(craft.Status!="pending")Order(q.ExpectedPlayerRevision,q.ExpectedActorRevision,r.AcceptedUnixMs,craft.TerminalPlayerRevision-1,craft.TerminalActorRevision-1,craft.TerminalUnixMs);
    }
    foreach(var travel in p.FactionTravel?.Receipts??[])
     Order(q.ExpectedPlayerRevision,q.ExpectedActorRevision,r.AcceptedUnixMs,travel.Data.Request.ExpectedPlayerRevision,travel.Data.Request.ExpectedActorRevision,travel.Data.UnixMs);
    RequireForeignHistory(p,state.ActiveSkills.GetValueOrDefault(p.CharacterId),r);
    OrdinaryPracticeGrantClock.RequireLoafDiscardDistinct(p,actor,state.ActiveSkills.GetValueOrDefault(p.CharacterId),q.ExpectedPlayerRevision,q.ExpectedActorRevision);
   }
  }
 }
 // Foreign fields are real before-cuts. Missing historical time stays absent.
 internal static void Order(long player,long actor,long time,long otherPlayer,long otherActor,long? otherTime)
 {
  Require(otherPlayer<player?otherActor<actor&&(!otherTime.HasValue||otherTime.Value<=time):
   otherPlayer>player&&otherActor>actor&&(!otherTime.HasValue||otherTime.Value>=time),"foreign_order");
 }
}
