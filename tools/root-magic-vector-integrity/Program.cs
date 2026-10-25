using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=1)throw new ArgumentException("Usage: RootMagicVectorIntegrity <repository-root>");
string root=Path.GetFullPath(args[0]);
using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-costs.json")));
byte[] Read(JsonElement pin)
{
    string local=pin.GetProperty("localPath").GetString()!;
    if(Path.IsPathRooted(local)||local.Split('/').Any(x=>x is "." or ".."))throw new InvalidDataException("source_path");
    byte[] bytes=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",local));
    if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("source_identity");
    return bytes;
}
byte[] helper=Read(manifest.RootElement.GetProperty("helper"));
var expected=new Dictionary<int,(int X,int StatePX)>{{35,(95,25)},{36,(75,25)},{38,(80,10)},{39,(70,20)}};
var values=new List<object>();int rejects=0;
foreach(var item in expected)
{
    var entry=manifest.RootElement.GetProperty("rows").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==item.Key&&x.GetProperty("level").GetInt32()==1);
    var records=SourceSkillLiteralReader.ReadLevel(helper,Read(entry.GetProperty("source")),1,item.Key is 35 or 36?7:9);
    var actual=SourceRootMagicParameters.Compile(records);
    string damage=$"damage_life,0,0,0,0,0,0,0,{item.Value.X},0,0,0,20,0,100,100";
    string state=$"state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,{item.Value.StatePX}";
    Check(actual.Damage.Value==damage&&actual.State.Value==state,"source_vector_parity");
    Check(actual.Damage.X==item.Value.X&&actual.Damage.PB==20&&actual.Damage.PX==100&&actual.State.Z==1&&actual.State.PX==item.Value.StatePX,"source_parameter_parity");
    values.Add(new{sourceSkillId=item.Key,level=1,damageVector=actual.Damage.Value,stateVector=actual.State.Value});
    var selected=records.Where(r=>r.Category is "SKILL_MAGIC_DAMAGE_ATTRIB" or "SKILL_MAGIC_STATE_ATTRIB").ToArray();
    var variants=new List<(string Category,int Index,string Value)[]>{selected[..1],selected.Concat(new[]{selected[0]}).ToArray(),selected.Reverse().ToArray(),selected.Concat(new[]{("SKILL_MAGIC_IMME_ATTRIB",1,state)}).ToArray()};
    foreach(string altered in new[]{damage+",0",damage.Replace("damage_life","damage_life_monster"),damage.Replace(",20,",",020,"),damage.Replace(",20,",",2147483648,"),damage.Replace(",20,",",+20,")})
    {var copy=selected.ToArray();copy[0]=copy[0] with {Value=altered};variants.Add(copy);}
    foreach(var invalid in variants)
    {bool rejected=false;try{_=SourceRootMagicParameters.Compile(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid_magic_record");rejects++;}
    bool immutable=false;try{((IList<int>)actual.Damage.Factors)[7]=999;}catch(NotSupportedException){immutable=true;}Check(immutable,"immutable_factor_snapshot");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="ROOT_MAGIC_VECTOR_SOURCE_INTEGRITY_PASS",roots=values,rejectedCases=rejects,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
