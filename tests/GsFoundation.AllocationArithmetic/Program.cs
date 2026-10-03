using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
internal static class Program
{
    private static long assertions;
    private static void Check(bool b,string why){assertions++;if(!b)throw new Exception(why);}
    private static ulong F(ulong x)=>Recovered_BufferElementCount.Recovered_ComputeAt591bf9(x);
    private static void Main()
    {
        var tests=new(string,Action)[]{("Exact 64-bit unsigned source contract",Evidence),("Source zero fault represented explicitly",Zero),("Every small-branch divisor",Small),
            ("511/512 branch edge and fixture widths",Edges),("Every bit-width boundary",BitBoundaries),("Deterministic uint64 oracle",Randomized),("Pure static surface without storage grant",Surface)};
        foreach(var(n,a)in tests){a();Console.WriteLine("PASS "+n);}Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"allocation-arithmetic-contract.json")));var r=d.RootElement;
        Check(r.GetProperty("sourceBodyBytes").GetInt32()==41 && r.GetProperty("argumentWidthBits").GetInt32()==64,"whole body and width");Check(r.GetProperty("unsignedComparison").GetBoolean(),"JA unsigned");
        foreach(var p in r.GetProperty("sourceEffects").EnumerateObject())Check(!p.Value.GetBoolean(),p.Name);
        foreach(var p in r.GetProperty("boundaries").EnumerateObject())Check(!p.Value.GetBoolean(),p.Name);
    }
    private static void Zero(){try{F(0);}catch(DivideByZeroException){assertions++;return;}throw new Exception("Zero must not return a fabricated count");}
    private static void Small(){for(ulong n=1;n<=511;n++){ulong q=F(n);Check(q==512/n,"integer quotient");Check(q*n<=512 && (q+1)*n>512,"quotient inequalities");}}
    private static void Edges(){foreach(var(x,y)in new(ulong,ulong)[]{(1,512),(2,256),(12,42),(20,25),(255,2),(256,2),(257,1),(511,1),(512,1),(513,1),(ulong.MaxValue,1),(1UL<<63,1)})Check(F(x)==y,"boundary/fixture");}
    private static void BitBoundaries(){for(int bit=0;bit<64;bit++){ulong n=1UL<<bit;foreach(ulong x in new[]{n,n==1?1:n-1,n==ulong.MaxValue?n:n+1})Check(F(x)==(x>=512?1:512/x),"unsigned bit boundary");}}
    private static void Randomized()
    {
        var rng=new Random(591);var bytes=new byte[8];for(int i=0;i<100000;i++){rng.NextBytes(bytes);ulong x=BitConverter.ToUInt64(bytes);if(x==0)x=1;Check(F(x)==(x>=512?1:512/x),"random uint64");}
        for(ulong x=512;x<65536;x++)Check(F(x)==1,"dense large branch");
    }
    private static void Surface(){var t=typeof(Recovered_BufferElementCount);Check(t.IsAbstract && t.IsSealed,"static pure function");Check(t.GetFields(BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Length==0,"no state");var m=t.GetMethods(BindingFlags.Static|BindingFlags.Public|BindingFlags.DeclaredOnly);Check(m.Length==1 && m[0].ReturnType==typeof(ulong) && m[0].GetParameters()[0].ParameterType==typeof(ulong),"unsigned API");}
}
