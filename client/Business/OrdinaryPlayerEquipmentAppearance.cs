using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.Business;

// Original Player.GetEquipment uses attach-enum minus one: weapon11 -> slot10,
// armor3 -> slot2. These are mobile visible slots, not GS inventory slots.
// ItemProp.TypeId is an item_prototype identity, never a model or resource path.
internal static class OrdinaryPlayerEquipmentAppearance
{
    internal readonly record struct Selection(CombatTestWeaponAppearance? Weapon,
        CombatTestClothingBinding? UpperBody, int UnmappedItems, string Diagnostic);

    internal static Selection Select(IReadOnlyList<ItemInSlot>? equipment, bool walking = false)
    {
        if (equipment is null) return new(null, null, 0, "base_appearance");
        if (equipment.Count > 42) throw new InvalidDataException("ordinary_equipment_slot_count");
        var slots = new HashSet<uint>();
        CombatTestWeaponAppearance? weapon = null;
        CombatTestClothingBinding? upperBody = null;
        int unmapped = 0;
        foreach (var entry in equipment)
        {
            if (entry?.Item is null || entry.Slot >= 42 || !slots.Add(entry.Slot))
                throw new InvalidDataException("ordinary_equipment_slot_identity");
            // The preview instances have real count1 and status0. Appearance
            // does not fabricate forge/attribute fields or require status bit4.
            if (entry.Item.Count != 1) { unmapped++; continue; }
            if (entry.Slot == 10)
            {
                weapon = entry.Item.TypeId switch
                {
                    1012 => CombatTestEquipmentAppearance.JadeMelodyQin,
                    1014 => CombatTestEquipmentAppearance.ShortFlute,
                    1004 => CombatTestEquipmentAppearance.WhiteFeather,
                    1013 => CombatTestEquipmentAppearance.BlackIronClaw,
                    1015 => CombatTestEquipmentAppearance.NoviceDagger,
                    1005 => CombatTestEquipmentAppearance.FlyingFishHand,
                    1007 => CombatTestEquipmentAppearance.WillowDart,
                    1001 => CombatTestEquipmentAppearance.Blade,
                    1006 => CombatTestEquipmentAppearance.IronSpear,
                    1008 => CombatTestEquipmentAppearance.BambooBow,
                    1009 => CombatTestEquipmentAppearance.WaterFireStick,
                    1011 => CombatTestEquipmentAppearance.JudgePen,
                    1002 => CombatTestEquipmentAppearance.WillowDualBlade,
                    1010 => CombatTestEquipmentAppearance.Staff,
                    2249 => CombatTestEquipmentAppearance.OriginalSword,
                    2171 => CombatTestEquipmentAppearance.OriginalBlade,
                    2177 => CombatTestEquipmentAppearance.OriginalStaff,
                    _ => null
                };
                if (weapon is null) unmapped++;
            }
            else if (entry.Slot == 2 && entry.Item.TypeId == 7595)
                upperBody = CombatTestClothingAppearance.BlueWhale;
            else unmapped++;
        }
        // Null selects the base appearance; only authoritative inventory decides unarmed.
        // Known model0 equipment remains a nonnull weapon with its own class/identity.
        // Unknown full network records remain in the registry, never a guessed model.
        string diagnostic = unmapped == 0 ? "mapped_or_base_appearance" : "unmapped_items_using_base:" + unmapped;
        if (weapon is { HasNoHandheldModel:true })
            diagnostic += ";exact_weapon_without_hand_model:" + weapon.UnityItem;
        if (walking && weapon is not null)
        {
            // The admitted Male1011 sword/blade/staff/spear/bow/stick/pen/dual-blade now have their exact
            // original Walk2 curves. Keep the same authoritative weapon/socket;
            // ActorView selects Walk2 separately from the existing Run3 clips.
            diagnostic += ";source_equipped_walk";
        }
        return new(weapon, upperBody, unmapped, diagnostic);
    }
}
