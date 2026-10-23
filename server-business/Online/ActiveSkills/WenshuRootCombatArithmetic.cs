using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// NEW held-target primary only. The original two root missiles, Next184,
// replacement185, combo admission and fetter remain outside this executor.
internal static class WenshuRootCombatArithmetic
{
    internal const string Contract="NEW-wenshu39-L1-real-glove-Type1-primary-v1";
    internal const string CanonicalRules="source39-mobile11073-L1-damage_life-X70-PB20-PD100-PX100;source-DamageType1-Series7-UseAR1;"+
        "source-default-cost_gas_point2-NEW-reduction0-percent0;real1005-Detail0-WeaponLimit1-NEW-bit-rule-not-native-learning;"+
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-source-hitcap95;"+
        "source-Type1-mode0-actual-glove-magic-actor-and-weapon-sampling;"+
        "NEW-shared-root-probability3877+29573-and-independent-external1664525+1013904223;"+
        "same-closed35-36-38-hit-factor-actor-two-P0-overrides-raw-weapon-critical-schedule;"+
        "source-Type1-ActiveSkillArithmetic-defense-NEW-fixed4-percent3-penetration10-Series7-indices0,0;"+
        "original-L1-Burst8-table27-Next184-wait6-Missile76-wait2-count2-range96-persist2-no-unit-conversion;"+
        "source-FormerSkillID35876-NEW-direct-catalog-selection-not-native-combo;NEW-one-primary-only-not-two-source-missile-hits;source-fetter-Z1-P20-184-185-missile-all-unexecuted-no-extra-draw-or-damage";
    internal static void ValidateSource()
    {
        var row=WenshuSource.Row(39,1);
        if(row.SkillId!=39||row.Level!=1||row.DamageX!=70||row.DamageProbabilityB!=20||row.DamageProbabilityX!=100||
           row.UseAr!=1||row.StateZ!=1||row.StateProbabilityX!=20||row.BurstRaw!=8||row.NextWaitRaw!=6||
           row.MissileWaitRaw!=2||row.MissileCount!=2||row.UseRange!=96||row.PersistRaw!=2||
           row.SubProbability!=0||row.SubFactor!=0||ActiveSkillArithmetic.GasCost(2,0,0,10)!=2||ActiveSkillArithmetic.GasCost(2,0,0,2)!=2||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,70,0,0,0,20,0,100,100"||
           row.StateVector!="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,20")
            throw new InvalidDataException("wenshu_root_exact_source39_L1");
        _=SourceType1PrimaryParameters.Current.Require(39,1);
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)=>
        LuohanRootCombatArithmetic.ResolveWenshu(snapshot,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
}
