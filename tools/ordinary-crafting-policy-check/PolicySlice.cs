using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;
internal static class OrdinaryCraftingPolicy
{
    internal const string Id = "new-known-ordinary-recipe1-stamina100-reserved2-3000ms-singleton-v1";
    internal const string SourceSha256 = "fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812";
    internal const int InitialStamina = 100, Cost = 2, DurationMs = 3000, MaximumReceipts = 128, TerminalReserveBytes = 2048;
    internal static StoredCraftReceipt? Pending(StoredAdventurePlayer p) => p.OrdinaryCrafting?.Receipts.LastOrDefault() is { Status: "pending" } r ? r : null;
    internal static bool RequestValid(string? id) => OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(id);
    internal static bool IsProduct(StoredAdventureItem item) => item.Genre == 1 && item.Detail == 1 && item.Particular == 1;
}
