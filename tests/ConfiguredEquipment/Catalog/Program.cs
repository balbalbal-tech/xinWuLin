using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException){checks++;return;}throw new Exception("NOT REJECTED "+name);}
byte[] selection=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.Selection"),manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
var registry=ConfiguredCombatTestItemCatalog.Registry;var resources=args[0];var sources=new Dictionary<string,byte[]>();
foreach(var file in new[]{"cap","cloth","ring","shoe","usable","weapon"}){string name="settings/item/"+file+".txt";sources.Add(name,File.ReadAllBytes(Path.Combine(resources,"original",name)));}
var deployed=new ConfiguredCombatTestItemCatalog(args[1]);Check(deployed.Items.SequenceEqual(registry.Definitions),"actual deployed constructor verifies same snapshot");
var actual=ConfiguredCombatTestItemCatalog.VerifySources(registry,manifest,sources);Check(actual.SequenceEqual(registry.Definitions),"all selected definitions verified against source");var item=actual.Single(d=>d.Key=="0/5/29");Check(item.Key=="0/5/29"&&item.Name=="水火棍","actual source tuple/name");
Check(item.PhysicalMin==18&&item.PhysicalMax==36&&item.MagicMin==0&&item.MagicMax==0,"GS damage, not Unity numeric values");Check(item.RequiredLevel==1&&item.Weight==50&&item.EquipmentSlot==2&&item.MaximumStack==1,"GS requirements and explicit existing policy");
var dagger=actual.Single(d=>d.Key=="0/14/10016");Check(dagger.PhysicalMin==60&&dagger.PhysicalMax==120&&dagger.Weight==35,"original dagger regression retained");
var added=actual.Single(d=>d.Key=="0/5/27");Check(added.Name=="侠少棍"&&added.PhysicalMin==10&&added.PhysicalMax==20&&added.Weight==40,"added original source stats retained");
Check(registry.AppearanceAlias(added.Key) is{PresentationType:1000001,EvidenceMode:"NEW-visual-alias-not-historical-item-mapping"},"new appearance is explicitly not historical mapping");
foreach(string key in new[]{"0/5/10003","0/14/10002"})
{
 var d=registry.Require(key);Check(registry.Appearance(key) is null&&registry.AppearanceAlias(key) is null,"unknown visual remains absent "+key);
 Check(d.PhysicalMin==(d.Detail==5?18:60)&&d.PhysicalMax==(d.Detail==5?36:120),"new source exact damage "+key);
}
Check(actual.Count==28,"bounded twenty-eight active configured items");
Check(actual.Sum(d=>d.Weight)==2745,"twenty-eight exact source weights total2745");
int[] addedParticulars=[28,30,31,32,33,34,35,36,37,38,39,40,41,42];
int[] addedLevels=[6,16,22,28,34,40,46,52,58,64,70,76,86,96];
foreach(var pair in addedParticulars.Zip(addedLevels))
{
 var d=registry.Require("0/5/"+pair.First);
 Check(d.RequiredLevel==pair.Second&&d.Detail==5,"source required level "+d.Key);
 Check(registry.Appearance(d.Key) is null&&registry.AppearanceAlias(d.Key) is null,"new batch does not invent historical mapping "+d.Key);
}
int[] daggerParticulars=[10001,10003,10004,10005,10006,10007,10008,10009,10010];
foreach(int particular in daggerParticulars)
{
 var d=registry.Require("0/14/"+particular);
 Check(d.RequiredLevel==1&&d.Detail==14,"source dagger level1 "+d.Key);
 Check(registry.Appearance(d.Key) is null&&registry.AppearanceAlias(d.Key) is null,"dagger source appearance remains absent "+d.Key);
}
Check(registry.Require(item.Key)==item,"expected all derived fields equal actual");Check(registry.Appearance(item.Key) is{UnityItem:1009,Model:4226,HandType:2,Resource:"wea_stick_4"},"exact existing model binding");
Check(registry.GrantDefinitions(ConfiguredCombatTestItemCatalog.Action).SequenceEqual(actual),"same grant definitions");Check(registry.Identity==GsFullItemCatalog.Hash(selection),"snapshot bytes identity");registry.RequireIdentity(registry.Identity);checks++;
Reject(()=>registry.Appearance("0/5/999999"),"unknown key still fails instead of null visual");
Reject(()=>registry.RequireIdentity(new string('0',64)),"changed snapshot rejected");Reject(()=>registry.GrantDefinitions("anything"),"unknown group");Reject(()=>registry.Require("0/5/43"),"no implicit alltable admission");
byte[] Change(Action<JsonObject> change){var j=JsonNode.Parse(selection)!.AsObject();change(j);return Encoding.UTF8.GetBytes(j.ToJsonString());}
JsonObject Entry(JsonObject j)=>j["entries"]![0]!.AsObject();
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["profile"]=ConfiguredCombatTestItemCatalog.UnmappedProfile)),"cannot conceal known historical visual as unknown");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["profile"]="unknown")),"unknown profile");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>j["entries"]!.AsArray().Add(j["entries"]![0]!.DeepClone()))),"duplicate tuple ambiguous");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["physicalMin"]=999)),"JSON arbitrary stat denied");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j).Remove("genre"))),"missing zero-valued required field");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(selection).Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"schemaVersion\": 1"))),"duplicate property");
foreach(int column in new[]{6,13,15,16,17,23,27})Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["sourceCells"]![column]="1")),"unsupported field "+column);
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["sourceCells"]![9]="36;18")),"damage range");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["sourceCells"]![9]="1;2;3")),"damage arity");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["sourceCells"]!.AsArray().RemoveAt(5))),"all thirty cells required");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Change(j=>Entry(j)["sourceCells"]![20]=null)),"null field rejected");
// A self-consistent JSON row and its refreshed row hash are still NOT original GS authority.
byte[] forged=Change(j=>{var e=Entry(j);e["sourceCells"]![9]="999;999";var cells=e["sourceCells"]!.AsArray().Select(x=>x!.GetValue<string>());e["rawRowSha256"]=GsFullItemCatalog.Hash(Encoding.GetEncoding("GB18030").GetBytes(string.Join('\t',cells)));});
var forgedRegistry=ConfiguredCombatTestItemCatalog.ParseSelection(forged);Check(forgedRegistry.Identity!=registry.Identity,"altered selection new identity");
Reject(()=>ConfiguredCombatTestItemCatalog.VerifySources(forgedRegistry,manifest,sources),"self-consistent forged selection versus canonical rows");
var falseSources=new Dictionary<string,byte[]>(sources);var weapon=(byte[])sources["settings/item/weapon.txt"].Clone();weapon[0]^=1;falseSources["settings/item/weapon.txt"]=weapon;
Reject(()=>ConfiguredCombatTestItemCatalog.VerifySources(registry,manifest,falseSources),"fullsource byte drift");
var fakeManifest=JsonNode.Parse(manifest)!;byte[] changedManifest=Encoding.UTF8.GetBytes(fakeManifest.ToJsonString());Reject(()=>ConfiguredCombatTestItemCatalog.VerifySources(registry,changedManifest,sources),"source schema bytes cannot self resign");
var all=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources);Check(all.Rows.Count==15710,"full six source rows");
var deployedFile=Path.Combine(args[1],ConfiguredCombatTestItemCatalog.ManifestFile);File.WriteAllBytes(deployedFile,Change(j=>j["revision"]=registry.Revision+1));try{Reject(()=>new ConfiguredCombatTestItemCatalog(args[1]),"external config cannot diverge from embedded snapshot");}finally{File.WriteAllBytes(deployedFile,selection);}
File.WriteAllBytes(deployedFile,new byte[1048577]);try{Reject(()=>new ConfiguredCombatTestItemCatalog(args[1]),"oversized deployment selection bounded before allocation");}finally{File.WriteAllBytes(deployedFile,selection);}
Console.WriteLine($"PASS configured directory {checks} checks; sourceRows={all.Rows.Count}; activeConfigured={actual.Count}; snapshot={registry.Identity}; no Policy gameplay coverage in this executable");
