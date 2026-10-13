using System.Buffers.Binary;
using Jianxia2.Server.GS.IndexedAttributeHelpers;

namespace Jianxia2.Server.GS.Slot0AttributeCaller;

/// <summary>
/// NEW managed port for width-specific original memory loads. Addresses are opaque
/// 64-bit identities, not process pointers; this module never dereferences native memory.
/// The implementation supplies initialized, serial, readable source objects. Every call
/// is a fresh load, including repeated calls at the same address. No output-value stubs,
/// Host translation, source snapshot, diagnostic observer or source mutation is provided.
/// </summary>
public interface IRecovered_Slot0Memory
{
    byte ReadByte(ulong address);
    uint ReadUInt32(ulong address);
    ulong ReadUInt64(ulong address);
}

/// <summary>
/// Isolated source-derived GS broadcast caller 0x5318ce, all eighteen stages.
/// Reuses unchanged indexed helper 0x5331aa at its published default type-table snapshot.
/// Normal domain: owned 448-byte initialized checker, count 0..5, serialized valid source
/// reads, no illegal source/checker alias or reentry. No scheduler, reset, sender or Host.
/// Original has a void semantic result; residual native EAX is not a boolean API.
/// </summary>
public static class Recovered_Slot0AttributeCaller
{
    public const ulong OriginalFunctionAddress = 0x5318ce;
    public const int CheckerDataViewBytes = Recovered_IndexedAttributeHelpers.CheckerDataViewBytes;

