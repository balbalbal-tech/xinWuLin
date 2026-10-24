using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using System.IO.Compression;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
// Independent raw-component inventory. A missing/bad INI is never repaired or treated as an empty population.
if(args.Length is not (5 or 6)||args.Any(a=>!Path.IsPathFullyQualified(a)))throw new ArgumentException("absolute args: source-root package effective-map-inventory coverage.json output.json.gz [explicit-loose-overlay-root]");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);json.Converters.Add(new JsonStringEnumConverter());
string Digest(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] Bounded(string path,int max){var f=new FileInfo(path);if(!f.Exists||f.LinkTarget!=null||f.Length<1||f.Length>max)throw new InvalidDataException("source_budget");return File.ReadAllBytes(path);}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string[] names=["maps/map_list.ini","settings/npcs.txt","settings/npc/npc_replace_name_old.txt","settings/npc/npc_replace_name_new.txt"];
var bytes=names.ToDictionary(n=>n,n=>Bounded(Path.Combine(args[0],n),16*1024*1024));
byte[] package=Bounded(args[1],32*1024*1024),inventoryBytes=Bounded(args[2],16*1024*1024),coverageBytes=Bounded(args[3],16*1024*1024);
var loose=names.Select(n=>new Recovered_LooseMemoryFile(gbk.GetBytes("\\"+n.Replace('/','\\')),bytes[n],"sha256:"+Digest(bytes[n]))).ToList();
using var inventory=JsonDocument.Parse(inventoryBytes);using var coverage=JsonDocument.Parse(coverageBytes);
var mapRows=inventory.RootElement.GetProperty("maps").EnumerateArray().ToDictionary(m=>m.GetProperty("mapId").GetInt32());
if(args.Length==6)
{
 var seen=new Dictionary<string,string>(StringComparer.Ordinal);
 foreach(var map in mapRows.Values)foreach(var property in map.GetProperty("sources").EnumerateObject())
 {
  var witness=property.Value;if(witness.ValueKind==JsonValueKind.Null||witness.GetProperty("origin").GetString()!="loose")continue;
  string path=witness.GetProperty("path").GetString()!,expected=witness.GetProperty("sha256").GetString()!;
  if(!path.StartsWith("maps/",StringComparison.Ordinal)||path.Split('/').Any(p=>p is "" or "." or "..")||path.Contains('\\')||path.Contains(':'))throw new InvalidDataException("loose_overlay_path");
  if(seen.TryGetValue(path,out var prior)){if(prior!=expected)throw new InvalidDataException("loose_overlay_conflicting_pin");continue;}seen.Add(path,expected);
  byte[] data=Bounded(Path.Combine(args[5],path),16*1024*1024);string sha=Digest(data);
  using var blob=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);blob.AppendData(Encoding.ASCII.GetBytes("blob "+data.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\0"));blob.AppendData(data);
  if(sha!=expected||data.Length!=witness.GetProperty("bytes").GetInt32()||Convert.ToHexString(blob.GetHashAndReset()).ToLowerInvariant()!=witness.GetProperty("blob").GetString())throw new InvalidDataException("loose_overlay_source_pin");
  loose.Add(new(gbk.GetBytes("\\"+path.Replace('/','\\')),data,"sha256:"+sha));
 }
}
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"sha256:"+Digest(package),new Recovered_KapkArchive(package))],loose);


