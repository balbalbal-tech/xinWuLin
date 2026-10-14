using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

namespace Jianxia2.Server.GS.Slot2AttributeCaller;

/// <summary>NEW managed read port mapped to native flag/getter reads; no prefetched snapshot.</summary>
public interface IRecovered_Slot2Npc
{
    uint ReadRawFlags138();
    int ReadOwnerIndex13c();
    uint ReadAttribute32(int index);
}

/// <summary>
/// NEW managed resolver read boundary mapped to original loads, not native callbacks.
/// Addresses are opaque 64-bit identities, never dereferenced
/// by this managed module. The port supplies readable normal-domain data. No Host mapping
/// or owner fields are inferred. Each method corresponds to an actual native memory read.
/// </summary>
public interface IRecovered_Slot2OwnerMemory
{
    ulong ReadGlobalAddress1e8e4c8();
    ulong ReadPoolPointer12a9e0(ulong globalAddress);
    int ReadPoolCount8(ulong poolAddress);
    ulong ReadPoolArray0(ulong poolAddress);
    ulong ReadPoolEntry64(ulong arrayAddress, int index);
}

/// <summary>
/// Full GS slot2 caller 0x52ff94 in its serialized, initialized normal domain.
/// Changes only supplied cache/pairs/count; no Host, NEW32/36, scheduler, drain, reset,
/// encoding or transport. Native residual return registers do not define a boolean API.
/// </summary>
public static class Recovered_Slot2AttributeCaller
{
    public const ulong OriginalFunctionAddress = 0x52ff94;
    public const int CacheWindowBase = Recovered_ScalarPairAttributeHelpers.CacheWindowBase;
    public const int CacheWindowBytes = Recovered_ScalarPairAttributeHelpers.CacheWindowBytes;
    public const int PendingCapacity = 5;

    /// <summary>
    /// Uses the published scalar-helper storage API: exact [+0xa8,+0x14c) cache window,
    /// five physical pair slots, and separate int count 0..5. The latter represents native
    /// signed BYTE count only in that domain. Ports must not reenter or mutate storage in
    /// normal operation. NEW shape/alias guards are not original abnormal-domain behavior.
    /// </summary>
    public static void Recovered_Run(Span<byte> cacheAtA8,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count,
        IRecovered_Slot2Npc? npc, IRecovered_Slot2OwnerMemory? ownerMemory)
    {
        if (npc is null) return; // Original null exit precedes every checker/source access.
        New_ValidateStorage(cacheAtA8, pendingSlots, ref count);

        if ((npc.ReadRawFlags138() & 0x200u) != 0)
            _ = Recovered_ResolveOwner(npc, ownerMemory); // Unused result, required read chain.

        uint cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xc4 - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x01))
        {
            uint value = npc.ReadAttribute32(0x01); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x11, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xc8 - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x0e))
        {
            uint value = npc.ReadAttribute32(0x0e); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x15, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xcc - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x10))
        {
            uint value = npc.ReadAttribute32(0x10); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x18, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xd0 - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x11))
        {
            uint value = npc.ReadAttribute32(0x11); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x19, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xd4 - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x1f))
        {
            uint value = npc.ReadAttribute32(0x1f); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x25, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xd8 - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x1e))
        {
            uint value = npc.ReadAttribute32(0x1e); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x27, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xdc - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x21))
        {
            uint value = npc.ReadAttribute32(0x21); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x29, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xe0 - CacheWindowBase)..]);
        if (cached != npc.ReadAttribute32(0x20))
        {
            uint value = npc.ReadAttribute32(0x20); // Required second read, even if it returns cached.
            // Original final stage exits regardless of helper result.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                0x2b, value, cacheAtA8, pendingSlots, ref count);
        }

    }

    private static ulong Recovered_ResolveOwner(IRecovered_Slot2Npc npc,
        IRecovered_Slot2OwnerMemory? memory)
    {
        // Independent second flag read at 0x5ffba7, not the outer flag snapshot.
        if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;
        int index = npc.ReadOwnerIndex13c();
        ArgumentNullException.ThrowIfNull(memory); // NEW managed port requirement.
        ulong globalAddress = memory.ReadGlobalAddress1e8e4c8();
        ulong poolAddress = memory.ReadPoolPointer12a9e0(globalAddress);
        // The native pool pointer is loaded BEFORE the signed-negative index gate.
        if (index < 0) return 0;
        if (index >= memory.ReadPoolCount8(poolAddress)) return 0;
        ulong arrayAddress = memory.ReadPoolArray0(poolAddress);
        return memory.ReadPoolEntry64(arrayAddress, index); // Index zero and null entries allowed.
    }

    private static void New_ValidateStorage(Span<byte> cache,
        Span<Recovered_RawAttributePair> pairs, ref int count)
    {
        // NEW managed storage/alias checks happen before source reads or mutation.
        // Count 5 is VALID: no eager capacity return; equality still visits every getter.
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
