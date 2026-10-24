namespace Jianxia2.BusinessHost.ActiveSkills;

// Pure retained-source arithmetic, not native initialization, target admission or
// a new skill grant. Provenance: whole-cast/RECOVERED_CONTRACT.md section B;
// its pre-reset native extracts are unavailable. All owner inputs are explicit.
internal readonly record struct SubSkillModifiers(int Attribute9f,int Add105,int AddE3,int RecordSigned16,int ByteBonus);
internal sealed record SubSkillSelectionTrace(uint SeedBefore,uint SeedAfter,int OrderDraw,int FirstDraw,int? SecondDraw,int Probability,int SelectedSkill,string Order,bool SelectedObjectAvailable);
internal static class SubSkillSelection
{
    internal static (uint Seed,int Draw) Draw(uint packed)
    {
        if(packed>0xffffff)throw new InvalidDataException("luohan_byte_rng_domain");
        int a=unchecked((sbyte)(byte)packed),b=(int)((packed>>8)&255),c=(int)((packed>>16)&255);
        int raw=unchecked(((a*b+50)*c+b)&255),nextC=c==255?1:c+1;
        return ((packed&0xffff)|((uint)nextC<<16),raw%100);
    }
    internal static int Probability(int sourceProbability,int sourceFactor,SubSkillModifiers p)=>Math.Clamp(checked(sourceProbability+
        p.Attribute9f*sourceFactor/100+p.Add105+p.AddE3+p.RecordSigned16+p.ByteBonus),0,100);
    // Exactly one optional Sub1 and an absent Sub2. The absent P2=0 still draws.
    // Availability is an explicit observation, never a target-check result.
    internal static SubSkillSelectionTrace Resolve(int stageSkill,int childSkill,int sourceProbability,int sourceFactor,
        SubSkillModifiers modifiers,bool childAvailable,uint packed)
    {
        if(stageSkill<=0||childSkill<=0||stageSkill==childSkill)throw new InvalidDataException("sub_selection_skill_domain");
        int probability=Probability(sourceProbability,sourceFactor,modifiers);
        var order=Draw(packed);var first=Draw(order.Seed);int? second=null;uint last=first.Seed;
        bool sub1;
        if(order.Draw<50)
        {
            sub1=first.Draw<probability;
            if(!sub1){var next=Draw(first.Seed);second=next.Draw;last=next.Seed;}
        }
        else
        {
            var next=Draw(first.Seed);second=next.Draw;last=next.Seed;sub1=next.Draw<probability;
        }
        return new(packed,last,order.Draw,first.Draw,second,probability,sub1&&childAvailable?childSkill:stageSkill,
            order.Draw<50?"sub1-sub2":"sub2-sub1",!sub1||childAvailable);
    }
}
