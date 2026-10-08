using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed partial class StarterStoryService
{
    // Called only after the existing complete player/receipt validation, under
    // the authenticated owner's serialization gate. Never reads current wealth
    // or current item ownership as evidence of a historical award.
    private TaskJournalRewardSnapshot ProjectJournalRewards(StoredAdventurePlayer player)
    {
        var receipts = new List<TaskJournalRewardReceipt>();
        if (player.CityTour is { } city)
            foreach (var receipt in city.Completions.Values.OrderBy(r => r.TaskId))
            {
                var definition = catalog.CityTour!.Definitions[receipt.TaskId].Rewards
                    .SingleOrDefault(reward => reward.Kind == "Item")?.Item;
                TaskJournalItemReceipt[] items = definition is null ? [] :
                    [new(receipt.ItemInstanceId, receipt.ItemGeneration, receipt.ItemPrizeId, definition.Name, receipt.ItemQuantity)];
                receipts.Add(new(receipt.TaskId, receipt.CompletedAtPlayerRevision,
                    checked(receipt.ExperienceAfter - receipt.ExperienceBefore), checked(receipt.CashAfter - receipt.CashBefore), items));
            }
        if (player.StarterTraining?.Completion is { } training)
            receipts.Add(new(273, training.PlayerRevision, checked(training.ExperienceAfter - training.ExperienceBefore),
                checked(training.CashAfter - training.CashBefore), []));
        if (player.StarterTown is { } town)
            foreach (var receipt in town.Completions.Values.OrderBy(r => r.TaskId))
                receipts.Add(new(receipt.TaskId, receipt.PlayerRevision, checked(receipt.ExperienceAfter - receipt.ExperienceBefore),
                    checked(receipt.CashAfter - receipt.CashBefore), []));
        if (player.NoviceHunting is { } novice)
            foreach (var receipt in novice.Completions.Values.OrderBy(r => r.Task))
            {
                // The canonical281 receipt records the issued bag even after it
                // is consumed by a later, separately owned headgear operation.
                TaskJournalItemReceipt[] items = receipt.Task == 281 ?
                    [new(receipt.GrantedItem, 1, 256, "新手头饰包", 1)] : [];
                receipts.Add(new(receipt.Task, receipt.Revision, checked(receipt.ExpAfter - receipt.ExpBefore),
                    checked(receipt.CashAfter - receipt.CashBefore), items));
            }
        return new(player.CharacterId, player.CharacterGeneration, player.Revision, receipts.AsReadOnly());
    }
}
