namespace Jianxia2.Server.GS.Actors;

public enum Recovered_PlayerChild268ByteKind { Unknown, Scalar, OwnerReference }
public readonly record struct Recovered_PlayerChild268Byte(Recovered_PlayerChild268ByteKind Kind, byte? RawSourceByte);
public readonly record struct Recovered_PlayerChild268Write(int SourceSite, int Offset, int Width, bool CopiesSecondArgument);

/// <summary>Complete constructor-like operation 0xadd244. The real Player call
/// passes Player+0x268 and that same Player's identity. TOwner only types a local
/// reference association; it proves neither construction, authentication nor lifetime.</summary>
public sealed class Recovered_PlayerChild268<TOwner> where TOwner : class
{
    public const int SourceEntry = 0xadd244;
    public const int SourcePlayerOffset = 0x268;
    public const int RepresentedExtent = 16;
    public byte ByteAt00 { get; }
    public byte ByteAt01 { get; }
    public Recovered_OwnerObservation<TOwner> OwnerAt08 { get; }
    private Recovered_PlayerChild268(TOwner? owner)
    {
        // 0xadd265: exactly two bytes, not a padded structure-wide clear.
        ByteAt00 = 0; ByteAt01 = 0;
        // 0xadd272: copy the saved second parameter without dereferencing it.
        OwnerAt08 = Recovered_OwnerObservation<TOwner>.Known(owner);
    }
    /// <summary>The callee can copy null; the real Player callsite supplies its own
    /// non-null this identity on a valid construction path. No unknown-input facade.</summary>
    public static Recovered_PlayerChild268<TOwner> Recovered_ConstructAtAdd244(TOwner? owner) => new(owner);

    /// <summary>Owner-reference bytes have no fabricated native address/encoding.
    /// [2,8) and outside the represented extent remain unknown to this operation.</summary>
    public Recovered_PlayerChild268Byte Recovered_ObserveRelativeByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        return offset switch
        {
            0 => new(Recovered_PlayerChild268ByteKind.Scalar, ByteAt00),
            1 => new(Recovered_PlayerChild268ByteKind.Scalar, ByteAt01),
            >= 8 and < RepresentedExtent => new(Recovered_PlayerChild268ByteKind.OwnerReference, null),
            _ => default
        };
    }
    public Recovered_PlayerChild268Byte Recovered_ObservePlayerRelativeByte(int playerOffset)
    {
        if (playerOffset < 0) throw new ArgumentOutOfRangeException(nameof(playerOffset));
        return playerOffset >= SourcePlayerOffset && playerOffset < SourcePlayerOffset + RepresentedExtent
            ? Recovered_ObserveRelativeByte(playerOffset - SourcePlayerOffset) : default;
    }
    public Recovered_PlayerChild268Byte[] Recovered_CopyByteObservations() => Enumerable.Range(0,RepresentedExtent).Select(Recovered_ObserveRelativeByte).ToArray();
    public Recovered_PlayerChild268Write[] Recovered_CopySourceWrites() => [new(0xadd265,0,2,false),new(0xadd272,8,8,true)];
}
