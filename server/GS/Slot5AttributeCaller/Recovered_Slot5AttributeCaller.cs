using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

namespace Jianxia2.Server.GS.Slot5AttributeCaller;

/// <summary>NEW managed ports for original NPC memory reads, never a prefetched snapshot.</summary>
public interface IRecovered_Slot5Npc
{
    uint ReadRawFlags138();
    int ReadOwnerIndex13c();
    uint ReadAttribute32(int index);
}

/// <summary>
/// NEW managed port mapped to individual original memory loads, NOT native callbacks.
/// Addresses are opaque identities, never pointers dereferenced by this module. The
/// provider must supply all actually reached reads; no Host identity/lifetime is inferred.
/// </summary>
public interface IRecovered_Slot5OwnerMemory
{
    ulong ReadGlobalAddress1e8e4c8();
    ulong ReadPoolPointer12a9e0(ulong globalAddress);
    int ReadPoolCount8(ulong poolAddress);
    ulong ReadPoolArray0(ulong poolAddress);
    ulong ReadPoolEntry64(ulong arrayAddress, int index);
    uint ReadOwnerDword92a90(ulong ownerAddress);
}

/// <summary>
/// Full source caller 0x530a04, all eighteen stages in original order. No original ELF
/// execution, Host wiring, scheduler, reset, drain, network or NEW32/36 translation.
/// The original residual return register is not a stable bool; this API returns void.
/// </summary>
public static class Recovered_Slot5AttributeCaller
{
    public const ulong OriginalFunctionAddress = 0x530a04;
    public const int CacheWindowBase = Recovered_ScalarPairAttributeHelpers.CacheWindowBase;
    public const int CacheWindowBytes = Recovered_ScalarPairAttributeHelpers.CacheWindowBytes;
    public const int PendingCapacity = 5;

