using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    // Typed current backing of THIS root's already constructed KIndexNode at+F0.
    // Materialization does not allocate another NPC, replace its FIFO, or move its index.
    private Recovered_KNode? sourceRegionNode;
    internal Recovered_KNode NewMaterializeSourceRegionNode(object owner)
    {
        NewAssertAuthority(owner);
        if(sourceRegionNode is{} existing)return existing;
        if(newTable5Template is null&&sourceKind5Player is null)throw new NotSupportedException("Source-created kind0/kind5 profile required.");
        if(!currentReferences.TryGetValue(0xf0,out var vptr)||vptr is not SourceVirtualMetadata{Name:"symbol:_ZTV10KIndexNode",TableAddend:0x10} ||
            !IsKnownNull(0xf8)||!IsKnownNull(0x100)||ReadKnownDword(0x108)!=(uint)CurrentIndexAt0c||ReadKnownDword(0x10c)!=0)
            throw new InvalidOperationException("Actual fresh embedded KIndexNode backing required.");
        currentReferences.EnsureCapacity(currentReferences.Count+2);
        return sourceRegionNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
    }
    internal sealed class SourceStationaryRegionCapability
    {
        private readonly Recovered_NpcFreshConstruction root;
        private readonly object authority;
        internal SourceStationaryRegionCapability(Recovered_NpcFreshConstruction root,object authority)
        {
            root.NewAssertAuthority(authority);
            if(root.stationaryInitialization is null||root.ReadKnownDword(0x15c)!=0||root.ReadKnownDword(0x140)!=0||
                root.CurrentFrameStampAt18e8!=0||root.queue.OwnedRawQueue.Count!=0||root.sourceRegionNode is not null)
                throw new InvalidOperationException("Unused actual stationary initialization required.");
            this.root=root;this.authority=authority;
        }
        internal void RequireExactRoot(Recovered_NpcFreshConstruction candidate,object owner)
        {
            if(!ReferenceEquals(root,candidate)||!ReferenceEquals(authority,owner))
                throw new InvalidOperationException("Stationary node capability belongs to another root or authority.");
            root.NewAssertAuthority(authority);
        }
    }
    // Only the pending stationary registration capability reaches this overload.
    // Existing Table5/player entry and its profile guard remain unchanged.
    internal Recovered_KNode NewMaterializeStationaryRegionNode(object owner,
        SourceStationaryRegionCapability proof)
    {
        NewAssertAuthority(owner);
        proof.RequireExactRoot(this,owner);
        if(stationaryInitialization is null || ReadKnownDword(0x15c)!=0 || ReadKnownDword(0x140)!=0 ||
            CurrentFrameStampAt18e8!=0 || queue.OwnedRawQueue.Count!=0 || sourceRegionNode is not null)
            throw new InvalidOperationException("Fresh initialized stationary root required.");
        if(!currentReferences.TryGetValue(0xf0,out var vptr)||vptr is not SourceVirtualMetadata{Name:"symbol:_ZTV10KIndexNode",TableAddend:0x10} ||
            !IsKnownNull(0xf8)||!IsKnownNull(0x100)||ReadKnownDword(0x108)!=(uint)CurrentIndexAt0c||ReadKnownDword(0x10c)!=0)
            throw new InvalidOperationException("Actual fresh embedded stationary node required.");
        currentReferences.EnsureCapacity(currentReferences.Count+2);
        return sourceRegionNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
    }
    internal void NewSyncSourceRegionNodeLinks(object owner)
    {
        NewAssertAuthority(owner);var node=sourceRegionNode??throw new InvalidOperationException("Embedded node not materialized.");
        void Pointer(int offset,Recovered_KNode? value)
        {
            if(value is null)currentReferences.Remove(offset);else currentReferences[offset]=value;
            for(int i=0;i<8;i++)WriteCurrent(offset+i,value is null?new(offset+i,true,0,null,null):new(offset+i,true,null,"source.region.node",0));
        }
        Pointer(0xf8,node.LinkAt08);Pointer(0x100,node.LinkAt10);
    }
    internal bool NewSourceRegionNodeMatches(object owner,Recovered_KNode node)
    {
        NewAssertAuthority(owner);
        bool Pointer(int offset,object? value)=>value is null?IsKnownNull(offset):currentReferences.TryGetValue(offset,out var actual)&&ReferenceEquals(actual,value);
        return ReferenceEquals(sourceRegionNode,node)&&Pointer(0xf8,node.LinkAt08)&&Pointer(0x100,node.LinkAt10)&&
            ReadKnownDword(0x108)==unchecked((uint)CurrentIndexAt0c);
    }
    internal void NewChangeSourceRegionNodeCount(object owner,bool add)
    {
        NewAssertAuthority(owner);var node=sourceRegionNode??throw new InvalidOperationException("Embedded node not materialized.");
        uint before=ReadKnownDword(0x10c);
        if(add?(before!=0||node.ManagedOwner is null):(before!=1||node.ManagedOwner is not null))
            throw new InvalidOperationException("Finite original node membership count requires exact 0->1 or1->0.");
        //6d8590 /6d85ac, at KIndexNode+1c = NPC+10c.
        NewFiniteScalar(owner,0x10c,4,add?1u:0u);
    }
    internal void NewInitializeUnpublishedTable5SearchD6(NewSourceTable5TemplateCapability template)
    {
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(!ReferenceEquals(newTable5Template,template)||!NewSourceTable5TemplateCapability.IsCanonical(template)||
                ReadKnownDword(0x15c)!=0||CurrentFrameStampAt18e8!=0||queue.OwnedRawQueue.Count!=0||
                ReadCurrent(0xd6).Value!=0||ReadCurrent(0xd7).Value!=0)
                throw new InvalidOperationException("Fresh applied source table5 search domain required.");
            //5f78a6 col40(default0)->template+5c;5ad5f0 truncates it into NPC+D6.
            ushort bits=unchecked((ushort)template.OriginalSearchD6);
            for(int i=0;i<2;i++)WriteCurrent(0xd6+i,new(0xd6+i,true,unchecked((byte)(bits>>(8*i))),null,null));
        }
    }
}
