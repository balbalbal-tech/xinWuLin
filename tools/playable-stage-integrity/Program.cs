using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ActiveSkills;

// Configuration/query parity only. No owner state, cast, RNG, damage, listener,
// GS binary, Lua provider, Host entry point or gameplay scenario is executed.
if (args.Length != 1) throw new ArgumentException("Usage: PlayableStageIntegrity <repository-root>");
string root = Path.GetFullPath(args[0]);
byte[] bytes = File.ReadAllBytes(Path.Combine(root,"server-business/Online/ActiveSkills/Resources/playable-stage-topology.v1.json"));
var parsed = PlayableStageConfiguration.Parse(bytes);
Check(parsed.Roots.Select(r=>r.RootSkillId).SequenceEqual(new[]{35,36,46,39}),"root_order");
Check(parsed.Stages.Select(s=>s.SkillId).SequenceEqual(new[]{35,177,178,36,179,180,46,39,184,185}),"stage_order");
using var source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json")));
int[] ids = source.RootElement.GetProperty("skills").EnumerateArray().Select(r=>r.GetProperty("sourceSkillId").GetInt32())
    .Concat(Enumerable.Range(-2,403)).Concat(new[]{int.MinValue,int.MaxValue,65535}).Distinct().OrderBy(x=>x).ToArray();
int[] levels = {int.MinValue,-1,0,1,2,3,4,5,6,7,8,1000,int.MaxValue};
var profiles = new[]{new LuohanQaProfile{Admit177=false,Admit178=false},new LuohanQaProfile{Admit177=false,Admit178=true},
    new LuohanQaProfile{Admit177=true,Admit178=false},new LuohanQaProfile{Admit177=true,Admit178=true,Clock=new(){FirstImpactMs=731}},
    new LuohanQaProfile{Clock=null!},null!};
long queries=0;
foreach(int id in ids)
{
    Equal(()=>BaselinePlayableSkillRegistry.Child(id),()=>PlayableSkillRegistry.Child(id),"child");
    Equal(()=>BaselinePlayableSkillRegistry.IsChild(id),()=>PlayableSkillRegistry.IsChild(id),"is_child");
    Equal(()=>BaselinePlayableSkillRegistry.RootOfStage(id),()=>PlayableSkillRegistry.RootOfStage(id),"root_of_stage");
    foreach(int level in levels) Equal(()=>BaselinePlayableSkillRegistry.Row(id,level),()=>PlayableSkillRegistry.Row(id,level),"source_row_query");
    foreach(var p in profiles)
    {
        Equal(()=>BaselinePlayableSkillRegistry.Clock(id,p),()=>PlayableSkillRegistry.Clock(id,p),"clock_query");
        Equal(()=>BaselinePlayableSkillRegistry.ChildAdmitted(id,p),()=>PlayableSkillRegistry.ChildAdmitted(id,p),"profile_selector");
    }
    foreach(int stage in ids)
    {
        // This is exhaustive over known source IDs and explicit unknown representatives,
        // not a claim to iterate all 2^32 signed integer values.
        if(BaselinePlayableSkillRegistry.StageValid(id,stage)!=PlayableSkillRegistry.StageValid(id,stage))throw new Exception("stage_pair_parity");
        if(BaselinePlayableSkillRegistry.Presentation(id,stage)!=PlayableSkillRegistry.Presentation(id,stage))throw new Exception("presentation_pair_parity");
        queries+=2;
    }
}
var mutations = new List<byte[]> {Array.Empty<byte>(),new byte[16385],bytes.Concat(new byte[]{(byte)'x'}).ToArray(),bytes.Concat(new byte[]{(byte)' '}).ToArray(),Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes).Replace("\"schemaVersion\":1","\"schemaVersion\":1,\"schemaVersion\":1"))};
void Mutate(Action<JsonNode> change){var n=JsonNode.Parse(bytes)!;change(n);mutations.Add(Encoding.UTF8.GetBytes(n.ToJsonString()));}
Mutate(n=>n["unexpected"]=true); Mutate(n=>n["purpose"]="arbitrary-skill-admission");
Mutate(n=>n["entries"]!.AsArray().RemoveAt(3));
Mutate(n=>n["entries"]![0]!["rowProvider"]="reflection");
Mutate(n=>n["entries"]![0]!["clockProvider"]="lua");
Mutate(n=>n["entries"]![0]!["stages"]![0]!["admission"]="grant");
Mutate(n=>n["entries"]![0]!["stages"]![1]!["skillId"]=35);
Mutate(n=>n["entries"]![0]!["childStage"]=184);
Mutate(n=>n["entries"]![0]!["displaySkillId"]=11070);
Mutate(n=>n["entries"]![0]!["clockProvider"]="jiaye");
Mutate(n=>n["entries"]![2]!["rootSkillId"]=35);
foreach(var altered in mutations)
{
    bool rejected=false;
    try{_ = PlayableStageConfiguration.Parse(altered);}catch(Exception e) when(e is InvalidDataException or JsonException or InvalidOperationException or FormatException or OverflowException){rejected=true;}
    Check(rejected,"malformed_or_unsealed_profile_rejected");
}
byte[] copy=bytes.ToArray();var retained=PlayableStageConfiguration.Parse(copy);Array.Fill(copy,(byte)0);
Check(retained.FindRoot(35)?.ChildStage==177,"private_snapshot");
using(var resource=typeof(PlayableStageConfiguration).Assembly.GetManifestResourceStream(PlayableStageConfiguration.ResourceName))
{Check(resource is not null,"production_embedded_resource");using var m=new MemoryStream();resource!.CopyTo(m);Check(m.ToArray().SequenceEqual(bytes),"production_resource_identity");}
Console.WriteLine(JsonSerializer.Serialize(new {status="PLAYABLE_STAGE_CONFIGURATION_QUERY_INTEGRITY_PASS",roots=parsed.Roots.Count,stages=parsed.Stages.Count,sourceAndUnknownRepresentativeIds=ids.Length,queryComparisons=queries,rejectedSchemaCases=mutations.Count,profileSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),gameplayExecuted=false,luaExecuted=false,runtimeAdmissionChanged=false}));
void Equal<T>(Func<T> before,Func<T> after,string name){Check(Capture(before)==Capture(after),name);queries++;}
static string Capture<T>(Func<T> query){try{return "value:"+JsonSerializer.Serialize(query());}catch(Exception e){return "error:"+e.GetType().FullName+":"+e.Message;}}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
