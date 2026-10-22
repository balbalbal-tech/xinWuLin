using System.Collections.ObjectModel;
using System.Globalization;

namespace Jianxia2.BusinessHost.SourceItems;

// These are transient read-only observations of the existing inventory, NOT a persisted bag or allocator.
internal sealed record SourceInventoryObservedItem(long InstanceId, int InstanceGeneration, int Quantity, int Weight,
    SourceItemKey? SourceKey = null, string? Name = null, int? RequiredLevelMetadata = null,
    int? EquipmentSlot = null, string? SourceCatalogSha256 = null);
internal sealed record SourceItemInventorySnapshot(uint OwnerId, int OwnerGeneration, long PlayerRevision, long NextInstanceId,
    int Width, int Height, int MaximumWeight, IReadOnlyList<long> BagCells,
    IReadOnlyDictionary<int, long> Equipment, IReadOnlyDictionary<long, SourceInventoryObservedItem> Items);

internal sealed record SourceItemGrantContext(long Sequence, int TaskId, int ActionSourceId, string TaskDefinitionIdentity,
    string OperationId, string RequestHash, uint OwnerId, int OwnerGeneration, long PlayerRevisionBefore,
    long PlayerRevisionAfter, long AcceptedMs);

// Only server-compiled finish actions may construct this object. Source parsing alone grants no permission.
// Task eligibility, selected NPC, session, source action membership and durable commit remain with the task owner.
internal sealed class AuthorizedTaskItemGrant
{
    private AuthorizedTaskItemGrant(SourceItemGrantDefinition definition, SourceItemGrantContext context, string rawArguments)
    { Definition = definition; Context = context; RawArguments = rawArguments; }
    internal SourceItemGrantDefinition Definition { get; }
    internal SourceItemGrantContext Context { get; }
    internal string RawArguments { get; }
    internal static AuthorizedTaskItemGrant FromCompiledFinish(SourceItemCatalog catalog, SourceItemGrantContext context,
        string sourceArguments, string sourceRewardName)
    {
        if (context is null || context.Sequence < 1 || context.TaskId < 1 || context.ActionSourceId < 1 ||
            !SourceItemCatalog.Hash(context.TaskDefinitionIdentity) || !SourceItemCatalog.Hash(context.OperationId) ||
            !SourceItemCatalog.Hash(context.RequestHash) || context.OwnerId == 0 || context.OwnerGeneration < 1 ||
            context.PlayerRevisionBefore < 1 || context.PlayerRevisionBefore == long.MaxValue ||
            context.PlayerRevisionAfter != context.PlayerRevisionBefore + 1 || context.AcceptedMs < 0 ||
            sourceArguments is not { Length: >= 1 and <= 512 }) throw new InvalidOperationException("source_item_task_authorization_shape");
        var definition = catalog.ResolveGrantArguments(sourceArguments, sourceRewardName);
        return new(definition, context, sourceArguments);
    }
}

// This receipt is persisted only inside the same task finish transaction/ledger as EXP and task flags.
internal sealed record SourceItemGrantReceipt(SourceItemGrantContext Context, SourceItemKey Key, string SourceIdentity,
    string DefinitionIdentity, string CapabilityIdentity, string RawSourceArguments, long InstanceId,
    int InstanceGeneration, int Quantity, int InitialBagCell, string Name, int Weight, int RequiredLevelMetadata);
internal sealed record SourceItemAppend(SourceItemKey Key, string DefinitionIdentity, string SourceIdentity,
    string CapabilityIdentity, long InstanceId, int InstanceGeneration, int Quantity, int BagCell,
    string Name, int Weight, int RequiredLevelMetadata);
internal sealed record SourceItemGrantProposal(SourceItemAppend? Append, SourceItemGrantReceipt Receipt,
    long NextInstanceId, bool Replayed);

