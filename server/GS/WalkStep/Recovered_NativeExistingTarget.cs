using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;
using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.Server.GS.WalkStep;

internal sealed record NativeExistingFacts(NativeSearchFacts Actor,SearchObserved<uint> TargetUidEFC,
    SearchObserved<int> OwnerIndexE8,SearchObserved<uint> OwnerUidEC,SearchObserved<int> AttributeC1);
public sealed record NativeExistingTargetObservation(uint BoundaryPc,int ReturnedIndex,uint? ResolvedUid,
    bool? TargetPassedResolver,bool TargetWasRetired,string Detail);
public sealed record NativePlayerRetirement(uint Uid,int Index,bool UnlinkedBeforeRetirement,uint MembershipCountBeforeRetirement,bool PoolSlotIsEmpty,bool NoNodeLinks);
public sealed record NativeExistingTargetInspection(object SourceLifetime,object FifoLifetime,uint TargetEFC,uint TargetF00,
    uint FlagF24,uint FieldF5C,uint AcquireFrameF20,uint AiStamp,uint HeldViewEFC,int QueueCount,bool SameFifo,
    int NormalChainCount,int Kind4ChainCount,bool CurrentLinksMatch,bool PlayerRetired,NativeExistingTargetObservation? Last);

public sealed partial class FiniteWalkAuthority
{
    internal NativeExistingFacts NewReadNativeExistingFacts(int originX,int originY)
    {
        var facts=NewReadNativeSearchFacts(originX,originY);var r=heldRoot!;
        SearchObserved<uint> U(int at)=>r.NewTryReadScalar(owner,at,4,out var v)?SearchObserved<uint>.Of((uint)v):default;
        SearchObserved<int> I(int at){var v=U(at);return v.IsKnown?SearchObserved<int>.Of(unchecked((int)v.Value)):default;}
        return new(facts,U(0xefc),I(0xe8),U(0xec),I(0x1c0+4*0xc1));
    }
}
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        // Original region+38 is a second NPC chain, searched after region+8. This
        // NEW bounded owner never admits kind4, so its actual private chain is empty.
        private readonly Recovered_DualSentinelList kind4Chain=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(1);
        private bool playerRetired;
        private int retiredPlayerIndex;
        private NativeExistingTargetObservation? lastExisting;

        public NativePlayerRetirement RetireUnpublishedSourcePlayer()
        {
            lock(registry.gate)
            {
                Live();
                lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                {
                    uint uid=playerRoot.CurrentIdentityAt08;int index=playerRoot.CurrentIndexAt0c;
                    // Original6cf0d2 unlink/count-- happens while this exact pool/root
                    // identity still exists. Only then use existing NEW owner retirement.
                    Remove(playerRoot,playerNode,playerAuthority);
                    uint count=playerRoot.ReadKnownDword(0x10c);
                    if(count!=0||playerNode.ManagedOwner is not null)throw new InvalidOperationException("Source Player unlink did not complete.");
                    registry.Retire(playerHandle);
                    retiredPlayerIndex=index;playerRetired=true;
                    return new(uid,index,true,count,registry.playerPoolState!.AvatarNpcs.Resolve(index) is null,
                        playerNode.LinkAt08 is null&&playerNode.LinkAt10 is null);
                }
            }
        }
        public NativeExistingTargetInspection InspectExistingTarget()
        {
            lock(registry.gate)
            {
                Live(false);lock(sourceAuthority.NewSourceRegionGate)
                {
                    var s=sourceAuthority.Snapshot().Root;var o=source.Inspect();
                    return new(sourceRoot,sourceFifo,sourceRoot.ReadKnownDword(0xefc),sourceRoot.ReadKnownDword(0xf00),sourceRoot.ReadKnownDword(0xf24),
                        sourceRoot.ReadKnownDword(0xf5c),sourceRoot.ReadKnownDword(0xf20),sourceRoot.ReadKnownDword(0xef8),unchecked((uint)s.FieldEFC.Value),s.QueueCount,
                        ReferenceEquals(sourceFifo,o.FifoLifetime)&&o.SameFifo,chain.ManagedCount,kind4Chain.ManagedCount,
                        sourceAuthority.NewSourceNodeMatches(sourceNode),playerRetired,lastExisting);
                }
            }
        }
        internal AiCommonPrefixResult ContinueExisting(FiniteWalkAuthority caller,AiResolvedMember member,AiCommonPrefixGlobals globals,Action<IReadOnlyList<AiCommonFieldWrite>> apply)
        {
            Live(false);
            AiCommonPrefixResult Stop(uint pc,string why,int index=0,uint? uid=null,bool? valid=null)
            {lastExisting=new(pc,index,uid,valid,playerRetired,why);return new(false,pc,why,Array.Empty<AiCommonFieldWrite>(),member);}
            AiCommonPrefixResult Clear(string why,int index=0,uint? uid=null,bool resolverPassed=false)
            {
                // e09319 false -> e09665..e0968f. Source never enqueues command3 here.
                var writes=Array.AsReadOnly(new[]{new AiCommonFieldWrite(0xe09665,0xefc,0),new AiCommonFieldWrite(0xe09673,0xf00,0),
                    new AiCommonFieldWrite(0xe09681,0xf24,1),new AiCommonFieldWrite(0xe0968f,0xf5c,0)});
                apply(writes);lastExisting=new(0xe09b32,index,uid,resolverPassed,playerRetired,why);
                return new(true,0xe09b32,why,writes,member);
            }
            if(!ReferenceEquals(caller,sourceAuthority)||member.ObjectOffset!=0xa0||member.EncodedToken!=0xc1||member.ThisAdjustment!=0||member.EntryPc!=0xe0b0fa)
                return Stop(0xe091dd,"Exact actual memberA0 tokenc1/adjustor0 required.");
            lock(playerAuthority.NewSourceRegionGate) // same real gate remains valid after retirement; no retired root read
            {
                var s=sourceAuthority.NewReadNativeExistingFacts(originX,originY);
                if(!s.TargetUidEFC.IsKnown)return Stop(0xe0b119,"Unknown current EFC UID.");
                if(s.TargetUidEFC.Value==0)return Clear("Original resolver returns0 for no EFC; common-loop invalid branch clears target.");
                if(s.Actor.World!=100||s.Actor.Region!=0)return Stop(0x641420,"Unsupported world or region ownership domain.");
                if(chain.ManagedCount!=(playerRetired?1:2))return Stop(0x641915,"Original normal chain membership is incomplete.");
                // 64140a/6418f8: normal list FIRST, node+18 -> same NPC pool, UID08 compare.
                // F00 is deliberately not an input to this lookup.
                int index=0;Recovered_NpcFreshConstruction? target=null;
                var node=chain.Recovered_FirstAt4f23a8();int visited=0;
                while(node is not null)
                {
                    if(++visited>2)return Stop(0x641987,"Finite source node bound exceeded.");
                    var root=ReferenceEquals(node,sourceNode)?sourceRoot:!playerRetired&&ReferenceEquals(node,playerNode)?playerRoot:null;
                    if(root is null)return Stop(0x641935,"Unknown or retired original embedded node.");
                    var authority=ReferenceEquals(root,sourceRoot)?sourceAuthority:playerAuthority;
                    if(!ReferenceEquals(node.ManagedOwner,chain)||root.ReadKnownDword(0x10c)!=1||!authority.NewSourceNodeMatches(node))
                        return Stop(0x641935,"Original F0 ownership/current links/count changed.");
                    int candidate=unchecked((int)root.ReadKnownDword(0x108));
                    var resolved=registry.playerPoolState!.AvatarNpcs.Resolve(candidate);
                    if(!ReferenceEquals(resolved,root))return Stop(0x64194b,"Node+18 failed exact same-pool identity lookup.");
                    if(root.CurrentIdentityAt08==s.TargetUidEFC.Value){index=candidate;target=root;break;}
                    node=node.Recovered_NextAt4f230c();
                }
                if(index==0)
                {
                    // The private kind4 list is an actual empty original list; no
                    // imaginary absence is inferred from a missing Host collection.
                    if(kind4Chain.ManagedCount!=0||kind4Chain.Recovered_FirstAt4f23a8() is not null)
                        return Stop(0x6414be,"Unsupported kind4 membership.");
                    for(int i=0;i<8;i++)if(topology.ReadNeighborIndexAt128(region,i)>=0)
                        return Stop(0x64150a,"Neighbor UID lookup requires an actual next region owner.");
                    return Clear("Actual source normal/kind4/eight-neighbor UID lookup returned0.");
                }
                // e0b16d and e09202 both re-resolve through the original pool.
                if(!ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(index),target))
                    return Stop(0xe0b16d,"Selected UID index lifetime changed before resolver validation.");
                if(!ReferenceEquals(target,playerRoot)||playerRetired)return Stop(0xe0b176,"Target is outside this source-kind5 paired lifetime.");
                var p=playerAuthority.NewReadNativeExistingFacts(originX,originY);
                if(p.Actor.World!=s.Actor.World||p.Actor.Region!=s.Actor.Region||p.Actor.Uid!=s.TargetUidEFC.Value||p.Actor.Index!=index)
                    return Stop(0xe0b176,"Current target root/world/region/UID is inconsistent with the owned chain.");
                if(!p.Actor.Action.IsKnown)return Stop(0xe0b189,"Unknown target action140.",index,p.Actor.Uid);
                if(p.Actor.Action.Value is 5 or 6)return Clear("Original resolver rejects target action5/6.",index,p.Actor.Uid);
                if(!p.Actor.Flags1448.IsKnown)return Stop(0xe0b1b3,"Unknown target1448 flags.",index,p.Actor.Uid);
                if((p.Actor.Flags1448.Value&0x80000)!=0)return Clear("Original resolver rejects target1448&80000.",index,p.Actor.Uid);
                var targetStatus=Status5D0C1A(p);
                if(!targetStatus.Known)return Stop(targetStatus.Pc,targetStatus.Detail,index,p.Actor.Uid);
                if(targetStatus.Value)return Clear("Original target5d0c1a status rejected.",index,p.Actor.Uid);
                // e09202 common-loop relookup, then its exact short-circuit gates.
                if(!ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(index),target))return Stop(0xe09202,"Target common-loop relookup changed.");
                if(!s.Actor.D6.IsKnown||!p.Actor.AttributeC0.IsKnown)return Stop(0xe09236,"Unknown original sourceD6/targetC0.",index,p.Actor.Uid,true);
                bool admitted=s.Actor.D6.Value>p.Actor.AttributeC0.Value;
                if(!admitted)
                {
                    if(!p.Actor.D6.IsKnown)return Stop(0xe0924e,"Unknown targetD6.",index,p.Actor.Uid,true);
                    admitted=s.Actor.D6.Value>p.Actor.D6.Value;
                    if(!admitted)
                    {
                        if(!s.Actor.Flags138.IsKnown)return Stop(0xe09261,"Unknown source138.",index,p.Actor.Uid,true);
                        admitted=(s.Actor.Flags138.Value&0x200)!=0;
                        if(!admitted)
                        {
                            if(!s.Actor.Flags1448.IsKnown)return Stop(0xe09276,"Unknown source1448.",index,p.Actor.Uid,true);
                            admitted=(s.Actor.Flags1448.Value&0x4000)!=0;
                        }
                    }
                }
                if(!admitted)return Clear("Original existing-target sourceD6/flag gate rejected.",index,p.Actor.Uid,true);
                var sourceStatus=Status5D0C1A(s);
                if(!sourceStatus.Known)return Stop(sourceStatus.Pc,sourceStatus.Detail,index,p.Actor.Uid,true);
                if(sourceStatus.Value)return Clear("Original source5d0c1a status rejected.",index,p.Actor.Uid,true);
                if(!s.Actor.Flags1448.IsKnown)return Stop(0xe0929f,"Unknown source1448.",index,p.Actor.Uid,true);
                if((s.Actor.Flags1448.Value&0x4000)!=0)return Stop(0xe09323,"Source4000 bypass reaches unimplemented action/attack dispatch.",index,p.Actor.Uid,true);
                // Only the separately enabled original-settings profile continues.
                // The old private profile keeps its original unknown-input boundary.
                if(originalSettings is null)return Stop(0xe092c7,"Original global126f88 timeout input remains unsupported; actual target resolver passed.",index,p.Actor.Uid,true);
                return ContinueConfiguredExisting(s,p,index,member,globals,apply,
                    why=>Clear(why,index,p.Actor.Uid,true));
            }
        }
        private (bool Known,bool Value,uint Pc,string Detail) Status5D0C1A(NativeExistingFacts f)
        {
            if(!f.OwnerIndexE8.IsKnown)return(false,false,0x5d0c2a,"Unknown actual ownerE8.");
            var owner=registry.playerPoolState!.AvatarNpcs.Resolve(f.OwnerIndexE8.Value);
            if(owner is not null)
            {
                if(!f.OwnerUidEC.IsKnown)return(false,false,0x5d0c63,"Unknown owner UID EC.");
                if(owner.CurrentIdentityAt08==f.OwnerUidEC.Value)return(false,false,0x5d0c84,"Recursive owner-state chain is unsupported.");
            }
            if(!f.Actor.Action.IsKnown)return(false,false,0x5d0c95,"Unknown action140.");
            if(f.Actor.Action.Value is 5 or 6)return(true,false,0x5d0ca3,"Original action5/6 leaf returns0.");
            if(!f.AttributeC1.IsKnown)return(false,false,0x5d0cc3,"Unknown attributeC1.");
            if((f.AttributeC1.Value&2)!=0||(f.AttributeC1.Value&0xc000)==0x4000)return(true,true,0x5d0ceb,"Original C1 status rejects.");
            if(!f.Actor.AttributeC2.IsKnown)return(false,false,0x5d0d04,"Unknown attributeC2.");
            return(true,(f.Actor.AttributeC2.Value&1)!=0,0x5d0d22,"Original actual owner/action/C1/C2 leaf complete.");
        }
    }
}
