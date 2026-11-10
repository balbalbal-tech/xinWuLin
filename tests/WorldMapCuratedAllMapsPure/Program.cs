using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.UI;
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
SourceIdentity.Run();
var inputs=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText("fixture-pins.json"))!;
foreach(var p in inputs)Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p.Key))).ToLowerInvariant()==p.Value,"actual derived input hash");
string root="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/";
using var matched=JsonDocument.Parse(File.ReadAllText(root+"tests/WorldMapCuratedCatalogMatch/matched-candidates.json"));
using var comparison=JsonDocument.Parse(File.ReadAllText(root+"tests/WorldMapCuratedCatalogMatch/first-01.report.json"));
using var old51=JsonDocument.Parse(File.ReadAllText(root+"tests/WorldMapCuratedNpcPure/source-candidates.json"));
using var source=JsonDocument.Parse(File.ReadAllText(root+"tests/WorldMapCuratedFullSourceAudit/first-01.report.json"));
using var config=JsonDocument.Parse(File.ReadAllText(root+"config/configured-world/maps.v1.json"));
var rows=matched.RootElement.GetProperty("rows").EnumerateArray().Select(e=>new WorldMapCatalogNpc(e.GetProperty("MapId").GetUInt32(),e.GetProperty("SpawnId").GetUInt32(),e.GetProperty("Name").GetString()!,e.GetProperty("X").GetDouble(),e.GetProperty("Z").GetDouble(),SourceNpc:true,EntityId:e.GetProperty("EntityId").GetUInt32(),PrototypeId:e.GetProperty("PrototypeId").GetUInt32(),SourceRecordSha256:e.GetProperty("SourceRecordSha256").GetString()!)).ToArray();
var maps=config.RootElement.GetProperty("maps").EnumerateArray().Select(e=>new WorldMapCatalogMap(e.GetProperty("clientMapId").GetUInt32(),e.GetProperty("displayName").GetString()!)).ToArray();
WorldMapCatalog Catalog(IEnumerable<WorldMapCatalogNpc> items)=>new("actual-pinned-catalog-match-subset",maps,[],items);
var catalog=Catalog(rows.Reverse());Check(rows.Length==757&&maps.Length==189,"exact real-match subset and configured map count not playability");
Check(WorldMapCuratedNpc.IndexedCandidateCount==757,"generated current index757");
Check(WorldMapCuratedSourceIndex.OriginalCandidateCounts.Values.Sum()==758,"original candidates758 separate");
Check(WorldMapCuratedSourceIndex.OriginalCandidateCounts.Count==79,"79 source maps");
Check(WorldMapCuratedNpc.SourceCandidateCountFor(67)==34&&WorldMapCuratedNpc.IndexedCandidateCountFor(67)==33,"source34 versus currentNpc33 map67");
Check(!WorldMapCuratedSourceIndex.Rows.Any(r=>r.Map==67&&r.Spawn==46351),"actual Monster46351 never promoted into index");
var reject=comparison.RootElement.GetProperty("rejected");Check(reject.GetArrayLength()==1&&reject[0].GetProperty("MapId").GetUInt32()==67&&reject[0].GetProperty("SpawnId").GetUInt32()==46351&&reject[0].GetProperty("reason").GetString()=="not_SourceNpc_role:Monster","actual prior bounded comparison reason retained");
int matchedTotal=0;
foreach(var map in maps)
{
 var expected=WorldMapCuratedSourceIndex.Rows.Where(r=>r.Map==map.Id).OrderBy(r=>r.Order).ThenBy(r=>r.Spawn).ToArray();var found=WorldMapCuratedNpc.Find(catalog,map.Id);matchedTotal+=found.Count;
 Check(WorldMapCuratedNpc.Supported(map.Id)==(expected.Length>0),"supported only indexed map");
 Check(WorldMapCuratedNpc.IndexedCandidateCountFor(map.Id)==expected.Length,"per-map exact index count");
 Check(found.Select(r=>r.SpawnId).SequenceEqual(expected.Select(r=>r.Spawn)),"per-map exact ordered instances");
 Check(WorldMapEntitySearch.Find(catalog,map.Id,"",WorldMapEntityKind.Curated).SequenceEqual(found),"existing kind delegates exact curated references");
 Check(WorldMapEntitySearch.Find(catalog,map.Id,"",WorldMapEntityKind.All).Count==rows.Count(r=>r.MapId==map.Id),"noncurated search unaffected");
}
Check(matchedTotal==757,"all757 matched exact references");
foreach(var row in rows)
{
 bool inconsistentRoleRejected=false;try{_ = Catalog([row with{SourceNpc=true,Monster=true}]);}catch(ArgumentException){inconsistentRoleRejected=true;}
 Check(inconsistentRoleRejected,"real catalog rejects SourceNpc true plus Monster true before Find; no invalid-state bypass");
 uint other=row.MapId==2?25u:2u;var found=WorldMapCuratedNpc.Find(catalog,row.MapId,"#"+row.SpawnId);
 Check(found.Count==1&&ReferenceEquals(found[0],row),"exact spawn query returns actual catalog row");
 Check(WorldMapCuratedNpc.Find(catalog,row.MapId,"  #"+row.SpawnId+"  ").Single()==row,"existing trim query");
 Check(WorldMapCuratedNpc.Find(catalog,row.MapId,"原型:"+row.PrototypeId).Contains(row),"existing prototype query");
 Check(WorldMapCuratedNpc.Find(catalog,row.MapId,row.Name).Contains(row),"existing character name query");
 foreach(var changed in new[]{row with{PrototypeId=row.PrototypeId+100000},row with{Name=row.Name+" changed"},row with{X=row.X+.001},row with{Z=row.Z+.001},row with{SourceNpc=false},row with{SourceNpc=false,Monster=true},row with{MapId=other}})
  Check(WorldMapCuratedNpc.Find(Catalog([changed]),changed.MapId).Count==0,"wrong identity/role/map cannot gain curated eligibility");
}
var oldIds=old51.RootElement.GetProperty("rows").EnumerateArray().Select(e=>e.GetProperty("SpawnId").GetUInt32());
Check(WorldMapCuratedNpc.Find(catalog,25).Select(r=>r.SpawnId).SequenceEqual(oldIds),"original Quanzhou51 exact unchanged ordering");
Check(WorldMapCuratedNpc.SourceCandidateCount==51&&WorldMapCuratedNpc.RecoveredMapId==25,"legacy map25 constants stable");
foreach(var group in WorldMapCuratedSourceIndex.Rows.GroupBy(r=>(r.Map,r.Order)).Where(g=>g.Count()>1))
 Check(WorldMapCuratedNpc.Find(catalog,group.Key.Map).Where(r=>group.Any(s=>s.Spawn==r.SpawnId)).Select(r=>r.SpawnId).SequenceEqual(group.Select(r=>r.Spawn).Order()),"NEW stable equal-order preserves every instance");
