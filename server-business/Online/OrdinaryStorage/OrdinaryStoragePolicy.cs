using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.OrdinaryCrafting;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed class StoredOrdinaryStorage
{
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public string PolicyId {get;set;}=OrdinaryStoragePolicy.Id;
    [JsonRequired] public uint CharacterId {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public long Completion279Revision {get;set;}
    [JsonRequired] public long AdoptionRevision {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredBagMoveLedger? BagMoves {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredEmptyMoveLedger? EmptyMoves {get;set;}
    [JsonRequired] public List<StorageReceipt> Receipts {get;set;}=[];
}
internal sealed record StorageReceipt([property:JsonRequired]string RequestId,[property:JsonRequired]int Generation,
    [property:JsonRequired]long ExpectedActorRevision,[property:JsonRequired]long ExpectedPlayerRevision,
    [property:JsonRequired]long InstanceId,[property:JsonRequired]int ItemGeneration,[property:JsonRequired]bool Deposit,
    [property:JsonRequired]int BagSlot,[property:JsonRequired]int StorageSlot);
internal static class OrdinaryStoragePolicy
{
    internal const string Id="new-ordinary-storage279-24-singleton-v1";
    internal const int Capacity=24, MaximumReceipts=512;
    internal static bool Unlocked(StoredAdventurePlayer p)=>p.NoviceHunting?.Completions.ContainsKey(279)==true&&
        (p.Tasks.GetValueOrDefault(StarterStoryPolicy.CompletionVariable(279))&StarterStoryPolicy.CompletionMask(279))!=0;
    internal static bool Admitted(StoredAdventurePlayer p,StoredAdventureItem i)=>i.Quantity==1&&i.Generation==1&&
        (i.SourceCatalogSha256==StarterStoryCatalog.SourceSha256 ||
         CityTourPolicy.ItemDefinition(i) is { } d&&CityTourPolicy.IsPinnedItem(i,d)||
         NovicePolicy.IsTail(i)||NovicePolicy.IsHeadgear(i)||OwnedCraftedStorageItem(p,i)||
         Headgear.HeadgearPolicy.OwnedCap(p,i));
    // Finite NEW extension: existing loaf plus one exactly receipt-owned crafted bandage.
    // Do not expand quest consumption's loaf-only IsOwnedProduct contract.
    private static bool OwnedCraftedStorageItem(StoredAdventurePlayer p,StoredAdventureItem i)=>
        OrdinaryCraftingService.IsOwnedProduct(p,i)||
        i is {Genre:1,Detail:0,Particular:1}&&OrdinaryCraftingService.IsOwnedRecipeProduct(p,i);
    internal static void Adopt(StoredAdventurePlayer p,long revision)
    {
        if(p.OrdinaryStorage is not null)return;
        if(!Unlocked(p))throw new InvalidDataException("storage_locked");
        p.OrdinaryStorage=new(){CharacterId=p.CharacterId,Generation=p.CharacterGeneration,Completion279Revision=p.NoviceHunting!.Completions[279].Revision,AdoptionRevision=revision};
        p.Inventory.StorageSlots=Enumerable.Repeat(0L,Capacity).ToList();
    }
    internal static int ReservedRevisions(StoredAdventurePlayer p)=>(p.Inventory.StorageSlots?.Count(id=>id!=0)??0)+((OrdinaryCraftingPolicy.Pending(p) is not null || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(p) is not null)?1:0)+(p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is {Completed:false}?1:0)+OrdinaryPractice.OrdinaryPracticePolicy.RemainingCommands(p)+OrdinarySparring.OrdinarySparringPolicy.RemainingCommands(p)+OrdinaryRetaliation.OrdinaryRetaliationStructure.ReservedCommands(p.Retaliation)+OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.ReservedCommands(p.LethalTraining);
    internal static long ReserveBytes(OnlineState s)=>s.AdventurePlayers.Values.Sum(p=>(long)(p.Inventory.StorageSlots?.Count(id=>id!=0)??0)*1024);
    internal static void ValidateItemTimeline(StoredAdventurePlayer p,StorageReceipt r)
    {
        var consumed=p.NoviceHunting!.Completions.Values.SingleOrDefault(c=>c.Consumed.Any(i=>i.InstanceId==r.InstanceId));
        var item=p.Inventory.Items.GetValueOrDefault(r.InstanceId)??consumed?.Consumed.Single(i=>i.InstanceId==r.InstanceId)??Headgear.HeadgearPolicy.Consumed(p,r.InstanceId)??OrdinaryBandageDiscardPolicy.Consumed(p,r.InstanceId)??OrdinaryBandageUse.OrdinaryBandageUsePolicy.Consumed(p,r.InstanceId)??OrdinaryLoafDiscard.OrdinaryLoafDiscardPolicy.Consumed(p,r.InstanceId);
        if(item is null||!Admitted(p,item)||item.Generation!=r.ItemGeneration)throw new InvalidDataException("storage_receipt_item_unowned");
        var discarded=p.BandageDiscards?.Receipts.SingleOrDefault(x=>x.Command.InstanceId==r.InstanceId);
        if(discarded is not null&&(r.ExpectedPlayerRevision>=discarded.Command.ExpectedPlayerRevision||r.ExpectedActorRevision>=discarded.Command.ExpectedActorRevision))throw new InvalidDataException("storage_after_discard");
        var loaf=p.LoafDiscards?.Receipts.SingleOrDefault(x=>x.Command.InstanceId==r.InstanceId);
        if(loaf is not null&&(r.ExpectedPlayerRevision>=loaf.Command.ExpectedPlayerRevision||r.ExpectedActorRevision>=loaf.Command.ExpectedActorRevision))throw new InvalidDataException("storage_after_loaf_discard");
        var used=p.BandageUses?.Receipts.SingleOrDefault(x=>x.Command.InstanceId==r.InstanceId);
        if(used is not null&&(r.ExpectedPlayerRevision>=used.Command.ExpectedPlayerRevision||r.ExpectedActorRevision>=used.Command.ExpectedActorRevision))throw new InvalidDataException("storage_after_use");
        long born=0,bornActor=0;
        if(NovicePolicy.IsTail(item))born=p.NoviceHunting.Rabbits.Single(x=>x.ItemInstance==r.InstanceId).PickupRevision;
        else if(NovicePolicy.IsHeadgear(item))born=p.NoviceHunting.Completions[281].Revision;
        else if(Headgear.HeadgearPolicy.OwnedCap(p,item))
        {
            // NEW storage compatibility for the exact fixed issued instance only.
            // A source tuple/hash alone is never issuance authority.
            born=p.HeadgearUse!.ExpectedPlayerRevision+1;bornActor=p.HeadgearUse.ExpectedActorRevision+1;
        }
        else if(OwnedCraftedStorageItem(p,item))
        {
            var craft=p.OrdinaryCrafting!.Receipts.Single(x=>x.ItemInstanceId==r.InstanceId);
            born=craft.TerminalPlayerRevision;
            // Newly admitted bandages must postdate the completed craft on both owners.
            // Existing loaf receipt compatibility is unchanged.
            if(craft.RecipeId==2)bornActor=craft.TerminalActorRevision;
        }
        else if(CityTourPolicy.ItemDefinition(item) is not null)born=p.CityTour!.Completions.Values.Single(x=>x.ItemInstanceId==r.InstanceId).CompletedAtPlayerRevision;
        // The original starter weapon has no per-item issuance revision receipt.
        // Its existing validated ownership/source and completed262 remain authoritative.
        if(r.ExpectedPlayerRevision<born||r.ExpectedActorRevision<bornActor||consumed is not null&&r.ExpectedPlayerRevision+1>=consumed.Revision)throw new InvalidDataException("storage_item_timeline");
    }
    internal static void Validate(OnlineState s)
    {
        OrdinaryLoafDiscard.OrdinaryLoafDiscardPolicy.Validate(s);
        OrdinaryBandageUse.OrdinaryBandageUsePolicy.Validate(s);
        OrdinaryBandageDiscardPolicy.Validate(s); // Also reached by every frozen-player history validator.
        foreach(var p in s.AdventurePlayers.Values)
        {
            var b=p.OrdinaryStorage;
            if(b is null){if(p.Inventory.StorageSlots is not null)throw new InvalidDataException("storage_entitlement_missing");continue;}
            if(b.Version!=1||b.PolicyId!=Id||b.CharacterId!=p.CharacterId||b.Generation!=p.CharacterGeneration||!Unlocked(p)||
                b.Completion279Revision!=p.NoviceHunting!.Completions[279].Revision||b.AdoptionRevision<b.Completion279Revision||b.AdoptionRevision>p.Revision||
                p.Inventory.StorageSlots is not {Count:Capacity}||b.Receipts is null||b.Receipts.Count+p.Inventory.StorageSlots.Count(id=>id!=0)>MaximumReceipts)throw new InvalidDataException("storage_schema");
            OrdinaryBagMovePolicy.Validate(s,p,b);
            OrdinaryBagEmptyMovePolicy.Validate(s,p,b);
            int reserve=ReservedRevisions(p);
            if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserve||s.Gameplay.Actors[p.CharacterId].Revision>long.MaxValue-reserve)throw new InvalidDataException("storage_withdrawal_revision_reserve");
            HashSet<string> ids=[];long last=b.AdoptionRevision-1,lastActor=0;Dictionary<long,int> locations=[];
            foreach(var r in b.Receipts)
            {
                if(r is null||!OrdinaryCraftingPolicy.RequestValid(r.RequestId)||!ids.Add(r.RequestId)||r.Generation!=p.CharacterGeneration||r.ExpectedPlayerRevision<last||r.ExpectedPlayerRevision>=p.Revision||
                    r.ExpectedActorRevision<1||r.ExpectedActorRevision<=lastActor||r.ExpectedActorRevision>=s.Gameplay.Actors[p.CharacterId].Revision||r.InstanceId<1||r.InstanceId>=p.Inventory.NextInstanceId||r.ItemGeneration!=1||
                    r.BagSlot<0||r.BagSlot>=p.Inventory.BagSlots.Count||r.StorageSlot<0||r.StorageSlot>=Capacity)throw new InvalidDataException("storage_receipt");
                ValidateItemTimeline(p,r);
                int old=locations.GetValueOrDefault(r.InstanceId,-1);
                if(r.Deposit?old!=-1||locations.Values.Contains(r.StorageSlot):old!=r.StorageSlot)throw new InvalidDataException("storage_history_location");
                locations[r.InstanceId]=r.Deposit?r.StorageSlot:-1;last=r.ExpectedPlayerRevision+1;lastActor=r.ExpectedActorRevision;
            }
            foreach(var (id,slot) in locations.Where(x=>x.Value>=0))if(p.Inventory.StorageSlots[slot]!=id)throw new InvalidDataException("storage_history_missing_item");
            foreach(long id in p.Inventory.StorageSlots.Where(x=>x!=0))
                if(!p.Inventory.Items.TryGetValue(id,out var item)||!Admitted(p,item)||!locations.TryGetValue(id,out int slot)||p.Inventory.StorageSlots[slot]!=id)throw new InvalidDataException("storage_unowned_item");
        }
    }
}
