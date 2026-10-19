using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// The old definition digest includes maximum-hp=144 and remains unchanged.
// This wrapper freezes a separately negotiated health policy while retaining
// the exact source skills, stages, MP cost and single-root damage arithmetic.
internal static class BladeRootEnduranceDefinitions
{
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog9All{get;}=Array.AsReadOnly(BladeRootCombatDefinitions.Catalog9All.Select(Create).ToArray());
    private static readonly MobileBladeActionDefinition Catalog11Tumo=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[0]);
    private static readonly MobileBladeActionDefinition Catalog11Wubu=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[1]);
    private static readonly MobileBladeActionDefinition Catalog11Zhanmo=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[2]);
    private static readonly MobileBladeActionDefinition Catalog11Ranmu=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[3]);
    private static readonly MobileBladeActionDefinition Catalog11Fengmo=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[4]);
    private static readonly MobileBladeActionDefinition Catalog10Wuchang=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[5]);
    private static readonly MobileBladeActionDefinition Catalog11Wuchang=BladeRootCombatDefinitions.WithWuchangFollowup(Catalog10Wuchang);
    internal static readonly MobileBladeActionDefinition LegacyDamo=Create(BladeRootCombatDefinitions.LegacyDamo);
    private static readonly MobileBladeActionDefinition Catalog11Damo=BladeRootCombatDefinitions.WithDachengPassive(Catalog9All[6]);
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog10All{get;}=Array.AsReadOnly(new[]{Catalog11Tumo,Catalog11Wubu,Catalog11Zhanmo,Catalog11Ranmu,Catalog11Fengmo,Catalog10Wuchang,Catalog11Damo});
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog11All{get;}=Array.AsReadOnly(new[]{Catalog11Tumo,Catalog11Wubu,Catalog11Zhanmo,Catalog11Ranmu,Catalog11Fengmo,Catalog11Wuchang,Catalog11Damo});
    internal static readonly MobileBladeActionDefinition Tumo=BladeRootCombatDefinitions.WithCooldown(Catalog11Tumo);
    internal static readonly MobileBladeActionDefinition Wubu=BladeRootCombatDefinitions.WithCooldown(Catalog11Wubu);
    internal static readonly MobileBladeActionDefinition Zhanmo=BladeRootCombatDefinitions.WithCooldown(Catalog11Zhanmo);
    internal static readonly MobileBladeActionDefinition Ranmu=BladeRootCombatDefinitions.WithCooldown(Catalog11Ranmu);
    internal static readonly MobileBladeActionDefinition Fengmo=BladeRootCombatDefinitions.WithCooldown(Catalog11Fengmo);
    internal static readonly MobileBladeActionDefinition Wuchang=BladeRootCombatDefinitions.WithCooldown(Catalog11Wuchang);
    internal static readonly MobileBladeActionDefinition Damo=BladeRootCombatDefinitions.WithCooldown(Catalog11Damo);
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
