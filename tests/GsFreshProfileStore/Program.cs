using System.Text;using System.Text.Json;using System.Text.Json.Nodes;using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.BusinessHost.Adventure;
using XinWuLin.All31ManualLevel.Persistence;using XinWuLin.All31SourceMonsters;using XinWuLin.NewQuest1201;using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
string repo=Path.GetFullPath(args[0]),work=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]),config=Path.Combine(repo,"config/new-configured-world");if(Directory.Exists(work))throw new Exception("fresh_test_directory");Directory.CreateDirectory(work);
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException or JsonException){Check(true,n);return;}throw new Exception("accepted_"+n);}
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var normal=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var raw=File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json"));var reviewed=G.Deployment.Load(raw,G.Policy.HashText(Encoding.UTF8.GetString(raw)),G.ReviewedGuide1267Admission.RegistryIdentity);
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var position=NewConfiguredQuest1201Save.Stored(catalog.Entry(25));
var female=GsFreshCreationPolicy.Create("真实新角色",3,"female",10212,AdventureInitialPolicy.FemaleId,2);var male=GsFreshCreationPolicy.Create("真实新角色",3,"male",1011,AdventureInitialPolicy.Id,1);
Check(GsFreshCreationPolicy.MaleIdentitySha256==AdventureInitialPolicy.Sha256&&GsFreshCreationPolicy.FemaleIdentitySha256==AdventureInitialPolicy.FemaleSha256,"sex_policy_pins_match_actual_compiled_policy");
FreshCombatQuestStore Open(string path,GsFreshCreationPolicy c)=>FreshCombatQuestStore.OpenGsFreshBootstrap(path,policy,registry,normal,reviewed,c);
string Fingerprint(string path)=>string.Join("\n",Directory.GetFiles(path).Order(StringComparer.Ordinal).Select(p=>Path.GetFileName(p)+":"+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));
string primary="";byte[] saved=[];
foreach(var gender in new[]{"male","female"})foreach(int career in new[]{1,2,3})
{
 var c=GsFreshCreationPolicy.Create("真实新角色",career,gender,gender=="male"?1011u:10212u,gender=="male"?AdventureInitialPolicy.Id:AdventureInitialPolicy.FemaleId,gender=="male"?1:2);string path=Path.Combine(work,gender+career);
 using(var s=FreshCombatQuestStore.CreateGsFreshBootstrap(path,policy,position,registry,normal,reviewed,c))
 {
  var q=s.Read();Check(s.StorageSchemaVersion==17&&s.IsGsFreshBootstrapProfile&&!s.IsCombinedGuideEquipmentProfile&&!s.IsMultiPartEquipmentProfile,"separate_profile_"+gender+career);Check(q.CharacterId.Length==32&&q.GsStarter!.Identity.CharacterId==q.CharacterId&&q.GsStarter.Identity.Generation==1,"real_guid_n_owner_not_item64_"+gender+career);
  Check(q.GsStarter!.Identity.Gender==gender&&q.GsStarter.Identity.SourceSex==(gender=="male"?1:2)&&q.GsStarter.Identity.AppearanceId==c.AppearanceId&&q.Quest.Genesis.CareerEnum==career,"explicit_gender_not_career_"+gender+career);
  Check(q.StoreRevision==0&&q.GsStarter.Variables.Count==82&&q.GsStarter.Variables.Values.All(x=>x==0)&&q.GsStarter.EarnedExperience==0&&!q.GsStarter.ExecutionEnabled&&q.TotalExperience==0,"real_empty_gs_partition_"+gender+career);
  Check(q.MultiEquipment is{Revision:0}&&q.MultiEquipment.Instances.IsEmpty&&q.ReviewedGuides1267 is{Revision:0}&&q.GenericRoot is null&&q.Inventory.IsEmpty,"same_root_other_namespaces_empty_"+gender+career);
  var before=s.ReadCommittedBytes();Reject(()=>s.BindAuthenticatedOwner(q.CharacterId),"no_runtime_lease_"+gender+career);Check(s.ReadCommittedBytes().SequenceEqual(before),"denial_no_root_change_"+gender+career);
  Reject(()=>{using var doubleOpen=Open(path,c);},"exclusive_file_lease_"+gender+career);
  if(gender=="female"&&career==3){primary=path;saved=before;}
 }
 string fp=Fingerprint(path);using(var cold=Open(path,c)){Check(cold.Read().GsStarter!.Identity.Gender==gender&&cold.Read().StoreRevision==0,"actual_cold_open_"+gender+career);cold.VerifyHistoryBytes();}Check(Fingerprint(path)==fp,"cold_open_keeps_bytes_"+gender+career);
}
using(var c=Open(primary,female))Check(c.ReadCommittedBytes().SequenceEqual(saved),"exact_root_bytes_cold_preserved");
string original=Fingerprint(primary);Reject(()=>{using var s=Open(primary,male);},"cross_sex_open");Check(Fingerprint(primary)==original,"cross_sex_no_writes");Reject(()=>{using var s=FreshCombatQuestStore.CreateGsFreshBootstrap(primary,policy,position,registry,normal,reviewed,female);},"no_existing_root_overwrite");Check(Fingerprint(primary)==original,"create_rejection_preserves_bytes");
foreach(string gender in new[]{"","Male","1","2","career3"})Reject(()=>GsFreshCreationPolicy.Create("真实新角色",3,gender,1011,AdventureInitialPolicy.Id,1),"bad_explicit_sex");Reject(()=>GsFreshCreationPolicy.Create("真实新角色",3,"female",1011,AdventureInitialPolicy.FemaleId,2),"wrong_cosmetic");Reject(()=>GsFreshCreationPolicy.Create("真实新角色",3,"female",10212,AdventureInitialPolicy.Id,1),"wrong_creation_policy");
var named=OrdinaryGenericFreshCreationPolicy.CreateNamed("真实新角色",1);var named3=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("真实新角色",3);
foreach(int schema in new[]{14,15,16})
{
 string path=Path.Combine(work,"old"+schema);using(var old=schema==14?FreshCombatQuestStore.CreateTrainingDamageGeneric(path,policy,position,registry,normal,named3):schema==15?FreshCombatQuestStore.CreateMultiPartEquipmentGeneric(path,policy,position,registry,normal,named):FreshCombatQuestStore.CreateCombinedGuideEquipment(path,policy,position,registry,normal,reviewed,named3)){Check(old.StorageSchemaVersion==schema&&old.Read().GsStarter is null,"old_schema_shape_"+schema);var bytes=Encoding.UTF8.GetString(old.ReadCommittedBytes());Check(!bytes.Contains("gsStarter")&&!File.ReadAllText(Path.Combine(path,FreshCombatQuestStore.MarkerName)).Contains("gsFresh"),"old_bytes_no_new_fields_"+schema);}
 string before=Fingerprint(path);Reject(()=>{using var s=Open(path,female);},"new_cannot_import_old_"+schema);Check(Fingerprint(path)==before,"old_bytes_unchanged_on_new_open_"+schema);
 using(var old=schema==14?FreshCombatQuestStore.OpenTrainingDamageGeneric(path,policy,registry,normal,named3):schema==15?FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(path,policy,registry,normal,named):FreshCombatQuestStore.OpenCombinedGuideEquipment(path,policy,registry,normal,reviewed,named3))Check(old.Read().GsStarter is null,"old_cold_read_"+schema);
 Check(Fingerprint(path)==before,"old_cold_bytes_unchanged_"+schema);
 Reject(()=>{using var old=schema==14?FreshCombatQuestStore.OpenTrainingDamageGeneric(primary,policy,registry,normal,named3):schema==15?FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(primary,policy,registry,normal,named):FreshCombatQuestStore.OpenCombinedGuideEquipment(primary,policy,registry,normal,reviewed,named3);},"old_cannot_open_new_"+schema);
}
// Corrupt only disposable copies and re-anchor their hashes so rejection exercises
// semantic decoding, not merely a content-hash mismatch. Never touch live saves.
void Corrupt(string name,Action<JsonObject> change)
{
 string dir=Path.Combine(work,"bad-"+name);Directory.CreateDirectory(dir);foreach(string p in Directory.GetFiles(primary))File.Copy(p,Path.Combine(dir,Path.GetFileName(p)));
 string commit=Path.Combine(dir,"commit-0000000000000000.json"),marker=Path.Combine(dir,FreshCombatQuestStore.MarkerName);var rec=JsonNode.Parse(File.ReadAllBytes(commit))!.AsObject();string state=rec["aggregateFile"]!.GetValue<string>();var obj=JsonNode.Parse(File.ReadAllBytes(Path.Combine(dir,state)))!.AsObject();change(obj);byte[] bytes=Encoding.UTF8.GetBytes(obj.ToJsonString());string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),file="state-"+hash+".json";File.WriteAllBytes(Path.Combine(dir,file),bytes);rec["aggregateFile"]=file;rec["aggregateSha256"]=hash;byte[] r=Encoding.UTF8.GetBytes(rec.ToJsonString());File.WriteAllBytes(commit,r);var m=JsonNode.Parse(File.ReadAllBytes(marker))!;m["genesisCommitSha256"]=Convert.ToHexString(SHA256.HashData(r)).ToLowerInvariant();File.WriteAllText(marker,m.ToJsonString());string fp=Fingerprint(dir);Reject(()=>{using var s=Open(dir,female);},"semantic_reject_"+name);Check(fp==Fingerprint(dir),"rejected_fixture_not_rewritten_"+name);
}
Corrupt("completion",x=>x["gsStarter"]!["variables"]!["3016"]=32768);Corrupt("xp",x=>x["gsStarter"]!["earnedExperience"]=20);Corrupt("enabled",x=>x["gsStarter"]!["executionEnabled"]=true);Corrupt("missing",x=>x.Remove("gsStarter"));Corrupt("identity",x=>x["gsStarter"]!["identity"]!["sourceSex"]=1);Corrupt("extra",x=>x["gsStarter"]!["unknown"]=1);Corrupt("missingvariable",x=>x["gsStarter"]!["variables"]!.AsObject().Remove("3359"));
Console.WriteLine($"GS_FRESH_PROFILE_STORE {checks} PASS; actual schema17 durable genesis/cold-open, all runtime ownership disabled");
