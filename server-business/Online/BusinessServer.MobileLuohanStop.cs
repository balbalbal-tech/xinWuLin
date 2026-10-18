using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileCombatLuohanStopEnabled=>MobileCombatLuohanTimingEnabled&&_mobileOptions?.EnableCombatLuohanStop==true;
    private bool MobileLuohanStopFor(Peer peer)=>MobileCombatLuohanStopEnabled&&peer.CombatLuohanStopAccepted;

    private void PublishMobileLuohanStop(Peer peer,MobileLuohanPresentation held,MobilePracticeRootReceipt? root)
    {
        if(!MobileLuohanStopFor(peer))return; // Old peers retain their empty2435 adapter.
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_luohan_stop_host_gate");
        var context=held.Context;var stage=held.Stage;
        if(peer.IsClosing||_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired||!MobileAuthority(peer)||
            peer.MobileWorld is not {Ready:true,Runtime:{} runtime} scope||
            !ReferenceEquals(scope,context.Scope)||!ReferenceEquals(scope.PlayerConnection,context.Lease)||context.Lease.Retired||
            peer.WholeSelectionEpoch!=context.Lease.SelectionEpoch||peer.Character!=context.Lease.Character||
            !scope.Registry.IsLive(runtime))return;
        if(root is null||root.Sequence!=context.Sequence||root.AcceptedMs!=held.AcceptedMs||MobilePracticeSkillPolicy.RootSkill(root)!=35||
            root.Status is not ("resolved" or "dead" or "cancelled")||root.Target.TargetUid!=stage.Target.Uid||
            root.Target.CreationGeneration!=PracticeCreation(context.Creation)||
            stage.Caster!=scope.Hero||stage.SpellId!=11069||stage.Level!=1||stage.SpellSerial!=context.Serial||
            stage.InstanceId!=context.Instance||stage.SpellSerial==0||stage.InstanceId==0||stage.Flags!=0)
            throw new InvalidOperationException("mobile_luohan_stop_accepted_root");
        if(root.Status is "resolved" or "dead"&&(!held.CastPublished||root.Impacts.Count==0))
            throw new InvalidOperationException("mobile_luohan_stop_unpublished_impacts");
        var metric=scope.Registry.CaptureMetric(runtime);
        // Original197's Hero consumer does not apply these positions. Keep the
        // real caster snapshot on the wire; never resolve a replacement target.
        // A dead/removed target does not erase the identity of this accepted root.
        var stop=new MobileSpellStop(stage.Caster,MetricWire(metric.State.Position),MetricWire(metric.State.Facing),
            stage.InstanceId,stage.SpellId,stage.Level,stage.Target,stage.TargetPosition,stage.SpellSerial,stage.Flags,
            root.Status=="cancelled",0); // NEW terminal trigger; original interrupt cause is not proved.
        var packet=MobileWorldCodec.EncodeSpellStop(stop);
        // Called by PracticeChanged after actual176 and before private2435.
        // Held publication was already consumed, so neither a failed enqueue nor
        // a later write failure can retry this stop or the committed damage.
        if(!peer.Enqueue(FrameCodec.Encode(packet.Opcode,packet.Payload)))peer.Close(MobileCloseReason.InternalException);
    }
}
