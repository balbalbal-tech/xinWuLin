using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: LuohanLevelParameterIntegrity <repository-root> [canonical-batch01]");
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
var entry=manifest.RootElement.GetProperty("rows").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==35&&x.GetProperty("level").GetInt32()==1);
byte[] script=Read(entry.GetProperty("source"));
string canonicalPath=args.Length==2?args[1]:Path.Combine(root,"config/skill-configuration/literal-levels.batch-01.v1.json");
byte[] canonicalBytes=File.ReadAllBytes(canonicalPath);
Check(Convert.ToHexString(SHA256.HashData(canonicalBytes)).ToLowerInvariant()=="097ab94b0e1ffc5da25221e91831d7d297b826fc49f232ad427ba919287267fc","canonical_inventory_identity");
using var canonical=JsonDocument.Parse(canonicalBytes);
var canonicalLevels=canonical.RootElement.GetProperty("rows").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==35).GetProperty("levels");
var result=new List<object>();int recordComparisons=0;
for(int level=1;level<=7;level++)
{
    var records=SourceSkillLiteralReader.ReadLevel(helper,script,level,7);
    var saved=canonicalLevels.EnumerateArray().Single(x=>x.GetProperty("level").GetInt32()==level).GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
    Check(records.SequenceEqual(saved),"canonical_record_identity");recordComparisons+=records.Count;
    var scalar=SourceLevelScalarParameters.Compile(records);var magic=SourceRootMagicParameters.Compile(records);
    Check(scalar==new SourceLevelScalarParameters(level<5?12:19,2,level<5?9:14,level<5?1:2),"existing_level_scalar_parity");
    Check(magic.Damage.X==95+(level-1)*5&&magic.Damage.PB==20&&magic.Damage.PX==100&&magic.State.Z==1&&magic.State.PX==25,"existing_level_magic_parity");
    result.Add(new{level,scalar,damageX=magic.Damage.X,damageVector=magic.Damage.Value,stateVector=magic.State.Value});
}
int rejects=0;foreach(int level in new[]{int.MinValue,-1,0,8,int.MaxValue})
{bool rejected=false;try{_=SourceSkillLiteralReader.ReadLevel(helper,script,level,7);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected,"outside_source_level_domain");rejects++;}
Console.WriteLine(JsonSerializer.Serialize(new{status="LUOHAN_EXISTING_LEVEL_SOURCE_INTEGRITY_PASS",sourceSkillId=35,existingLevels=result,canonicalRecordComparisons=recordComparisons,rejectedCases=rejects,newDeploymentInputs=false,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
