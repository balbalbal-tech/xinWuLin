namespace Jianxia2.BusinessHost.ActiveSkills;

// The dispatcher/byte-RNG contract was retained by its source reviewer after the
// reset. Source21 file hashes are reverified; native extract restoration is tracked
// separately in docs/active-skill/whole-cast. This is NOT a new native analysis.
// Packed QA state explicitly supplies a=signed8(low byte), b=u8(next), c=u8(next).
// No original byte/modifier initialization is inferred.
internal static class PinnedLuohanSubSelection
{
    internal static (uint Seed,int Draw) Draw(uint packed)
    {
        if(packed>0xffffff)throw new InvalidDataException("luohan_byte_rng_domain");
        int a=unchecked((sbyte)(byte)packed),b=(int)((packed>>8)&255),c=(int)((packed>>16)&255);
        int raw=unchecked(((a*b+50)*c+b)&255),nextC=c==255?1:c+1;
        return ((packed&0xffff)|((uint)nextC<<16),raw%100);
    }
    internal static int Probability(LuohanSourceRow source,LuohanQaProfile p)=>Math.Clamp(checked(source.SubProbability+
        p.SubAttribute9f*source.SubFactor/100+p.SubAdd105+p.SubAddE3+p.SubRecordSigned16+p.SubByteBonus),0,100);
    internal static LuohanSubTrace Resolve(LuohanSourceRow source,LuohanQaProfile p,uint packed)
    {
        if(source.SkillId is not(177 or 179))throw new InvalidDataException("luohan_sub_owner");
        int probability=Probability(source,p);var order=Draw(packed);var first=Draw(order.Seed);int? second=null;uint last=first.Seed;
        bool sub1;
        if(order.Draw<50)
        {
            sub1=first.Draw<probability;
            if(!sub1){var next=Draw(first.Seed);second=next.Draw;last=next.Seed;} // P2=0 still consumes.
        }
        else
        {
            // The first draw is P2=0; its failure always reaches P1.
            var next=Draw(first.Seed);second=next.Draw;last=next.Seed;sub1=next.Draw<probability;
        }
        return new(packed,last,order.Draw,first.Draw,second,probability,sub1&&p.Child178Available?(source.SkillId==177?178:180):source.SkillId,
            order.Draw<50?"sub1-sub2":"sub2-sub1",!sub1||p.Child178Available);
    }
}
