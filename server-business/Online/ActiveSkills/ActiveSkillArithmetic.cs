using Jianxia2.BusinessHost.Training;
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Separate from ResolveSettlement: that API deliberately only admits Type0/X100.
// This API is the explicit NEW GS35 L1 primary-stage finite QA domain, not a
// reconstruction of native dispatch, special-state admission or random schedule.
internal readonly record struct Type1Defense(int Fixed,int Percent,int Total,int Applied,long Residual);
internal sealed record ActiveDamageTrace(int Attack,int Factor,int PreDefense,Type1Defense Defense,
    int SeriesFactor,long AfterSeries,int CriticalChance,int CriticalDraw,int CriticalBonus,
    long AfterCritical,int Destiny,long AfterDestiny,int Damage,int HpBefore,int HpAfter,uint NextSeed)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SampledWeapon {get;init;}
}
internal static class ActiveSkillArithmetic
{
    internal static int GasCost(int resolvedPoint,int reduction,int percent,int current)
    {
        if(current<0)throw new ArgumentOutOfRangeException(nameof(current));
        checked{return Math.Max(resolvedPoint-reduction,0)+percent*current/100;}
    }
    internal static Type1Defense Defense(int factor,int fixedSlot1a,int percentSlot9d,int penetrationSlotD1)
    {
        if(factor<1)throw new ArgumentOutOfRangeException(nameof(factor));
        checked
        {
            // Non-both0x200 means level and inner-extra penetration are0.
            // Keep source signed32 products, truncation order and overflow domain.
            int fixedPart=fixedSlot1a*(100-penetrationSlotD1)/100;
            int percentPart=percentSlot9d*factor*100/10000;
            int total=fixedPart+percentPart,applied=Math.Clamp(total,0,factor);
            return new(fixedPart,percentPart,total,applied,factor-applied);
        }
    }
    internal static ActiveDamageTrace ResolvePrimary(int attack,int hp,uint seed,
        int fixedSlot1a=20,int percentSlot9d=30,int penetrationSlotD1=10,
        int groupPercent=0,int callerPercent=0,int callerFlat=0)
    {
        return ResolveFactor(attack,hp,seed,95,fixedSlot1a,percentSlot9d,penetrationSlotD1,groupPercent,callerPercent,callerFlat);
    }
    internal static ActiveDamageTrace ResolveFactor(int attack,int hp,uint seed,int sourceX,
        int fixedSlot1a=20,int percentSlot9d=30,int penetrationSlotD1=10,
        int groupPercent=0,int callerPercent=0,int callerFlat=0,int sourceZ=0,int? sampledWeapon=null)
    {
        if(hp<1||callerPercent is <0 or >100||callerFlat<0)throw new ArgumentOutOfRangeException(nameof(hp));
        checked
        {
            int factor=TrainingArithmetic.Factor(new(new(0,0,0,0,0),new(0,0,0,0,0,0,sourceX,0,sourceZ),attack,sampledWeapon??0,1));
            factor=TrainingArithmetic.ApplyIdentityCap(factor,0);
            int preDefense=Math.Max(factor*(100+groupPercent-callerPercent)/100-callerFlat,1);
            var defense=Defense(preDefense,fixedSlot1a,percentSlot9d,penetrationSlotD1);
            // Explicit QA profile has Series7 with attacker0 and target0. No
            // Series6 overrides/mixed damage/reflect/share/shield/HP protection.
            int series=TrainingArithmetic.SeriesFactor(0,0);
            long afterSeries=defense.Residual*series/100;
            var criticalAttributes=new CriticalAttributes(0,0,0,0,0,0);
            int chance=TrainingArithmetic.CriticalChance(criticalAttributes);
            var critical=TrainingArithmetic.DrawProbability(seed,chance);
            int bonus=critical.Passed?TrainingArithmetic.CriticalDamageBonus(criticalAttributes):0;
            long afterCritical=critical.Passed?afterSeries*(100+bonus)/100:afterSeries;
            int destiny=TrainingArithmetic.DestinyPerThousand(new(0,0));
            long afterDestiny=afterCritical*destiny/1000;
            int damage=(int)Math.Min(Math.Max(afterDestiny,1),hp);
            return new(attack,factor,preDefense,defense,series,afterSeries,chance,critical.Draw,bonus,
                afterCritical,destiny,afterDestiny,damage,hp,hp-damage,critical.NextSeed){SampledWeapon=sampledWeapon};
        }
    }
}
