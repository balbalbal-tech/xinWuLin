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
    private static readonly MobileBladeActionDefinition Catalog12Tumo=BladeRootCombatDefinitions.WithCooldown(Catalog11Tumo);
    private static readonly MobileBladeActionDefinition Catalog12Wubu=BladeRootCombatDefinitions.WithCooldown(Catalog11Wubu);
    private static readonly MobileBladeActionDefinition Catalog12Zhanmo=BladeRootCombatDefinitions.WithCooldown(Catalog11Zhanmo);
    private static readonly MobileBladeActionDefinition Catalog12Ranmu=BladeRootCombatDefinitions.WithCooldown(Catalog11Ranmu);
    private static readonly MobileBladeActionDefinition Catalog12Fengmo=BladeRootCombatDefinitions.WithCooldown(Catalog11Fengmo);
    private static readonly MobileBladeActionDefinition Catalog12Wuchang=BladeRootCombatDefinitions.WithCooldown(Catalog11Wuchang);
    private static readonly MobileBladeActionDefinition Catalog12Damo=BladeRootCombatDefinitions.WithCooldown(Catalog11Damo);
    // Exact sealed catalog12 records remain available only for legacy recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog12All{get;}=Array.AsReadOnly(new[]{Catalog12Tumo,Catalog12Wubu,Catalog12Zhanmo,Catalog12Ranmu,Catalog12Fengmo,Catalog12Wuchang,Catalog12Damo});
    internal static readonly MobileBladeActionDefinition Tumo=BladeRootCombatDefinitions.WithRequirement(Catalog12Tumo);
    internal static readonly MobileBladeActionDefinition Wubu=BladeRootCombatDefinitions.WithRequirement(Catalog12Wubu);
    internal static readonly MobileBladeActionDefinition Zhanmo=BladeRootCombatDefinitions.WithRequirement(Catalog12Zhanmo);
    internal static readonly MobileBladeActionDefinition Ranmu=BladeRootCombatDefinitions.WithRequirement(Catalog12Ranmu);
    internal static readonly MobileBladeActionDefinition Fengmo=BladeRootCombatDefinitions.WithRequirement(Catalog12Fengmo);
    internal static readonly MobileBladeActionDefinition Wuchang=BladeRootCombatDefinitions.WithRequirement(Catalog12Wuchang);
    internal static readonly MobileBladeActionDefinition Damo=BladeRootCombatDefinitions.WithRequirement(Catalog12Damo);
    internal static readonly MobileBladeActionDefinition Luohan=BladeRootCombatDefinitions.WithRequirement(BladeRootCombatDefinitions.WithCooldown(BladeRootCombatDefinitions.WithDachengPassive(Create(BladeRootCombatDefinitions.CreateLuohan()))));
    // Exact catalog13 records are retained for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog13All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan});
    internal static readonly MobileBladeActionDefinition Jiaye=BladeRootCombatDefinitions.WithCooldown(BladeRootCombatDefinitions.WithDachengPassive(Create(BladeRootCombatDefinitions.CreateJiaye())));
    // Exact catalog14 records are retained for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog14All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye});
    internal static readonly MobileBladeActionDefinition Weituo=BladeRootCombatDefinitions.WithCooldown(BladeRootCombatDefinitions.WithDachengPassive(Create(BladeRootCombatDefinitions.CreateWeituo())));
    // Exact catalog15 records are retained for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog15All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo});
    internal static readonly MobileBladeActionDefinition Wenshu=BladeRootCombatDefinitions.WithCooldown(BladeRootCombatDefinitions.WithDachengPassive(Create(BladeRootCombatDefinitions.CreateWenshu())));
    // Exact catalog16 records remain only for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog16All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo,Wenshu});
    internal static readonly MobileBladeActionDefinition Daxumi=BladeRootCombatDefinitions.WithCooldown(BladeRootCombatDefinitions.WithDachengPassive(Create(BladeRootCombatDefinitions.CreateDaxumi())));
    // Exact catalog17 records remain for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog17All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo,Wenshu,Daxumi});
    internal static readonly MobileBladeActionDefinition Fuhu=BladeRootCombatDefinitions.WithCooldown(BladeRootCombatDefinitions.WithDachengPassive(Create(BladeRootCombatDefinitions.CreateFuhu())));
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog18All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo,Wenshu,Daxumi,Fuhu});
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog19All{get;}=Array.AsReadOnly(Catalog18All.Concat(MobilePlayerRootExtensionContract.All.Select(s=>Create(MobilePlayerRootExtensionContract.Definition(s)))).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog20All{get;}=Array.AsReadOnly(Catalog18All.Concat(MobilePlayerRootBatch2Contract.Current.Select(s=>Create(MobilePlayerRootBatch2Contract.Definition(s)))).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog21All{get;}=Array.AsReadOnly(Catalog20All.Concat(MobilePlayerRootWeaponContract.All.Select(s=>Create(MobilePlayerRootWeaponContract.Definition(s)))).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog22All{get;}=Array.AsReadOnly(Catalog21All.Append(Create(MobileMeihuaRootContract.Definition())).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog23All{get;}=Array.AsReadOnly(Catalog22All.Select(d=>d.DefinitionId==MobilePlayerRootBatch2Contract.YangyanDefinitionId?Create(MobileAggregatedQiRootContract.Yangyan()):d).Append(Create(MobileAggregatedQiRootContract.Lieyang())).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog28All{get;}=Array.AsReadOnly(Catalog23All.Select(d=>d.DefinitionId switch{MobileAggregatedQiRootContract.YangyanDefinitionId=>Create(MobileAggregatedQiExtensionContract.Yangyan()),MobileAggregatedQiRootContract.LieyangDefinitionId=>Create(MobileAggregatedQiExtensionContract.Lieyang()),MobileMeihuaRootContract.DefinitionId=>Create(MobileAggregatedQiExtensionContract.Meihua()),_=>d}).Append(Create(MobileQiongtuRootContract.Definition())).Append(Create(MobileAggregatedQiExtensionContract.Jingang())).ToArray());
    // Exact published catalog36 prefix, including Gunsao, Bawang and all Qi v4 identities.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog36All{get;}=Array.AsReadOnly(Catalog28All.Append(Create(MobileGunsaoRootContract.Definition())).Append(Create(MobileBawangRootContract.Definition())).ToArray());
    // Exact catalogue40 source retains Mingjing and all four historical Qi v4 identities.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog40All{get;}=Array.AsReadOnly(Catalog36All.Append(Create(MobileMingjingRootContract.Definition())).ToArray());
    // Candidate43 changes only the four named Qi families; all other current40 roots stay exact.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog43All{get;}=Array.AsReadOnly(Catalog40All.Select(d=>d.DefinitionId switch{MobileAggregatedQiExtensionContract.YangyanDefinitionId=>Create(MobileAggregatedQiRecoveryContract.Yangyan()),MobileAggregatedQiExtensionContract.LieyangDefinitionId=>Create(MobileAggregatedQiRecoveryContract.Lieyang()),MobileAggregatedQiExtensionContract.MeihuaDefinitionId=>Create(MobileAggregatedQiRecoveryContract.Meihua()),MobileAggregatedQiExtensionContract.JingangDefinitionId=>Create(MobileAggregatedQiRecoveryContract.Jingang()),_=>d}).ToArray());
    // Candidate44 appends only source110; compiled candidate43 prefix stays byte-exact.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog44All{get;}=Array.AsReadOnly(Catalog43All.Append(Create(MobileLiuheRootContract.Definition())).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog45All{get;}=Array.AsReadOnly(Catalog44All.Select(MobileBladeManaV2Contract.Upgrade).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(Catalog45All.Select(MobileSkillCostDomains.Upgrade).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> For(int catalog)=>catalog switch{44=>Catalog44All,45=>Catalog45All,46=>All,_=>throw new InvalidOperationException("root_cost_catalog")};
    internal static MobileBladeActionDefinition? Find(int display,int catalog)=>For(catalog).FirstOrDefault(d=>d.DisplaySkillId==display);
    internal static IReadOnlyList<MobileBladeActionDefinition> For(bool v2)=>v2?Catalog45All:Catalog44All;
    internal static MobileBladeActionDefinition? Find(int display,bool v2)=>For(v2).FirstOrDefault(d=>d.DisplaySkillId==display);
    internal static MobileBladeActionDefinition? Find(int display)=>All.FirstOrDefault(d=>d.DisplaySkillId==display);
    internal static MobileBladeActionDefinition? Find(string id)=>All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog45All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog44All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog43All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog40All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog36All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog28All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog23All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog22All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog19All.FirstOrDefault(d=>d.DefinitionId==id);
    private static MobileBladeActionDefinition Create(MobileBladeActionDefinition original)
    {
        // Private historical producer identity only. Current All is always upgraded
        // with the source-health digest; this old descriptor is never a health policy.
        var health=new MobileBladeTargetHealthPolicy("NEW-single28732-test144x10-v1",1,144,10,1440);
        string recipe=FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={original.ConfigurationDigest}|health-policy={health.Id}|version={health.Version}|base-hp={health.BaseHp}|multiplier={health.Multiplier}|maximum-hp={health.MaxHp}|target=28732|map=8");
        return original with{ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        BladeRootCombatDefinitions.ValidateOriginalSources(resourceRoot);
        if(!MobileBladeRootEnduranceContract.IsCatalogShapeValid(All)||Tumo.ConfigurationDigest==BladeRootCombatDefinitions.Tumo.ConfigurationDigest||Wubu.ConfigurationDigest==BladeRootCombatDefinitions.Wubu.ConfigurationDigest||Zhanmo.ConfigurationDigest==BladeRootCombatDefinitions.Zhanmo.ConfigurationDigest||Ranmu.ConfigurationDigest==BladeRootCombatDefinitions.Ranmu.ConfigurationDigest||Fengmo.ConfigurationDigest==BladeRootCombatDefinitions.Fengmo.ConfigurationDigest||Wuchang.ConfigurationDigest==BladeRootCombatDefinitions.Wuchang.ConfigurationDigest||Damo.ConfigurationDigest==BladeRootCombatDefinitions.Damo.ConfigurationDigest||Luohan.ConfigurationDigest==BladeRootCombatDefinitions.Luohan.ConfigurationDigest||Jiaye.ConfigurationDigest==BladeRootCombatDefinitions.Jiaye.ConfigurationDigest||Weituo.ConfigurationDigest==BladeRootCombatDefinitions.Weituo.ConfigurationDigest||Wenshu.ConfigurationDigest==BladeRootCombatDefinitions.Wenshu.ConfigurationDigest||Daxumi.ConfigurationDigest==BladeRootCombatDefinitions.Daxumi.ConfigurationDigest||Fuhu.ConfigurationDigest==BladeRootCombatDefinitions.Fuhu.ConfigurationDigest)
            throw new InvalidDataException("blade_root_endurance_configuration_domain");
    }
}
