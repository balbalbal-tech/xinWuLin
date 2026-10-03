using System.Buffers.Binary;
using Jianxia2.Server.GS.IntrusiveLists;

namespace Jianxia2.Server.GS.Actors;

/// <summary>The public factory owns 60633c construction immediately followed by the proved
/// fresh-only 606ee2 path. The reviewed internal composition path instead retains the same
/// unexposed constructed instance across other NPC siblings before reset. Neither path accepts
/// a public freshness token or supplies arbitrary-state cleanup.</summary>
public sealed class Recovered_FreshAttributeReset
{
    public const int RepresentedExtent = Recovered_AttributeConstruction.RepresentedExtent;
    private readonly Recovered_AttributeConstruction constructed;
    private readonly byte?[] scalarBytes = new byte?[RepresentedExtent];
    private readonly bool[] uncontained = new bool[RepresentedExtent];
    private readonly List<Recovered_AttributeResetStep> order = [];
    public IReadOnlyDictionary<int, Recovered_FreshTreeHeader> Trees => constructed.Trees;
    public IReadOnlyDictionary<int, Recovered_FreshVectorHeader> Vectors => constructed.Vectors;
    public IReadOnlyDictionary<int, Recovered_DualSentinelList> IntrusiveLists => constructed.IntrusiveLists;
    public Recovered_FreshCircularHeader CircularHeaderAt890 => constructed.CircularHeaderAt890;
    public Recovered_FreshAttributeEventChild EventChildAtA70 => constructed.EventChildAtA70;
    public bool OwnerAtA90IsKnown => constructed.OwnerAtA90IsKnown;
    public object? OwnerAtA90 => constructed.OwnerAtA90;

    private Recovered_FreshAttributeReset() : this(Recovered_AttributeConstruction.Recovered_ConstructAt60633c()) { }

    private Recovered_FreshAttributeReset(Recovered_AttributeConstruction unexposedConstruction)
    {
        constructed = unexposedConstruction;
        foreach (var x in constructed.Recovered_CopyScalarObservations())
        { uncontained[x.Offset] = true; scalarBytes[x.Offset] = x.Value; }
        ApplyUnexposedFreshPath();
    }
    public static Recovered_FreshAttributeReset Recovered_ConstructAt60633cThenResetAt606ee2() => new();

    // Only the isolated full-constructor assembly is a friend. Its private builder creates
    // and holds this instance through all intervening siblings before calling here. No
    // public freshness token, arbitrary-state cleanup or external callback is introduced.
    internal static Recovered_FreshAttributeReset Recovered_ResetUnpublishedSameInstanceAt606ee2(
        Recovered_AttributeConstruction unexposedConstruction)
    {
        ArgumentNullException.ThrowIfNull(unexposedConstruction);
        return new(unexposedConstruction);
    }
    internal bool Recovered_HoldsSameConstruction(Recovered_AttributeConstruction value) =>
        ReferenceEquals(constructed, value);


