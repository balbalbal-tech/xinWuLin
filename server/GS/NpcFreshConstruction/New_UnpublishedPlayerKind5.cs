namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    private object? sourceKind5Player;
    // Internal source-stage bridge only after the owning WalkStep Player actually
    // wrote its UID/+178/+180. Caller observations cannot install a held/live root.
    internal void NewApplyUnpublishedPlayerKind5(object player,int playerIndex,uint playerUid,int pairedIndex,ulong pairedAddress,ulong expectedAddress)
    {
        ArgumentNullException.ThrowIfNull(player);
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(sourceKind5Player is not null || !mobileInitialized || CurrentKindAt15c!=1 || ReadKnownDword(0x138)!=0x200 ||
                playerIndex<=0 || ReadKnownDword(0x13c)!=(uint)playerIndex || CurrentIdentityAt08==0 || playerUid!=CurrentIdentityAt08 ||
                pairedIndex!=CurrentIndexAt0c || pairedAddress==0 || pairedAddress!=expectedAddress ||
                CurrentFrameStampAt18e8!=0 || queue.OwnedRawQueue.Count!=0 || !ReferenceEquals(CurrentOwnerAt118,this) ||
                !currentReferences.TryGetValue(0xc50,out var attributeOwner) || !ReferenceEquals(attributeOwner,this))
                throw new InvalidOperationException("Exact unpublished paired Player/NPC creation stage required.");
            //4cb491: original AddPlayer writes native NPC.kind5, independently of mobile GUID types.
            for(int i=0;i<4;i++)WriteCurrent(0x15c+i,new(0x15c+i,true,i==0?(byte)5:(byte)0,null,null));
            sourceKind5Player=player;
        }
    }
    internal bool NewHasSourceKind5Player(object player)
    {lock(NewSerialGate){RequireLive();return ReferenceEquals(sourceKind5Player,player);}}
    internal (int? Kind,bool? CampIsNull) NewReadNativeKindAndCamp(object owner)
    {
        NewAssertAuthority(owner);
        int? kind=NewTryReadScalar(owner,0x15c,4,out var value)?unchecked((int)value):null;
        return(kind,NewPointerIsNull(owner,0xd8));
    }
}
