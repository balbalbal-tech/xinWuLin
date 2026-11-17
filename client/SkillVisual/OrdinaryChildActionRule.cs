using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual;

internal static class OrdinaryChildActionRule
{
    private const string WholeContract="new-gs35-seven-whole-cast-v1";

    // The caller invokes this only for an admitted StageDispatched event.
    // Child motions are not independently mapped, so root motion is temporary.
    internal static bool ReplayRootAction(bool enabled,string contract,int rootSkillId,int stageSkillId,int dispatchedChildStage)
    {
        if(!enabled||stageSkillId!=dispatchedChildStage||contract is not(WholeContract or OrdinaryCombatContract.Policy))return false;
        return rootSkillId==35&&(stageSkillId is 177 or 178)||rootSkillId==36&&(stageSkillId is 179 or 180);
    }
}
