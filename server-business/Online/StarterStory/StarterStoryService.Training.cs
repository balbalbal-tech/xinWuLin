using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterTraining;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed partial class StarterStoryService
{
    private readonly Dictionary<uint, (int Generation, long Timestamp)> trainingAttackTimes = [];
    internal StarterTrainingState? TrainingView(StarterStoryCaller caller)
    {
        if (catalog.Training is null || !TryContext(caller, out var player, out _, out _)) return null;
        var training = player.StarterTraining;
        return new()
        {
            CharacterId = player.CharacterId, CharacterGeneration = player.CharacterGeneration, Revision = player.Revision,
            PositionRevision = player.Revision, PolicyId = StarterTrainingPolicy.Id, SourceCatalogSha256 = StarterTrainingCatalog.SourceSha256,
            Adopted = training is not null, QuestAccepted = ActiveSlot(player, 273) != 0, QuestCompleted = Complete(player, 273),
            KillCount = training?.KillCount ?? 0, RequiredKills = StarterTrainingPolicy.TargetCount,
            TriggerCompleted = training?.TriggerCompleted ?? false, AttackDamage = StarterTrainingPolicy.AttackDamage,
            AttackCooldownMs = StarterTrainingPolicy.AttackCooldownMs, AttackRange = StarterTrainingPolicy.AttackRange,
            ServerUnixMs = time.GetUtcNow().ToUnixTimeMilliseconds(), NextAttackUnixMs = training?.NextAttackUnixMs ?? 0,
            Targets = training?.Targets.OrderBy(t => t.TargetId).Select(t => new StarterTrainingTarget(t.TargetId, t.Generation, t.Name,
                t.Position.Map, AdventureNavigation.ClientMap, AdventureNavigation.Project(t.Position), t.Hp, t.MaxHp,
                training.Deaths.Any(d => d.TargetId == t.TargetId && d.TargetGeneration == t.Generation))).ToArray() ?? []
        };
    }
    internal StarterStoryReply AttackTraining(StarterStoryCaller caller, int targetId, int targetGeneration, long expectedRevision)
    {
        long now = time.GetUtcNow().ToUnixTimeMilliseconds(), timestamp = time.GetTimestamp();
        var result = Execute(caller, expectedRevision, (player, actor) => TrainingAttackCode(player, targetId, targetGeneration, now, timestamp),
            (next, player, actor, effects) =>
            {
                var training = player.StarterTraining!;
                var target = training.Targets.Single(t => t.TargetId == targetId);
                int before = target.Hp; target.Hp = checked(before - StarterTrainingPolicy.AttackDamage);
                long revision = checked(player.Revision + 1);
                training.Hits.Add(new(target.TargetId, target.Generation, player.CharacterId, player.CharacterGeneration, before, target.Hp, revision, now));
                training.NextAttackUnixMs = checked(now + StarterTrainingPolicy.AttackCooldownMs);
                effects.Add(new("training-hit", targetId, before, target.Hp, "NEW fixed10 training action; no original skill damage"));
                if (before > 0 && target.Hp == 0)
                {
                    // Death provenance comes only from this committed HP transition.
                    // Neither caller intent nor a separate diagnostic combat profile
                    // can write source273 objectives or invent a death.
                    training.Deaths.Add(new(target.TargetId, target.Generation, player.CharacterId, player.CharacterGeneration, target.Name, revision));
                    training.KillCount = training.Deaths.Count;
                    effects.Add(new("training-death-credit", 6731, training.KillCount - 1, training.KillCount, target.Name));
                    if (training.KillCount == StarterTrainingPolicy.TargetCount)
                    {
                        training.TriggerCompleted = true;
                        int slot = ActiveSlot(player, 273); player.Tasks[slot + 20] = 1;
                        effects.Add(new("trigger-completed", 6731, 0, 1, "source callback ordinal1; running trigger removed"));
                    }
                }
                // No incoming damage, kill EXP or drops are granted by this policy.
            });
        if (result.Accepted) trainingAttackTimes[caller.CharacterId] = (caller.Generation, timestamp);
        return result;
    }
    private string TrainingAttackCode(StoredAdventurePlayer player, int id, int generation, long now, long timestamp)
    {
        if (catalog.Training is null) return "starter_training_not_enabled";
        if (player.StarterTraining is not { } training || ActiveSlot(player, 273) == 0 || Complete(player, 273)) return "starter_training_quest_required";
        var target = training.Targets.SingleOrDefault(t => t.TargetId == id);
        if (target is null || target.Generation != generation || target.OwnerId != player.CharacterId ||
            target.OwnerGeneration != player.CharacterGeneration || target.Name != StarterTrainingPolicy.TargetName)
            return "starter_training_target_stale";
        if (target.Hp <= 0) return "starter_training_target_dead";
        if (player.Position.Map != target.Position.Map || !navigation.Contains(target.Position) ||
            AdventureNavigation.Distance(AdventureNavigation.Project(player.Position), AdventureNavigation.Project(target.Position)) > StarterTrainingPolicy.AttackRange ||
            !navigation.ContainsSegment(player.Position, target.Position)) return "starter_training_contact_required";
        if (now < 1 || now < player.CreatedUtc.ToUnixTimeMilliseconds() || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - StarterTrainingPolicy.AttackCooldownMs ||
            training.NextAttackUnixMs > now + 300_000) return "starter_training_clock_invalid";
        if (now < training.NextAttackUnixMs) return "starter_training_cooldown";
        if (trainingAttackTimes.TryGetValue(player.CharacterId, out var last) && last.Generation == player.CharacterGeneration)
        {
            double elapsed = time.GetElapsedTime(last.Timestamp, timestamp).TotalMilliseconds;
            if (!double.IsFinite(elapsed) || elapsed < StarterTrainingPolicy.AttackCooldownMs) return "starter_training_cooldown";
        }
        // NEW action is permitted empty-handed or with real owned equipment.
        // Canonical inventory/equipment admission has already run in TryContext;
        // source273 has no additional GetSkillLevel or weapon predicate.
        return "";
    }
    private void ApplyStarterTrainingRewards(StoredAdventurePlayer player, LearningActor actor, List<StarterStoryEffect> effects)
    {
        if (catalog.Training is null || player.StarterTraining is not { TriggerCompleted: true, Completion: null } training)
            throw new InvalidDataException("starter_training_reward_scope");
        var plan = catalog.Training.RewardPlan;
        long beforeExp = player.Experience, beforeCash = actor.Economy!.Cash!.Value;
        long after = awardExperience(beforeExp, plan.Experience);
        if (after != StarterStoryPolicy.AwardExperience(beforeExp, plan.Experience)) throw new InvalidDataException("starter_training_experience_adapter_domain");
        player.Experience = after;
        effects.Add(new("experience", plan.Actions[0].SourceId, beforeExp, after, StarterStoryPolicy.ExperiencePolicy));
        actor.Economy.Cash = checked(beforeCash + plan.Cash);
        effects.Add(new("cash", plan.Actions[1].SourceId, beforeCash, actor.Economy.Cash.Value));
        training.Completion = new(player.CharacterId, player.CharacterGeneration, checked(player.Revision + 1), beforeExp, after, beforeCash, actor.Economy.Cash.Value);
    }
}
