using System.Text;using System.Text.Json;using System.Text.Json.Nodes;using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;using XinWuLin.All31SourceMonsters;using XinWuLin.NewQuest1201;using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
string repo=Path.GetFullPath(args[0]),work=Path.GetFullPath(args[1]),config=Path.Combine(repo,"config/new-configured-world");if(Directory.Exists(work))throw new Exception("fresh_test_root_required");Directory.CreateDirectory(work);
int checks=0;void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException or JsonException){Check(n,true);return;}throw new Exception("accepted "+n);}
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var normal=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var raw=File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json"));var reviewed=G.Deployment.Load(raw,G.Policy.HashText(Encoding.UTF8.GetString(raw)),G.ReviewedGuide1267Admission.RegistryIdentity);
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(repo,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var spawn=catalog.Entry(25);var position=NewConfiguredQuest1201Save.Stored(spawn);
Check("exact reviewed quest deployment pin",reviewed.Sha256==FreshCombatQuestStore.CombinedGuideDeploymentSha256);
var career3=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("组合测试",3);
FreshCombatQuestStore Open(string path)=>FreshCombatQuestStore.OpenCombinedGuideEquipment(path,policy,registry,normal,reviewed,career3);
string primary=Path.Combine(work,"combined3");byte[] saved=[];
foreach(int career in new[]{1,2,3})
{
 var creation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("组合测试",career);string path=Path.Combine(work,"combined"+career);
 using(var store=FreshCombatQuestStore.CreateCombinedGuideEquipment(path,policy,position,registry,normal,reviewed,creation))
 {
  var s=store.Read();Check("real fresh schema16 career"+career,store.StorageSchemaVersion==16&&store.IsCombinedGuideEquipmentProfile&&s.Quest.Genesis.CareerEnum==career&&s.DerivedLevel==1&&s.TotalExperience==0&&s.SpentExperience==0);
  Check("separate empty namespaces career"+career,G.Policy.Hash(s.ReviewedGuides1267)==G.Policy.Hash(ReviewedGuides1267Partition.Fresh)&&G.Policy.Hash(s.MultiEquipment)==G.Policy.Hash(MultiPartEquipmentPartition.Fresh)&&s.Equipment is null&&s.GenericRoot is null);
  Check("no false legacy profile compatibility career"+career,!store.IsTrainingDamageProfile&&!store.IsMultiPartEquipmentProfile);
  var old=store.BindAuthenticatedOwner(s.CharacterId);var owner=store.BindAuthenticatedOwner(s.CharacterId);Reject("retired owner career"+career,()=>store.UpdateWorld(old,s,s.Position with{Revision=s.Position.Revision+1}));
  var next=store.UpdateWorld(owner,s,s.Position with{Revision=s.Position.Revision+1});Check("actual single-root commit preserves both empty partitions career"+career,next.StoreRevision==1&&G.Policy.Hash(next.ReviewedGuides1267)==G.Policy.Hash(s.ReviewedGuides1267)&&G.Policy.Hash(next.MultiEquipment)==G.Policy.Hash(s.MultiEquipment));
  Reject("stale CAS career"+career,()=>store.UpdateWorld(owner,s,next.Position));Reject("bootstrap does not silently authorize equipment claim career"+career,()=>store.ClaimMultiPartTrainingWeapon(owner,next,Guid.NewGuid().ToString("N")));
  if(career==3)saved=store.ReadCommittedBytes();
 }
 using var cold=FreshCombatQuestStore.OpenCombinedGuideEquipment(path,policy,registry,normal,reviewed,creation);Check("cold opens exact new identity career"+career,cold.Read().StoreRevision==1&&cold.Read().Quest.Genesis.CareerEnum==career&&cold.Read().TotalExperience==0);cold.VerifyHistoryBytes();
}
using(var s=Open(primary))Check("cold exact committed bytes",s.ReadCommittedBytes().SequenceEqual(saved));
string markerPath=Path.Combine(primary,FreshCombatQuestStore.MarkerName);byte[] markerOriginal=File.ReadAllBytes(markerPath);var markerNode=JsonNode.Parse(markerOriginal)!;Check("manifest pins shared source namespaces and creation",markerNode["combinedManifestSha256"]!.GetValue<string>()==FreshCombatQuestStore.CombinedGuideEquipmentManifestSha256);markerNode["combinedManifestSha256"]=new string('a',64);
try{File.WriteAllBytes(markerPath,JsonSerializer.SerializeToUtf8Bytes(markerNode));Reject("wrong combined manifest cannot cold open",()=>{using var s=Open(primary);});}finally{File.WriteAllBytes(markerPath,markerOriginal);}

Reject("combined cannot overwrite existing root",()=>{using var s=FreshCombatQuestStore.CreateCombinedGuideEquipment(primary,policy,position,registry,normal,reviewed,career3);});
Reject("old schema14 cannot read combined",()=>{using var s=FreshCombatQuestStore.OpenTrainingDamageGeneric(primary,policy,registry,normal,career3);});
var oldCreation=OrdinaryGenericFreshCreationPolicy.CreateNamed("旧规则",1);string old15=Path.Combine(work,"old15");
using(var s=FreshCombatQuestStore.CreateMultiPartEquipmentGeneric(old15,policy,position,registry,normal,oldCreation)){var state=s.Read();var owner=s.BindAuthenticatedOwner(state.CharacterId);var claimed=s.ClaimMultiPartTrainingWeapon(owner,state,Guid.NewGuid().ToString("N"));Check("schema15 own original claim still works",claimed.MultiEquipment is{Version:2}&&claimed.ReviewedGuides1267 is null&&s.StorageSchemaVersion==15);}
using(var s=FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(old15,policy,registry,normal,oldCreation))Check("schema15 original cold claim preserved",s.Read().MultiEquipment is{Version:2});
Reject("schema15 still rejects career3 creation",()=>{using var s=FreshCombatQuestStore.CreateMultiPartEquipmentGeneric(Path.Combine(work,"bad15career3"),policy,position,registry,normal,career3);});
Reject("old schema15 cannot read combined",()=>{using var s=FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(primary,policy,registry,normal,oldCreation);});
Reject("combined cannot read old schema15",()=>{using var s=Open(old15);});
Reject("combined requires its explicit CareersV2 policy",()=>{using var s=FreshCombatQuestStore.CreateCombinedGuideEquipment(Path.Combine(work,"bad-policy"),policy,position,registry,normal,reviewed,oldCreation);});
Reject("ordinary deployment cannot replace reviewed namespace",()=>{using var s=FreshCombatQuestStore.CreateCombinedGuideEquipment(Path.Combine(work,"bad-guide"),policy,position,registry,normal,normal,career3);});
string old14=Path.Combine(work,"old14");using(var s=FreshCombatQuestStore.CreateTrainingDamageGeneric(old14,policy,position,registry,normal,career3))Check("schema14 career3 unchanged",s.StorageSchemaVersion==14&&s.IsTrainingDamageProfile&&s.Read().ReviewedGuides1267 is null&&s.Read().Equipment is not null);
using(var s=FreshCombatQuestStore.OpenTrainingDamageGeneric(old14,policy,registry,normal,career3))Check("schema14 cold unchanged",s.Read().Quest.Genesis.CareerEnum==3);
Reject("combined cannot import old schema14",()=>{using var s=Open(old14);});
void Corrupt(string name,Action<JsonObject> change)
{
 string target=Path.Combine(work,"bad-"+name);Directory.CreateDirectory(target);foreach(string f in Directory.GetFiles(primary))File.Copy(f,Path.Combine(target,Path.GetFileName(f)));
 string commitPath=Directory.GetFiles(target,"commit-*.json").Order(StringComparer.Ordinal).Last();var commit=JsonNode.Parse(File.ReadAllBytes(commitPath))!.AsObject();var state=JsonNode.Parse(File.ReadAllBytes(Path.Combine(target,commit["aggregateFile"]!.GetValue<string>())))!.AsObject();change(state);byte[] payload=JsonSerializer.SerializeToUtf8Bytes(state);string hash=Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();string file="state-"+hash+".json";File.WriteAllBytes(Path.Combine(target,file),payload);commit["aggregateFile"]=file;commit["aggregateSha256"]=hash;File.WriteAllBytes(commitPath,JsonSerializer.SerializeToUtf8Bytes(commit));Reject("cold rejects rehashed "+name,()=>{using var s=Open(target);});
}
Corrupt("missing-guide-namespace",s=>s.Remove("reviewedGuides1267"));Corrupt("wrong-deployment",s=>s["reviewedGuides1267"]!["deploymentSha256"]=new string('a',64));Corrupt("invented-progress",s=>s["reviewedGuides1267"]!["revision"]=1);Corrupt("unknown-reward",s=>s["reviewedGuides1267"]!["reward"]=650);Corrupt("invented-equipment",s=>s["multiEquipment"]!["instances"]=new JsonArray(new string('a',64)));
Console.WriteLine($"PASS TOTAL {checks} COMBINED_FRESH_BOOTSTRAP_ONLY_NO_REWARD_OR_HOST");
