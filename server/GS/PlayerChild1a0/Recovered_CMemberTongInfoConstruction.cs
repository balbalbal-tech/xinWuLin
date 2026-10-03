namespace Jianxia2.Server.GS.Actors;

public enum Recovered_PlayerChild1a0ByteKind { Unknown, Scalar, NullPointer, SymbolicVtable }
public readonly record struct Recovered_PlayerChild1a0Byte(Recovered_PlayerChild1a0ByteKind Kind, byte? RawSourceByte);
public readonly record struct Recovered_PlayerChild1a0Write(int SourceSite, int Offset, int Width,
    Recovered_PlayerChild1a0ByteKind Kind, ulong? RawConstant, string? Symbol, int SymbolAddend);
public readonly record struct Recovered_PlayerChild1a0Vtable(string Symbol, int AddressPointAddend);

/// <summary>Full bounded normal constructor effect at 0x828760. Original type
/// CMemberTongInfo is proved by vtable/RTTI; original method names/sizeof are not.
/// A standalone construction prerequisite, never a ready Player or live native object.</summary>
public sealed class Recovered_CMemberTongInfoConstruction
{
    public const string OriginalTypeName = "CMemberTongInfo";
    public const int SourceEntry = 0x828760;
    public const int SourcePlayerOffset = 0x1a0;
    public const int RepresentedExtent = 0xbc;
    public Recovered_PlayerChild1a0Vtable SourceVtable { get; }
    public Recovered_FreshVectorHeader VectorAt78 { get; }
    private readonly Recovered_PlayerChild1a0Byte[] bytes = new Recovered_PlayerChild1a0Byte[RepresentedExtent];
    private readonly List<Recovered_PlayerChild1a0Write> writes = [];

    private Recovered_CMemberTongInfoConstruction()
    {
        SourceVtable = new("_ZTV15CMemberTongInfo", 16);
        Array.Fill(bytes, new(Recovered_PlayerChild1a0ByteKind.SymbolicVtable, null), 0, 8);
        writes.Add(new(0x82877b, 0, 8, Recovered_PlayerChild1a0ByteKind.SymbolicVtable, null, SourceVtable.Symbol, 16));
        VectorAt78 = Recovered_FreshVectorHeader.Recovered_ConstructAt82eca4();
        Store(0x82f16e, 0x78, 8, 0, Recovered_PlayerChild1a0ByteKind.NullPointer);
        Store(0x82f179, 0x80, 8, 0, Recovered_PlayerChild1a0ByteKind.NullPointer);
        Store(0x82f185, 0x88, 8, 0, Recovered_PlayerChild1a0ByteKind.NullPointer);
        FillZero(0x8287a3, 0x14, 0x5d);
        Store(0x8287ac, 0xb0, 4, 0); Store(0x8287ba, 0xb4, 4, 0);
        FillZero(0x8287db, 0x90, 0x20);
        Store(0x8287e4, 0xb8, 4, 1);
        FillZero(0x828803, 8, 0xc);
    }
    private void Store(int site, int offset, int width, ulong value, Recovered_PlayerChild1a0ByteKind kind = Recovered_PlayerChild1a0ByteKind.Scalar)
    {
        for (int i=0;i<width;i++) bytes[offset+i] = new(kind, (byte)((value >> (i * 8)) & 0xff));
        writes.Add(new(site,offset,width,kind,value,null,0));
    }
    private void FillZero(int site, int offset, int width)
    {
        Array.Fill(bytes,new(Recovered_PlayerChild1a0ByteKind.Scalar,0),offset,width);
        writes.Add(new(site,offset,width,Recovered_PlayerChild1a0ByteKind.Scalar,0,null,0));
    }
    public static Recovered_CMemberTongInfoConstruction Recovered_ConstructAt828760() => new();

    /// <summary>Symbolic vptr bytes deliberately have no fabricated numeric value.
    /// Unknown means not established by this constructor. No surrounding native memory is read.</summary>
    public Recovered_PlayerChild1a0Byte Recovered_ObserveRelativeByte(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        return offset < RepresentedExtent ? bytes[offset] : default;
    }
    public Recovered_PlayerChild1a0Byte Recovered_ObservePlayerRelativeByte(int playerOffset)
    {
        if (playerOffset < 0) throw new ArgumentOutOfRangeException(nameof(playerOffset));
        return playerOffset >= SourcePlayerOffset && playerOffset < SourcePlayerOffset + RepresentedExtent
            ? bytes[playerOffset - SourcePlayerOffset] : default;
    }
    public uint DwordAtB0 => ReadKnownDword(0xb0);
    public uint DwordAtB4 => ReadKnownDword(0xb4);
    public uint DwordAtB8 => ReadKnownDword(0xb8);
    private uint ReadKnownDword(int offset) => (uint)bytes[offset].RawSourceByte!.Value |
        ((uint)bytes[offset+1].RawSourceByte!.Value << 8) |
        ((uint)bytes[offset+2].RawSourceByte!.Value << 16) |
        ((uint)bytes[offset+3].RawSourceByte!.Value << 24);
    public Recovered_PlayerChild1a0Byte[] Recovered_CopyByteObservations() => (Recovered_PlayerChild1a0Byte[])bytes.Clone();
    public Recovered_PlayerChild1a0Write[] Recovered_CopySourceWrites() => writes.ToArray();
}
