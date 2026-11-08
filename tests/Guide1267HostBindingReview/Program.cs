using System.Text.Json;
using System.Text;
using Jianxia2.BusinessHost.ConfiguredWorld;
int checks=0;
void Check(string n,bool v){if(!v)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
var root=Path.GetFullPath(args[0]);
byte[] candidate=File.ReadAllBytes(Path.Combine(root,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json"));
byte[] gzip=File.ReadAllBytes(Path.Combine(root,"config/new-configured-world/npc-readonly-source.v1.json.gz"));
var binding=NewGuide1267SourceBinding.Compile(candidate,gzip);
Check("three exact bound tasks",binding.Tasks.Select(t=>t.Quest.Id).SequenceEqual(new uint[]{1267,1268,1269}));
using var review=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"docs/qa/task-guide1267-source-review/source-review.json")));
foreach(var source in review.RootElement.GetProperty("tasks").EnumerateArray())
{
 uint id=source.GetProperty("questId").GetUInt32();var bound=binding.Require(id);
 Check($"{id} original source title",bound.Title==source.GetProperty("title").GetString());
 foreach(string role in new[]{"publisher","verifier"})
 {
  var expected=source.GetProperty(role);var actual=role=="publisher"?bound.Publisher:bound.Verifier;var p=expected.GetProperty("sourcePosition");
  Check($"{id} exact {role} role and coordinates",actual.Identity.SpawnId==expected.GetProperty("spawnId").GetUInt32()&&actual.Name==expected.GetProperty("name").GetString()&&actual.X==p.GetProperty("x").GetDouble()&&actual.Y==p.GetProperty("y").GetDouble()&&actual.Z==p.GetProperty("z").GetDouble());
 }
 var lines=source.GetProperty("acceptanceDialogue").GetProperty("lines").EnumerateArray().ToArray();
 Check($"{id} original page count",bound.AcceptancePages.Length==lines.Length);
 for(int i=0;i<lines.Length;i++)Check($"{id} exact page {i}",bound.AcceptancePages[i].DialogueId==lines[i].GetProperty("dialogueId").GetUInt32()&&bound.AcceptancePages[i].Text==lines[i].GetProperty("text").GetString()&&bound.AcceptancePages[i].TextIdentity==lines[i].GetProperty("textSource").GetProperty("sha256").GetString());
}
void Reject(string name,Action action){try{action();}catch(InvalidDataException){Check(name,true);return;}throw new Exception("accepted "+name);}
Reject("cannot bind legacy source chain",()=>NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(root,"config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json")),gzip));
Reject("cannot request unbound source",()=>binding.Require(1206));
var altered=(byte[])gzip.Clone();altered[^1]^=1;
Reject("changed NPC source rejected",()=>NewGuide1267SourceBinding.Compile(candidate,altered));
Reject("empty NPC source rejected",()=>NewGuide1267SourceBinding.Compile(candidate,Array.Empty<byte>()));
Reject("compressed budget enforced",()=>NewGuide1267SourceBinding.Compile(candidate,new byte[1024*1024+1]));
Reject("deployment budget enforced",()=>NewGuide1267SourceBinding.Compile(new byte[128*1024+1],gzip));
var shifted=Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(candidate).Replace("-30.892200469970703","-30.0",StringComparison.Ordinal));
Reject("client-supplied target replacement rejected",()=>NewGuide1267SourceBinding.Compile(shifted,gzip));
var identity=binding.Identity;Array.Fill(candidate,(byte)0);Array.Fill(gzip,(byte)0);
Check("caller buffers do not mutate bound source",binding.Identity==identity&&binding.Require(1267).AcceptancePages.Length==4&&binding.Require(1269).Quest.Experience==650);
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_HOST_BINDING_SOURCE_NO_HOST_OR_STORE_EXECUTION");
