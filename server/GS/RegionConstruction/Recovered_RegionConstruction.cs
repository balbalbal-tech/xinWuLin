using System.Buffers.Binary;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.Maps;

namespace Jianxia2.Server.GS.RegionConstruction;

// BEGIN region-member-loading additive source operations
public sealed class Recovered_RegionObservedReadException(int sourceReadAddress, string message) : InvalidOperationException(message)
{
    public int SourceReadAddress { get; } = sourceReadAddress;
}
// END region-member-loading exception

public enum Recovered_RegionByteEvidence
{
    Unknown, ExplicitPreconstructorObservation, ConstructorWrite,
    TypedNodeSlot, ResetWrite, ExplicitGridLoadDecision, CoordinateAssignmentWrite, ArrayIndexAssignmentWrite, NeighborIndexAssignmentWrite, MemberLoaderWrite
}
public readonly record struct Recovered_RegionByteObservation(byte? Value, Recovered_RegionByteEvidence Evidence);
public enum Recovered_RegionGridApplyStatus { Applied, NewUnsupportedUnknownRetainedBarrier, NewUnsupportedUnknownRetainedMapTrap }
public readonly record struct Recovered_RegionGridApplication(Recovered_RegionGridApplyStatus Status,
    bool BarrierPriorUsed, bool MapTrapPriorUsed, bool IrrelevantBarrierPlaceholderUsed,
    bool IrrelevantMapTrapPlaceholderUsed);

/// <summary>Pure original 32-bit slot arithmetic. The displacement is a signed relative
/// quantity, never a valid native pointer or permission to access a managed array.</summary>
public readonly record struct Recovered_RegionSlotArithmetic(int RegionXForEsi, int RegionYForEdx,
    int IndexBitsForDword00, long SignedRegionByteDisplacement);

/// <summary>NEW bounded-loop result, not a native function return or world-ready status.</summary>
public enum Recovered_RegionNeighborStatus { AppliedEightStores, NewUnsupportedUnknownPackedNeighbor }
public readonly record struct Recovered_RegionNeighborAssignment(Recovered_RegionNeighborStatus Status, int? UnknownPackedSlot);

/// <summary>Actual owned fresh region state for the complete normal ctor at0x6cdbfc.
/// This type is not a ready world/region manager. No file presence, entity callback,
/// native ABI pointer, or original C++ class name is inferred.</summary>
public sealed class Recovered_RegionConstructionState
{
    // Proved by the original array's add r15,1f88 at0x6da94e.
    public const int SourceExtent = 0x1f88;
    private readonly byte[] storage;
    private readonly Recovered_RegionByteEvidence[] evidence;
    public Recovered_DualSentinelList ListAt08 { get; }
    public Recovered_DualSentinelList ListAt38 { get; }
    public Recovered_DualSentinelList ListAt68 { get; }
    public Recovered_DualSentinelList ListAt98 { get; }
    public Recovered_DualSentinelList ListAtC8 { get; }
    public Recovered_DualSentinelList ListAtF8 { get; }

    private Recovered_RegionConstructionState(byte[] bytes, Recovered_RegionByteEvidence[] observations)
    {
        storage = bytes; evidence = observations;
        // Full source normal call order, not six aliases to one list.
        ListAt08 = Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
        ListAt38 = Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
        ListAt68 = Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
        ListAt98 = Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
        ListAtC8 = Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
        ListAtF8 = Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
        // Slot identities/null relationships live in those typed nodes, never integer pointers.
        Array.Fill(evidence, Recovered_RegionByteEvidence.TypedNodeSlot, 8, 6 * 0x30);
        WriteDword(0, uint.MaxValue, Recovered_RegionByteEvidence.ConstructorWrite);
        WriteDword(4, uint.MaxValue, Recovered_RegionByteEvidence.ConstructorWrite);
        WriteDword(0x1f80, 0, Recovered_RegionByteEvidence.ConstructorWrite);
        WriteDword(0x1f70, 0, Recovered_RegionByteEvidence.ConstructorWrite);
        WriteDword(0x1f74, 0, Recovered_RegionByteEvidence.ConstructorWrite);
        WriteDword(0x1f78, 0, Recovered_RegionByteEvidence.ConstructorWrite);
        Clear(0x128, 0x20, Recovered_RegionByteEvidence.ConstructorWrite);
        Clear(0x1170, 0x200, Recovered_RegionByteEvidence.ConstructorWrite);
        Clear(0x1370, 0x200, Recovered_RegionByteEvidence.ConstructorWrite);
        Clear(0x1570, 0x200, Recovered_RegionByteEvidence.ConstructorWrite);
        Clear(0x1770, 0x800, Recovered_RegionByteEvidence.ConstructorWrite);
        WriteDword(0x1f7c, 0, Recovered_RegionByteEvidence.ConstructorWrite);
        Clear(0x970, 0x800, Recovered_RegionByteEvidence.ConstructorWrite);
        // No write to0x170..0x96f,0x148..0x16f,0x1f84..0x1f87.
    }

