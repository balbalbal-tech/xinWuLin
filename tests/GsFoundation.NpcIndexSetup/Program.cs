using System.Collections;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static int cases;static long checks;
    static readonly int[] Offsets=[0xc,0x108,0x118,0x120,0x124,0x128,0x12c,0x130,0x134,0x14d8];
    static void Check(bool b,string why="assertion"){checks++;if(!b)throw new Exception(why);}
    static void Run(string name,Action body){body();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action a) where T:Exception {try{a();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static Recovered_NpcFreshConstruction Fresh(){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c();Check(r.NewFailure is null,r.NewFailure??"");return r.State??throw new Exception("No root");}
    static FieldInfo Field(string name)=>typeof(Recovered_NpcFreshConstruction).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new Exception(name);
    static Recovered_NpcCurrentByte[] Oracle(Recovered_NpcCurrentByte[] before,int index)
    {
        var a=(Recovered_NpcCurrentByte[])before.Clone();uint v=unchecked((uint)index);
        foreach(int o in Offsets)
        {
            if(o==0x118){for(int i=0;i<8;i++)a[o+i]=new(o+i,true,null,"npc",0);continue;}
            uint bits=o is 0xc or 0x108 or 0x14d8?v:0;
            for(int i=0;i<4;i++)a[o+i]=new(o+i,true,unchecked((byte)(bits>>(8*i))),null,null);
        }
        return a;
    }
    static void VerifyTrace(Recovered_NpcIndexSetupObservation[] trace,long operation,int index,JsonElement writes)
    {
        Check(trace.Length==10);
        for(int i=0;i<10;i++)
        {
            var w=writes[i];var t=trace[i];Check(t.Operation==operation);Check(t.SourceSite==w.GetProperty("site").GetInt32());Check(t.Offset==w.GetProperty("offset").GetInt32());Check(t.Width==w.GetProperty("width").GetInt32());
            var v=w.GetProperty("value");bool owner=v.ValueKind==JsonValueKind.String&&v.GetString()=="same-root";
            Check(t.SameRootOwner==owner);Check(t.ScalarBits==(owner?null:v.ValueKind==JsonValueKind.String?unchecked((uint)index):0u));
        }
    }
    static int Main()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"index-setup-contract.json")));
        var writes=doc.RootElement.GetProperty("proof").GetProperty("writes");
        Run("fresh API and null current owner remain unchanged until explicit operation",()=>{
            using var x=Fresh();Check(x.CurrentOwnerAt118 is null);Check(x.CurrentIndexAt0c==0);Check(x.ReadKnownDword(0x108)==0);Check(x.CopyCurrentRange(0x14d8,4).All(b=>!b.IsKnown));Check(x.CopyLastIndexSetupTrace().Length==0);
        });
        Run("actual same-root owner and all three int32 stores match the ELF write order",()=>{
            using var x=Fresh();var before=x.CopyCurrentRange(0,0x1a30);x.Recovered_SetupIndexAt5ae3ee(73);
            Check(x.CurrentIndexAt0c==73&&x.ReadKnownDword(0x108)==73&&x.ReadKnownDword(0x14d8)==73);Check(ReferenceEquals(x.CurrentOwnerAt118,x));
            var expected=Oracle(before,73);var after=x.CopyCurrentRange(0,0x1a30);for(int i=0;i<after.Length;i++)Check(after[i]==expected[i],"byte "+i);
            VerifyTrace(x.CopyLastIndexSetupTrace(),1,73,writes);Check(after.Count(b=>!b.IsKnown)==before.Count(b=>!b.IsKnown)-4);
        });
        Run("all signed int32 boundary patterns copy without pool restrictions",()=>{
            using var x=Fresh();long op=0;
            foreach(int n in new[]{int.MinValue,int.MinValue+1,-65536,-1,0,1,299,300,1799,1800,65535,int.MaxValue-1,int.MaxValue}){
                x.Recovered_SetupIndexAt5ae3ee(n);Check(x.CurrentIndexAt0c==n);Check(x.ReadKnownDword(0x108)==unchecked((uint)n));Check(x.ReadKnownDword(0x14d8)==unchecked((uint)n));Check(ReferenceEquals(x.CurrentOwnerAt118,x));
                VerifyTrace(x.CopyLastIndexSetupTrace().TakeLast(10).ToArray(),++op,n,writes);
            }
        });
        Run("repeated equal input still performs all ten stores with separate NEW trace ordinal",()=>{
            using var x=Fresh();for(int n=0;n<4;n++)x.Recovered_SetupIndexAt5ae3ee(-7);var trace=x.CopyLastIndexSetupTrace();Check(trace.Length==10);
            VerifyTrace(trace,4,-7,writes);
        });
        Run("six previously nonzero fields are actually overwritten on the same authoritative store",()=>{
            using var x=Fresh();var a=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;
            // Test-only observation injection; production exposes no arbitrary setter.
            for(int i=0;i<24;i++)a[0x120+i]=new(0x120+i,true,(byte)(i+1),null,null);
            x.Recovered_SetupIndexAt5ae3ee(1);for(int o=0x120;o<0x138;o+=4)Check(x.ReadKnownDword(o)==0);
            Check(ReferenceEquals(x.CurrentOwnerAt118,x));
        });
        Run("all unwritten and already-known bytes outside the exact 44-byte set survive",()=>{
            using var x=Fresh();var rng=new Random(5323);
            for(int n=0;n<128;n++){
                var a=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;
                for(int i=0;i<24;i++)a[0x120+i]=new(0x120+i,true,(byte)rng.Next(256),null,null);
                var before=x.CopyCurrentRange(0,0x1a30);int index=unchecked((int)rng.NextInt64(0,1L<<32));var expected=Oracle(before,index);x.Recovered_SetupIndexAt5ae3ee(index);
                var after=x.CopyCurrentRange(0,0x1a30);for(int i=0;i<after.Length;i++)Check(after[i]==expected[i],"preservation "+i);
            }
        });
        Run("constructor facts and all child/history snapshots remain immutable across mutation",()=>{
            using var x=Fresh();var facts=x.CopyInitializationFacts();var pre=x.CopyPreResetConstructorHistory();
            int[] offsets=[0,0x1c0,0xef8,0x1058,0x1228,0x1240,0x1388,0x144c,0x14d8,0x1928];var histories=offsets.Select(x.CopyConstructorHistory).ToArray();
            x.Recovered_SetupIndexAt5ae3ee(int.MinValue);x.Recovered_SetupIndexAt5ae3ee(int.MaxValue);
            Check(facts.SequenceEqual(x.CopyInitializationFacts()));Check(pre.SequenceEqual(x.CopyPreResetConstructorHistory()));
            for(int n=0;n<offsets.Length;n++)Check(histories[n].SequenceEqual(x.CopyConstructorHistory(offsets[n])));
            Check(!x.CopyConstructorHistory(0x14d8).Take(4).Any(b=>b.IsKnown));Check(x.ReadKnownDword(0x14d8)==int.MaxValue);
        });
        Run("all held child tree list map node and backing identities remain identical",()=>{
            using var x=Fresh();string[] childNames=["character","attribute","attributeAfterReset","ef8","child1058","vector1228","child1240","child1388","queue","child14d8","child1928"];
            var children=childNames.Select(n=>Field(n).GetValue(x)).ToArray();var refs=(Dictionary<(string,ulong),object>)Field("addresses").GetValue(x)!;var addresses=refs.ToArray();
            var bytes=x.CopyCurrentIndexBacking();var accounting=x.ReadManagedAccounting();var owners=(x.CurrentEf8.OwnerAtB8,x.CurrentChild1240.OwnerAtA8);
            x.Recovered_SetupIndexAt5ae3ee(-123);
            for(int i=0;i<children.Length;i++)Check(ReferenceEquals(children[i],Field(childNames[i]).GetValue(x)));
            Check(refs.Count==addresses.Length);foreach(var p in addresses)Check(ReferenceEquals(p.Value,refs[p.Key]));
            Check(bytes.SequenceEqual(x.CopyCurrentIndexBacking()));Check(accounting==x.ReadManagedAccounting());Check(ReferenceEquals(owners.Item1,x.CurrentEf8.OwnerAtB8));Check(ReferenceEquals(owners.Item2,x.CurrentChild1240.OwnerAtA8));
        });
        Run("identity kind stamp queue world and position facts are not index side effects",()=>{
            using var x=Fresh();var before=x.CopyCurrentRange(0,0x1a30);x.Recovered_SetupIndexAt5ae3ee(10000);
            Check(x.CurrentIdentityAt08==0&&x.CurrentKindAt15c==0&&x.CurrentFrameStampAt18e8==0&&x.CurrentVirtualType=="KNpc");
            foreach(var (o,n) in new[]{(8,4),(0x70,0x3c),(0x15c,4),(0x144c,0x7a),(0x18e8,4)})Check(before.Skip(o).Take(n).SequenceEqual(x.CopyCurrentRange(o,n)));
        });
        Run("owned traces and snapshots cannot write through to current or past operations",()=>{
            using var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(3);var trace=x.CopyLastIndexSetupTrace();trace[0]=default;Check(x.CopyLastIndexSetupTrace()[0].SourceSite==0x5ae404);
            var snapshot=x.CopyCurrentRange(0x118,8);snapshot[0]=default;Check(ReferenceEquals(x.CurrentOwnerAt118,x));var facts=x.CopyInitializationFacts();facts[0]=default;Check(x.CopyInitializationFacts()[0]!=default);
            var first=x.CopyLastIndexSetupTrace();x.Recovered_SetupIndexAt5ae3ee(4);Check(first.Length==10&&first[0].ScalarBits==3&&x.CopyLastIndexSetupTrace().Length==10);
        });
        Run("disposed root rejects before any write or appended trace",()=>{
            var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(55);var trace=x.CopyLastIndexSetupTrace();var current=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;var before=(Recovered_NpcCurrentByte[])current.Clone();x.Dispose();
            Throws<ObjectDisposedException>(()=>x.Recovered_SetupIndexAt5ae3ee(56));Throws<ObjectDisposedException>(()=>{_ = x.CurrentOwnerAt118;});Check(trace.SequenceEqual(x.CopyLastIndexSetupTrace()));Check(before.SequenceEqual(current));Check(x.ReadManagedAccounting().LiveLogicalBytes==0);
        });
        Run("NEW trace ordinal overflow rejects before source-mapped writes",()=>{
            using var x=Fresh();Field("indexSetupOperations").SetValue(x,long.MaxValue);var before=x.CopyCurrentRange(0,0x1a30);
            Throws<OverflowException>(()=>x.Recovered_SetupIndexAt5ae3ee(777));Check(before.SequenceEqual(x.CopyCurrentRange(0,0x1a30)));Check(x.CopyLastIndexSetupTrace().Length==0);Check(x.CurrentOwnerAt118 is null);
        });
        Run("independent roots keep distinct self references and serialized per-root state",()=>{
            var failures=new System.Collections.Concurrent.ConcurrentQueue<Exception>();
            Parallel.For(0,8,n=>{try{using var x=FreshWithoutChecks();for(int k=0;k<64;k++)x.Recovered_SetupIndexAt5ae3ee(n*100+k);if(!ReferenceEquals(x.CurrentOwnerAt118,x)||x.CurrentIndexAt0c!=n*100+63||x.CopyLastIndexSetupTrace().Length!=10)throw new Exception("independent state");}catch(Exception e){failures.Enqueue(e);}});
            Check(failures.IsEmpty,string.Join(';',failures.Select(e=>e.Message)));
        });
        Run("random int32 oracle keeps actual ownership and bounded latest-operation trace",()=>{
            using var x=Fresh();var rng=new Random(9951);
            for(int i=0;i<4096;i++){
                int n=unchecked((int)rng.NextInt64(0,1L<<32));x.Recovered_SetupIndexAt5ae3ee(n);Check(x.CurrentIndexAt0c==n&&x.ReadKnownDword(0x108)==unchecked((uint)n)&&x.ReadKnownDword(0x14d8)==unchecked((uint)n));Check(ReferenceEquals(x.CurrentOwnerAt118,x));
                for(int o=0x120;o<0x138;o+=4)Check(x.ReadKnownDword(o)==0);
            }
            Check(x.CopyLastIndexSetupTrace().Length==10);
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
    static Recovered_NpcFreshConstruction FreshWithoutChecks()=>Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c().State??throw new Exception("construction failed");
}
