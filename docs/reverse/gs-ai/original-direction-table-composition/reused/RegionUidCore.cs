using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.RegionUid;

// Full local UID resolution and list traversal over REQUIRED real backing only.
// Not candidate/nearest search, a Unity lookup, world validity repair or live adapter.
public sealed class RegionUidCore
{
    readonly IUidRoots roots;
    public RegionUidCore(IUidRoots roots)=>this.roots=roots??throw new ArgumentNullException(nameof(roots));
    // 64140A..6415EE; unused original receiver forwarded only to the helper, whose
    // receiver is also unused. No receiver object/state is fabricated here.
    public int RegionUid64140A(int subworld,int region,uint uid)
    {
        if(subworld<0||region<0)return 0;
        IUidWorldImage world=roots.ReadWorldTable641436().AtByteOffset((long)subworld*0xc70);
        long ownOffset=(long)region*0x1f88;
        int result=FindUid6418F8(world.ReadRegions18().AtByteOffset(ownOffset).ListAddressAt(8),uid,1);
        if(result<=0)result=FindUid6418F8(world.ReadRegions18().AtByteOffset(ownOffset).ListAddressAt(0x38),uid,1);
        if(result>0)return result;
        for(int i=0;i<8;i++)
        {
            int offset=0x128+i*4;
            if(world.ReadRegions18().AtByteOffset(ownOffset).ReadI32(offset)<0)continue;
            IUidNodeImage first=NeighborList(world,ownOffset,offset,8);
            result=FindUid6418F8(first,uid,1);if(result>0)break;
            IUidNodeImage second=NeighborList(world,ownOffset,offset,0x38);
            result=FindUid6418F8(second,uid,1);if(result>0)break;
        }
        return result; // preserve last nonpositive result, not forced0
    }
    // Source-region helper, NOT an extra native callee. Capture destination-base
    // BEFORE the fresh index-base/read, independently for08 and38 lists.
    static IUidNodeImage NeighborList(IUidWorldImage world,long ownOffset,int slotOffset,int listOffset)
    {
        IUidRegionTable destinationBase=world.ReadRegions18();
        IUidRegionTable indexBase=world.ReadRegions18();
        int neighbor=indexBase.AtByteOffset(ownOffset).ReadI32(slotOffset);
        return destinationBase.AtByteOffset((long)neighbor*0x1f88).ListAddressAt(listOffset);
    }
    // 6418F8..6419FB. Finite observed traversal/valid-access domain; no cycle guard,
    // timeout, missing-actor skip, max iterations or container policy invented.
    public int FindUid6418F8(IUidNodeImage list,uint uid,int actorPoolMode)
    {
        IUidNodeImage? node=First4F23A8(list); // before mode branch, even mode0
        while(node!=null)
        {
            int index=node.ReadI32(0x18);
            IPredicatePoolImage? pool=actorPoolMode!=0?roots.ReadActorPool641938():roots.ReadRelatedPool64199C();
            // Original4D4F3C in mode0 is byte-identical to4BB42E (prior pin).
            IPredicateActorImage? actor=RecursivePredicateCore.PoolLookup4BB42E(pool,index);
            uint actual=unchecked((uint)RecursivePredicateCore.Dword08_4B9ECA(actor!));
            if(actual==uid)return node.ReadI32(0x18); // FRESH node index, not cached lookup index
            node=Next4F230C(node);
        }
        return 0;
    }
    // 4F23A8..4F23C2: exact forwarding of the same header receiver.
    public static IUidNodeImage? First4F23A8(IUidNodeImage list)=>Next4F230C(list);
    // 4F230C..4F2343. Three different receiver+08 observations; second result
    // dereferenced without an added null check; final result can differ or be null.
    public static IUidNodeImage? Next4F230C(IUidNodeImage node)
    {
        if(node.ReadNext08()==null)return null;
        IUidNodeImage? second=node.ReadNext08();
        if(second!.ReadNext08()==null)return null;
        return node.ReadNext08();
    }
}
