using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Shared;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
if(args.Length!=5||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("absolute audit spec, GS100 launch, preparation envelope, navigation, new output directory");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
var input=JsonSerializer.Deserialize<SourcePopulationAuditInput>(File.ReadAllBytes(args[0]),json)!;
if(input.MapOverlays.Length!=0)throw new ArgumentException("this whole-catalog fixture requires the independently closed no-overlay source set");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] pakBytes=File.ReadAllBytes(input.MapsPath);if(Hash(pakBytes)!=input.MapsPackageSha256)throw new Exception("pak_pin");var pak=new Recovered_KapkArchive(pakBytes);
var loose=input.LooseFiles.Select(x=>{byte[] b=File.ReadAllBytes(x.Path);if(x.Gzip||Hash(b)!=x.Sha256)throw new Exception("base_pin");return new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),b,"pinned/"+x.Sha256);}).ToList();
Recovered_GsFileSource Source(string? path=null,byte[]? bytes=null){var files=new List<Recovered_LooseMemoryFile>(loose);if(path is not null)files.Add(new(gbk.GetBytes(path),bytes!,"synthetic-negative-only"));return new([new Recovered_PakMount(3,"pinned/maps_s.pak",pak)],files);}
var source=Source();var population=SourcePopulationCatalog.Load(input.PopulationCatalog);int checks=0,unchanged=0,restored=0,stillRejected=0;long restoredFixed=0,restoredRegions=0;
var failures=new List<object>();var markedCatalogs=new List<New_GsSpawnCatalog>();
void Assert(bool b,string label){if(!b)throw new Exception(label);checks++;}
void Reject(Action action,string prefix){try{action();}catch(Exception e)when(e is New_GsCatalogException or InvalidDataException or Jianxia2.Shared.SourceSpawnDescriptorException){Assert(e.Message.StartsWith(prefix,StringComparison.Ordinal),"wrong_error:"+e.Message);return;}throw new Exception("accepted:"+prefix);}
string Fingerprint(New_GsSpawnCatalog c)=>Hash(JsonSerializer.SerializeToUtf8Bytes(new{c.MapId,c.MapStem,c.MapListLine,c.RegionRect,c.Sources,c.TemplateHeaders,templates=c.TemplateRows.Select(x=>new{x.PhysicalLine,x.RawRowSha256,x.NativeLookupHash}),c.DatHeaderWords,c.Sorts,c.DynamicRecords,c.Regions,c.Diagnostics,c.ReadCompatibilityProfile},json));
foreach(int id in population.SourceMapIds)
{
 New_GsSpawnCatalog? strict=null;string? error=null;try{strict=New_GsSpawnCatalogReader.Read(source,id,input.SourceRevisionSha1);}catch(New_GsCatalogException e){error=e.Message;}
 if(strict is not null){var compatible=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,input.SourceRevisionSha1);Assert(compatible.ReadCompatibilityProfile is null,"present_field_marker");Assert(Fingerprint(strict)==Fingerprint(compatible),"regular_read_changed");population.RequireMap(id).RequireOriginalCatalog(compatible);unchanged++;continue;}
 if(error!="ini_missing:Main/NpcSorts"){Reject(()=>New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,input.SourceRevisionSha1),error!);stillRejected++;failures.Add(new{id,error});continue;}
 var restoredCatalog=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,input.SourceRevisionSha1);markedCatalogs.Add(restoredCatalog);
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

