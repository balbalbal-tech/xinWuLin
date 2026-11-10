using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Jianxia2.Client.UI;
int checks=0;
void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
using(var pe=new PEReader(File.OpenRead(typeof(WorldMapCatalog).Assembly.Location)))
using(var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(typeof(WorldMapCatalog).Assembly.Location,"pdb"))))
using(var pins=JsonDocument.Parse(File.ReadAllText("source-pins.json")))
{
 var reader=pdb.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
 var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"paired PE/PDB");
 foreach(var pin in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==pin.Name&&d.Hash==pin.Value.GetString()),"compiled source pin "+pin.Name);
}
using var source=JsonDocument.Parse(File.ReadAllText("source-candidates.json"));var expected=source.RootElement.GetProperty("rows").EnumerateArray().ToArray();Check(expected.Length==51,"exact declared partial-source candidates");
var synthetic=expected.Select(e=>new WorldMapCatalogNpc(25,e.GetProperty("SpawnId").GetUInt32(),e.GetProperty("Name").GetString()!,e.GetProperty("X").GetDouble(),e.GetProperty("Z").GetDouble(),SourceNpc:true,EntityId:e.GetProperty("SpawnId").GetUInt32(),PrototypeId:e.GetProperty("PrototypeId").GetUInt32(),SourceRecordSha256:new string('a',64))).ToArray();
WorldMapCatalog Catalog(IEnumerable<WorldMapCatalogNpc> rows)=>new("curated-source-test",[new(25,"泉州"),new(2,"成都")],[],rows);
var catalog=Catalog(synthetic.Reverse());var found=WorldMapCuratedNpc.Find(catalog,25);Check(found.Count==51,"source fixture all51");
Check(found.Select(x=>x.SpawnId).SequenceEqual(expected.Select(x=>x.GetProperty("SpawnId").GetUInt32())),"source inorder and NEW stable spawn tie order");
foreach(var row in found)
{
 Check(ReferenceEquals(catalog.Npcs.Single(x=>x.SpawnId==row.SpawnId),row),"catalog reference preserved");
 Check(WorldMapCuratedNpc.Find(catalog,25,"#"+row.SpawnId).Single().SpawnId==row.SpawnId,"existing exact query semantics");
 foreach(var changed in new[]{row with{PrototypeId=row.PrototypeId+100000},row with{Name=row.Name+" changed"},row with{X=row.X+.001},row with{Z=row.Z+.001},row with{SourceNpc=false},row with{SourceNpc=false,Monster=true},row with{MapId=2}})
  Check(WorldMapCuratedNpc.Find(Catalog([changed]),25).Count==0,"changed source/catalog identity excluded");
}
foreach(var tie in new[]{new uint[]{22611,24873},new uint[]{24843,24887},new uint[]{24868,24876}})
 Check(found.Where(x=>tie.Contains(x.SpawnId)).Select(x=>x.SpawnId).SequenceEqual(tie.Order()),"actual equal-inorder instances both retained with NEW stable spawn order");
Check(found.Any(x=>x.SpawnId==22611&&x.PrototypeId==1138),"prototype1138 retained despite original table mapid2 vs actualspawn25");
Check(WorldMapCuratedNpc.Find(catalog,2).Count==0&&!WorldMapCuratedNpc.Supported(2),"unknown map has no restored-source claim");
Check(WorldMapEntitySearch.Find(catalog,25,"").Count==51,"all-directory fallback remains unchanged");
Check(WorldMapCuratedNpc.Find(catalog,25,"#99999999").Count==0,"unmatched query stays empty not widened");
Check(WorldMapCuratedNpc.Find(Catalog([]),25).Count==0,"missing current catalog entries stay absent");
var replacement=Catalog(synthetic.Select(x=>x with{EntityId=x.EntityId+100000,SourceRecordSha256=new string('b',64)}));
Check(WorldMapCuratedNpc.Find(replacement,25).All(x=>replacement.Npcs.Any(y=>ReferenceEquals(x,y))&&!found.Any(y=>ReferenceEquals(x,y))),"replacement catalog returns only replacement references, no cached old owner rows");
// Read the current packed configuration with bounded decompression and exact recorded identities.
// This mirrors the plain Main mapping for Npc rows; it is not an execution of Main or its loader.
using var packed=JsonDocument.Parse(File.ReadAllText("../../config/new-configured-world/population.packed.v1.json"));var header=packed.RootElement;
byte[] compressed=Convert.FromBase64String(header.GetProperty("data").GetString()!);Check(compressed.Length==header.GetProperty("compressedBytes").GetInt32()&&Sha(compressed)==header.GetProperty("compressedSha256").GetString(),"current population compressed pin");
using var gzip=new GZipStream(new MemoryStream(compressed),CompressionMode.Decompress);using var decoded=new MemoryStream();byte[] buffer=new byte[65536];int n;
while((n=gzip.Read(buffer))!=0){if(decoded.Length+n>24*1024*1024)throw new InvalidDataException("population_decode_budget");decoded.Write(buffer,0,n);}
byte[] raw=decoded.ToArray();Check(raw.Length==header.GetProperty("decodedBytes").GetInt32()&&Sha(raw)==header.GetProperty("decodedSha256").GetString(),"current population decoded pin");
using var population=JsonDocument.Parse(raw);Check(population.RootElement.GetProperty("inputSha256").GetString()==source.RootElement.GetProperty("worlddbSha256").GetString(),"same original worlddb authority");
var actual=population.RootElement.GetProperty("entities").EnumerateArray().Where(e=>e.GetProperty("clientMapId").GetUInt32()==25&&e.GetProperty("role").GetString()=="Npc").Select(e=>new WorldMapCatalogNpc(25,e.GetProperty("sourceId").GetUInt32(),e.GetProperty("name").GetString()!,e.GetProperty("x").GetDouble(),e.GetProperty("z").GetDouble(),SourceNpc:true,EntityId:e.GetProperty("entityId").GetUInt32(),PrototypeId:e.GetProperty("prototypeId").GetUInt32(),SourceRecordSha256:e.GetProperty("sourceRecordSha256").GetString()!)).ToArray();
var current=Catalog(actual);var matched=WorldMapCuratedNpc.Find(current,25);Check(matched.Count==51,"all51 verified candidates match current packed map25 NPC catalog projection");
Check(matched.All(x=>current.Npcs.Any(y=>ReferenceEquals(x,y))),"actual current catalog identities retained");
var report=new{checks,sourceCandidates=51,currentMap25Npcs=actual.Length,matchedCurrent=matched.Count,stableOrder=matched.Select(x=>x.SpawnId).ToArray(),partialSourceScope=true,mainInvoked=false,nativeUi=false,gameplayRequestsIssued=false};
File.WriteAllText("PASS.json",JsonSerializer.Serialize(report)+"\n");Console.WriteLine(JsonSerializer.Serialize(report));