    private static void Require(bool condition)
    { if (!condition) throw new InvalidOperationException("Published fresh-construction invariant changed."); }
    private void Step(int site, int entry, int offset, string operation) => order.Add(new(site, entry, offset, operation));
    private void EmptyList(int site, int offset)
    {
        // Calls the same proved source query. No unlink/destructor or callback is suppressed for a nonempty input.
        // This private state was constructed internally and has never escaped this factory.
        Require(IntrusiveLists[offset].Recovered_FirstAt4f23a8() is null);
        Step(site, 0x4f23a8, offset, "empty dual-sentinel query");
    }
    private void RetainFreshTree(int site, int entry, int offset)
    {
        var t = Trees[offset];
        Require(t.RootAt10 is null && t.CountAt28 == 0 && t.DwordAt08 == 0 &&
            ReferenceEquals(t.LeftAt18, t.HeaderAt08) && ReferenceEquals(t.RightAt20, t.HeaderAt08));
        // Source erase receives null, so no node work occurs. It then writes left=self, root=null,
        // right=self, count=0 in that order. These equal the held immutable fresh fields; preserve
        // this very same header/sentinel instance. Padding and raw DWORD+8 are not rewritten by clear.
        Step(site, entry, offset, "null-root erase then same-header link/count writes");
    }
    private void RetainFreshVector(int site, int entry, int offset)
    {
        var v = Vectors[offset];
        Require(v.PointerAt00 is null && v.PointerAt08 is null && v.PointerAt10 is null);
        // The entire actual destroy-range helper chain is audited down to its empty leaf body.
        // Source stores end=begin (both null); capacity pointer is not cleared or deallocated.
        Step(site, entry, offset, "closed range helper then end=begin");
    }
    private void Fill(int site, int offset, int length)
    {
        Require(offset >= 0 && length >= 0 && offset <= RepresentedExtent - length);
        for (int i = offset; i < offset + length; i++) { Require(uncontained[i]); scalarBytes[i] = 0; }
        Step(site, 0x44b268, offset, $"zero {length} bytes");
    }
    private void Dword(int site, int offset, int value)
    {
        Span<byte> bytes = stackalloc byte[4]; BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        for (int i = 0; i < 4; i++) { Require(uncontained[offset+i]); scalarBytes[offset+i] = bytes[i]; }
        Step(site, 0, offset, $"int32 {value}");
    }
    private void ApplyUnexposedFreshPath()
    {
        // 606efb -> 60df58(this, 1), including the repeated clears later in the root.
        Step(0x606efb, 0x60df58, 0, "prerequisite flag=1");
        EmptyList(0x60e02a, 0xa98);
        RetainFreshTree(0x60e050, 0x617172, 0xbe8);
        RetainFreshTree(0x60e062, 0x4f3a26, 0xb88);
        RetainFreshTree(0x60e074, 0x4f3a26, 0xbb8);
        RetainFreshTree(0x60e086, 0x616e64, 0x900);
        RetainFreshTree(0x60e098, 0x61718c, 0xcd8);
        EmptyList(0x606fbc, 0xac8); EmptyList(0x607089, 0xb58);
        Fill(0x6070b3, 0, 0x7cc); Dword(0x6070bc, 0x2f8, 10);
        RetainFreshTree(0x6070d3, 0x4f3a26, 0xb88); RetainFreshTree(0x6070e5, 0x4f3a26, 0xbb8);
        RetainFreshTree(0x6070f7, 0x4f3a26, 0x7d0); RetainFreshTree(0x607109, 0x4f3a26, 0x800);
        RetainFreshTree(0x60711b, 0x4f3a26, 0x830); RetainFreshTree(0x60712d, 0x4f3a26, 0x860);
        Require(ReferenceEquals(CircularHeaderAt890.LinkAt00, CircularHeaderAt890.Sentinel) &&
            ReferenceEquals(CircularHeaderAt890.LinkAt08, CircularHeaderAt890.Sentinel));
        // 4c0194's first iteration condition is false; 4c0d8c rewrites the same two self links.
        Step(0x60713f, 0x4f4ace, 0x890, "self-ring excludes node body then same self-link writes");
        RetainFreshVector(0x607151, 0x4f5034, 0x8a0); RetainFreshVector(0x607163, 0x4f5034, 0x8b8);
        RetainFreshVector(0x607175, 0x4f5034, 0x8d0); RetainFreshVector(0x607187, 0x616e40, 0x8e8);
        RetainFreshTree(0x607199, 0x616e64, 0x900);
        RetainFreshTree(0x6071ab, 0x616e7e, 0x930); RetainFreshTree(0x6071bd, 0x616e7e, 0x960);
        RetainFreshTree(0x6071cf, 0x616e7e, 0x990);
        Dword(0x6071d8, 0x9c0, 0); Dword(0x6071e6, 0x9c4, 0);
        Fill(0x607207, 0x9c8, 4); Fill(0x607223, 0xc18, 0x40); Fill(0x60723f, 0xc58, 0x50);
        Fill(0x60725b, 0xca8, 0x2c); Fill(0x607277, 0xb28, 0x28);
        Dword(0x607280, 0xb50, 0); Dword(0x60728e, 0xb54, -10);
        RetainFreshTree(0x6072a5, 0x616e98, 0xa30);
        RetainFreshTree(0x6072b7, 0x616e26, 0x9d0); RetainFreshTree(0x6072c9, 0x616e26, 0xa00);
        Require(uncontained[0xcd4]); scalarBytes[0xcd4] = 1; Step(0x6072d2, 0, 0xcd4, "byte 1");
        Dword(0x6072dd, 0xa60, -1); Dword(0x6072eb, 0xa64, 0); Dword(0x6072f9, 0xa68, 0);
        Require(EventChildAtA70.OwnerAt10IsKnown && EventChildAtA70.OwnerAt10 is null);
        // b17292 takes its actual early-return edge. No event counter, ring, or root owner write.
        Step(0x607310, 0xb1727a, 0xa70, "null event owner early return");
    }
    public byte? Recovered_ReadUncontainedByte(int offset)
    {
        if (offset < 0 || offset >= RepresentedExtent) throw new ArgumentOutOfRangeException(nameof(offset));
        if (!uncontained[offset]) throw new ArgumentException("Read typed child state instead of native pointer bytes.", nameof(offset));
        return scalarBytes[offset];
    }
    public Recovered_AttributeScalarByte[] Recovered_CopyScalarObservations() => Enumerable.Range(0, RepresentedExtent)
        .Where(i => uncontained[i]).Select(i => new Recovered_AttributeScalarByte(i, scalarBytes[i])).ToArray();
    public Recovered_AttributeChildStep[] Recovered_CopyConstructionOrder() => constructed.Recovered_CopyConstructionOrder();
    public Recovered_AttributeResetStep[] Recovered_CopyResetOrder() => order.ToArray();
}

/// <summary>Owned source boundary observation, not a native callable pointer or readiness token.</summary>
public readonly record struct Recovered_AttributeResetStep(int SourceSite, int SourceEntry, int Offset, string Operation);
