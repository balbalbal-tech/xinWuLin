using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionTopology;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NativeTable5PairInspection(object SourceLifetime,object PlayerLifetime,object SourceNodeLifetime,object PlayerNodeLifetime,
    uint SourceUid,uint PlayerUid,int SourceIndex,int PlayerIndex,int SourceNodeIndex,int PlayerNodeIndex,
    int ChainCount,uint SourceMembershipCount,uint PlayerMembershipCount,bool SamePool,bool SameFifo,bool CurrentLinksMatch,
    int SourceKind,int PlayerKind,short SourceD6,uint TargetEFC,uint TargetF00,uint AcquireFrameF20,uint FlagF24,uint AiStamp,
    uint CurrentViewEFC,uint HeldViewEFC,SearchResult? LastSearch,PostfilterResult? LastPostfilter,int[] NeighborIndexes);
public sealed record NativePairReleaseInspection(bool UnlinkedBeforePoolRelease,bool BothNodesDetached,int RemainingChainNodes,bool PoolEmpty,bool Released);

public sealed partial class NewMobileRuntimeRegistry
{
    /// <summary>NEW unpublished one-region native experiment. The supplied positions and
    /// identities are bounded construction inputs, not original scene spawn data. The
    /// private canonical Player/NPC pool, roots, node storage and source list are real.</summary>
    public static NativeTable5PairWorld NewCreateNativeTable5Pair(MetricNavigation navigation,
        NewMobileAdmissionInput playerInput,NewSourceTable5TemplateCapability template,uint npcUid,int npcNativeX,int npcNativeY)
        =>new(navigation,playerInput,template,npcUid,npcNativeX,npcNativeY);

    /// <summary>NEW explicit unpublished profile. Only the hash-pinned original
    /// MoveRule configuration is accepted; the earlier factory remains unchanged.</summary>
    public static NativeTable5PairWorld NewCreateNativeTable5PairWithOriginalSettings(MetricNavigation navigation,
        NewMobileAdmissionInput playerInput,NewSourceTable5TemplateCapability template,uint npcUid,int npcNativeX,int npcNativeY,
        NewOriginalNpcAiSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new(navigation,playerInput,template,npcUid,npcNativeX,npcNativeY,settings);
    }

