namespace Jianxia2.BusinessHost.ActiveSkills;

internal static class BasicAttackMissileSource
{
    internal const string ClockAdapter="NEW-one-action-per-accepted-Core-frame;caster-missile-speed100;life-modifier0;not-native-visit-clock";
    internal readonly record struct Missile(int Prototype,int Width,int Height,int DelayFrames,int LifeFrames);
    internal enum TickAction { Wait,Activate,ProbeCollision,Retire }
    // 6a7766 order2 with one missile and empty GenerateData=0. 6a4a92 divides
    // wait6 by explicit caster speed factor1, subtracts1, then life2+delay5+4.
    internal static Missile Allocation(int skill,int level)
    { _=BasicAttackSource.Row(skill,level);return new(74,1,1,5,11); }
    // e236ae single-state visit: frame5 activation cannot fall through to a collision.
    // Probe is only a request for fresh origin/rectangle/current-creation proof, never a hit.
    internal static TickAction InspectTick(long dispatchFrame,long frame,long? activationFrame,long? collisionFrame)
    {
        var allocation=Allocation(1,1);
        if(dispatchFrame<0||frame<dispatchFrame||
            activationFrame is {} a&&(a<dispatchFrame||a>frame)||
            collisionFrame is {} c&&(activationFrame is not {} active||c<=active||c>frame))
            throw new InvalidDataException("basic_missile_frame_order");
        long elapsed=checked(frame-dispatchFrame);
        if(collisionFrame is {} collision)return frame>collision?TickAction.Retire:TickAction.Wait;
        if(activationFrame is not {} activated)return elapsed>=allocation.DelayFrames?TickAction.Activate:TickAction.Wait;
        if(frame==activated)return TickAction.Wait;
        return elapsed>=allocation.LifeFrames?TickAction.Retire:TickAction.ProbeCollision;
    }
}
