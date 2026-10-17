namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off jiaye_timing-practice-skill capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag grants no learned skill.
public static class MobileCombatJiayeTimingLaunchOptions
{
    public const string Flag = "--mobile-combat-jiaye-timing";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatPractice, bool combatSecond)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_jiaye_timing_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_jiaye_timing_boolean_required")
        } : throw new InvalidDataException("mobile_combat_jiaye_timing_boolean_required");
        if (enabled && (!mobileWorld || !combatPractice || !combatSecond))
            throw new InvalidDataException("mobile_combat_jiaye_timing_profile_conflict");
        return enabled;
    }
}
