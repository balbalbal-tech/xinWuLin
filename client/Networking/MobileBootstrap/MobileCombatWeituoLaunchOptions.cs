namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off weituo-practice-skill capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag grants no learned skill.
public static class MobileCombatWeituoLaunchOptions
{
    public const string Flag = "--mobile-combat-weituo";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatPractice)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_weituo_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_weituo_boolean_required")
        } : throw new InvalidDataException("mobile_combat_weituo_boolean_required");
        if (enabled && (!mobileWorld || !combatPractice))
            throw new InvalidDataException("mobile_combat_weituo_profile_conflict");
        return enabled;
    }
}
