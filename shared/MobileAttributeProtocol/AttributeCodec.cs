using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.MobileAttributeProtocol;

/// <summary>
/// NEW isolated source-derived mobile84..87 codec in explicit little-endian profile.
/// No GS semantic translation, scheduler/cache writes, client apply, or network send.
/// Source numeric primitives are host-native; big-endian client compatibility is not claimed.
/// Strict trailing/shape/range errors are NEW managed guards, not source fault equivalence.
/// </summary>
public static class AttributeCodec
{
    public static AttributeShape GetShape(ushort opcode, ObjectPropertyType objectType)
    {
        bool masked = opcode is 84 or 85;
        int bits = opcode switch
        {
            84 or 86 => 32,
            85 or 87 => 64,
            _ => throw new ArgumentOutOfRangeException(nameof(opcode), "Only mobile84..87 are supported.")
        };
        (int c32, int c64) = objectType switch
        {
            ObjectPropertyType.Static or ObjectPropertyType.Effect or ObjectPropertyType.Aura => (4, 3),
            ObjectPropertyType.Pet => (23, 24),
            ObjectPropertyType.Sword or ObjectPropertyType.Marten => (23, 21),
            ObjectPropertyType.Summon => (24, 24),
            ObjectPropertyType.Creature => (25, 24),
            ObjectPropertyType.Player or ObjectPropertyType.Hero => (38, 80),
            ObjectPropertyType.AutoPlayer => (39, 81),
            _ => throw new ArgumentOutOfRangeException(nameof(objectType), "A concrete ObjectProperty schema is required.")
        };
        int count = bits == 32 ? c32 : c64;
        return new AttributeShape(bits, count, (count + 7) / 8, masked);
    }

    public static AttributeUpdate Decode(Packet packet, ObjectPropertyType objectType)
    {
        ArgumentNullException.ThrowIfNull(packet);
        ArgumentNullException.ThrowIfNull(packet.Payload);
        AttributeUpdate value = DecodePrefix(packet.Opcode, packet.Payload, objectType, out int consumed);
        if (consumed != packet.Payload.Length)
            throw new ProtocolException("NEW strict body guard: trailing attribute bytes.");
        return value;
    }

    /// <summary>
    /// Mirrors source consumption on valid bodies, returning consumed length.
    /// Padding mask bits at/above the schema count are preserved but consume no values.
    /// This pure decoder does not mimic source partial object writes on malformed input.
    /// </summary>
    public static AttributeUpdate DecodePrefix(ushort opcode, ReadOnlyMemory<byte> payload,
        ObjectPropertyType objectType, out int consumed)
    {
        AttributeShape shape = GetShape(opcode, objectType);
        var reader = new PacketReader(payload);
        ObjGuid guid = reader.Guid();
        var values = new List<AttributeValue>();
        byte[]? mask = null;
        if (shape.Masked)
        {
            mask = new byte[shape.MaskBytes];
            for (int i = 0; i < mask.Length; i++) mask[i] = reader.U8();
            for (ushort index = 0; index < shape.ValueCount; index++)
            {
                if ((mask[index >> 3] & (1 << (index & 7))) == 0) continue;
                ulong raw = shape.WordBits == 32 ? reader.U32() : reader.U64();
                values.Add(new AttributeValue(index, raw));
            }
        }
        else
        {
            ushort index = reader.U16();
            if (index >= shape.ValueCount)
                throw new ProtocolException("NEW guard: property index is outside object schema.");
            ulong raw = shape.WordBits == 32 ? reader.U32() : reader.U64();
            values.Add(new AttributeValue(index, raw));
        }
        consumed = reader.Position;
        return new AttributeUpdate(opcode, guid, objectType, values,
            mask is null ? (ReadOnlyMemory<byte>?)null : new ReadOnlyMemory<byte>(mask));
    }

    public static Packet Encode(AttributeUpdate update)
    {
        ArgumentNullException.ThrowIfNull(update);
        AttributeShape shape = GetShape(update.Opcode, update.ObjectType);
        var writer = new PacketWriter();
        writer.Guid(update.Guid);
        foreach (AttributeValue value in update.Values)
        {
            if (value.Index >= shape.ValueCount || (shape.WordBits == 32 && value.RawBits > uint.MaxValue))
                throw new ArgumentOutOfRangeException(nameof(update), "Property index or raw width is outside schema.");
        }
        if (shape.Masked)
        {
            if (update.Mask is not ReadOnlyMemory<byte> maskMemory || maskMemory.Length != shape.MaskBytes)
                throw new ArgumentException("Masked update requires its exact fixed-size mask.", nameof(update));
            ReadOnlySpan<byte> mask = maskMemory.Span;
            int next = 0;
            for (ushort index = 0; index < shape.ValueCount; index++)
            {
                if ((mask[index >> 3] & (1 << (index & 7))) == 0) continue;
                if (next >= update.Values.Count || update.Values[next].Index != index)
                    throw new ArgumentException("Values must match ascending in-range mask bits exactly.", nameof(update));
                next++;
            }
            if (next != update.Values.Count)
                throw new ArgumentException("Mask does not consume all supplied values.", nameof(update));
            foreach (byte b in mask) writer.U8(b);
        }
        else
        {
            if (update.Mask is not null || update.Values.Count != 1)
                throw new ArgumentException("Single update requires one value and no mask.", nameof(update));
            writer.U16(update.Values[0].Index);
        }
        foreach (AttributeValue value in update.Values)
        {
            if (shape.WordBits == 32) writer.U32((uint)value.RawBits);
            else writer.U64(value.RawBits);
        }
        return new Packet(update.Opcode, writer.ToArray());
    }

    /// <summary>Canonical NEW mask construction; zero padding and sorted distinct indices.</summary>
    public static AttributeUpdate CreateMasked(ushort opcode, ObjGuid guid,
        ObjectPropertyType objectType, IEnumerable<AttributeValue> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        AttributeShape shape = GetShape(opcode, objectType);
        if (!shape.Masked) throw new ArgumentException("Masked update requires84 or85.", nameof(opcode));
        AttributeValue[] ordered = values.OrderBy(v => v.Index).ToArray();
        byte[] mask = new byte[shape.MaskBytes];
        int previous = -1;
        foreach (AttributeValue value in ordered)
        {
            if (value.Index >= shape.ValueCount || value.Index == previous ||
                (shape.WordBits == 32 && value.RawBits > uint.MaxValue))
                throw new ArgumentException("Duplicate/out-of-range property or raw width.", nameof(values));
            mask[value.Index >> 3] |= (byte)(1 << (value.Index & 7));
            previous = value.Index;
        }
        return new AttributeUpdate(opcode, guid, objectType, ordered, new ReadOnlyMemory<byte>(mask));
    }

    public static AttributeUpdate CreateSingle(ushort opcode, ObjGuid guid,
        ObjectPropertyType objectType, AttributeValue value)
    {
        AttributeShape shape = GetShape(opcode, objectType);
        if (shape.Masked) throw new ArgumentException("Single update requires86 or87.", nameof(opcode));
        if (value.Index >= shape.ValueCount || (shape.WordBits == 32 && value.RawBits > uint.MaxValue))
            throw new ArgumentOutOfRangeException(nameof(value));
        return new AttributeUpdate(opcode, guid, objectType, [value]);
    }
}
