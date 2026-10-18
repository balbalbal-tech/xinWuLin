namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileCombatJiayeStopLaunchOptions
{
    public const string Flag = "--mobile-combat-jiaye-stop";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatPractice, bool jiayeTiming)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag) throw new InvalidDataException("mobile_combat_jiaye_stop_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        { "true" => true, "false" => false, _ => throw new InvalidDataException("mobile_combat_jiaye_stop_boolean_required") }
            : throw new InvalidDataException("mobile_combat_jiaye_stop_boolean_required");
        if (enabled && (!mobileWorld || !combatPractice || !jiayeTiming)) throw new InvalidDataException("mobile_combat_jiaye_stop_profile_conflict");
        return enabled;
    }
}
