// Generated exact source-slice; not a controller, network, or UI test.
#nullable enable
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class SourceSelector
{
    internal static IReadOnlyList<CombatTestSkillView>? Before(bool _combatTestSkillSaved, string _combatTestSkillAcceptedSession, AdventureMovementState movement, bool CombatTestLegacySkillSync, bool _skillSyncNegotiated, bool _skillSyncFailed, CombatTestSkillSyncBuffer _combatTestSkillSync, string _skillSyncOwner, string CurrentSkillSyncOwner, CombatTestSkillPageBuffer _combatTestSkillPages, Dictionary<int, CombatTestSkillView> _combatTestLearnedById)
    {
        bool IndependentSkillSyncReady = !CombatTestLegacySkillSync && _skillSyncNegotiated && !_skillSyncFailed && _combatTestSkillSync.Ready && _skillSyncOwner == CurrentSkillSyncOwner;
        var complete = _combatTestSkillSaved && _combatTestSkillAcceptedSession == movement.Session ? _combatTestSkillPages.Complete : null;
        return complete;
    }
    internal static IReadOnlyList<CombatTestSkillView>? After(bool _combatTestSkillSaved, string _combatTestSkillAcceptedSession, AdventureMovementState movement, bool CombatTestLegacySkillSync, bool _skillSyncNegotiated, bool _skillSyncFailed, CombatTestSkillSyncBuffer _combatTestSkillSync, string _skillSyncOwner, string CurrentSkillSyncOwner, CombatTestSkillPageBuffer _combatTestSkillPages, Dictionary<int, CombatTestSkillView> _combatTestLearnedById)
    {
        bool IndependentSkillSyncReady = !CombatTestLegacySkillSync && _skillSyncNegotiated && !_skillSyncFailed && _combatTestSkillSync.Ready && _skillSyncOwner == CurrentSkillSyncOwner;
        IReadOnlyList<CombatTestSkillView>? complete = _combatTestSkillSaved && _combatTestSkillAcceptedSession == movement.Session
            ? CombatTestLegacySkillSync ? _combatTestSkillPages.Complete
                : IndependentSkillSyncReady ? _combatTestLearnedById.Values.ToArray() : null
            : null;
        return complete;
    }
}
