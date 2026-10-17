namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW fixed HP31 manual mapping; the original automatic HP default was slot30.
public static class MobileHpMedicineShortcutLaunchOptions
{
    public const string Flag = "--mobile-hp-medicine-shortcut";
    public static bool Parse(string[] arguments, bool mobileWorld, bool hpMedicine, bool medicineShortcut)
    {
        var flags = arguments.Where(value => value.StartsWith(Flag, StringComparison.Ordinal)).ToArray();
        if (flags.Length == 0) return false;
        if (flags.Length != 1 || flags[0] != Flag) throw new InvalidDataException("mobile_hp_medicine_shortcut_flag_invalid");
        int index = Array.IndexOf(arguments, Flag);
        bool enabled = index + 1 < arguments.Length ? arguments[index + 1] switch
        {
            "true" => true,
            "false" => false,
            _ => throw new InvalidDataException("mobile_hp_medicine_shortcut_boolean_required")
        } : throw new InvalidDataException("mobile_hp_medicine_shortcut_boolean_required");
        if (enabled && (!mobileWorld || !hpMedicine || !medicineShortcut))
            throw new InvalidDataException("mobile_hp_medicine_shortcut_profile_conflict");
        return enabled;
    }
}
