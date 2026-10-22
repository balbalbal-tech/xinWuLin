using Jianxia2.MobileWorldProtocol;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW cross-version own-Hero snapshot projection. Remote Player creation
    // still calls BuildMobileHero directly and receives no absolute MP values.
    private HeroCreateBody BuildOwnMobileHero(MobileSelection scope)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_owner_resource_gate_required");
        var body=BuildMobileHero(scope);
        if(!MobileMetricEnabled)return body;
        var lease=scope.PlayerConnection??throw new InvalidOperationException("mobile_owner_resource_lease_missing");
        var peer=ValidateMobilePlayerSender(lease);
        if(!ReferenceEquals(peer.MobileWorld,scope)||scope.Runtime is not{} runtime)
            throw new InvalidOperationException("mobile_owner_resource_scope_changed");
        var resources=scope.Registry.CaptureMetric(runtime).Resources;
        if(resources.MaxMp is <1 or >1000000||resources.Mp<0||resources.Mp>resources.MaxMp)
            throw new InvalidOperationException("mobile_owner_resource_mp_domain");
        if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!ReferenceEquals(peer.MobileWorld,scope))
            throw new InvalidOperationException("mobile_owner_resource_scope_changed");
        // GS GetNeili/GetMaxNeili read signed Attributes[F/E] without scaling;
        // jian2Code Unit.MP/MaxMP read signed I64 slots5/6. NEW finite mapping.
        body.Values64[5]=resources.Mp;
        body.Values64[6]=resources.MaxMp;
        if(resources.MaxThird is <1 or >1000000||resources.Third<0||resources.Third>resources.MaxThird)
            throw new InvalidOperationException("mobile_owner_resource_stamina_domain");
        // GS GetStamina reads Attributes[11]; RestoreStamina copies cap[10].
        // NEW absolute stamina projection to mobile Unit.AP/MaxAP slots11/12.
        body.Values64[11]=resources.Third;
        body.Values64[12]=resources.MaxThird;
        var token=new ActorToken(lease.Character,checked((int)lease.CharacterGeneration));
        var before=_npc.ActorSnapshot(token);
        long cash=RequireMobileOwnerCash(before,lease);
        var after=_npc.ActorSnapshot(token);
        if(RequireMobileOwnerCash(after,lease)!=cash||after.Revision!=before.Revision||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!ReferenceEquals(peer.MobileWorld,scope))
            throw new InvalidOperationException("mobile_owner_cash_authority_changed");
        // NEW cross-version carried cash: both original GS Money/Earn and mobile
        // cheque11 use copper units (10000 gold / 100 silver / 1 copper).
        // Do not infer bound/premium/bank currency from this actual wallet.
        body.Values64[27]=cash;
        if(peer.CombatMedicineAccepted&&MobileCombatMedicineEnabled&&MobileMedicineItem(scope.Character) is {} medicine)
        {
            if(body.Hero.Inventory.Bag.Any(i=>i.Slot==6))throw new InvalidOperationException("mobile_medicine_wire_slot_occupied");
            body.Hero.Inventory.Bag.Add(MobileMedicineWireItem(medicine,scope.Character));
        }
        if(peer.CombatHpMedicineAccepted&&MobileCombatHpMedicineEnabled&&MobileMedicineItem(scope.Character,true) is {} hpMedicine)
        {
            if(body.Hero.Inventory.Bag.Any(i=>i.Slot==7))throw new InvalidOperationException("mobile_hp_medicine_wire_slot_occupied");
            body.Hero.Inventory.Bag.Add(MobileMedicineWireItem(hpMedicine,scope.Character));
        }
        if(peer.BladeRootMedicineAccepted)
        {
            foreach(var item in MobileRootMedicinePolicy.Items(_store.State,scope.Character))
            {
                if(body.Hero.Inventory.Bag.Any(i=>i.Slot==item.Slot))throw new InvalidOperationException("root_medicine_owner_inventory_slot");
                body.Hero.Inventory.Bag.Add(RootMedicineWireItem(item,scope.Character));
            }
        }
        return body;
    }
    private long RequireMobileOwnerCash(LearningActor actor,MobilePlayerSenderLease lease)
    {
        if(actor.Id!=lease.Character||actor.Generation!=lease.CharacterGeneration||actor.Revision<1)
            throw new InvalidOperationException("mobile_owner_cash_authority_identity");
        if(actor.Economy?.Cash is not long cash)
            throw new InvalidOperationException("mobile_owner_cash_unknown");
        // Existing metric admission is Cash==0. Keep that finite domain; never
        // turn a missing wallet or an unsupported nonzero state into zero.
        if(_store.State.AdventurePlayers.TryGetValue(lease.Character,out var player)&&player.MobileTaskFlow is not null)
        {
            if(_mobileTaskFlowV2Catalog is null||!MobileTaskFlowPolicy.Eligible(_store.State,lease.Character))throw new InvalidOperationException("mobile_task_cash_owner");
            MobileTaskFlowPolicy.Validate(_store.State,_mobileTaskFlowV2Catalog);
            if(cash!=MobileTaskFlowPolicy.StructuralCash(player)||!Jianxia2.Shared.MobileTaskCashContract.IsPossibleBalance(_mobileTaskFlowV2Catalog.CashCapabilities,cash))throw new InvalidDataException("mobile_task_cash_replay");
        }
        else if(cash!=0)throw new NotSupportedException("mobile_owner_cash_domain");
        return cash;
    }
}
