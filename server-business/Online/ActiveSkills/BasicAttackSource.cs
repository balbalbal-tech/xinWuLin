using GsFoundation.EquipmentAttackSource;
using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record BasicAttackSourceRow(int SkillId,int Level,int DamageType,int DamageX,
    int UseRange,int BurstRaw,int MissilePrototype,int MissileWaitRaw,int MissileCount,string DamageVector);

// These are explicit caller-owned inputs, never inferred original level-one stats.
// Weapon is a separate factor input. This first root1 adapter admits only a known empty weapon slot.
internal sealed record BasicAttackKnownInputs(bool Known,AttackPair PhysicalAttack,int Weapon,
    int Hit,int Dodge,int ExternalFixedDefense,int ExternalPercentDefense,int PenetrationPercent,
    int AttackerSeries,int TargetSeries);
internal sealed record BasicAttackSample(int Attack,int Weapon,int ExternalDraws,uint SeedAfter,
    int? MaximumOverrideDraw,int? MidpointOverrideDraw);
internal sealed record BasicAttackImpact(uint SeedBefore,uint SeedAfter,int HitRate,int HitDraw,
    BasicAttackSample? Sample,int? FactorDraw,SettlementResult? Damage,string Outcome);

internal static class BasicAttackSource
{
    internal const int RootSkill=1,DisplaySkill=11001;
    internal const string RootScript=@"\script\skill\普通攻击\普通攻击.lua";
    internal const string FiniteContract="NEW-known-Type0-unarmed-no-special-state-zero-overrides-v1";
    internal static BasicAttackSourceRow Row(int skill,int level)
    {
        if(skill!=RootSkill||level!=1)throw new NotSupportedException("basic_source_outside_1_L1");
        return new(1,1,0,100,96,17,74,6,1,
            "damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100");
    }

    // 5c372a: actor sample, then b6/db/d8 override branch, then raw weapon.
    // Explicit unarmed input has no raw weapon sample. Equal endpoints consume no libc draw.
    // Zero db/d8 still each consume P0 LCG; b6 is explicitly zero in this finite contract.
    internal static BasicAttackSample SampleUnarmed(AttackPair physical,int knownWeapon,
        uint seed,Func<int> externalRand)
    {
        if(knownWeapon!=0)throw new NotSupportedException("basic_requires_known_empty_weapon");
        RequireAttack(physical);
        var sample=EquipmentAttackSource.SampleAttackAndWeapon(physical,default,0,0,
            ResolvedAttackOverride.None,new(true,0,false,0,0,0,0,0),externalRand);
        if(checked(physical.Minimum+physical.Maximum)<=0)
            return new(sample.Attack,sample.Weapon,sample.ExternalRandDraws,seed,null,null);
        var maximum=TrainingArithmetic.DrawProbability(seed,0);
        var midpoint=TrainingArithmetic.DrawProbability(maximum.NextSeed,0);
        return new(sample.Attack,sample.Weapon,sample.ExternalRandDraws,midpoint.NextSeed,
            maximum.Draw,midpoint.Draw);
    }

    // Finite ordinary hit -> sample/override -> factor -> Type0 settlement only.
    // Original miss-feedback callbacks/global interleaving are outside this pure result;
    // no native RNG seed ownership, actor-state discovery, collision or HP write is claimed.
    internal static BasicAttackImpact Resolve(int skill,int level,string contract,
        BasicAttackKnownInputs input,int currentHp,uint probabilitySeed,Func<int> externalRand)
    {
        _=Row(skill,level);ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(externalRand);
        if(contract!=FiniteContract||!input.Known)throw new NotSupportedException("basic_known_finite_contract_required");
        RequireAttack(input.PhysicalAttack);
        if(input.Weapon!=0)throw new NotSupportedException("basic_requires_known_empty_weapon");
        if(currentHp<1||input.Hit is <0 or >1000000||input.Dodge is <0 or >1000000||
            input.ExternalFixedDefense is <0 or >1000000||input.ExternalPercentDefense is <0 or >100||
            input.PenetrationPercent is <0 or >100||input.AttackerSeries is <0 or >6||input.TargetSeries is <0 or >6)
            throw new NotSupportedException("basic_input_outside_NEW_finite_domain");
        int rate=TrainingArithmetic.HitRate(new(input.Hit,input.Dodge,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,rate);
        if(!hit.Passed)return new(probabilitySeed,hit.NextSeed,rate,hit.Draw,null,null,null,"miss");
        var sample=SampleUnarmed(input.PhysicalAttack,input.Weapon,hit.NextSeed,externalRand);
        // Actual Lua omits probability coefficients: defaults P_D=P_X=100, others0.
        var factor=TrainingArithmetic.DrawProbability(sample.SeedAfter,100);
        var damage=TrainingArithmetic.ResolveSettlement(new(TrainingArithmeticContract.NewWantedOrdinaryV1,
            sample.Attack,input.ExternalFixedDefense,input.ExternalPercentDefense,input.PenetrationPercent,
            input.AttackerSeries,input.TargetSeries,new(0,0,0,0,0,0),new(0,0),currentHp,0,0,0),factor.NextSeed);
        return new(probabilitySeed,damage.NextSeed,rate,hit.Draw,sample,factor.Draw,damage,"hit");
    }
    private static void RequireAttack(AttackPair pair)
    {
        if(pair.Minimum<0||pair.Maximum<pair.Minimum||pair.Maximum>1000000)
            throw new NotSupportedException("basic_attack_pair_outside_NEW_finite_domain");
    }
}
