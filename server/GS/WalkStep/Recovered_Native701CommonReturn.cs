using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewOriginal701CommonReturnObservation(uint SourceReturnPc,int SourceReturnValue,uint[] GlobalFrameReads,
    AiCommonFieldWrite[] Writes,RawQueueSnapshot Queue,bool SameRootAndQueue,bool ConsumerStopped);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701CommonEnabled,newOriginal701CommonFaulted;
        private NewOriginal701CommonReturnObservation? lastOriginal701Common;
        public void NewEnableOriginal701CommonCompletion()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(!newOriginal701CommandEnabled||newOriginal701CommonEnabled)
                    throw new InvalidOperationException("Fresh original701 command-production capability required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);newOriginal701CommonEnabled=true;
            }
        }
        public NewOriginal701CommonReturnObservation? InspectOriginal701CommonReturn()
        {lock(registry.gate){Live(false);return lastOriginal701Common;}}
        private AiCommonPrefixResult CompleteOriginal701Common(NativeExistingFacts s,NativeExistingFacts p,AiCommonPrefixResult selected,
            AiCommonPrefixGlobals globals,Action<IReadOnlyList<AiCommonFieldWrite>> apply)
        {
            if(selected.BoundaryPc!=0xe0a2c9||lastOriginal701Command is not{Disposition:NewOriginal701CommandDisposition.StoredLocally})return selected;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!Monitor.IsEntered(playerAuthority.NewSourceRegionGate)||lastOriginal701Common is not null||
                    !ReferenceEquals(s.Actor.Root,sourceRoot)||!ReferenceEquals(p.Actor.Root,playerRoot)||playerRetired||
                    sourceRoot.CurrentIdentityAt08!=s.Actor.Uid||playerRoot.CurrentIdentityAt08!=p.Actor.Uid||
                    !globals.FrameAtGlobal1C.IsKnown)throw new InvalidOperationException("Actual same-tick source/target ownership changed before common return.");
                ExactPool(sourceRoot);ExactPool(playerRoot);
                var queue=sourceAuthority.NewReadOriginal701PendingQueue(this,lastOriginal701Command);
                var reads=new List<uint>(3);var writes=new List<AiCommonFieldWrite>(4);
                void Write(uint pc,int offset,uint value){var w=new AiCommonFieldWrite(pc,offset,value);apply(new[]{w});writes.Add(w);}
                uint ReadGlobal(){uint f=globals.FrameAtGlobal1C.Value;reads.Add(f);return f;}
                //e0a2c9 handler returns1 ->e09505 true. Each global read remains
                //separate and is adapted to this accepted source-frame context.
                Write(0xe09512,0xf68,0);
                Write(0xe0952a,0xf20,ReadGlobal()); //e09523
                Write(0xe0953e,0xf1c,ReadGlobal()); //e09537
                Write(0xe09552,0xf60,ReadGlobal()); //e0954b
                var after=sourceAuthority.NewReadOriginal701PendingQueue(this,lastOriginal701Command);
                if(after.MutationVersion!=queue.MutationVersion)throw new InvalidOperationException("Common return mutated command FIFO.");
                var committed=writes.ToArray();
                lastOriginal701Common=new(0xe09b32,1,reads.ToArray(),committed,after,true,false);
                lastExisting=new(0xe09b32,p.Actor.Index,p.Actor.Uid,true,false,"Actual original701 handler returned1; common caller four writes completed.");
                if(lastChase is not null)lastChase=lastChase with{BoundaryPc=0xe09b32,PendingMember=null};
                return new(true,0xe09b32,"Original common loop returned1 after actual same-FIFO command production and four caller writes.",committed,null);
            }
            catch{newOriginal701CommonFaulted=true;throw;} //keep committed prefix, release-only
        }
        internal bool NewOriginal701AwaitingConsumer(FiniteWalkAuthority caller)
        {
            if(!newOriginal701CommonEnabled||lastOriginal701Common is null)return false;
            try
            {
                if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||lastOriginal701Command is null)
                    throw new InvalidOperationException("Exact native command consumer owner required.");
                var queue=caller.NewReadOriginal701PendingQueue(this,lastOriginal701Command);
                lastOriginal701Common=lastOriginal701Common with{Queue=queue,ConsumerStopped=true};return true;
            }
            catch{newOriginal701CommonFaulted=true;throw;}
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal RawQueueSnapshot NewReadOriginal701PendingQueue(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,NewOriginal701CommandObservation produced)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||!ReferenceEquals(nativeTable5Pair,pair)||heldRoot is null||produced.Disposition!=NewOriginal701CommandDisposition.StoredLocally||
            produced.Command is not{} command||!NewNative701QueueMatches())throw new InvalidOperationException("Actual pending original701 command ownership unavailable.");
        var q=state.Queue.Capture();
        if(q.Count!=1||q.Pending[0]!=command||q.MutationVersion!=produced.After.MutationVersion||q.RawHeadIndex!=produced.After.RawHeadIndex)
            throw new InvalidOperationException("Original701 pending command/FIFO identity changed.");
        return q;
    }
}
