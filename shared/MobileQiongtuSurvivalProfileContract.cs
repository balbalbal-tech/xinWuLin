namespace Jianxia2.Shared;

/// <summary>
/// Explicit NEW, opt-in test-world rules for making the Qiongtu child hit
/// reachable against the existing 144 HP source target. This is not an
/// original-game rule. The profile is isolated by world version and hash.
/// </summary>
public static class MobileQiongtuSurvivalProfileContract
{
    public const int WorldVersion = 64;
    public const int PrimaryDamageCapPercent = 25;
    public const string PolicyId = "NEW-qiongtu-fresh-world-primary-cap25-child-v1";
    public const string CanonicalRules =
        "NEW-only-fresh-v64|primary-damage-cap=floor(maxHp*25/100)|never-lethal-when-hp>1|"+
        "existing-target-identity-health-and-safety-gates|child-probability-remains-source30|NOT-original-game";
}
