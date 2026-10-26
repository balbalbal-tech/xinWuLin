using Jianxia2.Shared;
using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Exact original1910 damage_life only. Its sibling knockback record is checked
// as source identity but never dispatched; cost-null is not a free cast action.
internal static class WuchangNextCombatArithmetic
{
    internal const string Contract="NEW-wuchang28-next1910-L1-real-blade-Type0-Series0-neutral100-v1";
    internal const string CanonicalRules="parent28-mobile11041-L1-cost6-once;source1910-L1-cost-null-damage_life-X140;"+
        "source1910-Type2-DamageType0-Series-blank0-WeaponLimit8-UseAR0-TargetType0-ValidObject2;"+
        "NEW-same-accepted28-attack-snapshot-actual-current-HP-same-UID-epoch-creation;"+
        "source-parent28-NextWait11-unit-unproved;NEW-first-impact-then11-actual-accepted-Core-frames-once-ordinal2;"+
        "NEW-resample-source-Type0-real-blade-with-continuous-private-external-and-probability-streams;"+
        "NEW-known-enemy-selection-and-hit100-dodge0-effectiveLevelDiff0-not-original-UseAR0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;NEW-Series0-neutral100-not-parent-Series7;NEW-critical0-destiny0;"+
        "source-factor-X140-M0-PB0-PD100-PX100-not-parent-PB20;accepted-passive-grant-preserved;"+
        "first-lethal-skip;cancel-cold-no-replay;no-knockback-Z1-child168-missile58-area-or-independent1910-cast";
    private static readonly Lazy<SourceDamageLifeParameters> Source=new(()=>
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        var configuration=TumoSourceConfig.ReadOriginalLiteral("wuchang",1910,1,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"wuchang","1910.lua")));
        ValidateSource(configuration);
        var parameters=SourceDamageLifeParameters.Parse(configuration.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"&&r.Value.StartsWith("damage_life,",StringComparison.Ordinal)));
        if(parameters.Maximum!=0)throw new NotSupportedException("wuchang_next_factor_cap_not_admitted");
        return parameters;
    });
    internal static void ValidateSource(TumoSourceConfiguration configuration)=>WuchangRootFactor.ValidateNextConfiguration(configuration);
    internal static WuchangFactorResult Evaluate(int attack,int weapon)
    {
        var parameters=Source.Value;
        if(attack is <0 or >1000000||weapon is <0 or >1000000)throw new NotSupportedException("wuchang_next_known_attack_domain");
        // Pinned15-field X140 vector. PB is0 here, not the parent28's20.
        int raw=TrainingArithmetic.Factor(new(new(0,0,0,0,0),parameters.Coefficients,attack,weapon,1));
        int probability=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,attack,0,1));
        return new(1910,11041,1,raw,probability);
    }
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant=null)=>
        ZhanmoRootCombatArithmetic.ResolveSource(1910,snapshot,hp,probabilitySeed,externalSeed,health,grant);
}
