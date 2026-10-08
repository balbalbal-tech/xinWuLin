// Frozen baseline implementation, extracted verbatim except a qualified helper.
// SHA256 source/method pins are recorded in LEGACY_SOURCE.json. Do not regenerate
// from the modified engine: this is an independent compiled differential oracle.
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
internal sealed class LegacyWholeTick(OnlineState state)
{
    internal bool Advance(uint id,long now)
    {
        bool changed=TickWhole(id,state.ActiveSkills[id],now);
        if(changed)state.ActiveSkillWorld!.Revision++;
        return changed;
    }
    private string WholeProfileCode(uint id,StoredActiveSkillOwner s)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        if(p.Hp<=0)return "active_caster_not_alive";
        if(p.CombatResources is null)return "active_resources_unknown";
        if(s.OrdinaryTraining is not null)return ActiveSkillService.OrdinaryProfileCode(state,id,s);
        if(p.Sect!=1||p.Route!=4||a.Level<12)return "active_school_profile_changed";
        if(s.Learned.GetValueOrDefault(35) is not{EffectiveLevel:>=1 and <=7}||s.Learned.GetValueOrDefault(34) is not{BaseLevel:1,EffectiveLevel:1})return "active_skill_profile_changed";
        if(a.Level<LuohanSource.LearningLevels[s.Learned[35].EffectiveLevel-1])return "active_learning_level_profile_changed";
        if(p.Inventory.Equipment.Count!=0)return "active_equipment_profile_unsupported";
        return "";
    }
    private static bool WholeInRange(AdventurePosition a,AdventurePosition t,int range)
    {
        if(a.Map!=t.Map)return false;
        checked{long x=(a.XQ16-t.XQ16)*32/AdventurePosition.Scale,y=(a.YQ16-t.YQ16)*32/AdventurePosition.Scale;
            if(Math.Abs(x)>range+1||Math.Abs(y)>range+1)return false;
            return (int)Math.Sqrt((double)(float)(x*x+y*y))<=range;}
    }
    private ActiveSkillEvent EmitWhole(StoredActiveSkillOwner s,StoredLuohanCast c,StoredLuohanSlot? slot,string kind,string lifecycle,int damage,int before,int after,long now,string reason="")
    {
        var t=s.Target;int stage=slot?.StageSkill??35;
        var e=new ActiveSkillEvent(++s.LastEventId,c.CastId,kind,35,stage,slot?.DispatchLevel??c.Intent.SkillLevel,stage==35?11069:0,
            s.CharacterId,s.Generation,t.Id,t.Generation,s.Revision,lifecycle,now,damage,before,after,c.GasBefore,c.GasAfter,t.FetterCount,t.StateFlags,t.FetterDeadlineMs,s.Policy)
            {ImpactId=slot is null?"":$"{c.CastId}:{slot.Slot}",StageSlot=slot?.Slot??0,TerminalReason=reason};
        s.Events.Add(e);while(s.Events.Count>128)s.Events.RemoveAt(0);c.Events.Add(e);return e;
    }
    private void CompleteWhole(StoredActiveSkillOwner s,StoredLuohanCast cast,long now,string reason,bool interrupted)
    {
        if(cast.Status!="pending")return;
        // A backward wall-clock adjustment must not corrupt accepted history.
        now=Math.Max(now,cast.Events.Count==0?cast.AcceptedMs:cast.Events[^1].ServerTimeMs);
        foreach(var slot in cast.Slots.Where(x=>x.Status=="pending"))slot.Status="cancelled";
        if(interrupted)EmitWhole(s,cast,null,"Interrupted","interrupted",0,s.Target.Hp,s.Target.Hp,now,reason);
        cast.Status="completed";cast.TerminalReason=reason;cast.CompletedMs=now;s.PendingCastId="";
        EmitWhole(s,cast,null,"Completed","completed",0,s.Target.Hp,s.Target.Hp,now,reason);
    }
    private static void ClearWholeFetters(StoredActiveTarget t){t.Fetters.Clear();t.FetterCount=0;t.StateFlags=0;t.FetterDeadlineMs=0;}
    private bool TickWhole(uint id,StoredActiveSkillOwner s,long now)
    {
        var w=s.Whole!;var t=s.Target;bool changed=false;
        foreach(var expiry in t.Fetters.Where(f=>f.DeadlineMs<=now).ToArray())
        {
            if(!changed){s.Revision++;t.Revision++;changed=true;}
            t.Fetters.Remove(expiry);t.FetterCount=t.Fetters.Count;t.StateFlags=t.FetterCount==0?0:2;t.FetterDeadlineMs=t.Fetters.Count==0?0:t.Fetters.Max(x=>x.DeadlineMs);
            var owner=w.Casts.Single(c=>c.CastId==expiry.CastId.Split(':')[0]);
            var slot=owner.Slots.Single(x=>$"{owner.CastId}:{x.Slot}"==expiry.CastId);
            EmitWhole(s,owner,slot,"FetterExpired",t.Lifecycle,0,t.Hp,t.Hp,now);
        }
        if(s.PendingCastId.Length==0)return changed;
        var cast=w.Casts.Single(c=>c.CastId==s.PendingCastId);var p=state.AdventurePlayers[id];
        string reason=p.Hp<=0?"owner_dead":p.CharacterGeneration!=s.Generation?"owner_changed":
            p.Position.Map!=cast.CasterPosition.Map?"map_changed":!w.TargetPresent?"target_despawned":t.Hp<=0?"external_target_death":
            w.Profile.Clock.CancelOnMovement&&p.Position!=cast.CasterPosition?"movement":WholeProfileCode(id,s).Length>0?"owner_changed":"";
        if(reason.Length>0)
        {if(!changed){s.Revision++;changed=true;}if(t.Hp<=0&&!w.ExternalTargetDeath){w.ExternalTargetDeath=true;t.Lifecycle="dead";w.TargetLifecycle.Add(new("external_target_death",now,0,0,cast.CastId));}if(t.Hp<=0||!w.TargetPresent)ClearWholeFetters(t);CompleteWhole(s,cast,now,reason,true);return true;}
        foreach(var slot in cast.Slots.Where(x=>x.Status=="pending"&&x.DueMs<=now).ToArray())
        {
            if(cast.Status!="pending")break;
            if(!changed){s.Revision++;t.Revision++;changed=true;}
            if(slot.RequestedSkill==35&&!WholeInRange(p.Position,t.Position,144))
            {CompleteWhole(s,cast,now,"target_changed",true);break;}
            slot.ResolvedMs=now;
            if(slot.RequestedSkill==177)
            {
                // Current level supplied by the owner at actual dispatch; no
                // alleged permanent original level snapshot is introduced.
                slot.DispatchLevel=s.Learned[35].EffectiveLevel;
                slot.Sub=LuohanSubSelection.Resolve(LuohanSource.Row(177,slot.DispatchLevel),w.Profile,w.ByteSeed);
                w.ByteSeed=slot.Sub.SeedAfter;slot.StageSkill=slot.Sub.SelectedSkill;slot.Source=LuohanSource.Row(slot.StageSkill,slot.DispatchLevel);
                EmitWhole(s,cast,slot,"StageDispatched","alive",0,t.Hp,t.Hp,now);
            }
            if(!WholeInRange(p.Position,t.Position,slot.Source!.UseRange)||slot.StageSkill==177&&!w.Profile.Admit177||slot.StageSkill==178&&!w.Profile.Admit178)
            {
                slot.Status="rejected";EmitWhole(s,cast,slot,"StageRejected","alive",0,t.Hp,t.Hp,now,"child_target_rejected");
                // Selected178 rejection is terminal: never fall back to177.
                CompleteWhole(s,cast,now,"child_target_rejected",false);break;
            }
            var result=LuohanSource.Resolve(slot.Source,w.Profile,t.Hp,w.ProbabilitySeed);w.ProbabilitySeed=result.SeedAfter;slot.Impact=result;slot.Status="resolved";
            if(result.Damage is not{} damage)EmitWhole(s,cast,slot,"Miss","alive",0,t.Hp,t.Hp,now);
            else
            {
                t.Hp=damage.HpAfter;EmitWhole(s,cast,slot,"Damage",t.Hp==0?"hp-zero":"alive",damage.Damage,damage.HpBefore,t.Hp,now);
                EmitWhole(s,cast,slot,"Hurt",t.Hp==0?"hp-zero":"alive",damage.Damage,damage.HpBefore,t.Hp,now);
                // Published state103 handler ignores its supplied value. Our
                // upstream admission/order/immunity remain explicitly NEW;
                // Z0 alone is not treated as a no-state switch.
                if(result.FetterDraw<slot.Source.StateProbabilityX&&w.Profile.FetterImmunity==0&&t.Hp>0)
                {
                    long deadline=checked(now+w.Profile.Clock.FetterMs);t.Fetters.Add(new($"{cast.CastId}:{slot.Slot}",deadline));
                    t.FetterCount=t.Fetters.Count;t.StateFlags=2;t.FetterDeadlineMs=Math.Max(t.FetterDeadlineMs,deadline);
                    EmitWhole(s,cast,slot,"FetterApplied","alive",0,t.Hp,t.Hp,now);
                }
                if(t.Hp==0)
                {
                    t.Lifecycle="dead";ClearWholeFetters(t);EmitWhole(s,cast,slot,"Death","dead",0,0,0,now);
                    CompleteWhole(s,cast,now,"target_dead",false);break;
                }
            }
            if(cast.Slots.All(x=>x.Status!="pending"))CompleteWhole(s,cast,now,"resolved",false);
        }
        return changed;
    }
}
