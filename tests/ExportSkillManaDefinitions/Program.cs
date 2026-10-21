using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

// Offline build projection: the Host definitions are the sole cost fact source.
// No amount or skill row is accepted from command-line input. No skill is granted.
if(args.Length!=1)throw new ArgumentException("output-json-path");
var demo=new[]{BladeActionDefinitions.Tumo,BladeActionDefinitions.Wubu};
var paid=BladeRootCombatDefinitions.All.Where(d=>d.ManaCost>0).OrderBy(d=>d.SourceSkillId).ThenBy(d=>d.DisplaySkillId).ToArray();
if(paid.Select(d=>(d.SourceSkillId,d.DisplaySkillId,d.Level)).Distinct().Count()!=paid.Length)
    throw new InvalidDataException("skill_mana_duplicate_definition");
foreach(var d in demo)
    if(!paid.Any(r=>r.SourceSkillId==d.SourceSkillId&&r.DisplaySkillId==d.DisplaySkillId&&r.Level==d.Level&&r.ManaCost==d.ManaCost))
        throw new InvalidDataException("skill_mana_demo_cost_conflict");
var rows=paid.Select(d=>new {sourceSkillId=d.SourceSkillId,displaySkillId=d.DisplaySkillId,level=d.Level,manaCost=d.ManaCost,
    requiresRootCombat=!demo.Any(x=>x.SourceSkillId==d.SourceSkillId&&x.DisplaySkillId==d.DisplaySkillId&&x.Level==d.Level)}).ToArray();
var projection=new{schemaVersion=1,source="BladeRootCombatDefinitions.All + BladeActionDefinitions (build projection; do not hand edit)",rows};
File.WriteAllText(Path.GetFullPath(args[0]),JsonSerializer.Serialize(projection,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine($"Exported {rows.Length} existing mana definitions; no source value authored in this exporter.");
