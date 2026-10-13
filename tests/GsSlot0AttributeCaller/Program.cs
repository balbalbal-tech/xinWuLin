using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.Slot0AttributeCaller;
using Jianxia2.Server.GS.CacheReset;

internal static partial class Program
{
    private static int checks, sourceReads, calls;
    private static void Assert(bool condition, string message)
    { checks++; if (!condition) throw new InvalidOperationException(message); }
    private static string Hex(ReadOnlySpan<byte> value) => Convert.ToHexString(value).ToLowerInvariant();
    private static string Sha(ReadOnlySpan<byte> value) => Hex(SHA256.HashData(value));
    private static string Str(JsonElement element, string property) => element.GetProperty(property).GetString()!;

    // All observed source events come from real production raw-read calls. No cache read,
    // append, helper result or caller branch is invented by this test recorder.
    private sealed class FixtureMemory : IRecovered_Slot0Memory, IDisposable
    {
        private readonly byte[] checker;
        private readonly JsonElement expected, mutations;
        private readonly Dictionary<(ulong, int), ulong[]> tapes = new();
        private readonly Dictionary<(ulong, int), int> used = new();
        private readonly IncrementalHash digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        private readonly string context;
        public int Reads;
        public FixtureMemory(byte[] state, JsonElement scenario)
        {
            checker = state; context = Str(scenario, "name");
            expected = scenario.GetProperty("expected_source_reads"); mutations = scenario.GetProperty("mutations");
            foreach (JsonElement tape in scenario.GetProperty("read_tapes").EnumerateArray())
            {
                var key = (tape.GetProperty("address").GetUInt64(), tape.GetProperty("width_bytes").GetInt32());
                ulong[] values = tape.GetProperty("values").EnumerateArray().Select(x => x.GetUInt64()).ToArray();
                Assert(values.Length > 0 && tapes.TryAdd(key, values), context + ": nonempty unique source tape");
            }
        }
        private ulong Read(ulong address, int width)
        {
            Assert(Reads < expected.GetArrayLength(), $"{context}: unexpected raw read #{Reads} at {address:x}/{width}");
            JsonElement ev = expected[Reads]; var key = (address, width);
            Assert(ev.GetProperty("address").GetUInt64() == address && ev.GetProperty("width_bytes").GetInt32() == width,
                $"{context}: raw read #{Reads} address/width mismatch at {address:x}/{width}");
            Assert(tapes.TryGetValue(key, out ulong[]? values), context + ": missing raw read tape");
            int occurrence = used.GetValueOrDefault(key); used[key] = occurrence + 1;
            ulong value = values![Math.Min(occurrence, values.Length - 1)];
            Assert(ev.GetProperty("value").GetUInt64() == value, context + ": tape/oracle raw value mismatch");
            byte[] expectedState = Convert.FromHexString(Str(ev, "checker_hex_before"));
            Assert(expectedState.Length == 448 && checker.AsSpan().SequenceEqual(expectedState),
                $"{context}: full checker mismatch before source read #{Reads} at {address:x}/{width}");
            string line = address.ToString("x16", CultureInfo.InvariantCulture) + ":" + width.ToString(CultureInfo.InvariantCulture)
                + ":" + value.ToString("x16", CultureInfo.InvariantCulture) + ":" + Sha(checker) + "\n";
            digest.AppendData(Encoding.UTF8.GetBytes(line)); Reads++; sourceReads++;
            foreach (JsonElement mutation in mutations.EnumerateArray())
            {
                if (mutation.GetProperty("address").GetUInt64() != address || mutation.GetProperty("width_bytes").GetInt32() != width
                    || mutation.GetProperty("occurrence").GetInt32() != occurrence) continue;
                foreach (JsonElement write in mutation.GetProperty("cache_writes").EnumerateArray())
                    BinaryPrimitives.WriteUInt16LittleEndian(checker.AsSpan(0x17c + 2 * write[0].GetInt32()), write[1].GetUInt16());
            }
            return value;
        }
        public byte ReadByte(ulong address) => checked((byte)Read(address, 1));
        public uint ReadUInt32(ulong address) => checked((uint)Read(address, 4));
        public ulong ReadUInt64(ulong address) => Read(address, 8);
        public string Finish()
        { Assert(Reads == expected.GetArrayLength(), context + ": unconsumed expected raw reads"); return Hex(digest.GetHashAndReset()); }
        public void Dispose() => digest.Dispose();
    }

