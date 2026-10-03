using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;

using Pak = Jianxia2.GS.Recovered_KapkArchive;
using Source = Jianxia2.Server.GS.Files.Recovered_GsFileSource;
using Mount = Jianxia2.Server.GS.Files.Recovered_PakMount;
using Loose = Jianxia2.Server.GS.Files.Recovered_LooseMemoryFile;

internal static class Program
{
    private static int _checks;
    private static readonly List<string> Passed = [];
    private static void Check(bool ok, string message) { _checks++; if (!ok) throw new Exception(message); }
    private static void Reject(Action action, string contains)
    {
        _checks++;
        try { action(); }
        catch (Recovered_KapkException e) when (e.Message.Contains(contains, StringComparison.Ordinal)) { return; }
        throw new Exception("Expected bounded rejection: " + contains);
    }
    private static void Test(string name, Action action) { action(); Passed.Add(name); Console.WriteLine("PASS " + name); }
    private static void Put(byte[] b, int p, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(p), value);
    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static Pak Package(ReadOnlySpan<byte> path, ReadOnlySpan<byte> content, bool corruptCompressed = false)
    {
        int index = 32 + content.Length;
        byte[] b = new byte[index + 16]; "KAPK"u8.CopyTo(b);
        Put(b, 4, 1); Put(b, 8, (uint)index); Put(b, 12, 32);
        content.CopyTo(b.AsSpan(32));
        Put(b, index, Pak.FilenameHash(path)); Put(b, index + 4, 32);
        Put(b, index + 8, corruptCompressed ? 3U : (uint)content.Length);
        Put(b, index + 12, (uint)content.Length | (corruptCompressed ? Pak.CompressedMethod : 0));
        Put(b, 16, Pak.Crc32(b.AsSpan(index)));
        return new Pak(b);
    }

