using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Original GS31/L1 inputs, adapted into the same explicitly NEW finite root
// experiment. Only the proven Series7/table path with NEW indices0,0 is
// used. Original WeaponLimit40 includes the true blade Detail3 bit under
// the retained NEW test mask rule; complete original qualification is not claimed.
// Independent Next172, vertigo,173/174, missile59 and area remain unexecuted.
internal static class DamoRootCombatArithmetic
{
    internal const string Contract = "NEW-damo31-L1-real-blade-Type0-Series7-indices0-v1";
    internal const string CanonicalRules = "source31-mobile11038-L1-MP14-damage_life-X120;"+
        "actual-level1-route0;NEW-fivebase10-cap0-flat0-percent0-injury0;"+
        "NEW-all-listed-owner-modifiers0-no-pet-active1;real-source-blade-0,3,53-rebuilt-pair;"+
        "source-player-project-kind5-Type0-mode0;source-attack-then-two-P0-override-then-rawWeapon;"+
        "NEW-private-independent-rand-shaped1664525+1013904223-and-probability3877+29573;"+
        "source-WeaponLimit40-true-blade-Detail3-mask8;NEW-exact-instance-knownEnemy-hit100-dodge0-effectiveLevelDiff0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;"+
        "source-Series7-table-NEW-indices0,0;NEW-critical0-destiny0;"+
        "source-factor-X120-M0-PB20-PD100-PX100;source-range200-cooldown108-units-unproved;"+
        "source-Next172-wait18-independent-X140-vertigo15;root-subprobability-not-provided;no-Next172-vertigo-child173-child174-missile59-special-state";
    private static readonly Lazy<DamoRootFactor> Factor = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        return DamoRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("damo",31, 1,
            File.ReadAllBytes(Path.Combine(root, "native", "skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root, "damo", "31.lua"))));
    });
    internal static DamoFactorResult Evaluate(int attack, int weapon) => Factor.Value.Evaluate(new(
        KnownBladeFactorInt.FromKnown(attack), KnownBladeFactorInt.FromKnown(weapon), KnownBladeFactorInt.FromKnown(0)));
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health) =>
        ZhanmoRootCombatArithmetic.ResolveSource(31, snapshot, currentHp, probabilitySeed, externalSeed, health);
}
