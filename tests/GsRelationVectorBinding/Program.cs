using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

internal static class Program
{
    private static int assertions;
    private static void Require(bool value, string context)
    { assertions++; if (!value) throw new InvalidOperationException(context); }
    private static string Hex(ReadOnlySpan<byte> value) => Convert.ToHexString(value).ToLowerInvariant();
    private static uint Raw32(JsonNode value) => unchecked((uint)value.GetValue<long>());
    private static long Signed64(JsonNode value) => unchecked((long)value.GetValue<ulong>());
    private static byte[] Terminated(string hex)
    { byte[] b = Convert.FromHexString(hex); return b.Contains((byte)0) ? b : b.Concat(new byte[] { 0 }).ToArray(); }
    private static readonly JsonSerializerOptions Compact = new(JsonSerializerOptions.Default) { WriteIndented = false };

    private sealed class Observer(Dictionary<ulong, string> names) : INew_Slot7Observer
    {
        public JsonArray Events { get; } = [];
        public void Observe(string operation, params object?[] values)
        {
            JsonArray row = new() { operation };
            for (int i = 0; i < values.Length; i++)
            {
                bool identity = operation == "evaluate" && i < 2 || operation == "read_pool_item" && i == 1 ||
                    (operation == "read_record_key" || operation == "read_record_default") && i == 0;
                row.Add(identity && values[i] is ulong handle ? JsonValue.Create(names[handle]) : JsonSerializer.SerializeToNode(values[i]));
            }
            Events.Add(row);
        }
    }

    private sealed class Checker
    {
        private readonly byte[] allocation;
        public readonly New_RelationArena Arena;
        public readonly New_CheckerRelationBinding Binding;
        public Checker(JsonNode row)
        {
            byte[] header = Convert.FromHexString(row["checker_hex"]!.GetValue<string>());
            Require(header.Length == 448, "fixture checker is exact448");
            allocation = Enumerable.Repeat((byte)0xd3, 512).ToArray(); header.CopyTo(allocation, 32);
            ulong generation = row["generation"]!.GetValue<ulong>();
            Arena = new(row["begin_token"]!.GetValue<ulong>(), generation, Convert.FromHexString(row["arena_hex"]!.GetValue<string>()));
            Binding = new(allocation.AsMemory(32, 448), generation, Arena);
        }
        public JsonObject Snapshot() => new() { ["checker_hex"] = Hex(Binding.CheckerBytes.Span), ["arena_hex"] = Hex(Arena.Bytes.Span) };
        public void VerifyGuards()
            => Require(allocation.AsSpan(0, 32).ToArray().All(x => x == 0xd3) && allocation.AsSpan(480, 32).ToArray().All(x => x == 0xd3),
                "no mutation outside exact448 checker view");
    }

    private sealed class Fixture : IExternal_BoundSlot7Route
    {
        private readonly Dictionary<ulong, Recovered_RelationOwner> owners = new();
        private readonly Dictionary<string, Checker> checkers = new(StringComparer.Ordinal);
        private readonly Dictionary<string, ulong> namedHandles = new(StringComparer.Ordinal);
        private readonly Dictionary<ulong, string> handleNames = new();
        private readonly New_BoundSlot7Route actualRoute;
        private readonly Recovered_RecordStore store;
        private readonly Recovered_RelationState relation = new();
        private readonly bool senderPresent;
        private readonly int sendReturn;
        private Checker current = null!;
        private JsonArray packets = [], routeReads = [], senderSnapshots = [];

