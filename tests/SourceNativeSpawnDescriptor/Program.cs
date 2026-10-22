using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared;

if (args.Length != 4) throw new ArgumentException("Usage: SourceNativeSpawnDescriptor <raw-directory> <maps_s.pak> <navigation.json.gz> <diagnostic-output.json>");
int checks = 0;
var negativeCases = new List<string>();
void Check(bool okay, string message) { checks++; if (!okay) throw new Exception(message); }
void Reject(Action action, string code)
{
    checks++;
    try { action(); }
    catch (SourceSpawnDescriptorException ex) when (ex.Message == code) { negativeCases.Add(code); return; }
    throw new Exception("expected rejection: " + code);
}
string TestSha(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] ReadRaw(string name, string expected, bool compressed = false)
{
    byte[] bytes = File.ReadAllBytes(Path.Combine(args[0], name));
    if (compressed) { using var gzip = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress); using var output = new MemoryStream(); gzip.CopyTo(output); bytes = output.ToArray(); }
    Check(TestSha(bytes) == expected, "pinned raw source " + name); return bytes;
}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
const string listPath = "\\maps\\map_list.ini", tablePath = "\\settings\\npcs.txt", oldPath = "\\settings\\npc\\npc_replace_name_old.txt", newPath = "\\settings\\npc\\npc_replace_name_new.txt";
const string west = "\\maps\\江南区\\泉州府西";
byte[] list = ReadRaw("maps__map_list.ini", "495d259e88e587948297674aaa9bb00052351a06458aafaf5d7b57cd07148afb");
byte[] table = ReadRaw("npcs.original.txt.gz", "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47", true);
byte[] names = ReadRaw("settings__npc__npc_replace_name_old.txt", "d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7");
byte[] pakBytes = File.ReadAllBytes(args[1]);
var archiveProof = SourceSpawnFileDigest.Capture("data/maps_s.pak", pakBytes, "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585");
var pak = Recovered_KapkArchive.Open(args[1]);
var source = new Recovered_GsFileSource([new Recovered_PakMount(3, "pinned-gs/maps_s.pak", pak)],
    new Dictionary<string, byte[]> { [listPath] = list, [tablePath] = table, [oldPath] = names, [newPath] = names }
        .Select(kv => new Recovered_LooseMemoryFile(gbk.GetBytes(kv.Key), kv.Value, "supplied/" + TestSha(kv.Value))));
