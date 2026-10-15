using Jianxia2.BusinessScripts;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW synchronous Bounded test capability. No native event grant or legacy
    // AuthorizedBusinessNpcs membership is created. Never retain without resolving
    // again under the Host gate on every Open/Choose operation.
    private sealed record MobileNpcDialogueProof(MobilePlayerSenderLease PlayerLease,
        object Selection, object NpcCreation, object NpcRoot, New_SourceNpcScriptIdentity Script,
        ActorToken Actor, ObjGuid Target, InstGuid Instance, MetricPoint PlayerPosition,
        Vector3f NpcPosition)
    {
        internal bool SameInteractionOwner(MobileNpcDialogueProof other) =>
            ReferenceEquals(PlayerLease,other.PlayerLease) && ReferenceEquals(Selection,other.Selection) &&
            ReferenceEquals(NpcCreation,other.NpcCreation) && ReferenceEquals(NpcRoot,other.NpcRoot) &&
            ReferenceEquals(Script,other.Script) && Actor==other.Actor && Target==other.Target && Instance==other.Instance;
    }

    private MobileNpcDialogueProof ResolveMobileNpcDialogueTarget(Peer peer,ObjGuid guid)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_dialogue_gate_required");
        if(!MobileBoundedPortalLifetimeEnabled || guid!=ObjGuid.Create(24860,10) ||
            peer.MobileWorld is not {Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease} scope ||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer) || !scope.Registry.IsLive(runtime))
            throw new InvalidOperationException("mobile_dialogue_player_scope");
        var entry=_mobileOrdinaryMaps?.FindSource(guid.Uid)
            ??throw new InvalidOperationException("mobile_dialogue_npc_missing");
        var npc=entry.Creature.Capture();
        var root=entry.Creature.InspectRuntime();
        var script=entry.SourceScript;
        if(!npc.Live || npc.IsDead || !root.Live || root.IsDead || !root.PoolResolvesSame ||
            entry.LoadedWorld is not {IsRetired:false} world || world.Descriptor.MapId!=100 ||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry) || entry.Instance!=scope.Instance ||
            npc.Instance!=scope.Instance || npc.Guid!=guid || !scope.OrdinaryEntries.Contains(entry) ||
            !scope.Knows(guid.Uid,entry.CreationIdentity) ||
            !ReferenceEquals(npc.CreationIdentity,entry.CreationIdentity) ||
            script is null || !ReferenceEquals(script.CreationIdentity,entry.CreationIdentity) ||
            script.SourceMap!=100 || script.SourceScriptX!=1607 || script.SourceScriptY!=2970 ||
            script.ScriptPath!=@"\script\中原二区\成都\npc\收耕学习.lua")
            throw new InvalidOperationException("mobile_dialogue_npc_identity");
        var player=scope.Registry.CaptureMetric(runtime);
        var queue=scope.Registry.InspectMetricQueue(runtime);
        // Repeated execution retains the completed current token. It is not an
        // active-motion flag; both natural completion and opcode49 stop may keep it.
        if(player.State.Moving || queue.PendingCount!=0 || queue.RouteToken is not null || player.Resources.Hp<=0)
            throw new InvalidOperationException("mobile_dialogue_player_not_idle");
        var point=player.State.Position;
        double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;
        // Explicit NEW 2-mobile-metre admission radius, not recovered GS distance.
        if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)
            throw new InvalidOperationException("mobile_dialogue_out_of_range");
        var actor=new ActorToken(scope.Character,_store.State.Gameplay.Actors[scope.Character].Generation);
        var state=_npc.ActorSnapshot(actor);
        var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
        if(state.Map!=mirror.Map || state.X!=mirror.ScriptX || state.Y!=mirror.ScriptY)
            throw new InvalidOperationException("mobile_dialogue_actor_mirror_mismatch");
        return new(lease,scope,entry.CreationIdentity,root.RootLifetime,script,actor,guid,scope.Instance,point,npc.Position);
    }
}
