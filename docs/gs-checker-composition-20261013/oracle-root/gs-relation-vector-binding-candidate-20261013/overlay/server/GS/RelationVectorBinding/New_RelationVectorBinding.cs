using System.Buffers.Binary;
using Jianxia2.Server.GS.Slot7RelationCaller;

namespace Jianxia2.Server.GS.RelationVectorBinding;

/// <summary>NEW persistent managed representation. Tokens are unsigned labels, never
/// native/GC pointers. One initial copy establishes canonical, contiguous 132B entries;
/// no slot invocation copies, rebuilds, clears or replaces these bytes.</summary>
public sealed class New_RelationArena
{
    public const int EntryStride = 132;
    private readonly byte[] bytes;
    public ulong BeginToken { get; }
    public ulong CapacityEndToken { get; }
    public ulong Generation { get; }
    public int CapacityCount => bytes.Length / EntryStride;
    public ReadOnlyMemory<byte> Bytes => bytes;

    public New_RelationArena(ulong beginToken, ulong generation, ReadOnlySpan<byte> capacityBytes132Stride)
    {
        if (generation == 0) throw new ArgumentOutOfRangeException(nameof(generation), "NEW: generation must be nonzero.");
        if (capacityBytes132Stride.Length % EntryStride != 0)
            throw new ArgumentException("NEW: arena capacity must contain whole 132B entries.", nameof(capacityBytes132Stride));
        if (beginToken == 0 && !capacityBytes132Stride.IsEmpty)
            throw new ArgumentException("NEW: null begin may only represent an unallocated empty arena.", nameof(beginToken));
        if ((ulong)capacityBytes132Stride.Length > ulong.MaxValue - beginToken)
            throw new ArgumentOutOfRangeException(nameof(beginToken), "NEW: token extent may not wrap.");
        BeginToken = beginToken; Generation = generation;
        CapacityEndToken = beginToken + (ulong)capacityBytes132Stride.Length;
        bytes = capacityBytes132Stride.ToArray();
    }

    /// <summary>Stable canonical slice identity is (this arena object, generation, token).
    /// Mutable access permits explicit upstream fixture/state changes between calls;
    /// callers serialize access and must not retain a view beyond the arena lifetime.</summary>
    public Memory<byte> EntryAt(ulong token)
    {
        if (token < BeginToken || token >= CapacityEndToken || (token - BeginToken) % EntryStride != 0)
            throw new ArgumentOutOfRangeException(nameof(token), "NEW: token is not an arena entry.");
        int offset = checked((int)(token - BeginToken));
        return bytes.AsMemory(offset, EntryStride);
    }

    internal void New_ValidateFinish(ulong finish)
    {
        if (finish < BeginToken || finish > CapacityEndToken || (finish - BeginToken) % EntryStride != 0)
            throw new InvalidOperationException("NEW: finish must identify an arena active prefix.");
    }
}

/// <summary>NEW lifetime binding over the exact checker backing bytes. The creator owns
/// the underlying 448B storage and grants this object its stable checker generation.
/// No mirrored slot/count/owner/finish fields exist. Explicitly sharing an arena is
/// allowed by passing the same arena object; records/state are separately shareable.</summary>
public sealed class New_CheckerRelationBinding
{
    public const int CheckerBytesLength = 448;
    public Memory<byte> CheckerBytes { get; }
    public ulong CheckerGeneration { get; }
    public New_RelationArena Arena { get; }

    public New_CheckerRelationBinding(Memory<byte> checker448, ulong checkerGeneration, New_RelationArena arena)
    {
        ArgumentNullException.ThrowIfNull(arena);
        if (checker448.Length != CheckerBytesLength)
            throw new ArgumentException("NEW: binding requires exactly 448 checker bytes.", nameof(checker448));
        if (checkerGeneration == 0)
            throw new ArgumentOutOfRangeException(nameof(checkerGeneration), "NEW: checker generation must be nonzero.");
        CheckerBytes = checker448; CheckerGeneration = checkerGeneration; Arena = arena;
        // NEW creation contract, before the object can be used. This is not an original
        // caller gate. Slot7 performs no vector reads until all original gates pass.
        New_ValidateHeader();
    }

    public ulong ReadOwnerToken1a0() => Read64(0x1a0);
    public ulong ReadCapacityEndToken() => Read64(0x160);
    public ulong ReadBeginToken()
    {
        New_ValidateHeader();
        return Read64(0x150);
    }
    public ulong ReadFinishToken()
    {
        ulong finish = Read64(0x158);
        Arena.New_ValidateFinish(finish);
        return finish;
    }
    public Memory<byte> EntryAt(ulong token) => Arena.EntryAt(token);
    public ulong Advance132(ulong token)
    {
        // EntryAt rejects finish/capacity as well as wrong-stride and foreign tokens.
        _ = Arena.EntryAt(token);
        return checked(token + New_RelationArena.EntryStride);
    }
    private ulong Read64(int offset) => BinaryPrimitives.ReadUInt64LittleEndian(CheckerBytes.Span.Slice(offset, 8));
    private void New_ValidateHeader()
    {
        if (Read64(0x150) != Arena.BeginToken || Read64(0x160) != Arena.CapacityEndToken)
            throw new InvalidOperationException("NEW: checker begin/capacity does not match this persistent arena.");
        Arena.New_ValidateFinish(Read64(0x158));
    }
}

/// <summary>Only actual external source reads. Owner token is read from this checker
/// on demand, not from an NPC resolver or a cached owner snapshot.</summary>
public interface IExternal_BoundSlot7Route
{
    int ReadOwnerLink2fc(ulong ownerToken);
    Recovered_Slot7Sender? ReadSender130b20();
}

/// <summary>NEW concrete token-identity adapter. It retains the actual owner objects
/// and reads their current link on every call; no per-slot object/link snapshot.</summary>
public sealed class New_BoundSlot7Route : IExternal_BoundSlot7Route
{
    private readonly IReadOnlyDictionary<ulong, Recovered_RelationOwner> owners;
    private readonly Func<Recovered_Slot7Sender?> readSender;
    public New_BoundSlot7Route(IReadOnlyDictionary<ulong, Recovered_RelationOwner> owners,
        Func<Recovered_Slot7Sender?> readSender)
    {
        ArgumentNullException.ThrowIfNull(owners); ArgumentNullException.ThrowIfNull(readSender);
        this.owners = owners; this.readSender = readSender;
    }
    public int ReadOwnerLink2fc(ulong ownerToken)
    {
        if (ownerToken == 0 || !owners.TryGetValue(ownerToken, out Recovered_RelationOwner? owner) || owner is null)
            throw new InvalidOperationException("NEW: non-null owner token has no live owner identity mapping.");
        return owner.Link2fc;
    }
    public Recovered_Slot7Sender? ReadSender130b20() => readSender();
}
