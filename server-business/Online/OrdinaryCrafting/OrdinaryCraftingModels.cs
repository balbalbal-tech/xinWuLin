using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;

// Additive, explicit known-creation adoption. Current level is actor.Skills[1];
// stamina is held here once, inventory remains AdventurePlayers.Inventory.
internal sealed class StoredOrdinaryCrafting
{
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public string PolicyId { get; set; } = OrdinaryCraftingPolicy.Id;
    [JsonRequired] public string SourceSha256 { get; set; } = OrdinaryCraftingPolicy.SourceSha256;
    [JsonRequired] public string OriginalCreationPolicySha256 { get; set; } = "";
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long AdoptionActorRevision { get; set; }
    [JsonRequired] public long AdoptionPlayerRevision { get; set; }
    [JsonRequired] public int Stamina { get; set; } = OrdinaryCraftingPolicy.InitialStamina;
    [JsonRequired] public List<StoredCraftReceipt> Receipts { get; set; } = [];
}
internal sealed class StoredCraftReceipt
{
    [JsonRequired] public string RequestId { get; set; } = "";
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public int RecipeId { get; set; } = 1;
    [JsonRequired] public long ExpectedActorRevision { get; set; }
    [JsonRequired] public long ExpectedPlayerRevision { get; set; }
    [JsonRequired] public long StartedUnixMs { get; set; }
    [JsonRequired] public long DueUnixMs { get; set; }
    [JsonRequired] public string ExecutionEpoch { get; set; } = "";
    [JsonRequired] public long OwnerSession { get; set; }
    [JsonRequired] public AdventurePosition StartPosition { get; set; }
    [JsonRequired] public string Status { get; set; } = "pending";
    [JsonRequired] public string Code { get; set; } = "";
    [JsonRequired] public long TerminalUnixMs { get; set; }
    [JsonRequired] public long TerminalActorRevision { get; set; }
    [JsonRequired] public long TerminalPlayerRevision { get; set; }
    [JsonRequired] public long ItemInstanceId { get; set; }
    [JsonRequired] public string CancelRequestId { get; set; } = "";
    [JsonRequired] public long CancelExpectedActorRevision { get; set; }
    [JsonRequired] public long CancelExpectedPlayerRevision { get; set; }
}
internal sealed record OrdinaryCraftingCaller(uint CharacterId, int Generation, string Account, long OwnerToken);
internal sealed record OrdinaryCraftingResult(bool Accepted, bool Saved, string Code, bool WasReplay = false);
internal static class OrdinaryCraftingPolicy
{
    internal const string Id = "new-known-ordinary-recipe1-stamina100-reserved2-3000ms-singleton-v1";
    internal const string SourceSha256 = "fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812";
    internal const int InitialStamina = 100, Cost = 2, DurationMs = 3000, MaximumReceipts = 128, TerminalReserveBytes = 2048;
    internal static StoredCraftReceipt? Pending(StoredAdventurePlayer p) => p.OrdinaryCrafting?.Receipts.LastOrDefault() is { Status: "pending" } r ? r : null;
    internal static bool RequestValid(string? id) => OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(id);
    internal static bool IsProduct(StoredAdventureItem item) => item.Genre == 1 && item.Detail == 1 && item.Particular == 1;
}
