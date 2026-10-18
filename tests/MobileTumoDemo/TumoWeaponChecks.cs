using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

// Called once by the new live fixture after real fresh creation and before its
// real98 equip. Mutations below are isolated JSON clones, never the live store.
internal static class TumoWeaponChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        int checks=0;
        void Check(bool ok,string label){if(!ok)throw new Exception("tumo weapon: "+label);checks++;Console.WriteLine("PASS weapon clone "+label);}
        void Reject(Action action,string code,string label)
        {
            bool denied=false;try{action();}catch(InvalidDataException e){denied=e.Message==code;}catch(InvalidOperationException e){denied=e.Message==code;}
            Check(denied,label);
        }
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
        MobileTumoEquipmentPolicy.Validate(state);
        var player=state.AdventurePlayers[id];var owner=MobileTumoEquipmentPolicy.Find(state,id)!;var item=owner.Item;
        var built=SourceAttack.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.Template,item.ItemSeed,item.CreationTime);
        var view=MobileTumoEquipmentPolicy.View(state,id);
        Check(view is{Known:true,Approved:false,BagSlot:0,SourceInstanceId:1,SourceGeneration:1,InventoryRevision:1}&&
            MobileTumoEquipmentPolicy.CurrentWeapon(state,id) is null&&player.Inventory.Items.Count==1&&player.Inventory.FreeCells==63&&
            item.Type==1001&&item.Guid==MobileTumoWeaponCatalog.WireGuid(id)&&item.Serial==item.Guid&&item.MaximumDurability==70&&
            item.CurrentDurability==70&&item.PhysicalPacked==built.PhysicalPacked&&item.MagicPacked==0&&item.Series==built.Series,
            "fresh bag is one real source instance with persisted seed/time rebuild");
        var swapped=Clone();long revision=swapped.AdventurePlayers[id].Revision;
        var equipped=MobileTumoEquipmentPolicy.StageSwap(swapped,id,0,11,true);var weapon=MobileTumoEquipmentPolicy.CurrentWeapon(swapped,id);
        bool approved=MobileTumoEquipmentPolicy.View(swapped,id) is{Known:true,Approved:true,BagSlot:-1}&&
            equipped==(10u,0u)&&weapon?.Guid==item.Guid&&swapped.AdventurePlayers[id].Inventory.Equipment.GetValueOrDefault(2)==1;
        var unequipped=MobileTumoEquipmentPolicy.StageSwap(swapped,id,10,63,false);
        Check(approved&&unequipped==(10u,63u)&&MobileTumoEquipmentPolicy.View(swapped,id) is{Approved:false,BagSlot:63,InventoryRevision:3}&&
            MobileTumoEquipmentPolicy.CurrentWeapon(swapped,id) is null&&swapped.AdventurePlayers[id].Revision==revision+2&&
            MobileTumoEquipmentPolicy.Find(swapped,id)!.Item==item,"native2/wire10 eligibility follows the one inventory and preserves receipt");
        var repeated=Clone();string before=JsonSerializer.Serialize(repeated,BusinessStore.Json);
        Reject(()=>
        {
            try{MobileTumoEquipmentPolicy.InitializeFresh(repeated,id,player.CharacterGeneration,item.Grant.AcceptedMs,new(item.ItemSeed,item.CreationTime));}
            finally{if(before!=JsonSerializer.Serialize(repeated,BusinessStore.Json))throw new Exception("duplicate initialization mutated clone");}
        },"mobile_tumo_weapon_fresh_owner_required","duplicate initialization cannot re-grant");
        var changed=Clone();changed.MobileTumoWeapons![id]=owner with{Item=item with{PhysicalPacked=item.PhysicalPacked^1}};
        Reject(()=>MobileTumoEquipmentPolicy.Validate(changed),"mobile_tumo_weapon_source_instance","changed rebuilt property rejected");
        var wrongSource=Clone();wrongSource.AdventurePlayers[id].Inventory.Items[1].Particular=1;
        Reject(()=>MobileTumoEquipmentPolicy.Validate(wrongSource),"mobile_tumo_weapon_source_instance","same display type cannot replace exact source identity");
        var wrongTime=Clone();wrongTime.MobileTumoWeapons![id]=owner with{Item=item with{CreationTime=item.CreationTime^1u}};
        Reject(()=>MobileTumoEquipmentPolicy.Validate(wrongTime),"mobile_tumo_weapon_identity_or_receipt","persisted creation-time mismatch rejected");
        foreach(bool collisionIsGuid in new[]{true,false})
        {
            var collided=Clone();uint other=1;
            collided.MobileEquipmentPreviews[id]=new(){Character=id,Generation=player.CharacterGeneration,
                Items=[new(collisionIsGuid?other:item.Guid,collisionIsGuid?item.Guid:other,1001,1,id,id,0,player.CharacterGeneration)]};
            Reject(()=>MobileTumoEquipmentPolicy.Validate(collided),"mobile_weapon_supply_wire_collision",
                collisionIsGuid?"other-domain GUID collision rejected":"other-domain serial collision rejected");
        }
        return checks;
    }
}
