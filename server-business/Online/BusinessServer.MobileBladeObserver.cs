using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW sealed13 public bridge. Exact old35/v1 and GloveGroup/v2 remain;
    // the other nine definitions require explicit Complete/v3 at both peers.
    // the private owner state, receipt, inventory and random seeds never fan out.
    private bool MobileBladeObserverAdmission(Peer incoming)=>MobileBladeRootCombatEnabled&&incoming.BladeRootObserverAccepted&&
        _peers.Values.Where(p=>!ReferenceEquals(p,incoming)&&p.MobileWorld?.Runtime is not null).All(p=>p.BladeRootObserverAccepted&&BladeRootPeerAccepted(p));
    private sealed record BladeObserverRecipient(Peer Peer,MobileSelection Scope,MobilePlayerSenderLease Lease,MobileBladeObserverStart Start);
    private sealed class BladeObserverPublication(Peer source,MobileSelection scope,NewMobileRuntimeHandle runtime,object root,TumoCast cast)
    {
        internal readonly Peer Source=source;
        internal readonly MobileSelection Scope=scope;
        internal readonly NewMobileRuntimeHandle Runtime=runtime;
        internal readonly object Root=root;
        internal readonly TumoCast Cast=cast;
        internal readonly List<BladeObserverRecipient> Observers=[];
        internal bool ChannelPublished,CastPublished,FirstImpactLethalSkip;
        internal int ImpactCount;
    }
    private readonly Dictionary<long,BladeObserverPublication> _mobileBladeObservers=[];
    private readonly Dictionary<MobileSelection,long> _mobileBladeObserverCreations=[];
    private long _mobileBladeObserverNextCreation;
    private long BladeObserverCreation(MobileSelection scope)
    {
        if(!_mobileBladeObserverCreations.TryGetValue(scope,out long value))
            _mobileBladeObserverCreations.Add(scope,value=checked(++_mobileBladeObserverNextCreation));
        return value;
    }
    private bool CurrentBladeObserverSource(BladeObserverPublication held)=>MobileBladeRootCombatEnabled&&held.Source.BladeRootObserverAccepted&&
        (!MobileBladeObserverContract.RequiresGloveGroupCapability(held.Cast.Definition)||held.Source.BladeRootObserverGloveGroupAccepted)&&
        (!MobileBladeObserverContract.RequiresCompleteCapability(held.Cast.Definition)||held.Source.BladeRootObserverCompleteAccepted)&&
        (!MobileBladeObserverContract.RequiresBasicAttackCapability(held.Cast.Definition)||held.Source.BladeRootBasicAttackAccepted)&&
        (!MobileBladeObserverContract.RequiresBladeBasicAttackCapability(held.Cast.Definition)||held.Source.BladeRootBladeBasicAttackAccepted)&&
        (!MobileBladeObserverContract.RequiresGloveBasicAttackCapability(held.Cast.Definition)||held.Source.BladeRootGloveBasicAttackAccepted)&&
        (!MobileBladeObserverContract.RequiresStaffBasicAttackCapability(held.Cast.Definition)||held.Source.BladeRootStaffBasicAttackAccepted)&&
        TumoOwner(held.Source,out var source)&&ReferenceEquals(source,held.Scope)&&ReferenceEquals(source.Runtime,held.Runtime)&&
        ReferenceEquals(source.PlayerConnection,held.Cast.Lease)&&ReferenceEquals(source.Registry.Inspect(held.Runtime).RootLifetime,held.Root)&&
        TumoHeldTargetCurrent(source,held.Cast,true);
    private bool CurrentBladeObserverRecipient(BladeObserverPublication held,BladeObserverRecipient item)=>
        !ReferenceEquals(held.Source,item.Peer)&&item.Peer.BladeRootObserverAccepted&&BladeRootPeerAccepted(item.Peer)&&
        (!MobileBladeObserverContract.RequiresGloveGroupCapability(held.Cast.Definition)||item.Peer.BladeRootObserverGloveGroupAccepted)&&
        (!MobileBladeObserverContract.RequiresCompleteCapability(held.Cast.Definition)||item.Peer.BladeRootObserverCompleteAccepted)&&
        (!MobileBladeObserverContract.RequiresBasicAttackCapability(held.Cast.Definition)||item.Peer.BladeRootBasicAttackAccepted)&&
        (!MobileBladeObserverContract.RequiresBladeBasicAttackCapability(held.Cast.Definition)||item.Peer.BladeRootBladeBasicAttackAccepted)&&
        (!MobileBladeObserverContract.RequiresGloveBasicAttackCapability(held.Cast.Definition)||item.Peer.BladeRootGloveBasicAttackAccepted)&&
        (!MobileBladeObserverContract.RequiresStaffBasicAttackCapability(held.Cast.Definition)||item.Peer.BladeRootStaffBasicAttackAccepted)&&
        ReadyRemoteRecipient(item.Peer,out var scope)&&ReferenceEquals(scope,item.Scope)&&ReferenceEquals(scope.PlayerConnection,item.Lease)&&
        scope.Instance==held.Scope.Instance&&scope.Map.MobileMapId==8&&
        scope.KnownPlayers.TryGetValue(held.Scope.Character,out var known)&&ReferenceEquals(known,held.Scope)&&
        scope.OrdinaryEntries.Contains(held.Cast.Target)&&scope.Knows(held.Cast.Target.Subject.SourceNpcId,held.Cast.TargetCreation)&&
        TumoSessionFor(item.Peer).Token==item.Start.ObserverMovementSession;
    private void SendBladeObserverBatch(BladeObserverPublication held,Func<BladeObserverRecipient,MobilePacket[]> build)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("blade_observer_host_gate");
        if(!CurrentBladeObserverSource(held)){held.Observers.Clear();return;}
        foreach(var item in held.Observers.ToArray())
        {
            if(!CurrentBladeObserverRecipient(held,item)){held.Observers.Remove(item);continue;}
            var packets=build(item);
            if(packets.Length is <1 or >3||packets.Any(p=>p.Opcode is not(193 or 194 or 195 or 176 or 197 or MobileBladeObserverContract.Start or MobileBladeObserverContract.Impact)))
                throw new InvalidOperationException("blade_observer_public_batch_domain");
            var frames=packets.Select(p=>FrameCodec.Encode(p.Opcode,p.Payload)).ToArray();
            if(!item.Peer.EnqueueOrderedVisibleBatch(frames))held.Observers.Remove(item);
        }
    }
    private void BeginMobileBladeObserver(Peer peer,MobileSelection scope,TumoCast cast)
    {
        if(!MobileBladeRootCombatEnabled||!peer.BladeRootObserverAccepted||!MobileBladeObserverContract.IsDefinitionValid(cast.Definition)||MobileBladeObserverContract.RequiresGloveGroupCapability(cast.Definition)&&!peer.BladeRootObserverGloveGroupAccepted||
            MobileBladeObserverContract.RequiresCompleteCapability(cast.Definition)&&!peer.BladeRootObserverCompleteAccepted||
            MobileBladeObserverContract.RequiresBasicAttackCapability(cast.Definition)&&!peer.BladeRootBasicAttackAccepted||
            MobileBladeObserverContract.RequiresBladeBasicAttackCapability(cast.Definition)&&!peer.BladeRootBladeBasicAttackAccepted||
            MobileBladeObserverContract.RequiresGloveBasicAttackCapability(cast.Definition)&&!peer.BladeRootGloveBasicAttackAccepted||
            MobileBladeObserverContract.RequiresStaffBasicAttackCapability(cast.Definition)&&!peer.BladeRootStaffBasicAttackAccepted)return;
        if(_mobileBladeObservers.ContainsKey(peer.Id))throw new InvalidOperationException("blade_observer_unretired_root");
        if(!MobileBladeObserverContract.IsDefinitionValid(cast.Definition)||scope.Runtime is not{} runtime)return;
        var held=new BladeObserverPublication(peer,scope,runtime,scope.Registry.Inspect(runtime).RootLifetime,cast);
        if(!CurrentBladeObserverSource(held))return;
        string publication=Guid.NewGuid().ToString("N");long creation=BladeObserverCreation(scope);
        var health=cast.Target.Creature.Capture().ResourceState;
        foreach(var destination in _peers.Values)
        {
            if(ReferenceEquals(destination,peer)||!destination.BladeRootObserverAccepted||!TumoOwner(destination,out var observer)||observer.PlayerConnection is not{} lease)continue;
            var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.PolicyIdFor(cast.Definition),PolicyVersion=MobileBladeObserverContract.VersionFor(cast.Definition),
                PublicationId=publication,ObserverCharacterId=observer.Character,ObserverGeneration=checked((int)lease.CharacterGeneration),
                ObserverMovementSession=TumoSessionFor(destination).Token,MapId=checked((int)observer.Map.MobileMapId),RuntimeMode=AuthenticationRuntimeMode,
                CasterUid=scope.Character,CasterCharacterGeneration=checked((int)cast.Lease.CharacterGeneration),CasterCreationGeneration=creation,
                TargetSessionEpoch=_mobilePracticeWorldEpoch,TargetUid=cast.Target.Subject.SourceNpcId,TargetCreationGeneration=PracticeCreation(cast.TargetCreation),
                CastSerial=cast.Stage.SpellSerial,CastInstance=cast.Stage.InstanceId,Definition=cast.Definition,RegisteredTarget=cast.Receipt.RegisteredTarget,TargetHealth=cast.Receipt.TargetHealth,MaximumHp=health.MaxHp};
            var item=new BladeObserverRecipient(destination,observer,lease,start);
            if(MobileBladeObserverContract.IsStartValid(start)&&CurrentBladeObserverRecipient(held,item))held.Observers.Add(item);
        }
        if(held.Observers.Count==0)return;
        _mobileBladeObservers.Add(peer.Id,held);
        held.ChannelPublished=cast.ChannelSent;
        SendBladeObserverBatch(held,item=>cast.ChannelSent?
            [new(MobileBladeObserverContract.Start,WireJson.Encode(item.Start)),
             MobileWorldCodec.EncodeSpellStage(193,cast.Stage with{AnimationTime=cast.Definition.ChantMilliseconds}),
             MobileWorldCodec.EncodeSpellStage(194,cast.Stage with{AnimationTime=cast.Definition.ChannelMilliseconds})]:
            [new(MobileBladeObserverContract.Start,WireJson.Encode(item.Start)),
             MobileWorldCodec.EncodeSpellStage(193,cast.Stage with{AnimationTime=cast.Definition.ChantMilliseconds})]);
    }
    private void PublishMobileBladeObserverChannel(Peer peer,TumoCast cast)
    {
        if(!_mobileBladeObservers.TryGetValue(peer.Id,out var held))return;
        if(!ReferenceEquals(held.Cast,cast)||held.ChannelPublished||!cast.ChannelSent||held.CastPublished)
            throw new InvalidOperationException("blade_observer_channel_order");
        held.ChannelPublished=true;
        SendBladeObserverBatch(held,_=>[MobileWorldCodec.EncodeSpellStage(194,cast.Stage with{AnimationTime=cast.Definition.ChannelMilliseconds})]);
    }
    private void PublishMobileBladeObserverCast(Peer peer,TumoCast cast)
    {
        if(!_mobileBladeObservers.TryGetValue(peer.Id,out var held))return;
        if(!ReferenceEquals(held.Cast,cast)||!held.ChannelPublished||held.CastPublished)throw new InvalidOperationException("blade_observer_cast_order");
        held.CastPublished=true;
        SendBladeObserverBatch(held,_=>[MobileWorldCodec.EncodeSpellStage(195,cast.Stage with{AnimationTime=cast.Definition.CastMilliseconds})]);
    }
    private void PublishMobileBladeObserverImpact(Peer peer,TumoCast cast,MobileBladeRootImpactWitness witness,MobileUnitHurt hurt)
    {
        if(!_mobileBladeObservers.TryGetValue(peer.Id,out var held))return;
        if(!ReferenceEquals(held.Cast,cast)||(!held.CastPublished&&!MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition))||held.FirstImpactLethalSkip||
            witness.Ordinal!=held.ImpactCount+1||!MobileBladeRootCombatContract.MatchesImpactOrdinal(cast.Definition,witness.Ordinal))
            throw new InvalidOperationException("blade_observer_impact_order");
        held.ImpactCount=witness.Ordinal;
        held.FirstImpactLethalSkip=MobileBladeRootCombatContract.IsLethalPlanSkip(witness);
        SendBladeObserverBatch(held,item=>
        {
            var proof=new MobileBladeObserverImpact{PolicyId=item.Start.PolicyId,PolicyVersion=item.Start.PolicyVersion,
                PublicationId=item.Start.PublicationId,ObserverCharacterId=item.Start.ObserverCharacterId,ObserverGeneration=item.Start.ObserverGeneration,
                ObserverMovementSession=item.Start.ObserverMovementSession,MapId=item.Start.MapId,CasterUid=item.Start.CasterUid,
                CasterCreationGeneration=item.Start.CasterCreationGeneration,TargetSessionEpoch=item.Start.TargetSessionEpoch,Witness=witness};
            if(!MobileBladeObserverContract.IsImpactValid(proof,item.Start))throw new InvalidOperationException("blade_observer_impact_shape");
            return [new(MobileBladeObserverContract.Impact,WireJson.Encode(proof)),MobileWorldCodec.EncodeUnitHurt(hurt)];
        });
    }
    private void EndMobileBladeObserver(Peer peer,TumoCast cast,bool cancelled)
    {
        if(!_mobileBladeObservers.Remove(peer.Id,out var held))return;
        if(!ReferenceEquals(held.Cast,cast)||!cancelled&&(!held.CastPublished||(MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition)?
            !MobileBladeBasicAttackContract.IsCompletedImpactCount(held.ImpactCount):!MobileBladeRootCombatContract.IsImpactPlanComplete(cast.Definition,held.ImpactCount,held.FirstImpactLethalSkip))))throw new InvalidOperationException("blade_observer_stop_order");
        var actual=held.Scope.Registry.CaptureMetric(held.Runtime);
        var stage=cast.Stage;
        SendBladeObserverBatch(held,_=>[MobileWorldCodec.EncodeSpellStop(new(stage.Caster,MetricWire(actual.State.Position),stage.Direction,
            stage.InstanceId,stage.SpellId,stage.Level,stage.Target,stage.TargetPosition,stage.SpellSerial,0,cancelled,0))]);
    }
    private void RetireMobileBladeObserver(Peer peer)
    {
        foreach(var pair in _mobileBladeObservers.ToArray())
            if(ReferenceEquals(pair.Value.Source,peer))_mobileBladeObservers.Remove(pair.Key);
            else pair.Value.Observers.RemoveAll(item=>ReferenceEquals(item.Peer,peer));
        if(peer.MobileWorld is{} scope)_mobileBladeObserverCreations.Remove(scope);
        // Original83 and local scope retirement close held public identities.
    }
    private void PublishBladeObserverEquipmentTo(Peer peer,MobileSelection observer,MobileSelection source)
    {
        if(!MobileBladeRootCombatEnabled||!peer.BladeRootObserverAccepted||!ReadyRemoteRecipient(peer,out var actual)||!ReferenceEquals(actual,observer)||
            !observer.KnownPlayers.TryGetValue(source.Character,out var known)||!ReferenceEquals(known,source)||observer.Instance!=source.Instance)return;
        var sourcePeer=_peers.Values.SingleOrDefault(p=>ReferenceEquals(p.MobileWorld,source));
        if(sourcePeer is null||!sourcePeer.BladeRootObserverAccepted||!ReadyRemoteRecipient(sourcePeer,out var current)||!ReferenceEquals(current,source))return;
        SendMobile(peer,MobileWorldCodec.EncodeEquipmentReload(new(source.Hero,MobileTumoEquipmentPolicy.Equipped(_store.State,source.Character))));
    }
    private void PublishMobileBladeObserverEquipment(Peer sourcePeer,MobileSelection source)
    {
        if(!sourcePeer.BladeRootObserverAccepted)return;
        foreach(var peer in _peers.Values)
            if(!ReferenceEquals(peer,sourcePeer)&&peer.MobileWorld is{} observer)PublishBladeObserverEquipmentTo(peer,observer,source);
    }
}
