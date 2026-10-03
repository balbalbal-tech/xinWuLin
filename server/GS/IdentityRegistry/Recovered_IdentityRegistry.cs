namespace Jianxia2.Server.GS.Actors;

/// <summary>Finite source-shaped uint32-to-int32 registry with explicitly NEW managed
/// red-black insertion/ownership. No native libstdc++ body, ABI or tree-shape equivalence.
/// Caller serialization required. This object grants no actor/pool/authentication authority.</summary>
public sealed class Recovered_IdentityRegistry : IDisposable
{
    public abstract class Position { internal Position() { } }
    public sealed class Sentinel : Position { internal Sentinel() { } }
    public sealed class Entry : Position
    {
        internal readonly Recovered_IdentityRegistry Owner;
        internal Recovered_IdentityRegistryNode Storage=null!;
        internal Position Parent=null!;
        internal Entry? Left,Right;
        internal bool Red=true,Released;
        internal Entry(Recovered_IdentityRegistry owner){Owner=owner;}
        public Recovered_IdentityIndexPair CurrentPair { get {Owner.RequireEntry(this);return Storage.CurrentPair;} }
        public Recovered_RegistryLinks ReadManagedLinks(){Owner.RequireEntry(this);return new(Parent,Left,Right,Red);}
        /// <summary>Source-known pair bytes only; NEW managed tree links/colors do not
        /// turn the original unwritten 32-byte prefix into native byte observations.</summary>
        public byte?[] CopySourceStorageObservations(){Owner.RequireEntry(this);return Storage.CopySourceByteObservations();}
    }
    private readonly Sentinel sentinel=new();
    private readonly Recovered_IdentityNodeArena arena;
    private readonly uint[] releaseOrder;
    private Entry? root;
    private Position leftmost,rightmost;
    private ulong count;
    private bool disposed;
    private int releasedCount;
    private Recovered_RegistryOperation lastOperation;
    private Recovered_IdentityRegistry(Recovered_IdentityNodeLimits limits) : this(limits, false) { }
    private Recovered_IdentityRegistry(Recovered_IdentityNodeLimits limits, bool newTemplate8192Profile)
    {
        // All NEW owner metadata is allocated before returning a usable registry.
        arena=newTemplate8192Profile ? Recovered_IdentityNodeArena.New_ForTemplateQuery8192(limits) : new(limits);releaseOrder=new uint[limits.MaxLiveLogicalBytes/40];
        leftmost=rightmost=sentinel;
    }
    public static Recovered_IdentityRegistry Recovered_ConstructAt4d4e8a(Recovered_IdentityNodeLimits limits)=>new(limits);
    /// <summary>NEW explicitly opted-in 8192-key template index. Same actual managed
    /// tree algorithms; no source limit or native template-node equivalence claim.</summary>
    public static Recovered_IdentityRegistry New_ForTemplateQuery8192(Recovered_IdentityNodeLimits limits)
        => new(limits, true);
    private void RequireLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_IdentityRegistry));}
    private void RequireEntry(Entry entry)
    {
        RequireLive();ArgumentNullException.ThrowIfNull(entry);
        if(!ReferenceEquals(entry.Owner,this))throw new InvalidOperationException("NEW wrong registry owner");
        if(entry.Released)throw new ObjectDisposedException(nameof(Entry));
    }
    public Sentinel EndSentinel { get {RequireLive();return sentinel;} }
    public Recovered_RegistryHeader ReadCurrentHeader(){RequireLive();return new(0,root,leftmost,rightmost,count);}
    public Recovered_RegistryHeader ConstructorHeaderHistory=>new(0,null,sentinel,sentinel,0);
    public Recovered_IdentityNodeAccounting ReadAccounting()=>arena.ReadAccounting();
    public Recovered_RegistryOperation LastOperation=>lastOperation;
    public uint[] CopyNormalReleaseOrder()=>releaseOrder.AsSpan(0,releasedCount).ToArray();
    public Recovered_RegistryConstructorStore[] CopyConstructorStores()=>[
        new(0x4d6ce3,8,4,"zero"),new(0x4d6cee,16,8,"null"),
        new(0x4d6cfa,24,8,"null"),new(0x4d6d06,32,8,"null"),new(0x4d6d12,40,8,"zero"),
        new(0x4d7d84,8,4,"zero"),new(0x4d7d8f,16,8,"null"),
        new(0x4d7da3,24,8,"same sentinel at +8"),new(0x4d7db3,32,8,"same sentinel at +8")];
    /// <summary>Only [0,8) and [12,16) are source-unwritten in the bounded 48-byte
    /// header representation. Typed pointer fields are exposed by header snapshots.</summary>
    public int[] CopySourceUnwrittenHeaderOffsets()=>[0,1,2,3,4,5,6,7,12,13,14,15];

    public Position Recovered_LowerBoundAt4d65dc(uint key)
    {RequireLive();return LowerBound(key);}
    private Position LowerBound(uint key)
    {
        Position candidate=sentinel;Entry? node=root;
        while(node is not null){if(node.Storage.CurrentPair.Key<key)node=node.Right;else{candidate=node;node=node.Left;}}
        return candidate;
    }
    /// <summary>Source operator[] observable semantics: exact existing key retains its
    /// node/value; absent key receives value zero. Hint optimization is replaced by a
    /// NEW canonical managed tree insertion, not a claim to execute 0x4d6656/import.</summary>
    public Recovered_RegistryResult Recovered_GetOrInsertAt4d4c58(uint key)
    {
        RequireLive();lastOperation=new(key,Recovered_RegistryStage.Query,false,0,0,0,0);
        if(LowerBound(key) is Entry found&&found.Storage.CurrentPair.Key==key)
        {lastOperation=lastOperation with{Stage=Recovered_RegistryStage.ExistingNode};return new(found,false,null);}
        // This wrapper allocation precedes owned storage and tree publication.
        Entry entry;
        try{entry=new(this);}catch(OutOfMemoryException){return new(null,false,"NEW entry metadata allocation unavailable");}
        var created=arena.Recovered_CreateNodeAt4d8482(new(key,0));
        if(created.Node is null)return new(null,false,created.NewFailure);
        entry.Storage=created.Node;
        // From here through the value-type result, there is no required allocation,
        // callback or externally mutable node/key. Limits keep all counters bounded.
        lastOperation=lastOperation with{Stage=Recovered_RegistryStage.Allocated,AllocationSite=0x4d797a};
        NewInsertAndRebalance(entry,key);
        lastOperation=lastOperation with{Stage=Recovered_RegistryStage.ManagedRebalanced,RebalanceBoundarySite=0x4d799c};
        count++;
        lastOperation=lastOperation with{Stage=Recovered_RegistryStage.CountStored,Inserted=true,CountStoreSite=0x4d79b1};
        return new(entry,true,null);
    }
    public void Recovered_StoreMappedValueAt4caaf3(Entry entry,int index)
    {
        RequireEntry(entry);entry.Storage.Recovered_StoreMappedValueAt4caaf3(index);
        lastOperation=new(entry.Storage.CurrentPair.Key,Recovered_RegistryStage.MappedValueStored,false,0,0,0,0x4caaf3);
    }
    /// <summary>NEW convenience composition of the proved operator[] then caller
    /// mapped write. Explicit observations, not global-counter or root authorization.</summary>
    public Recovered_RegistryResult New_MapObservedIdentityToIndex(uint identity,int index)
    {
        var result=Recovered_GetOrInsertAt4d4c58(identity);
        if(result.Entry is null)return result;
        result.Entry.Storage.Recovered_StoreMappedValueAt4caaf3(index);
        lastOperation=lastOperation with{Stage=Recovered_RegistryStage.MappedValueStored,MappedStoreSite=0x4caaf3};
        return result;
    }
    private void NewInsertAndRebalance(Entry z,uint key)
    {
        Position parent=sentinel;Entry? cursor=root;
        while(cursor is not null){parent=cursor;cursor=key<cursor.Storage.CurrentPair.Key?cursor.Left:cursor.Right;}
        z.Parent=parent;
        if(parent is Sentinel){root=z;leftmost=rightmost=z;}
        else {
            var p=(Entry)parent;
            if(key<p.Storage.CurrentPair.Key){p.Left=z;if(ReferenceEquals(leftmost,p))leftmost=z;}
            else {p.Right=z;if(ReferenceEquals(rightmost,p))rightmost=z;}
        }
        while(z.Parent is Entry p&&p.Red){
            var g=(Entry)p.Parent;
            if(ReferenceEquals(p,g.Left)){
                var uncle=g.Right;
                if(uncle is not null&&uncle.Red){p.Red=false;uncle.Red=false;g.Red=true;z=g;}
                else{if(ReferenceEquals(z,p.Right)){z=p;RotateLeft(z);p=(Entry)z.Parent;g=(Entry)p.Parent;}p.Red=false;g.Red=true;RotateRight(g);}
            }else{
                var uncle=g.Left;
                if(uncle is not null&&uncle.Red){p.Red=false;uncle.Red=false;g.Red=true;z=g;}
                else{if(ReferenceEquals(z,p.Left)){z=p;RotateRight(z);p=(Entry)z.Parent;g=(Entry)p.Parent;}p.Red=false;g.Red=true;RotateLeft(g);}
            }
        }
        root!.Red=false;
    }
    private void RotateLeft(Entry x)
    {
        Entry y=x.Right!;x.Right=y.Left;if(y.Left is not null)y.Left.Parent=x;
        y.Parent=x.Parent;
        if(x.Parent is Sentinel)root=y;
        else if(ReferenceEquals(x,((Entry)x.Parent).Left))((Entry)x.Parent).Left=y;else((Entry)x.Parent).Right=y;
        y.Left=x;x.Parent=y;
    }
    private void RotateRight(Entry x)
    {
        Entry y=x.Left!;x.Left=y.Right;if(y.Right is not null)y.Right.Parent=x;
        y.Parent=x.Parent;
        if(x.Parent is Sentinel)root=y;
        else if(ReferenceEquals(x,((Entry)x.Parent).Right))((Entry)x.Parent).Right=y;else((Entry)x.Parent).Left=y;
        y.Right=x;x.Parent=y;
    }
    private void ReleaseSubtree(Entry? node)
    {
        // Original 0x4d5b7e order: right recursion, save left, release current,
        // then iterate left. The bounded NEW RB tree keeps recursion depth bounded.
        while(node is not null){
            ReleaseSubtree(node.Right);var left=node.Left;
            uint key=node.Storage.CurrentPair.Key;
            arena.Recovered_ReleaseNodeAt4d6d7e(node.Storage);node.Released=true;
            releaseOrder[releasedCount++]=key;
            node=left;
        }
    }
    /// <summary>Normal source tree destruction traversal with actual owned node
    /// release. Final arena bookkeeping/disposed guard is NEW. No erase/reuse API.</summary>
    public void Dispose(){RequireLive();ReleaseSubtree(root);arena.Dispose();disposed=true;}
}
public readonly record struct Recovered_RegistryHeader(uint SourceHeaderColor,
    Recovered_IdentityRegistry.Entry? Root,Recovered_IdentityRegistry.Position Leftmost,
    Recovered_IdentityRegistry.Position Rightmost,ulong Count);
public readonly record struct Recovered_RegistryLinks(Recovered_IdentityRegistry.Position Parent,
    Recovered_IdentityRegistry.Entry? Left,Recovered_IdentityRegistry.Entry? Right,bool NewManagedIsRed);
public readonly record struct Recovered_RegistryResult(Recovered_IdentityRegistry.Entry? Entry,bool Inserted,string? NewFailure);
public readonly record struct Recovered_RegistryConstructorStore(int Site,int Offset,int Width,string ValueKind);
public enum Recovered_RegistryStage { Query,ExistingNode,Allocated,ManagedRebalanced,CountStored,MappedValueStored }
/// <summary>Bounded latest-operation milestone summary, not an instruction trace.</summary>
public readonly record struct Recovered_RegistryOperation(uint Key,Recovered_RegistryStage Stage,bool Inserted,
    int AllocationSite,int RebalanceBoundarySite,int CountStoreSite,int MappedStoreSite);
