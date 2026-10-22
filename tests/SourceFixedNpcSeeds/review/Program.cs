using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared.SourceWorld.FixedNpcs;
using static Jianxia2.Shared.SourceWorld.FixedNpcs.SourceFixedNpcBytes;

if (args.Length != 1) throw new ArgumentException("Usage: SourceFixedNpcSeeds.Tests <slice-root>");
string root = Path.GetFullPath(args[0]); int checks = 0, rejections = 0;
void Check(bool okay, string label) { if (!okay) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label, string? prefix = null) {
    try { action(); } catch (Exception e) when (e is ArgumentException or FormatException or NotSupportedException) {
        if (prefix is not null && !e.Message.StartsWith(prefix, StringComparison.Ordinal)) throw new Exception("Wrong rejection " + label + ": " + e.Message, e);
        checks++; rejections++; Console.WriteLine("PASS REJECT " + label + " => " + e.GetType().Name + ": " + e.Message); return;
    }
    throw new Exception("FAIL accepted " + label);
}
byte[] ReadInput(JsonElement item) {
    byte[] b = File.ReadAllBytes(Path.Combine(root, item.GetProperty("file").GetString()!));
    if (item.TryGetProperty("gzip", out var zip) && zip.GetBoolean()) { using var gzip = new GZipStream(new MemoryStream(b), CompressionMode.Decompress); using var memory = new MemoryStream(); gzip.CopyTo(memory); return memory.ToArray(); }
    return b;
}
var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "fixtures/source-inputs.json")));
var files = manifest.RootElement.GetProperty("pins").EnumerateArray().ToDictionary(p => p.GetProperty("path").GetString()!, ReadInput, StringComparer.Ordinal);
foreach (var p in manifest.RootElement.GetProperty("pins").EnumerateArray()) {
    byte[] b = files[p.GetProperty("path").GetString()!]; Check(b.Length == p.GetProperty("bytes").GetInt32() && Sha(b) == p.GetProperty("sha256").GetString() && GitBlob(b) == p.GetProperty("gitBlob").GetString(), "real fixture bytes/SHA256/Git blob " + p.GetProperty("path").GetString());
}
New_GsSpawnCatalog ReadCatalog(IReadOnlyDictionary<string, byte[]> input, string? revision = null) {
    var mount = new Recovered_GsFileSource([], input.Select(f => new Recovered_LooseMemoryFile(Gbk.GetBytes(f.Key), f.Value, "pinned-original-fixed-npc-fixture")));
    return New_GsSpawnCatalogReader.Read(mount, 100, revision ?? SourceFixedNpcPlanner.PinnedRevisionSha1);
}
var catalog = ReadCatalog(files);
Check(catalog.TemplateRows.Count == 4952 && catalog.TemplateHeaders.Count == 54, "actual production catalog parses complete original 4952 x 54 table");
Check(catalog.Regions.Count == 540 && catalog.Regions.Count(r => !r.Missing) == 36 && catalog.Regions.Sum(r => r.FixedNpcs.Count) == 38, "real 36 positive region members and 38 original fixed records; 504 missing observations not asserted source absence");
Check(catalog.MapId == 100 && catalog.MapListLine == 9 && catalog.RegionRect == new New_GsSourceRect(76,85,105,102) && catalog.Sorts.Count == 0 && catalog.DynamicRecords.Count == 0, "real map route and zero dynamic NpcSorts, no synthetic shell");
var plan = SourceFixedNpcPlanner.Compile(catalog, files);
Check(plan.Seeds.Count == 38 && plan.Templates.Count == 20 && plan.Seeds.Select(s => s.InstanceDisplayName).Distinct().Count() == 28 && plan.Seeds.Select(s => s.RequestedScript).Distinct().Count() == 30, "38 seeds / 20 source templates / 28 names / 30 requested scripts");
var facts = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "evidence/defaults-fixed-npc-facts.json")));
var factRecords = facts.RootElement.GetProperty("fixedRecords").EnumerateArray().ToDictionary(r => r.GetProperty("recordSha256").GetString()!);
var factTemplates = facts.RootElement.GetProperty("sourceTemplates").EnumerateArray().ToDictionary(t => t.GetProperty("physicalLine").GetInt32());
foreach (var t in plan.Templates) {
    var f = factTemplates[t.PhysicalLine]; var init = t.Initialization;
    Check(t.SourceTemplateKey == f.GetProperty("sourceTemplateKey").GetString() && t.SourceTemplateKeyRawHex == f.GetProperty("keyRawHex").GetString() && t.NativeTemplateLookupHash == f.GetProperty("nativeLookupHash").GetUInt32() && t.NativeTemplateLookupHash == New_GsSpawnCatalogReader.NativeTemplateHash(t.SourceTemplateKey), "line " + t.PhysicalLine + " exact original key/raw/native hash");
    Check(t.RowSha256 == f.GetProperty("rowSha256").GetString() && t.RowSha256 == Sha(Convert.FromHexString(t.OriginalRowHex)) && t.Raw54.Count == 54 && t.Raw54.Select(x => x.RawValue).SequenceEqual(f.GetProperty("raw54Cells").EnumerateArray().Select(x => x.GetString()!)), "line " + t.PhysicalLine + " all 54 raw cells and original row membership");
    Check(t.Raw54.Select(x => x.Header).SequenceEqual(catalog.TemplateHeaders) && t.Raw54[53].RawValue == "" && t.Raw54[47].Header == "BodyRadius" && init.Col48Knowledge.StartsWith("Unknown"), "line " + t.PhysicalLine + " exact headers and empty tail; col48 not silently renamed");
    Check(t.SourceKind == 6 && init.Hp.RawValue == "" && init.Hp.EmptyDefault == 0 && init.Hp.UsedEmptyDefault && init.Hp.LoaderValue == 0 && init.InitialBaseHpAssignment == 1 && init.InitialMaxHpSetterInput == 1 && init.InitialCurrentHpSetterInput == 1, "line " + t.PhysicalLine + " HP empty -> reader0 -> recovered assignment/setter input1");
    Check(init.Level.RawValue == "" && init.Level.LoaderValue == 0 && init.InitialLevelWordAssignment == 0 && init.RespawnFrames.LoaderValue == 0 && init.HpRecoveryGate.LoaderValue == 1 && init.HpRecoveryGate.EmptyDefault == 1, "line " + t.PhysicalLine + " source level0/respawn0/recovery1 defaults distinct");
    Check(init.HpInitializationEvidence.Contains("0x5ad77f") && init.LevelInitializationEvidence.Contains("0x5ad5f0") && init.FutureStateKnowledge.StartsWith("Unknown") && init.AiBehaviorKnowledge.StartsWith("Unknown"), "line " + t.PhysicalLine + " assignments retain finite evidence and future-state unknown");
}
foreach (var seed in plan.Seeds) {
    var f = factRecords[seed.RecordSha256]; var r = f.GetProperty("ReadSource"); var raw = f.GetProperty("ObservedRaw");
    Check(seed.RegionVirtualPath == f.GetProperty("regionVirtualPath").GetString() && seed.RegionSha256 == f.GetProperty("regionSha256").GetString() && seed.RecordIndex == f.GetProperty("recordIndex").GetInt32() && seed.RecordByteOffset == f.GetProperty("recordOffset").GetInt32() && seed.RecordByteCount == f.GetProperty("recordByteCount").GetInt32(), "record " + seed.RecordSha256[..8] + " exact source path/index/offset/length");
    byte[] bytes = files[seed.RegionVirtualPath].AsSpan(seed.RecordByteOffset, seed.RecordByteCount).ToArray();
    Check(Sha(bytes) == seed.RecordSha256 && Hex(bytes) == seed.OriginalRecordHex && seed.TemplateSlot32Hex == r.GetProperty("templateSlot32Hex").GetString() && seed.InstanceDisplayNameSlot32Hex == r.GetProperty("displayNameSlot32Hex").GetString(), "record " + seed.RecordSha256[..8] + " exact owned record and 32-byte slots");
    Check(seed.InstanceDisplayName == r.GetProperty("displayName").GetString() && seed.InstanceDisplayNameRawHex == r.GetProperty("displayNameCStringHex").GetString() && seed.NativeInstanceDisplayNameHash == r.GetProperty("nativeDisplayNameHash").GetUInt32() && seed.Template.SourceTemplateKey == r.GetProperty("templateKey").GetString(), "record " + seed.RecordSha256[..8] + " independent instance name and source template");
    Check(seed.NativeX == r.GetProperty("nativeX").GetInt32() && seed.NativeY == r.GetProperty("nativeY").GetInt32() && seed.NativeDirection is null && seed.Raw72 == raw.GetProperty("raw72").GetUInt16() && seed.Raw74 == raw.GetProperty("raw74").GetUInt16() && seed.Raw76 == raw.GetProperty("raw76").GetUInt16(), "record " + seed.RecordSha256[..8] + " native XY unchanged; direction unknown; raw words uninterpreted");
    Check(seed.RequestedScript == r.GetProperty("script").GetString() && seed.RequestedScriptCStringHex == r.GetProperty("scriptCStringHex").GetString() && seed.RequestedScriptPayloadHex == r.GetProperty("scriptPayloadIncludingNulHex").GetString() && seed.ScriptLengthWord == r.GetProperty("scriptLengthWord").GetUInt16(), "record " + seed.RecordSha256[..8] + " original requested script and full payload retained");
    Check(seed.ScriptRegistryKnowledge.StartsWith("Unknown") && seed.RecoveredKindOverrideSentinel == 16 && seed.LevelOverrideOperandInAuditedChain is null && seed.HpOverrideOperandInAuditedChain is null && seed.OverrideEvidenceScope.Contains("not a whole-program invariant"), "record " + seed.RecordSha256[..8] + " no invented script success or level override");
    Check(ReferenceEquals(seed.Template, plan.Templates.Single(t => t.IdentitySha256 == seed.Template.IdentitySha256)), "record " + seed.RecordSha256[..8] + " source-identity template interned without merging instances");
}
var pawns = plan.Seeds.Where(s => s.Template.SourceTemplateKey == "中原当铺老板").ToArray();
Check(pawns.Length == 5 && pawns.Select(s => s.Template.IdentitySha256).Distinct().Count() == 1 && pawns.Select(s => s.OriginIdentitySha256).Distinct().Count() == 5 && pawns.Select(s => s.InstanceDisplayName).Distinct().Count() == 5 && pawns.Select(s => s.RequestedScript).Distinct().Count() == 5, "one pawn source template preserves five separate names/scripts/origins");
foreach (var c in plan.Seeds.Select(s => s.Capabilities).Concat(plan.Templates.Select(t => t.Capabilities)).Append(plan.Capabilities))
    Check(typeof(SourceFixedNpcCapabilities).GetProperties().All(p => p.PropertyType == typeof(bool) && (bool)p.GetValue(c)! == false), "all runtime/display/combat/dialogue/shop/script/AI/quest/drop/respawn/write capabilities false");