    private static void SyntheticTests()
    {
        var first = Package("/a.txt"u8, "first"u8);
        var later = Package("/a.txt"u8, "later"u8);
        var other = Package("/other.txt"u8, "other"u8);
        Mount[] mounts = [new(0, "fixture-first.pak", first), new(3, "fixture-later.pak", later)];
        Test("01 first mounted matching hash wins", () => {
            var result = new Source(mounts, []).Read("/a.txt"u8);
            Check(result.Bytes.AsSpan().SequenceEqual("first"u8), "first contents");
            Check(result.Origin.SourceId == "fixture-first.pak" && result.Origin.MountIndex == 0 && result.Origin.ConfigurationKey == 0, "first origin"); });
        Test("02 explicit mount ordering, not filename sorting", () => {
            var source = new Source([new(0, "z.pak", later), new(1, "a.pak", first)], []);
            Check(source.Read("/a.txt"u8).Bytes.AsSpan().SequenceEqual("later"u8), "explicit precedence"); });
        Test("03 first absent hash continues to later successful mount", () => {
            var source = new Source([new(0, "other.pak", other), new(3, "a.pak", first)], []);
            var result = source.Read("/a.txt"u8);
            Check(result.Origin.MountIndex == 1 && result.Origin.ConfigurationKey == 3, "mount index differs from skipped config keys"); });
        Test("04 loose open success shadows every package", () => {
            var source = new Source(mounts, [new("/a.txt"u8, "loose"u8, "fixture-loose")]);
            var result = source.Read("/a.txt"u8);
            Check(result.Bytes.AsSpan().SequenceEqual("loose"u8), "loose wins");
            Check(result.Origin.Kind == Recovered_FileOriginKind.LooseMemory && result.Origin.PackageFileId is null, "loose provenance"); });
        Test("05 empty opened loose file does not trigger fallback", () => {
            var result = new Source(mounts, [new("/a.txt"u8, [], "empty")]).Read("/a.txt"u8);
            Check(result.Bytes.Length == 0 && result.Origin.SourceId == "empty", "zero length is successful open"); });
        Test("06 malformed text is returned unchanged without parse fallback", () => {
            byte[] arbitrary = [255, 0, 1, 254];
            var result = new Source(mounts, [new("/a.txt"u8, arbitrary, "malformed-text")]).Read("/a.txt"u8);
            Check(result.Bytes.SequenceEqual(arbitrary), "no text parser or fallback"); });
        Test("07 failed supplied loose open falls back to packages", () => {
            var result = new Source(mounts, [new("/a.txt"u8, [], "unavailable", false)]).Read("/a.txt"u8);
            Check(result.Origin.Kind == Recovered_FileOriginKind.Package && result.Origin.SourceId == "fixture-first.pak", "failed open fallback"); });
        Test("08 exact case succeeds before lowercase retry", () => {
            var source = new Source(mounts, [new("/A.TXT"u8, "exact"u8, "exact"), new("/a.txt"u8, "lower"u8, "lower")]);
            var result = source.Read("\\A.TXT"u8);
            Check(result.Origin.SourceId == "exact" && !result.Origin.UsedAsciiLowercaseRetry, "exact before lowercase"); });
        Test("09 lowercase retry after exact miss", () => {
            var source = new Source(mounts, [new("/a.txt"u8, "lower"u8, "lower")]);
            var result = source.Read("\\A.TXT"u8);
            Check(result.Origin.SourceId == "lower" && result.Origin.UsedAsciiLowercaseRetry, "lowercase retry");
            Check(result.Origin.RequestedPathHex == Convert.ToHexString("\\A.TXT"u8) && result.Origin.OpenedPathHex == Convert.ToHexString("/a.txt"u8), "raw query metadata"); });
        Test("10 lowercase retry after explicit exact open failure", () => {
            var source = new Source(mounts, [new("/A.TXT"u8, [], "exact-failed", false), new("/a.txt"u8, "lower"u8, "lower")]);
            Check(source.Read("/A.TXT"u8).Origin.UsedAsciiLowercaseRetry, "retry after failure"); });
        Test("11 no reverse case-insensitive search", () => {
            var source = new Source([], [new("/A.TXT"u8, "exact"u8, "upper-only")]);
            Check(!source.TryRead("/a.txt"u8, out var result) && result is null, "lower query must not find uppercase file"); });
        Test("12 first package decode error never tries later package", () => {
            var corrupt = Package("/a.txt"u8, [0], true);
            var source = new Source([new(0, "corrupt.pak", corrupt), new(1, "valid.pak", first)], []);
            Reject(() => source.Read("/a.txt"u8), "truncated"); });
        Test("13 complete miss and throwing read", () => {
            var source = new Source([], []);
            Check(!source.TryRead("/missing"u8, out var result) && result is null, "missing");
            Reject(() => source.Read("/missing"u8), "no supplied"); });
        Test("14 package query retains original byte hash", () => {
            byte[] path = [47, 0xBD, 0xAD, 47, 65, 46, 66];
            var pak = Package(path, [0xFF, 0xFE]);
            var result = new Source([new(2, "raw-gbk.pak", pak)], []).Read(path);
            Check(result.Origin.PackageFileId == Pak.FilenameHash(path) && result.Bytes.SequenceEqual(new byte[] { 255, 254 }), "raw GBK bytes"); });
        Test("15 loose high bytes preserved during ASCII lowercase retry", () => {
            byte[] upper = [47, 0xBD, 0xAD, 47, 65], lower = [47, 0xBD, 0xAD, 47, 97];
            var result = new Source([], [new(lower, [128], "high-bytes")]).Read(upper);
            Check(result.Origin.OpenedPathHex == Convert.ToHexString(lower) && result.Bytes[0] == 128, "not Unicode lowercasing"); });
        Test("16 source bytes/path/output ownership", () => {
            byte[] path = "/a.txt"u8.ToArray(), data = "owned"u8.ToArray();
            var file = new Loose(path, data, "immutable"); path[1] = 0; data[0] = 0;
            Loose[] files = [file]; var source = new Source(mounts, files); files[0] = new("/other"u8, [], "changed");
            source.Read("/a.txt"u8).Bytes[0] = 0;
            Check(source.Read("/a.txt"u8).Bytes.AsSpan().SequenceEqual("owned"u8), "defensive ownership"); });
        Test("17 input mount list mutation does not change precedence", () => {
            Mount[] input = [new(0, "first", first), new(1, "later", later)];
            var source = new Source(input, []); input[0] = new(0, "replacement", later);
            Check(source.Read("/a.txt"u8).Origin.SourceId == "first", "mount snapshot"); });
        Test("18 invalid/duplicate/out-of-order mount keys", () => {
            Reject(() => new Source([new(-1, "bad", first)], []), "keys");
            Reject(() => new Source([new(32, "bad", first)], []), "keys");
            Reject(() => new Source([new(1, "one", first), new(1, "two", later)], []), "keys");
            Reject(() => new Source([new(2, "two", first), new(1, "one", later)], []), "keys"); });
        Test("19 duplicate slash-normalized loose paths", () => {
            Reject(() => new Source([], [new("/a"u8, [], "one"), new("\\a"u8, [], "two")]), "duplicate"); });
        Test("20 virtual path traversal/NUL/relative guards", () => {
            var source = new Source(mounts, []);
            foreach (string path in new[] { "relative", "/a/../b", "/a/./b", "/a//b", "//host/share", "/" })
                Reject(() => source.Read(System.Text.Encoding.ASCII.GetBytes(path)), path == "relative" ? "leading" : "component");
            Reject(() => source.Read([47, 0, 65]), "NUL"); });
        Test("21 source identifiers and unavailable content guards", () => {
            Reject(() => new Source([new(0, "", first)], []), "identifier");
            Reject(() => new Loose("/a"u8, [], "x\0y"), "identifier");
            Reject(() => new Loose("/a"u8, [1], "unavailable", false), "no supplied content"); });
        Test("22 source snapshots have no cross-package cache history", () => {
            _ = later.Read("/a.txt"u8); // Direct lower-precedence read cannot alter this adapter.
            var source = new Source(mounts, []);
            Check(source.Read("/a.txt"u8).Origin.SourceId == "fixture-first.pak", "documented no-cache model"); });
        Test("23 exactly 32 successful mounts accepted", () => {
            var source = new Source(Enumerable.Range(0, 32).Select(i => new Mount(i, "pak-" + i, other)), []);
            Check(source.Read("/other.txt"u8).Origin.MountIndex == 0, "bounded mount list"); });
    }

