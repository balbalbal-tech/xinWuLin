namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW opt-in capability request; authentication acceptance is checked by the facade.
public static class MobileTaskValueNotificationLaunchOptions
{
    public const string Flag = "--mobile-task-value-notifications-v1";
    public static bool Parse(string[] arguments, bool mobileWorld)
    {
        var flags = arguments.Where(value => value.StartsWith("--mobile-task-value-notifications", StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag || !mobileWorld)
            throw new InvalidDataException("mobile_task_notifications_launch_conflict");
        int index = Array.IndexOf(arguments, Flag);
        if (index + 1 < arguments.Length && !arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
            throw new InvalidDataException("mobile_task_notifications_flag_takes_no_value");
        return true;
    }
}
