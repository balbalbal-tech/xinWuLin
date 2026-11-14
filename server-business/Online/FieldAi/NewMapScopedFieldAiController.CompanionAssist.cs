using XinWuLin.All31Combat;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
internal sealed partial class NewMapScopedFieldAiController
{
    // NEW v4 combination: existing idle patrol plus up to two idle same-source
    // companions reacting within six projected units of an actual nonlethal hit.
    // This is not original team AI or isTeamLoot semantics; it grants no attack.
    void TryAssistAfterCommittedHit(Slot victim,TargetState before,NewFieldAiOwner hitOwner,
        long hitLife,AttackOutcome result,long now)
    {
        try
        {
            if(!proactive.Enabled||!proactive.CompanionAssist||retired||busy||
                result.Code!="Committed"||result.Damage<=0||hitLife<1||
                core.RuntimePrototypePolicy is null||!SourceSenseAdmitted(victim)||
                victim.Target.Hp<=0||victim.Target.Generation!=before.Generation||
                !ReferenceEquals(victim.Target.Identity,before.Identity)||
                before.Hp-victim.Target.Hp!=result.Damage)return;
            var hitTarget=victim.Target;var hitPose=Pose(victim);
            if(!TryOwner(true,out var current)||current!=hitOwner||ReadProactiveLife()!=hitLife||
                !Synchronize()||victim.Target!=hitTarget||Pose(victim)!=hitPose)return;
            var candidates=slots.Values.Where(s=>!ReferenceEquals(s,victim)&&SourceSenseAdmitted(s)&&
                s.Mode==NewFieldAiMode.Idle&&s.AggroSource==NewFieldAggroSource.None&&s.Target.Hp>0&&
                s.Settings is not null&&s.Pending is null&&!windups.ContainsKey(s.Target.Identity.EntityId)&&
                Distance(s.X,s.Z,hitPose.X,hitPose.Z)<=6)
                .OrderBy(s=>Distance(s.X,s.Z,hitPose.X,hitPose.Z)).ThenBy(s=>s.Target.Identity.EntityId).ToArray();
            int alerted=0;
            foreach(var ally in candidates)
            {
                if(alerted>=2)return;
                var target=ally.Target;var pose=Pose(ally);var settings=ally.Settings!;
                if(ally.PoseRevision==long.MaxValue||
                    Distance(ally.X,ally.Z,target.Identity.X,target.Identity.Z)>settings.Leash||
                    Distance(hitOwner.Position.X,hitOwner.Position.Z,target.Identity.X,target.Identity.Z)>settings.Leash)continue;
                bool valid;
                try
                {
                    busy=true;
                    valid=navigation.Contains(mapId,ally.X,ally.Z)&&navigation.Contains(mapId,hitOwner.Position.X,hitOwner.Position.Z);
                    if(valid)
                    {
                        var route=navigation.FindAuthoritativePath(mapId,ally.X,ally.Z,hitOwner.Position.X,hitOwner.Position.Z);
                        valid=route is not null&&route.Count is >=1 and <=256;
                        if(valid)
                        {
                            double x=ally.X,z=ally.Z,length=0;
                            foreach(var p in route!)
                            {
                                if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||
                                    Distance(p.X,p.Z,target.Identity.X,target.Identity.Z)>settings.Leash||
                                    !navigation.ContainsSegment(mapId,x,z,p.X,p.Z)){valid=false;break;}
                                length+=Distance(x,z,p.X,p.Z);x=p.X;z=p.Z;
                            }
                            valid=valid&&double.IsFinite(length)&&length<=settings.Leash*4&&
                                Distance(x,z,hitOwner.Position.X,hitOwner.Position.Z)<=.001;
                        }
                    }
                }
                finally{busy=false;}
                if(!valid)continue;
                if(!TryOwner(true,out current)||current!=hitOwner||ReadProactiveLife()!=hitLife||!Synchronize()||
                    victim.Target!=hitTarget||Pose(victim)!=hitPose)return;
                if(ally.Target!=target||Pose(ally)!=pose||ally.Mode!=NewFieldAiMode.Idle||
                    ally.AggroSource!=NewFieldAggroSource.None||ally.Pending is not null||
                    windups.ContainsKey(target.Identity.EntityId))continue;
                long revision=checked(ally.PoseRevision+1); // all throwing work before state change
                ally.AcquiredAt=now;ally.AggroLife=hitLife;ally.AggroSource=NewFieldAggroSource.NewCompanionHit;
                ally.Mode=NewFieldAiMode.Chasing;ally.PoseRevision=revision;
                // No movement, damage, permit, windup, LastStrike or cooldown change.
                // Existing Tick/CanStrike/permit/actual Core remain the only attack path.
                alerted++;
            }
        }
        catch
        {
            // Damage is already committed. Never replace that outcome or retry it.
            // Each optional companion transition is independent; no HP/reward writer.
        }
    }
}
