namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off three-target wander capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag starts no path and changes no target position.
public static class MobileCombatDensityWanderLaunchOptions
{
    public const string Flag = "--mobile-combat-density-wander";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatWander, bool combatDensity)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_density_wander_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_density_wander_boolean_required")
        } : throw new InvalidDataException("mobile_combat_density_wander_boolean_required");
        if (enabled && (!mobileWorld || !combatWander || !combatDensity))
            throw new InvalidDataException("mobile_combat_density_wander_profile_conflict");
        return enabled;
    }
}
