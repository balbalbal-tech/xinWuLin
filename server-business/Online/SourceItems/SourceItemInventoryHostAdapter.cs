using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.SourceItems;

// Installed in the independent config263 candidate; task transaction wiring remains task-owner controlled.
// Task owner calls this inside its existing OnlineState clone/validate/commit path.
// It owns the final task receipt and publishes Inventory/EXP/flags together after durable commit.
internal sealed record SourceItemHostProposal(StoredAdventureInventory Inventory, SourceItemGrantReceipt Receipt,
    long PlayerRevision, bool Replayed);
internal static class SourceItemInventoryHostAdapter
{
    internal static SourceItemInventorySnapshot Observe(StoredAdventurePlayer player)
    {
        if (player is null || player.Inventory is null || player.Inventory.Version != 1 || player.Inventory.BagSlots is null ||
            player.Inventory.Equipment is null || player.Inventory.Items is null || player.Inventory.Items.Values.Any(v => v is null))
            throw new InvalidDataException("source_item_task_inventory_shape");
        var i = player.Inventory;
        if (i.StorageSlots is not null) throw new InvalidDataException("source_item_task_storage_unsupported");
        return new(player.CharacterId, player.CharacterGeneration, player.Revision, i.NextInstanceId,
            i.Width, i.Height, i.MaximumWeight, Array.AsReadOnly(i.BagSlots.ToArray()),
            new Dictionary<int, long>(i.Equipment), i.Items.ToDictionary(p => p.Key, p =>
                new SourceInventoryObservedItem(p.Value.InstanceId, p.Value.Generation, p.Value.Quantity, p.Value.Weight,
                    new(p.Value.Genre, p.Value.Detail, p.Value.Particular), p.Value.Name, p.Value.RequiredLevel,
                    p.Value.EquipmentSlot, p.Value.SourceCatalogSha256)));
    }
    internal static SourceItemHostProposal StageTaskGrant(SourceItemCatalog catalog, StoredAdventurePlayer player,
        AuthorizedTaskItemGrant authority, IReadOnlyList<SourceItemGrantReceipt> verifiedTaskReceipts,
        int requiredFreeCells, int requiredFreeWeight, IReadOnlyList<SourceItemLocationReceipt>? locations=null)
    {
        var proposal = TaskOnlySourceItemInventoryAdapter.Stage(catalog, authority, Observe(player), verifiedTaskReceipts,
            requiredFreeCells, requiredFreeWeight,locations);
        if (proposal.Replayed) return new(player.Inventory, proposal.Receipt, player.Revision, true);
        var a = proposal.Append ?? throw new InvalidDataException("source_item_missing_append");
        var current = player.Inventory;
        var inventory = new StoredAdventureInventory {
            Version = current.Version, Width = current.Width, Height = current.Height, MaximumWeight = current.MaximumWeight,
            NextInstanceId = proposal.NextInstanceId, BagSlots = [.. current.BagSlots],
            Equipment = new(current.Equipment), Items = current.Items.ToDictionary(p => p.Key, p => Copy(p.Value)), StorageSlots = null
        };
        inventory.Items.Add(a.InstanceId, new StoredAdventureItem {
            InstanceId = a.InstanceId, Generation = a.InstanceGeneration,
            Genre = a.Key.Genre, Detail = a.Key.Detail, Particular = a.Key.Particular,
            Name = a.Name, Quantity = a.Quantity, Weight = a.Weight, RequiredLevel = a.RequiredLevelMetadata,
            EquipmentSlot = authority.Definition.Equipment?.InventorySlot??0, SourceCatalogSha256 = a.DefinitionIdentity
        });
        inventory.BagSlots[a.BagCell] = a.InstanceId;
        return new(inventory, proposal.Receipt, authority.Context.PlayerRevisionAfter, false);
    }
    private static StoredAdventureItem Copy(StoredAdventureItem item) => new() {
        InstanceId = item.InstanceId, Generation = item.Generation, Genre = item.Genre, Detail = item.Detail,
        Particular = item.Particular, Name = item.Name, Quantity = item.Quantity, Weight = item.Weight,
        RequiredLevel = item.RequiredLevel, EquipmentSlot = item.EquipmentSlot, SourceCatalogSha256 = item.SourceCatalogSha256
    };
    internal static void ValidateTaskOnly(SourceItemCatalog catalog, StoredAdventurePlayer player,
        IReadOnlyList<SourceItemGrantReceipt> verifiedTaskReceipts,IReadOnlyList<SourceItemLocationReceipt>? locations=null) =>
        TaskOnlySourceItemInventoryAdapter.Validate(catalog, Observe(player), verifiedTaskReceipts,locations);
}
