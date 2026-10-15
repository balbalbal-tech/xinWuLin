namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private readonly Dictionary<int,TransferPreparation> incomingTransfers=new();
    private readonly Dictionary<NewMobileRuntimeHandle,TransferPreparation> outgoingTransfers=new();

    /// <summary>Opaque, exact target-root reservation. This grants no commit or
    /// Player/NPC mutation capability. Dispose only aborts this reservation.</summary>
    public sealed class TransferPreparation : IDisposable
    {
        internal readonly NewMobileRuntimeRegistry Source,Target;
        internal readonly NewMobileRuntimeHandle Handle;
        internal BoundedTransfer? CommitPreparation;
        internal FiniteWalkAuthority? SpatialAuthority;
        internal FiniteWalkAuthority.MetricSpatialTransfer? SpatialPreparation;
        public int TargetRootSlot {get;}
        internal TransferPreparation(NewMobileRuntimeRegistry source,NewMobileRuntimeHandle handle,NewMobileRuntimeRegistry target,int slot)
        {Source=source;Handle=handle;Target=target;TargetRootSlot=slot;}
        public void Dispose()=>Source.AbortTransfer(this);
    }

    /// <summary>Reserve target root capacity under the actual shared Player gate.
    /// Does not acquire another P, detach a lease, construct a root or change data.</summary>
    public TransferPreparation PrepareTransfer(NewMobileRuntimeHandle handle,NewMobileRuntimeRegistry target)
    {
        ArgumentNullException.ThrowIfNull(target);
        if(ReferenceEquals(this,target)||playerPoolState is null||!playerPoolState.Shared||
           !ReferenceEquals(playerPoolState,target.playerPoolState))
            throw new InvalidOperationException("Distinct registries in the same shared Player pool required");
        lock(gate)
        {
            var source=Resolve(handle);
            ObjectDisposedException.ThrowIf(target.disposed,target);
            if(outgoingTransfers.ContainsKey(source.Handle))throw new InvalidOperationException("Source already has a target reservation");
            int slot=target.FindAvailableRootSlot();
            var preparation=new TransferPreparation(this,source.Handle,target,slot);
            target.incomingTransfers.Add(slot,preparation);
            outgoingTransfers.Add(source.Handle,preparation);
            return preparation;
        }
    }

    public void AbortTransfer(TransferPreparation preparation)
    {
        ArgumentNullException.ThrowIfNull(preparation);
        if(!ReferenceEquals(preparation.Source,this))throw new InvalidOperationException("Exact source registry required");
        lock(gate)
        {
            if(preparation.SpatialPreparation is {} spatial)preparation.SpatialAuthority!.AbortMetricSpatialTransfer(spatial);
            // Identity, not an index/boolean, is the release authority. A stale
            // abort after retirement/disposal/reuse cannot release a newer token.
            if(outgoingTransfers.TryGetValue(preparation.Handle,out var outgoing)&&ReferenceEquals(outgoing,preparation))
                outgoingTransfers.Remove(preparation.Handle);
            if(preparation.Target.incomingTransfers.TryGetValue(preparation.TargetRootSlot,out var incoming)&&ReferenceEquals(incoming,preparation))
                preparation.Target.incomingTransfers.Remove(preparation.TargetRootSlot);
        }
    }
    private void CancelOutgoingTransfer(NewMobileRuntimeHandle handle)
    {if(outgoingTransfers.TryGetValue(handle,out var preparation))AbortTransfer(preparation);}
    private void CancelAllTransferReservations()
    {
        foreach(var preparation in outgoingTransfers.Values.ToArray())AbortTransfer(preparation);
        foreach(var preparation in incomingTransfers.Values.ToArray())preparation.Source.AbortTransfer(preparation);
    }
}
