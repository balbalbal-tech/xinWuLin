namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_PlayerChildC0Write(int SourceSite, int Offset, int Width, byte FillValue);
public readonly record struct Recovered_PlayerChildC0Step(int SourceSite, int TargetEntry, int ThisOffset);

/// <summary>Complete fresh normal operation 0x63016c, placed at Player+0xc0.
/// Native source type/sizeof are unproved. Only [0,0x6c) is represented, including
/// the source-unwritten [0,8) prefix. This is not a Player or arbitrary reset API.</summary>
public sealed class Recovered_PlayerChildC0
{
    public const int SourceEntry = 0x63016c;
    public const int SourcePlayerOffset = 0xc0;
    public const int RepresentedExtent = 0x6c;
    public Recovered_FreshVectorHeader VectorAt08 { get; }
    public Recovered_FreshVectorHeader VectorAt30 { get; }
    private readonly byte?[] sourceByteObservations = new byte?[RepresentedExtent];
    private readonly List<Recovered_PlayerChildC0Write> writes = [];
    private readonly Recovered_PlayerChildC0Step[] steps = [new(0x630186, 0x6379d0, 8), new(0x630196, 0x6379ea, 0x30), new(0x6301a2, 0x4f29fc, 0)];

    private Recovered_PlayerChildC0()
    {
        VectorAt08 = Recovered_FreshVectorHeader.Recovered_ConstructAt6379d0();
        Zero(0x638600, 8, 8); Zero(0x63860b, 0x10, 8); Zero(0x638617, 0x18, 8);
        VectorAt30 = Recovered_FreshVectorHeader.Recovered_ConstructAt6379ea();
        Zero(0x63863e, 0x30, 8); Zero(0x638649, 0x38, 8); Zero(0x638655, 0x40, 8);

        // The source reads each held vector's begin and end, both established above.
        // Descendants 0x4fcd8e / 0x4fcdc8 are fully proved write/call-free leaves;
        // the enclosing helpers then store begin (null) back to end.
        // Repeating null end in the immutable shared representation keeps that same object.
        RequireFresh(VectorAt08); Zero(0x4f5a8a, 0x10, 8);
        RequireFresh(VectorAt30); Zero(0x4f5ace, 0x38, 8);
        Zero(0x4f2a8e, 0x20, 8);
        Zero(0x4f2a18, 0x28, 8);
        Zero(0x4f2a35, 0x49, 0x20);
        Zero(0x4f2a3e, 0x49, 1); // actual repeated byte store after memset
        Zero(0x4f2a46, 0x69, 1); Zero(0x4f2a4e, 0x6a, 2); Zero(0x4f2a58, 0x48, 1);
    }
    private static void RequireFresh(Recovered_FreshVectorHeader vector)
    {
        if (vector.PointerAt00 is not null || vector.PointerAt08 is not null || vector.PointerAt10 is not null)
            throw new InvalidOperationException("NEW guard requires internally constructed, proved fresh null words.");
    }
    private void Zero(int site, int offset, int length)
    {
        Array.Fill<byte?>(sourceByteObservations, 0, offset, length);
        writes.Add(new(site, offset, length, 0));
    }
    public static Recovered_PlayerChildC0 Recovered_ConstructAt63016c() => new();

    /// <summary>Source-native byte facts, not the encoding of managed object pointers.
    /// Null means unknown to this slice. Queries outside the represented extent allocate nothing.</summary>
    public byte? Recovered_ObserveRelativeByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        return offset < RepresentedExtent ? sourceByteObservations[offset] : null;
    }
    public byte? Recovered_ObservePlayerRelativeByte(int playerOffset)
    {
        if (playerOffset < 0) throw new ArgumentOutOfRangeException(nameof(playerOffset));
        return playerOffset >= SourcePlayerOffset && playerOffset < SourcePlayerOffset + RepresentedExtent
            ? sourceByteObservations[playerOffset - SourcePlayerOffset] : null;
    }
    public byte?[] Recovered_CopySourceByteObservations() => (byte?[])sourceByteObservations.Clone();
    public Recovered_PlayerChildC0Write[] Recovered_CopySourceWrites() => writes.ToArray();
    public Recovered_PlayerChildC0Step[] Recovered_CopySourceSteps() => (Recovered_PlayerChildC0Step[])steps.Clone();
}
