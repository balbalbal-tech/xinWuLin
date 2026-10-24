using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;
int checks=0;void Check(bool b,string s){if(!b)throw new Exception(s);checks++;}
void Reject(Action a,string s){try{a();}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException){checks++;return;}throw new Exception("accepted "+s);}
var d=ConfiguredEquipmentDirectory.Current;var p=ConfiguredCombatTestItemCatalog.Registry;
Check(d.Definitions.Count==87,"full logical directory");Check(p.Definitions.Count==28,"bounded default plan");Check(p.Identity=="23b8eefcc3eb7164549fbb817cb465a26c5a1b35c4d48bdc54e7edea8ef83d61","default bytes unchanged");Check(p.Definitions.Sum(x=>x.Weight)==2745,"default stats unchanged");
Check(d.PageSize==12&&d.PageCount==8,"independent page budget");Check(Enumerable.Range(0,d.PageCount).SelectMany(d.Page).SequenceEqual(d.Definitions),"pages complete sorted directory");Check(d.Page(7).Count==3,"last page");Reject(()=>d.Page(-1),"negative page");Reject(()=>d.Page(8),"past page");
foreach(var item in d.Definitions){Check(d.Require(item.Key)==item,"dictionary lookup");Check(CombatTestItemPolicy.Definition(item.Genre,item.Detail,item.Particular)==item,"production logical lookup");bool eligible=p.Definitions.Any(x=>x.Key==item.Key);Check(CombatTestItemPolicy.DefinitionAdmitted(item)==eligible,"runtime inventory/equip gate");Check(d.GrantEligible(item.Key)==eligible,"plan not directory authorizes grant");Check(CombatTestItemPolicy.TryConfiguredSingle("grant-configured-item:"+item.Key,out _)==eligible,"unplanned tuple cannot grant");if(!eligible)Check(d.Presentation(item.Key)=="unproven","59 unproven presentation");}
Check(d.Definitions.Count(x=>d.Presentation(x.Key)=="unproven")==59,"logical not visual");Check(d.Definitions.Count(x=>d.Presentation(x.Key)=="registered-binding")==3,"mapped three");
byte[] original=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.Directory");
byte[] Change(Action<JsonObject> f){var n=JsonNode.Parse(original)!.AsObject();f(n);return System.Text.Encoding.UTF8.GetBytes(n.ToJsonString());}
void Bad(Action<JsonObject> f,string label)=>Reject(()=>ConfiguredEquipmentDirectory.Parse(Change(f),ConfiguredCombatTestItemCatalog.Embedded),label);
Bad(n=>n["schemaVersion"]=2,"version");Bad(n=>n["pageSize"]=0,"zero page size");Bad(n=>n["pageSize"]=33,"page size bound");Bad(n=>n.Remove("pageSize"),"missing field");Bad(n=>n["unknown"]=true,"unknown field");Bad(n=>n["chunks"]!.AsArray().Add(n["chunks"]![0]!.DeepClone()),"duplicate resource");Bad(n=>n["chunks"]![0]!["sha256"]=new string('0',64),"hash drift");Bad(n=>n["chunks"]![0]!["resource"]=null,"null resource");Bad(n=>n["presentation"]!["newFallbackDetails"]=new JsonArray(0),"unknown fallback");Bad(n=>n["presentation"]!["newFallbackDetails"]=new JsonArray(5,5),"duplicate fallback");Bad(n=>n["presentation"]!["newFallbackDetails"]=new JsonArray(),"unmapped plan no presentation");Bad(n=>n["defaultPlan"]!["sha256"]=new string('0',64),"plan pin drift");
var duplicate=JsonNode.Parse(original)!.AsObject();var dup=duplicate["chunks"]![0]!.DeepClone();dup["resource"]="ConfiguredEquipment.Definitions.duplicate";duplicate["chunks"]!.AsArray().Add(dup);
Reject(()=>ConfiguredEquipmentDirectory.Parse(System.Text.Encoding.UTF8.GetBytes(duplicate.ToJsonString()),name=>ConfiguredCombatTestItemCatalog.Embedded(name=="ConfiguredEquipment.Definitions.duplicate"?"ConfiguredEquipment.Definitions.1":name)),"cross-chunk tuple/runtime-key collision");
var noDirectoryMember=JsonNode.Parse(original)!.AsObject();noDirectoryMember["chunks"]!.AsArray().RemoveAt(2);Reject(()=>ConfiguredEquipmentDirectory.Parse(System.Text.Encoding.UTF8.GetBytes(noDirectoryMember.ToJsonString()),ConfiguredCombatTestItemCatalog.Embedded),"plan member absent from directory");
var repaged=ConfiguredEquipmentDirectory.Parse(Change(n=>n["pageSize"]=8),ConfiguredCombatTestItemCatalog.Embedded);Check(repaged.PageSize==8&&repaged.DefaultPlan.Identity==p.Identity&&repaged.DefaultPlan.Definitions.Count==28,"page configuration cannot expand grant plan");
var resources=args[0];var sources=new Dictionary<string,byte[]>();foreach(var f in new[]{"cap","cloth","ring","shoe","usable","weapon"}){var path="settings/item/"+f+".txt";sources.Add(path,File.ReadAllBytes(Path.Combine(resources,"original",path)));}d.Verify(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),sources);checks++;sources["settings/item/weapon.txt"][100]^=1;Reject(()=>d.Verify(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),sources),"source drift");
QaEnvironment.Initialize(Path.GetFullPath(args[1]),resources);
using(var fixture=new Fixture(Path.Combine(Path.GetFullPath(args[2]),"directory-"+Guid.NewGuid().ToString("N")),true))
{
 Check(fixture.Service.Open(fixture.Caller).Accepted,"actual service menu");Check(fixture.Service.Command(fixture.Caller,fixture.Request(ConfiguredCombatTestItemCatalog.Action,1)).Accepted,"actual service default28 grant");
 foreach(var item in d.Definitions.Where(x=>!d.GrantEligible(x.Key)))
 {
  var forged=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(fixture.Store.State,BusinessStore.Json),BusinessStore.Json)!;
  var player=forged.AdventurePlayers[1];var test=forged.CombatTestWorld!.Players[1];var stored=player.Inventory.Items.Values.First();
  stored.Genre=item.Genre;stored.Detail=item.Detail;stored.Particular=item.Particular;stored.Name=item.Name;stored.Weight=item.Weight;stored.RequiredLevel=item.RequiredLevel;stored.EquipmentSlot=item.EquipmentSlot;stored.SourceCatalogSha256=item.SourceSha256;
  test.Items!.Issued[stored.InstanceId].ItemKey=item.Key;
  Reject(()=>CombatTestItemPolicy.ValidatePlayer(player,test,forged.Gameplay.Actors[1].Level),"forged logical-only item with old28 ledger rejected");
  string before=JsonSerializer.Serialize(forged,BusinessStore.Json);
  Check(QaEnvironment.Items.Apply(forged,1,"equip",stored.InstanceId,1,2,"00000000000000000000000000000002",fixture.Clock.GetUtcNow().ToUnixTimeMilliseconds())=="combat_test_item_state_invalid","forged equip rejected before mutation");
  Check(JsonSerializer.Serialize(forged,BusinessStore.Json)==before,"forged equip atomic refusal");
 }
}
Console.WriteLine($"PASS {checks}: directory87/default28/page12/grant32/bag64 unchanged; no new visual capability");
