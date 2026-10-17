using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.NativeSkill701;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public readonly record struct NewOriginal701ConsumerStep(uint SourcePc,string Operation,int Offset,ulong? Bits);
public sealed record NewOriginal701ConsumerObservation(uint BoundaryPc,string Detail,bool ReadinessReturned,bool Popped,
    int CacheLookups,NewBorrowedSkill701? Skill,int? HeaderSelector26,int? PlayerPoolIndex,bool? PlayerNull,
    RawQueueSnapshot Before,RawQueueSnapshot After,bool RootQueueMatches,NewOriginal701ConsumerStep[] Steps);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701ConsumerEnabled,newOriginal701ConsumerAttempted,newOriginal701ConsumerFaulted;
        private NewOriginal701ConsumerObservation? lastOriginal701Consumer;
        public void NewEnableOriginal701ConsumerPrefix()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(!newOriginal701CommonEnabled||newOriginal701ConsumerEnabled||newOriginalSkillCache is null)
                    throw new InvalidOperationException("Fresh original701 common-completion capability required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);newOriginal701ConsumerEnabled=true;
            }
        }
        public NewOriginal701ConsumerObservation? InspectOriginal701Consumer()
        {lock(registry.gate){Live(false);return lastOriginal701Consumer;}}
        internal bool NewTryOriginal701ConsumerPrefix(FiniteWalkAuthority caller,ReachedCommandBoundary reached,AcceptedCoreFrame frame,
            Action<uint,string,int,ulong?> mark,out NewOriginal701ConsumerObservation result)
        {
            result=null!;if(!newOriginal701ConsumerEnabled||lastOriginal701Common is null)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||newOriginal701ConsumerAttempted||
                    newOriginalSkillCache is null||lastOriginal701Command is null||lastOriginal701Common.SourceReturnValue!=1)
                    throw new InvalidOperationException("Same actual single-use native consumer owner required.");
                ExactPool(sourceRoot);newOriginal701ConsumerAttempted=true;
                result=lastOriginal701Consumer=caller.NewContinueOriginal701Consumer(this,newOriginalSkillCache,lastOriginal701Command,reached,frame,mark);return true;
            }
            catch{newOriginal701ConsumerFaulted=true;throw;} //retain copy/pop prefix; no rollback or requeue
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701ConsumerObservation NewContinueOriginal701Consumer(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOwnedSkill701Cache cache,NewOriginal701CommandObservation produced,ReachedCommandBoundary reached,AcceptedCoreFrame frame,
        Action<uint,string,int,ulong?> mark)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||heldRoot is null||!ReferenceEquals(pair,nativeTable5Pair)||!heldRoot.NewHasInstalledOriginal701(owner))
            throw new InvalidOperationException("Actual installed701 native command owner required.");
        var before=NewReadOriginal701PendingQueue(pair,produced);
        reached.Consume(owner,state,frame); //actual same heartbeat invocation; no caller-provided attestation
        var steps=new List<NewOriginal701ConsumerStep>(28);bool ready=false,popped=false;int lookups=0;
        NewBorrowedSkill701? skill=null;int? header=null,playerIndex=null;bool? playerNull=null;
        void Mark(uint pc,string op,int offset=-1,ulong? bits=null){steps.Add(new(pc,op,offset,bits));mark(pc,op,offset,bits);}
        NewOriginal701ConsumerObservation Stop(uint pc,string why)=>new(pc,why,ready,popped,lookups,skill,header,playerIndex,playerNull,before,state.Queue.Capture(),NewNative701QueueMatches(),steps.ToArray());
        bool Read(uint pc,int at,int width,out int v)
        {v=0;if(!heldRoot.NewTryReadScalar(owner,at,width,out var raw))return false;v=unchecked((int)(uint)raw);Mark(pc,"Read",at,raw);return true;}
        if(!state.Queue.Recovered_TryPeekRaw(out var command)||command!=produced.Command)
            throw new InvalidOperationException("Actual peek differs from produced FIFO head.");
        Mark(0x5af3e6,"Peek",0x144c,unchecked((uint)command.KindAt0x00));
        if(command.KindAt0x00!=3)return Stop(0x5ae9ff,"Only the actual produced command3 readiness path is closed.");
        //5ae9ee command3 skips8/9,18,24/25. Read selected metadata before kind/action dispatch.
        int id=command.OperandAt0x0c&0xffff;
        if(!cache.NewTryReadOriginalType(id,out int index,out int type))return Stop(0x5aeb4e,"Actual selected metadata outside original701 domain.");
        Mark(0x5aeb4e,"OriginalTypeLookup",index,unchecked((uint)type));
        if(type==20)return Stop(0x5aeb58,"Type20/A8 readiness cancellation remains unsupported.");
        if(!Read(0x5aeba6,0x15c,4,out int kind))return Stop(0x5aeba6,"Unknown actual kind15C.");
        if(kind==7)return Stop(0x5aebb5,"Kind7 linked owner-control readiness remains unsupported.");
        if(!Read(0x5aece7,0x140,4,out int action))return Stop(0x5aece7,"Unknown actual action140.");
        if(action!=0)return Stop(0x5aeced,"Only original action0 readiness jump-table entry is admitted.");
        Mark(0x5aed18,"OriginalActionJump",0x1387790,0x5af2e1);
        //5af2f9 is signed SAR16, without the other branch's byte mask.
        int level=command.OperandAt0x0c>>16;
        if(id!=701||level!=2)return Stop(0x5af31f,"Exact original701/L2 cache request required.");
        lookups++;var loaded=cache.NewGetOriginal(id,level,out skill);
        if(loaded!=NewSkill701CacheResult.Reused||skill is null)
            return Stop(0x5af328,"Actual already-loaded KSkill cache identity unavailable.");
        Mark(0x5af31f,"OriginalCacheReused",id,unchecked((uint)level));
        //virtual+10 selector26 ->6b13e4 actual header8+26*4 (ExtraSeries).
        if(!skill.NewTryReadKnownInt32(0x70,out int extra))return Stop(0x5af349,"Unknown actual KSkill header selector26.");
        header=extra;Mark(0x5af349,"OriginalHeaderSelector",0x70,unchecked((uint)extra));
        if((extra&4)!=0)return Stop(0x5af362,"Original special readiness callback/cancellation remains unsupported before pop.");
        ready=true;Mark(0x5af3c0,"ReadinessReturned1");
        if(revision>long.MaxValue-8||state.Queue.MutationVersion==long.MaxValue)throw new OverflowException("Consumer revisions exhausted before current copy/pop.");
        if(!state.Data.C.IsKnown||!state.Data.D.IsKnown)throw new InvalidOperationException("Actual source-known current/dequeued command records required for ordered qword copies.");
        void CopyQword(bool current,int word,uint pc,int offset)
        {
            var old=current?state.Data.C.Value:state.Data.D.Value;
            var next=word switch{
                0=>old with{KindAt0x00=command.KindAt0x00,OperandAt0x04=command.OperandAt0x04},
                1=>old with{OperandAt0x08=command.OperandAt0x08,OperandAt0x0c=command.OperandAt0x0c},
                2=>old with{OperandAt0x10=command.OperandAt0x10,OperandAt0x14=command.OperandAt0x14},
                _=>throw new InvalidOperationException("Source command qword outside scope.")};
            state.Data=current?state.Data with{C=Known<Recovered_RawNpcCommand>.Of(next)}:state.Data with{D=Known<Recovered_RawNpcCommand>.Of(next)};
            pending=null;revision++;
            int lo=word==0?command.KindAt0x00:word==1?command.OperandAt0x08:command.OperandAt0x10;
            int hi=word==0?command.OperandAt0x04:word==1?command.OperandAt0x0c:command.OperandAt0x14;
            ulong bits=unchecked((uint)lo)|((ulong)unchecked((uint)hi)<<32);Mark(pc,current?"CurrentQwordCopy":"DequeuedQwordCopy",offset,bits);
            if(!heldRoot.NewTryReadScalar(owner,offset,8,out var actual)||actual!=bits)throw new InvalidOperationException("Actual command copy lost held-view agreement.");
        }
        CopyQword(true,0,0x5af42c,0x12f0);CopyQword(true,1,0x5af437,0x12f8);CopyQword(true,2,0x5af442,0x1300);
        if(!state.Queue.Recovered_TryPopRaw(out var removed)||removed!=command)throw new InvalidOperationException("Actual FIFO changed before original pop.");
        popped=true;pending=null;revision++;Mark(0x5af456,"Pop",0x144c);
        CopyQword(false,0,0x5af46a,0x1308);CopyQword(false,1,0x5af478,0x1310);CopyQword(false,2,0x5af486,0x1318);
        state.Data=state.Data with{DispatchFlag158=Known<byte>.Of(0)};pending=null;revision++;Mark(0x5ae455,"Write",0x158,0);
        if(!Read(0x5ae485,0x12f0,4,out int currentKind)||currentKind!=3)throw new InvalidOperationException("Actual copied command3 changed before dispatch.");
        Mark(0x5ae4b6,"OriginalCommandJump",0x1387714,0x5ae4e0);
        if(!Read(0x5ae4e4,0x15c,4,out kind))return Stop(0x5ae4e4,"Unknown actual dispatch kind15C.");
        if(kind==13)return Stop(0x5ae4ef,"Kind13/template5 dispatch guard remains unsupported after pop.");
        Mark(0x5ae51b,"EnteredOriginalSkillHandler",-1,0x5b880c);
        if(!Read(0x5b8826,0x12fc,4,out int packed)||packed!=command.OperandAt0x0c)throw new InvalidOperationException("Actual current packed skill changed.");
        //5ffb94 returns null directly for actual138 flags lacking200; no synthetic player.
        if(!Read(0x4b9efa,0x138,4,out int flags))return Stop(0x5ffba7,"Unknown actual Player classification flags.");
        if((flags&0x200)!=0)return Stop(0x5ffbb5,"Actual non-null Player restriction branch remains unsupported.");
        playerNull=true;Mark(0x5ffbd9,"OriginalNullPlayerReturn");
        return Stop(0x5b88c4,"Actual readiness/cache read, FIFO pop and command3 dispatch completed; stop before original5bfcb6 skill admission/current-skill installation.");
    }
}
