using System.Buffers.Binary;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.Slot0AttributeCaller;
using Jianxia2.Server.GS.Slot9AttributeCaller;

namespace Jianxia2.Server.GS.CheckerRouting;

/// <summary>NEW managed identity wrapper. Address is opaque and never dereferenced by CLR.</summary>
public sealed class Recovered_CheckerNpc
{
    public ulong Address { get; }
    public Recovered_CheckerNpc(ulong address)
    {
        if (address == 0) throw new ArgumentOutOfRangeException(nameof(address), "NEW: a present NPC requires a nonzero identity.");
        Address = address;
    }
}

/// <summary>
/// Explicit synchronous EXTERNAL boundaries. Neither method implements the original
/// sender, modifier table, AOI recipients, socket, flush or client delivery. The direct
/// sender is selected using the captured source identity; never substitute a singleton.
/// AOI borrows the owned packet as mutable because whole 0x64844a may modify it.
/// Return values are deliberately ignored by the recovered caller. No retain/reentry.
/// </summary>
public interface IExternal_CheckerRoutingBoundaries
{
    int DirectSender130b20(ulong capturedSenderIdentity, int signedLink,
        ReadOnlySpan<byte> packet, int length);
    void Aoi64844a(ulong netCommandIdentity, ulong npcIdentity,
        Span<byte> packet, int length, int budget);
}

/// <summary>
/// Source-derived outer owner/NPC resolution, whole owner resolver 0x5ffb94,
/// original slot9 caller adapter and ordinary 0x34 build/self route. No ten-slot
/// dispatch or AOI internals. The one caller-owned 448-byte checker remains borrowed;
/// there is no cache/pending/count snapshot or deferred state copyback.
/// </summary>
/// <remarks>
/// Normal domain is serialized, synchronous, stable readable objects, no reentrancy,
/// concurrent or alias writes, default slot9 globals and normal boundary returns.
/// Exact-width memory loads occur at each reached original load. Providers may observe
/// live checker state but cannot mutate it. NEW managed shape/identity/address guards
/// do not claim native invalid-memory, exception or machine-store equivalence.
/// Exceptions propagate; no finally clear, rollback, retry or delivery boolean exists.
/// </remarks>
public sealed class Recovered_CheckerRoutingSource
{
    public const ulong GlobalVariableGot = 0x1e8e4c8;
    public const ulong GlobalFunctionGot = 0x1e8c9e8;
    public const int CheckerDataViewBytes = 0x1c0;
    private readonly IRecovered_CheckerRawMemory memory;
    private readonly IExternal_CheckerRoutingBoundaries boundaries;

