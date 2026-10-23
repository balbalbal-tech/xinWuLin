using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// A single NEW primary on the held target. The source's two root missiles,
// Next182, replacement183 and fetter are intentionally not dispatched here.
internal static class WeituoRootCombatArithmetic
{
    internal const string Contract="NEW-weituo38-L1-real-glove-Type1-primary-v1";
    internal const string CanonicalRules="source38-mobile11072-L1-damage_life-X80-PB20-PD100-PX100;source-DamageType1-Series7-UseAR1;"+
        "source-default-cost_gas_point2-NEW-reduction0-percent0;real1005-Detail0-WeaponLimit1-NEW-bit-rule-not-native-learning;"+
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-source-hitcap95;"+
        "source-Type1-mode0-actual-glove-magic-actor-and-weapon-sampling;"+
        "NEW-shared-root-probability3877+29573-and-independent-external1664525+1013904223;"+
        "same-closed35-36-hit-factor-actor-two-P0-overrides-raw-weapon-critical-schedule;"+
        "source-Type1-ActiveSkillArithmetic-defense-NEW-fixed4-percent3-penetration10-Series7-indices0,0;"+
        "original-L1-Burst13-Next182-wait10-Missile46-wait3-count2-range96-persist1-no-unit-conversion;"+
        "source-FormerSkillID35876-NEW-direct-catalog-selection-not-native-combo;NEW-one-primary-only-not-two-source-missile-hits;source-fetter-Z1-P10-182-183-missile-all-unexecuted-no-extra-draw-or-damage";
    internal static void ValidateSource()
    {
        var row=WeituoSource.Row(38,1);
        if(row.SkillId!=38||row.Level!=1||row.DamageX!=80||row.DamageProbabilityB!=20||row.DamageProbabilityX!=100||
           row.UseAr!=1||row.StateZ!=1||row.StateProbabilityX!=10||row.BurstRaw!=13||row.NextWaitRaw!=10||
           row.MissileWaitRaw!=3||row.MissileCount!=2||row.UseRange!=96||row.PersistRaw!=1||
           row.SubProbability!=0||row.SubFactor!=0||WeituoSource.GasCost(10)!=2||WeituoSource.GasCost(2)!=2||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,80,0,0,0,20,0,100,100"||
           row.StateVector!="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,10")
            throw new InvalidDataException("weituo_root_exact_source38_L1");
        _=SourceType1PrimaryParameters.Current.Require(38,1);
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)=>
        LuohanRootCombatArithmetic.ResolveWeituo(snapshot,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
}
