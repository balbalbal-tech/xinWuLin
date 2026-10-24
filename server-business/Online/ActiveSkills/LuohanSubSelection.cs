namespace Jianxia2.BusinessHost.ActiveSkills;

// Compatibility adapter: original Luohan domain, trace and explicit QA inputs
// remain unchanged. The shared primitive grants no new execution permission.
internal static class LuohanSubSelection
{
    private static SubSkillModifiers Modifiers(LuohanQaProfile p)=>new(p.SubAttribute9f,p.SubAdd105,p.SubAddE3,p.SubRecordSigned16,p.SubByteBonus);
    internal static (uint Seed,int Draw) Draw(uint packed)=>SubSkillSelection.Draw(packed);
    internal static int Probability(LuohanSourceRow source,LuohanQaProfile p)=>SubSkillSelection.Probability(source.SubProbability,source.SubFactor,Modifiers(p));
    internal static LuohanSubTrace Resolve(LuohanSourceRow source,LuohanQaProfile p,uint packed)
    {
        if(source.SkillId is not(177 or 179))throw new InvalidDataException("luohan_sub_owner");
        var r=SubSkillSelection.Resolve(source.SkillId,source.SkillId==177?178:180,source.SubProbability,source.SubFactor,Modifiers(p),p.Child178Available,packed);
        return new(r.SeedBefore,r.SeedAfter,r.OrderDraw,r.FirstDraw,r.SecondDraw,r.Probability,r.SelectedSkill,r.Order,r.SelectedObjectAvailable);
    }
}
