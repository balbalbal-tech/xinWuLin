using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Maps;
using Maps = Jianxia2.Server.GS.Maps.Recovered_MapInputs;

internal static class Program
{
    private static int _checks;
    private static readonly List<string> Passed = [];
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static void Check(bool ok, string message) { _checks++; if (!ok) throw new Exception(message); }
    private static void Reject(Action action)
    {
        _checks++;
        try { action(); }
        catch (Recovered_MapInputException) { return; }
        throw new Exception("Expected map-input rejection");
    }
    private static void Test(string name, Action action) { action(); Passed.Add(name); Console.WriteLine("PASS " + name); }
    private static void Put(byte[] bytes, int at, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(at), value);
    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);
    private static Recovered_MapDescriptor Map(string rect = "76,85,105,102", string stem = "place", string assignments = "1", int count = 1, int[]? selected = null)
        => Maps.DescribeMap(100, Ascii("[List]\n100=" + stem + "\n"), Ascii("[WorldList]\nWorld_100=" + assignments + "\n"),
                            Ascii("[MAIN]\nrect=" + rect + "\n"), count, selected ?? [1]);

    private static byte[] Region(byte[]? script = null)
    {
        script ??= [92, 97, 0];
        byte[] bytes = new byte[52 + 12 + 80 + script.Length];
        Put(bytes, 0, 6); Put(bytes, 20, 0); Put(bytes, 24, (uint)(12 + 80 + script.Length));
        Put(bytes, 52, 1); Put(bytes, 56, 123); Put(bytes, 60, 456);
        int record = 64; "template"u8.CopyTo(bytes.AsSpan(record)); "display"u8.CopyTo(bytes.AsSpan(record + 32));
        Put(bytes, record + 64, 46325); Put(bytes, record + 68, 89585);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(record + 72), 10);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(record + 74), 20);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(record + 76), 30);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(record + 78), (ushort)script.Length);
        script.CopyTo(bytes, record + 80); return bytes;
    }

    private static void SyntheticTests()
    {
        Test("01 inclusive rect and Y-major X-minor order", () => {
            var map = Map(); var regions = map.EnumerateRegions().ToArray();
            Check(map.Rect.Width == 30 && map.Rect.Height == 18 && regions.Length == 540, "inclusive endpoints");
            Check(regions[0] == new Recovered_RegionCoordinate(76, 85) && regions[^1] == new Recovered_RegionCoordinate(105, 102), "first/last");
            Check(regions[29].X == 105 && regions[30] == new Recovered_RegionCoordinate(76, 86), "row-major source loop"); });
        Test("02 exact original region path order", () => {
            var map = Map(); Check(map.GetRegionPath(new(90, 87)).AsSpan().SequenceEqual("\\maps\\place\\v_087\\090_Region_S.dat"u8), "v uses Y, filename X");
            Reject(() => map.GetRegionPath(new(106, 87))); });
        Test("03 minimum three decimal digits, not fixed width", () => {
            var map = Map("1000,2000,1000,2000");
            Check(map.GetRegionPath(new(1000, 2000)).AsSpan().SequenceEqual("\\maps\\place\\v_2000\\1000_Region_S.dat"u8), "printf minimum width"); });
        Test("04 source GS origin and signed truncating coordinate conversion", () => {
            var region = new Recovered_RegionCoordinate(90, 87);
            Check(region.GsOriginX == 46080 && region.GsOriginY == 89088, "source shifts");
            Check(Recovered_RegionCoordinate.FromGsPosition(46325, 89585) == region, "source coordinate division");
            Check(Recovered_RegionCoordinate.FromGsPosition(-1, -1) == new Recovered_RegionCoordinate(0, 0), "C truncation not floor"); });
        Test("05 worldset suffix uses ServerCount", () => {
            Check(Maps.WorldsetPath(3).AsSpan().SequenceEqual("\\maps\\worldset_3.ini"u8), "count suffix");
            Reject(() => Maps.WorldsetPath(0)); Reject(() => Maps.WorldsetPath(17)); });
        Test("06 assignment membership and duplicate matches retained", () => {
            var map = Map(assignments: "2,1,2", count: 3, selected: [2]);
            Check(map.WorldAssignments.SequenceEqual(new[] { 2, 1, 2 }) && map.MatchingServerIndices.SequenceEqual(new[] { 2, 2 }), "not boolean enabled flag");
            Check(Map(assignments: "2", selected: [1]).MatchingServerIndices.Count == 0, "unassigned map"); });
        Test("07 bounded decimal getter subset", () => {
            Check(Maps.ParseDefinedDecimalList(" +76 , 85,105,102,999"u8, 4).SequenceEqual(new[] { 76, 85, 105, 102 }), "count four ignores extra");
            foreach (var value in new[] { "", "1,,2", "2147483648", "--1", "1x", "-2147483649" }) Reject(() => Maps.ParseDefinedDecimalList(Ascii(value), 4));
            Check(Maps.ParseDefinedDecimalList("-2147483648"u8, 1)[0] == int.MinValue, "signed bound"); });
        Test("08 malformed/inverted/unbounded rect rejection", () => {
            foreach (var rect in new[] { "1,2,3", "2,0,1,0", "0,2,0,1", "-1,0,1,0", "0,0,65536,0", "0,0,65535,65535" }) Reject(() => Map(rect)); });
        Test("09 unsafe/empty/truncated stem rejection", () => {
            foreach (var stem in new[] { "", "/absolute", "a/../b", "a/./b", "a//b", "a:b", new string('a', 79) }) Reject(() => Map(stem: stem)); });
        Test("10 absent map key and rect are not fabricated", () => {
            Reject(() => Maps.DescribeMap(100, "[List]\n99=a"u8.ToArray(), [] ,"[MAIN]\nrect=1,1,1,1"u8.ToArray(), 1, [1]));
            Reject(() => Maps.DescribeMap(100, "[List]\n100=a"u8.ToArray(), [], "[MAIN]\nother=1"u8.ToArray(), 1, [1])); });
        Test("11 short present file branch ends at 51 bytes", () => {
            Check(Maps.ParseRegion(new byte[51]).LegacyShortFile, "source <=0x33 branch");
            byte[] header = new byte[52]; Put(header, 0, 6);
            Check(!Maps.ParseRegion(header).LegacyShortFile && Maps.ParseRegion(header).Sections.Count == 6, "52 parses directory"); });
        Test("12 directory count/bounds and section overflow", () => {
            foreach (uint count in new uint[] { 0, 5, 65, uint.MaxValue }) { var bytes = Region(); Put(bytes, 0, count); Reject(() => Maps.ParseRegion(bytes)); }
            foreach (int at in new[] { 20, 24 }) { var bytes = Region(); Put(bytes, at, uint.MaxValue); Reject(() => Maps.ParseRegion(bytes)); }
            var truncated = Region(); Put(truncated, 0, 64); Reject(() => Maps.ParseRegion(truncated)); });
        Test("13 opaque extra directory sections shift payload base", () => {
            var old = Region(); byte[] bytes = [.. old[..52], .. new byte[8], .. old[52..]]; Put(bytes, 0, 7);
            var region = Maps.ParseRegion(bytes); Check(region.HeaderBytes == 60 && region.FixedNpcRecords.Single().FileOffset == 72, "extra descriptors handled"); });
        Test("14 overlapping region sections rejected", () => {
            var bytes = Region(); Put(bytes, 8, 4); Reject(() => Maps.ParseRegion(bytes)); });
        Test("15 fixed record fields and payload consumed exactly", () => {
            var region = Maps.ParseRegion(Region()); var npc = region.FixedNpcRecords.Single();
            Check(region.NpcHeaderRaw4 == 123 && region.NpcHeaderRaw8 == 456, "opaque header fields");
            Check(npc.CopyTemplateKeyBytes().AsSpan().SequenceEqual("template"u8) && npc.CopyDisplayNameBytes().AsSpan().SequenceEqual("display"u8), "fixed byte names");
            Check(npc.GsPositionX == 46325 && npc.GsPositionY == 89585, "original position fields");
            Check(npc.RawUInt16At72 == 10 && npc.RawUInt16At74 == 20 && npc.RawUInt16At76 == 30, "unnamed fields stay raw");
            Check(npc.CopyScriptPayload().SequenceEqual(new byte[] { 92, 97, 0 }) && npc.CopyScriptPathBytes().SequenceEqual(new byte[] { 92, 97 }), "script payload versus C string"); });
        Test("16 negative/excessive NPC count and short header", () => {
            foreach (uint count in new uint[] { uint.MaxValue, 65537, 2 }) { var bytes = Region(); Put(bytes, 52, count); Reject(() => Maps.ParseRegion(bytes)); }
            var shortHeader = Region(); Put(shortHeader, 24, 11); Reject(() => Maps.ParseRegion(shortHeader)); });
        Test("17 script maximum/truncation/trailing bytes", () => {
            Check(Maps.ParseRegion(Region(new byte[127])).FixedNpcRecords.Single().ScriptPayloadLength == 127, "127 accepted");
            Reject(() => Maps.ParseRegion(Region(new byte[128])));
            var bytes = Region(); BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(142), 4); Reject(() => Maps.ParseRegion(bytes));
            byte[] extra = [.. Region(), 0]; Put(extra, 24, (uint)(extra.Length - 52)); Reject(() => Maps.ParseRegion(extra)); });
        Test("18 bounded fixed strings and defensive copies", () => {
            var bytes = Region(); var descriptor = Maps.ParseRegion(bytes); bytes[64] = 0;
            descriptor.FixedNpcRecords[0].CopyRaw80()[0] = 0;
            Check(descriptor.FixedNpcRecords[0].CopyTemplateKeyBytes().AsSpan().SequenceEqual("template"u8), "input/result ownership");
            var malformed = Region(); Array.Fill(malformed, (byte)65, 64, 32); Reject(() => Maps.ParseRegion(malformed)); });
    }

    private static object Resource(Recovered_KapkArchive pak, byte[] path)
    {
        if (!pak.TryFind(path, out var entry)) throw new Exception("Required original member absent");
        byte[] data = pak.Extract(entry);
        return new { pathHex = Convert.ToHexString(path), fileId = entry.FileId.ToString("x8"), bytes = data.Length, sha256 = Sha(data) };
    }

    public static int Main(string[] args)
    {
        try
        {
            SyntheticTests();
            if (args.Length != 2) throw new ArgumentException("Require original maps_s.pak and evidence output directory");
            byte[] input = File.ReadAllBytes(args[0]);
            Check(Sha(input) == "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585", "original maps package SHA");
            var pak = new Recovered_KapkArchive(input);
            byte[] settingsInput = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(args[0]))!, "settings_s.pak"));
            Check(Sha(settingsInput) == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "earlier settings package original SHA");
            var settings = new Recovered_KapkArchive(settingsInput);
            int sharedMemberIds = pak.Entries.Select(e => e.FileId).Intersect(settings.Entries.Select(e => e.FileId)).Count();
            Check(sharedMemberIds == 0, "no member-ID override between these two fixed successful packages");
            byte[] listPath = "\\maps\\map_list.ini"u8.ToArray(), worldPath = Maps.WorldsetPath(1);
            byte[] worPath = Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72");
            byte[] list = pak.Read(listPath), worlds = pak.Read(worldPath), wor = pak.Read(worPath);
            Check(Sha(list) == "53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495", "map_list original SHA");
            Check(Sha(worlds) == "908f55002b3912370c8e4d942ce46443bd94a957942e8fdfbfda756297a3d552", "worldset original SHA");
            Check(Sha(wor) == "565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3", "wor original SHA");
            var map = Maps.DescribeMap(100, list, worlds, wor, 1, [1]);
            Check(map.GetWorPath().SequenceEqual(worPath) && map.MatchingServerIndices.SequenceEqual(new[] { 1 }), "map_list stem and explicit worldset assignment");
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
            var candidates = new List<object>(); var npcs = new List<object>();
            int found = 0, absent = 0, recordCount = 0, recordRegions = 0; long dataBytes = 0;
            using var membersDigest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            using var npcDigest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var tuple = new byte[13];
            foreach (var coordinate in map.EnumerateRegions())
            {
                byte[] path = map.GetRegionPath(coordinate); uint id = Recovered_KapkArchive.FilenameHash(path);
                bool exists = pak.TryFind(path, out var entry);
                BinaryPrimitives.WriteInt32LittleEndian(tuple, coordinate.X); BinaryPrimitives.WriteInt32LittleEndian(tuple.AsSpan(4), coordinate.Y);
                Put(tuple, 8, id); tuple[12] = exists ? (byte)1 : (byte)0; membersDigest.AppendData(tuple);
                if (!exists)
                {
                    absent++; candidates.Add(new { coordinate.X, coordinate.Y, pathGbkReview = gbk.GetString(path), pathHex = Convert.ToHexString(path), fileId = id.ToString("x8"), status = "AbsentRegionMember" });
                    continue;
                }
                byte[] bytes = pak.Extract(entry); var region = Maps.ParseRegion(bytes);
                found++; dataBytes += bytes.Length; membersDigest.AppendData(SHA256.HashData(bytes));
                Check(region.Sections.Count == 6 && !region.LegacyShortFile, "original region directory shape");
                candidates.Add(new { coordinate.X, coordinate.Y, pathGbkReview = gbk.GetString(path), pathHex = Convert.ToHexString(path), fileId = id.ToString("x8"), status = "ReadableRegionMember", bytes = bytes.Length, sha256 = Sha(bytes), sections = region.Sections, fixedRecords = region.FixedNpcRecords.Count });
                if (region.FixedNpcRecords.Count > 0) recordRegions++;
                foreach (var npc in region.FixedNpcRecords)
                {
                    recordCount++; byte[] raw = npc.CopyRaw80(), script = npc.CopyScriptPayload();
                    npcDigest.AppendData(raw); npcDigest.AppendData(script);
                    Check(Recovered_RegionCoordinate.FromGsPosition(npc.GsPositionX, npc.GsPositionY) == coordinate, "original NPC coordinate belongs to named region");
                    npcs.Add(new { regionX = coordinate.X, regionY = coordinate.Y, sourcePathGbkReview = gbk.GetString(path), sourcePathHex = Convert.ToHexString(path), sourceFileId = id.ToString("x8"), sourceSha256 = Sha(bytes), npc.Index, npc.FileOffset,
                        raw80Hex = Convert.ToHexString(raw), templateKeyHex = Convert.ToHexString(npc.CopyTemplateKeyBytes()), templateGbkReview = gbk.GetString(npc.CopyTemplateKeyBytes()),
                        displayNameHex = Convert.ToHexString(npc.CopyDisplayNameBytes()), displayNameGbkReview = gbk.GetString(npc.CopyDisplayNameBytes()),
                        npc.GsPositionX, npc.GsPositionY, npc.RawUInt16At72, npc.RawUInt16At74, npc.RawUInt16At76, npc.ScriptPayloadLength,
                        scriptPayloadHex = Convert.ToHexString(script), scriptPathGbkReview = gbk.GetString(npc.CopyScriptPathBytes()), scriptValidatedOrExecuted = false });
                }
            }
            string all = Convert.ToHexString(membersDigest.GetHashAndReset()).ToLowerInvariant(), recordsHash = Convert.ToHexString(npcDigest.GetHashAndReset()).ToLowerInvariant();
            Check(found == 301 && absent == 239 && recordCount == 38 && recordRegions == 36 && dataBytes == 637202, "independent original-data census");
            Check(all == "400721dd1e676f206832a698e69f6e5ba192731911d6a7a71ec1d47013b2121c", "independent Python candidate digest");
            Check(recordsHash == "1e284d7c516a527de429cbada69a7003d1fc664af80a023981670d5d10731391", "independent Python raw-record digest");
            Directory.CreateDirectory(args[1]);
            File.WriteAllText(Path.Combine(args[1], "quanzhou-regions.json"), JsonSerializer.Serialize(candidates, JsonOptions) + "\n");
            File.WriteAllText(Path.Combine(args[1], "quanzhou-fixed-npcs.json"), JsonSerializer.Serialize(npcs, JsonOptions) + "\n");
            File.WriteAllText(Path.Combine(args[1], "validation.json"), JsonSerializer.Serialize(new { passed = true, assertions = _checks, categories = Passed,
                sourceArchiveSha256 = Sha(input), earlierSettingsArchiveSha256 = Sha(settingsInput), sharedMemberIds, mapId = 100, map.Rect, explicitCallerServerCount = 1, explicitCallerServerIndices = new[] { 1 }, actualServerConfigLoaded = false,
                resources = new[] { Resource(pak, listPath), Resource(pak, worldPath), Resource(pak, worPath) }, candidates = 540, readableRegionMembers = found, absentRegionMembers = absent,
                fixedRecordRegions = recordRegions, fixedRecordCount = recordCount, readableBytes = dataBytes, candidateDigest = all, rawNpcDigest = recordsHash,
                scope = "package-only read-only source descriptors; loose overrides, script validation and runtime entity creation not performed" }, JsonOptions) + "\n");
            Console.WriteLine($"PASS {_checks} assertions; 540 candidates, {found} readable, {absent} absent; {recordCount} original fixed records");
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
}
