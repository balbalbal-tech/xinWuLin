using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.NpcBlockMaterialization.Tests")]
namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW small-audit limits. Source-array arithmetic and child logical payloads are
/// independent of root instance count; none is a CLR heap/performance estimate.</summary>
public sealed record New_NpcBlockLimits(int MaximumOwnedRoots=8,int MaximumRegistrySlots=4096,
    long MaximumNativeArrayLogicalBytes=8L*(6704+8),long MaximumHeldChildLogicalBytes=8L*1644,
    long MaximumChildRequestBytesPerBlock=8L*2776,long MaximumChildPeakLogicalBytes=8L*1644+52,
    int MaximumChildRequestsPerBlock=8*9);
public enum New_NpcBlockMaterializationStatus { PublishedActualRoots, AlreadyPublishedSourceReturn0,
    NewBudgetRejectedBeforeConstruction, NewConstructorFailedBeforePublication, NewInjectedFailureBeforePublication }
public readonly record struct New_NpcBlockEvent(string Kind,int ConstructorOrdinal,int? RawIndex,
    int CompletedConstructors,int ActualPublishedSlotsInBlock,int ChildLiveLogicalBytes,
    bool? PublishedSameRootReference,IReadOnlyList<string>? ActualManagedReleaseEvents=null);
public sealed record New_NpcWord14FunctionObservation(uint? ExplicitPrior,uint? ProjectedAfter,
    int IncrementCount,int? SourceStoreAddress,bool RepresentsWholePoolCurrentValue=false);
public sealed record New_NpcBlockMaterializationResult(New_NpcBlockMaterializationStatus Status,int BlockIndex,
    int SourceElementCount,long SourceArrayRequestBytes,int CompletedConstructors,int PublishedSlots,int? OriginalFunctionReturn,
    string? NewFailure,New_NpcWord14FunctionObservation Word14FunctionObservation,
    IReadOnlyList<New_NpcBlockEvent> Events,bool NativeUnwindExecuted=false,bool NpcDestructorExecuted=false,
    bool SourceIndexSetupPerformed=false,bool IdentityAssigned=false,bool ActorActivated=false,bool WorldRegistered=false);
public sealed record New_NpcBlockAccounting(int RegistrySlots,int PublishedBlocks,int ActualOwnedRootInstances,
    long NativeArrayLogicalBytes,long ActualRetainedChildLogicalBytes,long ActualObservedChildPeakLogicalBytes,
    long ActualAttemptedChildRequests,long ActualSuccessfulChildRequests,long ActualCumulativeChildRequestBytes,
    int ReservedLocalIndices,bool NativeCodeExecuted=false);
public enum New_OwnedNpcStorageState { OutOfRange, ReservedBlockZero, UnmaterializedBlock, ActualHeldInactiveRoot, ActualHeldLocallyReservedRoot }
public sealed record New_OwnedNpcStorageObservation(New_OwnedNpcStorageState State,int RawIndex,
    Recovered_NpcFreshConstruction? BorrowedActualRoot);
public enum New_OwnedNpcLocalIndexStatus { ReservedLocalIndex, Full, NeedsOwnedBlockMaterialization, NewGenerationExhausted }
public sealed record New_OwnedNpcLocalIndexReservation(New_OwnedNpcLocalIndexStatus Status,int BlockIndex,
    Recovered_LocalActorIndexHandle Handle,Recovered_NpcFreshConstruction? BorrowedActualRoot,
    bool SourceIndexSetupPerformed=false,bool SourceIdentityAssigned=false,bool ActorActivated=false);
public sealed record New_NpcOwnerDisposal(int ReleasedActualRoots,int UnlinkedRoots,int PreviouslyReleasedRoots,
    long ChildLiveBytesAfter,IReadOnlyList<int> ReverseOwnerReleaseRawIndices,IReadOnlyList<int> ReverseOwnerUnlinkRawIndices,
    IReadOnlyList<int> PreviouslyReleasedRawIndices,bool OwnershipViolationObserved,
    bool OriginalNpcDestructorsExecuted=false,bool OriginalPoolCleanupExecuted=false);

