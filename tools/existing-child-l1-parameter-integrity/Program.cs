using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: ExistingChildL1ParameterIntegrity <repository-root> [canonical-batch02-source-bundle]");
string root=Path.GetFullPath(args[0]);
string bundlePath=args.Length==2?args[1]:Path.Combine(root,"config/skill-configuration/literal-sources.batch-02.v1.json");
if(!File.Exists(bundlePath)&&File.Exists(bundlePath+".gz"))bundlePath+=".gz";
using var input=File.OpenRead(bundlePath);using Stream bundleStream=bundlePath.EndsWith(".gz",StringComparison.Ordinal)?new GZipStream(input,CompressionMode.Decompress):input;
using var bundle=JsonDocument.Parse(bundleStream);
using var embedded=typeof(SourceExistingChildL1Snapshot).Assembly.GetManifestResourceStream(SourceExistingChildL1Snapshot.ResourceName)!;
using var memory=new MemoryStream();embedded.CopyTo(memory);byte[] bytes=memory.ToArray();
using var data=JsonDocument.Parse(bytes);var snapshot=SourceExistingChildL1Snapshot.LoadEmbedded();
byte[] ReadPin(JsonElement pin){var result=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",pin.GetProperty("localPath").GetString()!));CheckPin(result,pin);return result;}
byte[] helper=ReadPin(data.RootElement.GetProperty("helper")),table=ReadPin(data.RootElement.GetProperty("table"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var tableLines=Encoding.GetEncoding("GB18030").GetString(table).Split('\n');
var sourceHashes=new List<object>();var rowHashes=new List<object>();int comparisons=0,rejects=0;
foreach(var source in data.RootElement.GetProperty("rows").EnumerateArray())
{
    int id=source.GetProperty("sourceSkillId").GetInt32(),max=source.GetProperty("maxLevel").GetInt32();
    var master=SourceSkillConfiguration.Current.Require(id);var pin=source.GetProperty("script");
    var original=bundle.RootElement.GetProperty("scripts").EnumerateArray().Single(x=>x.GetProperty("upstreamPath").GetString()==pin.GetProperty("upstreamPath").GetString());
    byte[] script=Convert.FromBase64String(original.GetProperty("base64").GetString()!);CheckPin(script,pin);
    string raw=tableLines[master.SourceLine-1].TrimEnd('\r');
    Check(raw.Split('\t').SequenceEqual(master.Cells),"original_master_cells");
    Check(Convert.ToHexString(SHA256.HashData(Encoding.GetEncoding("GB18030").GetBytes(raw))).ToLowerInvariant()==master.RawRowSha256,"original_master_row_hash");
    Check(master.MaxLevel==max&&master.LevelScript==source.GetProperty("levelScript").GetString(),"original_master_identity");
    var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,max);
    var declared=source.GetProperty("levels")[0].GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
    Check(records.SequenceEqual(declared),"original_literal_records");comparisons+=records.Count;
    var actual=ConfiguredExistingChildL1Parameters.Create(id,1);var expected=Legacy(id);
    Check(actual==expected,"existing_row_fields");
    byte[] oldRow=JsonSerializer.SerializeToUtf8Bytes(expected),newRow=JsonSerializer.SerializeToUtf8Bytes(actual);
    Check(oldRow.SequenceEqual(newRow),"existing_saved_row_bytes");
    rowHashes.Add(new{sourceSkillId=id,level=1,sha256=Convert.ToHexString(SHA256.HashData(newRow)).ToLowerInvariant()});
    sourceHashes.Add(new{sourceSkillId=id,gitBlob=pin.GetProperty("gitBlob").GetString(),sha256=pin.GetProperty("sha256").GetString(),bytes=script.Length});
    Reject(()=>SourceChildStageParameters.Compile(id,records.Skip(1).ToArray()),"missing_scalar");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Concat(new[]{("SKILL_MAGIC_IMME_ATTRIB",1,"damage_life,0,0,0,0,0,0,0,0,0,0,0,0,0,100,100")}).ToArray()),"extra_magic");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Concat(new[]{("SKILL_LEVEL_COST_ATTRIB",1,"cost_mana_point,0")}).ToArray()),"unexpected_cost");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Select((r,i)=>i==0?(r.Category,2,r.Value):r).ToArray()),"scalar_index");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Select((r,i)=>i==0?(r.Category,r.Index,r.Value.Split(',')[0]+",00"):r).ToArray()),"noncanonical_scalar");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Select(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"?(r.Category,r.Index,r.Value.Replace("damage_life","damage_unknown")):r).ToArray()),"wrong_damage");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Select(r=>r.Category=="SKILL_MAGIC_STATE_ATTRIB"?(r.Category,r.Index,r.Value+",0"):r).ToArray()),"bad_vector_length");
    Reject(()=>SourceChildStageParameters.Compile(id,records.Select(r=>r.Category=="SKILL_LEVEL_BASE_ATTRIB"?("UNKNOWN",r.Index,r.Value):r).ToArray()),"unknown_category");
}
foreach(int id in new[]{179,180,182,184,185})foreach(int level in new[]{int.MinValue,-1,0,2,7,9,int.MaxValue})
    Reject(()=>ConfiguredExistingChildL1Parameters.Create(id,level),"non_l1_not_admitted");
