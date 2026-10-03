using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.NpcPoolInitialization.Tests")]
namespace Jianxia2.Server.GS.Actors;

public sealed record New_NpcColdPoolLimits(New_NpcBlockLimits? BlockLimits=null,
    int MaximumDenseHelpers=64,long MaximumSourceMetadataLogicalBytes=65536);
public enum New_NpcColdInitializationStatus { ReadyNormalColdPath, NewRejectedBeforeConstruction, NewManagedAbort }
public readonly record struct New_NpcColdInitializationResult(Recovered_ColdNpcPool? State,
    New_NpcColdInitializationStatus Status,int? OriginalInitializerReturn,string? NewFailure,
    New_NpcBlockMaterializationResult? FirstBlock,New_NpcOwnerDisposal? NewCleanup);
public readonly record struct Recovered_NpcColdPoolState(int TotalAt08,int StrideAt0c,int BlockCountAt10,
    uint WordAt14,uint WordAt20,int ActualOwnedRoots,int ReservedLocalIndices,
    long SourceMetadataLogicalBytes,int ColdConstructorKnownPrefixBytes,int ColdAllocationUnknownTailBytes);
public enum New_NpcColdReservationStatus { ReservedLocalIndex, Full, NewGenerationExhausted, NewBlockMaterializationStopped }
public readonly record struct New_NpcColdReservation(New_NpcColdReservationStatus Status,
    Recovered_LocalActorIndexHandle LocalHandle,Recovered_NpcFreshConstruction? BorrowedActualRoot,
    bool UsedLazyCreationBranch,uint Word14Before,uint Word14After,
    New_NpcBlockMaterializationResult? BlockMaterialization,
    bool SourceIndexSetupPerformed=false,bool SourceIdentityAssigned=false,bool ActorActivated=false);
public readonly record struct New_NpcColdRelease(bool ReleasedLocalIndex,uint Word14Before,uint Word14After,
    bool SourceActorCleanupPerformed=false);

/// <summary>Finite source-normal cold pool initialization and source +14 arithmetic over one
/// privately held registry/dense owner. No warm import/reinitialization or native cleanup exists.
/// Borrowed roots retain this pool's exclusive lifetime; callers must externally serialize reads
/// and independent source operations with disposal and must not independently Dispose roots.</summary>
public sealed class Recovered_ColdNpcPool : IDisposable
{
    private readonly object gate=new();
    private New_OwnedNpcBlockPool? held;
    private int total,stride,blockCount;
    private uint word14,word20;
    private bool disposed;
    private long metadataLogical;
    // This explicit cold state is produced here, never accepted as a caller boolean or snapshot.
    //4bae52 writes registry null, +8/c/10/14 zero, helper null, +20 zero; +24..27 remains unknown.
    // The one held owner replaces the two native allocation roots only after metadata creation.
    private Recovered_ColdNpcPool()
    {held=null;total=0;stride=0;blockCount=0;word14=0;word20=0;metadataLogical=0;}

    public static New_NpcColdInitializationResult Recovered_InitializeColdAt4baeaa(int totalIndexLimit,
        int blockStride,New_NpcColdPoolLimits? newLimits=null)
        =>Initialize(totalIndexLimit,blockStride,newLimits,null,false);
    public static New_NpcColdInitializationResult Recovered_InitializeConfiguredAt4b08c7(int configuredMaximum,
        New_NpcColdPoolLimits? newLimits=null)
        =>Initialize(configuredMaximum,configuredMaximum/10,newLimits,null,false);
    internal sealed record Fault(bool BeforeMetadata=false,bool AfterMetadata=false,bool BeforeReturn=false,
        int FailConstructorOrdinal=0,int FailBackingRequest=1,bool BeforeBlockPublication=false);
    internal static New_NpcColdInitializationResult InitializeForTest(int total,int stride,
        New_NpcColdPoolLimits? limits,Fault fault)=>Initialize(total,stride,limits,fault,false);

    internal static New_NpcColdInitializationResult InitializeCompactRuntime(int maximum,New_NpcColdPoolLimits? limits)
        =>Initialize(maximum,maximum/10,limits,null,true);