internal static class SourceItemGrantPolicy
{
    internal static SourceItemGrantProposal Stage(AuthorizedTaskItemGrant authority, SourceItemInventorySnapshot inventory,
        SharedDynamicInventoryReservation? allocation, IReadOnlyList<SourceItemGrantReceipt> priorReceipts,
        int requiredFreeCells, int requiredFreeWeight)
    {
        ArgumentNullException.ThrowIfNull(authority); ArgumentNullException.ThrowIfNull(priorReceipts);
        var c = authority.Context; var d = authority.Definition;
        ValidateInventory(inventory);
        if (c.OwnerId != inventory.OwnerId || c.OwnerGeneration != inventory.OwnerGeneration)
            throw new InvalidOperationException("source_item_owner_or_generation");
        ValidateHistory(priorReceipts, inventory.OwnerId, inventory.OwnerGeneration);
        var prior = priorReceipts.SingleOrDefault(r => r.Context.TaskId == c.TaskId && r.Context.ActionSourceId == c.ActionSourceId);
        if (prior is not null)
        {
            if (prior.Context != c || !ReceiptMatchesDefinition(prior, d) || prior.RawSourceArguments != authority.RawArguments)
                throw new InvalidOperationException("source_item_duplicate_finish_conflict");
            ValidateOwnedReceipt(prior, inventory);
            // Durable replay is before fresh revision/space/allocation gates and never re-adds an item.
            return new(null, prior, inventory.NextInstanceId, true);
        }
        if (priorReceipts.Any(r => r.Context.OperationId == c.OperationId && r.Context.RequestHash != c.RequestHash))
            throw new InvalidOperationException("source_item_operation_conflict");
        if (inventory.PlayerRevision != c.PlayerRevisionBefore || priorReceipts.Any(r => r.Context.Sequence > c.Sequence ||
            r.Context.AcceptedMs > c.AcceptedMs || r.Context.PlayerRevisionAfter > c.PlayerRevisionBefore))
            throw new InvalidOperationException("source_item_stale_or_clock_rollback");
        if (requiredFreeCells < 0 || requiredFreeWeight < 0) throw new InvalidOperationException("source_item_reserve_domain");
        int free = inventory.BagCells.Count(i => i == 0);
        long weight = Weight(inventory);
        if (free < Math.Max(requiredFreeCells, 1)) throw new InvalidOperationException("source_item_free_cells");
        if (inventory.MaximumWeight - weight < Math.Max(requiredFreeWeight, d.Weight)) throw new InvalidOperationException("source_item_free_weight");
        if (allocation is null || allocation.Owner.CharacterId != c.OwnerId || allocation.Owner.Generation != c.OwnerGeneration ||
            allocation.PlayerRevision != c.PlayerRevisionBefore || allocation.NextBefore != inventory.NextInstanceId ||
            allocation.InstanceIds.Count != 1 || allocation.InstanceIds[0] != allocation.NextBefore || allocation.InstanceIds[0] is < 10 or >= int.MaxValue ||
            allocation.NextAfter != allocation.InstanceIds[0] + 1 || inventory.Items.ContainsKey(allocation.InstanceIds[0]) ||
            priorReceipts.Any(r => r.InstanceId == allocation.InstanceIds[0]))
            throw new InvalidOperationException("source_item_shared_allocation");
        int cell = Enumerable.Range(0, inventory.BagCells.Count).First(i => inventory.BagCells[i] == 0);
        var receipt = new SourceItemGrantReceipt(c, d.Key, d.Row.Origin.Identity, d.Identity, d.PolicyIdentity,
            authority.RawArguments, allocation.InstanceIds[0], 1, d.Quantity, cell, d.Name, d.Weight, d.RequiredLevelMetadata);
        var append = new SourceItemAppend(d.Key, d.Identity, d.Row.Origin.Identity, d.PolicyIdentity,
            allocation.InstanceIds[0], 1, d.Quantity, cell, d.Name, d.Weight, d.RequiredLevelMetadata);
        return new(append, receipt, allocation.NextAfter, false);
    }