var blocked=coverage.RootElement.GetProperty("maps").EnumerateArray().Where(m=>m.GetProperty("status").GetString()=="BLOCKED_STRICT_SOURCE_PARSE").OrderBy(m=>m.GetProperty("sourceGsMapId").GetInt32()).ToArray();
var parser=new New_GsSpawnCatalogParser(bytes[names[1]],bytes[names[2]].AsSpan().SequenceEqual(bytes[names[3]]));
string table=Digest(bytes[names[1]]),revision=New_GsSpawnCatalogReader.EvidenceRevision;
object Ref(New_GsTemplateReference t)=>new{t.RawKey,t.RawKeyHash,t.Resolution,candidateTemplateKeys=t.Candidates.Select(r=>$"npcs:{table}:{r.PhysicalLine}:{r.RawRowSha256}").ToArray()};
string Origin(int id,string path,string sha,int offset,int index)=>$"gs:{id}:{Digest(gbk.GetBytes(path))}:{sha}:{offset}:{index}";
var maps=new List<object>();int dynamics=0,anchors=0,fixes=0;
foreach(var row in blocked)
{
 int id=row.GetProperty("sourceGsMapId").GetInt32();var inv=mapRows[id];string stem=inv.GetProperty("stem").GetString()!,prefix="\\maps\\"+stem;
 var diagnostics=new List<object>();var dynamicRows=new List<object>();var fixedRows=new List<object>();var witnesses=new List<object>();
 (byte[] Bytes,string Hash)? Read(string path)
 {
  if(!source.TryRead(gbk.GetBytes(path),out var read)){diagnostics.Add(new{path,status="SOURCE_ABSENT"});return null;}
  string sha=Digest(read!.Bytes);witnesses.Add(new{path,sha256=sha,bytes=read.Bytes.Length,read.Origin});return(read.Bytes,sha);
 }
 string dynamicPath=prefix+"Npc_S.dat";
 if(Read(dynamicPath) is{} dat)
 {
  try{var parsed=parser.Dynamic(dat.Bytes);foreach(var d in parsed.Records){dynamicRows.Add(new{originKey=Origin(id,dynamicPath,dat.Hash,d.FileOffset,d.Index),sourceVirtualPath=dynamicPath,sourceSha256=dat.Hash,d.Index,d.FileOffset,d.RecordSha256,d.DisplayName,template=Ref(d.Template),d.Raw64,d.Raw65,d.Raw66,d.Script,d.ScriptRawHex,d.ScriptKnowledge,nativeCandidateAnchors=d.CandidateAnchors,status="UNLINKED_SOURCE_RECORDS",runtimeEnabled=false});dynamics++;anchors+=d.CandidateAnchors.Count;}}
  catch(New_GsCatalogException e){diagnostics.Add(new{path=dynamicPath,status="STRICT_COMPONENT_PARSE_BLOCKED",reason=e.Message});}
 }
 string worPath=prefix+".wor";
 if(Read(worPath) is{} wor)
 {
  try
  {
   var ini=New_GsSpawnCatalogParser.Ini(wor.Bytes);string[] rect=New_GsSpawnCatalogParser.Value(ini,"MAIN","rect").Value.Split(',');if(rect.Length!=4)throw new New_GsCatalogException("map_rect_shape");
   int l=New_GsSpawnCatalogParser.Integer(rect[0],-100000,100000),t=New_GsSpawnCatalogParser.Integer(rect[1],-100000,100000),r=New_GsSpawnCatalogParser.Integer(rect[2],l,100000),b=New_GsSpawnCatalogParser.Integer(rect[3],t,100000);
   if(((long)r-l+1)*(b-t+1)>10000)throw new New_GsCatalogException("map_region_budget");
   string F(int v)=>v<0?"-"+(-(long)v).ToString("D2",System.Globalization.CultureInfo.InvariantCulture):v.ToString("D3",System.Globalization.CultureInfo.InvariantCulture);
   int absent=0,present=0;
   for(int y=t;y<=b;y++)for(int x=l;x<=r;x++)
   {
    string path=prefix+"\\v_"+F(y)+"\\"+F(x)+"_Region_S.dat";
    if(!source.TryRead(gbk.GetBytes(path),out var read)){absent++;continue;}present++;
    string sha=Digest(read!.Bytes);var origin=new New_GsCatalogSource(path,sha,read.Bytes.Length,read.Origin);
    try{var region=parser.Region(x,y,path,origin,read.Bytes);if(region.FixedNpcs.Count>0)witnesses.Add(origin);foreach(var n in region.FixedNpcs){fixedRows.Add(new{originKey=Origin(id,path,sha,n.FileOffset,n.Index),sourceVirtualPath=path,sourceSha256=sha,n.Index,n.FileOffset,n.RecordSha256,n.DisplayName,template=Ref(n.Template),nativeX=n.X,nativeY=n.Y,n.Raw72,n.Raw74,n.Raw76,n.Script,n.ScriptRawHex,n.ScriptKnowledge,status="UNLINKED_SOURCE_RECORDS",runtimeEnabled=false});fixes++;}}
    catch(New_GsCatalogException e){diagnostics.Add(new{path,status="STRICT_COMPONENT_PARSE_BLOCKED",reason=e.Message});}
   }
   diagnostics.Add(new{path=prefix,status="REGION_COVERAGE",present,absent});
  }
  catch(New_GsCatalogException e){diagnostics.Add(new{path=worPath,status="STRICT_COMPONENT_PARSE_BLOCKED",reason=e.Message});}
 }
 maps.Add(new{sourceGsMapId=id,sourceRevisionSha1=revision,sourceMapKey=revision+":"+id,sourceStem=stem,originalBlocker=row.GetProperty("reason").GetString(),status="UNLINKED_SOURCE_RECORDS",runtimeEnabled=false,dynamicRecords=dynamicRows,fixedRecords=fixedRows,sources=witnesses,diagnostics});
}
byte[] result=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,kind="NEW-source-monster-unlinked-components",sourceRevisionSha1=revision,inputPins=new{packageSha256=Digest(package),sourceTableSha256=table,mapListSha256=Digest(bytes[names[0]]),inventorySha256=Digest(inventoryBytes),coverageSha256=Digest(coverageBytes)},mapCount=maps.Count,dynamicRecords=dynamics,nativeCandidateAnchors=anchors,fixedRecords=fixes,runtimeEnabledMaps=0,maps},json);
if(result.Length>32*1024*1024)throw new InvalidDataException("output_decoded_budget");
Directory.CreateDirectory(Path.GetDirectoryName(args[4])!);using(var file=File.Create(args[4]))using(var gzip=new GZipStream(file,CompressionLevel.SmallestSize))gzip.Write(result);
Console.WriteLine(JsonSerializer.Serialize(new{mapCount=maps.Count,dynamicRecords=dynamics,anchors,fixedRecords=fixes,decodedBytes=result.Length,decodedSha256=Digest(result),encodedBytes=new FileInfo(args[4]).Length,encodedSha256=Digest(File.ReadAllBytes(args[4]))},json));
