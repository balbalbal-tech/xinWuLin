namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off launch admission for the existing Bounded dialogue test facade.
public static class MobileNpcDialogueLaunchOptions
{
    public const string Flag = "--mobile-npc-dialogue-v1";
    public static bool Parse(string[] arguments, bool mobileWorld, bool equipmentCrossMap)
    {
        var flags = arguments.Where(value => value.StartsWith("--mobile-npc-dialogue", StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag || !mobileWorld || !equipmentCrossMap)
            throw new InvalidDataException("mobile_npc_dialogue_launch_conflict");
        int index = Array.IndexOf(arguments, Flag);
        if (index + 1 < arguments.Length && !arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
            throw new InvalidDataException("mobile_npc_dialogue_flag_takes_no_value");
        return true;
    }
}
