using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal void RunTaskJournalPendingChecks()
    {
        // Explicit controller fixture; no production network or durable mutation.
        if (!TaskJournalReadAvailable) throw new InvalidDataException("journal_initial_read_gate");
        var request = new EmptyRequest { RequestId = "journal-crafting-fixture" };
        var pending = new CraftingPending(request.RequestId, OrdinaryCraftingOp.StateRequest, 1, 1, 1, 1, request, 7);
        _pendingOrdinaryCrafting = pending;
        if (TaskJournalReadAvailable || !ReferenceEquals(_pendingOrdinaryCrafting, pending) || !ReferenceEquals(_pendingOrdinaryCrafting.Request, request))
            throw new InvalidDataException("journal_read_must_preserve_pending_craft_identity");
        _pendingOrdinaryCrafting = pending with { Opcode = OrdinaryCraftingOp.Start };
        if (TaskJournalReadAvailable) throw new InvalidDataException("journal_blocks_pending_craft_start");
        _pendingOrdinaryCrafting = pending with { Opcode = OrdinaryCraftingOp.Cancel };
        if (TaskJournalReadAvailable) throw new InvalidDataException("journal_blocks_pending_craft_cancel");
        _pendingOrdinaryCrafting = null;
        _ordinaryCraftingState = new(1, 1, 1, 1, true, "fixture", 1, 100, 100, 1, 99, false, "",
            new(1, "fixture", 1, "fixture", 1, 1, 1, 1, 3000, 3, "fixture", 1, 1, 1, 1, 1),
            new("craft-timer", 1, long.MaxValue), null);
        if (!TaskJournalReadAvailable || _ordinaryCraftingState.Pending?.CraftRequestId != "craft-timer")
            throw new InvalidDataException("journal_allows_acknowledged_server_timer_without_cancelling");
        _ordinaryCraftingState = null;
    }
}
