using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed partial class StarterStoryService
{
    private void ApplyCityRewards(StoredAdventurePlayer player, LearningActor actor, int taskId, List<StarterStoryEffect> effects)
    {
        if (catalog.CityTour is null || player.CityTour is null || !catalog.CityTour.Definitions.TryGetValue(taskId, out var task))
            throw new InvalidDataException("city_reward_scope");
        if (player.CityTour.Completions.ContainsKey(taskId)) throw new InvalidDataException("city_reward_already_issued");
        var receipt = new StoredCityTourCompletion { TaskId = taskId, CharacterId = player.CharacterId, CharacterGeneration = player.CharacterGeneration,
            SourceCatalogSha256 = CityTourPolicy.SourceFor(player.Gender), CompletedAtPlayerRevision = checked(player.Revision + 1),
            ExperienceBefore = player.Experience, CashBefore = actor.Economy!.Cash!.Value };
        foreach (var reward in task.Rewards)
        {
            switch (reward.Kind)
            {
                case "Exp":
                    receipt.RequestedExperience = reward.Amount;
                    long before = player.Experience;
                    long after = awardExperience(before, reward.Amount);
                    if (after < before || after > Math.Min(StarterStoryPolicy.ExperienceCap, checked(before + reward.Amount)))
                        throw new InvalidDataException("starter_experience_adapter_domain");
                    player.Experience = after;
                    effects.Add(new("experience", reward.PrizeId, before, after, StarterStoryPolicy.ExperiencePolicy));
                    break;
                case "Money":
                    before = actor.Economy!.Cash!.Value;
                    actor.Economy.Cash = checked(before + reward.Amount);
                    effects.Add(new("cash", reward.PrizeId, before, actor.Economy.Cash.Value));
                    break;
                case "Item":
                    var definition = reward.Item ?? throw new InvalidDataException("city_item_missing");
                    if (player.Inventory.Version != 2 || player.Inventory.NextInstanceId > int.MaxValue || definition.Quantity < 1 ||
                        definition.Quantity > definition.MaximumStack) throw new InvalidDataException("city_item_admission");
                    int cell = player.Inventory.BagSlots.IndexOf(0);
                    if (cell < 0) throw new InvalidDataException("city_inventory_full");
                    long id = player.Inventory.NextInstanceId;
                    var item = new StoredAdventureItem { InstanceId = id, Generation = 1, Genre = definition.Genre, Detail = definition.Detail,
                        Particular = definition.Particular, Name = definition.Name, Quantity = definition.Quantity, Weight = definition.Weight,
                        RequiredLevel = definition.RequiredLevel, EquipmentSlot = definition.EquipmentSlot, SourceCatalogSha256 = CityTourPolicy.SourceFor(player.Gender) };
                    player.Inventory.Items.Add(id, item); player.Inventory.BagSlots[cell] = id; player.Inventory.NextInstanceId = checked(id + 1);
                    receipt.ItemInstanceId = id; receipt.ItemGeneration = item.Generation;
                    receipt.ItemPrizeId = definition.PrizeId; receipt.ItemQuantity = definition.Quantity;
                    effects.Add(new("item-grant", definition.PrizeId, 0, id, definition.SourceArguments));
                    break;
                default:
                    throw new InvalidDataException("city_reward_unsupported");
            }
        }
        receipt.ExperienceAfter = player.Experience; receipt.CashAfter = actor.Economy!.Cash!.Value;
        player.CityTour.Completions.Add(taskId, receipt);
    }
}