    internal static void ValidateInventory(SourceItemInventorySnapshot s)
    {
        if (s is null || s.OwnerId == 0 || s.OwnerGeneration < 1 || s.PlayerRevision < 1 || s.NextInstanceId is < 1 or > int.MaxValue ||
            s.Width is < 1 or > 64 || s.Height is < 1 or > 64 || s.MaximumWeight < 0 || s.BagCells is null ||
            s.BagCells.Count != checked(s.Width * s.Height) || s.Equipment is null || s.Items is null || s.Items.Count > s.BagCells.Count + 16)
            throw new InvalidDataException("source_item_inventory_shape");
        var located = new HashSet<long>();
        foreach (long id in s.BagCells)
            if (id != 0 && (!s.Items.ContainsKey(id) || !located.Add(id))) throw new InvalidDataException("source_item_bag_ownership");
        foreach (var (slot, id) in s.Equipment)
            if (slot is < 1 or > 16 || !s.Items.ContainsKey(id) || !located.Add(id)) throw new InvalidDataException("source_item_equipment_ownership");
        foreach (var (id, item) in s.Items)
            if (item is null || item.InstanceId != id || id <= 0 || id >= s.NextInstanceId || item.InstanceGeneration < 1 ||
                item.Quantity is < 1 or > 1_000_000 || item.Weight is < 0 or > 1_000_000 || !located.Contains(id))
                throw new InvalidDataException("source_item_observed_item_shape");
        if (located.Count != s.Items.Count || Weight(s) > s.MaximumWeight) throw new InvalidDataException("source_item_inventory_capacity");
    }
    internal static void ValidateHistory(IReadOnlyList<SourceItemGrantReceipt> receipts, uint owner, int generation)
    {
        var ids = new HashSet<long>(); var actions = new HashSet<(int, int)>();
        foreach (var r in receipts)
        {
            if (r is null || r.Context is not { } c || c.OwnerId != owner || c.OwnerGeneration != generation ||
                c.Sequence < 1 || c.TaskId < 1 || c.ActionSourceId < 1 || c.PlayerRevisionBefore < 1 ||
                c.PlayerRevisionBefore == long.MaxValue || c.PlayerRevisionAfter != c.PlayerRevisionBefore + 1 || c.AcceptedMs < 0 ||
                !SourceItemCatalog.Hash(c.TaskDefinitionIdentity) || !SourceItemCatalog.Hash(c.OperationId) || !SourceItemCatalog.Hash(c.RequestHash) ||
                !SourceItemCatalog.Hash(r.SourceIdentity) || !SourceItemCatalog.Hash(r.DefinitionIdentity) || !SourceItemCatalog.Hash(r.CapabilityIdentity) ||
                r.InstanceId is < 10 or >= int.MaxValue || r.InstanceGeneration != 1 || r.Quantity != 1 || r.InitialBagCell < 0 ||
                r.Name is not { Length: >= 1 and <= 128 } || r.Name.Any(char.IsControl) || r.Weight is < 0 or > 1_000_000 ||
                r.RequiredLevelMetadata is < 1 or > 99 || r.RawSourceArguments is not { Length: >= 1 and <= 512 } ||
                r.Key.Genre is < 0 or > 1_000_000 || r.Key.Detail is < 0 or > 1_000_000 || r.Key.Particular is < 0 or > 1_000_000 || !ids.Add(r.InstanceId) || !actions.Add((c.TaskId, c.ActionSourceId)))
                throw new InvalidDataException("source_item_history_shape_or_duplicate");
        }
    }
    internal static bool ReceiptMatchesDefinition(SourceItemGrantReceipt r, SourceItemGrantDefinition d) =>
        r.Key == d.Key && r.SourceIdentity == d.Row.Origin.Identity && r.DefinitionIdentity == d.Identity &&
        r.CapabilityIdentity == d.PolicyIdentity && r.Name == d.Name && r.Weight == d.Weight &&
        r.RequiredLevelMetadata == d.RequiredLevelMetadata && r.Quantity == d.Quantity;
    internal static void ValidateOwnedReceipt(SourceItemGrantReceipt r, SourceItemInventorySnapshot s)
    {
        // Grant-only has no move, consume, drop, equip or storage behavior. Every grant remains at its original bag cell.
        if (r.InitialBagCell >= s.BagCells.Count || s.BagCells[r.InitialBagCell] != r.InstanceId ||
            !s.Items.TryGetValue(r.InstanceId, out var item) || item.InstanceGeneration != r.InstanceGeneration ||
            item.Quantity != r.Quantity || item.Weight != r.Weight || item.SourceKey != r.Key || item.Name != r.Name ||
            item.RequiredLevelMetadata != r.RequiredLevelMetadata || item.EquipmentSlot != 0 || item.SourceCatalogSha256 != r.DefinitionIdentity ||
            s.Equipment.Values.Contains(r.InstanceId) ||
            r.Context.PlayerRevisionAfter > s.PlayerRevision)
            throw new InvalidDataException("source_item_receipt_actual_inventory_mismatch");
    }
    private static long Weight(SourceItemInventorySnapshot s) => s.Items.Values.Sum(i => checked((long)i.Quantity * i.Weight));
}
