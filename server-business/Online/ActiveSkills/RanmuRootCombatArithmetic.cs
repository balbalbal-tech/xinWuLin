using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Original GS27/L1 inputs, adapted into the same explicitly NEW finite root
// experiment. Series1 dispatch, enmity, missile49 and child166 remain unexecuted.
internal static class RanmuRootCombatArithmetic
{
    internal const string Contract = "NEW-ranmu27-L1-real-blade-Type0-Series1-neutral100-v1";
    internal const string CanonicalRules = "source27-mobile11037-L1-MP5-damage_life-X200;"+
        "actual-level1-route0;NEW-fivebase10-cap0-flat0-percent0-injury0;"+
        "NEW-all-listed-owner-modifiers0-no-pet-active1;real-source-blade-0,3,53-rebuilt-pair;"+
        "source-player-project-kind5-Type0-mode0;source-attack-then-two-P0-override-then-rawWeapon;"+
        "NEW-private-independent-rand-shaped1664525+1013904223-and-probability3877+29573;"+
        "NEW-hit100-dodge0-effectiveLevelDiff0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;"+
        "source-Series1-unclosed-NEW-neutral100-no-Series7-dispatch;NEW-critical0-destiny0;"+
        "source-factor-X200-M0-PB20-PD100-PX100;source-range300-cooldown54-units-unproved;"+
        "no-enmity-child166-missile49-special-state";
    private static readonly Lazy<RanmuRootFactor> Factor = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        return RanmuRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("ranmu",27, 1,
            File.ReadAllBytes(Path.Combine(root, "native", "skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root, "ranmu", "27.lua"))));
    });
    internal static RanmuFactorResult Evaluate(int attack, int weapon) => Factor.Value.Evaluate(new(
        KnownBladeFactorInt.FromKnown(attack), KnownBladeFactorInt.FromKnown(weapon), KnownBladeFactorInt.FromKnown(0)));
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health) =>
        ZhanmoRootCombatArithmetic.ResolveSource(27, snapshot, currentHp, probabilitySeed, externalSeed, health);
}