Check(plan.SelectedClientEntry is null && plan.Seeds.All(s => s.SelectedClientEntry is null) && plan.Templates.All(t => t.SelectedClientEntry is null), "all resource selections null");
Check(SourceFixedNpcPlanner.Compile(catalog, files.Reverse().ToDictionary(p => p.Key,p => p.Value, StringComparer.Ordinal)).IdentitySha256 == plan.IdentitySha256, "deterministic identities independent of caller dictionary ordering");

// Adversarial catalog metadata is deliberately built with reflection only in tests. Public factory must still
// reject it even though the caller can provide self-consistent hashes or parser-created objects from wrong data.
T Construct<T>(params object?[] args) => (T)typeof(T).GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance).Single().Invoke(args);
New_GsFixedNpc Fixed(New_GsFixedNpc o, int? index=null, int? offset=null, string? hash=null, New_GsTemplateReference? template=null, string? name=null, int? x=null, ushort? raw76=null, string? script=null, string? hex=null) =>
    Construct<New_GsFixedNpc>(index??o.Index,offset??o.FileOffset,hash??o.RecordSha256,template??o.Template,name??o.DisplayName,x??o.X,o.Y,o.Raw72,o.Raw74,raw76??o.Raw76,script??o.Script,hex??o.ScriptRawHex);
