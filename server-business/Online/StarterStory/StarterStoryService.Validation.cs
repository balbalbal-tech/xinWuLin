using Jianxia2.BusinessHost.Adventure;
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
            ValidatePlayer(player, actor);
        }
    }
    private static void ValidatePlayer(StoredAdventurePlayer p, LearningActor actor)
    {
        if (p.Tasks is null || p.Tasks.Count != AdventureInitialPolicy.TaskIds.Count || AdventureInitialPolicy.TaskIds.Any(id => !p.Tasks.ContainsKey(id)))
            throw new InvalidDataException("starter_tasks_incomplete");
        long allBits = StarterStoryPolicy.CompletionMask(261) | StarterStoryPolicy.CompletionMask(262) | StarterStoryPolicy.CompletionMask(263);
        if ((p.Tasks[3016] & ~allBits) != 0 || p.Tasks[2956] is not (0 or 261 or 262 or 263) ||
            p.Tasks[3359] is < 0 or > 3 || p.Tasks[3378] is < int.MinValue or > int.MaxValue ||
            Enumerable.Range(2978, 30).Any(id => p.Tasks[id] != 0)) throw new InvalidDataException("starter_task_domain");
        var active = Enumerable.Range(2968, 10).Select(id => p.Tasks[id]).Where(value => value != 0).ToArray();
        if (active.Length > 1 || active.Any(id => id is < 261 or > 263) ||
            active.Any(id => Complete(p, checked((int)id)))) throw new InvalidDataException("starter_active_task_domain");
        int completed = Enumerable.Range(261, 3).Count(id => Complete(p, id));
        if (Enumerable.Range(261, completed).Any(id => !Complete(p, id)) ||
            (active.Length == 1 && active[0] != 261 + completed) || p.Tasks[3359] != completed + active.Length)
            throw new InvalidDataException("starter_task_progress_order");
        // Source3378 is untouched until task263 acceptance; afterwards both source
        // writes set it to0. Its previous value is not guessed on older phases.
        if ((Complete(p, 263) || active.Contains(263)) && p.Tasks[3378] != 0)
            throw new InvalidDataException("starter_task3378_partial");
        if (p.Experience is < 0 or > StarterStoryPolicy.ExperienceCap || actor.Economy?.Cash is null || actor.Economy.Cash < 0)
            throw new InvalidDataException("starter_reward_domain");
        AdventureCreationService.ValidateInventory(p.Inventory, actor.Level);
        var rewards = p.Inventory.Items.Values.Where(item =>
            item.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256 ||
            (item.Genre == StarterStoryCatalog.RewardGenre && item.Detail == StarterStoryCatalog.RewardDetail && item.Particular == StarterStoryCatalog.RewardParticular)).ToArray();
        // Completion records history, not current assets. Later legitimate
        // spending, growth, trading or consumption may remove the reward/balance.
        // Only instances actually held now have their pinned metadata checked.
        if (rewards.Any(item => !IsSourceWeapon(item)))
            throw new InvalidDataException("starter_reward_item_binding");
    }

    private StarterStoryView Project(StoredAdventurePlayer player, LearningActor actor, string npcKey)
    {
        var tasks = catalog.Definitions.Values.OrderBy(task => task.Id).Select(task =>
        {
            string accept = AcceptCode(player, actor, npcKey, task.Id), finish = FinishCode(player, actor, npcKey, task.Id);
            return new StarterStoryTaskView(task.Id, task.Name, task.FromKey, task.ToKey, ActiveSlot(player, task.Id) != 0,
                Complete(player, task.Id), ObjectiveMet(player, task.Id), accept.Length == 0, finish.Length == 0, accept, finish,
                RenderDialogue(task.AcceptDialogue, task.FromNpc), RenderDialogue(task.FinishDialogue, task.ToNpc));
        }).ToArray();
        var items = player.Inventory.Items.Values.OrderBy(item => item.InstanceId).Select(item => new StarterStoryItemView(
            item.InstanceId, item.Generation, item.Genre, item.Detail, item.Particular, item.Name, item.Quantity,
            player.Inventory.BagSlots.IndexOf(item.InstanceId),
            player.Inventory.Equipment.SingleOrDefault(pair => pair.Value == item.InstanceId).Key,
            item.Weight, item.RequiredLevel, item.SourceCatalogSha256)).ToArray();
        return new(player.CharacterId, player.CharacterGeneration, player.Revision, actor.Level, player.Experience, actor.Economy!.Cash!.Value,
            player.Inventory.FreeCells, player.Inventory.CurrentWeight, player.Inventory.MaximumWeight, player.Tasks[3359], player.Tasks[3378],
            Array.AsReadOnly(tasks), Array.AsReadOnly(items), Complete(player, 261) ? 1 : 0, StarterStoryCatalog.SourceSha256, StarterStoryPolicy.Id);
    }

    // Source gtask_head.lua dialog_string_deal line845. Only NpcName occurs in
    // the pinned three-task lines; no other placeholder or new narration is
    // invented. Raw unmodified source text remains available from the catalog.
    private static IReadOnlyList<string> RenderDialogue(IReadOnlyList<string> source, string npcName) =>
        Array.AsReadOnly(source.Select(line => line.Replace("NpcName", "<color=green>" + npcName + "<color>", StringComparison.Ordinal)).ToArray());
}
