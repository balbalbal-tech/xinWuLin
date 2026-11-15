using System;using System.Linq;using System.Collections.Generic;using System.IO;using Jianxia2.Shared;
internal static class StoragePolicyCuts {
internal static bool Admitted(StoredAdventurePlayer p,StoredAdventureItem i)=>i.Quantity==1&&i.Generation==1&&
        (i.SourceCatalogSha256==StarterStoryCatalog.SourceSha256 ||
         CityTourPolicy.ItemDefinition(i) is { } d&&CityTourPolicy.IsPinnedItem(i,d)||
         NovicePolicy.IsTail(i)||NovicePolicy.IsHeadgear(i)||OwnedCraftedStorageItem(p,i)||
         Headgear.HeadgearPolicy.OwnedCap(p,i));
private static bool OwnedCraftedStorageItem(StoredAdventurePlayer p,StoredAdventureItem i)=>
        OrdinaryCraftingService.IsOwnedProduct(p,i)||
        i is {Genre:1,Detail:0,Particular:1}&&OrdinaryCraftingService.IsOwnedRecipeProduct(p,i);
private static void ValidateItemTimeline(StoredAdventurePlayer p,StorageReceipt r)
    {
        var consumed=p.NoviceHunting!.Completions.Values.SingleOrDefault(c=>c.Consumed.Any(i=>i.InstanceId==r.InstanceId));
        var item=p.Inventory.Items.GetValueOrDefault(r.InstanceId)??consumed?.Consumed.Single(i=>i.InstanceId==r.InstanceId)??Headgear.HeadgearPolicy.Consumed(p,r.InstanceId);
        if(item is null||!Admitted(p,item)||item.Generation!=r.ItemGeneration)throw new InvalidDataException("storage_receipt_item_unowned");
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
internal static bool BeforeAdmitted(StoredAdventurePlayer p,StoredAdventureItem i)=>i.Quantity==1&&i.Generation==1&&
        (i.SourceCatalogSha256==StarterStoryCatalog.SourceSha256 ||
         CityTourPolicy.ItemDefinition(i) is { } d&&CityTourPolicy.IsPinnedItem(i,d)||
         NovicePolicy.IsTail(i)||NovicePolicy.IsHeadgear(i)||OrdinaryCraftingService.IsOwnedProduct(p,i)||
         Headgear.HeadgearPolicy.OwnedCap(p,i));
internal static void Timeline(StoredAdventurePlayer p,StorageReceipt r)=>ValidateItemTimeline(p,r);
}
internal static class OrdinaryCraftingService {
internal static bool IsOwnedProduct(StoredAdventurePlayer p,StoredAdventureItem i)=>i is{Genre:1,Detail:1,Particular:1}&&IsOwnedRecipeProduct(p,i);
internal static bool IsOwnedRecipeProduct(StoredAdventurePlayer p, StoredAdventureItem i)
    {
        var receipts = p.OrdinaryCrafting?.Receipts.Where(r => r.Status == "completed" && r.ItemInstanceId == i.InstanceId).ToArray();
        if (receipts is not { Length: 1 } || !OrdinaryCraftingDefinitions.KnownId(receipts[0].RecipeId)) return false;
        var recipe = OrdinaryCraftingDefinitions.Recipe(receipts[0].RecipeId);
        return i.Generation == 1 && i.Name == recipe.Name && i.Quantity == 1 && i.Genre == recipe.OutputGenre && i.Detail == recipe.OutputDetail &&
            i.Particular == recipe.OutputParticular && i.Weight == recipe.OutputWeight && i.RequiredLevel == 1 && i.EquipmentSlot == 0 && i.SourceCatalogSha256 == OrdinaryCraftingPolicy.SourceSha256;
    }
}
