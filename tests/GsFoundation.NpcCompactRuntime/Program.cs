using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
    static long checks; static int cases;
    static readonly int[] ChildOffsets=[0,0x1c0,0xef8,0x1058,0x1228,0x1240,0x1388,0x144c,0x14d8,0x1928];
    static void Check(bool ok,string why="assertion"){checks++;if(!ok)throw new Exception(why);}
    static void Run(string name,Action action){action();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action action) where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static Recovered_NpcFreshConstruction Fresh(bool compact=true,Recovered_NpcConstructionLimits? limits=null)
    {var x=compact?Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c(limits):Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(limits);Check(x.NewFailure is null,x.NewFailure??"");return x.State??throw new Exception("No root");}
    static FieldInfo Field(string name)=>typeof(Recovered_NpcFreshConstruction).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(name);
    static void Inject(Recovered_NpcFreshConstruction x,Recovered_NpcCurrentByte fact)
    {if(Field("compactCurrent").GetValue(x) is New_CompactNpcFacts p)p.Write(fact.Offset,fact);else ((Recovered_NpcCurrentByte[])Field("current").GetValue(x)!)[fact.Offset]=fact;}
    static void SameCurrent(Recovered_NpcFreshConstruction a,Recovered_NpcFreshConstruction b)
    {var x=a.CopyCurrentRange(0,0x1a30);var y=b.CopyCurrentRange(0,0x1a30);for(int i=0;i<x.Length;i++)Check(x[i]==y[i],"current byte "+i);}
    static void SameHistory(Recovered_NpcFreshConstruction a,Recovered_NpcFreshConstruction b)
    {Check(a.CopyPreResetConstructorHistory().SequenceEqual(b.CopyPreResetConstructorHistory()));foreach(int o in ChildOffsets)Check(a.CopyConstructorHistory(o).SequenceEqual(b.CopyConstructorHistory(o)));Check(a.CopyInitializationFacts().SequenceEqual(b.CopyInitializationFacts()));}
    static long Collect(){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();return GC.GetTotalMemory(true);}
    static void Main(string[] args)
    {
        if(args is ["memory",..var sizes]){MemoryProbe.Run(sizes);return;}
        if(args is ["pool-memory",var blocks]){PoolMemory(int.Parse(blocks));return;}
        Run("packed cells preserve all256 scalar values unknownness and reference kinds",()=>{
            var s=new New_CompactNpcFacts(3);Check(!s.Read(0).IsKnown);
            for(int v=0;v<256;v++){s.Write(0,new(0,true,(byte)v,null,null));Check(s.Read(0)==new Recovered_NpcCurrentByte(0,true,(byte)v,null,null));}
            s.Write(1,new(1,true,null,"npc",0));s.Write(2,new(2,true,null,"ef8.held12.node",504));
            var h=s.Snapshot(0,3);s.Write(1,new(1,false,null,null,null));Check(!s.Read(1).IsKnown&&h.Read(1).ReferenceTag=="npc");
            s.Write(0,new(0,true,null,"symbol:new-metadata",16));Check(h.Read(0).Value==255);Throws<InvalidOperationException>(()=>h.Write(0,new(0,false,null,null,null)));
            Throws<ArgumentException>(()=>s.Write(0,new(0,false,0,null,null)));Throws<ArgumentException>(()=>s.Write(0,new(0,true,null,null,null)));Throws<ArgumentOutOfRangeException>(()=>s.Write(3,new(3,false,null,null,null)));
        });
        Run("same6704 facts714 stores1353 unknown bytes and all11 histories",()=>{
            using var a=Fresh(false);using var b=Fresh();SameCurrent(a,b);SameHistory(a,b);
            Check(b.CopyInitializationFacts().Length==714);Check(b.CopyCurrentRange(0,0x1a30).Count(x=>!x.IsKnown)==1353);
            Check(((Recovered_NpcCurrentByte[])Field("current").GetValue(b)!).Length==0);
            Check(((Recovered_NpcCurrentByte[])Field("preResetHistory").GetValue(b)!).Length==0);
            Check(((Dictionary<int,Recovered_NpcCurrentByte[]>)Field("history").GetValue(b)!).Count==0);
            Check(Field("compactCurrent").GetValue(a) is null);
        });
        Run("real same-root owners containers backing and unknown resources survive",()=>{
            using var a=Fresh();using var b=Fresh();Check(ReferenceEquals(a.CurrentEf8.OwnerAtB8,a)&&ReferenceEquals(a.CurrentChild1240.OwnerAtA8,a));
            Check(a.SameAttributeForTests);foreach(var (o,t) in a.ActualAttributeForTests.Before.Trees){Check(ReferenceEquals(t,a.ActualAttributeForTests.After.Trees[o]));Check(!ReferenceEquals(t,b.ActualAttributeForTests.Before.Trees[o]));}
            foreach(var (o,l) in a.ActualAttributeForTests.Before.IntrusiveLists){Check(ReferenceEquals(l,a.ActualAttributeForTests.After.IntrusiveLists[o]));Check(l.Recovered_FirstAt4f23a8() is null);}
            foreach(var h in new[]{a.ActualEf8ForTests.HeldHeaderAtC0,a.ActualEf8ForTests.HeldHeaderAt110}){
                for(int i=0;i<8;i++){var slot=a.ActualEf8ForTests.ReadMapSlot(h.MapAt00,i);Check(slot.IsKnown==(i==3));if(i==3)Check(ReferenceEquals(slot.Node,h.StartAt10.CurrentAt00.Region));}
                Check(a.ActualEf8ForTests.CopyNodeSourceObservations(h.StartAt10.CurrentAt00.Region).All(x=>x is null));
            }
            Check(!ReferenceEquals(a.ActualEf8ForTests.HeldHeaderAtC0.MapAt00,b.ActualEf8ForTests.HeldHeaderAtC0.MapAt00));
            var bytes=a.CopyCurrentIndexBacking();Check(bytes.Length==512);for(int i=0;i<64;i++){Check(BitConverter.ToInt32(bytes,i*8)==i);Check(BitConverter.ToInt32(bytes,i*8+4)==i);}
            Check(a.ActualQueueForTests.OwnedRawQueue.Count==0);Check(a.CopyCurrentRange(0x144c,120).All(x=>!x.IsKnown));
        });
        Run("index identity heartbeat read and write the same compact current authority",()=>{
            using var a=Fresh(false);using var b=Fresh();
            foreach(int n in new[]{int.MinValue,int.MinValue+1,-1,0,1,199,200,1999,2000,int.MaxValue}){
                for(int i=0;i<24;i++){var f=new Recovered_NpcCurrentByte(0x120+i,true,(byte)(i+1),null,null);Inject(a,f);Inject(b,f);}
                a.Recovered_SetupIndexAt5ae3ee(n);b.Recovered_SetupIndexAt5ae3ee(n);SameCurrent(a,b);SameHistory(a,b);Check(a.CopyLastIndexSetupTrace().SequenceEqual(b.CopyLastIndexSetupTrace()));Check(ReferenceEquals(b.CurrentOwnerAt118,b));
                uint id=unchecked((uint)n);a.Recovered_StoreIdentityAt4d4878(id);b.Recovered_StoreIdentityAt4d4878(id);SameCurrent(a,b);Check(a.CopyLastIdentityStoreObservation()==b.CopyLastIdentityStoreObservation());
                Check(a.Recovered_EnterHeartbeatAt5aa094(id)==b.Recovered_EnterHeartbeatAt5aa094(id));Check(a.CopyLastHeartbeatEntryTrace().SequenceEqual(b.CopyLastHeartbeatEntryTrace()));SameCurrent(a,b);
                Check(a.Recovered_EnterHeartbeatAt5aa094(id)==b.Recovered_EnterHeartbeatAt5aa094(id));
            }
        });
        Run("all heartbeat branch endpoints and unknown-field guards match audit",()=>{
            foreach(uint kind in new uint[]{0,4,11,14,uint.MaxValue})foreach(int index in new[]{-1,0,1}){
                using var a=Fresh(false);using var b=Fresh();a.Recovered_SetupIndexAt5ae3ee(index);b.Recovered_SetupIndexAt5ae3ee(index);
                for(int i=0;i<4;i++){var f=new Recovered_NpcCurrentByte(0x15c+i,true,unchecked((byte)(kind>>(i*8))),null,null);Inject(a,f);Inject(b,f);}
                Check(a.Recovered_EnterHeartbeatAt5aa094(uint.MaxValue)==b.Recovered_EnterHeartbeatAt5aa094(uint.MaxValue));Check(a.CopyLastHeartbeatEntryTrace().SequenceEqual(b.CopyLastHeartbeatEntryTrace()));SameCurrent(a,b);
            }
            foreach(int offset in new[]{0x18e8,0x15c,0xc})for(int i=0;i<4;i++){
                using var a=Fresh(false);using var b=Fresh();var f=new Recovered_NpcCurrentByte(offset+i,false,null,null,null);Inject(a,f);Inject(b,f);
                Check(a.Recovered_EnterHeartbeatAt5aa094(1)==b.Recovered_EnterHeartbeatAt5aa094(1));Check(a.CopyLastHeartbeatEntryTrace().SequenceEqual(b.CopyLastHeartbeatEntryTrace()));SameCurrent(a,b);
            }
        });
        Run("every logical allocation failure and budget boundary matches audit cleanup",()=>{
            var limits=Enumerable.Range(1,9).Select(n=>new Recovered_NpcConstructionLimits(FailBeforeAllocationRequest:n))
                .Concat(Enumerable.Range(0,9).Select(n=>new Recovered_NpcConstructionLimits(MaxAllocationRequests:n)))
                .Concat(new[]{0,63,64,567,568,1131,1132,1763,2263,2264,2775}.Select(n=>new Recovered_NpcConstructionLimits(MaxCumulativeLogicalBytes:n)))
                .Concat(new[]{0,63,64,567,568,1131,1132,1643,1644,1695}.Select(n=>new Recovered_NpcConstructionLimits(MaxLiveLogicalBytes:n)));
            foreach(var l in limits){var a=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(l);var b=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c(l);Check(a.State is null&&b.State is null);Check(a.Accounting==b.Accounting&&a.NewFailure==b.NewFailure);Check(b.Accounting.LiveLogicalBytes==0);}
        });
        Run("all copy APIs stay independent and histories survive disposal",()=>{
            var a=Fresh(false);var b=Fresh();var before=b.CopyPreResetConstructorHistory();
            foreach(int o in ChildOffsets){var h=b.CopyConstructorHistory(o);Array.Fill(h,default);Check(a.CopyConstructorHistory(o).SequenceEqual(b.CopyConstructorHistory(o)));}
            var current=b.CopyCurrentRange(0,0x1a30);Array.Fill(current,default);SameCurrent(a,b);
            var pre=b.CopyPreResetConstructorHistory();Array.Fill(pre,default);Check(before.SequenceEqual(b.CopyPreResetConstructorHistory()));
            var obs=b.CopyInitializationFacts();Array.Fill(obs,default);Check(a.CopyInitializationFacts().SequenceEqual(b.CopyInitializationFacts()));
            var bytes=b.CopyCurrentIndexBacking();Array.Fill(bytes,(byte)255);Check(a.CopyCurrentIndexBacking().SequenceEqual(b.CopyCurrentIndexBacking()));
            a.Dispose();b.Dispose();Check(a.ReadManagedAccounting()==b.ReadManagedAccounting());Check(a.CopyNewOwnerReleaseEvents().SequenceEqual(b.CopyNewOwnerReleaseEvents()));SameHistory(a,b);
            Throws<ObjectDisposedException>(()=>b.Dispose());Throws<ObjectDisposedException>(()=>b.CopyCurrentRange(0,1));Throws<ObjectDisposedException>(()=>b.Recovered_SetupIndexAt5ae3ee(1));Throws<ObjectDisposedException>(()=>b.Recovered_StoreIdentityAt4d4878(1));Throws<ObjectDisposedException>(()=>b.Recovered_EnterHeartbeatAt5aa094(1));
        });
        Run("explicit compact budget leaves old default8 hard32 behavior unchanged",()=>{
            Check(New_OwnedNpcBlockPool.HardMaximumRoots==32&&new New_NpcBlockLimits().MaximumOwnedRoots==8);
            using var old=new New_OwnedNpcBlockPool(2000,200);Check(old.New_MaterializeBlockAt4bc7c8(0).Status==New_NpcBlockMaterializationStatus.NewBudgetRejectedBeforeConstruction);
            Throws<ArgumentOutOfRangeException>(()=>new New_OwnedNpcBlockPool(2000,200,New_OwnedNpcBlockPool.New_CompactRuntimeDefaultLimits()));
            var d=New_OwnedNpcBlockPool.New_CompactRuntimeDefaultLimits();
            foreach(var bad in new[]{d with{MaximumOwnedRoots=1991},d with{MaximumRegistrySlots=2001},d with{MaximumNativeArrayLogicalBytes=d.MaximumNativeArrayLogicalBytes+1},d with{MaximumHeldChildLogicalBytes=d.MaximumHeldChildLogicalBytes+1},d with{MaximumChildRequestBytesPerBlock=d.MaximumChildRequestBytesPerBlock+1},d with{MaximumChildPeakLogicalBytes=d.MaximumChildPeakLogicalBytes+1},d with{MaximumChildRequestsPerBlock=d.MaximumChildRequestsPerBlock+1}})
                Throws<ArgumentOutOfRangeException>(()=>New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(2000,200,bad));
            foreach(var low in new[]{d with{MaximumOwnedRoots=198},d with{MaximumNativeArrayLogicalBytes=199*6704L+7},d with{MaximumHeldChildLogicalBytes=199*1644L-1},d with{MaximumChildRequestBytesPerBlock=199*2776L-1},d with{MaximumChildPeakLogicalBytes=198*1644L+1695},d with{MaximumChildRequestsPerBlock=199*9-1}}){using var p=New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(2000,200,low);var r=p.New_MaterializeBlockAt4bc7c8(0);Check(r.Status==New_NpcBlockMaterializationStatus.NewBudgetRejectedBeforeConstruction&&r.SourceElementCount==199&&r.CompletedConstructors==0&&r.OriginalFunctionReturn is null);Check(p.ReadAccounting().ActualAttemptedChildRequests==0);}
        });
        Run("compact block failures perform actual reverse disposal and publish no pointers",()=>{
            foreach(int ordinal in new[]{1,2,199})foreach(int backing in new[]{1,9}){
                using var p=New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(2000,200);var r=p.MaterializeForTest(0,ordinal,backing);
                Check(r.Status==New_NpcBlockMaterializationStatus.NewConstructorFailedBeforePublication&&r.CompletedConstructors==ordinal-1&&r.PublishedSlots==0);
                var releases=r.Events.Where(x=>x.Kind=="ActualReverseDisposeBeforePublication").ToArray();Check(releases.Length==ordinal-1);
                Check(releases.Select(x=>x.ConstructorOrdinal).SequenceEqual(Enumerable.Range(1,ordinal-1).Reverse()));Check(releases.All(x=>x.ChildLiveLogicalBytes==0&&x.ActualManagedReleaseEvents?.Count==2));
                Check(p.New_InspectRawStorageIndex(1).BorrowedActualRoot is null&&p.ReadAccounting().ActualOwnedRootInstances==0);
            }
            using var q=New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(2000,200);var fail=q.MaterializeForTest(0,1,1,true);Check(fail.CompletedConstructors==199&&fail.PublishedSlots==0);Check(fail.Events.Count(x=>x.Kind=="ActualReverseDisposeBeforePublication")==199);
            var retry=q.New_MaterializeBlockAt4bc7c8(0);Check(retry.Status==New_NpcBlockMaterializationStatus.PublishedActualRoots&&retry.CompletedConstructors==199);
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void PoolMemory(int blockCount)
    {
        if(blockCount is not (1 or 10))throw new ArgumentOutOfRangeException(nameof(blockCount));
        using(var warm=Fresh()){};Collect();long before=GC.GetTotalMemory(true);long allocated=GC.GetTotalAllocatedBytes(true);
        var outcome=RunPoolMemory(blockCount,before,allocated,out var weak);Console.WriteLine(JsonSerializer.Serialize(outcome));
        long after=Collect();int survivors=weak.Count(w=>w.TryGetTarget(out _));Check(survivors==0,"Disposed/unrooted NPC remained held");Console.WriteLine(JsonSerializer.Serialize(new{afterUnrootingManagedBytes=after,baselineManagedBytes=before,weakRootCount=weak.Length,survivingRoots=survivors}));
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static object RunPoolMemory(int blocks,long before,long allocated,out WeakReference<Recovered_NpcFreshConstruction>[] weak)
    {
        var p=New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(2000,200);
        for(int b=0;b<blocks;b++){
            var r=p.New_MaterializeBlockAt4bc7c8(b);Check(r.Status==New_NpcBlockMaterializationStatus.PublishedActualRoots,r.NewFailure??"materialization failed");Check(r.SourceElementCount==199&&r.CompletedConstructors==199&&r.PublishedSlots==199&&r.SourceArrayRequestBytes==1334104);
            Check(r.Events.Where(x=>x.Kind=="ActualFreshConstructorCompleted").All(x=>x.ActualPublishedSlotsInBlock==0));Check(r.Events.Where(x=>x.Kind=="PointerPublishedAt4bc903").All(x=>x.CompletedConstructors==199&&x.PublishedSameRootReference==true));
            Check(p.New_MaterializeBlockAt4bc7c8(b).Status==New_NpcBlockMaterializationStatus.AlreadyPublishedSourceReturn0);
        }
        int count=blocks*199;long constructionAllocated=GC.GetTotalAllocatedBytes(true)-allocated;long held=Collect();long working=Process.GetCurrentProcess().WorkingSet64;
        var handles=new Recovered_LocalActorIndexHandle[count];weak=new WeakReference<Recovered_NpcFreshConstruction>[count];
        for(int i=0;i<count;i++){
            var r=p.New_ReserveLocalIndex();Check(r.Status==New_OwnedNpcLocalIndexStatus.ReservedLocalIndex);var root=r.BorrowedActualRoot!;Check(r.Handle.RawIndex%200!=0&&r.Handle.RawIndex<2000);Check(ReferenceEquals(root,p.New_InspectRawStorageIndex(r.Handle.RawIndex).BorrowedActualRoot));
            Check(ReferenceEquals(root.CurrentEf8.OwnerAtB8,root)&&ReferenceEquals(root.CurrentChild1240.OwnerAtA8,root));
            root.Recovered_SetupIndexAt5ae3ee(r.Handle.RawIndex);root.Recovered_StoreIdentityAt4d4878((uint)(i+1));Check(root.CurrentIndexAt0c==r.Handle.RawIndex&&root.CurrentIdentityAt08==i+1&&ReferenceEquals(root.CurrentOwnerAt118,root));
            Check(root.Recovered_EnterHeartbeatAt5aa094(1).Outcome==Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody);Check(root.Recovered_EnterHeartbeatAt5aa094(1).Outcome==Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned);
            handles[i]=r.Handle;weak[i]=new(root);
        }
        Check(p.New_ReserveLocalIndex().Status==(blocks==10?New_OwnedNpcLocalIndexStatus.Full:New_OwnedNpcLocalIndexStatus.NeedsOwnedBlockMaterialization));
        Check(p.New_InspectRawStorageIndex(-1).State==New_OwnedNpcStorageState.OutOfRange&&p.New_InspectRawStorageIndex(2000).State==New_OwnedNpcStorageState.OutOfRange);
        for(int b=0;b<10;b++)Check(p.New_InspectRawStorageIndex(b*200).State==New_OwnedNpcStorageState.ReservedBlockZero);
        int[] releaseIndices=[0,count/2,count-1];foreach(int i in releaseIndices){Check(p.New_ReleaseLocalIndexOnly(handles[i]));Check(!p.New_ReleaseLocalIndexOnly(handles[i]));Check(!p.New_IsCurrentLocalHandle(handles[i]));}
        foreach(int i in releaseIndices){var r=p.New_ReserveLocalIndex();Check(r.Status==New_OwnedNpcLocalIndexStatus.ReservedLocalIndex);var old=Array.FindIndex(handles,h=>h.RawIndex==r.Handle.RawIndex);Check(old>=0&&r.Handle!=handles[old]);Check(weak[old].TryGetTarget(out var original)&&ReferenceEquals(original,r.BorrowedActualRoot));}
        long activeHeld=Collect();long activeAllocation=GC.GetTotalAllocatedBytes(true)-allocated;var a=p.ReadAccounting();Check(a.ActualOwnedRootInstances==count&&a.ActualRetainedChildLogicalBytes==count*1644L&&a.ReservedLocalIndices==count);
        var disposed=p.New_DisposeOwnedRoots();Check(disposed.ReleasedActualRoots==count&&disposed.UnlinkedRoots==count&&disposed.ChildLiveBytesAfter==0&&!disposed.OwnershipViolationObserved);
        var expected=Enumerable.Range(0,blocks).Reverse().SelectMany(b=>Enumerable.Range(1,199).Reverse().Select(i=>b*200+i));Check(disposed.ReverseOwnerReleaseRawIndices.SequenceEqual(expected));
        // Stack/JIT liveness can retain the final borrowed root until this method returns.
        long disposedHeld=Collect();GC.KeepAlive(weak);GC.KeepAlive(p);
        return new{blocks,actualRoots=count,registrySlots=2000,sourceStride=200,constructedRetainedBytes=held-before,constructionAllocatedBytes=constructionAllocated,activeRetainedBytes=activeHeld-before,totalAllocatedBytes=activeAllocation,disposedManagedBytes=disposedHeld-before,processWorkingSetBytes=working,availableManagedMemoryBytes=GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,actualChildLogicalBytes=a.ActualRetainedChildLogicalBytes,releasedRoots=disposed.ReleasedActualRoots,sourceNativeArrayLogicalBytes=a.NativeArrayLogicalBytes,checks};
    }
}