    public Recovered_CheckerRoutingSource(IRecovered_CheckerRawMemory memory,
        IExternal_CheckerRoutingBoundaries boundaries)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        this.boundaries = boundaries ?? throw new ArgumentNullException(nameof(boundaries));
    }

    // 0x52f75f..76e. The drain owns the signed negative-link early return.
    public int Recovered_ReadCheckerOwnerLink(ReadOnlySpan<byte> checker)
    {
        New_ValidateChecker(checker);
        ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(checker[0x1a0..]);
        return unchecked((int)memory.Read32(New_Address(owner, 0x2fc)));
    }

    // 0x52f778..7a6. Re-read +1a0 here, independently of the earlier link call.
    public Recovered_CheckerNpc? Recovered_ResolveCheckerNpc(ReadOnlySpan<byte> checker)
    {
        New_ValidateChecker(checker);
        ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(checker[0x1a0..]);
        int index = unchecked((int)memory.Read32(New_Address(owner, 0x178)));
        ulong global = memory.Read64(GlobalVariableGot);
        ulong pool = memory.Read64(New_Address(global, 0x12a9e8));
        ulong npc = Recovered_ResolvePoolLeaf(pool, index);
        return npc == 0 ? null : new Recovered_CheckerNpc(npc);
    }

    // Whole 0x5ffb94: own flag read, signed index, GOT/pool load, THEN leaf gates.
    public ulong Recovered_ResolveOwner5ffb94(ulong npcIdentity)
    {
        if (Recovered_ReadPlayerMask4b9eee(npcIdentity) == 0) return 0;
        int index = unchecked((int)memory.Read32(New_Address(npcIdentity, 0x13c)));
        ulong global = memory.Read64(GlobalVariableGot);
        ulong pool = memory.Read64(New_Address(global, 0x12a9e0));
        return Recovered_ResolvePoolLeaf(pool, index);
    }

    public uint Recovered_ReadPlayerMask4b9eee(ulong npcIdentity)
        => memory.Read32(New_Address(npcIdentity, 0x138)) & 0x200u;

    // Existing real slot9 performs null-NPC, flags, unused whole resolver, all ten
    // signed-cache comparisons, required mismatch rereads and original indexed helper.
    public void Recovered_RunSlot9(Span<byte> checker, Recovered_CheckerNpc? npc)
        => Recovered_Slot9AttributeCaller.Recovered_Check5317d4DefaultGlobals(checker,
            npc is null ? null : new Slot9ReadPort(this, npc.Address));

    // 0x52f90f..91d is part of checker->builder adapter, including self routes.
    // +2950 is an address calculation, not a load and not a ctor-captured command.
    public void Recovered_Dispatch34FromChecker(Recovered_CheckerNpc npc, int signedCount,
        CheckerDrainRoute route, ReadOnlySpan<byte> activePairBytes)
    {
        ulong globalFunction = memory.Read64(GlobalFunctionGot);
        ulong commandIdentity = checked(globalFunction + 0x2950UL);
        Recovered_BuildAndRoute34(commandIdentity, npc, signedCount, route, activePairBytes);
    }

    // 0x64c262, proven ordinary pending domain only. This separate entrance takes
    // the real function's this argument; the drain must use Dispatch34FromChecker.
    public void Recovered_BuildAndRoute34(ulong netCommandIdentity, Recovered_CheckerNpc npc,
        int signedCount, CheckerDrainRoute route, ReadOnlySpan<byte> activePairBytes)
    {
        ArgumentNullException.ThrowIfNull(npc);
        if (signedCount is < 1 or > 5 || activePairBytes.Length != 4 * signedCount)
            throw new ArgumentException("NEW: ordinary pending builder needs exactly 1..5 active pairs.", nameof(activePairBytes));
        if (route is not CheckerDrainRoute.Self and not CheckerDrainRoute.Aoi)
            throw new ArgumentOutOfRangeException(nameof(route), "NEW: invalid managed route.");

        // Original raw-ID read precedes pair copy and ALL routing gates. Encoder
        // preserves full final bytes, not private native stack-buffer store timing.
        uint rawNpcId = memory.Read32(New_Address(npc.Address, 8));
        Span<Recovered_RawAttributePair> pairs = stackalloc Recovered_RawAttributePair[signedCount];
        for (int i = 0; i < signedCount; i++)
            pairs[i] = new Recovered_RawAttributePair(
                BinaryPrimitives.ReadUInt16LittleEndian(activePairBytes[(4 * i)..]),
                BinaryPrimitives.ReadUInt16LittleEndian(activePairBytes[(4 * i + 2)..]));
        byte[] packet = Recovered_S2C34Encoder.Recovered_EncodePending(rawNpcId, pairs);

        if (route == CheckerDrainRoute.Aoi)
        {
            boundaries.Aoi64844a(netCommandIdentity, npc.Address, packet, packet.Length, 100);
            return;
        }

        if (Recovered_ReadPlayerMask4b9eee(npc.Address) == 0) return;
        ulong firstOwner = Recovered_ResolveOwner5ffb94(npc.Address);
        if (firstOwner == 0) return;
        // Exact ZERO test: negative firstOwner+178 values pass.
        if (memory.Read32(New_Address(firstOwner, 0x178)) == 0) return;

        // Capture sender BEFORE the distinct whole second owner resolution.
        ulong global = memory.Read64(GlobalVariableGot);
        ulong sender = memory.Read64(New_Address(global, 0x130b20));
        ulong secondOwner = Recovered_ResolveOwner5ffb94(npc.Address);
        // No recovered second null-owner or negative-link return. A null base
        // reaches the raw provider at +0x2fc, which owns readability/fault policy.
        int link = unchecked((int)memory.Read32(New_Address(secondOwner, 0x2fc)));
        _ = boundaries.DirectSender130b20(sender, link, packet, packet.Length);
    }

    private ulong Recovered_ResolvePoolLeaf(ulong pool, int signedIndex)
        => Recovered_ResolvePoolLeaf(memory, pool, signedIndex);

    public static ulong Recovered_ResolvePoolLeaf(IRecovered_CheckerRawMemory memory, ulong pool, int signedIndex)
    {
        // 0x4bb42e (NPC) / 0x4d4f3c (owner): same exact source leaf algorithm.
        if (signedIndex < 0) return 0;
        int count = unchecked((int)memory.Read32(New_Address(pool, 8)));
        if (signedIndex >= count) return 0;
        ulong table = memory.Read64(New_Address(pool, 0));
        return memory.Read64(New_Address(table, checked((ulong)signedIndex * 8UL)));
    }

    private sealed class Slot9ReadPort : IExternalSlot9NpcReadPort
    {
        private readonly Recovered_CheckerRoutingSource source;
        private readonly ulong npc;
        public Slot9ReadPort(Recovered_CheckerRoutingSource source, ulong npc)
            => (this.source, this.npc) = (source, npc);
        public uint ReadPlayerMask4b9eee() => source.Recovered_ReadPlayerMask4b9eee(npc);
        public object? ResolveOwner5ffb94()
        {
            ulong owner = source.Recovered_ResolveOwner5ffb94(npc);
            return owner == 0 ? null : owner;
        }
        public uint ReadAttribute4d483a(int signedAttributeIndex)
        {
            // All original slot9 indices 0x191..0x19a fit this nonnegative offset.
            ulong offset = checked((ulong)(0x1c0L + 4L * signedAttributeIndex));
            return source.memory.Read32(New_Address(npc, offset));
        }
    }

    private static ulong New_Address(ulong objectIdentity, ulong offset)
    {
        // Opaque arithmetic only. Readability belongs to the provider; there is
        // deliberately no fabricated source null-object return at this layer.
        return checked(objectIdentity + offset);
    }
    private static void New_ValidateChecker(ReadOnlySpan<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW: checker view must be exactly 448 bytes.", nameof(checker));
    }
}

/// <summary>
/// NEW interface-only bridge for the existing real slot0 caller. Every reached
/// ReadByte/UInt32/UInt64 forwards one exact-width read to the SAME raw provider
/// used by slot1..6/routing. No prefetch, decoded owner, snapshot or fake getter.
/// </summary>
public sealed class Recovered_Slot0RawMemoryAdapter : IRecovered_Slot0Memory
{
    private readonly IRecovered_CheckerRawMemory memory;
    public Recovered_Slot0RawMemoryAdapter(IRecovered_CheckerRawMemory memory)
        => this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
    public byte ReadByte(ulong address) => memory.Read8(address);
    public uint ReadUInt32(ulong address) => memory.Read32(address);
    public ulong ReadUInt64(ulong address) => memory.Read64(address);
}
