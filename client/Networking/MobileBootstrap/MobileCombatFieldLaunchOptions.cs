namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off 29-target capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag creates no NPC.
public static class MobileCombatFieldLaunchOptions
{
    public const string Flag = "--mobile-combat-field";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatDensity)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal) && !value.StartsWith(MobileCombatFieldWanderLaunchOptions.Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_field_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_field_boolean_required")
        } : throw new InvalidDataException("mobile_combat_field_boolean_required");
        if (enabled && (!mobileWorld || !combatDensity))
            throw new InvalidDataException("mobile_combat_field_profile_conflict");
        return enabled;
    }
}
