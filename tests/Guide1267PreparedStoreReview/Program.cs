using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
int checks=0;void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidDataException or IOException or System.Text.Json.JsonException){Check(name,true);return;}throw new Exception("accepted "+name);}
string stage=Path.GetFullPath(args[0]),testRoot=Path.GetFullPath(args[1]);if(Directory.Exists(testRoot))throw new Exception("fresh test directory required");Directory.CreateDirectory(testRoot);
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(stage,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(stage,"config/new-configured-world/npc-readonly-source.v1.json.gz")));
string fresh=Path.Combine(testRoot,"prepared"),identity;
using(var store=NewGuide1267PreparedStore.Create(fresh,binding))
{
 identity=store.RootIdentity;
 Check("fresh independent root remains inactive",store.RequiresAuthoritativeWorld&&store.BindingIdentity==binding.Identity);
 Reject("exclusive active lease",()=>{using var duplicate=NewGuide1267PreparedStore.Open(fresh,binding);});
 Reject("create never overwrites existing root",()=>{using var duplicate=NewGuide1267PreparedStore.Create(fresh,binding);});
}
byte[] original=File.ReadAllBytes(Path.Combine(fresh,"source-root.json"));
for(int pass=0;pass<2;pass++){using var reopened=NewGuide1267PreparedStore.Open(fresh,binding);Check("cold open preserves exact root "+pass,reopened.RootIdentity==identity&&reopened.RequiresAuthoritativeWorld);}
Check("cold open does not rewrite root",File.ReadAllBytes(Path.Combine(fresh,"source-root.json")).SequenceEqual(original));
var parsed=JsonNode.Parse(original)!;Check("no player pose task or reward manufactured",parsed.AsObject().Count==9&&!parsed.AsObject().Any(p=>p.Key.Contains("Position")||p.Key.Contains("Reward")||p.Key.Contains("Quest")));
Reject("missing root never implicitly created",()=>{using var missing=NewGuide1267PreparedStore.Open(Path.Combine(testRoot,"absent"),binding);});Check("missing path stays absent",!Directory.Exists(Path.Combine(testRoot,"absent")));
foreach(var (key,value) in new[]{("Profile","old-save"),("Phase","Ready"),("BindingIdentity",new string('0',64)),("DeploymentIdentity",new string('0',64)),("NpcIdentity",new string('0',64)),("RootSha256",new string('0',64))})
{
 string changed=Path.Combine(testRoot,key);Directory.CreateDirectory(changed);File.WriteAllBytes(Path.Combine(changed,"owner.lease"),[]);var node=JsonNode.Parse(original)!;node[key]=value;if(key!="RootSha256"){node["RootSha256"]="";node["RootSha256"]=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(node.ToJsonString()))).ToLowerInvariant();}File.WriteAllText(Path.Combine(changed,"source-root.json"),node.ToJsonString());
 Reject("cold open rejects changed "+key,()=>{using var wrong=NewGuide1267PreparedStore.Open(changed,binding);});
}
string old=Path.Combine(testRoot,"foreign");Directory.CreateDirectory(old);File.WriteAllText(Path.Combine(old,"marker.json"),"foreign legacy fixture");
Reject("never imports an existing foreign save",()=>{using var wrong=NewGuide1267PreparedStore.Create(old,binding);});
Reject("foreign open refused before creating lease",()=>{using var wrong=NewGuide1267PreparedStore.Open(old,binding);});
Check("foreign directory untouched",Directory.GetFiles(old).Length==1&&File.ReadAllText(Path.Combine(old,"marker.json"))=="foreign legacy fixture");
File.WriteAllText(Path.Combine(fresh,"source-root.pending"),"incomplete");Reject("incomplete publication rejected",()=>{using var wrong=NewGuide1267PreparedStore.Open(fresh,binding);});
Console.WriteLine($"PASS TOTAL {checks} REAL_DURABLE_PREACTIVATION_ROOT_NO_QUEST_TRANSACTION_OR_PLAYER_POSE");
