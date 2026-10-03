using System.Reflection;
using System.Reflection.Emit;
using Jianxia2.Server.GS.Actors;
using Tree=Jianxia2.Server.GS.Actors.Recovered_IdentityRegistry;
static class Program
{
    static long checks;static int cases;
    static void Check(bool b,string why="assertion"){checks++;if(!b)throw new Exception(why);}
    static void Run(string name,Action body){body();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action action)where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static Tree New(int n,int fail=0)=>Tree.Recovered_ConstructAt4d4e8a(new(n*40,n*40,n,fail));
    static Tree.Entry Add(Tree tree,uint key){var r=tree.Recovered_GetOrInsertAt4d4c58(key);Check(r.NewFailure is null&&r.Entry is not null);return r.Entry!;}
    static List<uint> Validate(Tree t)
    {
        var h=t.ReadCurrentHeader();var seen=new HashSet<Tree.Entry>();var keys=new List<uint>();
        int Walk(Tree.Entry? n,Tree.Position parent,ulong lo,ulong hi){
            if(n is null)return 1;Check(seen.Add(n),"no cycles or duplicate nodes");
            var v=n.CurrentPair;var l=n.ReadManagedLinks();Check(ReferenceEquals(l.Parent,parent));Check(v.Key>=lo&&v.Key<hi,"uint ordering");
            if(l.NewManagedIsRed){Check(l.Left is null||!l.Left.ReadManagedLinks().NewManagedIsRed);Check(l.Right is null||!l.Right.ReadManagedLinks().NewManagedIsRed);}
            int a=Walk(l.Left,n,lo,v.Key);keys.Add(v.Key);int b=Walk(l.Right,n,(ulong)v.Key+1,hi);Check(a==b,"equal black height");return a+(l.NewManagedIsRed?0:1);
        }
        if(h.Root is not null)Check(!h.Root.ReadManagedLinks().NewManagedIsRed,"black root");
        Walk(h.Root,t.EndSentinel,0,1UL<<32);Check((ulong)keys.Count==h.Count);Check(t.ReadAccounting().LiveNodes==keys.Count);Check(t.ReadAccounting().LiveLogicalBytes==keys.Count*40);
        Check(h.SourceHeaderColor==0);if(keys.Count==0){Check(ReferenceEquals(h.Leftmost,t.EndSentinel));Check(ReferenceEquals(h.Rightmost,t.EndSentinel));}
        else {Check(((Tree.Entry)h.Leftmost).CurrentPair.Key==keys[0]);Check(((Tree.Entry)h.Rightmost).CurrentPair.Key==keys[^1]);}
        return keys;
    }
    static IEnumerable<uint[]> Permutations(uint[] values,int index=0){
        if(index==values.Length){yield return values.ToArray();yield break;}
        for(int i=index;i<values.Length;i++){(values[index],values[i])=(values[i],values[index]);foreach(var p in Permutations(values,index+1))yield return p;(values[index],values[i])=(values[i],values[index]);}
    }
    static List<(OpCode Op,MemberInfo? Member)> Il(MethodBase method){
        var codes=typeof(OpCodes).GetFields(BindingFlags.Static|BindingFlags.Public).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(x=>unchecked((ushort)x.Value));
        var bytes=method.GetMethodBody()!.GetILAsByteArray()!;var result=new List<(OpCode,MemberInfo?)>();
        for(int p=0;p<bytes.Length;){ushort n=bytes[p++];if(n==0xfe)n=(ushort)(0xfe00|bytes[p++]);var op=codes[n];MemberInfo? member=null;
            if(op.OperandType is OperandType.InlineMethod or OperandType.InlineField)member=method.Module.ResolveMember(BitConverter.ToInt32(bytes,p));
            int size=op.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(bytes,p),_=>4};p+=size;result.Add((op,member));}
        return result;
    }
    static int Main(){
        Run("actual fresh sentinel nine stores and bounded unwritten header bytes",()=>{
            using var t=New(0);Validate(t);var h=t.ConstructorHeaderHistory;Check(h.Root is null&&h.Count==0);Check(ReferenceEquals(h.Leftmost,t.EndSentinel)&&ReferenceEquals(h.Rightmost,t.EndSentinel));
            Check(t.CopyConstructorStores().Select(x=>x.Site).SequenceEqual(new[]{0x4d6ce3,0x4d6cee,0x4d6cfa,0x4d6d06,0x4d6d12,0x4d7d84,0x4d7d8f,0x4d7da3,0x4d7db3}));
            Check(t.CopySourceUnwrittenHeaderOffsets().SequenceEqual(new[]{0,1,2,3,4,5,6,7,12,13,14,15}));Check(ReferenceEquals(t.Recovered_LowerBoundAt4d65dc(0),t.EndSentinel));Check(ReferenceEquals(t.Recovered_LowerBoundAt4d65dc(uint.MaxValue),t.EndSentinel));
        });
        Run("unsigned key extremes and signed mapped-value bits are separate",()=>{
            using var t=New(7);uint[] keys=[uint.MaxValue,0,0x80000000,0x7fffffff,1,0x7ff,0x800];foreach(uint key in keys){var n=Add(t,key);Check(n.CurrentPair.MappedValue==0);foreach(int v in new[]{int.MinValue,-1,0,1,int.MaxValue}){t.Recovered_StoreMappedValueAt4caaf3(n,v);Check(n.CurrentPair==new Recovered_IdentityIndexPair(key,v));}}
            Check(Validate(t).SequenceEqual(keys.Order()));
        });
        Run("duplicate key reuses exact node without allocation or mapped-value first-wins",()=>{
            using var t=New(1);var a=t.New_MapObservedIdentityToIndex(7,19);var before=t.ReadAccounting();var b=t.Recovered_GetOrInsertAt4d4c58(7);Check(!b.Inserted&&b.NewFailure is null);Check(ReferenceEquals(a.Entry,b.Entry));Check(b.Entry!.CurrentPair.MappedValue==19);Check(t.ReadAccounting()==before);
            var c=t.New_MapObservedIdentityToIndex(7,-3);Check(ReferenceEquals(a.Entry,c.Entry));Check(c.Entry!.CurrentPair.MappedValue==-3);Check(t.ReadCurrentHeader().Count==1);Check(t.ReadAccounting()==before);Check(t.LastOperation.MappedStoreSite==0x4caaf3&&t.LastOperation.CountStoreSite==0);
        });
        Run("source lower-bound candidate is unsigned first-greater-or-equal or same sentinel",()=>{
            using var t=New(5);uint[] keys=[0,5,100,0x80000000,uint.MaxValue];foreach(var key in keys)Add(t,key);
            foreach(uint q in new uint[]{0,1,4,5,6,99,100,101,0x7fffffff,0x80000000,0xfffffffe,uint.MaxValue}){uint expected=keys.First(k=>k>=q);Check(((Tree.Entry)t.Recovered_LowerBoundAt4d65dc(q)).CurrentPair.Key==expected);}
            using var s=New(1);Add(s,3);Check(ReferenceEquals(s.Recovered_LowerBoundAt4d65dc(4),s.EndSentinel));
        });
        Run("all 720 permutations preserve actual red-black order and identity each insert",()=>{
            foreach(var order in Permutations([0,1,2,0x7fffffff,0x80000000,uint.MaxValue])){using var t=New(6);var refs=new Dictionary<uint,Tree.Entry>();foreach(uint key in order){refs[key]=Add(t,key);Validate(t);foreach(var old in refs)Check(ReferenceEquals(old.Value,t.Recovered_LowerBoundAt4d65dc(old.Key)));}}
        });
        Run("ascending descending and alternating insertion reach bounded actual capacity",()=>{
            foreach(int mode in new[]{0,1,2}){using var t=New(4096);for(int i=0;i<4096;i++){uint key=(uint)(mode==0?i:mode==1?4095-i:i%2==0?i/2:4095-i/2);Add(t,key);if(i%128==0)Validate(t);}Check(Validate(t).Count==4096);var before=t.ReadCurrentHeader();var r=t.Recovered_GetOrInsertAt4d4c58(uint.MaxValue);Check(r.Entry is null&&r.NewFailure is not null);Check(t.ReadCurrentHeader()==before);}
        });
        Run("sixteen randomized tree and sorted-map oracles maintain current values",()=>{
            for(int seed=0;seed<16;seed++){using var t=New(1000);var random=new Random(seed);var oracle=new SortedDictionary<uint,int>();var refs=new Dictionary<uint,Tree.Entry>();
                for(int i=0;i<1000;i++){uint key=i%3==0?(uint)random.Next(50):(uint)random.NextInt64(1L<<32);int value=unchecked((int)random.NextInt64(1L<<32));var r=t.New_MapObservedIdentityToIndex(key,value);Check(r.NewFailure is null);if(refs.TryGetValue(key,out var old))Check(ReferenceEquals(old,r.Entry));else refs.Add(key,r.Entry!);oracle[key]=value;if(i%31==0)Check(Validate(t).SequenceEqual(oracle.Keys));}
                Check(Validate(t).SequenceEqual(oracle.Keys));foreach(var (k,v) in oracle)Check(((Tree.Entry)t.Recovered_LowerBoundAt4d65dc(k)).CurrentPair.MappedValue==v);
            }
        });
        Run("every failed allocation ordinal preserves existing tree and count then retries",()=>{
            for(int fail=1;fail<=12;fail++){using var t=New(13,fail);var keys=new List<uint>();for(uint i=1;i<=13;i++){var before=t.ReadCurrentHeader();var old=Validate(t);var r=t.New_MapObservedIdentityToIndex(i,(int)i);
                if(i==fail){Check(r.Entry is null&&!r.Inserted&&r.NewFailure is not null);Check(before==t.ReadCurrentHeader());Check(t.LastOperation.AllocationSite==0&&t.LastOperation.MappedStoreSite==0);}else{Check(r.Entry is not null&&r.Inserted);keys.Add(i);}Check(Validate(t).SequenceEqual(keys));foreach(uint k in old)Check(((Tree.Entry)t.Recovered_LowerBoundAt4d65dc(k)).CurrentPair.MappedValue==(int)k);}
                Check(t.ReadAccounting().SuccessfulRequests==12);}
        });
        Run("byte and request budgets including zero reject without synthetic success",()=>{
            foreach(var limits in new[]{new Recovered_IdentityNodeLimits(39,40,1),new(40,39,1),new(40,40,0),new(0,0,0)}){using var t=Tree.Recovered_ConstructAt4d4e8a(limits);var r=t.New_MapObservedIdentityToIndex(0,7);Check(r.Entry is null&&r.NewFailure is not null);Validate(t);Check(t.ReadAccounting().LiveLogicalBytes==0);}
            using var ok=New(1);Check(Add(ok,0).CurrentPair.MappedValue==0);Check(ok.ReadAccounting().LiveLogicalBytes==40);
        });
        Run("normal destruction is right subtree current then left with real releases",()=>{
            var t=New(200);var refs=new List<Tree.Entry>();for(uint i=0;i<200;i++)refs.Add(Add(t,(i*37)%200));var expected=Validate(t).AsEnumerable().Reverse().ToArray();var history=t.ConstructorHeaderHistory;t.Dispose();Check(t.CopyNormalReleaseOrder().SequenceEqual(expected));Check(t.ReadAccounting().LiveNodes==0&&t.ReadAccounting().LiveLogicalBytes==0);Check(t.ReadAccounting().CumulativeLogicalBytes==8000);Check(t.ConstructorHeaderHistory==history);
            foreach(var n in refs){Throws<ObjectDisposedException>(()=>{_=n.CurrentPair;});Throws<ObjectDisposedException>(()=>n.ReadManagedLinks());Throws<ObjectDisposedException>(()=>n.CopySourceStorageObservations());}Throws<ObjectDisposedException>(()=>t.Dispose());Throws<ObjectDisposedException>(()=>t.Recovered_GetOrInsertAt4d4c58(1));Throws<ObjectDisposedException>(()=>t.Recovered_LowerBoundAt4d65dc(1));Throws<ObjectDisposedException>(()=>t.ReadCurrentHeader());
        });
        Run("wrong-owner writes reject before touching either tree",()=>{
            using var a=New(1);using var b=New(1);var n=Add(a,1);var m=Add(b,1);Throws<InvalidOperationException>(()=>b.Recovered_StoreMappedValueAt4caaf3(n,7));Check(n.CurrentPair.MappedValue==0&&m.CurrentPair.MappedValue==0);Throws<ArgumentNullException>(()=>a.Recovered_StoreMappedValueAt4caaf3(null!,1));Validate(a);Validate(b);
        });
        Run("owned observations keep current storage unknown prefix and historical constructor",()=>{
            using var t=New(1);var history=t.ConstructorHeaderHistory;var n=Add(t,9);var bytes=n.CopySourceStorageObservations();Check(bytes.Take(32).All(x=>x is null));Check(bytes.Skip(32).All(x=>x is not null));bytes[32]=0;Check(n.CurrentPair.Key==9);var stores=t.CopyConstructorStores();stores[0]=default;Check(t.CopyConstructorStores()[0].Site==0x4d6ce3);Check(t.ConstructorHeaderHistory==history);Check(history.Root is null&&history.Count==0);
        });
        Run("bounded milestone order allocates balances increments then caller stores",()=>{
            using var t=New(1);var r=t.New_MapObservedIdentityToIndex(2,3);var op=t.LastOperation;Check(op==new Recovered_RegistryOperation(2,Recovered_RegistryStage.MappedValueStored,true,0x4d797a,0x4d799c,0x4d79b1,0x4caaf3));
            for(int i=0;i<10000;i++)t.New_MapObservedIdentityToIndex(2,i);Check(t.LastOperation.Inserted==false);Check(t.ReadAccounting().AttemptedRequests==1);Check(r.Entry!.CurrentPair.MappedValue==9999);
        });
        Run("same actual held NPC maps current identity and index without mutating root",()=>{
            using var root=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c().State!;root.Recovered_SetupIndexAt5ae3ee(37);root.Recovered_StoreIdentityAt4d4878(uint.MaxValue);root.Recovered_EnterHeartbeatAt5aa094(1);var before=root.CopyCurrentRange(0,0x1a30);var facts=root.CopyInitializationFacts();
            using var t=New(2);var r=t.New_MapObservedIdentityToIndex(root.CurrentIdentityAt08,root.CurrentIndexAt0c);Check(r.Entry!.CurrentPair==new Recovered_IdentityIndexPair(uint.MaxValue,37));root.Recovered_SetupIndexAt5ae3ee(-7);var again=t.New_MapObservedIdentityToIndex(root.CurrentIdentityAt08,root.CurrentIndexAt0c);Check(ReferenceEquals(r.Entry,again.Entry)&&again.Entry!.CurrentPair.MappedValue==-7);Check(facts.SequenceEqual(root.CopyInitializationFacts()));root.Recovered_SetupIndexAt5ae3ee(37);Check(before.SequenceEqual(root.CopyCurrentRange(0,0x1a30)));root.Recovered_StoreIdentityAt4d4878(0);Check(t.New_MapObservedIdentityToIndex(root.CurrentIdentityAt08,37).Entry!.CurrentPair.Key==0);Validate(t);
        });
        Run("same actual compact held NPC maps current identity and index without mutating root",()=>{
            using var root=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State!;root.Recovered_SetupIndexAt5ae3ee(37);root.Recovered_StoreIdentityAt4d4878(uint.MaxValue);root.Recovered_EnterHeartbeatAt5aa094(1);var before=root.CopyCurrentRange(0,0x1a30);var facts=root.CopyInitializationFacts();
            using var t=New(2);var r=t.New_MapObservedIdentityToIndex(root.CurrentIdentityAt08,root.CurrentIndexAt0c);Check(r.Entry!.CurrentPair==new Recovered_IdentityIndexPair(uint.MaxValue,37));root.Recovered_SetupIndexAt5ae3ee(-7);var again=t.New_MapObservedIdentityToIndex(root.CurrentIdentityAt08,root.CurrentIndexAt0c);Check(ReferenceEquals(r.Entry,again.Entry)&&again.Entry!.CurrentPair.MappedValue==-7);Check(facts.SequenceEqual(root.CopyInitializationFacts()));root.Recovered_SetupIndexAt5ae3ee(37);Check(before.SequenceEqual(root.CopyCurrentRange(0,0x1a30)));root.Recovered_StoreIdentityAt4d4878(0);Check(t.New_MapObservedIdentityToIndex(root.CurrentIdentityAt08,37).Entry!.CurrentPair.Key==0);Validate(t);
        });
        Run("invalid constructor limits and empty cleanup have no usable partial tree",()=>{
            foreach(var limits in new[]{new Recovered_IdentityNodeLimits(-1,40,1),new(40,-1,1),new(40,40,-1),new(163841,40,1),new(40,40000001,1),new(40,40,1000001),new(40,40,1,2)})Throws<ArgumentOutOfRangeException>(()=>Tree.Recovered_ConstructAt4d4e8a(limits));
            Throws<ArgumentNullException>(()=>Tree.Recovered_ConstructAt4d4e8a(null!));var empty=New(0);empty.Dispose();Check(empty.CopyNormalReleaseOrder().Length==0);Check(empty.ReadAccounting().LiveNodes==0);Throws<ObjectDisposedException>(()=>empty.EndSentinel.ToString());
        });
        Run("public linked entry has no key setter raw storage disposal or external constructor",()=>{
            Check(typeof(Tree.Entry).GetConstructors().Length==0);Check(typeof(Tree.Entry).GetFields().Length==0);Check(!typeof(IDisposable).IsAssignableFrom(typeof(Tree.Entry)));Check(typeof(Tree.Entry).GetProperties().All(p=>p.SetMethod is null));Check(typeof(Tree.Entry).GetMethods().All(m=>m.ReturnType!=typeof(Recovered_IdentityRegistryNode)));Check(typeof(Recovered_RegistryResult).IsValueType);
        });
        Run("emitted balance and publication paths have no required reference allocation",()=>{
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;foreach(string name in new[]{"NewInsertAndRebalance","RotateLeft","RotateRight"})foreach(var (op,m) in Il(typeof(Tree).GetMethod(name,flags)!)){Check(op!=OpCodes.Newarr&&op!=OpCodes.Box&&op!=OpCodes.Calli);if(op==OpCodes.Newobj)Check(((MethodBase)m!).DeclaringType!.IsValueType);}
            var body=Il(typeof(Tree).GetMethod(nameof(Tree.Recovered_GetOrInsertAt4d4c58))!);int allocated=body.FindIndex(x=>x.Member?.Name=="Recovered_CreateNodeAt4d8482");int balanced=body.FindIndex(x=>x.Member?.Name=="NewInsertAndRebalance");int counted=body.FindIndex(x=>x.Op==OpCodes.Stfld&&x.Member?.Name=="count");Check(allocated>=0&&balanced>allocated&&counted>balanced);
            foreach(var (op,m) in body.Skip(allocated+1)){Check(op!=OpCodes.Newarr&&op!=OpCodes.Box&&op!=OpCodes.Calli);if(op==OpCodes.Newobj)Check(((MethodBase)m!).DeclaringType!.IsValueType);}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
