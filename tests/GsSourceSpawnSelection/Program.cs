using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Server.GS.SourceSpawnSelection;

if (args.Length != 2) throw new ArgumentException("Usage: GsSourceSpawnSelection <pinned-original-raw-directory> <pinned-maps_s.pak>");
int checks = 0;
void Check(bool value, string label) { checks++; if (!value) throw new Exception(label); }
void Throws(Action action, string label)
{ checks++; try { action(); } catch (ArgumentException) { return; } throw new Exception("Expected rejection: " + label); }
string Sha(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] ReadRaw(string file, string hash, bool gzip = false)
{
    byte[] bytes;
    if (gzip) { using var input = new GZipStream(File.OpenRead(Path.Combine(args[0], file)), CompressionMode.Decompress); using var output = new MemoryStream(); input.CopyTo(output); bytes = output.ToArray(); }
    else bytes = File.ReadAllBytes(Path.Combine(args[0], file));
    Check(Sha(bytes) == hash, "pinned original " + file); return bytes;
}
using (var file = File.OpenRead(args[1]))
    Check(Convert.ToHexString(SHA256.HashData(file)).ToLowerInvariant() == "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585", "pinned original maps package");
byte[] mapList = ReadRaw("maps__map_list.ini", "495d259e88e587948297674aaa9bb00052351a06458aafaf5d7b57cd07148afb");
byte[] table = ReadRaw("npcs.original.txt.gz", "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47", true);
byte[] names = ReadRaw("settings__npc__npc_replace_name_old.txt", "d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7");
var pak = Recovered_KapkArchive.Open(args[1]);
const string west = "\\maps\\江南区\\泉州府西";
var loose = new Dictionary<string, byte[]> { ["\\maps\\map_list.ini"] = mapList, ["\\settings\\npcs.txt"] = table,
    ["\\settings\\npc\\npc_replace_name_old.txt"] = names, ["\\settings\\npc\\npc_replace_name_new.txt"] = names };
New_GsSpawnCatalog ReadCatalog(Dictionary<string, byte[]>? replacements = null)
{
    var supplied = new Dictionary<string, byte[]>(loose);
    if (replacements is not null) foreach (var row in replacements) supplied[row.Key] = row.Value;
    var source = new Recovered_GsFileSource([new Recovered_PakMount(3, "pinned-gs/maps_s.pak", pak)],
        supplied.Select(x => new Recovered_LooseMemoryFile(gbk.GetBytes(x.Key), x.Value, "pinned-test/" + Sha(x.Value))));
    return New_GsSpawnCatalogReader.Read(source, 105, New_GsSpawnCatalogReader.EvidenceRevision);
}
var catalog = ReadCatalog();
byte[] originalIni = pak.Read(gbk.GetBytes(west + ".ini")), originalDat = pak.Read(gbk.GetBytes(west + "Npc_S.dat"));
byte[][] IniNames(New_GsSpawnCatalog c, byte[] raw)
{
    // Latin1 is used only as a reversible byte container; no GBK decode/re-encode of native names.
    var lines = Encoding.Latin1.GetString(raw).Split('\n');
    return c.Sorts.Select(s => {
        string line = lines[s.IniNameLine - 1]; int equals = line.IndexOf('=');
        return Encoding.Latin1.GetBytes(line[(equals + 1)..].Trim(' ', '\t', '\r'));
    }).ToArray();
}
byte[][] DatNames(New_GsSpawnCatalog c, byte[] raw) => c.DynamicRecords.Select(d => raw.AsSpan(d.FileOffset + 32, 32).ToArray()).ToArray();
var data = New_GsSelectionCatalogAdapter.FromCatalogWithRawNames(catalog, IniNames(catalog, originalIni), DatNames(catalog, originalDat));
Check(data.Ini.Count == 5 && data.Dat.Count == 5 && data.Dat.Sum(d => d.Anchors.Count) == 138, "consume all five original sorts and 138 raw anchors");
Check(data.Dat.Select(d => (int)d.SignedPointCount).SequenceEqual(new[] { 29, 44, 4, 31, 30 }), "original signed counts");
Check(data.Ini.Select(i => i.Number).SequenceEqual(new[] { 85, 100, 1, 85, 80 }), "original attempts, not live counts");
Check(data.Diagnostics.Count == 0, "original order has no alignment diagnostics");
var sourceEvidence = catalog.Sources.Where(s => s.VirtualPath == west + ".ini" || s.VirtualPath == west + "Npc_S.dat")
    .Select(s => new { s.VirtualPath, s.ContentSha256, s.ByteCount }).ToArray();

