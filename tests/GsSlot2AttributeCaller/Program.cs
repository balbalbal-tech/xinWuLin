using System.Buffers.Binary;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.Slot2AttributeCaller;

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
    { Assert(JsonNode.DeepEquals(expected, actual), $"{context}\nexpected: {expected}\nactual: {actual}"); }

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
        public void Mutate(JsonNode mutation)
        {
            int offset = checked((int)Bits(Str(mutation, "checker_offset_hex")));
            byte[] value = Bytes(Str(mutation, "bytes_hex")); byte[] full = Reconstruct();
            value.CopyTo(full, offset); full.CopyTo(Base, 0); full.AsSpan(0xa8, 0xa4).CopyTo(Cache);
            Count = unchecked((sbyte)full[0x1bc]);
            for (int i=0;i<5;i++) Pairs[i] = new(BinaryPrimitives.ReadUInt16LittleEndian(full.AsSpan(0x1a8+4*i)), BinaryPrimitives.ReadUInt16LittleEndian(full.AsSpan(0x1aa+4*i)));
        }
    }

    // All actual events originate here, in real production port invocations. No helper,
    // cache-read, compare, branch or append event is synthesized by this recorder.
    private sealed class Ports(State state, JsonNode streams) : IRecovered_Slot2Npc, IRecovered_Slot2OwnerMemory
    {
        public readonly JsonArray Events = [];
        public readonly Dictionary<string, int> Consumed = new();
        private JsonNode Read(string port, string stream, int? index = null, ulong? argument = null)
        {
            string key = port == "attr" ? $"attr:{index}" : port;
            int ordinal = Consumed.GetValueOrDefault(key); Consumed[key] = ordinal + 1;
            JsonArray values = (port == "attr" ? streams["attrs"]![index!.Value.ToString(CultureInfo.InvariantCulture)]! : streams[stream]!).AsArray();
            Assert(ordinal < values.Count, $"unexpected read {key} #{ordinal}");
            JsonNode value = values[ordinal]!;
            JsonObject ev = new() { ["port"] = port, ["ordinal"] = ordinal };
            if (index is not null) ev["index"] = index.Value;
            if (argument is not null) ev["argument_raw64_hex"] = argument.Value.ToString("x16", CultureInfo.InvariantCulture);
            if (value["raw32_hex"] is not null) ev["raw32_hex"] = Str(value, "raw32_hex");
            if (value["raw64_hex"] is not null) ev["raw64_hex"] = Str(value, "raw64_hex");
            ev["state_before"] = state.Snapshot(); Events.Add(ev);
            if (value["mutations"] is JsonArray mutations)
            {
                foreach (JsonNode? mutation in mutations) state.Mutate(mutation!);
                ev["state_after_injected_mutation"] = state.Snapshot();
            }
            return value;
        }
        public uint ReadRawFlags138() => checked((uint)Bits(Str(Read("flag", "flags"), "raw32_hex")));
        public int ReadOwnerIndex13c() => unchecked((int)Bits(Str(Read("owner_index", "owner_index"), "raw32_hex")));
        public uint ReadAttribute32(int index) => checked((uint)Bits(Str(Read("attr", "attrs", index), "raw32_hex")));
        public ulong ReadGlobalAddress1e8e4c8() => Bits(Str(Read("global", "global"), "raw64_hex"));
        public ulong ReadPoolPointer12a9e0(ulong globalAddress) => Bits(Str(Read("pool_pointer", "pool_pointer", argument: globalAddress), "raw64_hex"));
        public int ReadPoolCount8(ulong poolAddress) => unchecked((int)Bits(Str(Read("pool_count", "pool_count", argument: poolAddress), "raw32_hex")));
        public ulong ReadPoolArray0(ulong poolAddress) => Bits(Str(Read("pool_array", "pool_array", argument: poolAddress), "raw64_hex"));
        public ulong ReadPoolEntry64(ulong arrayAddress, int index) => Bits(Str(Read("pool_entry", "pool_entry", index, arrayAddress), "raw64_hex"));
    }

    private sealed class NoReads : IRecovered_Slot2Npc, IRecovered_Slot2OwnerMemory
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
    }

    private static void Guard(Span<byte> cache, Span<Recovered_RawAttributePair> pairs, ref int count, Type type, string name)
    {
        byte[] beforeCache = cache.ToArray(); byte[] beforePairs = MemoryMarshal.AsBytes(pairs).ToArray(); int beforeCount = count; NoReads npc = new();
        Exception? failure = null;
        try { Recovered_Slot2AttributeCaller.Recovered_Run(cache, pairs, ref count, npc, npc); }
        catch (Exception ex) { failure = ex; }
        Assert(failure?.GetType() == type, name + " exception"); Assert(npc.Calls == 0, name + " no sources");
        Assert(cache.SequenceEqual(beforeCache) && MemoryMarshal.AsBytes(pairs).SequenceEqual(beforePairs) && count == beforeCount, name + " no mutation");
    }
    private sealed class FlagNpc(params uint[] flags) : IRecovered_Slot2Npc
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
        // Native null NPC return happens even with storage outside the managed normal domain.
        count = -9; Recovered_Slot2AttributeCaller.Recovered_Run([], [], ref count, null, null); Assert(count == -9, "null NPC before validation"); n++;
        // Missing resolver port is only an error after both flags demand its loads.
        foreach (uint[] flags in new[] { new uint[] { 0 }, new uint[] { 0x200, 0 } })
        {
            count = 0; FlagNpc npc = new(flags);
            Recovered_Slot2AttributeCaller.Recovered_Run(cache, pairs, ref count, npc, null);
            Assert(npc.FlagReads == flags.Length && npc.IndexReads == 0 && npc.AttributeReads == 8 && count == 0, "unused missing owner-memory port"); n++;
        }
        count = 0; FlagNpc required = new(0x200, 0x200); Exception? missing = null;
        try { Recovered_Slot2AttributeCaller.Recovered_Run(cache, pairs, ref count, required, null); }
        catch (Exception ex) { missing = ex; }
        Assert(missing is ArgumentNullException && required.FlagReads == 2 && required.IndexReads == 1 && required.AttributeReads == 0 && count == 0, "NEW missing required owner-memory port"); n++;
        return n;
    }

    private static JsonObject RunCase(JsonNode s, State state)
    {
        JsonNode input = s["input"]!, expected = s["expected"]!; string id = Str(s, "id");
        Same(JsonValue.Create(Str(input, "initial_checker_hex")), JsonValue.Create(Hex(state.Reconstruct())), id + " actual initial state");
        Ports ports = new(state, input["streams"]!);
        Recovered_Slot2AttributeCaller.Recovered_Run(state.Cache, state.Pairs, ref state.Count,
            input["npc_present"]!.GetValue<bool>() ? ports : null, ports);
        JsonNode consumed = JsonSerializer.SerializeToNode(ports.Consumed)!;
        Same(expected["observable_reads"], ports.Events, id + " observable reads");
        Same(expected["final_state"], state.Snapshot(), id + " final state");
        Same(expected["consumed"], consumed, id + " consumed");
        return new() { ["id"] = id, ["result"] = "PASS", ["observable_reads"] = ports.Events,
            ["final_state"] = state.Snapshot(), ["consumed"] = consumed };
    }

    private static int Main()
    {
        string path = Environment.GetEnvironmentVariable("SLOT2_FIXTURE") ?? Path.Combine(AppContext.BaseDirectory, "FROZEN_FIXTURES.json");
        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        JsonArray scenarios = root["scenarios"]!.AsArray(); Assert(scenarios.Count > 0, "frozen source fixtures must not be empty");
        Assert(scenarios.Count == 223, "required frozen source scenario count 223");
        JsonArray results = [];
        foreach (JsonNode? scenario in scenarios)
        {
            JsonNode s = scenario!; State state = new(Bytes(Str(s["input"]!, "initial_checker_hex")));
            results.Add(RunCase(s, state));
        }
        string linkedPath = Path.Combine(AppContext.BaseDirectory, "LINKED_FIXTURES.json");
        JsonArray linked = JsonNode.Parse(File.ReadAllText(linkedPath))!["scenarios"]!.AsArray();
        Assert(linked.Count > 0, "frozen linked fixtures must not be empty");
        Assert(linked.Count == 16, "required frozen linked scenario count 16"); JsonArray linkedResults = [];
        foreach (JsonNode? sequence in linked)
        {
            JsonNode seq = sequence!, first = seq["first"]!, second = seq["second"]!, between = seq["between_calls"]!;
            Assert(Str(between, "action") == "external_count_only_drain" && Str(between, "checker_offset_hex") == "0x1bc" &&
                between["value"]!.GetValue<int>() == 0 && between["preserve_all_other_bytes"]!.GetValue<bool>(), "explicit external count-only drain");
            State state = new(Bytes(Str(first["input"]!, "initial_checker_hex")));
            JsonObject firstActual = RunCase(first, state);
            state.Count = 0; // Same actual storage. No second fixture cache/pairs are copied in.
            JsonObject secondActual = RunCase(second, state);
            linkedResults.Add(new JsonObject { ["id"] = Str(seq, "id"), ["result"] = "PASS", ["first"] = firstActual, ["second"] = secondActual });
        }
        int guards = NewGuardTests();
        JsonObject report = new() { ["result"] = "PASS", ["fixture_sha256"] = Hex(SHA256.HashData(File.ReadAllBytes(path))),
            ["linked_fixture_sha256"] = Hex(SHA256.HashData(File.ReadAllBytes(linkedPath))),
            ["source_scenarios"] = scenarios.Count, ["linked_two_call_scenarios"] = linked.Count, ["new_guard_cases"] = guards, ["assertions"] = checks,
            ["actual_events"] = "Real NEW NPC/resolver port invocations mapped to native reads; no synthetic internal tags or Host identity claims.",
            ["scenarios"] = results, ["linked_scenarios"] = linkedResults };
        string? output = Environment.GetEnvironmentVariable("SLOT2_ACTUAL_RESULTS");
        if (output is not null) File.WriteAllText(output, report.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS: {scenarios.Count} frozen source scenarios, {linked.Count} two-call linked scenarios, {guards} NEW storage/null-boundary cases, {checks} assertions; no original GS execution.");
        return 0;
    }
}
