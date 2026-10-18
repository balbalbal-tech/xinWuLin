using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Exact independent creation catalog. No name/model inference changes a saved identity.
public static class MobileCreationProfile
{
    public const string MalePolicy = "new-quanzhou-player-onboarding-v1";
    public const string FemalePolicy = "new-quanzhou-female-onboarding-v2";
    public static bool Matches(uint appearance, string gender, bool female) => female
        ? appearance == 10212 && gender == "female" : appearance == 1011 && gender == "male";
    public static AdventureCreationChoice? InitialChoice(AdventureCreationCatalog catalog) =>
        catalog.Choices.FirstOrDefault(c => Matches(c.AppearanceId,c.Gender,false)) ??
        catalog.Choices.FirstOrDefault(c => Matches(c.AppearanceId,c.Gender,true));
    private static bool Hash(string? hash) => hash is { Length: 64 } && hash.All(x => char.IsAsciiHexDigit(x) && !char.IsAsciiLetterUpper(x));
    public static bool CatalogValid(AdventureCreationCatalog c, bool female)
    {
        if (c.Code is not { Length: <= 1024 } || c.Choices is null || c.MaximumCharacters != 4 || c.OwnedCharacters is < 0 or > 4 ||
            c.CanCreate && (!c.Enabled || c.OwnedCharacters >= c.MaximumCharacters)) return false;
        if (!c.Enabled) return !c.CanCreate && c.PolicyId == "" && c.PolicyVersion == 0 && c.PolicySha256 == "" && c.Choices.Count == 0;
        if (c.PolicyId != (female ? FemalePolicy : MalePolicy) || c.PolicyVersion != (female ? 2 : 1) || !Hash(c.PolicySha256) || c.Choices.Count != 1) return false;
        var choice = c.Choices[0];
        if (choice is null || choice.Name is not { Length: > 0 and <= 128 } || !Matches(choice.AppearanceId,choice.Gender,female)) return false;
        return female ? choice.PolicyId == FemalePolicy && choice.PolicyVersion == 2 && choice.PolicySha256 == c.PolicySha256
            : choice.PolicyId == "" && choice.PolicyVersion == 0 && choice.PolicySha256 == "";
    }
}
