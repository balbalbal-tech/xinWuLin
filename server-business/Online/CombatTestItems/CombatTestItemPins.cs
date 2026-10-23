namespace Jianxia2.BusinessHost.CombatTestItems;
internal static class CombatTestItemPins
{
    internal const string CatalogSha256 = "63492b902dad38ff09a3b216af76b70b7a5c08e60554e15bdebf2469276f355d";
    internal static readonly IReadOnlyList<CombatTestItemDefinition> Items = CombatTestItemCatalog.ReadPinnedDefinitions();
    internal static readonly IReadOnlyList<CombatTestItemDefinition> DefaultLoadout = CombatTestItemCatalog.ReadDefaultLoadout(Items);
}
