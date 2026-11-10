using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// Root lifecycle identity only. This does not authorize equipment, quest or reward
// packets; each future route needs its own explicit capability and source checks.
internal static class CombinedProfileSessionIdentity
{
 internal const string Mode="NEW-combined-reviewed-root-session-v1";
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Mode,Schema=16,Profile=FreshCombatQuestStore.CombinedGuideEquipmentProfile,Manifest=FreshCombatQuestStore.CombinedGuideEquipmentManifestSha256,Creation=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,Ownership="actual-directory-selection-same-stream-one-use",Root="single-lease-root-cas",Routes="no-capability-inferred-from-root-identity"});
}
