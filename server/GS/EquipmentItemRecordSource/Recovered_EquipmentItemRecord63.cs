using System.Buffers.Binary;
using GsFoundation.EquipmentAttackSource;
using AttackSource = GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

namespace GsFoundation.EquipmentItemRecordSource;

public readonly record struct OriginalItemIdentity(sbyte Genre, sbyte Detail, short Particular);
public readonly record struct OriginalItemInstanceFields(uint CreationTime, uint Seed,
    ushort MaximumDurability, ushort CurrentDurability);
public readonly record struct IdentifiedWeaponTemplate(OriginalItemIdentity Identity, WeaponTemplate Fields);
public readonly record struct RestoredOrdinaryWeapon(OriginalItemIdentity Identity,
    OriginalItemInstanceFields Instance, int PhysicalPacked, int MagicPacked, int Series,
    uint TemporaryLcgFinalSeed, int TemporaryLcgDraws);

/// <summary>
/// The selected original 63-byte player-blob item record. Unknown bytes are opaque and preserved.
/// This is not an inventory/save owner, database writer, complete record interpretation or importer.
/// A detached encoded copy prevents caller mutation of the captured source record.
/// </summary>
public sealed class OriginalItemRecord63
{
    public const int Size = 0x3f;
    public const int GenreOffset = 0x01;
    public const int DetailOffset = 0x06;
    public const int ParticularOffset = 0x08;
    public const int MaximumDurabilityOffset = 0x16;
    public const int CurrentDurabilityOffset = 0x18;
    public const int CreationTimeOffset = 0x1a;
    public const int SeedOffset = 0x26;
    private readonly byte[] bytes;

    private OriginalItemRecord63(byte[] captured)
    {
        bytes = captured;
        Identity = new(unchecked((sbyte)bytes[GenreOffset]), unchecked((sbyte)bytes[DetailOffset]),
            BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(ParticularOffset, 2)));
        Instance = new(BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(CreationTimeOffset, 4)),
            BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(SeedOffset, 4)),
            BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(MaximumDurabilityOffset, 2)),
            BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(CurrentDurabilityOffset, 2)));
    }

    public OriginalItemIdentity Identity { get; }
    public OriginalItemInstanceFields Instance { get; }

    public static OriginalItemRecord63 Decode(ReadOnlySpan<byte> source)
    {
        if (source.Length != Size || source[0] != Size)
            throw new ArgumentException("equipment_item_record63_length_or_marker", nameof(source));
        // NEW narrow admission: only the ordinary weapon family recovered by the dependency.
        // Native signed-byte / signed-short decoding remains explicit, not byte-name guessing.
        sbyte genre = unchecked((sbyte)source[GenreOffset]), detail = unchecked((sbyte)source[DetailOffset]);
        short particular = BinaryPrimitives.ReadInt16LittleEndian(source.Slice(ParticularOffset, 2));
        if (genre != 0 || detail is < 0 or > 14 || particular <= 0)
            throw new ArgumentException("equipment_item_record63_ordinary_domain", nameof(source));
        return new(source.ToArray());
    }

    public byte[] Encode() => (byte[])bytes.Clone();

    /// <summary>
    /// Encodes only the four proven instance fields into a detached copy. All identity,
    /// location, flag, extension and uninterpreted bytes remain bit-identical.
    /// No current-durability clamp is invented; native code copies the unsigned words.
    /// </summary>
    public OriginalItemRecord63 WithInstanceFields(OriginalItemInstanceFields instance)
    {
        byte[] rewritten = Encode();
        BinaryPrimitives.WriteUInt32LittleEndian(rewritten.AsSpan(CreationTimeOffset, 4), instance.CreationTime);
        BinaryPrimitives.WriteUInt32LittleEndian(rewritten.AsSpan(SeedOffset, 4), instance.Seed);
        BinaryPrimitives.WriteUInt16LittleEndian(rewritten.AsSpan(MaximumDurabilityOffset, 2), instance.MaximumDurability);
        BinaryPrimitives.WriteUInt16LittleEndian(rewritten.AsSpan(CurrentDurabilityOffset, 2), instance.CurrentDurability);
        return new(rewritten);
    }

    /// <summary>
    /// Selected final-instance reconstruction from 9ca790 -> 9cadce -> 7788f8 -> 77c27e.
    /// Saved time/seed are installed before the final quality rebuild; saved durability
    /// words are restored after it. No clock/seed fallback or global allocation RNG is emulated.
    /// </summary>
    public RestoredOrdinaryWeapon Reconstruct(IdentifiedWeaponTemplate template)
    {
        if (template.Identity != Identity || template.Fields.Genre != Identity.Genre || template.Fields.Detail != Identity.Detail)
            throw new ArgumentException("equipment_item_record63_template_identity_mismatch", nameof(template));
        RebuiltWeapon pair = AttackSource.RebuildOrdinaryWeapon(template.Fields, Instance.Seed, Instance.CreationTime);
        // The source rebuild uses TEMPLATE durability for its discarded draw. Final runtime
        // max/current words come from the SAVED record (778e74..778e95), not that temporary result.
        return new(Identity, Instance, pair.PhysicalPacked, pair.MagicPacked, pair.Series, pair.LocalFinalSeed, pair.LcgDraws);
    }
}
