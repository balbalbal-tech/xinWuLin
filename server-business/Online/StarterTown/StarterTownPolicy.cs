using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost.StarterTown;

internal static class StarterTownPolicy
{
    internal const string Id = "new-original-starter274-278-atomic-v1";
    internal const string OmissionId = "starter274-unresolved-actions-v1";
    internal const string TeamId = "new-ordinary-owned-solo-team-v1";
    // Explicit NEW local policy; native anti-enthrallment/account status is unknown.
    internal const string TeacherGuardId = "new-local-teacher-anti-enthrallment0-v1";
    internal const int MaximumTeamEvents = 128;
    internal static bool IsTask(int id) => id is >= 274 and <= 278;
    internal static bool HasTeam(StoredAdventurePlayer p) => p.StarterTown?.Team is { } team &&
        team.LeaderId == p.CharacterId && team.LeaderGeneration == p.CharacterGeneration &&
        team.Members.Count == 1 && team.Members[0] == new StoredSoloTeamMember(p.CharacterId, p.CharacterGeneration);
    internal static bool OperationIdValid(string operationId, long expectedRevision) => operationId is not null &&
        operationId.StartsWith(expectedRevision.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":", StringComparison.Ordinal) &&
        Guid.TryParseExact(operationId[(operationId.IndexOf(':') + 1)..], "N", out _);
    internal static string NewTeamId(StoredAdventurePlayer p, long revision) => $"solo:{p.CharacterId}:{p.CharacterGeneration}:{revision}";
    internal static void Adopt(StoredAdventurePlayer p)
    {
        if (p.StarterTown is not null || p.StarterTraining?.Completion is null) throw new InvalidDataException("starter_town_adoption_origin");
        p.StarterTown = new() { Version = 1, PolicyId = Id, SourceCatalogSha256 = StarterTownCatalog.SourceSha256,
            CharacterId = p.CharacterId, CharacterGeneration = p.CharacterGeneration, TeacherGuardPolicyId = TeacherGuardId,
            TeacherAntiEnthrallmentLevel = 0, TeamCheckpoint = new(checked(p.Revision+1),0,null) };
    }
    internal static void Validate(StoredAdventurePlayer p, Func<int, bool> completed, Func<int, int> activeSlot)
    {
        var town = p.StarterTown;
        if (town is null)
        {
            if (Enumerable.Range(274, 5).Any(id => completed(id) || activeSlot(id) != 0)) throw new InvalidDataException("starter_town_adoption_required");
            return;
        }
        if (town.Version != 1 || town.PolicyId != Id || town.SourceCatalogSha256 != StarterTownCatalog.SourceSha256 ||
            town.CharacterId != p.CharacterId || town.CharacterGeneration != p.CharacterGeneration || p.StarterTraining?.Completion is not { } previous || !completed(273) ||
            town.TeacherGuardPolicyId != TeacherGuardId || town.TeacherAntiEnthrallmentLevel != 0 ||
            town.Acceptances is null || town.Acceptances.Count is < 1 or > 5 || !town.Acceptances.ContainsKey(274) || town.Completions is null || town.Completions.Count > 5 ||
            town.OmittedActions is null || town.OmittedActions.Count != 2 || town.TeamEvents is null || town.TeamEvents.Count > MaximumTeamEvents)
            throw new InvalidDataException("starter_town_schema");
        long previousRevision = previous.PlayerRevision;
        foreach (int id in Enumerable.Range(274, 5))
        {
            bool has = completed(id) || activeSlot(id) != 0;
            if (town.Acceptances.ContainsKey(id) != has || town.Completions.ContainsKey(id) != completed(id)) throw new InvalidDataException("starter_town_receipt_missing");
            if (!has) continue;
            long accepted = town.Acceptances[id];
            if (accepted <= previousRevision || accepted > p.Revision) throw new InvalidDataException("starter_town_accept_order");
            previousRevision = accepted;
            if (town.Completions.TryGetValue(id, out var finish))
            {
                var plan = StarterTownCatalog.Shipping.RewardPlans[id];
                int exp = plan.Experience, cash = plan.Cash;
                if (finish is null || finish.TaskId != id || finish.CharacterId != p.CharacterId || finish.CharacterGeneration != p.CharacterGeneration ||
                    finish.PlayerRevision <= accepted || finish.PlayerRevision > p.Revision || finish.ExperienceBefore is < 0 or > StarterStoryPolicy.ExperienceCap ||
                    finish.ExperienceAfter != StarterStoryPolicy.AwardExperience(finish.ExperienceBefore, exp) || finish.CashBefore < 0 ||
                    finish.CashBefore > long.MaxValue - cash || finish.CashAfter != finish.CashBefore + cash || finish.TeamId is null ||
                    id != 277 && (finish.TeamId != "" || finish.TeamAtFinish is not null) ||
                    id == 277 && (finish.TeamAtFinish is null || !TeamValid(p, finish.TeamAtFinish, finish.PlayerRevision - 1) || finish.TeamId != finish.TeamAtFinish.TeamId))
                    throw new InvalidDataException("starter_town_finish_receipt");
                previousRevision = finish.PlayerRevision;
            }
        }
        if (town.Acceptances.Keys.Any(id => !IsTask(id)) || town.Completions.Keys.Any(id => !IsTask(id))) throw new InvalidDataException("starter_town_receipt_scope");
        var omissions = new[] { 7001, 7002 }.Select(id => new StoredTownOmission(274, id, OmissionId, "Unknown:omitted-by-NEW-policy", p.CharacterId, p.CharacterGeneration, town.Acceptances[274]));
        if (!town.OmittedActions.SequenceEqual(omissions)) throw new InvalidDataException("starter_town_omission_receipt");
        long visit = town.TeacherVisitRevision;
        if (visit != 0 && (visit <= town.Acceptances[274] || visit > p.Revision || completed(274) && visit >= town.Completions[274].PlayerRevision) ||
            completed(274) && visit == 0 || p.Tasks[3378] != (activeSlot(274) != 0 && visit != 0 ? 1 : 0))
            throw new InvalidDataException("starter_town_teacher_receipt");
        var checkpoint = town.TeamCheckpoint;
        if (checkpoint is null || checkpoint.AppliedEvents < 0 || checkpoint.AppliedEvents > p.Revision - town.Acceptances[274] - town.TeamEvents.Count ||
            checkpoint.ThroughRevision < town.Acceptances[274] || checkpoint.ThroughRevision > p.Revision ||
            checkpoint.AppliedEvents == 0 && (checkpoint.ThroughRevision != town.Acceptances[274] || checkpoint.Team is not null) ||
            checkpoint.AppliedEvents > 0 && (town.TeamEvents.Count != MaximumTeamEvents || checkpoint.ThroughRevision <= town.Acceptances[274] || checkpoint.AppliedEvents > checkpoint.ThroughRevision - town.Acceptances[274]) ||
            (checkpoint.Team is not null) != (checkpoint.AppliedEvents % 2 == 1) ||
            checkpoint.Team is { } checkpointTeam && (!TeamValid(p, checkpointTeam, checkpoint.ThroughRevision) || checkpointTeam.CreatedAtRevision != checkpoint.ThroughRevision))
            throw new InvalidDataException("starter_solo_team_checkpoint");
        StoredSoloTeam? expectedTeam = checkpoint.Team; long last = checkpoint.ThroughRevision; HashSet<string> operations = [];
        foreach (var change in town.TeamEvents)
        {
            if (change is null || !OperationIdValid(change.OperationId, change.PlayerRevision - 1) || !operations.Add(change.OperationId) ||
                change.CharacterId != p.CharacterId || change.CharacterGeneration != p.CharacterGeneration || change.PlayerRevision <= last || change.PlayerRevision > p.Revision)
                throw new InvalidDataException("starter_solo_team_receipt");
            if (change.Action == "create" && expectedTeam is null && change.TeamId == NewTeamId(p, change.PlayerRevision))
                expectedTeam = new(change.TeamId, TeamId, p.CharacterId, p.CharacterGeneration, change.PlayerRevision, new[] { new StoredSoloTeamMember(p.CharacterId, p.CharacterGeneration) });
            else if (change.Action == "disband" && expectedTeam?.TeamId == change.TeamId) expectedTeam = null;
            else throw new InvalidDataException("starter_solo_team_order");
            last = change.PlayerRevision;
        }
        if (!SameTeam(town.Team, expectedTeam) || town.Team is { } actual && !TeamValid(p, actual, p.Revision))
            throw new InvalidDataException("starter_solo_team_membership");
        if (town.Completions.TryGetValue(277, out var teamFinish) && teamFinish.PlayerRevision > checkpoint.ThroughRevision)
        {
            var atFinish = town.TeamEvents.LastOrDefault(e => e.PlayerRevision < teamFinish.PlayerRevision);
            string? heldId = atFinish is null ? checkpoint.Team?.TeamId : atFinish.Action == "create" ? atFinish.TeamId : null;
            if (heldId != teamFinish.TeamId) throw new InvalidDataException("starter277_team_at_finish_required");
        }
        if (town.Completions.TryGetValue(277, out var historicalFinish))
        {
            var historicalTeam = historicalFinish.TeamAtFinish!; // checked above
            long created = historicalTeam.CreatedAtRevision;
            // Compaction preserves the actual historical snapshot, but a known
            // quest/teacher action can never also be that team's creation.
            if (town.Acceptances.Values.Contains(created) || town.Completions.Values.Any(c => c.PlayerRevision == created) || visit != 0 && visit == created)
                throw new InvalidDataException("starter277_team_creation_conflict");
            var retainedCreation = town.TeamEvents.SingleOrDefault(e => e.PlayerRevision == created);
            if (retainedCreation is not null && (retainedCreation.Action != "create" || retainedCreation.TeamId != historicalTeam.TeamId))
                throw new InvalidDataException("starter277_team_creation_conflict");
            if (checkpoint.AppliedEvents > 0 && checkpoint.ThroughRevision == created && !SameTeam(checkpoint.Team, historicalTeam))
                throw new InvalidDataException("starter277_team_creation_conflict");
        }
        var revisions = town.Acceptances.Values.Concat(town.Completions.Values.Select(c => c.PlayerRevision)).Concat(town.TeamEvents.Select(e => e.PlayerRevision))
            .Concat(visit == 0 ? Array.Empty<long>() : new[] { visit }).Concat(checkpoint.AppliedEvents == 0 ? Array.Empty<long>() : new[] { checkpoint.ThroughRevision }).ToArray();
        if (revisions.Distinct().Count() != revisions.Length) throw new InvalidDataException("starter_town_revision_collision");
    }
    private static bool SameTeam(StoredSoloTeam? a, StoredSoloTeam? b) => a is null ? b is null : b is not null &&
        a.TeamId == b.TeamId && a.PolicyId == b.PolicyId && a.LeaderId == b.LeaderId && a.LeaderGeneration == b.LeaderGeneration &&
        a.CreatedAtRevision == b.CreatedAtRevision && a.Members is not null && b.Members is not null && a.Members.SequenceEqual(b.Members);
    private static bool TeamValid(StoredAdventurePlayer p, StoredSoloTeam team, long maximumRevision) => team.TeamId == NewTeamId(p, team.CreatedAtRevision) &&
        team.PolicyId == TeamId && team.LeaderId == p.CharacterId && team.LeaderGeneration == p.CharacterGeneration &&
        team.CreatedAtRevision > p.StarterTown!.Acceptances[274] && team.CreatedAtRevision <= maximumRevision &&
        team.Members is {Count:1} && team.Members[0] == new StoredSoloTeamMember(p.CharacterId,p.CharacterGeneration);
    internal static void CompactTeamEvents(StoredAdventurePlayer p)
    {
        var town = p.StarterTown!;
        while (town.TeamEvents.Count > MaximumTeamEvents)
        {
            var oldest = town.TeamEvents[0];
            StoredSoloTeam? held = oldest.Action == "create" ? new(oldest.TeamId,TeamId,p.CharacterId,p.CharacterGeneration,oldest.PlayerRevision,
                new[] {new StoredSoloTeamMember(p.CharacterId,p.CharacterGeneration)}) : null;
            town.TeamCheckpoint = new(oldest.PlayerRevision,checked(town.TeamCheckpoint.AppliedEvents+1),held);
            town.TeamEvents.RemoveAt(0);
        }
    }
}
