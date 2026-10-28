namespace GsAiStaticRecovery.Search;

// Four instruction-backed functions, independent of the frozen ActiveAttack2Core.
// No navigation, native execution, guessed relation or production adapter.
public sealed class ActiveSearchCore
{
    private readonly IActiveSearchNative n;
    public ActiveSearchCore(IActiveSearchNative native)
        =>n=native??throw new ArgumentNullException(nameof(native));

    // 641c32..641c74: original ordinary proactive-search parameters.
    public ISearchActorImage? Search641C32(ISearchActorImage actor,int vision)
        =>SearchRegions641AB4(actor,vision,8,0,0);

    // 641ab4..641c31: cached world, own list first, then eight source-order slots.
    // Fresh region-base, source-region and neighbor reads are NOT collapsed.
    public ISearchActorImage? SearchRegions641AB4(ISearchActorImage actor,int vision,
        int relationMask,uint excludedUid,int allowWithoutGate)
    {
        ISearchWorldTable worlds=n.ReadWorldTable641AD3();
        ISearchWorldImage world=worlds.AtStrideC70(actor.ReadI32(0x74));
        ISearchRegionTable ownRegions=world.ReadRegions18();
        ISearchListImage ownList=ownRegions.AtStride1F88(actor.ReadI32(0x7c)).ListAddressAt08();
        ListSearchResult best=SearchOneList6422FE(actor,vision,relationMask,ownList,excludedUid,allowWithoutGate);
        for(int i=0;i<8;i++)
        {
            ISearchRegionTable guardRegions=world.ReadRegions18();
            int firstNeighbor=guardRegions.AtStride1F88(actor.ReadI32(0x7c)).ReadI32(0x128+4*i);
            if(firstNeighbor<0)continue;
            ISearchRegionTable destinationRegions=world.ReadRegions18(); //641b88
            ISearchRegionTable indexRegions=world.ReadRegions18();       //641b90
            int secondNeighbor=indexRegions.AtStride1F88(actor.ReadI32(0x7c)).ReadI32(0x128+4*i);
            // No second sign check, deduplication or neighbor sorting in original.
            ISearchListImage list=destinationRegions.AtStride1F88(secondNeighbor).ListAddressAt08();
            ListSearchResult candidate=SearchOneList6422FE(actor,vision,relationMask,list,excludedUid,allowWithoutGate);
            if(candidate.Distance<best.Distance)best=candidate;
        }
        return best.Actor;
    }

    // 6422fe..64255e. Value result projects the ordinary caller's private,
    // nonaliased distance out-slot; arbitrary native pointer aliasing is excluded.
    public ListSearchResult SearchOneList6422FE(ISearchActorImage actor,int vision,
        int relationMask,ISearchListImage list,uint excludedUid,int allowWithoutGate)
    {
        int bestDistance=65535;ISearchActorImage? best=null;
        SearchPoint32 self=n.Position5FFC8A(actor); // even an empty list reads this
        ISearchNodeImage? node=n.First4F23A8(list);
        while(node!=null)
        {
            ISearchActorImage? candidate=n.PoolLookup4BB42E(node.ReadI32(0x18));
            if(candidate!=null && n.Uid4B9ECA(candidate)!=excludedUid)
            {
                int relation;
                if(actor.ReadI32(0x15c)==13)
                {
                    int targetIndex=n.Index4D48BC(candidate);
                    int actorIndex=n.Index4D48BC(actor);
                    relation=n.Relation4C8F0A(actorIndex,targetIndex,0);
                }
                else relation=n.Relation4C8DC8(actor,candidate);
                if((relation&relationMask)!=0 &&
                    (allowWithoutGate!=0 || n.CandidateGate5D0B00(candidate)!=0) &&
                    n.ActionEquals4D4906(candidate,5)==0 &&
                    n.ActionEquals4D4906(candidate,6)==0 &&
                    (n.Attribute4D483A(candidate,0xc2)&1)==0)
                {
                    SearchPoint32 other=n.Position5FFC8A(candidate);
                    int distance=unchecked(AbsWrap(unchecked(self.X-other.X))+
                                           AbsWrap(unchecked(self.Y-other.Y)));
                    if(distance<vision && distance<bestDistance)
                    {bestDistance=distance;best=candidate;}
                }
            }
            // Fetch next AFTER all candidate callbacks, including rejection paths.
            node=n.Next4F230C(node);
        }
        return new(best,bestDistance);
    }
    private static int AbsWrap(int value)=>unchecked((value^(value>>31))-(value>>31));

    // e0a656..e0a6d9 outer wrapper, deliberately separate from Search641C32.
    // The frozen ActiveAttack2Core already performs this layer. A future bridge
    // must expose raw Search641C32, not prefilter then run this layer twice.
    public int ProactiveIndexE0A656(ISearchActorImage actor)
    {
        ISearchActorImage? winner=Search641C32(actor,actor.ReadI32(0xf10));
        return winner!=null && n.Flags1448And4D48E2(winner,0x80000)==0
            ?n.Index4D48BC(winner):0;
    }
}