    /// <summary>
    /// Exact helper-compatible [+0xa8,+0x14c) cache, five physical pairs and separate
    /// int count 0..5. These are NEW storage shapes, not a native struct ABI. Access must
    /// be serialized: normal providers cannot mutate/reenter checker storage. Invalid
    /// source handles fail only when used, preserving any preceding successful prefix.
    /// </summary>
    public static void Recovered_Run(Span<byte> cacheAtA8,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count,
        IRecovered_Slot5Npc? npc, IRecovered_Slot5OwnerMemory? ownerMemory)
    {
        New_ValidateStorage(cacheAtA8, pendingSlots, ref count);
        // Source has NO null-NPC gate. A missing managed NPC fails on the first read.
        ulong owner = 0;
        if ((npc!.ReadRawFlags138() & 0x200u) != 0)
            owner = Recovered_ResolveOwner(npc, ownerMemory);

        uint value, cached;
        // Stage 1: source 0x530a53, cache 0x106, helper 0x530a7b.
        value = npc.ReadAttribute32(0x92); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x106 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x42, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 2: source 0x530a9f, cache 0x108, helper 0x530ac7.
        value = npc.ReadAttribute32(0xa2); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x108 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x43, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 3: source 0x530aeb, cache 0x10c, helper 0x530b11.
        value = npc.ReadAttribute32(0x3c); // Read once, retain the complete raw32.
        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x10c - CacheWindowBase)..]);
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x44, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 4: source 0x530b31, 0x530b3f, cache 0x114, helper 0x530b51.
        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x114 - CacheWindowBase)..]);
        if (cached != New_ReadOwnerDword(ownerMemory, owner))
        {
            value = New_ReadOwnerDword(ownerMemory, owner); // Required dirty reread; no recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x47, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 5: source 0x530b75, cache 0x110, helper 0x530b9d.
        value = npc.ReadAttribute32(0x33); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x110 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x48, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 6: source 0x530bc1, cache 0x118, helper 0x530be9.
        value = npc.ReadAttribute32(0x35); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x118 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4a, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 7: source 0x530c0d, cache 0x11a, helper 0x530c35.
        value = npc.ReadAttribute32(0x34); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x11a - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4b, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 8: source 0x530c59, cache 0x11c, helper 0x530c81.
        value = npc.ReadAttribute32(0xb4); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x11c - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4d, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 9: source 0x530ca5, cache 0x11e, helper 0x530ccd.
        value = npc.ReadAttribute32(0xb3); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x11e - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4e, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 10: source 0x530cf1, cache 0x120, helper 0x530d19.
        value = npc.ReadAttribute32(0x1ca); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x120 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x82, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 11: source 0x530d3d, cache 0x122, helper 0x530d65.
        value = npc.ReadAttribute32(0x1cd); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x122 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x83, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 12: source 0x530d89, cache 0x124, helper 0x530db1.
        value = npc.ReadAttribute32(0x1cb); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x124 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x84, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 13: source 0x530dd5, cache 0x126, helper 0x530dfd.
        value = npc.ReadAttribute32(0x1ce); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x126 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x85, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 14: source 0x530e21, cache 0x12c, helper 0x530e49.
        value = npc.ReadAttribute32(0x1d0); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x12c - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x86, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 15: source 0x530e6d, cache 0x12e, helper 0x530e95.
        value = npc.ReadAttribute32(0x1d2); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x12e - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x87, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 16: source 0x530eb9, cache 0x130, helper 0x530ee1.
        value = npc.ReadAttribute32(0x10e); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x130 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x88, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 17: source 0x530f05, cache 0x128, helper 0x530f2d.
        value = npc.ReadAttribute32(0x1db); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x128 - CacheWindowBase)..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x89, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 18: source 0x530f4d, cache 0x12a, helper 0x530f75.
        value = npc.ReadAttribute32(0x1dc); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x12a - CacheWindowBase)..]));
        if (cached != value)
        {
            // The last stage ends regardless of helper success or rejection.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                0x8a, value, cacheAtA8, pendingSlots, ref count);
        }

    }

    private static ulong Recovered_ResolveOwner(IRecovered_Slot5Npc npc,
        IRecovered_Slot5OwnerMemory? memory)
    {
        // Original resolver calls the flag getter again, independently of the outer read.
        if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;
        int index = npc.ReadOwnerIndex13c();
        ArgumentNullException.ThrowIfNull(memory); // NEW missing-port protection at first use.
        ulong globalAddress = memory.ReadGlobalAddress1e8e4c8();
        ulong poolAddress = memory.ReadPoolPointer12a9e0(globalAddress);
        // Global/pool loads precede the native signed-negative index gate.
        if (index < 0) return 0;
        if (index >= memory.ReadPoolCount8(poolAddress)) return 0;
        ulong arrayAddress = memory.ReadPoolArray0(poolAddress);
        return memory.ReadPoolEntry64(arrayAddress, index); // Zero index and null result are retained.
    }

    private static uint New_ReadOwnerDword(IRecovered_Slot5OwnerMemory? memory, ulong owner)
    {
        // NEW managed invalid-handle protection exactly at the reached stage4 load.
        // Original 0x530b31/0x530b3f directly dereference without a guard. This explicit
        // exception is NOT original abnormal-domain behavior or a successful null no-op.
        if (owner == 0)
            throw new InvalidOperationException("NEW: reached unreadable null owner+0x92a90.");
        ArgumentNullException.ThrowIfNull(memory);
        return memory.ReadOwnerDword92a90(owner);
    }

    private static void New_ValidateStorage(Span<byte> cache,
        Span<Recovered_RawAttributePair> pairs, ref int count)
    {
        // NEW adapter shape/alias safeguards, before source reads or mutation.
        // Count5 remains valid; equal stages keep reading and comparing at full capacity.
        if (cache.Length != CacheWindowBytes)
            throw new ArgumentException("NEW: cache must be exactly the 0xa4-byte window at +0xa8.", nameof(cache));
        if (pairs.Length != PendingCapacity)
            throw new ArgumentException("NEW: exactly five physical pending slots are required.", nameof(pairs));
        if (count is < 0 or > PendingCapacity)
            throw new InvalidOperationException("NEW: pending count must be in 0..5.");
        Span<byte> pairBytes = MemoryMarshal.AsBytes(pairs);
        Span<byte> countBytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref count, 1));
        if (cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes))
            throw new ArgumentException("NEW: cache, pending slots and count must not overlap.");
    }
}