New_GsSelectionPoint P(int x, int y) => new(x, y);
byte[] B(string value) => Encoding.ASCII.GetBytes(value);
New_GsQueryObservation K(int value) => New_GsQueryObservation.Known(value, "SYNTHETIC_QUERY_FIXTURE_NOT_NATIVE_WORLD");
New_GsQueryObservation U() => New_GsQueryObservation.Unknown("ORIGINAL_REGION_LAYERS_NOT_BOUND");
New_GsSelectionData Single(int number, New_GsSelectionPoint[] points, short? count = null)
    => new([new(B("n"), number)], [new(B("n"), count ?? checked((short)points.Length), points)]);
New_GsSelectionReceipt Pick(New_GsSelectionState s, Query q, SequenceRng r, New_GsSelectionMode mode = New_GsSelectionMode.Initial)
    => New_GsSelectionEngine.Choose(s, 0, mode, q, r);

// Every original anchor is an actual production-engine input. Occupied references force native fallback.
int consumedAnchors = 0;
for (int d = 0; d < data.Dat.Count; d++) for (int j = 0; j < data.Dat[d].Anchors.Count; j++)
{
    var refs = data.Dat.Select(x => Enumerable.Repeat(1, x.Anchors.Count).ToArray()).ToArray();
    var state = new New_GsSelectionState(data, refs);
    var rng = new SequenceRng(((uint)data.Dat[d].SignedPointCount, (uint)j), (64, 0));
    var query = new Query(_ => K(255), _ => throw new Exception("wrong base query"));
    var choice = New_GsSelectionEngine.Choose(state, d, New_GsSelectionMode.Initial, query, rng);
    Check(choice.Status == New_GsSelectionStatus.Complete && choice.AnchorIndex == j && choice.FinalPoint == data.Dat[d].Anchors[j], "raw original anchor preserved after rejected first ray step");
    Check(choice.BaseQueries == 0 && choice.RayQueries == 1 && state.ReferenceAt(d, j) == 2 && rng.Remaining == 0, "all-anchor fallback never base-rechecks");
    consumedAnchors++;
}

// Actual original 351 attempts with explicitly synthetic queries and creation observations.
var expectedDraws = new List<(uint, uint)>();
for (int i = 0; i < data.Ini.Count; i++) for (int a = 0; a < data.Ini[i].Number; a++)
{
    int c = data.Dat[i].SignedPointCount;
    if (c > data.Ini[i].Number || a >= c) expectedDraws.Add(((uint)c, 0));
    expectedDraws.Add((64, 0));
}
var allRng = new SequenceRng(expectedDraws.ToArray());
var allState = new New_GsSelectionState(data);
var allQuery = new Query(_ => K(4), _ => throw new Exception("initial must not use rebirth base"));
var all = New_GsSelectionEngine.ReplayInitial(allState, allQuery, allRng, 351, request => (request.AttemptIndex % 3) switch {
    0 => new(New_GsAllocationObservation.Failed, New_GsCreatorReturnObservation.Null, New_GsRegionMembershipObservation.Unknown, New_GsVisibilityObservation.Unknown, "SYNTHETIC_POOL_FAILURE"),
    1 => new(New_GsAllocationObservation.Succeeded, New_GsCreatorReturnObservation.Null, New_GsRegionMembershipObservation.Unknown, New_GsVisibilityObservation.Unknown, "SYNTHETIC_TEMPLATE_FAILURE"),
    _ => new(New_GsAllocationObservation.Succeeded, New_GsCreatorReturnObservation.NonNull, New_GsRegionMembershipObservation.NotJoined, New_GsVisibilityObservation.Unknown, "SYNTHETIC_NONNULL_WITHOUT_REGION") });
