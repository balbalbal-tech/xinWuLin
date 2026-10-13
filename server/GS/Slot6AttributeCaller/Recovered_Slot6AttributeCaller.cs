using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

namespace Jianxia2.Server.GS.Slot6AttributeCaller;

/// <summary>NEW managed read port mapped to native flag/getter reads; no prefetched snapshot.</summary>
public interface IRecovered_Slot6Npc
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
public interface IRecovered_Slot6OwnerMemory
{
    ulong ReadGlobalAddress1e8e4c8();
    ulong ReadPoolPointer12a9e0(ulong globalAddress);
    int ReadPoolCount8(ulong poolAddress);
    ulong ReadPoolArray0(ulong poolAddress);
    ulong ReadPoolEntry64(ulong arrayAddress, int index);
    uint ReadOwnerDword(ulong ownerAddress, int offset);
}

/// <summary>
/// Full GS slot6 caller 0x530fb6 in its serialized, initialized normal domain.
/// Changes only supplied cache/pairs/count; no Host, NEW32/36, scheduler, drain, reset,
/// encoding or transport. Native residual return registers do not define a boolean API.
/// </summary>
public static class Recovered_Slot6AttributeCaller
{
    public const ulong OriginalFunctionAddress = 0x530fb6;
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
        IRecovered_Slot6Npc? npc, IRecovered_Slot6OwnerMemory? ownerMemory)
    {
        // NEW adapter argument guard: source 0x530fb6 has NO null-NPC return.
        ArgumentNullException.ThrowIfNull(npc);
        New_ValidateStorage(cacheAtA8, pendingSlots, ref count);

        ulong owner = 0;
        if ((npc.ReadRawFlags138() & 0x200u) != 0)
            owner = Recovered_ResolveOwner(npc, ownerMemory);
        // Source owner-null gate covers ALL nine stages, including final NPC 18a.
        if (owner == 0) return;

        // Stage 1, selector 0x1c. Cache is read before the source.
        {
            uint cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x134 - CacheWindowBase)..]);
            uint comparison = ownerMemory!.ReadOwnerDword(owner, 0x6820);
            if (cached != comparison)
            {
                uint value = ownerMemory!.ReadOwnerDword(owner, 0x6820); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x1c, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 2, selector 0x60. Cache is read before the source.
        {
            uint cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x140 - CacheWindowBase)..]);
            uint comparison = ownerMemory!.ReadOwnerDword(owner, 0x8718c);
            if (cached != comparison)
            {
                uint value = ownerMemory!.ReadOwnerDword(owner, 0x8718c); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x60, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 3, selector 0x59. Source is read before the cache.
        {
            uint comparison = (ownerMemory!.ReadOwnerDword(owner, 0x6828) & 0xffffu);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0x138 - CacheWindowBase)..]);
            if (cached != comparison)
            {
                uint value = (ownerMemory!.ReadOwnerDword(owner, 0x6828) & 0xffffu); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x59, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 4, selector 0x5a. Source is read before the cache.
        {
            uint comparison = (ownerMemory!.ReadOwnerDword(owner, 0x6828) >> 16);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0x13a - CacheWindowBase)..]);
            if (cached != comparison)
            {
                uint value = (ownerMemory!.ReadOwnerDword(owner, 0x6828) >> 16); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x5a, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 5, selector 0x5b. Source is read before the cache.
        // Each 0x4e291a invocation is exactly one DWORD load; halves do not share a snapshot.
        {
            uint comparison = (ownerMemory!.ReadOwnerDword(owner, 0x682c) & 0xffffu);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0x13c - CacheWindowBase)..]);
            if (cached != comparison)
            {
                uint value = (ownerMemory!.ReadOwnerDword(owner, 0x682c) & 0xffffu); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x5b, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 6, selector 0x5c. Source is read before the cache.
        // Each 0x4e291a invocation is exactly one DWORD load; halves do not share a snapshot.
        {
            uint comparison = (ownerMemory!.ReadOwnerDword(owner, 0x682c) >> 16);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0x13e - CacheWindowBase)..]);
            if (cached != comparison)
            {
                uint value = (ownerMemory!.ReadOwnerDword(owner, 0x682c) >> 16); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x5c, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 7, selector 0x61. Source is read before the cache.
        // Signed divide truncates toward zero. Only an upper clamp; negative values remain negative.
        {
            uint comparison = unchecked((uint)Math.Min(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60, 32000));
            uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x144 - CacheWindowBase)..]));
            if (cached != comparison)
            {
                uint value = comparison; // Native caller saves this single read in a local.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x61, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 8, selector 0x69. Source is read before the cache.
        {
            uint comparison = ownerMemory!.ReadOwnerDword(owner, 0x3a8);
            uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x146 - CacheWindowBase)..]));
            if (cached != comparison)
            {
                uint value = ownerMemory!.ReadOwnerDword(owner, 0x3a8); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x69, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Stage 9, selector 0x70. Source is read before the cache.
        {
            uint comparison = npc.ReadAttribute32(0x18a);
            uint cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x148 - CacheWindowBase)..]);
            if (cached != comparison)
            {
                uint value = comparison; // Native caller saves this single read in a local.
                // Tail ignores helper return: native caller has no stable boolean return ABI.
                _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x70, value, cacheAtA8, pendingSlots, ref count);
            }
        }

    }

    private static ulong Recovered_ResolveOwner(IRecovered_Slot6Npc npc,
        IRecovered_Slot6OwnerMemory? memory)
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
