using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

if (args.Length != 1) throw new ArgumentException("Usage: SourceCombatDataBinding.Tests <slice-root>");
string root = Path.GetFullPath(args[0]); int checks = 0;
void Check(bool okay, string label) { if (!okay) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label, string? exactPrefix = null)
{
    try { action(); }
    catch (Exception error) when (error is ArgumentException or FormatException or NotSupportedException) {
        if (exactPrefix is not null && !error.Message.StartsWith(exactPrefix, StringComparison.Ordinal))
            throw new Exception("Wrong rejection for " + label + ": " + error.Message, error);
        checks++; Console.WriteLine("PASS REJECT " + label + " => " + error.GetType().Name + ": " + error.Message); return;
    }
    throw new Exception("FAIL accepted " + label);
}
string Sha(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] original;
using (var gzip = new GZipStream(File.OpenRead(Path.Combine(root, "fixtures/npcs.original.txt.gz")), CompressionMode.Decompress))
using (var memory = new MemoryStream()) { gzip.CopyTo(memory); original = memory.ToArray(); }
Check(original.Length == 699994 && Sha(original) == SourceCombatDataBinding.PinnedTableSha256, "real original table bytes and fixed SHA");
Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob " + original.Length + "\0").Concat(original).ToArray())).ToLowerInvariant() == SourceCombatDataBinding.PinnedTableGitBlob, "original Git blob independently recalculated");
var visuals = SourceVisualCatalog.Load(File.ReadAllBytes(Path.Combine(root, "fixtures/source-monster-visual-adapter-v1.json")),
    File.ReadAllBytes(Path.Combine(root, "fixtures/source-monster-visual-evidence-v1.json")));

// Only routing is synthetic: no real map/runtime claim. The real production catalog DLL parses all 4,952 original
// rows and all 54 columns. Its public API requires map files; zero sorts/one absent region keeps this test lightweight.
var files = new Dictionary<string, byte[]>(StringComparer.Ordinal) {
    ["\\maps\\map_list.ini"] = gbk.GetBytes("[List]\r\n105=A0-read-only-test-route\r\n"),
    ["\\maps\\A0-read-only-test-route.ini"] = gbk.GetBytes("[Main]\r\nNpcSorts=0\r\n"),
    ["\\maps\\A0-read-only-test-route.wor"] = gbk.GetBytes("[MAIN]\r\nrect=0,0,0,0\r\n"),
    [SourceCombatDataBinding.PinnedTablePath] = original,
    ["\\settings\\npc\\npc_replace_name_old.txt"] = [],
    ["\\settings\\npc\\npc_replace_name_new.txt"] = []
};
var mount = new Recovered_GsFileSource([], files.Select(f => new Recovered_LooseMemoryFile(gbk.GetBytes(f.Key), f.Value, "A0-read-only-catalog-test")));
var catalog = New_GsSpawnCatalogReader.Read(mount, 105, SourceCombatDataBinding.PinnedSourceRevisionSha1,
    new Dictionary<string, string> { [SourceCombatDataBinding.PinnedTablePath] = SourceCombatDataBinding.PinnedTableSha256 });
Check(catalog.TemplateRows.Count == 4952 && catalog.TemplateHeaders.Count == 54 && !catalog.Activatable, "actual production catalog, complete original 4952 x 54, no activation");
var proofs = files.Select(f => SourceSpawnFileDigest.Capture(f.Key, f.Value)).ToArray();
var table = proofs.Single(f => f.VirtualPath == SourceCombatDataBinding.PinnedTablePath);
var map = new SourceSpawnMapIdentity(catalog.RevisionLabel, catalog.MapId, catalog.MapStem, proofs);
SourceBoundTemplate Bound(New_GsTemplateRow r) => SourceBoundTemplate.Create(map, table, r.PhysicalLine, r.RawRowSha256, r.NativeLookupHash, catalog.TemplateHeaders, r.Cells, visuals);
SourceBoundTemplate Alter(New_GsTemplateRow r, Action<string[]>? cells = null, Action<string[]>? headers = null,
    int? line = null, uint? keyHash = null, string? rowHash = null, SourceSpawnMapIdentity? overrideMap = null, SourceSpawnFileDigest? overrideTable = null)
{
    var cs = r.Cells.ToArray(); var hs = catalog.TemplateHeaders.ToArray(); cells?.Invoke(cs); headers?.Invoke(hs);
    return SourceBoundTemplate.Create(overrideMap ?? map, overrideTable ?? table, line ?? r.PhysicalLine,
        rowHash ?? Sha(gbk.GetBytes(string.Join('\t', cs))), keyHash ?? r.NativeLookupHash, hs, cs, visuals);
}
int[] lines = [329, 330, 331, 48, 335];
uint[] nativeHashes = [2832777657, 2838262670, 2837822315, 3984787558, 2840477676];
int[][] expected = [[0,0,10,0,1,0,0,0], [0,0,30,6,4,0,3,0], [5,5,70,12,6,0,2,0], [0,0,60,0,4,3,0,4], [0,0,87,0,10,10,8,0]];
int[] columns = [3,4,13,15,19,20,21,22], offsets = [0x4c,0x4d,0x60,0x64,0x72,0x74,0x76,0x78], attrs = [0x9b,0x9c,0x2a,0x30,0x1b,0x9e,0x1a,0x9d];
var bindings = new List<SourceCombatDataBinding>(); var boundTemplates = new List<SourceBoundTemplate>();
SourceNpcWireTemplate Wire(SourceBoundTemplate b, int ordinal) => new(ordinal, b.SourceIdentitySha256, b.IdentitySha256,
    b.SourceTemplateLookupHash, b.VisualBinding!.Client.DescriptorId, b.VisualBinding.Client.PrototypeId,
    b.VisualBinding.Client.ModelId, b.VisualBinding.Client.ClientName, b.NativeTemplateInitialLevel, b.InitialHp);
