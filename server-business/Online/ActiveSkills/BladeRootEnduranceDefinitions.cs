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
    internal static readonly MobileBladeActionDefinition Zhanmo=Create(BladeRootCombatDefinitions.Zhanmo);
    internal static readonly MobileBladeActionDefinition Ranmu=Create(BladeRootCombatDefinitions.Ranmu);
    internal static readonly MobileBladeActionDefinition Fengmo=Create(BladeRootCombatDefinitions.Fengmo);
    internal static readonly MobileBladeActionDefinition Wuchang=Create(BladeRootCombatDefinitions.Wuchang);
    internal static readonly MobileBladeActionDefinition LegacyDamo=Create(BladeRootCombatDefinitions.LegacyDamo);
    internal static readonly MobileBladeActionDefinition Damo=Create(BladeRootCombatDefinitions.Damo);
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo});
    internal static MobileBladeActionDefinition? Find(int display)=>display switch{1038=>Tumo,11027=>Wubu,11036=>Zhanmo,11037=>Ranmu,11040=>Fengmo,11041=>Wuchang,11038=>Damo,_=>null};
    internal static MobileBladeActionDefinition? Find(string id)=>id switch
    {MobileBladeRootCombatContract.TumoDefinitionId=>Tumo,MobileBladeRootCombatContract.WubuDefinitionId=>Wubu,MobileBladeRootCombatContract.ZhanmoDefinitionId=>Zhanmo,MobileBladeRootCombatContract.RanmuDefinitionId=>Ranmu,MobileBladeRootCombatContract.FengmoDefinitionId=>Fengmo,MobileBladeRootCombatContract.WuchangDefinitionId=>Wuchang,MobileBladeRootCombatContract.DamoDefinitionId=>Damo,_=>null};
    private static MobileBladeActionDefinition Create(MobileBladeActionDefinition original)
    {
        var health=MobileBladeRootEnduranceContract.TargetHealth;
        string recipe=FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={original.ConfigurationDigest}|health-policy={health.Id}|version={health.Version}|base-hp={health.BaseHp}|multiplier={health.Multiplier}|maximum-hp={health.MaxHp}|target=28732|map=8");
        return original with{ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        BladeRootCombatDefinitions.ValidateOriginalSources(resourceRoot);
        if(!MobileBladeRootEnduranceContract.IsCatalogShapeValid(All)||Tumo.ConfigurationDigest==BladeRootCombatDefinitions.Tumo.ConfigurationDigest||Wubu.ConfigurationDigest==BladeRootCombatDefinitions.Wubu.ConfigurationDigest||Zhanmo.ConfigurationDigest==BladeRootCombatDefinitions.Zhanmo.ConfigurationDigest||Ranmu.ConfigurationDigest==BladeRootCombatDefinitions.Ranmu.ConfigurationDigest||Fengmo.ConfigurationDigest==BladeRootCombatDefinitions.Fengmo.ConfigurationDigest||Wuchang.ConfigurationDigest==BladeRootCombatDefinitions.Wuchang.ConfigurationDigest||Damo.ConfigurationDigest==BladeRootCombatDefinitions.Damo.ConfigurationDigest)
            throw new InvalidDataException("blade_root_endurance_configuration_domain");
    }
}
