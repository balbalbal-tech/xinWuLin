namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed partial class NewMapScopedFieldAiController
{
    // NEW versioned rule: four source-spawn offsets in map projection units,
    // not original GS patrol parameters. No catch-up or accumulated move budget.
    long nextPatrol,lastPatrol;
    void TickIdlePatrol(long now,NewFieldAiOwner frame)
    {
        if(!proactive.Enabled||!proactive.IdlePatrol||!frame.Alive||now<nextPatrol)return;
        long elapsed=Math.Min(250,now-lastPatrol);lastPatrol=now;nextPatrol=checked(now+250);
        if(elapsed<=0)return;
        foreach(var s in slots.Values.OrderBy(s=>s.Target.Identity.EntityId))
        {
            if(!SourceSenseAdmitted(s)||s.Settings is not{} settings||s.Mode!=NewFieldAiMode.Idle||
                s.Target.Hp<=0||s.AggroSource!=NewFieldAggroSource.None||s.Pending is not null||
                windups.ContainsKey(s.Target.Identity.EntityId)||now<s.PatrolResumeAt)continue;
            var offset=s.PatrolWaypoint switch {0=>(X:1d,Z:0d),1=>(X:0d,Z:1d),2=>(X:-1d,Z:0d),_=>(X:0d,Z:-1d)};
            double x=s.Target.Identity.X+offset.X,z=s.Target.Identity.Z+offset.Z;
            // The existing mover verifies the full path, spawn leash, chord and
            // endpoint. A rejected waypoint is skipped, never forced or snapped.
            double beforeX=s.X,beforeZ=s.Z;
            bool moved=TryMove(s,x,z,settings.Speed*elapsed/1000d,out bool arrived);
            if(!moved||arrived)s.PatrolWaypoint=(s.PatrolWaypoint+1)%4;
            // NEW brief idle dwell only at a verified reached waypoint. Blocked
            // routes still skip without a fictitious arrival; chase ignores and clears it.
            if(moved&&arrived)s.PatrolResumeAt=checked(now+750);
            if(s.X!=beforeX||s.Z!=beforeZ)s.PatrolDisplaced=true;
        }
    }
}
