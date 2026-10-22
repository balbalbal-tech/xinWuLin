using System.Text.Json;
using System.Security.Cryptography;
if(args.Length is <2 or >3)throw new ArgumentException("root output [versioned-source-root]");
string root=Path.GetFullPath(args[0]);var raw=File.ReadAllBytes(Path.Combine(root,"config/ordinary-mp-domains.json"));
using var document=JsonDocument.Parse(raw);var m=document.RootElement;
if(m.GetProperty("schemaVersion").GetInt32()!=1||m.GetProperty("domain").GetString()!="ordinary-glove-pair-cost-v3"||m.GetProperty("domainVersion").GetInt32()!=3||m.GetProperty("repository").GetString()!="balbalbal-tech/gs")throw new InvalidDataException("cost_domain_manifest");
var entries=m.GetProperty("rows").EnumerateArray().ToArray();
if(!entries.Select(r=>r.GetProperty("skillId").GetInt32()).Order().SequenceEqual(new[]{107,110}))throw new InvalidDataException("cost_domain_closed_coverage");
var sourceRoot=args.Length==3?Path.GetFullPath(args[2]):Path.Combine(root,"server-business/Online/CombatSkills/Resources");
var helper=OriginalManaBatch.Pinned(sourceRoot,m.GetProperty("helper"));var rows=new List<object>();
foreach(var row in entries.OrderBy(r=>r.GetProperty("skillId").GetInt32()))
{
 if(row.GetProperty("level").GetInt32()!=1||row.GetProperty("mechanism").GetString()!="bounded-mp-l1-v1")throw new InvalidDataException("cost_domain_mechanism");
 var source=row.GetProperty("source");int cost=OriginalManaBatch.Query(helper,OriginalManaBatch.Pinned(sourceRoot,source));
 rows.Add(new{sourceSkillId=row.GetProperty("skillId").GetInt32(),displaySkillId=row.GetProperty("displaySkillId").GetInt32(),level=1,legacyDefinitionId=row.GetProperty("legacyDefinitionId").GetString(),capability=row.GetProperty("capability").GetString(),manaCost=cost,sourceSha256=source.GetProperty("sha256").GetString()});
}
File.WriteAllText(args[1],JsonSerializer.Serialize(new{schemaVersion=1,domain=m.GetProperty("domain").GetString(),domainVersion=3,manifestSha256=Convert.ToHexString(SHA256.HashData(raw)),originalGsCommit=m.GetProperty("commit").GetString(),sourceProfile=m.GetProperty("sourceProfile").GetString(),rows},new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine("PASS original bounded MP source export; no Host dependency");
