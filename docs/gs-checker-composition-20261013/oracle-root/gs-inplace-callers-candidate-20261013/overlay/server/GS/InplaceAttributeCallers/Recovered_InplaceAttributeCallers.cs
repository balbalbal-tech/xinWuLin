using System.Buffers.Binary;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

namespace Jianxia2.Server.GS.InplaceAttributeCallers;

/// <summary>
/// Additive slot1..6 caller paths over one borrowed 448-byte checker. Source reads
/// observe each previously committed cache, pair and native BYTE-count update.
/// Old caller APIs are unchanged. No dispatch, slot advance, reset, drain or network.
/// Normal access is serialized and nonreentrant, with readable nonzero source objects.
/// Shape/count/null-base/address-overflow exceptions are NEW managed boundaries.
/// </summary>
public static class Recovered_InplaceAttributeCallers
{
    public const int CheckerDataViewBytes = 0x1c0;

    /// <summary>Original slot1 caller; exact-width source reads and immediate BYTE-count commits.</summary>
    public static void Recovered_RunSlot1(Span<byte> checker, ulong npcAddress,
        IRecovered_CheckerRawMemory memory)
    {
        if (npcAddress == 0) return; // Native early return before checker access.
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory);

        ulong owner = 0;
        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) != 0) // 0x52fc93 -> 0x4b9eee
            owner = Recovered_ResolveOwner(memory, npcAddress); // Includes the distinct second flag read.

        ulong cache64 = BinaryPrimitives.ReadUInt64LittleEndian(checker[0xa8..]);
        if (cache64 != memory.Read64(New_Address(npcAddress, 0x1800)))
        {
            ulong value = memory.Read64(New_Address(npcAddress, 0x1800)); // Difference uses a SECOND source value.
            if (Recovered_ThreePairAttributeHelper.Recovered_Append(0x0f, value,
                    checker) == 0) return;
        }

        uint cache32 = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xb0..]);
        if (cache32 != Recovered_ReadAttribute32(memory, npcAddress, 0x02))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x02);
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x13, value, checker) == 0) return;
        }

        cache32 = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xb4..]);
        if (cache32 != Recovered_ReadAttribute32(memory, npcAddress, 0x0f))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x0f);
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x17, value, checker) == 0) return;
        }

        if (owner != 0)
        {
            cache32 = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xb8..]);
            if (cache32 != memory.Read32(New_Address(owner, 0x87180)))
            {
                uint value = memory.Read32(New_Address(owner, 0x87180));
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                        0x1a, value, checker) == 0) return;
            }
        }

        // Unlike the other six fields, both getters occur exactly once BEFORE cache reads.
        int q4 = Recovered_Quantize12000(Recovered_ReadAttribute32(memory, npcAddress, 0x04));
        int q3 = Recovered_Quantize12000(Recovered_ReadAttribute32(memory, npcAddress, 0x03));
        if (unchecked((sbyte)checker[0xbc]) != q4 ||
            unchecked((sbyte)checker[0xbd]) != q3)
        {
            // ADD is intentional. Negative q3 can borrow from the high byte.
            uint value = unchecked((uint)((q4 << 8) + q3));
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x1b, value, checker) == 0) return;
        }

        int cacheSigned32 = BinaryPrimitives.ReadInt16LittleEndian(checker[0xbe..]);
        if (unchecked((uint)cacheSigned32) != Recovered_ReadAttribute32(memory, npcAddress, 0x17))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x17);
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                    0x40, value, checker) == 0) return;
        }

        cacheSigned32 = BinaryPrimitives.ReadInt16LittleEndian(checker[0xc0..]);
        if (unchecked((uint)cacheSigned32) != Recovered_ReadAttribute32(memory, npcAddress, 0x44))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x44);
            // The native last helper path ends unconditionally regardless of its result.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(
                0x41, value, checker);
        }
    }

    /// <summary>Original slot2 caller; exact-width source reads and immediate BYTE-count commits.</summary>
    public static void Recovered_RunSlot2(Span<byte> checker, ulong npcAddress,
        IRecovered_CheckerRawMemory memory)
    {
        if (npcAddress == 0) return; // Native early return before checker access.
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory);

        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) != 0)
            _ = Recovered_ResolveOwner(memory, npcAddress); // Unused result, required read chain.

        uint cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xc4..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x01))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x01); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x11, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xc8..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x0e))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x0e); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x15, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xcc..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x10))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x10); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x18, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xd0..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x11))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x11); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x19, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xd4..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x1f))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x1f); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x25, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xd8..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x1e))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x1e); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x27, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xdc..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x21))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x21); // Required second read, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                    0x29, value, checker) == 0) return;
        }

        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0xe0..]);
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x20))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x20); // Required second read, even if it returns cached.
            // Original final stage exits regardless of helper result.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append532334(
                0x2b, value, checker);
        }

    }

    /// <summary>Original slot3 caller; exact-width source reads and immediate BYTE-count commits.</summary>
    public static void Recovered_RunSlot3(Span<byte> checker, ulong npcAddress,
        IRecovered_CheckerRawMemory memory)
    {
        if (npcAddress == 0) return; // Native early return before checker access.
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory);

        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) != 0)
            _ = Recovered_ResolveOwner(memory, npcAddress); // Unused result, required read chain.

        // Stage 1: sign-extended cache WORD compared with the full raw DWORD.
        uint cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(checker[0xe4..]));
        if (cached != memory.Read32(New_Address(npcAddress, 0x1814)))
        {
            uint value = memory.Read32(New_Address(npcAddress, 0x1814)); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x2f, value, checker) == 0) return;
        }

        // Stage 2: raw WORD equality; second WORD is sign-extended to the helper.
        cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0xe6..]);
        if (cached != memory.Read16(New_Address(npcAddress, 0x1818)))
        {
            uint value = unchecked((uint)(int)(short)memory.Read16(New_Address(npcAddress, 0x1818))); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x30, value, checker) == 0) return;
        }

        // Stage 3: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(checker[0xe8..]));
        if (cached != memory.Read32(New_Address(npcAddress, 0x181c)))
        {
            uint value = memory.Read32(New_Address(npcAddress, 0x181c)); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x31, value, checker) == 0) return;
        }

        // Stage 4: raw WORD equality; second WORD is sign-extended to the helper.
        cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0xea..]);
        if (cached != memory.Read16(New_Address(npcAddress, 0x1820)))
        {
            uint value = unchecked((uint)(int)(short)memory.Read16(New_Address(npcAddress, 0x1820))); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x32, value, checker) == 0) return;
        }

        // Stage 5: raw WORD equality; second WORD is sign-extended to the helper.
        cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0xec..]);
        if (cached != memory.Read16(New_Address(npcAddress, 0x1822)))
        {
            uint value = unchecked((uint)(int)(short)memory.Read16(New_Address(npcAddress, 0x1822))); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x33, value, checker) == 0) return;
        }

        // Stage 6: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(checker[0xee..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x2a))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x2a); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x39, value, checker) == 0) return;
        }

        // Stage 7: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(checker[0xf0..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x30))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x30); // Required second read; never recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                    0x3a, value, checker) == 0) return;
        }

        // Stage 8: sign-extended cache WORD compared with the full raw DWORD.
        cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(checker[0xf2..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x90))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x90); // Required second read; never recompare.
            // Original final stage exits regardless of helper result.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(
                0x3b, value, checker);
        }

    }

    /// <summary>Original slot4 caller; exact-width source reads and immediate BYTE-count commits.</summary>
    public static void Recovered_RunSlot4(Span<byte> checker, ulong npcAddress,
        IRecovered_CheckerRawMemory memory)
    {
        // NEW adapter argument guard: source 0x5305e0 has NO null-NPC return.
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory);

        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) != 0)
            _ = Recovered_ResolveOwner(memory, npcAddress); // Unused result, required read chain.

        uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0xf4..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x12))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x12); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x34, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0xf6..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x13))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x13); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x35, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0xf8..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x14))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x14); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x36, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0xfa..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x15))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x15); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x37, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0xfc..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x16))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x16); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x38, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0xfe..]));
        // 0x530839/0x530857: raw 9e first, SHL32 8, then raw 9d ADD32.
        // The explicit temporary preserves the shift-before-second-read boundary.
        uint shifted = unchecked(Recovered_ReadAttribute32(memory, npcAddress, 0x9e) << 8);
        uint comparison = unchecked(shifted + Recovered_ReadAttribute32(memory, npcAddress, 0x9d));
        if (cached != comparison)
        {
            // Recompute the entire group on mismatch, without masks or OR.
            shifted = unchecked(Recovered_ReadAttribute32(memory, npcAddress, 0x9e) << 8);
            uint value = unchecked(shifted + Recovered_ReadAttribute32(memory, npcAddress, 0x9d));
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x3d, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x100..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x1b))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x1b); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x3e, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x102..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0x1a))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0x1a); // Required reread, even if it returns cached.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                    0x3f, value, checker) == 0) return;
        }

        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x104..]));
        if (cached != Recovered_ReadAttribute32(memory, npcAddress, 0xe4))
        {
            uint value = Recovered_ReadAttribute32(memory, npcAddress, 0xe4); // Required reread, even if it returns cached.
            // Original final stage ends regardless of helper success or failure.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2(
                0x4f, value, checker);
        }

    }

    /// <summary>Original slot5 caller; exact-width source reads and immediate BYTE-count commits.</summary>
    public static void Recovered_RunSlot5(Span<byte> checker, ulong npcAddress,
        IRecovered_CheckerRawMemory memory)
    {
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory);
        // Source has NO null-NPC gate. A missing managed NPC fails on the first read.
        ulong owner = 0;
        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) != 0)
            owner = Recovered_ResolveOwner(memory, npcAddress);

        uint value, cached;
        // Stage 1: source 0x530a53, cache 0x106, helper 0x530a7b.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x92); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x106..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x42, value, checker) == 0) return;
        }

        // Stage 2: source 0x530a9f, cache 0x108, helper 0x530ac7.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0xa2); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x108..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x43, value, checker) == 0) return;
        }

        // Stage 3: source 0x530aeb, cache 0x10c, helper 0x530b11.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x3c); // Read once, retain the complete raw32.
        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0x10c..]);
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x44, value, checker) == 0) return;
        }

        // Stage 4: source 0x530b31, 0x530b3f, cache 0x114, helper 0x530b51.
        cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0x114..]);
        if (cached != memory.Read32(New_Address(owner, 0x92a90)))
        {
            value = memory.Read32(New_Address(owner, 0x92a90)); // Required dirty reread; no recompare.
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x47, value, checker) == 0) return;
        }

        // Stage 5: source 0x530b75, cache 0x110, helper 0x530b9d.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x33); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x110..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x48, value, checker) == 0) return;
        }

        // Stage 6: source 0x530bc1, cache 0x118, helper 0x530be9.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x35); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x118..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4a, value, checker) == 0) return;
        }

        // Stage 7: source 0x530c0d, cache 0x11a, helper 0x530c35.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x34); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x11a..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4b, value, checker) == 0) return;
        }

        // Stage 8: source 0x530c59, cache 0x11c, helper 0x530c81.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0xb4); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x11c..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4d, value, checker) == 0) return;
        }

        // Stage 9: source 0x530ca5, cache 0x11e, helper 0x530ccd.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0xb3); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x11e..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x4e, value, checker) == 0) return;
        }

        // Stage 10: source 0x530cf1, cache 0x120, helper 0x530d19.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1ca); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x120..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x82, value, checker) == 0) return;
        }

        // Stage 11: source 0x530d3d, cache 0x122, helper 0x530d65.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1cd); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x122..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x83, value, checker) == 0) return;
        }

        // Stage 12: source 0x530d89, cache 0x124, helper 0x530db1.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1cb); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x124..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x84, value, checker) == 0) return;
        }

        // Stage 13: source 0x530dd5, cache 0x126, helper 0x530dfd.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1ce); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x126..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x85, value, checker) == 0) return;
        }

        // Stage 14: source 0x530e21, cache 0x12c, helper 0x530e49.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1d0); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x12c..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x86, value, checker) == 0) return;
        }

        // Stage 15: source 0x530e6d, cache 0x12e, helper 0x530e95.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1d2); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x12e..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x87, value, checker) == 0) return;
        }

        // Stage 16: source 0x530eb9, cache 0x130, helper 0x530ee1.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x10e); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x130..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x88, value, checker) == 0) return;
        }

        // Stage 17: source 0x530f05, cache 0x128, helper 0x530f2d.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1db); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x128..]));
        if (cached != value)
        {
            if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                    0x89, value, checker) == 0) return;
        }

        // Stage 18: source 0x530f4d, cache 0x12a, helper 0x530f75.
        value = Recovered_ReadAttribute32(memory, npcAddress, 0x1dc); // Read once, retain the complete raw32.
        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x12a..]));
        if (cached != value)
        {
            // The last stage ends regardless of helper success or rejection.
            _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e(
                0x8a, value, checker);
        }

    }

    /// <summary>Original slot6 caller; exact-width source reads and immediate BYTE-count commits.</summary>
    public static void Recovered_RunSlot6(Span<byte> checker, ulong npcAddress,
        IRecovered_CheckerRawMemory memory)
    {
        // NEW adapter argument guard: source 0x530fb6 has NO null-NPC return.
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory);

        ulong owner = 0;
        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) != 0)
            owner = Recovered_ResolveOwner(memory, npcAddress);
        // Source owner-null gate covers ALL nine stages, including final NPC 18a.
        if (owner == 0) return;

        // Stage 1, selector 0x1c. Cache is read before the source.
        {
            uint cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0x134..]);
            uint comparison = memory.Read32(New_Address(owner, 0x6820));
            if (cached != comparison)
            {
                uint value = memory.Read32(New_Address(owner, 0x6820)); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x1c, value, checker) == 0) return;
            }
        }

        // Stage 2, selector 0x60. Cache is read before the source.
        {
            uint cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0x140..]);
            uint comparison = memory.Read32(New_Address(owner, 0x8718c));
            if (cached != comparison)
            {
                uint value = memory.Read32(New_Address(owner, 0x8718c)); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x60, value, checker) == 0) return;
            }
        }

        // Stage 3, selector 0x59. Source is read before the cache.
        {
            uint comparison = (memory.Read32(New_Address(owner, 0x6828)) & 0xffffu);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0x138..]);
            if (cached != comparison)
            {
                uint value = (memory.Read32(New_Address(owner, 0x6828)) & 0xffffu); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x59, value, checker) == 0) return;
            }
        }

        // Stage 4, selector 0x5a. Source is read before the cache.
        {
            uint comparison = (memory.Read32(New_Address(owner, 0x6828)) >> 16);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0x13a..]);
            if (cached != comparison)
            {
                uint value = (memory.Read32(New_Address(owner, 0x6828)) >> 16); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x5a, value, checker) == 0) return;
            }
        }

        // Stage 5, selector 0x5b. Source is read before the cache.
        // Each 0x4e291a invocation is exactly one DWORD load; halves do not share a snapshot.
        {
            uint comparison = (memory.Read32(New_Address(owner, 0x682c)) & 0xffffu);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0x13c..]);
            if (cached != comparison)
            {
                uint value = (memory.Read32(New_Address(owner, 0x682c)) & 0xffffu); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x5b, value, checker) == 0) return;
            }
        }

        // Stage 6, selector 0x5c. Source is read before the cache.
        // Each 0x4e291a invocation is exactly one DWORD load; halves do not share a snapshot.
        {
            uint comparison = (memory.Read32(New_Address(owner, 0x682c)) >> 16);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[0x13e..]);
            if (cached != comparison)
            {
                uint value = (memory.Read32(New_Address(owner, 0x682c)) >> 16); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x5c, value, checker) == 0) return;
            }
        }

        // Stage 7, selector 0x61. Source is read before the cache.
        // Signed divide truncates toward zero. Only an upper clamp; negative values remain negative.
        {
            uint comparison = unchecked((uint)Math.Min(unchecked((int)memory.Read32(New_Address(owner, 0x87198))) / 60, 32000));
            uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x144..]));
            if (cached != comparison)
            {
                uint value = comparison; // Native caller saves this single read in a local.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x61, value, checker) == 0) return;
            }
        }

        // Stage 8, selector 0x69. Source is read before the cache.
        {
            uint comparison = memory.Read32(New_Address(owner, 0x3a8));
            uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[0x146..]));
            if (cached != comparison)
            {
                uint value = memory.Read32(New_Address(owner, 0x3a8)); // Required independent mismatch reread; no recompare.
                if (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x69, value, checker) == 0) return;
            }
        }

        // Stage 9, selector 0x70. Source is read before the cache.
        {
            uint comparison = Recovered_ReadAttribute32(memory, npcAddress, 0x18a);
            uint cached = BinaryPrimitives.ReadUInt32LittleEndian(checker[0x148..]);
            if (cached != comparison)
            {
                uint value = comparison; // Native caller saves this single read in a local.
                // Tail ignores helper return: native caller has no stable boolean return ABI.
                _ = Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00(
                    0x70, value, checker);
            }
        }

    }

    // 0x5ffb94 and 0x4d4f3c: source loads remain before/after the exact native gates.
    private static ulong Recovered_ResolveOwner(IRecovered_CheckerRawMemory memory, ulong npcAddress)
    {
        if ((memory.Read32(New_Address(npcAddress, 0x138)) & 0x200u) == 0) return 0;
        int index = unchecked((int)memory.Read32(New_Address(npcAddress, 0x13c)));
        ulong globalAddress = memory.Read64(0x1e8e4c8);
        ulong poolAddress = memory.Read64(New_Address(globalAddress, 0x12a9e0));
        // GOT and pool-pointer loads occur even for a negative index.
        if (index < 0) return 0;
        if (index >= unchecked((int)memory.Read32(New_Address(poolAddress, 8)))) return 0;
        ulong arrayAddress = memory.Read64(New_Address(poolAddress, 0));
        return memory.Read64(New_Address(arrayAddress, checked((ulong)index * 8)));
    }

    private static uint Recovered_ReadAttribute32(IRecovered_CheckerRawMemory memory,
        ulong npcAddress, int index)
        => memory.Read32(New_Address(npcAddress, checked((ulong)(0x1c0L + 4L * index))));

    private static int Recovered_Quantize12000(uint rawValue)
        => unchecked((int)(rawValue + 11999u)) / 12000;

    // A zero object base cannot become a readable object merely because base+offset
    // happens to exist in a provider. This NEW guard executes only at a reached load.
    // Slot5's null owner therefore fails at stage4, preserving the first three stages.
    private static ulong New_Address(ulong objectAddress, ulong offset)
    {
        if (objectAddress == 0)
            throw new InvalidOperationException("NEW: reached an unreadable null source object.");
        return checked(objectAddress + offset);
    }

    private static void New_ValidateChecker(Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW: checker view must be exactly 0x1c0 bytes.", nameof(checker));
        if (checker[0x1bc] > 5)
            throw new InvalidOperationException("NEW: pending BYTE count must be in 0..5.");
    }
}
