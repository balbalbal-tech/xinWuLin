using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

internal sealed record MobilePracticeManaReceipt(
 [property:JsonRequired] int MpBefore,[property:JsonRequired] int MaxMp,
 [property:JsonRequired] int MpAfter,[property:JsonRequired] int Cost,
 [property:JsonRequired] long MetricRevisionBefore,[property:JsonRequired] long MetricRevisionAfter);
internal static partial class MobilePracticeSkillPolicy
{
    internal static int StageCount(MobilePracticeRootReceipt root)=>MobilePracticeMissileSource.IsMissileRoot(RootSkill(root))?throw new InvalidOperationException("wenshu_has_no_fixed_impact_count"):RootSkill(root)==46?1:2;
    private static void ValidateFuhuRoot(StoredMobilePracticeSkill owner,MobilePracticeRootReceipt root,ref uint bytes)
    {
        if(RootSkill(root)!=46)
        {
            if(root.Mana is not null||root.RootSub is not null)throw new InvalidDataException("mobile_practice_nonmana_root");
            return;
        }
        if(owner.FuhuLearning is not {} learned||root.Sequence<=learned.Prefix.Casts.Count||root.AcceptedMs<learned.LearnedMs)
            throw new InvalidDataException("mobile_practice_fuhu_unlearned");
        var mana=root.Mana;
        if(mana is null||mana.MaxMp is <1 or >1000000||mana.MpBefore<8||mana.MpBefore>mana.MaxMp||
            mana.Cost!=8||mana.MpAfter!=mana.MpBefore-8||mana.MetricRevisionBefore<1||
            mana.MetricRevisionBefore>=Adventure.AdventureInitialPolicy.MaximumRevision||mana.MetricRevisionAfter!=mana.MetricRevisionBefore+1)
            throw new InvalidDataException("mobile_practice_mana_receipt");
        var expected=FuhuSource.Select(bytes);
        if(root.RootSub!=expected)throw new InvalidDataException("mobile_practice_fuhu_dispatch_rng");
        bytes=expected.SeedAfter;
    }
}
