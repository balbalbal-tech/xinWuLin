using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;

namespace Jianxia2.BusinessHost.CityTour;

internal sealed class StoredCityTourAdoption
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string Kind { get; set; } = "";
    [JsonRequired] public string SourceCatalogSha256 { get; set; } = "";
    // Optional for old saves; absence is accepted only against the known complete
    // consumed baseline. Never auto-filled on load or ordinary save.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ConsumedProjectionIdentity { get; set; }
    [JsonRequired] public string OriginalCreationPolicySha256 { get; set; } = "";
    [JsonRequired] public long PreviousPlayerRevision { get; set; }
    [JsonRequired] public int PreviousInventoryVersion { get; set; }
    [JsonRequired] public int AcceptedTask { get; set; }
    [JsonRequired] public Dictionary<int, StoredCityTourCompletion> Completions { get; set; } = [];
}

internal sealed class StoredCityTourCompletion
{
    [JsonRequired] public int TaskId { get; set; }
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string SourceCatalogSha256 { get; set; } = "";
    [JsonRequired] public long CompletedAtPlayerRevision { get; set; }
    [JsonRequired] public int RequestedExperience { get; set; }
    [JsonRequired] public long ExperienceBefore { get; set; }
    [JsonRequired] public long ExperienceAfter { get; set; }
    [JsonRequired] public long CashBefore { get; set; }
    [JsonRequired] public long CashAfter { get; set; }
    [JsonRequired] public long ItemInstanceId { get; set; }
    [JsonRequired] public int ItemGeneration { get; set; }
    [JsonRequired] public int ItemPrizeId { get; set; }
    [JsonRequired] public int ItemQuantity { get; set; }
}

internal static class CityTourPolicy
{
    internal const string Id = "new-original-citytour264-272-unopened-rewards-v1";
    internal const string FemaleId = "new-original-female-citytour265-272-unopened-rewards-v2";
    internal const string FemaleAdoptionKind = "new-known-female-starter-inventory1-to-city2-on-accept265-v2";
    internal const string AdoptionKind = "new-known-starter-inventory1-to-city2-on-accept264-v1";
    internal static IReadOnlyList<int> CityTaskIds { get; } = Array.AsReadOnly(new[] { 264, 266, 268, 269, 270, 271, 272 });
    internal static IReadOnlyList<int> FullTaskIds { get; } = Array.AsReadOnly(new[] { 261, 262, 263, 264, 266, 268, 269, 270, 271, 272 });
    internal static IReadOnlyList<int> FemaleCityTaskIds { get; } = Array.AsReadOnly(new[] { 265, 267, 268, 269, 270, 271, 272 });
    internal static IReadOnlyList<int> FemaleFullTaskIds { get; } = Array.AsReadOnly(new[] { 261, 262, 263, 265, 267, 268, 269, 270, 271, 272 });
    internal static IReadOnlyList<int> CityTasks(string gender) => gender == "female" ? FemaleCityTaskIds : CityTaskIds;
    internal static IReadOnlyList<int> FullTasks(string gender) => gender == "female" ? FemaleFullTaskIds : FullTaskIds;
    // Historical logical compatibility labels, not current resource-byte authentication.
    internal static string SourceFor(string gender) => gender == "female" ? FemaleStoryCatalog.SourceSha256 : CityTourCatalog.SourceSha256;
    internal static bool IsSource(string source) => source == CityTourCatalog.SourceSha256 || source == FemaleStoryCatalog.SourceSha256;
    internal static int FirstTask(string gender) => gender == "female" ? 265 : 264;
    internal static int PreviousTask(int task, string gender) => gender == "female" ? task switch
    { 265 => 263, 267 => 265, 268 => 267, >= 269 and <= 272 => task - 1, _ => throw new ArgumentOutOfRangeException(nameof(task)) } : PreviousTask(task);
    internal static int PreviousTask(int task) => task switch { 264 => 263, 266 => 264, 268 => 266, >= 269 and <= 272 => task - 1, _ => throw new ArgumentOutOfRangeException(nameof(task)) };
    internal static bool IsCityTask(int task) => CityTaskIds.Contains(task) || FemaleCityTaskIds.Contains(task);

