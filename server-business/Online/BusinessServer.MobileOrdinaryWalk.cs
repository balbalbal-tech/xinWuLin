using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private void PublishMobileOrdinaryPathSample(Peer peer,MobileSelection scope,New_CanonicalCreatureState.Snapshot current)
    {
        // Called only by the already-qualified 6ce986 -> 64a1ae sample, before
        // NPC update. PC25 has position/direction, no mobile path cursor: the
        // index below is the same actual metric snapshot's explicit NEW bridge.
        if(!MobileNpcWalkDemoEnabled||!current.Move.IsMoving)return;
        if(!Monitor.IsEntered(_gate)||!ReferenceEquals(peer.MobileWorld,scope)||!scope.CreatureKnown||
            !scope.OrdinaryCreatureMotion||!current.Live||current.Instance!=scope.Instance||
            !ReferenceEquals(current.RegionOwner,_mobileOrdinaryRegionOwner)||
            !ReferenceEquals(current.CreationIdentity,_mobileOrdinaryCreature?.CreationIdentity))
            throw new InvalidOperationException("ordinary_path_sample_identity");
        if(scope.PlayerConnection is not{} lease||!TryValidateMobilePlayerSender(lease,out var recipient)||!ReferenceEquals(recipient,peer))return;
        var writer=new PacketWriter();writer.Guid(current.Guid);writer.Vec3(current.Position);
        writer.Vec3(current.Direction);writer.U32(current.Move.MovePathIndex);
        SendMobile(peer,new Packet(216,writer.ToArray()));
    }
    private void PublishMobileOrdinaryWalk(New_CanonicalCreatureState.WalkNotice notice)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("ordinary_walk_host_gate");
        if(!MobileNpcWalkDemoEnabled||!ReferenceEquals(_mobileOrdinaryCreature,notice.Owner)||!notice.Owner.Live||
            !ReferenceEquals(notice.CreationIdentity,notice.Owner.CreationIdentity)||
            !ReferenceEquals(_mobileOrdinaryRegionOwner,notice.RegionOwner)||_mobileOrdinarySubject is not{} subject||
            subject.SourceNpcId!=notice.Snapshot.State.Lifetime.Character||MobileMap.MobileMapId!=25)
            throw new InvalidOperationException("ordinary_walk_current_owner");
        var state=notice.Snapshot.State;
        if(notice.CommandKind is not (1 or 2) || state.Moving!=(notice.CommandKind==2) || state.Facing.X!=-1||state.Facing.Z!=0)throw new InvalidOperationException("ordinary_walk_demo_event_domain");
        // Source command2 success -> PC26 notification opportunity, before action.
        // Explicit NEW mobile215 payload bridge reads the actual metric path;
        // neither A99 nor native fixed1024 is interpreted as Unity speed.
        var writer=new PacketWriter();writer.Guid(notice.Guid);writer.Vec3(New_CanonicalCreatureState.Wire(state.Position));
        writer.Vec3(new(checked((float)state.Facing.X),0,checked((float)state.Facing.Z)));
        if(notice.CommandKind==2)
        {
            var move=New_CanonicalCreatureState.BuildMove(state);
            writer.Vec3(move.FacePosition);writer.Vec3(move.TargetPosition);
            writer.F32(move.KeepDistance);writer.U32(move.MovePathIndex);writer.U32(checked((uint)move.Points.Count));
            foreach(var point in move.Points)writer.Vec3(point);
        }
        // Queued command1 success has the same PC26 notification point. Its
        // mobile217 bridge uses the already-committed stop position/direction;
        // queue insertion and natural arrival never call this sender.
        var packet=new Packet(notice.CommandKind==2?(ushort)215:(ushort)217,writer.ToArray());
        _mobileSampler!.VisitOrdinaryCommandReceivers(subject,receiver=>
        {
            var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex);
            if(peer is null||!MobileAuthority(peer)||peer.MobileWorld is not{Ready:true,CreatureKnown:true,OrdinaryCreatureMotion:true} scope||
                scope.Instance!=notice.Instance||scope.PlayerConnection is not{} lease||lease.Link!=receiver.Link)return;
            if(!TryValidateMobilePlayerSender(lease,out var recipient)||!ReferenceEquals(recipient,peer))return;
            SendMobile(peer,packet);
        });
    }
}
