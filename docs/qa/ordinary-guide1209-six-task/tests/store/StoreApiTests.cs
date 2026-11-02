using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using G=XinWuLin.GenericNewQuest;
// Fresh synthetic Store API only. Never opens or rewrites the real root80 directory.
if(args.Length!=1||Directory.Exists(args[0]))throw new ArgumentException("one new private test directory required");
var work=Path.GetFullPath(args[0]);Directory.CreateDirectory(work);var config=Path.GetFullPath("qa-current/careers-v2-candidate/config/new-configured-world");
var policy=PinnedPolicy.Load(File.ReadAllBytes(config+"/quest1201-new-policy.v1.json"));var registry=All31Registry.LoadFile(config+"/all31-monster-registry.v1.json");
G.Deployment Load(string p){byte[] b=File.ReadAllBytes(p);return G.Deployment.Load(b,G.Policy.HashText(Encoding.UTF8.GetString(b)),"d226981f9b5a5912cae6f5bb69bec307efd666b0c6dd5b8fa23ab0c89fec2eb0");}
var old=Load(config+"/ordinary-guide1206-source-deployment.v1.json");var six=Load("next-guide1209-shared/overlay/config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json");
var checks=new List<string>();void Check(bool ok,string n){if(!ok)throw new Exception(n);checks.Add(n);}void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or QuestStoreConflictException){checks.Add(n);return;}throw new Exception("Expected rejection "+n);}
Dictionary<string,string> Hashes(string path)=>Directory.GetFiles(path,"*",SearchOption.AllDirectories).Where(p=>!p.EndsWith(".lease",StringComparison.Ordinal)).ToDictionary(p=>Path.GetRelativePath(path,p),p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));
void Same(Dictionary<string,string>a,string path,string name){var b=Hashes(path);Check(a.Count==b.Count&&a.All(x=>b.TryGetValue(x.Key,out var value)&&value==x.Value),name);}
foreach(var item in new[]{(old,2,"old-five"),(six,3,"new-six")})
{
 var(d,career,label)=item;var creation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("测试"+career,career);string path=Path.Combine(work,label);
 using(var s=FreshCombatQuestStore.CreateTrainingDamageGeneric(path,policy,new(25,1,1,74.416,0,79.4823),registry,d,creation))
 {var root=s.Read();Check(s.StorageSchemaVersion==14&&root.Quest.Genesis.CareerEnum==career&&root.PlayerLife is{Hp:100,LifeSequence:1}&&root.GenericRoot is null&&root.TotalExperience==0&&root.Inventory.Count==0&&root.Equipment is{WeaponItemKey:null,ClaimReceipt:null},label+" new fresh domain no fake prerequisite or rewards");s.VerifyHistoryBytes();}
 var before=Hashes(path);
 using(var s=FreshCombatQuestStore.OpenTrainingDamageGeneric(path,policy,registry,d,creation)){s.VerifyHistoryBytes();Check(s.Read().StoreRevision==0,label+" complete source exact recovery");}
 Same(before,path,label+" read-only recovery no rewrites");
 Reject(()=>{using var s=FreshCombatQuestStore.OpenTrainingDamageGeneric(path,policy,registry,ReferenceEquals(d,six)?old:six,creation);},label+" rejects other deployment even same schema and role");
 Same(before,path,label+" wrong policy open leaves all bytes unchanged");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",count=checks.Count,checks,limits="Fresh synthetic Store API, no real ordinary Creator/Main, no migration, no fake completed tasks"}));