/// <summary>NEW private owner of actual fresh KNpc blocks. Old observation-only ActorPool APIs
/// are unchanged and never exposed through this owner. Published roots are borrowed under this
/// pool's exclusive lifetime ownership and must not be independently disposed. Callers must externally
/// serialize all borrowed reads and independent source field operations with pool disposal; the pool's
/// internal lock does not guarantee borrowed-object thread safety across calls. This slice does not
/// automatically perform those source operations or start actor lifecycle.</summary>
public sealed partial class New_OwnedNpcBlockPool : IDisposable
{
    public const int SourceElementStride=0x1a30;
    public const int HardMaximumRoots=32;
    public const int HardMaximumRegistrySlots=65536;
    private const int ChildRequests=9,ChildCumulative=2776,ChildPeak=1696,ChildHeld=1644;
    private readonly object gate=new();
    private readonly Recovered_SegmentedActorIndexPool indices;
    private readonly Recovered_NpcFreshConstruction?[] table;
    private readonly Recovered_NpcFreshConstruction[]?[] blocks;
    private readonly List<int> publicationOrder;
    private readonly New_NpcBlockLimits limits;
    private readonly bool compactRuntime;
    private int ownedRoots;private long nativeLogical,peakChild,attemptedRequests,successfulRequests,cumulativeBytes;
    private bool disposed;
    public int TotalIndexLimit { get; }
    public int BlockStride { get; }
    public int BlockCount=>TotalIndexLimit/BlockStride;

