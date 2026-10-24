using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;

// NEW configuration authoring only. No runtime activation, display mapping or Lua execution.
if(args.Length is not (4 or 5))throw new ArgumentException("usage: source-root maps-package effective-map-catalog output-directory [explicit-loose-overlay-root] (absolute paths)");
if(args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("absolute_paths_required");
string root=args[0],output=args[3];
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};json.Converters.Add(new JsonStringEnumConverter());
string ComputeSha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] Read(string path,int max){var f=new FileInfo(path);if(!f.Exists||f.Length<1||f.Length>max||f.LinkTarget!=null)throw new InvalidDataException("input_regular_file_budget:"+path);return File.ReadAllBytes(path);}
var inputPins=new List<object>();
byte[] Input(string path,int max){byte[] b=Read(path,max);inputPins.Add(new{logicalInput=path.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.Ordinal)?Path.GetRelativePath(root,path).Replace(Path.DirectorySeparatorChar,'/'):Path.GetFileName(path),sha256=ComputeSha(b),bytes=b.Length});return b;}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string[] paths=["maps/map_list.ini","settings/npcs.txt","settings/npc/npc_replace_name_old.txt","settings/npc/npc_replace_name_new.txt"];
var inputs=paths.ToDictionary(p=>p,p=>Input(Path.Combine(root,p),16*1024*1024));
byte[] package=Input(args[1],32*1024*1024),inventoryBytes=Input(args[2],16*1024*1024);
var pak=new Recovered_KapkArchive(package);
var loose=paths.Select(p=>new Recovered_LooseMemoryFile(gbk.GetBytes("\\"+p.Replace('/','\\')),inputs[p],"sha256:"+ComputeSha(inputs[p]))).ToList();
using var inventory=JsonDocument.Parse(inventoryBytes);
var inventoryMaps=inventory.RootElement.GetProperty("maps").EnumerateArray().ToDictionary(m=>m.GetProperty("mapId").GetInt32(),m=>m.Clone());
if(args.Length==5)
{
 var seen=new Dictionary<string,string>(StringComparer.Ordinal);
 foreach(var map in inventoryMaps.Values)foreach(var property in map.GetProperty("sources").EnumerateObject())
 {
  var witness=property.Value;if(witness.ValueKind==JsonValueKind.Null||witness.GetProperty("origin").GetString()!="loose")continue;
  string path=witness.GetProperty("path").GetString()!,expected=witness.GetProperty("sha256").GetString()!;
  if(!path.StartsWith("maps/",StringComparison.Ordinal)||path.Split('/').Any(p=>p is "" or "." or "..")||path.Contains('\\')||path.Contains(':'))throw new InvalidDataException("loose_overlay_path");
  if(seen.TryGetValue(path,out var prior)){if(prior!=expected)throw new InvalidDataException("loose_overlay_conflicting_pin");continue;}seen.Add(path,expected);
  byte[] data=Read(Path.Combine(args[4],path),16*1024*1024);string sha=ComputeSha(data);
  using var blob=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);blob.AppendData(Encoding.ASCII.GetBytes("blob "+data.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\0"));blob.AppendData(data);
  if(sha!=expected||data.Length!=witness.GetProperty("bytes").GetInt32()||Convert.ToHexString(blob.GetHashAndReset()).ToLowerInvariant()!=witness.GetProperty("blob").GetString())throw new InvalidDataException("loose_overlay_source_pin");
  inputPins.Add(new{logicalInput=path,sha256=sha,bytes=data.Length});loose.Add(new(gbk.GetBytes("\\"+path.Replace('/','\\')),data,"sha256:"+sha));
 }
}
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"sha256:"+ComputeSha(package),pak)],loose);

