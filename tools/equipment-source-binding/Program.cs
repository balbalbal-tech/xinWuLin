using System.Collections;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;

// Pure catalog/schema verification; never constructs inventory, grants, players or listeners.
if(args.Length is <1 or >2)throw new ArgumentException("Usage: EquipmentSourceBinding <verified-source-directory> [expected-source-reads]");
int expectedReads=args.Length==2?int.Parse(args[1],System.Globalization.CultureInfo.InvariantCulture):6;
var manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
using var doc=JsonDocument.Parse(manifest);
var sources=doc.RootElement.GetProperty("tables").EnumerateArray().ToDictionary(t=>t.GetProperty("sourcePath").GetString()!,
    t=>File.ReadAllBytes(Path.Combine(args[0],t.GetProperty("sourcePath").GetString()!)));
var counted=new CountingSources(sources);
var directory=ConfiguredEquipmentDirectory.Current;
directory.Verify(manifest,counted);
Check(counted.Reads==expectedReads,"source_read_count");
Check(directory.Definitions.Count==87&&directory.DefaultPlan.Definitions.Count==28,"unchanged_directory_and_plan");
string snapshot=GsFullItemCatalog.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
    directory.Identity,directory.PageSize,directory.PageCount,directory.Definitions,
    defaultPlanIdentity=directory.DefaultPlan.Identity,defaultPlanRevision=directory.DefaultPlan.Revision,
    defaultPlan=directory.DefaultPlan.Definitions,
    presentations=directory.Definitions.Select(d=>new {d.Key,presentation=directory.Presentation(d.Key),grantEligible=directory.GrantEligible(d.Key)})
})));
int rejected=0;
void Reject(Action action,string code) {try{action();}catch(InvalidDataException e)when(e.Message==code){rejected++;return;}throw new InvalidDataException("expected_"+code);}
byte[] changedManifest=manifest.Concat(new byte[]{32}).ToArray();
Reject(()=>directory.Verify(changedManifest,sources),"gs_item_manifest_hash");
var changedSources=new Dictionary<string,byte[]>(sources,StringComparer.Ordinal);
changedSources["settings/item/weapon.txt"]=(byte[])changedSources["settings/item/weapon.txt"].Clone();
changedSources["settings/item/weapon.txt"][0]^=1;
Reject(()=>directory.Verify(manifest,changedSources),"gs_item_full_source_identity");
// BEGIN NEW OVERLOAD CHECK
var alternate=GsFullItemCatalog.Load(changedManifest,GsFullItemCatalog.Hash(changedManifest),sources);
Reject(()=>ConfiguredCombatTestItemCatalog.VerifySources(directory.DefaultPlan,alternate),"gs_item_manifest_hash");
var verified=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources);
Check(ConfiguredCombatTestItemCatalog.VerifySources(directory.DefaultPlan,verified).SequenceEqual(directory.DefaultPlan.Definitions),"authenticated_snapshot_definition_parity");
void Immutable(Action action){try{action();}catch(NotSupportedException){return;}throw new InvalidDataException("mutable_source_catalog");}
Immutable(()=>((IList<GsItemSourceRow>)verified.Rows)[0]=verified.Rows[1]);
Immutable(()=>((IList<string>)verified.Rows[0].Headers)[0]="synthetic");
Immutable(()=>((IList<string>)verified.Rows[0].Cells)[0]="synthetic");
// END NEW OVERLOAD CHECK
Console.WriteLine(JsonSerializer.Serialize(new {status="EQUIPMENT_SHARED_SOURCE_SCHEMA_PASS",definitions=directory.Definitions.Count,
    defaultGrantDefinitions=directory.DefaultPlan.Definitions.Count,sourceFiles=sources.Count,sourceReads=counted.Reads,
    completeDirectorySha256=snapshot,negativeSchemaCases=rejected,runtimeAdmissionChanged=false,functionalRegressionExecuted=false}));
static void Check(bool condition,string code){if(!condition)throw new InvalidDataException(code);}
sealed class CountingSources(IReadOnlyDictionary<string,byte[]> inner):IReadOnlyDictionary<string,byte[]>
{
    internal int Reads{get;private set;}
    public byte[] this[string key]{get{Reads++;return inner[key];}}
    public IEnumerable<string> Keys=>inner.Keys;
    public IEnumerable<byte[]> Values=>inner.Values;
    public int Count=>inner.Count;
    public bool ContainsKey(string key)=>inner.ContainsKey(key);
    public bool TryGetValue(string key,out byte[] value){Reads++;return inner.TryGetValue(key,out value!);}
    public IEnumerator<KeyValuePair<string,byte[]>> GetEnumerator()=>inner.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
