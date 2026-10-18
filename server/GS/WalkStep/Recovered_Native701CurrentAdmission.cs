using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewOriginal701CurrentAdmissionObservation(uint BoundaryPc,string Detail,int? SourceReturnValue,
    int SkillId,int Level,int? MetadataType,int? EffectiveLevel,short? DefaultSkill,int? Accumulation177,
    int CacheLookups,NewBorrowedSkill701? Skill,RawQueueSnapshot Before,RawQueueSnapshot After,
    bool RootQueueMatches,NewNpc701AdmissionStep[] Steps);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701AdmissionEnabled,newOriginal701AdmissionAttempted;
        private NewOriginal701CurrentAdmissionObservation? lastOriginal701Admission;
        public void NewEnableOriginal701CurrentAdmission()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(!newOriginal701ConsumerEnabled||newOriginal701AdmissionEnabled||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Fresh original701 consumer capability required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);newOriginal701AdmissionEnabled=true;
            }
        }
        public NewOriginal701CurrentAdmissionObservation? InspectOriginal701CurrentAdmission()
        {lock(registry.gate){Live(false);return lastOriginal701Admission;}}
        internal bool NewTryOriginal701CurrentAdmission(FiniteWalkAuthority caller,NewOriginal701ConsumerObservation consumer,
            Action<uint,string,int,ulong?> mark,out NewOriginal701CurrentAdmissionObservation result)
        {
            result=null!;
            if(!newOriginal701AdmissionEnabled||consumer.BoundaryPc!=0x5b88c4||!consumer.ReadinessReturned||!consumer.Popped||consumer.PlayerNull!=true)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||!ReferenceEquals(consumer,lastOriginal701Consumer)||
                    newOriginal701AdmissionAttempted||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Same actual invocation/consumer/cache owner required.");
                ExactPool(sourceRoot);newOriginal701AdmissionAttempted=true;
                result=lastOriginal701Admission=caller.NewContinueOriginal701CurrentAdmission(this,newOriginalSkillCache,consumer,mark);return true;
            }
            catch{newOriginal701ConsumerFaulted=true;throw;} //actual consumer-prefix latch; preserve all committed writes/pop
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701CurrentAdmissionObservation NewContinueOriginal701CurrentAdmission(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOwnedSkill701Cache cache,NewOriginal701ConsumerObservation consumer,Action<uint,string,int,ulong?> mark)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||heldRoot is null||!ReferenceEquals(pair,nativeTable5Pair)||!heldRoot.NewHasInstalledOriginal701(owner)||
            !state.Data.C.IsKnown||state.Data.C.Value.KindAt0x00!=3||!state.Data.D.IsKnown||state.Data.C.Value!=state.Data.D.Value||!NewNative701QueueMatches())
            throw new InvalidOperationException("Actual popped command3/current/dequeued owner required.");
        var before=state.Queue.Capture();
        if(before.Count!=0||before.MutationVersion!=consumer.After.MutationVersion||before.RawHeadIndex!=consumer.After.RawHeadIndex)
            throw new InvalidOperationException("Same actual consumed FIFO version required.");
        //Original5b8826/3e decoding: low16 ID; signed SAR16 then byte mask for level.
        int packed=state.Data.C.Value.OperandAt0x0c,id=packed&0xffff,level=(packed>>16)&0xff;
        if(id!=701||level!=2)throw new NotSupportedException("Only actual original701/L2 admission is recovered.");
        if(revision>long.MaxValue-4)throw new OverflowException("Admission revisions exhausted before original prefix writes.");
        var steps=new List<NewNpc701AdmissionStep>(24);int? accumulation=null;int lookups=0;NewBorrowedSkill701? skill=null;
        void Mark(NewNpc701AdmissionStep s)
        {
            if(s.Operation=="AdmissionWrite"){pending=null;revision++;}
            steps.Add(s);mark(s.SourcePc,s.Operation,s.Offset,s.Bits);
        }
        var admitted=heldRoot.NewAdmitHeldOriginal701(owner,cache,id,level,Mark);
        NewOriginal701CurrentAdmissionObservation Stop(uint pc,string why)=>new(pc,why,admitted.SourceReturnValue,id,level,
            admitted.MetadataType,admitted.EffectiveLevel,admitted.DefaultSkill,accumulation,lookups,skill,before,state.Queue.Capture(),NewNative701QueueMatches(),steps.ToArray());
        if(!admitted.Supported||admitted.SourceReturnValue!=1)return Stop(admitted.BoundaryPc,admitted.Detail);
        Mark(new(0x5b88c9,"ObservedAdmissionReturn",-1,0,1));
        bool Read(uint pc,int offset,int width,out ulong raw)
        {if(!heldRoot.NewTryReadScalar(owner,offset,width,out raw))return false;Mark(new(pc,"Read",offset,width,raw));return true;}
        if(!Read(0x5b88f1,0x1c0+4*0x177,4,out var attr))return Stop(0x5b88f1,"Unknown actual accumulation177 after committed admission.");
        accumulation=unchecked((int)(uint)attr);
        if(accumulation.Value>0)return Stop(0x5b8903,"Positive original accumulation177 mutation/notification remains unsupported.");
        if(!Read(0x5b8a37,0x1388,2,out var currentId)||!Read(0x5b8a4c,0x138a,1,out var currentLevel))
            return Stop(0x5b8a37,"Unknown actual admitted current skill.");
        id=unchecked((short)currentId);level=unchecked((sbyte)currentLevel);
        //Source repeats both reads for the actual manager call: level first, then ID.
        if(!Read(0x5b8a63,0x138a,1,out currentLevel)||!Read(0x5b8a74,0x1388,2,out currentId))
            return Stop(0x5b8a63,"Unknown actual repeated cache-call operands.");
        int calledId=unchecked((short)currentId),calledLevel=unchecked((sbyte)currentLevel);
        if(calledId!=id||calledLevel!=level)throw new InvalidOperationException("Same held gate changed current admission operands.");
        lookups++;
        if(cache.NewGetOriginal(calledId,calledLevel,out skill)!=NewSkill701CacheResult.Reused||skill is null||!ReferenceEquals(skill,consumer.Skill))
            return Stop(0x5b8a9f,"Actual loaded cache identity unavailable after original admission.");
        Mark(new(0x5b8a93,"OriginalCacheReused",calledId,4,unchecked((uint)calledLevel)));
        return Stop(0x5b8ab3,"Actual5bfcb6 admitted current701/L2 and handler reused the same KSkill; target/action entry remains unsupported.");
    }
}
