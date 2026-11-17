using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual;

internal static class OrdinaryChildImpactRule
{
    private const string WholeContract="new-gs35-seven-whole-cast-v1";
    // Temporary visual fallback only. The caller invokes this after admitting
    // the matching server Damage/Hurt pair for an already-dispatched child.
    internal static bool ReuseRootImpact(bool enabled,string contract,int rootSkillId,int stageSkillId,int dispatchedChildStage)
    {
        if(!enabled||stageSkillId!=dispatchedChildStage||contract is not(WholeContract or OrdinaryCombatContract.Policy))return false;
        return rootSkillId==35&&(stageSkillId is 177 or 178)||rootSkillId==36&&(stageSkillId is 179 or 180);
    }
}
