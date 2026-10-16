namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off finite capability. Bounded Host mode is verified by the
// requested/accepted authentication capability, not invented as a client flag.
public static class MobileCombatPracticeLaunchOptions
{
    public const string Flag = "--mobile-combat-practice";
    public static bool Parse(string[] arguments, bool mobileWorld, bool equipmentCrossMap, bool manualLevelUp, bool starter261)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_practice_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_practice_boolean_required")
        } : throw new InvalidDataException("mobile_combat_practice_boolean_required");
        if (enabled && (!mobileWorld || !equipmentCrossMap || !manualLevelUp || !starter261))
            throw new InvalidDataException("mobile_combat_practice_profile_conflict");
        return enabled;
    }
}
