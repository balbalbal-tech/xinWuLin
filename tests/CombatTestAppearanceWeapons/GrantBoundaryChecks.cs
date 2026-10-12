using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestItems;

internal static class GrantBoundaryChecks
{
    // The closed test stock normally fits in the bag. These are explicitly
    // synthetic unit-boundary inventories, never accepted/saved world fixtures.
    internal static void Run(Action<bool, string> check)
    {
        var grant = typeof(CombatTestItemPolicy).GetMethod("Grant", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("grant_method_missing");
        string? Apply(StoredAdventureInventory i, StoredCombatTestItems ledger) => (string?)grant.Invoke(QaEnvironment.Items,
            new object[] { i, ledger, CombatTestAppearanceWeaponCatalog.Action, new string('a', 32), 1000L });
        string Bytes(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
        StoredAdventureInventory Boundary(int cells, int weight = 0)
        {
            var i = new StoredAdventureInventory { Version = 2, Width = 8, Height = 8, MaximumWeight = CombatTestItemPolicy.MaximumWeight };
            for (int n = 1; n <= 64 - cells; n++)
            {
                i.Items.Add(n, new() { InstanceId = n, Genre = 99, Quantity = 1, Weight = n == 1 ? weight : 0 });
                i.BagSlots.Add(n);
            }
            i.BagSlots.AddRange(Enumerable.Repeat(0L, cells)); i.NextInstanceId = 65 - cells;
            return i;
        }
        foreach (int free in new[] { 0, 1 })
        {
            var inventory = Boundary(free); var ledger = new StoredCombatTestItems();
            string before = Bytes(inventory), history = Bytes(ledger);
            check(Apply(inventory, ledger) == "combat_test_item_bag_full", "synthetic_" + free + "_free_cells_denied");
            check(before == Bytes(inventory) && history == Bytes(ledger), "synthetic_capacity_denial_has_no_partial_grant_" + free);
        }
        {
            var inventory = Boundary(2); var ledger = new StoredCombatTestItems();
            check(Apply(inventory, ledger) is null && inventory.FreeCells == 0, "synthetic_exact_two_cells_grants_both");
            check(ledger.Grants.Single().Deltas.Count == 2 && ledger.Grants.Single().CatalogSha256 == CombatTestAppearanceWeaponCatalog.CatalogSha256,
                "synthetic_two_item_grant_has_independent_catalog_receipt");
        }
        foreach (int weight in new[] { CombatTestItemPolicy.MaximumWeight - 60, CombatTestItemPolicy.MaximumWeight - 59 })
        {
            var inventory = Boundary(63, weight); var ledger = new StoredCombatTestItems(); string before = Bytes(inventory);
            string? code = Apply(inventory, ledger);
            if (weight == CombatTestItemPolicy.MaximumWeight - 60)
                check(code is null && inventory.CurrentWeight == CombatTestItemPolicy.MaximumWeight, "synthetic_exact_weight_boundary_admitted");
            else check(code == "combat_test_item_weight_full" && Bytes(inventory) == before && ledger.Grants.Count == 0,
                "synthetic_one_over_weight_rejected_without_mutation");
        }
    }
}
