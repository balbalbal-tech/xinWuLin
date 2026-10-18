using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewOriginal701TargetLookup(bool Supported,uint BoundaryPc,string Detail,uint CommandUid,int ReturnedIndex,
    object? TargetRootLifetime,object? TargetPlayerLifetime,int? PlayerPoolIndex,bool TargetWasRetired,
    int? CallerRejectionReturn,NewNpc701AdmissionStep[] Steps);
public sealed record NewOriginal701TargetObservation(uint BoundaryPc,string Detail,int? SourceReturnValue,
    NewOriginal701TargetLookup? Lookup,int? SkillType,NewBorrowedSkill701 Skill,RawQueueSnapshot Before,RawQueueSnapshot After,
    bool RootQueueMatches,NewNpc701AdmissionStep[] Steps);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701TargetEnabled,newOriginal701TargetAttempted;
        private NewOriginal701TargetObservation? lastOriginal701Target;
        public void NewEnableOriginal701TargetResolution()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(!newOriginal701AdmissionEnabled||newOriginal701TargetEnabled||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Fresh original701 admission capability required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);newOriginal701TargetEnabled=true;
            }
        }
        public NewOriginal701TargetObservation? InspectOriginal701TargetResolution()
        {lock(registry.gate){Live(false);return lastOriginal701Target;}}
        //NEW read-only diagnostic: actual current C operands only. This does not resume
        //a suspended handler, write13C0, pop again, or execute its rejection return.
        public NewOriginal701TargetLookup InspectCurrentOriginal701TargetLookup()
        {
            lock(registry.gate)
            {
                Live(false);lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                {
                    if(lastOriginal701Admission?.BoundaryPc!=0x5b8ab3)throw new InvalidOperationException("Actual admitted current command required.");
                    return NewResolveOriginal701CurrentTarget(sourceAuthority);
                }
            }
        }
        internal bool NewTryOriginal701TargetResolution(FiniteWalkAuthority caller,NewOriginal701CurrentAdmissionObservation admission,
            Action<uint,string,int,ulong?> mark,out NewOriginal701TargetObservation result)
        {
            result=null!;
            if(!newOriginal701TargetEnabled||admission.BoundaryPc!=0x5b8ab3||admission.SourceReturnValue!=1||admission.Skill is null)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||!ReferenceEquals(admission,lastOriginal701Admission)||newOriginal701TargetAttempted)
                    throw new InvalidOperationException("Same actual admission invocation required.");
                Live(false);ExactPool(sourceRoot);newOriginal701TargetAttempted=true;
                lock(playerAuthority.NewSourceRegionGate)
                    result=lastOriginal701Target=caller.NewContinueOriginal701TargetResolution(this,admission,mark);
                return true;
            }
            catch{newOriginal701ConsumerFaulted=true;throw;}
        }
        internal NewOriginal701TargetLookup NewResolveOriginal701CurrentTarget(FiniteWalkAuthority caller)
        {
            if(!Monitor.IsEntered(registry.gate)||!Monitor.IsEntered(sourceAuthority.NewSourceRegionGate)||
                !Monitor.IsEntered(playerAuthority.NewSourceRegionGate)||!ReferenceEquals(caller,sourceAuthority))
                throw new InvalidOperationException("Actual pair and both root gates required.");
            Live(false);var steps=new List<NewNpc701AdmissionStep>();uint uid=0;int index=0;object? targetObject=null,playerObject=null;int? playerIndex=null;
            NewOriginal701TargetLookup Stop(bool supported,uint pc,string why,int? rejected=null)=>
                new(supported,pc,why,uid,index,targetObject,playerObject,playerIndex,playerRetired,rejected,steps.ToArray());
            ulong Read(Recovered_NpcFreshConstruction root,uint pc,string operation,int at,int width)
            {
                var bytes=root.CopyCurrentRange(at,width);
                if(bytes.Any(x=>!x.IsKnown||x.Value is null))throw new InvalidOperationException("Unknown actual target lookup input.");
                ulong v=0;for(int i=0;i<width;i++)v|=(ulong)bytes[i].Value!.Value<<(8*i);
                steps.Add(new(pc,operation,at,width,v));return v;
            }
            if(sourceRoot.ReadKnownDword(0x12f0)!=3)return Stop(false,0x5b8ae9,"Actual current command3 required.");
            if(unchecked((int)Read(sourceRoot,0x5b8ae9,"SourceRead",0x12f4,4))!=-1)
                return Stop(false,0x5b8b61,"Non-UID original target operand remains unsupported.");
            uid=(uint)Read(sourceRoot,0x5b8afb,"SourceRead",0x12f8,4);
            int currentRegion=unchecked((int)Read(sourceRoot,0x5b8b0a,"SourceRead",0x7c,4));
            int world=unchecked((int)Read(sourceRoot,0x5b8b14,"SourceRead",0x74,4));
            if(world<0||currentRegion<0)return Stop(true,0x5b8b35,"Original64140a negative world/region returns0; caller maps it to return0.",0);
            if(world!=100||currentRegion!=0)return Stop(false,0x641420,"Actual owner only covers world100/region0.");
            if(chain.ManagedCount!=(playerRetired?1:2))return Stop(false,0x641915,"Incomplete actual normal chain.");
            var node=chain.Recovered_FirstAt4f23a8();int visited=0;Recovered_NpcFreshConstruction? target=null;
            steps.Add(new(0x641915,"NormalChainFirst",8,0,null));
            while(node is not null)
            {
                if(++visited>2)return Stop(false,0x641987,"Finite node bound exceeded.");
                var root=ReferenceEquals(node,sourceNode)?sourceRoot:!playerRetired&&ReferenceEquals(node,playerNode)?playerRoot:null;
                if(root is null)return Stop(false,0x641935,"Unknown or retired embedded source node.");
                var authority=ReferenceEquals(root,sourceRoot)?sourceAuthority:playerAuthority;
                if(!ReferenceEquals(node.ManagedOwner,chain)||root.ReadKnownDword(0x10c)!=1||!authority.NewSourceNodeMatches(node))
                    return Stop(false,0x641935,"Actual node ownership/current links changed.");
                int candidate=unchecked((int)Read(root,0x641935,"NodeIndexRead",0x108,4));
                if(!ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(candidate),root))
                    return Stop(false,0x64194b,"Node+18 same NPC pool identity failed.");
                steps.Add(new(0x64194b,"ExactNpcPool",candidate,0,null));
                if((uint)Read(root,0x64195b,"CandidateUidRead",8,4)==uid)
                {index=unchecked((int)Read(root,0x64196e,"NodeIndexRead",0x108,4));target=root;break;}
                node=node.Recovered_NextAt4f230c();steps.Add(new(0x64197e,"NormalChainNext",0,0,null));
            }
            if(index<=0)
            {
                steps.Add(new(0x6414be,"Kind4ChainFirst",0x38,0,null));
                if(kind4Chain.ManagedCount!=0||kind4Chain.Recovered_FirstAt4f23a8() is not null)
                    return Stop(false,0x6414be,"Unrecovered kind4 chain membership.");
                for(int i=0;i<8;i++)
                {
                    int neighbor=topology.ReadNeighborIndexAt128(region,i);steps.Add(new(0x6414fe,"NeighborRead",0x128+4*i,4,unchecked((uint)neighbor)));
                    if(neighbor>=0)return Stop(false,0x64150a,"Actual neighboring-region ownership remains unsupported.");
                }
                return Stop(true,0x5b8b35,"Actual normal/kind4/eight-neighbor lookup returned0; caller maps it to return0.",0);
            }
            if(!ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(index),target))
                return Stop(false,0x5b8b55,"Positive index relookup changed NPC lifetime.");
            steps.Add(new(0x5b8b55,"ExactNpcPoolRelookup",index,0,null));targetObject=target;
            if(target is null)return Stop(false,0x5b8b77,"Unknown null target continuation.");
            uint flags=(uint)Read(target,0x5b8b8b,"TargetRead",0x138,4);
            if((flags&0x200)!=0)
            {
                playerIndex=unchecked((int)Read(target,0x4b9f14,"TargetRead",0x13c,4));
                var actual=registry.playerPoolState!;actual.RequireLive();ulong address=actual.Pool.Find(playerIndex.Value);
                steps.Add(new(0x5b8bc8,"ActualPlayerPoolFind",playerIndex.Value,8,address));
                if(playerRetired||!ReferenceEquals(target,playerRoot))return Stop(false,0x5b8bc8,"Target Player lifetime outside actual owned pair.");
                var entry=registry.Resolve(playerHandle,false);int pi=playerIndex.Value;
                if(pi<=0||pi>=actual.Players.Length||entry.PlayerPoolIndex!=pi||entry.Reservation is null||
                    !ReferenceEquals(actual.Players[pi],entry.Player)||actual.Slots[pi]?.Address!=address||entry.Player.Address!=address||
                    !target.NewHasSourceKind5Player(entry.Player)||entry.Player.Read(8,4)!=uid||entry.Player.Read(0x178,4)!=(uint)index||entry.Player.Read(0x180,8)!=entry.Topology)
                    return Stop(false,0x5b8bc8,"Exact Player pool/backing/reservation/NPC binding unavailable.");
                actual.Validate(entry.Reservation,registry,entry.Player);playerObject=entry.Player;
            }
            return Stop(true,0x5b8bd4,"Original UID relookup and target Player binding complete.");
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701TargetObservation NewContinueOriginal701TargetResolution(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOriginal701CurrentAdmissionObservation admission,Action<uint,string,int,ulong?> mark)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||heldRoot is null||!ReferenceEquals(pair,nativeTable5Pair)||admission.Skill is null||
            !state.Data.C.IsKnown||state.Data.C.Value.KindAt0x00!=3||!state.Data.D.IsKnown||state.Data.C.Value!=state.Data.D.Value||!NewNative701QueueMatches())
            throw new InvalidOperationException("Actual admitted popped command3 owner required.");
        var before=state.Queue.Capture();
        if(before.Count!=0||before.MutationVersion!=admission.After.MutationVersion||before.RawHeadIndex!=admission.After.RawHeadIndex)
            throw new InvalidOperationException("Current admitted FIFO lifetime changed.");
        if(revision>long.MaxValue-5)throw new OverflowException("Target-prefix revisions exhausted.");
        var steps=new List<NewNpc701AdmissionStep>();NewOriginal701TargetLookup? lookup=null;int? type=null;
        void Mark(NewNpc701AdmissionStep s){if(s.Operation=="TargetWrite"){pending=null;revision++;}steps.Add(s);mark(s.SourcePc,s.Operation,s.Offset,s.Bits);}
        NewOriginal701TargetObservation Stop(uint pc,string why,int? returned=null)=>new(pc,why,returned,lookup,type,admission.Skill,before,state.Queue.Capture(),NewNative701QueueMatches(),steps.ToArray());
        heldRoot.NewResetOriginal701TargetPrefix(owner,Mark);
        lookup=pair.NewResolveOriginal701CurrentTarget(this);foreach(var s in lookup.Steps)Mark(s);
        if(!lookup.Supported)return Stop(lookup.BoundaryPc,lookup.Detail);
        if(lookup.ReturnedIndex<=0)return Stop(0x5b8b35,lookup.Detail,0);
        bool SourceFlags(uint pc,out uint flags)
        {flags=0;if(!heldRoot.NewTryReadScalar(owner,0x138,4,out var raw))return false;flags=(uint)raw;Mark(new(pc,"SourceRead",0x138,4,raw));return true;}
        if(!SourceFlags(0x5b8bde,out uint sourceFlags)||(sourceFlags&0x200)!=0)return Stop(0x5b8bec,"Source Player branch remains unsupported.");
        if(!heldRoot.NewInitializeOriginal701TargetBytes(owner,Mark))return Stop(0x5b8c23,"Unknown actual original initialization bytes.");
        if(!admission.Skill.NewTryReadKnownInt32(0x18,out int actualType))return Stop(0x5b8c8a,"Same borrowed KSkill selector4 unavailable.");
        type=actualType;Mark(new(0x5b8c8a,"SkillSelector4",0x18,4,unchecked((uint)actualType)));
        if(type==8)return Stop(0x5b8c9b,"Type8 global-frame producer remains unsupported.");
        if(!SourceFlags(0x5b8cbc,out sourceFlags)||(sourceFlags&0x200)!=0)return Stop(0x5b8cce,"Source Player checks remain unsupported.");
        return Stop(0x5b8fb6,"Actual target resolved and source bytes initialized; next independent global-frame/srand/rand step remains unsupported.");
    }
}
