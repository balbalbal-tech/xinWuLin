using System.Buffers.Binary;
using Jianxia2.Server.GS.IndexedAttributeHelpers;

namespace Jianxia2.Server.GS.Slot9AttributeCaller;

/// <summary>
/// Synchronous external NPC read boundaries, not a recovered NPC/owner model.
/// Each ReadAttribute4d483a call performs a fresh full-DWORD read at the signed
/// attribute index; adapters must not substitute a prebuilt attribute snapshot.
/// ResolveOwner5ffb94 is the WHOLE original boundary, including its own player
/// recheck and conditional pool lookup. Never implement it using the preceding
/// ReadPlayerMask4b9eee result. Its opaque return may be null and is ignored.
/// </summary>
public interface IExternalSlot9NpcReadPort
{
    uint ReadPlayerMask4b9eee();
    object? ResolveOwner5ffb94();
    uint ReadAttribute4d483a(int signedAttributeIndex);
}

/// <summary>
/// Ordering and data-state subset of GS slot9 caller 0x5317d4..0x5318cd,
/// at the original ELF's default globals only: getter base 0x191, wire base
/// 0x72, loop length 10. It uses the unchanged 0x5330c8 helper module.
/// No constructor, scheduler, drain/reset, send, packet, Host or native pointer
/// mapping. Every invocation begins again at index zero; no fairness policy.
/// </summary>
/// <remarks>
/// Normal equivalence domain: null NPC or valid synchronous read port; non-null
/// NPC uses an exactly 448-byte little-endian checker with pending count 0..5;
/// serialized execution and normal boundary returns. The caller owns the view;
/// no reentrancy, concurrent mutation or alias mutation by external ports.
/// NEW view/count guards do not model invalid native memory/count behavior.
/// There is no catch/finally, retry, cancellation, cache rollback or auto-drain.
/// Managed exceptions propagate, retaining any successful earlier appends.
/// </remarks>
public static class Recovered_Slot9AttributeCaller
{
    public const int CheckerDataViewBytes = 0x1c0;
    public const int AttributeCount = 10;
    public const ulong SourceAddress = 0x5317d4;

    public static void Recovered_Check5317d4DefaultGlobals(
        Span<byte> checker, IExternalSlot9NpcReadPort? npc)
    {
        // 0x5317e5..0x5317ea: null NPC returns without touching checker/ports.
        if (npc is null) return;
        New_ValidateViewAndCount(checker);

        // 0x5317ff..0x531819. The owner result is unused, but the call is not.
        if (npc.ReadPlayerMask4b9eee() != 0)
            _ = npc.ResolveOwner5ffb94();

        // 0x53181d / 0x5318af..0x5318bd: new scan, signed index 0..9.
        for (int index = 0; index < AttributeCount; index++)
        {
            // WORD load then signed extension BEFORE the first getter read.
            // Do not compare only the getter's low16: +65535 differs from -1.
            int signedCache = BinaryPrimitives.ReadInt16LittleEndian(checker[(0x168 + 2 * index)..]);
            uint firstRaw32 = npc.ReadAttribute4d483a(0x191 + index);
            if (unchecked((uint)signedCache) == firstRaw32) continue;

            // 0x531882: fresh second read even if count=5; no second equality
            // check, snapshot, capacity precheck or skipping the external read.
            uint secondRaw32 = npc.ReadAttribute4d483a(0x191 + index);
            if (Recovered_IndexedAttributeHelpers.Recovered_Append5330c8DefaultGlobals(
                0x72 + index, secondRaw32, checker) == 0)
                return; // 0x5318a9: successful prefix remains, later indices unread.
        }
    }

    private static void New_ValidateViewAndCount(Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW safety guard: checker view must be exactly 0x1c0 bytes.", nameof(checker));
        if (checker[0x1bc] > Recovered_IndexedAttributeHelpers.PendingCapacity)
            throw new InvalidOperationException("NEW safety guard: raw pending count must be 0..5.");
    }
}
