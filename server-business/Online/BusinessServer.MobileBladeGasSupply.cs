using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit K action, not the old NPC/Practice supply capability. Existing
    // definitions, resources, cooldowns, health and random streams are untouched.
    private void HandleMobileBladeGasSupply(Peer peer,Packet packet,string requestId)
    {
        MobileBladeGasSupplyRequest? request=null;
        MobileBladeGasSupplyReceipt? receipt=null;
        bool accepted=false,replay=false;string code="";
        try
        {
            request=Read<MobileBladeGasSupplyRequest>(packet);
            if(!MobileBladeRootCombatEnabled||!TumoOwner(peer,out var scope,true))
                throw new InvalidOperationException("blade_root_gas_supply_owner");
            var id=scope.Character;var player=_store.State.AdventurePlayers[id];
            var session=TumoSessionFor(peer);
            if(request.CharacterId!=id||request.Generation!=player.CharacterGeneration||
                request.MovementSession!=session.Token||request.MapId!=scope.Map.MobileMapId||request.MapId is not(25 or 8))
                throw new InvalidOperationException("blade_root_gas_supply_scope");
            string operation=MobileBladeGasSupplyContract.OperationIdFor(requestId,session.Token);
            string requestHash=MobileBladeGasSupplyContract.RequestHashFor(request);
            var ledger=_store.State.MobileTumoCasts![id];
            if(ledger.GasSupplies?.FirstOrDefault(s=>s.OperationId==operation) is{} prior)
            {
                if(prior.RequestHash!=requestHash)throw new InvalidOperationException("blade_root_gas_supply_replay_conflict");
                receipt=prior;accepted=true;replay=true;
            }
            else
            {
                if(MobileSelfSupportBusy(peer))throw new InvalidOperationException("support_busy");
                if(RootMedicinePending(peer))throw new InvalidOperationException(MobileRootMedicineContract.PendingError);
                if(!AllBusinessSaved)throw new InvalidOperationException("blade_root_gas_supply_save_pending");
                if(session.Cast is not null||ledger.Casts.LastOrDefault() is{Status:"pending"})
                    throw new InvalidOperationException(MobileBladeGasSupplyContract.PendingError);
                if(!TumoIdle(scope))throw new InvalidOperationException("blade_root_gas_supply_not_idle");
                var actor=_store.State.Gameplay.Actors[id];
                if(request.PositionRevision!=actor.Revision)throw new InvalidOperationException(MobileBladeGasSupplyContract.StaleError);
                var registry=scope.Registry;var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;
                var metric=registry.CaptureMetric(runtime);
                void Validate()
                {
                    if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||
                        !ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||!registry.IsLive(runtime)||
                        !ReferenceEquals(_mobileTumoSessions.GetValueOrDefault(peer.Id),session)||session.Cast is not null||
                        !ReferenceEquals(_store.State.MobileTumoCasts![id],ledger)||actor.Revision!=request.PositionRevision)
                        throw new InvalidOperationException("blade_root_gas_supply_owner_changed");
                    var current=registry.CaptureMetric(runtime);
                    if(current.RootRevision!=metric.RootRevision||current.Resources!=metric.Resources||
                        current.State.Position!=metric.State.Position||!TumoIdle(scope))
                        throw new InvalidOperationException("blade_root_gas_supply_metric_changed");
                }
                receipt=CommitTumo(peer,next=>MobileBladeGasSupplyStorePolicy.StageSupply(next,id,player.CharacterGeneration,
                    operation,requestHash,Now,request.ExpectedGasRevision,request.ExpectedGasCurrent,
                    request.ExpectedOwnerRevision,session.Token,request.MapId),Validate);
                accepted=true;
            }
        }
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {code=error is IOException?"blade_root_gas_supply_save_failed":error.Message;if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();}
        if(peer.IsClosing||ObserveUnpublishedRecovery())return;
        // FIFO acknowledgement authorizes exactly one matching gas state update.
        // No 85 resource update is emitted because HP/MP are unchanged.
        Send(peer,MobileBladeGasSupplyContract.Reply,new MobileBladeGasSupplyReply
        {
            RequestId=requestId,PolicyId=MobileBladeGasSupplyContract.PolicyId,
            CharacterId=request?.CharacterId??0,Generation=request?.Generation??0,
            MovementSession=request?.MovementSession??"",MapId=request?.MapId??0,
            Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,Receipt=receipt
        });
        PublishMobileTumoState(peer,code:code);
    }
}
