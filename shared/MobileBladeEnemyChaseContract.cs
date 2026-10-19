namespace Jianxia2.Shared;

// NEW single current-owner movement policy. The source 701 arithmetic and
// finite life contract remain separate; this is not recovered native AI pursuit.
public static class MobileBladeEnemyChaseContract
{
    public const string PolicyId="NEW-root28732-current-owner-chase-v1";
    public const int PolicyVersion=1;
    public const int ReplanCoreFrames=6,MaximumPlans=128;
    public const double ApproachMetres=2.5,RangeMetres=3;
    public const string CanonicalRules="NEW-root28732-current-owner-chase-v1;only-map8-uid28732-prototype1183-model4058;"+
        "supplements-root-counter-life105-replaces-only-stationary-no-chase-clause;"+
        "first-positive-root-owner-same-lease-creation-no-search-no-retarget;actual-same-source-region-planner-FIFO;"+
        "NEW-replan-six-accepted-Coreframes-max128-plans-reachable2.5m-ring16;"+
        "within3m-actual-MetricAction-stop-before-counter;movement-zero-damage-zero-rng;"+
        "original-engagement-monotonic40seconds-32attempts-no-reset-no-catchup-1000ms;"+
        "current-known-dual-creation-lease;retire-stop-FIFO-before-drop;no-cold-route-replay;"+
        "target-health144-or1440-exact-policy-original540;701L2-NEWattack8-hit95-independent-enemy-rng;"+
        "wholecommit-life105-death-cancel-no-refund-explicit159-method2-53;newcap-no-mixed-root-domain";
}
