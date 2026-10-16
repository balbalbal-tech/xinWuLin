using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record OrdinaryPracticeRespawnDue(object RootLifetime,uint Frame,int Deadline,int DelayFrames);
public sealed partial class NewOrdinaryNpcRuntime
{
    private readonly bool practiceRespawn540;
    public int ReadPracticeRespawnDelay()
    {
        lock(gate)
        {
            RequireLive();
            if(!practiceRespawn540)throw new InvalidOperationException("practice_respawn_delay_domain");
            return authority.NewReadPracticeRespawnDelay(root);
        }
    }
    public OrdinaryPracticeRespawnDue? CapturePracticeRespawnDue()
    {
        lock(gate)
        {
            RequireLive();
            if(!practiceRespawn540||!blocked||lastResult?.BoundaryPc!=0x5bf215)return null;
            var death=authority.NewInspectOrdinaryDeath();
            int delay=authority.NewReadPracticeRespawnDelay(root);
            uint frame=checked((uint)lastFrame);
            if(death.Action!=6||!death.Dead||death.Occupancy||delay!=540||unchecked((int)frame)<=death.Duration)
                throw new InvalidOperationException("practice_respawn_source_boundary_changed");
            return new(root,frame,death.Duration,delay);
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal int NewReadPracticeRespawnDelay(Recovered_NpcFreshConstruction expected)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ordinaryDeathEnabled||!ReferenceEquals(expected,heldRoot)||heldRoot!.CurrentIdentityAt08 is not (28732 or 28733 or 28734))
                throw new InvalidOperationException("practice_respawn_delay_owner");
            return DeathRead(0x18c0,0x5ba2c7);
        }
    }
}
