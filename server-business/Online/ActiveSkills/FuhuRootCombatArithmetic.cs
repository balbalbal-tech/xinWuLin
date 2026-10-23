using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Original46 Type1 X70+Z90 is retained; this is a NEW single-primary test.
// Source UseAR0/Series0 and missile4 are not claimed to dispatch as this test does.
internal static class FuhuRootCombatArithmetic
{
    internal const string Contract="NEW-fuhu46-L1-real-staff-Type1-X70Z90-primary-v1";
    internal const string CanonicalRules="source46-mobile11046-L1-damage_life-X70-Z90-PB20-PD100-PX100;source-DamageType1-Series0-UseAR0-WeaponLimit256;"+
        "source-MP8-NEW-reduction0-percent0-no-Gas-cost;real-source-staff1010-0,8,86-durability70-physical13..27-magic22..44;"+
        "NEW-Detail8-mask256-bit-rule-not-native-learning-or-faction-admission;NEW-fresh-third-instance-no-preview-conversion;"+
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-source-hitcap95-despite-source-UseAR0;"+
        "source-player-kind5-project-Type1-mode0-NEW-known-zero-modifiers-no-pet;"+
        "NEW-shared-root-probability3877+29573-independent-external1664525+1013904223;"+
        "hit-factor-actor-sample-two-P0-overrides-raw-weapon-critical;source-factor-trunc-X70-then-flatZ90;"+
        "source-Type1-defense-NEW-fixed4-internal3-penetration10;NEW-Series0-neutral100-no-native-series-dispatch-claim;"+
        "NEW-single-knownEnemy1.2m-despite-original-TargetType2-range600;original-Burst19-wait18-no-unit-conversion;"+
        "no-original-subselector195-Type2-next196-missile4-interrupt-state-or-full-learning";
    internal static void ValidateSource()
    {
        var row=FuhuSource.Row(1);
        if(row.SkillId!=46||row.Level!=1||row.BurstRaw!=19||row.NextWaitRaw!=0||row.MissileWaitRaw!=18||
           row.MissileCount!=1||row.UseAr!=0||row.UseRange!=600||row.SubProbability!=0||row.SubFactor!=0||
           row.DamageX!=70||row.DamageProbabilityB!=20||row.DamageProbabilityX!=100||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,70,0,90,0,20,0,100,100"||row.StateVector!=""||
           MobileFuhuWeaponCatalog.Detail!=8||MobileFuhuWeaponCatalog.Particular!=86)
            throw new InvalidDataException("fuhu_root_exact_source46_L1");
        _=SourceType1PrimaryParameters.Current.Require(46,1);
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)=>
        LuohanRootCombatArithmetic.ResolveFuhu(snapshot,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
}
