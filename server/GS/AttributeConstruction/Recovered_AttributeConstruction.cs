using System.Collections.ObjectModel;
using Jianxia2.Server.GS.IntrusiveLists;

namespace Jianxia2.Server.GS.Actors;

/// <summary>Complete normal fresh constructor 0x60633c: concrete owned child states plus uncontained bytes.
/// Does not run attribute cleanup 0x606ee2, KNpc reset, event dispatch, or materialize an actor pool block.</summary>
public sealed class Recovered_AttributeConstruction
{
    /// <summary>Extent through the last represented child, not a claimed recovered sizeof.</summary>
    public const int RepresentedExtent = 0xd38;
    private readonly byte?[] scalarBytes = new byte?[RepresentedExtent];
    private readonly bool[] contained = new bool[RepresentedExtent];
    private readonly List<Recovered_AttributeChildStep> constructionOrder = [];
    private readonly Dictionary<int, Recovered_FreshTreeHeader> trees = [];
    private readonly Dictionary<int, Recovered_FreshVectorHeader> vectors = [];
    private readonly Dictionary<int, Recovered_DualSentinelList> lists = [];
    public IReadOnlyDictionary<int, Recovered_FreshTreeHeader> Trees { get; }
    public IReadOnlyDictionary<int, Recovered_FreshVectorHeader> Vectors { get; }
    public IReadOnlyDictionary<int, Recovered_DualSentinelList> IntrusiveLists { get; }
    public Recovered_FreshCircularHeader CircularHeaderAt890 { get; private set; } = null!;
    public Recovered_FreshAttributeEventChild EventChildAtA70 { get; private set; } = null!;
    public bool OwnerAtA90IsKnown => true;
    public object? OwnerAtA90 { get; private set; }

    private Recovered_AttributeConstruction()
    {
        Trees = new ReadOnlyDictionary<int, Recovered_FreshTreeHeader>(trees);
        Vectors = new ReadOnlyDictionary<int, Recovered_FreshVectorHeader>(vectors);
        IntrusiveLists = new ReadOnlyDictionary<int, Recovered_DualSentinelList>(lists);
    }
    private void Record(int offset, int source, int extent, string shape)
    {
        // NEW internal invariant: this ctor's independently proved child regions do not overlap.
        if (offset < 0 || extent < 0 || offset > RepresentedExtent - extent)
            throw new InvalidOperationException("Invalid proved child extent.");
        for (int i = offset; i < offset + extent; i++)
            if (contained[i]) throw new InvalidOperationException("Overlapping proved child extents.");
        for (int i = offset; i < offset + extent; i++) contained[i] = true;
        constructionOrder.Add(new(offset, source, extent, shape));
    }
    private void Tree(int offset, int source)
    {
        Record(offset, source, 0x30, "tree-header");
        // Exact 4f3ebe calls reuse their implementation directly. Each other source entry has
        // its own verified normal closure and identical FRESH write set, so the same finite
        // representation is reused. No source map/value-type or nonempty-operation equivalence.
        trees.Add(offset, Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe());
    }
    private void Vector(int offset, int source)
    {
        Record(offset, source, 0x18, "three-null-pointers"); vectors.Add(offset, new(source));
    }
    private void IntrusiveList(int offset)
    {
        Record(offset, 0x4b9cfa, 0x30, "dual-KNode-sentinels");
        lists.Add(offset, Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa());
    }

    public static Recovered_AttributeConstruction Recovered_ConstructAt60633c()
    {
        var s = new Recovered_AttributeConstruction();
        // Actual source child order, not sorted by family and not a bulk zeroed native object.
        s.Tree(0x7d0, 0x4f3ebe); s.Tree(0x800, 0x4f3ebe); s.Tree(0x830, 0x4f3ebe); s.Tree(0x860, 0x4f3ebe);
        s.Record(0x890, 0x4bfcc6, 0x10, "circular-header"); s.CircularHeaderAt890 = new(0x4bfcc6);
        s.Vector(0x8a0, 0x4f501a); s.Vector(0x8b8, 0x4f501a); s.Vector(0x8d0, 0x4f501a); s.Vector(0x8e8, 0x616976);
        s.Tree(0x900, 0x6169fe); s.Tree(0x930, 0x616a96); s.Tree(0x960, 0x616a96); s.Tree(0x990, 0x616a96);
        s.Tree(0x9d0, 0x616b2e); s.Tree(0xa00, 0x616b2e); s.Tree(0xa30, 0x616bc6);
        s.Record(0xa70, 0xb171b8, 0x20, "event-child"); s.EventChildAtA70 = new();
        s.IntrusiveList(0xa98); s.IntrusiveList(0xac8); s.Tree(0xaf8, 0x616c5e); s.IntrusiveList(0xb58);
        s.Tree(0xb88, 0x4f3ebe); s.Tree(0xbb8, 0x4f3ebe); s.Tree(0xbe8, 0x4f5000);
        s.Tree(0xcd8, 0x616cf6); s.Tree(0xd08, 0x616d8e);
        for (int i = 0; i < 0x7cc; i++)
        {
            if (s.contained[i]) throw new InvalidOperationException("Source memset overlaps a child.");
            s.scalarBytes[i] = 0;
        }
        s.OwnerAtA90 = null;
        for (int i = 0xa90; i < 0xa98; i++) s.scalarBytes[i] = 0; // exact source null QWORD
        return s;
    }

    /// <summary>Container state is available through typed children; its pointer bytes are never fabricated.
    /// Unknown scalar observations are separate from symbolic/self pointers and source-unwritten padding.</summary>
    public byte? Recovered_ReadUncontainedByte(int offset)
    {
        if (offset < 0 || offset >= RepresentedExtent) throw new ArgumentOutOfRangeException(nameof(offset));
        if (contained[offset]) throw new ArgumentException("Read typed child state instead of native pointer bytes.", nameof(offset));
        return scalarBytes[offset];
    }
    public Recovered_AttributeScalarByte[] Recovered_CopyScalarObservations() =>
        Enumerable.Range(0, RepresentedExtent).Where(i => !contained[i]).Select(i => new Recovered_AttributeScalarByte(i, scalarBytes[i])).ToArray();
    public Recovered_AttributeChildStep[] Recovered_CopyConstructionOrder() => constructionOrder.ToArray();
}
