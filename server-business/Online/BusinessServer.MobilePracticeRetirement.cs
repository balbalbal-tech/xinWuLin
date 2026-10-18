using System.Text.Json;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit departure only. Generic RetireMobileSelection also runs inside a
    // portal publication hold and must never open a nested Store transaction.
    // This is cancellation authority, not a relaxed gameplay/sender admission.
    private void CommitMobilePracticeDeparture(Peer peer)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_practice_retirement_gate");
        if(!MobileCombatPracticeEnabled||ObserveUnpublishedRecovery()||peer.Character is not uint id||
            !_selected.TryGetValue(id,out long selected)||selected!=peer.Id||
            !_store.State.MobileMetricRecords.TryGetValue(id,out var metric)||
            metric.PracticeSkill?.Casts.LastOrDefault() is not{Status:"pending"} root)return;
        try
        {
            // Closing/expired sockets and orderly Host shutdown still have an
            // exact selected identity here. No new action is accepted from them.
            if(!peer.CombatPracticeAccepted||!AllBusinessSaved||_mobileGrowthLease is not null||
                peer.MobileWorld is not{Runtime:{} runtime,PlayerConnection:{} lease} scope||
                !_store.State.AdventurePlayers.TryGetValue(id,out var player)||
                !_store.State.Gameplay.Actors.TryGetValue(id,out var actor))
                throw new InvalidOperationException("mobile_practice_retirement_not_safe");
            var registry=scope.Registry;
            var context=_mobilePracticeCasts.GetValueOrDefault(id);
            long playerRevision=player.Revision,actorRevision=actor.Revision,selectionEpoch=peer.WholeSelectionEpoch;
            void Validate()
            {
                if(!Monitor.IsEntered(_gate)||_unpublishedRecoveryRequired||!ReferenceEquals(_store.State.MobileMetricRecords.GetValueOrDefault(id),metric)||
                    !ReferenceEquals(metric.PracticeSkill?.Casts.LastOrDefault(),root)||root.Status!="pending"||
                    !_selected.TryGetValue(id,out long owner)||owner!=peer.Id||
                    !_peers.TryGetValue(peer.Id,out var currentPeer)||!ReferenceEquals(currentPeer,peer)||
                    peer.Character!=id||peer.WholeSelectionEpoch!=selectionEpoch||
                    !ReferenceEquals(peer.MobileWorld,scope)||scope.Character!=id||
                    !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,registry)||
                    !ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||
                    !ReferenceEquals(lease.Host,this)||!ReferenceEquals(lease.Peer,peer)||!ReferenceEquals(lease.Selection,scope)||
                    !ReferenceEquals(lease.Registry,registry)||!ReferenceEquals(lease.Runtime,runtime)||
                    lease.Character!=id||lease.PeerId!=peer.Id||lease.SelectionEpoch!=selectionEpoch||
                    lease.Link<0||lease.Link>=_mobilePlayerLinks.Length||!ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                    !_store.State.Characters.TryGetValue(id,out var character)||character.Account!=peer.Account||
                    !ReferenceEquals(_store.State.AdventurePlayers.GetValueOrDefault(id),player)||player.Revision!=playerRevision||
                    !ReferenceEquals(_store.State.Gameplay.Actors.GetValueOrDefault(id),actor)||actor.Revision!=actorRevision||
                    player.CharacterGeneration!=lease.CharacterGeneration||actor.Generation!=lease.CharacterGeneration||
                    metric.CharacterGeneration!=lease.CharacterGeneration||
                    !registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link)||
                    !ReferenceEquals(_mobilePracticeCasts.GetValueOrDefault(id),context))
                    throw new InvalidOperationException("mobile_practice_retirement_stale_owner");
                var backing=registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(backing.PlayerLifetime,lease.PlayerLifetime)||backing.PlayerAddress!=lease.PlayerAddress||
                    backing.SlotGeneration!=runtime.SlotGeneration)
                    throw new InvalidOperationException("mobile_practice_retirement_stale_creation");
                if(context is not null&&(!ReferenceEquals(context.Scope,scope)||!ReferenceEquals(context.Lease,lease)||
                    context.Sequence!=root.Sequence||root.Target.SessionEpoch!=_mobilePracticeWorldEpoch||
                    !_mobilePracticeCreations.TryGetValue(context.Creation,out long creation)||creation!=root.Target.CreationGeneration))
                    throw new InvalidOperationException("mobile_practice_retirement_stale_root");
                // A former same-actor pending receipt can have no live context.
                // Cancel the captured record itself, never resolve its UID to a
                // replacement target or resume any pending impact.
            }
            Validate();
            var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)
                ??throw new InvalidDataException("mobile_practice_retirement_proposal");
            if(!_store.StageMobilePracticeCancel(proposal,id,checked((int)lease.CharacterGeneration),Now))
                throw new InvalidOperationException("mobile_practice_retirement_expected_pending");
            BusinessStore.Validate(proposal);
            _store.CommitMobileGrowth(proposal,()=>
            {
                player.Revision=proposal.AdventurePlayers[id].Revision;
                actor.Revision=proposal.Gameplay.Actors[id].Revision;
                _store.State.MobileMetricRecords[id]=proposal.MobileMetricRecords[id];
            },Validate);
            // No packet is emitted here. Existing departure83/scope cleanup owns
            // the public lifetime; committed damage and all receipt fields stay.
        }
        catch(Exception error)
        {
            // A failed/uncertain durable cancellation cannot become an apparent
            // successful leave while other players continue against its corpse.
            // Preserve the last durable snapshot; no refund, deletion or retry.
            _mobileLastFailure="mobile_practice_retirement_failed:"+error.Message;
            EnterMobileGlobalRecovery();
        }
    }
}