for (int i = 0; i < lines.Length; i++) {
    var row = catalog.TemplateRows.Single(r => r.PhysicalLine == lines[i]); var bound = Bound(row);
    string originalIdentity = bound.IdentitySha256, originalSource = bound.SourceIdentitySha256;
    string wireBefore = JsonSerializer.Serialize(Wire(bound, i));
    var b = SourceCombatDataBinding.Create(bound, original); bindings.Add(b); boundTemplates.Add(bound);
    Check(b.Fields.Select(f => f.Value).SequenceEqual(expected[i]), $"line {lines[i]} {row.TemplateKey}: eight independent source values");
    Check(b.SourceTemplateLookupHash == nativeHashes[i] && nativeHashes[i] == New_GsSpawnCatalogReader.NativeTemplateHash(row.TemplateKey), $"line {lines[i]} uint keyhash parity actual catalog");
    Check(b.SchemaVersion == 1 && b.SourceRevisionSha1 == catalog.RevisionLabel && b.TableSha256 == table.Sha256 && b.PhysicalLine == row.PhysicalLine && b.RowSha256 == row.RawRowSha256, $"line {lines[i]} full provenance");
    Check(b.Raw54.Count == 54 && b.Raw54.Select(f => f.RawValue).SequenceEqual(row.Cells) && b.Raw54[53].RawValue == "", $"line {lines[i]} complete Raw54 incl empty last cell");
    Check(Sha(gbk.GetBytes(string.Join('\t', b.Raw54.Select(f => f.RawValue)))) == b.RowSha256, $"line {lines[i]} row hash excludes CRLF");
    for (int j = 0; j < columns.Length; j++) {
        var f = b.Fields[j]; int bits = j < 2 ? 8 : 16;
        Check(f.Column == columns[j] && f.Header == catalog.TemplateHeaders[columns[j]-1] && f.RawValue == row.Cells[columns[j]-1] && f.TemplateOffset == offsets[j] && f.AttributeId == attrs[j], $"line {lines[i]} col {f.Column} header/raw/offset/attribute");
        Check(f.Minimum == (bits == 8 ? -128 : -32768) && f.Maximum == (bits == 8 ? 127 : 32767) && f.Conversion.StartsWith("NEW strict ASCII", StringComparison.Ordinal) && !f.UsedSourceDefault && f.LoaderEvidence.Length > 20 && f.InitializationEvidence.Length > 20, $"line {lines[i]} col {f.Column} NEW strict domain and evidence");
    }
    Check(!b.Activatable && !b.NativeAttributeWrites && !b.BasicDamage && !b.SkillDamage && !b.AI && !b.Drops && !b.Respawn, $"line {lines[i]} no new capability");
    Check(!bound.Activatable && !bound.Capabilities.BasicDamage && !bound.Capabilities.SkillDamage && !bound.Capabilities.AI && !bound.Capabilities.Drops && !bound.Capabilities.Respawn, $"line {lines[i]} old capability remains false");
    Check(bound.IdentitySha256 == originalIdentity && bound.SourceIdentitySha256 == originalSource && b.ExistingTemplateIdentitySha256 == originalIdentity && b.SourceIdentitySha256 == originalSource && JsonSerializer.Serialize(Wire(bound, i)) == wireBefore, $"line {lines[i]} existing display identities and public wire unchanged");
    Check(b.IdentitySha256 == SourceCombatDataBinding.Create(bound, original).IdentitySha256 && b.IdentitySha256 != originalIdentity, $"line {lines[i]} deterministic separate sidecar identity");
}
Check(bindings[2].DefenseElement == 5 && bindings[2].AttackElement == 5, "black rabbit retains both element=5");
Check(bindings[1].InternalDefense == 3, "gray rabbit retains internal defense=3");
Check(bindings[3].InternalDefense == 0 && bindings[3].InternalDefensePercentInput == 4, "wulai retains internal 0/4, not old temporary 4/3");
Check(bindings[4].PhysicalDefense == 10 && bindings[4].PhysicalDefensePercentInput == 10, "boar retains physical 10/10");
Check(bindings[0].PhysicalDefense == 1 && bindings[0].HitInput == 10 && bindings[2].DodgeInput == 12, "typed getters preserve original values");
Check(bindings.Select(b => b.IdentitySha256).Distinct().Count() == 5, "five separate sidecars; never merge by display/model");
foreach (var b in boundTemplates.AsEnumerable().Reverse())
    Check(SourceCombatDataBinding.Create(b, original).IdentitySha256 == bindings.Single(x => x.SourceIdentitySha256 == b.SourceIdentitySha256).IdentitySha256, "reordered inputs remain source-identity keyed");