    // Unknown/foreign saves are never upgraded. The caller must validate the
    // complete legacy player before cloning/staging this record. No source task,
    // Body, level, cash, EXP, position, inventory instance or creation fact is reset.
    internal static void AdoptOn264(StoredAdventurePlayer player)
    => Adopt(player, 264);
    internal static void Adopt(StoredAdventurePlayer player, int task) => Adopt(player,task,null);
    internal static void Adopt(StoredAdventurePlayer player, int task, string? consumedProjectionIdentity)
    {
        if (player.CityTour is not null || player.Inventory is null || player.Inventory.Version != 1 ||
            task != FirstTask(player.Gender) || !AdventureInitialPolicy.ProfileValid(player) || player.Revision < 1)
            throw new InvalidDataException("city_adoption_origin");
        if(consumedProjectionIdentity is not null && !CityTourConsumedProjection.IsIdentity(consumedProjectionIdentity))
            throw new InvalidDataException("city_consumed_identity_shape");
        player.CityTour = new() { Version = player.Gender == "female" ? 2 : 1, CharacterId = player.CharacterId, CharacterGeneration = player.CharacterGeneration,
            Kind = player.Gender == "female" ? FemaleAdoptionKind : AdoptionKind, SourceCatalogSha256 = SourceFor(player.Gender),
            ConsumedProjectionIdentity = consumedProjectionIdentity, OriginalCreationPolicySha256 = player.PolicySha256, PreviousPlayerRevision = player.Revision,
            PreviousInventoryVersion = 1, AcceptedTask = task };
        player.Inventory.Version = 2;
    }
    internal static void ValidateAdoption(StoredAdventurePlayer player)
    {
        if (player.Inventory is null) throw new InvalidDataException("city_inventory_missing");
        if (player.CityTour is not { } a)
        {
            if (player.Inventory.Version != 1) throw new InvalidDataException("city_inventory_without_adoption");
            return;
        }
        if (a.ConsumedProjectionIdentity is not null && !CityTourConsumedProjection.IsIdentity(a.ConsumedProjectionIdentity))
            throw new InvalidDataException("city_consumed_identity_shape");
        if (a.Version != (player.Gender == "female" ? 2 : 1) || a.CharacterId != player.CharacterId || a.CharacterGeneration != player.CharacterGeneration ||
            a.Kind != (player.Gender == "female" ? FemaleAdoptionKind : AdoptionKind) || a.SourceCatalogSha256 != SourceFor(player.Gender) ||
            a.OriginalCreationPolicySha256 != player.PolicySha256 || a.PreviousInventoryVersion != 1 || a.AcceptedTask != FirstTask(player.Gender) ||
            a.PreviousPlayerRevision < 1 || a.PreviousPlayerRevision >= player.Revision || player.Inventory.Version != 2 ||
            !AdventureInitialPolicy.ProfileValid(player) || a.Completions is null || a.Completions.Count > CityTasks(player.Gender).Count)
            throw new InvalidDataException("city_adoption_schema");
    }
    internal static void ValidateCompletions(StoredAdventurePlayer player, Func<int, bool> complete)
    {
        if (player.CityTour is not { } adoption) return;
        var receipts = adoption.Completions;
        var sequence = CityTasks(player.Gender);
        if (receipts.Keys.Any(id => !sequence.Contains(id) || !complete(id)) || sequence.Any(id => complete(id) != receipts.ContainsKey(id)))
            throw new InvalidDataException("city_completion_receipt_required");
        long priorRevision = checked(adoption.PreviousPlayerRevision + 1); //264 acceptance revision
        HashSet<long> issued = [];
        foreach (int task in sequence.Where(complete))
        {
            var r = receipts[task];
            int experience = task is 264 or 265 or 266 or 267 ? 20 : task == 272 ? 80 : 40;
            int cash = task is 269 or 270 or 271 ? 50 : 0;
            var definition = task switch { 264 or 265 => CityTourCatalog.Bag, 266 or 267 => CityTourCatalog.Jade, 268 => CityTourCatalog.Medicine, _ => null };
            if (r is null || r.TaskId != task || r.CharacterId != player.CharacterId || r.CharacterGeneration != player.CharacterGeneration ||
                r.SourceCatalogSha256 != SourceFor(player.Gender) || r.CompletedAtPlayerRevision <= priorRevision || r.CompletedAtPlayerRevision > player.Revision ||
                r.RequestedExperience != experience || r.ExperienceBefore is < 0 or > 2_000_000_000 || r.ExperienceAfter < r.ExperienceBefore ||
                r.ExperienceAfter > Math.Min(2_000_000_000, r.ExperienceBefore + experience) ||
                r.CashBefore < 0 || r.CashBefore > long.MaxValue - cash || r.CashAfter != r.CashBefore + cash)
                throw new InvalidDataException("city_completion_receipt_schema");
            if (definition is null)
            {
                if (r.ItemInstanceId != 0 || r.ItemGeneration != 0 || r.ItemPrizeId != 0 || r.ItemQuantity != 0)
                    throw new InvalidDataException("city_completion_unexpected_item");
            }
            else if (r.ItemInstanceId < 1 || r.ItemInstanceId >= player.Inventory.NextInstanceId || r.ItemInstanceId > int.MaxValue ||
                r.ItemGeneration != 1 || r.ItemPrizeId != definition.PrizeId || r.ItemQuantity != definition.Quantity || !issued.Add(r.ItemInstanceId))
                throw new InvalidDataException("city_completion_item_receipt");
            priorRevision = r.CompletedAtPlayerRevision;
        }
        // A held reward must come from the exact committed issuance. A consumed
        // item may be absent or reduced; completion never demands its retention.
        // Splitting/merging/trading with this catalog requires a future explicit
        // inventory provenance extension, not an unrecorded new issuance.
        foreach (var item in player.Inventory.Items.Values)
        {
            var definition = ItemDefinition(item);
            if (definition is null && !IsSource(item.SourceCatalogSha256)) continue;
            var receipt = receipts.Values.SingleOrDefault(r => r.ItemInstanceId == item.InstanceId);
            if (definition is null || receipt is null || receipt.ItemGeneration != item.Generation || receipt.ItemPrizeId != definition.PrizeId ||
                item.Quantity > receipt.ItemQuantity || item.SourceCatalogSha256 != SourceFor(player.Gender) || !IsPinnedItem(item, definition))
                throw new InvalidDataException("city_held_item_without_issuance");
        }
    }
    internal static CityTourItemDefinition? ItemDefinition(StoredAdventureItem item) =>
        CityTourCatalog.Items.SingleOrDefault(d => d.Genre == item.Genre && d.Detail == item.Detail && d.Particular == item.Particular);
    internal static bool IsPinnedItem(StoredAdventureItem item, CityTourItemDefinition definition) =>
        IsSource(item.SourceCatalogSha256) && item.Genre == definition.Genre && item.Detail == definition.Detail &&
        item.Particular == definition.Particular && item.Name == definition.Name && item.Weight == definition.Weight &&
        item.RequiredLevel == definition.RequiredLevel && item.EquipmentSlot == definition.EquipmentSlot &&
        item.Quantity >= 1 && item.Quantity <= definition.MaximumStack;
    internal static bool QuantityValid(StoredAdventureItem item, int inventoryVersion)
    {
        if (inventoryVersion == 1) return item.Quantity == 1;
        if (inventoryVersion != 2) return false;
        var definition = ItemDefinition(item);
        return definition is null ? item.Quantity == 1 : IsPinnedItem(item, definition);
    }
}