SourceSpawnMapIdentity MapOf(New_GsSpawnCatalog c,string? profile,Recovered_GsFileSource? actualSource=null)
{
 var files=c.Sources.Select(f=>{if(!(actualSource??source).TryRead(gbk.GetBytes(f.VirtualPath),out var read))throw new Exception("source_missing");return SourceSpawnFileDigest.Capture(f.VirtualPath,read!.Bytes,f.ContentSha256);})
   .Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pakBytes,input.MapsPackageSha256));
 return new(c.RevisionLabel,c.MapId,c.MapStem,files,profile);
}
const string mode=SourceSpawnMapIdentity.MissingNpcSortsZeroProfile;
Assert(mode==New_GsSpawnCatalogReader.MissingNpcSortsZeroProfile,"profile_constants");
var identities=new List<object>();
foreach(var c in markedCatalogs)
{
 var legacy=MapOf(c,null);var compatible=MapOf(c,mode);
 Assert(legacy.IdentitySha256!=compatible.IdentitySha256,"new_domain_required");
 Assert(compatible.IdentitySha256==MapOf(c,mode).IdentitySha256,"deterministic_mode_identity");
 SourceWorldPlanner.RequireReaderCompatibility(c,compatible,mode,true);Assert(true,"explicit_guard_accepted");
 Reject(()=>SourceWorldPlanner.RequireReaderCompatibility(c,compatible,null,true),"source_world_reader_compatibility_requires_identity");
 Reject(()=>SourceWorldPlanner.RequireReaderCompatibility(c,legacy,mode,true),"source_world_reader_compatibility_identity");
 Reject(()=>SourceWorldPlanner.RequireReaderCompatibility(c,compatible,mode,false),"source_world_reader_compatibility_mode");
 Reject(()=>SourceWorldPlanner.RequireReaderCompatibility(c,compatible,"unknown",true),"source_world_reader_compatibility_mode");
 Reject(()=>SourceWorldPlanner.Compile(c,compatible,null!,null!,null!,null!),"source_world_reader_compatibility_requires_identity");
 Reject(()=>SourceWorldPlanner.CompileDynamicPartV2(c,compatible,null!,null!,null!,null!),"source_world_reader_compatibility_requires_identity");
 Reject(()=>SourceFixedPopulationPlan.Compile(null!,c,compatible,null!,null!,null!,null!,null!,0),"fixed_population_reader_compatibility_requires_identity");
 Reject(()=>population.RequireMap(c.MapId).RequireOriginalCatalog(c),"source_population_reader_compatibility_requires_identity");
 identities.Add(new{c.MapId,legacyInventorySha256=legacy.IdentitySha256,compatibleInventorySha256=compatible.IdentitySha256,sourceFiles=compatible.Files.Count});
}
var knownLegacy=MapOf(known,null);SourceWorldPlanner.RequireReaderCompatibility(known,knownLegacy,null,false);
SourceWorldPlanner.RequireReaderCompatibility(known,knownLegacy,mode,true);
Reject(()=>SourceWorldPlanner.RequireReaderCompatibility(known,MapOf(known,mode),mode,true),"source_world_reader_compatibility_identity");
Reject(()=>new SourceSpawnMapIdentity(known.RevisionLabel,known.MapId,known.MapStem,knownLegacy.Files,"invented-profile"),"source_reader_compatibility_profile");
Assert(!JsonSerializer.Serialize(knownLegacy,json).Contains("readCompatibilityProfile"),"null_map_serialization_unchanged");
Assert(JsonSerializer.Serialize(MapOf(known,mode),json).Contains("readCompatibilityProfile"),"nonnull_map_serialization_visible");
// The following complete planning tests use only the already-evidenced GS100 inputs. No projection/model is invented for the 35 maps.
if(Directory.Exists(args[4])||File.Exists(args[4]))throw new ArgumentException("output_exists");Directory.CreateDirectory(args[4]);
byte[] baselineBytes=File.ReadAllBytes(args[1]);var baseline=SourceWorldStartup.Load(args[1],input.MapsPath,args[3]);baseline.Revalidate(input.MapsPath,args[3]);
JsonObject Launch()=>JsonNode.Parse(baselineBytes)!.AsObject();
string Save(string name,JsonObject node){string p=Path.Combine(args[4],name);using var stream=new FileStream(p,FileMode.CreateNew);stream.Write(JsonSerializer.SerializeToUtf8Bytes(node,json));return p;}
var withMode=Launch();withMode["readerCompatibilityMode"]=mode;string modePath=Save("explicit-launch.json",withMode);
var declared=SourceWorldStartup.Load(modePath,input.MapsPath,args[3]);declared.Revalidate(input.MapsPath,args[3]);
Assert(declared.ReaderCompatibilityMode==mode&&declared.Plan.Map.ReadCompatibilityProfile is null,"declared_but_unused_profile");
Assert(declared.Identity==baseline.Identity&&declared.FixedPublicContract?.Identity==baseline.FixedPublicContract?.Identity,"normal_gs100_identity_changed");
void BadLaunch(string name,Action<JsonObject> change,string error){var n=Launch();change(n);var p=Save(name,n);Reject(()=>SourceWorldStartup.Load(p,input.MapsPath,args[3]),error);}
BadLaunch("unknown-mode.json",n=>n["readerCompatibilityMode"]="unknown","source_world_reader_compatibility_mode");
BadLaunch("plan1-mode.json",n=>{n["readerCompatibilityMode"]=mode;n["planVersion"]=1;},"source_world_reader_compatibility_explicit_v2_required");
BadLaunch("implicit-source-mode.json",n=>{n["readerCompatibilityMode"]=mode;n.Remove("inputPinMode");},"source_world_reader_compatibility_explicit_v2_required");
BadLaunch("tampered-inventory.json",n=>{n["readerCompatibilityMode"]=mode;n["sourceInventorySha256"]=new string('0',64);},"source_world_inventory_pin");
// Deliberately mutate only this new test copy, restore it even on an assertion failure.
byte[] originalModeBytes=File.ReadAllBytes(modePath);
try{File.WriteAllBytes(modePath,baselineBytes);Reject(()=>declared.Revalidate(input.MapsPath,args[3]),"source_world_startup_identity_changed");}
finally{File.WriteAllBytes(modePath,originalModeBytes);}
var envelope=JsonNode.Parse(File.ReadAllBytes(args[2]))!.AsObject();envelope["inputs"]!["readerCompatibilityMode"]=mode;
string envelopePath=Save("explicit-prepare.json",envelope),bundle=Path.Combine(args[4],"prepared");
SourceWorldContractPreparation.PrepareBundle(envelopePath,input.MapsPath,args[3],bundle,true);
var prepared=SourceWorldStartup.Load(Path.Combine(bundle,"launch.json"),input.MapsPath,args[3]);prepared.Revalidate(input.MapsPath,args[3]);
Assert(prepared.ReaderCompatibilityMode==mode&&prepared.Plan.Map.ReadCompatibilityProfile is null,"preparation_mode_not_preserved");
Assert(prepared.Identity==baseline.Identity&&prepared.FixedPublicContract?.Identity==baseline.FixedPublicContract?.Identity,"preparation_normal_identity_changed");
Assert(File.ReadAllBytes(Path.Combine(bundle,"public-contract.json")).SequenceEqual(Jianxia2.Shared.WireJson.Encode(baseline.PublicContract)),"public_contract_bytes_changed");

