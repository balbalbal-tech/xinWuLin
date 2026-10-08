using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;

internal sealed partial class StarterStoryService
{
    internal bool StarterTownEnabled => catalog.Town is not null;
    private void AcceptTown(StoredAdventurePlayer p, int id, List<StarterStoryEffect> effects)
    {
        if (id == 274) StarterTownPolicy.Adopt(p);
        var town = p.StarterTown ?? throw new InvalidDataException("starter_town_adoption_required");
        long revision = checked(p.Revision + 1); town.Acceptances.Add(id, revision);
        if (id == 274)
        {
            // Source241 already ran;657 follows.7001/7002 remain Unknown.
            Reset3378(p, effects);
            foreach (int action in new[] { 7001, 7002 })
            {
                town.OmittedActions.Add(new(274, action, StarterTownPolicy.OmissionId, "Unknown:omitted-by-NEW-policy", p.CharacterId, p.CharacterGeneration, revision));
                effects.Add(new("compatibility-omission", action, 0, 0, StarterTownPolicy.OmissionId + "; Unknown original effect; no LearnSkill20"));
            }
        }
        if (id == 278) effects.Add(new("statistic", 967, 0, 1, "MainTask_New16B"));
    }
    private void ApplyTownRewards(StoredAdventurePlayer p, LearningActor actor, int id, List<StarterStoryEffect> effects)
    {
        var town = p.StarterTown ?? throw new InvalidDataException("starter_town_adoption_required");
        int exp = id == 274 ? 80 : 160; long beforeExp = p.Experience, beforeCash = actor.Economy!.Cash!.Value;
        long after = awardExperience(beforeExp, exp);
        if (after != StarterStoryPolicy.AwardExperience(beforeExp, exp)) throw new InvalidDataException("starter_town_experience_adapter_domain");
        p.Experience = after; effects.Add(new("experience", id == 274 ? 248 : 249, beforeExp, after, StarterStoryPolicy.ExperiencePolicy));
        if (id == 274) Reset3378(p, effects);
        else if (id is 275 or 276 or 278)
        {
            actor.Economy.Cash = checked(beforeCash + 50); effects.Add(new("cash", 245, beforeCash, actor.Economy.Cash.Value));
        }
        town.Completions.Add(id, new(id, p.CharacterId, p.CharacterGeneration, checked(p.Revision + 1), beforeExp, after, beforeCash,
            actor.Economy.Cash.Value, id == 277 ? town.Team!.TeamId : "", id == 277 ? town.Team : null));
    }
    internal StarterStoryReply TeacherOther(StarterStoryCaller caller, string npc, long revision) => Execute(caller, revision,
        (p, actor) => catalog.Town is null ? "starter_town_not_enabled" : ContactCode(p, npc, "martial-teacher") is { Length: > 0 } contact ? contact :
            p.StarterTown is null || ActiveSlot(p, 274) == 0 ? "starter274_active_required" :
            p.StarterTown.TeacherAntiEnthrallmentLevel > 1 ? "starter_teacher_anti_enthrallment" : p.Tasks[3378] != 0 ? "starter_teacher_already_visited" : "",
        (next, p, actor, effects) =>
        {
            // Exact finite rule from ordinary 武师.lua main9–16 after its guard.
            // This explicit contact does not execute original Lua or teach skill20.
            p.Tasks[3378] = 1; p.StarterTown!.TeacherVisitRevision = checked(p.Revision + 1);
            effects.Add(new("teacher-script-flag", 3378, 0, 1, "script/江南区/泉州/npc/武师.lua:main; no skill or tuition effect"));
        });
    internal StarterStoryReply ChangeSoloTeam(StarterStoryCaller caller, bool create, string operationId, long revision)
    {
        if (executing) return Rejected("starter_reentry");
        if (commitContractFailed) return Rejected("starter_commit_contract_failed", false);
        // Retained operation retries return current state, never resurrecting a
        // disbanded team. Evicted requests remain blocked by revision-bound IDs.
        if (TryContext(caller, out var current, out var actor, out _) && current.StarterTown?.TeamEvents.SingleOrDefault(e => e.OperationId == operationId) is { } receipt)
            return receipt.Action == (create ? "create" : "disband") && revision == receipt.PlayerRevision - 1
                ? new(true, true, "starter_team_operation_replay", Project(current, actor, ""), []) : Rejected("starter_team_operation_conflict");
        return Execute(caller, revision, (p, actor) => catalog.Town is null ? "starter_town_not_enabled" :
            p.StarterTown is null ? "starter_town_adoption_required" : !StarterTownPolicy.OperationIdValid(operationId, revision) ? "starter_team_operation_id" :
            create && p.StarterTown.Team is not null ? "starter_team_already_member" : !create && !StarterTownPolicy.HasTeam(p) ? "starter_team_not_member" : "",
            (next, p, actor, effects) =>
            {
                var town = p.StarterTown!; long nextRevision = checked(p.Revision + 1);
                string id = create ? StarterTownPolicy.NewTeamId(p, nextRevision) : town.Team!.TeamId;
                town.Team = create ? new(id, StarterTownPolicy.TeamId, p.CharacterId, p.CharacterGeneration, nextRevision,
                    new[] { new StoredSoloTeamMember(p.CharacterId, p.CharacterGeneration) }) : null;
                town.TeamEvents.Add(new(operationId, create ? "create" : "disband", id, p.CharacterId, p.CharacterGeneration, nextRevision));
                StarterTownPolicy.CompactTeamEvents(p);
                effects.Add(new(create ? "team-create" : "team-disband", 0, create ? 0 : 1, create ? 1 : 0, id));
            });
    }
    private StarterTownStoryState? ProjectTown(StoredAdventurePlayer p)
    {
        if (catalog.Town is null) return null;
        var town = p.StarterTown;
        return new(StarterTownPolicy.Id, StarterTownCatalog.SourceSha256, town is not null,
            town?.OmittedActions.Select(o => o.ActionId).ToArray() ?? [], town?.TeacherVisitRevision > 0,
            town?.Acceptances.ContainsKey(278) == true ? 1 : 0,
            town?.Team is { } team ? new(team.TeamId, team.PolicyId, team.LeaderId, team.LeaderGeneration, team.CreatedAtRevision,
                team.Members.Select(m => new StarterSoloTeamMember(m.CharacterId, m.Generation)).ToArray()) : null);
    }
}
