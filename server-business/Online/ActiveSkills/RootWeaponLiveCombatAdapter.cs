using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Ordinary-world authority bridge. Source arithmetic never issues an item or
// infers ownership from a model. Historical replay permits only owner revision
// growth, so later legitimate unequip does not invalidate earlier casts.
internal static class RootWeaponLiveCombatAdapter
{
    internal static uint WireGuid(int source,uint character)
    {
        if(character is 0 or >0xFFFFFF)throw new InvalidDataException("root_weapon_skill_character_domain");
        return RootWeaponCombatArithmetic.Specification(source).Prefix|character;
    }
    internal static BladePhysicalAttackSnapshot Capture(int source,OnlineState state,uint id)
    {
        var spec=RootWeaponCombatArithmetic.Specification(source);
        var current=MobileTumoEquipmentPolicy.View(state,id);
        if(!current.Known||!current.Approved||current.Type!=spec.Type||current.SourceInstanceId!=spec.Instance)
            throw new InvalidOperationException("root_weapon_skill_actual_equipped_item_required");
        return CaptureOwned(source,state,id);
    }
    private static BladePhysicalAttackSnapshot CaptureOwned(int source,OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||
            !state.AdventurePlayers.TryGetValue(id,out var player)||actor.Level!=1||player.Route!=0)
            throw new InvalidDataException("root_weapon_skill_finite_world_required");
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)??throw new InvalidDataException("root_weapon_skill_owner_missing");
        if(!MobileRootWeaponExtensionPolicy.HasExtension(owner))throw new InvalidDataException("root_weapon_skill_explicit_inventory_grant_required");
        var spec=RootWeaponCombatArithmetic.Specification(source);
        var item=MobileTumoEquipmentPolicy.Instance(state,id,spec.Type);
        return RootWeaponCombatArithmetic.CapturePreparedSource(source,id,item,owner.Revision);
    }
    internal static void ValidateSnapshot(int source,OnlineState state,uint id,BladePhysicalAttackSnapshot? accepted)
    {
        if(accepted is null)throw new InvalidDataException("root_weapon_skill_snapshot_required");
        RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(source,accepted,CaptureOwned(source,state,id));
    }
}
