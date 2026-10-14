using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.MobileAttributeProtocol;

/// <summary>Actual ObjectProperty.InitBuffer schema, not inferred from a PC ID.</summary>
public enum ObjectPropertyType : ushort
{
    Static = 2, Effect = 3, Aura = 4, Pet = 6, Sword = 7, Marten = 8,
    Summon = 9, Creature = 10, Player = 11, AutoPlayer = 12, Hero = 13
}

/// <summary>Index is u16 on single-value wire; raw bits preserve integer/float unions.</summary>
public readonly record struct AttributeValue(ushort Index, ulong RawBits)
{
    public int AsSigned32()
    {
        if (RawBits > uint.MaxValue) throw new ArgumentOutOfRangeException(nameof(RawBits));
        return unchecked((int)(uint)RawBits);
    }

    public long AsSigned64() => unchecked((long)RawBits);
}

public readonly record struct AttributeShape(int WordBits, int ValueCount, int MaskBytes, bool Masked);

/// <summary>
/// Owned decoded bytes/values. Single loaders do not raise ObjectProperty callbacks.
/// The model contains no NPC mapping, slot, cache, route, transport or client mutation.
/// </summary>
public sealed class AttributeUpdate
{
    private readonly byte[]? mask;
    public ushort Opcode { get; }
    public ObjGuid Guid { get; }
    public ObjectPropertyType ObjectType { get; }
    public IReadOnlyList<AttributeValue> Values { get; }
    public ReadOnlyMemory<byte>? Mask => mask is null ? (ReadOnlyMemory<byte>?)null : new ReadOnlyMemory<byte>(mask);

    public AttributeUpdate(ushort opcode, ObjGuid guid, ObjectPropertyType objectType,
        IEnumerable<AttributeValue> values, ReadOnlyMemory<byte>? mask = null)
    {
        ArgumentNullException.ThrowIfNull(values);
        Opcode = opcode;
        Guid = guid;
        ObjectType = objectType;
        Values = Array.AsReadOnly(values.ToArray());
        this.mask = mask?.ToArray();
    }

    /// <summary>IDs only; does not execute source multicast callbacks or Unity actions.</summary>
    public uint[] GetNotificationIds()
    {
        if (Opcode is not 84 and not 85) return [];
        uint add = Opcode == 85 ? 1000u : 0u;
        return Values.Select(v => add + v.Index).ToArray();
    }
}
