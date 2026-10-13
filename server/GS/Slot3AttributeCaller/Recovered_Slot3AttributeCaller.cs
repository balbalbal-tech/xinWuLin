using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

namespace Jianxia2.Server.GS.Slot3AttributeCaller;

/// <summary>NEW managed read port mapped to native loads/getters, not native callbacks.
/// Direct16 reads exactly two bytes, Direct32 exactly four; no prefetched snapshot.</summary>
public interface IRecovered_Slot3Npc
{
    uint ReadRawFlags138();
    int ReadOwnerIndex13c();
    ushort ReadNpcDirect16(int offset);
    uint ReadNpcDirect32(int offset);
    uint ReadAttribute32(int index);
}

/// <summary>
/// NEW managed resolver read boundary mapped to original loads, not native callbacks.
/// Addresses are opaque 64-bit identities, never dereferenced
/// by this managed module. The port supplies readable normal-domain data. No Host mapping
/// or owner fields are inferred. Each method corresponds to an actual native memory read.
/// </summary>
public interface IRecovered_Slot3OwnerMemory
{
    ulong ReadGlobalAddress1e8e4c8();
    ulong ReadPoolPointer12a9e0(ulong globalAddress);
    int ReadPoolCount8(ulong poolAddress);
    ulong ReadPoolArray0(ulong poolAddress);
    ulong ReadPoolEntry64(ulong arrayAddress, int index);
}

/// <summary>
/// Full GS slot3 caller 0x5302f8 in its serialized, initialized normal domain.
/// Changes only supplied cache/pairs/count; no Host, NEW32/36, scheduler, drain, reset,
/// encoding or transport. Native residual return registers do not define a boolean API.
/// </summary>
public static class Recovered_Slot3AttributeCaller
{
    public const ulong OriginalFunctionAddress = 0x5302f8;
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
        IRecovered_Slot3Npc? npc, IRecovered_Slot3OwnerMemory? ownerMemory)
    {
        if (npc is null) return; // Original null exit precedes every checker/source access.
        New_ValidateStorage(cacheAtA8, pendingSlots, ref count);

        if ((npc.ReadRawFlags138() & 0x200u) != 0)
            _ = Recovered_ResolveOwner(npc, ownerMemory); // Unused result, required read chain.

        // Stage 1: sign-extended cache WORD compared with the full raw DWORD.
        uint cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe4 - CacheWindowBase)..]));
        if (cached != npc.ReadNpcDirect32(0x1814))
        {
            uint value = npc.ReadNpcDirect32(0x1814); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x2f, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 2: raw WORD equality; second WORD is sign-extended to the helper.
        cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe6 - CacheWindowBase)..]);
        if (cached != npc.ReadNpcDirect16(0x1818))
        {
            uint value = unchecked((uint)(int)(short)npc.ReadNpcDirect16(0x1818)); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x30, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 3: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe8 - CacheWindowBase)..]));
        if (cached != npc.ReadNpcDirect32(0x181c))
        {
            uint value = npc.ReadNpcDirect32(0x181c); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x31, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 4: raw WORD equality; second WORD is sign-extended to the helper.
        cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xea - CacheWindowBase)..]);
        if (cached != npc.ReadNpcDirect16(0x1820))
        {
            uint value = unchecked((uint)(int)(short)npc.ReadNpcDirect16(0x1820)); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x32, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 5: raw WORD equality; second WORD is sign-extended to the helper.
        cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xec - CacheWindowBase)..]);
        if (cached != npc.ReadNpcDirect16(0x1822))
        {
            uint value = unchecked((uint)(int)(short)npc.ReadNpcDirect16(0x1822)); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x33, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 6: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xee - CacheWindowBase)..]));
        if (cached != npc.ReadAttribute32(0x2a))
        {
            uint value = npc.ReadAttribute32(0x2a); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x39, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 7: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xf0 - CacheWindowBase)..]));
        if (cached != npc.ReadAttribute32(0x30))
        {
            uint value = npc.ReadAttribute32(0x30); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x3a, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        // Stage 8: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xf2 - CacheWindowBase)..]));
        if (cached != npc.ReadAttribute32(0x90))
        {
            uint value = npc.ReadAttribute32(0x90); // Required second read; never recompare.
            // Original final stage exits regardless of helper result.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                0x3b, value, cacheAtA8, pendingSlots, ref count);
        }

    }

    private static ulong Recovered_ResolveOwner(IRecovered_Slot3Npc npc,
        IRecovered_Slot3OwnerMemory? memory)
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