var first = catalog.TemplateRows.Single(r => r.PhysicalLine == 329);
Reject(() => SourceCombatDataBinding.Create(Alter(first, cells: c => c[18] = "2"), original), "forged raw and recomputed caller row hash", "source_combat_row_sha256_or_line");
Reject(() => Alter(first, cells: c => c[18] = "2", rowHash: first.RawRowSha256), "forged raw and unchanged row hash rejected by existing template", "source_bound_template_raw_row_hash");
Reject(() => SourceCombatDataBinding.Create(Alter(first, headers: h => h[18] = "内功防御"), original), "wrong consumed header", "source_combat_raw_header_or_cell_19");
Reject(() => SourceCombatDataBinding.Create(Alter(first, headers: h => h[53] = "unexpected"), original), "wrong unconsumed final header", "source_combat_raw_header_or_cell_54");
Reject(() => SourceCombatDataBinding.Create(Alter(first, cells: c => c[14] = "999", keyHash: first.NativeLookupHash + 1), original), "forged row plus wrong uint hash", "source_combat_row_sha256_or_line");
Reject(() => SourceCombatDataBinding.Create(Alter(first, keyHash: first.NativeLookupHash + 1), original), "wrong uint keyhash without row change", "source_combat_source_key_hash");
var otherMap = new SourceSpawnMapIdentity(catalog.RevisionLabel, 106, catalog.MapStem, proofs);
Reject(() => SourceCombatDataBinding.Create(Alter(first, line: 330, overrideMap: otherMap), original), "forged physical line accepted by template without visual match", "source_combat_row_sha256_or_line");
Reject(() => SourceCombatDataBinding.Create(Alter(first, line: 10000, overrideMap: otherMap), original), "out of table physical line", "source_combat_physical_line");
Reject(() => Alter(first, rowHash: Sha(gbk.GetBytes(string.Join('\t', first.Cells) + "\r\n"))), "CRLF-inclusive hash is not row hash", "source_bound_template_raw_row_hash");
Reject(() => SourceBoundTemplate.Create(map, table, first.PhysicalLine, first.RawRowSha256, first.NativeLookupHash, catalog.TemplateHeaders.Take(53), first.Cells, visuals), "53 headers", "source_bound_template_raw_54_columns");
Reject(() => SourceBoundTemplate.Create(map, table, first.PhysicalLine, first.RawRowSha256, first.NativeLookupHash, catalog.TemplateHeaders, first.Cells.Take(53), visuals), "53 cells", "source_bound_template_raw_54_columns");
Reject(() => SourceBoundTemplate.Create(map, table, first.PhysicalLine, first.RawRowSha256, first.NativeLookupHash, catalog.TemplateHeaders.Append(""), first.Cells.Append(""), visuals), "55 columns", "source_bound_template_raw_54_columns");
foreach (var index in columns.Select(c => c - 1)) foreach (string bad in new[] { "", "not-an-int", "1.5", "2147483648", index < 4 ? "128" : "32768" })
    Reject(() => SourceCombatDataBinding.Create(Alter(first, cells: c => c[index] = bad), original), $"forged col {index+1} raw '{bad}' even with self-consistent hash", "source_combat_row_sha256_or_line");
