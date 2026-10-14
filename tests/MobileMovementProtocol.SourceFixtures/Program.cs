using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileMovementProtocol;

internal static class Program
{
    private static int assertions;
    private static readonly ObjGuid G = new(0x1234000b01020304);
    private static readonly Vector3f P = new(1, 2, 3);
    private static readonly Vector3f D = new(0, 0, 1);
    private static readonly Vector3f Target = new(8, 9, 10);
    private static readonly Vector3f Face = new(11, 12, 13);
    private static readonly Vector3f Point2 = new(14, 15, 16);
    private static readonly PlayerNavPath Path = new(Target, 0.5f, 3, [Target, Point2]);
    private static readonly NetworkTransformData Transform = new(new(21, 22, 23), new(24, 25, 26),
        new(27, 90, 29), 2.5f, -0.5f, 4, 5, true, true, [Target, Point2]);
    private static readonly NetworkPositionData Position = new(new(21, 22, 23), new(24, 25, 26), 270);

    private static void Main(string[] args)
    {
        string fixturePath = System.IO.Path.Combine(AppContext.BaseDirectory, "source-fixtures.json");
        Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(fixturePath))).Equals("68a5bea8d890612227769f95a36a1070003c89f7fcc8150921f3712eb1b2c5c3", StringComparison.OrdinalIgnoreCase),
            "independent reviewed fixture identity pinned against deletion or mutation");
        using var doc = JsonDocument.Parse(File.ReadAllText(fixturePath));
        Check(doc.RootElement.GetProperty("cases").GetArrayLength() == 29, "all29 reviewed source cases retained");
        Check(doc.RootElement.GetProperty("sourceRef").GetString() == "28a9d045635b830e32b03ef55364de13c1c4f6d8", "pinned ref");
        int cases = 0, truncated = 0;
        var actuals = new List<object>();
        foreach (var fixture in doc.RootElement.GetProperty("cases").EnumerateArray())
        {
            string name = fixture.GetProperty("name").GetString()!;
            var direction = Enum.Parse<MovementDirection>(fixture.GetProperty("direction").GetString()!);
            ushort op = fixture.GetProperty("opcode").GetUInt16();
            byte[] bytes = Convert.FromHexString(fixture.GetProperty("payloadHex").GetString()!);
            var expected = Expected(name);
            MovementMessage decoded = MovementCodec.Decode(direction, new Packet(op, bytes));
            actuals.Add(new { name, opcode = op, direction = direction.ToString(), messageType = decoded.GetType().Name,
                fields = JsonSerializer.SerializeToElement(decoded, decoded.GetType()) });
            Check(decoded.GetType() == expected.GetType(), name + " type");
            Check(JsonSerializer.Serialize(decoded, decoded.GetType()) == JsonSerializer.Serialize(expected, expected.GetType()), name + " full field values");
            Packet encoded = MovementCodec.Encode(direction, expected);
            Check(encoded.Opcode == op && encoded.Payload.SequenceEqual(bytes), name + " independent source bytes");
            Check(bytes.Length == fixture.GetProperty("payloadBytes").GetInt32(), name + " source length");
            for (int size = 0; size < bytes.Length; size++)
            {
                // Opcode54 has no count, so an exact smaller fragment sequence is a valid payload.
                if (op == 54 && size >= 12 && (size - 12) % 28 == 0)
                {
                    var prefix = (MovementProof)MovementCodec.Decode(direction, new Packet(op, bytes[..size]));
                    Check(prefix.Fragments.Count == (size - 12) / 28, "54 whole-fragment prefix permitted");
                    continue;
                }
                int n = size;
                Throws(() => MovementCodec.Decode(direction, new Packet(op, bytes[..n])), name + " truncate " + n);
                truncated++;
            }
            Throws(() => MovementCodec.Decode(direction, new Packet(op, [.. bytes, 0])), name + " trailing byte");
            cases++;
        }
        GuardAndBoundaryChecks();
        if (args.Length == 1)
        {
            File.WriteAllText(args[0], JsonSerializer.Serialize(actuals, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            uint maxIndex = uint.MaxValue;
            var literalPlusIndex = 1 + maxIndex;
            int countVariable = 1;
            var countPlusIndex = countVariable + maxIndex;
            var uncheckedPlusIndex = unchecked(1 + maxIndex);
            bool checkedThrowsOverflow = false;
            try { _ = checked(1 + maxIndex); } catch (OverflowException) { checkedThrowsOverflow = true; }
            File.WriteAllText(args[0] + ".arithmetic.json", JsonSerializer.Serialize(new
            {
                expression1 = "uint maxIndex = uint.MaxValue; var result = 1 + maxIndex;",
                type1 = literalPlusIndex.GetType().FullName, value1 = literalPlusIndex,
                expression2 = "int countVariable = 1; var result = countVariable + maxIndex;",
                type2 = countPlusIndex.GetType().FullName, value2 = countPlusIndex,
                uncheckedExpression = "unchecked(1 + maxIndex)",
                uncheckedType = uncheckedPlusIndex.GetType().FullName, uncheckedValue = uncheckedPlusIndex,
                checkedExpression = "checked(1 + maxIndex)", checkedThrowsOverflow
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        else if (args.Length > 1) throw new ArgumentException("At most one actual-decoded JSON output path is accepted.");
        Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", fixtureCases = cases, truncatedCases = truncated,
            assertions, originalClientExecuted = false, originalGsExecuted = false,
            scope = "wire source fixtures and non-mutating dispatch guards, not socket or world simulation" }));
    }

    private static MovementMessage Expected(string name)
    {
        ObjGuid? guid = name.EndsWith("s2c", StringComparison.Ordinal) ? G : null;
        string family = name.EndsWith("s2c", StringComparison.Ordinal) || name.EndsWith("c2s", StringComparison.Ordinal) ? name[..^4] : name;
        return family switch
        {
            "path-start" => new PlayerPathStart(guid, 7, P, D, Path),
            "path-sync" => new PlayerPathSync(guid, 7, P, D, 4),
            "path-stop" => new PlayerPathStop(guid, 7, P, D, guid.HasValue ? null : false),
            "fly" => new PlayerFlyState(guid, 2, 3),
            "turn" => new PlayerTurn(guid, 7, 90),
            "manual-sync" => new PlayerManualSync(guid, 7, Transform, false),
            "manual-stop" => new PlayerManualStop(guid, 7, Position, true),
            "proof" => new MovementProof(0.375f, 2.5f, 7, [new(P, D, 0.125f), new(Target, D, 0.25f)]),
            "speed-sync" => new OwnerSpeedSync(7, 99, 2.5f),
            "speed-ack" => new OwnerSpeedAck(7, 99),
            "clock-init" => new MovementClockInit(0x0102030405060708),
            "clock-report" => new MovementClockReport(0.125f, 0.0625f, 0x0102030405060708),
            "face" => new ObjectFace(G, D),
            "relocate" => new ObjectRelocate(G, P, D),
            "unit-start" => new UnitPathStart(G, P, D, Face, Path),
            "unit-sync" => new UnitPathSync(G, P, D, 4),
            "unit-stop" => new UnitPathStop(G, P, D),
            "unit-change-keep" => new UnitKeepDistanceChange(G, 0.5f),
            "unit-change-face" => new UnitFacePositionChange(G, Face),
            "unit-turn-start" => new UnitTurnStart(G, P, D, new(1, 0, 0)),
            "unit-turn-sync" => new UnitTurnSync(G, P, D),
            "unit-turn-stop" => new UnitTurnStop(G, P, D),
            _ => throw new Exception("Missing independent expected fixture: " + name)
        };
    }

    private static void GuardAndBoundaryChecks()
    {
        const MovementDirection c = MovementDirection.ClientToServer, s = MovementDirection.ServerToClient;
        Check(typeof(PlayerPathStart).GetProperty(nameof(PlayerPathStart.ObjectGuid))!.PropertyType == typeof(ObjGuid?),
            "movement model uses exact shared ObjGuid type identity");
        Check(typeof(PlayerPathStart).GetProperty(nameof(PlayerPathStart.Position))!.PropertyType == typeof(Vector3f),
            "movement model uses exact shared Vector3f type identity");
        Check(typeof(MovementCodec).GetMethod(nameof(MovementCodec.Encode))!.ReturnType == typeof(Packet),
            "movement codec returns exact shared Packet type identity");
        Check(typeof(ObjGuid).Assembly == typeof(Packet).Assembly && typeof(Vector3f).Assembly == typeof(Packet).Assembly,
            "common primitives originate in one shared assembly");
        Check(!typeof(MovementCodec).Assembly.GetExportedTypes().Any(t => t.Namespace == "Jianxia2.MobileWorldProtocol"),
            "no duplicated common namespace types in movement assembly");
        var start = (PlayerPathStart)Expected("path-start-s2c");
        var observer = new ClientDispatchContext(G, new ObjGuid(0x1234000b11111111), MovementObjectKind.Player,
            true, true, new InstalledPathWindow(3, 2));
        var owner = observer with { HeroGuid = G, HasRemotePlayerComponent = false };
        Check(MovementDeliveryGuard.Assess(start, observer).IsAccepted, "observer47 accepted");
        Check(!MovementDeliveryGuard.Assess(start, owner).IsAccepted, "first-slice owner47 excluded");
        Check(MovementDeliveryGuard.Assess(start, owner, MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted,
            "owner47 has source component but is not acknowledgement");
        Check(!MovementDeliveryGuard.Assess(Expected("manual-sync-s2c"), owner,
            MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted, "owner52 null-consumer guard");
        Check(!MovementDeliveryGuard.Assess(Expected("manual-stop-s2c"), owner,
            MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted, "owner53 null-consumer guard");
        Check(MovementDeliveryGuard.Assess(Expected("manual-sync-s2c"), observer,
            MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted, "observer52 consumer accepted");
        Check(!MovementDeliveryGuard.Assess(Expected("manual-sync-s2c"), observer).IsAccepted, "52 outside initial path slice");
        Check(!MovementDeliveryGuard.Assess(start, observer with { Kind = MovementObjectKind.Unit }).IsAccepted, "Creature substitute rejected");
        Check(!MovementDeliveryGuard.Assess(start, observer with { ObjectExists = false }).IsAccepted, "missing object rejected");
        var creatureGuid = new ObjGuid((G.Raw & ~(0xffffUL << 32)) | (10UL << 32));
        Check(!MovementDeliveryGuard.Assess(start with { ObjectGuid = creatureGuid }, observer with { ObjectGuid = creatureGuid }).IsAccepted,
            "first-slice real-player TID11 required even if context is mislabeled");
        Check(!MovementDeliveryGuard.Assess(start, observer with { ObjectGuid = new ObjGuid(G.Raw ^ (1UL << 48)) }).IsAccepted, "SID identity retained");
        Check(MovementDeliveryGuard.Assess(Expected("path-sync-s2c"), observer).IsAccepted, "global index4 in [3,5)");
        Check(!MovementDeliveryGuard.Assess(Expected("path-sync-s2c"), observer with { InstalledPath = null }).IsAccepted, "sync without path rejected");
        Check(!MovementDeliveryGuard.Assess(new PlayerPathSync(G, 7, P, D, 5), observer).IsAccepted, "index at end rejected");
        Check(!MovementDeliveryGuard.Assess(new PlayerPathSync(G, 7, P, D, 2), observer).IsAccepted, "index before start rejected");
        Check(!new InstalledPathWindow(uint.MaxValue, 1).Contains(uint.MaxValue), "max index rejected before source increment");
        Check(new InstalledPathWindow(uint.MaxValue - 1, 1).Contains(uint.MaxValue - 1), "last nonwrapping index accepted");
        Check(!new InstalledPathWindow(uint.MaxValue - 1, 2).IsConsumerSafe, "window reaching max rejected");
        var overflowStart = start with { Path = Path with { CurrentPathIndex = uint.MaxValue } };
        Check(((PlayerPathStart)MovementCodec.Decode(s, MovementCodec.Encode(s, overflowStart))).Path.CurrentPathIndex == uint.MaxValue,
            "wire uint max preserved independent of consumer safety");
        Check(!MovementDeliveryGuard.Assess(overflowStart, observer).IsAccepted, "new start wrapping window rejected");
        Check(!MovementDeliveryGuard.Assess(new UnitPathStart(G, P, D, Face, overflowStart.Path), observer,
            MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted, "unit start wrapping window rejected");
        Check(!MovementDeliveryGuard.Assess(Expected("unit-stop"), observer with { Kind = (MovementObjectKind)99 },
            MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted, "invalid object kind rejected");
        Check(!new InstalledPathWindow(uint.MaxValue, 1).Contains(0), "index wrap rejected");
        var empty = start with { Path = Path with { RemainingPoints = Array.Empty<Vector3f>() } };
        Check(MovementCodec.Decode(s, MovementCodec.Encode(s, empty)) is PlayerPathStart, "zero path wire structure decoded");
        Check(!MovementDeliveryGuard.Assess(empty, observer).IsAccepted, "zero path rejected before consumer");
        Check(!MovementDeliveryGuard.Assess(Expected("relocate"), owner).IsAccepted, "64 not silently added to first slice");
        Check(MovementDeliveryGuard.Assess(Expected("relocate"), owner, MovementDeliveryProfile.SourceConsumerCompatibility).IsAccepted,
            "64 owner consumer exists without correction-trigger inference");
        Check(!MovementDeliveryGuard.Assess(Expected("speed-sync"), owner).IsAccepted, "owner speed is session-scoped, not object delivery");
        Throws(() => MovementCodec.Encode(c, start), "C2S cannot encode a wire GUID");
        Throws(() => MovementCodec.Encode(s, Expected("path-start-c2s")), "S2C requires GUID");
        Throws(() => MovementCodec.Encode(s, new PlayerPathStop(G, 7, P, D, false)), "49 S2C extra bool rejected");
        Throws(() => MovementCodec.Encode(c, new PlayerPathStop(null, 7, P, D, null)), "49 C2S missing bool rejected");
        Throws(() => MovementCodec.Encode(c, Expected("speed-sync")), "56 direction rejected");
        Throws(() => MovementCodec.Decode(s, new Packet(54, [])), "54 direction rejected");
        Throws(() => MovementCodec.Decode(c, new Packet(55, [])), "enum marker55 not packet");
        Throws(() => MovementCodec.Decode((MovementDirection)5, new Packet(47, [])), "invalid direction rejected");
        var stop = MovementCodec.Encode(c, Expected("path-stop-c2s")); stop.Payload[^1] = 0x7f;
        var noncanonical = (PlayerPathStop)MovementCodec.Decode(c, stop);
        Check(noncanonical.KeepServerMoving == true, "source nonzero bool decoded");
        Check(MovementCodec.Encode(c, noncanonical).Payload[^1] == 1, "bool canonical output");
        foreach (uint bits in new uint[] { 0x7fc12345, 0x7f800000, 0xff800000, 0x80000000, 1 })
        {
            var speed = MovementCodec.Encode(s, Expected("speed-sync"));
            BinaryPrimitives.WriteUInt32LittleEndian(speed.Payload.AsSpan(8), bits);
            var decoded = MovementCodec.Decode(s, speed);
            Check(MovementCodec.Encode(s, decoded).Payload.SequenceEqual(speed.Payload), "f32 bits preserved " + bits);
        }
        var manual = MovementCodec.Encode(c, Expected("manual-sync-c2s"));
        BinaryPrimitives.WriteInt32LittleEndian(manual.Payload.AsSpan(58), -1);
        Throws(() => MovementCodec.Decode(c, manual), "negative transform count rejected");
        var badPath = MovementCodec.Encode(c, Expected("path-start-c2s"));
        BinaryPrimitives.WriteUInt32LittleEndian(badPath.Payload.AsSpan(48), uint.MaxValue);
        Throws(() => MovementCodec.Decode(c, badPath), "huge path count rejected before allocation");
        var change = MovementCodec.Encode(s, Expected("unit-change-keep"));
        BinaryPrimitives.WriteInt32LittleEndian(change.Payload.AsSpan(8), 2);
        Throws(() => MovementCodec.Decode(s, change), "unknown218 discriminant rejected");
        var tiny = new ProtocolLimits(MaxCollectionCount: 1);
        Throws(() => MovementCodec.Encode(s, start, tiny), "write custom collection limit");
        Throws(() => MovementCodec.Decode(s, MovementCodec.Encode(s, start), tiny), "read custom collection limit");
        Throws(() => MovementCodec.Encode(s, start, new ProtocolLimits(MaxPayloadBytes: 10)), "write custom payload limit");
        Throws(() => MovementCodec.Decode(s, new Packet(64, new byte[65532])), "ordinary frame payload overflow");
        var maximumDefault = start with { Path = Path with { RemainingPoints = Enumerable.Repeat(Target, 4096).ToArray() } };
        Check(((PlayerPathStart)MovementCodec.Decode(s, MovementCodec.Encode(s, maximumDefault))).Path.RemainingPoints.Count == 4096,
            "default collection safety boundary4096 accepted");
        var many = start with { Path = Path with { RemainingPoints = Enumerable.Repeat(Target, 4097).ToArray() } };
        Throws(() => MovementCodec.Encode(s, many), "default collection safety limit4096");
    }
    private static void Check(bool success, string name)
    {
        if (!success) throw new Exception("ASSERT: " + name); assertions++;
    }
    private static void Throws(Action action, string name)
    {
        try { action(); }
        catch (Exception e) when (e is ProtocolException or ArgumentException) { assertions++; return; }
        throw new Exception("EXPECTED REJECTION: " + name);
    }
}