New_GsRegionCatalog Region(New_GsRegionCatalog o, New_GsFixedNpc[]? records=null, uint[]? header=null, int? x=null, string? path=null) =>
    Construct<New_GsRegionCatalog>(x??o.X,o.Y,path??o.VirtualPath,o.Source,o.DirectoryWords.ToArray(),header??o.NpcHeaderWords.ToArray(),records??o.FixedNpcs.ToArray());
New_GsSpawnCatalog Catalog(New_GsRegionCatalog[]? regions=null, string[]? headers=null, New_GsTemplateRow[]? rows=null, string? revision=null, int? map=null, New_GsCatalogSource[]? sources=null) =>
    Construct<New_GsSpawnCatalog>(revision??catalog.RevisionLabel,map??catalog.MapId,catalog.MapStem,catalog.MapListLine,catalog.RegionRect,sources??catalog.Sources.ToArray(),headers??catalog.TemplateHeaders.ToArray(),rows??catalog.TemplateRows.ToArray(),catalog.DatHeaderWords.ToArray(),catalog.Sorts.ToArray(),catalog.DynamicRecords.ToArray(),regions??catalog.Regions.ToArray(),catalog.Diagnostics.ToArray());
var firstRegion = catalog.Regions.First(r => r.FixedNpcs.Count > 0); var firstRecord = firstRegion.FixedNpcs[0];
New_GsSpawnCatalog WithFixed(New_GsFixedNpc npc) => Catalog(regions:catalog.Regions.Select(r => r == firstRegion ? Region(r, records:r.FixedNpcs.Select((n,i)=> i == 0 ? npc : n).ToArray()) : r).ToArray());
void RejectFixed(New_GsFixedNpc npc, string label, string prefix) => Reject(()=>SourceFixedNpcPlanner.Compile(WithFixed(npc),files),label,prefix);
Dictionary<string,byte[]> AlterFiles(string path, Func<byte[],byte[]> change) => files.ToDictionary(p=>p.Key,p=>p.Key == path ? change(p.Value.ToArray()) : p.Value, StringComparer.Ordinal);
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(revision:new string('1',40)),files),"wrong revision", "source_fixed_npc_catalog_identity");
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(map:105),files),"wrong map", "source_fixed_npc_catalog_identity");
var wrongHeader = catalog.TemplateHeaders.ToArray(); wrongHeader[47] = "ExecutableScript";
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(headers:wrongHeader),files),"forged col48 header", "source_fixed_npc_catalog_headers");
wrongHeader = catalog.TemplateHeaders.ToArray(); wrongHeader[53] = "changed";
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(headers:wrongHeader),files),"forged last header", "source_fixed_npc_catalog_headers");
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,AlterFiles(SourceFixedNpcPlanner.TablePath,b=>{b[0]^=1;return b;})),"wrong header bytes with original catalog hash", "source_fixed_npc_file_pin:");
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,AlterFiles(SourceFixedNpcPlanner.TablePath,b=>b[..^1])),"truncated full table witness", "source_fixed_npc_file_length:");
var selfConsistent = AlterFiles(SourceFixedNpcPlanner.TablePath,b=>{var at=Array.IndexOf(b,(byte)'6',70000);b[at]=(byte)'7';return b;});
Reject(()=>SourceFixedNpcPlanner.Compile(ReadCatalog(selfConsistent),selfConsistent),"wrong table with freshly computed catalog hash is still not the source pin", "source_fixed_npc_file_pin:");
var missing = new Dictionary<string,byte[]>(files); missing.Remove(firstRegion.VirtualPath);
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,missing),"missing original region witness", "source_fixed_npc_witness_file_set");
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,AlterFiles(firstRegion.VirtualPath,b=>{b[firstRecord.FileOffset+64]^=1;return b;})),"changed record bytes with unchanged caller hash", "source_fixed_npc_file_pin:");
var forgedRegion = AlterFiles(firstRegion.VirtualPath,b=>{b[firstRecord.FileOffset+64]^=1;return b;});
Reject(()=>SourceFixedNpcPlanner.Compile(ReadCatalog(forgedRegion),forgedRegion),"forged coordinate plus recomputed region/record hashes", "source_fixed_npc_file_pin:");
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,AlterFiles(firstRegion.VirtualPath,b=>b[..^1])),"truncated original region witness", "source_fixed_npc_file_length:");
RejectFixed(Fixed(firstRecord,offset:firstRecord.FileOffset+1),"wrong claimed record byte offset","source_fixed_npc_catalog_record_location_hash");
RejectFixed(Fixed(firstRecord,index:1),"wrong claimed record index","source_fixed_npc_catalog_record_location_hash");
RejectFixed(Fixed(firstRecord,hash:new string('0',64)),"wrong claimed record hash","source_fixed_npc_catalog_record_location_hash");
RejectFixed(Fixed(firstRecord,name:"冒名"),"wrong name with valid record hash","source_fixed_npc_catalog_record_values");
RejectFixed(Fixed(firstRecord,script:"\\script\\wrong.lua"),"wrong requested script with valid record hash","source_fixed_npc_catalog_record_values");
RejectFixed(Fixed(firstRecord,hex:"00"),"wrong full script bytes with valid record hash","source_fixed_npc_catalog_record_values");
RejectFixed(Fixed(firstRecord,x:firstRecord.X+1),"wrong native X claim","source_fixed_npc_catalog_record_values");
RejectFixed(Fixed(firstRecord,raw76:2),"wrong raw word claim","source_fixed_npc_catalog_record_values");
var unknown = Construct<New_GsTemplateReference>(firstRecord.Template.RawKey,firstRecord.Template.RawKeyHash,New_GsTemplateResolution.Unknown,Array.Empty<New_GsTemplateRow>());
RejectFixed(Fixed(firstRecord,template:unknown),"unknown template reference","source_fixed_npc_catalog_unresolved_template");
var originalRow = firstRecord.Template.UniqueRow!; var forgedCells = originalRow.Cells.ToArray(); forgedCells[4] = "7";
var forgedRow = Construct<New_GsTemplateRow>(originalRow.PhysicalLine,Sha(Gbk.GetBytes(string.Join('\t',forgedCells))),forgedCells,originalRow.NativeLookupHash);
var forgedRef = Construct<New_GsTemplateReference>(firstRecord.Template.RawKey,firstRecord.Template.RawKeyHash,New_GsTemplateResolution.Unique,new[]{forgedRow});
RejectFixed(Fixed(firstRecord,template:forgedRef),"forged row raw plus self-consistent row hash","source_fixed_npc_catalog_row_membership");
var badLineRow = Construct<New_GsTemplateRow>(originalRow.PhysicalLine+1,originalRow.RawRowSha256,originalRow.Cells.ToArray(),originalRow.NativeLookupHash);
RejectFixed(Fixed(firstRecord,template:Construct<New_GsTemplateReference>(firstRecord.Template.RawKey,firstRecord.Template.RawKeyHash,New_GsTemplateResolution.Unique,new[]{badLineRow})),"wrong template physical line","source_fixed_npc_catalog_row_membership");
var badHashRow = Construct<New_GsTemplateRow>(originalRow.PhysicalLine,originalRow.RawRowSha256,originalRow.Cells.ToArray(),originalRow.NativeLookupHash+1);
RejectFixed(Fixed(firstRecord,template:Construct<New_GsTemplateReference>(firstRecord.Template.RawKey,firstRecord.Template.RawKeyHash,New_GsTemplateResolution.Unique,new[]{badHashRow})),"wrong template native hash","source_fixed_npc_catalog_row_membership");
var ambiguous = Construct<New_GsTemplateReference>(firstRecord.Template.RawKey,firstRecord.Template.RawKeyHash,New_GsTemplateResolution.AmbiguousHash,new[]{originalRow,originalRow});
RejectFixed(Fixed(firstRecord,template:ambiguous),"ambiguous template reference","source_fixed_npc_catalog_unresolved_template");
var actualRegions = catalog.Regions.ToArray(); actualRegions[Array.IndexOf(actualRegions,firstRegion)] = Region(firstRegion,header:[99,0,0]);
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(regions:actualRegions),files),"wrong region section header count","source_fixed_npc_catalog_region_header");

