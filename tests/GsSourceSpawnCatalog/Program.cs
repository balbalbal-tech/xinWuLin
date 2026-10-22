using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;

if (args.Length != 2) throw new ArgumentException("Usage: GsSourceSpawnCatalog <original-raw-directory> <original-maps_s.pak>");
string rawRoot = args[0], pakPath = args[1];
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
int checks = 0;
void Check(bool okay, string description) { checks++; if (!okay) throw new Exception(description); }
void Reject(Action action, string code)
{ checks++; try { action(); } catch (New_GsCatalogException ex) when (ex.Message.StartsWith(code, StringComparison.Ordinal)) { return; } throw new Exception("expected " + code); }
string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] ReadRaw(string file, string sha, bool gzip = false)
{
    byte[] bytes;
    if (gzip) { using var input = new GZipStream(File.OpenRead(Path.Combine(rawRoot, file)), CompressionMode.Decompress); using var output = new MemoryStream(); input.CopyTo(output); bytes = output.ToArray(); }
    else bytes = File.ReadAllBytes(Path.Combine(rawRoot, file));
    Check(Sha(bytes) == sha, "pinned original " + file); return bytes;
}
using (var stream = File.OpenRead(pakPath))
    Check(Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant() == "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585", "pinned original maps package");
var pak = Recovered_KapkArchive.Open(pakPath);
const string listPath = "\\maps\\map_list.ini", tablePath = "\\settings\\npcs.txt", oldPath = "\\settings\\npc\\npc_replace_name_old.txt", newPath = "\\settings\\npc\\npc_replace_name_new.txt";
const string west = "\\maps\\江南区\\泉州府西";
byte[] mapList = ReadRaw("maps__map_list.ini", "495d259e88e587948297674aaa9bb00052351a06458aafaf5d7b57cd07148afb");
byte[] table = ReadRaw("npcs.original.txt.gz", "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47", true);
byte[] names = ReadRaw("settings__npc__npc_replace_name_old.txt", "d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7");
// Pinned repo gives old and new the same blob 99cb3bf35cc0aa4940f6c5656689205aef2df708.
var baseLoose = new Dictionary<string, byte[]>(StringComparer.Ordinal) { [listPath] = mapList, [tablePath] = table, [oldPath] = names, [newPath] = names };
Recovered_GsFileSource Source(Dictionary<string, byte[]>? overrides = null, bool mountPackage = true, string? omit = null)
{
    var all = new Dictionary<string, byte[]>(baseLoose, StringComparer.Ordinal);
    if (overrides is not null) foreach (var kv in overrides) all[kv.Key] = kv.Value;
    if (omit is not null) all.Remove(omit);
    return new(mountPackage ? [new Recovered_PakMount(3, "pinned-gs/maps_s.pak", pak)] : [],
        all.Select(kv => new Recovered_LooseMemoryFile(gbk.GetBytes(kv.Key), kv.Value, "supplied/" + Sha(kv.Value))));
}
New_GsSpawnCatalog Read(int id = 105, Dictionary<string, byte[]>? overrides = null) => New_GsSpawnCatalogReader.Read(Source(overrides), id, New_GsSpawnCatalogReader.EvidenceRevision);
var gs100 = Read(100); var gs105 = Read();
Check(gs100.Readable && !gs100.Activatable && gs105.Readable && !gs105.Activatable, "readable never activation");
Check(gs100.Sorts.Count == 0 && gs100.DynamicRecords.Count == 0 && gs100.DatHeaderWords.Count == 0, "100 dynamic early return without DAT");
Check(gs100.Regions.Count == 540 && gs100.Regions.Count(r => r.Missing) == 239, "100 complete region directory");
Check(gs100.Regions.Sum(r => r.FixedNpcs.Count) == 38, "100 38 fixed records");
Check(gs105.Regions.Count == 255 && gs105.Regions.Count(r => r.Missing) == 84, "105 complete region directory");
Check(gs105.Sorts.Count == 5 && gs105.DynamicRecords.Count == 5 && gs105.Sorts.Sum(s => s.InitialCreationAttempts) == 351, "105 five sorts 351 attempts not live population");
Check(gs105.DynamicRecords.Sum(r => r.CandidateAnchors.Count) == 138 && gs105.Regions.Sum(r => r.FixedNpcs.Count) == 10, "105 138 anchors and 10 fixed records");
Check(gs105.TemplateRows.Count == 4952 && gs105.TemplateHeaders.Count == 54, "complete original template table");
Check(gs105.TemplateRows.GroupBy(r => r.TemplateKey).Count(g => g.Count() > 1) == 27, "duplicate template names retained");
uint[] hashes = [2832777657, 2838262670, 2837822315, 3984787558, 2840477676];
int[] hp = [50, 104, 2415, 144, 385], levels = [2, 5, 10, 9, 14], frames = [540, 540, 3600, 540, 540];
for (int i = 0; i < 5; i++)
{
    var record = gs105.DynamicRecords[i]; var row = record.Template.UniqueRow!;
    Check(record.Template.RawKeyHash == hashes[i] && row.NativeLookupHash == hashes[i], "exact signed GBK hash");
    Check(row.SourceHp == hp[i] && row.SourceInitialLevel == levels[i] && row.SourceRespawnFrames == frames[i], "source consumer columns");
    Check(gs105.Sorts[i].NativeJoinedDatIndex == i && gs105.Sorts[i].NativeAnchorNumberOperand == gs105.Sorts[i].InitialCreationAttempts, "original name join and index operand");
    Check(record.ScriptKnowledge == "UNKNOWN", "inert script is not a resolved behavior");
}
Check(gs105.Sorts[3].LevelOperand1 == 20 && gs105.DynamicRecords[3].Template.UniqueRow!.SourceInitialLevel == 9, "INI operands not actual template initial level");
Check(gs100.Sources.All(s => !s.VirtualPath.EndsWith("Npc_S.dat", StringComparison.Ordinal)), "zero sort does not even request DAT");
Check(gs100.Regions.SelectMany(r => r.FixedNpcs).Where(n => n.DisplayName is "武器店老板" or "男装店老板").All(n => n.Template.RawKey == "中原武器店老板"), "display name does not invent template ID");
foreach (var c in new[] { gs100, gs105 }) foreach (var r in c.Regions) foreach (var n in r.FixedNpcs)
    Check(n.X / 512 == r.X && n.Y / 1024 == r.Y && n.Template.UniqueRow is not null, "fixed coordinates and unique raw template key");
