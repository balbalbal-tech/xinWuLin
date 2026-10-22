using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.SourceEvidence;
using Jianxia2.BusinessHost.CombatTestItems;
if(args.Length!=2)throw new ArgumentException("Usage: probe <candidate-directory> <existing-CombatTestItems-Resources-root>");
string lane=Path.GetFullPath(args[0]),resources=Path.GetFullPath(args[1]);
byte[] manifest=File.ReadAllBytes(Path.Combine(lane,"source-tables.json"));string trusted=File.ReadAllText(Path.Combine(lane,"source-tables.sha256")).Trim();
var policy=JsonNode.Parse(manifest)!.AsObject();
var sources=policy["tables"]!.AsArray().Select(t=>t!["sourcePath"]!.GetValue<string>()).ToDictionary(p=>p,p=>File.ReadAllBytes(Path.Combine(resources,"original",p)),StringComparer.Ordinal);
var hashes=sources.ToDictionary(x=>x.Key,x=>GsFullItemCatalog.Hash(x.Value));int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Deny(Action action,string code){try{action();}catch(InvalidDataException e)when(e.Message==code){Check(true,code);return;}throw new Exception("expected denial "+code);}
(JsonObject Policy,Dictionary<string,byte[]> Bytes) Fixture()=>((JsonObject)policy.DeepClone(),new(sources,StringComparer.Ordinal));
GsFullItemCatalog Load(JsonObject p,Dictionary<string,byte[]> files){var b=Encoding.UTF8.GetBytes(p.ToJsonString());return GsFullItemCatalog.Load(b,GsFullItemCatalog.Hash(b),files);}
void Replace(JsonObject p,Dictionary<string,byte[]> files,string path,byte[] bytes)
{files[path]=bytes;var t=p["tables"]!.AsArray().Single(x=>x!["sourcePath"]!.GetValue<string>()==path)!;t["bytes"]=bytes.Length;t["sha256"]=GsFullItemCatalog.Hash(bytes);t["gitBlob"]=GsFullItemCatalog.GitBlob(bytes);}
var catalog=GsFullItemCatalog.Load(manifest,trusted,sources);
Check(catalog.Rows.Count==15710,"all 15710 retained rows");Check(catalog.Rows.Count(r=>r.Tuple.HasValue)==15643,"15643 numeric tuples and 67 non-descriptor rows");
Check(catalog.Rows.All(r=>r.Cells.Count==30&&r.Headers.Count==30),"all thirty fields including blanks");
Check(catalog.Rows.All(r=>!r.CanGrant&&!r.CanEquip&&!r.CanUse&&!r.CanDrop&&!r.HasExecutableCombatStats),"all execution capabilities false");
foreach(var pair in new Dictionary<string,int>{{"cap",3451},{"cloth",3646},{"ring",2120},{"shoe",3241},{"usable",480},{"weapon",2772}})
{
 string path="settings/item/"+pair.Key+".txt";var rows=catalog.Rows.Where(r=>r.Origin.SourcePath==path).ToArray();
 Check(rows.Length==pair.Value&&rows.Select(r=>r.Origin.PhysicalLine).SequenceEqual(Enumerable.Range(2,pair.Value)),pair.Key+" exact physical lines (regression of lost candidate first-run offset)");
 var first=rows.First(r=>r.Tuple.HasValue);Check(ReferenceEquals(catalog.RequireUnique(first.Tuple!.Value),first),pair.Key+" tuple resolution");
 var lines=Encoding.GetEncoding("gb18030").GetString(sources[path]).Split("\r\n");Check(rows.All(r=>r.Cells.SequenceEqual(lines[r.Origin.PhysicalLine-1].Split('\t'))),pair.Key+" every cell matches original");
}
var fist=catalog.RequireUnique(new(0,0,10015));Check(fist.Cells[0]=="侠少护腕"&&fist.Origin.PhysicalLine==988,"known fist exact name and row");
Check(catalog.Rows.First(r=>r.Origin.SourcePath.EndsWith("usable.txt",StringComparison.Ordinal)).Headers[14]=="每半秒回复属性4数值"&&fist.Headers[14]=="要求等级","usable field14 is not equipment level");
Check(catalog.FindAll(new(int.MaxValue,int.MaxValue,int.MaxValue)).Count==0,"unknown tuple empty");Deny(()=>catalog.RequireUnique(new(int.MaxValue,int.MaxValue,int.MaxValue)),"gs_item_tuple_missing");
Deny(()=>GsFullItemCatalog.Load(manifest,new string('0',64),sources),"gs_item_manifest_hash");
var missing=Fixture();missing.Bytes.Remove("settings/item/cap.txt");Deny(()=>Load(missing.Policy,missing.Bytes),"gs_item_manifest_domain");
var corrupt=Fixture();corrupt.Bytes["settings/item/weapon.txt"]=(byte[])sources["settings/item/weapon.txt"].Clone();corrupt.Bytes["settings/item/weapon.txt"][100]^=1;Deny(()=>Load(corrupt.Policy,corrupt.Bytes),"gs_item_full_source_identity");
var blob=Fixture();blob.Policy["tables"]![0]!["gitBlob"]=new string('0',40);Deny(()=>Load(blob.Policy,blob.Bytes),"gs_item_full_source_identity");
var header=Fixture();header.Policy["tables"]![0]!["columns"]![0]="wrong";Deny(()=>Load(header.Policy,header.Bytes),"gs_item_header_columns");
var schema=Fixture();schema.Policy["tables"]![0]!["columns"]![1]="wrong";Deny(()=>Load(schema.Policy,schema.Bytes),"gs_item_table_schema");
const string weapon="settings/item/weapon.txt";
byte[] extra=Encoding.GetEncoding("gb18030").GetBytes(string.Join('\t',fist.Cells)+"\r\n");
foreach(string path in new[]{weapon,"settings/item/usable.txt"})
{var dup=Fixture();Replace(dup.Policy,dup.Bytes,path,sources[path].Concat(extra).ToArray());var duplicate=Load(dup.Policy,dup.Bytes);Check(duplicate.Rows.Count==15711&&duplicate.FindAll(new(0,0,10015)).Count==2,"duplicate retained "+path);Deny(()=>duplicate.RequireUnique(new(0,0,10015)),"gs_item_tuple_ambiguous");}
var columns=Fixture();Replace(columns.Policy,columns.Bytes,weapon,sources[weapon].Concat(Encoding.ASCII.GetBytes("bad\trow\r\n")).ToArray());Deny(()=>Load(columns.Policy,columns.Bytes),"gs_item_row_columns");
var endings=Fixture();Replace(endings.Policy,endings.Bytes,weapon,sources[weapon].Concat(new byte[]{10}).ToArray());Deny(()=>Load(endings.Policy,endings.Bytes),"gs_item_line_endings");
var enc=Fixture();Replace(enc.Policy,enc.Bytes,weapon,sources[weapon].Concat(new byte[]{255,13,10}).ToArray());Deny(()=>Load(enc.Policy,enc.Bytes),"gs_item_encoding");
var repeated=Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(manifest).Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"schemaVersion\": 1",StringComparison.Ordinal));Deny(()=>GsFullItemCatalog.Load(repeated,GsFullItemCatalog.Hash(repeated),sources),"gs_item_duplicate_property");
Check(sources.All(x=>GsFullItemCatalog.Hash(File.ReadAllBytes(Path.Combine(resources,"original",x.Key)))==hashes[x.Key]),"six originals unchanged by negative fixtures");
Check(checks==41,"restored baseline suite contains 41 prior-scope checks");

