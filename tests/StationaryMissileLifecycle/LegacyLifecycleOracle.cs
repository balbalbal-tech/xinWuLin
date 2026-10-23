using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

internal static class LegacyLifecycleOracle
{
    internal static WeituoMissileSource.TickAction WeituoMissileSourceOld(int stageOrdinal, int missileOrdinal, long dispatchFrame,
        long frame, long? activationFrame, long? collisionFrame)
    {
        var allocation = WeituoMissileSource.Allocation(stageOrdinal, missileOrdinal);
        if (dispatchFrame < 0 || frame < dispatchFrame ||
            activationFrame is {} a && (a < dispatchFrame || a > frame) ||
            collisionFrame is {} c && (activationFrame is not {} active || c <= active || c > frame))
            throw new InvalidDataException("weituo_missile_frame_order");
        long elapsed = checked(frame - dispatchFrame);
        if (collisionFrame is {} collision) return frame > collision ? WeituoMissileSource.TickAction.Retire : WeituoMissileSource.TickAction.Wait;
        if (activationFrame is not {} activated)
            return elapsed >= allocation.DelayFrames ? WeituoMissileSource.TickAction.Activate : WeituoMissileSource.TickAction.Wait;
        if (frame == activated) return WeituoMissileSource.TickAction.Wait;
        return elapsed >= allocation.LifeFrames ? WeituoMissileSource.TickAction.Retire : WeituoMissileSource.TickAction.ProbeCollision;
    }
    internal static DaxumiMissileSource.TickAction DaxumiMissileSourceOld(int stageOrdinal, int missileOrdinal, long dispatchFrame,
        long frame, long? activationFrame, long? collisionFrame)
    {
        var allocation = DaxumiMissileSource.Allocation(stageOrdinal, missileOrdinal);
        if (dispatchFrame < 0 || frame < dispatchFrame ||
            activationFrame is {} a && (a < dispatchFrame || a > frame) ||
            collisionFrame is {} c && (activationFrame is not {} active || c <= active || c > frame))
            throw new InvalidDataException("daxumi_missile_frame_order");
        long elapsed = checked(frame - dispatchFrame);
        if (collisionFrame is {} collision) return frame > collision ? DaxumiMissileSource.TickAction.Retire : DaxumiMissileSource.TickAction.Wait;
        if (activationFrame is not {} activated)
            return elapsed >= allocation.DelayFrames ? DaxumiMissileSource.TickAction.Activate : DaxumiMissileSource.TickAction.Wait;
        if (frame == activated) return DaxumiMissileSource.TickAction.Wait;
        return elapsed >= allocation.LifeFrames ? DaxumiMissileSource.TickAction.Retire : DaxumiMissileSource.TickAction.ProbeCollision;
    }
    internal static MobileWenshuCollision.TickAction MobileWenshuCollisionOld(int stageOrdinal,int missileOrdinal,long dispatchFrame,long frame,
        long? activationFrame,long? collisionFrame)
    {
        var allocation=MobileWenshuCollision.Allocation(stageOrdinal,missileOrdinal);
        if(dispatchFrame<0||frame<dispatchFrame||activationFrame is {} a&&(a<dispatchFrame||a>frame)||
            collisionFrame is {} c&&(activationFrame is not {} active||c<=active||c>frame))
            throw new InvalidDataException("wenshu_missile_frame_order");
        long elapsed=checked(frame-dispatchFrame);
        if(collisionFrame is {} collision)return frame>collision?MobileWenshuCollision.TickAction.Retire:MobileWenshuCollision.TickAction.Wait;
        if(activationFrame is not {} activated)
            return elapsed>=allocation.DelayFrames?MobileWenshuCollision.TickAction.Activate:MobileWenshuCollision.TickAction.Wait;
        if(frame==activated)return MobileWenshuCollision.TickAction.Wait;
        return elapsed>=allocation.LifeFrames?MobileWenshuCollision.TickAction.Retire:MobileWenshuCollision.TickAction.ProbeCollision;
    }
}
