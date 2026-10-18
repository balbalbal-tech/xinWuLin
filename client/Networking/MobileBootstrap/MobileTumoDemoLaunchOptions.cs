using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Historical type name retained for the single shared demo launcher call site.
public static class MobileTumoDemoLaunchOptions
{
    public const string Flag = "--mobile-blade-action-demo";
    public const string OldFlag = "--mobile-tumo-demo";
    public static bool Parse(string[] args, bool mobileWorld, bool repeated)
    {
        if (args.Any(x => x.StartsWith(OldFlag, StringComparison.Ordinal)))
            throw new InvalidDataException(MobileBladeActionContract.LegacyReplacementError);
        var flags = args.Where(x => x.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag) throw new InvalidDataException("mobile_blade_action_demo_flag_invalid");
        int at = Array.IndexOf(args, Flag);
        bool enabled = at + 1 < args.Length ? args[at + 1] switch
        { "true" => true, "false" => false, _ => throw new InvalidDataException("mobile_blade_action_demo_boolean_required") }
            : throw new InvalidDataException("mobile_blade_action_demo_boolean_required");
        if (!enabled) return false;
        string[] allowed = [Flag, "--mobile-repeated-v1", "--mobile-ordinary-creature-v1", "--mobile-equipment-crossmap-v1", "--mobile-multicorner-path"];
        int multi = Array.IndexOf(args, "--mobile-multicorner-path");
        if (!mobileWorld || !repeated || allowed.Any(x => args.Count(a => a == x) != 1) ||
            multi + 1 >= args.Length || args[multi + 1] != "true" ||
            args.Any(x => x.StartsWith("--mobile-", StringComparison.Ordinal) && !allowed.Contains(x, StringComparer.Ordinal)))
            throw new InvalidDataException("mobile_blade_action_demo_isolated_profile_required");
        return true;
    }
}
