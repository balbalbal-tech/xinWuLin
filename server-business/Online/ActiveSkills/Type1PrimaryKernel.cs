using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Shared pure SIX-family primary kernel. Admission, stat provenance, cost, HP owner,
// state effects and lifecycle remain the caller's explicitly versioned contract.
[System.Text.Json.Serialization.JsonUnmappedMemberHandling(System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)]
internal sealed record Type1PrimaryKernelTrace(string Outcome,int? RawFactor,int FactorProbability,int HitRate,
    uint ProbabilitySeedBefore,uint ProbabilitySeedAfter,int ProbabilityDrawCount,ProbabilityDraw Hit,
    ProbabilityDraw? Factor,BladeRootCombatSettlement? Settlement,uint ExternalSeedBefore,uint ExternalSeedAfter,
    int ExternalDrawCount,int? ActorDraw,int? WeaponDraw,ProbabilityDraw? MaximumOverride,
    ProbabilityDraw? MidpointOverride,int? SampledAttack,int? SampledWeapon,ActiveDamageTrace? Damage,
    ProbabilityDraw? AmplifierDraw,int AmplifierPercent);
internal static class Type1PrimaryKernel
{
    internal static Type1PrimaryKernelTrace Resolve(Type1PrimaryExecutionPlan plan,ProjectedPlayerAttack projected,
        ExplicitZeroAttackDomain domain,int hp,uint probabilitySeed,uint externalSeed,HitInput hitInput,
        int fixedDefense,int internalDefensePercent,int externalDefensePercent,int penetration)
    {
        ArgumentNullException.ThrowIfNull(plan);ArgumentNullException.ThrowIfNull(projected);
        ArgumentNullException.ThrowIfNull(domain);plan.ValidateSource();
        int rate=TrainingArithmetic.HitRate(hitInput);
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,rate);
        uint probability=hit.NextSeed,external=externalSeed;int draws=1,externalDraws=0;
        int? actorDraw=null,weaponDraw=null,attack=null,weapon=null,raw=null;
        ProbabilityDraw? factor=null,maximum=null,midpoint=null;ActiveDamageTrace? type1=null;BladeRootCombatSettlement? settlement=null;
        var parameters=SourceType1PrimaryParameters.Current.Require(plan.SourceId,1);
        int factorProbability=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));
        ProbabilityDraw? amplifier=null;int groupPercent=0;
        if(!hit.Passed)return Trace("miss");
        if(plan.Defense==Type1PrimaryExecutionPlan.DefenseKind.ExistingDaxumiWitness)
        {
            // Original ID4 precedes ID10; this is a separate probability draw.
            var companion=SourceType1PrimaryParameters.Current.RequireDefenseCompanion(plan.SourceId,1);
            int companionProbability=TrainingArithmetic.Probability(new(companion.PA,companion.PB,companion.PC,companion.PD,companion.PX,0,0,1));
            amplifier=TrainingArithmetic.DrawProbability(probability,companionProbability);probability=amplifier.Value.NextSeed;draws++;
            if(amplifier.Value.Passed)groupPercent=DaxumiSource.AddEnemyDefensePercent(0,companion.Z,externalDefensePercent,internalDefensePercent);
        }
        factor=TrainingArithmetic.DrawProbability(probability,factorProbability);probability=factor.Value.NextSeed;draws++;
        if(!factor.Value.Passed)return Trace("factor_miss");
        int Rand()
        {
            external=unchecked(external*1664525u+1013904223u);int value=(int)(external>>1);externalDraws++;
            if(externalDraws==1&&projected.Magic.Minimum!=projected.Magic.Maximum)actorDraw=value;else weaponDraw=value;return value;
        }
        uint Lcg(uint limit)
        {
            if(limit!=100)throw new NotSupportedException("luohan_override_limit");
            var next=TrainingArithmetic.DrawProbability(probability,0);probability=next.NextSeed;draws++;
            if(maximum is null)maximum=next;else if(midpoint is null)midpoint=next;else throw new InvalidDataException("luohan_override_count");
            return (uint)next.Draw;
        }
        var sample=SourceAttack.Sample(projected,domain,1,0,Rand,Lcg);
        if(sample.ProbabilityLcgDraws!=2||sample.Values.ExternalRandDraws!=externalDraws)throw new InvalidDataException("luohan_sample_count");
        attack=sample.Values.Attack;weapon=sample.Values.Weapon;
        uint criticalSeed=probability;
        type1=ActiveSkillArithmetic.ResolveFactor(attack.Value,hp,criticalSeed,parameters.Coefficients.X,fixedDefense,internalDefensePercent,penetration,groupPercent:groupPercent,sourceZ:parameters.Coefficients.Z,sampledWeapon:weapon);
        var critical=TrainingArithmetic.DrawProbability(criticalSeed,type1.CriticalChance);
        if(type1.NextSeed!=critical.NextSeed||type1.CriticalDraw!=critical.Draw||type1.SeriesFactor!=100)
            throw new InvalidDataException("luohan_type1_critical_series");
        probability=type1.NextSeed;draws++;raw=type1.Factor;
        settlement=new(type1.PreDefense,type1.Defense.Fixed,type1.Defense.Percent,type1.Defense.Applied,checked((int)type1.Defense.Residual),
            type1.SeriesFactor,type1.CriticalChance,critical,type1.CriticalBonus,type1.Destiny,type1.Damage,type1.HpBefore,type1.HpAfter);
        return Trace("hit");
        Type1PrimaryKernelTrace Trace(string outcome)=>new(outcome,raw,factorProbability,rate,
            probabilitySeed,probability,draws,hit,factor,settlement,externalSeed,external,externalDraws,
            actorDraw,weaponDraw,maximum,midpoint,attack,weapon,type1,amplifier,groupPercent);
    }
}