Check(gs105.Diagnostics.Count == 0 && gs100.Diagnostics.Count == 0, "priority source parse has no unresolved structural diagnostics");
Check(New_GsSpawnCatalogReader.NativeTemplateHash("ABC") == New_GsSpawnCatalogReader.NativeTemplateHash("abc"), "native ASCII lower");
Check(New_GsSpawnCatalogReader.NativeTemplateHash("a/b") != New_GsSpawnCatalogReader.NativeTemplateHash("a\\b"), "template hash is not filename slash hash");
Check(New_GsSpawnCatalogReader.NativeTemplateHash("") == 0, "empty native hash");
byte[] ini = pak.Read(gbk.GetBytes(west + ".ini")), dat = pak.Read(gbk.GetBytes(west + "Npc_S.dat"));
byte[] ChangedIni(string before, string after) => gbk.GetBytes(gbk.GetString(ini).Replace(before, after, StringComparison.Ordinal));
var number = Read(overrides: new() { [west + ".ini"] = ChangedIni("Number=85", "Number=7") });
Check(number.Sorts.Sum(s => s.InitialCreationAttempts) == 195 && number.Sources.Single(s => s.VirtualPath == west + ".ini").ContentSha256 != gs105.Sources.Single(s => s.VirtualPath == west + ".ini").ContentSha256, "changed original INI consumed, no five-class hardcode");
var unknownName = Read(overrides: new() { [west + ".ini"] = ChangedIni("Name=野兔", "Name=不存在") });
Check(unknownName.Sorts.Count == 5 && unknownName.Sorts[0].NativeJoinedDatIndex is null && unknownName.Diagnostics.Any(d => d.Code == "ini_name_without_dat_match"), "unmatched INI preserved not dropped");
byte[] RenameDat(int index, int fieldOffset, string name)
{
    byte[] changed = (byte[])dat.Clone(); int offset = gs105.DynamicRecords[index].FileOffset + fieldOffset;
    changed.AsSpan(offset, 32).Clear(); gbk.GetBytes(name).CopyTo(changed, offset); return changed;
}
var duplicate = Read(overrides: new() { [west + "Npc_S.dat"] = RenameDat(4, 32, "野兔") });
Check(duplicate.Sorts[0].MatchingDatIndices.SequenceEqual(new[] { 0, 4 }) && duplicate.Sorts[0].NativeJoinedDatIndex == 4 && duplicate.Sorts[0].NativeAnchorNumberOperand == 80, "last DAT display match plus DAT-index Number operand");
Check(duplicate.Diagnostics.Any(d => d.Code == "ini_dat_index_mismatch") && duplicate.Sorts[4].NativeJoinedDatIndex is null, "index mismatch and unmatched sorts visible");
byte[] DatWithOrder(params int[] order)
{
    using var stream = new MemoryStream(); byte[] header = dat[..12]; BinaryPrimitives.WriteUInt32LittleEndian(header, (uint)order.Length); stream.Write(header);
    foreach (int index in order) { int begin = gs105.DynamicRecords[index].FileOffset, end = index + 1 < gs105.DynamicRecords.Count ? gs105.DynamicRecords[index + 1].FileOffset : dat.Length; stream.Write(dat.AsSpan(begin, end - begin)); }
    return stream.ToArray();
}
var reordered = Read(overrides: new() { [west + "Npc_S.dat"] = DatWithOrder(4, 0, 1, 2, 3) });
Check(reordered.Sorts[0].NativeJoinedDatIndex == 1 && reordered.Sorts[0].NativeAnchorNumberOperand == 100 && reordered.Sorts[4].NativeJoinedDatIndex == 0 && reordered.Sorts[4].NativeAnchorNumberOperand == 85, "DAT reorder joins by Name but preserves index-dependent native operand");
Check(reordered.Diagnostics.Count(d => d.Code == "ini_dat_index_mismatch") == 5, "all reordered indices diagnosed");
var outOfRange = Read(overrides: new() { [west + "Npc_S.dat"] = DatWithOrder(0, 1, 2, 3, 4, 0) });
Check(outOfRange.Sorts[0].NativeJoinedDatIndex == 5 && outOfRange.Sorts[0].NativeAnchorNumberOperand is null && outOfRange.Diagnostics.Any(d => d.Code == "native_anchor_ini_index_out_of_range"), "DAT/INI index overflow not fabricated");
Check(outOfRange.Sorts.Count == 5 && outOfRange.DynamicRecords.Count == 6 && outOfRange.Diagnostics.Any(d => d.Code == "ini_dat_count_mismatch"), "different source counts retained");
var extraIniName = Read(overrides: new() { [west + ".ini"] = ChangedIni("Name=灰兔", "Name=野兔") });
Check(extraIniName.Sorts[0].NativeJoinedDatIndex == 0 && extraIniName.Sorts[1].NativeJoinedDatIndex == 0 && extraIniName.Diagnostics.Any(d => d.Code == "ini_duplicate_name"), "duplicate INI names preserved");
var zeroNumber = Read(overrides: new() { [west + ".ini"] = ChangedIni("Number=85", "Number=0") });
Check(zeroNumber.Sorts[0].InitialCreationAttempts == 0 && zeroNumber.Sorts[3].InitialCreationAttempts == 0, "zero source attempts do not synthesize population");
var missingTemplate = Read(overrides: new() { [west + "Npc_S.dat"] = RenameDat(0, 0, "不存在") });
Check(missingTemplate.DynamicRecords[0].Template.Resolution == New_GsTemplateResolution.Unknown && missingTemplate.DynamicRecords[0].Template.UniqueRow is null, "unknown template never native default guessed");
string[] tableLines = gbk.GetString(table).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
Check(gs105.TemplateRows.All(r => r.Cells.SequenceEqual(tableLines[r.PhysicalLine - 1].Split('\t'))), "all 4952x54 original template cells unchanged");
var reversedTable = Read(overrides: new() { [tablePath] = gbk.GetBytes(string.Join("\r\n", new[] { tableLines[0] }.Concat(tableLines.Skip(1).Reverse())) + "\r\n") });
Check(reversedTable.DynamicRecords.Zip(gs105.DynamicRecords).All(pair => pair.First.Template.UniqueRow!.Cells.SequenceEqual(pair.Second.Template.UniqueRow!.Cells)), "template lookup independent of physical row order");
string selectedRow = tableLines.Single(l => l.StartsWith("小白兔\t", StringComparison.Ordinal));
var duplicateTemplate = Read(overrides: new() { [tablePath] = gbk.GetBytes(gbk.GetString(table) + selectedRow + "\r\n") });
Check(duplicateTemplate.DynamicRecords[0].Template.Resolution == New_GsTemplateResolution.AmbiguousHash && duplicateTemplate.DynamicRecords[0].Template.Candidates.Count == 2, "duplicate referenced key retained ambiguous");
var changedReplacement = Read(overrides: new() { [newPath] = gbk.GetBytes("changed") });
Check(changedReplacement.Sorts.All(s => s.NativeJoinedDatIndex is null) && changedReplacement.DynamicRecords.All(r => r.Template.Resolution == New_GsTemplateResolution.NameReplacementUnknown), "unproven name remap cannot silently join");
Reject(() => New_GsSpawnCatalogReader.Read(Source(omit: tablePath), 105, "test"), "missing_source");
Reject(() => New_GsSpawnCatalogReader.Read(Source(mountPackage: false), 105, "test"), "missing_source");
var noDat = new Dictionary<string, byte[]> { [west + ".ini"] = ini, [west + ".wor"] = pak.Read(gbk.GetBytes(west + ".wor")) };
Reject(() => New_GsSpawnCatalogReader.Read(Source(noDat, false), 105, "test"), "missing_source");
Reject(() => Read(overrides: new() { [west + "Npc_S.dat"] = dat[..^1] }), "dat_truncated_payload");
Reject(() => Read(overrides: new() { [west + "Npc_S.dat"] = [.. dat, 0] }), "dat_trailing_bytes");
byte[] negative = (byte[])dat.Clone(); BinaryPrimitives.WriteInt16LittleEndian(negative.AsSpan(80), -1);
Reject(() => Read(overrides: new() { [west + "Npc_S.dat"] = negative }), "dat_negative_signed_point_count");
Reject(() => Read(overrides: new() { [west + ".ini"] = gbk.GetBytes(gbk.GetString(ini) + "\r\nNumber=1\r\n") }), "ini_duplicate_key");
Reject(() => Read(overrides: new() { [west + ".ini"] = [0x81] }), "invalid_gbk");
Reject(() => Read(overrides: new() { [tablePath] = gbk.GetBytes("bad\r\nrow\r\n") }), "template_schema_unknown");
var fixedRegion = gs100.Regions.First(r => r.FixedNpcs.Count != 0);
byte[] brokenRegion = pak.Read(gbk.GetBytes(fixedRegion.VirtualPath)); BinaryPrimitives.WriteUInt32LittleEndian(brokenRegion.AsSpan(20), uint.MaxValue);
Reject(() => Read(100, new() { [fixedRegion.VirtualPath] = brokenRegion }), "region_section_bounds");
byte[] truncatedFixed = pak.Read(gbk.GetBytes(fixedRegion.VirtualPath));
BinaryPrimitives.WriteUInt16LittleEndian(truncatedFixed.AsSpan(fixedRegion.FixedNpcs[0].FileOffset + 78), ushort.MaxValue);
Reject(() => Read(100, new() { [fixedRegion.VirtualPath] = truncatedFixed }), "region_npc_script_truncated");
byte[] oversizedCount = dat.ToArray(); BinaryPrimitives.WriteUInt32LittleEndian(oversizedCount, uint.MaxValue);
Reject(() => Read(overrides: new() { [west + "Npc_S.dat"] = oversizedCount }), "dat_sort_budget");
var zeroDeclared = Read(overrides: new() { [west + ".ini"] = ChangedIni("NpcSorts=5", "NpcSorts=0") });
Check(zeroDeclared.Sorts.Count == 0 && zeroDeclared.DynamicRecords.Count == 0 && zeroDeclared.Regions.Sum(r => r.FixedNpcs.Count) == 10, "zero sorts independent of map ID, region records remain separate");
var validPins = gs105.Sources.ToDictionary(s => s.VirtualPath, s => s.ContentSha256, StringComparer.Ordinal);
Check(New_GsSpawnCatalogReader.Read(Source(), 105, "test", validPins).Readable, "all consumed source content pins");
Reject(() => New_GsSpawnCatalogReader.Read(Source(new() { [west + ".ini"] = ChangedIni("Number=85", "Number=7") }), 105, "test", validPins), "source_hash_mismatch");
byte[] mutation = (byte[])ini.Clone(); var frozenSource = Source(new() { [west + ".ini"] = mutation }); mutation[0] = 0;
Check(New_GsSpawnCatalogReader.Read(frozenSource, 105, "test").Sorts.Count == 5, "source snapshot owns bytes");
try { ((IList<string>)gs105.TemplateRows[0].Cells)[0] = "mutated"; throw new Exception("mutable row"); } catch (NotSupportedException) { checks++; }
try { ((IList<New_GsSourcePoint>)gs105.DynamicRecords[0].CandidateAnchors).Clear(); throw new Exception("mutable points"); } catch (NotSupportedException) { checks++; }
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", checks, originalGsExecuted = false, gs100 = new { sorts = 0, fixedRecords = 38, regionPaths = 540 }, gs105 = new { sorts = 5, initialCreationAttempts = 351, candidateAnchors = 138, fixedRecords = 10, regionPaths = 255 }, readable = true, activatable = false }));
