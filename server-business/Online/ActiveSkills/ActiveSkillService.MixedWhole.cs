using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    // Exactly one durable transition is prepared at a time, even when both
    // source deadlines are overdue. A caller must re-resolve all IDs after apply.
    private static bool AdvanceMixedWholeTransition(OnlineState state,uint id,StoredActiveSkillOwner owner,long now)
    {
        var p=state.AdventurePlayers[id];var whole=owner.Whole!;
        var refs=new List<OwnedRabbitTargetRef?>{null};
        refs.AddRange(p.NoviceHunting!.Rabbits.OrderBy(r=>r.Id).Select(r=>LiveRabbitPolicy.Reference(p,r.Id)));
        foreach(var reference in refs)
        {
            var target=new WholeTarget(state,id,reference);
            var expiry=target.Fetters.FirstOrDefault(f=>f.DeadlineMs<=now);
            if(expiry is null)continue;
            owner.Revision++;target.Revision++;
            target.Fetters.Remove(expiry);target.FetterCount=target.Fetters.Count;
            target.StateFlags=target.FetterCount==0?0:2;target.FetterDeadlineMs=target.Fetters.Count==0?0:target.Fetters.Max(x=>x.DeadlineMs);
            var cast=whole.Casts.Single(c=>c.CastId==expiry.CastId.Split(':')[0]);
            var slot=cast.Slots.Single(x=>$"{cast.CastId}:{x.Slot}"==expiry.CastId);
            EmitWhole(state,owner,cast,slot,"FetterExpired",target.Lifecycle,0,target.Hp,target.Hp,now);
            return true;
        }
        if(owner.PendingCastId.Length==0)return false;
        var pending=whole.Casts.Single(c=>c.CastId==owner.PendingCastId);var t=CastTarget(state,owner,pending);
        string reason=p.Hp<=0?"owner_dead":p.CharacterGeneration!=owner.Generation?"owner_changed":
            p.Position.Map!=pending.CasterPosition.Map?"map_changed":!t.IsRabbit&&!whole.TargetPresent?"target_despawned":t.Hp<=0?"external_target_death":
            whole.Profile.Clock.CancelOnMovement&&p.Position!=pending.CasterPosition?"movement":WholeProfileCode(state,id,owner).Length>0?"owner_changed":"";
        if(reason.Length>0)
        {
            owner.Revision++;
            if(!t.IsRabbit&&t.Hp<=0&&!whole.ExternalTargetDeath)
            {whole.ExternalTargetDeath=true;t.Lifecycle="dead";whole.TargetLifecycle.Add(new("external_target_death",now,0,0,pending.CastId));}
            if(t.Hp<=0||!t.IsRabbit&&!whole.TargetPresent)ClearWholeFetters(t);
            CompleteWhole(state,owner,pending,now,reason,true);return true;
        }
        var due=pending.Slots.FirstOrDefault(s=>s.Status=="pending"&&s.DueMs<=now);
        if(due is null)return false;
        if(due.RequestedSkill==pending.Intent.SkillId&&!WholeInRange(p.Position,t.Position,PlayableSkillRegistry.Row(pending.Intent.SkillId,pending.Intent.SkillLevel).UseRange))
        {owner.Revision++;CompleteWhole(state,owner,pending,now,"target_changed",true);return true;}
        int before=t.Hp;LuohanImpactTrace result;
        if(t.IsRabbit)
        {
            // This mutates only the private detached snapshot. The typed damage
            // composer owns HP/death/EXP, receipt, RNG, slot and +1 revisions.
            var receipt=LiveRabbitPolicy.StageSkillDamage(state,id,pending,due,now);
            result=receipt.Source!.Impact;
            if(PlayableSkillRegistry.IsChild(due.RequestedSkill))EmitWhole(state,owner,pending,due,"StageDispatched","alive",0,before,before,now);
        }
        else
        {
            owner.Revision++;t.Revision++;due.ResolvedMs=now;
            if(PlayableSkillRegistry.IsChild(due.RequestedSkill))
            {
                due.DispatchLevel=owner.Learned[pending.Intent.SkillId].EffectiveLevel;
                due.Sub=LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(pending.Intent.SkillId),due.DispatchLevel),whole.Profile,whole.ByteSeed);
                whole.ByteSeed=due.Sub.SeedAfter;due.StageSkill=due.Sub.SelectedSkill;due.Source=PlayableSkillRegistry.Row(due.StageSkill,due.DispatchLevel);
                EmitWhole(state,owner,pending,due,"StageDispatched","alive",0,before,before,now);
            }
            if(!WholeInRange(p.Position,t.Position,due.Source!.UseRange)||!PlayableSkillRegistry.ChildAdmitted(due.StageSkill,whole.Profile))
            {
                due.Status="rejected";EmitWhole(state,owner,pending,due,"StageRejected","alive",0,before,before,now,"child_target_rejected");
                CompleteWhole(state,owner,pending,now,"child_target_rejected",false);return true;
            }
            result=LuohanSource.Resolve(due.Source,OrdinaryHeadgearDamage.Profile(whole.Profile,pending.HeadgearFocus),before,whole.ProbabilitySeed);
            whole.ProbabilitySeed=result.SeedAfter;due.Impact=result;due.Status="resolved";
            if(result.Damage is {} damage)t.Hp=damage.HpAfter;
        }
        if(result.Damage is not {} hit)EmitWhole(state,owner,pending,due,"Miss","alive",0,before,before,now);
        else
        {
            EmitWhole(state,owner,pending,due,"Damage",t.Hp==0?"hp-zero":"alive",hit.Damage,hit.HpBefore,t.Hp,now);
            EmitWhole(state,owner,pending,due,"Hurt",t.Hp==0?"hp-zero":"alive",hit.Damage,hit.HpBefore,t.Hp,now);
            if(result.FetterDraw<due.Source!.StateProbabilityX&&whole.Profile.FetterImmunity==0&&t.Hp>0)
            {
                long deadline=checked(now+whole.Profile.Clock.FetterMs);t.Fetters.Add(new($"{pending.CastId}:{due.Slot}",deadline));
                t.FetterCount=t.Fetters.Count;t.StateFlags=2;t.FetterDeadlineMs=Math.Max(t.FetterDeadlineMs,deadline);
                EmitWhole(state,owner,pending,due,"FetterApplied","alive",0,t.Hp,t.Hp,now);
            }
            if(t.Hp==0)
            {
                t.Lifecycle="dead";ClearWholeFetters(t);EmitWhole(state,owner,pending,due,"Death","dead",0,0,0,now);
                CompleteWhole(state,owner,pending,now,"target_dead",false);return true;
            }
        }
        if(pending.Slots.All(x=>x.Status!="pending"))CompleteWhole(state,owner,pending,now,"resolved",false);
        return true;
    }
}
