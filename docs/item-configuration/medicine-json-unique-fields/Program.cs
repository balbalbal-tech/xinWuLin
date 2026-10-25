using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
static void Must(bool value,string reason){if(!value)throw new Exception(reason);}
static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
if(args.Length!=2)throw new ArgumentException("Usage: <repository-root> <expected-baseline-host-sha256>");
var repositoryRoot=Path.GetFullPath(args[0]);
var baselinePath=typeof(ConfiguredMedicineCatalog).Assembly.Location;
var baselineHash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(baselinePath))).ToLowerInvariant();
if(baselineHash!=args[1])throw new Exception("baseline Host identity mismatch");
var host=typeof(ConfiguredMedicineCatalog).Assembly;
(Type Type,JsonSerializerOptions Options) Schema(string owner,string nested)
{
 var t=host.GetType("Jianxia2.BusinessHost."+owner)!;
 var options=(JsonSerializerOptions)t.GetField("Json",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
 Must(!options.PropertyNameCaseInsensitive&&options.PropertyNamingPolicy is null&&options.UnmappedMemberHandling==System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,"actual typed semantics");
 return(t.GetNestedType(nested,BindingFlags.NonPublic)!,options);
}
var schemaCases=new[]{("ConfiguredMedicineCatalog","Index","configured-supply.v3.json"),("ConfiguredMedicineCatalog","Policy","NEW-single-percent-policy.v3.json"),("MobileMedicineDefinitionRegistry","Index","execution-profiles.v2.json")};
foreach(var (owner,nested,file) in schemaCases)
{
 var schema=Schema(owner,nested);var raw=File.ReadAllBytes(Path.Combine(repositoryRoot,"server-business/Online/MobileMedicine/Resources",file));var hash=Hash(raw);
 var old=JsonSerializer.Deserialize(raw,schema.Type,schema.Options)!;
 var returned=MedicineConfigurationJson.RequireUniqueProperties(raw,"duplicate");
 var current=JsonSerializer.Deserialize(returned,schema.Type,schema.Options)!;
 Must(ReferenceEquals(raw,returned)&&Hash(raw)==hash&&JsonSerializer.Serialize(old,schema.Type,schema.Options)==JsonSerializer.Serialize(current,schema.Type,schema.Options),"default bytes/hash/typed output parity");
 Console.WriteLine($"default={file};sha256={hash};bytesAndTypedOutputUnchanged=true");
}
var bad=new[]{"{\"Enabled\":false,\"Enabled\":true}","{\"Quantity\":1,\"Quantity\":2}","{\"Policies\":[{\"Sha256\":\"a\",\"Sha256\":\"b\"}]}","{\"Sources\":[{\"File\":\"a.txt\",\"File\":\"b.txt\"}]}",@"{""Enabled"":false,""\u0045nabled"":true}"};
foreach(var json in bad)
{
 try{MedicineConfigurationJson.RequireUniqueProperties(Encoding.UTF8.GetBytes(json),"medicine_execution_duplicate_field");throw new Exception("duplicate accepted");}
 catch(InvalidDataException e){Must(e.Message=="medicine_execution_duplicate_field","boundary error");}
}
MedicineConfigurationJson.RequireUniqueProperties(Encoding.UTF8.GetBytes("{\"Rows\":[{\"Name\":1},{\"Name\":2}],\"Map\":{\"Key\":1,\"key\":2}}"),"duplicate");
var indexSchema=Schema("ConfiguredMedicineCatalog","Index");var defaultJson=File.ReadAllText(Path.Combine(repositoryRoot,"server-business/Online/MobileMedicine/Resources/configured-supply.v3.json"));
var caseAlias=Encoding.UTF8.GetBytes(defaultJson.Replace("\"Enabled\": false","\"Enabled\": false, \"enabled\": true",StringComparison.Ordinal));
MedicineConfigurationJson.RequireUniqueProperties(caseAlias,"duplicate");
try{JsonSerializer.Deserialize(caseAlias,indexSchema.Type,indexSchema.Options);throw new Exception("case alias accepted");}catch(JsonException){}
Console.WriteLine($"PASS duplicateCases={bad.Length};escapedNameRejected=true;distinctObjectsAndOrdinalKeysAllowed=true;caseAliasRejectedByTypedSchema=true;defaultSchemas=3;noFileWritesStageOrSave=true");
