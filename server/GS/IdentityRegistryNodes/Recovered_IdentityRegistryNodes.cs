using System.Buffers.Binary;

namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_IdentityIndexPair(uint Key, int MappedValue);
public sealed record Recovered_IdentityNodeLimits(int MaxLiveLogicalBytes, int MaxCumulativeLogicalBytes,
    int MaxRequests, int FailBeforeRequest=0);
public readonly record struct Recovered_IdentityNodeAccounting(int AttemptedRequests,int SuccessfulRequests,
    int CumulativeLogicalBytes,int PeakLogicalBytes,int LiveLogicalBytes,int LiveNodes);
public readonly record struct Recovered_IdentityNodeEvent(int SourceSite,string Action,int Offset,int Width);
public readonly record struct Recovered_IdentityNodeResult(Recovered_IdentityRegistryNode? Node,string? NewFailure);

/// <summary>NEW owned memory backend for the fixed count=1 normal 0x4d8482 node path.
/// This is not a registry: it never links a node, calls rebalance, increments a tree
/// count or registers an NPC. Source allocator hooks/unwind are not executed.</summary>
public sealed class Recovered_IdentityNodeArena : IDisposable
{
    private readonly Recovered_IdentityNodeLimits limits;
    private readonly LinkedList<Recovered_IdentityRegistryNode> live=[];
    private Recovered_IdentityNodeAccounting accounting;
    private bool disposed;
    public Recovered_IdentityNodeArena(Recovered_IdentityNodeLimits limits) : this(limits, 163840) { }
    /// <summary>NEW opt-in template-query allocation profile, at most 8192 managed
    /// index nodes. This is not an original GS allocator limit; default remains 4096.</summary>
    public static Recovered_IdentityNodeArena New_ForTemplateQuery8192(Recovered_IdentityNodeLimits limits)
        => new(limits, 327680);
    private Recovered_IdentityNodeArena(Recovered_IdentityNodeLimits limits, int newMaximumLiveBytes)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if((limits.MaxLiveLogicalBytes < 0 || limits.MaxLiveLogicalBytes > newMaximumLiveBytes)||limits.MaxCumulativeLogicalBytes is <0 or >40000000
            ||limits.MaxRequests is <0 or >1000000||limits.FailBeforeRequest<0||limits.FailBeforeRequest>limits.MaxRequests)
            throw new ArgumentOutOfRangeException(nameof(limits));
        this.limits=limits;
    }
    private void RequireLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_IdentityNodeArena));}
    internal void RequireOwned(Recovered_IdentityRegistryNode node)
    {
        RequireLive();ArgumentNullException.ThrowIfNull(node);
        if(!ReferenceEquals(node.Owner,this))throw new InvalidOperationException("NEW wrong-owner guard");
        if(node.Link.List!=live||node.Released)throw new ObjectDisposedException(nameof(Recovered_IdentityRegistryNode));
    }
    public Recovered_IdentityNodeAccounting ReadAccounting()=>accounting;
    public Recovered_IdentityNodeResult Recovered_CreateNodeAt4d8482(Recovered_IdentityIndexPair pair)
    {
        RequireLive();
        if(accounting.AttemptedRequests>=limits.MaxRequests)return new(null,"NEW allocation-request budget");
        accounting=accounting with{AttemptedRequests=accounting.AttemptedRequests+1};
        if(accounting.AttemptedRequests==limits.FailBeforeRequest)return new(null,"NEW deterministic pre-allocation failure");
        if(accounting.CumulativeLogicalBytes>limits.MaxCumulativeLogicalBytes-40)return new(null,"NEW cumulative logical-byte budget");
        if(accounting.LiveLogicalBytes>limits.MaxLiveLogicalBytes-40)return new(null,"NEW live logical-byte budget");
        Recovered_IdentityRegistryNode node;
        try { node=new(this,pair); }
        catch(OutOfMemoryException){return new(null,"NEW CLR allocation unavailable; no published node");}
        // The node owns its 40-byte array and its list link before publication. AddLast
        // with an existing link has no further capacity allocation. CLR object overhead
        // is deliberately absent from source-request byte accounting. The readonly
        // result struct and accounting updates require no post-publication allocation.
        live.AddLast(node.Link);
        int bytes=accounting.LiveLogicalBytes+40;
        accounting=accounting with{SuccessfulRequests=accounting.SuccessfulRequests+1,
            CumulativeLogicalBytes=accounting.CumulativeLogicalBytes+40,LiveLogicalBytes=bytes,
            PeakLogicalBytes=Math.Max(accounting.PeakLogicalBytes,bytes),LiveNodes=accounting.LiveNodes+1};
        return new(node,null);
    }
    /// <summary>Normal node destruction at 0x4d6d7e, with a NEW owned managed release
    /// for native delete[]. Pair/allocator destructor bodies are proved no-write leaves.</summary>
    public void Recovered_ReleaseNodeAt4d6d7e(Recovered_IdentityRegistryNode node)
    {
        RequireOwned(node);node.ReleaseOwnedArray();live.Remove(node.Link);
        accounting=accounting with{LiveLogicalBytes=accounting.LiveLogicalBytes-40,LiveNodes=accounting.LiveNodes-1};
    }
    /// <summary>NEW owner cleanup of remaining unlinked nodes in reverse allocation
    /// order. It is not the original tree clear traversal or outer destructor.</summary>
    public void Dispose()
    {
        RequireLive();while(live.Last is not null)Recovered_ReleaseNodeAt4d6d7e(live.Last.Value);disposed=true;
    }
}

