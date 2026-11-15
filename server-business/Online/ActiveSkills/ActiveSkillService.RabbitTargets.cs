using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    // This is a transient accessor, never a persisted second HP repository.
    // All rabbit HP and death ownership remains in the original NoviceHunting.
    private readonly struct WholeTarget
    {
        private readonly StoredActiveTarget practice;
        private readonly StoredAdventurePlayer player;
        private readonly StoredRabbit? rabbit;
        private readonly StoredRabbitCombatFacet? facet;
        private readonly OrdinaryPractice.StoredPracticeRound? skillRound;
        private readonly OrdinaryPractice.StoredPracticeSkillFacet? skillFacet;
        internal readonly PracticeTargetRef? PracticeReference;
        internal readonly OwnedRabbitTargetRef? Reference;
        internal WholeTarget(OnlineState state,uint id,OwnedRabbitTargetRef? reference,PracticeTargetRef? practiceReference=null)
        {
            var owner=state.ActiveSkills[id]; practice=owner.Target;player=state.AdventurePlayers[id]; Reference=reference;
            if(reference is not null&&practiceReference is not null)throw new InvalidDataException("active_target_domain_conflict");
            PracticeReference=practiceReference;
            skillRound=practiceReference is null?null:OrdinaryPractice.OrdinaryPracticeSkillPolicy.Resolve(player,practiceReference);
            skillFacet=practiceReference is null?null:skillRound!.SkillTimeline!.Facets[practiceReference.LocalId];
            rabbit=reference is null?null:player.NoviceHunting!.Rabbits.Single(r=>r.Id==reference.LocalId);
            facet=reference is null?null:player.NoviceHunting!.Combat!.Targets[reference.LocalId];
        }
        internal bool IsRabbit=>rabbit is not null;
        internal bool IsPractice=>PracticeReference is not null;
        internal bool IsExternal=>IsRabbit||IsPractice;
        internal long Id=>PracticeReference?.LocalId??rabbit?.Id??practice.Id;
        internal int Generation=>PracticeReference?.RoundGeneration??(rabbit is null?practice.Generation:1);
        internal int MaxHp=>IsPractice?50:rabbit is null?practice.MaxHp:50;
        internal int Hp{get=>IsPractice?OrdinaryPractice.OrdinaryPracticeSkillPolicy.CurrentHealth(skillRound!)[PracticeReference!.LocalId-1]:rabbit?.Hp??practice.Hp;set{if(IsPractice){if(value!=Hp)throw new InvalidOperationException("practice_hp_requires_receipt");}else if(rabbit is null)practice.Hp=value;else rabbit.Hp=value;}}
        internal long Revision{get=>skillFacet?.Revision??facet?.Revision??practice.Revision;set{if(skillFacet is not null)skillFacet.Revision=value;else if(facet is null)practice.Revision=value;else facet.Revision=value;}}
        internal string Lifecycle{get=>IsPractice?(Hp==0?"dead":"alive"):rabbit is null?practice.Lifecycle:rabbit.Hp==0?"dead":"alive";set{if(!IsPractice&&rabbit is null)practice.Lifecycle=value;}}
        internal AdventurePosition Position=>IsPractice?NoviceContacts.RabbitPosition(PracticeReference!.LocalId):rabbit is null?practice.Position:NoviceContacts.RabbitPosition(rabbit.Id);
        internal List<StoredFetterApplication> Fetters=>skillFacet?.Fetters??facet?.Fetters??practice.Fetters;
        internal int FetterCount{get=>skillFacet?.FetterCount??facet?.FetterCount??practice.FetterCount;set{if(skillFacet is not null)skillFacet.FetterCount=value;else if(facet is null)practice.FetterCount=value;else facet.FetterCount=value;}}
        internal int StateFlags{get=>skillFacet?.StateFlags??facet?.StateFlags??practice.StateFlags;set{if(skillFacet is not null)skillFacet.StateFlags=value;else if(facet is null)practice.StateFlags=value;else facet.StateFlags=value;}}
        internal long FetterDeadlineMs{get=>skillFacet?.FetterDeadlineMs??facet?.FetterDeadlineMs??practice.FetterDeadlineMs;set{if(skillFacet is not null)skillFacet.FetterDeadlineMs=value;else if(facet is null)practice.FetterDeadlineMs=value;else facet.FetterDeadlineMs=value;}}
        internal long PlayerRevision=>player.Revision;
    }
    private static WholeTarget CastTarget(OnlineState state,StoredActiveSkillOwner owner,StoredLuohanCast cast)
        =>new(state,owner.CharacterId,cast.Intent.RabbitTarget,cast.Intent.PracticeTarget);
    private static void ClearWholeFetters(WholeTarget target)
    {target.Fetters.Clear();target.FetterCount=0;target.StateFlags=0;target.FetterDeadlineMs=0;}
    internal static bool RabbitScopeEligible(OnlineState state,uint id)
    {
        return state.ActiveSkills.TryGetValue(id,out var s)&&s.OrdinaryTraining is not null&&s.Whole is not null&&
            state.AdventurePlayers.TryGetValue(id,out var p)&&p.NoviceHunting is {} n&&n.Acceptances.ContainsKey(279)&&
            n.CharacterId==id&&n.Generation==p.CharacterGeneration&&p.CharacterGeneration==s.Generation&&
            state.Gameplay.Actors[id].Generation==s.Generation&&OrdinaryProfileCode(state,id,s).Length==0&&
            p.Position.Map==RabbitCombatPolicy.GsMap&&state.Gameplay.Actors[id].Map==RabbitCombatPolicy.GsMap;
    }
    private static IReadOnlyList<ActiveSkillTarget> RabbitTargetSnapshots(OnlineState state,uint id)
    {
        if(!state.AdventurePlayers.TryGetValue(id,out var projected)||projected.NoviceHunting?.Combat is null&&!RabbitScopeEligible(state,id))return [];
        var p=state.AdventurePlayers[id];var n=p.NoviceHunting!;
        return n.Rabbits.OrderBy(r=>r.Id).Select(r=>
        {
            var f=n.Combat?.Targets[r.Id];
            return new ActiveSkillTarget(r.Id,1,f?.Revision??1,10025,r.Hp,50,r.Hp==0?"dead":"alive",
                AdventureNavigation.Project(NoviceContacts.RabbitPosition(r.Id)),f?.FetterCount??0,f?.StateFlags??0,f?.FetterDeadlineMs??0)
                {RabbitTarget=LiveRabbitPolicy.Reference(p,r.Id)};
        }).ToArray();
    }
    private static string RabbitCastCode(OnlineState state,uint id,ActiveSkillCastRequest request)
    {
        if(request.RabbitTarget is not {} target)return "";
        if(!RabbitScopeEligible(state,id))return "rabbit_skill_scope_unavailable";
        var p=state.AdventurePlayers[id];var n=p.NoviceHunting!;
        if(target.LocalId is <1 or >10||target!=LiveRabbitPolicy.Reference(p,target.LocalId)||
            request.TargetId!=target.LocalId||request.TargetGeneration!=1)return "rabbit_skill_target_reference_stale";
        var rabbit=n.Rabbits.Single(r=>r.Id==target.LocalId);
        if(rabbit.Hp<=0)return "active_target_dead";
        if(request.TargetRevision!=(n.Combat?.Targets[target.LocalId].Revision??1))return "active_target_fence_conflict";
        if(AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(NoviceContacts.RabbitPosition(target.LocalId)))>1.5)
            return "rabbit_out_of_range";
        return "";
    }
}
