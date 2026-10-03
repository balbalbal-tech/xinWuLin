using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Server.GS.Actors;

internal static class Program
{
    static int checks,scenarios;static readonly List<string> names=[];
    static readonly JsonSerializerOptions Json=new(){WriteIndented=true,Converters={new JsonStringEnumConverter()}};
    static readonly string[] Releases=["NEW release 14d8 backing","NEW release held EF8 owned regions"];
    static readonly List<object> evidence=[];
    static void Check(bool b,string why){if(!b)throw new Exception(why);checks++;}
    static void Test(string name,Action a){a();scenarios++;names.Add(name);Console.WriteLine("PASS "+name);}
    static void Reject<T>(Action a)where T:Exception{bool caught=false;try{a();}catch(T){caught=true;}Check(caught,"expected "+typeof(T).Name);}
    static void AssertFresh(Recovered_NpcFreshConstruction root)
    {
        Check(root.CurrentVirtualType=="KNpc","actual KNpc virtual metadata");
        Check(ReferenceEquals(root.CurrentEf8.OwnerAtB8,root)&&ReferenceEquals(root.CurrentChild1240.OwnerAtA8,root),"actual child bindings retain same root identity");
        Check(root.CurrentIdentityAt08==0&&root.CurrentIndexAt0c==0&&root.CurrentKindAt15c==0&&root.CurrentFrameStampAt18e8==0,"only source constructor zeros; no allocated source index/identity/activation");
        Check(root.ReadManagedAccounting() is{AttemptedRequests:9,SuccessfulRequests:9,CumulativeLogicalBytes:2776,PeakLogicalBytes:1696,LiveLogicalBytes:1644},"actual child resource contract");
    }
    static void Publication(New_NpcBlockMaterializationResult r,int stride,int block)
    {
        int n=stride-1;Check(r.Status==New_NpcBlockMaterializationStatus.PublishedActualRoots&&r.OriginalFunctionReturn==1&&r.CompletedConstructors==n&&r.PublishedSlots==n,"complete normal block result");
        Check(r.SourceElementCount==n&&r.SourceArrayRequestBytes==6704L*n+8,"exact source count/array request");
        var ctor=r.Events.Where(x=>x.Kind=="ActualFreshConstructorCompleted").ToArray();var pub=r.Events.Where(x=>x.Kind=="PointerPublishedAt4bc903").ToArray();
        Check(ctor.Length==n&&pub.Length==n,"one real constructor and pointer publication per usable slot");
        Check(ctor.All(x=>x.ActualPublishedSlotsInBlock==0&&x.ChildLiveLogicalBytes==1644),"actual table remains empty after every completed constructor");
        for(int i=0;i<n;i++)Check(pub[i].CompletedConstructors==n&&pub[i].ActualPublishedSlotsInBlock==i+1&&pub[i].RawIndex==block*stride+i+1&&pub[i].PublishedSameRootReference==true,"actual ascending publication after all constructors");
        Check(!r.SourceIndexSetupPerformed&&!r.IdentityAssigned&&!r.ActorActivated&&!r.WorldRegistered&&!r.NativeUnwindExecuted&&!r.NpcDestructorExecuted,"materialization is not actor lifecycle completion");
    }
    static void Rollback(New_NpcBlockMaterializationResult r,int completed)
    {
        Check(r.OriginalFunctionReturn is null&&r.PublishedSlots==0&&r.CompletedConstructors==completed,"NEW failure does not become original return0 or partial publication");
        Check(r.Events.All(x=>x.ActualPublishedSlotsInBlock==0),"all actual prepublication table observations empty");
        var cleanup=r.Events.Where(x=>x.Kind=="ActualReverseDisposeBeforePublication").ToArray();
        Check(cleanup.Select(x=>x.ConstructorOrdinal).SequenceEqual(Enumerable.Range(1,completed).Reverse()),"actual successful roots disposed in reverse construction order");
        Check(cleanup.All(x=>x.ChildLiveLogicalBytes==0&&x.ActualManagedReleaseEvents!.SequenceEqual(Releases)),"real Dispose ended both child owners before references dropped");
        Check(r.Word14FunctionObservation.IncrementCount==0&&r.Word14FunctionObservation.SourceStoreAddress is null,"failure before source bookkeeping increment");
    }
    static public int Main(string[]args)
    {
        Test("source arithmetic exact native6704 stride and no zero-slot object",()=>{
            Check(New_OwnedNpcBlockPool.SourceElementStride==0x1a30&&Recovered_NpcFreshConstruction.RepresentedExtent==0x1a30,"independently proved source array stride matches represented extent");
            foreach(int stride in new[]{2,3,4,5,9,33,300,100000,int.MaxValue})Check(New_OwnedNpcBlockPool.Recovered_SourceArrayRequestBytes(stride)==6704L*(stride-1)+8,"source IMUL0x346 ADD1 SHL3 arithmetic "+stride);
            Reject<ArgumentOutOfRangeException>(()=>New_OwnedNpcBlockPool.Recovered_SourceArrayRequestBytes(1));
            using var p=new New_OwnedNpcBlockPool(12,4);
            Check(p.ReadAccounting().ActualOwnedRootInstances==0&&p.ReadAccounting().ReservedLocalIndices==0,"NEW empty registry does not invent first native block");
            for(int raw=-1;raw<=12;raw++)
            {
                var q=p.New_InspectRawStorageIndex(raw);Check(q.BorrowedActualRoot is null,"no unmaterialized root reference");
                Check(q.State==(raw<0||raw>=12?New_OwnedNpcStorageState.OutOfRange:raw%4==0?New_OwnedNpcStorageState.ReservedBlockZero:New_OwnedNpcStorageState.UnmaterializedBlock),"raw index classification");
            }
            var pending=p.New_ReserveLocalIndex();Check(pending.Status==New_OwnedNpcLocalIndexStatus.NeedsOwnedBlockMaterialization&&pending.BlockIndex==0&&pending.BorrowedActualRoot is null&&p.ReadAccounting().ReservedLocalIndices==0,"local reserve needs actual separate block and consumes nothing");
        });
        Test("actual same roots publish only after all constructors",()=>{
            using var p=new New_OwnedNpcBlockPool(12,4);var r=p.New_MaterializeBlockAt4bc7c8(1,uint.MaxValue);Publication(r,4,1);
            Check(r.Word14FunctionObservation is{ExplicitPrior:uint.MaxValue,ProjectedAfter:0,IncrementCount:1,SourceStoreAddress:0x4bc936,RepresentsWholePoolCurrentValue:false},"per-function raw32 increment wraps but is not pool-current authority");
            var roots=Enumerable.Range(5,3).Select(i=>p.New_InspectRawStorageIndex(i).BorrowedActualRoot!).ToArray();foreach(var root in roots)AssertFresh(root);
            Check(roots.Distinct(ReferenceEqualityComparer.Instance).Count()==3,"three actual distinct owned root instances");
            Check(p.New_InspectRawStorageIndex(4).State==New_OwnedNpcStorageState.ReservedBlockZero&&p.New_InspectRawStorageIndex(4).BorrowedActualRoot is null,"reserved local zero has no object");
            var a=p.ReadAccounting();Check(a.ActualOwnedRootInstances==3&&a.NativeArrayLogicalBytes==20120&&a.ActualRetainedChildLogicalBytes==4932&&a.ActualObservedChildPeakLogicalBytes==4984&&a.ActualCumulativeChildRequestBytes==8328&&a.ActualSuccessfulChildRequests==27,"root count native logical array and actual child accounting remain separate");
            var already=p.New_MaterializeBlockAt4bc7c8(1,11);Check(already.Status==New_NpcBlockMaterializationStatus.AlreadyPublishedSourceReturn0&&already.OriginalFunctionReturn==0&&already.Events.Count==0&&already.Word14FunctionObservation.IncrementCount==0,"source existing-pointer branch performs no repeat construction");
            Check(ReferenceEquals(roots[0],p.New_InspectRawStorageIndex(5).BorrowedActualRoot)&&p.ReadAccounting()==a,"repeat block keeps same objects and all counters");
            var later=p.New_ReserveLocalIndex();Check(later.Status==New_OwnedNpcLocalIndexStatus.ReservedLocalIndex&&later.Handle.RawIndex==5&&ReferenceEquals(later.BorrowedActualRoot,roots[0]),"later constructed block wins over earlier absent block");AssertFresh(later.BorrowedActualRoot!);
            var zero=p.New_MaterializeBlockAt4bc7c8(0);Publication(zero,4,0);Check(zero.Word14FunctionObservation.ExplicitPrior is null&&zero.Word14FunctionObservation.ProjectedAfter is null,"no invented native word14 initial value");
            var first=p.New_ReserveLocalIndex();Check(first.Handle.RawIndex==1&&ReferenceEquals(first.BorrowedActualRoot,p.New_InspectRawStorageIndex(1).BorrowedActualRoot),"local reserve returns same actual published root");AssertFresh(first.BorrowedActualRoot!);
            Check(r.Word14FunctionObservation.ProjectedAfter==0&&!r.Word14FunctionObservation.RepresentsWholePoolCurrentValue,"old transform receipt remains historical after local reservations");
            evidence.Add(new{kind="publication",result=r,accounting=a});
        });
        Test("local membership reuse never resets or disposes real storage",()=>{
            using var p=new New_OwnedNpcBlockPool(6,3);Publication(p.New_MaterializeBlockAt4bc7c8(0),3,0);Publication(p.New_MaterializeBlockAt4bc7c8(1),3,1);
            var reservations=Enumerable.Range(0,4).Select(_=>p.New_ReserveLocalIndex()).ToArray();Check(reservations.Select(x=>x.Handle.RawIndex).SequenceEqual(new[]{1,2,4,5}),"all block-local zero slots excluded");
            Check(p.New_ReserveLocalIndex().Status==New_OwnedNpcLocalIndexStatus.Full,"fixed local capacity");var old=reservations[1];var oldRoot=old.BorrowedActualRoot!;
            Check(p.New_ReleaseLocalIndexOnly(old.Handle)&&!p.New_ReleaseLocalIndexOnly(old.Handle),"local release accepts once and rejects duplicate");
            Check(p.New_InspectRawStorageIndex(2).State==New_OwnedNpcStorageState.ActualHeldInactiveRoot&&ReferenceEquals(oldRoot,p.New_InspectRawStorageIndex(2).BorrowedActualRoot),"raw actual storage persists without local active membership");AssertFresh(oldRoot);
            var reused=p.New_ReserveLocalIndex();Check(reused.Handle.RawIndex==2&&reused.Handle.NewGeneration>old.Handle.NewGeneration&&ReferenceEquals(reused.BorrowedActualRoot,oldRoot)&&!p.New_IsCurrentLocalHandle(old.Handle),"new local generation reuses same actual root, no source index assignment");
            var copy=p.New_CopyReservedLocalIndices();copy[0]=999;Check(p.New_CopyReservedLocalIndices()[0]!=999,"returned local index copy isolated");
            using var other=new New_OwnedNpcBlockPool(3,3);Check(!other.New_IsCurrentLocalHandle(reused.Handle)&&!other.New_ReleaseLocalIndexOnly(reused.Handle),"foreign pool handles rejected");
        });
        Test("every independent NEW budget refuses exact whole block before construction",()=>{
            New_NpcBlockLimits[] limits=[new(MaximumOwnedRoots:1),new(MaximumNativeArrayLogicalBytes:13415),new(MaximumHeldChildLogicalBytes:3287),new(MaximumChildRequestBytesPerBlock:5551),new(MaximumChildPeakLogicalBytes:3339),new(MaximumChildRequestsPerBlock:17)];
            foreach(var limit in limits)
            {
                using var p=new New_OwnedNpcBlockPool(6,3,limit);var before=p.ReadAccounting();var r=p.New_MaterializeBlockAt4bc7c8(0,99);
                Check(r.Status==New_NpcBlockMaterializationStatus.NewBudgetRejectedBeforeConstruction&&r.SourceElementCount==2&&r.SourceArrayRequestBytes==13416&&r.CompletedConstructors==0&&r.Events.Count==0&&r.OriginalFunctionReturn is null,"exact stride/count admitted or explicitly rejected; never shrunk");
                Check(p.ReadAccounting()==before&&p.New_InspectRawStorageIndex(1).BorrowedActualRoot is null,"budget refusal causes no constructor/publication/metadata effect");
            }
            using var exact=new New_OwnedNpcBlockPool(6,3,new(2,6,13416,3288,5552,3340,18));Publication(exact.New_MaterializeBlockAt4bc7c8(0),3,0);
            var old=exact.New_InspectRawStorageIndex(1).BorrowedActualRoot;var a=exact.ReadAccounting();Check(exact.New_MaterializeBlockAt4bc7c8(1).Status==New_NpcBlockMaterializationStatus.NewBudgetRejectedBeforeConstruction&&exact.ReadAccounting()==a&&ReferenceEquals(old,exact.New_InspectRawStorageIndex(1).BorrowedActualRoot),"aggregate exhaustion preserves previously owned block");
            foreach(var pair in new[]{(0,0),(8,1),(7,3),(1_000_000,2),(4,8)})Reject<ArgumentOutOfRangeException>(()=>new New_OwnedNpcBlockPool(pair.Item1,pair.Item2));
            Reject<ArgumentOutOfRangeException>(()=>new New_OwnedNpcBlockPool(4,2,new(MaximumOwnedRoots:33)));Reject<ArgumentOutOfRangeException>(()=>new New_OwnedNpcBlockPool(4,2,new(MaximumRegistrySlots:65537)));
        });
        Test("each real fresh backing failure reverses roots and preserves older block",()=>{
            for(int failure=1;failure<=9;failure++)
            {
                using var p=new New_OwnedNpcBlockPool(8,4);p.New_MaterializeBlockAt4bc7c8(1);var older=p.New_InspectRawStorageIndex(5).BorrowedActualRoot!;var oldBytes=older.CopyCurrentIndexBacking();
                var r=p.MaterializeForTest(0,3,failure,explicitWord14AtEntry:71);Rollback(r,2);
                Check(r.Status==New_NpcBlockMaterializationStatus.NewConstructorFailedBeforePublication&&r.Events.Single(x=>x.Kind=="ActualFreshConstructorFailed").ChildLiveLogicalBytes==0,"failed root ends its own partial backing, prior roots really disposed");
                Check(p.ReadAccounting().ActualOwnedRootInstances==3&&p.ReadAccounting().ActualRetainedChildLogicalBytes==4932&&p.New_InspectRawStorageIndex(1).BorrowedActualRoot is null,"no unpublished block survives real constructor failure");
                Check(ReferenceEquals(older,p.New_InspectRawStorageIndex(5).BorrowedActualRoot)&&older.CopyCurrentIndexBacking().SequenceEqual(oldBytes),"older owned block storage and identity unchanged");
                Publication(p.New_MaterializeBlockAt4bc7c8(0),4,0);AssertFresh(p.New_InspectRawStorageIndex(1).BorrowedActualRoot!);
                Check(p.ReadAccounting().ActualOwnedRootInstances==6&&p.ReadAccounting().ActualRetainedChildLogicalBytes==9864,"same block can retry after complete NEW managed rollback");
                if(failure==9)evidence.Add(new{kind="constructor_failure",result=r});
            }
        });
        Test("fault immediately before first publication releases complete temporary array",()=>{
            using var p=new New_OwnedNpcBlockPool(8,4);var r=p.MaterializeForTest(0,1,failAfterAllConstructors:true);Rollback(r,3);
            Check(r.Status==New_NpcBlockMaterializationStatus.NewInjectedFailureBeforePublication&&p.ReadAccounting().ActualOwnedRootInstances==0&&p.ReadAccounting().ActualRetainedChildLogicalBytes==0,"all complete roots disposed before any exposure");
            Check(p.New_ReserveLocalIndex().Status==New_OwnedNpcLocalIndexStatus.NeedsOwnedBlockMaterialization,"failure cannot bless observation-only index state");Publication(p.New_MaterializeBlockAt4bc7c8(0),4,0);evidence.Add(new{kind="before_publication_failure",result=r});
        });
        Test("owner release is actual reverse managed cleanup and strict lifetime",()=>{
            var p=new New_OwnedNpcBlockPool(6,3);p.New_MaterializeBlockAt4bc7c8(1);p.New_MaterializeBlockAt4bc7c8(0);var roots=new[]{1,2,4,5}.Select(i=>p.New_InspectRawStorageIndex(i).BorrowedActualRoot!).ToArray();
            p.New_ReserveLocalIndex();var history=roots[0].CopyPreResetConstructorHistory();var released=p.New_DisposeOwnedRoots();
            Check(released.ReleasedActualRoots==4&&released.ChildLiveBytesAfter==0&&released.ReverseOwnerReleaseRawIndices.SequenceEqual(new[]{2,1,5,4})&&!released.OriginalNpcDestructorsExecuted&&!released.OriginalPoolCleanupExecuted,"NEW reverse owner publication order, not source native destructor");
            foreach(var root in roots){Check(root.ReadManagedAccounting().LiveLogicalBytes==0&&root.CopyNewOwnerReleaseEvents().SequenceEqual(Releases),"real child resources released once");Reject<ObjectDisposedException>(()=>{_=root.CurrentIdentityAt08;});Reject<ObjectDisposedException>(()=>root.Dispose());}
            Check(history.Length==6704,"owned historical snapshot remains independent of disposal");Reject<ObjectDisposedException>(()=>p.ReadAccounting());Reject<ObjectDisposedException>(()=>p.New_ReserveLocalIndex());Reject<ObjectDisposedException>(()=>p.New_MaterializeBlockAt4bc7c8(0));Reject<ObjectDisposedException>(()=>p.Dispose());
        });
        Test("externally disposed borrowed root is detected without false owner release credit",()=>{
            var p=new New_OwnedNpcBlockPool(6,3);p.New_MaterializeBlockAt4bc7c8(0);p.New_MaterializeBlockAt4bc7c8(1);
            var roots=new[]{1,2,4,5}.Select(i=>p.New_InspectRawStorageIndex(i).BorrowedActualRoot!).ToArray();roots[1].Dispose();
            Reject<InvalidOperationException>(()=>p.ReadAccounting());Reject<InvalidOperationException>(()=>p.New_ReserveLocalIndex());Reject<InvalidOperationException>(()=>p.New_MaterializeBlockAt4bc7c8(0));
            var receipt=p.New_DisposeOwnedRoots();Check(receipt.ReleasedActualRoots==3&&receipt.UnlinkedRoots==4&&receipt.PreviouslyReleasedRoots==1&&receipt.OwnershipViolationObserved,"actual Dispose count distinct from unlink and prior external release");
            Check(receipt.ReverseOwnerReleaseRawIndices.SequenceEqual(new[]{5,4,1})&&receipt.ReverseOwnerUnlinkRawIndices.SequenceEqual(new[]{5,4,2,1})&&receipt.PreviouslyReleasedRawIndices.SequenceEqual(new[]{2}),"accurate actual release/unlink/prior-release orders");
            Check(roots.All(r=>r.ReadManagedAccounting().LiveLogicalBytes==0&&r.CopyNewOwnerReleaseEvents().SequenceEqual(Releases)),"all remaining actual roots really cleaned with no duplicate Dispose");evidence.Add(new{kind="external_ownership_violation",receipt});
        });
        Test("no public materialization assertion factory callback or resumed session",()=>{
            var type=typeof(New_OwnedNpcBlockPool);Check(type.GetMethods().All(m=>m.Name!="MaterializeForTest"&&!m.Name.Contains("RecordObserved")),"test fault seam and observation recorder not public");
            Check(type.GetConstructors().SelectMany(c=>c.GetParameters()).All(p=>p.ParameterType!=typeof(bool[])&&p.ParameterType!=typeof(Recovered_SegmentedActorIndexPool)),"no caller bool/source pool import can grant materialization");
            Check(type.GetMethods().SelectMany(m=>m.GetParameters()).All(p=>!typeof(Delegate).IsAssignableFrom(p.ParameterType)),"no callback grants fake actual constructor/dispose success");
            using var exhausted=new New_OwnedNpcBlockPool(3,3,newInitialLocalGeneration:ulong.MaxValue);exhausted.New_MaterializeBlockAt4bc7c8(0);Check(exhausted.New_ReserveLocalIndex().Status==New_OwnedNpcLocalIndexStatus.NewGenerationExhausted&&exhausted.ReadAccounting().ReservedLocalIndices==0,"existing NEW generation exhaustion survives actual backing");
        });
        if(args.Length==1){Directory.CreateDirectory(Path.GetDirectoryName(args[0])!);File.WriteAllText(args[0],JsonSerializer.Serialize(new{passed=true,scenarios,assertions=checks,scenarioNames=names,evidence,originalGsExecuted=false,sourceIndexSetupPerformed=false,worldRegistered=false},Json)+"\n");}
        Console.WriteLine($"NPC_BLOCK_MATERIALIZATION_PASS scenarios={scenarios} assertions={checks}");return 0;
    }
}
