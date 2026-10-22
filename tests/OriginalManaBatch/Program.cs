using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
if(args.Length!=4)throw new ArgumentException("resources manifest productionProjection fixtureOutput");
using var manifest=JsonDocument.Parse(File.ReadAllBytes(args[1]));
var helper=OriginalManaBatch.Pinned(args[0],manifest.RootElement.GetProperty("helper"));
int checks=0;void Check(bool ok){checks++;if(!ok)throw new Exception("source_batch_check_"+checks);}
void Reject(Action a){checks++;try{a();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){return;}throw new Exception("source_negative_accepted");}
var projection=JsonNode.Parse(File.ReadAllText(args[2]))!;
foreach(var row in manifest.RootElement.GetProperty("rows").EnumerateArray().Where(r=>r.GetProperty("mechanism").GetString()=="bounded-mp-l1-v1"))
{
 var script=OriginalManaBatch.Pinned(args[0],row.GetProperty("source"));var cost=OriginalManaBatch.Query(helper,script);
 int id=row.GetProperty("skillId").GetInt32();Check(cost==projection["rows"]!.AsArray().Single(r=>r!["sourceSkillId"]!.GetValue<int>()==id)!["manaCost"]!.GetValue<int>());
 var altered=JsonNode.Parse(row.GetProperty("source").GetRawText())!;altered["sha256"]=new string('0',64);using var wrong=JsonDocument.Parse(altered.ToJsonString());Reject(()=>OriginalManaBatch.Pinned(args[0],wrong.RootElement));
}
byte[] Fixture(string body)=>Encoding.ASCII.GetBytes("Include(\"\\\\script\\\\skill\\\\skillfunctions.lua\")\nSKILL={SKILL_LEVEL_COST_ATTRIB={"+body+"}}\n");
string Cost(int n)=>"{\"cost_mana_point\",{{1,"+n+"},{7,"+n+"}}}";
Check(OriginalManaBatch.Query(helper,Fixture(Cost(2)))==2);
Check(OriginalManaBatch.Query(helper,Fixture(Cost(9)))==9);
Reject(()=>OriginalManaBatch.Query(helper,Fixture(Cost(3)+","+Cost(4))));
Reject(()=>OriginalManaBatch.Query(helper,Fixture("")));
Reject(()=>OriginalManaBatch.Query(helper,Fixture("{\"cost_gas_point\",{{1,3},{7,3}}}")));
Reject(()=>OriginalManaBatch.Query(helper,Fixture(Cost(0))));
Reject(()=>OriginalManaBatch.Query(helper,Fixture(Cost(-1))));
Reject(()=>OriginalManaBatch.Query(helper,Encoding.ASCII.GetBytes("Include('unapproved.lua')")));
// Isolated allowed source fixture: no production manifest/hash is relaxed.
var changed=OriginalManaBatch.Query(helper,Fixture(Cost(9)));
projection["rows"]!.AsArray().Single(r=>r!["sourceSkillId"]!.GetValue<int>()==24)!["manaCost"]=changed;
File.WriteAllText(args[3],projection.ToJsonString());
Console.WriteLine($"PASS {checks} original batch/negative checks; changed source fixture cost {changed} exported for actual sealed consumer compilation");
