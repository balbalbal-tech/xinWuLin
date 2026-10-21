using System.Security.Cryptography;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class PlayerRootExtensionDefinitions
{
    internal static void ValidateOriginalSources(string root)
    {
        foreach(var s in MobilePlayerRootExtensionContract.All)
        {
            string relative=s.GsSkillId switch{42=>"wuying/42.lua",51=>"indra/51.lua",_=>throw new InvalidDataException("player_root_source_domain")};
            var hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,relative))));
            if(!string.Equals(hash,s.SourceSha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("player_root_source_hash_"+s.GsSkillId);
            if(!PlayerSkillCatalog.Matches(s.GsSkillId,s.ClientSkillId))throw new InvalidDataException("player_root_source_mapping");
        }
        WuyingRootCombatArithmetic.ValidateSource();
        IndraRootCombatArithmetic.ValidateSource();
        WuyingThreeImpactSource.ValidateOriginalSources(root);
        YangyanRootCombatArithmetic.ValidateSource();
        RootWeaponCombatArithmetic.ValidateSource();
        MeihuaRootCombatArithmetic.ValidateSource();
        QiongtuRootCombatArithmetic.ValidateSource();
        GunsaoRootCombatArithmetic.ValidateSource();
        MingjingRootCombatArithmetic.ValidateSource();
        if(!string.Equals(Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(MingjingRootCombatArithmetic.CanonicalRules))),MobileMingjingRootContract.ArithmeticRulesSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("mingjing_source_arithmetic_contract_hash");
        if(!string.Equals(Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(GunsaoRootCombatArithmetic.CanonicalRules))),MobileGunsaoRootContract.ArithmeticRulesSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("gunsao_recovery_source_arithmetic_contract_hash");
        BawangRootCombatArithmetic.ValidateSource();
        if(BawangRootCombatArithmetic.ProducerId!=MobileBawangRootContract.AttributeProducerId||BawangRootCombatArithmetic.ProducerHash!=MobileBawangRootContract.AttributeProducerSha256||BawangRootCombatArithmetic.ArithmeticRulesSha256!=MobileBawangRootContract.ArithmeticRulesSha256)throw new InvalidDataException("bawang_recovered_provider_contract_hash");
        LiuheRootCombatArithmetic.ValidateSource();
        if(LiuheRootCombatArithmetic.ProducerId!=MobileLiuheRootContract.AttributeProducerId||LiuheRootCombatArithmetic.ProducerHash!=MobileLiuheRootContract.AttributeProducerSha256||LiuheRootCombatArithmetic.ArithmeticHash!=MobileLiuheRootContract.ArithmeticRulesSha256)throw new InvalidDataException("liuhe_source_provider_contract_hash");
        if(!string.Equals(Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(QiongtuRootCombatArithmetic.CanonicalRules))),MobileQiongtuRootContract.ArithmeticRulesSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("qiongtu_source_arithmetic_contract_hash");
        if(MeihuaRootCombatArithmetic.ProducerHash!=MobileMeihuaRootContract.AttributeProducerSha256||
            !string.Equals(Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(MeihuaRootCombatArithmetic.CanonicalRules))),MobileMeihuaRootContract.ArithmeticRulesSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("meihua_frozen_provider_contract_hash");
    }
}
