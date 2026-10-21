using System.Security.Cryptography;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed record ChanyuanContact(string Token,string MovementSession,long Started,long Expires,
        MobilePlayerSenderLease Lease,MobileSelection Scope,object Runtime,object Creation,object Root,
        MetricPoint Player,Vector3f Teacher,MetricFacing Facing);
    // Independent exact teacher proof. No weapon-grant receipt or resolver is borrowed.
    private ChanyuanContact ResolveChanyuanContact(Peer peer,ChanyuanRuntimeSession session)
    {
        if(!Monitor.IsEntered(_gate)||!ChanyuanOwner(peer,out var scope)||!ReferenceEquals(scope,session.Scope)||
            scope.Map.MobileMapId!=25||!TumoIdle(scope)||ChanyuanBusyState(peer,scope)!=ChanyuanBusy.None)
            throw new InvalidOperationException("chanyuan_contact_owner_not_ready");
        var entry=_mobileOrdinaryMaps?.FindSource(MobileChanyuanContract.TeacherSourceUid)
            ??throw new InvalidOperationException("chanyuan_teacher_missing");
        var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
        var metric=scope.Registry.CaptureMetric(scope.Runtime!);
        var contact=new ChanyuanContact(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),TumoSessionFor(peer).Token,
            _time.GetTimestamp(),checked(Now+60000),scope.PlayerConnection!,scope,scope.Runtime!,
            entry.CreationIdentity,root.RootLifetime,metric.State.Position,npc.Position,metric.State.Facing);
        ValidateChanyuanContact(peer,session,contact,false);return contact;
    }
    private void ValidateChanyuanContact(Peer peer,ChanyuanRuntimeSession session,ChanyuanContact contact,bool requireHeld)
    {
        double age=_time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds;
        var scope=contact.Scope;
        if(!Monitor.IsEntered(_gate)||!double.IsFinite(age)||age<0||age>=60||!peer.ChanyuanAccepted||
            (requireHeld&&!ReferenceEquals(session.Contact,contact))||!ReferenceEquals(peer.MobileWorld,scope)||
            !ReferenceEquals(session.Scope,scope)||!ReferenceEquals(scope.PlayerConnection,contact.Lease)||contact.Lease.Retired||
            !ReferenceEquals(scope.Runtime,contact.Runtime)||!ReferenceEquals(session.Runtime,contact.Runtime)||
            scope.Map.MobileMapId!=25||contact.MovementSession!=TumoSessionFor(peer).Token)
            throw new InvalidOperationException("chanyuan_contact_stale");
        var entry=_mobileOrdinaryMaps?.FindSource(MobileChanyuanContract.TeacherSourceUid)
            ??throw new InvalidOperationException("chanyuan_teacher_missing");
        var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
        if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
            !ReferenceEquals(root.RootLifetime,contact.Root)||!ReferenceEquals(entry.CreationIdentity,contact.Creation)||
            !ReferenceEquals(npc.CreationIdentity,contact.Creation)||entry.LoadedWorld is not{IsRetired:false} world||world.Descriptor.MapId!=100||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||entry.Instance!=scope.Instance||npc.Instance!=scope.Instance||
            npc.Guid!=ObjGuid.Create(MobileChanyuanContract.TeacherSourceUid,10)||!scope.OrdinaryEntries.Contains(entry)||
            !scope.Knows(MobileChanyuanContract.TeacherSourceUid,contact.Creation)||npc.Position!=contact.Teacher)
            throw new InvalidOperationException("chanyuan_teacher_identity");
        var metric=scope.Registry.CaptureMetric(scope.Runtime!);var queue=scope.Registry.InspectMetricQueue(scope.Runtime!);
        var point=metric.State.Position;double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
        if(metric.Resources.Hp<=0||metric.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null||
            !scope.Registry.IsMetricSpatialTransferReady(scope.Runtime!)||point!=contact.Player||metric.State.Facing!=contact.Facing||
            !double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4||player.Position!=mirror||
            actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY)
            throw new InvalidOperationException("chanyuan_contact_position");
    }
    private bool ChanyuanContactCurrent(Peer peer,ChanyuanRuntimeSession session,ChanyuanContact contact)
    {
        try{ValidateChanyuanContact(peer,session,contact,true);return true;}
        catch(InvalidOperationException){return false;}
    }
}
