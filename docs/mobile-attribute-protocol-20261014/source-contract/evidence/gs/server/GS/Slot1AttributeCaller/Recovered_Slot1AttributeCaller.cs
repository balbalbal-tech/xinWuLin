using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

namespace Jianxia2.Server.GS.Slot1AttributeCaller;

/// <summary>Raw, externally supplied NPC reads. No Host/NEW identity mapping is invented.</summary>
public interface IRecovered_Slot1Npc
{
    uint ReadRawFlags138();
    int ReadOwnerIndex13c();
    ulong ReadRawQword1800();
    uint ReadAttribute32(int index);
}

/// <summary>Raw player pool reads; the recovered caller performs the signed bounds tests.</summary>
public interface IRecovered_Slot1PlayerPool
{
    int ReadSignedCount();
    IRecovered_Slot1Owner? ReadEntry(int index);
}

/// <summary>The exact owner identity resolved before the seven checks, retained for both reads.</summary>
public interface IRecovered_Slot1Owner
{
    uint ReadRawDword87180();
}

/// <summary>
/// Complete GS 0x52fc68..0x52ff94 slot1 control flow, in the valid, serial normal domain.
/// Changes supplied cache/pending/count only. No slot advancement, reset, encoding,
/// transport, tick, Host, identity fabrication or success boolean.
/// </summary>
public static class Recovered_Slot1AttributeCaller
{
    public const ulong OriginalFunctionAddress = 0x52fc68;
    public const int CacheWindowBase = Recovered_ScalarPairAttributeHelpers.CacheWindowBase;
    public const int CacheWindowBytes = Recovered_ScalarPairAttributeHelpers.CacheWindowBytes;
    public const int PendingCapacity = 5;

    /// <summary>
    /// cacheAtA8 is the raw [+0xa8,+0x14c) byte window; the five pairs and int count
    /// use the already published helper API. This is not a full native checker view.
    /// The source contract allows null NPC without reading or touching any storage.
    /// NEW managed guards/exceptions are separate from recovered normal behavior.
    /// Source ports must not reenter or mutate supplied storage during a normal run.
    /// </summary>
    public static void Recovered_Run(Span<byte> cacheAtA8,
        Span<Recovered_RawAttributePair> pendingSlots, ref int count,
        IRecovered_Slot1Npc? npc, IRecovered_Slot1PlayerPool? pool)
    {
        if (npc is null) return; // 0x52fc79..0x52fc7e: before even checker access.
        New_ValidateStorage(cacheAtA8, pendingSlots, ref count);

        IRecovered_Slot1Owner? owner = null;
        if ((npc.ReadRawFlags138() & 0x200u) != 0) // 0x52fc93 -> 0x4b9eee
            owner = Recovered_ResolveOwner(npc, pool); // Includes the distinct second flag read.

        ulong cache64 = BinaryPrimitives.ReadUInt64LittleEndian(cacheAtA8);
        if (cache64 != npc.ReadRawQword1800())
        {
            ulong value = npc.ReadRawQword1800(); // Difference uses a SECOND source value.
            // Direct ref over the real cache storage, never local-copy/copy-back.
            // On supported little-endian .NET the 8-byte view is the same raw bits.
            ref ulong rawCache = ref MemoryMarshal.GetReference(MemoryMarshal.Cast<byte, ulong>(cacheAtA8[..8]));
            if (Recovered_ThreePairAttributeHelper.Recovered_Append(0x0f, value,
                    ref rawCache, pendingSlots, ref count) == 0) return;
        }

        uint cache32 = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xb0 - CacheWindowBase)..]);
        if (cache32 != npc.ReadAttribute32(0x02))
        {
            uint value = npc.ReadAttribute32(0x02);
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x13, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cache32 = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xb4 - CacheWindowBase)..]);
        if (cache32 != npc.ReadAttribute32(0x0f))
        {
            uint value = npc.ReadAttribute32(0x0f);
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x17, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        if (owner is not null)
        {
            cache32 = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xb8 - CacheWindowBase)..]);
            if (cache32 != owner.ReadRawDword87180())
            {
                uint value = owner.ReadRawDword87180();
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                        0x1a, value, cacheAtA8, pendingSlots, ref count) == 0) return;
            }
        }

        // Unlike the other six fields, both getters occur exactly once BEFORE cache reads.
        int q4 = Recovered_Quantize12000(npc.ReadAttribute32(0x04));
        int q3 = Recovered_Quantize12000(npc.ReadAttribute32(0x03));
        if (unchecked((sbyte)cacheAtA8[0xbc - CacheWindowBase]) != q4 ||
            unchecked((sbyte)cacheAtA8[0xbd - CacheWindowBase]) != q3)
        {
            // ADD is intentional. Negative q3 can borrow from the high byte.
            uint value = unchecked((uint)((q4 << 8) + q3));
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x1b, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        int cacheSigned32 = BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0xbe - CacheWindowBase)..]);
        if (unchecked((uint)cacheSigned32) != npc.ReadAttribute32(0x17))
        {
            uint value = npc.ReadAttribute32(0x17);
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x40, value, cacheAtA8, pendingSlots, ref count) == 0) return;
        }

        cacheSigned32 = BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0xc0 - CacheWindowBase)..]);
        if (unchecked((uint)cacheSigned32) != npc.ReadAttribute32(0x44))
        {
            uint value = npc.ReadAttribute32(0x44);
            // The native last helper path ends unconditionally regardless of its result.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                0x41, value, cacheAtA8, pendingSlots, ref count);
        }
    }

    /// <summary>
    /// Exact full-input equivalence to the two signed-multiply/shift sequences:
    /// wrap 32-bit +11999 first, then signed division truncating toward zero.
    /// No positivity, ceil, saturation or gameplay-unit assumption is made.
    /// </summary>
    public static int Recovered_Quantize12000(uint rawValue)
        => unchecked((int)(rawValue + 11999u)) / 12000;

    private static IRecovered_Slot1Owner? Recovered_ResolveOwner(
        IRecovered_Slot1Npc npc, IRecovered_Slot1PlayerPool? pool)
    {
        if ((npc.ReadRawFlags138() & 0x200u) == 0) return null; // 0x5ffba7
        int index = npc.ReadOwnerIndex13c();
        if (index < 0) return null; // 0x4d4f47..0x4d4f4b: no pool count read.
        ArgumentNullException.ThrowIfNull(pool); // NEW boundary; native valid-pool assumption.
        if (index >= pool.ReadSignedCount()) return null;
        return pool.ReadEntry(index); // Index zero is allowed; a null entry is allowed.
    }

    private static void New_ValidateStorage(Span<byte> cache,
        Span<Recovered_RawAttributePair> pairs, ref int count)
    {
        // NEW API safety, not original invalid-pointer/count or exception semantics.
        if (!BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException("NEW direct-ref bridge requires little-endian .NET.");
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
