using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.StarterTraining;

internal static class StarterTrainingPolicy
{
    internal const string Id = "starter-training-targets-v1";
    internal const string TargetName = "新手练功木桩";
    internal const int TaskId = 273, TriggerTemplateId = 1806, TriggerCustomId = 6731,
        TargetCount = 3, MaximumHp = 30, AttackDamage = 10, AttackCooldownMs = 700;
    internal const double AttackRange = 1.5;
    // NEW finite low-byte representation: source byte ordinal2 is held at bits8..15;
    // native GetByte/SetByte equivalence is not claimed. Source trigger ordinal1
    // completion uses low bit1, consistent with the existing task-mask adapter.
    internal const long TriggerCountRepresentation = 256;
    internal static IReadOnlyList<Vec3> Anchors { get; } = Array.AsReadOnly(new[] { new Vec3(64, 0, 78), new Vec3(65, 0, 76), new Vec3(68, 0, 76) });
    internal static AdventurePosition Position(int id)
    {
        if (id is < 1 or > TargetCount || !AdventureNavigation.TryQuantize(Anchors[id - 1].X, Anchors[id - 1].Z, out var position))
            throw new InvalidDataException("starter_training_anchor");
        return position;
    }
    internal static void ValidateNavigation(AdventureNavigation navigation)
    {
        var teacher = CityTourContacts.Npcs.Single(n => n.Key == "martial-teacher");
        if (!AdventureNavigation.TryQuantize(teacher.Position.X, teacher.Position.Z, out var origin)) throw new InvalidDataException("starter_training_teacher");
        foreach (int id in Enumerable.Range(1, TargetCount))
        {
            var target = Position(id); var point = AdventureNavigation.Project(target);
            if (!navigation.Contains(target) || !navigation.ContainsSegment(origin, target) ||
                !navigation.TryPlan(AdventureNavigation.NewSpawn, point.X, point.Z, out _, out _))
                throw new InvalidDataException("starter_training_anchor_unreachable");
        }
    }
    internal static void Adopt(StoredAdventurePlayer player)
    {
        if (player.StarterTraining is not null || player.CityTour is null) throw new InvalidDataException("starter_training_adoption_origin");
        player.StarterTraining = new()
        {
            Version = 1, PolicyId = Id, SourceCatalogSha256 = StarterTrainingCatalog.SourceSha256,
            CharacterId = player.CharacterId, CharacterGeneration = player.CharacterGeneration,
            PreviousPlayerRevision = player.Revision, TriggerTemplateId = TriggerTemplateId, TriggerCustomId = TriggerCustomId, MainTaskNew11B = 1,
            Targets = Enumerable.Range(1, TargetCount).Select(id => new StoredStarterTrainingTarget { TargetId = id, Generation = 1,
                OwnerId = player.CharacterId, OwnerGeneration = player.CharacterGeneration, Name = TargetName, Position = Position(id), Hp = MaximumHp, MaxHp = MaximumHp }).ToList()
        };
    }
    // A complete finite receipt chain is cold-validated before any world/player
    // exposure. Counts/HP/death bits are redundant checks, never alternate authorities.
    internal static void Validate(StoredAdventurePlayer p, bool completed, int activeSlot)
    {
        var s = p.StarterTraining;
        if (s is null)
        {
            if (completed || activeSlot != 0) throw new InvalidDataException("starter_training_adoption_required");
            return;
        }
        if (p.CityTour is null || s.Version != 1 || s.PolicyId != Id || s.SourceCatalogSha256 != StarterTrainingCatalog.SourceSha256 ||
            s.CharacterId != p.CharacterId || s.CharacterGeneration != p.CharacterGeneration || s.PreviousPlayerRevision < 1 ||
            s.PreviousPlayerRevision >= p.Revision || s.TriggerTemplateId != TriggerTemplateId || s.TriggerCustomId != TriggerCustomId ||
            s.MainTaskNew11B != 1 || s.KillCount is < 0 or > TargetCount || s.Targets is null || s.Targets.Count != TargetCount ||
            s.Hits is null || s.Hits.Count > 9 || s.Deaths is null || s.Deaths.Count > TargetCount ||
            s.Targets.Any(t => t is null) || s.Targets.Select(t => t.TargetId).Distinct().Count() != TargetCount || (!completed && activeSlot == 0))
            throw new InvalidDataException("starter_training_schema");
        if (!p.CityTour.Completions.TryGetValue(272, out var previous) || previous.CompletedAtPlayerRevision > s.PreviousPlayerRevision)
            throw new InvalidDataException("starter_training_entry_order");
        Dictionary<int, int> hp = Enumerable.Range(1, TargetCount).ToDictionary(i => i, _ => MaximumHp);
        List<StoredStarterTrainingDeath> deaths = [];
        long revision = checked(s.PreviousPlayerRevision + 1), lastTime = 0;
        foreach (var hit in s.Hits)
        {
            if (hit is null || !hp.TryGetValue(hit.TargetId, out int before) || hit.TargetGeneration != 1 || hit.OwnerId != p.CharacterId ||
                hit.OwnerGeneration != p.CharacterGeneration || before <= 0 || hit.HpBefore != before || hit.HpAfter != before - AttackDamage ||
                hit.PlayerRevision <= revision || hit.PlayerRevision > p.Revision || hit.UnixMs < 1 || hit.UnixMs < p.CreatedUtc.ToUnixTimeMilliseconds() ||
                hit.UnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - AttackCooldownMs || lastTime != 0 && hit.UnixMs < lastTime + AttackCooldownMs)
                throw new InvalidDataException("starter_training_hit_receipt");
            hp[hit.TargetId] = hit.HpAfter; revision = hit.PlayerRevision; lastTime = hit.UnixMs;
            if (hit.HpAfter == 0) deaths.Add(new(hit.TargetId, 1, p.CharacterId, p.CharacterGeneration, TargetName, hit.PlayerRevision));
        }
        foreach (var target in s.Targets)
            if (target is null || target.TargetId is < 1 or > TargetCount || target.Generation != 1 || target.OwnerId != p.CharacterId ||
                target.OwnerGeneration != p.CharacterGeneration || target.Name != TargetName || target.Position != Position(target.TargetId) ||
                target.MaxHp != MaximumHp || target.Hp != hp[target.TargetId]) throw new InvalidDataException("starter_training_target_receipt");
        if (!s.Deaths.SequenceEqual(deaths) || s.KillCount != deaths.Count || s.TriggerCompleted != (deaths.Count == TargetCount) ||
            s.NextAttackUnixMs != (lastTime == 0 ? 0 : lastTime + AttackCooldownMs)) throw new InvalidDataException("starter_training_death_receipt");
        if (activeSlot != 0 && (p.Tasks[activeSlot + 10] != TriggerCountRepresentation || p.Tasks[activeSlot + 20] != (s.TriggerCompleted ? 1 : 0) || p.Tasks[activeSlot + 30] != 0))
            throw new InvalidDataException("starter_training_trigger_slots");
        if (completed != (s.Completion is not null)) throw new InvalidDataException("starter_training_completion_required");
        if (s.Completion is { } r)
        {
            var plan = StarterTrainingCatalog.Shipping.RewardPlan;
            if (!s.TriggerCompleted || r.CharacterId != p.CharacterId || r.CharacterGeneration != p.CharacterGeneration ||
                r.PlayerRevision <= revision || r.PlayerRevision > p.Revision || r.ExperienceBefore is < 0 or > StarterStoryPolicy.ExperienceCap ||
                r.ExperienceAfter != StarterStoryPolicy.AwardExperience(r.ExperienceBefore, plan.Experience) || r.CashBefore < 0 || r.CashBefore > long.MaxValue - plan.Cash ||
                r.CashAfter != r.CashBefore + plan.Cash) throw new InvalidDataException("starter_training_reward_receipt");
        }
    }
}
