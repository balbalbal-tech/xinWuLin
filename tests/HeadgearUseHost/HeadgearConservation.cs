using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.Headgear;
internal sealed partial class StarterTownSuite
{
    private static void RetypeUnknown(StoredAdventureItem item)
    {
        item.Genre=99;item.Detail=99;item.Particular=99;item.Name="audit";
        item.Quantity=1;item.Weight=0;item.RequiredLevel=1;item.EquipmentSlot=0;
        item.SourceCatalogSha256=new string('0',64);
    }
    private void LegacyHeadgearCompatibility(TrainingHostFixture f,uint id)
    {
        string original=f.StateJson();var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;
        BusinessStore.Validate(state);
        var node=JsonSerializer.SerializeToNode(state.AdventurePlayers[id],BusinessStore.Json)!;
        Check(state.AdventurePlayers[id].HeadgearUse is null&&node["HeadgearUse"] is null&&!node.AsObject().ContainsKey("HeadgearUse"),"untouched absent headgear domain round trips without a null field");
        foreach(bool crafted in new[]{false,true})
        {
            var copy=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;var p=copy.AdventurePlayers[id];
            long target=crafted?p.OrdinaryCrafting!.Receipts.Last(r=>r.Status=="completed").ItemInstanceId:p.CityTour!.Completions[CityTourPolicy.FirstTask(p.Gender)].ItemInstanceId;
            RetypeUnknown(p.Inventory.Items[target]);BusinessStore.Validate(copy);
            Check(copy.AdventurePlayers[id].HeadgearUse is null,"absent-domain legacy acceptance unchanged for unknown retyped "+(crafted?"craft":"city")+" object; never committed");
        }
    }
    private void HeadgearConservation(TrainingHostFixture f,uint id,string gender)
    {
        string original=f.StateJson();
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;
        string Failure(OnlineState state,bool domainOnly=false)
        {
            try{if(domainOnly)HeadgearPolicy.Validate(state);else BusinessStore.Validate(state);return "";}
            catch(InvalidDataException error){return error.Message;}
        }
        StoredAdventureItem City(StoredAdventurePlayer p)=>p.Inventory.Items[p.CityTour!.Completions[CityTourPolicy.FirstTask(p.Gender)].ItemInstanceId];
        StoredAdventureItem Craft(StoredAdventurePlayer p)=>p.Inventory.Items[p.OrdinaryCrafting!.Receipts.Last(r=>r.Status=="completed"&&p.Inventory.Items.ContainsKey(r.ItemInstanceId)).ItemInstanceId];
        var regressions=new List<object>();var failures=new List<string>();
        foreach(var test in new (string Name,Func<StoredAdventurePlayer,StoredAdventureItem> Item)[]{("retained-city-reward",City),("retained-craft-product",Craft)})
        {
            var damaged=Clone();RetypeUnknown(test.Item(damaged.AdventurePlayers[id]));
            string rejection=Failure(damaged);failures.Add(rejection);
            regressions.Add(new{test.Name,changes="tuple plus catalog hash and ordinary metadata; issued instance ID retained",rejection,rejected=rejection.Length>0});
        }
        // Write both outcomes before the assertion, preserving a useful regression
        // record even when the pre-fix production code admits both corruptions.
        File.WriteAllText(Path.Combine(report,"headgear-conservation-"+gender+".json"),JsonSerializer.Serialize(new{gender,regressions},new JsonSerializerOptions{WriteIndented=true}));
        Check(failures.All(x=>x=="headgear_issuance_metadata"),"all live issued objects bound to issuing metadata: "+string.Join(",",failures));
        var mutations=new (string Name,Action<StoredAdventureItem> Change)[]
        {
            ("instance",i=>i.InstanceId++),("generation",i=>i.Generation++),("genre",i=>i.Genre=99),
            ("detail",i=>i.Detail=99),("particular",i=>i.Particular=999),("name",i=>i.Name="audit"),
            ("quantity",i=>i.Quantity++),("weight",i=>i.Weight++),("required-level",i=>i.RequiredLevel++),
            ("equipment-slot",i=>i.EquipmentSlot++),("catalog-sha256",i=>i.SourceCatalogSha256=new string('0',64)),
            ("tuple-and-catalog",RetypeUnknown)
        };
        var matrix=new List<object>();
        foreach(var test in new (string Name,Func<StoredAdventurePlayer,StoredAdventureItem> Item)[]
        {
            ("retained-city-reward",City),("retained-craft-product",Craft),
            ("consumed-craft-product",p=>p.NoviceHunting!.Completions[282].Consumed.Single()),
            ("consumed-rabbit-tail",p=>p.NoviceHunting!.Completions[279].Consumed[0]),
            ("consumed-headgear-bag",p=>p.HeadgearUse!.Consumed)
        })
        foreach(var mutation in mutations)
        {
            var damaged=Clone();mutation.Change(test.Item(damaged.AdventurePlayers[id]));
            string full=Failure(damaged),domain=Failure(damaged,true);
            Check(full.Length>0&&domain.Length>0,"issuer metadata binds both retained and consumed "+test.Name+":"+mutation.Name);
            matrix.Add(new{issuer=test.Name,field=mutation.Name,fullRejection=full,domainRejection=domain});
        }
        // Prior city rules explicitly permit decreased stacks. Keep the valid
        // range without inventing an actual medicine-use transaction.
        foreach(int quantity in new[]{1,19,20})
        {
            var copy=Clone();var p=copy.AdventurePlayers[id];
            p.Inventory.Items[p.CityTour!.Completions[268].ItemInstanceId].Quantity=quantity;
            BusinessStore.Validate(copy);HeadgearPolicy.Validate(copy);
            Check(true,"new domain preserves admitted city stack quantity "+quantity);
        }
        File.WriteAllText(Path.Combine(report,"headgear-issuance-metadata-"+gender+".json"),JsonSerializer.Serialize(new{gender,passed=true,negativeCases=matrix.Count,matrix,cityQuantityCompatibility=new[]{1,19,20},positiveQuantityCasesAreReadOnlyClones=true},new JsonSerializerOptions{WriteIndented=true}));
    }
}
