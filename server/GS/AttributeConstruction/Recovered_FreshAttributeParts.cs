namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW managed identity for a source circular header, never a native address.</summary>
public sealed class Recovered_CircularSentinel { internal Recovered_CircularSentinel() { } }

/// <summary>Fresh 16-byte shape: two initial null words, then both point to this same header.
/// Does not implement list insertion, destruction or the contained value's ownership.</summary>
public sealed class Recovered_FreshCircularHeader
{
    /// <summary>Fixed a8c3ee closure; separately proved null/null/self/self writes.</summary>
    public static Recovered_FreshCircularHeader Recovered_ConstructAtA8c3ee() => new(0xa8c3ee);
    /// <summary>Fixed a2c1ca closure: independently matched null/null/self/self writes.</summary>
    public static Recovered_FreshCircularHeader Recovered_ConstructAtA2c1ca() => new(0xa2c1ca);
    /// <summary>Fixed abf088 closure: complete null/null/self/self initialization.</summary>
    public static Recovered_FreshCircularHeader Recovered_ConstructAtAbf088() => new(0xabf088);
    public int SourceConstructorEntry { get; }
    public Recovered_CircularSentinel Sentinel { get; }
    private readonly Recovered_CircularSentinel? linkAt00;
    private readonly Recovered_CircularSentinel? linkAt08;
    public Recovered_CircularSentinel LinkAt00 => linkAt00!;
    public Recovered_CircularSentinel LinkAt08 => linkAt08!;
    internal Recovered_FreshCircularHeader(int provenSourceEntry)
    {
        SourceConstructorEntry = provenSourceEntry; Sentinel = new();
        linkAt00 = null; linkAt08 = null;
        linkAt00 = Sentinel; linkAt08 = Sentinel;
    }
}

/// <summary>Fresh vector-shaped state with exactly three witnessed null pointer words.
/// Source element/value types and nonempty destruction are not inferred from this shape.</summary>
public sealed class Recovered_FreshVectorHeader
{
    /// <summary>Three separately proved fixed three-null-word construction closures.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAtA8c3d4() => new(0xa8c3d4);
    public static Recovered_FreshVectorHeader Recovered_ConstructAt4f3b66() => new(0x4f3b66);
    public static Recovered_FreshVectorHeader Recovered_ConstructAt4f3bee() => new(0x4f3bee);
    /// <summary>Fixed 988a88 closure: exactly three witnessed null pointer words.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt988a88() => new(0x988a88);
    public static Recovered_FreshVectorHeader Recovered_ConstructAt4f6aee() => new(0x4f6aee);
    public int SourceConstructorEntry { get; }
    public object? PointerAt00 { get; }
    public object? PointerAt08 { get; }
    public object? PointerAt10 { get; }
    /// <summary>Actual standalone 0x4f501a closure; creates a new header, not an attribute-owned child.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt4f501a() => new(0x4f501a);
    /// <summary>Independently proved three-null-word closure used at Player+0xc8.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt6379d0() => new(0x6379d0);
    /// <summary>Independently proved three-null-word closure used at Player+0xf0.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt6379ea() => new(0x6379ea);
    /// <summary>Independently proved three-null-word closure used in CMemberTongInfo+0x78.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt82eca4() => new(0x82eca4);
    /// <summary>Independently proved three-null-word closure used at Player+0x2e0.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt4f4032() => new(0x4f4032);
    internal Recovered_FreshVectorHeader(int provenSourceEntry)
    {
        SourceConstructorEntry = provenSourceEntry;
        PointerAt00 = null; PointerAt08 = null; PointerAt10 = null;
    }
}

/// <summary>Full normal write set of event child constructor 0xb171b8, not event execution/cleanup.</summary>
public sealed class Recovered_FreshAttributeEventChild
{
    public Recovered_FreshCircularHeader HeaderAt00 { get; }
    public uint DwordAt18 { get; }
    public bool OwnerAt10IsKnown => true;
    public object? OwnerAt10 { get; }
    internal Recovered_FreshAttributeEventChild()
    {
        HeaderAt00 = new(0xb1e950);
        DwordAt18 = 0;
        OwnerAt10 = null; // source writes DWORD before owner
    }
    public byte?[] Recovered_CopyUnwrittenPadding1cTo1f() => new byte?[4];
}

/// <summary>Source entry and offset remain distinct even for independently proved identical fresh shapes.</summary>
public readonly record struct Recovered_AttributeChildStep(int Offset, int SourceConstructorEntry, int RepresentedExtent, string Shape);
public readonly record struct Recovered_AttributeScalarByte(int Offset, byte? Value);
