using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot0AttributeCaller;
using Jianxia2.Server.GS.Slot7RelationCaller;

namespace Jianxia2.Server.GS.CheckerComposition;

/// <summary>
/// Isolated composition of the recovered default ten-slot checker, its original
/// drain, real callers, helpers, relation algorithm and 0x34 encoder/self route.
/// Sender130b20 and whole AOI64844a remain explicit synchronous external boundaries.
/// </summary>
/// <remarks>
/// NEW managed lifetime owner borrows exactly one stable 448-byte backing memory.
/// Construction only binds and validates its shape/header; it never resets, copies
/// back or changes method bytes, caches, pending bytes or slot. Default constructor
/// dispatch is fixed, not an implementation of arbitrary native member-pointer ABI.
/// The relation arena is canonical and persistent; records/override state may be
/// explicitly shared by several checker instances. Serialized, stable normal-domain
/// access only: no reentrancy, concurrent/alias mutation, retained callback spans,
/// native pointer dereference, rollback, finally cleanup, retries or delivery claim.
/// </remarks>
public sealed class Recovered_CheckerComposition
{
    private readonly Memory<byte> checker;
    private readonly IRecovered_CheckerRawMemory memory;
    private readonly Recovered_CheckerRoutingSource routing;
    private readonly Recovered_Slot0RawMemoryAdapter slot0Memory;
    private readonly Recovered_RecordStore records;
    private readonly Recovered_RelationState relation;
    private readonly IExternal_BoundSlot7Route slot7Route;
    private readonly INew_Slot7Observer? observer;
    private readonly Recovered_CheckerDrain<Recovered_CheckerNpc> drain;

    public Memory<byte> CheckerBytes => checker;
    public New_CheckerRelationBinding RelationBinding { get; }

    public Recovered_CheckerComposition(Memory<byte> checker448, ulong checkerGeneration,
        New_RelationArena arena, IRecovered_CheckerRawMemory sharedRawMemory,
        IExternal_CheckerRoutingBoundaries boundaries, Recovered_RecordStore records,
        Recovered_RelationState relation, ReportCheckerExcessPending diagnostic,
        INew_Slot7Observer? observer = null)
    {
        ArgumentNullException.ThrowIfNull(sharedRawMemory);
        ArgumentNullException.ThrowIfNull(boundaries);
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(relation);
        ArgumentNullException.ThrowIfNull(diagnostic);
        checker = checker448;
        RelationBinding = new New_CheckerRelationBinding(checker448, checkerGeneration, arena);
        memory = sharedRawMemory;
        this.records = records; this.relation = new Recovered_RelationState { ClockSigned64=relation.ClockSigned64 }; foreach(var row in relation.Overrides) this.relation.Overrides.Add(row.Key,new Recovered_RelationOverride(row.Value.Value08,row.Value.Expiry10)); this.observer = observer;
        routing = new Recovered_CheckerRoutingSource(memory, boundaries);
        slot0Memory = new Recovered_Slot0RawMemoryAdapter(memory);
        slot7Route = new RawSlot7Route(memory, boundaries);
        drain = new Recovered_CheckerDrain<Recovered_CheckerNpc>(
            routing.Recovered_ReadCheckerOwnerLink, routing.Recovered_ResolveCheckerNpc,
            ExecuteDefaultSlot, routing.Recovered_Dispatch34FromChecker, diagnostic);
    }

    // Both source early exits happen inside the real drain before slot/count guards.
    public CheckerTickOutcome RunOnce() => drain.Recovered_RunOnce(checker.Span);

    // Reset shares the exact storage/header used by every caller and the binding.
    // Full reset preserves arena allocation/backing bytes; finish=begin empties only
    // the active prefix. Notify0e leaves the relation extent and pending state alone.
    public void FullReset(ulong ownerToken)
        => Recovered_CheckerDataReset.Recovered_ResetDataState(checker.Span, ownerToken);
    public void Notify0e() => Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(checker.Span);

    private void ExecuteDefaultSlot(int slot, Recovered_CheckerNpc npc, Span<byte> liveChecker)
    {
        switch (slot)
        {
            case 0: Recovered_Slot0AttributeCaller.Recovered_Run(liveChecker, npc.Address, slot0Memory); break;
            case 1: Recovered_InplaceAttributeCallers.Recovered_RunSlot1(liveChecker, npc.Address, memory); break;
            case 2: Recovered_InplaceAttributeCallers.Recovered_RunSlot2(liveChecker, npc.Address, memory); break;
            case 3: Recovered_InplaceAttributeCallers.Recovered_RunSlot3(liveChecker, npc.Address, memory); break;
            case 4: Recovered_InplaceAttributeCallers.Recovered_RunSlot4(liveChecker, npc.Address, memory); break;
            case 5: Recovered_InplaceAttributeCallers.Recovered_RunSlot5(liveChecker, npc.Address, memory); break;
            case 6: Recovered_InplaceAttributeCallers.Recovered_RunSlot6(liveChecker, npc.Address, memory); break;
            case 7: Recovered_BoundSlot7RelationCaller.CheckSlot7(RelationBinding, records, relation, slot7Route, observer); break;
            case 8: break; // 0x5317c6 is a source-proven empty body; drain still advances.
            case 9: routing.Recovered_RunSlot9(liveChecker, npc); break;
            default: throw new InvalidOperationException("NEW: default checker slot must be 0..9.");
        }
    }

    private sealed class RawSlot7Route : IExternal_BoundSlot7Route
    {
        private readonly IRecovered_CheckerRawMemory memory;
        private readonly IExternal_CheckerRoutingBoundaries boundaries;
        public RawSlot7Route(IRecovered_CheckerRawMemory memory, IExternal_CheckerRoutingBoundaries boundaries)
            => (this.memory, this.boundaries) = (memory, boundaries);
        public int ReadOwnerLink2fc(ulong ownerToken)
            => unchecked((int)memory.Read32(checked(ownerToken + 0x2fcUL)));
        public Recovered_Slot7Sender? ReadSender130b20()
        {
            ulong global = memory.Read64(Recovered_CheckerRoutingSource.GlobalVariableGot);
            ulong capturedSender = memory.Read64(checked(global + 0x130b20UL));
            if (capturedSender == 0) return null;
            return (int link, ReadOnlySpan<byte> packet) =>
                boundaries.DirectSender130b20(capturedSender, link, packet, packet.Length);
        }
    }
}
