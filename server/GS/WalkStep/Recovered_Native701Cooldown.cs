using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
using Jianxia2.Server.GS.MobileRegionSampling;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewOriginal701CooldownObservation(uint BoundaryPc,string Detail,uint? FrameRead,int? Remaining,
    NewOriginal701CooldownQuery? Query,RawQueueSnapshot Before,RawQueueSnapshot After,bool RootQueueMatches,NewNpc701AdmissionStep[] Steps);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701CooldownEnabled,newOriginal701CooldownAttempted;
        private NewOriginal701CooldownObservation? lastOriginal701Cooldown;
        public void NewEnableOriginal701Cooldown()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(newOriginal701HandlerRand is null||newOriginal701CooldownEnabled||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Fresh explicit original701 handler capability required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);
                newOriginalSkillCache.NewInitializeOriginal701CooldownGroups();newOriginal701CooldownEnabled=true;
            }
        }
        public NewOriginal701CooldownObservation? InspectOriginal701Cooldown()
        {lock(registry.gate){Live(false);return lastOriginal701Cooldown;}}
        public NewOriginal701CooldownGroups? InspectOriginal701CooldownGroups()
        {lock(registry.gate){Live(false);return newOriginalSkillCache?.NewInspectOriginal701CooldownGroups();}}
        internal bool NewTryOriginal701Cooldown(FiniteWalkAuthority caller,NewOriginal701HandlerRandomObservation handler,AcceptedCoreFrame frame,
            Action<uint,string,int,ulong?> mark,out NewOriginal701CooldownObservation result)
        {
            result=null!;if(!newOriginal701CooldownEnabled||handler.BoundaryPc!=0x5b9155)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||!ReferenceEquals(handler,lastOriginal701HandlerRandom)||
                    newOriginal701CooldownAttempted||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Same actual handler/cache invocation required.");
                Live();ExactPool(sourceRoot);newOriginal701CooldownAttempted=true;
                result=lastOriginal701Cooldown=caller.NewContinueOriginal701Cooldown(this,newOriginalSkillCache,handler,frame,mark);return true;
            }
            catch{newOriginal701ConsumerFaulted=true;throw;}
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701CooldownObservation NewContinueOriginal701Cooldown(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,NewOwnedSkill701Cache cache,
        NewOriginal701HandlerRandomObservation handler,AcceptedCoreFrame frame,Action<uint,string,int,ulong?> mark)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||heldRoot is null||!ReferenceEquals(pair,nativeTable5Pair)||!heldRoot.NewHasInstalledOriginal701(owner)||
            !state.Data.C.IsKnown||state.Data.C.Value.KindAt0x00!=3||!state.Data.D.IsKnown||state.Data.C.Value!=state.Data.D.Value||!NewNative701QueueMatches())
            throw new InvalidOperationException("Actual consumed701 command and held root required.");
        var before=state.Queue.Capture();
        if(before.Count!=0||before.RawHeadIndex!=handler.After.RawHeadIndex||before.MutationVersion!=handler.After.MutationVersion)
            throw new InvalidOperationException("Same consumed FIFO version required.");
        var steps=new List<NewNpc701AdmissionStep>();uint? read=null;NewOriginal701CooldownQuery? query=null;
        void Mark(NewNpc701AdmissionStep s){steps.Add(s);mark(s.SourcePc,s.Operation,s.Offset,s.Bits);}
        NewOriginal701CooldownObservation Stop(uint pc,string why)=>new(pc,why,read,query?.Remaining,query,before,state.Queue.Capture(),NewNative701QueueMatches(),steps.ToArray());
        bool ReadId(uint pc,out int id)
        {
            id=0;if(!heldRoot.NewTryReadScalar(owner,0x1388,2,out ulong raw))return false;
            id=unchecked((short)raw);Mark(new(pc,"ReadCurrentSkill",0x1388,2,raw));return true;
        }
        //Original repeats current1388 and metadata lookup. Only actual701 type0
        //passes this finite capability;11/13/49/50 branches are not relabelled.
        foreach(var pcs in new[]{(Read:0x5b915cu,Call:0x5b9170u),(Read:0x5b9181u,Call:0x5b9195u)})
        {
            if(!ReadId(pcs.Read,out int id)||id!=701||!cache.NewTryReadOriginalType(id,out int index,out int type))
                return Stop(pcs.Read,"Actual current701 metadata unavailable.");
            Mark(new(pcs.Call,"OriginalTypeLookup",index,4,unchecked((uint)type)));
            if(type!=0)return Stop(pcs.Call,"Only actual original701 type0 metadata branch recovered.");
        }
        if(frame.Context.Frame<1||frame.Context.Frame>uint.MaxValue)return Stop(0x5b91cc,"Accepted frame has no original uint32 representation.");
        read=checked((uint)frame.Context.Frame);Mark(new(0x5b91cc,"CooldownFrameRead",0x1c,4,read)); //independent read, not handler RNG's saved value
        if(!ReadId(0x5b91d8,out int current)||current!=701)return Stop(0x5b91d8,"Unknown current skill after frame read.");
        query=heldRoot.NewQueryHeldOriginal701Cooldown(owner,cache,current,read.Value,Mark);
        if(!query.Supported)return Stop(query.BoundaryPc,query.Detail);
        return Stop(0x5b920b,"Finite actual cooldown query passed; original6a0776 C-argument target admission remains unsupported.");
    }
}