    public static int Main(string[] args)
    {
        try
        {
            SyntheticTests();
            if (args.Length < 2) throw new ArgumentException("Need explicit original package directory and output JSON path");
            string[] names = ["serverlist.pak", "settings_s.pak", "maps_s.pak"];
            int[] configurationKeys = [0, 2, 3];
            string[] expectedSha = ["a71eee3d221b7213da36b4755352789d3c7f0fe960b0cd790299e64faa8f760d", "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585"];
            var original = new List<Mount>();
            bool serverlistRejected = false;
            for (int i = 0; i < names.Length; i++) {
                byte[] bytes = File.ReadAllBytes(Path.Combine(args[0], names[i]));
                Check(Sha(bytes) == expectedSha[i], "original input SHA256");
                if (i == 0) {
                    Check(bytes.AsSpan(0, 4).SequenceEqual("PACK"u8), "original serverlist has different PACK signature");
                    Reject(() => new Pak(bytes), "KAPK signature");
                    serverlistRejected = true;
                    continue; // Source mount failure skips this configured key.
                }
                original.Add(new Mount(configurationKeys[i], names[i], new Pak(bytes)));
            }
            object? sample = null;
            Test("24 original settings/maps subset yields traced package origin", () => {
                var source = new Source(original, []);
                var wor = source.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72"));
                Check(wor.Origin.SourceId == "maps_s.pak" && wor.Origin.ConfigurationKey == 3 && wor.Origin.MountIndex == 1, "source metadata");
                Check(Sha(wor.Bytes) == "565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3", "original wor output SHA");
                var mapList = source.Read("\\maps\\map_list.ini"u8);
                Check(Sha(mapList.Bytes) == "53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495", "original map_list SHA");
                sample = new { wor = new { bytes = wor.Bytes.Length, sha256 = Sha(wor.Bytes), origin = wor.Origin },
                               mapList = new { bytes = mapList.Bytes.Length, sha256 = Sha(mapList.Bytes), origin = mapList.Origin } };
            });
            object? availablePackagesSample = null;
            Test("25 complete pinned input inventory includes rejected PACK variant", () => {
                var source = new Source(original, []);
                var wor = source.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72"));
                Check(serverlistRejected && original.Select(m => m.ConfigurationKey).SequenceEqual(new[] { 2, 3 }), "only supported successful mounts retained");
                Check(wor.Origin.SourceId == "maps_s.pak" && wor.Origin.ConfigurationKey == 3 && wor.Origin.MountIndex == 1, "failed mount does not occupy successful list slot");
                Check(Sha(wor.Bytes) == "565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3", "available package wor bytes");
                availablePackagesSample = new { bytes = wor.Bytes.Length, sha256 = Sha(wor.Bytes), origin = wor.Origin,
                    rejectedConfiguredInputs = new[] { new { name = "serverlist.pak", reason = "PACK signature rejected by observed original mode0/mode1 KAPK checks", headerHex = "5041434B" } },
                    missingConfiguredInputs = new[] { "update_s.pak", "script_s.pak" },
                    missingScope = "absent from pinned repository data directory; not assumed empty or universally absent from deployments",
                    looseObservationCoverage = "none; this does not determine effective runtime content if a loose file exists" };
            });
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { passed = true, assertions = _checks,
                categories = Passed, originalPackages = names.Zip(expectedSha).Select(p => new { name = p.First, sha256 = p.Second }), sample, availablePackagesSample,
                originalGsExecuted = false, hostFilesystemAdapterImplemented = false, mutableOriginalCacheImplemented = false }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine($"PASS {_checks} assertions in {Passed.Count} categories");
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
}
