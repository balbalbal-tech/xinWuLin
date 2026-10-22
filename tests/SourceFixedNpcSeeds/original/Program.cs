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
var result=new {status="PASS_READ_ONLY_FIXED_NPC_SEED_PLAN",checks,rejections,records=38,templates=20,names=28,scripts=30,pinnedFiles=42,positiveRegionMembers=36,originalTableDataRows=4952,planIdentitySha256=plan.IdentitySha256,originalGsExecuted=false,luaExecuted=false,engineStarted=false,largePakParsed=false,syntheticRouting=false,runtimeEnabled=false,displayEnabled=false,productionModified=false};
Directory.CreateDirectory(Path.Combine(root,"evidence")); File.WriteAllText(Path.Combine(root,"evidence/test-result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
File.WriteAllText(Path.Combine(root,"evidence/plan-summary.json"),JsonSerializer.Serialize(new {plan.IdentitySha256,plan.ContractVersion,plan.RegionScope,templates=plan.Templates.Select(t=>new{t.PhysicalLine,t.SourceTemplateKey,t.NativeTemplateLookupHash,t.RowSha256,t.IdentitySha256,initialHp=t.Initialization.InitialBaseHpAssignment,initialLevel=t.Initialization.InitialLevelWordAssignment}),seeds=plan.Seeds.Select(s=>new{s.RegionVirtualPath,s.RecordIndex,s.RecordByteOffset,s.RecordByteCount,s.RecordSha256,s.OriginIdentitySha256,s.IdentitySha256,s.InstanceDisplayName,template=s.Template.SourceTemplateKey,s.NativeX,s.NativeY,s.NativeDirection,s.RequestedScript,s.SelectedClientEntry})},new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(result));