// Compile and invoke the ACTUAL fetched constructor and pins, not a stand-in.
var original=new CombatTestItemCatalog(resources);
byte[] legacyBytes=File.ReadAllBytes(Path.Combine(resources,"catalog.json"));
Check(GsFullItemCatalog.Hash(legacyBytes)==CombatTestItemPins.CatalogSha256,"actual production catalog equals actual compiled legacy pin");
Check(original.Items.Count==22&&original.Items.SequenceEqual(CombatTestItemPins.Items),"actual legacy constructor retains exactly22 complete finite definitions");
using var legacy=JsonDocument.Parse(legacyBytes);var itemContracts=legacy.RootElement.GetProperty("items").EnumerateArray().ToArray();
Check(itemContracts.Length==22,"manifest has exactly22 records");
var report=new List<object>();
foreach(var pin in original.Items)
{
 var contract=itemContracts.Single(c=>c.GetProperty("genre").GetInt32()==pin.Genre&&c.GetProperty("detail").GetInt32()==pin.Detail&&c.GetProperty("particular").GetInt32()==pin.Particular);
 var cells=contract.GetProperty("sourceCells").EnumerateArray().Select(x=>x.GetString()!).ToArray();
 var provenance=new GsPinnedItemSource(new(pin.Genre,pin.Detail,pin.Particular),"settings/item/"+pin.File,pin.SourceSha256,pin.Line,cells);
 var row=GsPinnedItemSourceVerifier.Verify(catalog,provenance);
 Check(row.Tuple==provenance.Tuple&&row.Cells.SequenceEqual(cells),pin.Key+" whole-directory tuple and every raw source cell");
 Check(contract.GetProperty("file").GetString()==pin.File&&contract.GetProperty("line").GetInt32()==pin.Line&&contract.GetProperty("sourceSha256").GetString()==pin.SourceSha256,pin.Key+" compiled pin and manifest origin agree");
 Check(pin.Name==row.Cells[0]&&pin.Weight==int.Parse(row.Cells[4])&&pin.RequiredLevel==(pin.Genre==0?int.Parse(row.Cells[14]):1)&&pin.MaximumStack==(pin.Genre==0?1:int.Parse(row.Cells[6])),pin.Key+" original family-specific inventory metadata unchanged");
 Check(pin.EquipmentSlot==contract.GetProperty("equipmentSlot").GetInt32()&&!row.CanEquip&&!row.CanUse&&!row.CanGrant,pin.Key+" finite slot untouched and raw directory grants no capability");
 Deny(()=>GsPinnedItemSourceVerifier.Verify(catalog,provenance with{PhysicalLine=pin.Line+1}),"gs_item_pin_identity");
 var altered=(string[])cells.Clone();altered[0]+=" altered";Deny(()=>GsPinnedItemSourceVerifier.Verify(catalog,provenance with{Cells=altered}),"gs_item_pin_cells");
 report.Add(new{pin.Key,pin.File,pin.Line,pin.Name,pin.EquipmentSlot,SourceSha256=pin.SourceSha256,RawRowSha256=row.Origin.RawRowSha256,AllThirtyCellsMatched=true});
}
Console.WriteLine("FINITE22_PROVENANCE "+JsonSerializer.Serialize(report));
Check(original.Items.Count==22&&catalog.Rows.All(r=>!r.CanGrant&&!r.CanEquip&&!r.CanUse),"no finite capability expansion after all lookups");
var stored = new StoredCombatTestItems();
Check(stored.PolicyId==CombatTestItemPolicy.Id&&stored.MaximumWeight==CombatTestItemPolicy.MaximumWeight&&stored.CatalogSha256==CombatTestItemPins.CatalogSha256,"actual Models defaults from actual extracted Policy constants and linked Pins");
string serialized=JsonSerializer.Serialize(stored);var restored=JsonSerializer.Deserialize<StoredCombatTestItems>(serialized)!;
Check(restored.Issued.Count==0&&restored.Grants.Count==0&&restored.Uses.Count==0&&restored.CooldownUntilUnixMs.Count==0&&!restored.DefaultLoadoutApplied,"actual Models empty ledger roundtrip");
try { JsonSerializer.Deserialize<StoredCombatTestItems>("{}"); throw new Exception("missing model fields accepted"); } catch(JsonException) { Check(true,"actual Models require persisted fields"); }
var equipment=new CombatTestEquipmentStats(5,18,36,0,0,0,0);
Check(equipment.WeaponType==5&&equipment.PhysicalMin==18&&equipment.PhysicalMax==36,"actual Models equipment stats record");
Console.WriteLine($"LIVE_SOURCE_ITEM_REGRESSION_PASS checks={checks}; actual legacy22 provenance verified; no Host integration or capability expansion");
