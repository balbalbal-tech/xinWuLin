using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // The saved request is already RPC/owner/CAS validated by the caller. This
    // additional immutable capability binds its ID/level to the complete server
    // skill book, rather than accepting any ID merely because an FX is absent.
    private CombatTestLearnedExecutionContext? CaptureCombatTestVisualExecution(
        CombatTestActionRequest? action, AdventureMovementState movement)
    {
        if (action is not { Action: "cast-skill" } || !_combatTestSaved || !_combatTestSkillSaved ||
            _combatTestState is not { } before || _combatTestSkillPages.Complete is not { } complete ||
            movement.Session != _combatTestStateSession || movement.Session != _combatTestSkillAcceptedSession ||
            movement.Session != _adventureMovement?.Session || before.CharacterId != movement.CharacterId ||
            before.Generation != movement.CharacterGeneration ||
            _combatTestSkillAppliedOwner != $"{before.CharacterId}:{before.Generation}:{movement.Session}" ||
            _combatTestSkillAppliedHash != before.LearnedSkillsSha256 ||
            _combatTestSkillAppliedCatalog != before.SkillCatalogSha256) return null;
        var skills = complete.Select(skill => new CombatTestLearnedExecutionSkill(
            skill.SkillId, skill.Level, skill.MaximumExecutableLevel, skill.Supported,
            skill.Passive, skill.ExecutionKind, skill.WeaponRequirementMask, skill.SourceClientSkillId)).ToArray();
        return CombatTestLearnedExecutionContext.Capture(before, movement.Session, skills, action.SkillId);
    }
}
