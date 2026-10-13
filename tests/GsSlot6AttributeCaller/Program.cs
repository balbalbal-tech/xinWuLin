using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.Slot6AttributeCaller;
using Jianxia2.Server.GS.CacheReset;

internal static class Program
{
    private static int checks;
    private static void Assert(bool condition, string message)
    { checks++; if (!condition) throw new InvalidOperationException(message); }
    private static byte[] Bytes(string hex) => Convert.FromHexString(hex);
    private static string Hex(ReadOnlySpan<byte> value) => Convert.ToHexString(value).ToLowerInvariant();
    private static ulong Bits(string value) => ulong.Parse(value.Replace("0x", "", StringComparison.Ordinal), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static string Str(JsonNode node, string key) => node[key]!.GetValue<string>();
    private static void Same(JsonNode? expected, JsonNode? actual, string context)
    { Assert(JsonNode.DeepEquals(expected, actual), $"{context}: independent expected and actual differ"); }

    private sealed class State
    {
        public readonly byte[] Base;
        public readonly byte[] Cache;
        public readonly Recovered_RawAttributePair[] Pairs = new Recovered_RawAttributePair[5];
        public int Count;
        public State(byte[] initial)
        {
            Assert(initial.Length == 0x1c0, "complete checker fixture must be 448 bytes");
            Base = (byte[])initial.Clone(); Cache = initial.AsSpan(0xa8, 0xa4).ToArray();
            Count = unchecked((sbyte)initial[0x1bc]);
            for (int i = 0; i < 5; i++) Pairs[i] = new(
                BinaryPrimitives.ReadUInt16LittleEndian(initial.AsSpan(0x1a8 + 4*i)),
                BinaryPrimitives.ReadUInt16LittleEndian(initial.AsSpan(0x1aa + 4*i)));
        }
        public byte[] Reconstruct()
        {
            byte[] full = (byte[])Base.Clone(); Cache.CopyTo(full, 0xa8);
            for (int i = 0; i < 5; i++)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(full.AsSpan(0x1a8 + 4*i), Pairs[i].RawType);
                BinaryPrimitives.WriteUInt16LittleEndian(full.AsSpan(0x1aa + 4*i), Pairs[i].RawValue);
            }
            full[0x1bc] = unchecked((byte)Count); return full;
        }
        public JsonObject Snapshot()
        {
            byte[] full = Reconstruct();
            return new() { ["checker_hex"] = Hex(full), ["checker_sha256"] = Hex(SHA256.HashData(full)),
                ["count"] = Count, ["cache_a8_14c_hex"] = Hex(Cache), ["pending_pairs_hex"] = Hex(full.AsSpan(0x1a8, 20)) };
        }
        public void LoadActual(byte[] full)
        {
            Assert(full.Length == 0x1c0, "actual checker shape");
            full.CopyTo(Base, 0); full.AsSpan(0xa8, 0xa4).CopyTo(Cache);
            Count = unchecked((sbyte)full[0x1bc]);
            for (int i = 0; i < 5; i++) Pairs[i] = new(
                BinaryPrimitives.ReadUInt16LittleEndian(full.AsSpan(0x1a8 + 4*i)),
                BinaryPrimitives.ReadUInt16LittleEndian(full.AsSpan(0x1aa + 4*i)));
        }
        public void Mutate(JsonNode mutation)
        {
            int offset = checked((int)Bits(Str(mutation, "checker_offset_hex")));
            byte[] value = Bytes(Str(mutation, "bytes_hex")); byte[] full = Reconstruct();
            value.CopyTo(full, offset); LoadActual(full);
        }
    }

