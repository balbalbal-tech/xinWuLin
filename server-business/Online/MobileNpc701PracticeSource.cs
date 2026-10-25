using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost;

internal sealed record MobileNpc701PracticeTrace(
    int SkillId,int SkillLevel,int HpBefore,uint SeedBefore,uint NextSeed,
    int HitRate,int HitDraw,int? FactorProbability,int? FactorDraw,
    ActiveDamageTrace? Damage,int RawDamage,string Outcome);

// Original 701/L2 coefficient; deliberately NEW finite practice attributes and
// draw schedule. The caller owns identity, durable publication and the HP>=1 cap.
internal static class MobileNpc701PracticeSource
{
    internal const int SkillId=701,SkillLevel=2,Attack=8;
    internal const double RangeMetres=3;
    internal const string DamageVector="damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100";
    internal const string SourcePins="gs@5988037fa7f800370581c30c23d3b12a37655a9c;skills=6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5;lua=d1268abb96fafe4421ee35e99638f91aef20c71d8dc86b0960b84532a32b4f5f;functions=1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818;npcs=914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
    internal const string Profile="NEW-npc701-practice-v1;skill=701;level=2;attack=8;hit=100;dodge=0;hitA=10;hitB=10;hitMin=5;hitMax=95;damageX=100;probability=0,0,0,100,100;fixedDefense=0;percentDefense=0;penetration=0;levelDifference=0;series=0,0;critical=0,0,0,0,0,0;destiny=0,0;group=0;callerPercent=0;callerFlat=0;draws=hit,if-hit:factor,if-factor:critical;no-state-draw;host-cap=hp-minus-one;rangeMetres=3;trigger=first-positive-impact-next-accepted-frame";
    internal static string SourceSha256=>Digest(SourcePins);
    internal static string ProfileSha256=>Digest(Profile);
    private static string Digest(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    internal static MobileNpc701PracticeTrace Resolve(int actualPlayerHp,uint seed)
    {
        if(actualPlayerHp is <1 or >100)throw new InvalidDataException("mobile_npc701_player_hp_domain");
        var parameters=MobileNpc701OriginalParameters.Current;
        uint before=seed;
        int rate=TrainingArithmetic.HitRate(new(100,0,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(seed,rate);
        if(!hit.Passed)return new(SkillId,SkillLevel,actualPlayerHp,before,hit.NextSeed,rate,hit.Draw,null,null,null,0,"miss");
        int probability=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,Attack,0,SkillLevel));
        var factor=TrainingArithmetic.DrawProbability(hit.NextSeed,probability);
        if(!factor.Passed)return new(SkillId,SkillLevel,actualPlayerHp,before,factor.NextSeed,rate,hit.Draw,probability,factor.Draw,null,0,"factor_miss");
        var damage=ActiveSkillArithmetic.ResolveFactor(Attack,actualPlayerHp,factor.NextSeed,parameters.Coefficients.X,0,0,0);
        return new(SkillId,SkillLevel,actualPlayerHp,before,damage.NextSeed,rate,hit.Draw,probability,factor.Draw,damage,damage.Damage,"hit");
    }
}