    public static long Recovered_SourceMetadataLogicalBytes(int totalIndexLimit,int blockStride)
    {
        if(blockStride<2||totalIndexLimit<blockStride||totalIndexLimit%blockStride!=0)
            throw new ArgumentOutOfRangeException(nameof(totalIndexLimit));
        //40 pool bytes, registry8*total, helper array16*blocks+8 cookie, backing8*stride each.
        return checked(40L+8L*totalIndexLimit+16L*(totalIndexLimit/blockStride)+8+8L*totalIndexLimit);
    }
    private static New_NpcColdInitializationResult Initialize(int n,int s,New_NpcColdPoolLimits? requested,Fault? fault,bool compactRuntime)
    {
        var limits=requested??new();
        var blockLimits=limits.BlockLimits??(compactRuntime?New_OwnedNpcBlockPool.New_CompactRuntimeDefaultLimits():new());
        int registryCeiling=compactRuntime?New_OwnedNpcBlockPool.New_CompactHardMaximumRegistrySlots:New_OwnedNpcBlockPool.HardMaximumRegistrySlots;
        New_NpcColdInitializationResult Reject(string reason)=>new(null,New_NpcColdInitializationStatus.NewRejectedBeforeConstruction,null,reason,null,null);
        if(s<2||n<s||n%s!=0||n>blockLimits.MaximumRegistrySlots||n>registryCeiling)
            return Reject("NEW complete-block positive dimensions/registry budget rejected before cold construction");
        if(limits.MaximumDenseHelpers is <1 or >1024||limits.MaximumSourceMetadataLogicalBytes is <0 or >2097152||
            n/s>limits.MaximumDenseHelpers||Recovered_SourceMetadataLogicalBytes(n,s)>limits.MaximumSourceMetadataLogicalBytes)
            return Reject("NEW helper count/source metadata logical budget rejected before cold construction");
        // First block admission is whole-block and precedes any actual root construction.
        int roots=s-1;
        if(roots>blockLimits.MaximumOwnedRoots||New_OwnedNpcBlockPool.Recovered_SourceArrayRequestBytes(s)>blockLimits.MaximumNativeArrayLogicalBytes||
            1644L*roots>blockLimits.MaximumHeldChildLogicalBytes||2776L*roots>blockLimits.MaximumChildRequestBytesPerBlock||
            1644L*(roots-1)+1696>blockLimits.MaximumChildPeakLogicalBytes||9L*roots>blockLimits.MaximumChildRequestsPerBlock)
            return Reject("NEW exact first-block root/native-logical/child budget rejected before cold construction");
        var pool=new Recovered_ColdNpcPool();New_NpcBlockMaterializationResult? first=null;
        try
        {
            // Cold4bc6b4 skips both non-null teardown arms; its scalar reset is explicit.
            pool.total=0;pool.stride=0;pool.blockCount=0;pool.word14=0;pool.word20=0;
            pool.total=n;pool.stride=s;pool.blockCount=n/s;
            if(fault?.BeforeMetadata==true)throw new InvalidOperationException("NEW before actual metadata creation");
            // Managed metadata is one combined constructor: NOT a trace of native intermediate
            // malloc/shell publication/backing steps. The existing actual table and dense maps
            // are used unchanged for normal complete state; no duplicate index authority exists.
            pool.held=compactRuntime?New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(n,s,blockLimits):new(n,s,blockLimits);
            pool.metadataLogical=Recovered_SourceMetadataLogicalBytes(n,s);
            if(fault?.AfterMetadata==true)throw new InvalidOperationException("NEW after actual metadata creation");
            first=pool.Materialize(0,fault);
            if(first.Status!=New_NpcBlockMaterializationStatus.PublishedActualRoots)
            {
                var cleanup=pool.DisposeCore();
                return new(null,New_NpcColdInitializationStatus.NewManagedAbort,null,first.NewFailure,first,cleanup);
            }
            if(fault?.BeforeReturn==true)throw new InvalidOperationException("NEW after first block publication before factory return");
            // Value result needs no post-publication result allocation. Only now may roots escape.
            return new(pool,New_NpcColdInitializationStatus.ReadyNormalColdPath,1,null,first,null);
        }
        catch(Exception ex) when(ex is OutOfMemoryException or ArgumentException or InvalidOperationException)
        {
            var cleanup=pool.held is null?null:pool.DisposeCore();
            return new(null,New_NpcColdInitializationStatus.NewManagedAbort,null,ex.Message,first,cleanup);
        }
    }
    private void Live(){if(disposed||held is null)throw new ObjectDisposedException(nameof(Recovered_ColdNpcPool));}
    public Recovered_NpcColdPoolState ReadCurrentState()
    {
        lock(gate){Live();var a=held!.ReadAccounting();return new(total,stride,blockCount,word14,word20,
            a.ActualOwnedRootInstances,a.ReservedLocalIndices,metadataLogical,36,4);}
    }
    public New_NpcBlockAccounting ReadActualBlockAccounting(){lock(gate){Live();return held!.ReadAccounting();}}
    public New_OwnedNpcStorageObservation Recovered_InspectRawStorageIndex(int rawIndex)
    {lock(gate){Live();return held!.New_InspectRawStorageIndex(rawIndex);}}
    public int[] New_CopyReservedLocalIndices(){lock(gate){Live();return held!.New_CopyReservedLocalIndices();}}
    public bool New_IsCurrentLocalHandle(Recovered_LocalActorIndexHandle handle)
    {lock(gate){Live();return held!.New_IsCurrentLocalHandle(handle);}}
    public New_NpcBlockMaterializationResult Recovered_MaterializeBlockAt4bc7c8(int blockIndex)
    {lock(gate){Live();return Materialize(blockIndex,null);}}
    private New_NpcBlockMaterializationResult Materialize(int blockIndex,Fault? fault)
    {
        var result=fault is{FailConstructorOrdinal:>0}?
            held!.MaterializeForTest(blockIndex,fault.FailConstructorOrdinal,fault.FailBackingRequest,fault.BeforeBlockPublication,word14):
            held!.New_MaterializeBlockAt4bc7c8(blockIndex,word14);
        if(result.Status==New_NpcBlockMaterializationStatus.PublishedActualRoots)
            word14=unchecked(word14+1); //4bc936; no allocation follows before authority commit.
        return result;
    }
    public New_NpcColdReservation Recovered_ReserveLocalIndexAt4d5f80()
    {lock(gate){Live();return Reserve(null);}}
    internal New_NpcColdReservation ReserveForTest(Fault fault)
    {lock(gate){Live();return Reserve(fault);}}
    private New_NpcColdReservation Reserve(Fault? fault)
    {
        uint before=word14;var allocation=held!.ReserveActualLocalWithoutResultAllocation();
        if(allocation.Index.Status==Recovered_ActorIndexAllocationStatus.ReservedLocalIndex)
        {
            if(allocation.PreviousUsed==0)word14=unchecked(word14-1); //4d600a
            return new(New_NpcColdReservationStatus.ReservedLocalIndex,allocation.Index.Handle,allocation.Root,false,before,word14,null);
        }
        if(allocation.Index.Status==Recovered_ActorIndexAllocationStatus.Full)
            return new(New_NpcColdReservationStatus.Full,default,null,false,before,word14,null);
        if(allocation.Index.Status==Recovered_ActorIndexAllocationStatus.NewGenerationExhausted)
            return new(New_NpcColdReservationStatus.NewGenerationExhausted,default,null,false,before,word14,null);
        var materialized=Materialize(allocation.Index.BlockIndex,fault);
        if(materialized.Status!=New_NpcBlockMaterializationStatus.PublishedActualRoots)
            return new(New_NpcColdReservationStatus.NewBlockMaterializationStopped,default,null,true,before,word14,materialized);
        allocation=held.ReserveActualLocalWithoutResultAllocation();
        // One external owner, no reentrant callbacks. After missing scan/creation the same block wins.
        // Crucially4d60b3 consumes its first member without4d600a's decrement.
        if(allocation.Index.Status==Recovered_ActorIndexAllocationStatus.NewGenerationExhausted)
            return new(New_NpcColdReservationStatus.NewGenerationExhausted,default,null,true,before,word14,materialized);
        if(allocation.Index.Status!=Recovered_ActorIndexAllocationStatus.ReservedLocalIndex||allocation.Index.BlockIndex!=materialized.BlockIndex)
            throw new InvalidOperationException("Same-registry lazy creation selection invariant failed");
        return new(New_NpcColdReservationStatus.ReservedLocalIndex,allocation.Index.Handle,allocation.Root,true,before,word14,materialized);
    }
    public New_NpcColdRelease Recovered_ReleaseLocalIndexAt4d5000(Recovered_LocalActorIndexHandle handle)
    {
        lock(gate)
        {
            Live();uint before=word14;var released=held!.ReleaseActualLocalWithoutResultAllocation(handle);
            if(released.Released&&released.RemainingUsed==0)word14=unchecked(word14+1); //4d50d8
            return new(released.Released,before,word14);
        }
    }
    public New_NpcOwnerDisposal New_DisposeOwnedRoots(){lock(gate){Live();return DisposeCore();}}
    private New_NpcOwnerDisposal DisposeCore()
    {
        var receipt=held!.New_DisposeOwnedRoots();held=null;disposed=true;
        // Actual managed owner cleanup. No claim of native helper destructors/4bdd5c/5a91fc.
        // Historical caller receipts remain values; there is no live current+14 after disposal.
        return receipt;
    }
    public void Dispose()=>New_DisposeOwnedRoots();
}

/// <summary>Explicit NEW compact-runtime cold initialization. Source maximum is passed unchanged
/// and divided by ten with signed truncation. The ordinary audit API and its limits are unchanged.</summary>
public static class New_CompactRuntimeColdNpcPool
{
    public static New_NpcColdPoolLimits New_CompactRuntimeDefaultLimits()
        =>new(New_OwnedNpcBlockPool.New_CompactRuntimeDefaultLimits());
    public static New_NpcColdInitializationResult New_InitializeCompactRuntimeConfiguredAt4b08c7(
        int configuredMaximum,New_NpcColdPoolLimits? newLimits=null)
        =>Recovered_ColdNpcPool.InitializeCompactRuntime(configuredMaximum,newLimits);
}
