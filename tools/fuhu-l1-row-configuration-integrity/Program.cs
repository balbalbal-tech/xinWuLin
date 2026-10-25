using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: FuhuL1RowConfigurationIntegrity <repository-root> [NEW-variant-config-only-witness]");
string root=Path.GetFullPath(args[0]);
// Optional separate-process parse-only witness. Never ValidateStartup, a cost
// transaction, execution gate, original Lua, RNG, or a gameplay entry point.
if(args.Length==2)MobileSkillRuntimeConfiguration.InitializeFromFile(args[1]);
using var embedded=typeof(SourceFuhuL1Snapshot).Assembly.GetManifestResourceStream(SourceFuhuL1Snapshot.ResourceName)!;
using var memory=new MemoryStream();embedded.CopyTo(memory);byte[] bytes=memory.ToArray();using var data=JsonDocument.Parse(bytes);var snap=SourceFuhuL1Snapshot.LoadEmbedded();var source=data.RootElement.GetProperty("row");
byte[] Read(JsonElement pin){byte[] b=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",pin.GetProperty("localPath").GetString()!));CheckPin(b,pin);return b;}
byte[] helper=Read(data.RootElement.GetProperty("helper")),table=Read(data.RootElement.GetProperty("table")),script=Read(source.GetProperty("script"));
var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,7);var declared=source.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();Check(records.SequenceEqual(declared),"nine_original_records");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding("GB18030");var master=SourceSkillConfiguration.Current.Require(46);string raw=encoding.GetString(table).Split('\n')[master.SourceLine-1].TrimEnd('\r');Check(raw.Split('\t').SequenceEqual(master.Cells),"all_original_master_cells");Check(Hash(encoding.GetBytes(raw))==master.RawRowSha256&&master.SourceLine==45&&master.MaxLevel==7,"original_master_identity");
var expected=new LuohanSourceRow(46,1,19,0,18,1,0,600,0,0,70,20,100,0,0,0,"damage_life,0,0,0,0,0,0,0,70,0,90,0,20,0,100,100","");
var actual=FuhuSource.Row(1);Check(actual==expected,"all_existing_row_fields");byte[] actualBytes=JsonSerializer.SerializeToUtf8Bytes(actual);Check(actualBytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(expected)),"existing_serialized_bytes");
Check(snap.Parameters.SubProbability==0&&snap.Parameters.SubFactor==0&&snap.Parameters.BurstRaw==19&&snap.Parameters.MissileCount==1&&snap.Parameters.Damage.X==70&&snap.Parameters.Damage.Z==90&&snap.Parameters.Damage.PB==20&&snap.Parameters.Damage.PX==100,"independent_l1_endpoint_values");
int rejects=0;
for(int i=0;i<records.Count;i++)
{
 int at=i;Reject(()=>SourceFuhuL1Parameters.Compile(records.Where((_,n)=>n!=at).ToArray()),"missing_record");
 Reject(()=>SourceFuhuL1Parameters.Compile(records.Concat(new[]{records[at]}).ToArray()),"duplicate_record");
 Reject(()=>SourceFuhuL1Parameters.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index+1,v.Value):v).ToArray()),"wrong_index");
 Reject(()=>SourceFuhuL1Parameters.Compile(records.Select((v,n)=>n==at?("UNKNOWN",v.Index,v.Value):v).ToArray()),"unknown_category");
 if(i<8)
 {
  Reject(()=>SourceFuhuL1Parameters.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index,v.Value.Split(',')[0]+",00"):v).ToArray()),"noncanonical_scalar");
  Reject(()=>SourceFuhuL1Parameters.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index,"unknown,0"):v).ToArray()),"unknown_scalar");
 }
}
Reject(()=>SourceFuhuL1Parameters.Compile(records.Select((v,n)=>n==8?(v.Category,v.Index,v.Value.Replace("damage_life","state_fetter")):v).ToArray()),"wrong_magic");
Reject(()=>SourceFuhuL1Parameters.Compile(records.Select((v,n)=>n==8?(v.Category,v.Index,v.Value+",0"):v).ToArray()),"magic_vector_length");
foreach(int level in new[]{int.MinValue,-1,0,2,7,8,int.MaxValue})
{
 bool exact=false;try{_=FuhuSource.Row(level);}catch(InvalidDataException e){exact=e.Message=="fuhu_l1_only";}Check(exact,"old_provider_error");rejects++;
 Reject(()=>ConfiguredFuhuL1Parameters.Create(level),"independent_binding_level_gate");
}
foreach(var invalid in new[]{Array.Empty<byte>(),new byte[8193],bytes[..^1],bytes.Concat(new byte[]{32}).ToArray(),bytes.Select((b,i)=>i==20?(byte)(b^1):b).ToArray()})Reject(()=>SourceFuhuL1Snapshot.Parse(invalid),"unsealed_snapshot");
var copied=bytes.ToArray();var retained=SourceFuhuL1Snapshot.Parse(copied);Array.Fill(copied,(byte)0);Check(retained.Parameters.Damage.X==70,"private_snapshot");
object? variant=null;
if(args.Length==2)
{
 var cfg=MobileSkillRuntimeConfiguration.Current;Check(cfg.SourceProfile=="NEW-test-variant"&&cfg.Rows.Count==26,"existing_variant_manifest_scope");var row=cfg.Rows.Single(x=>x.SourceSkillId==46&&x.Level==1);
 byte[] changed=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(args[1])!,"variant-46.lua"));CheckPin(changed,JsonSerializer.SerializeToElement(row.Source,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase}));
 var variantRecords=SourceSkillLiteralReader.ReadLevel(helper,changed,1,7);Check(variantRecords.Any(x=>x.Value=="cost_mana_point,12")&&variantRecords.Any(x=>x.Value=="skill_burst_time,20")&&variantRecords.Any(x=>x.Value.StartsWith("damage_life,0,0,0,0,0,0,0,71,",StringComparison.Ordinal)),"variant_fixture_differs");Check(FuhuSource.Row(1)==expected,"cost_variant_does_not_select_row_snapshot");
 variant=new{sourceProfile=cfg.SourceProfile,configuredCost=row.Cost.Amount,variantLiteralMana=12,variantLiteralBurst=20,variantLiteralDamageX=71,originalRowBurst=actual.BurstRaw,originalRowDamageX=actual.DamageX,gameplayAdmitted=false};
}
Console.WriteLine(JsonSerializer.Serialize(new{status="FUHU_EXISTING_L1_ROW_CONFIGURATION_INTEGRITY_PASS",sourceId=46,existingLevel=1,originalMaxLevel=7,originalRecordComparisons=records.Count,completeRowFieldEquality=true,serializedRowSha256=Hash(actualBytes),embeddedResourceSha256=SourceFuhuL1Snapshot.Sha256,rejectedCases=rejects,variant,newRuntimeCostRows=0,newAdmittedLevels=0,gameplayExecuted=false,rngExecuted=false,originalOrLuaExecuted=false,hostEntryPointExecuted=false}));
void Reject(Action action,string name){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,name);rejects++;}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
static void CheckPin(byte[] b,JsonElement p){Check(b.Length==p.GetProperty("bytes").GetInt32()&&Hash(b)==p.GetProperty("sha256").GetString(),"source_sha256");Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {b.Length}\0").Concat(b).ToArray())).ToLowerInvariant()==p.GetProperty("gitBlob").GetString(),"source_git_blob");}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
