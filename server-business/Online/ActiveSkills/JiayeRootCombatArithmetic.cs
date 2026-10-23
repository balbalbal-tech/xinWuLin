using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Closed GS36 L1 primary. Shares the already-tested Type1 projection, random
// schedule and settlement; neither the original Next field nor fetter is run.
internal static class JiayeRootCombatArithmetic
{
    internal const string Contract="NEW-jiaye36-L1-real-glove-Type1-primary-v1";
    internal const string CanonicalRules="source36-mobile11070-L1-damage_life-X75-PB20-PD100-PX100;source-DamageType1-Series7-UseAR1;"+
        "source-default-cost_gas_point1-L1-cost-array-empty;NEW-real1005-Detail0-WeaponLimit1-bit-rule-not-native-learning;"+
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-source-hitcap95;"+
        "source-Type1-mode0-actual-glove-magic-actor-and-weapon-sampling;"+
        "NEW-shared-root-probability3877+29573-and-independent-external1664525+1013904223;"+
        "same-closed35-hit-factor-actor-two-P0-overrides-raw-weapon-critical-schedule;"+
        "source-Type1-ActiveSkillArithmetic-defense-NEW-fixed4-percent3-penetration10-Series7-indices0,0;"+
        "original-L1-Burst8-Next179-wait6-Missile75-wait3-count1-range160-persist2-no-unit-conversion;"+
        "source-fetter-Z1-P25-179-180-missile-all-unexecuted-no-extra-draw-or-damage";

    private static readonly Lazy<SourceDamageLifeParameters> SourceParameters=new(ReadSourceParameters);
    internal static SourceDamageLifeParameters Parameters=>SourceParameters.Value;
    internal static void ValidateSource(){_=Parameters;}
    private static SourceDamageLifeParameters ReadSourceParameters()
    {
        var row=JiayeSource.Row(36,1);
        if(row.SkillId!=36||row.Level!=1||row.DamageX!=75||row.DamageProbabilityB!=20||row.DamageProbabilityX!=100||
           row.UseAr!=1||row.StateZ!=1||row.StateProbabilityX!=25||row.BurstRaw!=8||row.NextWaitRaw!=6||
           row.MissileWaitRaw!=3||row.MissileCount!=1||row.UseRange!=160||row.PersistRaw!=2||
           row.SubProbability!=0||row.SubFactor!=0||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,75,0,0,0,20,0,100,100"||
           row.StateVector!="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25")
            throw new InvalidDataException("jiaye_root_exact_source36_L1");
        var records=RuntimeSkillCostSource.ReadConfiguredLevel(36,1);
        var damage=records.Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
        if(damage.Length!=1||damage[0].Index!=1||damage[0].Value!=row.DamageVector)
            throw new InvalidDataException("jiaye_root_lua_damage_identity");
        var parameters=SourceDamageLifeParameters.Parse(new(damage[0].Category,damage[0].Index,damage[0].Value));
        if(parameters.Maximum!=0)throw new NotSupportedException("jiaye_root_factor_cap_not_admitted");
        return parameters;
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)=>
        LuohanRootCombatArithmetic.ResolveJiaye(snapshot,hp,probabilitySeed,externalSeed,health,grant);
}
