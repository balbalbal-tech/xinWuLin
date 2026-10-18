using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW exact-known same-instance audience. The original35 broadcast producer
    // is not recovered (nor36/46); neither the417 audience nor this bridge is full GS AOI.
    private bool MobileRemoteCombatPreviewEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableRemoteCombatPreview==true;
    private bool MobileRemoteCombatJiayePreviewEnabled=>MobileRemoteCombatPreviewEnabled&&_mobileOptions?.EnableRemoteCombatJiayePreview==true;
    private bool MobileRemoteCombatFuhuPreviewEnabled=>MobileRemoteCombatPreviewEnabled&&_mobileOptions?.EnableRemoteCombatFuhuPreview==true;
    private static int RemoteCombatRootSkill(uint display)=>display switch{11069=>35,11070=>36,11046=>46,_=>0};
    private static int RemoteCombatImpactLimit(uint display)=>display==11046?1:2;
    private static uint RemoteCombatStageDuration(uint display,ushort opcode)=>display switch
    {11069=>MobileLuohanTiming.Stage(opcode,0).AnimationTimeMs,11070=>MobileJiayeTiming.Stage(opcode,0).AnimationTimeMs,
        11046=>MobileFuhuTiming.Stage(opcode,0).AnimationTimeMs,_=>throw new InvalidOperationException("remote_combat_skill_domain")};
    private bool RemoteCombatSourceTiming(Peer source,int root)=>root switch
    {35=>MobileLuohanTimingFor(source),36=>MobileRemoteCombatJiayePreviewEnabled&&MobileJiayeTimingFor(source),
        46=>MobileRemoteCombatFuhuPreviewEnabled&&MobileFuhuTimingFor(source),_=>false};
    private sealed record RemoteCombatObserver(Peer Peer,MobileSelection Scope,MobilePlayerSenderLease Lease);
    private sealed class RemoteCombatPublication(Peer source,MobileSelection scope,NewMobileRuntimeHandle runtime,
        object root,PracticeCastContext context,MobileSpellStage stage,List<RemoteCombatObserver> observers)
    {
        internal readonly Peer Source=source;
        internal readonly MobileSelection Scope=scope;
        internal readonly NewMobileRuntimeHandle Runtime=runtime;
        internal readonly object Root=root;
        internal readonly PracticeCastContext Context=context;
        internal readonly MobileSpellStage Stage=stage;
        internal readonly List<RemoteCombatObserver> Observers=observers;
        internal bool CastPublished;
        internal int NextImpact;
    }
    private readonly Dictionary<uint,RemoteCombatPublication> _mobileRemoteCombat=[];

    private bool CurrentRemoteCombatSource(RemoteCombatPublication held)
    {
        if(!ReadyRemoteRecipient(held.Source,out var source)||!ReferenceEquals(source,held.Scope)||
            !ReferenceEquals(source.PlayerConnection,held.Context.Lease)||!ReferenceEquals(source.Runtime,held.Runtime)||
            !ReferenceEquals(source.Registry.Inspect(held.Runtime).RootLifetime,held.Root))return false;
        var target=_mobileOrdinaryMaps?.FindSource(held.Stage.Target.Uid);
        return target is not null&&target.Instance==source.Instance&&ReferenceEquals(target.CreationIdentity,held.Context.Creation)&&
            source.OrdinaryEntries.Contains(target)&&source.Knows(held.Stage.Target.Uid,held.Context.Creation);
    }
    private bool CurrentRemoteCombatObserver(RemoteCombatPublication held,RemoteCombatObserver observer)
    {
        if(ReferenceEquals(observer.Peer,held.Source)||!observer.Peer.RemoteCombatPreviewAccepted||
            held.Stage.SpellId==11070&&!observer.Peer.RemoteCombatJiayePreviewAccepted||
            held.Stage.SpellId==11046&&!observer.Peer.RemoteCombatFuhuPreviewAccepted||
            !ReadyRemoteRecipient(observer.Peer,out var scope)||!ReferenceEquals(scope,observer.Scope)||
            !ReferenceEquals(scope.PlayerConnection,observer.Lease)||scope.Instance!=held.Scope.Instance||
            !scope.KnownPlayers.TryGetValue(held.Scope.Character,out var known)||!ReferenceEquals(known,held.Scope))return false;
        var target=_mobileOrdinaryMaps?.FindSource(held.Stage.Target.Uid);
        return target is not null&&ReferenceEquals(target.CreationIdentity,held.Context.Creation)&&
            scope.OrdinaryEntries.Contains(target)&&scope.Knows(held.Stage.Target.Uid,held.Context.Creation);
    }
    private void SendRemoteCombatBatch(RemoteCombatPublication held,params MobilePacket[] packets)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("remote_combat_host_gate");
        if(!CurrentRemoteCombatSource(held)){held.Observers.Clear();return;}
        // Validate/encode the complete bounded public group before any queue write.
        if(packets.Length is <1 or >2||packets.Any(p=>p.Opcode is not (193 or 194 or 195 or 176 or 197)))
            throw new InvalidOperationException("remote_combat_public_batch_domain");
        var frames=packets.Select(p=>FrameCodec.Encode(p.Opcode,p.Payload)).ToArray();
        foreach(var observer in held.Observers.ToArray())
            if(!CurrentRemoteCombatObserver(held,observer)||!observer.Peer.EnqueueOrderedVisibleBatch(frames))
                held.Observers.Remove(observer);
    }
    private void CloseRemoteCombatObservers(RemoteCombatPublication held)
    {
        // Do not cancel or roll back the caster's already accepted source action.
        foreach(var observer in held.Observers)observer.Peer.Close(MobileCloseReason.InternalException);
        held.Observers.Clear();
    }
    private void BeginMobileRemoteCombat(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root,MobileSpellStage stage)
    {
        if(!MobileRemoteCombatPreviewEnabled||!RemoteCombatSourceTiming(peer,MobilePracticeSkillPolicy.RootSkill(root)))return;
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("remote_combat_host_gate");
        uint id=context.Lease.Character;
        // An unexpected stale publication cannot be replayed across a new193.
        if(_mobileRemoteCombat.Remove(id,out var prior))CloseRemoteCombatObservers(prior);
        if(RemoteCombatRootSkill(stage.SpellId)!=MobilePracticeSkillPolicy.RootSkill(root)||root.Status!="pending"||root.Sequence!=context.Sequence||
            stage.Level!=1||stage.InstanceId==0||stage.SpellSerial==0||
            !ReadyRemoteRecipient(peer,out var scope)||!ReferenceEquals(scope,context.Scope)||!ReferenceEquals(scope.PlayerConnection,context.Lease)||
            scope.Runtime is not{} runtime)return;
        var actor=_store.State.AdventurePlayers[id];
        if(actor.AppearanceId!=1011||actor.Gender!="male")return;
        var held=new RemoteCombatPublication(peer,scope,runtime,scope.Registry.Inspect(runtime).RootLifetime,context,stage,[]);
        if(!CurrentRemoteCombatSource(held))return;
        foreach(var observer in _peers.Values)
            if(observer.MobileWorld is{} destination&&destination.PlayerConnection is{} lease)
            {
                var recipient=new RemoteCombatObserver(observer,destination,lease);
                if(CurrentRemoteCombatObserver(held,recipient))held.Observers.Add(recipient);
            }
        if(held.Observers.Count==0)return;
        _mobileRemoteCombat.Add(id,held);
        var chant=MobileWorldCodec.EncodeSpellStage(193,stage with{AnimationTime=RemoteCombatStageDuration(stage.SpellId,193)});
        //46 has an actual633ms Chant. Its194 must wait for the existing committed
        //settlement callback;35/36 retain their immediate zero-Chant pair.
        if(stage.SpellId==11046)SendRemoteCombatBatch(held,chant);
        else SendRemoteCombatBatch(held,chant,MobileWorldCodec.EncodeSpellStage(194,stage with{AnimationTime=RemoteCombatStageDuration(stage.SpellId,194)}));
    }
    private void PublishMobileRemoteCombatCast(Peer peer,PracticeCastContext context)
    {
        if(!_mobileRemoteCombat.TryGetValue(context.Lease.Character,out var held))return;
        if(!ReferenceEquals(held.Context,context)||!ReferenceEquals(held.Source,peer)||held.CastPublished)
        {CloseRemoteCombatObservers(held);_mobileRemoteCombat.Remove(context.Lease.Character);return;}
        held.CastPublished=true; // consumed before enqueue, including failed recipients
        var cast=MobileWorldCodec.EncodeSpellStage(195,held.Stage with{AnimationTime=RemoteCombatStageDuration(held.Stage.SpellId,195)});
        if(held.Stage.SpellId==11046)
            SendRemoteCombatBatch(held,MobileWorldCodec.EncodeSpellStage(194,held.Stage with{AnimationTime=RemoteCombatStageDuration(held.Stage.SpellId,194)}),cast);
        else SendRemoteCombatBatch(held,cast);
    }
    private MobilePacket RemoteCombatStop(RemoteCombatPublication held,bool cancelled)
    {
        var s=held.Stage;
        var current=held.Scope.Registry.CaptureMetric(held.Runtime);
        // NEW trigger from the actual durable root; original reason is unknown.
        return MobileWorldCodec.EncodeSpellStop(new(s.Caster,MetricWire(current.State.Position),MetricWire(current.State.Facing),s.InstanceId,s.SpellId,s.Level,
            s.Target,s.TargetPosition,s.SpellSerial,s.Flags,cancelled,0));
    }
    private void PublishMobileRemoteCombatImpact(Peer peer,PracticeCastContext context,MobilePracticeImpactReceipt impact,MobileUnitHurt hurt)
    {
        uint id=context.Lease.Character;
        if(!_mobileRemoteCombat.TryGetValue(id,out var held))return;
        var root=_store.State.MobileMetricRecords[id].PracticeSkill!.Casts.Last();
        if(!ReferenceEquals(held.Context,context)||!ReferenceEquals(held.Source,peer)||!held.CastPublished||
            root.Sequence!=context.Sequence||RemoteCombatRootSkill(held.Stage.SpellId)!=MobilePracticeSkillPolicy.RootSkill(root)||root.Impacts.Count!=held.NextImpact+1||
            root.Impacts.Count>RemoteCombatImpactLimit(held.Stage.SpellId)||!Equals(root.Impacts[^1],impact)||hurt.Target!=held.Stage.Target||hurt.Attacker!=held.Stage.Caster||
            hurt.SpellId!=held.Stage.SpellId||hurt.Damage!=impact.Damage||hurt.FinalHp!=impact.HpAfter||root.Status is not ("pending" or "resolved" or "dead"))
        {CloseRemoteCombatObservers(held);_mobileRemoteCombat.Remove(id);return;}
        held.NextImpact++;
        if(!CurrentRemoteCombatSource(held)){held.Observers.Clear();_mobileRemoteCombat.Remove(id);return;}
        var packet=MobileWorldCodec.EncodeUnitHurt(hurt);
        if(root.Status=="pending")SendRemoteCombatBatch(held,packet);
        else
        {
            SendRemoteCombatBatch(held,packet,RemoteCombatStop(held,false));
            _mobileRemoteCombat.Remove(id);
        }
    }
    private void RetireTerminalMobileRemoteCombat(Peer peer)
    {
        if(peer.Character is not uint id||!_mobileRemoteCombat.TryGetValue(id,out var held)||!ReferenceEquals(held.Source,peer))return;
        var root=_store.State.MobileMetricRecords.GetValueOrDefault(id)?.PracticeSkill?.Casts.LastOrDefault();
        if(root is not null&&root.Sequence==held.Context.Sequence&&root.Status=="pending")return;
        // A root may end without176 only by actual cancellation. Normal damage
        // terminal is consumed together with its final176 above, never inferred.
        if(root is not null&&root.Sequence==held.Context.Sequence&&root.Status=="cancelled")
        {
            if(CurrentRemoteCombatSource(held))SendRemoteCombatBatch(held,RemoteCombatStop(held,true));
        }
        else CloseRemoteCombatObservers(held);
        _mobileRemoteCombat.Remove(id);
    }
    private void RetireMobileRemoteCombat(Peer peer)
    {
        foreach(var pair in _mobileRemoteCombat.ToArray())
        {
            if(ReferenceEquals(pair.Value.Source,peer)){_mobileRemoteCombat.Remove(pair.Key);continue;}
            pair.Value.Observers.RemoveAll(o=>ReferenceEquals(o.Peer,peer));
        }
        // Existing83/scope retirement owns public removal; no late197 is queued.
    }
}
