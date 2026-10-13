using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.Slot3AttributeCaller;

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
    private sealed class Ports(State state, JsonNode streams) : IRecovered_Slot3Npc, IRecovered_Slot3OwnerMemory
    {
        public readonly JsonArray Events = [];
        public readonly Dictionary<string, int> Consumed = new();
        private JsonNode Read(string port, string stream, int? index = null, ulong? argument = null, int? offset = null)
        {
            string key = offset is not null ? $"{port}:{offset}" : port == "attr" ? $"attr:{index}" : port;
            int ordinal = Consumed.GetValueOrDefault(key); Consumed[key] = ordinal + 1;
            JsonArray values = (offset is not null ? streams[stream]![offset.Value.ToString(CultureInfo.InvariantCulture)]! : port == "attr" ? streams["attrs"]![index!.Value.ToString(CultureInfo.InvariantCulture)]! : streams[stream]!).AsArray();
            Assert(ordinal < values.Count, $"unexpected read {key} #{ordinal}");
            JsonNode value = values[ordinal]!;
            JsonObject ev = new() { ["port"] = port, ["ordinal"] = ordinal };
            if (index is not null) ev["index"] = index.Value;
            if (offset is not null) ev["offset"] = offset.Value;
            if (value["raw16_hex"] is not null) ev["raw16_hex"] = Str(value, "raw16_hex");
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
        public ushort ReadNpcDirect16(int offset) => checked((ushort)Bits(Str(Read("direct16", "direct16", offset: offset), "raw16_hex")));
        public uint ReadNpcDirect32(int offset) => checked((uint)Bits(Str(Read("direct32", "direct32", offset: offset), "raw32_hex")));
        public uint ReadAttribute32(int index) => checked((uint)Bits(Str(Read("attr", "attrs", index), "raw32_hex")));
        public ulong ReadGlobalAddress1e8e4c8() => Bits(Str(Read("global", "global"), "raw64_hex"));
        public ulong ReadPoolPointer12a9e0(ulong globalAddress) => Bits(Str(Read("pool_pointer", "pool_pointer", argument: globalAddress), "raw64_hex"));
        public int ReadPoolCount8(ulong poolAddress) => unchecked((int)Bits(Str(Read("pool_count", "pool_count", argument: poolAddress), "raw32_hex")));
        public ulong ReadPoolArray0(ulong poolAddress) => Bits(Str(Read("pool_array", "pool_array", argument: poolAddress), "raw64_hex"));
        public ulong ReadPoolEntry64(ulong arrayAddress, int index) => Bits(Str(Read("pool_entry", "pool_entry", index, arrayAddress), "raw64_hex"));
    }

    private sealed class NoReads : IRecovered_Slot3Npc, IRecovered_Slot3OwnerMemory
    {
        public int Calls;
        private ulong Fail() { Calls++; throw new Exception("source read before NEW guard"); }
        public uint ReadRawFlags138() => (uint)Fail();
        public int ReadOwnerIndex13c() => (int)Fail();
        public ushort ReadNpcDirect16(int offset) => (ushort)Fail();
        public uint ReadNpcDirect32(int offset) => (uint)Fail();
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
        try { Recovered_Slot3AttributeCaller.Recovered_Run(cache, pairs, ref count, npc, npc); }
        catch (Exception ex) { failure = ex; }
        Assert(failure?.GetType() == type, name + " exception"); Assert(npc.Calls == 0, name + " no sources");
        Assert(cache.SequenceEqual(beforeCache) && MemoryMarshal.AsBytes(pairs).SequenceEqual(beforePairs) && count == beforeCount, name + " no mutation");
    }
    private sealed class FlagNpc(params uint[] flags) : IRecovered_Slot3Npc
    {
        public int FlagReads, IndexReads, AttributeReads;
        public uint ReadRawFlags138() => flags[FlagReads++];
        public int ReadOwnerIndex13c() { IndexReads++; return -1; }
        public ushort ReadNpcDirect16(int offset) { AttributeReads++; return 0; }
        public uint ReadNpcDirect32(int offset) { AttributeReads++; return 0; }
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
        count = -9; Recovered_Slot3AttributeCaller.Recovered_Run([], [], ref count, null, null); Assert(count == -9, "null NPC before validation"); n++;
        // Missing resolver port is only an error after both flags demand its loads.
        foreach (uint[] flags in new[] { new uint[] { 0 }, new uint[] { 0x200, 0 } })
        {
            count = 0; FlagNpc npc = new(flags);
            Recovered_Slot3AttributeCaller.Recovered_Run(cache, pairs, ref count, npc, null);
            Assert(npc.FlagReads == flags.Length && npc.IndexReads == 0 && npc.AttributeReads == 8 && count == 0, "unused missing owner-memory port"); n++;
        }
        count = 0; FlagNpc required = new(0x200, 0x200); Exception? missing = null;
        try { Recovered_Slot3AttributeCaller.Recovered_Run(cache, pairs, ref count, required, null); }
        catch (Exception ex) { missing = ex; }
        Assert(missing is ArgumentNullException && required.FlagReads == 2 && required.IndexReads == 1 && required.AttributeReads == 0 && count == 0, "NEW missing required owner-memory port"); n++;
        return n;
    }

    private static JsonObject RunCase(JsonNode s, State state)
    {
        JsonNode input = s["input"]!, expected = s["expected"]!; string id = Str(s, "id");
        Same(JsonValue.Create(Str(input, "initial_checker_hex")), JsonValue.Create(Hex(state.Reconstruct())), id + " actual initial state");
        Ports ports = new(state, input["streams"]!);
        Recovered_Slot3AttributeCaller.Recovered_Run(state.Cache, state.Pairs, ref state.Count,
            input["npc_present"]!.GetValue<bool>() ? ports : null, ports);
        JsonNode consumed = JsonSerializer.SerializeToNode(ports.Consumed)!;
        Same(expected["observable_reads"], ports.Events, id + " observable reads");
        Same(expected["final_state"], state.Snapshot(), id + " final state");
        Same(expected["consumed"], consumed, id + " consumed");
        JsonArray compactEvents = [];
        foreach (JsonNode? item in ports.Events)
        {
            JsonObject ev = (JsonObject)item!.DeepClone();
            ev["state_before_checker_sha256"] = Str(ev["state_before"]!, "checker_sha256"); ev.Remove("state_before");
            if (ev["state_after_injected_mutation"] is JsonNode after)
            {
                ev["state_after_injected_mutation_checker_sha256"] = Str(after, "checker_sha256"); ev.Remove("state_after_injected_mutation");
            }
            compactEvents.Add(ev);
        }
        JsonObject compactFinal = state.Snapshot(); compactFinal.Remove("checker_hex");
        return new() { ["id"] = id, ["result"] = "PASS", ["observable_reads"] = compactEvents,
            ["final_state"] = compactFinal, ["consumed"] = consumed };
    }

    // STATIC inspection of compiled managed IL, not executed helper argument observation.
    // The reused helper truncates raw32 to low16, so final bytes cannot distinguish
    // sign-extension from zero-extension. Keep this proof separate from actual port traces.
    private static int VerifyStaticManagedIl()
    {
        var method = typeof(Recovered_Slot3AttributeCaller).GetMethod("Recovered_Run")!;
        Assert(method.ReturnType == typeof(void), "static IL: caller remains void");
        byte[] il = method.GetMethodBody()!.GetILAsByteArray()!;
        var opcodes = typeof(System.Reflection.Emit.OpCodes).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(f => f.FieldType == typeof(System.Reflection.Emit.OpCode))
            .Select(f => (System.Reflection.Emit.OpCode)f.GetValue(null)!)
            .ToDictionary(op => unchecked((ushort)op.Value));
        List<(System.Reflection.Emit.OpCode Op, System.Reflection.MethodBase? Method)> instructions = [];
        for (int i = 0; i < il.Length;)
        {
            ushort key = il[i++]; if (key == 0xfe) key = checked((ushort)(0xfe00 | il[i++]));
            var op = opcodes[key]; System.Reflection.MethodBase? target = null;
            int size = op.OperandType switch
            {
                System.Reflection.Emit.OperandType.InlineNone => 0,
                System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI or System.Reflection.Emit.OperandType.ShortInlineVar => 1,
                System.Reflection.Emit.OperandType.InlineVar => 2,
                System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR => 8,
                System.Reflection.Emit.OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, i),
                _ => 4
            };
            if (op.OperandType == System.Reflection.Emit.OperandType.InlineMethod)
                target = method.Module.ResolveMethod(BitConverter.ToInt32(il, i));
            instructions.Add((op, target)); i += size;
        }
        List<int> wordCalls = instructions.Select((ins, i) => (ins, i)).Where(x => x.ins.Method?.Name == "ReadNpcDirect16").Select(x => x.i).ToList();
        Assert(wordCalls.Count == 6, "static IL: exactly six WORD port calls");
        for (int i = 0; i < wordCalls.Count; i++)
        {
            var next = instructions[wordCalls[i] + 1].Op;
            Assert((next == System.Reflection.Emit.OpCodes.Conv_I2) == (i % 2 == 1),
                "static IL: second WORD read must sign-extend before helper argument, first stays raw16");
        }
        Assert(instructions.Count(i => i.Method?.Name == "ReadNpcDirect32") == 4, "static IL: four DWORD direct calls");
        Assert(instructions.Count(i => i.Method?.Name == "ReadAttribute32") == 6, "static IL: six DWORD getter calls");
        Assert(instructions.Count(i => i.Method?.Name == "Recovered_Append53284a") == 8, "static IL: eight unchanged scalar helper calls");
        return 11;
    }

    private sealed class WordMemory : IRecovered_Slot3Npc
    {
        public readonly byte[] Npc = new byte[0x1828];
        public int Reads;
        public uint ReadRawFlags138() => 0;
        public int ReadOwnerIndex13c() => throw new InvalidOperationException("unexpected owner index");
        public ushort ReadNpcDirect16(int offset)
        {
            Assert(offset is 0x1818 or 0x1820 or 0x1822, "WORD address boundary"); Reads++;
            return BinaryPrimitives.ReadUInt16LittleEndian(Npc.AsSpan(offset, 2));
        }
        public uint ReadNpcDirect32(int offset)
        {
            Assert(offset is 0x1814 or 0x181c, "DWORD address boundary"); Reads++;
            return BinaryPrimitives.ReadUInt32LittleEndian(Npc.AsSpan(offset, 4));
        }
        public uint ReadAttribute32(int index)
        {
            Assert(index is 0x2a or 0x30 or 0x90, "getter index boundary"); Reads++; return 0;
        }
    }

    // Independent literal WORD law: all bit patterns converge after low16 append.
    // Every case includes distinct adjacent NPC bytes and complete checker sentinels.
    private static int ExhaustiveWords()
    {
        int total = 0; WordMemory npc = new();
        foreach ((int source, int cache, ushort selector) in new[] { (0x1818, 0xe6, (ushort)0x30), (0x1820, 0xea, (ushort)0x32), (0x1822, 0xec, (ushort)0x33) })
        {
            for (int bits = 0; bits <= ushort.MaxValue; bits++)
            {
                Array.Clear(npc.Npc);
                // Adjacent unknown bytes may differ; they must not be loaded as part of a WORD.
                npc.Npc[0x181a] = 0xa5; npc.Npc[0x181b] = 0x5a;
                npc.Npc[0x1824] = 0x96; npc.Npc[0x1825] = 0x69;
                BinaryPrimitives.WriteUInt16LittleEndian(npc.Npc.AsSpan(source, 2), (ushort)bits);
                byte[] initial = new byte[0x1c0];
                for (int j = 0; j < initial.Length; j++) initial[j] = unchecked((byte)(j * 37 + 19));
                initial.AsSpan(0xe4, 16).Clear(); initial[0x1bc] = 0;
                BinaryPrimitives.WriteUInt16LittleEndian(initial.AsSpan(cache, 2), unchecked((ushort)~bits));
                State state = new(initial); npc.Reads = 0;
                Recovered_Slot3AttributeCaller.Recovered_Run(state.Cache, state.Pairs, ref state.Count, npc, null);
                byte[] expected = (byte[])initial.Clone();
                BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(cache, 2), (ushort)bits);
                BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x1a8, 2), selector);
                BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x1aa, 2), (ushort)bits); expected[0x1bc] = 1;
                Assert(npc.Reads == 9 && state.Reconstruct().AsSpan().SequenceEqual(expected), "exhaustive WORD append and cache adjacency");
                // External count-only drain on the SAME actual state; all WORD patterns converge.
                state.Count = 0; expected[0x1bc] = 0; npc.Reads = 0;
                npc.Npc[0x181a] ^= 0xff; npc.Npc[0x1824] ^= 0xff;
                Recovered_Slot3AttributeCaller.Recovered_Run(state.Cache, state.Pairs, ref state.Count, npc, null);
                Assert(npc.Reads == 8 && state.Reconstruct().AsSpan().SequenceEqual(expected), "exhaustive WORD stable repeat after external drain");
                total++;
            }
        }
        return total;
    }

    private static string FindFixture(string name)
    {
        DirectoryInfo? cursor = new(AppContext.BaseDirectory);
        while (cursor is not null)
        {
            string file = Path.Combine(cursor.FullName, "docs", "gs-slot3-caller-core-20261013", "source", "oracle", name);
            if (File.Exists(file)) return file;
            cursor = cursor.Parent;
        }
        throw new FileNotFoundException("Required frozen fixture " + name);
    }

    private static byte[] ReadFrozenSourceGzip(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Required frozen source gzip fixture", path);
        byte[] stored = File.ReadAllBytes(path);
        if (stored.Length == 0) throw new InvalidDataException("Required frozen source gzip fixture must not be empty");
        if (stored.Length != 469487 || Hex(SHA256.HashData(stored)) != "7fb8d9ee105cbad56c3b8d7b53735b2c5a7f92fd095dbc1ccc592e5667d5b0d5")
            throw new InvalidDataException("Required frozen source gzip fixture compressed identity mismatch (corrupted or truncated)");
        byte[] decoded;
        try
        {
            using MemoryStream input = new(stored);
            using GZipStream gzip = new(input, CompressionMode.Decompress);
            using MemoryStream output = new();
            gzip.CopyTo(output);
            decoded = output.ToArray();
        }
        catch (InvalidDataException e) { throw new InvalidDataException("Required frozen source gzip fixture is corrupted or truncated", e); }
        if (decoded.Length != 30616497 || Hex(SHA256.HashData(decoded)) != "ef746833c1ba5c4bc948b625a85e969fc90352ea826dafb2f86da2bf71a5fa0e")
            throw new InvalidDataException("Required frozen source gzip fixture decoded identity mismatch");
        return decoded;
    }

    private static int Main()
    {
        string path = Environment.GetEnvironmentVariable("SLOT3_FIXTURE") ?? FindFixture("source_scenarios.json.gz");
        byte[] sourceBytes = ReadFrozenSourceGzip(path);
        JsonNode root = JsonNode.Parse(sourceBytes)!;
        JsonArray scenarios = root["scenarios"]!.AsArray(); Assert(scenarios.Count > 0, "frozen source fixtures must not be empty");
        Assert(scenarios.Count == 1713, "required frozen source scenario count 1713");
        JsonArray results = [];
        foreach (JsonNode? scenario in scenarios)
        {
            JsonNode s = scenario!; State state = new(Bytes(Str(s["input"]!, "initial_checker_hex")));
            results.Add(RunCase(s, state));
        }
        string linkedPath = Environment.GetEnvironmentVariable("SLOT3_LINKED_FIXTURE") ?? FindFixture("linked_scenarios.json");
        JsonArray linked = JsonNode.Parse(File.ReadAllText(linkedPath))!["scenarios"]!.AsArray();
        Assert(linked.Count > 0, "frozen linked fixtures must not be empty");
        Assert(linked.Count == 74, "required frozen linked scenario count 74"); JsonArray linkedResults = [];
        foreach (JsonNode? sequence in linked)
        {
            JsonNode seq = sequence!, first = seq["first"]!, second = seq["second"]!, between = seq["between_calls"]!;
            Assert(Str(between, "action") == "external_count_only_drain" && Str(between, "offset_hex") == "0x1bc" &&
                between["value"]!.GetValue<int>() == 0, "explicit external count-only drain");
            State state = new(Bytes(Str(first["input"]!, "initial_checker_hex")));
            JsonObject firstActual = RunCase(first, state);
            state.Count = 0; // Same actual storage. No second fixture cache/pairs are copied in.
            JsonObject secondActual = RunCase(second, state);
            linkedResults.Add(new JsonObject { ["id"] = Str(seq, "id"), ["result"] = "PASS", ["first"] = firstActual, ["second"] = secondActual });
        }
        int guards = NewGuardTests();
        int ilChecks = VerifyStaticManagedIl();
        int wordCases = ExhaustiveWords();
        JsonObject report = new() { ["result"] = "PASS", ["fixture_sha256"] = Hex(SHA256.HashData(sourceBytes)),
            ["fixture_storage_encoding"] = "gzip", ["fixture_storage_sha256"] = Hex(SHA256.HashData(File.ReadAllBytes(path))),
            ["linked_fixture_sha256"] = Hex(SHA256.HashData(File.ReadAllBytes(linkedPath))),
            ["source_scenarios"] = scenarios.Count, ["linked_two_call_scenarios"] = linked.Count, ["new_guard_cases"] = guards, ["assertions"] = checks,
            ["static_il_checks"] = ilChecks, ["exhaustive_word_cases"] = wordCases,
            ["actual_events"] = "Real NEW NPC/resolver port invocations mapped to native loads/getters; not native callbacks. No synthetic internal tags or Host identity claims.",
            ["scenarios"] = results, ["linked_scenarios"] = linkedResults };
        string? output = Environment.GetEnvironmentVariable("SLOT3_ACTUAL_RESULTS");
        if (output is not null) File.WriteAllText(output, report.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS: {scenarios.Count} frozen source scenarios, {linked.Count} two-call linked scenarios, {guards} NEW storage/null-boundary cases, {ilChecks} static IL checks, {wordCases} exhaustive WORD cases, {checks} assertions; no original GS execution.");
        return 0;
    }
}