foreach(int id in new[]{0,35,177,178,181,183,186,30023,int.MaxValue})
    Reject(()=>ConfiguredExistingChildL1Parameters.Create(id,1),"other_source_not_admitted");
foreach(var invalid in new[]{Array.Empty<byte>(),new byte[16385],bytes[..^1],bytes.Concat(new byte[]{32}).ToArray(),bytes.Select((b,i)=>i==20?(byte)(b^1):b).ToArray()})
    Reject(()=>SourceExistingChildL1Snapshot.Parse(invalid),"unsealed_snapshot");
var detached=bytes.ToArray();var retained=SourceExistingChildL1Snapshot.Parse(detached);Array.Fill(detached,(byte)0);Check(retained.Require(179,1).Magic.Damage.X==75,"snapshot_detached_from_input");
// The shared compiler's prior two-source domain still yields exactly its old rows.
var old=SourceChildLevelSnapshot.LoadEmbedded();int oldRows=0;int[] x=[95,100,105,110,135,145,155],p=[0,0,8,9,10,12,15],f=[0,0,10,12,15,17,20];
foreach(int id in new[]{177,178})for(int level=1;level<=7;level++)
{
    var value=old.Require(id,level);int i=level-1;
    Check(value.SubProbability==(id==177?p[i]:0)&&value.SubFactor==(id==177?f[i]:0)&&value.PersistRaw==2&&
        value.Magic.Damage.X==x[i]+(id==178?50:0)&&value.Magic.Damage.PB==(id==178?0:20)&&value.Magic.Damage.PX==100&&
        value.Magic.State.Z==(id==178?0:1)&&value.Magic.State.PX==(id==178?100:25),"prior_child_rows_unchanged");oldRows++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="EXISTING_CHILD_L1_CONFIGURATION_INTEGRITY_PASS",sourceIds=5,existingRows=5,originalRecordComparisons=comparisons,priorChildRowsUnchanged=oldRows,rejectedCases=rejects,embeddedResourceSha256=SourceExistingChildL1Snapshot.Sha256,sourceHashes,rowHashes,existingSerializationByteIdentical=true,newRuntimeCostRows=0,newAdmittedLevels=0,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false,originalOrLuaExecuted=false}));
void Reject(Action action,string name){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,name);rejects++;}
static void CheckPin(byte[] bytes,JsonElement pin)
{
    Check(bytes.Length==pin.GetProperty("bytes").GetInt32()&&Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==pin.GetProperty("sha256").GetString(),"original_source_sha256");
    Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {bytes.Length}\0").Concat(bytes).ToArray())).ToLowerInvariant()==pin.GetProperty("gitBlob").GetString(),"original_source_git_blob");
}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
static LuohanSourceRow Legacy(int id)
{
    int x=id switch{179=>75,180=>105,182=>80,184=>70,185=>120,_=>throw new InvalidDataException("legacy_fixture_id")};
    bool replacement=id is 180 or 185;int pb=replacement?0:20,z=replacement?0:1,px=replacement?100:id==182?10:id==184?20:25;
    return new(id,1,0,0,0,1,replacement?0:1,96,0,0,x,pb,100,z,px,id==182?1:2,
        $"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{pb},0,100,100",
        $"state_fetter,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,{px}");
}
