using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.CommandConsumer;

// TEST ONLY finite-source-domain oracle: inputs are int32/positive-int32 ratio,
// hence finite normal binary32 or zero. Multiply exactly by pinned100=25*2^2,
// round the integer significand product to24 bits, RN-even. No host FP arithmetic.
static class ReferenceConsumerFp
{
    public static Fp32Bits Multiply100(Fp32Bits value,Fp32Bits factor)
    {
        if(factor.Bits!=0x42c80000)throw new ArgumentException("Only the pinned source constant100 is modeled");
        uint bits=value.Bits,sign=bits&0x80000000;int exponent=(int)((bits>>23)&255);
        uint m=bits&0x7fffff;if(exponent==0&&m==0)return value;
        if(exponent is 0 or 255)throw new ArgumentException("Outside finite-normal source ratio domain");
        ulong product=(m|0x800000u)*25ul;int width=0;for(ulong x=product;x!=0;x>>=1)width++;
        int shift=width-24;ulong q=product>>shift;ulong rem=product&((1ul<<shift)-1),half=1ul<<(shift-1);
        if(rem>half||(rem==half&&(q&1)!=0))q++;
        int e=exponent+2+shift;if(q==0x1000000){q>>=1;e++;}
        if(e<=0||e>=255)throw new ArgumentException("Outside source finite multiplication range");
        return new(sign|((uint)e<<23)|((uint)q-0x800000));
    }
    public static int Ratio(int value,int denominator)
    {
        if(denominator<=0)return 0;
        var d=ReferenceFp32.Divide(ReferenceFp32.FromInt(value),ReferenceFp32.FromInt(denominator));
        return ReferenceFp32.Truncate(Multiply100(d,new(0x42c80000)));
    }
}
sealed class PureConsumerFp:IConsumerFloat32
{
 public Fp32Bits Cvtsi2ss(int v)=>ReferenceFp32.FromInt(v);
 public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>ReferenceFp32.Divide(a,b);
 public Fp32Bits Mulss(Fp32Bits a,Fp32Bits b)=>ReferenceConsumerFp.Multiply100(a,b);
 public int Cvttss2si(Fp32Bits v)=>ReferenceFp32.Truncate(v);
}
