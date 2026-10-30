using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GsAiStaticRecovery.Compiled;

static class Program
{
    static int checks;
    static readonly List<object> results=new();
    static int[] initial=[];
    sealed class Test
    {
        public readonly Fixture F=new(initial);
        public readonly EscapeRequestBackingAdapter Binding;
        public readonly List<string> Events=new();
        public Action<string>? AfterRead,AfterWrite;
        public Test(int action=0,int flags=0,int count=0,int head=0)
        {
            Binding=new(F);var m=F.M;
            m.I(0x1070,37);m.I(0x1138,0);m.I(0x113c,-1);m.I(0x1140,action);m.I(0x2448,flags);
            m.I(0x1460,0);m.I(0x14c4,0);m.Put(0x2360,0,1);m.Put(0x2388,0xffff,2);
            m.Put(0x24c4,unchecked((byte)count),1);m.Put(0x24c5,unchecked((byte)head),1);
            for(ulong a=0x244c;a<0x24c4;a+=4)m.I(a,-111);
            m.I(0x28d8,-1);m.I(0x28e4,-2);m.I(0x301c,100);
            m.U(0x12d9e0,0);m.U(0x1e8d920,0xdead00);
            m.Trace.Clear();
            m.AfterRead=s=>{Events.Add(s);AfterRead?.Invoke(s);};
            m.AfterWrite=s=>{Events.Add(s);AfterWrite?.Invoke(s);};
        }
        public int Escape()=>EscapeDisengageControl.EscapeRequestE0A4C2(Binding,F.A,F.B);
        public int Raw32(ulong address)
        { uint value=0;for(int i=0;i<4;i++)value|=(uint)F.M.Bytes[address+(ulong)i]<<(8*i);return unchecked((int)value); }
        public int Count=>unchecked((sbyte)F.M.Bytes[0x24c4]);
        public void FreshAction23Then0()
        {
            int reads=0;
            AfterRead=s=>{if(s.StartsWith("R4@1140=")&&++reads==4)F.M.I(0x1140,0);};
        }
        public void NoQueueOrStamp()
        {
            Eq(Events.Any(s=>s.StartsWith("R1@24c")||s.StartsWith("W1@24c")||s.StartsWith("W4@244c")||s.StartsWith("W4@28d8")||s.StartsWith("W4@28e4")),false);
            Eq(Raw32(0x28d8),-1);Eq(Raw32(0x28e4),-2);
        }
        public void Record(string name)
        {
            results.Add(new{name,operations=Events.Count,traceSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",Events)))).ToLowerInvariant(),trace=Events.ToArray()});
        }
    }
    static void Eq<T>(T actual,T expected)
    { checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{actual} != {expected}"); }
    static void Reject<T>(Action action,string? message=null)where T:Exception
    { try{action();}catch(T ex)when(message is null||message==ex.Message){checks++;return;}throw new Exception("expected required failure"); }
    static void Case(string name,Action<Test> action,Test? test=null)
    { var t=test??new Test();action(t);t.Record(name); }
    static void Main()
    {
        initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        Case("null actor admission makes no position/request observations",t=>{
            Eq(EscapeDisengageControl.EscapeRequestE0A4C2(t.Binding,null,t.F.B),0);
            Eq(EscapeDisengageControl.EscapeRequestE0A4C2(t.Binding,t.F.A,null),0);Eq(t.Events.Count,0);
        });
        Case("producer flags100000 rejects but Escape returns1",t=>{
            t.F.M.Bytes.Remove(0x1140);t.Events.Clear();Eq(t.Escape(),1);Eq(t.Count,0);t.NoQueueOrStamp();
            Eq(t.Events.Any(s=>s.StartsWith("R4@1140=")),false);
            Eq(t.Events[^1],"R4@2448=100000");
        },new Test(flags:0x100000));
        Case("action5 rejects before its second read and no enqueue",t=>{
            Eq(t.Escape(),1);Eq(t.Events.Count(s=>s.StartsWith("R4@1140=")),1);Eq(t.Count,0);t.NoQueueOrStamp();
        },new Test(action:5));
        Case("action6 rejects on fresh second read and no enqueue",t=>{
            Eq(t.Escape(),1);Eq(t.Events.Count(s=>s.StartsWith("R4@1140=")),2);Eq(t.Count,0);t.NoQueueOrStamp();
        },new Test(action:6));
        Case("changed second action is observed instead of snapshot",t=>{
            int reads=0;t.AfterRead=s=>{if(s.StartsWith("R4@1140=")&&++reads==1)t.F.M.I(0x1140,6);};
            Eq(t.Escape(),1);Eq(reads,2);Eq(t.Raw32(0x1140),6);t.NoQueueOrStamp();
        });
        Case("kind3 validation rejection needs no skill manager",t=>{
            t.F.M.I(0x115c,3);t.F.M.Bytes.Remove(0x1e8d920);t.Events.Clear();Eq(t.Escape(),1);Eq(t.Count,0);t.NoQueueOrStamp();
        });
        Case("normal command2 actual signed skill remains Required",t=>{
            Reject<InvalidOperationException>(()=>t.Escape(),"required original Query5D7250(-1)");
            Eq(t.Events.Contains("R2@2388=ffff"),true);Eq(t.Events[^1],"R8@1e8d920=dead00");t.NoQueueOrStamp();
        });
        Case("stable action23 does not invent native effect",t=>{
            Reject<InvalidOperationException>(()=>t.Escape(),"required original Action23Effect5BB940");
            Eq(t.Count,0);t.NoQueueOrStamp();
        },new Test(action:23));
        Case("fresh action witness appends real queue and stamps fresh clocks",t=>{
            t.FreshAction23Then0();
            t.AfterWrite=s=>{if(s.StartsWith("W4@28d8="))t.F.M.I(0x301c,101);};
            Eq(t.Escape(),1);Eq(t.Count,1);
            int[] expected=[2,-210,-200,37,0,0];for(int i=0;i<6;i++)Eq(t.Raw32(0x244c+(ulong)i*4),expected[i]);
            Eq(t.Raw32(0x28d8),100);Eq(t.Raw32(0x28e4),101);
            Eq(t.Events.Count(s=>s.StartsWith("R1@24c4=")),3);
            Eq(t.Events.IndexOf("R4@8090=0")<t.Events.IndexOf("R4@1090=0"),true);
            Eq(t.Events.IndexOf("R4@1090=0")<t.Events.IndexOf("R4@1070=25"),true);
            Eq(t.Events.Any(s=>s.StartsWith("R2@2388=")||s.StartsWith("R8@1e8d920=")),false);
        },new Test(action:23));
        Case("fresh action witness full queue still returns1 without stamp",t=>{
            t.FreshAction23Then0();Eq(t.Escape(),1);Eq(t.Count,5);Eq(t.Raw32(0x244c),-111);
            Eq(t.Raw32(0x28d8),-1);Eq(t.Raw32(0x28e4),-2);Eq(t.Events.Count(s=>s.StartsWith("R1@24c4=")),1);
        },new Test(action:23,count:5));
        Case("queue writes are not rolled back when first frame storage absent",t=>{
            t.FreshAction23Then0();t.F.M.Bytes.Remove(0x301c);Reject<KeyNotFoundException>(()=>t.Escape());
            Eq(t.Count,1);Eq(t.Raw32(0x244c),2);Eq(t.Raw32(0x28d8),-1);Eq(t.Raw32(0x28e4),-2);
        },new Test(action:23));
        Case("foreign other image rejected before any local position",t=>{
            var foreign=new Fixture(initial);Reject<InvalidOperationException>(()=>EscapeDisengageControl.EscapeRequestE0A4C2(t.Binding,t.F.A,foreign.B),"required same-backing canonical actor");Eq(t.Events.Count,0);
        });
        Case("same address noncanonical actor rejected",t=>{
            var impostor=new Actor(t.F.M,t.F.A.Address);Reject<InvalidOperationException>(()=>t.Binding.Request5ACA52(impostor,new(2,0,0,0,0,0,0,0)),"required same-backing canonical actor");Eq(t.Events.Count,0);
        });
        Case("missing position bytes fails before producer flags",t=>{
            t.F.M.Bytes.Remove(0x8090);Reject<KeyNotFoundException>(()=>t.Escape());Eq(t.Events.Any(s=>s.StartsWith("R4@2448=")),false);t.NoQueueOrStamp();
        });
        Console.WriteLine(JsonSerializer.Serialize(new{scenarios=results.Count,checks,passed=true,scope="managed controlled same-backing composition; no original GS run or new ELF verification",results},new JsonSerializerOptions{WriteIndented=true}));
    }
}
