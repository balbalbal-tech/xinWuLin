using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Recovered.GS.Configuration;

internal static class Program
{
    private static int _checks;
    private static readonly Recovered_TableInputForm Plain = Recovered_TableInputForm.ConfirmedPlainBytes;
    private static byte[] H(string value) => Convert.FromHexString(value);
    private static string X(byte[] value) => Convert.ToHexString(value).ToLowerInvariant();
    private static byte[] A(string value) => Encoding.ASCII.GetBytes(value); // test-only synthetic literals
    private static string Sha(byte[] value) => X(SHA256.HashData(value));
    private static void Check(bool value, string label)
    {
        if (!value) throw new InvalidOperationException("FAIL: " + label);
        _checks++;
    }
    private static void Reject<T>(Action action, string label) where T : Exception
    {
        try { action(); }
        catch (T) { _checks++; return; }
        throw new InvalidOperationException("FAIL: expected " + typeof(T).Name + ": " + label);
    }
    private static byte[] B(JsonElement item, string name) => H(item.GetProperty(name).GetString()!);
    private static void IniOperations(KIniFile ini, JsonElement item)
    {
        foreach (var op in item.GetProperty("operations").EnumerateArray())
        {
            var section = B(op, "sectionHex"); var key = B(op, "keyHex");
            void Read()
            {
                if (op.GetProperty("op").GetString() == "integer")
                {
                    var result = ini.Recovered_GetInteger(section, key, op.GetProperty("default").GetInt32());
                    if (op.TryGetProperty("error", out _)) return;
                    Check(result.Status == op.GetProperty("status").GetInt32() && result.Value == op.GetProperty("value").GetInt32(), "integer oracle");
                }
                else
                {
                    var def = op.GetProperty("default");
                    var result = ini.Recovered_GetString(section, key, def.ValueKind == JsonValueKind.Null ? null : H(def.GetString()!), op.GetProperty("capacity").GetInt32());
                    if (op.TryGetProperty("error", out _)) return;
                    Check(result.Status == op.GetProperty("status").GetInt32() && X(result.Recovered_CopyBytes()) == op.GetProperty("value").GetString(), "string oracle");
                }
            }
            if (op.TryGetProperty("error", out _)) Reject<ArgumentException>(Read, "INI rejected oracle input");
            else Read();
        }
    }
    private static void TabOperations(KTabFile tab, JsonElement item)
    {
        Check(tab.Recovered_RowCount == item.GetProperty("rowCount").GetInt32(), "table row count");
        Check(tab.Recovered_ColumnCount == item.GetProperty("columnCount").GetInt32(), "table column count");
        var matrix = new StringBuilder(); int cells = 0;
        for (int row = 0; row < tab.Recovered_RowCount + 2; row++)
            for (int col = 0; col < tab.Recovered_ColumnCount + 2; col++)
                foreach (int capacity in new[] { 1, 4, 128 })
                {
                    var result = tab.Recovered_GetString(row, col, A("DEF"), capacity);
                    matrix.Append(row).Append(',').Append(col).Append(',').Append(capacity).Append(':')
                        .Append(result.Status).Append(':').Append(X(result.Recovered_CopyBytes())).Append('\n');
                    cells++;
                }
        Check(cells == item.GetProperty("matrixCells").GetInt32(), "oracle matrix size");
        Check(Sha(A(matrix.ToString())) == item.GetProperty("matrixDigest").GetString(), "complete cell/status/capacity matrix digest");
        foreach (var op in item.GetProperty("operations").EnumerateArray())
        {
            int result = op.GetProperty("op").GetString() == "row" ? tab.Recovered_FindRow(B(op, "nameHex")) : tab.Recovered_FindColumn(B(op, "nameHex"));
            Check(result == op.GetProperty("value").GetInt32(), "name lookup oracle");
        }
    }
    private static void SafetyAndOwnership()
    {
        var iniInput = A("x=7"); var ini = new KIniFile(iniInput); iniInput[^1] = (byte)'9';
        Check(ini.Recovered_GetInteger(A("MAIN"), A("x")).Value == 7, "INI defensive input copy");
        var result = ini.Recovered_GetString(A("MAIN"), A("x")); var copy = result.Recovered_CopyBytes(); copy[0] = (byte)'5';
        Check(X(result.Recovered_CopyBytes()) == "37", "immutable result defensive copy");
        Check(ini.Recovered_GetInteger(A("MAIN"), A("x")).Value == 7, "returned value does not mutate reader");
        var def = A("DEFAULT"); result = ini.Recovered_GetString(A("MAIN"), A("missing"), def); def[0] = (byte)'X';
        Check(result.Recovered_CopyBytes()[0] == (byte)'D', "INI default result ownership");
        var tabInput = A("A\tB\nx\ty"); var tab = new KTabFile(tabInput, Plain); tabInput[^1] = (byte)'z';
        Check(tab.Recovered_GetString(2, 2).Recovered_CopyBytes()[0] == (byte)'y', "TAB defensive input copy");
        result = tab.Recovered_GetString(2, 2); copy = result.Recovered_CopyBytes(); copy[0] = 0;
        Check(result.Recovered_CopyBytes()[0] == (byte)'y', "TAB result ownership");
        def = A("D"); result = tab.Recovered_GetString(0, 0, def); def[0] = (byte)'X';
        Check(result.Recovered_CopyBytes()[0] == (byte)'D', "TAB default ownership");
        Reject<ArgumentNullException>(() => new KIniFile(null!), "null INI input");
        Reject<ArgumentNullException>(() => new KTabFile(null!, Plain), "null TAB input");
        foreach (var form in new[] { Recovered_TableInputForm.Unknown, Recovered_TableInputForm.RequiresOriginalPreTransformation, (Recovered_TableInputForm)99 })
            Reject<NotSupportedException>(() => new KTabFile(A("apparently plain"), form), "explicit unsupported pre-transform/unknown mode");
        foreach (int cap in new[] { 0, -1, int.MinValue, 8 * 1024 * 1024 + 1 })
        {
            Reject<ArgumentOutOfRangeException>(() => ini.Recovered_GetString(A("MAIN"), A("x"), capacity: cap), "INI capacity");
            Reject<ArgumentOutOfRangeException>(() => tab.Recovered_GetString(1, 1, capacity: cap), "TAB capacity");
        }
        Reject<ArgumentException>(() => KIniFile.Recovered_Hash(new byte[] { 1, 0, 2 }), "NUL hash");
        Reject<ArgumentException>(() => ini.Recovered_GetString(A("MAIN"), A("missing"), new byte[] { 0 }), "NUL default");
        Check(ini.Recovered_GetString(A("MAIN"), A("x"), new byte[] { 0 }).Status == 1, "unused INI default not inspected");
        Reject<ArgumentException>(() => tab.Recovered_GetString(1, 1, new byte[] { 0 }), "TAB default guard matches reference");
        Check(ini.Recovered_GetString(A("MAIN"), A("missing"), new byte[] { 0 }, 4097).Status == 0, "ignored oversized-capacity INI default");
        var oversized = new byte[8 * 1024 * 1024 + 1];
        Reject<ArgumentException>(() => new KIniFile(oversized), "INI size cap");
        Reject<ArgumentException>(() => new KTabFile(oversized, Plain), "TAB size cap");
        var dense = A(string.Concat(Enumerable.Repeat("x\t", 999)) + "x\n" + new string('\n', 1000));
        Reject<ArgumentException>(() => new KTabFile(dense, Plain), "ragged dense cell product cap");
        var columns = A(new string('\t', 1_000_001) + "x");
        Reject<ArgumentException>(() => new KTabFile(columns, Plain), "column cap");
        foreach (var key in new[] { "-2147483649", "9999999999999999999999999999999" })
        {
            var number = new KIniFile(A("x=" + key));
            Reject<ArgumentException>(() => number.Recovered_GetInteger(A("MAIN"), A("x")), "signed atoi lower/long overflow");
        }
        var numeric = new KIniFile(A("x=+0002147483647rest\ny=-0\nz=+no_digits"));
        Check(numeric.Recovered_GetInteger(A("MAIN"), A("x")).Value == int.MaxValue, "decimal atoi max with suffix");
        Check(numeric.Recovered_GetInteger(A("MAIN"), A("y")).Value == 0, "negative zero");
        Check(numeric.Recovered_GetInteger(A("MAIN"), A("z")).Value == 0, "sign without digits");
        Check(tab.Recovered_GetString(int.MinValue, int.MaxValue).Status == 0, "index extremes are bounded before arithmetic");
        Parallel.For(0, 100, _ =>
        {
            if (ini.Recovered_GetInteger(A("MAIN"), A("x")).Value != 7 || tab.Recovered_GetString(2, 2).Status != 1)
                throw new InvalidOperationException("immutable parallel reads");
        });
        Check(true, "100 parallel immutable reads");
    }
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 1) throw new ArgumentException("Pass the exact reference-vectors.json path.");
            var raw = File.ReadAllBytes(args[0]);
            Check(Sha(raw) == "cf25330df45306f8d3c6313797194bb8a56a3f0075066f5ab5be141503ce7dec", "golden vector SHA256");
            using var doc = JsonDocument.Parse(raw); var root = doc.RootElement;
            Check(root.GetProperty("schema").GetInt32() == 1, "vector schema");
            Check(root.GetProperty("referenceSha256").GetString() == "b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1", "Python reference identity");
            Check(root.GetProperty("sourceFixtureSha256").GetString() == "d8744a9b3443bb4a73aec2f50323d56ee51021fb4ea5e6f45ce60577f5b9089b", "source fixture identity");
            var cases = root.GetProperty("cases");
            Check(cases.GetArrayLength() == 65, "case inventory");
            foreach (var source in root.GetProperty("sources").EnumerateArray())
            {
                var item = cases.EnumerateArray().Single(c => c.GetProperty("id").GetString() == source.GetProperty("path").GetString());
                var bytes = B(item, "rawHex");
                Check(bytes.Length == source.GetProperty("bytes").GetInt32() && Sha(bytes) == source.GetProperty("sha256").GetString(), "original fixture bytes");
                var blobInput = A("blob " + bytes.Length + "\0").Concat(bytes).ToArray();
                Check(X(SHA1.HashData(blobInput)) == source.GetProperty("git_blob_sha1").GetString(), "original Git blob identity");
                Check(source.GetProperty("commit").GetString() == "5988037fa7f800370581c30c23d3b12a37655a9c", "source pin");
            }
            foreach (var item in cases.EnumerateArray())
            {
                var data = B(item, "rawHex"); bool ini = item.GetProperty("kind").GetString() == "ini";
                if (item.TryGetProperty("constructorError", out _))
                {
                    Reject<ArgumentException>(() => { if (ini) _ = new KIniFile(data); else _ = new KTabFile(data, Plain); }, "constructor oracle");
                    continue;
                }
                if (ini) IniOperations(new KIniFile(data), item); else TabOperations(new KTabFile(data, Plain), item);
            }
            foreach (var hash in root.GetProperty("hashes").EnumerateArray())
                Check(KIniFile.Recovered_Hash(B(hash, "rawHex")) == hash.GetProperty("value").GetUInt32(), "hash oracle");
            SafetyAndOwnership();
            Console.WriteLine($"PASS: {_checks} checks; 65 Python-oracle cases, 605 operations, 6810 matrix cells, 72 hash vectors, 4 original source blobs");
            Console.WriteLine("C# runs standalone: no Python subprocess, no GS/Lua/server execution, no filesystem backend or pre-transformation");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
