using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
if(args.Length!=1||!Path.IsPathFullyQualified(args[0]))throw new ArgumentException("absolute pinned source-audit spec");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
var input=JsonSerializer.Deserialize<SourcePopulationAuditInput>(File.ReadAllBytes(args[0]),json)!;
if(input.MapOverlays.Length!=0)throw new ArgumentException("this whole-catalog fixture requires the independently closed no-overlay source set");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] pakBytes=File.ReadAllBytes(input.MapsPath);if(Hash(pakBytes)!=input.MapsPackageSha256)throw new Exception("pak_pin");var pak=new Recovered_KapkArchive(pakBytes);
var loose=input.LooseFiles.Select(x=>{byte[] b=File.ReadAllBytes(x.Path);if(x.Gzip||Hash(b)!=x.Sha256)throw new Exception("base_pin");return new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),b,"pinned/"+x.Sha256);}).ToList();
Recovered_GsFileSource Source(string? path=null,byte[]? bytes=null){var files=new List<Recovered_LooseMemoryFile>(loose);if(path is not null)files.Add(new(gbk.GetBytes(path),bytes!,"synthetic-negative-only"));return new([new Recovered_PakMount(3,"pinned/maps_s.pak",pak)],files);}
var source=Source();var population=SourcePopulationCatalog.Load(input.PopulationCatalog);int checks=0,unchanged=0,restored=0,stillRejected=0;long restoredFixed=0,restoredRegions=0;
var failures=new List<object>();
void Assert(bool b,string label){if(!b)throw new Exception(label);checks++;}
void Reject(Action action,string prefix){try{action();}catch(Exception e)when(e is New_GsCatalogException or InvalidDataException or Jianxia2.Shared.SourceSpawnDescriptorException){Assert(e.Message.StartsWith(prefix,StringComparison.Ordinal),"wrong_error:"+e.Message);return;}throw new Exception("accepted:"+prefix);}
string Fingerprint(New_GsSpawnCatalog c)=>Hash(JsonSerializer.SerializeToUtf8Bytes(new{c.MapId,c.MapStem,c.MapListLine,c.RegionRect,c.Sources,c.TemplateHeaders,templates=c.TemplateRows.Select(x=>new{x.PhysicalLine,x.RawRowSha256,x.NativeLookupHash}),c.DatHeaderWords,c.Sorts,c.DynamicRecords,c.Regions,c.Diagnostics,c.ReadCompatibilityProfile},json));
foreach(int id in population.SourceMapIds)
{
 New_GsSpawnCatalog? strict=null;string? error=null;try{strict=New_GsSpawnCatalogReader.Read(source,id,input.SourceRevisionSha1);}catch(New_GsCatalogException e){error=e.Message;}
 if(strict is not null){var compatible=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,input.SourceRevisionSha1);Assert(compatible.ReadCompatibilityProfile is null,"present_field_marker");Assert(Fingerprint(strict)==Fingerprint(compatible),"regular_read_changed");population.RequireMap(id).RequireOriginalCatalog(compatible);unchanged++;continue;}
 if(error!="ini_missing:Main/NpcSorts"){Reject(()=>New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,input.SourceRevisionSha1),error!);stillRejected++;failures.Add(new{id,error});continue;}
 var restoredCatalog=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,input.SourceRevisionSha1);
 Assert(restoredCatalog.ReadCompatibilityProfile==New_GsSpawnCatalogReader.MissingNpcSortsZeroProfile,"missing_marker");Assert(restoredCatalog.Sorts.Count==0&&restoredCatalog.DynamicRecords.Count==0,"missing_dynamic_not_zero");
 Assert(restoredCatalog.Diagnostics.Any(x=>x.Code=="native_missing_npcsorts_default_zero"),"missing_diagnostic");
 Reject(()=>population.RequireMap(id).RequireOriginalCatalog(restoredCatalog),"source_population_reader_compatibility_requires_identity");
 restoredFixed+=restoredCatalog.Regions.Sum(r=>r.FixedNpcs.Count);restoredRegions+=restoredCatalog.Regions.Count(r=>r.Source is not null);restored++;
}
Assert(unchanged==585&&restored==35&&stillRejected==4,"fixture_coverage");Assert(restoredFixed==0,"actual_restored_fixed_records");
// Real GS100 source plus in-memory synthetic INI mutations. Never modify the original package/file.
var known=New_GsSpawnCatalogReader.Read(source,100,input.SourceRevisionSha1);string iniPath="\\maps\\"+known.MapStem+".ini";
var marked=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(Source(iniPath,Encoding.ASCII.GetBytes("[Main]\nMapLTRegionIndex=1,1\n")),100,input.SourceRevisionSha1);
Assert(marked.ReadCompatibilityProfile is not null&&marked.Regions.Sum(r=>r.FixedNpcs.Count)==38,"fixed_region_scan_not_skipped");
// Deliberately null trailing arguments prove marker rejection occurs before legacy planning consumes any other inputs.
Reject(()=>SourceWorldPlanner.Compile(marked,null!,null!,null!,null!,null!),"source_world_reader_compatibility_requires_identity");
Reject(()=>SourceWorldPlanner.CompileDynamicPartV2(marked,null!,null!,null!,null!,null!,null,null),"source_world_reader_compatibility_requires_identity");
Reject(()=>SourceFixedPopulationPlan.Compile(null!,marked,null!,null!,null!,null!,null!,null!,0),"fixed_population_reader_compatibility_requires_identity");
Reject(()=>population.RequireMap(100).RequireOriginalCatalog(marked),"source_population_reader_compatibility_requires_identity");
foreach(var test in new[]{("[Main]\nNpcSorts=\n","integer_out_of_range"),("[Main]\nNpcSorts=abc\n","integer_out_of_range"),("[Main]\nNpcSorts=-1\n","integer_out_of_range"),("[Main]\nNpcSorts=10001\n","integer_out_of_range"),("[Main]\nNpcSorts=0\nNpcSorts=1\n","ini_duplicate_key"),("[Main]\n[Main]\n","ini_duplicate_section"),("[MAIN]\nNpcSorts=0\n","ini_missing:Main/NpcSorts")})
{
 var mutated=Source(iniPath,Encoding.ASCII.GetBytes(test.Item1));
 Reject(()=>New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(mutated,100,input.SourceRevisionSha1),test.Item2);
}
Reject(()=>New_GsSpawnCatalogReader.Read(Source(iniPath,Encoding.ASCII.GetBytes("[Main]\n")),100,input.SourceRevisionSha1),"ini_missing:Main/NpcSorts");
Console.WriteLine(JsonSerializer.Serialize(new{checks,unchanged,restored,stillRejected,restoredFixed,restoredRegions,remainingErrors=failures,syntheticGs100IndependentFixedRecords=38,legacyDefaultChanged=false,runtimeEnabled=false,originalBinaryExecuted=false},json));
