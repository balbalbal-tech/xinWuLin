using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Original GS25/L1 inputs, adapted into the same explicitly NEW finite root
// experiment. Only the proven Series7/table path with NEW indices0,0 is
// used; enmity, missile57, area and child162 remain unexecuted.
internal static class FengmoRootCombatArithmetic
{
    internal const string Contract = "NEW-fengmo25-L1-real-blade-Type0-Series7-indices0-v1";
    internal const string CanonicalRules = "source25-mobile11040-L1-MP3-damage_life-X180;"+
        "actual-level1-route0;NEW-fivebase10-cap0-flat0-percent0-injury0;"+
        "NEW-all-listed-owner-modifiers0-no-pet-active1;real-source-blade-0,3,53-rebuilt-pair;"+
        "source-player-project-kind5-Type0-mode0;source-attack-then-two-P0-override-then-rawWeapon;"+
        "NEW-private-independent-rand-shaped1664525+1013904223-and-probability3877+29573;"+
        "NEW-hit100-dodge0-effectiveLevelDiff0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;"+
        "source-Series7-table-NEW-indices0,0;NEW-critical0-destiny0;"+
        "source-factor-X180-M0-PB20-PD100-PX100;source-range144-cooldown36-units-unproved;"+
        "no-enmity-child162-missile57-special-state";
    private static readonly Lazy<FengmoRootFactor> Factor = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        return FengmoRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("fengmo",25, 1,
            File.ReadAllBytes(Path.Combine(root, "native", "skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root, "fengmo", "25.lua"))));
    });
    internal static FengmoFactorResult Evaluate(int attack, int weapon) => Factor.Value.Evaluate(new(
        KnownBladeFactorInt.FromKnown(attack), KnownBladeFactorInt.FromKnown(weapon), KnownBladeFactorInt.FromKnown(0)));
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health) =>
        ZhanmoRootCombatArithmetic.ResolveSource(25, snapshot, currentHp, probabilitySeed, externalSeed, health);
}