        public Fixture(JsonNode scenario)
        {
            JsonNode source = scenario["source_state"]!;
            var records = new Dictionary<ulong, Recovered_RelationRecord>(); ulong handle = 1;
            foreach (var row in source["records"]!.AsObject())
            {
                namedHandles[row.Key] = handle; handleNames[handle] = row.Key;
                records[handle++] = new(Raw32(row.Value!["key_field"]!), Raw32(row.Value["default_relation"]!));
            }
            var names = source["name_index"]!.AsArray().Select(x =>
                (Terminated(x!["name"]!.GetValue<string>()), unchecked((int)Raw32(x["index"]!))));
            ulong?[] pool = source["pool"]!.AsArray().Select(x => x is null ? (ulong?)null : namedHandles[x.GetValue<string>()]).ToArray();
            store = new(names, unchecked((int)Raw32(source["pool_limit"]!)), pool, records);
            relation.ClockSigned64 = Signed64(source["clock"]!);
            foreach (JsonNode? row in source["overrides"]!.AsArray())
                relation.Overrides.Add(Raw32(row!["key"]!), new(Raw32(row["value"]!), Signed64(row["expiry"]!)));
            foreach (JsonNode? row in scenario["owners"]!.AsArray())
                owners.Add(row!["token"]!.GetValue<ulong>(), new(unchecked((int)Raw32(row["link"]!))));
            foreach (JsonNode? row in scenario["checkers"]!.AsArray())
                checkers.Add(row!["id"]!.GetValue<string>(), new(row));
            senderPresent = scenario["sender_present"]!.GetValue<bool>(); sendReturn = scenario["send_return"]!.GetValue<int>();
            actualRoute = new(owners, () => senderPresent ? Send : null);
        }
        public int ReadOwnerLink2fc(ulong ownerToken)
        {
            int link = actualRoute.ReadOwnerLink2fc(ownerToken); routeReads.Add(new JsonArray("link", ownerToken, link)); return link;
        }
        public Recovered_Slot7Sender? ReadSender130b20()
        {
            Recovered_Slot7Sender? sender = actualRoute.ReadSender130b20(); routeReads.Add(new JsonArray("sender", sender is not null)); return sender;
        }
        private JsonArray Overrides() => new(relation.Overrides.Select(x => (JsonNode)new JsonObject
            { ["key"] = x.Key, ["value"] = x.Value.Value08, ["expiry"] = unchecked((ulong)x.Value.Expiry10) }).ToArray());
        private int Send(int link, ReadOnlySpan<byte> packet)
        {
            packets.Add(new JsonObject { ["link"] = link, ["length"] = packet.Length, ["packet_hex"] = Hex(packet) });
            var snapshot = current.Snapshot(); snapshot["overrides"] = Overrides(); snapshot["packet_hex"] = Hex(packet); snapshot["link"] = link;
            senderSnapshots.Add(snapshot); return sendReturn;
        }
        public JsonObject Run(JsonNode operation)
        {
            string id = operation["checker"]!.GetValue<string>(); current = checkers[id];
            string kind = operation["kind"]!.GetValue<string>();
            packets = []; routeReads = []; senderSnapshots = []; var observer = new Observer(handleNames);
            switch (kind)
            {
                case "slot7":
                    Recovered_BoundSlot7RelationCaller.CheckSlot7(current.Binding, store, relation, this, observer); break;
                case "full_reset":
                    Recovered_CheckerDataReset.Recovered_ResetDataState(current.Binding.CheckerBytes.Span, operation["owner_token"]!.GetValue<ulong>()); break;
                case "partial_reset":
                    Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(current.Binding.CheckerBytes.Span); break;
                case "set_active":
                    int count = operation["count"]!.GetValue<int>();
                    Require(count >= 0 && count <= current.Arena.CapacityCount, "fixture active prefix in capacity");
                    BinaryPrimitives.WriteUInt64LittleEndian(current.Binding.CheckerBytes.Span[0x158..], current.Arena.BeginToken + (ulong)count * 132); break;
                case "set_owner":
                    BinaryPrimitives.WriteUInt64LittleEndian(current.Binding.CheckerBytes.Span[0x1a0..], operation["owner_token"]!.GetValue<ulong>()); break;
                case "set_link":
                    owners[operation["token"]!.GetValue<ulong>()].Link2fc = unchecked((int)Raw32(operation["link"]!)); break;
                case "set_default":
                    store.Records[namedHandles[operation["record"]!.GetValue<string>()]].DefaultRelation78 = Raw32(operation["value"]!); break;
                default: throw new InvalidOperationException("Unknown fixture operation " + kind);
            }
            JsonObject checkerSnapshots = [];
            foreach (var checker in checkers)
            { checker.Value.VerifyGuards(); checkerSnapshots[checker.Key] = checker.Value.Snapshot(); }
            return new() { ["kind"] = kind, ["checker"] = id, ["trace"] = observer.Events, ["packets"] = packets,
                ["route_reads"] = routeReads, ["sender_snapshots"] = senderSnapshots, ["checkers"] = checkerSnapshots, ["overrides"] = Overrides() };
        }
    }

