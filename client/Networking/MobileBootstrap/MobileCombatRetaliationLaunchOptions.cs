namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off nonlethal-retaliation capability. Actual scope admission still requires
// the matching server authentication acceptance; a local flag produces no damage or HP change.
public static class MobileCombatRetaliationLaunchOptions
{
    public const string Flag = "--mobile-combat-retaliation";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatPractice)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_retaliation_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_retaliation_boolean_required")
        } : throw new InvalidDataException("mobile_combat_retaliation_boolean_required");
        if (enabled && (!mobileWorld || !combatPractice))
            throw new InvalidDataException("mobile_combat_retaliation_profile_conflict");
        return enabled;
    }
}
