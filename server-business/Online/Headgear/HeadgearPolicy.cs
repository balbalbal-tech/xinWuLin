using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.OrdinaryCrafting;
namespace Jianxia2.BusinessHost.Headgear;

// NEW fixed-creation compatibility choice, never a recovered GS GetBody bridge.
// One optional, versioned receipt; inventory remains the existing sole authority.
internal sealed class StoredHeadgearUse
{
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public string PolicyId {get;set;}=HeadgearPolicy.Id;
    [JsonRequired] public uint CharacterId {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public uint AppearanceId {get;set;}
    [JsonRequired] public string CreationSha256 {get;set;}="";
    [JsonRequired] public string OperationId {get;set;}="";
    [JsonRequired] public long ExpectedPlayerRevision {get;set;}
    [JsonRequired] public long ExpectedActorRevision {get;set;}
    [JsonRequired] public int BagCell {get;set;}
    [JsonRequired] public StoredAdventureItem Consumed {get;set;}=new();
    [JsonRequired] public long GrantedInstanceId {get;set;}
    [JsonRequired] public int Particular {get;set;}
    // Source call kept verbatim as provenance. Arguments6..11 are NOT interpreted.
    [JsonRequired] public int[] SourceAddItemArguments {get;set;}=[];
    [JsonRequired] public string Variant {get;set;}="new-fixed-base-no-random-modifiers-v1";
    [JsonRequired] public int BaseDurability {get;set;}=25;
    [JsonRequired] public int BaseOuterDefense {get;set;}=12;
    [JsonRequired] public int BaseInnerDefense {get;set;}=4;
}
internal static class HeadgearPolicy
{
    internal const string Id="new-fixed-creation-headgear-base-v1";
    internal const string CapSha256="d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439";
    internal static int Choice(StoredAdventurePlayer p)=>!AdventureInitialPolicy.ProfileValid(p)?0:
        p.AppearanceId==1011&&p.PolicyId==AdventureInitialPolicy.Id&&p.Gender=="male"?2:
        p.AppearanceId==10212&&p.PolicyId==AdventureInitialPolicy.FemaleId&&p.Gender=="female"?38:0;
    internal static string Name(int particular)=>particular switch {2=>"风雨巾",38=>"彩木发簪",_=>throw new InvalidDataException("headgear_profile_unsupported")};
    internal static int[] SourceVector(int particular)=>[0,103,particular,1,1,2,12,-1,-1,-1,-1];
    internal static bool IsCap(StoredAdventureItem i,int particular)=>particular is 2 or 38&&i.Genre==0&&i.Detail==103&&i.Particular==particular&&
        i.Name==Name(particular)&&i.Quantity==1&&i.Generation==1&&i.Weight==5&&i.RequiredLevel==8&&i.EquipmentSlot==0&&i.SourceCatalogSha256==CapSha256;
    internal static bool OwnedCap(StoredAdventurePlayer p,StoredAdventureItem i)=>p.HeadgearUse is{} r&&r.GrantedInstanceId==i.InstanceId&&IsCap(i,r.Particular);
    internal static StoredAdventureItem? Consumed(StoredAdventurePlayer p,long id)=>p.HeadgearUse is{} r&&r.Consumed is{} consumed&&consumed.InstanceId==id?consumed:null;
    internal static void Validate(OnlineState state)
    {
        foreach(var p in state.AdventurePlayers.Values)
        {
            if (state.CombatTestWorld?.Players.TryGetValue(p.CharacterId, out var test) == true)
            {
                if (CombatTest.CombatTestService.FreshProfileCode(state, p.CharacterId).Length != 0) throw new InvalidDataException("combat_test_mixed_ordinary_history");
                CombatTestItems.CombatTestItemPolicy.ValidatePlayer(p, test, state.Gameplay.Actors[p.CharacterId].Level);
                continue;
            }
            var r=p.HeadgearUse;
            if(r is null){if(p.Inventory.Items.Values.Any(i=>i.SourceCatalogSha256==CapSha256||i.Genre==0&&i.Detail==103))throw new InvalidDataException("headgear_receipt_missing");if(p.LoafDiscards is not null)ValidateIssuance(p);continue;}
            var a=state.Gameplay.Actors[p.CharacterId];int choice=Choice(p);
            if(r.Version!=1||r.PolicyId!=Id||r.CharacterId!=p.CharacterId||r.Generation!=p.CharacterGeneration||r.AppearanceId!=p.AppearanceId||
                choice==0||r.Particular!=choice||r.CreationSha256!=p.PolicySha256||!OrdinaryCraftingPolicy.RequestValid(r.OperationId)||
                r.ExpectedPlayerRevision<1||r.ExpectedPlayerRevision>=p.Revision||r.ExpectedActorRevision<1||r.ExpectedActorRevision>=a.Revision||
                r.BagCell<0||r.BagCell>=p.Inventory.BagSlots.Count||r.Consumed is null||!NovicePolicy.IsHeadgear(r.Consumed)||
                p.NoviceHunting?.Completions.TryGetValue(281,out var gift)!=true||gift is null||gift.GrantedItem!=r.Consumed.InstanceId||gift.Revision>r.ExpectedPlayerRevision||
                r.Consumed.InstanceId<1||r.GrantedInstanceId<=r.Consumed.InstanceId||r.GrantedInstanceId>=p.Inventory.NextInstanceId||
                p.Inventory.Items.ContainsKey(r.Consumed.InstanceId)||!p.Inventory.Items.TryGetValue(r.GrantedInstanceId,out var cap)||!IsCap(cap,choice)||
                p.Inventory.BagSlots.Count(id=>id==cap.InstanceId)+(p.Inventory.StorageSlots?.Count(id=>id==cap.InstanceId)??0)+p.Inventory.Equipment.Values.Count(id=>id==cap.InstanceId)!=1||
                p.Inventory.Equipment.Any(e=>e.Value==cap.InstanceId&&(e.Key!=Jianxia2.Shared.OrdinaryHeadgearFocusDefinitions.EquipmentLocation||!HeadgearFocus.HeadgearBirthPolicy.Authorised(state,p)))||
                r.SourceAddItemArguments is null||!r.SourceAddItemArguments.SequenceEqual(SourceVector(choice))||
                r.Variant!="new-fixed-base-no-random-modifiers-v1"||r.BaseDurability!=25||r.BaseOuterDefense!=12||r.BaseInnerDefense!=4)
                throw new InvalidDataException("headgear_receipt_invalid");
            if(p.Inventory.Items.Values.Count(i=>i.SourceCatalogSha256==CapSha256||i.Genre==0&&i.Detail==103)!=1)throw new InvalidDataException("headgear_extra_cap");
            // A stored bag must have returned before consumption. No transfer can
            // be resurrected at/after use. NEW fixed-cap storage uses the existing
            // canonical locations and ledger; it grants no equip/binding semantics.
            if(p.OrdinaryStorage is{} box)
                foreach(var transfer in box.Receipts.Where(x=>x.InstanceId==r.Consumed.InstanceId))
                    if(transfer.ExpectedPlayerRevision>=r.ExpectedPlayerRevision)throw new InvalidDataException("headgear_storage_order");
            // New domain has strict complete issuance/consumption conservation;
            // untouched legacy histories keep their pre-existing validation.
            ValidateIssuance(p);
        }
    }
    private static void ValidateIssuance(StoredAdventurePlayer p)
    {
        // Resolve metadata from the issuer, never from the retained item's
        // self-claimed tuple/hash. This is validation only, not item authority.
        Dictionary<long,(long Revision,Func<StoredAdventureItem,bool> Matches)> issued=[];
        void Issue(long id,long revision,Func<StoredAdventureItem,bool> matches)
        {
            if(id<1||id>=p.Inventory.NextInstanceId||!issued.TryAdd(id,(revision,matches)))throw new InvalidDataException("headgear_issuance_collision");
        }
        static bool IsStarter(StoredAdventureItem i)=>i.Genre==0&&i.Detail==0&&i.Particular==10015&&i.Generation==1&&i.Quantity==1&&
            i.Name=="侠少护腕"&&i.Weight==35&&i.RequiredLevel==1&&i.EquipmentSlot==2&&i.SourceCatalogSha256==StarterStory.StarterStoryCatalog.SourceSha256;
        // Existing starter262 grant is the sole first issued item; source starter
        // history has no exact issuance revision, so preserve that legacy fact.
        if(!p.Inventory.Items.TryGetValue(1,out var starter)||!IsStarter(starter))throw new InvalidDataException("headgear_legacy_first_issuance_unsupported");
        Issue(1,0,IsStarter);
        foreach(var c in p.CityTour!.Completions.Values.Where(x=>x.ItemInstanceId>0))
        {
            var definition=c.TaskId switch
            {
                264 or 265=>CityTourCatalog.Bag,266 or 267=>CityTourCatalog.Jade,268=>CityTourCatalog.Medicine,
                _=>throw new InvalidDataException("headgear_issuance_source")
            };
            // Preserve the existing legitimate stack-decrease allowance. Issuer
            // identity, generation and source stay pinned even when quantity falls.
            Issue(c.ItemInstanceId,c.CompletedAtPlayerRevision,i=>i.Generation==c.ItemGeneration&&i.Quantity<=c.ItemQuantity&&
                i.SourceCatalogSha256==CityTourPolicy.SourceFor(p.Gender)&&CityTourPolicy.IsPinnedItem(i,definition));
        }
        foreach(var rabbit in p.NoviceHunting!.Rabbits.Where(x=>x.ItemInstance>0))Issue(rabbit.ItemInstance,rabbit.PickupRevision,NovicePolicy.IsTail);
        foreach(var c in p.NoviceHunting.Completions.Values.Where(x=>x.GrantedItem>0))
        {
            if(c.Task!=281)throw new InvalidDataException("headgear_issuance_source");
            Issue(c.GrantedItem,c.Revision,NovicePolicy.IsHeadgear);
        }
        foreach(var c in p.OrdinaryCrafting?.Receipts.Where(x=>x.Status=="completed")??[])
            Issue(c.ItemInstanceId,c.TerminalPlayerRevision,i=>OrdinaryCraftingService.IsOwnedRecipeProduct(p,i));
        var r=p.HeadgearUse;
        if(r is not null)Issue(r.GrantedInstanceId,r.ExpectedPlayerRevision+1,i=>IsCap(i,r.Particular));
        var ordered=issued.OrderBy(x=>x.Key).ToArray();
        if(ordered.Length+1!=p.Inventory.NextInstanceId||!ordered.Select(x=>x.Key).SequenceEqual(Enumerable.Range(1,ordered.Length).Select(x=>(long)x))||
            ordered.Skip(1).Zip(ordered,(later,prior)=>later.Value.Revision>prior.Value.Revision).Any(ok=>!ok))throw new InvalidDataException("headgear_issuance_chronology");
        HashSet<long> consumed=[];
        foreach(var c in p.NoviceHunting.Completions.Values)
            foreach(var i in c.Consumed)
            {
                if(!consumed.Add(i.InstanceId)||!issued.TryGetValue(i.InstanceId,out var issuer)||issuer.Revision>=c.Revision)throw new InvalidDataException("headgear_consumption_chronology");
                if(!issuer.Matches(i))throw new InvalidDataException("headgear_issuance_metadata");
            }
        if(r is not null)
        {
        if(!consumed.Add(r.Consumed.InstanceId)||!issued.TryGetValue(r.Consumed.InstanceId,out var bagIssuer)||bagIssuer.Revision>r.ExpectedPlayerRevision)throw new InvalidDataException("headgear_double_consumption");
        if(!bagIssuer.Matches(r.Consumed))throw new InvalidDataException("headgear_issuance_metadata");
        }
        foreach(var discard in p.BandageDiscards?.Receipts??[])
        {
            var item=discard.Consumed;
            if(!consumed.Add(item.InstanceId)||!issued.TryGetValue(item.InstanceId,out var issuer)||issuer.Revision>discard.Command.ExpectedPlayerRevision||!issuer.Matches(item))throw new InvalidDataException("headgear_discard_conservation");
        }
        foreach(var discard in p.LoafDiscards?.Receipts??[])
        {
            var item=discard.Consumed;
            if(!consumed.Add(item.InstanceId)||!issued.TryGetValue(item.InstanceId,out var issuer)||issuer.Revision>discard.Command.ExpectedPlayerRevision||!issuer.Matches(item))throw new InvalidDataException("headgear_loaf_discard_conservation");
        }
        foreach(var use in p.BandageUses?.Receipts??[])
        {
            var item=use.Consumed;
            if(!consumed.Add(item.InstanceId)||!issued.TryGetValue(item.InstanceId,out var issuer)||issuer.Revision>use.Command.ExpectedPlayerRevision||!issuer.Matches(item))throw new InvalidDataException("headgear_use_conservation");
        }
        if(p.Inventory.Items.Keys.Any(id=>!issued.ContainsKey(id)||consumed.Contains(id))||issued.Keys.Any(id=>!consumed.Contains(id)&&!p.Inventory.Items.ContainsKey(id)))throw new InvalidDataException("headgear_inventory_conservation");
        foreach(var (id,item) in p.Inventory.Items)
            if(item.InstanceId!=id||!issued[id].Matches(item))throw new InvalidDataException("headgear_issuance_metadata");
    }
}