// Test the exact internal byte parser separately. Public source pins intentionally reject modified fixtures first;
// these are negative structural/parser tests, not new accepted source observations or claims of native equivalence.
byte[] originalRecord = Convert.FromHexString(plan.Seeds[0].OriginalRecordHex);
void BadRecord(Action<byte[]> mutate,string label,string code) {var b=originalRecord.ToArray();mutate(b);Reject(()=>ParseRecord(b),label,"source_fixed_npc_"+code);}
BadRecord(b=>{Array.Clear(b,32,32);b[32]=0x81;},"bad GBK name orphan lead byte","invalid_gbk");
BadRecord(b=>{Array.Fill(b,(byte)65,32,32);},"unterminated 32-byte name","name_unterminated_or_empty");
BadRecord(b=>{b[63]=65;},"nonzero name padding","name_nonzero_padding");
BadRecord(b=>{Array.Clear(b,32,32);},"empty instance name","name_unterminated_or_empty");
BadRecord(b=>{Array.Clear(b,0,32);b[0]=0x81;},"bad GBK key orphan lead byte","invalid_gbk");
BadRecord(b=>{b[^2]=0x81;},"bad GBK script orphan lead byte","invalid_gbk");
BadRecord(b=>{b[^1]=65;},"unterminated script payload","script_terminator");
BadRecord(b=>{b[82]=0;},"script embedded NUL plus tail rejected conservatively","script_terminator");
Reject(()=>ParseRecord(originalRecord.AsSpan(0,79)),"truncated record prefix","source_fixed_npc_record_truncated_prefix");
Reject(()=>ParseRecord(originalRecord.AsSpan(0,originalRecord.Length-1)),"truncated record tail","source_fixed_npc_record_length");
foreach(int length in new[]{0,80,127,128}) {
    byte[] b=new byte[80+length];originalRecord.AsSpan(0,80).CopyTo(b);BinaryPrimitives.WriteUInt16LittleEndian(b.AsSpan(78),(ushort)length);
    Reject(()=>ParseRecord(b),"NEW conservative script bound length "+length,"source_fixed_npc_script_new_profile_length");
}
byte[] boundary = new byte[159]; originalRecord.AsSpan(0,80).CopyTo(boundary); BinaryPrimitives.WriteUInt16LittleEndian(boundary.AsSpan(78),79); Array.Fill(boundary,(byte)65,80,78);
Check(ParseRecord(boundary).ScriptLength==79,"exact parser accepts NEW max79 ASCII payload including terminal NUL; not source fixture");
var badRegion = files[firstRegion.VirtualPath].ToArray(); BinaryPrimitives.WriteUInt32LittleEndian(badRegion.AsSpan(24),uint.MaxValue);
Reject(()=>ParseRegion(badRegion),"region section out of bounds","source_fixed_npc_region_section_bounds");
var trimmedRegion = files[firstRegion.VirtualPath][..^1];
Reject(()=>ParseRegion(trimmedRegion),"region truncation detected by structural parser","source_fixed_npc_region_section_bounds");
foreach(var pair in new[]{("",0,0),("",1,1),("0",0,0),("-1",0,-1),("7",0,7),("+001",0,1)})
    Check(LoadInteger(pair.Item1,pair.Item2)==pair.Item3,"loader scalar explicit boundary "+JsonSerializer.Serialize(pair));
