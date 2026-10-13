using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.Slot0AttributeCaller;
using Jianxia2.Server.GS.Slot9AttributeCaller;

internal static partial class Program
{
    private static string Hex(ReadOnlySpan<byte> b) => Convert.ToHexString(b).ToLowerInvariant();
    private static string Address(ulong x) => "0x" + x.ToString("x16", CultureInfo.InvariantCulture);
    private static ulong Number(JsonElement value) => ulong.Parse(value.GetString()!.Replace("0x", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static string Str(JsonElement e, string k) => e.GetProperty(k).GetString()!;
    private sealed class FixtureFault(string code) : Exception(code) { }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }

    // TEST ONLY. The recorder receives input bytes/tapes, never expected states,
    // expected events, helper results, owner answers or pre-encoded successful packets.
    private sealed class Recorder : IRecovered_CheckerRawMemory, IExternal_CheckerRoutingBoundaries
    {
        public readonly byte[] Checker;
        public readonly List<Dictionary<string, object?>> Events = new();
        private readonly Dictionary<ulong, byte> memory = new();
        private readonly Dictionary<int, JsonElement> scripts = new();
        private readonly HashSet<int> usedScripts = new();
        private readonly JsonElement boundaries;
        private int readCount;
        public Recorder(JsonElement input)
        {
            Require(!input.TryGetProperty("expected", out _), "Expected data must not reach the actual recorder");
            Checker = Convert.FromHexString(Str(input, "checker_hex"));
            Require(Checker.Length == 448, "complete checker input required");
            foreach (JsonElement segment in input.GetProperty("memory").EnumerateArray())
            {
                ulong start = Number(segment.GetProperty("address"));
                byte[] bytes = Convert.FromHexString(Str(segment, "hex"));
                for (int i = 0; i < bytes.Length; i++)
                    Require(memory.TryAdd(checked(start + (ulong)i), bytes[i]), "overlapping raw segments");
            }
            if (input.TryGetProperty("read_tape", out JsonElement tapes))
                foreach (JsonElement script in tapes.EnumerateArray())
                    Require(scripts.TryAdd(script.GetProperty("read_index").GetInt32(), script), "duplicate read tape index");
            boundaries = input.TryGetProperty("boundaries", out JsonElement b) ? b : default;
        }
        private bool Option(string key) => boundaries.ValueKind == JsonValueKind.Object && boundaries.TryGetProperty(key, out JsonElement value) && value.GetBoolean();
        private void PatchChecker(JsonElement patches)
        {
            foreach (JsonElement patch in patches.EnumerateArray())
            {
                int offset = patch.GetProperty("offset").GetInt32(); byte[] bytes = Convert.FromHexString(Str(patch, "hex"));
                Require(offset >= 0 && offset + bytes.Length <= Checker.Length, "patch outside checker");
                bytes.CopyTo(Checker, offset);
            }
        }
        private ulong Read(ulong address, int width)
        {
            int index = ++readCount;
            var ev = new Dictionary<string, object?> { ["event"] = "read", ["read_index"] = index,
                ["address"] = Address(address), ["width"] = width, ["checker_hex"] = Hex(Checker) };
            Events.Add(ev);
            bool hasScript = scripts.TryGetValue(index, out JsonElement script);
            if (hasScript)
            {
                usedScripts.Add(index);
                Require(Number(script.GetProperty("address")) == address && script.GetProperty("width").GetInt32() == width,
                    $"Input tape mismatch at actual raw read {index}: {Address(address)}/{width}");
                if (script.TryGetProperty("fault", out JsonElement fault))
                { ev["fault"] = fault.GetString(); throw new FixtureFault(fault.GetString()!); }
            }
            ulong value = 0;
            if (hasScript && script.TryGetProperty("value_hex", out JsonElement overrideValue)) value = Number(overrideValue);
            else for (int i = 0; i < width; i++)
            {
                if (!memory.TryGetValue(checked(address + (ulong)i), out byte raw))
                { ev["fault"] = "NEW_UNMAPPED_READ"; throw new FixtureFault("NEW_UNMAPPED_READ"); }
                value |= (ulong)raw << (8 * i);
            }
            Require(width == 8 || value < (1UL << (8 * width)), "raw value exceeds read width");
            ev["value_hex"] = value.ToString("x" + (width * 2).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
            if (hasScript && script.TryGetProperty("after_checker_patches", out JsonElement patches))
            { PatchChecker(patches); ev["checker_hex_after_injection"] = Hex(Checker); }
            return value;
        }
        public byte Read8(ulong a) => checked((byte)Read(a, 1));
        public ushort Read16(ulong a) => checked((ushort)Read(a, 2));
        public uint Read32(ulong a) => checked((uint)Read(a, 4));
        public ulong Read64(ulong a) => Read(a, 8);
        public int DirectSender130b20(ulong sender, int link, ReadOnlySpan<byte> packet, int length)
        {
            var ev = new Dictionary<string, object?> { ["event"] = "direct130b20", ["sender"] = Address(sender), ["link"] = link,
                ["packet_hex"] = Hex(packet), ["length"] = length, ["checker_hex"] = Hex(Checker) }; Events.Add(ev);
            Require(packet.Length == length, "direct boundary length mismatch");
            if (Option("direct_throw")) { ev["fault"] = "NEW_BOUNDARY_THROW"; throw new FixtureFault("NEW_BOUNDARY_THROW"); }
            int result = boundaries.ValueKind == JsonValueKind.Object && boundaries.TryGetProperty("direct_return", out JsonElement r) ? r.GetInt32() : 0;
            ev["return_int"] = result; return result;
        }
        public void Aoi64844a(ulong command, ulong npc, Span<byte> packet, int length, int budget)
        {
            var ev = new Dictionary<string, object?> { ["event"] = "aoi64844a", ["command"] = Address(command), ["npc"] = Address(npc),
                ["budget"] = budget, ["packet_hex"] = Hex(packet), ["length"] = length, ["checker_hex"] = Hex(Checker) }; Events.Add(ev);
            Require(packet.Length == length, "AOI boundary length mismatch");
            if (boundaries.ValueKind == JsonValueKind.Object && boundaries.TryGetProperty("aoi_packet_patches", out JsonElement patches))
            {
                foreach (JsonElement patch in patches.EnumerateArray())
                    Convert.FromHexString(Str(patch, "hex")).CopyTo(packet[patch.GetProperty("offset").GetInt32()..]);
                ev["packet_hex_after_boundary"] = Hex(packet);
            }
            if (Option("aoi_throw")) { ev["fault"] = "NEW_BOUNDARY_THROW"; throw new FixtureFault("NEW_BOUNDARY_THROW"); }
        }
        public void Excess(int count)
        {
            Events.Add(new() { ["event"] = "excess_pending", ["signed_count"] = count, ["checker_hex"] = Hex(Checker) });
            if (Option("diagnostic_throw")) throw new FixtureFault("NEW_BOUNDARY_THROW");
        }
        public void Finish() => Require(usedScripts.SetEquals(scripts.Keys), "unconsumed raw read tape");
    }

    private static object Run(JsonElement input)
    {
        string id = Str(input, "id"), operation = Str(input, "operation");
        Recorder recorder = new(input);
        Recovered_CheckerRoutingSource source = new(recorder, recorder);
        byte[] checker = recorder.Checker;
        ulong npcAddress = input.TryGetProperty("npc", out JsonElement n) ? Number(n) : 0;
        Recovered_CheckerNpc? npc = npcAddress == 0 ? null : new(npcAddress);
        object? result = null; string? error = null;
        try
        {
            switch (operation)
            {
                case "read_owner_link": result = source.Recovered_ReadCheckerOwnerLink(checker); break;
                case "resolve_npc": result = Address(source.Recovered_ResolveCheckerNpc(checker)?.Address ?? 0); break;
                case "whole_owner": result = Address(source.Recovered_ResolveOwner5ffb94(npcAddress)); break;
                case "outer_gate":
                    // Port-only coverage. Full source branch execution is additionally
                    // exercised below by the existing real drain, not this test glue.
                    if (source.Recovered_ReadCheckerOwnerLink(checker) < 0)
                        result = new { outcome = "NegativeLink", npc = (string?)null };
                    else
                    {
                        var resolved = source.Recovered_ResolveCheckerNpc(checker);
                        result = new { outcome = resolved is null ? "MissingNpc" : "Resolved", npc = resolved is null ? null : Address(resolved.Address) };
                    }
                    break;
                case "builder34":
                case "dispatch34":
                    int count = input.GetProperty("count").GetInt32();
                    CheckerDrainRoute route = Enum.Parse<CheckerDrainRoute>(Str(input, "route"));
                    if (operation == "builder34") source.Recovered_BuildAndRoute34(Number(input.GetProperty("command")), npc!, count, route, checker.AsSpan(0x1a8, 4 * count));
                    else source.Recovered_Dispatch34FromChecker(npc!, count, route, checker.AsSpan(0x1a8, 4 * count));
                    break;
                case "slot9": source.Recovered_RunSlot9(checker, npc); break;
                case "tick_empty8":
                case "tick_slot9":
                    int expectedSlot = operation == "tick_empty8" ? 8 : 9;
                    var drain = new Recovered_CheckerDrain<Recovered_CheckerNpc>(source.Recovered_ReadCheckerOwnerLink,
                        source.Recovered_ResolveCheckerNpc, (slot, resolved, view) => {
                            Require(slot == expectedSlot, "fixture attempted to replace an unimplemented slot with no-op");
                            if (slot == 9) source.Recovered_RunSlot9(view, resolved);
                            // 0x5317c6 real slot8 is empty; no ten-slot dispatcher is claimed.
                        }, source.Recovered_Dispatch34FromChecker, recorder.Excess);
                    result = drain.Recovered_RunOnce(checker).ToString();
                    break;
                default: throw new InvalidOperationException("unknown operation " + operation);
            }
        }
        catch (FixtureFault ex) { error = ex.Message; }
        recorder.Finish();
        return new { id, events = recorder.Events, @return = result, error, checker_hex = Hex(checker) };
    }

    private static void Identity(string output)
    {
        Type[] types = [typeof(Recovered_CheckerRoutingSource), typeof(IRecovered_CheckerRawMemory),
            typeof(Recovered_InplaceAttributeCallers), typeof(Recovered_CheckerDrain<>),
            typeof(Recovered_Slot0AttributeCaller), typeof(Recovered_Slot9AttributeCaller), typeof(Recovered_S2C34Encoder)];
        Require(typeof(IRecovered_CheckerRawMemory).Assembly == typeof(Recovered_InplaceAttributeCallers).Assembly, "raw interface has exactly its shared original type owner");
        Require(typeof(Recovered_CheckerRoutingSource).Assembly.GetType(typeof(IRecovered_CheckerRawMemory).FullName!) is null, "routing must not source-link duplicate raw interface");
        Require(typeof(Recovered_CheckerRoutingSource).Assembly.GetReferencedAssemblies().Any(a => a.Name == typeof(IRecovered_CheckerRawMemory).Assembly.GetName().Name), "routing must reference shared type owner");
        File.WriteAllText(output, JsonSerializer.Serialize(types.Select(t => new { type = t.FullName,
            assembly = t.Assembly.FullName, path = t.Assembly.Location, sha256 = Hex(SHA256.HashData(File.ReadAllBytes(t.Assembly.Location))),
            references = t.Assembly.GetReferencedAssemblies().Select(x => x.FullName).ToArray() }), new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length == 2 && args[0] == "--identity") { Identity(args[1]); return 0; }
            if (args.Length == 1 && args[0] == "--self-test") { SelfTests(); return 0; }
            Require(args.Length == 3, "usage: input.jsonl.gz output.jsonl.gz expectedInputSha256");
            byte[] packed = File.ReadAllBytes(args[0]);
            Require(Hex(SHA256.HashData(packed)) == args[2], "frozen input hash mismatch");
            using var gz = new GZipStream(new MemoryStream(packed, false), CompressionMode.Decompress);
            using var input = new StreamReader(gz);
            using var output = new StreamWriter(new GZipStream(File.Create(args[1]), CompressionLevel.SmallestSize));
            var ids = new HashSet<string>(StringComparer.Ordinal); int count = 0;
            string? line;
            while ((line = input.ReadLine()) is not null)
            {
                using JsonDocument doc = JsonDocument.Parse(line); JsonElement row = doc.RootElement;
                Require(ids.Add(Str(row, "id")), "duplicate input id");
                output.WriteLine(JsonSerializer.Serialize(Run(row))); count++;
            }
            Require(count > 0, "empty fixture must fail closed");
            Console.WriteLine($"Recorded {count} real routing cases; expected data was not provided to executable.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
