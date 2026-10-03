using System.Buffers.Binary;

namespace Jianxia2.Server.GS.Npcs;

/// <summary>Owned knowledge-preserving representation of the 4-byte key plus
/// 0x16c-byte value copied at 5fe23c/5fe2e4. Unknown bytes are not native zeros.
/// This value cannot initialize a template manager or authorize an NPC.</summary>
public sealed class Recovered_TemplatePairCopy
{
    public const int ValueLength = 0x16c;
    private readonly byte?[] pair;
    private Recovered_TemplatePairCopy(byte?[] owned) { pair = owned; }
    public uint Key => (uint)pair[0]!.Value | ((uint)pair[1]!.Value << 8)
        | ((uint)pair[2]!.Value << 16) | ((uint)pair[3]!.Value << 24);
    public static Recovered_TemplatePairCopy Recovered_CopyAt5fe23c(uint key, ReadOnlySpan<byte?> value)
    {
        if (value.Length != ValueLength) throw new ArgumentException("Exact 0x16c-byte bounded value required");
        var copy = new byte?[ValueLength + 4];
        Span<byte> k = stackalloc byte[4]; BinaryPrimitives.WriteUInt32LittleEndian(k, key);
        for (int i = 0; i < 4; i++) copy[i] = k[i];
        value.CopyTo(copy.AsSpan(4));
        return new(copy);
    }
    public Recovered_TemplatePairCopy Recovered_CopyAt5fe2e4() => new((byte?[])pair.Clone());
    public byte?[] CopyPairObservations() => (byte?[])pair.Clone();
    public byte?[] CopyValueObservations() => pair.AsSpan(4).ToArray();
}
