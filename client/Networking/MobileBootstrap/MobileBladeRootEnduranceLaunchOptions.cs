namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileBladeRootEnduranceLaunchOptions
{
    public const string Flag = "--mobile-blade-root-endurance";
    public static bool Parse(string[] args, bool mobileWorld, bool repeated)
    {
        var flags = args.Where(x => x.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag) throw new InvalidDataException("mobile_blade_root_endurance_flag_invalid");
        int at = Array.IndexOf(args, Flag);
        bool enabled = at + 1 < args.Length ? args[at + 1] switch
        { "true" => true, "false" => false, _ => throw new InvalidDataException("mobile_blade_root_endurance_boolean_required") }
            : throw new InvalidDataException("mobile_blade_root_endurance_boolean_required");
        if (!enabled) return false;
        bool registered=Jianxia2.Shared.RegisteredSkillTargetsLaunch.ParseArguments(args);
        int taskVersion=Jianxia2.Shared.MobileTaskFlowContract.ParseLaunchArguments(args);
        string[] allowed = [Flag, "--mobile-repeated-v1", "--mobile-ordinary-creature-v1", "--mobile-equipment-crossmap-v1", "--mobile-multicorner-path"];
        int multi = Array.IndexOf(args, "--mobile-multicorner-path");
        if (!mobileWorld || !repeated || taskVersion!=0 ||  allowed.Any(x => args.Count(a => a == x) != 1) ||
            multi + 1 >= args.Length || args[multi + 1] != "true" ||
            args.Any(x => x.StartsWith("--mobile-", StringComparison.Ordinal) && !allowed.Contains(x, StringComparer.Ordinal) && x!=Jianxia2.Shared.RegisteredSkillTargetsLaunch.Option && x!=Jianxia2.Shared.MobileTaskFlowContract.LaunchOption))
            throw new InvalidDataException("mobile_blade_root_endurance_isolated_profile_required");
        return true;
    }
}