    // All actual events originate here, in real production port invocations. No helper,
    // cache-read, compare, branch or append event is synthesized by this recorder.
    private sealed class Ports(State state, JsonNode streams, ulong npcHandle) : IRecovered_Slot6Npc, IRecovered_Slot6OwnerMemory
    {
        public readonly JsonArray Events = [];
        public readonly Dictionary<string, int> Consumed = new();
        private JsonNode Read(string port, string stream, int? index = null, ulong? argument = null)
        {
            string key = port is "attr" or "owner_field" ? $"{port}:{index}" : port;
            int ordinal = Consumed.GetValueOrDefault(key); Consumed[key] = ordinal + 1;
            JsonArray values = (port is "attr" or "owner_field" ? streams[stream]![index!.Value.ToString(CultureInfo.InvariantCulture)]! : streams[stream]!).AsArray();
            Assert(ordinal < values.Count, $"unexpected read {key} #{ordinal}");
            JsonNode value = values[ordinal]!;
            JsonObject ev = new() { ["port"] = port, ["ordinal"] = ordinal };
            if (index is not null) ev["index"] = index.Value;
            if (argument is not null) ev["argument_raw64_hex"] = argument.Value.ToString("x16", CultureInfo.InvariantCulture);
            if (value["raw32_hex"] is not null) ev["raw32_hex"] = Str(value, "raw32_hex");
            if (value["raw64_hex"] is not null) ev["raw64_hex"] = Str(value, "raw64_hex");
            ev["state_before"] = state.Snapshot(); Events.Add(ev);
            if (value["mutations"] is JsonArray mutations && mutations.Count > 0)
            {
                foreach (JsonNode? mutation in mutations) state.Mutate(mutation!);
                ev["state_after_injected_mutation"] = state.Snapshot();
            }
            return value;
        }
        public uint ReadRawFlags138() => checked((uint)Bits(Str(Read("flag", "flags"), "raw32_hex")));
        public int ReadOwnerIndex13c() => unchecked((int)Bits(Str(Read("owner_index", "owner_index"), "raw32_hex")));
        public uint ReadAttribute32(int index) => checked((uint)Bits(Str(Read("attr", "attrs", index, npcHandle), "raw32_hex")));
        public ulong ReadGlobalAddress1e8e4c8() => Bits(Str(Read("global", "global"), "raw64_hex"));
        public ulong ReadPoolPointer12a9e0(ulong globalAddress) => Bits(Str(Read("pool_pointer", "pool_pointer", argument: globalAddress), "raw64_hex"));
        public int ReadPoolCount8(ulong poolAddress) => unchecked((int)Bits(Str(Read("pool_count", "pool_count", argument: poolAddress), "raw32_hex")));
        public ulong ReadPoolArray0(ulong poolAddress) => Bits(Str(Read("pool_array", "pool_array", argument: poolAddress), "raw64_hex"));
        public ulong ReadPoolEntry64(ulong arrayAddress, int index) => Bits(Str(Read("pool_entry", "pool_entry", index, arrayAddress), "raw64_hex"));
        public uint ReadOwnerDword(ulong ownerAddress, int offset) => checked((uint)Bits(Str(Read("owner_field", "owner_fields", offset, ownerAddress), "raw32_hex")));
    }

    private sealed class NoReads : IRecovered_Slot6Npc, IRecovered_Slot6OwnerMemory
    {
        public int Calls;
        private ulong Fail() { Calls++; throw new Exception("source read before NEW guard"); }
        public uint ReadRawFlags138() => (uint)Fail();
        public int ReadOwnerIndex13c() => (int)Fail();
        public uint ReadAttribute32(int index) => (uint)Fail();
        public ulong ReadGlobalAddress1e8e4c8() => Fail();
        public ulong ReadPoolPointer12a9e0(ulong globalAddress) => Fail();
        public int ReadPoolCount8(ulong poolAddress) => (int)Fail();
        public ulong ReadPoolArray0(ulong poolAddress) => Fail();
        public ulong ReadPoolEntry64(ulong arrayAddress, int index) => Fail();
        public uint ReadOwnerDword(ulong ownerAddress, int offset) => (uint)Fail();
    }

