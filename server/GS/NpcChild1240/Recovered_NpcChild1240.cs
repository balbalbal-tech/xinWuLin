namespace Jianxia2.Server.GS.Actors;

public enum Recovered_Child1240ValueKind { Constant, ThisRelative }
public readonly record struct Recovered_Child1240Write(int SourceSite, int Offset, int Width, Recovered_Child1240ValueKind Kind, int Value);
public readonly record struct Recovered_Child1240Step(int SourceSite, int TargetEntry, int ThisOffset);
public readonly record struct Recovered_Child1240ScalarByte(int Offset, byte? Value);

/// <summary>Normal fresh 0x5e0904 component. Only the bounded [0,0xa2) prefix is
/// represented; source type/sizeof and reused/nonempty reset/destruction are not inferred.</summary>
public sealed class Recovered_NpcChild1240
{
    public const int RepresentedExtent = 0xa2;
    public Recovered_FreshTreeHeader TreeAt18 { get; }
    public Recovered_FreshTreeHeader TreeAt48 { get; }
    private readonly byte?[] scalar = new byte?[RepresentedExtent];
    private readonly List<Recovered_Child1240Write> writes = [];
    private readonly List<Recovered_Child1240Step> steps = [];
    private Recovered_NpcChild1240()
    {
        steps.Add(new(0x5e091e, 0x5e8802, 0x18));
        TreeAt18 = Recovered_FreshTreeHeader.Recovered_ConstructAt5e8802();
        TreeConstructorWrites(0x18);
        steps.Add(new(0x5e092e, 0x5e8802, 0x48));
        TreeAt48 = Recovered_FreshTreeHeader.Recovered_ConstructAt5e8802();
        TreeConstructorWrites(0x48);
        steps.Add(new(0x5e093a, 0x5e2022, 0));
        ScalarZero(0x5e2032, 8, 4); ScalarZero(0x5e203d, 12, 4); ScalarZero(0x5e2048, 16, 1);
        ScalarZero(0x5e2050, 0, 4); ScalarZero(0x5e205a, 4, 4);
        ScalarZero(0x5e2076, 0x78, 12); ScalarZero(0x5e2092, 0x84, 12);
        ScalarZero(0x5e20ae, 0x90, 12); ScalarZero(0x5e20ca, 0x9c, 6);
        steps.Add(new(0x5e094a, 0x5e889a, 0x48)); FreshClearSameHeader(TreeAt48, 0x48);
        steps.Add(new(0x5e095a, 0x5e889a, 0x18)); FreshClearSameHeader(TreeAt18, 0x18);
    }
    public static Recovered_NpcChild1240 Recovered_ConstructAt5e0904() => new();
    private void TreeConstructorWrites(int offset)
    {
        Store(0x5e9151, offset+8, 4, 0); Store(0x5e915c, offset+0x10, 8, 0);
        Store(0x5e9168, offset+0x18, 8, 0); Store(0x5e9174, offset+0x20, 8, 0);
        Store(0x5e9180, offset+0x28, 8, 0); Store(0x5e9a6a, offset+8, 4, 0);
        Store(0x5e9a75, offset+0x10, 8, 0); Store(0x5e9a89, offset+0x18, 8, offset+8, true);
        Store(0x5e9a99, offset+0x20, 8, offset+8, true);
    }
    private void FreshClearSameHeader(Recovered_FreshTreeHeader header, int offset)
    {
        // No publication/mutation window. The exact prior constructor establishes null root;
        // 0x5e8bac skips node destruction. These four stores repeat the same held identities.
        // The immutable header already has these values; record the actual later write order.
        // This private operation is not an arbitrary-state or nonempty clear API.
        if (header.RootAt10 is not null || header.CountAt28 != 0 ||
            !ReferenceEquals(header.LeftAt18, header.HeaderAt08) || !ReferenceEquals(header.RightAt20, header.HeaderAt08))
            throw new InvalidOperationException("NEW guard requires this internally constructed header's proved fresh facts.");
        Store(0x5e8c6e, offset+0x18, 8, offset+8, true);
        Store(0x5e8c7d, offset+0x10, 8, 0);
        Store(0x5e8c9f, offset+0x20, 8, offset+8, true);
        Store(0x5e8ca6, offset+0x28, 8, 0);
    }
    private void Store(int site, int offset, int width, int value, bool relative = false) =>
        writes.Add(new(site, offset, width, relative ? Recovered_Child1240ValueKind.ThisRelative : Recovered_Child1240ValueKind.Constant, value));
    private void ScalarZero(int site, int offset, int width)
    { Array.Fill<byte?>(scalar, 0, offset, width); Store(site, offset, width, 0); }
    public byte? Recovered_ReadScalarByte(int offset)
    {
        if (offset < 0 || offset >= RepresentedExtent) throw new ArgumentOutOfRangeException(nameof(offset));
        if (offset is >= 0x18 and < 0x78) throw new ArgumentException("Typed tree state is not a raw native byte observation.", nameof(offset));
        return scalar[offset];
    }
    public Recovered_Child1240ScalarByte[] Recovered_CopyScalarObservations() => Enumerable.Range(0,RepresentedExtent)
        .Where(i=>i<0x18 || i>=0x78).Select(i=>new Recovered_Child1240ScalarByte(i,scalar[i])).ToArray();
    public int[] Recovered_CopyUnwrittenByteOffsets() => Enumerable.Range(0x11,7)
        .Concat(Enumerable.Range(0x18,8)).Concat(Enumerable.Range(0x24,4))
        .Concat(Enumerable.Range(0x48,8)).Concat(Enumerable.Range(0x54,4)).ToArray();
    public Recovered_Child1240Write[] Recovered_CopySourceWrites() => writes.ToArray();
    public Recovered_Child1240Step[] Recovered_CopySourceSteps() => steps.ToArray();
}

/// <summary>Only the two consecutive source-order prerequisites at NPC+1228 and +1240.
/// Neither an NPC constructor facade nor a pool/block readiness grant.</summary>
public sealed class Recovered_NpcChildren1228And1240
{
    public Recovered_FreshVectorHeader VectorAt1228 { get; }
    public Recovered_NpcChild1240 ChildAt1240 { get; }
    private Recovered_NpcChildren1228And1240()
    {
        VectorAt1228 = Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a();
        ChildAt1240 = Recovered_NpcChild1240.Recovered_ConstructAt5e0904();
    }
    public static Recovered_NpcChildren1228And1240 Recovered_ConstructSourceOrder() => new();
}
