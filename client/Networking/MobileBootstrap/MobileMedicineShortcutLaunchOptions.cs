namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW default-off slot30 shortcut subset. Actual434 owns the binding; this flag grants no item or heal.
public static class MobileMedicineShortcutLaunchOptions
{
    public const string Flag = "--mobile-medicine-shortcut";
    public static bool Parse(string[] arguments, bool mobileWorld, bool combatMedicine)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag)
            throw new InvalidDataException("mobile_medicine_shortcut_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_medicine_shortcut_boolean_required")
        } : throw new InvalidDataException("mobile_medicine_shortcut_boolean_required");
        if (enabled && (!mobileWorld || !combatMedicine))
            throw new InvalidDataException("mobile_medicine_shortcut_profile_conflict");
        return enabled;
    }
}
