using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal string LastCombatVisualCaptureReason { get; private set; } = "no_cast_reply";
    internal int LastCombatVisualCaptureSkillId { get; private set; }
    internal long CombatVisualCaptureCount { get; private set; }
    private void RecordCombatVisualCapture(int skillId, string reason)
    {
        LastCombatVisualCaptureSkillId = skillId; LastCombatVisualCaptureReason = reason; CombatVisualCaptureCount++;
        // Deliberately excludes owner IDs, operation IDs, sessions and credentials.
        Godot.GD.Print(System.Text.Json.JsonSerializer.Serialize(new {
            kind = "combat_visual_capture", skillId, phase = "saved_reply_context", reason }));
    }

    // The saved request is already RPC/owner/CAS validated by the caller. This
    // additional immutable capability binds its ID/level to the complete server
    // skill book, rather than accepting any ID merely because an FX is absent.
    private CombatTestLearnedExecutionContext? CaptureCombatTestVisualExecution(
        CombatTestActionRequest? action, AdventureMovementState movement)
    {
        if (action is not { Action: "cast-skill" }) return null;
        int skillId = action.SkillId;
        CombatTestLearnedExecutionContext? Refuse(string reason)
        { RecordCombatVisualCapture(skillId, reason); return null; }
        if (!_combatTestSaved) return Refuse("snapshot_not_saved");
        if (!_combatTestSkillSaved) return Refuse("skill_book_not_saved");
        if (_combatTestState is not { } before) return Refuse("prior_state_unavailable");
        IReadOnlyList<CombatTestSkillView>? complete = CombatTestLegacySkillSync ? _combatTestSkillPages.Complete : IndependentSkillSyncReady ? _combatTestLearnedById.Values.ToArray() : null;
        if (complete is null) return Refuse("skill_sync_incomplete");
        if (movement.Session != _combatTestStateSession || movement.Session != _combatTestSkillAcceptedSession ||
            movement.Session != _adventureMovement?.Session) return Refuse("movement_session_mismatch");
        if (before.CharacterId != movement.CharacterId || before.Generation != movement.CharacterGeneration)
            return Refuse("current_owner_generation_mismatch");
        string skillSession = CombatTestLegacySkillSync ? movement.Session : _combatTestSkillSync.Session;
        if (_combatTestSkillAppliedOwner != $"{before.CharacterId}:{before.Generation}:{skillSession}")
            return Refuse("applied_skill_book_owner_mismatch");
        if (_combatTestSkillAppliedHash != (CombatTestLegacySkillSync ? before.LearnedSkillsSha256 : _combatTestSkillSync.Hash)) return Refuse("applied_learned_hash_mismatch");
        if (_combatTestSkillAppliedCatalog != before.SkillCatalogSha256) return Refuse("applied_catalog_mismatch");
        var skills = complete.Select(skill => new CombatTestLearnedExecutionSkill(
            skill.SkillId, skill.Level, skill.MaximumExecutableLevel, skill.Supported,
            skill.Passive, skill.ExecutionKind, skill.WeaponRequirementMask, skill.SourceClientSkillId)).ToArray();
        var captured = CombatTestLearnedExecutionContext.Capture(before, movement.Session, skills, action.SkillId);
        RecordCombatVisualCapture(skillId, captured is null ? "learned_execution_context_rejected" : "context_captured");
        return captured;
    }
}
