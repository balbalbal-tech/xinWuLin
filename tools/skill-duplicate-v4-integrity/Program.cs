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
int unchanged=0,expanded=0,unchangedRejections=0,fixtures=0;var newlyRead=new List<object>();var stillUnsupported=new Dictionary<string,int>();var rejected=new List<object>();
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
  try{old=SourceSkillLiteralReader.ReadLevelHelperV3(helper,script,level,maximum);}catch(Exception e) when(e is NotSupportedException or ArgumentOutOfRangeException){oldError=e.Message;}
  try{current=SourceSkillLiteralReader.ReadLevel(helper,script,level,maximum);}catch(Exception e) when(e is NotSupportedException or ArgumentOutOfRangeException){error=e.Message;}
  if(old is not null){if(current is null||!old.SequenceEqual(current))throw new Exception("old Line regression");unchanged++;}
  else if(current is not null)
  {if(oldError is not("literal_skill_unsupported:duplicate_key"))throw new Exception("unrelated domain widened");expanded++;levels.Add(new{level,records=current.Select(x=>new{category=x.Category,index=x.Index,value=x.Value})});}
  else {if(oldError!=error)throw new Exception("unrelated rejection changed:"+oldError+" -> "+error);rejected.Add(new{source=source.GetProperty("upstreamPath").GetString(),level,reason=error});stillUnsupported[error!]=stillUnsupported.GetValueOrDefault(error!)+1;unchangedRejections++;}
 }
 if(levels.Count>0)newlyRead.Add(new{source=source.GetProperty("upstreamPath").GetString(),sha256=source.GetProperty("sha256").GetString(),sourceSkillIds=source.GetProperty("sourceSkillIds"),levels});
}
string Source(string curve)=>"Include(\"\\\\script\\\\skill\\\\skillfunctions.lua\") SKILL={SKILL_LEVEL_BASE_ATTRIB={{\"skill_param1\","+curve+"}},SKILL_LEVEL_COST_ATTRIB={},SKILL_LEVEL_MISSLE_ATTRIB={},SKILL_MAGIC_DAMAGE_ATTRIB={},SKILL_MAGIC_STATE_ATTRIB={},SKILL_MAGIC_IMME_ATTRIB={}}";
void Value(string curve,int level,int expected){var v=SourceSkillLiteralReader.ReadLevel(helper,Encoding.ASCII.GetBytes(Source(curve)),level,1000);if(v[0].Value!="skill_param1,"+expected)throw new Exception("fixture");fixtures++;}
void Reject(string curve,int level,string reason){try{SourceSkillLiteralReader.ReadLevel(helper,Encoding.ASCII.GetBytes(Source(curve)),level,1000);}catch(NotSupportedException e) when(e.Message.EndsWith(reason)){fixtures++;return;}throw new Exception("fixture reject");}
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
Value("{{1,18}}",1,-1);Value("{}",1,-1);
Value("{{1,8},{8,50},{8,75}}",8,50);
Value("{{1,5},{10,50},{10,100}}",10,50);
Reject("{{1,5},{10,50},{10,100}}",11,"curve_result_domain");
Reject("{{1,3},{1,12}}",1,"curve_result_domain");
var emptyNamed=Encoding.ASCII.GetBytes(Source("{{1,1},{2,2}}").Replace("SKILL_MAGIC_DAMAGE_ATTRIB={}","SKILL_MAGIC_DAMAGE_ATTRIB={magic=\"damage_life\",damage_factor_x={{1,50},{20,1000}}}"));
if(SourceSkillLiteralReader.ReadLevel(helper,emptyNamed,1,20).Count!=1)throw new Exception("named category must stay empty");fixtures++;
var ignored=Encoding.ASCII.GetBytes(Source("{{1,1},{2,2}}").Replace("SKILL_MAGIC_DAMAGE_ATTRIB={}","SKILL_MAGIC_DAMAGE_ATTRIB={{magic=\"damage_life\",damage_factor_h={{1,500},{20,500}},probability_factor_z={{1,50},{20,50}}}}"));
if(SourceSkillLiteralReader.ReadLevel(helper,ignored,1,20)[1].Value!="damage_life,0,0,0,0,0,0,0,0,0,0,0,0,0,100,100")throw new Exception("unknown factors applied");fixtures++;
// Verify every possible pair of duplicate positions within the bounded 64-field
// record table. Expected order derives independently from native batch boundaries.
string MagicSource(string fields)=>Source("{{1,1},{2,2}}").Replace("SKILL_MAGIC_DAMAGE_ATTRIB={}","SKILL_MAGIC_DAMAGE_ATTRIB={{"+fields+"}}");
void DuplicateValue(string fields,string expected)
{
 var records=SourceSkillLiteralReader.ReadLevel(helper,Encoding.ASCII.GetBytes(MagicSource(fields)),1,20);
 if(!records[1].Value.StartsWith(expected+",",StringComparison.Ordinal))throw new Exception("SETMAP batch precedence");
 fixtures++;
}
for(int a=0;a<64;a++)for(int b=a+1;b<64;b++)
{
 var fields=Enumerable.Range(0,b+1).Select(i=>i==a?"magic=\"damage_first\"":i==b?"magic=\"damage_second\"":"extra_"+i+"={}");
 DuplicateValue(string.Join(',',fields),a/31==b/31?"damage_first":"damage_second");
}
void DuplicateReject(string fields,string reason)
{
 try{SourceSkillLiteralReader.ReadLevel(helper,Encoding.ASCII.GetBytes(MagicSource(fields)),1,20);}
 catch(NotSupportedException e)when(e.Message=="literal_skill_unsupported:"+reason){fixtures++;return;}
 throw new Exception("duplicate fence:"+reason);
}
DuplicateValue("magic=\"damage_first\",magic=\"damage_second\",magic=\"damage_third\",", "damage_first");
DuplicateValue(string.Join(',',Enumerable.Range(0,64).Select(i=>i==0?"magic=\"damage_first\"":i==62?"magic=\"damage_middle\"":i==63?"magic=\"damage_last\"":"extra_"+i+"={}")),"damage_middle");
DuplicateReject(string.Join(',',Enumerable.Repeat("magic=\"damage_first\"",65)),"table_budget");
DuplicateReject("magic=\"damage_first\",magic=\"damage_second\";1","duplicate_constructor_shape");
DuplicateReject("magic=\"damage_first\",magic=\"damage_second\",1","duplicate_constructor_shape");
DuplicateReject("magic=\"damage_first\";magic=\"damage_second\"","duplicate_constructor_shape");
DuplicateReject("magic=\"damage_first\",magic=arbitrary()","nonliteral_value");
DuplicateReject("magic=\"damage_first\",magic=2147483648","integer_domain");
DuplicateReject("magic=\"damage_first\",[\"magic\"]=\"damage_second\"","nonliteral_value");
foreach(var read in new Func<byte[],byte[],int,int,IReadOnlyList<(string Category,int Index,string Value)>>[]{SourceSkillLiteralReader.ReadLevelMillionV1,SourceSkillLiteralReader.ReadLevelInt32V2,SourceSkillLiteralReader.ReadLevelHelperV3})
{
 try{read(helper,Encoding.ASCII.GetBytes(MagicSource("magic=\"damage_first\",magic=\"damage_second\"")),1,20);}
 catch(NotSupportedException e)when(e.Message=="literal_skill_unsupported:duplicate_key"){fixtures++;continue;}
 throw new Exception("historical duplicate fence");
}
File.WriteAllText(args[2],JsonSerializer.Serialize(newlyRead));
File.WriteAllText(args[4],JsonSerializer.Serialize(rejected));
Console.WriteLine(JsonSerializer.Serialize(new{status="PINNED_LUA4_MAP_V4_INTEGRITY_PASS",scripts=input.RootElement.GetArrayLength(),unchangedLevels=unchanged,expandedLevels=expanded,unchangedRejections,expandedScripts=newlyRead.Count,stillUnsupported,fixtures,admissionChanged=false,originalExecuted=false}));

