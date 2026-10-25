using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=1)throw new ArgumentException("Usage: SourceRowFactoryIntegrity <repository-root>");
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
using var catalog=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json")));
var columns=catalog.RootElement.GetProperty("columns").EnumerateArray().Select(x=>x.GetString()!).ToArray();
SourceSkillTableParameters Table(int id)=>SourceSkillTableParameters.Compile(columns,catalog.RootElement.GetProperty("skills").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==id).GetProperty("cells").EnumerateArray().Select(x=>x.GetString()!).ToArray());
int comparisons=0;var hashes=new List<object>();
foreach(int id in new[]{35,36,38,39})
{
    var entry=manifest.RootElement.GetProperty("rows").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==id&&x.GetProperty("level").GetInt32()==1);
    byte[] source=Read(entry.GetProperty("source"));
    for(int level=1;level<=(id==35?7:1);level++)
    {
        var records=SourceSkillLiteralReader.ReadLevel(helper,source,level,id is 35 or 36?7:9);
        var actual=SourceConfiguredSkillRowFactory.Root(id,level,SourceLevelScalarParameters.Compile(records),SourceRootMagicParameters.Compile(records),Table(id));Compare(actual);
    }
}
var child=SourceChildLevelSnapshot.LoadEmbedded();
foreach(int id in new[]{177,178})for(int level=1;level<=7;level++)Compare(SourceConfiguredSkillRowFactory.Child(id,level,child.Require(id,level),Table(id)));
Console.WriteLine(JsonSerializer.Serialize(new{status="SOURCE_ROW_FACTORY_EQUIVALENCE_PASS",completeRows=comparisons,sourceAndSavedRowHashes=hashes,runtimeBaselineArraysRemoved=true,newDeploymentInputs=false,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
void Compare(LuohanSourceRow actual)
{
    var expected=BaselineExistingSourceRows.Row(actual.SkillId,actual.Level);
    if(actual!=expected)throw new InvalidDataException("row_field_equivalence");
    byte[] before=JsonSerializer.SerializeToUtf8Bytes(expected),after=JsonSerializer.SerializeToUtf8Bytes(actual);
    if(!before.SequenceEqual(after))throw new InvalidDataException("saved_row_serialization_equivalence");
    hashes.Add(new{source=actual.SkillId,level=actual.Level,sha256=Convert.ToHexString(SHA256.HashData(after)).ToLowerInvariant()});comparisons++;
}
