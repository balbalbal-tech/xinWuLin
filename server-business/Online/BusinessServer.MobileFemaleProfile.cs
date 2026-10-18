namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileFemaleTwoPlayersEnabled=>_mobileOptions?.Audience==MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission;
    private bool MobileFemaleEquipmentEnabled=>_mobileOptions?.Audience is MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission;
    private bool MobileFemaleProfileEnabled=>_mobileOptions?.Audience is MobileBootstrapAudience.GodotFemaleMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission;
    private static void ValidateMobileFemaleProfileOptions(MobileBootstrapOptions options)
    {
        if(options.Audience is not(MobileBootstrapAudience.GodotFemaleMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission))return;
        // Explicit single-map first stage. Any new or existing optional mode must
        // remain at its declared default; future additions cannot silently join.
        var normalized=options with{Audience=MobileBootstrapAudience.HeadlessFixture,PollMilliseconds=5};
        if(normalized!=new MobileBootstrapOptions(options.Projection))
            throw new ArgumentException("mobile_female_profile_map25_basic_only");
    }
}