    private static JsonDocument LoadFrozen(string directory, string file, int compressedBytes, string compressedSha, int rawBytes, string rawSha)
    {
        byte[] packed = File.ReadAllBytes(Path.Combine(directory, file));
        Assert(packed.Length == compressedBytes && Sha(packed) == compressedSha, file + ": frozen compressed identity mismatch");
        using MemoryStream source = new(packed, false); using GZipStream gzip = new(source, CompressionMode.Decompress);
        using MemoryStream target = new(rawBytes); gzip.CopyTo(target); byte[] raw = target.ToArray();
        Assert(raw.Length == rawBytes && Sha(raw) == rawSha, file + ": frozen uncompressed identity mismatch");
        return JsonDocument.Parse(raw);
    }

    private static object RunFixture(JsonElement scenario, byte[]? priorActual = null)
    {
        string name = Str(scenario, "name"); byte[] initial = Convert.FromHexString(Str(scenario, "checker_hex_before"));
        Assert(initial.Length == 448, name + ": initial complete checker shape");
        if (priorActual is not null) Assert(initial.AsSpan().SequenceEqual(priorActual), name + ": chain actual state must equal independent expected input");
        byte[] checker = priorActual ?? initial;
        using FixtureMemory memory = new(checker, scenario);
        try { Recovered_Slot0AttributeCaller.Recovered_Run(checker, scenario.GetProperty("npc_address").GetUInt64(), memory); }
        catch (Exception error) { throw new InvalidOperationException(name + ": caller failed", error); }
        calls++;
        string traceSha = memory.Finish(); byte[] expected = Convert.FromHexString(Str(scenario, "expected_checker_hex_after"));
        Assert(expected.Length == 448 && checker.AsSpan().SequenceEqual(expected), name + ": final complete 448-byte checker mismatch");
        return new { name, group = scenario.TryGetProperty("group", out JsonElement groupName) ? groupName.GetString() : "chain", source_reads = memory.Reads, source_trace_sha256 = traceSha,
            checker_after_sha256 = Sha(checker), count = checker[0x1bc], broadcast_cache_hex = Hex(checker.AsSpan(0x17c, 36)),
            physical_pending_hex = Hex(checker.AsSpan(0x1a8, 20)) };
    }

    private static int Main()
    {
        string directory = Environment.GetEnvironmentVariable("SLOT0_ORACLE_DIRECTORY")
            ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../../docs/gs-slot0-caller-core-20261013/source"));
        using JsonDocument fixtures = LoadFrozen(directory, FrozenInputs.MainFile, FrozenInputs.MainPackedBytes,
            FrozenInputs.MainPackedSha, FrozenInputs.MainRawBytes, FrozenInputs.MainRawSha);
        JsonElement root = fixtures.RootElement; Assert(Str(root, "schema") == "gs-slot0-raw-read-v1", "frozen schema");
        JsonElement cases = root.GetProperty("cases"); Assert(cases.GetArrayLength() == FrozenInputs.MainCases, "exact nonzero frozen case count");
        HashSet<string> names = new(); List<object> rows = new(); Dictionary<string, int> groups = new();
        foreach (JsonElement scenario in cases.EnumerateArray())
        {
            string name = Str(scenario, "name"); Assert(names.Add(name), "unique scenario " + name);
            string group = Str(scenario, "group"); groups[group] = groups.GetValueOrDefault(group) + 1;
            rows.Add(RunFixture(scenario));
        }
        NewGuardTests();
        // Chain/reset fixtures are independently pinned and executed in ChainTests.cs.
        List<object> chains = RunChains(directory);
        var result = new { result = "PASS", assertions = checks, single_run_cases = rows.Count, groups,
            caller_invocations = calls, source_reads = sourceReads, new_guard_cases = guardCases,
            actual_observation_scope = "Only actual production raw-port calls and actual complete checker snapshots; full bytes compared in memory before compact output. No production diagnostic observer. Instrumentation cache-mutation probes are separate from serial normal-domain equivalence.",
            trace_digest_format = "UTF-8 concatenation of address16hex:widthdecimal:value16hex:before_checker_sha256 LF for every actual raw read",
            main_fixture_gzip_sha256 = FrozenInputs.MainPackedSha, main_fixture_raw_sha256 = FrozenInputs.MainRawSha,
            production_assembly_sha256 = Sha(File.ReadAllBytes(typeof(Recovered_Slot0AttributeCaller).Assembly.Location)),
            test_assembly_sha256 = Sha(File.ReadAllBytes(typeof(Program).Assembly.Location)), cases = rows, chains };
        string? output = Environment.GetEnvironmentVariable("SLOT0_ACTUAL_RESULTS");
        if (output is not null) File.WriteAllText(output, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS slot0 caller: {rows.Count} frozen single-run cases, {calls} caller invocations, {sourceReads} raw reads, {guardCases} NEW guards, {checks} assertions; full448B and exact raw-read/state trace compared.");
        return 0;
    }
}