var wrongTable = original.ToArray(); wrongTable[0] ^= 1;
Reject(() => SourceCombatDataBinding.Create(boundTemplates[0], wrongTable), "changed witness bytes cannot borrow original declared SHA", "source_combat_table_sha256");
Reject(() => SourceCombatDataBinding.Create(boundTemplates[0], original.AsSpan(1)), "truncated witness", "source_combat_table_byte_count");
var wrongProof = SourceSpawnFileDigest.Capture(SourceCombatDataBinding.PinnedTablePath, wrongTable);
var wrongMap = new SourceSpawnMapIdentity(catalog.RevisionLabel, catalog.MapId, catalog.MapStem, [wrongProof]);
Reject(() => Alter(first, overrideMap: wrongMap, overrideTable: wrongProof), "wrong table pin rejected at existing template boundary", "source_bound_template_visual_source_pin");
var wrongRevision = new SourceSpawnMapIdentity(new string('1', 40), catalog.MapId, catalog.MapStem, proofs);
Reject(() => Alter(first, overrideMap: wrongRevision), "wrong revision pin rejected at existing template boundary", "source_bound_template_visual_source_pin");
var wrongPath = SourceSpawnFileDigest.Capture("\\settings\\not-npcs.txt", original);
Reject(() => Alter(first, overrideMap: new SourceSpawnMapIdentity(catalog.RevisionLabel, 105, catalog.MapStem, [wrongPath]), overrideTable: wrongPath), "wrong table path rejected upstream", "source_bound_template_visual_source_pin");

// The pin prevents malformed cells from being valid table members. Independently exercise the exact production
// scalar constructor/parser at all eight columns, rather than incorrectly claiming pin rejection proves parsing.
foreach (var f in bindings[0].Fields) {
    foreach (int value in new[] { f.Minimum, -1, 0, 1, f.Maximum })
        Check(SourceCombatScalarBinding.ParseStrict(value.ToString(CultureInfo.InvariantCulture), f.Minimum, f.Maximum, f.Column) == value, $"col {f.Column} signed domain {value}");
    Check(SourceCombatScalarBinding.ParseStrict("+001", f.Minimum, f.Maximum, f.Column) == 1, $"col {f.Column} explicit plus/leading zeros strict ASCII");
    foreach (string invalid in new[] { "", " ", " 1", "1 ", "+", "--1", "1.5", "1e2", "0x10", "١", "１２", "1\0", "2147483648", "-2147483649", (f.Minimum-1).ToString(CultureInfo.InvariantCulture), (f.Maximum+1).ToString(CultureInfo.InvariantCulture) })
        Reject(() => SourceCombatScalarBinding.ParseStrict(invalid, f.Minimum, f.Maximum, f.Column), $"strict parser col {f.Column} {JsonSerializer.Serialize(invalid)}", "source_combat_");
}

var callerCells = first.Cells.ToArray(); var callerHeaders = catalog.TemplateHeaders.ToArray();
var snapshotTemplate = SourceBoundTemplate.Create(map, table, first.PhysicalLine, first.RawRowSha256, first.NativeLookupHash, callerHeaders, callerCells, visuals);
var witness = original.ToArray(); var snapshot = SourceCombatDataBinding.Create(snapshotTemplate, witness); string snapshotDigest = snapshot.IdentitySha256;
callerCells[18] = "999"; callerHeaders[18] = "bad"; witness[0] ^= 1;
Check(snapshot.PhysicalDefense == 1 && snapshot.Raw54[18].Header == "物理防御" && snapshot.Raw54[18].RawValue == "1" && snapshot.IdentitySha256 == snapshotDigest, "no alias to caller raw/header/witness arrays");
Check(snapshotTemplate.RawFields[18].RawValue == "1" && snapshotTemplate.RawFields[18].Knowledge == SourceFieldKnowledge.ObservedRaw && snapshot.Fields[4].Knowledge == SourceFieldKnowledge.BoundSource, "legacy Raw54 knowledge untouched, sidecar alone binds field");
Reject(() => ((IList<SourceRawTemplateField>)snapshot.Raw54)[18] = snapshot.Raw54[18] with { RawValue = "999" }, "Raw54 wrapper rejects replacement");
Reject(() => ((IList<SourceCombatScalarBinding>)snapshot.Fields)[0] = snapshot.Fields[1], "field wrapper rejects replacement");
Reject(() => ((IList<SourceRawTemplateField>)snapshotTemplate.RawFields)[18] = snapshot.Raw54[18] with { RawValue = "999" }, "input template RawFields wrapper immutable");
Check(typeof(SourceCombatDataBinding).GetProperties().All(p => p.SetMethod is null) && typeof(SourceCombatScalarBinding).GetProperties().All(p => p.SetMethod is null), "all sidecar public properties are get-only");
Check(typeof(SourceCombatDataBinding).GetFields(BindingFlags.Instance | BindingFlags.NonPublic).All(f => f.FieldType != typeof(byte[]) && f.FieldType != typeof(SourceBoundTemplate)), "sidecar retains neither witness array nor source object");

