using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=1)throw new ArgumentException("Usage: DaxumiL1RowConfigurationIntegrity <repository-root>");
string root=Path.GetFullPath(args[0]);
using var embedded=typeof(SourceDaxumiL1Snapshot).Assembly.GetManifestResourceStream(SourceDaxumiL1Snapshot.ResourceName)!;
using var memory=new MemoryStream();embedded.CopyTo(memory);byte[] bytes=memory.ToArray();using var document=JsonDocument.Parse(bytes);var data=document.RootElement;var source=data.GetProperty("row");
byte[] Read(JsonElement pin){byte[] b=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",pin.GetProperty("localPath").GetString()!));CheckPin(b,pin);return b;}
byte[] helper=Read(data.GetProperty("helper")),table=Read(data.GetProperty("table")),script=Read(source.GetProperty("script"));
var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,7);var declared=source.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();Check(records.SequenceEqual(declared),"exact_six_original_records");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding("GB18030");var master=SourceSkillConfiguration.Current.Require(41);string raw=encoding.GetString(table).Split('\n')[master.SourceLine-1].TrimEnd('\r');Check(raw.Split('\t').SequenceEqual(master.Cells),"all_original_master_cells");Check(Hash(encoding.GetBytes(raw))==master.RawRowSha256&&master.SourceLine==41&&master.MaxLevel==7,"original_master_identity");
var expected=new DaxumiSourceRow(41,1,11,96,200,2,"damage_life,0,0,0,0,0,0,0,200,0,0,0,20,0,100,100","damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100");
var actual=DaxumiSource.Row(41,1);Check(actual==expected&&actual==ConfiguredDaxumiL1Parameters.Create(41,1),"all_existing_row_fields");byte[] actualBytes=JsonSerializer.SerializeToUtf8Bytes(actual);Check(actualBytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(expected)),"existing_serialized_bytes");
var snap=SourceDaxumiL1Snapshot.LoadEmbedded();Check(snap.Parameters.Damage.X==200&&snap.Parameters.Damage.PB==20&&snap.Parameters.Amplifier.Z==2&&snap.Parameters.Amplifier.PX==100,"original_vector_endpoints");int rejects=0;
for(int i=0;i<records.Count;i++)
{
 int at=i;Reject(()=>SourceDaxumiL1Parameters.Compile(records.Where((_,n)=>n!=at).ToArray()),"missing_record");
 Reject(()=>SourceDaxumiL1Parameters.Compile(records.Concat(new[]{records[at]}).ToArray()),"duplicate_record");
 Reject(()=>SourceDaxumiL1Parameters.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index+1,v.Value):v).ToArray()),"wrong_index");
 Reject(()=>SourceDaxumiL1Parameters.Compile(records.Select((v,n)=>n==at?("UNKNOWN",v.Index,v.Value):v).ToArray()),"unknown_category");
 if(i<4)foreach(string invalid in new[]{",1",",00",",-1"})Reject(()=>SourceDaxumiL1Parameters.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index,v.Value.Split(',')[0]+invalid):v).ToArray()),"selector_evidence_domain");
 else foreach(string invalid in new[]{records[i].Value+",0",records[i].Value.Replace(records[i].Value.Split(',')[0],"state_fetter"),records[i].Value.Replace(",100",",0100")})Reject(()=>SourceDaxumiL1Parameters.Compile(records.Select((v,n)=>n==at?(v.Category,v.Index,invalid):v).ToArray()),"vector_shape");
}
var changedRecords=records.ToArray();changedRecords[4]=(records[4].Category,1,records[4].Value.Replace(",200,",",201,"));changedRecords[5]=(records[5].Category,2,records[5].Value.Replace(",2,",",3,"));var changedValue=SourceDaxumiL1Parameters.Compile(changedRecords);Check(changedValue.Damage.X==201&&changedValue.Amplifier.Z==3,"compiler_consumes_vectors_not_literals");
foreach(int level in new[]{int.MinValue,-1,0,2,7,8,int.MaxValue}){ExactReject(()=>DaxumiSource.Row(41,level));Reject(()=>ConfiguredDaxumiL1Parameters.Create(41,level),"binding_level_gate");}
foreach(int id in new[]{int.MinValue,-1,0,1,35,38,42,186,187,int.MaxValue}){ExactReject(()=>DaxumiSource.Row(id,1));Reject(()=>ConfiguredDaxumiL1Parameters.Create(id,1),"binding_source_gate");}
var columns=SourceSkillConfiguration.Current.Columns.ToArray();var cells=master.Cells.ToArray();
foreach(int index in new[]{39,41})
{
 foreach(string invalid in new[]{"","00","+1","-1"," 1","2147483648","1.0"}){var copy=cells.ToArray();copy[index]=invalid;Reject(()=>ConfiguredDaxumiL1Parameters.CompileTable(columns,copy),"table_canonical_domain");}
 var wrongColumn=columns.ToArray();wrongColumn[index]="UNKNOWN";Reject(()=>ConfiguredDaxumiL1Parameters.CompileTable(wrongColumn,cells),"table_column_identity");
}
Reject(()=>ConfiguredDaxumiL1Parameters.CompileTable(columns[..^1],cells),"table_columns_count");Reject(()=>ConfiguredDaxumiL1Parameters.CompileTable(columns,cells[..^1]),"table_cells_count");
var changed=cells.ToArray();changed[39]="97";changed[41]="12";Check(ConfiguredDaxumiL1Parameters.CompileTable(columns,changed)==(12,97),"compiler_consumes_master_not_literal");
foreach(var invalid in new[]{Array.Empty<byte>(),new byte[8193],bytes[..^1],bytes.Concat(new byte[]{32}).ToArray(),bytes.Select((b,i)=>i==20?(byte)(b^1):b).ToArray()})Reject(()=>SourceDaxumiL1Snapshot.Parse(invalid),"unsealed_snapshot");
var copied=bytes.ToArray();var retained=SourceDaxumiL1Snapshot.Parse(copied);Array.Fill(copied,(byte)0);Check(retained.Parameters.Damage.X==200&&retained.Parameters.Amplifier.Z==2,"private_snapshot");
Console.WriteLine(JsonSerializer.Serialize(new{status="DAXUMI_EXISTING_L1_ROW_CONFIGURATION_INTEGRITY_PASS",sourceSkillId=41,level=1,originalMaxLevel=7,originalRecordComparisons=records.Count,originalMasterCellComparisons=61,completeRowFieldEquality=true,serializedRowSha256=Hash(actualBytes),embeddedResourceSha256=SourceDaxumiL1Snapshot.Sha256,rejectedCases=rejects,newRuntimeCostRows=0,newAdmittedLevels=0,gameplayExecuted=false,rngExecuted=false,originalOrLuaExecuted=false,hostEntryPointExecuted=false}));
void ExactReject(Action action){bool rejected=false;try{action();}catch(NotSupportedException e){rejected=e.Message=="daxumi_source_outside_41_L1";}Check(rejected,"old_provider_error");rejects++;}
void Reject(Action action,string name){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,name);rejects++;}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
static void CheckPin(byte[] b,JsonElement p){Check(b.Length==p.GetProperty("bytes").GetInt32()&&Hash(b)==p.GetProperty("sha256").GetString(),"source_sha256");Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {b.Length}\0").Concat(b).ToArray())).ToLowerInvariant()==p.GetProperty("gitBlob").GetString(),"source_git_blob");}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
