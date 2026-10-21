using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Shared;
namespace Jianxia2.Client.SkillVisual.Mingjing;
public static class MingjingPresentationProfile
{
    // Original soundGo dispatches at Channel194. Size1 picks only its first token.
    // Source spellSoundCatalog is null: positive176 must stay silent.
    public const string ChannelSoundPath="SkillVisual/Mingjing/Source/ytllyp.ogg";
    public static ZhanmoSourceData Load(MobileBladeActionDefinition definition)
    {
        if(!MobileMingjingRootContract.MatchesDefinition(definition))throw new InvalidDataException("mingjing_exact_receipt_definition");
        return ZhanmoSourceData.LoadMingjingCandidate();
    }
}
