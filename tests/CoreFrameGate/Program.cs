using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.CoreFrameGate;
internal static class Program
{
    const ulong Got=0x1e8e4c8, Cpu=0x26aaaf0, Elapsed=0x26aaaf4;
    static int passed,failed;
    static void Main()
    {
        foreach(var v in new (uint F,uint B,uint R,uint E)[] { (0,0,18,0),(1,0,18,56),(1,0,1,1000),(0,1,0,0),(0x80000000,0,0,0),(uint.MaxValue,0,0,0),(3,0,100,30) })
            Test($"normal raw {v.F:x}:{v.B:x}:{v.R:x}:{v.E:x}",()=>{
                var f=new Fixture();f.Expression(v.F,v.B,v.R);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(v.E)==1);f.Done();Check(f.Writes.Count==0);
            });
        Test("signed wrapped expression accepts unlike wide compare",()=>{
            var f=new Fixture();f.Expression(2147484,0,0);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==1);f.Done();
        });
        Test("rate18 elapsed55 rejects before56",()=>{
            var f=new Fixture();f.Expression(1,0,18);f.Add("clock",0,100);f.Add("r32",Cpu,100);f.Add("r32",Elapsed,0);f.Add("w32",Cpu,100);f.Add("w32",Elapsed,55);
            Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(55)==0);f.Done();
        });
        Test("dynamic rate zero rejects with history writes",()=>{
            var f=Fallback(100,100,0,999,false,0);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==0);f.Done();Check(f.Writes.SequenceEqual(new[]{(Cpu,100u),(Elapsed,0u)}));
        });
        Test("threshold 999999 does not reread old cpu",()=>{
            var f=Fallback(1000009,10,0,0,false,0);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==0);f.Done();
        });
        Test("threshold 1000000 forces with exact fresh diagnostic",()=>{
            var f=Forced();Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==1);f.Done();Check(f.Log==new Recovered_ForcedFrameLog(0,7,8,9,3000,1000010,1000000,1));
            var log=f.Log ?? throw new Exception("missing log"); Check(log.Level==4 && log.Format==0x13ada08 && log.Label==0x13af5e0);
        });
        Test("old cpu zero prevents force",()=>{
            var f=Fallback(1000000,0,0,0,true,0);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==0);f.Done();
        });
        Test("fresh second old cpu zero overrides first nonzero",()=>{
            var f=Fallback(1000010,10,0,0,true,0);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==0);f.Done();
        });
        Test("fresh second old cpu nonzero enables after first zero",()=>{
            var f=Forced(cpu:1000000,old:0,second:9);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==1);f.Done();
        });
        Test("clock minus one keeps low32 and unsigned delta",()=>{
            var f=Forced(cpu:ulong.MaxValue,old:0xfffffffe,second:0,force:false);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==0);f.Done();Check(f.Writes[0]==(Cpu,uint.MaxValue));
        });
        Test("cpu subtraction wraps unsigned to force",()=>{
            var f=Forced(cpu:5,old:10);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==1);f.Done();Check(f.Log!.Value.CpuDelta==0xfffffffb);
        });
        Test("recomputed negative diagnostic does not cancel force",()=>{
            var f=Forced(recomputeFrame:0,recomputeBaseline:1);Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==1);f.Done();Check(f.Log!.Value.Expression==unchecked((uint)-1000));
        });
        Test("logger mutates history but captured samples overwrite",()=>{
            var f=Forced();bool changed=false;
            f.OnLog=()=>{f.Storage[Cpu]=77;f.Storage[Elapsed]=88;changed=true;};
            Check(new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0)==1);f.Done();
            Check(changed && f.Storage[Cpu]==1000010 && f.Storage[Elapsed]==0);
        });
        Test("split core prefix captures timer then gate",()=>{
            var f=new Fixture();f.Add("r64",Got,0x8000);f.Add("elapsed",0x1329b8,56);f.Expression(1,0,18);
            var result=new Recovered_CoreFrameGate(f,f).ReadTimerAndEvaluateAt67b456();f.Done();Check(result==new Recovered_CoreGatePrefix(56,1));Check(f.Writes.Count==0);
        });
        Test("split elapsed exception stops before gate",()=>{
            var f=new Fixture();f.Add("r64",Got,0x8000);f.Add("elapsed",0x1329b8,56);f.ThrowAt=1;
            Throws<Signal>(()=>new Recovered_CoreFrameGate(f,f).ReadTimerAndEvaluateAt67b456());f.Done();Check(f.Count==2);
        });
        var total=Forced().Steps.Count;
        for(int i=0;i<total;i++) { int at=i;Test($"forced exception prefix {at}",()=>{
            var f=Forced();var expected=f.Steps.ToArray();f.ThrowAt=at;
            Throws<Signal>(()=>new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0));Check(f.Count==at+1&&f.Effects==at+1);
            Check(f.Writes.Count==expected.Take(at).Count(x=>x.Kind=="w32"));Check(f.Steps.Count==total-at-1);
        });}
        Test("normal storage exception not converted to rejection",()=>{
            var f=new Fixture();f.Expression(0,0,18);f.ThrowAt=1;Throws<Signal>(()=>new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0));Check(f.Count==2&&f.Writes.Count==0);
        });
        Test("NEW unknown memory rejects",()=>Throws<InvalidOperationException>(()=>new Recovered_CoreFrameGate(new Fixture(),new Fixture()).Evaluate67b2e5(0)));
        Test("NEW opaque address overflow",()=>{var f=new Fixture();f.Add("r64",Got,ulong.MaxValue);Throws<OverflowException>(()=>new Recovered_CoreFrameGate(f,f).Evaluate67b2e5(0));f.Done();});
        Test("NEW null memory guard",()=>Throws<ArgumentNullException>(()=>new Recovered_CoreFrameGate(null!,new Fixture())));
        Test("NEW null calls guard",()=>Throws<ArgumentNullException>(()=>new Recovered_CoreFrameGate(new Fixture(),null!)));
        Console.WriteLine($"{(failed==0?"PASS":"FAIL")} core gate {passed}/{passed+failed}");Environment.ExitCode=failed==0?0:1;
    }
    static Fixture Fallback(ulong cpu,uint old,uint elapsed,uint oldElapsed,bool reread,uint second)
    {
        var f=new Fixture();f.Expression(1,0,0);f.Add("clock",0,cpu);f.Add("r32",Cpu,old);f.Add("r32",Elapsed,oldElapsed);if(reread)f.Add("r32",Cpu,second);f.Add("w32",Cpu,unchecked((uint)cpu));f.Add("w32",Elapsed,elapsed);return f;
    }
    static Fixture Forced(ulong cpu=1000010,uint old=10,uint second=10,bool force=true,uint recomputeFrame=4,uint recomputeBaseline=1)
    {
        var f=new Fixture();f.Expression(1,0,0);f.Add("clock",0,cpu);f.Add("r32",Cpu,old);f.Add("r32",Elapsed,uint.MaxValue);
        uint delta=unchecked((uint)cpu-old);
        if(delta>999999)f.Add("r32",Cpu,second);
        if(force) {f.Expression(recomputeFrame,recomputeBaseline,2);f.Global(0x12ef08,9);f.Global(0x20,8);f.Global(0x1c,7);f.Add("log",0,0);}
        f.Add("w32",Cpu,unchecked((uint)cpu));f.Add("w32",Elapsed,0);return f;
    }
    static void Test(string name,Action test){try{test();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e.GetType().Name+" "+e.Message);}}
    static void Check(bool value){if(!value)throw new Exception("assertion failed");}
    static void Throws<T>(Action a) where T:Exception {try{a();}catch(T){return;}throw new Exception("expected "+typeof(T).Name);}
    internal sealed class Signal:Exception{}
    internal sealed record Step(string Kind,ulong Address,ulong Value);
    internal sealed class Fixture:IExternal_PlayerCallbackMemory,IExternal_CoreFrameGateCalls
    {
        public Queue<Step> Steps=new();public List<(ulong,uint)> Writes=new();public int Count,Effects,ThrowAt=-1;ulong nextBase=0x10000;
        public Recovered_ForcedFrameLog? Log; public Action? OnLog; public Dictionary<ulong,uint> Storage=new();
        public void Add(string kind,ulong address,ulong value)=>Steps.Enqueue(new(kind,address,value));
        public void Global(uint offset,uint value){ulong b=nextBase;nextBase+=0x10000;Add("r64",Got,b);Add("r32",b+offset,value);}
        public void Expression(uint frame,uint baseline,uint rate){Global(0x1c,frame);Global(0x20,baseline);Global(0x12ef08,rate);}
        ulong Event(string kind,ulong address,ulong? write=null)
        {
            int at=Count++;if(!Steps.TryDequeue(out var s)||s.Kind!=kind||s.Address!=address||(write.HasValue&&s.Value!=write))throw new InvalidOperationException($"unexpected {at} {kind}:{address:x}");
            Effects++;if(ThrowAt==at)throw new Signal();return s.Value;
        }
        public uint Read32(ulong a)=>checked((uint)Event("r32",a));public ulong Read64(ulong a)=>Event("r64",a);
        public void Write32(ulong a,uint v){Event("w32",a,v);Writes.Add((a,v));Storage[a]=v;}
        public long Clock44add8()=>unchecked((long)Event("clock",0));
        public uint ElapsedF6299e(ulong timer)=>checked((uint)Event("elapsed",timer));
        public void LogF6029c(Recovered_ForcedFrameLog args){Log=args;Event("log",0);OnLog?.Invoke();}
        public void Done()=>Check(Steps.Count==0);
    }
}
