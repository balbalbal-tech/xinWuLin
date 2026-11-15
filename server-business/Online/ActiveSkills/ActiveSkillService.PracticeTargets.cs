using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal sealed partial class ActiveSkillService
{
    internal static bool PracticeSkillOwner(OnlineState state,uint id,bool live=true)
        =>state.ActiveSkills.TryGetValue(id,out var s)&&s.OrdinaryTraining is not null&&s.SecondLesson is not null&&
          s.Ordinary35Upgrade is not null&&s.Whole is not null&&state.AdventurePlayers.TryGetValue(id,out var p)&&
          p.Ordinary35Upgrade is not null&&Ordinary35UpgradePolicy.OwnerDomain(state,id)&&
          s.Generation==p.CharacterGeneration&&state.Gameplay.Actors[id].Generation==p.CharacterGeneration&&
          p.NoviceHunting is{} n&&n.Rabbits.Count==10&&n.Rabbits.All(x=>x.Hp==0)&&
          s.Learned.GetValueOrDefault(35) is{EffectiveLevel:2}&&s.Learned.GetValueOrDefault(36)?.EffectiveLevel==Ordinary36UpgradePolicy.CurrentLevel(s)&&
          (!live||OrdinaryProfileCode(state,id,s).Length==0);

    private static IReadOnlyList<ActiveSkillTarget>? PracticeTargetSnapshots(OnlineState state,uint id)
    {
        if(!PracticeSkillOwner(state,id,false))return null;
        var p=state.AdventurePlayers[id];var round=OrdinaryPracticePolicy.Last(p);
        if(round is null)return null;
        var references=(round.SkillTimeline is null?Enumerable.Empty<PracticeTargetRef>():Enumerable.Range(1,10).Select(local=>OrdinaryPracticeSkillPolicy.Reference(p,round,local)))
            .Concat(WholeSnapshotEvents(state.ActiveSkills[id]).Where(e=>e.PracticeTarget is not null).Select(e=>e.PracticeTarget!)).Distinct().ToArray();
        if(references.Length==0)return null;
        return references.Select(reference=>
        {
            var life=OrdinaryPracticeSkillPolicy.Resolve(p,reference);var hp=OrdinaryPracticeSkillPolicy.CurrentHealth(life);var facet=life.SkillTimeline!.Facets[reference.LocalId];
            return new ActiveSkillTarget(reference.LocalId,life.Generation,facet.Revision,10025,hp[reference.LocalId-1],50,hp[reference.LocalId-1]==0?"dead":"alive",
                Adventure.AdventureNavigation.Project(NoviceContacts.RabbitPosition(reference.LocalId)),facet.FetterCount,facet.StateFlags,facet.FetterDeadlineMs)
                {PracticeTarget=reference};
        }).ToArray();
    }

    private static string PracticeCastCode(OnlineState state,uint id,ActiveSkillCastRequest request)
    {
        if(request.PracticeTarget is not{} reference)return "";
        if(request.RabbitTarget is not null||!PracticeSkillOwner(state,id))return "practice_skill_scope_unavailable";
        var p=state.AdventurePlayers[id];var round=OrdinaryPracticePolicy.Last(p);
        if(round?.SkillTimeline is null||round.CompletedUnixMs!=0||reference.LocalId is <1 or >10||
           reference!=OrdinaryPracticeSkillPolicy.Reference(p,round,reference.LocalId)||
           request.TargetId!=reference.LocalId||request.TargetGeneration!=round.Generation)
            return "practice_skill_target_stale";
        if(OrdinaryPracticePolicy.BusyCode(p) is{Length:>0} busy)return busy;
        if(OrdinaryPracticeSkillPolicy.CurrentHealth(round)[reference.LocalId-1]<=0)return "active_target_dead";
        if(request.TargetRevision!=round.SkillTimeline.Facets[reference.LocalId].Revision)return "active_target_fence_conflict";
        return "";
    }

    // Called only on the detached transition root. Source slot resolution,
    // canonical HP receipt, revisions and XP are one save unit, not two writes.
    private static LuohanImpactTrace? StagePracticeSkillDamage(OnlineState state,uint id,StoredLuohanCast cast,StoredLuohanSlot slot,long now)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var owner=state.ActiveSkills[id];var whole=owner.Whole!;
        var reference=cast.Intent.PracticeTarget??throw new InvalidDataException("practice_skill_target_missing");
        var round=OrdinaryPracticeSkillPolicy.Resolve(p,reference);
        if(!PracticeSkillOwner(state,id)||!ReferenceEquals(round,OrdinaryPracticePolicy.Last(p))||
           !whole.Casts.Any(c=>ReferenceEquals(c,cast))||!cast.Slots.Any(s=>ReferenceEquals(s,slot))||
           cast.Status!="pending"||slot.Status!="pending"||owner.PendingCastId!=cast.CastId||
           cast.Intent.CastSequence!=owner.LastCastSequence||cast.Intent.CasterGeneration!=p.CharacterGeneration||
           cast.CasterPosition!=p.Position||now<slot.DueMs||now<cast.AcceptedMs||
           cast.Intent.SkillLevel!=Ordinary35UpgradePolicy.LevelAt(owner,cast.Intent.SkillId,cast.Intent.CastSequence))
            throw new InvalidDataException("practice_skill_canonical_membership");
        var timeline=round.SkillTimeline!;
        if(timeline.PendingCastId!=cast.CastId||timeline.PendingImpactCommands!=cast.Slots.Count(x=>x.Status=="pending"))throw new InvalidDataException("practice_skill_pending_reserve");
        var facet=timeline.Facets[reference.LocalId];
        if(timeline.Impacts.Any(x=>x.SkillSource is{} source&&source.CastId==cast.CastId&&source.Slot==slot.Slot))
            throw new InvalidDataException("practice_skill_duplicate_slot");
        int hp=OrdinaryPracticeSkillPolicy.CurrentHealth(round)[reference.LocalId-1];
        if(hp<=0)throw new InvalidDataException("practice_skill_dead_target");
        var profile=RabbitCombatPolicy.Profile;
        bool child=PlayableSkillRegistry.IsChild(slot.RequestedSkill);
        var sub=child?LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(cast.Intent.SkillId),cast.Intent.SkillLevel),profile,whole.ByteSeed):null;
        var row=PlayableSkillRegistry.Row(sub?.SelectedSkill??cast.Intent.SkillId,cast.Intent.SkillLevel);
        if(!WholeInRange(p.Position,NoviceContacts.RabbitPosition(reference.LocalId),row.UseRange)||!PlayableSkillRegistry.ChildAdmitted(row.SkillId,profile))
            {
            timeline.PendingImpactCommands--;owner.Revision++;facet.Revision++;slot.ResolvedMs=now;slot.Status="rejected";
            slot.StageSkill=row.SkillId;slot.DispatchLevel=cast.Intent.SkillLevel;slot.Source=row;slot.Sub=sub;
            if(sub is not null)whole.ByteSeed=sub.SeedAfter;
            return null;
        }
        OrdinaryHeadgearDamage.ValidateCast(state,id,owner,cast);
        var result=LuohanSource.Resolve(row,OrdinaryHeadgearDamage.Profile(profile,cast.HeadgearFocus),hp,whole.ProbabilitySeed);
        int after=result.Damage?.HpAfter??hp;
        long experience=after==0?Math.Min(StarterStoryPolicy.ExperienceCap,checked(p.Experience+100)):p.Experience;
        var receipt=new StoredPracticeImpact(reference,cast.CastId,cast.IntentSha256,p.Revision,a.Revision,facet.Revision,now,hp,after,p.Experience,experience,
            new(cast.Intent.CastSequence,cast.CastId,slot.Slot,owner.Revision),null);
        timeline.Impacts.Add(receipt);timeline.PendingImpactCommands--;p.Experience=experience;p.Revision++;a.Revision++;owner.Revision++;facet.Revision++;
        slot.ResolvedMs=now;slot.Status="resolved";slot.StageSkill=row.SkillId;slot.DispatchLevel=cast.Intent.SkillLevel;slot.Source=row;slot.Sub=sub;slot.Impact=result;
        whole.ProbabilitySeed=result.SeedAfter;if(sub is not null)whole.ByteSeed=sub.SeedAfter;
        if(OrdinaryPracticeSkillPolicy.CurrentHealth(round).All(x=>x==0))round.CompletedUnixMs=now;
        return result;
    }
}
