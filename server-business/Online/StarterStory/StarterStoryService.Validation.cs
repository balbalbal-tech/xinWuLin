using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.StarterTraining;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed partial class StarterStoryService
{
    // Add this validator to BusinessStore.Validate for all loads and writes. It
    // cannot be deferred until the first story request: partial/tampered snapshots
    // must fail cold admission rather than expose a reward-replay opportunity.
    internal static void Validate(OnlineState state)
    {
        foreach (var (id, player) in state.AdventurePlayers)
        {
            if (!state.Gameplay.Actors.TryGetValue(id, out var actor)) throw new InvalidDataException("starter_actor_missing");
            if (state.CombatTestWorld?.Players.TryGetValue(id, out var test) == true)
            {
                if (CombatTest.CombatTestService.FreshProfileCode(state, id).Length != 0) throw new InvalidDataException("combat_test_mixed_ordinary_history");
                CombatTestItems.CombatTestItemPolicy.ValidatePlayer(player, test, actor.Level);
            }
            else ValidatePlayer(player, actor, state.MobileMetricRecords.TryGetValue(id,out var mobileMetric)&&MobileMedicineInventoryPolicy.HasMedicine(mobileMetric), MobileRootMedicinePolicy.HasMedicine(state,id),HeadgearFocus.HeadgearBirthPolicy.Authorised(state,player));
        }
    }
    private static void ValidatePlayer(StoredAdventurePlayer p, LearningActor actor, bool allowMobileMedicine=false, bool allowRootMedicine=false,bool allowHeadgearFocus=false)
    {
        if(p.MobileTaskFlow is not null)
        {
            MobileTaskFlowPolicy.Structure(p);
            if(p.Experience is <0 or >StarterStoryPolicy.ExperienceCap||actor.Economy?.Cash!=MobileTaskFlowPolicy.StructuralCash(p))throw new InvalidDataException("mobile_task_v2_asset_shape");
            AdventureCreationService.ValidateInventory(p.Inventory,actor.Level);return;
        }
        if (p.Tasks is null || !NoviceHunting.NovicePolicy.TaskDomainValid(p))
            throw new InvalidDataException("starter_tasks_incomplete");
        CityTourPolicy.ValidateAdoption(p);
        IReadOnlyList<int> sequence = p.CityTour is null ? new[] { 261, 262, 263 } :
            p.StarterTraining is null ? CityTourPolicy.FullTasks(p.Gender) : CityTourPolicy.FullTasks(p.Gender).Append(273).ToArray();
        if (p.StarterTown is not null) sequence = sequence.Concat(Enumerable.Range(274, 5)).ToArray();
        if(p.NoviceHunting is not null) sequence=sequence.Concat(Enumerable.Range(279,4)).ToArray();
        if(p.Quest283 is not null) sequence=sequence.Append(283).ToArray();
        NoviceHunting.NovicePolicy.Validate(p,id=>Complete(p,id),id=>ActiveSlot(p,id));
        StarterTownPolicy.Validate(p, id => Complete(p, id), id => ActiveSlot(p, id));
        int trainingSlot = ActiveSlot(p, 273);
        StarterTrainingPolicy.Validate(p, Complete(p, 273), trainingSlot);
        long allBits = sequence.Where(id=>id<280).Aggregate(0L, (mask, id) => mask | StarterStoryPolicy.CompletionMask(id));
        if ((p.Tasks.GetValueOrDefault(3017) & ~((p.Quest283 is null ? 7L : 15L) | (p.Quest293 is null ? 0L : 8192L) | (p.Quest294 is null ? 0L : 16384L) | (p.Quest295 is null ? 0L : 32768L))) != 0 || (p.Tasks[3016] & ~allBits) != 0 || p.Tasks[2956] != 0 &&
            (p.Tasks[2956] is < int.MinValue or > int.MaxValue || !sequence.Contains((int)p.Tasks[2956])) ||
            p.Tasks[3359] < 0 || p.Tasks[3359] > sequence.Count || p.Tasks[3378] is < int.MinValue or > int.MaxValue ||
            Enumerable.Range(2978, 30).Any(id => p.Tasks[id] != 0 && !(trainingSlot != 0 && (id == trainingSlot + 10 || id == trainingSlot + 20)))) throw new InvalidDataException("starter_task_domain");
        //293 owns a separate source statistic (3360), not another increment of3359.
        // Its exact active slot/receipt/bit is checked by Quest293Validation.
        var active = Enumerable.Range(2968, 10).Select(id => p.Tasks[id]).Where(value => value != 0 && !(p.Quest293 is not null && value == 293) && !(p.Quest294 is not null && value == 294) && !(p.Quest295 is not null && value == 295)).ToArray();
        if (active.Length > 1 || active.Any(id => id < int.MinValue || id > int.MaxValue || !sequence.Contains((int)id)) ||
            active.Any(id => Complete(p, checked((int)id)))) throw new InvalidDataException("starter_active_task_domain");
        int completed = sequence.Count(id => Complete(p, id));
        if (sequence.Take(completed).Any(id => !Complete(p, id)) ||
            (active.Length == 1 && (completed >= sequence.Count || active[0] != sequence[completed])) ||
            p.Tasks[3359] != completed + active.Length)
            throw new InvalidDataException("starter_task_progress_order");
        if (p.CityTour is not null && (!Complete(p, 263) || !(Complete(p, CityTourPolicy.FirstTask(p.Gender)) || active.Contains(CityTourPolicy.FirstTask(p.Gender)))))
            throw new InvalidDataException("city_adoption_without_entry");
        // Source3378 is untouched until task263 acceptance; afterwards both source
        // writes set it to0. Its previous value is not guessed on older phases.
        if (p.StarterTown is null && (Complete(p, 263) || active.Contains(263)) && p.Tasks[3378] != 0)
            throw new InvalidDataException("starter_task3378_partial");
        if (p.Experience is < 0 or > StarterStoryPolicy.ExperienceCap || actor.Economy?.Cash is null || actor.Economy.Cash < 0)
            throw new InvalidDataException("starter_reward_domain");
        AdventureCreationService.ValidateInventory(p.Inventory, actor.Level, allowMobileMedicine, allowRootMedicine,allowHeadgearFocus);
        CityTourPolicy.ValidateCompletions(p, id => Complete(p, id));
        var rewards = p.Inventory.Items.Values.Where(item =>
            item.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256 ||
            (item.Genre == StarterStoryCatalog.RewardGenre && item.Detail == StarterStoryCatalog.RewardDetail && item.Particular == StarterStoryCatalog.RewardParticular)).ToArray();
        // Completion records history, not current assets. Later legitimate
        // spending, growth, trading or consumption may remove the reward/balance.
        // Only instances actually held now have their pinned metadata checked.
        if (rewards.Any(item => !IsSourceWeapon(item)))
            throw new InvalidDataException("starter_reward_item_binding");
        foreach (var item in p.Inventory.Items.Values)
        {
            var definition = CityTourPolicy.ItemDefinition(item);
            if (definition is not null || CityTourPolicy.IsSource(item.SourceCatalogSha256))
                if (p.CityTour is null || definition is null || !CityTourPolicy.IsPinnedItem(item, definition))
                    throw new InvalidDataException("city_reward_item_binding");
        }
    }

    private StarterStoryView Project(StoredAdventurePlayer player, LearningActor actor, string npcKey, StarterStoryFixedContactProof? contact=null,OnlineState? itemAuthorityState=null)
    {
        var tasks = catalog.Definitions.Values.Where(task => TaskVisible(player, task.Id)).OrderBy(task => task.Id).Select(task =>
        {
            string accept,finish;
            if(mobileTaskFlow?.AcceptItemAvailabilityEnabled==true&&player.MobileTaskFlow is not null)
            {accept=MobileV2Code(player,actor,npcKey,task.Id,false,contact,itemAuthorityState);finish=MobileV2Code(player,actor,npcKey,task.Id,true,contact,itemAuthorityState);}
            else
            {
                accept = contact is null?AcceptCode(player, actor, npcKey, task.Id):MobileV2Code(player,actor,npcKey,task.Id,false,contact); finish = contact is null?FinishCode(player, actor, npcKey, task.Id):MobileV2Code(player,actor,npcKey,task.Id,true,contact);
            }
            return new StarterStoryTaskView(task.Id, task.Name, task.FromKey, task.ToKey, ActiveSlot(player, task.Id) != 0,
                Complete(player, task.Id), task.Conditions is { } conditions ? player.MobileTaskFlow is not null?MobileV2Conditions(conditions,player,actor,task.Id,true):ConditionsMet(conditions, player, actor, task.Id,true) : ObjectiveMet(player, task.Id), accept.Length == 0, finish.Length == 0, accept, finish,
                RenderDialogue(task.AcceptDialogue, task.FromNpc, state.Characters[player.CharacterId].Name, player.Gender),
                RenderDialogue(task.FinishDialogue, task.ToNpc, state.Characters[player.CharacterId].Name, player.Gender));
        }).ToArray();
        var items = player.Inventory.Items.Values.Where(item=>player.Inventory.StorageSlots?.Contains(item.InstanceId)!=true).OrderBy(item => item.InstanceId).Select(item => new StarterStoryItemView(
            item.InstanceId, item.Generation, item.Genre, item.Detail, item.Particular, item.Name, item.Quantity,
            player.Inventory.BagSlots.IndexOf(item.InstanceId),
            player.Inventory.Equipment.SingleOrDefault(pair => pair.Value == item.InstanceId).Key,
            item.Weight, item.RequiredLevel, item.SourceCatalogSha256)).ToArray();
        return new(player.CharacterId, player.CharacterGeneration, player.Revision, actor.Level, player.Experience, actor.Economy!.Cash!.Value,
            player.Inventory.FreeCells, player.Inventory.CurrentWeight, player.Inventory.MaximumWeight, player.Tasks[3359], player.Tasks[3378],
            Array.AsReadOnly(tasks), Array.AsReadOnly(items), player.MobileTaskFlow is {} taskHistory ? taskHistory.Receipts.Sum(r=>r.Statistics) : Complete(player, 261) ? 1 : 0,
            player.MobileTaskFlow?.CatalogIdentity ?? (catalog.CityTour is null ? StarterStoryCatalog.SourceSha256 : CityTourPolicy.SourceFor(player.Gender)),
            catalog.CityTour is null ? StarterStoryPolicy.Id : player.Gender == "female" ? CityTourPolicy.FemaleId : CityTourPolicy.Id,
            player.CityTour is not null && (Complete(player, 268) || ActiveSlot(player, 268) != 0) ? 1 : 0, player.Inventory.Version, catalog.Training is null ? null : new(StarterTrainingPolicy.Id, StarterTrainingCatalog.SourceSha256,
                player.StarterTraining is not null, player.StarterTraining?.KillCount ?? 0, StarterTrainingPolicy.TargetCount,
                player.StarterTraining?.TriggerCompleted ?? false, player.StarterTraining?.MainTaskNew11B ?? 0), ProjectTown(player), catalog.Novice is null ? null : new(NoviceHunting.NovicePolicy.Id,NoviceHunting.NoviceCatalog.Sha256,player.NoviceHunting is not null,player.NoviceHunting?.Completions.ContainsKey(279)==true)
                { HeldVerifiedTailCount = NoviceHunting.NovicePolicy.BagItems(player).Count(i=>NoviceHunting.NovicePolicy.IsTail(i)&&player.NoviceHunting?.Rabbits.Any(r=>r.ItemInstance==i.InstanceId&&r.PickupRevision>0)==true) })
            { TaskEquipmentReceipts=player.MobileTaskFlow?.EquipmentReceipts.AsReadOnly(),TaskCashReceipts=player.MobileTaskFlow is null?null:Array.AsReadOnly(player.MobileTaskFlow.Receipts.Select(r=>new Jianxia2.Shared.MobileTaskCashReceipt(r.Sequence,player.CharacterId,player.CharacterGeneration,r.TaskId,catalog.Definitions[r.TaskId].SourceRuleIdentity!,r.Finish,r.PlayerRevision,r.AcceptedMs,r.CashBefore,r.CashAward,r.CashAfter)).ToArray()),JournalRewards = player.MobileTaskFlow is null ? ProjectJournalRewards(player) : null, ContinuationJournal = player.MobileTaskFlow is null && !(itemAuthorityState ?? state).MobileMetricRecords.ContainsKey(player.CharacterId) && !(itemAuthorityState ?? state).MobileRuntimeRecords.ContainsKey(player.CharacterId) ? ProjectContinuationJournal(player) : null, TaskItemReceipts=player.MobileTaskFlow is null?null:Array.AsReadOnly(MobileTaskSourceItemPolicy.Receipts(player).Select(SourceItemWireProjection.Receipt).ToArray()) };
    }

    // Source gtask_head845–848 substitutes NpcName, GetSafeName and <sex>.
    // Source gf_GetPlayerSexName returns 大侠 for Sex1, 女侠 for Sex2. Safe-name escaping below is an explicit NEW
    // presentation policy because native GetSafeName behavior is unproved.
    private static IReadOnlyList<string> RenderDialogue(IReadOnlyList<string> source, string npcName, string playerName, string gender)
    {
        string safe = playerName.Replace('<', '＜').Replace('>', '＞').Replace('[', '［').Replace(']', '］');
        return Array.AsReadOnly(source.Select(line => line
            .Replace("NpcName", "<color=green>" + npcName + "<color>", StringComparison.Ordinal)
            .Replace("PlayerName", "<color=green>" + safe + "<color>", StringComparison.Ordinal)
            .Replace("<sex>", gender == "female" ? "女侠" : "大侠", StringComparison.Ordinal)
            .Replace("<person>", gender == "female" ? "女侠" : "少侠", StringComparison.Ordinal)
            .Replace("<bro_sis>", gender == "female" ? "女侠" : "大侠", StringComparison.Ordinal)
            .Replace("<tbro_tsis>", gender == "female" ? "女侠" : "大侠", StringComparison.Ordinal)).ToArray());
    }
}
