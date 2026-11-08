using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
if(args.Length!=3)throw new ArgumentException("repository new-test-root old-schema13-fixture");
string config=Path.Combine(args[0],"config/new-configured-world"),work=Path.GetFullPath(args[1]);
if(Directory.Exists(work))throw new InvalidDataException("fresh_test_root_required");Directory.CreateDirectory(work);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var deployment=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamed("训练测试",1);var position=new QuestWorldPosition(25,1,1,74.416,0,79.4823);
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or QuestStoreConflictException or JsonException){checks++;Console.WriteLine("PASS "+n);return;}throw new Exception("accepted "+n);}
FreshCombatQuestStore Create(string p)=>FreshCombatQuestStore.CreateMultiPartEquipmentGeneric(p,policy,position,registry,deployment,creation);
FreshCombatQuestStore Open(string p)=>FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(p,policy,registry,deployment,creation);
string path=Path.Combine(work,"schema15");byte[] saved;
using(var store=Create(path))
{
 var initial=store.Read();using var doc=JsonDocument.Parse(store.ReadCommittedBytes());
 Check(store.IsMultiPartEquipmentProfile&&doc.RootElement.GetProperty("schemaVersion").GetInt32()==15,"actual_schema15_profile");
 Check(initial.MultiEquipment is{Version:1,Revision:0}&&initial.MultiEquipment.Instances.IsEmpty&&initial.MultiEquipment.Locations.IsEmpty&&initial.Equipment is null&&initial.Inventory.IsEmpty,"fresh_empty_ownership_no_import");
 var retired=store.BindAuthenticatedOwner(initial.CharacterId);var live=store.BindAuthenticatedOwner(initial.CharacterId);var nextPosition=initial.Position with{Revision=initial.Position.Revision+1};
 Reject(()=>store.UpdateWorld(retired,initial,nextPosition),"retired_lease_still_rejected");
 var next=store.UpdateWorld(live,initial,nextPosition);
 Check(next.StoreRevision==1&&next.MultiEquipment is{Revision:0}&&next.MultiEquipment.Instances.IsEmpty&&next.Inventory.IsEmpty,"real_commit_preserves_empty_partition");
 Reject(()=>store.UpdateWorld(live,initial,nextPosition),"old_snapshot_still_rejected");
 saved=store.ReadCommittedBytes();
}
using(var store=Open(path)){Check(store.ReadCommittedBytes().SequenceEqual(saved)&&store.Read().MultiEquipment!.Instances.IsEmpty,"strict_reopen_preserves_canonical_bytes");store.VerifyHistoryBytes();Check(true,"actual_history_bytes_valid");}
Reject(()=>{using var s=Create(path);},"no_overwrite_or_migration");
Reject(()=>{using var s=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(path,policy,registry,deployment,creation);},"schema13_api_cannot_open_schema15");
Reject(()=>{using var s=FreshCombatQuestStore.OpenOrdinaryGeneric(path,policy,registry,deployment,creation);},"schema12_api_cannot_open_schema15");
void Copy(string source,string destination){Directory.CreateDirectory(destination);foreach(string f in Directory.GetFiles(source))File.Copy(f,Path.Combine(destination,Path.GetFileName(f)));}
void Corrupt(string name,Func<string,string> change)
{
 string destination=Path.Combine(work,"bad-"+name);Copy(path,destination);
 string cf=Directory.GetFiles(destination,"commit-*.json").Order(StringComparer.Ordinal).Last();var commit=JsonNode.Parse(File.ReadAllBytes(cf))!.AsObject();
 string original=File.ReadAllText(Path.Combine(destination,commit["aggregateFile"]!.GetValue<string>()));string altered=change(original);if(altered==original)throw new Exception("unchanged mutation "+name);
 byte[] bytes=Encoding.UTF8.GetBytes(altered);string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();string file="state-"+hash+".json";File.WriteAllBytes(Path.Combine(destination,file),bytes);commit["aggregateSha256"]=hash;commit["aggregateFile"]=file;File.WriteAllText(cf,commit.ToJsonString());
 Reject(()=>{using var s=Open(destination);},"semantic_recovery_rejects_"+name);
}
Corrupt("invented-instance",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["instances"]=new JsonArray(new string('a',64));return a.ToJsonString();});
Corrupt("invented-location",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["locations"]=new JsonArray("worn:0");return a.ToJsonString();});
Corrupt("revision",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["revision"]=1;return a.ToJsonString();});
Corrupt("missing-revision",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!.AsObject().Remove("revision");return a.ToJsonString();});
Corrupt("version",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["version"]=2;return a.ToJsonString();});
Corrupt("missing",raw=>{var a=JsonNode.Parse(raw)!.AsObject();a.Remove("multiEquipment");return a.ToJsonString();});
Corrupt("unknown-field",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["admin"]=true;return a.ToJsonString();});
Corrupt("duplicate-field",raw=>raw.Replace("\"version\":1","\"version\":1,\"version\":1"));
Corrupt("wrong-schema",raw=>raw.Replace("\"schemaVersion\":15","\"schemaVersion\":14"));
string oldCopy=Path.Combine(work,"old13-copy");Copy(args[2],oldCopy);byte[] beforeOld;
using(var old=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(oldCopy,policy,registry,deployment,creation))
{beforeOld=old.ReadCommittedBytes();Check(old.Read().MultiEquipment is null&&!Encoding.UTF8.GetString(beforeOld).Contains("multiEquipment"),"old_original_dll_save_has_no_new_field");}
using(var old=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(oldCopy,policy,registry,deployment,creation))Check(old.ReadCommittedBytes().SequenceEqual(beforeOld),"old13_reopen_exact_bytes_no_migration");
Reject(()=>{using var s=Open(oldCopy);},"new_api_rejects_old_profile");
foreach(int schema in new[]{12,13,14})
{
 string legacy=Path.Combine(work,"fresh-old-"+schema);byte[] raw;
 FreshCombatQuestStore CreateOld()=>schema switch{12=>FreshCombatQuestStore.CreateOrdinaryGeneric(legacy,policy,position,registry,deployment,creation),13=>FreshCombatQuestStore.CreateTrainingEquipmentGeneric(legacy,policy,position,registry,deployment,creation),_=>FreshCombatQuestStore.CreateTrainingDamageGeneric(legacy,policy,position,registry,deployment,creation)};
 FreshCombatQuestStore OpenOld()=>schema switch{12=>FreshCombatQuestStore.OpenOrdinaryGeneric(legacy,policy,registry,deployment,creation),13=>FreshCombatQuestStore.OpenTrainingEquipmentGeneric(legacy,policy,registry,deployment,creation),_=>FreshCombatQuestStore.OpenTrainingDamageGeneric(legacy,policy,registry,deployment,creation)};
 using(var store=CreateOld())
 {
  var before=store.Read();var owner=store.BindAuthenticatedOwner(before.CharacterId);
  _=store.UpdateWorld(owner,before,before.Position with{Revision=before.Position.Revision+1});raw=store.ReadCommittedBytes();using var document=JsonDocument.Parse(raw);
  Check(document.RootElement.GetProperty("schemaVersion").GetInt32()==schema&&!document.RootElement.TryGetProperty("multiEquipment",out _),"old_schema_write_omits_new_field_"+schema);
 }
 using(var store=OpenOld())Check(store.ReadCommittedBytes().SequenceEqual(raw)&&store.Read().MultiEquipment is null,"old_schema_reopen_unchanged_"+schema);
 Reject(()=>{using var store=Open(legacy);},"no_implicit_old_profile_import_"+schema);
}
Console.WriteLine($"MULTIPART_STORE_SCHEMA PASS {checks}");
