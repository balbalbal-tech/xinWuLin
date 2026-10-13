namespace Jianxia2.Shared;

// Explicit NEW gameplay contract. Source fields below are provenance only:
// neither the native radius unit nor selectNumber=0 semantics are established.
public static class CombatTestAreaPolicy
{
    public const int SkillId = 2439;
    public const string PolicyId = "new-test-2439-main-circle-xz6-cap3-los-v1";
    // Immutable interpretation fingerprint. Combat RulesSha256 independently
    // binds the adjustable numeric hit/damage/cost/CD/retaliation rule values.
    // Changing any interpretation below requires a new replay implementation.
    public const string Canonical =
        "new-test-area-v1|skill=2439|center=validated-main-target|space=projected-current-map-XZ|radius=6|boundary=closed-d2<=36|"+
        "distance=double-subtraction-of-projected-float-XZ|order=main-first,secondary-distanceSquared-asc,entityId-asc|cap=3-including-main|"+
        "targets=alive-current-deployment-NPC-exact-spawn-identity-position-stats-valid-generation-revision-no-pending-respawn|"+
        "secondary-los=navigation.ContainsSegment(main,secondary)|main=existing-learned-weapon-range-los-epoch-target-cas-authority|"+
        "rng=one-xorshift32-draw-per-selected-target-in-order|hit=draw-mod100<rules.HitPercent|damage=existing-physical-proxy-per-target-defense-hp-clamp|"+
        "cost=one-rules.ManaCost-and-rules.StaminaCost|cooldown=one-now+rules.CooldownMs|numeric-rules-bound=RulesSha256|"+
        "retaliation=main-only-if-survives-and-rules.MonsterRetaliates|"+
        "events=Cast-main-preHP,AreaDamage-or-AreaMiss-per-target-own-generation,optional-main-Retaliation-or-PlayerDeath,Completed-main|"+
        "area-playerHP=unchanged|area-lethal=AreaDamage-HpAfter0-no-Hurt-or-Death|event-cap=6-retained-min6-field-tail8|"+
        "death=existing-authoritative-respawn-per-target|commit=one-atomic-full-snapshot|"+
        "source=FocusEnemies,Circle,[2],selectNumber0|source-radius-units-and-selectNumber0-semantics=unresolved-provenance-only|"+
        "legacy-null-policy=historical-single-impact-including2439|unknown-policy=reject";
    public static string FingerprintSha256 { get; } = Convert.ToHexString(
        System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Canonical))).ToLowerInvariant();
    public static string LedgerId { get; } = PolicyId+":"+FingerprintSha256;
    public const double Radius = 6;
    public const int MaximumTargets = 3;
    public static double DistanceSquaredXZ(Vec3 center,Vec3 target)
    {double dx=(double)target.X-center.X,dz=(double)target.Z-center.Z;return dx*dx+dz*dz;}
    public static bool WithinRadius(Vec3 center,Vec3 target)=>DistanceSquaredXZ(center,target)<=Radius*Radius;
    public const string SourceTargetMode = "FocusEnemies";
    public const string SourceAreaShape = "Circle";
    public const string SourceAreaParameters = "[2]";
    public const int SourceSelectNumber = 0;
    public const string Differences = "NEW2439测试范围：主目标中心XZ闭圆半径6当前地图单位，中心至次目标需导航直线可达，主目标优先，距离平方及实体ID排序，最多3个存活部署NPC；独立命中与物理代理伤害，单次资源/冷却，仅主目标反击。原版FocusEnemies/Circle/[2]/selectNumber=0保留，单位与数量语义尚未恢复。";
}
