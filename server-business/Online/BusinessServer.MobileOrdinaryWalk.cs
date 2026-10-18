using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.MobileRegionSampling;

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
    private void TryFaceMobileOrdinaryOwnerAfterStop(AcceptedCoreFrame frame)
    {
        if(!_mobileOrdinaryFacePending)return;
        _mobileOrdinaryFacePending=false; // One NEW gameplay attempt per actual stop event.
        if(!MobileNpcWalkDemoEnabled||_mobileOptions?.NpcFaceOwnerAfterStop!=true||MobileMap.MobileMapId!=25||
            _mobileOrdinaryCreature is not {Live:true} creature||_mobileOrdinarySubject is not{} subject)return;
        var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld is {Ready:true,OrdinaryCreatureMotion:true});
        if(peer?.MobileWorld is not {Runtime:{} runtime,PlayerConnection:{} lease} scope||!MobileAuthority(peer)||
            scope.Instance!=creature.Capture().Instance||!ReferenceEquals(scope.Sampler,_mobileSampler)||
            !TryValidateMobilePlayerSender(lease,out var targetPeer)||!ReferenceEquals(targetPeer,peer))return;
        // The real current Hero is resolved again after source command9's stamps.
        // No coordinates, target identity or direction are injected from a test sender.
        var changed=creature.FaceIdleTarget(frame,()=>
            ReferenceEquals(peer.MobileWorld,scope)&&MobileAuthority(peer)&&_mobileRegistry!.IsLive(runtime)&&
            TryValidateMobilePlayerSender(lease,out var current)&&ReferenceEquals(current,peer)
                ?_mobileRegistry.CaptureMetric(runtime):null);
        if(changed is null)return;
        if(changed.Move.IsMoving||!changed.Live||!ReferenceEquals(changed.CreationIdentity,creature.CreationIdentity)||
            !ReferenceEquals(changed.RegionOwner,_mobileOrdinaryRegionOwner)||subject.SourceNpcId!=changed.Configuration.SpawnId)
            throw new InvalidOperationException("ordinary_immediate_face_identity");
        // Original changed-only immediate9 -> PC27 opportunity. Explicit NEW64
        // bridge is bounded to idle, since the client64 consumer cancels a path.
        var writer=new PacketWriter();writer.Guid(changed.Guid);writer.Vec3(changed.Position);writer.Vec3(changed.Direction);
        var packet=new Packet(64,writer.ToArray());
        _mobileSampler!.VisitOrdinaryCommandReceivers(subject,receiver=>
        {
            var observer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex);
            if(observer is null||!MobileAuthority(observer)||observer.MobileWorld is not {Ready:true,CreatureKnown:true,OrdinaryCreatureMotion:true} destination||
                destination.Instance!=changed.Instance||!ReferenceEquals(destination.Sampler,_mobileSampler)||destination.PlayerConnection is not{} sender||sender.Link!=receiver.Link)return;
            if(!TryValidateMobilePlayerSender(sender,out var recipient)||!ReferenceEquals(recipient,observer))return;
            SendMobile(observer,packet);
        });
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
        if(notice.CommandKind==1&&_mobileOptions?.NpcFaceOwnerAfterStop==true)_mobileOrdinaryFacePending=true;
        _mobileSampler!.VisitOrdinaryCommandReceivers(subject,receiver=>
        {
            var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex);
            if(peer is null||!MobileAuthority(peer)||peer.MobileWorld is not{Ready:true,CreatureKnown:true,OrdinaryCreatureMotion:true} scope||
                scope.Instance!=notice.Instance||scope.PlayerConnection is not{} lease||lease.Link!=receiver.Link)return;
            if(!TryValidateMobilePlayerSender(lease,out var recipient)||!ReferenceEquals(recipient,peer))return;
            SendSourceWalkDemo(peer,packet,notice);
        });
    }
}
