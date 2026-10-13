using System.Globalization;
using System.Text.Json;
using Jianxia2.Server.GS.Slot1AttributeCaller;
using Caller = Jianxia2.Server.GS.Slot1AttributeCaller.Recovered_Slot1AttributeCaller;

internal static partial class Program
{
    private static void RunFrozenOracle()
    {
        using var doc = RequiredJson("source_scenarios.json");
        var root = doc.RootElement;
        Check(root.GetProperty("schema_version").GetInt32() == 1, "source fixture schema");
        Check(root.GetProperty("source_elf_sha256").GetString() == "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf", "source fixture ELF identity");
        var scenarios = root.GetProperty("scenarios");
        Check(scenarios.GetArrayLength() == 185, "required frozen scenario count");
        var ids = scenarios.EnumerateArray().Select(x => x.GetProperty("id").GetString()!).ToArray();
        Check(ids.Distinct().Count() == ids.Length, "duplicate frozen scenario id");
        foreach (var item in scenarios.EnumerateArray())
        {
            var scenario = item;
            string id = scenario.GetProperty("id").GetString()!;
            Case("source-oracle-" + id, () =>
            {
                var input = scenario.GetProperty("input");
                var expected = scenario.GetProperty("expected");
                byte[] initial = Convert.FromHexString(input.GetProperty("initial_checker_hex").GetString()!);
                Check(initial.Length == 448, id + " full checker length");
                State state = new(initial);
                FixturePorts ports = new(state, input.GetProperty("streams"));
                Caller.Recovered_Run(state.Cache, state.Pairs, ref state.Count,
                    input.GetProperty("npc_present").GetBoolean() ? ports : null,
                    input.GetProperty("pool_available").GetBoolean() ? ports : null);
                var expectedReads = expected.GetProperty("observable_reads");
                Check(ports.Actual.Count == expectedReads.GetArrayLength(), id + " actual read count");
                for (int i = 0; i < ports.Actual.Count; i++)
                {
                    var actual = ports.Actual[i]; var exp = expectedReads[i];
                    Check(actual.Port == exp.GetProperty("port").GetString(), id + " port at " + i);
                    Check(actual.Ordinal == exp.GetProperty("ordinal").GetInt32(), id + " ordinal at " + i);
                    Check(actual.Index == (exp.TryGetProperty("index", out var index) ? index.GetInt32() : null), id + " index at " + i);
                    Check(actual.Raw32 == (exp.TryGetProperty("raw32_hex", out var raw32) ? raw32.GetString() : null), id + " raw32 at " + i);
                    Check(actual.Raw64 == (exp.TryGetProperty("raw64_hex", out var raw64) ? raw64.GetString() : null), id + " raw64 at " + i);
                    Check(actual.Value == (exp.TryGetProperty("value", out var value) ? value.GetInt32() : null), id + " signed value at " + i);
                    Check(actual.Present == (exp.TryGetProperty("present", out var present) ? present.GetBoolean() : null), id + " owner presence at " + i);
                    CompareSnapshot(actual.Before, exp.GetProperty("state_before"), id + " actual snapshot " + i);
                    if (exp.TryGetProperty("state_after_injected_mutation", out var after))
                    {
                        Check(actual.AfterMutation is not null, id + " missing injection action");
                        CompareSnapshot(actual.AfterMutation!, after, id + " injected mutation " + i);
                    }
                    else Check(actual.AfterMutation is null, id + " unexpected injected mutation");
                }
                var consumed = expected.GetProperty("consumed");
                Check(ports.Counts.Count == consumed.EnumerateObject().Count(), id + " consumed key set");
                foreach (var pair in consumed.EnumerateObject()) Check(ports.Counts.GetValueOrDefault(pair.Name) == pair.Value.GetInt32(), id + " consumption " + pair.Name);
                byte[] final = state.Snapshot();
                CompareSnapshot(final, expected.GetProperty("final_state"), id + " final448B");
                results.Add(new { name = id, actual_observable_reads = ports.Actual, actual_final_checker_hex = Hex(final), actual_final_sha256 = Hash(final), actual_consumed = ports.Counts });
            });
        }
    }
    private static void CompareSnapshot(byte[] actual, JsonElement expected, string label)
    {
        Same(actual, Convert.FromHexString(expected.GetProperty("checker_hex").GetString()!), label);
        Check(Hash(actual) == expected.GetProperty("checker_sha256").GetString(), label + " hash");
        Check(unchecked((sbyte)actual[0x1bc]) == expected.GetProperty("count").GetInt32(), label + " count");
        Check(Hex(actual.AsSpan(0xa8, 0xa4).ToArray()) == expected.GetProperty("cache_a8_14c_hex").GetString(), label + " cache");
        Check(Hex(actual.AsSpan(0x1a8, 20).ToArray()) == expected.GetProperty("pending_pairs_hex").GetString(), label + " physical pairs");
    }
    private sealed record FixtureRead(string Port, int? Index, int Ordinal, string? Raw32,
        string? Raw64, int? Value, bool? Present, byte[] Before, byte[]? AfterMutation);
    private sealed class FixturePorts : IRecovered_Slot1Npc, IRecovered_Slot1PlayerPool, IRecovered_Slot1Owner
    {
        private readonly State state;
        private readonly JsonElement streams;
        internal readonly List<FixtureRead> Actual = new();
        internal readonly Dictionary<string, int> Counts = new(StringComparer.Ordinal);
        internal FixturePorts(State sourceState, JsonElement sourceStreams) { state = sourceState; streams = sourceStreams; }
        private JsonElement Read(string port, string stream, int? index = null)
        {
            string key = port == "attr" ? "attr:" + index : port;
            int ordinal = Counts.GetValueOrDefault(key);
            JsonElement values = port == "attr" ? streams.GetProperty("attrs").GetProperty(index!.Value.ToString(CultureInfo.InvariantCulture)) : streams.GetProperty(stream);
            if (ordinal >= values.GetArrayLength()) throw new InvalidDataException("Unexpected/too many source calls: " + key);
            JsonElement row = values[ordinal]; Counts[key] = ordinal + 1;
            byte[] before = state.Snapshot(); byte[]? after = null;
            if (row.TryGetProperty("mutations", out var mutations))
            {
                foreach (var mutation in mutations.EnumerateArray())
                {
                    int offset = int.Parse(mutation.GetProperty("offset").GetString()![2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    byte[] bytes = Convert.FromHexString(mutation.GetProperty("bytes_hex").GetString()!);
                    if (offset < 0xa8 || offset + bytes.Length > 0x14c) throw new InvalidDataException("Injection escaped cache window");
                    bytes.CopyTo(state.Cache, offset - 0xa8);
                }
                after = state.Snapshot();
            }
            Actual.Add(new(port, index, ordinal,
                row.TryGetProperty("raw32_hex", out var raw32) ? raw32.GetString() : null,
                row.TryGetProperty("raw64_hex", out var raw64) ? raw64.GetString() : null,
                row.TryGetProperty("value", out var value) ? value.GetInt32() : null,
                row.TryGetProperty("present", out var present) ? present.GetBoolean() : null,
                before, after));
            return row;
        }
        public uint ReadRawFlags138() => U32(Read("flag", "flags").GetProperty("raw32_hex").GetString()!);
        public int ReadOwnerIndex13c() => Read("owner_index", "owner_index").GetProperty("value").GetInt32();
        public ulong ReadRawQword1800() => U64(Read("qword", "qword").GetProperty("raw64_hex").GetString()!);
        public uint ReadAttribute32(int index) => U32(Read("attr", "attrs", index).GetProperty("raw32_hex").GetString()!);
        public int ReadSignedCount() => Read("pool_count", "pool_count").GetProperty("value").GetInt32();
        public IRecovered_Slot1Owner? ReadEntry(int index) => Read("pool_entry", "pool_entry", index).GetProperty("present").GetBoolean() ? this : null;
        public uint ReadRawDword87180() => U32(Read("owner_value", "owner_value").GetProperty("raw32_hex").GetString()!);
    }
}
