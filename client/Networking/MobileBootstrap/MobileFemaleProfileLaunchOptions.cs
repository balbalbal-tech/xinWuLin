namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileFemaleProfileLaunchOptions
{
    public const string Flag = "--mobile-female-map25-v1";
    public static bool Parse(string[] args, bool mobile, bool repeated)
    {
        var candidates = args.Where(x => x.StartsWith("--mobile-female", StringComparison.Ordinal)).ToArray();
        if (candidates.Length == 0) return false;
        int index = Array.IndexOf(args, Flag);
        if (candidates.Length != 1 || candidates[0] != Flag || !mobile || !repeated ||
            index >= 0 && index + 1 < args.Length && !args[index + 1].StartsWith("--", StringComparison.Ordinal) ||
            args.Any(x => x.StartsWith("--mobile-",StringComparison.Ordinal) && x != Flag && x != "--mobile-repeated-v1"))
            throw new InvalidDataException("mobile_female_profile_isolated_map25_required");
        return true;
    }
}