foreach(string invalid in new[]{" "," 1","1 ","+","1.0","１２","2147483648","-2147483649"})
    Reject(()=>LoadInteger(invalid,0),"NEW nonempty strict scalar rejects "+JsonSerializer.Serialize(invalid),"source_fixed_npc_invalid_integer");
foreach(int hp in new[]{-3,0,1,9}) {
    var fields=plan.Templates[0].Raw54.Select(f=>new SourceFixedNpcRawField(f.Column,f.Header,f.Column==5 ? hp.ToString(System.Globalization.CultureInfo.InvariantCulture) : f.RawValue)).ToArray();
    var init=new SourceFixedNpcInitialization(fields); Check(!init.Hp.UsedEmptyDefault && init.Hp.LoaderValue==hp && init.InitialBaseHpAssignment==(hp<=0?1:hp),"internal recovered HP assignment branch explicit "+hp+"; not accepted pinned source template");
}

var immutableInput = files.ToDictionary(p=>p.Key,p=>p.Value.ToArray(),StringComparer.Ordinal); var immutablePlan = SourceFixedNpcPlanner.Compile(catalog,immutableInput);
string digest=immutablePlan.IdentitySha256,recordHex=immutablePlan.Seeds[0].OriginalRecordHex; foreach(var b in immutableInput.Values) Array.Fill(b,(byte)0);
Check(immutablePlan.IdentitySha256==digest && immutablePlan.Seeds[0].OriginalRecordHex==recordHex && immutablePlan.Templates.All(t=>t.SourceKind==6),"no alias to caller byte arrays after compile");
Reject(()=>((IList<SourceFixedNpcSeed>)plan.Seeds)[0]=plan.Seeds[1],"seed collection immutable");
Reject(()=>((IList<SourceFixedNpcTemplateSeed>)plan.Templates)[0]=plan.Templates[1],"template collection immutable");
Reject(()=>((IList<SourceFixedNpcRawField>)plan.Templates[0].Raw54)[0]=plan.Templates[0].Raw54[1],"Raw54 collection immutable");
Reject(()=>((IList<uint>)plan.Seeds[0].RegionDirectoryWords)[0]=0,"region directory collection immutable");
foreach(var t in new[]{typeof(SourceFixedNpcPlan),typeof(SourceFixedNpcTemplateSeed),typeof(SourceFixedNpcSeed),typeof(SourceFixedNpcRawField),typeof(SourceFixedNpcLoadedScalar),typeof(SourceFixedNpcInitialization),typeof(SourceFixedNpcCapabilities)}) {
    Check(t.GetProperties().All(p=>p.SetMethod is null),t.Name+" public properties are get-only");
    Check(t.GetConstructors().Length==0,t.Name+" cannot be publicly constructed from caller claims");
    Check(t.GetProperties().All(p=>!p.PropertyType.IsArray && p.PropertyType!=typeof(Memory<byte>) && p.PropertyType!=typeof(ReadOnlyMemory<byte>)),t.Name+" does not expose castable byte arrays");
}
Check(typeof(SourceFixedNpcPlanner).Assembly.GetReferencedAssemblies().All(a=>a.Name is not ("Jianxia2.Shared" or "Jianxia2.BusinessHost")),"new slice does not reference legacy template/wire/runtime assemblies");
Console.WriteLine($"REVIEW BASELINE checks={checks} rejections={rejections}");
int reviewBaseChecks=checks,reviewBaseRejections=rejections;
foreach (var pin in Gs100FixedNpcEvidence.Files)
    Reject(()=>SourceFixedNpcPlanner.Compile(catalog,AlterFiles(pin.Path,b=>{b[b.Length/2]^=1;return b;})),"REVIEW hard-pin bitflip "+pin.Path,"source_fixed_npc_file_pin:");
