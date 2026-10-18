namespace Jianxia2.Client.Business;

// NEW finite display projection. Appearance is the admitted renderer profile,
// never a claim that MobileHeroPresentation.AppearanceId is a wire field.
public sealed record MobileHeroPortrait(string IconName, string Tooltip)
{
    public const string SupportedIconName = "icon_0014";

    public static MobileHeroPortrait? Observe(bool currentCreation, uint? appearanceId,
        string? gender, string? currentName, bool originalTextureAvailable)
    {
        if (!currentCreation || appearanceId != 1011 || gender != "male" || !originalTextureAvailable)
            return null;
        // Existing MainWindow.GetPlayerHead mapping: profile1011 -> row1 -> icon_0014.
        // Do not apply modulo to unknown/different profiles or invent a name.
        return new(SupportedIconName, string.IsNullOrWhiteSpace(currentName) ? "" : currentName);
    }
}
