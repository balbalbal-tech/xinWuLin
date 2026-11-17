namespace Jianxia2.Shared;

// Isolated, explicit NEW gameplay profile. Original evidence records only
// damage_knockback Z=1; 0.5m push-away is a tunable temporary rule.
public static class MobileWuchangKnockbackProfileContract
{
    public const int WorldVersion=65;
    public const string PolicyId="NEW-wuchang28-map8-target-push-v1";
    public const double DistanceMetres=0.5;
    public const string CanonicalRules="GS-damage_knockback-Z1-only|NEW-map8-known28732-push-away-0.5m|final-28-1910-receipts|durable-once-move-owner-v1";
}
