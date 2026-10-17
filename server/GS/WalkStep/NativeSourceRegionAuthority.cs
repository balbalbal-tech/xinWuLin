using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.ActiveEnemySearch;
namespace Jianxia2.Server.GS.WalkStep;

internal sealed record NativeSearchFacts(Recovered_NpcFreshConstruction Root,int Index,uint Uid,int? Kind,bool? CampIsNull,
    int? World,int? Region,SearchObserved<SearchPoint> Point,SearchObserved<uint> Flags1448,
    SearchObserved<bool> AiNull,SearchObserved<int> Action,SearchObserved<int> AttributeC2,
    SearchObserved<int> Vision,SearchObserved<uint> Flags138,SearchObserved<short> D6,SearchObserved<int> AttributeC0,
    SourceLocation? Location,bool Activation1924IsKnownZero);

public sealed partial class FiniteWalkAuthority
{
    private NewMobileRuntimeRegistry.NativeTable5PairWorld? nativeTable5Pair;
    internal object NewSourceRegionGate=>state.Gate;
    internal void NewBindNativeTable5Pair(NewMobileRuntimeRegistry.NativeTable5PairWorld pair)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(nativeTable5Pair is not null||metric is not null||heldRoot!.NewReadAppliedTable5Capability() is null)
                throw new InvalidOperationException("Unused held source table5 required.");
            nativeTable5Pair=pair;
        }
    }
    internal Recovered_KNode NewSourceNode()
    {RequireLiveHeldBinding();return heldRoot!.NewMaterializeSourceRegionNode(owner);}
    internal void NewSyncSourceNode()=>heldRoot!.NewSyncSourceRegionNodeLinks(owner);
    internal void NewChangeSourceNodeCount(bool add)=>heldRoot!.NewChangeSourceRegionNodeCount(owner,add);
    internal bool NewSourceNodeMatches(Recovered_KNode node)=>heldRoot!.NewSourceRegionNodeMatches(owner,node);
    internal NativeSearchFacts NewReadNativeSearchFacts(int originX,int originY)
    {
        RequireLiveHeldBinding();var r=heldRoot!;
        SearchObserved<uint> U(int at)=>r.NewTryReadScalar(owner,at,4,out var v)?SearchObserved<uint>.Of((uint)v):default;
        SearchObserved<int> I(int at){var u=U(at);return u.IsKnown?SearchObserved<int>.Of(unchecked((int)u.Value)):default;}
        var k=r.NewReadNativeKindAndCamp(owner);var l=state.Data.Location;
        SearchObserved<SearchPoint> point=default;
        //5ffc8a->6d99d0: actual world region origin+cell*32+(fixed offset>>10).
        // The bounded single-region producer verifies this against held Location.Base.
        if(l.IsKnown&&l.Value.Map==100&&l.Value.Region==0&&l.Value.CellX is>=0 and<16&&l.Value.CellY is>=0 and<32&&
            l.Value.OffsetX is>=0 and<32768&&l.Value.OffsetY is>=0 and<32768&&
            l.Value.BaseX==originX+l.Value.CellX*32&&l.Value.BaseY==originY+l.Value.CellY*32)
            point=SearchObserved<SearchPoint>.Of(new(l.Value.BaseX+(l.Value.OffsetX>>10),l.Value.BaseY+(l.Value.OffsetY>>10)));
        bool? ai=r.NewPointerIsNull(owner,0xfa0);
        return new(r,r.CurrentIndexAt0c,r.CurrentIdentityAt08,k.Kind,k.CampIsNull,
            l.IsKnown?l.Value.Map:null,l.IsKnown?l.Value.Region:null,point,U(0x1448),ai is{} a?SearchObserved<bool>.Of(a):default,
            I(0x140),I(0x1c0+4*0xc2),I(0xf10),U(0x138),
            r.NewTryReadScalar(owner,0xd6,2,out var d6)?SearchObserved<short>.Of(unchecked((short)d6)):default,I(0x1c0+4*0xc0),
            l.IsKnown?l.Value:null,r.NewTryReadScalar(owner,0x1924,1,out var activation)&&activation==0);
    }
}
public sealed partial class NewOrdinaryNpcRuntime
{
    internal static NewOrdinaryNpcRuntime NewCreateNativePair(NewSourceTable5TemplateCapability template,
        Jianxia2.Server.GS.ActiveAiOwnership.Recovered_Table5RegistryOwner ai,uint uid,
        NewMobileRuntimeRegistry.NativeTable5PairWorld pair,NewMobileRuntimeRegistry registry,int x,int y)
        =>new(uid,template.HpRecoveryFlag14D0,pair,x,y,0,100,100,registry,null,null,null,null,false,template,ai,true);
    internal (Recovered_NpcFreshConstruction Root,FiniteWalkAuthority Authority) NewOwnedNativePair(NewMobileRuntimeRegistry.NativeTable5PairWorld pair)
    {
        RequireLive();
        if(!Monitor.IsEntered(gate)||!ReferenceEquals(regionOwner,pair)||poolMembership is null||root.NewReadAppliedTable5Capability() is null)
            throw new InvalidOperationException("Exact private same-pool source pair required.");
        return(root,authority);
    }
}
