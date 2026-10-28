using System.Numerics;
using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.Distance;

// TEST ONLY. Does not compute sqrt or interpret any original binary.
static class ReferenceConversions
{
    public static Fp64Bits WidenFinite(Fp32Bits value)
    {
        uint b=value.Bits,m=b&0x7fffff;int e=(int)((b>>23)&255);
        ulong sign=(ulong)(b&0x80000000)<<32;
        if(e==255)throw new ArgumentException("Test widening oracle only covers finite inputs produced by signed-int conversion");
        if(e==0)
        {
            if(m==0)return new(sign);
            int shift=0;while((m&0x800000)==0){m<<=1;shift++;}
            return new(sign|((ulong)(1-127-shift+1023)<<52)|((ulong)(m&0x7fffff)<<29));
        }
        return new(sign|((ulong)(e-127+1023)<<52)|((ulong)m<<29));
    }
    public static int Truncate(Fp64Bits value)
    {
        ulong b=value.Bits,m=b&0xfffffffffffff;int e=(int)((b>>52)&2047);
        if(e==2047)return int.MinValue;
        if(e!=0)m|=0x10000000000000;
        int power=e==0?-1074:e-1075;BigInteger q=m;
        if(power>=0)q<<=power;else q>>=-power;
        if((b>>63)!=0)q=-q;
        return q<int.MinValue||q>int.MaxValue?int.MinValue:(int)q;
    }
}
sealed class PureDistanceConversions:IDistanceConversions
{
 public Fp32Bits Cvtsi2ss(int value)=>ReferenceFp32.FromInt(value);
 public Fp64Bits DuplicateLowAndCvtps2pd(Fp32Bits value)=>ReferenceConversions.WidenFinite(value);
 public int Cvttsd2si(Fp64Bits value)=>ReferenceConversions.Truncate(value);
}
