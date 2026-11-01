using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
// Trusted Store API tests with fresh synthetic names; not ordinary Creator/NPC runtime evidence.
if(args.Length is not(2 or 3))throw new ArgumentException("repo fresh-work [complete-old14-private-copy]");
var config=Path.Combine(Path.GetFullPath(args[0]),"config/new-configured-world");var work=Path.GetFullPath(args[1]);if(Directory.Exists(work))throw new Exception("fresh work required");Directory.CreateDirectory(work);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var deployment=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var initial=new QuestWorldPosition(25,1,1,74.416,0,79.4823);var checks=new List<string>();
void Check(bool value,string label){if(!value)throw new Exception(label);checks.Add(label);}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or QuestStoreConflictException){checks.Add(label);return;}throw new Exception("Expected rejection: "+label);}
FreshCombatQuestStore Create(string path,OrdinaryGenericFreshCreationPolicy c)=>FreshCombatQuestStore.CreateTrainingDamageGeneric(path,policy,initial,registry,deployment,c);
FreshCombatQuestStore Open(string path,OrdinaryGenericFreshCreationPolicy c)=>FreshCombatQuestStore.OpenTrainingDamageGeneric(path,policy,registry,deployment,c);
Dictionary<string,string> Hashes(string path)=>Directory.GetFiles(path,"*",SearchOption.AllDirectories).Where(p=>!p.EndsWith(".lease",StringComparison.Ordinal)).ToDictionary(p=>Path.GetRelativePath(path,p),p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));
void SameFiles(Dictionary<string,string> before,string path,string label){var after=Hashes(path);Check(before.Count==after.Count&&before.All(k=>after.TryGetValue(k.Key,out var h)&&h==k.Value),label);}
void Fresh(FreshCombatQuestStore s,int career,string label){var a=s.Read();Check(a.Quest.Genesis.CareerEnum==career&&a.Quest.Genesis.Sect==0&&a.Quest.Genesis.Level==1,label+" exact career fixed initial role");Check(a.DerivedLevel==1&&a.TotalExperience==0&&a.Inventory.Count==0&&a.GenericRoot is null&&a.PlayerLife is{Hp:100,LifeSequence:1}&&a.Equipment is{Revision:0,ClaimReceipt:null,WeaponItemKey:null}&&a.Equipment.Operations.IsEmpty,label+" fresh no grant or task");using var d=JsonDocument.Parse(s.ReadCommittedBytes());Check(d.RootElement.GetProperty("schemaVersion").GetInt32()==14&&d.RootElement.GetProperty("profile").GetString()==FreshCombatQuestStore.TrainingDamageProfile,label+" unchanged schema14 gameplay profile");Check(s.CurrentTrainingBaseDamage==25,label+" unchanged unarmed damage25");}
Check(OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId=="NEW-ordinary-fresh-careers-1-2-3-v2","exact creation policy");
foreach(int c in new[]{0,3,4}){Reject(()=>OrdinaryGenericFreshCreationPolicy.Create(c),"old unnamed rejects "+c);Reject(()=>OrdinaryGenericFreshCreationPolicy.CreateNamed("旧域",c),"old named rejects "+c);Reject(()=>QuestModel.CreateFreshCharacterSeed(policy,c),"old model unnamed rejects "+c);Reject(()=>QuestModel.CreateFreshNamedCharacterSeed(policy,"旧域",c),"old model named rejects "+c);}
foreach(int c in new[]{-1,0,4,23,32}){Reject(()=>OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("新域",c),"new policy rejects "+c);Reject(()=>QuestModel.CreateFreshNamedCareersV2Seed(policy,"新域",c),"new model rejects "+c);}
Reject(()=>OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(" 非法",3),"new policy retains exact naming");
foreach(int career in new[]{1,2,3})
{
 var name="新建验证"+career;var modern=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career);var path=Path.Combine(work,"new"+career);
 Check(modern.CreationPolicyId==OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId&&modern.NamePolicyId==QuestModel.FreshNamedCharacterPolicyId,"new policy and namepolicy distinct "+career);
 using(var s=Create(path,modern)){Fresh(s,career,"new"+career);s.VerifyHistoryBytes();}
 var bytes=Hashes(path);using(var m=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path,FreshCombatQuestStore.MarkerName))))Check(m.RootElement.GetProperty("ordinaryCreationPolicyId").GetString()==modern.CreationPolicyId,"new marker explicit policy "+career);
 using(var s=Open(path,modern)){Fresh(s,career,"reopen new"+career);s.VerifyHistoryBytes();}SameFiles(bytes,path,"new reopen no bytes changed "+career);
 if(career<=2){var old=OrdinaryGenericFreshCreationPolicy.CreateNamed(name,career);Reject(()=>{using var s=Open(path,old);},"old policy cannot open new root "+career);}
 var changed=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career==3?2:3);Reject(()=>{using var s=Open(path,changed);},"new root career is immutable "+career);
 Reject(()=>{using var s=Open(path,OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("另一名称",career));},"new root name immutable "+career);
 SameFiles(bytes,path,"all wrong opens read-only "+career);
 foreach(string mutation in new[]{"remove","unknown","rename-namepolicy"})
 {
  var clone=Path.Combine(work,"tamper"+career+mutation);Directory.CreateDirectory(clone);foreach(var f in Directory.GetFiles(path))File.Copy(f,Path.Combine(clone,Path.GetFileName(f)));
  var mp=Path.Combine(clone,FreshCombatQuestStore.MarkerName);var node=JsonNode.Parse(File.ReadAllBytes(mp))!.AsObject();if(mutation=="remove")node.Remove("ordinaryCreationPolicyId");else if(mutation=="unknown")node["ordinaryCreationPolicyId"]="unknown-policy";else node["ordinaryNamePolicyId"]="unknown-name-policy";File.WriteAllText(mp,node.ToJsonString());var pre=Hashes(clone);Reject(()=>{using var s=Open(clone,modern);},"new marker tamper rejected "+career+mutation);SameFiles(pre,clone,"tamper open no rewrite "+career+mutation);
 }
}
foreach(int career in new[]{1,2})
{
 var name="旧域验证"+career;var old=OrdinaryGenericFreshCreationPolicy.CreateNamed(name,career);var modern=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career);var path=Path.Combine(work,"old"+career);
 using(var s=Create(path,old)){Fresh(s,career,"old"+career);}
 var bytes=Hashes(path);using(var m=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path,FreshCombatQuestStore.MarkerName))))Check(!m.RootElement.TryGetProperty("ordinaryCreationPolicyId",out _),"old marker omitted new nullable field "+career);
 using(var s=Open(path,old)){Fresh(s,career,"reopen old"+career);s.VerifyHistoryBytes();}
 Reject(()=>{using var s=Open(path,modern);},"new policy rejects old root even same career "+career);SameFiles(bytes,path,"old root all bytes preserved "+career);
}
var new3=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("新域三",3);
Reject(()=>{using var s=FreshCombatQuestStore.CreateOrdinaryGeneric(Path.Combine(work,"deny12"),policy,initial,registry,deployment,new3);},"new policy cannot create old schema12");
Reject(()=>{using var s=FreshCombatQuestStore.CreateTrainingEquipmentGeneric(Path.Combine(work,"deny13"),policy,initial,registry,deployment,new3);},"new policy cannot create old schema13");
Check(!Directory.Exists(Path.Combine(work,"deny12"))&&!Directory.Exists(Path.Combine(work,"deny13")),"wrong profiles rejected before directory write");
if(args.Length==3)
{
 var real=Path.GetFullPath(args[2]);var roots=Directory.GetFiles(real,FreshCombatQuestStore.MarkerName,SearchOption.AllDirectories);if(File.Exists(Path.Combine(real,FreshCombatQuestStore.MarkerName)))roots=[Path.Combine(real,FreshCombatQuestStore.MarkerName)];Check(roots.Length==1,"one actual complete old14 root");var root=Path.GetDirectoryName(roots[0])!;using var m=JsonDocument.Parse(File.ReadAllBytes(roots[0]));var r=m.RootElement;Check(r.GetProperty("schemaVersion").GetInt32()==14&&!r.TryGetProperty("ordinaryCreationPolicyId",out _),"actual old14 marker no newpolicy");var c=OrdinaryGenericFreshCreationPolicy.CreateNamed(r.GetProperty("ordinaryCreatedName").GetString()!,r.GetProperty("ordinaryCreatedCareer").GetInt32());var hashes=Hashes(real);using(var s=Open(root,c)){s.VerifyHistoryBytes();Check(s.Read().Quest.Genesis.CareerEnum==c.Career,"actual old complete root correct role");}Reject(()=>{using var s=Open(root,OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(c.Name,c.Career));},"actual old root rejected under new policy");SameFiles(hashes,real,"actual complete old root files byte-identical");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",count=checks.Count,checks,limits="Trusted Store fresh synthetic API and optional complete old14 read-only; no ordinary Creator/network/Main/real career3 task execution"}));
