using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
if(args.Length!=2)throw new ArgumentException("absolute case file and base source preparation envelope");
if(args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("absolute inputs required");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
var cases=JsonSerializer.Deserialize<Case[]>(File.ReadAllBytes(args[0]),json)!;
var envelope=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(args[1]),json)!;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
int checks=0;var results=new List<object>();
void Assert(bool b,string code){if(!b)throw new Exception(code);checks++;}
void Reject(Action a,string code){try{a();}catch(InvalidDataException e){Assert(e.Message.StartsWith(code,StringComparison.Ordinal),"wrong:"+e.Message);return;}throw new Exception("accepted:"+code);}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
foreach(var c in cases)
{
    if(!Path.IsPathFullyQualified(c.Maps)||!Path.IsPathFullyQualified(c.LoosePath))throw new ArgumentException("absolute case paths required");
    byte[] pak=File.ReadAllBytes(c.Maps);Assert(Hash(pak)==envelope.Inputs.MapsPackageSha256,"pak_pin");
    var loose=envelope.Inputs.LooseFiles.Select(x=>{
        if(x.Gzip)throw new Exception("fixture uses exact uncompressed base source");var b=File.ReadAllBytes(x.Path);Assert(Hash(b)==x.Sha256,"base_pin");return new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),b,"pinned-base/"+x.Sha256);
    }).ToList();
    byte[] ini=File.ReadAllBytes(c.LoosePath);Assert(Hash(ini)==c.LooseSha256,"overlay_pin");loose.Add(new(gbk.GetBytes(c.VirtualPath),ini,"pinned-overlay/"+c.LooseSha256));
    var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"pinned/maps_s.pak",new Recovered_KapkArchive(pak))],loose);
    var catalog=New_GsSpawnCatalogReader.Read(source,c.MapId,envelope.Inputs.SourceRevisionSha1);
    var files=catalog.Sources.Select(s=>{if(!source.TryRead(gbk.GetBytes(s.VirtualPath),out var f))throw new Exception("missing");return SourceSpawnFileDigest.Capture(s.VirtualPath,f!.Bytes,s.ContentSha256);}).Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pak,envelope.Inputs.MapsPackageSha256)).ToArray();
    var map=new SourceSpawnMapIdentity(envelope.Inputs.SourceRevisionSha1,c.MapId,catalog.MapStem,files);
    string prefix="\\maps\\"+catalog.MapStem;
    var excludedIni=c.ExcludeIni.Select(i=>{var s=catalog.Sorts.Single(x=>x.IniIndex==i);return new SourceExcludedIniSort(i,s.IniNameLine,s.Name,"Explicit test-only NEW source selection; not production activation");}).ToArray();
    var excludedDat=c.ExcludeDat.Select(i=>{var d=catalog.DynamicRecords.Single(x=>x.Index==i);return new SourceExcludedDatRecord(i,d.RecordSha256,"Explicit test-only NEW source selection; not production activation");}).ToArray();
    var input=new SourceJoinExclusionConfiguration(1,SourceJoinExclusionPolicy.Profile,c.MapId,map.IdentitySha256,catalog.Sources.Single(x=>x.VirtualPath==prefix+".ini").ContentSha256,catalog.Sources.Single(x=>x.VirtualPath==prefix+"Npc_S.dat").ContentSha256,excludedIni,excludedDat);
    var policy=SourceJoinExclusionPolicy.Compile(input,catalog,map);policy.RequireCatalog(catalog,map);checks++;
    Assert(SourceJoinExclusionPolicy.Compile(input with {ExcludedIni=excludedIni.Reverse().ToArray(),ExcludedDat=excludedDat.Reverse().ToArray()},catalog,map).IdentitySha256==policy.IdentitySha256,"sorted_digest");
    Reject(()=>SourceJoinExclusionPolicy.Compile(input with {SourceInventorySha256=new string('0',64)},catalog,map),"source_join_exclusion_configuration");
    Reject(()=>SourceJoinExclusionPolicy.Compile(input with {IniSourceSha256=new string('0',64)},catalog,map),"source_join_exclusion_source_pin");
    Reject(()=>SourceJoinExclusionPolicy.Compile(input with {DatSourceSha256=new string('0',64)},catalog,map),"source_join_exclusion_source_pin");
    var retained=catalog.Sorts.First(x=>x.NativeJoinedDatIndex is not null&&x.NativeAnchorNumberOperand is not null);
    Reject(()=>SourceJoinExclusionPolicy.Compile(input with {ExcludedIni=excludedIni.Append(new(retained.IniIndex,retained.IniNameLine,retained.Name,"negative resolved sort")).ToArray()},catalog,map),"source_join_exclusion_cannot_exclude_resolved_ini");
    var used=catalog.DynamicRecords.Single(x=>x.Index==retained.NativeJoinedDatIndex);
    Reject(()=>SourceJoinExclusionPolicy.Compile(input with {ExcludedDat=excludedDat.Append(new(used.Index,used.RecordSha256,"negative retained reference")).ToArray()},catalog,map),"source_join_exclusion_cannot_exclude_referenced_dat");
    if(excludedIni.Length>0)Reject(()=>SourceJoinExclusionPolicy.Compile(input with {ExcludedIni=excludedIni.Append(excludedIni[0]).ToArray()},catalog,map),"source_join_exclusion_duplicate_exclusion");
    if(excludedDat.Length>0)Reject(()=>SourceJoinExclusionPolicy.Compile(input with {ExcludedDat=excludedDat.Append(excludedDat[0]).ToArray()},catalog,map),"source_join_exclusion_duplicate_exclusion");
    results.Add(new {c.MapId,sourceInventory=map.IdentitySha256,policy=policy.IdentitySha256,sourceIni=catalog.Sorts.Count,sourceDat=catalog.DynamicRecords.Count,excludedIni=excludedIni.Length,excludedDat=excludedDat.Length,productionEnabled=false});
}
Console.WriteLine(JsonSerializer.Serialize(new {passed=true,checks,results,realCSharpPolicyApi=true,fullDeploymentIntegrationSuiteRun=false,gameRun=false,nativeRootsAllocated=false},json));
sealed record Case(int MapId,string Maps,string LoosePath,string VirtualPath,string LooseSha256,int[] ExcludeIni,int[] ExcludeDat);
