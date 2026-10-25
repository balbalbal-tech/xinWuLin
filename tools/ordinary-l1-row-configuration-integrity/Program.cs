using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=2)throw new ArgumentException("Usage: OrdinaryL1RowConfigurationIntegrity <repository-root> <exact-original-ordinary-lua>");
string root=Path.GetFullPath(args[0]);
using var embedded=typeof(SourceOrdinaryL1Snapshot).Assembly.GetManifestResourceStream(SourceOrdinaryL1Snapshot.ResourceName)!;
using var memory=new MemoryStream();embedded.CopyTo(memory);byte[] bytes=memory.ToArray();using var document=JsonDocument.Parse(bytes);var data=document.RootElement;
byte[] Read(JsonElement pin){byte[] b=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",pin.GetProperty("localPath").GetString()!));CheckPin(b,pin);return b;}
byte[] helper=Read(data.GetProperty("helper")),table=Read(data.GetProperty("table")),script=File.ReadAllBytes(args[1]);CheckPin(script,data.GetProperty("script"));
var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,1);var declared=data.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();Check(records.SequenceEqual(declared),"exact_two_original_records");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding("GB18030");var rawLines=encoding.GetString(table).Split('\n');
var ids=new[]{1,2,3,6};var ranges=new[]{96,96,112,144};var missiles=new[]{74,74,71,1};var errors=new[]{"basic_source_outside_1_L1","ordinary_glove_source_outside_2_L1","ordinary_blade_source_outside_3_L1","ordinary_staff_source_outside_6_L1"};
var snapshot=SourceOrdinaryL1Snapshot.LoadEmbedded();var results=new List<object>();int rejects=0;
for(int i=0;i<ids.Length;i++)
{
 int source=ids[i];var master=SourceSkillConfiguration.Current.Require(source);var identity=snapshot.Identities[i];string raw=rawLines[master.SourceLine-1].TrimEnd('\r');
 Check(raw.Split('\t').SequenceEqual(master.Cells)&&Hash(encoding.GetBytes(raw))==identity.RowSha256&&master.MaxLevel==1&&master.SourceLine==identity.SourceLine&&master.LevelScript==identity.LevelScript,"all_original_master_cells");
 var expected=new BasicAttackSourceRow(source,1,0,100,ranges[i],17,missiles[i],6,1,"damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100");var actual=Row(source,source,1);
 Check(actual==expected&&actual==ConfiguredOrdinaryL1Parameters.Create(source,1),"all_existing_row_fields");byte[] actualBytes=JsonSerializer.SerializeToUtf8Bytes(actual);Check(actualBytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(expected)),"existing_serialized_bytes");
 results.Add(new{sourceSkillId=source,level=1,rowSha256=Hash(actualBytes),row=actual,master.SourceLine,master.RawRowSha256});
 foreach(int level in new[]{int.MinValue,-1,0,2,7,int.MaxValue}){ExactReject(()=>Row(source,source,level),errors[i]);Reject(()=>ConfiguredOrdinaryL1Parameters.Create(source,level),"binding_level_gate");}
 foreach(int wrong in new[]{int.MinValue,0,4,5,7,8,41,46,177,int.MaxValue}.Concat(ids.Where(x=>x!=source)))ExactReject(()=>Row(source,wrong,1),errors[i]);
}
foreach(int source in new[]{int.MinValue,0,4,5,7,8,41,46,177,int.MaxValue})Reject(()=>ConfiguredOrdinaryL1Parameters.Create(source,1),"binding_source_gate");
for(int i=0;i<records.Count;i++)
{
 int at=i;Reject(()=>SourceOrdinaryL1Snapshot.Compile(records.Where((_,n)=>n!=at).ToArray()),"missing_record");
 Reject(()=>SourceOrdinaryL1Snapshot.Compile(records.Concat(new[]{records[at]}).ToArray()),"duplicate_record");
 Reject(()=>SourceOrdinaryL1Snapshot.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index+1,v.Value):v).ToArray()),"wrong_index");
 Reject(()=>SourceOrdinaryL1Snapshot.Compile(records.Select((v,n)=>n==at?("UNKNOWN",v.Index,v.Value):v).ToArray()),"unknown_category");
}
foreach(string invalid in new[]{"missle_damage_interval,0","missle_damage_interval,-01","missle_damage_interval,2147483648"})Reject(()=>SourceOrdinaryL1Snapshot.Compile(new[]{(records[0].Category,1,invalid),records[1]}),"interval_evidence_identity");
foreach(string invalid in new[]{records[1].Value+",0",records[1].Value.Replace("damage_life","state_fetter"),records[1].Value.Replace(",100",",0100")})Reject(()=>SourceOrdinaryL1Snapshot.Compile(new[]{records[0],(records[1].Category,1,invalid)}),"vector_shape");
var altered=records.ToArray();altered[1]=(records[1].Category,1,records[1].Value.Replace(",100,0,0,0,0,0,100,100",",101,0,0,0,0,0,100,100"));Check(SourceOrdinaryL1Snapshot.Compile(altered).X==101,"compiler_consumes_record_not_literal");
var columns=SourceSkillConfiguration.Current.Columns.ToArray();var cells=SourceSkillConfiguration.Current.Require(1).Cells.ToArray();
foreach(int index in new[]{10,39,41,25,26,45})
{
 foreach(string invalid in new[]{"","00","+1","-1"," 1","2147483648","1.0"}){var copy=cells.ToArray();copy[index]=invalid;Reject(()=>SourceOrdinaryTableParameters.Compile(columns,copy),"table_canonical_domain");}
 var wrongColumn=columns.ToArray();wrongColumn[index]="UNKNOWN";Reject(()=>SourceOrdinaryTableParameters.Compile(wrongColumn,cells),"table_column_identity");
}
Reject(()=>SourceOrdinaryTableParameters.Compile(columns[..^1],cells),"table_columns_count");Reject(()=>SourceOrdinaryTableParameters.Compile(columns,cells[..^1]),"table_cells_count");
var changed=cells.ToArray();changed[39]="133";Check(SourceOrdinaryTableParameters.Compile(columns,changed).UseRange==133,"compiler_consumes_master_not_literal");
foreach(var invalid in new[]{Array.Empty<byte>(),new byte[8193],bytes[..^1],bytes.Concat(new byte[]{32}).ToArray(),bytes.Select((b,i)=>i==20?(byte)(b^1):b).ToArray()})Reject(()=>SourceOrdinaryL1Snapshot.Parse(invalid),"unsealed_snapshot");
var copied=bytes.ToArray();var retained=SourceOrdinaryL1Snapshot.Parse(copied);Array.Fill(copied,(byte)0);Check(retained.Damage.X==100&&retained.Identities.Select(x=>x.SkillId).SequenceEqual(ids),"private_snapshot");
Console.WriteLine(JsonSerializer.Serialize(new{status="ORDINARY_FOUR_EXISTING_L1_ROWS_CONFIGURATION_INTEGRITY_PASS",originalUniqueScriptCount=1,originalRecordComparisons=records.Count,originalMasterCellComparisons=4*61,completeRowFieldEquality=true,rows=results,embeddedResourceSha256=SourceOrdinaryL1Snapshot.Sha256,rejectedCases=rejects,newRuntimeCostRows=0,newAdmittedLevels=0,gameplayExecuted=false,rngExecuted=false,originalOrLuaExecuted=false,hostEntryPointExecuted=false}));
static BasicAttackSourceRow Row(int provider,int source,int level)=>provider switch{1=>BasicAttackSource.Row(source,level),2=>OrdinaryGloveRootCombatArithmetic.Row(source,level),3=>OrdinaryBladeRootCombatArithmetic.Row(source,level),6=>OrdinaryStaffRootCombatArithmetic.Row(source,level),_=>throw new InvalidDataException("test_provider")};
void ExactReject(Action action,string reason){bool rejected=false;try{action();}catch(NotSupportedException e){rejected=e.Message==reason;}Check(rejected,"old_provider_error");rejects++;}
void Reject(Action action,string name){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,name);rejects++;}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
static void CheckPin(byte[] b,JsonElement p){Check(b.Length==p.GetProperty("bytes").GetInt32()&&Hash(b)==p.GetProperty("sha256").GetString(),"source_sha256");Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {b.Length}\0").Concat(b).ToArray())).ToLowerInvariant()==p.GetProperty("gitBlob").GetString(),"source_git_blob");}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
