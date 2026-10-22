using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private MobileNpcHealthDomainV2? MobileGsNpcHealthDomain=>(_mobileOptions?.EnableGsNpcHealthV2==true||RegisteredTargetsEnabled)?OrdinaryGsHealthDomains.Current.Active:null;
    private MobileNpcLifecycleDomainV1? MobileGsNpcLifecycleDomain=>MobileGsNpcHealthDomain is {} health?OrdinaryGsLifecycleDomains.Current.For(health):null;
    private sealed record MobileGsNpcHealthDecision(int Version,MobileNpcHealthDomainV2? Domain,string? Error);
    // Pure negotiation decision. Caller runs all feature preflights before publishing
    // Peer state or account/session mutations. No token/account writes here.
    private MobileGsNpcHealthDecision DecideMobileGsNpcHealth(int version,bool practice,bool basic)
    {
        var domain=RegisteredTargetsEnabled?null:MobileGsNpcHealthDomain;
        if(version!=(domain is null?0:2)||domain is not null&&(!practice||!basic))return new(0,null,"mobile_gs_npc_health_capability_mismatch");
        return new(version,domain,null);
    }
    internal static void ValidateMobileGsNpcHealthOptions(MobileBootstrapOptions options)
    {
        if(!options.EnableGsNpcHealthV2)return;
        if(options.Audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission||!options.EnableCombatBasicAttack||!options.EnableCombatPractice||
            !options.EnableManualLevelUp||!options.EnableStarter261||!options.EnableBoundedPortalLifetimeTransfer||!options.EnableMultiCornerPath)
            throw new ArgumentException("mobile_gs_npc_health_requires_ordinary_basic_path");
        var allowed=new HashSet<string>(StringComparer.Ordinal){nameof(options.EnableGsNpcHealthV2),nameof(options.EnableCombatBasicAttack),nameof(options.EnableCombatPractice),nameof(options.EnableManualLevelUp),nameof(options.EnableStarter261),nameof(options.EnableBoundedPortalLifetimeTransfer),nameof(options.EnableMultiCornerPath)};
        foreach(var property in typeof(MobileBootstrapOptions).GetProperties())
            if(property.PropertyType==typeof(bool)&&property.GetValue(options) is true&&!allowed.Contains(property.Name))throw new ArgumentException("mobile_gs_npc_health_incompatible:"+property.Name);
    }
}
