using System.Collections.ObjectModel;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual;

// NEW test-world visual receipt policy. It is deliberately separate from the
// ActiveSkill Whole/Ordinary contracts and never creates a gameplay event.
internal sealed record CombatTestVisualBatch(CombatTestViewBinding Binding, string CombatEpoch,
    string OperationId, int SkillId, int SkillLevel, long TargetId, int TargetGeneration,
    long TargetRevision, string TargetModelPath, IReadOnlyList<CombatTestCombatEvent> Events)
{
    internal long FirstEventId => Events[0].EventId;
    internal long LastEventId => Events[^1].EventId;
    internal bool TargetDied => Events.Any(e => e.Kind == "Death");
}

/// <summary>Consumes an already owner-validated, saved response. Only the exact
/// current cast command can yield a visual batch. Reads/replay/recovery establish
/// watermarks without presenting history. Rejected visuals are never retried.</summary>
internal sealed class CombatTestVisualReceipts
{
    private readonly CombatTestMonsterProjection _projection = new();
    private long _watermark;
    internal string Diagnostic { get; private set; } = "inactive";
    internal bool LastSnapshotAccepted { get; private set; }
    internal long Watermark => _watermark;
    internal bool Bind(CombatTestViewBinding binding)
    {
        var previous = _projection.Frame?.Binding;
        if (!_projection.Bind(binding)) { Retire(); return Reject("invalid_visual_view_binding"); }
        if (previous != binding) _watermark = 0;
        Diagnostic = "awaiting_visual_baseline"; return true;
    }
    internal void Retire() { _projection.Retire(); _watermark = 0; LastSnapshotAccepted = false; Diagnostic = "inactive"; }
    internal bool ObserveSnapshot(CombatTestViewBinding captured, CombatTestState state)
    {
        LastSnapshotAccepted = false;
        if (!_projection.TryApply(captured, state)) return Reject(_projection.Diagnostic);
        LastSnapshotAccepted = true;
        _watermark = Math.Max(_watermark, state.Combat!.LastEventId);
        Diagnostic = "snapshot_without_historical_replay"; return true;
    }

    internal bool TryConsume(CombatTestViewBinding captured, CombatTestReply reply,
        CombatTestActionRequest? command, out CombatTestVisualBatch batch)
    {
        batch = null!;
        LastSnapshotAccepted = false;
        if (!reply.Saved || reply.State is not { } state) return Reject("unsaved_visual_reply");
        var before = _projection.Frame; long previousWatermark = _watermark;
        // Commit the validated snapshot even when its visual receipt is ineligible.
        // A later response/read cannot upgrade a suppressed old cast into animation.
        if (!ObserveSnapshot(captured, state)) return false;
        if (before is null) return Reject("initial_snapshot_without_historical_replay");
        if (!reply.Accepted || reply.WasReplay || reply.RequestOpcode != CombatTestOp.Command ||
            command is not { Action: "cast-skill" } || command.RequestId != reply.RequestId ||
            command.OperationId is not { Length: 32 } || !command.OperationId.All(char.IsAsciiHexDigit))
            return Reject("read_replay_or_unmatched_command_without_visuals");
        if (before.Binding != captured || command.Generation != captured.CharacterGeneration ||
            command.MovementSession != captured.MovementSession || command.CombatEpoch != before.CombatEpoch ||
            command.ExpectedActorRevision < before.ActorRevision || command.ExpectedPlayerRevision < before.PlayerRevision ||
            command.ExpectedTestRevision != before.StateRevision || command.SkillId is not (35 or 36 or 39) || command.SkillLevel < 1)
            return Reject("visual_command_baseline_mismatch");
        var oldTarget = before.Monsters.SingleOrDefault(m => m.EntityId == command.TargetId);
        var combat = state.Combat!;
        var target = combat.Monsters.SingleOrDefault(m => m.EntityId == command.TargetId);
        if (oldTarget is not { Alive: true } || target is null ||
            oldTarget.Generation != command.TargetGeneration || target.Generation != command.TargetGeneration ||
            oldTarget.Revision != command.ExpectedTargetRevision || target.Revision != oldTarget.Revision + 1 ||
            target.ModelResource != oldTarget.ModelResource || state.Revision <= command.ExpectedTestRevision ||
            state.ActorRevision <= command.ExpectedActorRevision || state.PlayerRevision <= command.ExpectedPlayerRevision)
            return Reject("visual_target_generation_or_revision_mismatch");
        if (combat.Events is null || combat.Events.Count > 128 || combat.Events.Any(e => e is null)) return Reject("visual_event_budget");
        var events = combat.Events.Where(e => e.OperationId == command.OperationId).ToArray();
        if (events.Length is < 3 or > 6 || events[0].EventId <= previousWatermark ||
            events[0].EventId != before.LastEventId + 1 || events[^1].EventId != combat.LastEventId)
            return Reject("historical_partial_or_gapped_visual_operation");
        for (int i = 0; i < events.Length; i++)
        {
            var e = events[i];
            if (e.SkillId != command.SkillId || e.SkillLevel != command.SkillLevel || e.TargetId != target.EntityId ||
                e.TargetGeneration != target.Generation || e.EventId != events[0].EventId + i ||
                e.ServerTimeMs != events[0].ServerTimeMs || e.ServerTimeMs < 0 || e.ServerTimeMs > combat.ServerTimeMs ||
                e.ManaBefore != events[0].ManaBefore || e.ManaAfter != state.Mana || e.ManaBefore < e.ManaAfter ||
                e.Damage < 0 || e.HpBefore < 0 || e.HpAfter < 0 || e.PlayerHpBefore < 0 || e.PlayerHpAfter < 0)
                return Reject("inconsistent_visual_event_identity");
        }
        if (!OrderedSingleImpact(events, oldTarget.Hp, target.Hp, state.Hp))
            return Reject("invalid_single_impact_visual_sequence");
        batch = new(captured, combat.Epoch, command.OperationId, command.SkillId, command.SkillLevel,
            target.EntityId, target.Generation, target.Revision, oldTarget.ModelPath,
            new ReadOnlyCollection<CombatTestCombatEvent>(events));
        Diagnostic = "current_saved_command_visual_batch"; return true;
    }

