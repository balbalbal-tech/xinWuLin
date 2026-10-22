namespace Jianxia2.BusinessHost.SourceItems;

// Read-only view; no weapon/medicine TypeId, wire GUID, selected weapon or usable command is fabricated.
internal sealed record SourceItemBagView(long InstanceId, int InstanceGeneration, SourceItemKey SourceKey,
    string SourceIdentity, string DefinitionIdentity, string Name, int Quantity, int BagCell, int Weight,
    string Capability, string PresentationKind, string IconLabel, bool CanEquip, bool CanUse, bool CombatStatsAvailable);
internal static class SourceItemInventoryView
{
    internal static IReadOnlyList<SourceItemBagView> Build(SourceItemCatalog catalog, SourceItemInventorySnapshot inventory,
        IReadOnlyList<SourceItemGrantReceipt> receipts)
    {
        SourceItemGrantPolicy.ValidateInventory(inventory);
        SourceItemGrantPolicy.ValidateHistory(receipts, inventory.OwnerId, inventory.OwnerGeneration);
        var result = new List<SourceItemBagView>();
        foreach (var receipt in receipts)
        {
            var definition = AuthorizedTaskItemGrant.FromCompiledFinish(catalog, receipt.Context, receipt.RawSourceArguments, receipt.Name).Definition;
            if (!SourceItemGrantPolicy.ReceiptMatchesDefinition(receipt, definition)) throw new InvalidDataException("source_item_view_definition");
            SourceItemGrantPolicy.ValidateOwnedReceipt(receipt, inventory);
            // Original SPR art is preserved in source metadata, not claimed to be rendered by the client.
            result.Add(new(receipt.InstanceId, receipt.InstanceGeneration, receipt.Key, receipt.SourceIdentity,
                receipt.DefinitionIdentity, definition.Name, receipt.Quantity, receipt.InitialBagCell, definition.Weight,
                "grant-only", "NEW-text-placeholder-not-source-art", "物品", false, false, false));
        }
        return Array.AsReadOnly(result.OrderBy(v => v.BagCell).ToArray());
    }
}
