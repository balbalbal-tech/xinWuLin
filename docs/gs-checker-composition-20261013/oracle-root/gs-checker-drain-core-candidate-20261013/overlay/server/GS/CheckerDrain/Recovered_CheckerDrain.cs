using System.Buffers.Binary;

namespace Jianxia2.Server.GS.CheckerDrain;

// These are synchronous EXTERNAL ADAPTER boundaries, not recovered owner/pool,
// attribute getter, slot/caller, packet encoder or network implementations.
public delegate int ReadCheckerOwnerLink(ReadOnlySpan<byte> checker);
public delegate TNpc? ResolveCheckerNpc<TNpc>(ReadOnlySpan<byte> checker) where TNpc : class;
public delegate void ExecuteCheckerSlot<TNpc>(int oldSlot, TNpc npc, Span<byte> checker) where TNpc : class;
public delegate void DispatchChecker34<TNpc>(TNpc npc, int signedCount, CheckerDrainRoute route,
    ReadOnlySpan<byte> activePairBytes) where TNpc : class;
public delegate void ReportCheckerExcessPending(int signedCount);

public enum CheckerDrainRoute { Self, Aoi }

// This reports control flow only. Completed says nothing about packet delivery.
public enum CheckerTickOutcome { NegativeLink, MissingNpc, Completed }

/// <summary>
/// Synchronous ordering/data-state subset of original GS 0x52f74e..0x52f963.
/// Uses a caller-owned, exactly 448-byte little-endian checker data view, compatible
/// with the separate reset/indexed cores without importing either module.
/// It neither initializes nor executes the native method table or owner pointer.
/// Only +0xa0 slot and +0x1bc count are written by this scheduler itself.
/// </summary>
/// <remarks>
/// Normal equivalence domain: valid bound owner, original slots 0..9 and count
/// 0..5, serialized execution, no reentrancy/concurrent/alias mutation, normal
/// boundary returns, and externally faithful adapters. Slot execution may write
/// its cache/pairs/count. Post-slot slot reread is retained even for test injections.
/// The delegates are required explicitly: in particular slot7 may emit 0x88
/// during ExecuteCheckerSlot, before advancement; slot8's real body is empty but
/// still receives one execution boundary and consumes one scheduler invocation.
/// A delegate must complete synchronously; async-void adapters are unsupported.
/// Read-only spans are borrowed for the call only; adapters must not retain them
/// or mutate the backing view through another alias. ResolveCheckerNpc null means
/// only the original missing-NPC early exit, never an invented null-owner gate.
/// No catch/finally, retry, ACK, delivery result, timer, reset or socket flush exists.
/// </remarks>
public sealed class Recovered_CheckerDrain<TNpc> where TNpc : class
{
    public const int CheckerDataViewBytes = 0x1c0;
    public const int SlotOffset = 0xa0;
    public const int PendingPairsOffset = 0x1a8;
    public const int PendingCountOffset = 0x1bc;
    public const int PendingCapacity = 5;
    public const ulong TickSourceAddress = 0x52f74e;

    private readonly ReadCheckerOwnerLink readOwnerLink;
    private readonly ResolveCheckerNpc<TNpc> resolveNpc;
    private readonly ExecuteCheckerSlot<TNpc> executeSlot;
    private readonly DispatchChecker34<TNpc> dispatch34;
    private readonly ReportCheckerExcessPending reportExcessPending;

    public Recovered_CheckerDrain(ReadCheckerOwnerLink readOwnerLink,
        ResolveCheckerNpc<TNpc> resolveNpc, ExecuteCheckerSlot<TNpc> executeSlot,
        DispatchChecker34<TNpc> dispatch34, ReportCheckerExcessPending reportExcessPending)
    {
        // NEW managed argument guards, not original owner or method-table checks.
        this.readOwnerLink = readOwnerLink ?? throw new ArgumentNullException(nameof(readOwnerLink));
        this.resolveNpc = resolveNpc ?? throw new ArgumentNullException(nameof(resolveNpc));
        this.executeSlot = executeSlot ?? throw new ArgumentNullException(nameof(executeSlot));
        this.dispatch34 = dispatch34 ?? throw new ArgumentNullException(nameof(dispatch34));
        this.reportExcessPending = reportExcessPending ?? throw new ArgumentNullException(nameof(reportExcessPending));
    }

    public CheckerTickOutcome Recovered_RunOnce(Span<byte> checker)
    {
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW safety guard: checker view must be exactly 0x1c0 bytes.", nameof(checker));

        // 0x52f75f..0x52f76e: read bound owner link; negative skips EVERYTHING else.
        if (readOwnerLink(checker) < 0) return CheckerTickOutcome.NegativeLink;
        // 0x52f778..0x52f7a6: only after nonnegative link, resolve owner.NPCIndex.
        TNpc? npc = resolveNpc(checker);
        if (npc is null) return CheckerTickOutcome.MissingNpc;

        int oldSlot = BinaryPrimitives.ReadInt32LittleEndian(checker[SlotOffset..]);
        New_ValidateSlot(oldSlot); // Deliberately AFTER both original early exits.
        executeSlot(oldSlot, npc, checker); // 0x52f880, no return code consulted.

        // 0x52f886: reread after normal slot return; do not use cached oldSlot.
        int returnedSlot = BinaryPrimitives.ReadInt32LittleEndian(checker[SlotOffset..]);
        New_ValidateSlot(returnedSlot);
        int nextSlot = returnedSlot + 1;
        // 0x52f893 then 0x52f8ac: commit increment, then wrap only if >9.
        BinaryPrimitives.WriteInt32LittleEndian(checker[SlotOffset..], nextSlot);
        if (nextSlot > 9)
        {
            nextSlot = 0;
            BinaryPrimitives.WriteInt32LittleEndian(checker[SlotOffset..], 0);
        }

        // Signed BYTE comparisons at 0x52f8c3/0x52f8d2; no capacity normalization.
        int count = unchecked((sbyte)checker[PendingCountOffset]);
        if (count is >= 1 and <= PendingCapacity)
        {
            CheckerDrainRoute route = nextSlot == 1 ? CheckerDrainRoute.Aoi : CheckerDrainRoute.Self;
            // Same resolved NPC, active prefix in original byte order, no copy.
            // Callback is the 0x64c262 boundary, NOT a guarantee of transmission.
            dispatch34(npc, count, route, checker.Slice(PendingPairsOffset, 4 * count));
        }

        // 0x52f926..0x52f949 rereads signed count after normal builder return.
        // This explicit abnormal-count branch is evidence-bound; safe native
        // corruption behavior is NOT claimed. Logger must return to reach clear.
        int remainingCount = unchecked((sbyte)checker[PendingCountOffset]);
        if (remainingCount > PendingCapacity) reportExcessPending(remainingCount);

        // 0x52f952: logical clear only, after all required normal returns.
        // Exceptions/nonreturns above do not enter this line; no fabricated
        // finally-based cleanup, cache rollback, retry or success-bool policy.
        checker[PendingCountOffset] = 0;
        return CheckerTickOutcome.Completed;
    }

    private static void New_ValidateSlot(int slot)
    {
        if (slot is < 0 or > 9)
            throw new InvalidOperationException("NEW safety guard: slot must be 0..9 before dispatch/advance.");
    }
}