    // Cross-check server receipts, never calculate a hit roll or damage formula.
    private static bool OrderedSingleImpact(CombatTestCombatEvent[] e, int beforeHp, int afterHp, int playerHp)
    {
        var cast = e[0]; var result = e[1];
        if (cast.Kind != "Cast" || cast.Damage != 0 || cast.HpBefore != beforeHp || cast.HpAfter != beforeHp ||
            cast.PlayerHpBefore <= 0 || cast.PlayerHpAfter != cast.PlayerHpBefore ||
            result.HpBefore != beforeHp || result.HpAfter != afterHp || result.PlayerHpBefore != cast.PlayerHpBefore ||
            result.PlayerHpAfter != cast.PlayerHpBefore) return false;
        int next = 2;
        if (result.Kind == "Damage")
        {
            if (result.Damage <= 0 || (long)result.HpBefore - result.HpAfter != result.Damage ||
                next >= e.Length || !Stationary(e[next++], "Hurt", afterHp, cast.PlayerHpBefore)) return false;
            if (afterHp == 0 && (next >= e.Length || !Stationary(e[next++], "Death", 0, cast.PlayerHpBefore))) return false;
        }
        else if (result.Kind != "Miss" || result.Damage != 0 || beforeHp != afterHp) return false;
        int finalPlayerHp = cast.PlayerHpBefore;
        if (next < e.Length && e[next].Kind is "Retaliation" or "PlayerDeath")
        {
            var reaction = e[next++];
            if (afterHp <= 0 || reaction.HpBefore != afterHp || reaction.HpAfter != afterHp ||
                reaction.PlayerHpBefore != cast.PlayerHpBefore || reaction.Damage <= 0 ||
                (long)reaction.PlayerHpBefore - reaction.PlayerHpAfter != reaction.Damage ||
                (reaction.PlayerHpAfter == 0 ? reaction.Kind != "PlayerDeath" : reaction.Kind != "Retaliation")) return false;
            finalPlayerHp = reaction.PlayerHpAfter;
        }
        return next == e.Length - 1 && playerHp == finalPlayerHp && Stationary(e[next], "Completed", afterHp, finalPlayerHp);
    }
    private static bool Stationary(CombatTestCombatEvent e, string kind, int hp, int playerHp) =>
        e.Kind == kind && e.Damage == 0 && e.HpBefore == hp && e.HpAfter == hp &&
        e.PlayerHpBefore == playerHp && e.PlayerHpAfter == playerHp;
    private bool Reject(string code) { Diagnostic = code; return false; }
}