// Explicitly synthetic GS100 fixture: remove exactly the original NpcSorts key, leave all other actual map/model/nav inputs unchanged.
if(!source.TryRead(gbk.GetBytes(iniPath),out var originalIni))throw new Exception("gs100_ini_missing");
string originalIniText=gbk.GetString(originalIni!.Bytes.ToArray());
var keyPattern=new System.Text.RegularExpressions.Regex(@"(?m)^NpcSorts=[^\r\n]*(?:\r?\n|$)");
Assert(keyPattern.Matches(originalIniText).Count==1,"synthetic_remove_one_key");
byte[] syntheticIni=gbk.GetBytes(keyPattern.Replace(originalIniText,""));
string syntheticIniPath=Path.Combine(args[4],"synthetic-gs100-missing-key.ini");
using(var stream=new FileStream(syntheticIniPath,FileMode.CreateNew))stream.Write(syntheticIni);
var syntheticSource=Source(iniPath,syntheticIni);
var syntheticCatalog=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(syntheticSource,100,input.SourceRevisionSha1);
var syntheticMap=MapOf(syntheticCatalog,mode,syntheticSource);var syntheticLegacyMap=MapOf(syntheticCatalog,null,syntheticSource);
Assert(syntheticCatalog.ReadCompatibilityProfile==mode,"synthetic_actual_default_marker");
Assert(syntheticMap.IdentitySha256!=syntheticLegacyMap.IdentitySha256,"synthetic_new_domain");
Reject(()=>population.RequireMap(100).RequireOriginalCatalog(syntheticCatalog),"source_population_reader_compatibility_requires_identity");
var syntheticEnvelope=JsonNode.Parse(File.ReadAllBytes(args[2]))!.AsObject();var syntheticInputs=syntheticEnvelope["inputs"]!.AsObject();
syntheticInputs["readerCompatibilityMode"]=mode;syntheticInputs["sourceInventorySha256"]=syntheticMap.IdentitySha256;
syntheticInputs["mapSourceOverlays"]=new JsonArray(new JsonObject{["virtualPath"]=iniPath,["path"]=syntheticIniPath,["gzip"]=false,["sha256"]=Hash(syntheticIni)});
string syntheticEnvelopePath=Save("synthetic-prepare.json",syntheticEnvelope),syntheticBundle=Path.Combine(args[4],"synthetic-prepared");
SourceWorldContractPreparation.PrepareBundle(syntheticEnvelopePath,input.MapsPath,args[3],syntheticBundle,true);
string syntheticLaunchPath=Path.Combine(syntheticBundle,"launch.json");
var syntheticStartup=SourceWorldStartup.Load(syntheticLaunchPath,input.MapsPath,args[3]);syntheticStartup.Revalidate(input.MapsPath,args[3]);
Assert(syntheticStartup.Plan.Map.ReadCompatibilityProfile==mode&&syntheticStartup.ReaderCompatibilityMode==mode,"complete_planner_nonnull_marker");
Assert(syntheticStartup.Identity.SourceInventorySha256==syntheticMap.IdentitySha256,"complete_inventory_marker");
Assert(syntheticStartup.Identity!=baseline.Identity&&syntheticStartup.FixedPublicContract?.Identity!=baseline.FixedPublicContract?.Identity,"complete_new_plan_identity");
Assert(syntheticStartup.FixedPopulation!.SourceRecordCount==baseline.FixedPopulation!.SourceRecordCount&&syntheticStartup.FixedPopulation.ReadyCount==baseline.FixedPopulation.ReadyCount,"fixed_scan_and_admission_unchanged");
void BadSynthetic(string name,Action<JsonObject> change,string error){var n=JsonNode.Parse(File.ReadAllBytes(syntheticLaunchPath))!.AsObject();change(n);var p=Save(name,n);Reject(()=>SourceWorldStartup.Load(p,input.MapsPath,args[3]),error);}
BadSynthetic("synthetic-without-mode.json",n=>n.Remove("readerCompatibilityMode"),"ini_missing:Main/NpcSorts");
BadSynthetic("synthetic-dropped-marker-pin.json",n=>n["sourceInventorySha256"]=syntheticLegacyMap.IdentitySha256,"source_world_inventory_pin");
BadSynthetic("synthetic-cross-plan.json",n=>n["expectedPlanSha256"]=baseline.Identity.PlanSha256,"source_world_plan_pin");
BadSynthetic("synthetic-old-plan.json",n=>n["planVersion"]=1,"source_world_reader_compatibility_explicit_v2_required");

Console.WriteLine(JsonSerializer.Serialize(new{checks,unchanged,restored,stillRejected,restoredFixed,restoredRegions,remainingErrors=failures,identities,
 syntheticGs100MissingKeyFullPlannerPassed=true,syntheticIdentity=syntheticStartup.Identity,syntheticFixedIdentity=syntheticStartup.FixedPublicContract?.Identity,
 gs100Identity=prepared.Identity,gs100FixedIdentity=prepared.FixedPublicContract?.Identity,gs100ModeDeclaredButNotApplied=true,
 restoredMapsVisualNavigationNotInvented=true,restoredMapsRuntimeReadyNotComputed=true,legacyDefaultChanged=false,runtimeEnabled=false,originalBinaryExecuted=false},json));