Check(all.Completed && all.Attempts.Count == 351 && allRng.Remaining == 0, "failure observations advance attempts without retry");
Check(allState.CopyReferences().Sum(x => x.Sum()) == 351, "selection references remain even when creation fails");
Check(all.Attempts.Count(x => x.Attempt.Selection.Branch == New_GsAnchorBranch.FirstEligibleUnreferenced) == 134, "first unused successes in synthetic fixture only");
Check(all.Attempts.All(x => x.Creation.Visibility == New_GsVisibilityObservation.Unknown), "no invented visible count");
Check(all.Attempts.Where(x => x.Creation.CreatorReturn == New_GsCreatorReturnObservation.NonNull).All(x => x.Creation.RegionMembership == New_GsRegionMembershipObservation.NotJoined), "nonnull does not imply region membership");

// Equality threshold enters scan; first eligible zero reference, not least referenced or random.
var basic = Single(3, [P(10, 20), P(30, 40), P(50, 60)]);
var priorityState = new New_GsSelectionState(basic);
var priorityQ = new Query(p => K(p == P(10, 20) ? 5 : p == P(30, 40) ? 4 : 255), _ => K(255));
var priorityRng = new SequenceRng((64, 0));
var priority = Pick(priorityState, priorityQ, priorityRng);
Check(priority.AnchorIndex == 1 && priority.BaseQueries == 2 && priority.FinalPoint == P(30, 40), "first qualified unused accepts 4 but ray rejects nonzero");
Check(priorityState.ReferenceAt(0, 0) == 0 && priorityState.ReferenceAt(0, 1) == 1 && priorityRng.Remaining == 0, "scan uses direction draw only");
var occupied = new New_GsSelectionState(basic, [new[] { 1, 0, 0 }]);
var occupiedChoice = Pick(occupied, new Query(_ => K(4), _ => K(0)), new SequenceRng((64, 0)));
Check(occupiedChoice.AnchorIndex == 1 && occupiedChoice.BaseQueries == 1, "occupied anchors not even base-queried");
var allOccupied = new New_GsSelectionState(basic, [new[] { 1, 9, 2 }]);
var fallback = Pick(allOccupied, new Query(_ => K(-1), _ => K(0)), new SequenceRng((3, 1), (64, 0)));
Check(fallback.AnchorIndex == 1 && fallback.BaseQueries == 0 && fallback.ReferenceAfter == 10, "fallback may pick highest reference and blocked origin");
var rejectAllQ = new Query(_ => K(5), _ => K(5));
var rejectedAll = Pick(new(basic), rejectAllQ, new SequenceRng((3, 2), (64, 16)));
Check(rejectedAll.BaseQueries == 3 && rejectedAll.AnchorIndex == 2 && rejectedAll.FinalPoint == P(50, 60), "rejected scan falls back without origin recheck");
var directQ = new Query(_ => K(255), _ => K(255));
var direct = Pick(new(Single(1, [P(1, 2), P(3, 4)])), directQ, new SequenceRng((2, 1), (64, 0)));
Check(direct.BaseQueries == 0 && direct.RayQueries == 1, "C greater than DAT-index Number directly random");

// Full EAX versus low-byte distinctions. Respawn cannot collapse onto the initial predicate.
var byteInitial = Pick(new(Single(1, [P(0, 0)])), new Query(_ => K(256), _ => K(256)), new SequenceRng((64, 0)));
Check(byteInitial.Branch == New_GsAnchorBranch.FirstEligibleUnreferenced && byteInitial.LastPassedStep == 249, "initial and ray truncate 256 to byte zero");
var byteRebirth = Pick(new(Single(1, [P(0, 0)])), new Query(_ => K(4), _ => K(256)), new SequenceRng((1, 0), (64, 0)), New_GsSelectionMode.Rebirth);
Check(byteRebirth.Branch == New_GsAnchorBranch.RandomFallback && byteRebirth.BaseQueries == 1, "rebirth base compares full EAX not byte");
var distinct = new Query(_ => K(255), _ => K(0));
var distinctChoice = Pick(new(Single(1, [P(0, 0)])), distinct, new SequenceRng((64, 0)), New_GsSelectionMode.Rebirth);
Check(distinctChoice.Branch == New_GsAnchorBranch.FirstEligibleUnreferenced && distinct.RebirthCalls == 1 && distinct.InitialCalls == 1, "rebirth base and ray routed to different original functions");

