namespace Jianxia2.Server.GS.Actors;

/// <summary>Complete scalar/byte write closure of constructor 0x5f0830 and its two reset helpers.
/// Source object type is not established. This bounded prefix is not a whole KNpc or a native layout import.</summary>
public sealed class Recovered_NpcChild1058
{
    /// <summary>Minimum prefix containing the last witnessed byte +0xbc, not sizeof the native child.</summary>
    public const int ObservedPrefixLength = 0xbd;
    private readonly byte?[] bytes;

    private Recovered_NpcChild1058(byte?[]? priorByteObservations)
    {
        if (priorByteObservations is not null && priorByteObservations.Length != ObservedPrefixLength)
            throw new ArgumentException("Exactly the represented 0xbd-byte prefix is required.", nameof(priorByteObservations));
        bytes = priorByteObservations?.ToArray() ?? new byte?[ObservedPrefixLength];
    }

    /// <summary>Fresh managed state. Optional prior raw observations are preserved wherever source does not write.
    /// Missing observations mean unknown, never original zero-filled allocation.</summary>
    public static Recovered_NpcChild1058 Recovered_ConstructAt5f0830(byte?[]? priorByteObservations = null)
    {
        var state = new Recovered_NpcChild1058(priorByteObservations);
        state.bytes[0] = 0;
        state.WriteZeroDword(0xa0);
        state.Recovered_ResetAt5f0a9a();
        state.Recovered_ResetAt5f086c();
        return state;
    }

    /// <summary>Only DWORD+b8 and BYTE+bc. Does not clear the other data or buffer prefixes.</summary>
    public void Recovered_ResetAt5f0a9a()
    {
        WriteZeroDword(0xb8);
        bytes[0xbc] = 0;
    }

    /// <summary>Reuse/reset helper called by constructor and later NPC reset.
    /// Clears only two first bytes and six DWORDs, preserving +b8/+bc and every remaining byte.</summary>
    public void Recovered_ResetAt5f086c()
    {
        bytes[0] = 0;
        bytes[0x50] = 0;
        WriteZeroDword(0xa0);
        WriteZeroDword(0xa4);
        WriteZeroDword(0xb4); // actual source order before +a8, not a sorted bulk fill
        WriteZeroDword(0xa8);
        WriteZeroDword(0xac);
        WriteZeroDword(0xb0);
    }

    /// <summary>Separate observation import for reuse tests/adapters. No source business mutation is implied.</summary>
    public static Recovered_NpcChild1058 Recovered_FromByteObservations(byte?[] priorByteObservations)
    {
        ArgumentNullException.ThrowIfNull(priorByteObservations);
        return new(priorByteObservations);
    }

    private void WriteZeroDword(int offset)
    {
        bytes[offset] = 0; bytes[offset + 1] = 0; bytes[offset + 2] = 0; bytes[offset + 3] = 0;
    }
    public byte? Recovered_ReadByte(int relativeOffset)
    {
        if (relativeOffset < 0 || relativeOffset >= ObservedPrefixLength) throw new ArgumentOutOfRangeException(nameof(relativeOffset));
        return bytes[relativeOffset];
    }
    /// <summary>Little-endian raw DWORD observation. Only the seven source scalar locations are exposed.
    /// Any unknown constituent byte yields unknown, without manufacturing a partial value.</summary>
    public uint? Recovered_ReadDword(int relativeOffset)
    {
        if (relativeOffset < 0xa0 || relativeOffset > 0xb8 || (relativeOffset & 3) != 0)
            throw new ArgumentOutOfRangeException(nameof(relativeOffset));
        uint value = 0;
        for (int i = 0; i < 4; i++)
        {
            if (bytes[relativeOffset + i] is not byte b) return null;
            value |= (uint)b << (i * 8);
        }
        return value;
    }
    public byte?[] Recovered_CopyByteObservations() => bytes.ToArray();
}
