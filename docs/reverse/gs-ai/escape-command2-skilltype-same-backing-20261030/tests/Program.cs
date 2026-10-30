using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GsAiStaticRecovery.Compiled;

static class Program
{
    static int checks;
    static int[] initial=[];
    static readonly List<object> results=new();
    sealed class Test
    {
        public const ulong Manager=0xd0000,Node=0xd1000,Array=0xe0000,TypeRecord=0xe00bc;
        public readonly Fixture F=new(initial);
        public readonly EscapeRequestBackingAdapter Binding;
        public readonly List<string> Events=new();
        public Action<string>? AfterRead,AfterWrite;
        public Test(int action=0,int type=0,int slot=2,bool bind=true)
        {
            Binding=bind?new(F,true):new(F);
            var m=F.M;
            m.I(0x1070,37);m.I(0x1138,0);m.I(0x113c,-1);m.I(0x1140,action);m.I(0x2448,0);
            m.I(0x1460,0);m.I(0x14c4,0);m.Put(0x2360,0,1);m.Put(0x2388,701,2);
            m.Put(0x24c4,0,1);m.Put(0x24c5,0,1);
            for(ulong a=0x244c;a<0x24c4;a+=4)m.I(a,-111);
            m.I(0x28d8,-1);m.I(0x28e4,-2);m.I(0x301c,100);m.I(0x81010,37);
            m.U(0x12d9e0,0);m.U(0x1e8d920,Manager);
            ManagerImage(Manager,Node,Array,701,slot,type);
            m.Trace.Clear();
            m.AfterRead=s=>{Events.Add(s);AfterRead?.Invoke(s);};
            m.AfterWrite=s=>{Events.Add(s);AfterWrite?.Invoke(s);};
        }
        public void ManagerImage(ulong manager,ulong node,ulong array,int key,int slot,int type)
        {
            var m=F.M;m.U(manager+0x118,node);m.U(node+0x10,0);m.U(node+0x18,0);
            m.I(node+0x20,key);m.I(node+0x24,slot);m.U(manager+0xc8,array);
            if(slot>=0)m.I(array+(ulong)slot*76+0x24,type);
        }
        public int Escape()=>EscapeDisengageControl.EscapeRequestE0A4C2(Binding,F.A,F.B);
        public int Raw32(ulong address)
        { uint v=0;for(int i=0;i<4;i++)v|=(uint)F.M.Bytes[address+(ulong)i]<<(8*i);return unchecked((int)v); }
        public int Count=>unchecked((sbyte)F.M.Bytes[0x24c4]);
        public void NoQueueOrStamp()
        {
            Eq(Events.Any(s=>s.StartsWith("R1@24c")||s.StartsWith("W1@24c")||s.StartsWith("W4@244c")||s.StartsWith("W4@28d8")||s.StartsWith("W4@28e4")),false);
            Eq(Raw32(0x28d8),-1);Eq(Raw32(0x28e4),-2);
        }
        public void Enqueued(int mode=37)
        {
            Eq(Count,1);int[] expected=[2,-210,-200,mode,0,0];
            for(int i=0;i<6;i++)Eq(Raw32(0x244c+(ulong)i*4),expected[i]);
        }
        public void Record(string name)=>results.Add(new{name,operations=Events.Count,
            traceSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",Events)))).ToLowerInvariant(),trace=Events.ToArray()});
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
        Case("default binding still requires actual signed query",t=>{
            Reject<InvalidOperationException>(()=>t.Escape(),"required original Query5D7250(701)");
            Eq(t.Events.Any(s=>s.StartsWith("R8@d0118=")),false);t.NoQueueOrStamp();
        },new Test(bind:false));
        Case("ordinary stable action0 reads real tree slot type then enqueues",t=>{
            t.AfterWrite=s=>{if(s.StartsWith("W4@28d8="))t.F.M.I(0x301c,101);};
            Eq(t.Escape(),1);t.Enqueued();Eq(t.Raw32(0x1140),0);
            Eq(t.Raw32(0x28d8),100);Eq(t.Raw32(0x28e4),101);
            Eq(t.Events.Contains("R2@2388=2bd"),true);Eq(t.Events.Contains("R8@d0118=d1000"),true);
            Eq(t.Events.Count(s=>s=="R4@d1020=2bd"),2);Eq(t.Events.Contains("R4@d1024=2"),true);
            Eq(t.Events.Contains("R4@e00bc=0"),true);Eq(t.Events.Count(s=>s.StartsWith("R1@24c4=")),3);
            Eq(t.Events.Any(s=>s.StartsWith("W4@1140=")),false);
        });
        foreach(int action in new[]{15,14,16})Case($"actual type14 rejects stable action{action} without enqueue",t=>{
            t.F.M.Bytes.Remove(0x81010);Eq(t.Escape(),1);Eq(t.Count,0);
            Eq(t.Events.Contains("R4@e00bc=e"),true);t.NoQueueOrStamp();
        },new Test(action:action,type:14));
        Case("type14 alone does not reject stable action0",t=>{
            Eq(t.Escape(),1);t.Enqueued();Eq(t.Raw32(0x1140),0);
        },new Test(type:14));
        Case("signed actual minus1 lookup misses instead of indexing array",t=>{
            t.F.M.Put(0x2388,0xffff,2);t.F.M.Bytes.Remove(Test.Manager+0xc8);
            Eq(t.Escape(),1);t.Enqueued();Eq(t.Events.Contains("R2@2388=ffff"),true);
            Eq(t.Events.Any(s=>s.StartsWith("R8@d00c8=")),false);
        });
        Case("negative mapped slot returns minus1 without array read",t=>{
            t.F.M.Bytes.Remove(Test.Manager+0xc8);Eq(t.Escape(),1);t.Enqueued();
            Eq(t.Events.Contains("R4@d1024=ffffffff"),true);Eq(t.Events.Any(s=>s.StartsWith("R8@d00c8=")),false);
        },new Test(slot:-1));
        Case("signed minus1 can match a real tree key and type14 reject",t=>{
            t.F.M.Put(0x2388,0xffff,2);t.F.M.I(Test.Node+0x20,-1);Eq(t.Escape(),1);Eq(t.Count,0);
            Eq(t.Events.Count(s=>s=="R4@d1020=ffffffff"),2);t.NoQueueOrStamp();
        },new Test(action:15,type:14));
        Case("missing actual tree storage is Required not absent-key success",t=>{
            t.F.M.Bytes.Remove(Test.Manager+0x118);Reject<KeyNotFoundException>(()=>t.Escape());Eq(t.Count,0);t.NoQueueOrStamp();
        });
        Case("missing type record is Required not default classification",t=>{
            t.F.M.Bytes.Remove(Test.TypeRecord);Reject<KeyNotFoundException>(()=>t.Escape());Eq(t.Count,0);t.NoQueueOrStamp();
        });
        Case("manager pointer captured for query but refreshed next request",t=>{
            const ulong otherManager=0xd2000,otherNode=0xd3000,otherArray=0xe1000;
            t.ManagerImage(otherManager,otherNode,otherArray,701,2,14);t.Events.Clear();
            t.AfterRead=s=>{if(s=="R8@1e8d920=d0000")t.F.M.U(0x1e8d920,otherManager);};
            Eq(t.Escape(),1);t.Enqueued();Eq(t.Events.Contains("R8@d0118=d1000"),true);
            t.Events.Clear();Eq(t.Escape(),1);Eq(t.Count,1);
            Eq(t.Events.Contains("R8@d2118=d3000"),true);Eq(t.Events.Contains("R4@e10bc=e"),true);
            Eq(t.Events.Any(s=>s.StartsWith("R1@24c4=")),false);
        },new Test(action:15));
        Case("array pointer is read fresh after actual tree traversal",t=>{
            t.F.M.I(0xe10bc,14);t.F.M.Bytes.Remove(Test.TypeRecord);
            t.AfterRead=s=>{if(s=="R4@d1020=2bd")t.F.M.U(Test.Manager+0xc8,0xe1000);};
            Eq(t.Escape(),1);Eq(t.Count,0);Eq(t.Events.Contains("R8@d00c8=e1000"),true);
            Eq(t.Events.Contains("R4@e10bc=e"),true);t.NoQueueOrStamp();
        },new Test(action:15));
        Case("ordinary accepted gate can still encounter full queue",t=>{
            t.F.M.Put(0x24c4,5,1);t.Events.Clear();Eq(t.Escape(),1);Eq(t.Count,5);Eq(t.Raw32(0x244c),-111);
            Eq(t.Raw32(0x28d8),-1);Eq(t.Raw32(0x28e4),-2);Eq(t.Events.Count(s=>s.StartsWith("R1@24c4=")),1);
        });
        Case("mode low16 validates world but full DWORD enters queue",t=>{
            const int mode=unchecked((int)0xabcd0025);t.F.M.I(0x1070,mode);
            Eq(t.Escape(),1);t.Enqueued(mode);Eq(t.Events.Contains("R4@81010=25"),true);
        });
        Case("world mismatch rejects ordinary request after real query",t=>{
            t.F.M.I(0x81010,38);Eq(t.Escape(),1);Eq(t.Count,0);t.NoQueueOrStamp();
            Eq(t.Events.Contains("R4@e00bc=0"),true);
        });
        Case("kind3 still rejects before skill manager root",t=>{
            t.F.M.I(0x115c,3);t.F.M.Bytes.Remove(0x1e8d920);Eq(t.Escape(),1);Eq(t.Count,0);t.NoQueueOrStamp();
        });
        foreach(int action in new[]{5,6})Case($"action{action} early rejection still avoids query",t=>{
            t.F.M.Bytes.Remove(0x1e8d920);Eq(t.Escape(),1);Eq(t.Count,0);t.NoQueueOrStamp();
        },new Test(action:action));
        Case("flags100000 rejection still avoids query",t=>{
            t.F.M.I(0x2448,0x100000);t.F.M.Bytes.Remove(0x1e8d920);Eq(t.Escape(),1);Eq(t.Count,0);t.NoQueueOrStamp();
        });
        Case("stable action23 effect remains Required and does not query",t=>{
            t.F.M.Bytes.Remove(0x1e8d920);Reject<InvalidOperationException>(()=>t.Escape(),"required original Action23Effect5BB940");Eq(t.Count,0);t.NoQueueOrStamp();
        },new Test(action:23));
        Case("later missing clock preserves ordinary append side effects",t=>{
            t.F.M.Bytes.Remove(0x301c);Reject<KeyNotFoundException>(()=>t.Escape());t.Enqueued();
            Eq(t.Raw32(0x28d8),-1);Eq(t.Raw32(0x28e4),-2);
        });
        Console.WriteLine(JsonSerializer.Serialize(new{scenarios=results.Count,checks,passed=true,
            scope="test-only same-backing classification predicate and ordinary command2 producer; no skills executed or full Escape Tick",results},new JsonSerializerOptions{WriteIndented=true}));
    }
}
