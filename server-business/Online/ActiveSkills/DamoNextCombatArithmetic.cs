using Jianxia2.Shared;
using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

// One bounded NEW continuation of an accepted31. Source172's five BASE and
// vertigo record are validated, but only the exact damage_life vector executes.
internal static class DamoNextCombatArithmetic
{
    internal const string Contract="NEW-damo31-next172-L1-real-blade-Type0-Series7-indices0-v1";
    internal const string CanonicalRules="parent31-mobile11038-L1-cost14-once;source172-L1-cost-null-damage_life-X140;"+
        "source172-Type1-DamageType0-Series7-WeaponLimit40-UseAR1-TargetType2-ValidObject456;"+
        "NEW-same-accepted31-attack-snapshot-actual-current-HP-same-UID-epoch-creation;"+
        "NEW-first-impact-then18-actual-accepted-Core-frames-once-ordinal2;"+
        "NEW-resample-source-Type0-real-blade-with-continuous-private-external-and-probability-streams;"+
        "NEW-hit100-dodge0-effectiveLevelDiff0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;source-Series7-table-NEW-indices0,0;NEW-critical0-destiny0;"+
        "source-factor-X140-M0-PB20-PD100-PX100;first-lethal-skip;cancel-cold-no-replay;"+
        "no-vertigo15-child173-child174-missile59-area-or-independent172-cast";
    private static readonly Lazy<SourceDamageLifeParameters> Source=new(()=>
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        var configuration=TumoSourceConfig.ReadOriginalLiteral("damo",172,1,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"damo","172.lua")));
        ValidateSource(configuration);
        var parameters=SourceDamageLifeParameters.Parse(configuration.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"&&r.Value.StartsWith("damage_life,",StringComparison.Ordinal)));
        if(parameters.Maximum!=0)throw new NotSupportedException("damo_next_factor_cap_not_admitted");
        return parameters;
    });
    internal static void ValidateSource(TumoSourceConfiguration configuration)=>DamoRootFactor.ValidateNextConfiguration(configuration);
    internal static DamoFactorResult Evaluate(int attack,int weapon)
    {
        var parameters=Source.Value;
        if(attack is <0 or >1000000||weapon is <0 or >1000000)throw new NotSupportedException("damo_next_known_attack_domain");
        // Exact pinned15-field source vector, not a constant140 damage result.
        int raw=TrainingArithmetic.Factor(new(new(0,0,0,0,0),parameters.Coefficients,attack,weapon,1));
        int probability=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,attack,0,1));
        return new(172,11038,1,raw,probability);
    }
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health)=>
        ZhanmoRootCombatArithmetic.ResolveSource(172,snapshot,hp,probabilitySeed,externalSeed,health);
}
