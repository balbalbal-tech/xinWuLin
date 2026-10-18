namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off extension of the existing bounded remote audience.
// The observer needs no learned skill, Second or owner Jiaye timing capability.
public static class MobileRemoteCombatJiayePreviewLaunchOptions
{
    public const string Flag = "--mobile-remote-combat-jiaye-preview";
    public static bool Parse(string[] arguments, bool mobileWorld, bool remoteCombatPreview)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_remote_combat_jiaye_preview_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_remote_combat_jiaye_preview_boolean_required")
        } : throw new InvalidDataException("mobile_remote_combat_jiaye_preview_boolean_required");
        if (enabled && (!mobileWorld || !remoteCombatPreview))
            throw new InvalidDataException("mobile_remote_combat_jiaye_preview_profile_conflict");
        return enabled;
    }
}