// Independent, precomputed reference vectors: all 64 raw entries and steps 1, 2, 248, 249.
using var vectorDoc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "reference-vectors.json")));
foreach (var vector in vectorDoc.RootElement.GetProperty("offsets").EnumerateArray())
{
    int direction = vector.GetProperty("direction").GetInt32(), step = vector.GetProperty("step").GetInt32();
    var expected = P(vector.GetProperty("dx").GetInt32(), vector.GetProperty("dy").GetInt32());
    Check(New_GsSelectionDirections.Offset(direction, step) == expected, "reference offset " + direction + "/" + step);
}
foreach (var (dir, end) in new[] { (0, P(0, 498)), (16, P(-498, 0)), (32, P(0, -498)), (48, P(498, 0)) })
{
    var q = new Query(_ => K(0), _ => K(0));
    var r = Pick(new(Single(1, [P(0, 0)])), q, new SequenceRng((64, (uint)dir)));
    Check(r.FinalPoint == end && r.RayQueries == 249 && r.LastPassedStep == 249, "full cardinal ray " + dir);
}
Check(New_GsSelectionDirections.Offset(1, 1) == P(-1, 1) && New_GsSelectionDirections.Offset(63, 1) == P(0, 1), "negative ASR asymmetry");
var twoSteps = Pick(new(Single(1, [P(100, 200)])), new Query(p => K(p.Y <= 202 ? 0 : 1), _ => K(0)), new SequenceRng((64, 0)));
Check(twoSteps.FinalPoint == P(100, 202) && twoSteps.LastPassedStep == 1 && twoSteps.RayQueries == 2, "keep last passed not first blocked");
var lateStop = Pick(new(Single(1, [P(0, 0)])), new Query(p => K(p.Y == 498 ? 1 : 0), _ => K(0)), new SequenceRng((64, 0)));
Check(lateStop.FinalPoint == P(0, 496) && lateStop.LastPassedStep == 248 && lateStop.RayQueries == 249, "249th step failure retains 248");
var noAccumulate = Pick(new(Single(1, [P(100, 200)])), new Query(_ => K(0), _ => K(0)), new SequenceRng((64, 0)));
Check(noAccumulate.FinalPoint == P(100, 698), "ray offsets always from original base");
var overflowState = new New_GsSelectionState(Single(0, [P(int.MaxValue, 0)]), [new[] { int.MaxValue }]);
var overflow = Pick(overflowState, new Query(_ => K(0), _ => K(0)), new SequenceRng((1, 0), (64, 48)));
Check(overflow.ReferenceAfter == int.MinValue && overflow.FinalPoint == P(unchecked(int.MaxValue + 498), 0), "native int32 reference and coordinates wrap");
var rawX = new byte[256]; var rawY = new byte[256];
for (int d = 0; d < 64; d++) { var p = New_GsSelectionDirections.Raw(d); BinaryPrimitives.WriteInt32LittleEndian(rawX.AsSpan(d * 4), p.X); BinaryPrimitives.WriteInt32LittleEndian(rawY.AsSpan(d * 4), p.Y); }
Check(Sha(rawX) == New_GsSelectionDirections.DXLittleEndianSha256 && Sha(rawY) == New_GsSelectionDirections.DYLittleEndianSha256, "both table byte hashes match pinned original initialized data");
Throws(() => New_GsSelectionDirections.Offset(64, 1), "bad direction"); Throws(() => New_GsSelectionDirections.Offset(0, 0), "step zero"); Throws(() => New_GsSelectionDirections.Offset(0, 250), "step 250");

