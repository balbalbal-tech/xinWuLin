using System.Numerics;
using GsAiStaticRecovery.Approach;

// TEST ONLY: exact rational RN-even value projection, not a GS instruction/binary
// interpreter. No host float/double arithmetic. Flags/traps/NaN payloads are NOT
// modeled; NaNs are a single value class here and only that class is compared.
static class ReferenceFp32
{
    static readonly Fp32Bits NaN=new(0x7fc00000);
    public static bool IsNaN(Fp32Bits x)=>(x.Bits&0x7f800000)==0x7f800000&&(x.Bits&0x7fffff)!=0;
    static bool Inf(Fp32Bits x)=>(x.Bits&0x7fffffff)==0x7f800000;
    static bool Zero(Fp32Bits x)=>(x.Bits&0x7fffffff)==0;
    static uint Sign(Fp32Bits x)=>x.Bits&0x80000000;
    static (BigInteger N,BigInteger D) Rational(Fp32Bits x)
    {
        int exponent=(int)((x.Bits>>23)&255);uint significand=x.Bits&0x7fffff;
        if(exponent!=0)significand|=0x800000;
        int power=exponent==0?-149:exponent-150;
        BigInteger n=significand,d=1;if(power>=0)n<<=power;else d<<=-power;
        if(Sign(x)!=0)n=-n;return(n,d);
    }
    static Fp32Bits Round(BigInteger n,BigInteger d,uint zeroSign=0)
    {
        if(n.IsZero)return new(zeroSign);
        uint sign=n.Sign<0?0x80000000u:0;n=BigInteger.Abs(n);
        int exponent=checked((int)n.GetBitLength()-(int)d.GetBitLength());
        if(exponent>=0?n<(d<<exponent):(n<<-exponent)<d)exponent--;
        if(exponent>127)return new(sign|0x7f800000);
        int scale=exponent>=-126?23-exponent:149;
        BigInteger numerator=n,denominator=d;if(scale>=0)numerator<<=scale;else denominator<<=-scale;
        BigInteger q=BigInteger.DivRem(numerator,denominator,out BigInteger rem);
        int half=(rem<<1).CompareTo(denominator);if(half>0||(half==0&&!q.IsEven))q++;
        if(exponent<-126)return new(sign|checked((uint)q));
        if(q==0x1000000){q>>=1;exponent++;if(exponent>127)return new(sign|0x7f800000);}
        return new(sign|((uint)(exponent+127)<<23)|(checked((uint)q)-0x800000));
    }
    public static Fp32Bits FromInt(int value)=>Round(value,1);
    public static Fp32Bits Divide(Fp32Bits a,Fp32Bits b)
    {
        if(IsNaN(a)||IsNaN(b)||(Inf(a)&&Inf(b))||(Zero(a)&&Zero(b)))return NaN;
        uint sign=Sign(a)^Sign(b);
        if(Inf(a)||Zero(b))return new(sign|0x7f800000);
        if(Inf(b)||Zero(a))return new(sign);
        var x=Rational(a);var y=Rational(b);BigInteger n=x.N*y.D,d=x.D*y.N;
        if(d.Sign<0){d=-d;n=-n;}return Round(n,d,sign);
    }
    public static Fp32Bits Add(Fp32Bits a,Fp32Bits b)
    {
        if(IsNaN(a)||IsNaN(b))return NaN;
        if(Inf(a)&&Inf(b)&&Sign(a)!=Sign(b))return NaN;
        if(Inf(a))return a;if(Inf(b))return b;
        var x=Rational(a);var y=Rational(b);
        return Round(x.N*y.D+y.N*x.D,x.D*y.D,Zero(a)&&Zero(b)?Sign(a)&Sign(b):0);
    }
    public static bool Above(Fp32Bits a,Fp32Bits b)
    {
        if(IsNaN(a)||IsNaN(b))return false;
        if(Inf(a))return Sign(a)==0&&!(Inf(b)&&Sign(b)==0);
        if(Inf(b))return Sign(b)!=0;
        var x=Rational(a);var y=Rational(b);return x.N*y.D>y.N*x.D;
    }
    public static int Truncate(Fp32Bits x)
    {
        if(IsNaN(x)||Inf(x))return int.MinValue;
        var r=Rational(x);BigInteger q=r.N/r.D;
        return q<int.MinValue||q>int.MaxValue?int.MinValue:(int)q;
    }
    public static string F(Fp32Bits x)=>IsNaN(x)?"NaN":x.Bits.ToString("x8");
}
