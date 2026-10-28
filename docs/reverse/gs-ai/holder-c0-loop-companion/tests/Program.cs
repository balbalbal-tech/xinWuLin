using System.Numerics;
using GsAiStaticRecovery.HolderC0;
var suite=new Suite();
ulong Oracle(ulong[] v)
{
    BigInteger mod=BigInteger.One<<64,mask=mod-1,sign=BigInteger.One<<63,magic=BigInteger.Parse("12297829382473034411");
    BigInteger W(BigInteger x)=>x&mask;BigInteger S(BigInteger x){x=W(x);return x>=sign?x-mod:x;}
    BigInteger a=W(42*((S(W((BigInteger)v[0]-v[1]))>>3)-1));
    BigInteger b=W((S(W((BigInteger)v[2]-v[3]))>>2)*magic);
    BigInteger c=W((S(W((BigInteger)v[4]-v[5]))>>2)*magic);
    return(ulong)W(a+b+c);
}
void Six(Script s,string first,string second,ulong[] v)
{s.E(first+".R64(18)",v[0]);s.E(second+".R64(18)",v[1]);s.E(first+".R64(0)",v[2]);s.E(first+".R64(8)",v[3]);s.E(second+".R64(10)",v[4]);s.E(second+".R64(0)",v[5]);}
var vectors=new List<ulong[]>{new ulong[]{0,0,0,0,504,0},new ulong[]{0,0,36,0,504,0},new ulong[]{0,0,4,0,504,0},new ulong[]{0,0,ulong.MaxValue-11,0,504,0},new ulong[6]};
foreach(ulong value in new ulong[]{0,1,3,4,7,8,12,0x7fffffffffffffff,0x8000000000000000,ulong.MaxValue})vectors.Add(new[]{value,unchecked(value+8),value,unchecked(value+12),value,unchecked(value-12)});
ulong seed=0x6ad459f012347bc1;
for(int i=0;i<64;i++){var v=new ulong[6];for(int k=0;k<6;k++){seed=unchecked(seed*6364136223846793005UL+1442695040888963407UL);v[k]=seed;}vectors.Add(v);} // self-test data, not GS RNG
for(int i=0;i<vectors.Count;i++)
{
    var s=new Script();var a=new Image(s,"A");var b=new Image(s,"B");Six(s,"A","B",vectors[i]);
    ulong actual=HolderC0Core.DifferenceBits5926B3(a,b);suite.Eq(actual,Oracle(vectors[i]),"BigInteger wrap64 oracle");
    if(i==2)suite.Eq(actual,0xaaaaaaaaaaaaaaabUL,"unaligned4 is NOT integer /12=0");
    if(i==4)suite.Eq(actual,unchecked((ulong)-42L),"zero-filled words are NOT an empty result");
    suite.Done("difference-vector"+i,"arithmetic",s,actual,"raw-word-projection-not-valid-pointer-allocation-claim");
}
{
    var s=new Script();for(ulong i=1;i<=511;i++)suite.Eq(HolderC0Core.Factor591BF9(i),512UL/i,"unsigned factor");
    foreach(ulong i in new[]{512UL,513UL,ulong.MaxValue})suite.Eq(HolderC0Core.Factor591BF9(i),1UL,"greater511");
    suite.Eq(HolderC0Core.Factor593385(),42UL,"actual12 factor");suite.Done("factor-positive-domain-and-constant12","factor",s,42UL);
}
{
    var s=new Script();string? error=null;try{_=HolderC0Core.Factor591BF9(0);}catch(DivideByZeroException){error=nameof(DivideByZeroException);}
    suite.Eq(error,nameof(DivideByZeroException),"only managed zero divisor exception");suite.Done("factor-zero-outside-normal-domain","negative-domain",s,null,"no-native-DIV-fault-or-ABI-equivalence",error);
}
foreach(bool wrap in new[]{false,true})
{
    var s=new Script();var c=new Image(s,"C");s.E("C.R64(10)",20UL);s.E("C.R64(20)",100UL);s.E("C.R64(10)",44UL);
    ulong third=wrap?ulong.MaxValue-5:56UL;s.E("C.R64(10)",third);s.E("C.W64(10,"+unchecked(third+12)+")");
    HolderC0Core.Step591C94(c,new C0Native(s));suite.Done("step-unequal-three-reads-wrap"+wrap,"step",s,unchecked(third+12),"changing-word-observation-not-concurrency-equivalence");
}
foreach(bool wrap in new[]{false,true})
{
    var s=new Script();var c=new Image(s,"C");ulong end=wrap?5UL:100UL;s.E("C.R64(10)",unchecked(end-12));s.E("C.R64(20)",end);s.E("Unknown59278C(C)");
    HolderC0Core.Step591F0E(c,new C0Native(s));suite.Done("step-equal-no-outer-increment-wrap"+wrap,"step",s);
}
{
    var s=new Script();var c=new Image(s,"C");HolderC0Core.ForwardNoEffect59276E(c,0);HolderC0Core.ForwardNoEffect59276E(c,ulong.MaxValue);HolderC0Core.NoEffect592764(ulong.MaxValue);
    suite.Done("proved-leaf-no-external-observation","leaf",s);
}
void MeasurePlan(Script s,Image h,Image c,Image first,Image second,ulong current,ulong finish)
{
    s.E("H.LEA(c0)",c);s.E("C.LEA(10)",second);s.E("C.LEA(30)",first);
    Six(s,"F","S",new[]{0x2000UL,0x2000UL,finish,1000UL,1504UL,current});
}
foreach(int n in new[]{0,1,3,7})
{
    var s=new Script();var h=new Image(s,"H");var c=new Image(s,"C");var f=new Image(s,"F");var b=new Image(s,"S");ulong finish=1000UL+(ulong)n*12;
    for(int i=0;i<=n;i++)
    {
        ulong current=1000UL+(ulong)i*12;MeasurePlan(s,h,c,f,b,current,finish);
        if(i<n){s.E("H.LEA(c0)",c);s.E("C.R64(10)",current);s.E("C.R64(20)",1504UL);s.E("C.R64(10)",current);s.E("C.R64(10)",current);s.E("C.W64(10,"+(current+12)+")");}
    }
    HolderC0Core.Repeat591C22(h,new C0Native(s));suite.Done("loop-local-increments"+n,"loop",s,n);
}
foreach(bool negative in new[]{false,true})
{
    var s=new Script();var h=new Image(s,"H");var c=new Image(s,"C");var f=new Image(s,"F");var b=new Image(s,"S");
    // Current1492 is end-12. Finish1480 gives arithmetic-1, not a false predicate.
    MeasurePlan(s,h,c,f,b,1492,negative?1480UL:1504UL);s.E("H.LEA(c0)",c);s.E("C.R64(10)",1492UL);s.E("C.R64(20)",1504UL);s.E("Unknown59278C(C)");
    MeasurePlan(s,h,c,f,b,1492,1492);HolderC0Core.Repeat591C22(h,new C0Native(s));
    suite.Done("loop-aux-then-zero-negative"+negative,"loop",s,null,negative?"nonpositive-measurement-is-still-nonzero-not-container-validity-proof":"required-aux-effect-observation");
}
{
    var s=new Script();var h=new Image(s,"H");var c=new Image(s,"C");var f=new Image(s,"F");var b=new Image(s,"S");
    for(int i=0;i<2;i++){MeasurePlan(s,h,c,f,b,1492,1504);s.E("H.LEA(c0)",c);s.E("C.R64(10)",1492UL);s.E("C.R64(20)",1504UL);s.E("Unknown59278C(C)",effect:i==1?()=>throw new InjectedStop():null);}
    string? error=null;try{HolderC0Core.Repeat591C22(h,new C0Native(s));}catch(InjectedStop){error=nameof(InjectedStop);}
    suite.Eq(error,nameof(InjectedStop),"test stop only");suite.Done("stable-nonzero-no-progress-test-stop","negative-domain",s,null,"no-native-termination-or-fault-claim",error);
}
CompositeTests.Run(suite);
suite.Print();
