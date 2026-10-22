namespace Jianxia2.BusinessHost.SourceItems;

// No persistence and no second ledger: 'receipts' is projected from authoritative task finish receipts.
// Task owner MUST validate source task/action membership, completion and EXP/flags before calling this adapter.
// The adapter never calls TaskFlow.Validate or BusinessStore.Validate, preventing validation recursion.
internal static class TaskOnlySourceItemInventoryAdapter
{
    internal const string Producer = "task-finish-source-item-v1";
    internal static SourceItemGrantProposal Stage(SourceItemCatalog catalog, AuthorizedTaskItemGrant authority,
        SourceItemInventorySnapshot snapshot, IReadOnlyList<SourceItemGrantReceipt> verifiedTaskReceipts,
        int requiredFreeCells, int requiredFreeWeight)
    {
        var producer = Validate(catalog, snapshot, verifiedTaskReceipts);
        var c = authority.Context;
        // Preserve durable replay without allocating or checking a changed revision/space reserve.
        if (verifiedTaskReceipts.Any(r => r.Context.TaskId == c.TaskId && r.Context.ActionSourceId == c.ActionSourceId))
            return SourceItemGrantPolicy.Stage(authority, snapshot, null, verifiedTaskReceipts, requiredFreeCells, requiredFreeWeight);
        var allocation = SharedDynamicInventoryAllocator.Reserve(producer.Owner, new[] { producer }, snapshot.NextInstanceId, snapshot.PlayerRevision, 1);
        return SourceItemGrantPolicy.Stage(authority, snapshot, allocation, verifiedTaskReceipts, requiredFreeCells, requiredFreeWeight);
    }
    internal static ValidatedDynamicInventoryProducer Validate(SourceItemCatalog catalog, SourceItemInventorySnapshot snapshot,
        IReadOnlyList<SourceItemGrantReceipt> verifiedTaskReceipts)
    {
        SourceItemGrantPolicy.ValidateInventory(snapshot);
        SourceItemGrantPolicy.ValidateHistory(verifiedTaskReceipts, snapshot.OwnerId, snapshot.OwnerGeneration);
        if (snapshot.Equipment.Count != 0 || snapshot.Items.Count != verifiedTaskReceipts.Count ||
            !snapshot.Items.Keys.ToHashSet().SetEquals(verifiedTaskReceipts.Select(r => r.InstanceId)))
            throw new InvalidDataException("source_item_task_only_inventory_membership");
        foreach (var receipt in verifiedTaskReceipts)
        {
            var definition = AuthorizedTaskItemGrant.FromCompiledFinish(catalog, receipt.Context, receipt.RawSourceArguments, receipt.Name).Definition;
            if (!SourceItemGrantPolicy.ReceiptMatchesDefinition(receipt, definition)) throw new InvalidDataException("source_item_task_only_definition");
            SourceItemGrantPolicy.ValidateOwnedReceipt(receipt, snapshot);
            var item = snapshot.Items[receipt.InstanceId];
            // Existing StoredAdventureItem.EquipmentSlot=0 is a NEW declared no-equip capability, not a native slot.
            // Actual ownership is still determined solely by bag/equipment location collections.
            if (item.SourceKey != receipt.Key || item.Name != receipt.Name || item.RequiredLevelMetadata != receipt.RequiredLevelMetadata ||
                item.EquipmentSlot != 0 || item.SourceCatalogSha256 != receipt.DefinitionIdentity)
                throw new InvalidDataException("source_item_task_only_actual_metadata");
        }
        var owner = new DynamicInventoryOwner(snapshot.OwnerId, snapshot.OwnerGeneration);
        var producer = new ValidatedDynamicInventoryProducer(owner, Producer, Array.AsReadOnly(verifiedTaskReceipts.Select(r =>
            new DynamicInventoryGrantStamp(r.InstanceId, r.Context.AcceptedMs, r.Context.PlayerRevisionAfter,
                r.Context.OperationId, ReceiptIdentity(r))).ToArray()));
        SharedDynamicInventoryAllocator.Validate(owner, new[] { producer }, snapshot.NextInstanceId);
        return producer;
    }
    internal static string ReceiptIdentity(SourceItemGrantReceipt r) => SourceItemCatalog.Digest(FormattableString.Invariant(
        $"{Producer}\n{r.Context.OwnerId}\n{r.Context.OwnerGeneration}\n{r.Context.Sequence}\n{r.Context.TaskId}\n{r.Context.ActionSourceId}\n{r.Context.TaskDefinitionIdentity}\n{r.Context.OperationId}\n{r.Context.RequestHash}\n{r.Context.PlayerRevisionAfter}\n{r.Context.AcceptedMs}\n{r.InstanceId}\n{r.DefinitionIdentity}\n{r.InitialBagCell}"));
}
