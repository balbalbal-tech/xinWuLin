using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Generic descriptor executor for explicitly admitted finite NPC Type1 factors.
// Descriptor admission is deliberately closed. It grants no arbitrary skill ID.
internal sealed record FiniteNpcSubSkillDescriptor(int Skill,int Display,int Coefficient,int Probability,bool UseAr,string SourceHash);
internal static class FiniteNpcSubSkillArithmetic
{
    internal const string Contract="NEW-finite-NPC-Type1-selected-child-no-AR-v1";
    internal static readonly FiniteNpcSubSkillDescriptor JingangChild=new(2380,11065,350,100,false,JingangSource.ChildSha256);
    internal static BladeRootCombatTrace Resolve(FiniteNpcSubSkillDescriptor d,JingangRootSnapshot snapshot,bool targetIsNpc,int hp,uint seed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        if(!targetIsNpc)throw new NotSupportedException("finite_sub_skill_NPC_only");
        if(d!=JingangChild)throw new InvalidDataException("finite_sub_skill_descriptor_not_admitted");
        JingangSource.ValidateSource();JingangRootCombatArithmetic.ValidateSnapshotShape(snapshot);
        if(!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health)||hp<1||hp>health.MaxHp)
            throw new InvalidDataException("finite_sub_skill_NPC_health_domain");
        var a=snapshot.Glove.Attributes;
        int raw=TrainingArithmetic.Factor(new(new(a.Strength18,a.Vitalty21,a.Dexterity19,a.Energy20,a.Observe22),
            new(d.Coefficient,d.Coefficient,d.Coefficient,d.Coefficient,d.Coefficient,0,0,0,0),0,0,1));
        // UseAR0: explicit bypass witness, no hit RNG draw. HitDraw is the legacy
        // trace's required container, with same seed / -1 sentinel, NOT sampled0.
        var bypass=new ProbabilityDraw(seed,-1,true);
        var factor=TrainingArithmetic.DrawProbability(seed,d.Probability);
        uint next=factor.NextSeed;int draws=1;BladeRootCombatSettlement? settle=null;
        if(factor.Passed)
        {
            var defense=ActiveSkillArithmetic.Defense(Math.Max(raw,1),4,3,10);
            var criticalValues=new CriticalAttributes(0,0,0,0,0,0);
            int chance=TrainingArithmetic.CriticalChance(criticalValues);
            var critical=TrainingArithmetic.DrawProbability(next,chance);next=critical.NextSeed;draws++;
            int bonus=critical.Passed?TrainingArithmetic.CriticalDamageBonus(criticalValues):0;
            long afterCritical=critical.Passed?checked(defense.Residual*(100+bonus))/100:defense.Residual;
            int destiny=TrainingArithmetic.DestinyPerThousand(new(0,0));
            int damage=(int)Math.Min(Math.Max(checked(afterCritical*destiny)/1000,1),hp);
            settle=new(Math.Max(raw,1),defense.Fixed,defense.Percent,defense.Applied,(int)defense.Residual,100,chance,critical,bonus,destiny,damage,hp,hp-damage);
        }
        return new(Contract,d.Skill,d.Display,1,1,0,a,raw,d.Probability,100,seed,next,draws,bypass,factor,settle,
            hp,settle?.HpAfter??hp,settle?.Damage??0,settle is null?"factor_miss":"hit"){DachengPassive=grant};
    }
}
