using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
namespace Jianxia2.Server.GS.WalkStep;
public sealed record NewOriginal701HandlerRandomObservation(uint BoundaryPc,string Detail,uint? FrameRead,int? RawSample,sbyte? SignedLowByte,
    RawQueueSnapshot Before,RawQueueSnapshot After,bool RootQueueMatches,NewNpc701AdmissionStep[] Steps);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private NewOwnedNpcHandlerRand? newOriginal701HandlerRand;
        private bool newOriginal701HandlerRandomAttempted;
        private NewOriginal701HandlerRandomObservation? lastOriginal701HandlerRandom;
        public void NewEnableOriginal701HandlerRandom(NewOwnedNpcHandlerRand random)
        {
            ArgumentNullException.ThrowIfNull(random);
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(!newOriginal701TargetEnabled||newOriginal701HandlerRand is not null)throw new InvalidOperationException("Fresh explicit original701 target capability required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);random.NewClaim(this);newOriginal701HandlerRand=random;
            }
        }
        public NewOriginal701HandlerRandomObservation? InspectOriginal701HandlerRandom()
        {lock(registry.gate){Live(false);return lastOriginal701HandlerRandom;}}
        internal bool NewTryOriginal701HandlerRandom(FiniteWalkAuthority caller,NewOriginal701TargetObservation target,AcceptedCoreFrame frame,
            Action<uint,string,int,ulong?> mark,out NewOriginal701HandlerRandomObservation result)
        {
            result=null!;if(newOriginal701HandlerRand is null||target.BoundaryPc!=0x5b8fb6||target.SkillType!=0)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||!ReferenceEquals(target,lastOriginal701Target)||newOriginal701HandlerRandomAttempted)
                    throw new InvalidOperationException("Same actual target-prefix invocation required.");
                Live();ExactPool(sourceRoot);newOriginal701HandlerRandomAttempted=true;
                result=lastOriginal701HandlerRandom=caller.NewContinueOriginal701HandlerRandom(this,target,frame,newOriginal701HandlerRand,mark);return true;
            }
            catch{newOriginal701ConsumerFaulted=true;throw;}
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701HandlerRandomObservation NewContinueOriginal701HandlerRandom(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOriginal701TargetObservation target,AcceptedCoreFrame frame,NewOwnedNpcHandlerRand random,Action<uint,string,int,ulong?> mark)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||heldRoot is null||!ReferenceEquals(pair,nativeTable5Pair)||target.Lookup is not{Supported:true,ReturnedIndex:>0}||
            target.SkillType!=0||!target.Skill.IsAlive||!state.Data.C.IsKnown||state.Data.C.Value.KindAt0x00!=3||!state.Data.D.IsKnown||state.Data.C.Value!=state.Data.D.Value||!NewNative701QueueMatches())
            throw new InvalidOperationException("Actual current701 handler/target/cache/FIFO owner required.");
        var before=state.Queue.Capture();
        if(before.Count!=0||before.MutationVersion!=target.After.MutationVersion||before.RawHeadIndex!=target.After.RawHeadIndex)
            throw new InvalidOperationException("Actual consumed FIFO changed before handler random entry.");
        //Three random-byte writes +11 target-record clears +one13A0 byte.
        if(revision>long.MaxValue-15)throw new OverflowException("Handler revisions exhausted before seed/draw.");
        var steps=new List<NewNpc701AdmissionStep>(20);uint? read=null;int? sample=null;sbyte? signed=null;
        void Mark(NewNpc701AdmissionStep s){if(s.Operation=="HandlerWrite"){pending=null;revision++;}steps.Add(s);mark(s.SourcePc,s.Operation,s.Offset,s.Bits);}
        NewOriginal701HandlerRandomObservation Stop(uint pc,string why)=>new(pc,why,read,sample,signed,before,state.Queue.Capture(),NewNative701QueueMatches(),steps.ToArray());
        //NEW explicit accepted-context adaptation of this independent4d4a8a read.
        //The earlier selection draw and common-loop frame observations are not reused.
        if(frame.Context.Frame<1||frame.Context.Frame>uint.MaxValue)return Stop(0x5b8fc0,"Accepted frame cannot represent original uint32 getter.");
        read=checked((uint)frame.Context.Frame);Mark(new(0x5b8fc0,"HandlerFrameRead",0x1c,4,read));
        random.NewSeed(pair,read.Value);Mark(new(0x5b8fc7,"NewOwnedSeed",-1,4,read));
        if(!random.NewDraw(pair,out int raw))return Stop(0x5b8fcc,"NEW bounded random adapter has no observed sample after seed; no source write or cleanup is inferred.");
        sample=raw;signed=unchecked((sbyte)(byte)raw);Mark(new(0x5b8fcc,"NewOwnedDraw",-1,4,unchecked((uint)raw)));
        Mark(new(0x5b8fd1,"SignedLowByte",-1,1,unchecked((byte)raw)));
        heldRoot.NewApplyOriginal701HandlerRandomAndClear(owner,raw,Mark);
        return Stop(0x5b9155,"Original type0 random-byte and record cleanup prefix complete; next metadata/action dispatch remains unsupported.");
    }
}
