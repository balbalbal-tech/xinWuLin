using System.Buffers.Binary;

namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_PlayerChild35cWrite(int SourceSite, int Offset, int Width, uint RawValue);

/// <summary>The owned 32-byte result of leaf 0x4f2ce2, called on Player+0x35c at
/// 0x4d90bc. Its original class and field names and enclosing sizeof are unknown.
/// This is one constructor prerequisite, not a KPlayer or final Player state.</summary>
public sealed class Recovered_PlayerChild35c
{
    public const int SourceEntry = 0x4f2ce2;
    public const int SourceCallSite = 0x4d90bc;
    public const int SourcePlayerOffset = 0x35c;
    public const int ProvenWriteExtent = 0x20;
    private readonly byte[] bytes = new byte[ProvenWriteExtent];
    private readonly Recovered_PlayerChild35cWrite[] writes;

    private Recovered_PlayerChild35c()
    {
        // Every represented byte is established by one explicit native store.
        // Managed allocation zeros are never used to prove an unwritten native byte.
        writes = [
            new(0x4f2cee, 0x00, 4, uint.MaxValue),
            new(0x4f2cf8, 0x04, 4, uint.MaxValue),
            new(0x4f2d03, 0x08, 4, 0),
            new(0x4f2d0e, 0x0c, 4, 0),
            new(0x4f2d19, 0x10, 4, 100),
            new(0x4f2d24, 0x14, 4, 0),
            new(0x4f2d2f, 0x18, 4, 0),
            new(0x4f2d3a, 0x1c, 4, 0)
        ];
        foreach (var write in writes)
            BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(write.Offset, write.Width), write.RawValue);
    }

    public static Recovered_PlayerChild35c Recovered_ConstructAt4f2ce2() => new();

    /// <summary>Null means unknown to this isolated leaf. It does not prove that the
    /// surrounding object or later full constructor leaves the requested byte unwritten.
    /// The nonnegative query domain is NEW; no native memory is read or allocated.</summary>
    public byte? Recovered_ObserveRelativeByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        return offset < ProvenWriteExtent ? bytes[offset] : null;
    }

    /// <summary>A query about the leaf's placement, not a Player instance or readiness grant.</summary>
    public byte? Recovered_ObservePlayerRelativeByte(int playerOffset)
    {
        if (playerOffset < 0) throw new ArgumentOutOfRangeException(nameof(playerOffset));
        return playerOffset >= SourcePlayerOffset && playerOffset < SourcePlayerOffset + ProvenWriteExtent
            ? bytes[playerOffset - SourcePlayerOffset] : null;
    }

    /// <summary>NEW bounds/alignment guard. Raw DWORD bits preserve source 0xffffffff.</summary>
    public uint Recovered_ReadDword(int offset)
    {
        if (offset < 0 || offset > ProvenWriteExtent - sizeof(uint) || (offset & 3) != 0)
            throw new ArgumentOutOfRangeException(nameof(offset));
        return BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset, sizeof(uint)));
    }

    public byte[] Recovered_CopyWrittenBytes() => (byte[])bytes.Clone();
    public Recovered_PlayerChild35cWrite[] Recovered_CopySourceWrites() => (Recovered_PlayerChild35cWrite[])writes.Clone();
}