var extras=new Dictionary<string,byte[]>(files){{"\\unreviewed",[]}};
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,extras),"REVIEW extra witness","source_fixed_npc_witness_file_set");
var replacement=new Dictionary<string,byte[]>(files);replacement.Remove(firstRegion.VirtualPath);replacement.Add("\\replacement",files[firstRegion.VirtualPath]);
Reject(()=>SourceFixedNpcPlanner.Compile(catalog,replacement),"REVIEW same-count wrong witness key","source_fixed_npc_missing_witness:");
New_GsFixedNpc ChangeFields(int? y=null,ushort? raw72=null,ushort? raw74=null,New_GsTemplateReference? reference=null) =>
    Construct<New_GsFixedNpc>(firstRecord.Index,firstRecord.FileOffset,firstRecord.RecordSha256,reference??firstRecord.Template,firstRecord.DisplayName,firstRecord.X,y??firstRecord.Y,raw72??firstRecord.Raw72,raw74??firstRecord.Raw74,firstRecord.Raw76,firstRecord.Script,firstRecord.ScriptRawHex);
RejectFixed(ChangeFields(y:firstRecord.Y+1),"REVIEW forged Y","source_fixed_npc_catalog_record_values");
RejectFixed(ChangeFields(raw72:(ushort)(firstRecord.Raw72^1)),"REVIEW forged raw72","source_fixed_npc_catalog_record_values");
RejectFixed(ChangeFields(raw74:(ushort)(firstRecord.Raw74^1)),"REVIEW forged raw74","source_fixed_npc_catalog_record_values");
RejectFixed(ChangeFields(reference:Construct<New_GsTemplateReference>(firstRecord.Template.RawKey+"x",firstRecord.Template.RawKeyHash,New_GsTemplateResolution.Unique,new[]{originalRow})),"REVIEW forged template key","source_fixed_npc_catalog_record_template");
RejectFixed(ChangeFields(reference:Construct<New_GsTemplateReference>(firstRecord.Template.RawKey,firstRecord.Template.RawKeyHash^1,New_GsTemplateResolution.Unique,new[]{originalRow})),"REVIEW forged template hash","source_fixed_npc_catalog_record_template");
var wrongDir=firstRegion.DirectoryWords.ToArray();wrongDir[4]^=1;
var dirRegion=Construct<New_GsRegionCatalog>(firstRegion.X,firstRegion.Y,firstRegion.VirtualPath,firstRegion.Source,wrongDir,firstRegion.NpcHeaderWords.ToArray(),firstRegion.FixedNpcs.ToArray());
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(regions:catalog.Regions.Select(r=>r==firstRegion?dirRegion:r).ToArray()),files),"REVIEW forged directory","source_fixed_npc_catalog_region_header");
var forgedSrc=firstRegion.Source! with{ContentSha256=new string('f',64)};
var srcRegion=Construct<New_GsRegionCatalog>(firstRegion.X,firstRegion.Y,firstRegion.VirtualPath,forgedSrc,firstRegion.DirectoryWords.ToArray(),firstRegion.NpcHeaderWords.ToArray(),firstRegion.FixedNpcs.ToArray());
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(regions:catalog.Regions.Select(r=>r==firstRegion?srcRegion:r).ToArray()),files),"REVIEW forged region source pin","source_fixed_npc_catalog_region_source");
Reject(()=>SourceFixedNpcPlanner.Compile(Catalog(regions:catalog.Regions.Select(r=>r==firstRegion?Region(r,x:r.X+1):r).ToArray()),files),"REVIEW forged region X","source_fixed_npc_catalog_region_source");
Check(SourceFixedNpcPlanner.Compile(WithFixed(Fixed(firstRecord,hex:firstRecord.ScriptRawHex.ToUpperInvariant())),files).IdentitySha256==plan.IdentitySha256,"REVIEW same bytes uppercase hex remains identical output");
Reject(()=>((IList<uint>)plan.Seeds[0].FixedSectionHeaderWords)[0]=0,"REVIEW fixed header collection immutable");
Reject(()=>((System.Collections.IList)plan.Seeds).Clear(),"REVIEW nongeneric collection immutable");
byte[] ScriptSized(int len) { var b=new byte[80+len];originalRecord.AsSpan(0,80).CopyTo(b);BinaryPrimitives.WriteUInt16LittleEndian(b.AsSpan(78),(ushort)len);if(len>1) Array.Fill(b,(byte)'z',80,len-1);return b; }
Reject(()=>ParseRecord(ScriptSized(1)),"REVIEW size1 NUL-only script rejected","source_fixed_npc_script_empty");
Check(ParseRecord(ScriptSized(2)).Script=="z","REVIEW minimum nonempty script accepted");
BadRecord(b=>Array.Fill(b,(byte)'K',0,32),"REVIEW unterminated key","template_unterminated_or_empty");
BadRecord(b=>b[31]=1,"REVIEW nonzero key padding","template_nonzero_padding");
BadRecord(b=>Array.Clear(b,0,32),"REVIEW empty key","template_unterminated_or_empty");
BadRecord(b=>{Array.Clear(b,32,32);b[32]=0x81;b[33]=0x30;},"REVIEW invalid GBK trail","invalid_gbk");
void MutateRegion(Action<byte[]> change,string label,string code){var b=files[firstRegion.VirtualPath].ToArray();change(b);Reject(()=>ParseRegion(b),"REVIEW "+label,"source_fixed_npc_"+code);}
int sectionPos=4+(int)BinaryPrimitives.ReadUInt32LittleEndian(files[firstRegion.VirtualPath])*8+(int)BinaryPrimitives.ReadUInt32LittleEndian(files[firstRegion.VirtualPath].AsSpan(20));
MutateRegion(b=>BinaryPrimitives.WriteUInt32LittleEndian(b,65),"directory count65","region_directory_count");
MutateRegion(b=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(sectionPos),0),"fixed count0","region_fixed_count");
MutateRegion(b=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(sectionPos),1001),"fixed count1001","region_fixed_count");
MutateRegion(b=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(sectionPos),2),"count overflows exact section","region_record_prefix_truncated");
MutateRegion(b=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(24),11),"fixed header size11","region_fixed_header");
var overlap=files[firstRegion.VirtualPath].ToArray();Array.Copy(overlap,20,overlap,4,8);
Reject(()=>ParseRegion(overlap),"REVIEW overlap sections","source_fixed_npc_region_section_overlap");
var invalidTable=files[SourceFixedNpcPlanner.TablePath].ToArray();invalidTable[Array.IndexOf(invalidTable,(byte)10)-1]=(byte)'x';
Reject(()=>ParseTable(invalidTable),"REVIEW table non-CRLF","source_fixed_npc_table_crlf");
foreach(int lvl in new[]{0,1,ushort.MaxValue}) {var fs=plan.Templates[0].Raw54.Select(f=>new SourceFixedNpcRawField(f.Column,f.Header,f.Column==40?lvl.ToString():f.RawValue)).ToArray();Check(new SourceFixedNpcInitialization(fs).InitialLevelWordAssignment==lvl,"REVIEW exact level WORD "+lvl);}
foreach(int lvl in new[]{-1,65536}) {var fs=plan.Templates[0].Raw54.Select(f=>new SourceFixedNpcRawField(f.Column,f.Header,f.Column==40?lvl.ToString():f.RawValue)).ToArray();Reject(()=>new SourceFixedNpcInitialization(fs),"REVIEW strict level domain "+lvl,"source_fixed_npc_level_new_strict_word_domain");}
// Non-selected caller metadata is not an output authority. Prove it cannot affect the byte-derived plan.
var unused=catalog.TemplateRows.First(r=>!plan.Templates.Any(t=>t.PhysicalLine==r.PhysicalLine));var unusedCells=unused.Cells.ToArray();unusedCells[0]="FORGED_UNUSED";
var unusedRow=Construct<New_GsTemplateRow>(unused.PhysicalLine,new string('0',64),unusedCells,0U);
Check(SourceFixedNpcPlanner.Compile(Catalog(rows:catalog.TemplateRows.Select(r=>r==unused?unusedRow:r).ToArray()),files).IdentitySha256==plan.IdentitySha256,"REVIEW unused caller row cannot influence selected byte-derived plan");
Check(NativeHash(Convert.FromHexString(""))==0U,"REVIEW independent signed-byte hash vector 0");
Check(NativeHash(Convert.FromHexString("41"))==3989549047U,"REVIEW independent signed-byte hash vector 1");
Check(NativeHash(Convert.FromHexString("61"))==3989549047U,"REVIEW independent signed-byte hash vector 2");
Check(NativeHash(Convert.FromHexString("8140"))==3989506569U,"REVIEW independent signed-byte hash vector 3");
Check(NativeHash(Convert.FromHexString("ffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffff"))==452025411U,"REVIEW independent signed-byte hash vector 4");
Check(NativeHash(Convert.FromHexString("4a49a857579ccd8322b8e9e05392bb4e349b0b4afd1b060a49e36ee82312"))==2580815656U,"REVIEW independent signed-byte hash vector 5");
Check(NativeHash(Convert.FromHexString("5fb30a303ab080fb1f713b478c818e4dc04cda853dc23c4e345928"))==2333458169U,"REVIEW independent signed-byte hash vector 6");
Check(NativeHash(Convert.FromHexString("35b7c9f51b43d335"))==247373320U,"REVIEW independent signed-byte hash vector 7");
Check(NativeHash(Convert.FromHexString("e566d7d0fc0632d988f6c0ed315c3f0bd4156773426a5024923602f959a05a"))==3377039963U,"REVIEW independent signed-byte hash vector 8");
Check(NativeHash(Convert.FromHexString("8748868ad21b833aadb32bc0d9e0"))==959416651U,"REVIEW independent signed-byte hash vector 9");
Check(NativeHash(Convert.FromHexString("79e88aed37278274"))==922558328U,"REVIEW independent signed-byte hash vector 10");
Check(NativeHash(Convert.FromHexString("9df6ea4c9401491cc5d88ec071ff215c7789"))==3417403551U,"REVIEW independent signed-byte hash vector 11");
Check(NativeHash(Convert.FromHexString("89a8ed62c3ff83ef4bc2dd"))==1970631499U,"REVIEW independent signed-byte hash vector 12");
Check(NativeHash(Convert.FromHexString("26b8706a0996659f010acaf96366267934f18fd4b911ab45dc"))==690379685U,"REVIEW independent signed-byte hash vector 13");
Check(NativeHash(Convert.FromHexString("b8ea1136cad847d87dddc9156fe675f965"))==2465520942U,"REVIEW independent signed-byte hash vector 14");
Check(NativeHash(Convert.FromHexString("f89c56ff75fcf395110d9d9d07"))==2613489173U,"REVIEW independent signed-byte hash vector 15");
Check(NativeHash(Convert.FromHexString("63912f362c34"))==814320269U,"REVIEW independent signed-byte hash vector 16");
Check(NativeHash(Convert.FromHexString("f33056e68377319ca0fd6021f9a08d15"))==2340971157U,"REVIEW independent signed-byte hash vector 17");
Check(NativeHash(Convert.FromHexString("cd294989e3120e"))==2756075388U,"REVIEW independent signed-byte hash vector 18");
Check(NativeHash(Convert.FromHexString("efc45546a62e8490a87be3c1de2c6fe79edd1372417bd46166dc8a31ad"))==4029601020U,"REVIEW independent signed-byte hash vector 19");
Check(NativeHash(Convert.FromHexString("4568a7f919aafad040a19c6683fa37"))==3504545343U,"REVIEW independent signed-byte hash vector 20");
Check(NativeHash(Convert.FromHexString("6fbc6cdad5104c59b2ea0178078ee44d37c958e8fa98befa54f2c74c7b"))==592897633U,"REVIEW independent signed-byte hash vector 21");
Check(NativeHash(Convert.FromHexString("ba"))==2452902681U,"REVIEW independent signed-byte hash vector 22");
Check(NativeHash(Convert.FromHexString("a7407e3f9033fae3070c2a9c5e0a3a0a37aca204527d"))==4033686879U,"REVIEW independent signed-byte hash vector 23");
Check(NativeHash(Convert.FromHexString("a451dc367bbc054d5c3f403be47fddab17"))==2956060115U,"REVIEW independent signed-byte hash vector 24");
Check(NativeHash(Convert.FromHexString("e4516522b3a423dc30c67fe6af33e1dee809f0502decc9"))==2696007511U,"REVIEW independent signed-byte hash vector 25");
Check(NativeHash(Convert.FromHexString("dcfd0be09c2339fc08cd833ada2e737732cf772fb1731a6e01"))==652229668U,"REVIEW independent signed-byte hash vector 26");
Check(NativeHash(Convert.FromHexString("ece15b3ca9e8ecc3d1668a"))==400341902U,"REVIEW independent signed-byte hash vector 27");
Check(NativeHash(Convert.FromHexString("b0e789d04c1cfadb8d81fb75299346c4d3ee"))==1792342794U,"REVIEW independent signed-byte hash vector 28");
Check(NativeHash(Convert.FromHexString("b35087309f9c69e107ddc7369e8f0d55"))==3047610569U,"REVIEW independent signed-byte hash vector 29");
Check(NativeHash(Convert.FromHexString("a96738d62562bf74817a85"))==4229159323U,"REVIEW independent signed-byte hash vector 30");
Check(NativeHash(Convert.FromHexString("b25d8c6682d2cedf98415c7b985f810d2324afa7dce28dfdac9ada8d52"))==850287221U,"REVIEW independent signed-byte hash vector 31");
Check(NativeHash(Convert.FromHexString("b9889495b565b23d2337d28b0fab89d5a252d73fb6"))==1123197536U,"REVIEW independent signed-byte hash vector 32");
Check(NativeHash(Convert.FromHexString("51c85df83d8c3ad1cf91fb8cb0dd"))==2024569367U,"REVIEW independent signed-byte hash vector 33");
Check(NativeHash(Convert.FromHexString("b9846df9781fba89"))==1324076024U,"REVIEW independent signed-byte hash vector 34");
Check(NativeHash(Convert.FromHexString("eb37a01fa350920fe2f180"))==3654771925U,"REVIEW independent signed-byte hash vector 35");
Check(NativeHash(Convert.FromHexString("acb57c65fd14b187"))==3923104002U,"REVIEW independent signed-byte hash vector 36");
Check(NativeHash(Convert.FromHexString("a5ed2be685"))==2590928518U,"REVIEW independent signed-byte hash vector 37");
Check(NativeHash(Convert.FromHexString("d66718b472e3cefcaecbbf0b83cf50be4b2f1a8d8cb2d509e245"))==2184870874U,"REVIEW independent signed-byte hash vector 38");
Check(NativeHash(Convert.FromHexString("282c8b3b8b497a36"))==4010349519U,"REVIEW independent signed-byte hash vector 39");
Console.WriteLine($"REVIEW EXTRA checks={checks-reviewBaseChecks} rejections={rejections-reviewBaseRejections}");