// Independent v1 serializer documents the digest contract and checks every consumed value is committed.
string IndependentDigest(SourceCombatDataBinding b, int changedField = -1, bool changedSchema = false)
{
    using var memory = new MemoryStream(); using (var w = new BinaryWriter(memory, new UTF8Encoding(false, true), true)) {
        w.Write(b.BindingContract); w.Write(b.SchemaVersion + (changedSchema ? 1 : 0)); w.Write(b.SourceRepository); w.Write(b.SourceRevisionSha1);
        w.Write(b.TablePath); w.Write(b.TableSha256); w.Write(b.TableGitBlob); w.Write(b.TableByteCount); w.Write(b.PhysicalLine); w.Write(b.RowSha256);
        w.Write(SourceCombatDataBinding.RowHashPolicy); w.Write(b.SourceTemplateKey); w.Write(b.SourceTemplateLookupHash);
        w.Write(b.SourceMapIdentitySha256); w.Write(b.SourceIdentitySha256); w.Write(b.ExistingTemplateIdentitySha256); w.Write(b.Fields.Count);
        for (int i = 0; i < b.Fields.Count; i++) { var f = b.Fields[i];
            w.Write(f.Column); w.Write(f.Header); w.Write(f.RawValue); w.Write(f.Value + (i == changedField ? 1 : 0)); w.Write(f.Minimum); w.Write(f.Maximum);
            w.Write(f.Conversion); w.Write(f.TemplateOffset); w.Write(f.AttributeId); w.Write(f.LoaderEvidence); w.Write(f.InitializationEvidence); w.Write(f.Meaning);
        }
    }
    return Sha(memory.ToArray());
}
foreach (var b in bindings) {
    Check(IndependentDigest(b) == b.IdentitySha256, $"line {b.PhysicalLine} independent digest serialization");
    Check(IndependentDigest(b, changedSchema: true) != b.IdentitySha256, $"line {b.PhysicalLine} schema version included in sidecar digest");
    for (int i = 0; i < 8; i++) Check(IndependentDigest(b, i) != b.IdentitySha256, $"line {b.PhysicalLine} consumed col {columns[i]} included in sidecar digest");
}
var previousCulture = CultureInfo.CurrentCulture;
try { CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA"); Check(SourceCombatDataBinding.Create(boundTemplates[0], original).IdentitySha256 == bindings[0].IdentitySha256, "culture-independent sidecar digest"); }
finally { CultureInfo.CurrentCulture = previousCulture; }

// Probe one additional original row with no visual bridge. This is data binding, not a species whitelist or
// runtime eligibility grant; the mandatory SourceBoundTemplate existing numeric requirements still apply.
bool extraBound = false;
foreach (var row in catalog.TemplateRows.Where(r => !lines.Contains(r.PhysicalLine))) {
    try { var extra = SourceCombatDataBinding.Create(Bound(row), original); Check(extra.PhysicalLine == row.PhysicalLine && extra.Fields.Count == 8 && !extra.Activatable, "generic extra original row " + row.PhysicalLine + ": " + row.TemplateKey); extraBound = true; break; }
    catch (SourceSpawnDescriptorException) { }
}
Check(extraBound, "at least one non-five-row source binds generically");

File.WriteAllText(Path.Combine(root, "evidence/bindings.json"), JsonSerializer.Serialize(bindings, new JsonSerializerOptions { WriteIndented = true }));
File.WriteAllText(Path.Combine(root, "evidence/test-result.json"), JsonSerializer.Serialize(new {
    result = "PASS_READ_ONLY_A0", checks, originalRows = catalog.TemplateRows.Count, targetRows = lines, boundFields = 8,
    actualProductionAssemblies = new[] { typeof(SourceBoundTemplate).Assembly.Location, typeof(New_GsSpawnCatalogReader).Assembly.Location },
    capabilitiesAllFalse = true, existingIdentityAndWireUnchanged = true,
    notRun = new[] { "Host/Client build or launch", "Original GS or Lua", "native attribute writes", "damage/AI/drop/respawn gameplay" },
    routingFixture = "Synthetic zero-sort map envelope only; complete original table read by actual catalog DLL"
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"RESULT PASS_READ_ONLY_A0 checks={checks}; rows=5; fields=8; combat=false; nativeWrites=false");
