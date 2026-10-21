using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Shared;
namespace Jianxia2.Client.SkillVisual.Gunsao;
public static class GunsaoPresentationProfile
{
    // Exact11803 own spellSoundCatalog g. Original soundGo is null, so194 silent.
    public const string DamageSoundPath="SkillVisual/Gunsao/Source/g.ogg";
    public static ZhanmoSourceData Load(MobileBladeActionDefinition definition)
    {
        if(!MobileGunsaoRootContract.MatchesDefinition(definition))throw new InvalidDataException("gunsao_exact_recovery_receipt_definition");
        return ZhanmoSourceData.LoadGunsaoCandidate();
    }
}
