using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.GS;

using Pak = Jianxia2.GS.Recovered_KapkArchive;

internal static class Program
{
    private static int _assertions;
    private static readonly List<string> Passed = [];
    private static byte[] QuanzhouPath => Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72");

    private static void Check(bool value, string message)
    {
        _assertions++;
        if (!value) throw new Exception(message);
    }

    private static void Reject(Action action, string contains = "")
    {
        _assertions++;
        try { action(); }
        catch (Recovered_KapkException ex)
        {
            if (!ex.Message.Contains(contains, StringComparison.Ordinal))
                throw new Exception($"Wrong rejection: expected {contains}; got {ex.Message}");
            return;
        }
        throw new Exception("Malformed input was accepted");
    }

    private static void Test(string name, Action action)
    {
        action(); Passed.Add(name); Console.WriteLine($"PASS {name}");
    }

    private static void Put(byte[] data, int offset, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(offset), value);
    private static uint Get(byte[] data, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset));
    private static string Sha(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();

    private static byte[] Fixture(params (uint Id, byte[] Data, uint Size, uint Method)[] entries)
    {
        int index = 32 + entries.Sum(e => e.Data.Length);
        byte[] data = new byte[index + entries.Length * 16];
        "KAPK"u8.CopyTo(data); Put(data, 4, (uint)entries.Length); Put(data, 8, (uint)index); Put(data, 12, 32);
        int position = 32;
        for (int i = 0; i < entries.Length; i++)
        {
            var e = entries[i];
            e.Data.CopyTo(data, position);
            int at = index + i * 16;
            Put(data, at, e.Id); Put(data, at + 4, (uint)position);
            Put(data, at + 8, e.Size); Put(data, at + 12, e.Method | (uint)e.Data.Length);
            position += e.Data.Length;
        }
        Put(data, 16, Pak.Crc32(data.AsSpan(index)));
        return data;
    }

    private static byte[] Mutate(byte[] data, int offset, uint value, bool recomputeCrc = false)
    {
        var copy = (byte[])data.Clone(); Put(copy, offset, value);
        if (recomputeCrc) Put(copy, 16, Pak.Crc32(copy.AsSpan((int)Get(copy, 8))));
        return copy;
    }

    private sealed class Bits
    {
        private readonly List<byte> _data = [];
        private int _left, _control;
        public void Bit(int value)
        {
            if (_left == 0) { _control = _data.Count; _data.Add(0); _left = 8; }
            _data[_control] |= (byte)(value << --_left);
        }
        public void Byte(byte value) => _data.Add(value);
        public void Prefix(uint value)
        {
            string digits = Convert.ToString(value, 2)[1..];
            for (int i = 0; i < digits.Length; i++) { Bit(digits[i] - '0'); Bit(i == digits.Length - 1 ? 1 : 0); }
        }
        public byte[] End() { Bit(0); Prefix(0x1000002); Byte(255); return _data.ToArray(); }
    }

    private static byte[] Literals(byte[] data)
    {
        var bits = new Bits(); foreach (byte value in data) { bits.Bit(1); bits.Byte(value); }
        return bits.End();
    }

    private static byte[] Fragments()
    {
        byte[] first = "AB"u8.ToArray(), second = Literals("CDE"u8.ToArray());
        int table = 8 + first.Length + second.Length;
        byte[] data = new byte[table + 24];
        Put(data, 0, 2); Put(data, 4, (uint)table);
        first.CopyTo(data, 8); second.CopyTo(data, 10);
        Put(data, table, 8); Put(data, table + 4, 2); Put(data, table + 8, 2);
        Put(data, table + 12, 10); Put(data, table + 16, 3); Put(data, table + 20, Pak.CompressedMethod | (uint)second.Length);
        return data;
    }

    private static void SyntheticTests()
    {
        Test("01 CRC32 standard and empty vectors", () => {
            Check(Pak.Crc32("123456789"u8) == 0xCBF43926, "IEEE CRC vector"); Check(Pak.Crc32([]) == 0, "empty CRC"); });
        Test("02 signed GBK byte hash, slash and ASCII case", () => {
            Check(Pak.FilenameHash("\\maps\\map_list.ini"u8) == 0x27E6088C, "ASCII source ID");
            Check(Pak.FilenameHash("/MAPS/MAP_LIST.INI"u8) == 0x27E6088C, "case/slash");
            Check(Pak.FilenameHash(QuanzhouPath) == 0xEF51E1BC, "GBK source ID");
            Check(Pak.FilenameHash([128]) == (unchecked((0U - 17U * (0xFFFFFF80 - 0x8000000B))) ^ 0x12345678), "signed byte"); });
        Test("03 empty/NUL/oversized byte paths", () => {
            Reject(() => Pak.FilenameHash([])); Reject(() => Pak.FilenameHash([1, 0, 2])); Reject(() => Pak.FilenameHash(new byte[260])); });
        Test("04 relative/empty/dot path component rejection", () => {
            foreach (var path in new[] { "relative/file", "/a/../b", "/a/./b", "/a//b", "//a", "/a/" })
                Reject(() => Pak.ValidateAbsolutePath(System.Text.Encoding.ASCII.GetBytes(path)));
            Pak.ValidateAbsolutePath(QuanzhouPath); });
        Test("05 literals and control-byte refills", () => {
            foreach (var data in new[] { Array.Empty<byte>(), "a"u8.ToArray(), "01234567"u8.ToArray(), Enumerable.Range(0, 256).Select(i => (byte)i).ToArray() })
                Check(Pak.DecompressMethod2(Literals(data), data.Length).SequenceEqual(data), "literal/refill output"); });
        Test("06 overlapping backreferences and previous offset reuse", () => {
            var bits = new Bits(); bits.Bit(1); bits.Byte(65);
            bits.Bit(0); bits.Prefix(3); bits.Byte(0); bits.Bit(0); bits.Bit(1);
            bits.Bit(0); bits.Prefix(2); bits.Bit(0); bits.Bit(1);
            Check(Pak.DecompressMethod2(bits.End(), 5).AsSpan().SequenceEqual("AAAAA"u8), "overlap/reuse"); });
        Test("07 extended match length", () => {
            var bits = new Bits(); bits.Bit(1); bits.Byte(66);
            bits.Bit(0); bits.Prefix(3); bits.Byte(0); bits.Bit(0); bits.Bit(0); bits.Prefix(2);
            Check(Pak.DecompressMethod2(bits.End(), 6).AsSpan().SequenceEqual("BBBBBB"u8), "extended length"); });
        Test("08 every compressed-stream truncation", () => {
            var good = Literals(Enumerable.Range(0, 40).Select(i => (byte)i).ToArray());
            for (int i = 0; i < good.Length; i++) { byte[] shortData = good[..i]; Reject(() => Pak.DecompressMethod2(shortData, 40)); } });
        Test("09 declared output bounds and exact size", () => {
            byte[] good = Literals("ABC"u8.ToArray());
            foreach (int size in new[] { -1, 2, 4, Pak.MaxEntryBytes + 1 }) Reject(() => Pak.DecompressMethod2(good, size)); });
        Test("10 compressed trailing input", () => {
            byte[] extra = [.. Literals("ABC"u8.ToArray()), 0]; Reject(() => Pak.DecompressMethod2(extra, 3), "trailing"); });
        Test("11 backward-copy underflow", () => {
            var bits = new Bits(); bits.Bit(0); bits.Prefix(3); bits.Byte(0); bits.Bit(0); bits.Bit(1);
            Reject(() => Pak.DecompressMethod2(bits.End(), 2), "before start"); });
        Test("12 malformed streams are bounded", () => {
            var random = new Random(92893);
            for (int i = 0; i < 300; i++) {
                var data = new byte[random.Next(40)]; random.NextBytes(data);
                try { Check(Pak.DecompressMethod2(data, 64).Length == 64, "accepted random stream exact output"); }
                catch (Recovered_KapkException) { _assertions++; }
            } });
        byte[] valid = Fixture((1, "abc"u8.ToArray(), 3, 0), (2, "def"u8.ToArray(), 3, 0));
        Test("13 archive truncation/magic/count/index bounds", () => {
            foreach (int cut in new[] { 0, 31, 32, valid.Length - 1 }) Reject(() => new Pak(valid[..cut]));
            foreach (var (at, value) in new (int, uint)[] { (0, 0), (4, 0), (4, 1000001), (8, 31), (8, uint.MaxValue), (12, 0) })
                Reject(() => new Pak(Mutate(valid, at, value)));
            Reject(() => new Pak([.. valid, 0])); });
        Test("14 directory CRC mismatch", () => { Reject(() => new Pak(Mutate(valid, 16, 0)), "CRC32"); });
        Test("15 sorted/unique unsigned IDs and binary search", () => {
            Reject(() => new Pak(Mutate(valid, 54, 1, true)), "strictly increasing");
            var pak = new Pak(Fixture((0x80000000, [1], 1, 0), (0xFFFFFFFF, [2], 1, 0)));
            Check(pak.TryFind(0xFFFFFFFF, out var entry) && entry.FileId == 0xFFFFFFFF, "unsigned search");
            Check(!pak.TryFind(0, out _), "missing unsigned search"); });
        Test("16 entry offset/overlap/stored-length/output guards", () => {
            foreach (var (at, value) in new (int, uint)[] { (42, 31), (42, uint.MaxValue), (46, Pak.MaxEntryBytes + 1), (50, 2), (58, 32) })
                Reject(() => new Pak(Mutate(valid, at, value, true))); });
        Test("17 unsupported bit27/method flags", () => {
            foreach (uint flags in new[] { 0x08000003U, 0x40000003U, 0x30000003U })
                Reject(() => new Pak(Mutate(valid, 50, flags, true))); });
        Test("18 aggregate output budget", () => {
            var entries = Enumerable.Range(0, 17).Select(i => ((uint)i, new byte[] { 0 }, (uint)Pak.MaxEntryBytes, Pak.CompressedMethod)).ToArray();
            Reject(() => new Pak(Fixture(entries)), "aggregate"); });
        Test("19 stored/compressed member extraction and ownership", () => {
            var pak = new Pak(Fixture((1, "ABC"u8.ToArray(), 3, 0), (2, Literals("DEF"u8.ToArray()), 3, Pak.CompressedMethod)));
            Check(pak.Extract(pak.Entries[0]).AsSpan().SequenceEqual("ABC"u8), "stored");
            Check(pak.Extract(pak.Entries[1]).AsSpan().SequenceEqual("DEF"u8), "compressed");
            Reject(() => pak.Extract(new Recovered_KapkEntry(9, 32, 3, 3)), "does not belong"); });
        Test("20 defensive byte ownership and repeat reads", () => {
            var bytes = (byte[])valid.Clone(); var pak = new Pak(bytes); bytes[32] = 0;
            byte[] output = pak.Extract(pak.Entries[0]); output[0] = 0;
            Check(pak.Extract(pak.Entries[0]).AsSpan().SequenceEqual("abc"u8), "immutable source/output"); });
        Test("21 mixed stored/compressed fragments", () => {
            var pak = new Pak(Fixture((1, Fragments(), 5, Pak.FragmentedMethod)));
            Check(pak.Extract(pak.Entries[0]).AsSpan().SequenceEqual("ABCDE"u8), "fragments concatenate"); });
        Test("22 fragment header/directory/offset/method/output bounds", () => {
            var fragments = Fragments(); int table = (int)Get(fragments, 4);
            foreach (var (at, value) in new (int, uint)[] { (0, 0), (0, 65537), (4, 0), (4, uint.MaxValue), (table, 7),
                (table + 4, 99), (table + 8, 0x10000002), (table + 8, 0x08000002), (table + 12, (uint)table), (table + 16, 2) }) {
                var pak = new Pak(Fixture((1, Mutate(fragments, at, value), 5, Pak.FragmentedMethod)));
                Reject(() => pak.Extract(pak.Entries[0]));
            }
            var shortPak = new Pak(Fixture((1, new byte[4], 5, Pak.FragmentedMethod)));
            Reject(() => shortPak.Extract(shortPak.Entries[0]), "fragment header"); });
        Test("23 fragment overlapping data ranges", () => {
            var fragments = Fragments(); int table = (int)Get(fragments, 4);
            var pak = new Pak(Fixture((1, Mutate(fragments, table + 12, 9), 5, Pak.FragmentedMethod)));
            Reject(() => pak.Extract(pak.Entries[0]), "overlapping"); });
        Test("24 absolute path member query/missing result", () => {
            var pak = new Pak(Fixture((0x27E6088C, "ok"u8.ToArray(), 2, 0)));
            Check(pak.Read("/MAPS/MAP_LIST.INI"u8).AsSpan().SequenceEqual("ok"u8), "byte path read");
            Check(!pak.TryFind("/maps/absent"u8, out _), "missing path");
            Reject(() => pak.Read("/maps/absent"u8), "absent"); });
        Test("25 long-offset length threshold at 0xd00/0xd01", () => {
            foreach (uint offset in new uint[] { 0xD00, 0xD01 }) {
                var bits = new Bits();
                byte[] prefix = Enumerable.Range(0, (int)offset).Select(i => (byte)(i % 251)).ToArray();
                foreach (byte value in prefix) { bits.Bit(1); bits.Byte(value); }
                bits.Bit(0); bits.Prefix(((offset - 1) >> 8) + 3); bits.Byte((byte)((offset - 1) & 255));
                bits.Bit(0); bits.Bit(1);
                int extra = offset > 0xD00 ? 3 : 2;
                byte[] expected = [.. prefix, .. prefix[..extra]];
                Check(Pak.DecompressMethod2(bits.End(), expected.Length).SequenceEqual(expected), "offset length threshold");
            } });
        Test("26 oversized match-offset prefix", () => {
            var bits = new Bits(); bits.Bit(0); bits.Prefix(0x1000003);
            Reject(() => Pak.DecompressMethod2(bits.End(), 16), "backreference prefix"); });
    }

    private static object VerifyArchive(string inputs, string name, string archiveSha, int count,
                                        ulong total, string digestExpected)
    {
        string filename = Path.Combine(inputs, name);
        byte[] data = File.ReadAllBytes(filename);
        Check(Sha(data) == archiveSha, name + " original archive SHA256");
        var archive = new Pak(data);
        Check(archive.Entries.Count == count, name + " directory count");
        Check(archive.TotalDecodedBytes == total, name + " declared output total");
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] tuple = new byte[8];
        ulong actualTotal = 0;
        foreach (var entry in archive.Entries)
        {
            byte[] output = archive.Extract(entry);
            Check(output.Length == entry.DecodedSize, name + " per-entry exact size");
            Put(tuple, 0, entry.FileId); Put(tuple, 4, (uint)output.Length);
            digest.AppendData(tuple); digest.AppendData(SHA256.HashData(output));
            actualTotal += (uint)output.Length;
        }
        string actual = Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
        Check(actual == digestExpected, name + " full digest equals frozen Python");
        Check(actualTotal == total, name + " actual decoded total");
        if (name == "maps_s.pak")
        {
            byte[] wor = archive.Read(QuanzhouPath);
            Check(wor.Length == 113 && Sha(wor) == "565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3", "original Quanzhou wor");
            Check(Sha(archive.Read("\\maps\\map_list.ini"u8)) == "53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495", "map_list original bytes");
            Check(archive.Entries.Where(e => e.Method == Pak.FragmentedMethod).Select(e => e.FileId)
                  .SequenceEqual(new uint[] { 0x074C47B2, 0x92AE8725 }), "both original fragmented members");
        }
        Console.WriteLine($"PASS {name}: {count} entries, {actualTotal} bytes, digest {actual}");
        return new { archive = name, archiveSha256 = archiveSha, entries = count,
                     decodedBytes = actualTotal, decodedDigest = actual, directoryCrc32 = archive.DirectoryCrc32.ToString("x8") };
    }

    public static int Main(string[] args)
    {
        try
        {
            SyntheticTests();
            var packages = new List<object>();
            if (args.Length == 0) throw new ArgumentException("Supply original GS package directory; full package verification is mandatory for this runner");
            packages.Add(VerifyArchive(args[0], "settings_s.pak", "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0",
                                      1517, 24863158, "ae35a4e2b57fc017b92c223128ec014de0bc73deef5a166bcec3aa79e3bb5a8d"));
            packages.Add(VerifyArchive(args[0], "maps_s.pak", "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585",
                                      56068, 158820183, "2c1bba6c99e8fbc68d616b0afc47df1be36743a2212f1f666e6202fd99d246f5"));
            string report = JsonSerializer.Serialize(new { passed = true, categories = Passed, assertions = _assertions,
                archiveEntries = 57585, totalDecodedBytes = 183683341, packages }, new JsonSerializerOptions { WriteIndented = true });
            if (args.Length > 1) File.WriteAllText(args[1], report + "\n");
            Console.WriteLine($"PASS {_assertions} assertions, {Passed.Count} guard categories, both complete original archives");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
