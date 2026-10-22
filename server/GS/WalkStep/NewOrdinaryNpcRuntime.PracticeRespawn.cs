using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record OrdinaryPracticeRespawnDue(object RootLifetime,uint Frame,int Deadline,int DelayFrames);
public sealed partial class NewOrdinaryNpcRuntime
{
    private readonly bool practiceRespawn540; // legacy capability name, not the duration
    private readonly int practiceRespawnFrames=540;
    public int ReadPracticeRespawnDelay()
    {
        lock(gate)
        {
            RequireLive();
            if(!practiceRespawn540)throw new InvalidOperationException("practice_respawn_delay_domain");
            return authority.NewReadPracticeRespawnDelay(root,configuredDescriptor);
        }
    }
    public OrdinaryPracticeRespawnDue? CapturePracticeRespawnDue()
    {
        lock(gate)
        {
            RequireLive();
            if(!practiceRespawn540||!blocked||lastResult?.BoundaryPc!=0x5bf215)return null;
            var death=authority.NewInspectOrdinaryDeath();
            int delay=authority.NewReadPracticeRespawnDelay(root,configuredDescriptor);
            uint frame=checked((uint)lastFrame);
            if(death.Action!=6||!death.Dead||death.Occupancy||delay!=practiceRespawnFrames||unchecked((int)frame)<=death.Duration)
                throw new InvalidOperationException("practice_respawn_source_boundary_changed");
            return new(root,frame,death.Duration,delay);
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal int NewReadPracticeRespawnDelay(Recovered_NpcFreshConstruction expected,Jianxia2.Shared.MobileConfiguredSpawnDescriptor? configured=null)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(configured is not null){Jianxia2.Shared.MobileConfiguredSpawnCatalog.RequireCanonical(configured);if(configured.Role!=Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster||heldRoot!.CurrentIdentityAt08!=configured.RuntimeUid)throw new InvalidOperationException("configured_respawn_exact_owner");}
            if(!ordinaryDeathEnabled||!ReferenceEquals(expected,heldRoot)||(configured is null&&heldRoot!.CurrentIdentityAt08 is not (28732 or 28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)))
                throw new InvalidOperationException("practice_respawn_delay_owner");
            return DeathRead(0x18c0,0x5ba2c7);
        }
    }
}
