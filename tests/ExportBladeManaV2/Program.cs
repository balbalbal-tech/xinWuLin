using System.Text.Json;
using System.Security.Cryptography;
if(args.Length!=2)throw new ArgumentException("root output");
string root=Path.GetFullPath(args[0]);var raw=File.ReadAllBytes(Path.Combine(root,"config/blade-mana-v2-sources.json"));
using var document=JsonDocument.Parse(raw);var m=document.RootElement;
if(m.GetProperty("schemaVersion").GetInt32()!=2||m.GetProperty("domain").GetString()!="seven-blade-root-cost-v2"||m.GetProperty("repository").GetString()!="balbalbal-tech/gs")throw new InvalidDataException("mana_v2_manifest");
var entries=m.GetProperty("rows").EnumerateArray().ToArray();
int[] allowed=[24,25,27,28,31,2359,2360];
if(!entries.Select(r=>r.GetProperty("skillId").GetInt32()).Order().SequenceEqual(allowed))throw new InvalidDataException("mana_v2_closed_coverage");
var sourceRoot=Path.Combine(root,"server-business/Online/CombatSkills/Resources");
var helper=OriginalManaBatch.Pinned(sourceRoot,m.GetProperty("helper"));var rows=new List<object>();
foreach(var row in entries.OrderBy(r=>r.GetProperty("skillId").GetInt32()))
{
 if(row.GetProperty("level").GetInt32()!=1||row.GetProperty("mechanism").GetString()!="bounded-mp-l1-v1")throw new InvalidDataException("mana_v2_mechanism");
 var source=row.GetProperty("source");var bytes=OriginalManaBatch.Pinned(sourceRoot,source);int cost=OriginalManaBatch.Query(helper,bytes);
 rows.Add(new{sourceSkillId=row.GetProperty("skillId").GetInt32(),displaySkillId=row.GetProperty("displaySkillId").GetInt32(),level=1,legacyDefinitionId=row.GetProperty("legacyDefinitionId").GetString(),manaCost=cost,sourceSha256=source.GetProperty("sha256").GetString()});
}
File.WriteAllText(args[1],JsonSerializer.Serialize(new{schemaVersion=2,domain="seven-blade-root-cost-v2",manifestSha256=Convert.ToHexString(SHA256.HashData(raw)),originalGsCommit=m.GetProperty("commit").GetString(),rows},new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine("PASS 7 original costs exported without Host dependency");