/// <summary>Actual owned 40-byte pre-link storage. Only pair bytes +0x20..+0x27 are
/// source-known; CLR zeros in the first 32 bytes are never source observations.</summary>
public sealed class Recovered_IdentityRegistryNode : IDisposable
{
    internal Recovered_IdentityNodeArena Owner { get; }
    internal LinkedListNode<Recovered_IdentityRegistryNode> Link { get; }
    internal bool Released { get; private set; }
    private byte[]? storage;
    private readonly Recovered_IdentityIndexPair constructorPair;
    internal Recovered_IdentityRegistryNode(Recovered_IdentityNodeArena owner,Recovered_IdentityIndexPair pair)
    {
        Owner=owner;Link=new(this);storage=new byte[40];constructorPair=pair;WritePair(pair);
    }
    private void WritePair(Recovered_IdentityIndexPair pair)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(storage!.AsSpan(32,4),pair.Key);
        BinaryPrimitives.WriteInt32LittleEndian(storage.AsSpan(36,4),pair.MappedValue);
    }
    public Recovered_IdentityIndexPair CurrentPair
    {
        get {Owner.RequireOwned(this);return new(BinaryPrimitives.ReadUInt32LittleEndian(storage!.AsSpan(32,4)),BinaryPrimitives.ReadInt32LittleEndian(storage.AsSpan(36,4)));}
    }
    /// <summary>Complete nonnull owned-destination branch of 0x4d86c8. This component
    /// has no linked nodes. It does not permit mutation of keys in a published tree.</summary>
    public void Recovered_CopyPairAt4d86c8(Recovered_IdentityIndexPair pair)
    {Owner.RequireOwned(this);WritePair(pair);}
    /// <summary>Exact mapped DWORD write used at caller 0x4caaf3, at node+0x24.
    /// This primitive changes only the owned value; it does not assert that the prior
    /// registry lookup/insertion occurred or publish this pre-link storage.</summary>
    public void Recovered_StoreMappedValueAt4caaf3(int value)
    {Owner.RequireOwned(this);BinaryPrimitives.WriteInt32LittleEndian(storage!.AsSpan(36,4),value);}
    public byte[] CopyCurrentPairBytes(){Owner.RequireOwned(this);return storage!.AsSpan(32,8).ToArray();}
    public byte?[] CopySourceByteObservations()
    {
        Owner.RequireOwned(this);var result=new byte?[40];for(int i=32;i<40;i++)result[i]=storage![i];return result;
    }
    public Recovered_IdentityIndexPair ConstructorPairHistory=>constructorPair;
    public Recovered_IdentityNodeEvent[] CopyNormalConstructionHistory()=>[
        new(0x4d875a,"NEW owned allocation for source 40-byte request",0,40),
        new(0x4d86e8,"source placement helper returns supplied pair destination",32,8),
        new(0x4d86fc,"source pair copy",32,8),
        new(0x4d84f5,"source allocator destructor: proved no writes",-1,0)];
    public Recovered_IdentityNodeEvent[] CopyNormalReleaseHistory()=>Released?[
        new(0x4d6db6,"source pair destructor: proved no writes",32,8),
        new(0x4d6de3,"source allocator destructor: proved no writes",-1,0),
        new(0x4d860d,"NEW owned release for source delete[] boundary",0,40)]:[];
    internal void ReleaseOwnedArray(){storage=null;Released=true;}
    public void Dispose()=>Owner.Recovered_ReleaseNodeAt4d6d7e(this);
}
