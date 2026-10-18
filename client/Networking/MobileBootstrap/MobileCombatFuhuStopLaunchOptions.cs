namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileCombatFuhuStopLaunchOptions
{
    public const string Flag = "--mobile-combat-fuhu-stop";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatPractice, bool fuhuTiming)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag) throw new InvalidDataException("mobile_combat_fuhu_stop_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        { "true" => true, "false" => false, _ => throw new InvalidDataException("mobile_combat_fuhu_stop_boolean_required") }
            : throw new InvalidDataException("mobile_combat_fuhu_stop_boolean_required");
        if (enabled && (!mobileWorld || !combatPractice || !fuhuTiming)) throw new InvalidDataException("mobile_combat_fuhu_stop_profile_conflict");
        return enabled;
    }
}
