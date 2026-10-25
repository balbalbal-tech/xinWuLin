using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: ChildLevelParameterIntegrity <repository-root> [canonical-batch02-source-bundle]");
string root=Path.GetFullPath(args[0]);
string bundlePath=args.Length==2?args[1]:Path.Combine(root,"config/skill-configuration/literal-sources.batch-02.v1.json");
using var bundle=JsonDocument.Parse(File.ReadAllBytes(bundlePath));
using var embedded=typeof(SourceChildLevelSnapshot).Assembly.GetManifestResourceStream(SourceChildLevelSnapshot.ResourceName)!;
using var memory=new MemoryStream();embedded.CopyTo(memory);byte[] snapshotBytes=memory.ToArray();
var snapshot=SourceChildLevelSnapshot.LoadEmbedded();using var data=JsonDocument.Parse(snapshotBytes);
var helperPin=data.RootElement.GetProperty("helper");byte[] helper=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",helperPin.GetProperty("localPath").GetString()!));CheckPin(helper,helperPin);
int[] childX=[95,100,105,110,135,145,155],p=[0,0,8,9,10,12,15],f=[0,0,10,12,15,17,20];
int comparisons=0,levelRows=0;
foreach(var source in data.RootElement.GetProperty("rows").EnumerateArray())
{
    int id=source.GetProperty("sourceSkillId").GetInt32();var pin=source.GetProperty("script");
    var original=bundle.RootElement.GetProperty("scripts").EnumerateArray().Single(x=>x.GetProperty("upstreamPath").GetString()==pin.GetProperty("upstreamPath").GetString());
    byte[] script=Convert.FromBase64String(original.GetProperty("base64").GetString()!);CheckPin(script,pin);
    byte[] header=Encoding.ASCII.GetBytes($"blob {script.Length}\0");Check(Convert.ToHexString(SHA1.HashData(header.Concat(script).ToArray())).ToLowerInvariant()==pin.GetProperty("gitBlob").GetString(),"original_git_blob");
    foreach(var entry in source.GetProperty("levels").EnumerateArray())
    {
        int level=entry.GetProperty("level").GetInt32();var records=SourceSkillLiteralReader.ReadLevel(helper,script,level,7);
        var declared=entry.GetProperty("records").EnumerateArray().Select(x=>(Category:x.GetProperty("category").GetString()!,Index:x.GetProperty("index").GetInt32(),Value:x.GetProperty("value").GetString()!)).ToArray();
        Check(records.SequenceEqual(declared),"original_record_equivalence");comparisons+=records.Count;
        var value=snapshot.Require(id,level);int i=level-1;
        Check(value.SubProbability==(id==177?p[i]:0)&&value.SubFactor==(id==177?f[i]:0)&&value.PersistRaw==2,"legacy_child_scalar_equivalence");
        Check(value.Magic.Damage.X==childX[i]+(id==178?50:0)&&value.Magic.Damage.PB==(id==178?0:20)&&value.Magic.Damage.PX==100&&value.Magic.State.Z==(id==178?0:1)&&value.Magic.State.PX==(id==178?100:25),"legacy_child_vector_equivalence");
        levelRows++;
    }
}
int rejects=0;
foreach(var invalid in new[]{Array.Empty<byte>(),new byte[32769],snapshotBytes[..^1],snapshotBytes.Concat(new byte[]{32}).ToArray(),snapshotBytes.Select((b,i)=>i==20?(byte)(b^1):b).ToArray()})
{bool rejected=false;try{_=SourceChildLevelSnapshot.Parse(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"unsealed_snapshot");rejects++;}
foreach(var key in new[]{(177,0),(177,8),(178,0),(178,8),(35,1),(179,1)})
{bool rejected=false;try{_=snapshot.Require(key.Item1,key.Item2);}catch(NotSupportedException){rejected=true;}Check(rejected,"unregistered_child_level");rejects++;}
byte[] mutable=snapshotBytes.ToArray();var retained=SourceChildLevelSnapshot.Parse(mutable);Array.Fill(mutable,(byte)0);Check(retained.Require(177,7).SubProbability==15,"private_snapshot");
Console.WriteLine(JsonSerializer.Serialize(new{status="CHILD_LEVEL_SOURCE_SNAPSHOT_INTEGRITY_PASS",sourceIds=2,existingLevelRows=levelRows,originalRecordComparisons=comparisons,rejectedCases=rejects,embeddedResourceSha256=SourceChildLevelSnapshot.Sha256,newRuntimeCostRows=0,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
static void CheckPin(byte[] bytes,JsonElement pin)=>Check(bytes.Length==pin.GetProperty("bytes").GetInt32()&&Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==pin.GetProperty("sha256").GetString(),"original_source_pin");
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
