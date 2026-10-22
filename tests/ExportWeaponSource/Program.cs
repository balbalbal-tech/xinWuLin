using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=1)throw new ArgumentException("output path required");
var root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
var helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
var rows=new List<object>();
int rejected=0;
void Reject(Action action){try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected++;return;}throw new Exception("source_negative_test_accepted");}
foreach(int id in new[]{116,722})
{
 var bytes=File.ReadAllBytes(Path.Combine(root,"root-weapons",id+".lua"));
 var source=RootWeaponSourceConfig.Read(id,1,helper,bytes);
 var changed=bytes.ToArray();changed[changed.Length-1]^=1;Reject(()=>RootWeaponSourceConfig.Read(id,1,helper,changed));
 var changedHelper=helper.ToArray();changedHelper[0]^=1;Reject(()=>RootWeaponSourceConfig.Read(id,1,changedHelper,bytes));
 Reject(()=>RootWeaponSourceConfig.Read(id,2,helper,bytes));
 Reject(()=>RootWeaponSourceConfig.Read(999999,1,helper,bytes));
 var cost=source.Records.Single(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB"&&r.Index==1).Value.Split(',');
 if(cost.Length!=2||cost[0]!="cost_mana_point"||!int.TryParse(cost[1],NumberStyles.None,CultureInfo.InvariantCulture,out int amount)||amount<=0)throw new InvalidDataException("weapon_original_cost_record");
 rows.Add(new{gsSkillId=id,level=source.Level,cost=amount,sourceSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),sourceBytes=bytes.Length});
}
File.WriteAllText(args[0],JsonSerializer.Serialize(new{schemaVersion=1,helperSha256=Convert.ToHexString(SHA256.HashData(helper)).ToLowerInvariant(),helperBytes=helper.Length,rows},new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine($"PASS {rejected} source rejection checks; original pinned Lua export: 2 L1 cost records and exact byte hashes; no GS executable or gameplay");