    private static void Guard(Span<byte> cache, Span<Recovered_RawAttributePair> pairs, ref int count, Type type, string name)
    {
        byte[] beforeCache = cache.ToArray(); byte[] beforePairs = MemoryMarshal.AsBytes(pairs).ToArray(); int beforeCount = count; NoReads npc = new();
        Exception? failure = null;
        try { Recovered_Slot6AttributeCaller.Recovered_Run(cache, pairs, ref count, npc, npc); }
        catch (Exception ex) { failure = ex; }
        Assert(failure?.GetType() == type, name + " exception"); Assert(npc.Calls == 0, name + " no sources");
        Assert(cache.SequenceEqual(beforeCache) && MemoryMarshal.AsBytes(pairs).SequenceEqual(beforePairs) && count == beforeCount, name + " no mutation");
    }
    private sealed class FlagNpc(params uint[] flags) : IRecovered_Slot6Npc
    {
        public int FlagReads, IndexReads, AttributeReads;
        public uint ReadRawFlags138() => flags[FlagReads++];
        public int ReadOwnerIndex13c() { IndexReads++; return -1; }
        public uint ReadAttribute32(int index) { AttributeReads++; return 0; }
    }

    private static int NewGuardTests()
    {
        int n = 0, count = 0; byte[] cache = new byte[0xa4]; Recovered_RawAttributePair[] pairs = new Recovered_RawAttributePair[5];
        foreach (int length in new[] { 0, 0xa3, 0xa5 }) { Guard(new byte[length], pairs, ref count, typeof(ArgumentException), "cache shape"); n++; }
        foreach (int length in new[] { 0, 4, 6 }) { Guard(cache, new Recovered_RawAttributePair[length], ref count, typeof(ArgumentException), "pair shape"); n++; }
        foreach (int invalid in new[] { -1, 6, 127, 128, int.MinValue, int.MaxValue }) { count = invalid; Guard(cache, pairs, ref count, typeof(InvalidOperationException), "count range"); n++; }
        count = 0; byte[] shared = new byte[256];
        Guard(shared.AsSpan(0,0xa4), MemoryMarshal.Cast<byte, Recovered_RawAttributePair>(shared.AsSpan(0x90,20)), ref count, typeof(ArgumentException), "cache-pairs overlap"); n++;
        int[] cacheWithCount = new int[41];
        Guard(MemoryMarshal.AsBytes(cacheWithCount.AsSpan()), pairs, ref cacheWithCount[0], typeof(ArgumentException), "cache-count overlap"); n++;
        int[] pairsWithCount = new int[5];
        Guard(cache, MemoryMarshal.Cast<int, Recovered_RawAttributePair>(pairsWithCount.AsSpan()), ref pairsWithCount[0], typeof(ArgumentException), "pairs-count overlap"); n++;
        // NEW null-NPC protection is deliberately an exception, never a source no-op path.
        foreach (bool validStorage in new[] { true, false })
        {
            count = validStorage ? 0 : -9; Exception? missingNpc = null;
            byte[] before = (byte[])cache.Clone(); var beforePairs = (Recovered_RawAttributePair[])pairs.Clone();
            try { Recovered_Slot6AttributeCaller.Recovered_Run(validStorage ? cache : [], validStorage ? pairs : [], ref count, null, null); }
            catch (Exception ex) { missingNpc = ex; }
            Assert(missingNpc is ArgumentNullException && count == (validStorage ? 0 : -9), "NEW null NPC exception before shape validation");
            Assert(cache.SequenceEqual(before) && pairs.SequenceEqual(beforePairs), "NEW null NPC no mutation"); n++;
        }
        // Missing resolver port is only an error after both flags demand its loads.
        foreach (uint[] flags in new[] { new uint[] { 0 }, new uint[] { 0x200, 0 } })
        {
            count = 0; FlagNpc npc = new(flags);
            Recovered_Slot6AttributeCaller.Recovered_Run(cache, pairs, ref count, npc, null);
            Assert(npc.FlagReads == flags.Length && npc.IndexReads == 0 && npc.AttributeReads == 0 && count == 0, "unused missing owner-memory port"); n++;
        }
        count = 0; FlagNpc required = new(0x200, 0x200); Exception? missing = null;
        try { Recovered_Slot6AttributeCaller.Recovered_Run(cache, pairs, ref count, required, null); }
        catch (Exception ex) { missing = ex; }
        Assert(missing is ArgumentNullException && required.FlagReads == 2 && required.IndexReads == 1 && required.AttributeReads == 0 && count == 0, "NEW missing required owner-memory port"); n++;
        return n;
    }

