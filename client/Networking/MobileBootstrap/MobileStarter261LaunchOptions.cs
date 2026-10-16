namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off finite capability. Bounded Host mode is verified by the
// requested/accepted authentication capability, not invented as a client flag.
public static class MobileStarter261LaunchOptions
{
    public const string Flag = "--mobile-starter-261";
    public static bool Parse(string[] arguments, bool mobileWorld, bool equipmentCrossMap, bool manualLevelUp)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_starter261_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_starter261_boolean_required")
        } : throw new InvalidDataException("mobile_starter261_boolean_required");
        if (enabled && (!mobileWorld || !equipmentCrossMap || !manualLevelUp))
            throw new InvalidDataException("mobile_starter261_profile_conflict");
        return enabled;
    }
}
