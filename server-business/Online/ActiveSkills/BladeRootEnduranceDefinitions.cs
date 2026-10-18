using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// The old definition digest includes maximum-hp=144 and remains unchanged.
// This wrapper freezes a separately negotiated health policy while retaining
// the exact source skills, stages, MP cost and single-root damage arithmetic.
internal static class BladeRootEnduranceDefinitions
{
    internal static readonly MobileBladeActionDefinition Tumo=Create(BladeRootCombatDefinitions.Tumo);
    internal static readonly MobileBladeActionDefinition Wubu=Create(BladeRootCombatDefinitions.Wubu);
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu});
    internal static MobileBladeActionDefinition? Find(int display)=>display switch{1038=>Tumo,11027=>Wubu,_=>null};
    internal static MobileBladeActionDefinition? Find(string id)=>id switch
    {MobileBladeRootCombatContract.TumoDefinitionId=>Tumo,MobileBladeRootCombatContract.WubuDefinitionId=>Wubu,_=>null};
    private static MobileBladeActionDefinition Create(MobileBladeActionDefinition original)
    {
        var health=MobileBladeRootEnduranceContract.TargetHealth;
        string recipe=FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={original.ConfigurationDigest}|health-policy={health.Id}|version={health.Version}|base-hp={health.BaseHp}|multiplier={health.Multiplier}|maximum-hp={health.MaxHp}|target=28732|map=8");
        return original with{ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        BladeRootCombatDefinitions.ValidateOriginalSources(resourceRoot);
        if(!MobileBladeRootEnduranceContract.IsCatalogShapeValid(All)||Tumo.ConfigurationDigest==BladeRootCombatDefinitions.Tumo.ConfigurationDigest||Wubu.ConfigurationDigest==BladeRootCombatDefinitions.Wubu.ConfigurationDigest)
            throw new InvalidDataException("blade_root_endurance_configuration_domain");
    }
}
