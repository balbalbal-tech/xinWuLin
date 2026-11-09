using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// Independent18 execution-root ownership prerequisite. Never a readonly session
// upgrade, equipment permission, map entry or task packet registration.
internal static class RebindExecutionSessionIdentity
{
 internal const string Mode="NEW-rebind-directory-execution-root-v1";
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Mode,Schema=18,Profile=FreshCombatQuestStore.CombinedGuideRebindProfile,Manifest=FreshCombatQuestStore.CombinedGuideRebindManifestSha256,Creation=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,Ownership="actual-directory-authenticated-selection-same-stream-one-use",Root="single-lease-root-cas",Equipment=false,Routes="none;map-entry-and-task-capabilities-separate"});
}