Check(!WorldMapCuratedNpc.Supported(1)&&WorldMapCuratedNpc.Find(catalog,1).Count==0&&WorldMapCuratedNpc.SourceCandidateCountFor(1)==0,"no invented map1 curated entries");
Check(!WorldMapCuratedNpc.Supported(uint.MaxValue)&&WorldMapCuratedNpc.Find(catalog,uint.MaxValue).Count==0,"unknown map empty");
Check(WorldMapCuratedNpc.Find(catalog,25,"#4294967295").Count==0,"unmatched query empty");
Check(WorldMapCuratedNpc.Find(Catalog([]),25).Count==0,"source eligibility does not fabricate runtime rows");
var list=WorldMapCuratedNpc.Find(catalog,25);bool readOnly=false;try{((IList<WorldMapCatalogNpc>)list).Add(rows[0]);}catch(NotSupportedException){readOnly=true;}Check(readOnly,"immutable result");
File.WriteAllText("PASS.json",JsonSerializer.Serialize(new{checks,sourceCandidates=758,currentMatched757=matchedTotal,sourceMaps=79,configuredMaps=189,defaultPlayableClaim=false,uiExecuted=false,mainExecuted=false,requestImplementationLinked=false,boundary="pure Find against exact previously decoded real-catalog subset; not full loader/Main/nativeUI"},new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine($"PASS {checks} pure checks across757 real-catalog matches");