// Reference-count lifecycle: release before selection, same point allowed, zero release succeeds.
var rebirthState = new New_GsSelectionState(Single(2, [P(10, 10), P(20, 20)]), [new[] { 1, 1 }]);
var rebirthQ = new Query(_ => K(4), _ => K(0));
var rebirth = New_GsSelectionEngine.ReplayRebirthSelection(rebirthState, B("n"), 1, P(-5, -5), rebirthQ, new SequenceRng((64, 0)));
Check(rebirth.Completed && rebirth.Release.ReferenceBefore == 1 && rebirth.Release.ReferenceAfter == 0 && rebirth.Selection!.ReferenceBefore == 0 && rebirth.Selection.ReferenceAfter == 1, "rebirth decrements before increment");
Check(rebirth.ResultAnchorIndex == 1 && rebirth.ResultSavedPoint == P(20, 20), "rebirth may select exact same anchor");
Check(rebirthState.CopyReferences()[0].SequenceEqual(new[] { 1, 1 }), "same-anchor rebirth net counters unchanged");
var zeroRelease = new New_GsSelectionState(Single(1, [P(0, 0)]));
var zeroReceipt = New_GsSelectionEngine.Release(zeroRelease, B("n"), 0);
Check(zeroReceipt.Released && zeroReceipt.ReferenceAfter == 0, "release succeeds even at zero");
var negativeRelease = new New_GsSelectionState(Single(1, [P(0, 0)]), [new[] { int.MinValue }]);
Check(New_GsSelectionEngine.Release(negativeRelease, B("n"), 0).ReferenceAfter == int.MaxValue, "release wraps before signed clamp");
foreach (var name in new byte[]?[] { null, B("missing") })
{
    var unchanged = New_GsSelectionEngine.ReplayRebirthSelection(new(Single(1, [P(0, 0)])), name, 0, P(99, 98), new Query(_ => throw new Exception("must not query"), _ => throw new Exception("must not query")), new SequenceRng());
    Check(unchanged.Completed && !unchanged.Release.Released && unchanged.ResultAnchorIndex == 0 && unchanged.ResultSavedPoint == P(99, 98), "release false skips reselect and preserves saved state");
}
var minusOne = New_GsSelectionEngine.ReplayRebirthSelection(zeroRelease, B("n"), -1, P(99, 98), rebirthQ, new SequenceRng());
Check(minusOne.Completed && minusOne.ResultAnchorIndex == -1 && minusOne.Selection is null, "minus-one release skips reselect");
Check(New_GsSelectionEngine.Release(zeroRelease, B("n"), -2).InvalidInput && New_GsSelectionEngine.Release(zeroRelease, B("n"), 1).InvalidInput, "NEW bounds diagnostics rather than native unsafe reads");
string prefix = new('a', 32);
var prefixData = new New_GsSelectionData([new(B(prefix + "x"), 1), new(B(prefix + "y"), 1)],
    [new(B(prefix + "x"), 1, [P(10, 10)]), new(B(prefix + "y"), 1, [P(20, 20)])]);
var prefixState = new New_GsSelectionState(prefixData, [new[] { 1 }, new[] { 1 }]);
var prefixR = New_GsSelectionEngine.ReplayRebirthSelection(prefixState, B(prefix + "x"), 0, P(90, 90), rebirthQ, new SequenceRng((1, 0), (64, 0)));
Check(prefixR.Release.DatIndex == 1 && prefixR.Selection!.DatIndex == 0 && prefixState.ReferenceAt(1, 0) == 0 && prefixState.ReferenceAt(0, 0) == 2, "release last-32-byte match differs from full-name reselect");
var prefixNoExact = new New_GsSelectionState(prefixData, [new[] { 1 }, new[] { 1 }]);
var prefixNone = New_GsSelectionEngine.ReplayRebirthSelection(prefixNoExact, B(prefix + "z"), 0, P(90, 90), rebirthQ, new SequenceRng());
Check(prefixNone.Completed && prefixNone.Release.Released && prefixNone.Selection!.Status == New_GsSelectionStatus.NoNameMatch && prefixNone.ResultAnchorIndex == -1 && prefixNone.ResultSavedPoint == P(90, 90), "release true but no exact reselect writes -1 and preserves coordinates");

