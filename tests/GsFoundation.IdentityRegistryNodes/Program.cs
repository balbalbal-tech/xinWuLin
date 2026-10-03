using System.Reflection;
using System.Reflection.Emit;
using Jianxia2.Server.GS.Actors;
static class Program
{
    static int cases;static long checks;
    static void Check(bool value,string why="assertion"){checks++;if(!value)throw new Exception(why);}
    static void Run(string name,Action body){body();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action body) where T:Exception {try{body();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static Recovered_IdentityRegistryNode Make(Recovered_IdentityNodeArena a,uint key,int value){var r=a.Recovered_CreateNodeAt4d8482(new(key,value));Check(r.NewFailure is null,r.NewFailure??"");return r.Node??throw new Exception("No node");}
    static List<(OpCode Op, MethodBase? Call)> ReadIl(MethodBase method)
    {
        byte[] il=method.GetMethodBody()!.GetILAsByteArray()!;
        var codes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static)
            .Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!)
            .ToDictionary(o=>unchecked((ushort)o.Value));
        var result=new List<(OpCode,MethodBase?)>();
        for(int p=0;p<il.Length;){
            ushort code=il[p++];if(code==0xfe)code=(ushort)(0xfe00|il[p++]);var op=codes[code];
            MethodBase? called=op.OperandType==OperandType.InlineMethod?method.Module.ResolveMethod(BitConverter.ToInt32(il,p)):null;
            int size=op.OperandType switch{
                OperandType.InlineNone=>0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,
                OperandType.InlineVar=>2,
                OperandType.InlineI8 or OperandType.InlineR=>8,
                OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,p),_=>4};
            p+=size;result.Add((op,called));
        }
        return result;
    }
    static void RequireAllocationFreeTail(IEnumerable<(OpCode Op,MethodBase? Call)> instructions,HashSet<MethodBase> visited)
    {
        foreach(var (op,called) in instructions){
            Check(op!=OpCodes.Newarr&&op!=OpCodes.Box&&op!=OpCodes.Localloc&&op!=OpCodes.Calli,"no required allocation or opaque indirect call after publication");
            if(called is null)continue;
            Check(op!=OpCodes.Newobj||called.DeclaringType!.IsValueType,"no reference construction after publication");
            if(called.DeclaringType==typeof(Math)&&called.Name==nameof(Math.Max))continue;
            Check(called.DeclaringType!.IsValueType&&called.Module==typeof(Recovered_IdentityNodeResult).Module,"tail call restricted to reviewed local value-type members");
            if(visited.Add(called))RequireAllocationFreeTail(ReadIl(called),visited);
        }
    }
    static int Main()
    {
        Run("readonly result and emitted publication tail require no heap allocation",()=>{
            Type t=typeof(Recovered_IdentityNodeResult);
            Check(t.IsValueType);Check(t.IsDefined(typeof(System.Runtime.CompilerServices.IsReadOnlyAttribute),false));
            var method=typeof(Recovered_IdentityNodeArena).GetMethod(nameof(Recovered_IdentityNodeArena.Recovered_CreateNodeAt4d8482))!;
            Check(method.ReturnType==t);
            var il=ReadIl(method);var publications=il.Select((v,i)=>(v,i)).Where(x=>x.v.Call?.Name=="AddLast").ToArray();
            Check(publications.Length==1);
            var call=publications[0].v.Call!;
            Check(call.GetParameters().Single().ParameterType==typeof(LinkedListNode<Recovered_IdentityRegistryNode>),"existing preallocated link overload");
            RequireAllocationFreeTail(il.Skip(publications[0].i+1),[]);
        });
        Run("actual fixed 40-byte backing carries only eight source-known pair bytes",()=>{
            using var arena=new Recovered_IdentityNodeArena(new(40,40,1));using var node=Make(arena,0x89abcdef,unchecked((int)0xfedcba98));
            Check(node.CurrentPair==new Recovered_IdentityIndexPair(0x89abcdef,unchecked((int)0xfedcba98)));Check(node.CopyCurrentPairBytes().SequenceEqual(new byte[]{0xef,0xcd,0xab,0x89,0x98,0xba,0xdc,0xfe}));var a=node.CopySourceByteObservations();Check(a.Length==40);Check(a.Take(32).All(b=>b is null));Check(a.Skip(32).All(b=>b is not null));
            var raw=(byte[])typeof(Recovered_IdentityRegistryNode).GetField("storage",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(node)!;Check(raw.Length==40,"actual owned storage extent");
        });
        Run("unsigned key and signed mapped bits survive all boundaries and zero",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var n=Make(a,0,0);
            foreach(uint key in new uint[]{0,1,0x7ff,0x800,0x7fffffff,0x80000000,uint.MaxValue})foreach(int value in new[]{int.MinValue,-1,0,1,int.MaxValue}){
                n.Recovered_CopyPairAt4d86c8(new(key,value));Check(n.CurrentPair==new Recovered_IdentityIndexPair(key,value));Check(n.CopySourceByteObservations().Take(32).All(x=>x is null));
            }
        });
        Run("all first32 physical observations remain unknown even if backing was nonzero",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var n=Make(a,7,8);var raw=(byte[])typeof(Recovered_IdentityRegistryNode).GetField("storage",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(n)!;
            for(int seed=0;seed<256;seed++){
                for(int i=0;i<32;i++)raw[i]=unchecked((byte)(seed+i));var before=raw.Take(32).ToArray();n.Recovered_CopyPairAt4d86c8(new((uint)seed,-seed));Check(before.SequenceEqual(raw.Take(32)));Check(n.CopySourceByteObservations().Take(32).All(b=>b is null));
            }
        });
        Run("owned copies and immutable constructor history never alias current pair storage",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var n=Make(a,5,6);var bytes=n.CopyCurrentPairBytes();bytes[0]=77;var facts=n.CopySourceByteObservations();facts[32]=88;Check(n.CurrentPair.Key==5);var h=n.CopyNormalConstructionHistory();h[0]=default;Check(n.CopyNormalConstructionHistory()[0].SourceSite==0x4d875a);
            n.Recovered_CopyPairAt4d86c8(new(9,10));Check(n.ConstructorPairHistory==new Recovered_IdentityIndexPair(5,6));Check(n.CurrentPair==new Recovered_IdentityIndexPair(9,10));
        });
        Run("distinct same-key nodes are actual independent pre-link storage not registry entries",()=>{
            using var a=new Recovered_IdentityNodeArena(new(80,80,2));using var n=Make(a,1,2);using var m=Make(a,1,3);Check(!ReferenceEquals(n,m));n.Recovered_CopyPairAt4d86c8(new(1,4));Check(n.CurrentPair.MappedValue==4&&m.CurrentPair.MappedValue==3);Check(a.ReadAccounting().LiveNodes==2);
        });
        Run("caller mapped-value DWORD overwrites only value and retains actual node and key",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var n=Make(a,uint.MaxValue,0);var original=n;
            foreach(int value in new[]{int.MinValue,-1,0,1,int.MaxValue}){
                var before=n.CopySourceByteObservations();n.Recovered_StoreMappedValueAt4caaf3(value);Check(ReferenceEquals(n,original));Check(n.CurrentPair==new Recovered_IdentityIndexPair(uint.MaxValue,value));Check(before.Take(36).SequenceEqual(n.CopySourceByteObservations().Take(36)));Check(n.ConstructorPairHistory.MappedValue==0);
            }
        });
        Run("normal release records pair then allocator destruction before managed release",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));var n=Make(a,1,2);Check(n.CopyNormalReleaseHistory().Length==0);n.Dispose();var h=n.CopyNormalReleaseHistory();Check(h.Select(x=>x.SourceSite).SequenceEqual(new[]{0x4d6db6,0x4d6de3,0x4d860d}));Check(a.ReadAccounting()==new Recovered_IdentityNodeAccounting(1,1,40,40,0,0));Check(n.ConstructorPairHistory==new Recovered_IdentityIndexPair(1,2));
        });
        Run("wrong-owner duplicate release and use-after-release are explicit NEW errors",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var b=new Recovered_IdentityNodeArena(new(40,40,1));var n=Make(a,1,2);Throws<InvalidOperationException>(()=>b.Recovered_ReleaseNodeAt4d6d7e(n));Check(n.CurrentPair.Key==1);n.Dispose();Throws<ObjectDisposedException>(()=>n.Dispose());Throws<ObjectDisposedException>(()=>{_ = n.CurrentPair;});Throws<ObjectDisposedException>(()=>n.CopyCurrentPairBytes());Throws<ObjectDisposedException>(()=>n.CopySourceByteObservations());Throws<ObjectDisposedException>(()=>n.Recovered_CopyPairAt4d86c8(new(2,3)));Throws<ObjectDisposedException>(()=>n.Recovered_StoreMappedValueAt4caaf3(4));
        });
        Run("logical cumulative peak and live counts are distinct and exclude CLR metadata",()=>{
            using var a=new Recovered_IdentityNodeArena(new(80,120,3));var n=Make(a,1,1);var m=Make(a,2,2);Check(a.ReadAccounting()==new Recovered_IdentityNodeAccounting(2,2,80,80,80,2));n.Dispose();using var q=Make(a,3,3);Check(a.ReadAccounting()==new Recovered_IdentityNodeAccounting(3,3,120,80,80,2));m.Dispose();Check(a.ReadAccounting().LiveLogicalBytes==40);
        });
        Run("39/40-byte and request-count boundaries fail before node publication",()=>{
            foreach(var limits in new[]{new Recovered_IdentityNodeLimits(39,40,1),new(40,39,1),new(40,40,0),new(0,0,0)}){
                using var a=new Recovered_IdentityNodeArena(limits);var r=a.Recovered_CreateNodeAt4d8482(new(1,2));Check(r.Node is null&&r.NewFailure is not null);Check(a.ReadAccounting().SuccessfulRequests==0&&a.ReadAccounting().LiveLogicalBytes==0);
            }
            using var ok=new Recovered_IdentityNodeArena(new(40,40,1));using var n=Make(ok,1,2);Check(ok.ReadAccounting().LiveLogicalBytes==40);
        });
        Run("all four deterministic request failures keep prior live nodes valid and retry safely",()=>{
            for(int fail=1;fail<=4;fail++){
                using var a=new Recovered_IdentityNodeArena(new(200,200,5,fail));var nodes=new List<Recovered_IdentityRegistryNode>();
                for(int i=1;i<=5;i++){
                    var r=a.Recovered_CreateNodeAt4d8482(new((uint)i,i));if(i==fail)Check(r.Node is null&&r.NewFailure is not null);else{Check(r.NewFailure is null&&r.Node is not null);nodes.Add(r.Node!);}foreach(var n in nodes)Check(n.CurrentPair.Key==(uint)n.CurrentPair.MappedValue);
                }
                Check(a.ReadAccounting()==new Recovered_IdentityNodeAccounting(5,4,160,160,160,4));foreach(var n in nodes)n.Dispose();Check(a.ReadAccounting().LiveNodes==0);
            }
        });
        Run("live-budget failure consumes only a NEW attempt and release permits another request",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,80,3));var n=Make(a,1,1);var failed=a.Recovered_CreateNodeAt4d8482(new(2,2));Check(failed.Node is null&&failed.NewFailure is not null);Check(a.ReadAccounting().LiveLogicalBytes==40);n.Dispose();using var m=Make(a,3,3);Check(a.ReadAccounting()==new Recovered_IdentityNodeAccounting(3,2,80,40,40,1));
        });
        Run("NEW owner disposal releases all live nodes without inventing tree unlink",()=>{
            var a=new Recovered_IdentityNodeArena(new(120,120,3));var nodes=Enumerable.Range(0,3).Select(i=>Make(a,(uint)i,i)).ToArray();a.Dispose();Check(a.ReadAccounting().LiveNodes==0&&a.ReadAccounting().LiveLogicalBytes==0);foreach(var n in nodes){Check(n.CopyNormalReleaseHistory().Length==3);Throws<ObjectDisposedException>(()=>{_ = n.CurrentPair;});}Throws<ObjectDisposedException>(()=>a.Dispose());Throws<ObjectDisposedException>(()=>a.Recovered_CreateNodeAt4d8482(new(0,0)));
        });
        Run("invalid NEW policies reject before allocating or granting ownership",()=>{
            foreach(var limits in new[]{new Recovered_IdentityNodeLimits(-1,40,1),new(40,-1,1),new(40,40,-1),new(163841,40,1),new(40,40000001,1),new(40,40,1000001),new(40,40,1,2),new(40,40,1,-1)})Throws<ArgumentOutOfRangeException>(()=>new Recovered_IdentityNodeArena(limits));Throws<ArgumentNullException>(()=>new Recovered_IdentityNodeArena(null!));
        });
        Run("real held NPC identity can supply key while registry publication remains absent",()=>{
            using var root=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c().State!;root.Recovered_SetupIndexAt5ae3ee(7);root.Recovered_StoreIdentityAt4d4878(10001);var before=root.CopyCurrentRange(0,0x1a30);
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var node=Make(a,root.CurrentIdentityAt08,0);Check(node.CurrentPair==new Recovered_IdentityIndexPair(10001,0));Check(root.CurrentIndexAt0c==7);Check(before.SequenceEqual(root.CopyCurrentRange(0,0x1a30)));Check(node.CopySourceByteObservations().Take(32).All(b=>b is null));
        });
        Run("10000 random pair copies keep every input bit and all link bytes unknown",()=>{
            using var a=new Recovered_IdentityNodeArena(new(40,40,1));using var n=Make(a,0,0);var r=new Random(4349);
            for(int i=0;i<10000;i++){var pair=new Recovered_IdentityIndexPair((uint)r.NextInt64(0,1L<<32),unchecked((int)r.NextInt64(0,1L<<32)));n.Recovered_CopyPairAt4d86c8(pair);Check(n.CurrentPair==pair);var bytes=n.CopyCurrentPairBytes();for(int j=0;j<4;j++){Check(bytes[j]==unchecked((byte)(pair.Key>>(j*8))));Check(bytes[j+4]==unchecked((byte)(unchecked((uint)pair.MappedValue)>>(j*8))));}Check(n.CopySourceByteObservations().Take(32).All(x=>x is null));}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
