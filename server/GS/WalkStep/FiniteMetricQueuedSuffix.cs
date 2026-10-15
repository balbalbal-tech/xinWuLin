using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Called by QueueMetric only after actual FIFO store AND matching NEW ledger
    // bookkeeping. Failure retains both, allowing Registry to freeze coherently.
    private void ApplyMetricQueuedSuffix(ulong insertedToken,Func<uint> readSourceGlobalFrame)
    {
        if(!System.Threading.Monitor.IsEntered(state.Gate))throw new InvalidOperationException("Held queue gate required.");
        ArgumentNullException.ThrowIfNull(readSourceGlobalFrame);
        Enter();
        try
        {
            RequireLiveHeldBinding();state.AssertOwner(owner);
            if(metric is null||insertedToken!=metricToken||!metricLedger.TryGetValue(insertedToken,out var inserted)||
                inserted.InsertVersion!=state.Queue.MutationVersion||state.Queue.Count==0)
                throw new InvalidOperationException("Suffix requires exact just-stored FIFO/ledger insertion.");
            if(revision==long.MaxValue)throw new OverflowException("Queue suffix revision exhausted.");
            pending=null;revision++;
            new Recovered_QueuedCommandSuffix(new QueuedSuffixMemory(this),readSourceGlobalFrame).RunAfterSuccessfulStore(QueuedSuffixMemory.Address);
        }
        finally{busy=false;}
    }
    private sealed class QueuedSuffixMemory(FiniteWalkAuthority authority):IExternal_QueuedCommandSuffixMemory
    {
        internal const ulong Address=0x100000000; // private opaque facade, not native pointer
        public uint Read32(ulong address)
        {
            authority.AssertFiniteCommitOwner();
            int offset=address==Address+0x138?0x138:address==Address+0x1448?0x1448:throw new InvalidOperationException("Queued suffix read scope exceeded.");
            if(!authority.heldRoot!.NewTryReadScalar(authority.owner,offset,4,out ulong value))
                throw new InvalidOperationException("Unknown actual queued suffix field.");
            return checked((uint)value);
        }
        public void Write32(ulong address,uint value)
        {
            authority.AssertFiniteCommitOwner();
            if(address==Address+0x1448)authority.state.Data=authority.state.Data with{Flags1448=Known<int>.Of(unchecked((int)value))};
            else if(address==Address+0x18d8)authority.heldRoot!.NewWriteQueuedGlobalFrame18D8(authority.owner,value);
            else if(address==Address+0x18e4)authority.heldRoot!.NewWriteQueuedOwnerFrame18E4(authority.owner,value);
            else throw new InvalidOperationException("Queued suffix write scope exceeded.");
        }
    }
}