// Model uncertainty: unknown is neither zero nor 255, and cannot produce final coordinates.
var unknownBaseState = new New_GsSelectionState(Single(1, [P(0, 0)]));
var unknownBase = Pick(unknownBaseState, new Query(_ => U(), _ => U()), new SequenceRng());
Check(unknownBase.Status == New_GsSelectionStatus.UnknownQuery && unknownBase.FinalPoint is null && unknownBaseState.ReferenceAt(0, 0) == 0, "unknown base stops before any RNG/reference mutation");
var unknownRayState = new New_GsSelectionState(Single(0, [P(0, 0)]));
var unknownRay = Pick(unknownRayState, new Query(_ => U(), _ => U()), new SequenceRng((1, 0), (64, 0)));
Check(unknownRay.Status == New_GsSelectionStatus.UnknownQuery && unknownRay.FinalPoint is null && unknownRay.ReferenceAfter == 1 && unknownRayState.ReferenceAt(0, 0) == 1, "unknown ray discloses committed reference, no invented rollback");
var unknownRebirth = New_GsSelectionEngine.ReplayRebirthSelection(new(Single(1, [P(0, 0)]), [new[] { 1 }]), B("n"), 0, P(9, 9), new Query(_ => U(), _ => U()), new SequenceRng());
Check(!unknownRebirth.Completed && unknownRebirth.Release.Released && unknownRebirth.Release.ReferenceAfter == 0, "unknown rebirth cannot be applied and reports preceding release");
var interrupted = New_GsSelectionEngine.ReplayInitial(new(Single(1, [P(0, 0)])), new Query(_ => U(), _ => U()), new SequenceRng(), 1, _ => throw new Exception("must not create after unknown query"));
Check(!interrupted.Completed && interrupted.Attempts.Count == 0 && interrupted.UnresolvedSelection!.Status == New_GsSelectionStatus.UnknownQuery, "unknown stops initial replay");

foreach (short count in new short[] { 0, -1 })
{
    var invalid = Pick(new(Single(1, [], count)), new Query(_ => throw new Exception("invalid query"), _ => throw new Exception("invalid query")), new SequenceRng());
    Check(invalid.Status == New_GsSelectionStatus.InvalidInput && invalid.Detail == "native_nonpositive_point_count_unsafe", "nonpositive C is explicitly NEW safety boundary");
}
Check(Pick(new(Single(1, [P(0, 0)], 2)), new Query(_ => K(0), _ => K(0)), new SequenceRng()).Detail == "point_count_storage_mismatch", "mismatched storage boundary");
foreach (int number in new[] { 0, -7 })
{
    var noAttempts = New_GsSelectionEngine.ReplayInitial(new(Single(number, [P(0, 0)])), new Query(_ => throw new Exception("must not query"), _ => throw new Exception("must not query")), new SequenceRng(), 0, _ => throw new Exception("must not create"));
    Check(noAttempts.Completed && noAttempts.Attempts.Count == 0, "Number <= zero makes no initial attempt");
}
var noMatch = new New_GsSelectionData([new(B("missing"), 5)], [new(B("n"), 1, [P(1, 1)])]);
var skip = New_GsSelectionEngine.ReplayInitial(new(noMatch), allQuery, new SequenceRng(), 0, _ => throw new Exception("must not create"));
Check(skip.Completed && skip.Attempts.Count == 0 && skip.Diagnostics.Any(x => x.Code == "ini_name_without_dat_match"), "unmatched INI skips without consuming attempts/RNG");
var invalidRngState = new New_GsSelectionState(Single(1, [P(0, 0)]));
var invalidRng = Pick(invalidRngState, new Query(_ => K(0), _ => K(0)), new SequenceRng((64, 64)));
Check(invalidRng.Status == New_GsSelectionStatus.InvalidRandomResult && invalidRngState.ReferenceAt(0, 0) == 1, "bad RNG contract diagnosed after already-performed increment");

