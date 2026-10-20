namespace Jianxia2.Shared;

// NEW temporary gameplay, not a recovered native return/evade implementation.
public static class MobileBladeEnemyReturnHomeContract
{
    public const string PolicyId="NEW-root28732-noncombat-return-home-v1";
    public const int PolicyVersion=1;
    public const int MaximumCoreFrames=400,MaximumPlans=4,ReplanCoreFrames=6;
    public const double ArrivalMetres=0.02;
    public static bool MayContinue(long startedFrame,long frame,int plans)=>
        startedFrame>=0&&frame>=startedFrame&&frame-startedFrame<MaximumCoreFrames&&plans>=0&&plans<=MaximumPlans;
    public const string CanonicalRules="NEW-root28732-noncombat-return-home-v1;only-map8-uid28732-prototype1183-model4058;"+
        "after-current-owner-retirement-only-chase-cap;exact-live-entry-creation-loaded-world;template-XZ-home;"+
        "same-source-region-navigation-FIFO-original215-217;max400-accepted-Coreframes-max4-plans-six-frame-replan;"+
        "control-pause-included-in-deadline-no-reset;fresh-positive-hit-stop-before-new-engagement-no-retarget;"+
        "arrival-idle-empty-FIFO-within0.02m-no-snap;unreachable-timeout-stop-no-teleport;"+
        "death-replacement-map-destroy-cancel-no-cold-replay;zero-healing-zero-damage-zero-RNG-no-respawn-change";
}
