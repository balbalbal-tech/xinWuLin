using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW cross-version own-Hero snapshot projection. Remote Player creation
    // still calls BuildMobileHero directly and receives no absolute MP values.
    private HeroCreateBody BuildOwnMobileHero(MobileSelection scope)
    {
        var body=BuildMobileHero(scope);
        if(!MobileMetricEnabled)return body;
        var lease=scope.PlayerConnection??throw new InvalidOperationException("mobile_owner_resource_lease_missing");
        var peer=ValidateMobilePlayerSender(lease);
        if(!ReferenceEquals(peer.MobileWorld,scope)||scope.Runtime is not{} runtime)
            throw new InvalidOperationException("mobile_owner_resource_scope_changed");
        var resources=scope.Registry.CaptureMetric(runtime).Resources;
        if(resources.MaxMp is <1 or >1000000||resources.Mp<0||resources.Mp>resources.MaxMp)
            throw new InvalidOperationException("mobile_owner_resource_mp_domain");
        if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!ReferenceEquals(peer.MobileWorld,scope))
            throw new InvalidOperationException("mobile_owner_resource_scope_changed");
        // GS GetNeili/GetMaxNeili read signed Attributes[F/E] without scaling;
        // jian2Code Unit.MP/MaxMP read signed I64 slots5/6. NEW finite mapping.
        body.Values64[5]=resources.Mp;
        body.Values64[6]=resources.MaxMp;
        if(resources.MaxThird is <1 or >1000000||resources.Third<0||resources.Third>resources.MaxThird)
            throw new InvalidOperationException("mobile_owner_resource_stamina_domain");
        // GS GetStamina reads Attributes[11]; RestoreStamina copies cap[10].
        // NEW absolute stamina projection to mobile Unit.AP/MaxAP slots11/12.
        body.Values64[11]=resources.Third;
        body.Values64[12]=resources.MaxThird;
        return body;
    }
}