var result=new {status="PASS_READ_ONLY_FIXED_NPC_SEED_PLAN",checks,rejections,records=38,templates=20,names=28,scripts=30,pinnedFiles=42,positiveRegionMembers=36,originalTableDataRows=4952,planIdentitySha256=plan.IdentitySha256,originalGsExecuted=false,luaExecuted=false,engineStarted=false,largePakParsed=false,syntheticRouting=false,runtimeEnabled=false,displayEnabled=false,productionModified=false};
Directory.CreateDirectory(Path.Combine(root,"evidence")); File.WriteAllText(Path.Combine(root,"evidence/test-result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
File.WriteAllText(Path.Combine(root,"evidence/plan-summary.json"),JsonSerializer.Serialize(new {plan.IdentitySha256,plan.ContractVersion,plan.RegionScope,templates=plan.Templates.Select(t=>new{t.PhysicalLine,t.SourceTemplateKey,t.NativeTemplateLookupHash,t.RowSha256,t.IdentitySha256,initialHp=t.Initialization.InitialBaseHpAssignment,initialLevel=t.Initialization.InitialLevelWordAssignment}),seeds=plan.Seeds.Select(s=>new{s.RegionVirtualPath,s.RecordIndex,s.RecordByteOffset,s.RecordByteCount,s.RecordSha256,s.OriginIdentitySha256,s.IdentitySha256,s.InstanceDisplayName,template=s.Template.SourceTemplateKey,s.NativeX,s.NativeY,s.NativeDirection,s.RequestedScript,s.SelectedClientEntry})},new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(result));
