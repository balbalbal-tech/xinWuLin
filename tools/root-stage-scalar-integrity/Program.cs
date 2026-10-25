using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=1)throw new ArgumentException("Usage: RootStageScalarIntegrity <repository-root>");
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
var expected=new Dictionary<int,SourceLevelScalarParameters>{{35,new(12,2,9,1)},{36,new(8,2,6,1)},{38,new(13,1,10,2)},{39,new(8,2,6,2)}};
var values=new List<object>();int rejects=0;
foreach(var item in expected)
{
    var entry=manifest.RootElement.GetProperty("rows").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==item.Key&&x.GetProperty("level").GetInt32()==1);
    var records=SourceSkillLiteralReader.ReadLevel(helper,Read(entry.GetProperty("source")),1,item.Key is 35 or 36?7:9);
    var actual=SourceLevelScalarParameters.Compile(records);
    Check(actual==item.Value,"source_scalar_parity");values.Add(new{sourceSkillId=item.Key,level=1,actual});
    var selected=records.Where(r=>r.Category is "SKILL_LEVEL_BASE_ATTRIB" or "SKILL_LEVEL_MISSLE_ATTRIB").ToArray();
    var variants=new List<(string Category,int Index,string Value)[]>{selected[..3],selected.Concat(new[]{selected[0]}).ToArray(),selected.Reverse().ToArray()};
    foreach(string altered in new[]{"skill_burst_time,012","skill_burst_time,-1","unknown,12","skill_burst_time,2147483648"})
    {var copy=selected.ToArray();copy[0]=copy[0] with {Value=altered};variants.Add(copy);}
    foreach(var invalid in variants)
    {bool rejected=false;try{_=SourceLevelScalarParameters.Compile(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid_scalar_record");rejects++;}
}
Console.WriteLine(JsonSerializer.Serialize(new{status="ROOT_STAGE_SCALAR_SOURCE_INTEGRITY_PASS",roots=values,rejectedCases=rejects,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