    private static JsonObject RunCase(JsonNode s, State state)
    {
        JsonNode input = s["input"]!, expected = s["expected"]!; string id = Str(s, "id");
        Same(JsonValue.Create(Str(input, "initial_checker_hex")), JsonValue.Create(Hex(state.Reconstruct())), id + " actual initial state");
        Ports ports = new(state, input["streams"]!, Bits(Str(input, "npc_handle_raw64_hex")));
        Recovered_Slot6AttributeCaller.Recovered_Run(state.Cache, state.Pairs, ref state.Count,
            input["npc_present"]!.GetValue<bool>() ? ports : null, ports);
        JsonNode consumed = JsonSerializer.SerializeToNode(ports.Consumed)!;
        Same(expected["observable_reads"], ports.Events, id + " observable reads");
        Same(expected["final_state"], state.Snapshot(), id + " final state");
        Same(expected["consumed"], consumed, id + " consumed");
        return new() { ["id"] = id, ["result"] = "PASS", ["observable_read_count"] = ports.Events.Count,
            ["observable_reads_sha256"] = Digest(ports.Events),
            ["final_checker_sha256"] = Hex(SHA256.HashData(state.Reconstruct())), ["final_count"] = state.Count, ["consumed"] = consumed };
    }

    // Stable compact JSON digest: sorted object keys, array order preserved.
    private static JsonNode? Canonical(JsonNode? node)
    {
        if (node is JsonObject obj)
        {
            JsonObject result = new();
            foreach (var item in obj.OrderBy(x => x.Key, StringComparer.Ordinal)) result[item.Key] = Canonical(item.Value);
            return result;
        }
        if (node is JsonArray arr) return new JsonArray(arr.Select(Canonical).ToArray());
        return node?.DeepClone();
    }
    private static string Digest(JsonNode node) => Hex(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Canonical(node)!.ToJsonString())));

    private static JsonArray LoadFixtures(string folder, string file, int count)
    {
        byte[] compressed = File.ReadAllBytes(Path.Combine(folder, file));
        Assert(FrozenInputs.Sha256[file] == Hex(SHA256.HashData(compressed)), "frozen compressed fixture identity " + file);
        using MemoryStream input = new(compressed);
        using GZipStream gzip = new(input, CompressionMode.Decompress);
        using MemoryStream output = new();
        gzip.CopyTo(output);
        byte[] bytes = output.ToArray();
        Assert(FrozenInputs.JsonSha256[file] == Hex(SHA256.HashData(bytes)), "frozen decompressed fixture identity " + file);
        JsonNode root = JsonNode.Parse(bytes)!;
        Assert(root["schema_version"]!.GetValue<int>() == 1 && Str(root, "source_elf_sha256") == "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf", "fixture schema/source identity");
        JsonArray scenarios = root["scenarios"]!.AsArray();
        Assert(scenarios.Count > 0 && scenarios.Count == count, "required frozen fixture count " + file);
        return scenarios;
    }

    private static void CountOnlyDrain(JsonNode action, State state)
    {
        Assert(Str(action, "operation") == "external_count_only_drain" &&
            action["preserve_all_other_bytes"]!.GetValue<bool>(), "explicit count-only drain boundary");
        byte[] before = state.Reconstruct(); state.Count = 0;
        before[0x1bc] = 0; Assert(before.SequenceEqual(state.Reconstruct()), "drain changes only count byte");
    }

    private static int Main()
    {
        string folder = Environment.GetEnvironmentVariable("SLOT6_ORACLE_DIRECTORY")
            ?? throw new InvalidOperationException("Set SLOT6_ORACLE_DIRECTORY to the canonical frozen oracle directory.");
        JsonArray scenarios = LoadFixtures(folder, "source_scenarios.json.gz", FrozenInputs.SourceCount);
        JsonArray results = [];
        foreach (JsonNode? scenario in scenarios)
        {
            JsonNode s = scenario!; State state = new(Bytes(Str(s["input"]!, "initial_checker_hex")));
            results.Add(RunCase(s, state));
        }
        JsonArray linked = LoadFixtures(folder, "linked_scenarios.json.gz", FrozenInputs.LinkedCount);
        JsonArray linkedResults = [];
        foreach (JsonNode? sequence in linked)
        {
            JsonNode seq = sequence!, first = seq["first"]!, second = seq["second"]!;
            State state = new(Bytes(Str(first["input"]!, "initial_checker_hex")));
            JsonObject firstActual = RunCase(first, state);
            CountOnlyDrain(seq["between_calls"]!, state);
            JsonObject secondActual = RunCase(second, state);
            linkedResults.Add(new JsonObject { ["id"] = Str(seq, "id"), ["result"] = "PASS", ["first"] = firstActual, ["second"] = secondActual });
        }
        JsonArray chained = LoadFixtures(folder, "chained_scenarios.json.gz", FrozenInputs.ChainedCount);
        JsonArray chainedResults = [];
        foreach (JsonNode? sequence in chained)
        {
            JsonNode seq = sequence!; JsonArray calls = seq["calls"]!.AsArray(); Assert(calls.Count == 4, "four linked actual calls");
            State state = new(Bytes(Str(calls[0]!["input"]!, "initial_checker_hex"))); JsonArray actual = [];
            for (int i = 0; i < calls.Count; i++)
            {
                if (i > 0) CountOnlyDrain(seq["between_calls"]!, state);
                actual.Add(RunCase(calls[i]!, state));
            }
            chainedResults.Add(new JsonObject { ["id"] = Str(seq, "id"), ["result"] = "PASS", ["calls"] = actual });
        }
        JsonArray reset = LoadFixtures(folder, "reset_scenarios.json.gz", FrozenInputs.ResetCount);
        JsonArray resetResults = [];
        foreach (JsonNode? sequence in reset)
        {
            JsonNode seq = sequence!, first = seq["first"]!, second = seq["second"]!, between = seq["between_calls"]!;
            State state = new(Bytes(Str(first["input"]!, "initial_checker_hex")));
            JsonObject firstActual = RunCase(first, state);
            // This is actual output reconstruction, NEVER the expected fixture state.
            byte[] actualChecker = state.Reconstruct();
            switch (Str(between, "operation"))
            {
                case "original_partial_reset_boundary":
                    Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(actualChecker); break;
                case "original_full_reset_boundary":
                    Recovered_CheckerDataReset.Recovered_ResetDataState(actualChecker, Bits(Str(between, "opaque_owner_raw64_hex"))); break;
                default: throw new InvalidOperationException("unknown reset action");
            }
            state.LoadActual(actualChecker);
            Same(between["expected_state"], state.Snapshot(), Str(seq, "id") + " real reset full checker boundary");
            string resetHash = Hex(SHA256.HashData(state.Reconstruct()));
            JsonObject secondActual = RunCase(second, state);
            resetResults.Add(new JsonObject { ["id"] = Str(seq, "id"), ["result"] = "PASS", ["first"] = firstActual,
                ["actual_reset_checker_sha256"] = resetHash, ["second"] = secondActual });
        }
        int guards = NewGuardTests();
        JsonObject report = new() { ["result"] = "PASS", ["oracle_file_sha256"] = JsonSerializer.SerializeToNode(FrozenInputs.Sha256),
            ["source_scenarios"] = scenarios.Count, ["linked_two_call_scenarios"] = linked.Count,
            ["chained_four_call_scenarios"] = chained.Count, ["reset_two_call_scenarios"] = reset.Count,
            ["new_guard_cases"] = guards, ["assertions"] = checks,
            ["actual_events"] = "Only real NEW NPC/resolver port invocations; every complete event/state compared in-process to independent frozen oracle. Compact actual event hashes avoid duplicate fixtures. No production observer or Host identity claim.",
            ["scenarios"] = results, ["linked_scenarios"] = linkedResults, ["chained_scenarios"] = chainedResults, ["reset_scenarios"] = resetResults };
        string? output = Environment.GetEnvironmentVariable("SLOT6_ACTUAL_RESULTS");
        if (output is not null) File.WriteAllText(output, report.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS: {scenarios.Count} frozen source scenarios, {linked.Count} two-call drain scenarios, {chained.Count} four-call chains, {reset.Count} real reset sequences, {guards} NEW guard cases, {checks} assertions; no original GS execution.");
        return 0;
    }
}