    public static void Recovered_Run(Span<byte> checker, ulong npcAddress,
        IRecovered_Slot0Memory? memory)
    {
        // Original null-NPC return precedes ALL source/checker/count accesses.
        if (npcAddress == 0) return;
        New_ValidateChecker(checker);
        ArgumentNullException.ThrowIfNull(memory); // NEW port boundary, not a native branch.

        ulong owner = 0;
        if ((memory.ReadUInt32(Add(npcAddress, 0x138)) & 0x200u) != 0)
            owner = Recovered_ResolveOwner(memory, npcAddress);
        // Deliberately no owner-null gate here: native may commit eight early stages.

        // Index 0: source first; one source evaluation.
        {
            uint comparison = Recovered_Flags(memory, npcAddress);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[(0x17c + 2 * 0)..]);
            if (cached != unchecked((ushort)comparison))
            {
                uint value = unchecked((uint)(int)(short)(ushort)comparison);
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    0, value, checker) == 0) return;
            }
        }

        // Index 1: source first; one source evaluation.
        {
            uint comparison = Attribute(memory, npcAddress, 0x2d);
            uint cached = ReadSignedCache(checker, 1);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    1, value, checker) == 0) return;
            }
        }

        // Index 3: source first; one source evaluation.
        {
            uint comparison = Attribute(memory, npcAddress, 0x67);
            uint cached = ReadSignedCache(checker, 3);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    3, value, checker) == 0) return;
            }
        }

        // Index 2: source first; one source evaluation.
        {
            uint comparison = unchecked((Attribute(memory, npcAddress, 0x9a) << 8) + Attribute(memory, npcAddress, 0x99));
            uint cached = ReadSignedCache(checker, 2);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    2, value, checker) == 0) return;
            }
        }

        // Index 4: source first; one source evaluation.
        {
            uint comparison = unchecked(Sign8(memory.ReadByte(Add(npcAddress, 0xd3))) + (Sign8(memory.ReadByte(Add(npcAddress, 0xd2))) << 8));
            uint cached = ReadSignedCache(checker, 4);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    4, value, checker) == 0) return;
            }
        }

        // Index 5: source first; one source evaluation.
        {
            uint comparison = Attribute(memory, npcAddress, 0xa8);
            uint cached = ReadSignedCache(checker, 5);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    5, value, checker) == 0) return;
            }
        }

        // Index 6: source first; one source evaluation.
        {
            uint comparison = Attribute(memory, npcAddress, 0xc1);
            uint cached = ReadSignedCache(checker, 6);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    6, value, checker) == 0) return;
            }
        }

        // Index 8: cache first; mismatch rereads, no second comparison.
        {
            uint cached = ReadSignedCache(checker, 8);
            uint comparison = unchecked((Attribute(memory, npcAddress, 0x9f) << 8) + Attribute(memory, npcAddress, 0xa0));
            if (cached != comparison)
            {
                uint value = unchecked((Attribute(memory, npcAddress, 0x9f) << 8) + Attribute(memory, npcAddress, 0xa0));
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    8, value, checker) == 0) return;
            }
        }

        // Index 7: source first; one source evaluation.
        {
            // NEW invalid-owner safety boundary only where original first dereferences P.
            // It preserves successful prefix writes; native would perform an unsafe read.
            if (owner == 0) throw new InvalidOperationException("NEW: slot0 reached index7 with a null owner.");
            uint comparison = unchecked((memory.ReadUInt32(Add(owner, 0x6008)) << 8) + Attribute(memory, npcAddress, 0xbd));
            uint cached = ReadSignedCache(checker, 7);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    7, value, checker) == 0) return;
            }
        }

        // Index 9: cache first; mismatch rereads, no second comparison.
        {
            uint cached = ReadSignedCache(checker, 9);
            uint comparison = Attribute(memory, npcAddress, 0x105);
            if (cached != comparison)
            {
                uint value = Attribute(memory, npcAddress, 0x105);
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    9, value, checker) == 0) return;
            }
        }

        // Index 10: cache first; mismatch rereads, no second comparison.
        {
            uint cached = ReadSignedCache(checker, 10);
            uint comparison = Attribute(memory, npcAddress, 0x106);
            if (cached != comparison)
            {
                uint value = Attribute(memory, npcAddress, 0x106);
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    10, value, checker) == 0) return;
            }
        }

        // Index 11: source first; one source evaluation.
        {
            uint comparison = unchecked(Attribute(memory, npcAddress, 0xe3) + (Attribute(memory, npcAddress, 0xe5) << 8));
            uint cached = ReadSignedCache(checker, 11);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    11, value, checker) == 0) return;
            }
        }

        // Index 12: source first; one source evaluation.
        {
            uint comparison = unchecked(memory.ReadUInt32(Add(owner, 0x5fd8)) + (memory.ReadUInt32(Add(owner, 0x5fdc)) << 4));
            uint cached = ReadSignedCache(checker, 12);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    12, value, checker) == 0) return;
            }
        }

        // Index 13: cache first; mismatch rereads, no second comparison.
        {
            uint cached = ReadSignedCache(checker, 13);
            uint comparison = Attribute(memory, npcAddress, 0x17c);
            if (cached != comparison)
            {
                uint value = Attribute(memory, npcAddress, 0x17c);
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    13, value, checker) == 0) return;
            }
        }

        // Index 14: source first; one source evaluation.
        {
            uint comparison = Pack12And4(Attribute(memory, npcAddress, 0x17d));
            uint cached = ReadSignedCache(checker, 14);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    14, value, checker) == 0) return;
            }
        }

        // Index 15: source first; one source evaluation.
        {
            uint comparison = Pack12And4(Attribute(memory, npcAddress, 0x17e));
            uint cached = ReadSignedCache(checker, 15);
            if (cached != comparison)
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    15, value, checker) == 0) return;
            }
        }

        // Index 16: source first; one source evaluation.
        {
            uint comparison = Recovered_Vip(memory, owner, 0x19dc);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[(0x17c + 2 * 16)..]);
            if (cached != unchecked((ushort)comparison))
            {
                uint value = comparison;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    16, value, checker) == 0) return;
            }
        }

        // Index 17: source first; one source evaluation.
        {
            uint comparison = Recovered_Vip(memory, owner, 0x19e0);
            uint cached = BinaryPrimitives.ReadUInt16LittleEndian(checker[(0x17c + 2 * 17)..]);
            if (cached != unchecked((ushort)comparison))
            {
                uint value = unchecked((uint)(int)(short)(ushort)comparison);
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(
                    17, value, checker) == 0) return;
            }
        }

    }

    private static ulong Recovered_ResolveOwner(IRecovered_Slot0Memory memory, ulong npc)
    {
        // 0x5ffb94 calls the flag getter again, independently of caller's first load.
        if ((memory.ReadUInt32(Add(npc, 0x138)) & 0x200u) == 0) return 0;
        int index = unchecked((int)memory.ReadUInt32(Add(npc, 0x13c)));
        ulong global = memory.ReadUInt64(0x1e8e4c8);
        ulong manager = memory.ReadUInt64(Add(global, 0x12a9e0));
        // Global/pool loads precede leaf's negative-index check, for both manager kinds.
        return Recovered_Lookup(memory, manager, index);
    }

    private static ulong Recovered_Lookup(IRecovered_Slot0Memory memory, ulong manager, int index)
    {
        if (index < 0) return 0;
        int length = unchecked((int)memory.ReadUInt32(Add(manager, 8)));
        if (length <= index) return 0;
        ulong array = memory.ReadUInt64(manager);
        return memory.ReadUInt64(Add(array, unchecked((ulong)index * 8)));
    }

    private static uint Recovered_Flags(IRecovered_Slot0Memory memory, ulong npc)
    {
        // Caller loads GlobalFunction GOT then forms unused this+0x2950 for 0x64e624.
        // Retain actual GOT read. The getter never dereferences this.
        _ = memory.ReadUInt64(0x1e8c9e8);
        uint result = 0;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x4u) != 0) result += 0x2;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x800u) != 0) result += 0x20;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x2000u) != 0) result += 0x10;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x2u) != 0) result += 0x8;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x100u) != 0) result += 0x4;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x4000u) != 0) result += 0x40;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x8u) != 0) result += 0x100;
        if (memory.ReadByte(Add(npc, 0xd1)) == 1) result += 0x1;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x20u) != 0) result += 0x80;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x40u) != 0) result += 0x200;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x200000u) != 0) result += 0x400;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x800000u) != 0) result += 0x800;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x20000000u) != 0) result += 0x4000;
        if ((memory.ReadUInt32(Add(npc, 0x1448)) & 0x8000u) != 0) result += 0x2000;
        if (memory.ReadUInt32(Add(npc, 0x19d8)) != 0) result += 0x1000;
        return result;
    }

    private static uint Recovered_Vip(IRecovered_Slot0Memory memory, ulong owner, ulong field)
    {
        ulong vip = Add(owner, 0x92aa0);
        if (memory.ReadUInt64(vip) == 0) return 0;
        ulong internalObject = memory.ReadUInt64(vip); // Independent second pointer load.
        if (internalObject == 0)
            throw new InvalidOperationException("NEW: VIP pointer became null before its native dereference.");
        if (unchecked((int)memory.ReadUInt32(Add(internalObject, 0x178))) <= 0) return 0;
        int index = unchecked((int)memory.ReadUInt32(Add(internalObject, 0x178)));
        ulong global = memory.ReadUInt64(0x1e8e4c8);
        ulong manager = memory.ReadUInt64(Add(global, 0x12a9e8));
        ulong resolvedNpc = Recovered_Lookup(memory, manager, index);
        // A second-read index zero is legal to the leaf lookup. Never substitute input N.
        return resolvedNpc == 0 ? 0 : memory.ReadUInt32(Add(resolvedNpc, field));
    }

    private static uint Attribute(IRecovered_Slot0Memory memory, ulong npc, ulong index)
        => memory.ReadUInt32(Add(npc, unchecked(0x1c0ul + 4 * index)));
    private static ulong Add(ulong address, ulong offset) => unchecked(address + offset);
    private static uint Sign8(byte value) => unchecked((uint)(int)(sbyte)value);
    private static uint Pack12And4(uint value) => (value & 0xfffu) + ((value & 0xf0000u) >> 4);
    private static uint ReadSignedCache(ReadOnlySpan<byte> checker, int index)
        => unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(checker[(0x17c + 2 * index)..]));

    private static void New_ValidateChecker(Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW: checker must be exactly 448 bytes.", nameof(checker));
        if (checker[0x1bc] > 5)
            throw new InvalidOperationException("NEW: signed native count must be in 0..5.");
        // Count 5 remains valid: caller must read/compare and conditionally reread sources.
    }
}
