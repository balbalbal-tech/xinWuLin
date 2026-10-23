namespace Jianxia2.BusinessHost.ActiveSkills;

internal static class WeituoMissileSource
{
    internal const string BinarySha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    internal const string CompatibilityProfile = "NEW-weituo38-L1;caster-missile-speed=100;life-modifier=0;stationary;one-action-per-accepted-Core-frame;not-native-visit-clock";
    internal readonly record struct Missile(int Prototype, int Width, int DelayFrames, int LifeFrames);
    internal enum TickAction { Wait, Activate, ProbeCollision, Retire }

    // 6A7766 order2 = GenerateData * ordinal. 6A4A92 truncates
    // (MissileWait+extra)/(casterSpeed/100), subtracts one iff delay>1,
    // then adds delay+4 to positive base life. Both source prototypes have life2.
    internal static Missile Allocation(int stageOrdinal, int missileOrdinal)
    {
        int skill = stageOrdinal switch
        {
            0 => WeituoSource.RootSkill,
            1 => WeituoSource.NextSkill,
            _ => throw new NotSupportedException("weituo_stage_outside_closed_profile")
        };
        var row = WeituoSource.Row(skill, 1);
        if (missileOrdinal < 0 || missileOrdinal >= row.MissileCount)
            throw new NotSupportedException("weituo_missile_outside_closed_profile");
        int delay = checked(row.MissileWaitRaw + (stageOrdinal == 0 ? 5 : 6) * missileOrdinal);
        if (delay > 1) delay--;
        return new(stageOrdinal == 0 ? 46 : 47, 3, delay, checked(2 + delay + 4));
    }

    // 69D04B: resolved NextWait / caster factor, not table default15 and
    // not BurstSpeed133. NEW speed100 factor1 yields the Lua's ten source frames.
    internal static long NextDispatchFrame(long rootFrame)
    {
        if (rootFrame < 0) throw new InvalidDataException("weituo_negative_dispatch_frame");
        return checked(rootFrame + WeituoSource.Row(WeituoSource.RootSkill, 1).NextWaitRaw);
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
            "weituo_missile_frame_order") switch
        {
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Wait => TickAction.Wait,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Activate => TickAction.Activate,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.ProbeCollision => TickAction.ProbeCollision,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Retire => TickAction.Retire,
            _ => throw new InvalidDataException("stationary_missile_unknown_action")
        };
    }
}
