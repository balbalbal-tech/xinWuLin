using Jianxia2.MobileMetric;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Explicit NEW finite network relocation. No native case13/event success
    // receipt is fabricated; unsupported gameplay phases are not executed.
    public sealed class BoundedTransfer : IDisposable
    {
        internal readonly TransferPreparation Reservation;
        internal readonly NewMobileRuntimeHandle Destination;
        internal readonly object? PreviousConnection;
        internal readonly object SourcePlayer,PreparedPlayer,PreparedEntry;
        internal BoundedTransfer(TransferPreparation reservation,NewMobileRuntimeHandle destination,object? connection,object sourcePlayer,object player,object entry)
        {Reservation=reservation;Destination=destination;PreviousConnection=connection;SourcePlayer=sourcePlayer;PreparedPlayer=player;PreparedEntry=entry;}
        public void Dispose()=>Reservation.Dispose();
    }
    public BoundedTransfer PrepareBoundedTransfer(NewMobileRuntimeHandle handle,NewMobileRuntimeRegistry target,
        NewMobileAdmissionInput input,MetricPoint destination,MetricFacing facing,uint speedEpoch)
    {
        ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(target);
        lock(gate)
        {
            var e=Resolve(handle);
            if(input.AccountId!=handle.Input.AccountId||input.CharacterId!=handle.Input.CharacterId||
               input.CharacterGeneration!=handle.Input.CharacterGeneration||input.PeerId!=handle.Input.PeerId||
               input.SelectionEpoch<=handle.Input.SelectionEpoch||input.SelectionEpoch<1||
               target.navigation is null||!MetricProjection.TryBusinessMirror(destination,target.navigation.Map,out var mirror)||
               input.XQ16!=mirror.XQ16||input.YQ16!=mirror.YQ16)
                throw new InvalidOperationException("Exact same-character destination admission required");
            var current=e.Authority.CaptureMetricOwned();
            if(input.Hp!=current.Resources.Hp||input.MaxHp!=current.Resources.MaxHp)
                throw new InvalidOperationException("Transfer cannot replace actual resource state");
            var reservation=PrepareTransfer(handle,target);
            try
            {
                long generation=checked(target.slotGenerations[reservation.TargetRootSlot]+1);
                var next=new NewMobileRuntimeHandle(target,input,reservation.TargetRootSlot,generation,e.Entity.SourceId);
                e.Entity.ValidateTransferRegistration(handle,next);
                var spatial=e.Authority.PrepareMetricSpatialTransfer(target.navigation,destination,facing,checked((ulong)input.SelectionEpoch),speedEpoch,target.sourceWorldOwner);
                reservation.SpatialAuthority=e.Authority;reservation.SpatialPreparation=spatial;
                var replacement=new Player(e.Player,true);
                var moved=new Entry(next,e.Root,replacement,e.PlayerPoolIndex,e.NpcPoolIndex,e.Reservation,e.NpcReservation,
                    e.Region,e.Authority,e.Topology,e.Entity,e.FifoIdentityToken){LastFrame=e.LastFrame};
                var prepared=new BoundedTransfer(reservation,next,e.Player.ConnectionRegistration,e.Player,replacement,moved);
                reservation.CommitPreparation=prepared;return prepared;
            }
            catch {AbortTransfer(reservation);throw;}
        }
    }
    private Entry ValidateBoundedTransferCore(BoundedTransfer preparation,bool connectionMustBeUnbound)
    {
        ArgumentNullException.ThrowIfNull(preparation);
        var reservation=preparation.Reservation;var target=reservation.Target;
        if(!ReferenceEquals(reservation.CommitPreparation,preparation)||!ReferenceEquals(reservation.Source,this)||!ReferenceEquals(playerPoolState,target.playerPoolState)||
           target.disposed||!outgoingTransfers.TryGetValue(reservation.Handle,out var outgoing)||!ReferenceEquals(outgoing,reservation)||
           !target.incomingTransfers.TryGetValue(reservation.TargetRootSlot,out var incoming)||!ReferenceEquals(incoming,reservation))
            throw new InvalidOperationException("Exact current source and target reservation required");
        var e=Resolve(reservation.Handle);
        int slot=reservation.TargetRootSlot;
        if(target.roots[slot] is not null||target.rootSlots[slot] is not null||preparation.Destination.SlotGeneration!=checked(target.slotGenerations[slot]+1)||
           !ReferenceEquals(e.Authority,reservation.SpatialAuthority)||reservation.SpatialPreparation is null)
            throw new InvalidOperationException("Destination registration changed");
        if(connectionMustBeUnbound ? e.Player.ConnectionRegistration is not null : !ReferenceEquals(e.Player.ConnectionRegistration,preparation.PreviousConnection))
            throw new InvalidOperationException("Exact retired source connection required at commit");
        if(preparation.PreparedPlayer is not Player replacement||preparation.PreparedEntry is not Entry moved||
           !ReferenceEquals(moved.Handle,preparation.Destination)||!ReferenceEquals(moved.Player,replacement)||
           !ReferenceEquals(moved.Entity,e.Entity)||!ReferenceEquals(moved.Reservation,e.Reservation)||!ReferenceEquals(moved.NpcReservation,e.NpcReservation)||
           !ReferenceEquals(e.Player,preparation.SourcePlayer))throw new InvalidOperationException("Source wrapper changed");
        replacement.ValidateReplacement(e.Player,connectionMustBeUnbound);
        playerPoolState!.ValidateTransfer(e.Reservation!,this,target,e.Player);
        playerPoolState.AvatarNpcs.ValidateTransfer(e.NpcReservation!,this,target,e.Root);
        e.Entity.ValidateTransferRegistration(e.Handle,preparation.Destination);
        e.Authority.ValidateMetricSpatialTransfer(reservation.SpatialPreparation);
        return e;
    }
    public void ValidateBoundedTransfer(BoundedTransfer preparation)
    {lock(gate){_=ValidateBoundedTransferCore(preparation,false);}}

    /// <summary>Commit only after retiring the old external connection under the
    /// Host gate. Returned target is unpublished and has no connection/callback.</summary>
    public NewMobileRuntimeHandle CommitBoundedTransfer(BoundedTransfer preparation)
    {
        lock(gate)
        {
            ArgumentNullException.ThrowIfNull(preparation);
            var source=Resolve(preparation.Reservation.Handle);
            lock(source.Authority.MetricTransferGate)
            {
            var e=ValidateBoundedTransferCore(preparation,true);
            var reservation=preparation.Reservation;var target=reservation.Target;var next=preparation.Destination;
            // All input, lifetime and target-resource checks precede irreversible
            // lease replacement. No external callback runs in this commit section.
            e.Authority.CommitMetricSpatialTransfer(reservation.SpatialPreparation!);
            var replacement=(Player)preparation.PreparedPlayer;var moved=(Entry)preparation.PreparedEntry;
            replacement.CommitReplacement(e.Player);
            playerPoolState!.CommitValidatedTransfer(e.Reservation!,target,replacement);
            playerPoolState.AvatarNpcs.CommitValidatedTransfer(e.NpcReservation!,target);
            e.Entity.CommitTransferRegistration(e.Handle,next);
            e.Published=false;e.Frozen=true;
            roots[e.RootSlot]=null;rootSlots[e.RootSlot]=null;
            target.roots[next.Slot]=moved;target.rootSlots[next.Slot]=e.Root;target.slotGenerations[next.Slot]=next.SlotGeneration;
            AbortTransfer(reservation); // committed spatial plan is no longer pending
            return next;
            }
        }
    }
}
