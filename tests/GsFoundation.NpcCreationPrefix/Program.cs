using System.Reflection;
using System.Reflection.Emit;
using Jianxia2.Server.GS.Actors;
using Owner=Jianxia2.Server.GS.Actors.New_StandaloneNpcCreationPrefixOwner;
static class Program
{
    static int cases;static long checks;
    static void Check(bool b,string why="assertion"){checks++;if(!b)throw new Exception(why);}
    static void Run(string name,Action body){body();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action action)where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static readonly Recovered_NpcCreationArguments Args=new(0x12345678,1,2,3,4,5,6,16);
    static Owner Seed(New_NpcPrefixRepresentation p=New_NpcPrefixRepresentation.Compact,Recovered_IdentityNodeLimits? l=null)
    {var r=Owner.New_FromSeedWriteFragmentAt4b0945(p,20,l??new(400,400,10));Check(r.Owner is not null&&r.NewFailure is null);Check(r.OriginalColdPoolInitializerReturn==1);return r.Owner!;}
    static void Pending(New_NpcCreationPrefixResult r){Check(r.Status==New_NpcCreationPrefixStatus.PendingTemplate);Check(r.BoundaryPc==0x4cab1a);Check(r.OriginalReturn is null&&!r.TemplateCalled&&!r.ActorActivated);Check(r.MappingEntry is not null&&r.BorrowedUnfinishedRoot is not null);var call=r.PendingTemplateCall!.Value;Check(call.EntryPoint==0x5ad3f6&&ReferenceEquals(call.BorrowedRoot,r.BorrowedUnfinishedRoot));Check(call.TemplateId==r.Arguments.TemplateId&&call.SubWorldIndex==r.Arguments.SubWorldIndex&&call.RequestedKind==r.Arguments.RequestedKind);Check(call.TemplateIdMinusOneFlag==(r.Arguments.TemplateId==-1?1:0));}
    static int Main(){
        Run("explicit seed fragment owns distinct actual pool counter and registry",()=>{
            foreach(var profile in Enum.GetValues<New_NpcPrefixRepresentation>()){using var o=Seed(profile);Check(o.CounterOrigin==New_NpcCounterOrigin.RecoveredSeedWriteFragmentAt4b0945);Check(o.Representation==profile);Check(o.ReadCurrentCounter()==10000);Check(o.ReadCurrentPoolState().WordAt14==1);Check(o.ReadCurrentRegistryHeader().Count==0);Check(o.LastPrefix is null&&o.LastCounterStep is null);}
        });
        Run("same actual held root receives ordered index identity and actual mapping",()=>{
            foreach(var profile in Enum.GetValues<New_NpcPrefixRepresentation>()){
                using var o=Seed(profile);var root=o.New_InspectUnfinishedStorage(1).BorrowedActualRoot!;var before=root.CopyCurrentRange(0,0x1a30);var history=root.CopyInitializationFacts();var backing=root.CopyCurrentIndexBacking();var r=o.Recovered_RunPrefixAt4ca9f6(Args);Pending(r);
                Check(ReferenceEquals(root,r.BorrowedUnfinishedRoot));Check(r.Reservation!.Value.LocalHandle.RawIndex==1);Check(o.New_IsCurrentReservation(r.Reservation.Value.LocalHandle));Check(root.CurrentIndexAt0c==1&&root.CurrentIdentityAt08==10001);Check(ReferenceEquals(root.CurrentOwnerAt118,root));Check(r.MappingEntry!.CurrentPair==new Recovered_IdentityIndexPair(10001,1));Check(ReferenceEquals(r.MappingEntry,o.New_InspectExactMapping(10001)));Check(o.ReadCurrentCounter()==10001&&o.ReadCurrentPoolState().WordAt14==0);Check(root.CurrentKindAt15c==0&&root.CurrentFrameStampAt18e8==0);Check(history.SequenceEqual(root.CopyInitializationFacts()));Check(backing.SequenceEqual(root.CopyCurrentIndexBacking()));Check(root.CopyLastIndexSetupTrace().Length==10);Check(root.CopyLastIdentityStoreObservation()!.Value.SourceIdentityBits==10001);
                var after=root.CopyCurrentRange(0,0x1a30);var allowed=Enumerable.Range(8,8).Concat(Enumerable.Range(0x108,4)).Concat(Enumerable.Range(0x118,32)).Concat(Enumerable.Range(0x14d8,4)).ToHashSet();for(int i=0;i<after.Length;i++)if(!allowed.Contains(i))Check(before[i]==after[i],"no template/world/unrelated mutation");
            }
        });
        Run("counter stores follow exact source skip and wrapping rather than skip zero",()=>{
            foreach(uint start in new uint[]{0,1,0x7fd,0x7fe,0x7ff,0xffe,0x7fffffff,0xfffffffd,0xfffffffe,uint.MaxValue}){
                var init=Owner.New_FromExplicitCounterObservation(start,New_NpcPrefixRepresentation.Compact,20,new(80,80,2));using var o=init.Owner!;Check(o.CounterOrigin==New_NpcCounterOrigin.ExplicitUnverifiedObservation);Check(o.ReadCurrentCounter()==start);
                for(int i=0;i<2;i++){uint prior=o.ReadCurrentCounter();var r=o.Recovered_RunPrefixAt4ca9f6(Args);Pending(r);uint first=unchecked(prior+1);uint expected=Recovered_ActorIdentity.Recovered_AdvanceRawCounter(prior);var s=r.CounterStep!.Value;Check(s.Before==prior&&s.FirstStore==first&&s.Returned==expected);Check(s.SecondStore==(((unchecked(first+1)&0x7ff)==0)?expected:null));Check(r.BorrowedUnfinishedRoot!.CurrentIdentityAt08==expected);Check(r.MappingEntry!.CurrentPair.Key==expected);}
            }
        });
        Run("sixty-four synthetic explicit observations verify actual held step state",()=>{
            var random=new Random(932);for(int i=0;i<64;i++){uint prior=(uint)random.NextInt64(1L<<32);using var o=Owner.New_FromExplicitCounterObservation(prior,New_NpcPrefixRepresentation.Compact,20,new(40,40,1)).Owner!;var r=o.Recovered_RunPrefixAt4ca9f6(Args);Pending(r);Check(o.ReadCurrentCounter()==Recovered_ActorIdentity.Recovered_AdvanceRawCounter(prior));Check(o.LastCounterStep==r.CounterStep);}
        });
        Run("multiple prefixes retain unfinished reservations and original lazy word14 arithmetic",()=>{
            using var o=Seed();var roots=new List<Recovered_NpcFreshConstruction>();for(int i=0;i<10;i++){var r=o.Recovered_RunPrefixAt4ca9f6(Args with{RequestedKind=i,TemplateId=i});Pending(r);Check(r.Reservation!.Value.LocalHandle.RawIndex==i*2+1);Check(r.CounterStep!.Value.Returned==(uint)(10001+i));Check(r.MappingEntry!.CurrentPair.MappedValue==i*2+1);roots.Add(r.BorrowedUnfinishedRoot!);Check(roots.Distinct().Count()==roots.Count);Check(r.BorrowedUnfinishedRoot!.CurrentKindAt15c==0);}
            Check(o.ReadCurrentPoolState().ReservedLocalIndices==10);Check(o.ReadCurrentPoolState().WordAt14==9);Check(o.ReadCurrentRegistryHeader().Count==10);Check(o.ReadCurrentCounter()==10010);
        });
        Run("full pool stops before template diagnostic and never steps counter or claims return",()=>{
            using var o=Seed();for(int i=0;i<10;i++)Pending(o.Recovered_RunPrefixAt4ca9f6(Args));var counter=o.ReadCurrentCounter();var state=o.ReadCurrentPoolState();var count=o.ReadCurrentRegistryHeader().Count;var r=o.Recovered_RunPrefixAt4ca9f6(Args);
            Check(r.Status==New_NpcCreationPrefixStatus.PendingFullDiagnostic&&r.BoundaryPc==0x4caa49);Check(r.Reservation!.Value.Status==New_NpcColdReservationStatus.Full);Check(r.BorrowedUnfinishedRoot is null&&r.CounterStep is null&&r.MappingEntry is null);Check(r.OriginalReturn is null);Check(o.ReadCurrentCounter()==counter&&o.ReadCurrentPoolState()==state&&o.ReadCurrentRegistryHeader().Count==count);
        });
        Run("mapping failure retains reserved slot actual index identity and consumed counter",()=>{
            using var o=Seed(l:new(400,400,10,1));var root=o.New_InspectUnfinishedStorage(1).BorrowedActualRoot!;var r=o.Recovered_RunPrefixAt4ca9f6(Args);
            Check(r.Status==New_NpcCreationPrefixStatus.NewRegistryMappingStopped&&r.BoundaryPc==0x4caaeb);Check(r.MappingEntry is null&&r.NewFailure is not null&&r.OriginalReturn is null);Check(ReferenceEquals(root,r.BorrowedUnfinishedRoot));Check(root.CurrentIndexAt0c==1&&root.CurrentIdentityAt08==10001);Check(o.New_IsCurrentReservation(r.Reservation!.Value.LocalHandle));Check(o.ReadCurrentCounter()==10001);Check(o.ReadCurrentPoolState().ReservedLocalIndices==1);Check(o.New_InspectExactMapping(10001)is null);Check(o.ReadRegistryAccounting().AttemptedRequests==1&&o.ReadRegistryAccounting().LiveNodes==0);
            var next=o.Recovered_RunPrefixAt4ca9f6(Args);Pending(next);Check(next.CounterStep!.Value.Before==10001&&next.CounterStep.Value.Returned==10002);Check(next.Reservation!.Value.LocalHandle.RawIndex==3);Check(o.ReadCurrentPoolState().ReservedLocalIndices==2);Check(root.CurrentIdentityAt08==10001&&root.CurrentIndexAt0c==1);
        });
        Run("every registry failure ordinal leaves earlier mappings intact and no counter refund",()=>{
            for(int fail=1;fail<=5;fail++){using var o=Seed(l:new(240,240,6,fail));for(int n=1;n<=6;n++){var r=o.Recovered_RunPrefixAt4ca9f6(Args);Check(o.ReadCurrentCounter()==(uint)(10000+n));Check(o.ReadCurrentPoolState().ReservedLocalIndices==n);if(n==fail)Check(r.Status==New_NpcCreationPrefixStatus.NewRegistryMappingStopped&&r.MappingEntry is null);else Pending(r);for(int j=1;j<=n;j++)Check((o.New_InspectExactMapping((uint)(10000+j))is not null)==(j!=fail));}}
        });
        Run("zero and39-byte mapping budgets stop after real scalar prefix effects",()=>{
            foreach(var limits in new[]{new Recovered_IdentityNodeLimits(0,0,0),new(39,40,1),new(40,39,1)}){using var o=Seed(l:limits);var r=o.Recovered_RunPrefixAt4ca9f6(Args);Check(r.Status==New_NpcCreationPrefixStatus.NewRegistryMappingStopped);Check(o.ReadCurrentCounter()==10001);Check(r.BorrowedUnfinishedRoot!.CurrentIdentityAt08==10001);Check(o.ReadCurrentRegistryHeader().Count==0);Check(o.ReadCurrentPoolState().ReservedLocalIndices==1);}
        });
        Run("lazy block budget stop differs from original full diagnostic",()=>{
            var block=new New_NpcBlockLimits(1,20,6712,1644,2776,1696,9);using var o=Owner.New_FromSeedWriteFragmentAt4b0945(New_NpcPrefixRepresentation.Audit,20,new(400,400,10),new(block)).Owner!;Pending(o.Recovered_RunPrefixAt4ca9f6(Args));var before=o.ReadCurrentPoolState();var r=o.Recovered_RunPrefixAt4ca9f6(Args);Check(r.Status==New_NpcCreationPrefixStatus.NewPoolReservationStopped&&r.BoundaryPc==0x4caa2c);Check(r.BorrowedUnfinishedRoot is null&&r.CounterStep is null&&r.MappingEntry is null&&r.OriginalReturn is null);Check(o.ReadCurrentPoolState()==before&&o.ReadCurrentCounter()==10001);
        });
        Run("template minus-one and all raw argument boundaries remain pending unexecuted",()=>{
            using var o=Seed();foreach(int v in new[]{int.MinValue,-1,0,16,int.MaxValue}){var args=new Recovered_NpcCreationArguments(v,v,v,v,v,v,v,v);var r=o.Recovered_RunPrefixAt4ca9f6(args);Pending(r);Check(r.Arguments==args);Check(r.BorrowedUnfinishedRoot!.CurrentKindAt15c==0&&r.BorrowedUnfinishedRoot.CurrentFrameStampAt18e8==0);}
        });
        Run("isolated contexts do not confer native-global or cross-owner identity authority",()=>{
            using var a=Seed();using var b=Seed();var x=a.Recovered_RunPrefixAt4ca9f6(Args);var y=b.Recovered_RunPrefixAt4ca9f6(Args);Pending(x);Pending(y);Check(!ReferenceEquals(x.BorrowedUnfinishedRoot,y.BorrowedUnfinishedRoot));Check(!ReferenceEquals(x.MappingEntry,y.MappingEntry));Check(x.CounterStep==y.CounterStep);Check(!b.New_IsCurrentReservation(x.Reservation!.Value.LocalHandle));Check(!a.New_IsCurrentReservation(y.Reservation!.Value.LocalHandle));
        });
        Run("NEW whole-context disposal releases registry before roots and retains counter history",()=>{
            var o=Seed();var results=Enumerable.Range(0,3).Select(_=>o.Recovered_RunPrefixAt4ca9f6(Args)).ToArray();var last=o.LastCounterStep;var before=o.ReadActualBlockAccounting();o.Dispose();var d=o.DisposalObservation;Check(d.Phase==New_NpcPrefixDisposalPhase.PoolReleased&&d.RegistryNodesBefore==3&&d.RegistryNodesAfter==0);Check(d.PoolCleanup!.ReleasedActualRoots==before.ActualOwnedRootInstances);Check(d.PoolCleanup.ChildLiveBytesAfter==0&&!d.PoolCleanup.OriginalNpcDestructorsExecuted&&!d.PoolCleanup.OriginalPoolCleanupExecuted);Check(d.PoolCleanup.ReverseOwnerReleaseRawIndices.SequenceEqual(new[]{5,3,1}));Check(o.LastHeldCounterObservation==10003&&o.LastCounterStep==last);Check(o.ReadRegistryAccounting().LiveLogicalBytes==0);foreach(var r in results){Check(r.BorrowedUnfinishedRoot!.ReadManagedAccounting().LiveLogicalBytes==0);Throws<ObjectDisposedException>(()=>{_=r.MappingEntry!.CurrentPair;});Throws<ObjectDisposedException>(()=>{_=r.BorrowedUnfinishedRoot.CurrentIndexAt0c;});}Throws<ObjectDisposedException>(()=>o.Dispose());Throws<ObjectDisposedException>(()=>o.Recovered_RunPrefixAt4ca9f6(Args));Throws<ObjectDisposedException>(()=>o.ReadCurrentCounter());Check(o.LastPrefix==results[^1]);
        });
        Run("early borrowed-root disposal is detected rather than credited as source cleanup",()=>{
            var o=Seed();var r=o.Recovered_RunPrefixAt4ca9f6(Args);r.BorrowedUnfinishedRoot!.Dispose();o.Dispose();Check(o.DisposalObservation.PoolCleanup!.OwnershipViolationObserved);Check(o.DisposalObservation.PoolCleanup.PreviouslyReleasedRoots==1);Check(o.DisposalObservation.PoolCleanup.ReleasedActualRoots==0);Check(o.LastHeldCounterObservation==10001);
        });
        Run("borrowed-root violation is rejected inside pool before any reservation returns",()=>{
            var o=Seed();var root=o.New_InspectUnfinishedStorage(1).BorrowedActualRoot!;root.Dispose();Throws<InvalidOperationException>(()=>o.Recovered_RunPrefixAt4ca9f6(Args));Check(o.LastPrefix!.Value.Status==New_NpcCreationPrefixStatus.EnteringPoolReservation);Check(o.LastPrefix.Value.Reservation is null&&o.LastPrefix.Value.BorrowedUnfinishedRoot is null);Check(o.ReadCurrentCounter()==10000&&o.ReadCurrentRegistryHeader().Count==0);Throws<InvalidOperationException>(()=>o.ReadCurrentPoolState());o.Dispose();Check(o.DisposalObservation.PoolCleanup!.OwnershipViolationObserved);
        });
        Run("synthetic NEW index-trace exhaustion preserves reservation before counter write",()=>{
            using var o=Seed();var root=o.New_InspectUnfinishedStorage(1).BorrowedActualRoot!;
            // Test-only managed metadata fault, not a source NPC field or production setter.
            typeof(Recovered_NpcFreshConstruction).GetField("indexSetupOperations",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(root,long.MaxValue);
            Throws<OverflowException>(()=>o.Recovered_RunPrefixAt4ca9f6(Args));Check(o.LastPrefix!.Value.Status==New_NpcCreationPrefixStatus.EnteringIndexSetup);Check(o.ReadCurrentPoolState().ReservedLocalIndices==1);Check(root.CurrentIndexAt0c==0&&root.CurrentIdentityAt08==0);Check(o.ReadCurrentCounter()==10000&&o.ReadCurrentRegistryHeader().Count==0);
        });
        Run("invalid construction does not return an owner or an implicit seed",()=>{
            foreach(int max in new[]{0,1,9,19,2001}){var r=Owner.New_FromSeedWriteFragmentAt4b0945(New_NpcPrefixRepresentation.Compact,max,new(40,40,1));Check(r.Owner is null&&r.NewFailure is not null);Check(r.OriginalColdPoolInitializerReturn is null);}Throws<ArgumentOutOfRangeException>(()=>Owner.New_FromSeedWriteFragmentAt4b0945((New_NpcPrefixRepresentation)9,20,new(40,40,1)));Throws<ArgumentNullException>(()=>Owner.New_FromSeedWriteFragmentAt4b0945(New_NpcPrefixRepresentation.Compact,20,null!));
        });
        Run("API has explicit counter origins private shared context and value results",()=>{
            Check(typeof(Owner).GetConstructors().Length==0);var methods=typeof(Owner).GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly);Check(methods.All(m=>m.ReturnType!=typeof(Recovered_ColdNpcPool)&&m.ReturnType!=typeof(Recovered_IdentityRegistry)));Check(methods.SelectMany(m=>m.GetParameters()).All(p=>p.ParameterType!=typeof(bool)&&!typeof(Delegate).IsAssignableFrom(p.ParameterType)));var counter=typeof(Owner).GetMethod(nameof(Owner.New_FromExplicitCounterObservation))!.GetParameters()[0];Check(counter.ParameterType==typeof(uint)&&!counter.IsOptional);Check(typeof(New_NpcCreationPrefixResult).IsValueType&&typeof(New_NpcPrefixInitializationResult).IsValueType);Check(typeof(New_NpcPrefixInitializationResult).GetProperties().All(p=>p.PropertyType!=typeof(New_NpcColdInitializationResult)));
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
