using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Qiongtu;
// NEW ordinary receipt wrapper; the frozen source-only curve document is unchanged.
public static class QiongtuPresentationProfile
{
    // Own11802 spellSoundCatalog, not116's soundGo dispatch despite identical clip.
    public const string DamageSoundPath="SkillVisual/RootWeapons/Source/qsgf.ogg";
    public static ZhanmoSourceData Load(MobileBladeActionDefinition definition)
    {
        if(!MobileQiongtuRootContract.MatchesDefinition(definition))throw new InvalidDataException("qiongtu_exact_receipt_definition");
        return ZhanmoSourceData.LoadQiongtuCandidate();
    }
}
