using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;
internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? RegisteredSkillTargetsSha256 {get;set;}
}
internal static class RegisteredSkillTargetStore
{
    internal static bool Enabled(OnlineState s)=>s.Mode==RegisteredSkillTargets.Mode&&s.RegisteredSkillTargetsSha256==RegisteredSkillTargets.Sha256;
    internal static void Open(OnlineState s,bool enabled,bool existing)
    {
        if(!existing&&enabled){s.Mode=RegisteredSkillTargets.Mode;s.RegisteredSkillTargetsSha256=RegisteredSkillTargets.Sha256;}
        if(enabled!=Enabled(s)||!enabled&&s.RegisteredSkillTargetsSha256 is not null)throw new InvalidDataException("registered_targets_fresh_matching_save_required");
    }
    internal static void Validate(OnlineState s)
    {
        if(!Enabled(s)){if(s.RegisteredSkillTargetsSha256 is not null||s.Mode==RegisteredSkillTargets.Mode||s.MobileTumoCasts?.Values.Any(l=>l.Casts.Any(c=>c.RegisteredTarget is not null))==true)throw new InvalidDataException("registered_targets_header");return;}
        if(!MobileBladeRootCombatPolicy.RegisteredCostWorldEnabled(s)||!MobileBladeRootCombatPolicy.EnduranceWorldEnabled(s)||
            s.ConfiguredPopulationDigest!=MobileConfiguredSpawnCatalog.Digest||s.NpcLifecycleDomain is null)throw new InvalidDataException("registered_targets_world_domain");
        foreach(var ledger in s.MobileTumoCasts?.Values??Enumerable.Empty<StoredMobileTumoCasts>())
        foreach(var cast in ledger.Casts)Require(s,cast.RegisteredTarget,cast.TargetUid,cast.TargetSessionEpoch,cast.TargetCreation,MobileTumoDemoPolicy.DefinitionFor(s,cast));
    }
    internal static void Require(OnlineState s,RegisteredTargetRef? r,uint? uid,string? epoch,long generation,MobileBladeActionDefinition d)
    {
        if(!Enabled(s)){if(r is not null)throw new InvalidDataException("registered_target_in_legacy_root");return;}
        if(!RegisteredSkillTargets.Valid(r)||r!.Uid!=uid||r.WorldInstance!=InstGuid.Create(1,8,1).Raw||r.WorldEpoch!=epoch||r.CreationGeneration!=generation||
            r.HealthDomainId!=OrdinaryGsHealthDomains.Current.Active.DomainId||OrdinaryGsHealthDomains.Current.Active.MaxHp!=144||
            !RegisteredSkillTargets.Allows(d))throw new InvalidDataException("registered_root_target_receipt");
    }
}
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RegisteredTargetRef? RegisteredTarget {get;init;}
}

internal sealed partial class BusinessStore {private readonly bool openedRegisteredTargets;}
