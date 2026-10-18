using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewOriginal701SkillEntry(uint BoundaryPc,string Detail,int? CalleeReturnValue,
    bool DiagnosticOnly,int SourceIndex,int Level,int? SkillId,int? MaxExpand,uint? TargetUid,int TargetIndex,
    object? SourceLifetime,object? TargetLifetime,bool? TargetProtected,NewBorrowedSkill701 Skill,NewNpc701AdmissionStep[] Steps);
public sealed record NewOriginal701TargetAdmissionObservation(uint BoundaryPc,string Detail,NewOriginal701SkillEntry Entry,
    RawQueueSnapshot Before,RawQueueSnapshot After,bool RootQueueMatches);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701TargetAdmissionEnabled,newOriginal701TargetAdmissionAttempted;
        private NewOriginal701TargetAdmissionObservation? lastOriginal701TargetAdmission;
        public void NewEnableOriginal701TargetAdmission()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(!newOriginal701CooldownEnabled||newOriginal701TargetAdmissionEnabled||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Fresh explicit original701 cooldown owner required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);newOriginal701TargetAdmissionEnabled=true;
            }
        }
        public NewOriginal701TargetAdmissionObservation? InspectOriginal701TargetAdmission()
        {lock(registry.gate){Live(false);return lastOriginal701TargetAdmission;}}
        // NEW read-only diagnostic of CURRENT operands/lifetimes, not a suspended-handler
        // resume or a call that can return success. It permits the actual retirement check.
        public NewOriginal701SkillEntry InspectCurrentOriginal701SkillEntry()
        {
            lock(registry.gate)
            {
                Live(false);lock(sourceAuthority.NewSourceRegionGate)lock(playerAuthority.NewSourceRegionGate)
                {
                    if(!newOriginal701TargetAdmissionEnabled||lastOriginal701Cooldown?.BoundaryPc!=0x5b920b||
                        newOriginalSkillCache is null||lastOriginal701Admission?.Skill is null)
                        throw new InvalidOperationException("Actual stopped cooldown and same admitted skill required.");
                    return NewEvaluateOriginal701SkillEntry(sourceAuthority,newOriginalSkillCache,lastOriginal701Admission,true);
                }
            }
        }
        internal bool NewTryOriginal701TargetAdmission(FiniteWalkAuthority caller,NewOriginal701CooldownObservation cooldown,
            Action<uint,string,int,ulong?> mark,out NewOriginal701TargetAdmissionObservation result)
        {
            result=null!;if(!newOriginal701TargetAdmissionEnabled||cooldown.BoundaryPc!=0x5b920b||cooldown.Remaining!=0)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||!ReferenceEquals(cooldown,lastOriginal701Cooldown)||
                    newOriginal701TargetAdmissionAttempted||newOriginalSkillCache is null||lastOriginal701Admission?.Skill is null)
                    throw new InvalidOperationException("Same actual cooldown invocation/cache/skill required.");
                Live();ExactPool(sourceRoot);newOriginal701TargetAdmissionAttempted=true;
                lock(playerAuthority.NewSourceRegionGate)
                    result=lastOriginal701TargetAdmission=caller.NewContinueOriginal701TargetAdmission(this,newOriginalSkillCache,lastOriginal701Admission,cooldown,mark);
                return true;
            }
            catch{newOriginal701ConsumerFaulted=true;throw;}
        }
        // NEW typed references to the caller's actual C words. No copied target from the
        // earlier5b8b25 lookup is an argument to6a0776. No write operation is exposed yet.
        private sealed class NewCurrentCArgument(Recovered_NpcFreshConstruction root,object gate,int offset)
        {
            internal int Offset=>offset;
            internal uint Read()
            {
                if(!Monitor.IsEntered(gate)||offset is not(0x12f4 or 0x12f8))throw new InvalidOperationException("Held current C reference required.");
                return root.ReadKnownDword(offset);
            }
        }
        private sealed class NewSkillEntryUnknown(uint pc,string detail):Exception(detail){internal uint Pc=>pc;}
        internal NewOriginal701SkillEntry NewEvaluateOriginal701SkillEntry(FiniteWalkAuthority caller,NewOwnedSkill701Cache cache,
            NewOriginal701CurrentAdmissionObservation admission,bool diagnostic)
        {
            if(!Monitor.IsEntered(registry.gate)||!Monitor.IsEntered(sourceAuthority.NewSourceRegionGate)||
                !Monitor.IsEntered(playerAuthority.NewSourceRegionGate)||!ReferenceEquals(caller,sourceAuthority)||admission.Skill is null)
                throw new InvalidOperationException("Actual pair and both held root gates required.");
            Live(false);var steps=new List<NewNpc701AdmissionStep>();int sourceIndex=0,targetIndex=0;int? id=null,max=null;uint? uid=null;
            Recovered_NpcFreshConstruction? actualSource=null,target=null;bool? protection=null;
            NewOriginal701SkillEntry Stop(uint pc,string why,int? returned=null)=>new(pc,why,returned,diagnostic,sourceIndex,admission.Level,id,max,uid,
                targetIndex,actualSource,target,protection,admission.Skill,steps.ToArray());
            uint Read(Recovered_NpcFreshConstruction root,uint pc,string operation,int at)
            {
                var bytes=root.CopyCurrentRange(at,4);
                if(bytes.Any(x=>!x.IsKnown||x.Value is null))throw new NewSkillEntryUnknown(pc,"Unknown actual held field at "+at.ToString("x")+".");
                uint value=0;for(int i=0;i<4;i++)value|=(uint)bytes[i].Value!.Value<<(8*i);
                steps.Add(new(pc,operation,at,4,value));return value;
            }
            try
            {
                if(sourceRoot.ReadKnownDword(0x12f0)!=3)return Stop(0x5b920b,"Actual current command3 required.");
                var arg8=new NewCurrentCArgument(sourceRoot,sourceAuthority.NewSourceRegionGate,0x12f8);
                steps.Add(new(0x5b9212,"BindCurrentCReference",arg8.Offset,0,null));
                var arg4=new NewCurrentCArgument(sourceRoot,sourceAuthority.NewSourceRegionGate,0x12f4);
                steps.Add(new(0x5b9220,"BindCurrentCReference",arg4.Offset,0,null));
                sourceIndex=unchecked((int)Read(sourceRoot,0x5b922e,"SourceIndexRead",0x0c));
                steps.Add(new(0x5b9231,"RetainedLocalLevel",-1,4,unchecked((uint)admission.Level)));
                steps.Add(new(0x5b9237,"RetainedBorrowedSkill",-1,0,null));
                steps.Add(new(0x5b9246,"CallOriginalSkillEntry",-1,0,null));
                var pool=registry.playerPoolState!.AvatarNpcs;
                actualSource=pool.Resolve(sourceIndex);steps.Add(new(0x6a07bc,"ExactSourceNpcPool",sourceIndex,0,null));
                if(actualSource is null)return Stop(0x6a07d2,"Original source pool lookup returned null.",0);
                if(!ReferenceEquals(actualSource,sourceRoot))return Stop(0x6a07c8,"Actual source lifetime differs from the held caller.");
                if(admission.Level<=0)return Stop(0x6a081d,"Original nonpositive level returns0.",0);
                if(!cache.NewTryReadOriginal701EntryMetadata(admission.Skill,out int actualId,out int metadataIndex,out int actualMax))
                    return Stop(0x6a07ec,"Same held KSkill and its owned metadata are unavailable.");
                id=actualId;max=actualMax;
                steps.Add(new(0x6a07ec,"SkillIdRead",8,4,unchecked((uint)actualId)));
                steps.Add(new(0x6a0800,"SameOwnerMaxExpand",metadataIndex,4,unchecked((uint)actualMax)));
                if(admission.Level>actualMax)return Stop(0x6a081d,"Original level above MaxExpand returns0.",0);
                int type=unchecked((int)arg4.Read());steps.Add(new(0x6a082e,"DereferenceCurrentC",arg4.Offset,4,unchecked((uint)type)));
                if(type==-2)return Stop(0x6a092b,"Original missile target branch remains unsupported.");
                if(type!=-1)return Stop(0x6a09ac,"Original coordinate target branch remains unsupported.");
                uid=arg8.Read();steps.Add(new(0x6a0849,"DereferenceCurrentC",arg8.Offset,4,uid));
                int currentRegion=unchecked((int)Read(actualSource,0x6a0854,"SourceRegionRead",0x7c));
                int world=unchecked((int)Read(actualSource,0x6a085e,"SourceWorldRead",0x74));
                steps.Add(new(0x6a0871,"CallUidLookup64140a",-1,4,uid));
                if(world<0||currentRegion<0)return Stop(0x6a089a,"Original64140a negative world/region returns0; caller returns0.",0);
                if(world!=100||currentRegion!=0)return Stop(0x641420,"Only the actual owned world100/region0 is recovered.");
                if(chain.ManagedCount!=(playerRetired?1:2))return Stop(0x641915,"Incomplete actual normal-chain membership.");
                var node=chain.Recovered_FirstAt4f23a8();int visited=0;steps.Add(new(0x641915,"NormalChainFirst",8,0,null));
                while(node is not null)
                {
                    if(++visited>2)return Stop(0x641987,"Finite node bound exceeded.");
                    var root=ReferenceEquals(node,sourceNode)?sourceRoot:!playerRetired&&ReferenceEquals(node,playerNode)?playerRoot:null;
                    if(root is null)return Stop(0x641935,"Unknown or retired embedded node.");
                    var authority=ReferenceEquals(root,sourceRoot)?sourceAuthority:playerAuthority;
                    if(!ReferenceEquals(node.ManagedOwner,chain)||root.ReadKnownDword(0x10c)!=1||!authority.NewSourceNodeMatches(node))
                        return Stop(0x641935,"Actual node ownership/current links changed.");
                    int candidate=unchecked((int)Read(root,0x641935,"NodeIndexRead",0x108));
                    if(!ReferenceEquals(pool.Resolve(candidate),root))return Stop(0x64194b,"Node+18 same NPC pool identity failed.");
                    steps.Add(new(0x64194b,"ExactNpcPool",candidate,0,null));
                    if(Read(root,0x64195b,"CandidateUidRead",8)==uid)
                    {targetIndex=unchecked((int)Read(root,0x64196e,"NodeIndexRead",0x108));target=root;break;}
                    node=node.Recovered_NextAt4f230c();steps.Add(new(0x64197e,"NormalChainNext",0,0,null));
                }
                if(targetIndex<=0)
                {
                    steps.Add(new(0x6414be,"Kind4ChainFirst",0x38,0,null));
                    if(kind4Chain.ManagedCount!=0||kind4Chain.Recovered_FirstAt4f23a8() is not null)return Stop(0x6414be,"Unknown kind4 membership.");
                    for(int i=0;i<8;i++)
                    {
                        int neighbor=topology.ReadNeighborIndexAt128(region,i);steps.Add(new(0x6414fe,"NeighborRead",0x128+4*i,4,unchecked((uint)neighbor)));
                        if(neighbor>=0)return Stop(0x64150a,"Neighbor region ownership remains unsupported.");
                    }
                    return Stop(0x6a089a,"Actual UID lookup returned0; original callee rejects the target.",0);
                }
                // NEW finite global-capacity adapter: this owner's actual table exclusive bound.
                // It is not a claim to have recovered the whole GS global object/allocator.
                steps.Add(new(0x6a088d,"OwnedNpcPoolExclusiveBound",8,4,checked((uint)pool.Count)));
                if(targetIndex>=pool.Count)return Stop(0x6a089a,"Original target index upper-bound gate rejects.",0);
                var reloaded=pool.Resolve(targetIndex);steps.Add(new(0x6a08bd,"ExactTargetNpcPoolRelookup",targetIndex,0,null));
                if(reloaded is null)return Stop(0x6a08d5,"Original target pool relookup returned null.",0);
                if(!ReferenceEquals(reloaded,target))return Stop(0x6a08df,"Target lifetime changed between original lookups.");
                target=reloaded;steps.Add(new(0x6a08e9,"CallTargetStatus5d0c1a",-1,0,null));
                int ownerIndex=unchecked((int)Read(target,0x5d0c2a,"TargetOwnerIndexRead",0xe8));
                var parent=pool.Resolve(ownerIndex);steps.Add(new(0x5d0c43,"ExactOwnerNpcPool",ownerIndex,0,null));
                if(parent is not null)
                {
                    if(!ReferenceEquals(parent,sourceRoot)&&(!ReferenceEquals(parent,playerRoot)||playerRetired))return Stop(0x5d0c5a,"Owner lifetime outside held pair.");
                    uint ownerUid=Read(parent,0x5d0c5a,"OwnerUidRead",8);
                    uint expected=Read(target,0x5d0c63,"ExpectedOwnerUidRead",0xec);
                    if(ownerUid==expected)return Stop(0x5d0c84,"Recursive owner-state invocation remains unsupported.");
                }
                //4d4906 reads ACTION140, never native kind15C or mobile avatar type.
                uint action=Read(target,0x4d4915,"TargetActionEquals5",0x140);
                if(action==5)protection=false;
                else
                {
                    action=Read(target,0x4d4915,"TargetActionEquals6",0x140);
                    if(action==6)protection=false;
                    else
                    {
                        uint c1=Read(target,0x5d0cc3,"TargetAttributeC1",0x1c0+4*0xc1);
                        if((c1&2)!=0||(c1&0xc000)==0x4000)protection=true;
                        else protection=(Read(target,0x5d0d04,"TargetAttributeC2",0x1c0+4*0xc2)&1)!=0;
                    }
                }
                steps.Add(new(0x6a08ee,"ObservedTargetStatus",-1,4,protection.Value?1UL:0UL));
                if(protection.Value)return Stop(0x6a090f,"Target status is true; original5d0f6c permission predicate remains unsupported.");
                return Stop(0x6a0a55,"Actual6a0776 target prefix passed; alternate-skill/action gates and final callee return remain unsupported.");
            }
            catch(NewSkillEntryUnknown e){return Stop(e.Pc,e.Message);}
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701TargetAdmissionObservation NewContinueOriginal701TargetAdmission(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOwnedSkill701Cache cache,NewOriginal701CurrentAdmissionObservation admission,NewOriginal701CooldownObservation cooldown,Action<uint,string,int,ulong?> mark)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||heldRoot is null||!ReferenceEquals(pair,nativeTable5Pair)||!heldRoot.NewHasInstalledOriginal701(owner)||
            !state.Data.C.IsKnown||state.Data.C.Value.KindAt0x00!=3||!state.Data.D.IsKnown||state.Data.C.Value!=state.Data.D.Value||!NewNative701QueueMatches())
            throw new InvalidOperationException("Actual consumed701 command and held root required.");
        var before=state.Queue.Capture();
        if(before.Count!=0||before.RawHeadIndex!=cooldown.After.RawHeadIndex||before.MutationVersion!=cooldown.After.MutationVersion)
            throw new InvalidOperationException("Same consumed FIFO version required.");
        var entry=pair.NewEvaluateOriginal701SkillEntry(this,cache,admission,false);
        foreach(var s in entry.Steps)mark(s.SourcePc,s.Operation,s.Offset,s.Bits);
        return new(entry.BoundaryPc,entry.Detail,entry,before,state.Queue.Capture(),NewNative701QueueMatches());
    }
}
