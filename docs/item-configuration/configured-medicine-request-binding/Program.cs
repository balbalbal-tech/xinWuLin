using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
static void Must(bool ok,string reason){if(!ok)throw new Exception(reason);}
static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
if(args.Length!=2)throw new ArgumentException("Usage: <repository-root> <expected-baseline-host-sha256>");
var repositoryRoot=Path.GetFullPath(args[0]);
var baselinePath=typeof(ConfiguredMedicineCatalog).Assembly.Location;
var baselineHash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(baselinePath))).ToLowerInvariant();
if(baselineHash!=args[1])throw new Exception("baseline Host identity mismatch");
var raw=File.ReadAllBytes(Path.Combine(repositoryRoot,"server-business/Online/MobileMedicine/Resources/usable.txt"));
var source=MobileImmediateMedicineCatalog.ParseVerified(raw,MobileMedicineSource.Sha256).Require(1,0,422,ImmediateMedicineEffect.LifePercent);
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding(936);
var row=encoding.GetString(raw).Split("\r\n").Single(r=>{var c=r.Split('\t');return c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]=="422";});
MobileMedicineExecution Execution(char policy)
{
 var e=new MobileMedicineExecution(1,0,422,"life_percent",source.Percent,MobileRootMedicineV2Contract.Formula,"GS",source.SourceSha256,Hash(encoding.GetBytes(row)),105,110,"")
 {MechanismSignature=MobileRootMedicineV3Contract.Mechanism,AuthorizationSha256=new string(policy,64)};
 return e with{DefinitionSha256=MobileRootMedicineV3Contract.Digest(e)};
}
var a=new ConfiguredMedicineDefinition(Execution('a'),source,900422);var b=new ConfiguredMedicineDefinition(Execution('b'),source,900422);
Must(MobileRootMedicineV3Contract.Valid(a.Execution)&&MobileRootMedicineV3Contract.Valid(b.Execution),"valid synthetic policy descriptors");
string before=JsonSerializer.Serialize(a);
ConfiguredMedicineSupplyProfile.RequireRequestedDefinition(a,a.Execution.DefinitionSha256);
int rejected=0;
foreach(string? expected in new[]{b.Execution.DefinitionSha256,null,"",a.Execution.DefinitionSha256.ToUpperInvariant()})
{
 try{ConfiguredMedicineSupplyProfile.RequireRequestedDefinition(a,expected);throw new Exception("mismatch accepted");}
 catch(InvalidOperationException e){Must(e.Message=="configured_medicine_supply_definition","same error code");rejected++;}
}
var captured=a;var active=b;
ConfiguredMedicineSupplyProfile.RequireRequestedDefinition(captured,a.Execution.DefinitionSha256);
try{ConfiguredMedicineSupplyProfile.RequireRequestedDefinition(active,a.Execution.DefinitionSha256);throw new Exception("switched profile accepted");}
catch(InvalidOperationException e){Must(e.Message=="configured_medicine_supply_definition","switch rejection");}
Must(JsonSerializer.Serialize(captured)==before,"captured descriptor unchanged");
var roundtrip=JsonSerializer.Deserialize<ConfiguredMedicineDefinition>(before)!;
Must(roundtrip==a&&JsonSerializer.Serialize(roundtrip)==before,"descriptor serialization equality");
ConfiguredMedicineSupplyProfile.RequireRequestedDefinition(roundtrip,a.Execution.DefinitionSha256);
Console.WriteLine($"PASS matchingDefinition=true;mismatchesRejected={rejected};switchedProfileRejected=true;capturedDescriptorUnchanged=true;serializationParity=true;stageOrGrantInvoked=false");
