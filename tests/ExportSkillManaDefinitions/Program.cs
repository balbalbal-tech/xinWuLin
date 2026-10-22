using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=2)throw new ArgumentException("output-json-path and source-report-path");
var root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
using var document=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"ordinary-skill-mana-sources.json")));
var manifest=document.RootElement;
if(manifest.GetProperty("schemaVersion").GetInt32()!=1||manifest.GetProperty("repository").GetString()!="balbalbal-tech/gs"||manifest.GetProperty("commit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")throw new InvalidDataException("mana_source_manifest");
var helper=OriginalManaBatch.Pinned(root,manifest.GetProperty("helper"));
var paid=BladeRootCombatDefinitions.Catalog44All.Where(d=>d.ManaCost>0).OrderBy(d=>d.SourceSkillId).ThenBy(d=>d.DisplaySkillId).ToArray();
var entries=manifest.GetProperty("rows").EnumerateArray().ToArray();
if(entries.Select(e=>(e.GetProperty("skillId").GetInt32(),e.GetProperty("level").GetInt32())).Distinct().Count()!=entries.Length)throw new InvalidDataException("mana_source_duplicate");
if(paid.Select(d=>(d.SourceSkillId,d.Level)).Order().SequenceEqual(entries.Select(e=>(e.GetProperty("skillId").GetInt32(),e.GetProperty("level").GetInt32())).Order()) is false)throw new InvalidDataException("mana_source_coverage");
var demo=new[]{BladeActionDefinitions.Tumo,BladeActionDefinitions.Wubu};
var costs=new Dictionary<int,int>();var report=new List<object>();int originalCount=0;
foreach(var d in paid)
{
 var entry=entries.Single(e=>e.GetProperty("skillId").GetInt32()==d.SourceSkillId&&e.GetProperty("level").GetInt32()==d.Level);
 string mechanism=entry.GetProperty("mechanism").GetString()!;int cost;
 if(mechanism=="bounded-mp-l1-v1")
 {
  if(d.Level!=1)throw new InvalidDataException("mana_source_level");
  var script=OriginalManaBatch.Pinned(root,entry.GetProperty("source"));cost=OriginalManaBatch.Query(helper,script);
  if(cost!=d.ManaCost)throw new InvalidDataException("mana_source_host_definition_drift:"+d.SourceSkillId);
  originalCount++;report.Add(new{sourceSkillId=d.SourceSkillId,status="original-gs-lua",reason="",manaCost=cost});
 }
 else if(mechanism=="unsupported")
 {
  string reason=entry.GetProperty("reason").GetString()!;
  if(reason is not("current-batch-not-validated" or "local-source-path-not-yet-mapped"))throw new InvalidDataException("mana_source_unsupported_reason");
  cost=d.ManaCost;report.Add(new{sourceSkillId=d.SourceSkillId,status="legacy-host-fallback-not-original-export",reason,manaCost=cost});
 }
 else throw new InvalidDataException("mana_source_unknown_mechanism");
 costs.Add(d.SourceSkillId,cost);
}
foreach(var d in demo)if(!costs.TryGetValue(d.SourceSkillId,out var cost)||cost!=d.ManaCost)throw new InvalidDataException("skill_mana_demo_cost_conflict");
var rows=paid.Select(d=>new{sourceSkillId=d.SourceSkillId,displaySkillId=d.DisplaySkillId,level=d.Level,manaCost=costs[d.SourceSkillId],requiresRootCombat=!demo.Any(x=>x.SourceSkillId==d.SourceSkillId&&x.DisplaySkillId==d.DisplaySkillId&&x.Level==d.Level)}).ToArray();
var projection=new{schemaVersion=1,source="Pinned original GS Lua for declared batch; explicit legacy Host fallback in source report; not runtime authorization",rows};
File.WriteAllText(args[0],JsonSerializer.Serialize(projection,new JsonSerializerOptions{WriteIndented=true})+"\n");
File.WriteAllText(args[1],JsonSerializer.Serialize(new{schemaVersion=1,originalGsCommit=manifest.GetProperty("commit").GetString(),originalCount,legacyCount=paid.Length-originalCount,rows=report},new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine($"PASS {originalCount} original Lua costs consumed, {paid.Length-originalCount} explicitly unsupported by this extraction batch");