    public sealed partial class NativeTable5PairWorld : IDisposable
    {
        private readonly NewOriginalNpcAiSettings? originalSettings;
        private readonly SharedPlayerPool pool;
        private readonly NewMobileRuntimeRegistry registry;
        private readonly Recovered_Table5RegistryOwner ai=Recovered_Table5RegistryOwner.NewConstructSlot3Projection();
        private readonly Recovered_DualSentinelList chain=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(2);
        private readonly object region=new();
        private readonly object sourceNodeIdentity=new(),playerNodeIdentity=new();
        private readonly Recovered_RectangularRegionTopology topology;
        private readonly int originX,originY;
        private readonly NewMobileRuntimeHandle playerHandle;
        private readonly NewOrdinaryNpcRuntime source;
        private readonly FiniteWalkAuthority sourceAuthority,playerAuthority;
        private readonly Recovered_NpcFreshConstruction sourceRoot,playerRoot;
        private readonly Recovered_KNode sourceNode,playerNode;
        private readonly object sourceFifo,playerFifo;
        private bool disposed;
        private SearchResult? lastSearch;
        private PostfilterResult? lastPostfilter;
        private NativePairReleaseInspection release=new(false,false,0,false,false);
        internal NativeTable5PairWorld(MetricNavigation nav,NewMobileAdmissionInput input,NewSourceTable5TemplateCapability template,uint uid,int x,int y,NewOriginalNpcAiSettings? settings=null)
        {
            ArgumentNullException.ThrowIfNull(nav);ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(template);
            if(!NewSourceTable5TemplateCapability.IsCanonical(template)||uid==0||input.Hp!=100||input.MaxHp!=100||
                input.XQ16%65536!=0||input.YQ16%65536!=0||input.XQ16<512L*65536||input.YQ16<1024L*65536||
                input.XQ16>100000L*65536||input.YQ16>100000L*65536||x<512||y<1024||x>100000||y>100000)
                throw new ArgumentException("Finite one-region native source pair requires original template, integer positions and HP100.");
            if(settings is not null&&!NewOriginalNpcAiSettings.IsCanonical(settings))throw new ArgumentException("Canonical original NPC settings required.");
            originalSettings=settings;
            int px=checked((int)(input.XQ16/65536)),py=checked((int)(input.YQ16/65536));
            originX=px/512*512;originY=py/1024*1024;
            if(x/512*512!=originX||y/1024*1024!=originY)throw new NotSupportedException("Cross-region source pair construction is unsupported.");
            topology=new(this,new Recovered_RegionRect(originX/512,originY/1024,originX/512,originY/1024),new[]{region});
            pool=new(1,1);registry=pool.CreateRegistry(nav,1);
            NewOrdinaryNpcRuntime? madeSource=null;
            try
            {
                lock(registry.gate)
                {
                    playerHandle=registry.PrepareCore(input,null,null,new(100,100,100,100,100,100),0,sourceKind5:true,sourceNativePair:true);
                    var e=registry.Resolve(playerHandle,false);playerRoot=e.Root;playerAuthority=e.Authority;playerFifo=e.FifoIdentityToken;
                    if(uid==playerRoot.CurrentIdentityAt08)throw new InvalidOperationException("NEW bounded pair requires distinct actual source UIDs.");
                    source=madeSource=NewOrdinaryNpcRuntime.NewCreateNativePair(template,ai,uid,this,registry,x,y);
                    (sourceRoot,sourceAuthority)=source.NewOwnedNativePair(this);sourceFifo=source.Inspect().FifoLifetime;
                    lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                    {
                        sourceNode=sourceAuthority.NewSourceNode();playerNode=playerAuthority.NewSourceNode();
                        var s=sourceAuthority.NewReadNativeSearchFacts(originX,originY);var p=playerAuthority.NewReadNativeSearchFacts(originX,originY);
                        if(s.Kind!=0||p.Kind!=5||!s.Point.IsKnown||!p.Point.IsKnown||!s.Activation1924IsKnownZero||!p.Activation1924IsKnownZero)
                            throw new NotSupportedException("Exact source kinds/native locations and no-activation source branch required.");
                        //6ceffc: original pool lookup; normal (kind!=4) list at region+8.
                        Append(sourceRoot,sourceNode,sourceAuthority);Append(playerRoot,playerNode,playerAuthority);
                        sourceAuthority.NewBindNativeTable5Pair(this);
                    }
                }
            }
            catch
            {
                // Failed constructor remains unpublished; unlink before owners disappear.
                lock(registry.gate)
                {
                    if(sourceAuthority is not null&&playerAuthority is not null)
                        lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                        {if(playerNode?.ManagedOwner is not null)Remove(playerRoot??throw new InvalidOperationException("Attached Player node without root."),playerNode,playerAuthority);if(sourceNode?.ManagedOwner is not null)Remove(sourceRoot??throw new InvalidOperationException("Attached NPC node without root."),sourceNode,sourceAuthority);}
                    madeSource?.Dispose();registry.Dispose();pool.Dispose();ai.ReleaseSlot3At5546B6();
                }
                throw;
            }
        }
        private void Live(bool requirePlayer=true)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(!Monitor.IsEntered(registry.gate))throw new InvalidOperationException("Native pair owner gate required.");
            if(playerRetired)
            {
                if(requirePlayer)throw new InvalidOperationException("The unpublished source Player has retired.");
                if(registry.playerPoolState!.AvatarNpcs.Resolve(retiredPlayerIndex) is not null||playerNode.ManagedOwner is not null||chain.ManagedCount!=1||
                    !ReferenceEquals(source.NewOwnedNativePair(this).Root,sourceRoot))throw new InvalidOperationException("Retired source Player or remaining NPC membership changed.");
                ExactPool(sourceRoot);return;
            }
            var e=registry.Resolve(playerHandle,false);
            if(e.Published||!e.SourceKind5||!ReferenceEquals(e.Root,playerRoot)||!e.Root.NewHasSourceKind5Player(e.Player)||
                e.Player.Read(8,4)!=playerRoot.CurrentIdentityAt08||e.Player.Read(0x178,4)!=(uint)playerRoot.CurrentIndexAt0c||e.Player.Read(0x180,8)!=e.Topology||
                !ReferenceEquals(source.NewOwnedNativePair(this).Root,sourceRoot))throw new InvalidOperationException("Source pair owner changed.");
            ExactPool(sourceRoot);ExactPool(playerRoot);
        }
        private void ExactPool(Recovered_NpcFreshConstruction root)
        {
            if(!ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(root.CurrentIndexAt0c),root)||
                registry.playerPoolState.AvatarNpcs.Resolve(0) is not null)throw new InvalidOperationException("Original list-node index must resolve the same actual owned NPC pool root.");
        }
        private void SyncLinks(){sourceAuthority.NewSyncSourceNode();if(!playerRetired)playerAuthority.NewSyncSourceNode();}
        private void Append(Recovered_NpcFreshConstruction root,Recovered_KNode node,FiniteWalkAuthority authority)
        {
            ExactPool(root);
            if(root.ReadKnownDword(0x10c)!=0||root.ReadKnownDword(0x108)!=(uint)root.CurrentIndexAt0c||node.ManagedOwner is not null)
                throw new InvalidOperationException("Detached original F0 node required.");
            chain.Recovered_AppendAt4d4810(node);authority.NewChangeSourceNodeCount(true);SyncLinks();
        }
        private void Remove(Recovered_NpcFreshConstruction root,Recovered_KNode node,FiniteWalkAuthority authority)
        {
            ExactPool(root);
            if(!ReferenceEquals(node.ManagedOwner,chain)||root.ReadKnownDword(0x10c)!=1||!authority.NewSourceNodeMatches(node))
                throw new InvalidOperationException("Exact original F0 membership required before release.");
            node.Recovered_UnlinkAt4f2344();authority.NewChangeSourceNodeCount(false);SyncLinks();
        }
        public FiniteHeartbeatResult Continue(AcceptedCoreFrame frame)
        {lock(registry.gate){Live(false);if(newOriginal701ConsumerFaulted)throw new InvalidOperationException("Original701 consumer prefix failed; pair is release-only.");if(newOriginal701CommonFaulted)throw new InvalidOperationException("Original common completion failed; pair is release-only.");if(newOriginal701CommandFaulted)throw new InvalidOperationException("Original command production failed; pair is release-only.");if(newOriginalSkillInstallFaulted)throw new InvalidOperationException("Original skill installation failed; pair is release-only.");return source.Continue(frame)??throw new InvalidOperationException("Missing actual source heartbeat.");}}
        internal AiCommonPrefixResult ContinueProactive(FiniteWalkAuthority caller,AiResolvedMember member,AiCommonPrefixGlobals globals,Action<IReadOnlyList<AiCommonFieldWrite>> apply)
        {
            Live(false);
            AiCommonPrefixResult Stop(uint pc,string why)=>new(false,pc,why,Array.Empty<AiCommonFieldWrite>(),member);
            if(playerRetired)return Stop(0xe09991,"Proactive search after Player retirement is outside this bounded pair producer.");
            if(!ReferenceEquals(caller,sourceAuthority)||member.ObjectOffset!=0x50||member.EncodedToken!=0x79||member.ThisAdjustment!=0||member.EntryPc!=0xe0a656)
                return Stop(0xe09991,"Exact actual registry member50 dispatch required.");
            lock(playerAuthority.NewSourceRegionGate)
            {
                var s=sourceAuthority.NewReadNativeSearchFacts(originX,originY);var p=playerAuthority.NewReadNativeSearchFacts(originX,originY);
                if(s.World!=100||p.World!=100||s.Region!=0||p.Region!=0||s.Kind!=0||p.Kind!=5||!s.Point.IsKnown||!p.Point.IsKnown)
                    return Stop(0x641ab4,"Unsupported region/world/coordinate or kind domain.");
                if(s.CampIsNull!=true||p.CampIsNull!=true)return Stop(0x4c8e7e,"This native pair requires actual known-null camps; no invented relation.");
                var candidates=new List<SearchCandidate>(2);
                // Source First/Next traversal; no Host list or sidecar enumeration is used.
                var node=chain.Recovered_FirstAt4f23a8();int visited=0;
                while(node is not null)
                {
                    if(++visited>2)return Stop(0x642364,"Finite original NPC list budget exceeded.");
                    var root=ReferenceEquals(node,sourceNode)?sourceRoot:ReferenceEquals(node,playerNode)?playerRoot:null;
                    if(root is null)return Stop(0x64238c,"Unknown embedded list node.");
                    var auth=ReferenceEquals(root,sourceRoot)?sourceAuthority:playerAuthority;
                    if(!ReferenceEquals(node.ManagedOwner,chain)||!auth.NewSourceNodeMatches(node)||root.ReadKnownDword(0x10c)!=1)
                        return Stop(0x642364,"Original node ownership or current pointer backing changed.");
                    int index=unchecked((int)root.ReadKnownDword(0x108)); // node+18, not an imported index
                    var resolved=registry.playerPoolState!.AvatarNpcs.Resolve(index);
                    if(!ReferenceEquals(resolved,root))return Stop(0x64238c,"List-node index did not resolve its exact source pool root.");
                    var f=ReferenceEquals(root,sourceRoot)?s:p;
                    int relation;
                    if(ReferenceEquals(root,sourceRoot))relation=1; // exact original null-camp cell[0,0]
                    else
                    {
                        var rel=Recovered_NullCampTable5ToPlayer.Read(new(s.Kind,s.CampIsNull),new(p.Kind,p.CampIsNull));
                        if(!rel.Supported)return Stop(rel.BoundaryPc,rel.Detail);relation=rel.Relation;
                    }
                    candidates.Add(new(){PoolPointerIsNull=SearchObserved<bool>.Of(false),Uid08=SearchObserved<uint>.Of(f.Uid),Index0C=SearchObserved<int>.Of(f.Index),
                        Relation4C8DC8=SearchObserved<int>.Of(relation),Flags1448=f.Flags1448,AiPointerFA0IsNull=f.AiNull,Action140=f.Action,AttributeC2=f.AttributeC2,Coordinates5FFC8A=f.Point});
                    node=node.Recovered_NextAt4f230c();
                }
                if(visited!=2||chain.ManagedCount!=2)return Stop(0x642364,"Expected both actual owned memberships; no partial list success.");
                var neighbors=Enumerable.Range(0,8).Select(i=>new SearchRegionObservation(SearchObserved<int>.Of(topology.ReadNeighborIndexAt128(region,i)),default,null)).ToArray();
                lastSearch=Recovered_ActiveEnemySearch.Evaluate(new(SearchObserved<short>.Of(5),SearchObserved<int>.Of(s.Kind.Value),s.Vision,SearchObserved<int>.Of(0),s.Point,
                    new(SearchObserved<int>.Of(0),SearchObserved<bool>.Of(true),candidates),neighbors));
                if(lastSearch.Disposition==SearchDisposition.Unsupported)return Stop(lastSearch.BoundaryPc,lastSearch.Detail);
                if(lastSearch.Disposition==SearchDisposition.NoEnemy)return Stop(0xe09b30,"Search returned0; original idle member e0aa56 remains unsupported.");
                var target=registry.playerPoolState!.AvatarNpcs.Resolve(lastSearch.ReturnedIndex); //e099c6 exact relookup
                if(!ReferenceEquals(target,playerRoot))return Stop(0xe099c6,"Finite selected target is not the same source-created player.");
                var sl=s.Location!.Value;var pl=p.Location!.Value;
                //4ca0a4 same-region branch. Keep wrapped int32 and float32 rounding before sqrt.
                int distance;
                unchecked
                {
                    int dx=((sl.CellX-pl.CellX)<<5)+((sl.OffsetX-pl.OffsetX)>>10);
                    int dy=((sl.CellY-pl.CellY)<<5)+((sl.OffsetY-pl.OffsetY)>>10);
                    int sum=dx*dx+dy*dy;
                    if(sum<0)return Stop(0x4ca1cf,"Overflow/NaN conversion is outside finite coordinate domain.");
                    distance=(int)Math.Sqrt((float)sum);
                }
                lastPostfilter=Recovered_Table5Strategy.EvaluateAcquisitionPostfilter(new(SearchObserved<bool>.Of(false),SearchObserved<int>.Of(distance),s.Vision,s.Flags138,s.D6,p.AttributeC0,p.D6));
                if(lastPostfilter.Disposition==PostfilterDisposition.Unsupported)return Stop(lastPostfilter.BoundaryPc,lastPostfilter.Detail);
                if(lastPostfilter.Disposition==PostfilterDisposition.Rejected)return new(true,0xe09b32,"Original acquisition postfilter rejected and common loop returns1.",Array.Empty<AiCommonFieldWrite>(),member);
                if(!globals.FrameAtGlobal1C.IsKnown)return Stop(0xe09a78,"Unknown accepted source frame.");
                var writes=Array.AsReadOnly(new[]{new AiCommonFieldWrite(0xe09a7f,0xf20,globals.FrameAtGlobal1C.Value),new AiCommonFieldWrite(0xe09a95,0xefc,p.Uid),
                    new AiCommonFieldWrite(0xe09aa2,0xf00,checked((uint)p.Index)),new AiCommonFieldWrite(0xe09aac,0xf24,0)});
                apply(writes);
                return new(true,0xe09b32,"Actual source list/pool search and four acquisition writes completed; returns1. Next existing-target member remains unsupported.",writes,member);
            }
        }
        public NativeTable5PairInspection Inspect()
        {
            lock(registry.gate)
            {
                Live();lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                {
                    var e=registry.Resolve(playerHandle,false);var s=sourceAuthority.NewReadNativeSearchFacts(originX,originY);var owned=source.Inspect();
                    uint target=sourceRoot.ReadKnownDword(0xefc);
                    return new(sourceRoot,playerRoot,sourceNodeIdentity,playerNodeIdentity,sourceRoot.CurrentIdentityAt08,playerRoot.CurrentIdentityAt08,sourceRoot.CurrentIndexAt0c,playerRoot.CurrentIndexAt0c,
                        checked((int)sourceRoot.ReadKnownDword(0x108)),checked((int)playerRoot.ReadKnownDword(0x108)),chain.ManagedCount,sourceRoot.ReadKnownDword(0x10c),playerRoot.ReadKnownDword(0x10c),
                        ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(sourceRoot.CurrentIndexAt0c),sourceRoot)&&ReferenceEquals(registry.playerPoolState.AvatarNpcs.Resolve(playerRoot.CurrentIndexAt0c),playerRoot),
                        ReferenceEquals(sourceFifo,owned.FifoLifetime)&&owned.SameFifo&&ReferenceEquals(playerFifo,e.FifoIdentityToken)&&e.Authority.NewOwnsMobileFifo(e.Root,e.Root.NewMobileQueueIdentity),
                        sourceAuthority.NewSourceNodeMatches(sourceNode)&&playerAuthority.NewSourceNodeMatches(playerNode),sourceRoot.CurrentKindAt15c,playerRoot.CurrentKindAt15c,s.D6.Value,
                        target,sourceRoot.ReadKnownDword(0xf00),sourceRoot.ReadKnownDword(0xf20),sourceRoot.ReadKnownDword(0xf24),sourceRoot.ReadKnownDword(0xef8),target,
                        unchecked((uint)sourceAuthority.Snapshot().Root.FieldEFC.Value),lastSearch,lastPostfilter,
                        Enumerable.Range(0,8).Select(i=>topology.ReadNeighborIndexAt128(region,i)).ToArray());
                }
            }
        }
        public NativePairReleaseInspection InspectRelease()=>release;
        public UnsupportedLiveResult RequestRegionMigration(int nextRegion)=>new(0x6dd0de,"Cross-region and world temporary(-2) migration are unsupported in this one-region capability.");
        public void Dispose()
        {
            lock(registry.gate)
            {
                if(disposed)return;Live(false);
                lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                {
                    //6cf0d2: exact pool still resolves each root while unlink/count-- occurs.
                    if(!playerRetired)Remove(playerRoot,playerNode,playerAuthority);Remove(sourceRoot,sourceNode,sourceAuthority);
                    release=new(true,playerNode.ManagedOwner is null&&sourceNode.ManagedOwner is null,chain.ManagedCount,false,false);
                }
                source.Dispose();registry.Dispose();pool.Dispose();ai.ReleaseSlot3At5546B6();
                newOriginalSkillCache?.Dispose();newOriginalSelectionRand?.NewRelease(this);newOriginal701HandlerRand?.NewRelease(this);disposed=true;
                release=release with{PoolEmpty=!registry.playerPoolState!.AvatarNpcs.HasReservations,Released=true};
            }
        }
    }
}