// Alter original DAT bytes; use production frozen parser plus production new adapter/engine.
byte[] Reordered(params int[] order)
{
    using var output = new MemoryStream(); byte[] header = originalDat[..12]; BinaryPrimitives.WriteUInt32LittleEndian(header, (uint)order.Length); output.Write(header);
    foreach (int d in order)
    {
        int start = catalog.DynamicRecords[d].FileOffset, end = d + 1 == catalog.DynamicRecords.Count ? originalDat.Length : catalog.DynamicRecords[d + 1].FileOffset;
        output.Write(originalDat.AsSpan(start, end - start));
    }
    return output.ToArray();
}
byte[] reorderedDat = Reordered(0, 1, 4, 2, 3);
var reorderedCatalog = ReadCatalog(new() { [west + "Npc_S.dat"] = reorderedDat });
var reorderedData = New_GsSelectionCatalogAdapter.FromCatalogWithRawNames(reorderedCatalog, IniNames(reorderedCatalog, originalIni), DatNames(reorderedCatalog, reorderedDat));
Check(reorderedData.Diagnostics.Count(x => x.Code == "ini_dat_index_mismatch") == 3, "DAT reorder is diagnosed");
var reorderedMoon = New_GsSelectionEngine.Choose(new(reorderedData), 3, New_GsSelectionMode.Initial, allQuery, new SequenceRng((64, 0)));
Check(reorderedCatalog.Sorts[2].InitialCreationAttempts == 1 && reorderedCatalog.Sorts[2].NativeAnchorNumberOperand == 85 && reorderedMoon.Branch == New_GsAnchorBranch.FirstEligibleUnreferenced, "outer moon Number 1 remains while DAT-index Number 85 changes branch");
byte[] duplicateDat = (byte[])originalDat.Clone();
int lastName = catalog.DynamicRecords[4].FileOffset + 32;
originalDat.AsSpan(catalog.DynamicRecords[0].FileOffset + 32, 32).CopyTo(duplicateDat.AsSpan(lastName, 32));
var duplicateCatalog = ReadCatalog(new() { [west + "Npc_S.dat"] = duplicateDat });
var duplicateData = New_GsSelectionCatalogAdapter.FromCatalogWithRawNames(duplicateCatalog, IniNames(duplicateCatalog, originalIni), DatNames(duplicateCatalog, duplicateDat));
var duplicateReplay = New_GsSelectionEngine.ReplayInitial(new(duplicateData), allQuery, new SequenceRng((64, 0)), 1, _ => New_GsCreationReceipt.Unknown);
Check(!duplicateReplay.Completed && duplicateReplay.Attempts.Count == 1 && duplicateReplay.Attempts[0].Attempt.Selection.DatIndex == 4 && duplicateReplay.Attempts[0].Attempt.OuterNumber == 85 && duplicateReplay.Attempts[0].Attempt.AnchorNumberOperand == 80, "last duplicate DAT match uses Number at DAT index, not outer index");
Check(duplicateReplay.Diagnostics.Any(x => x.Code == "duplicate_dat_name_last_match_selected"), "duplicate source names preserved/diagnosed");
byte[] extraDat = Reordered(0, 1, 2, 3, 4, 0);
var extraCatalog = ReadCatalog(new() { [west + "Npc_S.dat"] = extraDat });
var extraData = New_GsSelectionCatalogAdapter.FromCatalogWithRawNames(extraCatalog, IniNames(extraCatalog, originalIni), DatNames(extraCatalog, extraDat));
var extraReplay = New_GsSelectionEngine.ReplayInitial(new(extraData), allQuery, new SequenceRng(), 1, _ => throw new Exception("unsafe DAT index must not create"));
Check(!extraReplay.Completed && extraReplay.UnresolvedSelection!.Detail == "native_anchor_ini_index_out_of_range" && extraReplay.Diagnostics.Any(x => x.Code == "native_anchor_ini_index_out_of_range"), "out-of-range DAT operand preserves data but blocks unsafe emulation");
var badRawNames = DatNames(catalog, originalDat); badRawNames[0][0] ^= 1;
Throws(() => New_GsSelectionCatalogAdapter.FromCatalogWithRawNames(catalog, IniNames(catalog, originalIni), badRawNames), "raw names must match exact catalog input");

