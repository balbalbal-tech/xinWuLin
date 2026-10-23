namespace Jianxia2.BusinessHost.ActiveSkills;

internal static class DaxumiMissileSource
{
    internal const string BinarySha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    internal const string CompatibilityProfile = "NEW-daxumi41-L1;caster-missile-speed=100;life-modifier=0;stationary;one-action-per-accepted-Core-frame;not-native-visit-clock";
    internal readonly record struct Missile(int Prototype, int Width, int DelayFrames, int LifeFrames);
    internal enum TickAction { Wait, Activate, ProbeCollision, Retire }

    // 6A4A92 at NEW speed100/life modifier0: wait10 becomes delay9;
    // positive base life2 adds delay9+4. This root has no Next stage.
    internal static Missile Allocation(int stageOrdinal, int missileOrdinal)
    {
        if (stageOrdinal != 0 || missileOrdinal != 0)
            throw new NotSupportedException("daxumi_only_one_stage_one_missile");
        return new(48, 3, 9, 15);
    }

    // E236AE visits just one state; activation cannot collide in that visit.
    // This is only a clock decision, never authority to damage a target. The
    // future host consumer must provide fresh creation/world/rectangle proof.
    internal static TickAction InspectTick(int stageOrdinal, int missileOrdinal, long dispatchFrame,
        long frame, long? activationFrame, long? collisionFrame)
    {
        var allocation = Allocation(stageOrdinal, missileOrdinal);
        return Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Inspect(
            allocation.DelayFrames, allocation.LifeFrames, dispatchFrame, frame, activationFrame, collisionFrame,
            "daxumi_missile_frame_order") switch
        {
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Wait => TickAction.Wait,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Activate => TickAction.Activate,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.ProbeCollision => TickAction.ProbeCollision,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Retire => TickAction.Retire,
            _ => throw new InvalidDataException("stationary_missile_unknown_action")
        };
    }
}
