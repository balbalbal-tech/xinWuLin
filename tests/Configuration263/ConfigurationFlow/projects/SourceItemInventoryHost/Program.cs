using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
if(args.Length is <1 or >2)throw new ArgumentException("new disposable evidence output directory");
var output=Path.GetFullPath(args[0]);Directory.CreateDirectory(output);
int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
void Reject(Action action,string why){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){checks++;return;}throw new Exception("not rejected: "+why);}
string Hash(string s)=>SourceItemCatalog.Digest(s);
string Json<T>(T s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
T Clone<T>(T s)=>JsonSerializer.Deserialize<T>(Json(s),BusinessStore.Json)!;
var catalog=SourceItemCatalog.Shipping;
var p=new StoredAdventurePlayer{CharacterId=7,CharacterGeneration=1,Revision=3,Inventory=new(){Version=1,Width=AdventureInitialPolicy.BagWidth,Height=AdventureInitialPolicy.BagHeight,MaximumWeight=AdventureInitialPolicy.MaximumWeight,NextInstanceId=10,BagSlots=Enumerable.Repeat(0L,AdventureInitialPolicy.BagWidth*AdventureInitialPolicy.BagHeight).ToList()}};
var context=new SourceItemGrantContext(4,262,244,Hash("verified-test-task"),Hash("verified-server-operation"),Hash("request"),7,1,3,4,1003);
var authority=AuthorizedTaskItemGrant.FromCompiledFinish(catalog,context,"0,0,10015,1,1,-1,-1,-1,-1,-1,-1","侠少护腕");
string original=Json(p);
var proposal=SourceItemInventoryHostAdapter.StageTaskGrant(catalog,p,authority,[],3,50);
Check(Json(p)==original,"actual authoritative model not mutated while proposing");
var i=proposal.Inventory;var item=i.Items[10];
Check(item.InstanceId==10&&item.Particular==10015&&item.Genre==0&&item.Detail==0&&item.Name=="侠少护腕"&&item.Quantity==1&&item.Weight==35,"real StoredAdventureItem source metadata");
Check(i.NextInstanceId==11&&i.BagSlots[0]==10&&i.Equipment.Count==0&&item.EquipmentSlot==0,"actual single bag placement, no equipment");
AdventureCreationService.ValidateInventory(i,1);
p.Inventory=i;p.Revision=proposal.PlayerRevision;
SourceItemInventoryHostAdapter.ValidateTaskOnly(catalog,p,[proposal.Receipt]);
Check(p.Revision==4,"proposal revision joined by task owner");
var replay=SourceItemInventoryHostAdapter.StageTaskGrant(catalog,p,authority,[proposal.Receipt],999,999);
Check(replay.Replayed&&Json(replay.Inventory)==Json(p.Inventory)&&p.Inventory.NextInstanceId==11,"replay no reserve allocation or duplicate");
var caps=catalog.Grants.Values.Select(SourceItemWireProjection.Capability).ToArray();
var binding=new SourceItemTaskGrantBinding(262,244,context.TaskDefinitionIdentity,proposal.Receipt.DefinitionIdentity,proposal.Receipt.RawSourceArguments);
var entry=new SourceItemGrantBagEntry(10,1,0,0,10015,"侠少护腕",1,0,0,35,1,item.SourceCatalogSha256);
Check(SourceItemGrantContract.IsBagStateValid(caps,[binding],[SourceItemWireProjection.Receipt(proposal.Receipt)],[entry],catalog.Identity,7,1,4),"actual inventory readonly shared contract projection");
Check(!caps[0].CanEquip&&!caps[0].CanUse&&!caps[0].CombatStatsAvailable,"no executable weapon medicine stats capability");
foreach(string bad in new[]{"name","weight","slot","source","next","remove","moved","storage"})
{
 var b=Clone(p);switch(bad){case "name":b.Inventory.Items[10].Name="刀";break;case "weight":b.Inventory.Items[10].Weight++;break;case "slot":b.Inventory.Items[10].EquipmentSlot=2;break;case "source":b.Inventory.Items[10].SourceCatalogSha256=Hash("fake");break;case "next":b.Inventory.NextInstanceId=10;break;case "remove":b.Inventory.Items.Clear();b.Inventory.BagSlots[0]=0;break;case "moved":b.Inventory.BagSlots[0]=0;b.Inventory.BagSlots[1]=10;break;case "storage":b.Inventory.StorageSlots=[];break;}
 Reject(()=>SourceItemInventoryHostAdapter.ValidateTaskOnly(catalog,b,[proposal.Receipt]),bad);
}
// NEW synthetic verified task contexts exercise carrying-capacity arithmetic on real Host models.
// They are not a claim that the original source offers these task IDs or permits repeated task262 grants.
var many=Clone(p);var all=new List<SourceItemGrantReceipt>{proposal.Receipt};
for(int n=1;n<28;n++)
{
 var c=context with{Sequence=4+n,TaskId=1000+n,ActionSourceId=2000+n,TaskDefinitionIdentity=Hash("NEW-test-task"+n),OperationId=Hash("NEW-test-operation"+n),RequestHash=Hash("NEW-test-request"+n),PlayerRevisionBefore=many.Revision,PlayerRevisionAfter=many.Revision+1,AcceptedMs=1003+n};
 var q=SourceItemInventoryHostAdapter.StageTaskGrant(catalog,many,AuthorizedTaskItemGrant.FromCompiledFinish(catalog,c,proposal.Receipt.RawSourceArguments,"侠少护腕"),all,1,35);
 Check(!ReferenceEquals(q.Inventory.Items[10],many.Inventory.Items[10]),"proposal existing item values are deep-copied");
 many.Inventory=q.Inventory;many.Revision=q.PlayerRevision;all.Add(q.Receipt);
}
Check(many.Inventory.CurrentWeight==980&&many.Inventory.NextInstanceId==38,"real inventory carrying weight after 28 independent synthetic grants");
var fullContext=context with{Sequence=32,TaskId=1100,ActionSourceId=2100,TaskDefinitionIdentity=Hash("NEW-test-overweight"),OperationId=Hash("NEW-test-overweight-op"),RequestHash=Hash("NEW-test-overweight-request"),PlayerRevisionBefore=many.Revision,PlayerRevisionAfter=many.Revision+1,AcceptedMs=1100};
string fullBefore=Json(many);
Reject(()=>SourceItemInventoryHostAdapter.StageTaskGrant(catalog,many,AuthorizedTaskItemGrant.FromCompiledFinish(catalog,fullContext,proposal.Receipt.RawSourceArguments,"侠少护腕"),all,1,35),"actual weight capacity 1000 rejects item29");
Check(Json(many)==fullBefore,"actual failed append cannot mutate bag, item, revision or counter");
var bytes=JsonSerializer.SerializeToUtf8Bytes(new HostFixture(p,proposal.Receipt),BusinessStore.Json);
string path=Path.Combine(output,"host-adapter-new-test-fixture.json");File.WriteAllBytes(path,bytes);
var cold=JsonSerializer.Deserialize<HostFixture>(File.ReadAllBytes(path),BusinessStore.Json)!;
SourceItemInventoryHostAdapter.ValidateTaskOnly(catalog,cold.Player,[cold.Receipt]);AdventureCreationService.ValidateInventory(cold.Player.Inventory,1);
Check(cold.Player.Inventory.Items[10].Name=="侠少护腕"&&cold.Player.Inventory.NextInstanceId==11,"JSON reload of actual Host stored inventory types");
if(args.Length==2)
{
 // Read only a successful current test world, never migrate or overwrite it. It contains test-account data and is not packaged.
 string pathRoot=Path.GetFullPath(args[1]);byte[] originalRoot=File.ReadAllBytes(pathRoot);
 var state=JsonSerializer.Deserialize<OnlineState>(originalRoot,BusinessStore.Json)!;
 uint id=state.MobileTumoWeapons!.Single(x=>x.Value.ConfiguredEquipmentV2 is{Receipts.Count:2}).Key;
 var owner=state.MobileTumoWeapons![id];var med=MobileRootMedicinePolicy.ConfiguredGrant(state,id)!;
 MobileTumoEquipmentPolicy.ValidatePlayer(state,id);BusinessStore.Validate(state);checks++;
 Type rootAdapter=typeof(HostFixture).Assembly.GetType("Jianxia2.BusinessHost.RootDynamicInventoryPolicy")??typeof(BusinessStore).Assembly.GetType("Jianxia2.BusinessHost.RootDynamicInventoryPolicy")!;
 object? Invoke(string method,params object?[] values){try{return rootAdapter.GetMethod(method,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.Invoke(null,values);}catch(System.Reflection.TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
 long Expected(StoredTumoWeaponOwner o,ConfiguredMedicineGrantV3? m)=>(long)Invoke("Expected",o,m)!;
 Check(owner.Version==5&&med.Item.SourceInstanceId==11&&!state.AdventurePlayers[id].Inventory.Items.ContainsKey(11),"read-only current owner5/medicine3 consumed item11 fixture");
 Check(Expected(owner,med)==13&&state.AdventurePlayers[id].Inventory.NextInstanceId==13,"root core union10 equipment11 consumed medicine12 equipment retains next13");
 Invoke("Validate",state,id);checks++;
 var ledger=owner.ConfiguredEquipmentV2!;var first=ledger.Receipts[0];var second=ledger.Receipts[1];
 StoredTumoWeaponOwner Owner(params ConfiguredWeaponReceiptV2[] receipts)=>owner with{ConfiguredEquipmentV2=ledger with{Receipts=receipts}};
 Reject(()=>Expected(owner with{Generation=owner.Generation+1},med),"root owner generation");
 Reject(()=>Expected(Owner(first with{SourceBinding=first.SourceBinding! with{SourceSha256=Hash("unregistered")}},second),med),"root registered owner5 source remains strict");
 Reject(()=>Expected(Owner(first with{DefinitionSha256=Hash("fake")},second),med),"root source definition hash");
 Reject(()=>Expected(owner,med with{Name="forged medicine"}),"root medicine3 archive metadata");
 Reject(()=>Expected(Owner(first,second with{Instance=second.Instance with{SourceInstanceId=11}}),med),"root cross-producer duplicate ID");
 Reject(()=>Expected(Owner(first,second with{PlayerRevisionBefore=med.PlayerRevision-1,PlayerRevisionAfter=med.PlayerRevision}),med),"root equal revision rejected even when operations might match");
 Reject(()=>Expected(Owner(first,second with{AcceptedMs=med.AcceptedMs-1}),med),"root historical time ordering");
 var lost=Clone(state);lost.MobileTumoWeapons![id]=Owner(first);Reject(()=>Invoke("Validate",lost,id),"root cannot forget historical grant and reuse ID12");
 var phase=new StoredTumoWeaponOwner{Character=id,Generation=1};
 Check((long)Invoke("Current",phase,false,null)! ==4&&(long)Invoke("Current",phase,true,null)! ==8,"current profile pre-grant phases4/8 unchanged (not save migration)");
 Check(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(pathRoot)).SequenceEqual(System.Security.Cryptography.SHA256.HashData(originalRoot)),"private source test world not written");
 Console.WriteLine(rootAdapter.Assembly == typeof(BusinessStore).Assembly ? "PASS rebuilt Host root adapter, read-only current owner5/source/med3 union and strict rejection checks" : "PASS locally compiled root adapter against current262 Host types, read-only owner5/source/med3 checks");
}
Console.WriteLine($"PASS SourceItemInventoryHost actual StoredAdventureInventory append/view/shape/replay/JSON-reload: {checks}; no BusinessStore transaction, TCP or GUI claim.");
internal sealed record HostFixture(StoredAdventurePlayer Player,SourceItemGrantReceipt Receipt);
