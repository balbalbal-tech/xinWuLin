using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;

internal static class Program
{
    private static int checks;
    private static void Check(bool value, string name)
    {
        checks++;
        if (!value) throw new InvalidOperationException($"Check failed: {name}");
    }
    private static void Throws<T>(Action action, string name) where T : Exception
    {
        checks++;
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}: {name}");
    }
    private static string Hex(ReadOnlySpan<byte> bytes) => Convert.ToHexString(bytes).ToLowerInvariant();
    private static ulong Raw(JsonElement node) => ulong.Parse(node.GetString()!, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);

    public static int Main(string[] args)
    {
        if (args.Length != 2) throw new ArgumentException("Usage: fixtures.jsonl new-actual.jsonl");
        var sourceBytes = File.ReadAllBytes(args[0]);
        string fixtureHash = Hex(SHA256.HashData(sourceBytes));
        int count = 0;
        using (var output = new StreamWriter(new FileStream(args[1], FileMode.CreateNew, FileAccess.Write)))
        {
            foreach (string line in File.ReadLines(args[0]))
            {
                using JsonDocument doc = JsonDocument.Parse(line);
                JsonElement row = doc.RootElement;
                string id = row.GetProperty("id").GetString()!;
                ushort opcode = row.GetProperty("opcode").GetUInt16();
                var type = (ObjectPropertyType)row.GetProperty("object_type").GetUInt16();
                var bytes = Convert.FromHexString(row.GetProperty("body_hex").GetString()!);
                AttributeUpdate decoded = AttributeCodec.Decode(new Packet(opcode, bytes), type);
                Packet encoded = AttributeCodec.Encode(decoded);
                AttributeValue[] builderValues = row.GetProperty("values").EnumerateArray()
                    .Select(v => new AttributeValue(v.GetProperty("index").GetUInt16(), Raw(v.GetProperty("raw_hex"))))
                    .Reverse().ToArray(); // Bulk construction must sort caller input.
                ObjGuid builderGuid = new(Raw(row.GetProperty("guid_raw_hex")));
                AttributeUpdate built = opcode is 84 or 85
                    ? AttributeCodec.CreateMasked(opcode, builderGuid, type, builderValues)
                    : AttributeCodec.CreateSingle(opcode, builderGuid, type, builderValues.Single());
                Packet builtPacket = AttributeCodec.Encode(built);
                int width = AttributeCodec.GetShape(opcode, type).WordBits;
                var actual = new
                {
                    id,
                    opcode = decoded.Opcode,
                    object_type = (ushort)decoded.ObjectType,
                    guid_raw_hex = decoded.Guid.Raw.ToString("x16", CultureInfo.InvariantCulture),
                    body_hex = Hex(encoded.Payload),
                    canonical_body_hex = Hex(builtPacket.Payload),
                    mask_hex = decoded.Mask is ReadOnlyMemory<byte> mask ? Hex(mask.Span) : null,
                    values = decoded.Values.Select(v => new
                    {
                        index = v.Index,
                        raw_hex = v.RawBits.ToString("x16", CultureInfo.InvariantCulture),
                        signed = width == 32 ? v.AsSigned32().ToString(CultureInfo.InvariantCulture) : v.AsSigned64().ToString(CultureInfo.InvariantCulture)
                    }).ToArray(),
                    notifications = decoded.GetNotificationIds()
                };
                output.WriteLine(JsonSerializer.Serialize(actual));
                count++;
            }
        }
        TestGuardsAndOwnership();
        Console.WriteLine(JsonSerializer.Serialize(new { status = "ACTUAL_EXPORTED_GUARDS_PASS", source_comparison = "requires_independent_comparator", source_fixture_sha256 = fixtureHash, source_cases = count, guard_checks = checks, original_GS_executed = false }));
        return 0;
    }

    private static void TestGuardsAndOwnership()
    {
        Check(typeof(AttributeUpdate).GetProperty(nameof(AttributeUpdate.Guid))!.PropertyType == typeof(ObjGuid), "attribute model uses shared ObjGuid type identity");
        Check(typeof(AttributeCodec).GetMethod(nameof(AttributeCodec.Decode))!.GetParameters()[0].ParameterType == typeof(Packet), "attribute decode uses shared Packet type identity");
        Check(typeof(AttributeCodec).GetMethod(nameof(AttributeCodec.Encode))!.ReturnType == typeof(Packet), "attribute encode returns shared Packet type identity");
        Check(typeof(AttributeUpdate).Assembly.GetReferencedAssemblies().Any(a => a.Name == typeof(ObjGuid).Assembly.GetName().Name), "real shared assembly reference");
        Check(new[] { typeof(AttributeUpdate).Assembly, typeof(ObjGuid).Assembly }.SelectMany(a => a.GetTypes()).Count(t => t.FullName == typeof(ObjGuid).FullName) == 1, "one shared ObjGuid definition");
        ObjGuid guid = new(0xabcd000b11223344UL);
        Check(guid.Uid == 0x11223344 && guid.TypeId == 11 && guid.ServerId == 0xabcd, "common GUID component views preserve high fields");
        foreach (ushort opcode in new ushort[] { 84, 85, 86, 87 })
        {
            AttributeUpdate update = opcode is 84 or 85
                ? AttributeCodec.CreateMasked(opcode, guid, ObjectPropertyType.Player, [new(0, 1), new(3, 2)])
                : AttributeCodec.CreateSingle(opcode, guid, ObjectPropertyType.Player, new(3, 2));
            Packet packet = AttributeCodec.Encode(update);
            for (int n = 0; n < packet.Payload.Length; n++)
            {
                int length = n;
                Throws<FormatException>(() => AttributeCodec.Decode(new Packet(opcode, packet.Payload[..length]), ObjectPropertyType.Player), "truncation at each byte");
            }
            byte[] tailed = [..packet.Payload, 0x5a];
            Throws<FormatException>(() => AttributeCodec.Decode(new Packet(opcode, tailed), ObjectPropertyType.Player), "strict trailing body guard");
            AttributeUpdate prefix = AttributeCodec.DecodePrefix(opcode, tailed, ObjectPropertyType.Player, out int consumed);
            Check(consumed == packet.Payload.Length && Hex(AttributeCodec.Encode(prefix).Payload) == Hex(packet.Payload), "prefix parser reports consumed bytes");
        }
        foreach (ushort opcode in new ushort[] { 86, 87 })
        {
            byte[] bytes = new byte[opcode == 86 ? 14 : 18];
            bytes[8] = 0xff; bytes[9] = 0xff;
            Throws<FormatException>(() => AttributeCodec.Decode(new Packet(opcode, bytes), ObjectPropertyType.Player), "u16 index65535 rejected");
        }
        Throws<ArgumentException>(() => AttributeCodec.CreateMasked(84, guid, ObjectPropertyType.Player, [new(3, 1), new(3, 2)]), "duplicate indices");
        Throws<ArgumentException>(() => AttributeCodec.CreateMasked(84, guid, ObjectPropertyType.Player, [new(38, 1)]), "index count32");
        Throws<ArgumentException>(() => AttributeCodec.CreateMasked(85, guid, ObjectPropertyType.Player, [new(80, 1)]), "index count64");
        Throws<ArgumentException>(() => AttributeCodec.CreateMasked(84, guid, ObjectPropertyType.Player, [new(0, 0x100000000UL)]), "raw32 overflow");
        Throws<ArgumentException>(() => AttributeCodec.GetShape(83, ObjectPropertyType.Player), "opcode domain");
        Throws<ArgumentException>(() => AttributeCodec.GetShape(84, (ObjectPropertyType)5), "unsupported base Unit schema");
        Throws<ArgumentException>(() => AttributeCodec.CreateSingle(84, guid, ObjectPropertyType.Player, new(3, 2)), "single opcode domain");
        Throws<ArgumentException>(() => AttributeCodec.CreateMasked(86, guid, ObjectPropertyType.Player, []), "mask opcode domain");
        Throws<ArgumentException>(() => AttributeCodec.Encode(new AttributeUpdate(84, guid, ObjectPropertyType.Player, [new(1, 2)], new byte[] { 1, 0, 0, 0, 0 })), "mask and index mismatch");
        Throws<ArgumentException>(() => AttributeCodec.Encode(new AttributeUpdate(84, guid, ObjectPropertyType.Player, [], new byte[] { 0 })), "wrong mask size");
        Throws<ArgumentException>(() => AttributeCodec.Encode(new AttributeUpdate(87, guid, ObjectPropertyType.Player, [new(3, 1)], ReadOnlyMemory<byte>.Empty)), "single mask forbidden");
        Throws<ArgumentException>(() => AttributeCodec.Encode(new AttributeUpdate(87, guid, ObjectPropertyType.Player, [])), "single needs value");
        byte[] originalMask = [8, 0, 0, 0, 0];
        AttributeValue[] originalValues = [new(3, 1)];
        var owned = new AttributeUpdate(84, guid, ObjectPropertyType.Player, originalValues, originalMask);
        originalMask[0] = 0; originalValues[0] = new(4, 2);
        Check(owned.Mask!.Value.Span[0] == 8 && owned.Values[0] == new AttributeValue(3, 1), "DTO copies constructor inputs");
        Check(AttributeCodec.CreateSingle(87, guid, ObjectPropertyType.Player, new(3, 1)).GetNotificationIds().Length == 0, "single64 has no notification");
        Check(AttributeCodec.CreateMasked(85, guid, ObjectPropertyType.Player, [new(4, 1), new(3, 2)]).GetNotificationIds().SequenceEqual(new uint[] { 1003, 1004 }), "64 event namespace and ascending order");
        Check(new AttributeValue(3, ulong.MaxValue).AsSigned64() == -1, "signed64 raw reinterpretation");
        Check(new AttributeValue(3, uint.MaxValue).AsSigned32() == -1, "signed32 raw reinterpretation");
        Throws<ArgumentException>(() => new AttributeValue(3, ulong.MaxValue).AsSigned32(), "signed32 view width guard");
    }
}