    public New_OwnedNpcBlockPool(int totalIndexLimit,int blockStride,New_NpcBlockLimits? newLimits=null,
        ulong newInitialLocalGeneration=0):this(totalIndexLimit,blockStride,newLimits,newInitialLocalGeneration,false) { }
    private New_OwnedNpcBlockPool(int totalIndexLimit,int blockStride,New_NpcBlockLimits? newLimits,
        ulong newInitialLocalGeneration,bool compactRuntime)
    {
        this.compactRuntime=compactRuntime;
        limits=newLimits??new();ValidateLimits(limits,compactRuntime);
        if(blockStride<2||totalIndexLimit<blockStride||totalIndexLimit%blockStride!=0||totalIndexLimit>limits.MaximumRegistrySlots)
            throw new ArgumentOutOfRangeException(nameof(totalIndexLimit),"NEW owner requires exact positive complete blocks and bounded registry slots");
        TotalIndexLimit=totalIndexLimit;BlockStride=blockStride;publicationOrder=new(BlockCount);
        table=new Recovered_NpcFreshConstruction?[totalIndexLimit];blocks=new Recovered_NpcFreshConstruction[BlockCount][];
        indices=new(totalIndexLimit,blockStride,new bool[BlockCount],newInitialLocalGeneration);
        // NEW empty managed registry only. Does not impersonate4baeaa, which calls native cleanup
        // and eagerly builds block0. No implicit NPC maximum, native pool value or warm state exists.
    }
    private static void ValidateLimits(New_NpcBlockLimits l,bool compactRuntime)
    {
        int hardRoots=compactRuntime?New_CompactHardMaximumRoots:HardMaximumRoots;
        int hardRegistry=compactRuntime?New_CompactHardMaximumRegistrySlots:HardMaximumRegistrySlots;
        if(l.MaximumOwnedRoots<0||l.MaximumOwnedRoots>hardRoots||l.MaximumRegistrySlots<2||l.MaximumRegistrySlots>hardRegistry||
            l.MaximumNativeArrayLogicalBytes<0||l.MaximumNativeArrayLogicalBytes>hardRoots*(SourceElementStride+8L)||
            l.MaximumHeldChildLogicalBytes<0||l.MaximumHeldChildLogicalBytes>hardRoots*(long)ChildHeld||
            l.MaximumChildRequestBytesPerBlock<0||l.MaximumChildRequestBytesPerBlock>hardRoots*(long)ChildCumulative||
            l.MaximumChildPeakLogicalBytes<0||l.MaximumChildPeakLogicalBytes>hardRoots*(long)ChildHeld+ChildPeak-ChildHeld||
            l.MaximumChildRequestsPerBlock<0||l.MaximumChildRequestsPerBlock>hardRoots*ChildRequests)
            throw new ArgumentOutOfRangeException(nameof(l),"NEW selected storage profile exceeds hard count/logical-byte bounds");
    }
    public static long Recovered_SourceArrayRequestBytes(int sourceStride)
    {
        if(sourceStride<2)throw new ArgumentOutOfRangeException(nameof(sourceStride));
        //4bc81e IMUL0x346;4bc825 ADD1;4bc829 SHL3. Independent of any managed allocation.
        return checked(((long)(sourceStride-1)*0x346+1)*8);
    }
    private void Live(){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedNpcBlockPool));}
    private void BlockRange(int b){if(b<0||b>=BlockCount)throw new ArgumentOutOfRangeException(nameof(b));}
    private int PublishedSlots(int b){int n=0;for(int j=1;j<BlockStride;j++)if(table[b*BlockStride+j] is not null)n++;return n;}
    private long ChildLive()
    {
        long n=0;foreach(var block in blocks)if(block is not null)foreach(var root in block)
        {var a=root.ReadManagedAccounting();if(a.LiveLogicalBytes!=ChildHeld)throw new InvalidOperationException("Borrowed root was disposed outside its owning pool");n+=a.LiveLogicalBytes;}
        return n;
    }
    public New_NpcBlockAccounting ReadAccounting()
    {lock(gate){Live();return new(TotalIndexLimit,publicationOrder.Count,ownedRoots,nativeLogical,ChildLive(),peakChild,attemptedRequests,successfulRequests,cumulativeBytes,indices.Count);}}

    public New_NpcBlockMaterializationResult New_MaterializeBlockAt4bc7c8(int blockIndex,uint? explicitWord14AtEntry=null)
    {lock(gate){Live();return Materialize(blockIndex,explicitWord14AtEntry,null);}}
    // Internal finite NEW failure ordinal uses the actual fresh constructor's established backing
    // failure seam. No public factory/delegate/bool can substitute a materialized object.
    internal New_NpcBlockMaterializationResult MaterializeForTest(int blockIndex,int failConstructorOrdinal,
        int failBackingRequest=1,bool failAfterAllConstructors=false,uint? explicitWord14AtEntry=null)
    {lock(gate){Live();if(failConstructorOrdinal<1||failConstructorOrdinal>=BlockStride||failBackingRequest is <1 or >9)throw new ArgumentOutOfRangeException();return Materialize(blockIndex,explicitWord14AtEntry,new(failConstructorOrdinal,failBackingRequest,failAfterAllConstructors));}}
    private sealed record Fault(int ConstructorOrdinal,int BackingRequest,bool AfterAllConstructors);
    private New_NpcBlockMaterializationResult Materialize(int b,uint? prior,Fault? fault)
    {
        BlockRange(b);int n=BlockStride-1;long request=Recovered_SourceArrayRequestBytes(BlockStride);
        New_NpcBlockMaterializationResult Empty(New_NpcBlockMaterializationStatus status,string? error,int? returned)=>
            new(status,b,n,request,0,0,returned,error,new(prior,prior,0,null),Array.Empty<New_NpcBlockEvent>());
        long heldBefore=ChildLive(); // NEW owner guard detects externally disposed borrowed roots first.
        // Source checks table[block*stride+1] before the allocation. Only this private builder sets it.
        if(table[b*BlockStride+1] is not null)return Empty(New_NpcBlockMaterializationStatus.AlreadyPublishedSourceReturn0,null,0);
        long admittedPeak=checked(heldBefore+(long)(n-1)*ChildHeld+ChildPeak);
        if(n>limits.MaximumOwnedRoots-ownedRoots||request>limits.MaximumNativeArrayLogicalBytes-nativeLogical||
            (long)n*ChildHeld>limits.MaximumHeldChildLogicalBytes-heldBefore||
            (long)n*ChildCumulative>limits.MaximumChildRequestBytesPerBlock||n*ChildRequests>limits.MaximumChildRequestsPerBlock||
            admittedPeak>limits.MaximumChildPeakLogicalBytes)
            return Empty(New_NpcBlockMaterializationStatus.NewBudgetRejectedBeforeConstruction,"NEW exact block request exceeds object/native-logical/child payload budget; source stride not reduced",null);
        // All finite audit/result capacity is allocated before the source construction/publication segment.
        var temporary=new Recovered_NpcFreshConstruction[n];var events=new List<New_NpcBlockEvent>(2*n+3);int completed=0;
        string? failure=null;var failedStatus=New_NpcBlockMaterializationStatus.NewConstructorFailedBeforePublication;
        try
        {
            for(int i=0;i<n;i++)
            {
                var ctorLimit=fault is {AfterAllConstructors:false}&&fault.ConstructorOrdinal==i+1?
                    new Recovered_NpcConstructionLimits(FailBeforeAllocationRequest:fault.BackingRequest):null;
                var made=compactRuntime?Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c(ctorLimit):
                    Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c(ctorLimit);var a=made.Accounting;
                attemptedRequests+=a.AttemptedRequests;successfulRequests+=a.SuccessfulRequests;cumulativeBytes+=a.CumulativeLogicalBytes;
                peakChild=Math.Max(peakChild,heldBefore+(long)completed*ChildHeld+a.PeakLogicalBytes);
                if(made.State is null)
                {
                    if(a.LiveLogicalBytes!=0)throw new InvalidOperationException("Failed fresh constructor retained backing ownership");
                    failure=made.NewFailure??"Fresh constructor returned no root";
                    events.Add(new("ActualFreshConstructorFailed",i+1,null,completed,PublishedSlots(b),a.LiveLogicalBytes,null));break;
                }
                temporary[i]=made.State;completed++;
                if(made.NewFailure is not null||a.SuccessfulRequests!=ChildRequests||a.CumulativeLogicalBytes!=ChildCumulative||
                    a.PeakLogicalBytes!=ChildPeak||a.LiveLogicalBytes!=ChildHeld||made.State.CurrentVirtualType!="KNpc")
                    throw new InvalidOperationException("Frozen actual fresh construction/accounting contract changed");
                events.Add(new("ActualFreshConstructorCompleted",i+1,null,completed,PublishedSlots(b),a.LiveLogicalBytes,null));
            }
        }
        catch
        {
            // Actual reverse Dispose, never a claim of native5a91fc/delete[]/_Unwind_Resume.
            Rollback();throw;
        }
        if(failure is null&&fault is{AfterAllConstructors:true})
        {failure="NEW internal test failure before first pointer publication";failedStatus=New_NpcBlockMaterializationStatus.NewInjectedFailureBeforePublication;}
        if(failure is not null)
        {
            Rollback();return new(failedStatus,b,n,request,completed,0,null,failure,new(prior,prior,0,null),events.AsReadOnly());
        }
        // No public root/callback exists before this point. Every real constructor completed.
        //4bc8fb..4bc926 publishes local1..stride-1 in ascending table order; reserved zero stays null.
        New_NpcBlockEvent[] publicationEvents;New_NpcBlockMaterializationResult result;
        try
        {
            publicationEvents=new New_NpcBlockEvent[n];
            var increment=new New_NpcWord14FunctionObservation(prior,prior.HasValue?unchecked(prior.Value+1):null,1,0x4bc936);
            result=new(New_NpcBlockMaterializationStatus.PublishedActualRoots,b,n,request,completed,n,1,null,increment,events.AsReadOnly());
        }
        catch { Rollback();throw; }
        // NEW serialized publication has no interleaving callback or native atomicity claim.
        // Struct event storage/list capacity are preallocated. Each event observes the actual table
        // AFTER its store, rather than predicting a true pointer relationship in advance.
        for(int i=0;i<n;i++)
        {
            int raw=b*BlockStride+i+1;table[raw]=temporary[i];
            publicationEvents[i]=new("PointerPublishedAt4bc903",i+1,raw,completed,PublishedSlots(b),
                temporary[i].ReadManagedAccounting().LiveLogicalBytes,ReferenceEquals(table[raw],temporary[i]));
        }
        events.AddRange(publicationEvents);
        blocks[b]=temporary;publicationOrder.Add(b);ownedRoots+=n;nativeLogical+=request;
        if(!indices.Recovered_RecordObservedMaterializedBlock(b))throw new InvalidOperationException("Private registry/index materialization disagreement");
        return result;
        void Rollback()
        {
            Exception? cleanupFailure=null;
            for(int i=completed-1;i>=0;i--)
            {
                var root=temporary[i];if(root is null)continue;
                try
                {
                    root.Dispose();var after=root.ReadManagedAccounting();
                    if(after.LiveLogicalBytes!=0)throw new InvalidOperationException("Root Dispose did not end its actual backing ownership");
                    temporary[i]=null!; // Clear only after real release; never retry a successful Dispose.
                    events.Add(new("ActualReverseDisposeBeforePublication",i+1,null,completed,PublishedSlots(b),after.LiveLogicalBytes,null,
                        Array.AsReadOnly(root.CopyNewOwnerReleaseEvents())));
                }
                catch(Exception ex) { cleanupFailure??=ex; } // Attempt remaining earlier roots exactly once.
            }
            if(cleanupFailure is not null)throw cleanupFailure; // No ordinary result can claim complete cleanup.
        }
    }

    public New_OwnedNpcStorageObservation New_InspectRawStorageIndex(int rawIndex)
    {
        lock(gate)
        {
            Live();if(rawIndex<0||rawIndex>=TotalIndexLimit)return new(New_OwnedNpcStorageState.OutOfRange,rawIndex,null);
            if(rawIndex%BlockStride==0)return new(New_OwnedNpcStorageState.ReservedBlockZero,rawIndex,null);
            var root=table[rawIndex];if(root is null)return new(New_OwnedNpcStorageState.UnmaterializedBlock,rawIndex,null);
            _=root.CurrentVirtualType;return new(indices.Recovered_IsLocalIndexReserved(rawIndex)?
                New_OwnedNpcStorageState.ActualHeldLocallyReservedRoot:New_OwnedNpcStorageState.ActualHeldInactiveRoot,rawIndex,root);
        }
    }
    public New_OwnedNpcLocalIndexReservation New_ReserveLocalIndex()
    {
        lock(gate)
        {
            Live();_=ChildLive();var a=indices.Recovered_ReserveLocalIndex();
            var status=a.Status switch{
                Recovered_ActorIndexAllocationStatus.ReservedLocalIndex=>New_OwnedNpcLocalIndexStatus.ReservedLocalIndex,
                Recovered_ActorIndexAllocationStatus.Full=>New_OwnedNpcLocalIndexStatus.Full,
                Recovered_ActorIndexAllocationStatus.NeedsUnrestoredBlockConstruction=>New_OwnedNpcLocalIndexStatus.NeedsOwnedBlockMaterialization,
                _=>New_OwnedNpcLocalIndexStatus.NewGenerationExhausted};
            var root=status==New_OwnedNpcLocalIndexStatus.ReservedLocalIndex?table[a.Handle.RawIndex]:null;
            if(status==New_OwnedNpcLocalIndexStatus.ReservedLocalIndex&&root is null)throw new InvalidOperationException("Reserved index has no actual held root");
            return new(status,a.BlockIndex,a.Handle,root);
        }
    }
    public bool New_IsCurrentLocalHandle(Recovered_LocalActorIndexHandle handle)
    {lock(gate){Live();return indices.Recovered_IsCurrentLocalHandle(handle);}}
    public bool New_ReleaseLocalIndexOnly(Recovered_LocalActorIndexHandle handle)
    {lock(gate){Live();return indices.Recovered_ReleaseLocalIndex(handle);}}
    public int[] New_CopyReservedLocalIndices(){lock(gate){Live();return indices.Recovered_CopyActiveRawIndices();}}
    public New_NpcOwnerDisposal New_DisposeOwnedRoots()
    {
        lock(gate)
        {
            Live();var released=new List<int>(ownedRoots);var unlinked=new List<int>(ownedRoots);var previouslyReleased=new List<int>(ownedRoots);
            for(int p=publicationOrder.Count-1;p>=0;p--)
            {
                int b=publicationOrder[p];var roots=blocks[b]!;
                for(int i=roots.Length-1;i>=0;i--)
                {
                    int raw=b*BlockStride+i+1;
                    if(roots[i].ReadManagedAccounting().LiveLogicalBytes==0)
                        previouslyReleased.Add(raw); // Detected ownership violation, not credited as this owner's Dispose.
                    else { roots[i].Dispose();released.Add(raw); }
                    if(roots[i].ReadManagedAccounting().LiveLogicalBytes!=0)throw new InvalidOperationException("Actual backing survived owner disposal");
                    unlinked.Add(raw);table[raw]=null;roots[i]=null!;
                }
                blocks[b]=null;
            }
            ownedRoots=0;nativeLogical=0;publicationOrder.Clear();disposed=true;
            return new(released.Count,unlinked.Count,previouslyReleased.Count,0,released.AsReadOnly(),unlinked.AsReadOnly(),previouslyReleased.AsReadOnly(),previouslyReleased.Count!=0);
        }
    }
    public void Dispose()=>New_DisposeOwnedRoots();
}