// Known recurrence only; not original startup seed or shared call replay.
var lcg = new New_GsObservedLcg(0);
Check(lcg.Next(0) == 0 && lcg.State == 0, "zero bound leaves seed unchanged");
Check(lcg.Next(4) == 1 && lcg.State == 29573u && lcg.Next(64) == 62 && lcg.State == 114684094u, "hypothetical seed-zero two-draw vector");
var wrappedLcg = new New_GsObservedLcg(uint.MaxValue);
Check(wrappedLcg.Next(64) == 32 && wrappedLcg.State == 25696u, "uint LCG wraps without checked-overflow failure");
for (uint seed = 0; seed < 64; seed++)
{
    var r = new New_GsObservedLcg(seed); uint a = r.Next(4), d = r.Next(64);
    Check(d % 4 == (a + 1) % 4, "C=4 anchor/direction modulo correlation under no interleaving");
}
var frozenCounters = priorityState.CopyReferences(); frozenCounters[0][1] = 999;
Check(priorityState.ReferenceAt(0, 1) == 1, "reference snapshots do not expose mutable state");
var nameCopy = data.Ini[0].CopyNameBytes(); nameCopy[0] ^= 1;
Check(!nameCopy.SequenceEqual(data.Ini[0].CopyNameBytes()), "input raw names are owned");

Console.WriteLine(JsonSerializer.Serialize(new {
    status = "PASS", checks, source = new { map = 105, sorts = data.Dat.Count, consumedAnchors, sourceInitialAttempts = 351, files = sourceEvidence },
    syntheticReplay = new { attempts = all.Attempts.Count, referencesAfter = allState.CopyReferences().Sum(x => x.Sum()),
        scanSelections = 134, fallbackSelections = 217, allocationFailed = all.Attempts.Count(x => x.Creation.Allocation == New_GsAllocationObservation.Failed),
        creatorNull = all.Attempts.Count(x => x.Creation.CreatorReturn == New_GsCreatorReturnObservation.Null),
        nonNullWithoutRegion = all.Attempts.Count(x => x.Creation.CreatorReturn == New_GsCreatorReturnObservation.NonNull),
        actualNativeAllocated = "UNKNOWN", actualNativeRegionMembers = "UNKNOWN", actualNativeVisible = "UNKNOWN" },
    originalGsExecuted = false, originalRegionPredicatesBound = false, originalRngStateReplayed = false,
    originalLivePopulationClaimed = false, onlineWorldActivated = false, fullIntegrationBuild = false
}));

sealed class Query(Func<New_GsSelectionPoint, New_GsQueryObservation> initial,
    Func<New_GsSelectionPoint, New_GsQueryObservation> rebirth) : INew_GsSelectionQueries
{
    public int InitialCalls { get; private set; }
    public int RebirthCalls { get; private set; }
    public New_GsQueryObservation InitialAndRay(New_GsSelectionPoint point) { InitialCalls++; return initial(point); }
    public New_GsQueryObservation RebirthBase(New_GsSelectionPoint point) { RebirthCalls++; return rebirth(point); }
}
sealed class SequenceRng(params (uint Bound, uint Value)[] values) : INew_GsSelectionRandom
{
    private int index;
    public int Remaining => values.Length - index;
    public uint Next(uint bound)
    {
        if (index >= values.Length) throw new Exception("unexpected RNG draw " + bound);
        var value = values[index++];
        if (value.Bound != bound) throw new Exception($"RNG bound expected {value.Bound}, got {bound}");
        return value.Value;
    }
}
