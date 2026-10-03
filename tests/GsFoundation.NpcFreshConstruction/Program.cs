using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
    static int cases;static long checks;
    static void Check(bool x,string why="assertion"){checks++;if(!x)throw new Exception(why);}
    static void Run(string n,Action a){a();cases++;Console.WriteLine("PASS "+n);}
    static void Throws<T>(Action a) where T:Exception {try{a();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static Recovered_NpcFreshConstruction Fresh(){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c();Check(r.NewFailure is null,r.NewFailure??"");return r.State??throw new Exception("No root");}
    static Recovered_NpcCurrentByte[] Oracle(JsonElement writes)
    {
        var a=Enumerable.Range(0,0x1a30).Select(i=>new Recovered_NpcCurrentByte(i,false,null,null,null)).ToArray();
        foreach(var w in writes.EnumerateArray())
        {
            int o=w.GetProperty("offset").GetInt32(),n=w.GetProperty("width").GetInt32();var v=w.GetProperty("value");
            string tag=v.ValueKind==JsonValueKind.Array?v[0].GetString()!:"scalar";ulong val=v.ValueKind==JsonValueKind.Array?v[1].GetUInt64():v.GetUInt64();
            for(int i=0;i<n;i++)a[o+i]=tag is "scalar" or "fill"?new(o+i,true,tag=="fill"?unchecked((byte)val):i<8?unchecked((byte)(val>>(8*i))):(byte)0,null,null):new(o+i,true,null,tag,val);
        }
        return a;
    }
    static int Main()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"root-contract.json")));
        var proof=doc.RootElement.GetProperty("proof");var writes=proof.GetProperty("writes");var oracle=Oracle(writes);
        Run("full local normal constructor and both owner bindings complete before publication",()=>{
            using var x=Fresh();Check(x.CurrentVirtualType=="KNpc");Check(x.CurrentIdentityAt08==0&&x.CurrentIndexAt0c==0&&x.CurrentKindAt15c==0&&x.CurrentFrameStampAt18e8==0);
            Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x)&&ReferenceEquals(x.CurrentChild1240.OwnerAtA8,x));Check(x.CurrentEf8.PointerAtA8IsNull&&x.CurrentEf8.PointerAtB0IsNull);
            Check(x.ReadKnownDword(0x14c8)==0&&x.ReadKnownDword(0x164)==0&&x.ReadKnownDword(0x168)==0);Check(x.CopyCurrentRange(0x1925,1)[0].Value==0);
        });
        Run("714 ordered source stores and explicitly marked final facts match decoded proof",()=>{
            using var x=Fresh();var a=x.CopyInitializationFacts();Check(a.Length==714&&writes.GetArrayLength()==714);
            for(int i=0;i<a.Length;i++){var w=writes[i];var v=w.GetProperty("value");string tag=v.ValueKind==JsonValueKind.Array?v[0].GetString()!:"scalar";ulong val=v.ValueKind==JsonValueKind.Array?v[1].GetUInt64():v.GetUInt64();Check(a[i].SourceSite==w.GetProperty("site").GetInt32());Check(a[i].Offset==w.GetProperty("offset").GetInt32());Check(a[i].Width==w.GetProperty("width").GetInt32());Check(a[i].Kind==tag&&a[i].Value==val);}
            Check(a.Count(w=>w.SourceSite==0x58af20)==20,"EF8 final summaries must not be relabeled instruction stores");
        });
        Run("all 6704 current byte facts and 1353 unknown bytes match independent oracle",()=>{
            using var x=Fresh();var a=x.CopyCurrentRange(0,0x1a30);for(int i=0;i<a.Length;i++)Check(a[i]==oracle[i],"offset "+i);
            Check(a.Count(b=>!b.IsKnown)==1353);Check(a.Where(b=>!b.IsKnown).All(b=>b.Value is null&&b.ReferenceTag is null));
            Check(a.Where(b=>b.ReferenceTag is not null).All(b=>b.Value is null));
        });
        Run("constructor history distinguishes unknown identity stamp and owners from current state",()=>{
            using var x=Fresh();var pre=x.CopyPreResetConstructorHistory();Check(!pre[8].IsKnown&&!pre[0x18e8].IsKnown&&!pre[0xfb0].IsKnown&&!pre[0x12e8].IsKnown);
            Check(pre[0].ReferenceTag=="symbol:_ZTV4KNpc");Check(x.CopyConstructorHistory(0)[0].ReferenceTag=="symbol:_ZTV10KCharacter");
            Check(x.CopyConstructorHistory(0xef8)[0xb8].IsKnown==false);Check(x.CopyConstructorHistory(0x1240).Length==0xa2);
            Check(x.ReadKnownDword(0x1c0+0x2f8)==10&&pre[0x1c0+0x2f8].Value==0);
            Check(x.CurrentFrameStampAt18e8==0&&ReferenceEquals(x.CurrentEf8.OwnerAtB8,x));
        });
        Run("same actual attribute instance and all container identities survive delayed reset",()=>{
            using var x=Fresh();var a=x.ActualAttributeForTests;Check(x.SameAttributeForTests);
            foreach(var (o,t) in a.Before.Trees){Check(ReferenceEquals(t,a.After.Trees[o]));Check(ReferenceEquals(x.ResolveHeldAddressForTests("npc",(ulong)(0x1c0+o+8)),t.HeaderAt08));}
            foreach(var (o,v) in a.Before.Vectors)Check(ReferenceEquals(v,a.After.Vectors[o]));
            foreach(var (o,l) in a.Before.IntrusiveLists){Check(ReferenceEquals(l,a.After.IntrusiveLists[o]));Check(ReferenceEquals(x.ResolveHeldAddressForTests("npc",(ulong)(0x1c0+o)),l.HeadAt00));Check(l.Recovered_FirstAt4f23a8() is null);}
            Check(ReferenceEquals(a.Before.EventChildAtA70,a.After.EventChildAtA70));Check(ReferenceEquals(a.Before.CircularHeaderAt890,a.After.CircularHeaderAt890));
        });
        Run("held EF8 map and node storage survive post-reset initialization with unknown payload",()=>{
            using var x=Fresh();var e=x.ActualEf8ForTests;
            foreach(var h in new[]{e.HeldHeaderAtC0,e.HeldHeaderAt110}){
                Check(ReferenceEquals(h.StartAt10.CurrentAt00.Region,h.FinishAt30.CurrentAt00.Region));Check(ReferenceEquals(h.StartAt10.MapPositionAt18.Region,h.FinishAt30.MapPositionAt18.Region));
                for(int slot=0;slot<8;slot++){var got=e.ReadMapSlot(h.MapAt00,slot);Check(got.IsKnown==(slot==3));if(slot==3)Check(ReferenceEquals(got.Node,h.StartAt10.CurrentAt00.Region));}
                foreach(var b in e.CopyNodeSourceObservations(h.StartAt10.CurrentAt00.Region))Check(b is null);
            }
            Check(x.CopyCurrentRange(0xef8+0x8a,1)[0].Value==100);Check(x.ReadKnownDword(0xef8+0x14)==uint.MaxValue);
            Check(e.CopySourceScalarObservations()[0xb8] is null,"private old observation is constructor history, not current owner");Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x));
        });
        Run("1240 held trees persist while authoritative typed owner becomes root",()=>{
            using var x=Fresh();var h=x.Actual1240ForTests;
            Check(ReferenceEquals(x.ResolveHeldAddressForTests("npc",0x1240+0x20),h.TreeAt18.HeaderAt08));Check(ReferenceEquals(x.ResolveHeldAddressForTests("npc",0x1240+0x50),h.TreeAt48.HeaderAt08));
            Check(ReferenceEquals(x.CurrentChild1240.OwnerAtA8,x));Check(x.CurrentChild1240.CopyCurrentBoundedFacts()[0xa8].ReferenceTag=="npc");
            Check(x.CurrentChild1240.CopyCurrentBoundedFacts().Skip(0xa2).Take(6).All(b=>!b.IsKnown));
        });
        Run("queue clear retains same actual backing without inventing known inactive slot bytes",()=>{
            using var x=Fresh();Check(x.ActualQueueForTests.OwnedRawQueue.Count==0&&x.ActualQueueForTests.OwnedRawQueue.RawHeadIndex==0);
            Check(x.CopyCurrentRange(0x144c,120).All(b=>!b.IsKnown));Check(x.CopyCurrentRange(0x14c4,2).All(b=>b.Value==0));
            Check(x.ActualQueueForTests.Recovered_CopyConstructorByteObservations().Take(120).All(b=>b is null));
        });
        Run("index backing still has all identity pairs after source count-only reset",()=>{
            using var x=Fresh();var bytes=x.CopyCurrentIndexBacking();Check(bytes.Length==512);
            for(int i=0;i<64;i++){Check(System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(i*8,4))==i);Check(System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(i*8+4,4))==i);}
            Check(x.ReadKnownDword(0x14d8+0x240)==64&&x.ReadKnownDword(0x14d8+0x244)==0);
        });
        Run("normal logical memory totals exclude CLR metadata and preserve native lifetime order",()=>{
            using var x=Fresh();Check(x.ReadManagedAccounting()==new Recovered_NpcMemoryAccounting(9,9,2776,1696,1644));
            var a=x.ActualEf8ForTests.NormalConstructionAudit.CopySourceMappedStorageEvents();Check(a.Length==12);Check(a.Count(e=>e.Action==Recovered_Ef8LifetimeAction.Allocate)==8);Check(a.Count(e=>e.Action==Recovered_Ef8LifetimeAction.NormalTemporaryRelease)==4);
        });
        Run("all nine deterministic request failures publish no root and release owned backing",()=>{
            for(int ordinal=1;ordinal<=9;ordinal++){
                var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(new(FailBeforeAllocationRequest:ordinal));Check(r.State is null&&r.NewFailure is not null);Check(r.Accounting.AttemptedRequests==ordinal);Check(r.Accounting.SuccessfulRequests==ordinal-1);Check(r.Accounting.LiveLogicalBytes==0);
                Check(r.Accounting.CumulativeLogicalBytes<=2776&&r.Accounting.PeakLogicalBytes<=1696);
            }
        });
        Run("request count, cumulative and peak budget boundaries reject before publication",()=>{
            foreach(int n in Enumerable.Range(0,9)){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(new(MaxAllocationRequests:n));Check(r.State is null&&r.NewFailure is not null&&r.Accounting.LiveLogicalBytes==0);}
            foreach(int n in new[]{0,63,64,567,568,1131,1132,1763,2263,2264,2775}){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(new(MaxCumulativeLogicalBytes:n));Check(r.State is null&&r.NewFailure is not null&&r.Accounting.LiveLogicalBytes==0);Check(r.Accounting.CumulativeLogicalBytes<=n);}
            foreach(int n in new[]{0,63,64,567,568,1131,1132,1643,1644,1695}){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(new(MaxLiveLogicalBytes:n));Check(r.State is null&&r.NewFailure is not null&&r.Accounting.LiveLogicalBytes==0);Check(r.Accounting.PeakLogicalBytes<=n);}
            using var x=Fresh();Check(x.ReadManagedAccounting().LiveLogicalBytes==1644);
        });
        Run("negative and excessive NEW policies are explicit argument errors",()=>{
            foreach(var p in new[]{new Recovered_NpcConstructionLimits(-1),new(10),new(MaxCumulativeLogicalBytes:-1),new(MaxCumulativeLogicalBytes:2777),new(MaxLiveLogicalBytes:-1),new(MaxLiveLogicalBytes:1697),new(FailBeforeAllocationRequest:-1),new(FailBeforeAllocationRequest:10)})Throws<ArgumentOutOfRangeException>(()=>Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(p));
        });
        Run("owned current and history snapshots cannot mutate actual current owners or storage",()=>{
            using var x=Fresh();var a=x.CopyCurrentRange(0,0x1a30);Array.Fill(a,default);Check(x.CopyCurrentRange(0,0x1a30).SequenceEqual(oracle));
            var h=x.CopyPreResetConstructorHistory();Array.Fill(h,default);Check(x.CopyPreResetConstructorHistory()[0].IsKnown);
            var old=x.CopyConstructorHistory(0xef8);Array.Fill(old,default);Check(x.CopyConstructorHistory(0xef8)[0xa8].Value==0);
            var w=x.CopyInitializationFacts();Array.Fill(w,default);Check(x.CopyInitializationFacts()[0].SourceSite!=0);
            var b=x.CopyCurrentIndexBacking();Array.Fill(b,(byte)255);Check(x.CopyCurrentIndexBacking()[0]==0);Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x));
        });
        Run("NEW disposal is separate and cannot be used as original destruction or reused reset",()=>{
            var x=Fresh();var pre=x.CopyPreResetConstructorHistory();var facts=x.CopyInitializationFacts();x.Dispose();Check(x.ReadManagedAccounting().LiveLogicalBytes==0);Check(x.ReadManagedAccounting().CumulativeLogicalBytes==2776);
            Check(x.CopyNewOwnerReleaseEvents().SequenceEqual(new[]{"NEW release 14d8 backing","NEW release held EF8 owned regions"}));Check(x.CopyInitializationFacts().SequenceEqual(facts));Check(x.CopyPreResetConstructorHistory().SequenceEqual(pre));
            Throws<ObjectDisposedException>(()=>x.Dispose());Throws<ObjectDisposedException>(()=>_ =x.CurrentEf8.OwnerAtB8);Throws<ObjectDisposedException>(()=>x.CopyCurrentIndexBacking());Throws<ObjectDisposedException>(()=>x.CopyCurrentRange(0,1));
        });
        Run("bounds and source-unknown fields remain fail-closed",()=>{
            using var x=Fresh();Throws<ArgumentOutOfRangeException>(()=>x.CopyCurrentRange(-1,1));Throws<ArgumentOutOfRangeException>(()=>x.CopyCurrentRange(0,0x1a31));Throws<ArgumentOutOfRangeException>(()=>x.ReadKnownDword(0x1a2d));Throws<ArgumentOutOfRangeException>(()=>x.CopyConstructorHistory(1));
            Throws<InvalidOperationException>(()=>x.ReadKnownDword(0));Throws<InvalidOperationException>(()=>x.ReadKnownDword(0x1928));
        });
        Run("public API has no freshness token, arbitrary callbacks or externally resumable builder",()=>{
            Check(typeof(Recovered_NpcFreshConstruction).GetConstructors().Length==0);Check(!typeof(Recovered_NpcFreshConstruction).GetProperties().Any(p=>p.SetMethod?.IsPublic==true));
            Check(typeof(Recovered_FreshAttributeReset).GetMethod("Recovered_ResetUnpublishedSameInstanceAt606ee2") is null);
            foreach(var m in typeof(Recovered_NpcFreshConstruction).GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static)){
                Check(!m.Name.Contains("Reset")||m.Name.Contains("History"));foreach(var p in m.GetParameters())Check(!typeof(Delegate).IsAssignableFrom(p.ParameterType)&&p.ParameterType!=typeof(Recovered_AttributeConstruction));
            }
        });
        Run("internal same-instance helper rejects nonempty state instead of inventing cleanup",()=>{
            var a=Recovered_AttributeConstruction.Recovered_ConstructAt60633c();var node=Jianxia2.Server.GS.IntrusiveLists.Recovered_KNode.Recovered_ConstructAt4b9cc6();
            a.IntrusiveLists[0xa98].Recovered_AppendAt4d4810(node);
            var method=typeof(Recovered_FreshAttributeReset).GetMethod("Recovered_ResetUnpublishedSameInstanceAt606ee2",BindingFlags.Static|BindingFlags.NonPublic)!;
            try{_ = method.Invoke(null,new object[]{a});throw new Exception("Unproved nonempty reset succeeded");}
            catch(TargetInvocationException e){Check(e.InnerException is InvalidOperationException);}
            Check(ReferenceEquals(a.IntrusiveLists[0xa98].Recovered_FirstAt4f23a8(),node));Check(a.IntrusiveLists[0xa98].ManagedCount==1);
        });
        Run("parallel private factories preserve distinct owners and held allocation identities",()=>{
            var roots=new Recovered_NpcFreshConstruction[12];Parallel.For(0,roots.Length,i=>roots[i]=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c().State!);
            Check(roots.All(x=>x is not null));Check(roots.Select(x=>x.ActualEf8ForTests.HeldHeaderAtC0.MapAt00).Distinct().Count()==12);
            foreach(var x in roots){Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x));Check(ReferenceEquals(x.CurrentChild1240.OwnerAtA8,x));x.Dispose();}
        });
        Run("separate roots retain independent current owner and physical container identity",()=>{
            using var a=Fresh();using var b=Fresh();Check(!ReferenceEquals(a.CurrentEf8.OwnerAtB8,b.CurrentEf8.OwnerAtB8));Check(!ReferenceEquals(a.ActualEf8ForTests.HeldHeaderAtC0.MapAt00,b.ActualEf8ForTests.HeldHeaderAtC0.MapAt00));
            foreach(var (o,t) in a.ActualAttributeForTests.Before.Trees)Check(!ReferenceEquals(t,b.ActualAttributeForTests.Before.Trees[o]));
        });
        Run("repeated full initialization preserves every current byte fact",()=>{
            for(int n=0;n<100;n++){using var x=Fresh();var a=x.CopyCurrentRange(0,0x1a30);for(int i=0;i<a.Length;i++)Check(a[i]==oracle[i]);Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x)&&ReferenceEquals(x.CurrentChild1240.OwnerAtA8,x));}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
