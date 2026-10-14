using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.CheckerComposition;
using Jianxia2.Server.GS.PlayerCheckerTail;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.IndexedAttributeHelpers;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;
using Jianxia2.Server.GS.Slot0AttributeCaller;
using Jianxia2.Server.GS.Slot7RelationCaller;
using Jianxia2.Server.GS.Slot9AttributeCaller;

internal static partial class Program
{
    private static string Hex(ReadOnlySpan<byte> b) => Convert.ToHexString(b).ToLowerInvariant();
    private static string Address(ulong x) => "0x" + x.ToString("x16", CultureInfo.InvariantCulture);
    private static ulong Number(JsonElement v) => ulong.Parse(v.GetString()!.Replace("0x", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static string Str(JsonElement e, string k) => e.GetProperty(k).GetString()!;
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private sealed class FixtureFault(string code) : Exception(code) { }

    // TEST ONLY: actual execution receives source memory, relation records and explicit
    // between-call edits. It cannot access expected traces/states/results/packets.
    private sealed class Recorder : IRecovered_CheckerRawMemory, IExternal_CheckerRoutingBoundaries, INew_Slot7Observer, IRecovered_PlayerCheckerRawMemory, IExternal_PlayerCheckerCall
    {
        private readonly Dictionary<string, byte[]> allocations = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Memory<byte>> checkers = new(StringComparer.Ordinal);
        private readonly Dictionary<string, New_RelationArena> arenas = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Recovered_CheckerComposition> compositions = new(StringComparer.Ordinal);
        private readonly Dictionary<ulong, byte> memory = new();
        private readonly Dictionary<ulong, Memory<byte>> playerCheckerMappings = new();
        private readonly Dictionary<int, JsonElement> scripts = new();
        private readonly HashSet<int> usedScripts = new();
        private readonly Dictionary<string, ulong> handles = new(StringComparer.Ordinal);
        private readonly Dictionary<ulong, string> names = new();
        private readonly Recovered_RecordStore records;
        private readonly Recovered_RelationState relation = new();
        private readonly JsonElement source;
        private readonly JsonElement input;
        private readonly JsonElement boundaries;
        private readonly bool observe;
        private int readCount;
        private string current;
        private List<Dictionary<string, object?>> events = new();
        public Recorder(JsonElement input)
        {
            Require(!input.TryGetProperty("expected", out _), "expected data prohibited in actual input");
            this.input = input; source = input.GetProperty("relation_state");
            observe = !input.TryGetProperty("observe_relation", out var obs) || obs.GetBoolean();
            var recs = new Dictionary<ulong, Recovered_RelationRecord>(); ulong handle = 1;
            foreach (var r in source.GetProperty("records").EnumerateObject())
            {
                handles.Add(r.Name, handle); names.Add(handle, r.Name);
                recs.Add(handle++, new(r.Value.GetProperty("key_field").GetUInt32(), r.Value.GetProperty("default_relation").GetUInt32()));
            }
            var nameIndex = source.GetProperty("name_index").EnumerateArray().Select(r =>
                (Convert.FromHexString(Str(r, "name")), r.GetProperty("index").GetInt32()));
            var pool = source.GetProperty("pool").EnumerateArray().Select(r => r.ValueKind == JsonValueKind.Null ? (ulong?)null : handles[r.GetString()!]).ToArray();
            records = new(nameIndex, source.GetProperty("pool_limit").GetInt32(), pool, recs);
            relation.ClockSigned64 = source.GetProperty("clock").GetInt64();
            foreach (var r in source.GetProperty("overrides").EnumerateArray())
                relation.Overrides.Add(r.GetProperty("key").GetUInt32(), new(r.GetProperty("value").GetUInt32(), r.GetProperty("expiry").GetInt64()));
            foreach (var r in input.GetProperty("arenas").EnumerateArray())
                arenas.Add(Str(r, "id"), new(Number(r.GetProperty("begin")), Number(r.GetProperty("generation")), Convert.FromHexString(Str(r, "hex"))));
            foreach (var r in input.GetProperty("checkers").EnumerateArray())
            {
                byte[] bytes = Convert.FromHexString(Str(r, "hex")); Require(bytes.Length == 448, "exact448 fixture");
                byte[] allocation = Enumerable.Repeat((byte)0xd3, 512).ToArray(); bytes.CopyTo(allocation, 32);
                string id = Str(r, "id"); allocations.Add(id, allocation); checkers.Add(id, allocation.AsMemory(32, 448));
            }
            current = checkers.Keys.First();
            foreach (var c in checkers.Values)
            {
                ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(c.Span[0x1a0..]);
                Require(playerCheckerMappings.TryAdd(checked(owner + 0x5cf0UL), c), "one physical checker mapping per Player");
            }
            foreach (var r in input.GetProperty("checkers").EnumerateArray())
            {
                string id = Str(r, "id");
                compositions.Add(id, new(checkers[id], Number(r.GetProperty("generation")), arenas[Str(r, "arena")], this, this, records, relation, Excess, this));
                Require(Hex(checkers[id].Span) == Str(r, "hex"), "constructor must not mutate checker");
                Require(compositions[id].CheckerBytes.Equals(checkers[id]), "constructor borrows same Memory448");
            }
            foreach (var segment in input.GetProperty("memory").EnumerateArray())
            {
                ulong start = Number(segment.GetProperty("address")); byte[] bytes = Convert.FromHexString(Str(segment, "hex"));
                for (int i = 0; i < bytes.Length; i++) Require(memory.TryAdd(checked(start + (ulong)i), bytes[i]), "overlapping raw segments");
            }
            if (input.TryGetProperty("read_tape", out var tapes)) foreach (var script in tapes.EnumerateArray())
                Require(scripts.TryAdd(script.GetProperty("read_index").GetInt32(), script), "duplicate read tape index");
            boundaries = input.TryGetProperty("boundaries", out var b) ? b : default;
        }
        // TEST ONLY: both raw interfaces share these live address mappings. Checker
        // addresses alias the actual borrowed Memory448, never a copied shadow.
        private bool TryReadLiveByte(ulong address, out byte value)
        {
            foreach (var pair in playerCheckerMappings)
                if (address >= pair.Key && address - pair.Key < 448) { value = pair.Value.Span[checked((int)(address - pair.Key))]; return true; }
            return memory.TryGetValue(address, out value);
        }
        private void WriteLiveByte(ulong address, byte value)
        {
            foreach (var pair in playerCheckerMappings)
                if (address >= pair.Key && address - pair.Key < 448) { pair.Value.Span[checked((int)(address - pair.Key))] = value; return; }
            Require(memory.ContainsKey(address), "NEW unmapped tail write"); memory[address] = value;
        }
        private uint ReadLive32(ulong address)
        {
            uint v = 0;
            for (int i = 0; i < 4; i++) { Require(TryReadLiveByte(checked(address + (ulong)i), out byte b), "NEW unmapped tail read"); v |= (uint)b << (8 * i); }
            return v;
        }
        private ulong tailPlayer;
        private uint shadowLink;
        private int tailBoundary, tailCalls;
        private string? tailCheckerReturn;
        private List<Dictionary<string, object?>> tailEvents = new();
        private object TailState() => new { counter = ReadLive32(checked(tailPlayer + 0x8731cUL)), link = ReadLive32(checked(tailPlayer + 0x2fcUL)), checkerBytesHex = Hex(checkers[current].Span) };
        private Dictionary<string, object?> TailBegin(string kind, ulong address, uint? value = null)
        {
            var e = new Dictionary<string, object?> { ["event"] = kind, ["address"] = Address(address), ["boundaryIndex"] = tailBoundary++ };
            if (kind != "checker-call") e["width"] = 4;
            if (value.HasValue) e["value"] = value.Value;
            tailEvents.Add(e); return e;
        }
        private void TailFinish(Dictionary<string, object?> e) { e["outcome"] = "returned"; e["state"] = TailState(); }
        uint IRecovered_PlayerCheckerRawMemory.Read32(ulong address)
        {
            var e = TailBegin("read32", address); uint value = ReadLive32(address); e["value"] = value; TailFinish(e); return value;
        }
        void IRecovered_PlayerCheckerRawMemory.Write32(ulong address, uint value)
        {
            var e = TailBegin("write32", address, value);
            for (int i = 0; i < 4; i++) Require(TryReadLiveByte(checked(address + (ulong)i), out _), "NEW unmapped tail write");
            for (int i = 0; i < 4; i++) WriteLiveByte(checked(address + (ulong)i), unchecked((byte)(value >> (8 * i))));
            TailFinish(e);
        }
        void IExternal_PlayerCheckerCall.CallChecker52f74e(ulong checkerAddress)
        {
            var e = TailBegin("checker-call", checkerAddress);
            Require(checkerAddress == checked(tailPlayer + 0x5cf0UL), "exact reached checker address");
            Require(playerCheckerMappings.TryGetValue(checkerAddress, out var mapped) && mapped.Equals(checkers[current]) && mapped.Equals(compositions[current].CheckerBytes), "actual same Memory448 checker mapping");
            tailCalls++;
            tailCheckerReturn = compositions[current].RunOnce().ToString();
            TailFinish(e);
        }
        public object RunTail(JsonElement wrapper)
        {
            tailPlayer = Number(wrapper.GetProperty("playerAddress"));
            shadowLink = ReadLive32(checked(tailPlayer + 0x2fcUL));
            Require(ReadLive32(checked(tailPlayer + 0x8731cUL)) == wrapper.GetProperty("initialCounter").GetUInt32(), "counter initialized exactly once in raw fixture");
            var visits = new List<object>(); int count = wrapper.GetProperty("visitCount").GetInt32(); Require(count > 0, "positive visit count");
            for (int i = 0; i < count; i++)
            {
                tailBoundary = 0; tailCalls = 0; tailCheckerReturn = null; tailEvents = new(); events = new();
                var disposition = Recovered_PlayerCheckerTail.RunAt4dc7a0(tailPlayer, this, this);
                string continuation = disposition switch { New_PlayerCheckerContinuation.EnclosingEpilogue4dcea0 => "0x4dcea0", New_PlayerCheckerContinuation.AfterChecker4dc7f8 => "0x4dc7f8", _ => throw new InvalidOperationException("unknown tail continuation") };
                foreach (var allocation in allocations.Values) Require(allocation.AsSpan(0, 32).ToArray().All(x => x == 0xd3) && allocation.AsSpan(480, 32).ToArray().All(x => x == 0xd3), "checker allocation guard changed");
                visits.Add(new { visitIndex = i, tailEvents, tailContinuation = continuation, counterAfter = ReadLive32(checked(tailPlayer + 0x8731cUL)), linkAfter = ReadLive32(checked(tailPlayer + 0x2fcUL)), checkerCalls = tailCalls, checkerReturn = tailCheckerReturn, checkerEvents = events, after = State() });
            }
            Require(usedScripts.SetEquals(scripts.Keys), "unconsumed old checker tape");
            return new { id = Str(wrapper, "id"), visits, after = State() };
        }
        private object State()
        {
            // Descriptor spelling is retained, while every snapshot verifies the
            // actual canonical name map instead of merely echoing input metadata.
            var expectedNames = source.GetProperty("name_index").EnumerateArray().ToDictionary(r => {
                byte[] raw=Convert.FromHexString(Str(r,"name")); int nul=Array.IndexOf(raw,(byte)0);
                Require(nul>=0,"name input requires NUL"); return Convert.ToHexString(raw.AsSpan(0,nul));
            }, r => r.GetProperty("index").GetInt32(), StringComparer.Ordinal);
            Require(records.NameIndex.Count==expectedNames.Count && records.NameIndex.All(r => expectedNames.TryGetValue(r.Key,out int index)&&index==r.Value),"actual canonical NameIndex differs from descriptor");
            return new {
            checkers = checkers.ToDictionary(x => x.Key, x => Hex(x.Value.Span)),
            arenas = arenas.ToDictionary(x => x.Key, x => Hex(x.Value.Bytes.Span)),
            relation_state = new {
                name_index = source.GetProperty("name_index").Clone(), pool_limit = records.PoolLimitSigned32,
                pool = records.Pool.Select(p => p.HasValue ? names[p.Value] : null).ToArray(),
                records = records.Records.ToDictionary(r => names[r.Key], r => new { key_field = r.Value.KeyField0c, default_relation = r.Value.DefaultRelation78 }),
                overrides = relation.Overrides.Select(r => new { key = r.Key, value = r.Value.Value08, expiry = r.Value.Expiry10 }).ToArray(), clock = relation.ClockSigned64
            }
            };
        }
        private bool Option(string key) => boundaries.ValueKind == JsonValueKind.Object && boundaries.TryGetProperty(key, out var v) && v.GetBoolean();
        private void PatchChecker(JsonElement patches)
        {
            foreach (var p in patches.EnumerateArray())
            {
                int off = p.GetProperty("offset").GetInt32(); byte[] bytes = Convert.FromHexString(Str(p, "hex"));
                Require(off >= 0 && off + bytes.Length <= 448, "checker patch range"); bytes.CopyTo(checkers[current].Span[off..]);
            }
        }
        private ulong Read(ulong address, int width)
        {
            int index = ++readCount;
            var ev = new Dictionary<string, object?> { ["event"]="read", ["read_index"]=index, ["address"]=Address(address), ["width"]=width, ["state"]=State() };
            events.Add(ev);
            bool has = scripts.TryGetValue(index, out var script);
            if (has)
            {
                usedScripts.Add(index);
                Require(Number(script.GetProperty("address")) == address && script.GetProperty("width").GetInt32() == width, $"tape actual address mismatch at {index}");
                if (script.TryGetProperty("fault", out var fault)) { ev["fault"]=fault.GetString(); throw new FixtureFault(fault.GetString()!); }
            }
            ulong value = 0;
            if (has && script.TryGetProperty("value_hex", out var v)) value = Number(v);
            else for (int i = 0; i < width; i++)
            {
                if (!TryReadLiveByte(checked(address + (ulong)i), out byte raw)) { ev["fault"]="NEW_UNMAPPED_READ"; throw new FixtureFault("NEW_UNMAPPED_READ"); }
                value |= (ulong)raw << (8 * i);
            }
            Require(width == 8 || value < (1UL << (width * 8)), "raw width overflow");
            if (width == 4 && address == checked(tailPlayer + 0x2fcUL)) value = shadowLink; // MUTANT detached stale link read
            ev["value_hex"]=value.ToString("x"+(width*2), CultureInfo.InvariantCulture);
            if (has && script.TryGetProperty("after_checker_patches", out var patches)) { PatchChecker(patches); ev["checker_hex_after_injection"]=Hex(checkers[current].Span); }
            return value;
        }
        public byte Read8(ulong a) => checked((byte)Read(a,1));
        public ushort Read16(ulong a) => checked((ushort)Read(a,2));
        public uint Read32(ulong a) => checked((uint)Read(a,4));
        public ulong Read64(ulong a) => Read(a,8);
        public void Observe(string operation, params object?[] values)
        {
            if (!observe) return;
            object?[] row = new object?[values.Length+1]; row[0] = operation;
            for (int i=0;i<values.Length;i++)
            {
                bool identity = operation=="evaluate" && i<2 || operation=="read_pool_item" && i==1 || (operation=="read_record_key" || operation=="read_record_default") && i==0;
                row[i+1] = identity && values[i] is ulong h ? names[h] : values[i];
            }
            events.Add(new() { ["event"]="relation_observe", ["values"]=row, ["state"]=State() });
        }
        public int DirectSender130b20(ulong sender, int link, ReadOnlySpan<byte> packet, int length)
        {
            var ev = new Dictionary<string,object?> { ["event"]="direct130b20", ["sender"]=Address(sender), ["link"]=link, ["packet_hex"]=Hex(packet), ["length"]=length, ["state"]=State() }; events.Add(ev);
            Require(packet.Length==length,"direct length mismatch");
            if (Option("direct_throw")) { ev["fault"]="NEW_BOUNDARY_THROW"; throw new FixtureFault("NEW_BOUNDARY_THROW"); }
            int result = boundaries.ValueKind==JsonValueKind.Object && boundaries.TryGetProperty("direct_return", out var r) ? r.GetInt32() : 0;
            ev["return_int"] = result; return result;
        }
        public void Aoi64844a(ulong command, ulong npc, Span<byte> packet, int length, int budget)
        {
            var ev = new Dictionary<string,object?> { ["event"]="aoi64844a", ["command"]=Address(command), ["npc"]=Address(npc), ["budget"]=budget, ["packet_hex"]=Hex(packet), ["length"]=length, ["state"]=State() }; events.Add(ev);
            Require(packet.Length==length,"AOI length mismatch");
            if (boundaries.ValueKind==JsonValueKind.Object && boundaries.TryGetProperty("aoi_packet_patches",out var patches))
            {
                foreach (var p in patches.EnumerateArray()) Convert.FromHexString(Str(p,"hex")).CopyTo(packet[p.GetProperty("offset").GetInt32()..]);
                ev["packet_hex_after_boundary"] = Hex(packet);
            }
            if (Option("aoi_throw")) { ev["fault"]="NEW_BOUNDARY_THROW"; throw new FixtureFault("NEW_BOUNDARY_THROW"); }
        }
        private void Excess(int count)
        {
            var ev = new Dictionary<string,object?> { ["event"]="excess_pending", ["signed_count"]=count, ["state"]=State() }; events.Add(ev);
            if (Option("diagnostic_throw")) { ev["fault"]="NEW_BOUNDARY_THROW"; throw new FixtureFault("NEW_BOUNDARY_THROW"); }
        }
        private object? Operation(JsonElement op)
        {
            if (op.TryGetProperty("checker", out var c)) current=c.GetString()!;
            var composition=compositions[current]; var checker=checkers[current].Span;
            switch (Str(op,"kind"))
            {
                case "tick": return composition.RunOnce().ToString();
                case "full_reset": composition.FullReset(Number(op.GetProperty("owner"))); break;
                case "partial_reset": composition.Notify0e(); break;
                case "indexed_helper": return Recovered_IndexedAttributeHelpers.Recovered_Append5330c8DefaultGlobals(0x72+op.GetProperty("index").GetInt32(),checked((uint)Number(op.GetProperty("value"))),checker);
                case "scalar_helper":
                    Require(Str(op,"helper")=="531ff6","unsupported fixture helper");
                    return Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(op.GetProperty("selector").GetInt32(),checked((uint)Number(op.GetProperty("value"))),checker);
                case "set_active": BinaryPrimitives.WriteUInt64LittleEndian(checker[0x158..],composition.RelationBinding.Arena.BeginToken+checked((ulong)op.GetProperty("count").GetInt32()*132)); break;
                case "checker_patch": PatchChecker(op.GetProperty("patches")); break;
                case "memory_patch": foreach (var p in op.GetProperty("patches").EnumerateArray()) { ulong a=Number(p.GetProperty("address")); byte[] b=Convert.FromHexString(Str(p,"hex")); for(int i=0;i<b.Length;i++) memory[checked(a+(ulong)i)]=b[i]; } break;
                case "set_clock": relation.ClockSigned64=op.GetProperty("value").GetInt64(); break;
                case "set_default": records.Records[handles[Str(op,"record")]].DefaultRelation78=op.GetProperty("value").GetUInt32(); break;
                default: throw new InvalidOperationException("unknown operation");
            }
            return null;
        }
        public object Run()
        {
            var steps=new List<object>(); int index=0;
            foreach (var op in input.GetProperty("operations").EnumerateArray())
            {
                events=new(); object? result=null; string? error=null;
                try { result=Operation(op); }
                catch (FixtureFault ex) { error=ex.Message; }
                catch (InvalidOperationException ex) when (ex.Message.StartsWith("NEW:") && (ex.Message.Contains("null source object") || ex.Message.Contains("null owner"))) { error="NEW_NULL_OWNER_DEREFERENCE"; }
                foreach(var a in allocations.Values) Require(a.AsSpan(0,32).ToArray().All(x=>x==0xd3)&&a.AsSpan(480,32).ToArray().All(x=>x==0xd3),"checker allocation guard changed");
                steps.Add(new { index=index++, kind=Str(op,"kind"), checker=current, @return=result, error, events, after=State() });
            }
            Require(usedScripts.SetEquals(scripts.Keys),"unconsumed tape");
            return new { id=Str(input,"id"), steps, after=State() };
        }
    }

    private static void Identity(string output)
    {
        Type[] types=[typeof(Recovered_PlayerCheckerTail),typeof(IRecovered_PlayerCheckerRawMemory),typeof(IExternal_PlayerCheckerCall),typeof(Recovered_CheckerComposition),typeof(Recovered_CheckerRoutingSource),typeof(Recovered_CheckerDrain<>),typeof(IRecovered_CheckerRawMemory),typeof(Recovered_InplaceAttributeCallers),typeof(Recovered_Slot0AttributeCaller),typeof(Recovered_Slot9AttributeCaller),typeof(Recovered_BoundSlot7RelationCaller),typeof(New_CheckerRelationBinding),typeof(Recovered_Slot7RelationCaller),typeof(Recovered_CheckerDataReset),typeof(Recovered_ThreePairAttributeHelper),typeof(Recovered_ScalarPairAttributeHelpers),typeof(Recovered_S2C34Encoder),typeof(Recovered_IndexedAttributeHelpers)];
        Require(typeof(IRecovered_CheckerRawMemory).Assembly==typeof(Recovered_InplaceAttributeCallers).Assembly,"raw interface single owner");
        Require(typeof(Recovered_BoundSlot7RelationCaller).Assembly==typeof(Recovered_Slot7RelationCaller).Assembly && typeof(Recovered_CheckerDataReset).Assembly==typeof(New_CheckerRelationBinding).Assembly,"binding owns reused slot7 and reset exactly once");
        foreach(var asm in types.Select(x=>x.Assembly).Distinct()) foreach(var t in types) if(t.Assembly!=asm) Require(asm.GetType(t.FullName!) is null,"duplicate full type owner");
        File.WriteAllText(output,JsonSerializer.Serialize(types.Select(t=>new { type=t.FullName,assembly=t.Assembly.FullName,path=t.Assembly.Location,sha256=Hex(SHA256.HashData(File.ReadAllBytes(t.Assembly.Location))),references=t.Assembly.GetReferencedAssemblies().Select(x=>x.FullName).ToArray() }),new JsonSerializerOptions { WriteIndented=true })+"\n");
    }
    private static int Main(string[] args)
    {
        try
        {
            if(args.Length==2&&args[0]=="--identity") { Identity(args[1]); return 0; }
            Require(args.Length == 3, "usage COMPOSITION_INPUTS.json ACTUAL.json frozenInputSha256");
            byte[] packed = File.ReadAllBytes(args[0]); Require(Hex(SHA256.HashData(packed)) == args[2], "frozen input hash mismatch");
            using var document = JsonDocument.Parse(packed); var root = document.RootElement;
            Require(Str(root, "schema") == "player-checker-tail-composition-v1", "composition wrapper schema");
            var ids = new HashSet<string>(StringComparer.Ordinal); var cases = new List<object>();
            foreach (var wrapper in root.GetProperty("cases").EnumerateArray())
            {
                Require(ids.Add(Str(wrapper, "id")) && !wrapper.TryGetProperty("expected", out _), "duplicate id or expected data");
                cases.Add(new Recorder(wrapper.GetProperty("baseFixture")).RunTail(wrapper));
            }
            Require(cases.Count > 0, "empty fixture fails closed");
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { schema = "player-checker-tail-composition-v1", cases }) + "\n");
            Console.WriteLine($"Recorded {cases.Count} real Player-tail compositions from inputs only."); return 0;
        }
        catch(Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
