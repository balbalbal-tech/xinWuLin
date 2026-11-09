using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.FactionTravel;

internal static class QaEnvironment
{
    internal static string ItemsRoot { get; private set; } = "";
    internal static CombatTestMapCatalog Catalog { get; private set; } = null!;
    internal static AdventureMapCatalog Maps { get; private set; } = null!;
    internal static CombatTestItemPolicy Items { get; private set; } = null!;
    internal static void Initialize(string tree)
    {
        string online = Path.Combine(tree, "server-business/Online");
        ItemsRoot = Path.Combine(online, "CombatTestItems/Resources");
        Items = new(ItemsRoot);
        Catalog = CombatTestMapCatalog.Load(Path.Combine(online, "CombatTestMap/Resources"));
        var quanzhou = AdventureNavigation.Load(Path.Combine(online, "Adventure/Resources/quanzhou-navigation.json.gz"));
        Maps = new(quanzhou, null, Catalog.Navigation);
    }
    internal static BusinessStore OpenStore(string path, bool enabled, CombatTestCombatRules? rules = null)
    {
        var worlds = enabled
            ? Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(105).ToHashSet()
            : Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.ToHashSet();
        var store = new BusinessStore(path, permittedWorlds: worlds, travelMaps: Maps, combatTestEnabled: enabled);
        try
        {
            var combat = new CombatTestCombatService(Catalog, rules ?? CombatTestCombatRules.Load(null));
            store.ValidateCombatTestExtra = state =>
            {
                if (state.CombatTestWorld is not { } world) return;
                foreach (var (id, p) in state.AdventurePlayers)
                    if (!Maps.Contains(p.Position) || !Maps.BindingMatches(p)) throw new InvalidDataException("qa_current_navigation");
                foreach (var (id, t) in world.Players)
                {
                    if (t.Combat is { } c && !Maps.Contains(c.ReturnPosition)) throw new InvalidDataException("qa_return_navigation");
                    combat.Validate(state, id);
                }
            };
            store.ValidateCombatTestExtra(store.State);
            return store;
        }
        catch { store.Dispose(); throw; }
    }
    internal static void HookService(CombatTestService service, CombatTestCombatRules rules, TimeProvider clock)
    {
        var combat = new CombatTestCombatService(Catalog, rules);
        service.ApplyExtraCommand = (state, id, q, now) => CombatTestItemPolicy.Handles(q.Action)
            ? Items.Apply(state, id, q.Action, q.ItemInstanceId, q.ItemGeneration, q.EquipmentSlot, q.OperationId, now, q.BagMove, q.EquipmentBagDrop)
            : combat.Apply(state, id, q, now);
        service.DecorateState = (state, id, view) => view with
        {
            Items = CombatTestItemPolicy.View(state, id, clock.GetUtcNow().ToUnixTimeMilliseconds()),
            Combat = combat.Snapshot(state, id, clock.GetUtcNow().ToUnixTimeMilliseconds()),
            EquippedWeaponType = CombatTestItemPolicy.EquippedStats(state.AdventurePlayers[id]).WeaponType,
            ItemCatalogSha256 = CombatTestItemPolicy.CatalogSha256,
            CombatManaCost = rules.ManaCost, CombatStaminaCost = rules.StaminaCost, CombatCooldownMs = rules.CooldownMs
        };
    }
}