    public static void Main()
    {
        string source = Environment.GetEnvironmentVariable("BINDING_ORACLE_DIRECTORY") ?? throw new InvalidOperationException("BINDING_ORACLE_DIRECTORY required");
        string output = Environment.GetEnvironmentVariable("BINDING_ACTUAL_RESULTS") ?? throw new InvalidOperationException("BINDING_ACTUAL_RESULTS required");
        string casesPath = Path.Combine(source, "binding_cases.json"), expectedPath = Path.Combine(source, "binding_expected.json");
        Require(Hex(SHA256.HashData(File.ReadAllBytes(casesPath))) == "9e8249f5fa69bf4f5853b629c253aec1e49d531483542710d0dd1620a5fa6f36", "independent frozen binding_cases.json identity");
        Require(Hex(SHA256.HashData(File.ReadAllBytes(expectedPath))) == "d98763a5c8aab408b46a5631a68ba066507f721696d42567e4c18d8c7a15e7f0", "independent frozen binding_expected.json identity");
        JsonArray cases = JsonNode.Parse(File.ReadAllText(casesPath))!.AsArray();
        var expected = JsonNode.Parse(File.ReadAllText(expectedPath))!.AsArray().ToDictionary(x => x!["id"]!.GetValue<string>(), x => x!);
        JsonArray actual = []; int steps = 0, packetCount = 0;
        Require(cases.Count == 234 && expected.Count == 234, "frozen cases count");
        foreach (JsonNode? scenario in cases)
        {
            string id = scenario!["id"]!.GetValue<string>(); var fixture = new Fixture(scenario); JsonArray actualSteps = [];
            foreach (JsonNode? operation in scenario["operations"]!.AsArray())
            {
                JsonObject step = fixture.Run(operation!); packetCount += step["packets"]!.AsArray().Count;
                JsonNode expectedStep = expected[id]["steps"]![actualSteps.Count]!;
                // Compare every independently frozen field, including genuine route calls,
                // full-state snapshots at each actual send and all 448 bytes after reset.
                Require(JsonNode.DeepEquals(expectedStep, step), "source oracle mismatch: " + id + " operation " + actualSteps.Count + "\nexpected=" + expectedStep.ToJsonString(Compact) + "\nactual=" + step.ToJsonString(Compact));
                actualSteps.Add(step); steps++;
            }
            actual.Add(new JsonObject { ["id"] = id, ["steps"] = actualSteps });
        }
        Require(steps == 458 && packetCount == 242, "frozen operations/packet count");
        JsonArray probes = BindingProbes.Run(Require);
        JsonObject composition = CompositionProbe.Run(Require, cases[0]!);
        string compositionPath = Path.Combine(source, "composition_expected.json");
        Require(Hex(SHA256.HashData(File.ReadAllBytes(compositionPath))) == "297253253b7eea6d24cb875285e2c16bb6e79f73ba51d2e5fa7b16ff91d0dc24", "independent frozen composition_expected.json identity");
        Require(JsonNode.DeepEquals(JsonNode.Parse(File.ReadAllText(compositionPath)), composition), "independent real-drain/bound-slot7/encoder composition oracle");
        JsonObject result = new() { ["status"] = "PASS", ["cases"] = actual, ["case_count"] = cases.Count,
            ["operation_count"] = steps, ["packet_count"] = packetCount, ["probes"] = probes, ["composition"] = composition, ["assertions"] = assertions };
        Directory.CreateDirectory(Path.GetDirectoryName(output)!); File.WriteAllText(output, result.ToJsonString(Compact) + "\n");
        Console.WriteLine($"PASS relation binding: {cases.Count} cases / {steps} operations / {packetCount} real 13B sends; {probes.Count} probes; {assertions} assertions.");
    }
}
