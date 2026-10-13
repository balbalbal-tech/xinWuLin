using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Aoi34Fanout;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;

internal static partial class Program
{
    private static string Hex(ReadOnlySpan<byte> b) => Convert.ToHexString(b).ToLowerInvariant();
    private static string Address(ulong n) => "0x" + n.ToString("x", CultureInfo.InvariantCulture);
    private static ulong Number(JsonElement e) => ulong.Parse(e.GetString()!.Replace("0x", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private sealed class FixtureFault(string message) : Exception(message) { }

    // TEST ONLY. Reads input raw nodes/pools, never expected traces or decoded recipient lists.
    private sealed class Recorder : IRecovered_CheckerRawMemory, IExternal_CheckerRoutingBoundaries
    {
        private readonly Dictionary<(int, ulong), ulong> memory = new();
        private readonly Dictionary<(int, ulong), Queue<ulong>> sequences = new();
        private readonly int senderReturn;
        public readonly byte[]? Packet;
        public readonly List<object> Events = new();
        public bool BufferIdentityVerified = true;
        public int BufferIdentityChecks;
        public Recorder(JsonElement fixture)
        {
            Require(!fixture.TryGetProperty("expected", out _), "expected data reached executable");
            JsonElement entry = fixture.GetProperty("entry");
            JsonElement packet = entry.GetProperty("packetHex");
            Packet = packet.ValueKind == JsonValueKind.Null ? null : Convert.FromHexString(packet.GetString()!);
            JsonElement m = fixture.GetProperty("memory");
            foreach (int width in new[] { 8, 32, 64 })
                if (m.TryGetProperty("read" + width, out JsonElement map))
                    foreach (JsonProperty p in map.EnumerateObject())
                        memory.Add((width, ulong.Parse(p.Name.Replace("0x", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture)), Number(p.Value));
            if (fixture.TryGetProperty("readSequences", out JsonElement tapes))
                foreach (JsonElement tape in tapes.EnumerateArray())
                    sequences.Add((tape.GetProperty("width").GetInt32(), Number(tape.GetProperty("address"))), new Queue<ulong>(tape.GetProperty("values").EnumerateArray().Select(Number)));
            senderReturn = fixture.TryGetProperty("senderReturn", out JsonElement result) ? result.GetInt32() : 0;
        }
        private ulong Read(ulong address, int width)
        {
            var key = (width, address);
            ulong value;
            if (sequences.TryGetValue(key, out Queue<ulong>? queue) && queue.Count != 0) value = queue.Dequeue();
            else if (!memory.TryGetValue(key, out value)) throw new FixtureFault($"unmapped Read{width}({Address(address)})");
            Require(width == 64 || value < (1UL << width), "value exceeds exact read width");
            Events.Add(new { kind = "Read" + width, address = Address(address), value = Address(value) });
            return value;
        }
        public byte Read8(ulong a) => checked((byte)Read(a, 8));
        public ushort Read16(ulong a) => throw new FixtureFault("unexpected Read16");
        public uint Read32(ulong a) => checked((uint)Read(a, 32));
        public ulong Read64(ulong a) => Read(a, 64);
        public int DirectSender130b20(ulong sender, int link, ReadOnlySpan<byte> packet, int length)
        {
            Require(Packet is not null, "send with absent packet");
            BufferIdentityChecks++;
            BufferIdentityVerified &= Unsafe.AreSame(ref MemoryMarshal.GetReference(packet), ref MemoryMarshal.GetArrayDataReference(Packet!));
            Require(BufferIdentityVerified, "sender received different backing buffer");
            Events.Add(new { kind = "Send", sender = Address(sender), link, packetIdentity = "packet0", length, packetHex = Hex(packet[..length]) });
            return senderReturn;
        }
        public void Aoi64844a(ulong command, ulong npc, Span<byte> packet, int length, int budget)
            => throw new FixtureFault("whole AOI callback must not be used by recovered fanout");
        public void Finish() => Require(sequences.Values.All(x => x.Count == 0), "unused input read sequence");
    }
    private static object Run(JsonElement fixture)
    {
        Recorder r = new(fixture); JsonElement e = fixture.GetProperty("entry");
        Recovered_Aoi34Fanout kernel = new(r, r, Number(e.GetProperty("declaredGlobalFunctionIdentity")));
        string outcome = "Return";
        try { kernel.Recovered_FanoutConstructedNpc64844a(Number(e.GetProperty("ignoredThis")), Number(e.GetProperty("sourceNpc")), r.Packet, e.GetProperty("length").GetInt32(), e.GetProperty("budget").GetInt32()); }
        catch (New_Aoi34DomainException ex)
        {
            outcome = ex.Code switch {
                "NEW_NON_NULL_MODIFIER34" => "UnsupportedModifier",
                "NEW_UNSUPPORTED_SOURCE_VIRTUAL_TARGET" => "InvalidObjectKind",
                "NEW_CONSTRUCTOR_OWNER_CHANGED" => "InvalidGlobalFunctionIdentity",
                "NEW_UNSUPPORTED_OPCODE" => "UnsupportedOpcode",
                "NEW_EMPTY_PRESENT_PACKET" => "EmptyPresentPacket",
                _ => throw new InvalidOperationException("unmapped explicit guard " + ex.Code, ex)
            };
        }
        r.Finish();
        return new { id = fixture.GetProperty("id").GetString(), termination = outcome, events = r.Events, packetHexAfter = r.Packet is null ? null : Hex(r.Packet), bufferIdentityVerified = r.BufferIdentityVerified, bufferIdentityChecks = r.BufferIdentityChecks };
    }
    private static void Identity(string path)
    {
        Type[] types = [typeof(Recovered_Aoi34Fanout), typeof(New_Aoi34RoutingAdapter), typeof(IRecovered_CheckerRawMemory), typeof(IExternal_CheckerRoutingBoundaries), typeof(Recovered_CheckerRoutingSource), typeof(Program)];
        var assemblies = types.Select(x => x.Assembly).Distinct().ToArray();
        Require(assemblies.Count(a => a.GetType(typeof(IRecovered_CheckerRawMemory).FullName!) is not null) == 1, "duplicate raw-memory type owner");
        Require(typeof(Recovered_Aoi34Fanout).Assembly != typeof(IRecovered_CheckerRawMemory).Assembly, "raw type copied into new candidate");
        Require(typeof(Recovered_Aoi34Fanout).Assembly.GetReferencedAssemblies().Any(a => a.Name == typeof(IExternal_CheckerRoutingBoundaries).Assembly.GetName().Name), "candidate lacks real routing reference");
        File.WriteAllText(path, JsonSerializer.Serialize(types.Select(t => new {
            type = t.FullName, assembly = t.Assembly.FullName, path = t.Assembly.Location,
            sha256 = Hex(SHA256.HashData(File.ReadAllBytes(t.Assembly.Location))),
            references = t.Assembly.GetReferencedAssemblies().Select(a => a.FullName).ToArray()
        }), new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length == 1 && args[0] == "--self-test") { SelfTests(); return 0; }
            if (args.Length == 2 && args[0] == "--identity") { Identity(args[1]); return 0; }
            Require(args.Length == 3, "usage: INPUTS.json actual.json expectedInputSha256");
            byte[] bytes = File.ReadAllBytes(args[0]); Require(Hex(SHA256.HashData(bytes)) == args[2], "frozen input hash mismatch");
            using JsonDocument input = JsonDocument.Parse(bytes);
            JsonElement cases = input.RootElement.ValueKind == JsonValueKind.Array ? input.RootElement : input.RootElement.GetProperty("cases");
            List<object> results = new(); HashSet<string> ids = new(StringComparer.Ordinal);
            foreach (JsonElement fixture in cases.EnumerateArray())
            { Require(ids.Add(fixture.GetProperty("id").GetString()!), "duplicate fixture id"); results.Add(Run(fixture)); }
            Require(results.Count > 0, "empty fixture input");
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { cases = results }) + "\n");
            Console.WriteLine($"Recorded {results.Count} independent source-input raw AOI cases; expected data was not passed to the executable.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
