using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("CANDIDATE_ROOT REPO_ROOT SHARED_DIR");
string stage=Path.GetFullPath(args[0]), repo=Path.GetFullPath(args[1]), shared=Path.GetFullPath(args[2]);
int checks=0;
void Check(bool value,string label) { if(!value)throw new InvalidDataException(label);checks++; }
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
// Verify the reused real Shared DLL matches its PDB and the three consumed source files.
using(var pe=new PEReader(File.OpenRead(Path.Combine(shared,"Jianxia2.Shared.dll"))))
using(var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.Combine(shared,"Jianxia2.Shared.pdb"))))
{
 var reader=provider.GetMetadataReader();var id=reader.DebugMetadataHeader!.Id.ToArray();
 var debug=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(debug);
 Check(new Guid(id.AsSpan(0,16))==cv.Guid&&BitConverter.ToUInt32(id,16)==debug.Stamp,"shared_pe_pdb_identity");
 foreach(string relative in new[]{"shared/CombatTestProtocol.cs","shared/CombatTestSkillSyncCodec.cs","shared/Protocol.cs"})
 {
  string path=Path.Combine(repo,relative);var doc=reader.Documents.Select(h=>reader.GetDocument(h)).Single(d=>reader.GetString(d.Name)==path);
  Check(reader.GetGuid(doc.HashAlgorithm)==new Guid("8829d00f-11b8-4213-878b-770e8597ac16"),"shared_source_sha256");
  Check(reader.GetBlobBytes(doc.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))),"shared_source_match_"+relative);
 }
}
var definitions=CombatTestCatalog.Definitions.ToArray();
Check(definitions.Length==1245&&definitions.All(x=>x is not null)&&definitions.Select(x=>x.SkillId).Distinct().Count()==1245,"canonical_fixed_nonnull_unique_1245");
var watch=Stopwatch.StartNew();var first=CombatTestCatalog.Single(definitions[0].SkillId);watch.Stop();long coldTicks=watch.ElapsedTicks;
Check(ReferenceEquals(first,definitions[0]),"cold_same_source_object");
// Materialized input, reference/order preservation, no user-defined selector or streaming enumeration.
var reverse=definitions.Reverse().ToArray();var reverseIndex=new CombatTestSkillSourceIndex(reverse);
var sourceHashes=new List<string>();int wireRows=0;
string RawCodecFailure(CombatTestSkillSnapshot[] rows)
{try{_=CombatTestSkillSyncCodec.Encode(rows);throw new Exception("expected_raw_catalog_codec_rejection");}catch(InvalidDataException e){return e.GetType().FullName+":"+e.Message;}}
foreach(var row in definitions)
{
 Check(ReferenceEquals(CombatTestCatalog.Single(row.SkillId),definitions.Single(s=>s.SkillId==row.SkillId)),"all_source_object_identity");
 Check(ReferenceEquals(reverseIndex.Single(row.SkillId),row),"reverse_object_identity");
 Check(CombatTestCatalog.TryGet(row.SkillId,out var found)&&ReferenceEquals(found,row),"existing_tryget_unchanged");
 foreach(int level in new[]{0,1,row.MaxLevel})
 {
  var old=CombatTestCatalog.View(definitions.Single(s=>s.SkillId==row.SkillId),level);
  var current=CombatTestCatalog.View(CombatTestCatalog.Single(row.SkillId),level);
  Check(WireJson.Encode(old).SequenceEqual(WireJson.Encode(current)),"all_level_snapshot_exact_json");
 }
}
foreach(int level in new[]{1,2})
{
 var old=definitions.OrderBy(x=>x.SkillId).Select(s=>CombatTestCatalog.View(definitions.Single(d=>d.SkillId==s.SkillId),level)).ToArray();
 var current=definitions.OrderBy(x=>x.SkillId).Select(s=>CombatTestCatalog.View(CombatTestCatalog.Single(s.SkillId),level)).ToArray();
 Check(WireJson.Encode(old).SequenceEqual(WireJson.Encode(current)),"complete_projection_exact_json");
 // Raw Catalog.View is before the real Host decorator. Derived-stage rows are
 // intentionally not encodable here; preserve that identical refusal, never normalize.
 Check(RawCodecFailure(old)==RawCodecFailure(current),"full_raw_projection_same_codec_rejection");
 var oldEncodable=old.Where(s=>s.UnavailableCode!="combat_test_derived_stage_only").ToArray();
 var newEncodable=current.Where(s=>s.UnavailableCode!="combat_test_derived_stage_only").ToArray();wireRows=oldEncodable.Length;
 Check(wireRows==definitions.Count(s=>!s.IsDerived)&&wireRows>0&&wireRows<1245,"raw_nonderived_subset_count");
 var oldWire=CombatTestSkillSyncCodec.Encode(oldEncodable);var newWire=CombatTestSkillSyncCodec.Encode(newEncodable);
 Check(oldWire.SequenceEqual(newWire),"raw_nonderived_subset_exact_skill_wire");sourceHashes.Add(Sha(oldWire));
 foreach(int size in new[]{16,48})
 for(int page=0;page<(old.Length+size-1)/size;page++)
  Check(WireJson.Encode(old.Skip(page*size).Take(size).ToArray()).SequenceEqual(WireJson.Encode(current.Skip(page*size).Take(size).ToArray())),"every_legacy_dense_page_exact_json");
}
(string Type,string Message) Failure(Func<CombatTestSkillSource> operation)
{try{_=operation();throw new Exception("expected_single_failure");}catch(InvalidOperationException e){return(e.GetType().FullName!,e.Message);}}
var a=definitions[0];var b=definitions[1];var second=a with{Name="synthetic duplicate"};
foreach(var fixture in new[]{Array.Empty<CombatTestSkillSource>(),new[]{a},new[]{a,b},new[]{a,second,b},new[]{b,second,a},new[]{a,a,b},definitions.Reverse().ToArray()})
{
 var index=new CombatTestSkillSourceIndex(fixture);
 foreach(int id in new[]{a.SkillId,b.SkillId,-1,0,int.MinValue,int.MaxValue})
 {
  int matches=fixture.Count(s=>s.SkillId==id);
  if(matches==1)Check(ReferenceEquals(index.Single(id),fixture.Single(s=>s.SkillId==id)),"fixture_unique_even_unrelated_duplicate");
  else Check(Failure(()=>index.Single(id))==Failure(()=>fixture.Single(s=>s.SkillId==id)),"fixture_missing_duplicate_exact_exception");
 }
}
foreach(int id in new[]{-1,0,int.MinValue,int.MaxValue})
{
 Check(!CombatTestCatalog.TryGet(id,out _),"tryget_missing_unchanged");
 Check(Failure(()=>CombatTestCatalog.Single(id))==Failure(()=>definitions.Single(s=>s.SkillId==id)),"catalog_missing_exact_exception");
}
// Same data and two queries/row as the projection plus decorator source lookup.
// This does not execute the Host service or its decorator and does not benchmark networking.
long oldPredicates=0,sumOld=0,sumNew=0;
foreach(var row in definitions)
{
 for(int n=0;n<2;n++)
 {
  sumOld+=definitions.Single(s=>{oldPredicates++;return s.SkillId==row.SkillId;}).SkillId;
  sumNew+=CombatTestCatalog.Single(row.SkillId).SkillId;
 }
}
Check(sumOld==sumNew,"two_lookup_checksums_equal");
Check(oldPredicates==2L*1245*1245,"old_complete_table_predicate_count");
long Run(bool indexed,int repetitions)
{
 long checksum=0;
 for(int i=0;i<repetitions;i++)foreach(var row in definitions)for(int n=0;n<2;n++)
  checksum+=(indexed?CombatTestCatalog.Single(row.SkillId):definitions.Single(s=>s.SkillId==row.SkillId)).SkillId;
 return checksum;
}
_=Run(false,1);_=Run(true,1);var timings=new List<object>();
for(int trial=0;trial<5;trial++)
{
 double oldMs=0,newMs=0;
 foreach(bool indexed in trial%2==0?new[]{false,true}:new[]{true,false})
 {
  watch.Restart();long checksum=Run(indexed,4);watch.Stop();
  Check(checksum==sumOld*4,"benchmark_checksum");
  if(indexed)newMs=watch.Elapsed.TotalMilliseconds;else oldMs=watch.Elapsed.TotalMilliseconds;
 }
 timings.Add(new{trial,oldMs,newMs});
}
Check(CombatTestCatalog.Definitions.SequenceEqual(definitions),"catalog_order_and_objects_unchanged");
var result=new{status="PASS",checks,canonicalRows=definitions.Length,sourceLookupQueriesPerFullProjection=2490,
 oldPredicateEvaluationsPerFullProjection=oldPredicates,newBucketPredicateEvaluationsPerFullProjection=2490,
 newCountBasis="One immutable canonical member per bucket; deterministic structure, not instrumented service execution",coldIndexTicks=coldTicks,
 stopwatchFrequency=Stopwatch.Frequency,wireSubsetRows=wireRows,wireSubsetBytes=wireRows*16,wireSubsetSha256=sourceHashes,trials=timings,
 fullRawCatalogWire="Both old/new reject derived_stage_only before Host decoration; no full decorated wire claim",
 benchmarkBoundary="Component source lookup only; no Host decorator, service, network, default BAT, gameplay or AI runtime executed",
 timingIsAcceptanceGate=false,originalGsExecuted=false};
File.WriteAllText(Path.Combine(stage,"result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(result));
