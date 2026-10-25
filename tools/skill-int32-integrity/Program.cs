using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
byte[] helper=File.ReadAllBytes(args[0]);using var input=JsonDocument.Parse(File.ReadAllBytes(args[1]));
byte[] indexBytes=File.ReadAllBytes(args[3]);
if(Convert.ToHexString(SHA256.HashData(indexBytes)).ToLowerInvariant()!="0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c")throw new Exception("original index pin");
using var index=JsonDocument.Parse(indexBytes);
var originals=index.RootElement.GetProperty("scripts").EnumerateArray().ToDictionary(x=>x.GetProperty("path").GetString()!);
var references=index.RootElement.GetProperty("references").EnumerateArray().Where(x=>x.TryGetProperty("maxLevel",out _)).ToDictionary(x=>x.GetProperty("sourceSkillId").GetInt32());
int unchanged=0,expanded=0,unchangedRejections=0,fixtures=0;var newlyRead=new List<object>();var stillUnsupported=new Dictionary<string,int>();
foreach(var source in input.RootElement.EnumerateArray())
{
 byte[] script=Convert.FromBase64String(source.GetProperty("base64").GetString()!);
 if(Convert.ToHexString(SHA256.HashData(script)).ToLowerInvariant()!=source.GetProperty("sha256").GetString()||Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob "+script.Length+"\0").Concat(script).ToArray())).ToLowerInvariant()!=source.GetProperty("gitBlob").GetString())throw new Exception("source pin");
 var original=originals[source.GetProperty("upstreamPath").GetString()!];
 if(original.GetProperty("gitBlob").GetString()!=source.GetProperty("gitBlob").GetString()||original.GetProperty("bytes").GetInt32()!=script.Length||!original.GetProperty("sourceSkillIds").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(source.GetProperty("sourceSkillIds").EnumerateArray().Select(x=>x.GetInt32())))throw new Exception("source index identity");
 int maximum=source.GetProperty("maximum").GetInt32();
 int indexedMaximum=original.GetProperty("sourceSkillIds").EnumerateArray().Select(x=>references[x.GetInt32()].GetProperty("maxLevel").GetInt32()).Max();
 if(maximum!=indexedMaximum)throw new Exception("source maximum identity");
 var levels=new List<object>();
 for(int level=1;level<=maximum;level++)
 {
  IReadOnlyList<(string Category,int Index,string Value)>? old=null,current=null;string? oldError=null,error=null;
  try{old=SourceSkillLiteralReader.ReadLevelMillionV1(helper,script,level,maximum);}catch(Exception e) when(e is NotSupportedException or ArgumentOutOfRangeException){oldError=e.Message;}
  try{current=SourceSkillLiteralReader.ReadLevelInt32V2(helper,script,level,maximum);}catch(Exception e) when(e is NotSupportedException or ArgumentOutOfRangeException){error=e.Message;}
  if(old is not null){if(current is null||!old.SequenceEqual(current))throw new Exception("old Line regression");unchanged++;}
  else if(current is not null)
  {if(oldError!="literal_skill_unsupported:integer_domain")throw new Exception("unrelated domain widened");expanded++;levels.Add(new{level,records=current.Select(x=>new{category=x.Category,index=x.Index,value=x.Value})});}
  else {if(oldError!=error&&oldError!="literal_skill_unsupported:integer_domain")throw new Exception("unrelated rejection changed:"+oldError+" -> "+error);stillUnsupported[error!]=stillUnsupported.GetValueOrDefault(error!)+1;unchangedRejections++;}
 }
 if(levels.Count>0)newlyRead.Add(new{source=source.GetProperty("upstreamPath").GetString(),sha256=source.GetProperty("sha256").GetString(),sourceSkillIds=source.GetProperty("sourceSkillIds"),levels});
}
string Source(string curve)=>"Include(\"\\\\script\\\\skill\\\\skillfunctions.lua\") SKILL={SKILL_LEVEL_BASE_ATTRIB={{\"skill_param1\","+curve+"}},SKILL_LEVEL_COST_ATTRIB={},SKILL_LEVEL_MISSLE_ATTRIB={},SKILL_MAGIC_DAMAGE_ATTRIB={},SKILL_MAGIC_STATE_ATTRIB={},SKILL_MAGIC_IMME_ATTRIB={}}";
void Value(string curve,int level,int expected){var v=SourceSkillLiteralReader.ReadLevelInt32V2(helper,Encoding.ASCII.GetBytes(Source(curve)),level,1000);if(v[0].Value!="skill_param1,"+expected)throw new Exception("fixture");fixtures++;}
void Reject(string curve,int level,string reason){try{SourceSkillLiteralReader.ReadLevelInt32V2(helper,Encoding.ASCII.GetBytes(Source(curve)),level,1000);}catch(NotSupportedException e) when(e.Message.EndsWith(reason)){fixtures++;return;}throw new Exception("fixture reject");}
Value("{{1,-2147483648},{3,2147483647}}",2,-1);
Value("{{1,2147483647},{3,-2147483648}}",2,-1);
Value("{{1,2147483647},{3,2147483647}}",1000,2147483647);
Value("{{1,-2147483648},{3,-2147483648}}",1000,-2147483648);
Value("{{1,1},{2,1000001}}",2,1000001);
Reject("{{1,2147483648},{2,1}}",1,"integer_domain");Reject("{{1,-2147483649},{2,1}}",1,"integer_domain");
Reject("{{1,-2147483648},{2,2147483647}}",3,"curve_result_domain");
Reject("{{1,2147483647},{2,-2147483648}}",3,"curve_result_domain");
Reject("{{1000001,1},{1000002,2}}",1,"curve_point_or_function");
Reject("{{1,1},{2,2,Conic}}",1,"nonliteral_value");
File.WriteAllText(args[2],JsonSerializer.Serialize(newlyRead));
Console.WriteLine(JsonSerializer.Serialize(new{status="SIGNED_INT32_LITERAL_INTEGRITY_PASS",scripts=input.RootElement.GetArrayLength(),unchangedLevels=unchanged,expandedLevels=expanded,unchangedRejections,expandedScripts=newlyRead.Count,stillUnsupported,fixtures,admissionChanged=false,originalExecuted=false}));

if(args.Length==6)
{
 byte[] baselineBytes=File.ReadAllBytes(args[4]);using var baseline=JsonDocument.Parse(baselineBytes);
 using var generated=JsonDocument.Parse(JsonSerializer.Serialize(newlyRead));
 var bySource=generated.RootElement.EnumerateArray().ToDictionary(x=>x.GetProperty("source").GetString()!);
 var pilot=new List<object>();
 foreach(var row in baseline.RootElement.GetProperty("rows").EnumerateArray())
 {
  var oldLevels=row.GetProperty("levels").EnumerateArray().ToArray();
  if(oldLevels.Length==0||oldLevels.Any(x=>x.GetProperty("reason").GetString()!="literal_skill_unsupported:integer_domain"))continue;
  if(!bySource.TryGetValue(row.GetProperty("script").GetProperty("upstreamPath").GetString()!,out var body))continue;
  var values=body.GetProperty("levels").EnumerateArray().ToDictionary(x=>x.GetProperty("level").GetInt32());
  if(oldLevels.Any(x=>!values.ContainsKey(x.GetProperty("level").GetInt32())))continue;
  pilot.Add(new{sourceSkillId=row.GetProperty("sourceSkillId").GetInt32(),sourceLine=row.GetProperty("sourceLine").GetInt32(),rawRowSha256=row.GetProperty("rawRowSha256").GetString(),maxLevel=row.GetProperty("maxLevel").GetInt32(),script=row.GetProperty("script"),previousStatus="integer_domain-under-million-v1",levels=oldLevels.Select(x=>values[x.GetProperty("level").GetInt32()]),execution="not-admitted-by-this-data"});
 }
 var artifact=new{schemaVersion=1,authority="source-line-int32-cohort-not-runtime-admission",parser="integer-points-signed-int32-default-or-explicit-Line-v2",baselineFile=Path.GetFileName(args[4]),baselineSha256=Convert.ToHexString(SHA256.HashData(baselineBytes)).ToLowerInvariant(),inventory=baseline.RootElement.GetProperty("inventory"),sourceIndex=baseline.RootElement.GetProperty("sourceIndex"),table=baseline.RootElement.GetProperty("table"),helper=baseline.RootElement.GetProperty("helper"),rows=pilot,runtimeAdmissionChanged=false};
 File.WriteAllText(args[5],JsonSerializer.Serialize(artifact));
}
