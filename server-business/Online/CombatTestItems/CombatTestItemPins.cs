namespace Jianxia2.BusinessHost.CombatTestItems;
internal static class CombatTestItemPins
{
    internal const string CatalogSha256 = "206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649";
    internal static readonly IReadOnlyList<CombatTestItemDefinition> Items = CombatTestItemCatalog.ReadPinnedDefinitions();
}
