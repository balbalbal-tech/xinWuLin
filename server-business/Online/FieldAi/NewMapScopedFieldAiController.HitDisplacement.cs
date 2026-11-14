using XinWuLin.All31Combat;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed partial class NewMapScopedFieldAiController
{
    // NEW explicit profile: 0.5 projection units, not GS28 Z1 or restored knockback.
    // Called only after our own real Core call returned Committed. Optional pose
    // failure never changes that result, retries its damage or writes a reward.
    void TryDisplaceAfterCommittedHit(Slot slot,TargetState before,NewFieldAiPose beforePose,
        NewFieldAiOwner hitOwner,long hitLife,AttackOutcome result)
    {
        try
        {
            if(!proactive.Enabled||!proactive.HitDisplacement||retired||busy||result.Code!="Committed"||
                result.Damage<=0||hitLife<1||core.RuntimePrototypePolicy is null||!SourceSenseAdmitted(slot)||
                slot.Settings is not{} settings||slot.Target.Hp<=0||slot.Target.Generation!=before.Generation||
                !ReferenceEquals(slot.Target.Identity,before.Identity)||before.Hp-slot.Target.Hp!=result.Damage||
                slot.X!=beforePose.X||slot.Z!=beforePose.Z||slot.PoseRevision!=beforePose.PoseRevision||
                slot.PoseRevision>long.MaxValue-2)return;
            var after=slot.Target;
            if(!TryOwner(true,out var current)||current!=hitOwner||ReadProactiveLife()!=hitLife||
                !Synchronize()||slot.Target!=after)return;
            double dx=slot.X-hitOwner.Position.X,dz=slot.Z-hitOwner.Position.Z;
            double length=Math.Sqrt(dx*dx+dz*dz);
            if(!double.IsFinite(length)||length<=0.000000001)return; // No fabricated facing at coincidence.
            double x=slot.X+dx/length*0.5,z=slot.Z+dz/length*0.5;
            if(!double.IsFinite(x)||!double.IsFinite(z)||
                Distance(x,z,slot.Target.Identity.X,slot.Target.Identity.Z)>settings.Leash)return;
            bool clear;
            try{busy=true;clear=navigation.Contains(mapId,x,z)&&navigation.ContainsSegment(mapId,slot.X,slot.Z,x,z);}
            finally{busy=false;}
            if(!clear||!TryOwner(true,out current)||current!=hitOwner||ReadProactiveLife()!=hitLife||
                !Synchronize()||slot.Target!=after||slot.X!=beforePose.X||slot.Z!=beforePose.Z||
                slot.PoseRevision!=beforePose.PoseRevision)return;
            // No path-around, snap-to-nav, accumulated budget or cooldown refund.
            long revision=checked(slot.PoseRevision+1);
            slot.X=x;slot.Z=z;slot.PoseRevision=revision;slot.Pending=null;
            windups.Remove(slot.Target.Identity.EntityId);
        }
        catch
        {
            // Optional movement validation is not a new outcome for the already
            // committed attack. All external/throwing work precedes pose mutation.
        }
    }
}
