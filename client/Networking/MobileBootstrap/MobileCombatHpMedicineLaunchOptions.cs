namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off practice medicine capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag grants no inventory or restored HP.
public static class MobileCombatHpMedicineLaunchOptions
{
    public const string Flag = "--mobile-combat-hp-medicine";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatMedicine)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_hp_medicine_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_hp_medicine_boolean_required")
        } : throw new InvalidDataException("mobile_combat_hp_medicine_boolean_required");
        if (enabled && (!mobileWorld || !combatMedicine))
            throw new InvalidDataException("mobile_combat_hp_medicine_profile_conflict");
        return enabled;
    }
}
