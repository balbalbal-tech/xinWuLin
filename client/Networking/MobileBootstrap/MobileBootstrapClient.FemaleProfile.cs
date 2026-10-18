using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public const string FemaleProfileRuntimeMode = "new-mobile-female-map25-v1";
    public bool FemaleProfile { get; }
    public const string FemaleTwoPlayerRuntimeMode = "new-mobile-two-female-equipment-map25-v1";
    // Independent runtime admission, not the old male TwoPlayer raw flag.
    public bool FemaleTwoPlayer { get; }
    private bool _femaleProfileAccepted;
    public bool FemaleProfileAccepted => FemaleProfile && _femaleProfileAccepted;
    private Versioned PrepareFemaleProfileAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest auth)
        {
            if (auth.FemaleProfile && !FemaleProfile) throw new InvalidOperationException("mobile_female_profile_not_enabled");
            _femaleProfileAccepted = false;
            return auth with { FemaleProfile = FemaleProfile };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest resume)
        {
            if (resume.FemaleProfile && !FemaleProfile) throw new InvalidOperationException("mobile_female_profile_not_enabled");
            _femaleProfileAccepted = false;
            return resume with { FemaleProfile = FemaleProfile };
        }
        if (opcode == Op.Logout) _femaleProfileAccepted = false;
        return value;
    }
    private void AcceptFemaleProfileAuthentication(AuthResult auth)
    {
        if (auth.FemaleProfileAccepted != FemaleProfile)
            throw new InvalidDataException("mobile_female_profile_capability_not_accepted");
        _femaleProfileAccepted = auth.FemaleProfileAccepted;
    }
}
