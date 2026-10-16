namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW opt-in remote Player life observation. Requires the existing owner revive
// capability; actual known-object life and health receipts remain authoritative.
public static class MobileCombatRemoteLifeLaunchOptions
{
    public const string Flag = "--mobile-combat-remote-life";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatRevive)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_combat_remote_life_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_combat_remote_life_boolean_required")
        } : throw new InvalidDataException("mobile_combat_remote_life_boolean_required");
        if (enabled && (!mobileWorld || !combatRevive))
            throw new InvalidDataException("mobile_combat_remote_life_profile_conflict");
        return enabled;
    }
}