var pins = new Dictionary<string, string> {
    [listPath] = TestSha(list), [tablePath] = TestSha(table), [oldPath] = TestSha(names), [newPath] = TestSha(names),
    [west + ".ini"] = "5197be6a82b57ba11551c2e0ef4e6bb2a72ec806ce7ff00a6297c973c01dcb4f",
    [west + ".wor"] = "94fdc9b047f3f1c6b66c84a59009f487727d76c128ca3c93b1b58878c35f7681",
    [west + "Npc_S.dat"] = "b0ac086554b0730bc5025d8f5a0090e3010bb5f18960b7e1bed401538e48e4bf"
};
var catalog = New_GsSpawnCatalogReader.Read(source, 105, New_GsSpawnCatalogReader.EvidenceRevision, pins);
var proofs = catalog.Sources.Select(s => {
    if (!source.TryRead(gbk.GetBytes(s.VirtualPath), out var read)) throw new Exception("source disappeared");
    return SourceSpawnFileDigest.Capture(s.VirtualPath, read!.Bytes, s.ContentSha256);
}).Append(archiveProof).ToArray();
var map = new SourceSpawnMapIdentity(catalog.RevisionLabel, catalog.MapId, catalog.MapStem, proofs);
var tableProof = proofs.Single(p => p.VirtualPath == tablePath);
var datProof = proofs.Single(p => p.VirtualPath == west + "Npc_S.dat");
byte[] dat = pak.Read(gbk.GetBytes(west + "Npc_S.dat"));
var policy = NewSourceSpawnDisplayProjection.CreateFiniteMap8Diagnostic();
var rect = new SourceNativeRegionRect(catalog.RegionRect.Left, catalog.RegionRect.Top, catalog.RegionRect.Right, catalog.RegionRect.Bottom);
byte[] navBytes = File.ReadAllBytes(args[2]);
Check(TestSha(navBytes) == "554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47", "pinned existing NEW navigation geometry");
using var navInput = new GZipStream(new MemoryStream(navBytes), CompressionMode.Decompress);
using var navDoc = JsonDocument.Parse(navInput);
var nav = navDoc.RootElement.GetProperty("navigation");
double[] vertices = nav.GetProperty("vertices").EnumerateArray().Select(v => v.GetDouble()).ToArray();
int[][] polygons = nav.GetProperty("polygons").EnumerateArray().Select(p => p.GetProperty("vertices").EnumerateArray().Select(v => v.GetInt32()).ToArray()).ToArray();
bool Contains(NewSourceDisplayPoint point)
{
    foreach (var indices in polygons)
    {
        bool positive = false, negative = false;
        for (int i = 0; i < indices.Length; i++)
        {
            int a = indices[i] * 2, b = indices[(i + 1) % indices.Length] * 2;
            double dx = vertices[b] - vertices[a], dz = vertices[b + 1] - vertices[a + 1];
            double cross = dx * (point.Z - vertices[a + 1]) - dz * (point.X - vertices[a]);
            double epsilon = .0001 * Math.Sqrt(dx * dx + dz * dz);
            positive |= cross > epsilon; negative |= cross < -epsilon;
            if (positive && negative) break;
        }
        if (!(positive && negative)) return true;
    }
    return false;
}
SourceNativeSpawnDescriptor Make(New_GsSpawnSort sort, New_GsDynamicRecord record, New_GsSourcePoint point,
    SourceSpawnMapIdentity? sourceMap = null, SourceNativePoint? native = null,
    SourceSpawnPointKind kind = SourceSpawnPointKind.CandidateAnchor, int? attempt = null, string? expected = null,
    SourceNativePoint? anchor = null)
{
    var row = record.Template.UniqueRow!;
    return new(sourceMap ?? map, record.Template.RawKey, record.Template.RawKeyHash, tableProof,
        row.PhysicalLine, row.RawRowSha256, datProof, sort.IniIndex, record.Index, record.FileOffset,
        record.RecordSha256, point.Index, point.FileOffset, anchor ?? new(point.X, point.Y), kind, attempt,
        native ?? new(point.X, point.Y), expected);
}
var descriptors = new List<SourceNativeSpawnDescriptor>();
var diagnostics = new List<object>();
int inside = 0, exact = 0;
int[] expectedInside = [29, 43, 4, 25, 19], expectedExact = [9, 13, 0, 10, 4];
var sortSummaries = new List<object>();
// Raw byte rows excluding CRLF, matching the catalog's row hash convention.
var rows = gbk.GetString(table).Split("\r\n", StringSplitOptions.None);
foreach (var sort in catalog.Sorts)
{
    var record = catalog.DynamicRecords[sort.NativeJoinedDatIndex!.Value];
    int end = record.Index + 1 < catalog.DynamicRecords.Count ? catalog.DynamicRecords[record.Index + 1].FileOffset : dat.Length;
    Check(TestSha(dat.AsSpan(record.FileOffset, end - record.FileOffset)) == record.RecordSha256, "raw DAT record SHA");
    Check(TestSha(gbk.GetBytes(rows[record.Template.UniqueRow!.PhysicalLine - 1])) == record.Template.UniqueRow.RawRowSha256, "raw template row SHA excludes CRLF");
    Check(New_GsSpawnCatalogReader.NativeTemplateHash(record.Template.RawKey) == record.Template.RawKeyHash, "native template hash provenance");
    int sortInside = 0, sortExact = 0;
    foreach (var point in record.CandidateAnchors)
    {
        var descriptor = Make(sort, record, point); descriptors.Add(descriptor);
        Check(descriptor.Native.X == BinaryPrimitives.ReadInt32LittleEndian(dat.AsSpan(point.FileOffset)) &&
            descriptor.Native.Y == BinaryPrimitives.ReadInt32LittleEndian(dat.AsSpan(point.FileOffset + 4)), "exact DAT int32 authority");
        Check(descriptor.Grid.RegionX == point.X / 512 && descriptor.Grid.RegionY == point.Y / 1024, "original region division");
        Check(SourceNativeSpawnValidation.Locate(descriptor.Native, rect).Status == SourceNativeLocationStatus.InRange, "original source rectangle");
        var sample = policy.Project(descriptor);
        Check(sample.Status == NewSourceDisplayStatus.DisplayOnly && sample.Display.HasValue, "display-only projection available");
        Check(ReferenceEquals(sample.Source, descriptor) && sample.Source.Native == descriptor.Native && !sample.Activatable, "native authority remains unchanged");
        bool onNav = Contains(sample.Display!.Value), roundTrip = sample.RoundTripStatus == NewSourceRoundTripStatus.Exact;
        if (onNav) { inside++; sortInside++; } if (roundTrip) { exact++; sortExact++; }
        diagnostics.Add(new { sort = sort.IniIndex, anchor = point.Index, point.FileOffset, descriptor.SourceTemplateKey,
            descriptor.Native, descriptor.Grid, descriptor.IdentitySha256, sample.Display, insideClientPolygon = onNav,
            sample.RoundTripStatus, sample.ClassifiedNative, sample.NativeErrorX, sample.NativeErrorY, sample.PolicyIdentitySha256, sourceRetained = sample.Source.Native == descriptor.Native });
    }
    Check(sortInside == expectedInside[sort.IniIndex], "per-sort nav diagnostic");
    Check(sortExact == expectedExact[sort.IniIndex], "per-sort lossy float diagnostic");
    sortSummaries.Add(new { sort = sort.IniIndex, record.Template.RawKey, anchors = record.CandidateAnchors.Count, inside = sortInside, exact = sortExact });
}
Check(descriptors.Count == 138 && catalog.Sorts.Sum(s => s.InitialCreationAttempts) == 351, "138 anchors are not 351 attempts or living NPCs");
Check(inside == 120 && exact == 36, "all 138 retained: nav120 and exact36 diagnostics");
SourceNativeSpawnValidation.RequireDistinctOrigins(map, descriptors); checks++;
Check(descriptors.Select(d => (d.Grid.RegionX, d.Grid.RegionY)).Distinct().Count() == 82, "82 source regions, not current single sampler");
var s0 = catalog.Sorts[0]; var r0 = catalog.DynamicRecords[0]; var p0 = r0.CandidateAnchors[0]; var d0 = descriptors[0];
Check(Make(s0, r0, p0, expected: d0.IdentitySha256).IdentitySha256 == d0.IdentitySha256, "deterministic exact identity");
var moved = new SourceNativePoint(p0.X + 1, p0.Y);
Reject(() => Make(s0, r0, p0, native: moved), "source_attempt_identity");
var movedAnchor = Make(s0, r0, p0, native: moved, anchor: moved);
Check(movedAnchor.IdentitySha256 != d0.IdentitySha256 && movedAnchor.OriginIdentitySha256 == d0.OriginIdentitySha256, "coordinate change mints new full identity, same provenance origin");
Reject(() => Make(s0, r0, p0, native: moved, anchor: moved, expected: d0.IdentitySha256), "source_coordinate_or_identity_changed");
Reject(() => SourceNativeSpawnValidation.RequireDistinctOrigins(map, [d0, movedAnchor]), "conflicting_source_coordinates");
Reject(() => SourceNativeSpawnValidation.RequireDistinctOrigins(map, [d0, d0]), "duplicate_source_origin");
var attempt0 = Make(s0, r0, p0, native: moved, kind: SourceSpawnPointKind.PlacementCandidate, attempt: 0);
var attempt1 = Make(s0, r0, p0, native: moved, kind: SourceSpawnPointKind.PlacementCandidate, attempt: 1);
Check(attempt0.IdentitySha256 != attempt1.IdentitySha256 && attempt0.IdentitySha256 != d0.IdentitySha256, "attempt/anchor identities distinct; hash never instance UID");
SourceNativeSpawnValidation.RequireDistinctOrigins(map, [d0, attempt0, attempt1]); checks++;
Reject(() => Make(s0, r0, p0, kind: SourceSpawnPointKind.PlacementCandidate), "source_attempt_identity");
Reject(() => Make(s0, r0, p0, kind: SourceSpawnPointKind.PlacementCandidate, attempt: -1), "source_attempt_identity");
Reject(() => Make(s0, r0, p0, attempt: 0), "source_attempt_identity");
Reject(() => Make(s0, r0, p0, kind: (SourceSpawnPointKind)999), "source_point_kind");
// Different source anchors may share a cell or even XY. Identity is the source record, not artificial spacing.
var sameCell = Make(s0, r0, r0.CandidateAnchors[1], native: d0.Native, anchor: d0.Native);
SourceNativeSpawnValidation.RequireDistinctOrigins(map, [d0, sameCell]); checks++;
Check(sameCell.IdentitySha256 != d0.IdentitySha256, "same-cell/source-distinct points retained");
var map100 = new SourceSpawnMapIdentity(map.RevisionSha1, 100, "test-map100-explicit-fixture", proofs);
var foreign = Make(s0, r0, p0, sourceMap: map100);
Check(foreign.IdentitySha256 != d0.IdentitySha256 && policy.Project(foreign).Status == NewSourceDisplayStatus.ForeignSourceMap && policy.Project(foreign).Display is null, "cross-map identity and display isolation");
Reject(() => SourceNativeSpawnValidation.RequireDistinctOrigins(map, [foreign]), "foreign_source_map_or_manifest");
byte[] changedDat = (byte[])dat.Clone(); changedDat[p0.FileOffset] ^= 1;
Reject(() => SourceSpawnFileDigest.Capture(datProof.VirtualPath, changedDat, datProof.Sha256), "source_sha256_mismatch");
var changedProof = SourceSpawnFileDigest.Capture(datProof.VirtualPath, changedDat);
var changedMap = new SourceSpawnMapIdentity(map.RevisionSha1, map.SourceGsMapId, map.MapStem, proofs.Where(p => p.VirtualPath != datProof.VirtualPath).Append(changedProof));
Check(changedMap.IdentitySha256 != map.IdentitySha256, "content edit changes source manifest identity");
Reject(() => Make(s0, r0, p0, sourceMap: changedMap), "foreign_source_file");
var reorderedMap = new SourceSpawnMapIdentity(map.RevisionSha1.ToUpperInvariant(), 105, map.MapStem, proofs.Reverse());
Check(reorderedMap.IdentitySha256 == map.IdentitySha256, "canonical manifest order and digest hex case");
Reject(() => new SourceSpawnMapIdentity("bad", 105, map.MapStem, proofs), "revision_sha1");
Reject(() => new SourceSpawnMapIdentity(map.RevisionSha1, -1, map.MapStem, proofs), "source_map_id");
Reject(() => new SourceSpawnMapIdentity(map.RevisionSha1, 105, map.MapStem, []), "source_manifest_files");
Reject(() => new SourceSpawnMapIdentity(map.RevisionSha1, 105, map.MapStem, [datProof, datProof]), "duplicate_source_path");
Reject(() => SourceSpawnFileDigest.Capture("", dat), "source_path");
Reject(() => SourceSpawnFileDigest.Capture(datProof.VirtualPath, dat, "xyz"), "source_sha256");
try { ((IList<SourceSpawnFileDigest>)map.Files)[0] = datProof; throw new Exception("mutable manifest"); } catch (NotSupportedException) { checks++; }
var unsupported = NewSourceSpawnDisplayProjection.Unsupported("NEW-unproven-map", 105, 8).Project(d0);
Check(unsupported.Status == NewSourceDisplayStatus.UnsupportedPolicy && unsupported.Display is null && !unsupported.Activatable, "unsupported never claims projection success");
Reject(() => NewSourceSpawnDisplayProjection.ExplicitAffine("original", 105, 8, default, 0, 0, 1, 1), "explicit_new_policy_required");
foreach (double bad in new[] { 0, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
    Reject(() => NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-bad", 105, 8, default, 0, 0, bad, 1), "invalid_affine_configuration");
Reject(() => NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-bad", 105, 8, default, double.NaN, 0, 1, 1), "invalid_affine_configuration");
Reject(() => NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-bad", -1, 8, default, 0, 0, 1, 1), "projection_map_id");
Check(NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-overflow", 105, 8, default, 0, 0, double.MaxValue, 1).Project(d0).Status == NewSourceDisplayStatus.NonFiniteDisplay, "overflow is diagnostic not clipped display");
Check(policy.IdentitySha256 != NewSourceSpawnDisplayProjection.ExplicitAffine(policy.PolicyId, 105, 8,
    policy.NativeAnchor, policy.MetricAnchorX, policy.MetricAnchorZ, .64, -.16).IdentitySha256, "policy parameters independently identified");
Check(policy.Project(d0).PolicyIdentitySha256 == policy.IdentitySha256, "display carries complete policy identity");
Check(NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-precision-underflow", 105, 8, default, .1, .1,
    double.Epsilon, double.Epsilon).Project(d0).RoundTripStatus == NewSourceRoundTripStatus.OutsideInt32, "finite display can have unrepresentable inverse");
Reject(() => SourceSpawnFileDigest.Capture("bad\0path", dat), "source_path");
Reject(() => SourceSpawnFileDigest.Capture("bad\ud800path", dat), "source_path");
Reject(() => new SourceSpawnMapIdentity(map.RevisionSha1, 105, "", proofs), "map_stem");
void BadDescriptor(int line = 1, string? rowHash = null, int sortIndex = 0, int recordIndex = 0,
    int recordOffset = 12, int anchorIndex = 0, int anchorOffset = 131, string? recordHash = null, string key = "key")
    => _ = new SourceNativeSpawnDescriptor(map, key, 1, tableProof, line, rowHash ?? d0.TemplateRowSha256,
        datProof, sortIndex, recordIndex, recordOffset, recordHash ?? d0.DatRecordSha256, anchorIndex,
        anchorOffset, d0.Native, SourceSpawnPointKind.CandidateAnchor, null, d0.Native);
Reject(() => BadDescriptor(line: 0), "source_record_indices");
Reject(() => BadDescriptor(sortIndex: -1), "source_record_indices");
Reject(() => BadDescriptor(recordIndex: -1), "source_record_indices");
Reject(() => BadDescriptor(recordOffset: -1), "source_record_indices");
Reject(() => BadDescriptor(anchorIndex: -1), "source_record_indices");
Reject(() => BadDescriptor(anchorOffset: 0), "source_record_indices");
Reject(() => BadDescriptor(anchorOffset: int.MaxValue), "source_record_indices");
Reject(() => BadDescriptor(rowHash: "not-sha256"), "template_row_sha256");
Reject(() => BadDescriptor(recordHash: "not-sha256"), "dat_record_sha256");
Reject(() => BadDescriptor(key: ""), "source_template_key");
var inputArray = (SourceSpawnFileDigest[])proofs.Clone();
var immutableMap = new SourceSpawnMapIdentity(map.RevisionSha1, 105, map.MapStem, inputArray);
inputArray[0] = changedProof;
Check(immutableMap.IdentitySha256 == map.IdentitySha256 && immutableMap.Files.All(f => f.Sha256 != changedProof.Sha256), "caller cannot mutate manifest snapshot");
int[] edgeValues = [int.MinValue, int.MinValue + 1, -1025, -1024, -1023, -513, -512, -511, -33, -32, -31, -1, 0, 1, 31, 32, 511, 512, 1023, 1024, int.MaxValue - 1, int.MaxValue];
foreach (int x in edgeValues) foreach (int y in edgeValues)
{
    var point = new SourceNativePoint(x, y); var grid = SourceNativeGridCoordinates.From(point);
    Check((long)grid.RegionX * 512 + (long)grid.CellX * 32 + grid.WithinCellX == x &&
          (long)grid.RegionY * 1024 + (long)grid.CellY * 32 + grid.WithinCellY == y, "full-int32 exact decomposition");
    Check(grid.RegionX == x / 512 && grid.RegionY == y / 1024 && grid.WithinCellX is > -32 and < 32 && grid.WithinCellY is > -32 and < 32, "signed truncation remainder");
    var extreme = Make(s0, r0, p0, native: point, kind: SourceSpawnPointKind.PlacementCandidate, attempt: 0);
    var sample = policy.Project(extreme);
    Check(sample.Source.Native == point && extreme.Grid == grid, "extreme native preserved through diagnostic projection");
}
Check(SourceNativeGridCoordinates.From(new(-1, -1)) == new SourceNativeGridCoordinates(0, 0, 0, 0, -1, -1), "negative truncation not floor");
Check(SourceNativeGridCoordinates.From(new(-513, -1025)) == new SourceNativeGridCoordinates(-1, -1, 0, 0, -1, -1), "negative region boundary");
Check(SourceNativeSpawnValidation.Locate(new(-1, -1), new(0, 0, 1, 1)).Status == SourceNativeLocationStatus.InRange &&
    SourceNativeSpawnValidation.Locate(new(-1, -1), new(0, 0, 1, 1)).Grid.WithinCellX == -1, "source cell bounds do not normalize negative remainder");
Check(SourceNativeSpawnValidation.Locate(new(-32, 0), new(0, 0, 1, 1)).Status == SourceNativeLocationStatus.UnsafeOriginalCellIndex, "unsafe signed cell rejected");
Check(SourceNativeSpawnValidation.Locate(new(-512, 0), new(0, 0, 1, 1)).Status == SourceNativeLocationStatus.OutsideMap, "negative region outside bounded map");
Check(SourceNativeSpawnValidation.Locate(new(32768 * 512, 0), new(0, 0, 32768, 0)).Status == SourceNativeLocationStatus.UnsupportedSigned16RegionDelta, "signed16 region delta not wrapped");
Check(SourceNativeSpawnValidation.Locate(default, new(0, 0, 1000, 1000)).Status == SourceNativeLocationStatus.InvalidRegionRectangle, "region budget fail closed");
Check(SourceNativeSpawnValidation.Locate(default, new(-1, 0, 1, 1)).Status == SourceNativeLocationStatus.InvalidRegionRectangle, "invalid rect explicit");
Check(SourceNativeSpawnValidation.Locate(new(512, 1024), new(0, 0, 1, 1)).RegionArrayIndex == 3, "row-major source index");
Check(descriptors.All(d => !d.Activatable) && !catalog.Activatable, "no activation entry point");
var result = new {
    status = "PASS", checks, gs105 = new { anchors = descriptors.Count, initialCreationAttempts = 351, originalRegions = 82 },
    displayDiagnostics = new { insideClientPolygon = inside, exactNativeRoundTrip = exact, retainedAnchors = descriptors.Count, sorts = sortSummaries },
    map.IdentitySha256, sourceFiles = map.Files, negativeCases, originalGsExecuted = false, activatable = false,
    limitations = new[] { "NEW affine and convex point containment only; not source transform, disk clearance, paths, terrain, scatter, placement, script or live world.",
        "Candidate anchors have no attempt index; placement candidates are explicit caller claims, not proof of original RNG/terrain selection.",
        "Raw source bytes and manifests are checked; revision labels are not independent Git authentication." },
    anchors = diagnostics
};
File.WriteAllText(args[3], JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", checks, anchors = descriptors.Count, insideClientPolygon = inside, exactNativeRoundTrip = exact, originalGsExecuted = false, activatable = false }));
