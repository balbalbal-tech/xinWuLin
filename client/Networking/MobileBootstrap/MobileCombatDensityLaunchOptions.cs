namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off three-target capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag creates no NPC.
public static class MobileCombatDensityLaunchOptions
{
    public const string Flag = "--mobile-combat-density";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatPractice)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal) && !value.StartsWith(MobileCombatDensityWanderLaunchOptions.Flag, StringComparison.Ordinal) && value != MobileCombatDensityChaseLaunchOptions.Flag).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_density_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_density_boolean_required")
        } : throw new InvalidDataException("mobile_combat_density_boolean_required");
        if (enabled && (!mobileWorld || !combatPractice))
            throw new InvalidDataException("mobile_combat_density_profile_conflict");
        return enabled;
    }
}
