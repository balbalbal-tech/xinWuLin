using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.PlayerCheckerTail;

internal static class Program
{
    private static string Hex(ReadOnlySpan<byte> b) => Convert.ToHexString(b).ToLowerInvariant();
    private static string Address(ulong x) => "0x" + x.ToString("x16", CultureInfo.InvariantCulture);
    private static ulong Number(JsonElement v) => ulong.Parse(v.GetString()!.Replace("0x", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    private sealed class FixtureFault(string code) : Exception(code) { }
    private sealed class Recorder : IRecovered_PlayerCheckerRawMemory, IExternal_PlayerCheckerCall
    {
        private readonly JsonElement input;
        private readonly ulong player;
        private readonly byte[] checker;
        private uint counter, link;
        private JsonElement visit, tape;
        private int boundary, tapeUsed, checkerCalls;
        private List<Dictionary<string, object?>> events = new();
        public Recorder(JsonElement input)
        {
            this.input = input; player = Number(input.GetProperty("playerAddress"));
            counter = input.GetProperty("initialCounter").GetUInt32(); link = input.GetProperty("initialLink").GetUInt32();
            checker = Convert.FromHexString(input.GetProperty("checkerBytesHex").GetString()!);
            Require(checker.Length == 448, "exact 448-byte input checker required");
        }
        private object State() => new { counter, link, checkerBytesHex = Hex(checker) };
        private Dictionary<string, object?> Begin(string kind, ulong address, uint? value = null)
        {
            var e = new Dictionary<string, object?> { ["event"] = kind, ["address"] = Address(address), ["boundaryIndex"] = boundary++ };
            if (kind != "checker-call") e["width"] = 4;
            if (value.HasValue) e["value"] = value.Value;
            events.Add(e);
            if (visit.TryGetProperty("faultAtBoundary", out var at) && at.GetInt32() == boundary - 1)
            {
                e["outcome"] = "threw"; e["error"] = "FIXTURE_BEFORE_EFFECT"; e["state"] = State();
                throw new FixtureFault("FIXTURE_BEFORE_EFFECT");
            }
            return e;
        }
        private void Finish(Dictionary<string, object?> e) { e["outcome"] = "returned"; e["state"] = State(); }
        private uint LiveRead(ulong address)
        {
            if (address == checked(player + 0x8731cUL)) return counter;
            if (address == checked(player + 0x2fcUL)) return link;
            ulong start = checked(player + 0x5cf0UL);
            if (address >= start && address - start <= 444) return BinaryPrimitives.ReadUInt32LittleEndian(checker.AsSpan(checked((int)(address - start))));
            throw new InvalidOperationException("NEW unmapped fixture read");
        }
        private void LiveWrite(ulong address, uint value)
        {
            if (address == checked(player + 0x8731cUL)) { counter = value; return; }
            if (address == checked(player + 0x2fcUL)) { link = value; return; }
            ulong start = checked(player + 0x5cf0UL);
            if (address >= start && address - start <= 444) { BinaryPrimitives.WriteUInt32LittleEndian(checker.AsSpan(checked((int)(address - start))), value); return; }
            throw new InvalidOperationException("NEW unmapped fixture write");
        }
        public uint Read32(ulong address)
        {
            var e = Begin("read32", address); uint value;
            if (address == checked(player + 0x8731cUL) && tape.ValueKind == JsonValueKind.Array && tapeUsed < tape.GetArrayLength()) value = tape[tapeUsed++].GetUInt32();
            else value = LiveRead(address);
            e["value"] = value; Finish(e); return value;
        }
        public void Write32(ulong address, uint value) { var e = Begin("write32", address, value); LiveWrite(address, value); Finish(e); }
        public void CallChecker52f74e(ulong checkerAddress)
        {
            var e = Begin("checker-call", checkerAddress); checkerCalls++;
            // Standalone instrumentation boundary records whatever address production
            // supplied. Real checker execution and strict address mapping are separate.
            if (visit.TryGetProperty("checkerEffect", out var effect))
            {
                if (effect.TryGetProperty("counter", out var c)) counter = c.GetUInt32();
                if (effect.TryGetProperty("link", out var l)) link = l.GetUInt32();
                if (effect.TryGetProperty("byteWrites", out var writes)) foreach (var w in writes.EnumerateArray()) checker[w.GetProperty("offset").GetInt32()] = w.GetProperty("value").GetByte();
                if (effect.TryGetProperty("throws", out var fail) && fail.GetBoolean())
                {
                    e["outcome"] = "threw"; e["error"] = "FIXTURE_CHECKER_AFTER_EFFECT"; e["state"] = State();
                    throw new FixtureFault("FIXTURE_CHECKER_AFTER_EFFECT");
                }
            }
            Finish(e);
        }
        public object Run()
        {
            var visits = new List<object>(); int i = 0;
            foreach (var v in input.GetProperty("visits").EnumerateArray())
            {
                visit = v; tape = visit.TryGetProperty("readTape", out var t) ? t : default;
                boundary = 0; tapeUsed = 0; checkerCalls = 0; events = new(); string? continuation = null, error = null;
                try { continuation = Continuation(Recovered_PlayerCheckerTail.RunAt4dc7a0(player, this, this)); }
                catch (FixtureFault ex) { error = ex.Message; }
                visits.Add(new { visitIndex = i++, events, continuation, error, checkerCalls, readTapeConsumed = tape.ValueKind == JsonValueKind.Array ? (int?)tapeUsed : null, after = State() });
            }
            return new { id = input.GetProperty("id").GetString(), category = input.GetProperty("category").GetString(), visits, after = State() };
        }
    }
    private static string Continuation(New_PlayerCheckerContinuation c) => c switch
    {
        New_PlayerCheckerContinuation.EnclosingEpilogue4dcea0 => "0x4dcea0",
        New_PlayerCheckerContinuation.AfterChecker4dc7f8 => "0x4dc7f8",
        _ => throw new InvalidOperationException("unknown NEW continuation")
    };
    private static void RejectExpected(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Object) foreach (var p in e.EnumerateObject()) { Require(!p.Name.Contains("expected", StringComparison.OrdinalIgnoreCase), "expected data prohibited"); RejectExpected(p.Value); }
        else if (e.ValueKind == JsonValueKind.Array) foreach (var v in e.EnumerateArray()) RejectExpected(v);
    }
    private sealed class GuardPort : IRecovered_PlayerCheckerRawMemory, IExternal_PlayerCheckerCall
    {
        public int Reads, Writes, Calls; public bool FailRead;
        public uint Read32(ulong a) { Reads++; if (FailRead) throw new FixtureFault("NEW_UNMAPPED_READ"); return 0; }
        public void Write32(ulong a, uint v) { Writes++; }
        public void CallChecker52f74e(ulong a) { Calls++; }
    }
    private static void Guards(string output)
    {
        var rows = new List<object>();
        void Probe(string id, Action action) { action(); rows.Add(new { id, status = "PASS", domain = "NEW_MANAGED_GUARD" }); }
        Probe("mandatory_memory", () => { var p = new GuardPort(); try { Recovered_PlayerCheckerTail.RunAt4dc7a0(1, null!, p); throw new Exception("missing guard"); } catch (ArgumentNullException e) { Require(e.ParamName == "memory" && p.Reads + p.Writes + p.Calls == 0, "memory guard prefix"); } });
        Probe("mandatory_checker_boundary", () => { var p = new GuardPort(); try { Recovered_PlayerCheckerTail.RunAt4dc7a0(1, p, null!); throw new Exception("missing guard"); } catch (ArgumentNullException e) { Require(e.ParamName == "checkerCall" && p.Reads + p.Writes + p.Calls == 0, "checker guard prefix"); } });
        Probe("checked_address_overflow", () => { var p = new GuardPort(); try { Recovered_PlayerCheckerTail.RunAt4dc7a0(ulong.MaxValue, p, p); throw new Exception("missing guard"); } catch (OverflowException) { Require(p.Reads + p.Writes + p.Calls == 0, "overflow must precede read"); } });
        Probe("provider_unmapped_read", () => { var p = new GuardPort { FailRead = true }; try { Recovered_PlayerCheckerTail.RunAt4dc7a0(1, p, p); throw new Exception("missing fault"); } catch (FixtureFault e) { Require(e.Message == "NEW_UNMAPPED_READ" && p.Reads == 1 && p.Writes + p.Calls == 0, "unmapped prefix"); } });
        Probe("no_invented_null_player_guard", () => { var p = new GuardPort(); Require(Recovered_PlayerCheckerTail.RunAt4dc7a0(0, p, p) == New_PlayerCheckerContinuation.AfterChecker4dc7f8 && p.Reads == 1 && p.Calls == 1, "opaque zero is provider domain"); });
        File.WriteAllText(output, JsonSerializer.Serialize(new { status = "PASS", cases = rows }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length == 2 && args[0] == "--guards") { Guards(args[1]); return 0; }
            Require(args.Length == 3, "usage INPUTS.json ACTUAL.json frozenInputSha256");
            byte[] raw = File.ReadAllBytes(args[0]); Require(Hex(SHA256.HashData(raw)) == args[2], "input hash mismatch");
            using var doc = JsonDocument.Parse(raw); var root = doc.RootElement; RejectExpected(root);
            Require(root.GetProperty("schema").GetString() == "player-checker-tail-v1", "wrong schema");
            var ids = new HashSet<string>(StringComparer.Ordinal); var cases = new List<object>();
            foreach (var c in root.GetProperty("cases").EnumerateArray()) { Require(ids.Add(c.GetProperty("id").GetString()!), "duplicate id"); cases.Add(new Recorder(c).Run()); }
            Require(cases.Count > 0, "empty inputs");
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { schema = "player-checker-tail-v1", cases }) + "\n");
            Console.WriteLine($"Recorded {cases.Count} actual input-only Player-tail cases."); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
