namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_PlayerChild2e0Write(int SourceSite, int Offset, int Width, ulong RawValue);

/// <summary>Complete normal 0x4f4032 effect, called on Player+0x2e0. Three source
/// null-pointer words are proven; original container/value type and sizeof are not.
/// This isolated prerequisite does not bypass the next external string constructor.</summary>
public sealed class Recovered_PlayerChild2e0
{
    public const int SourceEntry = 0x4f4032;
    public const int SourceCallSite = 0x4d9098;
    public const int SourcePlayerOffset = 0x2e0;
    public const int ProvenWriteExtent = 24;
    public Recovered_FreshVectorHeader Header { get; }
    private Recovered_PlayerChild2e0()
    {
        Header = Recovered_FreshVectorHeader.Recovered_ConstructAt4f4032();
    }
    public static Recovered_PlayerChild2e0 Recovered_ConstructAt4f4032() => new();

    /// <summary>Only source-native zero bits established by the three explicit QWORD
    /// stores. This does not serialize a CLR pointer. Outside the proved write extent
    /// is unknown, even where later Player root writes are known to exist.</summary>
    public byte? Recovered_ObserveRelativeByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        return offset < ProvenWriteExtent ? (byte)0 : null;
    }
    public byte? Recovered_ObservePlayerRelativeByte(int playerOffset)
    {
        if (playerOffset < 0) throw new ArgumentOutOfRangeException(nameof(playerOffset));
        return playerOffset >= SourcePlayerOffset && playerOffset < SourcePlayerOffset + ProvenWriteExtent ? (byte)0 : null;
    }
    public byte?[] Recovered_CopyByteObservations() => Enumerable.Range(0,ProvenWriteExtent).Select(Recovered_ObserveRelativeByte).ToArray();
    public Recovered_PlayerChild2e0Write[] Recovered_CopySourceWrites() => [new(0x4f9bc8,0,8,0),new(0x4f9bd3,8,8,0),new(0x4f9bdf,16,8,0)];
}
