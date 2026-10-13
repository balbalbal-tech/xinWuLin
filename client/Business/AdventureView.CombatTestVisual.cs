using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private readonly CombatTestVisualReceipts _combatVisualReceipts = new();
    private CombatTestViewBinding? _combatVisualBinding;
    private CombatTestVisualAdapter? _combatTestVisual;
    internal string LastCombatCastVisualDiagnostic { get; private set; } = "no_cast_reply";
    internal int LastCombatCastVisualSkillId { get; private set; }
    internal long CombatCastVisualObservationCount { get; private set; }
    internal string CombatTestVisualDiagnostic { get; private set; } = "inactive";
    internal CombatTestVisualResult? LastCombatTestVisualResult { get; private set; }

    // Called after the controller's RPC/owner/revision/Saved gates, immediately
    // BEFORE ApplyCombatTest. A consumed Death selects the original transition;
    // following snapshot reconciliation sees Dead already matching the server.
    internal void ObserveCombatTestVisualReply(CombatTestReply reply, CombatTestActionRequest? action,
        AdventureMovementState movement, long authentication, string mapEpoch, long viewEpoch,
        CombatTestLearnedExecutionContext? learned)
    {
        if (action is { Action: "cast-skill" }) CombatTestVisualDiagnostic = "cast_reply_current_view_not_admitted";
        try { ObserveCombatTestVisualReplyCore(reply, action, movement, authentication, mapEpoch, viewEpoch, learned); }
        catch (Exception error)
        {
            // A source/engine failure cannot block the caller's next, canonical
            // saved snapshot application. Keep the consumed receipt watermark.
            CombatTestVisualDiagnostic = "original_visual_failed_without_blocking_snapshot:" + error.GetType().Name + ":" + error.Message;
            try
            {
                if (_combatTestVisual is not null && GodotObject.IsInstanceValid(_combatTestVisual))
                { _combatTestVisual.Invalidate(); _combatTestVisual.QueueFree(); }
            }
            catch (Exception) { /* The retiring native root remains the final owner. */ }
            _combatTestVisual = null; LastCombatTestVisualResult = null;
        }
        finally
        {
            if (action is { Action: "cast-skill" })
            {
                LastCombatCastVisualSkillId = action.SkillId; LastCombatCastVisualDiagnostic = CombatTestVisualDiagnostic;
                CombatCastVisualObservationCount++;
                // One bounded public diagnostic per actual cast reply. Polls do
                // not erase it; protocol identities and credentials are omitted.
                GD.Print(System.Text.Json.JsonSerializer.Serialize(new {
                    kind = "combat_visual_result", skillId = action.SkillId, reply.Accepted, reply.Saved,
                    phase = "saved_reply_presentation", reason = CombatTestVisualDiagnostic.Split(':')[0] }));
            }
        }
    }
    private void ObserveCombatTestVisualReplyCore(CombatTestReply reply, CombatTestActionRequest? action,
        AdventureMovementState movement, long authentication, string mapEpoch, long viewEpoch,
        CombatTestLearnedExecutionContext? learned)
    {
        var current = CurrentCombatViewBinding();
        if (current is null || _binding is not { } b || viewEpoch != _epoch ||
            authentication != b.Authentication || mapEpoch != b.MapEpoch ||
            movement.CharacterId != b.Character || movement.CharacterGeneration != b.Generation ||
            movement.Session != b.Session || movement.GsMap != b.GsMap || movement.ClientMap != b.ClientMap ||
            movement.PolicyId != b.Policy || movement.PolicyVersion != b.PolicyVersion || movement.NavigationSha256 != b.Navigation)
            return; // A late old-view response must not retire today's visual context.
        if (_combatVisualBinding != current)
        {
            ClearCombatTestVisual();
            if (!_combatVisualReceipts.Bind(current)) { CombatTestVisualDiagnostic = _combatVisualReceipts.Diagnostic; return; }
            _combatVisualBinding = current;
        }
        bool playable = _combatVisualReceipts.TryConsume(current, reply, action, learned, out var batch);
        CombatTestVisualDiagnostic = _combatVisualReceipts.Diagnostic;
        if (!playable) return;
        // Loading/missing actors consumes the receipt without deferring/replaying it.
        // Canonical snapshot publication remains the caller's independent next step.
        bool mainAvailable = _combatActors.TryGetValue(batch.TargetId, out var shown) && shown.Generation == batch.TargetGeneration;
        if (!IsReady || _combatRoot is null || !GodotObject.IsInstanceValid(_combatRoot) ||
            _combatRoot.IsQueuedForDeletion() || _player is null ||
            (batch.ExecutionKind != "test-proxy-circle-pulse" && !mainAvailable))
        { CombatTestVisualDiagnostic = "current_result_visual_actor_unavailable"; return; }
        if (_combatTestVisual is null || !GodotObject.IsInstanceValid(_combatTestVisual) ||
            _combatTestVisual.IsQueuedForDeletion() || _combatTestVisual.GetParent() != _combatRoot)
        {
            if (_combatTestVisual is not null && GodotObject.IsInstanceValid(_combatTestVisual))
            { _combatTestVisual.Invalidate(); _combatTestVisual.QueueFree(); }
            _combatTestVisual = new CombatTestVisualAdapter(); _combatRoot.AddChild(_combatTestVisual);
            AttachZhanmoPresentationCallbacks(_combatTestVisual);
            if (!_combatTestVisual.Activate(current, batch.CombatEpoch))
            { CombatTestVisualDiagnostic = _combatTestVisual.Diagnostic; return; }
        }
        LastCombatTestVisualResult = batch.ExecutionKind == "test-proxy-circle-pulse"
            ? _combatTestVisual.PlayArea(batch, _player, b.Generation, id =>
                _combatActors.TryGetValue(id, out var actor) ? (actor.Actor, actor.Generation) : null)
            : _combatTestVisual.Play(batch, _player, b.Generation, shown!.Actor, shown.Generation);
        CombatTestVisualDiagnostic = LastCombatTestVisualResult.Diagnostic;
    }
    // Invoke from full view retirement. The node also owns its native-root exit,
    // so generation rebuilds cancel effects/sounds even before the next packet.
    internal void ClearCombatTestVisual()
    {
        if (_combatTestVisual is not null && GodotObject.IsInstanceValid(_combatTestVisual))
        { _combatTestVisual.Invalidate(); _combatTestVisual.QueueFree(); }
        _combatTestVisual = null; _combatVisualReceipts.Retire(); _combatVisualBinding = null;
        LastCombatTestVisualResult = null; CombatTestVisualDiagnostic = "inactive";
    }
}
