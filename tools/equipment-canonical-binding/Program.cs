using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.SourceEvidence;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.CombatTestItems;
if(args.Length!=1)throw new ArgumentException("Usage: EquipmentCanonicalBinding <verified-source-directory>");
var document=SourceItemConfiguration.Current.Document;
var manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
using var manifestDoc=JsonDocument.Parse(manifest);
var sources=manifestDoc.RootElement.GetProperty("tables").EnumerateArray().ToDictionary(t=>t.GetProperty("sourcePath").GetString()!,
    t=>File.ReadAllBytes(Path.Combine(args[0],t.GetProperty("sourcePath").GetString()!)));
var original=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources);
var canonical=GsFullItemCatalog.LoadCanonical(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,document,SourceItemConfiguration.TrustedRawSha256);
Check(CatalogSnapshot(original)==CatalogSnapshot(canonical),"complete_six_source_parity");
var directory=ConfiguredEquipmentDirectory.Current;
directory.Verify(canonical);
Check(directory.Definitions.Count==87&&directory.DefaultPlan.Definitions.Count==28,"unchanged_directory_and_default_plan");
string directoryHash=DirectorySnapshot(directory);
Check(directoryHash=="b8b125dbc3dc52096bedab92fe01520f6077dba114807fa16d90874b9100668a","independent_baseline_directory_parity");
// The actual production constructor receives only its deployment selection; no original
// source files exist here. This is configuration construction, not gameplay execution.
string temporary=Path.Combine(Path.GetTempPath(),"equipment-canonical-schema-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
try
{
    File.WriteAllBytes(Path.Combine(temporary,ConfiguredCombatTestItemCatalog.ManifestFile),ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.Selection"));
    var production=new ConfiguredCombatTestItemCatalog(temporary);
    Check(production.Items.SequenceEqual(directory.DefaultPlan.Definitions),"production_constructor_without_original_files");
}
finally{Directory.Delete(temporary,true);}
int rejected=0;
void Reject(Action action,string code){try{action();}catch(InvalidDataException e)when(e.Message==code){rejected++;return;}throw new InvalidDataException("expected_"+code);}
Reject(()=>GsFullItemCatalog.LoadCanonical(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,document,new string('0',64)),"gs_item_canonical_document_hash");
Reject(()=>GsFullItemCatalog.LoadCanonical(manifest,new string('0',64),document,SourceItemConfiguration.TrustedRawSha256),"gs_item_manifest_hash");
// Bounded synthetic fixtures have independently supplied trusted digests. Every table still
// authenticates reconstructed bytes; shipping always uses the unchanged production pins.
var fixtureManifest=JsonNode.Parse(manifest)!.AsObject();
var fixture=new JsonObject { ["schemaVersion"]=1,["authority"]="full-item-source-configuration-not-capability",
    ["repository"]="balbalbal-tech/gs",["commit"]=manifestDoc.RootElement.GetProperty("commit").GetString(),
    ["runtimeAdmissionChanged"]=false,["issuancePlanChanged"]=false,["tables"]=new JsonArray() };
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var encoding=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var fixtureSources=new Dictionary<string,byte[]>();
foreach(var pin in fixtureManifest["tables"]!.AsArray().Select(t=>t!.AsObject()))
{
    string path=pin["sourcePath"]!.GetValue<string>();
    var table=JsonNode.Parse(document.GetProperty("tables").EnumerateArray().Single(t=>t.GetProperty("sourcePath").GetString()==path).GetRawText())!.AsObject();
    var header=table["rows"]![0]!.DeepClone();
    var sourceRow=table["rows"]!.AsArray().First(row=>row!["sourceKey"] is JsonObject)!.DeepClone();
    var first=sourceRow.DeepClone();first["physicalLine"]=2;
    var second=sourceRow.DeepClone();second["physicalLine"]=3;
    table["rows"]=new JsonArray(header,first,second);
    byte[] raw=encoding.GetBytes(string.Join("\r\n",table["rows"]!.AsArray().Select(row=>string.Join("\t",row!["cells"]!.AsArray().Select(c=>c!.GetValue<string>()))))+"\r\n");
    string hash=GsFullItemCatalog.Hash(raw),blob=GsFullItemCatalog.GitBlob(raw);
    pin["bytes"]=raw.Length;pin["sha256"]=hash;pin["gitBlob"]=blob;
    table["bytes"]=raw.Length;table["sha256"]=hash;table["gitBlob"]=blob;
    fixture["tables"]!.AsArray().Add(table);fixtureSources.Add(path,raw);
}
GsFullItemCatalog Fixture(JsonObject f,JsonObject m)
{
    byte[] mb=Encoding.UTF8.GetBytes(m.ToJsonString());string json=f.ToJsonString();using var parsed=JsonDocument.Parse(json);
    return GsFullItemCatalog.LoadCanonical(mb,GsFullItemCatalog.Hash(mb),parsed.RootElement,GsFullItemCatalog.Hash(Encoding.UTF8.GetBytes(json)));
}
var duplicates=Fixture(fixture,fixtureManifest);
byte[] fixtureManifestBytes=Encoding.UTF8.GetBytes(fixtureManifest.ToJsonString());
Check(CatalogSnapshot(duplicates)==CatalogSnapshot(GsFullItemCatalog.Load(fixtureManifestBytes,GsFullItemCatalog.Hash(fixtureManifestBytes),fixtureSources)),"duplicate_fixture_parser_parity");
Check(duplicates.Rows.Count==12,"duplicate_rows_retained");
Reject(()=>duplicates.RequireUnique(duplicates.Rows[0].Tuple!.Value),"gs_item_tuple_ambiguous");
void RejectFixture(Action<JsonObject,JsonObject> mutate,string code)
{
    var f=fixture.DeepClone().AsObject();var m=fixtureManifest.DeepClone().AsObject();mutate(f,m);
    Reject(()=>Fixture(f,m),code);
}
RejectFixture((f,m)=>f["commit"]=new string('0',40),"gs_item_canonical_authority");
RejectFixture((f,m)=>f["tables"]!.AsArray().RemoveAt(0),"gs_item_canonical_table_missing_or_ambiguous");
RejectFixture((f,m)=>f["tables"]![0]!["status"]="unsupported-text-encoding-bytes-retained","gs_item_canonical_table_identity");
RejectFixture((f,m)=>f["tables"]![0]!["rows"]![1]!["physicalLine"]=99,"gs_item_canonical_physical_line");
RejectFixture((f,m)=>f["tables"]![0]!["rows"]![1]!["rawRowSha256"]=new string('0',64),"gs_item_canonical_raw_row_identity");
RejectFixture((f,m)=>f["tables"]![0]!["rows"]![1]!["cells"]![0]="synthetic\tcell","gs_item_row_control");
RejectFixture((f,m)=>{f["tables"]![0]!["sha256"]=new string('0',64);m["tables"]![0]!["sha256"]=new string('0',64);},"gs_item_full_source_identity");
Console.WriteLine(JsonSerializer.Serialize(new {status="CANONICAL_SIX_SOURCE_EQUIPMENT_SCHEMA_PASS",sixSourceRows=canonical.Rows.Count,
    completeCatalogSha256=CatalogSnapshot(canonical),completeDirectorySha256=directoryHash,definitions=87,defaultGrantDefinitions=28,
    negativeSchemaCases=rejected,duplicateFixtureRows=duplicates.Rows.Count,productionOriginalFilesRequired=false,
    runtimeAdmissionChanged=false,functionalRegressionExecuted=false}));
static string CatalogSnapshot(GsFullItemCatalog c)=>GsFullItemCatalog.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {c.ManifestSha256,
    rows=c.Rows.Select(r=>new {r.Origin,r.Headers,r.Cells,r.Tuple,r.CanGrant,r.CanEquip,r.CanUse,r.CanDrop,r.HasExecutableCombatStats})})));
static string DirectorySnapshot(ConfiguredEquipmentDirectory d)=>GsFullItemCatalog.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
    d.Identity,d.PageSize,d.PageCount,d.Definitions,defaultPlanIdentity=d.DefaultPlan.Identity,defaultPlanRevision=d.DefaultPlan.Revision,
    defaultPlan=d.DefaultPlan.Definitions,presentations=d.Definitions.Select(x=>new {x.Key,presentation=d.Presentation(x.Key),grantEligible=d.GrantEligible(x.Key)})})));
static void Check(bool condition,string code){if(!condition)throw new InvalidDataException(code);}
