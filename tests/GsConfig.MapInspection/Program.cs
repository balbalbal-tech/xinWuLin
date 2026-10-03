using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Bootstrap;
using Jianxia2.Server.GS.Maps;

internal static class Program
{
    private static int _checks, _scenarios; private static readonly List<string> Assertions = [];
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s);
    private static string Sha(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void Check(bool value, string why) { _checks++; if (!value) throw new Exception(why); Assertions.Add(why); }
    private static void Test(string name, Action test) { test(); _scenarios++; Console.WriteLine("PASS " + name); }
    private static void Reject(Action action, string why) { bool rejected = false; try { action(); } catch (Exception e) when (e is ArgumentException or FormatException) { rejected = true; } Check(rejected, why); }
    private static SuppliedInput[] Base(string names = "") => [new(SuppliedInputKind.LooseIni, "/server_package.ini"u8, B("[Package]\nPath=\\data\n" + names), "fixture-package-list"),
        new(SuppliedInputKind.LooseIni, "/settings/gs_version.ini"u8, "[version]\nGameSvrVerion=309\n"u8, "fixture-version")];
    private static SuppliedInput Loose(string path, byte[] data, string label = "map-fixture") => new(SuppliedInputKind.MapLooseBytes, B(path), data, label);
    private static SuppliedInput[] Metadata(string rect = "1,2,2,2", int count = 1, string assignments = "1") => [
        Loose("/maps/map_list.ini", "[List]\n100=place\n"u8.ToArray(), "list"),
        Loose($"/maps/worldset_{count}.ini", B("[WorldList]\nWorld_100=" + assignments + "\n"), "worldset"),
        Loose("/maps/place.wor", B("[MAIN]\nrect=" + rect + "\n"), "wor")];
    private static void Put(byte[] b, int at, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at), value);
    private static byte[] Region(int x = 519, int y = 2057, int count = 1)
    {
        byte[] bytes = new byte[52 + 12 + count * 80]; Put(bytes, 0, 6); Put(bytes, 24, (uint)(bytes.Length - 52)); Put(bytes, 52, (uint)count);
        for (int i = 0; i < count; i++) { int at = 64 + i * 80; "raw-template"u8.CopyTo(bytes.AsSpan(at)); "raw-name"u8.CopyTo(bytes.AsSpan(at + 32)); Put(bytes, at + 64, (uint)x); Put(bytes, at + 68, (uint)y); }
        return bytes;
    }
    private static byte[] Package(params (string Path, byte[] Data, bool Corrupt)[] values)
    {
        var entries = values.Select(v => (Id: Recovered_KapkArchive.FilenameHash(B(v.Path)), v.Data, v.Corrupt)).OrderBy(v => v.Id).ToArray();
        int index = 32 + entries.Sum(e => e.Data.Length); byte[] bytes = new byte[index + entries.Length * 16];
        "KAPK"u8.CopyTo(bytes); Put(bytes, 4, (uint)entries.Length); Put(bytes, 8, (uint)index); Put(bytes, 12, 32); int offset = 32;
        for (int i = 0; i < entries.Length; i++) { var e = entries[i]; int at = index + i * 16; e.Data.CopyTo(bytes, offset); Put(bytes, at, e.Id); Put(bytes, at + 4, (uint)offset);
            Put(bytes, at + 8, e.Corrupt ? 3U : (uint)e.Data.Length); Put(bytes, at + 12, (uint)e.Data.Length | (e.Corrupt ? Recovered_KapkArchive.CompressedMethod : 0)); offset += e.Data.Length; }
        Put(bytes, 16, Recovered_KapkArchive.Crc32(bytes.AsSpan(index))); return bytes;
    }
    private static SuppliedInput Pak(string name, bool corrupt = false) => new(SuppliedInputKind.Package, B("/data/" + name), Package(
        ("/maps/map_list.ini", "[List]\n100=place\n"u8.ToArray(), false), ("/maps/worldset_1.ini", "[WorldList]\nWorld_100=1\n"u8.ToArray(), false),
        ("/maps/place.wor", "[MAIN]\nrect=1,2,1,2\n"u8.ToArray(), false), ("/maps/place/v_002/001_Region_S.dat", corrupt ? [0] : Region(), corrupt)), name);
    private static MapInspectionReport Inspect(SuppliedInput[]? loose = null, MapInspectionRequest? request = null) =>
        Recovered_ConfigBootstrap.Inspect(Base(), request ?? new(100, 1, [1]), loose ?? Metadata()).MapInspection!;
    private static void Synthetic()
    {
        Test("optional map inspection and explicit selection", () => {
            Check(Recovered_ConfigBootstrap.Inspect(Base()).MapInspection is null, "old bootstrap does not request maps implicitly");
            var noMatch = Inspect(Metadata(assignments: "2"));
            Check(noMatch.MapInspectionSucceeded && noMatch.AssignmentMatched == false && noMatch.Regions.Count == 0 && noMatch.Resources.Count == 2, "nonmatching assignment never queries wor/regions");
            var duplicate = Inspect(Metadata(count: 2, assignments: "2,2"), new(100, 2, [2]));
            Check(duplicate.MatchingServerIndices.SequenceEqual(new[] { 2, 2 }) && duplicate.Resources[1].File.QueryPathHex == Convert.ToHexString("\\maps\\worldset_2.ini"u8), "ServerCount suffix and duplicate matches retained");
            for (int count = 1; count <= 16; count++)
            {
                var selected = Inspect(Metadata(count: count, assignments: count.ToString()), new(100, count, [count]));
                Check(selected.AssignmentMatched == true && selected.Resources[1].File.QueryPathHex == Convert.ToHexString(Recovered_MapInputs.WorldsetPath(count)), "every supported ServerCount selects its own explicit worldset " + count);
            }
            var maxIndices = Inspect(Metadata(), new(100, 1, Enumerable.Range(1, 16)));
            Check(maxIndices.ExplicitEffectiveServerIndices.Count == 16 && maxIndices.AssignmentMatched == true, "maximum16 effective indices preserved");
            foreach (var action in new Action[] { () => new MapInspectionRequest(101, 1, [1]), () => new MapInspectionRequest(100, 0, [1]), () => new MapInspectionRequest(100, 17, [1]), () => new MapInspectionRequest(100, 1, []), () => new MapInspectionRequest(100, 1, [0]) }) Reject(action, "unsupported/ineffective request rejected before data reads");
            int yielded = 0; IEnumerable<int> Infinite() { while (true) { yielded++; yield return 1; } }
            Reject(() => new MapInspectionRequest(100, 1, Infinite()), "infinite effective index list bounded"); Check(yielded == 17, "at most17 indices observed");
        });
        Test("present absent and raw records remain distinct", () => {
            var raw = Region(); string before = Sha(raw); var m = Inspect([.. Metadata(), Loose("/maps/place/v_002/001_Region_S.dat", raw)]);
            Check(m.Complete && m.MapInspectionSucceeded && m.CandidateCount == 2 && m.ReadableRegionMembers == 1 && m.AbsentRegionMembers == 1 && m.RejectedRegionMembers == 0, "absent region is not whole-map failure");
            Check(m.FixedNpcRecords.Count == 1 && m.FixedRecordRegions == 1 && !m.NpcCreated && !m.WorldCreated && !m.ServerConfigurationRead, "descriptors only, no entity/servercfg side effects");
            var record = m.FixedNpcRecords.Single(); Check(record.TemplateKeyHex == Convert.ToHexString("raw-template"u8) && record.GsPositionX == 519 && record.GsPositionY == 2057 && !record.ScriptValidatedOrExecuted, "raw key and GS coordinates retained");
            Check(record.Raw80Hex == Convert.ToHexString(raw.AsSpan(64, 80)) && Sha(raw) == before, "original record bytes and caller input unchanged");
        });
        Test("malformed present and legacy short never become absent", () => {
            var bad = Inspect([.. Metadata(), Loose("/maps/place/v_002/001_Region_S.dat", new byte[52])]);
            Check(!bad.MapInspectionSucceeded && bad.Complete && bad.RejectedRegionMembers == 1 && bad.AbsentRegionMembers == 1, "malformed present rejected separately while absent stays absent");
            Check(bad.Regions[0].Status == "RejectedPresentRegionMember" && bad.Regions[0].Sha256 == Sha(new byte[52]) && bad.RawFixedRecordDigest is null, "malformed source provenance retained, partial record digest withheld");
            var shortFile = Inspect([.. Metadata(), Loose("/maps/place/v_002/001_Region_S.dat", new byte[51])]);
            Check(shortFile.MapInspectionSucceeded && shortFile.Regions[0].LegacyShortFile == true && shortFile.ReadableRegionMembers == 1, "51byte legacy present remains readable and distinct from absence");
        });
        Test("same FileSource loose and package first-match no fallback", () => {
            SuppliedInput[] inputs = [.. Base("0=first.pak\n1=later.pak\n"), Pak("first.pak", true), Pak("later.pak")];
            var decoded = Recovered_ConfigBootstrap.Inspect(inputs, new(100, 1, [1]), [Loose("/maps/place.wor", "[MAIN]\nrect=1,2,2,2\n"u8.ToArray())]).MapInspection!;
            Check(decoded.RejectedRegionMembers == 1 && decoded.Regions[0].Status == "SelectedSourceDecodeRejected" && decoded.AbsentRegionMembers == 0, "corrupt first selected member cannot retry later package");
            Check(decoded.CandidateDigest is null, "unavailable decoded bytes do not claim complete candidate digest");
            Check(!decoded.Complete && decoded.CandidateCount == 2 && decoded.QueriedCandidateCount == 1, "first decode rejection aborts before another candidate allocation");
            var malformed = Recovered_ConfigBootstrap.Inspect([.. Base("0=valid.pak\n"), Pak("valid.pak")], new(100, 1, [1]), [Loose("/maps/map_list.ini", "missing_equals"u8.ToArray(), "bad-loose")]).MapInspection!;
            Check(!malformed.MapInspectionSucceeded && malformed.Resources[0].File.Origin?.SourceId == "bad-loose" && malformed.Resources[0].File.Sha256 == Sha("missing_equals"u8.ToArray()), "malformed loose map_list shadows valid package with no parse fallback");
            var overridden = Recovered_ConfigBootstrap.Inspect([.. Base("0=valid.pak\n"), Pak("valid.pak")], new(100, 1, [1]), [Loose("/maps/place/v_002/001_Region_S.dat", Region(521), "edited-source")]).MapInspection!;
            Check(overridden.FixedNpcRecords[0].GsPositionX == 521 && overridden.Regions[0].Origin?.SourceId == "edited-source", "loose source edit changes raw result/origin ahead of package");
        });
        Test("metadata and virtual-source guards", () => {
            var absent = Recovered_ConfigBootstrap.Inspect(Base(), new(100, 1, [1])).MapInspection!;
            Check(!absent.MapInspectionSucceeded && absent.Status == "required_map_list_unavailable", "missing required map metadata is not a missing region");
            Reject(() => Loose("/servercfg.ini", []), "map loose cannot bind servercfg"); Reject(() => Loose("/maps/a/../b.wor", []), "map virtual traversal rejected");
            Reject(() => Recovered_ConfigBootstrap.Inspect(Base(), mapLooseInputs: Metadata()), "map loose requires explicit request");
            int yielded = 0; IEnumerable<SuppliedInput> Infinite() { var f = Metadata()[0]; while (true) { yielded++; yield return f; } }
            Reject(() => Recovered_ConfigBootstrap.Inspect(Base(), new(100, 1, [1]), Infinite()), "infinite map input catalog bounded"); Check(yielded == 33, "at most33 map objects consumed");
            var unsafeStem = Inspect([Loose("/maps/map_list.ini", "[List]\n100=../servercfg\n"u8.ToArray()), .. Metadata().Skip(1)]);
            Check(!unsafeStem.MapInspectionSucceeded && unsafeStem.Resources.Count == 2, "unsafe derived query is rejected before wor lookup");
        });
        Test("bounded candidate and fixed-record reports", () => {
            var regions = Inspect(Metadata("0,0,2048,0"));
            Check(regions.CandidateCount == 2049 && regions.QueriedCandidateCount == 0 && !regions.Complete && regions.Status.Contains("budget"), "over2048 candidates rejected before scanning");
            var records = Inspect([.. Metadata("1,2,1,2"), Loose("/maps/place/v_002/001_Region_S.dat", Region(count: 4097))]);
            Check(!records.Complete && records.FixedNpcRecords.Count == 0 && records.Status.Contains("record_budget"), "over4096 raw records cannot amplify JSON report");
        });
        Test("aggregate region byte budget", () => {
            var bytes = new byte[8 * 1024 * 1024]; Put(bytes, 0, 6);
            var files = Metadata("0,0,8,0").Concat(Enumerable.Range(0, 9).Select(x => Loose($"/maps/place/v_000/{x:D3}_Region_S.dat", bytes))).ToArray();
            var r = Inspect(files);
            Check(!r.Complete && r.ReadableRegionMembers == 8 && r.ReadableRegionBytes == 64L * 1024 * 1024 && r.QueriedCandidateCount == 9 && r.Status.Contains("byte_budget"), "aggregate budget stops before parsing ninth8MiB region");
        });
    }
    public static int Main(string[] args)
    {
        try
        {
            Synthetic(); MapInspectionReport? original = null;
            if (args.Length != 5) throw new ArgumentException("Explicit package-config/settings/maps/serverlist/output paths required");
            var raw = args.Take(4).Select(File.ReadAllBytes).ToArray(); var before = raw.Select(Sha).ToArray();
            SuppliedInput[] source = [new(SuppliedInputKind.LooseIni, "/server_package.ini"u8, raw[0], "original-config"),
                new(SuppliedInputKind.Package, "/data/settings_s.pak"u8, raw[1], "original-settings"), new(SuppliedInputKind.Package, "/data/maps_s.pak"u8, raw[2], "original-maps"),
                new(SuppliedInputKind.Package, "/data/serverlist.pak"u8, raw[3], "original-serverlist")];
            Test("actual explicit catalogue Map100 inspection", () => {
                var r = Recovered_ConfigBootstrap.Inspect(source, new(100, 1, [1])); original = r.MapInspection!; var m = original;
                Check(r.ConfigurationReadSuccess && !r.ServerReady && m.MapInspectionSucceeded && m.Complete, "actual config/map source success does not imply ServerReady");
                Check(m.CandidateCount == 540 && m.QueriedCandidateCount == 540 && m.ReadableRegionMembers == 301 && m.AbsentRegionMembers == 239 && m.RejectedRegionMembers == 0, "actual540 candidates:301readable239absent");
                Check(m.FixedNpcRecords.Count == 38 && m.FixedRecordRegions == 36 && m.ReadableRegionBytes == 637202, "38 fixed records in36 regions, no dynamic total claim");
                Check(m.CandidateDigest == "400721dd1e676f206832a698e69f6e5ba192731911d6a7a71ec1d47013b2121c" && m.RawFixedRecordDigest == "1e284d7c516a527de429cbada69a7003d1fc664af80a023981670d5d10731391", "independent original candidate/raw-record digest matches");
                Check(m.Resources.Select(x => x.File.Sha256).SequenceEqual(new[] { "53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495", "908f55002b3912370c8e4d942ce46443bd94a957942e8fdfbfda756297a3d552", "565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3" }), "map_list/worldset/wor exact byte hashes");
                Check(m.Resources.All(x => x.File.Origin?.ConfigurationKey == 3 && x.File.Origin.MountIndex == 1) && m.Regions.Where(x => x.Sha256 != null).All(x => x.Origin?.SourceId == "original-maps"), "shared mounted FileSource tracks key3/mount1 map sources");
                foreach (var n in m.FixedNpcRecords) Check(Recovered_RegionCoordinate.FromGsPosition(n.GsPositionX, n.GsPositionY) == new Recovered_RegionCoordinate(n.RegionX, n.RegionY), "raw coordinate belongs to original containing region");
                for (int i = 0; i < 4; i++) Check(Sha(File.ReadAllBytes(args[i])) == before[i], "original disk bytes unchanged " + i);
            });
            File.WriteAllText(args[4], JsonSerializer.Serialize(new { Passed = true, Scenarios = _scenarios, Checks = _checks, Assertions, Original = original, OriginalGsExecuted = false, WorlddbRead = false }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine($"GS_MAP_INSPECTION PASS scenarios={_scenarios} checks={_checks}"); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
}
