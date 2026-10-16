namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off finite capability. Bounded Host mode is verified by the
// requested/accepted authentication capability, not invented as a client flag.
public static class MobileManualLevelUpLaunchOptions
{
    public const string Flag = "--mobile-manual-level-up";
    public static bool Parse(string[] arguments, bool mobileWorld, bool equipmentCrossMap)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_manual_level_up_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_manual_level_up_boolean_required")
        } : throw new InvalidDataException("mobile_manual_level_up_boolean_required");
        if (enabled && (!mobileWorld || !equipmentCrossMap))
            throw new InvalidDataException("mobile_manual_level_up_profile_conflict");
        return enabled;
    }
}
