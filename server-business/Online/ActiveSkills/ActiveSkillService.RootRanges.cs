using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    // Transient wire projection only. Retains the exact NEW admission algorithm;
    // neither target eligibility nor child-stage range is implied by InRange.
    private sealed record RootRangeContext(StoredAdventurePlayer Player,StoredActiveSkillOwner Owner,
        AdventurePosition Position,long PlayerRevision,long OwnerRevision,int Generation,
        AdventurePosition TargetPosition,long TargetId,int TargetGeneration,long TargetRevision,CombatLearnedSkill[] Learned);
    private static RootRangeContext? CaptureRootRangeContext(StoredAdventurePlayer? p,StoredActiveSkillOwner? s)=>
        p is null||s?.OrdinaryTraining is null||s.Whole is null||p.Position.Map!=100?null:
        new(p,s,p.Position,p.Revision,s.Revision,s.Generation,s.Target.Position,s.Target.Id,s.Target.Generation,s.Target.Revision,
            s.Learned.Values.Where(x=>x.Id is 35 or 36).OrderBy(x=>x.Id).ToArray());
    private ActiveSkillState WithRootRanges(ActiveSkillState view,RootRangeContext? context)
    {
        if(context is not{} c||!view.Enabled||view.IsolatedQaProfile||!view.Saved||
            view.PlayerRevision!=c.PlayerRevision||view.Revision!=c.OwnerRevision||view.Generation!=c.Generation||
            c.Player.Revision!=c.PlayerRevision||c.Owner.Revision!=c.OwnerRevision||c.Player.Position!=c.Position||
            view.Target is not{} dummy||dummy.EntityId!=c.TargetId||dummy.Generation!=c.TargetGeneration||dummy.Revision!=c.TargetRevision||
            !c.Learned.SequenceEqual(c.Owner.Learned.Values.Where(x=>x.Id is 35 or 36).OrderBy(x=>x.Id))||
            c.Learned.Any(x=>x.EffectiveLevel!=(x.Id==35?view.SkillLevel:view.LearnedSkills?.SingleOrDefault(y=>y.Id==36)?.EffectiveLevel)))return view;
        List<ActiveSkillRootRangeHint> hints=[];
        void Append(ActiveSkillTarget target,int kind,int index)
        {
            if(target.Lifecycle!="alive"||target.Hp<=0)return;
            AdventurePosition position=target.PracticeTarget is{} practice?NoviceContacts.RabbitPosition(practice.LocalId):
                target.RabbitTarget is{} rabbit?NoviceContacts.RabbitPosition(rabbit.LocalId):c.TargetPosition;
            foreach(var skill in c.Learned)
            {
                if(!ConfiguredSkillTableParameters.TryGetPreparedRootUseRange(skill.Id,skill.EffectiveLevel,out int range))continue;
                hints.Add(new ActiveSkillRootRangeHint(kind,index,skill.Id,skill.EffectiveLevel,range,WholeInRange(c.Position,position,range)));
            }
        }
        if(view.Target is{} target)Append(target,0,0);
        for(int i=0;i<view.RabbitTargets.Count;i++)Append(view.RabbitTargets[i],1,i);
        if(view.PracticeTargets is{} targets)for(int i=0;i<targets.Count;i++)Append(targets[i],2,i);
        return view with{RootRanges=hints.Count==0?null:hints};
    }
}
