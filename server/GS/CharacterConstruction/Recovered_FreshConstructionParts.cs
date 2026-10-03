namespace Jianxia2.Server.GS.Actors;

/// <summary>Symbol-backed source virtual types. These are metadata, not callable native vtables.</summary>
public enum Recovered_SourceVirtualType { KCoreObject, KCharacter, KNode, KIndexNode }

/// <summary>NEW managed marker for one header's own native +8 sentinel. No native address is fabricated.</summary>
public sealed class Recovered_TreeHeaderSentinel
{
    internal Recovered_TreeHeaderSentinel() { }
}

/// <summary>Fresh-only tree-header construction proved independently along both source call chains.
/// No insertion, nonempty clear/destruction, allocator or full std::map implementation is provided.</summary>
public sealed class Recovered_FreshTreeHeader
{
    public Recovered_TreeHeaderSentinel HeaderAt08 { get; }
    public int DwordAt08 { get; }
    public Recovered_TreeHeaderSentinel? RootAt10 { get; }
    private readonly Recovered_TreeHeaderSentinel? leftAt18;
    private readonly Recovered_TreeHeaderSentinel? rightAt20;
    public Recovered_TreeHeaderSentinel LeftAt18 => leftAt18!;
    public Recovered_TreeHeaderSentinel RightAt20 => rightAt20!;
    public ulong CountAt28 { get; }

    private Recovered_FreshTreeHeader()
    {
        // Both allocator-constructor leaves are proved no-op. Native ctor writes count0 and
        // null links, then its header helper assigns both end links to this header's +8.
        HeaderAt08 = new();
        DwordAt08 = 0;
        RootAt10 = null;
        leftAt18 = null; rightAt20 = null;
        CountAt28 = 0;
        // Source finalizer repeats these two writes before assigning the self links.
        DwordAt08 = 0; RootAt10 = null;
        leftAt18 = HeaderAt08; rightAt20 = HeaderAt08;
    }
    public static Recovered_FreshTreeHeader Recovered_ConstructAtD8cd74() => new();
    public static Recovered_FreshTreeHeader Recovered_ConstructAt4f3ebe() => new();
    /// <summary>Independently matched fresh write sequence for 0x5e8802; no clear/reset API.</summary>
    public static Recovered_FreshTreeHeader Recovered_ConstructAt5e8802() => new();

    /// <summary>These bytes are not written anywhere in either normal ctor closure.
    /// Nullable observations avoid pretending managed zero-filled allocation proves native zeros.</summary>
    public byte?[] Recovered_CopyUnwrittenPrefix00To07() => new byte?[8];
    public byte?[] Recovered_CopyUnwrittenPadding0cTo0f() => new byte?[4];
}

/// <summary>Complete normal operation at 0xd854ce: first header, then second at relative +0x30.</summary>
public sealed class Recovered_FreshCoreChild
{
    public Recovered_FreshTreeHeader TreeAt00 { get; }
    public Recovered_FreshTreeHeader TreeAt30 { get; }
    private Recovered_FreshCoreChild()
    {
        TreeAt00 = Recovered_FreshTreeHeader.Recovered_ConstructAtD8cd74();
        TreeAt30 = Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();
    }
    public static Recovered_FreshCoreChild Recovered_ConstructAtD854ce() => new();
}

/// <summary>Exact KNode base and KIndexNode normal write set; no intrusive list operations.</summary>
public sealed class Recovered_FreshIndexNode
{
    private readonly List<Recovered_SourceVirtualType> typeTransitions = [];
    public Recovered_SourceVirtualType SourceVirtualType { get; private set; }
    public Recovered_FreshIndexNode? LinkAt08 { get; private set; }
    public Recovered_FreshIndexNode? LinkAt10 { get; private set; }
    public int? DwordAt18 { get; private set; }
    public int? DwordAt1c { get; private set; }
    private Recovered_FreshIndexNode() { }
    private void ConstructBaseAt4b9cc6()
    {
        SourceVirtualType = Recovered_SourceVirtualType.KNode; typeTransitions.Add(SourceVirtualType);
        LinkAt08 = null; LinkAt10 = null;
    }
    public static Recovered_FreshIndexNode Recovered_ConstructKNodeAt4b9cc6()
    {
        var state = new Recovered_FreshIndexNode(); state.ConstructBaseAt4b9cc6(); return state;
    }
    public static Recovered_FreshIndexNode Recovered_ConstructKIndexNodeAt4f24a4()
    {
        var state = Recovered_ConstructKNodeAt4b9cc6();
        state.SourceVirtualType = Recovered_SourceVirtualType.KIndexNode; state.typeTransitions.Add(state.SourceVirtualType);
        state.DwordAt18 = 0; state.DwordAt1c = 0;
        return state;
    }
    public Recovered_SourceVirtualType[] Recovered_CopyVirtualTypeTransitions() => typeTransitions.ToArray();
}