    public static Recovered_RegionConstructionState Recovered_ConstructAt6cdbfc()
        => new(new byte[SourceExtent], new Recovered_RegionByteEvidence[SourceExtent]);

    /// <summary>NEW explicit observation of storage BEFORE normal construction. The caller
    /// must provide all bytes; they are copied. No managed-zero or allocator assumption.</summary>
    public static Recovered_RegionConstructionState Recovered_ConstructWithObservedStorageAt6cdbfc(ReadOnlySpan<byte> explicitPreconstructorStorage)
    {
        RequireExtent(explicitPreconstructorStorage.Length);
        return new(explicitPreconstructorStorage.ToArray(),
            Enumerable.Repeat(Recovered_RegionByteEvidence.ExplicitPreconstructorObservation, SourceExtent).ToArray());
    }

    public int RawDwordAt00 => unchecked((int)ReadRequiredUInt32(0));
    public int RawDwordAt04 => unchecked((int)ReadRequiredUInt32(4));
    // Semantic alias independently proved by getter69b9ec and active-update branch6d97ca.
    public int Recovered_ActivationAt69b9ec() => unchecked((int)ReadRequiredUInt32(0x1f80));

    public Recovered_RegionByteObservation ReadByteObservation(int offset)
    {
        CheckRange(offset, 1);
        var kind = evidence[offset];
        return new(kind is Recovered_RegionByteEvidence.Unknown or Recovered_RegionByteEvidence.TypedNodeSlot ? null : storage[offset], kind);
    }
    public Recovered_RegionByteObservation[] CopyByteObservations()
    {
        var result = new Recovered_RegionByteObservation[SourceExtent];
        for (var i = 0; i < result.Length; i++) result[i] = ReadByteObservation(i);
        return result;
    }
    public bool TryReadUInt32(int offset, out uint value)
    {
        CheckRange(offset, 4); value = 0;
        for (var i = offset; i < offset + 4; i++)
            if (evidence[i] is Recovered_RegionByteEvidence.Unknown or Recovered_RegionByteEvidence.TypedNodeSlot) return false;
        value = BinaryPrimitives.ReadUInt32LittleEndian(storage.AsSpan(offset, 4)); return true;
    }

