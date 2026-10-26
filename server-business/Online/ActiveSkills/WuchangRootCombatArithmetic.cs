using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Original GS28/L1 inputs, adapted into the same explicitly NEW finite root
// experiment. Only the proven Series7/table path with NEW indices0,0 is
// used. Original UseAR0/TargetType1 are not this NEW known-enemy95% policy.
// Knockback Z1, Next1910, missile58, area and child168 remain unexecuted.
internal static class WuchangRootCombatArithmetic
{
    internal const string Contract = "NEW-wuchang28-L1-real-blade-Type0-Series7-indices0-v1";
    internal const string CanonicalRules = "source28-mobile11041-L1-MP6-damage_life-X140;"+
        "actual-level1-route0;NEW-fivebase10-cap0-flat0-percent0-injury0;"+
        "NEW-all-listed-owner-modifiers0-no-pet-active1;real-source-blade-0,3,53-rebuilt-pair;"+
        "source-player-project-kind5-Type0-mode0;source-attack-then-two-P0-override-then-rawWeapon;"+
        "NEW-private-independent-rand-shaped1664525+1013904223-and-probability3877+29573;"+
        "source-UseAR0-TargetType1-not-restored;NEW-knownEnemy-single-root-hit100-dodge0-effectiveLevelDiff0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;"+
        "source-Series7-table-NEW-indices0,0;NEW-critical0-destiny0;"+
        "source-factor-X140-M0-PB20-PD100-PX100;source-range96-cooldown144-units-unproved;"+
        "source-Next1910-wait11-independent-of-Sub168-probability0;no-knockback-Z1-Next1910-child168-missile58-special-state";
    private static readonly Lazy<WuchangRootFactor> Factor = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        return WuchangRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("wuchang",28, 1,
            File.ReadAllBytes(Path.Combine(root, "native", "skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root, "wuchang", "28.lua"))));
    });
    internal static WuchangFactorResult Evaluate(int attack, int weapon) => Factor.Value.Evaluate(new(
        KnownBladeFactorInt.FromKnown(attack), KnownBladeFactorInt.FromKnown(weapon), KnownBladeFactorInt.FromKnown(0)));
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health) =>
        ZhanmoRootCombatArithmetic.ResolveSource(28, snapshot, currentHp, probabilitySeed, externalSeed, health);
}
