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
    // Separate read-only receipt ledger: never append synthetic Tasks/menu entries.
    private OrdinaryContinuationJournalSnapshot ProjectContinuationJournal(StoredAdventurePlayer p)
    {
        var rows=new List<OrdinaryContinuationJournalRow>();
        if(p.Quest283 is { } q283)
            rows.Add(new(283,q283.Acceptance.Data.PlayerRevision,q283.Acceptance.Sha256,
                q283.Completion is null?"accepted":"completed",q283.Completion?.Data.PlayerRevision??0,q283.Completion?.Sha256??"",
                q283.Completion is { } f283?checked(f283.Data.ExperienceAfter-f283.Data.ExperienceBefore):0));
        if(p.Quest293 is { } q293)
            rows.Add(new(293,q293.Acceptance.Data.PlayerRevision,q293.Acceptance.Sha256,
                q293.Completion is null?"accepted":"completed",q293.Completion?.Data.PlayerRevision??0,q293.Completion?.Sha256??"",
                q293.Completion is { } f293?checked(f293.Data.ExperienceAfter-f293.Data.ExperienceBefore):0));
        if(p.Quest294 is { } q294)
            rows.Add(new(294,q294.Acceptance.Data.PlayerRevision,q294.Acceptance.Sha256,
                q294.Completion is null?"accepted":"completed",q294.Completion?.Data.PlayerRevision??0,q294.Completion?.Sha256??"",
                q294.Completion is { } f294?checked(f294.Data.ExperienceAfter-f294.Data.ExperienceBefore):0));
        if(p.Quest295 is { } q295)
            rows.Add(new(295,q295.Acceptance.Data.PlayerRevision,q295.Acceptance.Sha256,
                q295.Completion is null?"accepted":"completed",q295.Completion?.Data.PlayerRevision??0,q295.Completion?.Sha256??"",
                q295.Completion is { } f295?checked(f295.Data.ExperienceAfter-f295.Data.ExperienceBefore):0));
        return new(1,p.CharacterId,p.CharacterGeneration,p.Revision,rows.AsReadOnly());
    }
}