    /// <summary>Complete normal function6cde00: eleven DWORD stores in source order,
    /// then return1. All integer inputs preserve the original modulo32-bit behavior.</summary>
    public int Recovered_AssignCoordinatesAt6cde00(int regionX, int regionY)
    {
        WriteDword(4, PackLow16(regionX, regionY), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x168, unchecked((uint)(regionX << 9)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x16c, unchecked((uint)(regionY << 10)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x148, PackLow16(regionX, unchecked(regionY + 1)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x14c, PackLow16(unchecked(regionX - 1), unchecked(regionY + 1)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x150, PackLow16(unchecked(regionX - 1), regionY), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x154, PackLow16(unchecked(regionX - 1), unchecked(regionY - 1)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x158, PackLow16(regionX, unchecked(regionY - 1)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x15c, PackLow16(unchecked(regionX + 1), unchecked(regionY - 1)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x160, PackLow16(unchecked(regionX + 1), regionY), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        WriteDword(0x164, PackLow16(unchecked(regionX + 1), unchecked(regionY + 1)), Recovered_RegionByteEvidence.CoordinateAssignmentWrite);
        return 1;
    }

    /// <summary>Pure arithmetic slice of the original caller afterf55fa3 returns. Raw
    /// width/left/top are explicit inputs; no rectangle validity or array presence is assumed.</summary>
    public static Recovered_RegionSlotArithmetic Recovered_CalculateSlotAt6daa1e(
        int widthAt20, int leftAt2c, int topAt30, int columnAtLocal48, int rowAtLocal44)
    {
        int index = unchecked(widthAt20 * rowAtLocal44 + columnAtLocal48);
        return new(unchecked(leftAt2c + columnAtLocal48), unchecked(topAt30 + rowAtLocal44),
            index, (long)index * SourceExtent);
    }

    /// <summary>Exact isolated caller store6daabd. It does not validate an array index,
    /// imply membership, execute preceding calls, or mark a world ready.</summary>
    public void Recovered_StoreArrayIndexAt6daabd(int indexBits)
        => WriteDword(0, unchecked((uint)indexBits), Recovered_RegionByteEvidence.ArrayIndexAssignmentWrite);

    /// <summary>Finite original loop6daacb..6dac01. Explicit raw world fields are not
    /// validated rectangle/array metadata. NEW preflight refuses any unknown input plane
    /// byte before writes; the source itself would read its storage without that safeguard.</summary>
    public Recovered_RegionNeighborAssignment Recovered_AssignNeighborIndicesAt6daacb(
        int widthAt20, int heightAt24, int leftAt2c, int topAt30)
    {
        Span<uint> packed = stackalloc uint[8];
        for (var slot = 0; slot < 8; slot++)
            if (!TryReadUInt32(0x148 + slot * 4, out packed[slot]))
                return new(Recovered_RegionNeighborStatus.NewUnsupportedUnknownPackedNeighbor, slot);
        for (var slot = 0; slot < 8; slot++)
        {
            // Native SUB CX,AX narrows before the later signed16 comparisons/sign-extension.
            int dx = unchecked((short)((ushort)packed[slot] - (ushort)leftAt2c));
            int dy = unchecked((short)((ushort)(packed[slot] >> 16) - (ushort)topAt30));
            int index = dx < 0 || dy < 0 || dx >= widthAt20 || dy >= heightAt24
                ? -1 : unchecked(dy * widthAt20 + dx);
            WriteDword(0x128 + slot * 4, unchecked((uint)index), Recovered_RegionByteEvidence.NeighborIndexAssignmentWrite);
        }
        return new(Recovered_RegionNeighborStatus.AppliedEightStores, null);
    }

    private static uint PackLow16(int x, int y) => unchecked(((uint)y << 16) | (uint)(ushort)x);

    /// <summary>Separate source reset at6cdd74. Does not reconstruct lists, load files,
    /// clear Barrier/MapTrap, assign coordinates, or reset activation.</summary>
    public void Recovered_ResetAt6cdd74()
    {
        Clear(0x1170, 0x200, Recovered_RegionByteEvidence.ResetWrite);
        Clear(0x1370, 0x200, Recovered_RegionByteEvidence.ResetWrite);
        Clear(0x1570, 0x200, Recovered_RegionByteEvidence.ResetWrite);
        Clear(0x1770, 0x800, Recovered_RegionByteEvidence.ResetWrite);
        WriteDword(0x1f7c, 0, Recovered_RegionByteEvidence.ResetWrite);
    }

    /// <summary>Owned projection of the same complete reset on explicitly observed arbitrary
    /// storage. Other bytes are opaque and preserved; this does not import pointer objects.</summary>
    public static byte[] Recovered_CopyAndResetObservedStorageAt6cdd74(ReadOnlySpan<byte> explicitStorage)
    {
        RequireExtent(explicitStorage.Length);
        var result = explicitStorage.ToArray();
        result.AsSpan(0x1170, 0x200).Clear();
        result.AsSpan(0x1370, 0x200).Clear();
        result.AsSpan(0x1570, 0x200).Clear();
        result.AsSpan(0x1770, 0x800).Clear();
        result.AsSpan(0x1f7c, 4).Clear();
        return result;
    }

    /// <summary>NEW explicit adapter to the frozen RegionGrid decision. No lookup/miss is
    /// inferred. Unknown retained fields fail without changing state. Zero placeholders are
    /// used only for fields the proved decision wholly replaces/clears.</summary>
    public Recovered_RegionGridApplication ApplyExplicitGridDecision(Recovered_RegionGridLoadDecision decision)
    {
        ArgumentNullException.ThrowIfNull(decision);
        bool haveBarrier = TryCopyField(0x170, out var barrier), haveTrap = TryCopyField(0x970, out var trap);
        bool useBarrier = decision.BarrierAt170 == Recovered_GridWrite.Retain;
        bool useTrap = decision.TrapAt970 == Recovered_GridWrite.Retain;
        var support = EvaluateManagedGridProjectionSupport(decision, haveBarrier, haveTrap);
        if (support != Recovered_RegionGridApplyStatus.Applied) return new(support, false, false, false, false);
        var prior = new Recovered_RegionGridSnapshot(barrier, trap);
        var result = decision.Apply(prior); // Full projection succeeds before held state changes.
        var nextBarrier = useBarrier ? null : result.CopyBarrierAt170();
        var nextTrap = useTrap ? null : result.CopyTrapAt970();
        if (nextBarrier is not null) WriteField(0x170, nextBarrier);
        if (nextTrap is not null) WriteField(0x970, nextTrap);
        return new(Recovered_RegionGridApplyStatus.Applied, useBarrier, useTrap, !haveBarrier, !haveTrap);
    }

    /// <summary>NEW adapter admission, not an original loader result. Refusal does NOT mean
    /// the original loader made no writes: an independent Clear may already be source-proved.
    /// This adapter cannot project a retained unknown plane through concrete-prior RegionGrid.</summary>
    public static Recovered_RegionGridApplyStatus EvaluateManagedGridProjectionSupport(
        Recovered_RegionGridLoadDecision decision, bool barrierKnown, bool mapTrapKnown)
    {
        ArgumentNullException.ThrowIfNull(decision);
        if (decision.BarrierAt170 == Recovered_GridWrite.Retain && !barrierKnown)
            return Recovered_RegionGridApplyStatus.NewUnsupportedUnknownRetainedBarrier;
        if (decision.TrapAt970 == Recovered_GridWrite.Retain && !mapTrapKnown)
            return Recovered_RegionGridApplyStatus.NewUnsupportedUnknownRetainedMapTrap;
        return Recovered_RegionGridApplyStatus.Applied;
    }

    public bool TryCopyGridSnapshot(out Recovered_RegionGridSnapshot? snapshot)
    {
        bool barrierKnown = TryCopyField(0x170, out var barrier), trapKnown = TryCopyField(0x970, out var trap);
        snapshot = barrierKnown && trapKnown ? new(barrier, trap) : null;
        return snapshot is not null;
    }
    /// <summary>Null means unknown input state, never a fabricated original return code.</summary>
    public int? QueryKnownStaticBarrier(int x, int y, int withinCellX, int withinCellY)
    {
        CheckCell(x, y);
        return TryReadUInt32(0x170 + (x * 32 + y) * 4, out var raw)
            ? Recovered_RegionGrid.EvaluateStaticBarrier(raw, withinCellX, withinCellY) : null;
    }
    /// <summary>Original6cf6ca returns0 for out-of-range coordinates without reading a cell.</summary>
    public uint? ReadKnownMapTrap(int x, int y)
    {
        if (x < 0 || x >= 16 || y < 0 || y >= 32) return 0;
        return TryReadUInt32(0x970 + (x * 32 + y) * 4, out var value) ? value : null;
    }

    // BEGIN region-member-loading additive source operations
    /// <summary>Exact short-positive-member memset at6ce05c; MapTrap and other knowledge stay unchanged.</summary>
    public void Recovered_ClearShortMemberBarrierAt6ce05c()
        => Clear(0x170, 0x800, Recovered_RegionByteEvidence.MemberLoaderWrite);

    /// <summary>Complete6ce2e8 over an explicit complete-read observation. Native short reads
    /// are not reconstructed: a short observed payload is NEW unsupported before this copy.</summary>
    public int Recovered_LoadObservedBarrierAt6ce2e8(bool streamPresent, uint declaredSize, ReadOnlySpan<byte> observedBytesAtStreamPosition)
    {
        if (!streamPresent || declaredSize != 2048)
        {
            Clear(0x170, 0x800, Recovered_RegionByteEvidence.MemberLoaderWrite);
            return 0;
        }
        if (observedBytesAtStreamPosition.Length < 2048)
            throw new Recovered_RegionObservedReadException(0x6ce353, "NEW unsupported: full2048-byte Barrier read was not observed.");
        observedBytesAtStreamPosition[..2048].CopyTo(storage.AsSpan(0x170, 2048));
        Array.Fill(evidence, Recovered_RegionByteEvidence.MemberLoaderWrite, 0x170, 2048);
        return 1;
    }

    /// <summary>Complete6ce362 over explicit complete reads. Source clear precedes all tests.
    /// NEW refusal at a missing header/run preserves that clear and all earlier completed runs.</summary>
    public int Recovered_LoadObservedMapTrapAt6ce362(bool streamPresent, uint declaredSize, ReadOnlySpan<byte> observedBytesAtStreamPosition)
    {
        Clear(0x970, 0x800, Recovered_RegionByteEvidence.MemberLoaderWrite);
        if (!streamPresent || declaredSize <= 11) return 0;
        if (observedBytesAtStreamPosition.Length < 12)
            throw new Recovered_RegionObservedReadException(0x6ce3c6, "NEW unsupported: complete MapTrap header read was not observed.");
        uint count = BinaryPrimitives.ReadUInt32LittleEndian(observedBytesAtStreamPosition);
        if (12UL + (ulong)count * 8 != declaredSize) return 0;
        if (count > Recovered_RegionGrid.MaxTrapRuns)
            throw new Recovered_RegionObservedReadException(0x6ce3e7, "NEW unsupported: MapTrap run budget exceeded after source clear.");
        for (int i = 0; i < (int)count; i++)
        {
            int at = checked(12 + i * 8);
            if (at > observedBytesAtStreamPosition.Length - 8)
                throw new Recovered_RegionObservedReadException(0x6ce410, "NEW unsupported: complete MapTrap run read was not observed.");
            var run = new Recovered_MapTrapRun(observedBytesAtStreamPosition[at], observedBytesAtStreamPosition[at + 1],
                observedBytesAtStreamPosition[at + 2], observedBytesAtStreamPosition[at + 3],
                BinaryPrimitives.ReadUInt32LittleEndian(observedBytesAtStreamPosition[(at + 4)..]));
            if (!run.PassesOriginalBounds) continue;
            for (int dx = 0; dx < run.LengthX; dx++)
                WriteDword(0x970 + ((run.StartX + dx) * 32 + run.Y) * 4, run.ScriptId, Recovered_RegionByteEvidence.MemberLoaderWrite);
        }
        return 1;
    }
    // END region-member-loading additive source operations

    private bool TryCopyField(int offset, out uint[] result)
    {
        result = new uint[512];
        for (var i = 0; i < result.Length; i++)
            if (!TryReadUInt32(offset + i * 4, out result[i]))
            { Array.Clear(result); return false; }
        return true;
    }
    private void WriteField(int offset, uint[] values)
    {
        for (var i = 0; i < 512; i++) WriteDword(offset + i * 4, values[i], Recovered_RegionByteEvidence.ExplicitGridLoadDecision);
    }
    private uint ReadRequiredUInt32(int offset) => TryReadUInt32(offset, out var value) ? value
        : throw new InvalidOperationException("Required field has no numerical observation.");
    private void WriteDword(int offset, uint value, Recovered_RegionByteEvidence kind)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(storage.AsSpan(offset, 4), value);
        Array.Fill(evidence, kind, offset, 4);
    }
    private void Clear(int offset, int length, Recovered_RegionByteEvidence kind)
    { Array.Clear(storage, offset, length); Array.Fill(evidence, kind, offset, length); }
    private static void CheckCell(int x, int y)
    {
        if (x < 0 || x >= 16 || y < 0 || y >= 32)
            throw new Recovered_RegionGridException("unsafe cell index: original barrier reader has no bounds check");
    }
    private static void RequireExtent(int length)
    { if (length != SourceExtent) throw new ArgumentException("Explicit region storage must contain exactly0x1f88 bytes."); }
    private static void CheckRange(int offset, int length)
    {
        if (offset < 0 || offset > SourceExtent - length) throw new ArgumentOutOfRangeException(nameof(offset));
    }
}