var mapList=New_GsSpawnCatalogParser.Ini(inputs[paths[0]])["List"];
var ids=mapList.Keys.Where(k=>int.TryParse(k,out _)).Select(int.Parse).Order().ToArray();
if(ids.Length!=inventoryMaps.Count||ids.Distinct().Count()!=ids.Length||ids.Any(id=>!inventoryMaps.ContainsKey(id)))throw new InvalidDataException("map_inventory_set_mismatch");
var parser=new New_GsSpawnCatalogParser(inputs[paths[1]],inputs[paths[2]].AsSpan().SequenceEqual(inputs[paths[3]]));
string tableSha=ComputeSha(inputs[paths[1]]),revision=New_GsSpawnCatalogReader.EvidenceRevision;
string TemplateKey(New_GsTemplateRow row)=>$"npcs:{tableSha}:{row.PhysicalLine}:{row.RawRowSha256}";
object Reference(New_GsTemplateReference t)=>new{t.RawKey,t.RawKeyHash,t.Resolution,candidateTemplateKeys=t.Candidates.Select(TemplateKey).ToArray(),selectedTemplateKey=t.UniqueRow is{} row?TemplateKey(row):null};
Directory.CreateDirectory(output);var files=new List<object>();
void Write(string name,object value){byte[] b=JsonSerializer.SerializeToUtf8Bytes(value,json);File.WriteAllBytes(Path.Combine(output,name),b);files.Add(new{path=name,sha256=ComputeSha(b),bytes=b.Length});}
foreach(var chunk in parser.Rows.Chunk(128).Select((rows,index)=>(rows,index)))Write($"templates-{chunk.index:D3}.json",new{schemaVersion=1,kind="NEW-source-monster-template-authoring",sourceRevisionSha1=revision,sourceTableSha256=tableSha,headers=parser.Headers,templates=chunk.rows.Select(row=>new{templateKey=TemplateKey(row),row.PhysicalLine,row.RawRowSha256,rawTemplateName=row.TemplateKey,rawNameGbkHex=Convert.ToHexString(gbk.GetBytes(row.TemplateKey)).ToLowerInvariant(),row.NativeLookupHash,row.SourceHp,row.SourceRespawnFrames,row.SourceInitialLevel,sourceCells=row.Cells,clientModel=(string?)null,runtimeEnabled=false,blockedReasons=new[]{"runtime_template_contract_not_bound","display_mapping_unknown"}})});
var coverage=new List<object>();var maps=new List<object>();int parsed=0,blocked=0,dynamicRecords=0,anchors=0,fixedRecords=0;
foreach(int id in ids)
{
 var inv=inventoryMaps[id];string stem=mapList[id.ToString()].Value;
 if(inv.GetProperty("stem").GetString()!=stem)throw new InvalidDataException("map_inventory_stem_mismatch");
 try
 {
  var c=New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,id,revision);
  var dynamicSource=c.Sources.SingleOrDefault(s=>s.VirtualPath.EndsWith("Npc_S.dat",StringComparison.Ordinal));
  var dynamic=c.DynamicRecords.Select(d=>new{originKey=$"gs:{id}:{ComputeSha(gbk.GetBytes(dynamicSource!.VirtualPath))}:{dynamicSource.ContentSha256}:{d.FileOffset}:{d.Index}",sourceVirtualPath=dynamicSource!.VirtualPath,sourceSha256=dynamicSource.ContentSha256,d.Index,d.FileOffset,d.RecordSha256,d.DisplayName,template=Reference(d.Template),d.Raw64,d.Raw65,d.Raw66,d.Script,d.ScriptRawHex,d.ScriptKnowledge,nativeCandidateAnchors=d.CandidateAnchors,coordinateSpace="GS-native-source-integer",runtimeEnabled=false}).ToArray();
  var regions=c.Regions.Where(r=>r.FixedNpcs.Count>0).Select(r=>new{r.X,r.Y,r.VirtualPath,r.Source,r.DirectoryWords,r.NpcHeaderWords,fixedNpcs=r.FixedNpcs.Select(n=>new{originKey=$"gs:{id}:{ComputeSha(gbk.GetBytes(r.VirtualPath))}:{r.Source!.ContentSha256}:{n.FileOffset}:{n.Index}",sourceVirtualPath=r.VirtualPath,sourceSha256=r.Source!.ContentSha256,n.Index,n.FileOffset,n.RecordSha256,n.DisplayName,template=Reference(n.Template),nativeX=n.X,nativeY=n.Y,n.Raw72,n.Raw74,n.Raw76,n.Script,n.ScriptRawHex,n.ScriptKnowledge,coordinateSpace="GS-native-source-integer",runtimeEnabled=false}).ToArray()}).ToArray();
  var omittedRegionPaths=c.Regions.Where(r=>r.FixedNpcs.Count==0).Select(r=>r.VirtualPath).ToHashSet(StringComparer.Ordinal);
  int dc=c.DynamicRecords.Count,ac=c.DynamicRecords.Sum(d=>d.CandidateAnchors.Count),fc=c.Regions.Sum(r=>r.FixedNpcs.Count);parsed++;dynamicRecords+=dc;anchors+=ac;fixedRecords+=fc;
  maps.Add(new{sourceGsMapId=id,sourceRevisionSha1=revision,sourceStem=c.MapStem,c.MapListLine,c.RegionRect,selectedByServer1=inv.GetProperty("selectedByServer1").GetBoolean(),c.ReadCompatibilityProfile,sources=c.Sources.Where(s=>!omittedRegionPaths.Contains(s.VirtualPath)).ToArray(),regionCoverage=new{total=c.Regions.Count,present=c.Regions.Count(r=>r.Source is not null),missingOptional=c.Regions.Count(r=>r.Source is null),withFixedNpcs=regions.Length},sorts=c.Sorts,dynamicRecords=dynamic,regions,c.Diagnostics,runtimeEnabled=false,blockedReasons=c.ActivationBlockers});
  coverage.Add(new{sourceGsMapId=id,status="IMPORTED_SOURCE_CONFIGURATION",dynamicRecords=dc,nativeCandidateAnchors=ac,fixedRecords=fc,missingOptionalRegions=c.Regions.Count(r=>r.Source is null),compatibilityProfile=c.ReadCompatibilityProfile,runtimeEnabled=false});
 }
 catch(Exception e)when(e is New_GsCatalogException or Recovered_KapkException)
 {
  blocked++;maps.Add(new{sourceGsMapId=id,sourceRevisionSha1=revision,sourceStem=stem,status="BLOCKED_STRICT_SOURCE_PARSE",reason=e.Message,inventoryWitness=inv,runtimeEnabled=false});coverage.Add(new{sourceGsMapId=id,status="BLOCKED_STRICT_SOURCE_PARSE",reason=e.Message,runtimeEnabled=false});
 }
 if(maps.Count==32||id==ids[^1]){Write($"placements-through-{id:D5}.json",new{schemaVersion=1,kind="NEW-source-monster-placement-authoring",sourceRevisionSha1=revision,maps=maps.ToArray()});maps.Clear();}
}
Write("coverage.json",new{schemaVersion=1,sourceRevisionSha1=revision,totalMaps=ids.Length,parsedMaps=parsed,blockedMaps=blocked,totalTemplateRows=parser.Rows.Length,dynamicRecords,nativeCandidateAnchors=anchors,fixedRecords,runtimeEnabledMaps=0,semantics="Configuration import is not runtime activation. Missing optional region file remains absent, never fabricated empty content. Unknown display mappings remain null.",maps=coverage});
Write("manifest.json",new{schemaVersion=1,sourceRevisionSha1=revision,inputs=inputPins,files=files.ToArray()});
Console.WriteLine(JsonSerializer.Serialize(new{totalMaps=ids.Length,parsedMaps=parsed,blockedMaps=blocked,templates=parser.Rows.Length,dynamicRecords,anchors,fixedRecords,output},json));
