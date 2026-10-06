using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Isolated source-dialogue audit. The selected authenticated business actor owns
// all requests; no client-supplied actor, NPC template, script or function exists.
public partial class BusinessMain
{
    // Internal QA-only presentation suppression. The explicit probe scene uses
    // the same production controller and transport without loading any UI asset.
    internal bool WantedEnvelopeProbeOnly { get; init; }
    private bool _inWanted;
    private long _wantedEpoch;
    private WantedReply? _wantedReply;
    private WantedPending? _pendingWanted;
    private sealed record WantedPending(string Id, ushort Opcode, long Epoch, int CharacterGeneration,
        string Assignment, long Revision, long TargetIdentity, long TargetGeneration);
    private static bool IsWantedOpcode(ushort opcode) => opcode is WantedOp.StateRequest or WantedOp.Open or WantedOp.Choose or WantedOp.Close;

    private void InitializeWanted()
    {
        _ui.WantedEnterRequested += EnterWanted;
        _ui.WantedRefreshRequested += () => RequestWanted(WantedOp.StateRequest);
        _ui.WantedOpenRequested += () => RequestWanted(WantedOp.Open);
        _ui.WantedChoiceRequested += ChooseWanted;
        _ui.WantedCloseRequested += CloseWantedDialogue;
        _ui.WantedReturnRequested += ReturnFromWanted;
    }
    private void EnterWanted()
    {
        if (_inWanted || _inTraining || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState?.CharacterId != _selected || _ui.Page != "business") return;
        CloseDialogue(); _ui.CloseBusinessLocally(); _stationClick.Cancel(); _station.Clear(false);
        _wantedEpoch++; _inWanted = true; _wantedReply = null; _pendingWanted = null;
        _ui.ShowWanted(_cachedBusinessState.Name); RequestWanted(WantedOp.StateRequest);
    }
    private void RetireWanted()
    {
        RetireWantedTurnIn();
        RetireWantedLifecycle();
        RetireWantedCombat();
        RetireWantedWarrant();
        RetireWantedRecovery();
        RetirePlayerGrowth();
        _wantedEpoch++; _inWanted = false;
        if (_pendingWanted is { } pending) _pending.Remove(pending.Id);
        _pendingWanted = null; _wantedReply = null; _ui?.ResetWantedUi();
    }
    private void ReturnFromWanted()
    {
        if (!_inWanted) return;
        CloseWantedDialogue(); RetireWanted();
        if (!_authenticated || _selected == 0) return;
        if (_cachedBusinessState is { } state && state.CharacterId == _selected)
        { _ui.ShowBusinessState(state); if (!WantedEnvelopeProbeOnly) _station.Bind(state, _authenticationGeneration); }
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private bool CanSendWanted(ushort opcode) => _inWanted && !_inWantedTurnIn && !_inWantedLifecycle && !_inWantedCombat && !_inWantedWarrant && !_inWantedRecovery && !_inPlayerGrowth && !_inTraining && _authenticated && !_leaving &&
        _selected != 0 && _cachedBusinessState?.CharacterId == _selected && _pendingWanted is null &&
        (opcode is WantedOp.StateRequest or WantedOp.Close || _wantedReply?.State?.CanOpen == true);
    private void RequestWanted(ushort opcode)
    {
        if (!CanSendWanted(opcode)) return;
        if (opcode == WantedOp.StateRequest)
        {
            // A refresh may discover a different imported assignment. A menu
            // from the previous snapshot must never survive that replacement.
            _ui.CloseWantedLocally();
            if (_wantedReply is not null) _wantedReply = _wantedReply with { Dialogue = null };
            Send(opcode, new EmptyRequest()); return;
        }
        if (opcode != WantedOp.Open || _wantedReply?.State is not { } state) return;
        Send(opcode, new WantedOpenRequest { AssignmentId = state.AssignmentId,
            TargetGeneration = state.Target.Generation, Revision = state.Revision });
    }
    private void ChooseWanted(BusinessDialogue dialogue, BusinessOption option)
    {
        if (!CanSendWanted(WantedOp.Choose) || _wantedReply?.State is not { } state ||
            _wantedReply.Dialogue is not { } current || !ReferenceEquals(dialogue, current) ||
            !current.Options.Any(candidate => ReferenceEquals(candidate, option) && candidate.Available) ||
            string.IsNullOrEmpty(current.Session) || string.IsNullOrEmpty(option.Token)) return;
        Send(WantedOp.Choose, new WantedChooseRequest { AssignmentId = state.AssignmentId,
            Session = current.Session, DialogueRevision = current.Revision, Option = option.Token });
    }
    private void CloseWantedDialogue()
    {
        if (!_inWanted) return;
        _wantedEpoch++;
        if (_pendingWanted is { } pending) _pending.Remove(pending.Id);
        _pendingWanted = null;
        if (_wantedReply is not null) _wantedReply = _wantedReply with { Dialogue = null };
        _ui.CloseWantedLocally();
        if (CanSendWanted(WantedOp.Close)) Send(WantedOp.Close, new EmptyRequest());
        RefreshWantedControls();
    }
    private void TrackWantedRequest(string id, ushort opcode)
    {
        if (!IsWantedOpcode(opcode)) return;
        var state = _wantedReply?.State;
        _pendingWanted = new(id, opcode, _wantedEpoch, _cachedBusinessState!.Generation,
            state?.AssignmentId ?? "", state?.Revision ?? 0, state?.Target.Identity ?? 0, state?.Target.Generation ?? 0);
        RefreshWantedControls();
    }
    private void RefreshWantedControls()
    {
        if (_inWanted) _ui.SetWantedControls(_wantedReply?.State?.CanOpen == true, _pendingWanted is not null);
    }
    private bool WantedEnvelopeMatches(string id, ushort opcode, uint character, int generation, out WantedPending pending)
    {
        if (_inWanted && _authenticated && !_leaving && _selected != 0 && character == _selected &&
            _pendingWanted is { } found && found.Id == id && found.Opcode == opcode && found.Epoch == _wantedEpoch &&
            generation == found.CharacterGeneration && generation == _cachedBusinessState?.Generation &&
            Match(id, opcode, out var owner) && owner.Character == _selected)
        { pending = found; return true; }
        pending = null!; return false;
    }
    private void HandleWantedReply(WantedReply reply)
    {
        if (!WantedEnvelopeMatches(reply.RequestId, reply.RequestOpcode, reply.CharacterId, reply.Generation, out var pending)) return;
        if (reply.Version != 1 || reply.Code is null || reply.Notice is null || reply.Events is null || reply.Events.Any(entry => entry is null || entry.Text is null || entry.Kind is null || entry.Sequence <= 0)) return;
        var state = reply.State;
        // A command may not switch its trusted assignment or target. Missing
        // imports are valid only on StateRequest (or a Close without state).
        if (pending.Opcode != WantedOp.StateRequest && pending.Assignment.Length > 0 &&
            (state is null || state.AssignmentId != pending.Assignment || state.Target is null ||
             state.Target.Identity != pending.TargetIdentity || state.Target.Generation != pending.TargetGeneration)) return;
        if (state is not null && (state.Target is null || state.Tasks is null || state.Provenance is null || state.AvailabilityCode is null ||
            state.Target.Name is null || state.Target.ScriptBinding is null || string.IsNullOrEmpty(state.AssignmentId) ||
            state.Revision < 1 || state.Target.Identity <= 0 || state.Target.Generation <= 0)) return;
        if (state is not null && _wantedReply?.State is { } prior && state.AssignmentId == prior.AssignmentId &&
            (state.Target.Identity != prior.Target.Identity || state.Target.Generation != prior.Target.Generation)) return;
        if (reply.Dialogue is { } dialogue && (pending.Opcode is not (WantedOp.Open or WantedOp.Choose) ||
            state is null || dialogue.Title is null || string.IsNullOrWhiteSpace(state.Target.Name) ||
            string.IsNullOrEmpty(dialogue.Session) || dialogue.Options is null || dialogue.Revision < 1 ||
            dialogue.Options.Any(option => option is null || option.Text is null || string.IsNullOrEmpty(option.Token)))) return;
        if (state is not null && _wantedReply?.State is { } shown && state.AssignmentId == shown.AssignmentId &&
            (state.Revision < shown.Revision || state.Revision < pending.Revision)) return;
        // Only a fully matched, structurally valid envelope can clear busy.
        _pending.Remove(reply.RequestId); _pendingWanted = null;
        if (state?.AssignmentId != _wantedReply?.State?.AssignmentId) _ui.ResetWantedEvents();
        _wantedReply = reply; _ui.ShowWantedReply(reply); RefreshWantedControls();
    }
    private void WantedActionFailure(ActionResult result)
    {
        if (_pendingWanted is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode ||
            pending.Epoch != _wantedEpoch || pending.CharacterGeneration != _cachedBusinessState?.Generation) return;
        // Called only after BusinessMain has matched the common envelope.
        _pendingWanted = null;
        if (!_inWanted) return;
        if (_wantedReply is not null) _wantedReply = _wantedReply with { Dialogue = null };
        string code = result.Success ? "unexpected_wanted_result_envelope" : result.Error;
        _ui.CloseWantedLocally(); _ui.SetStatus("通缉对话请求未完成：" + code + "。请刷新服务器状态。", true);
        RefreshWantedControls();
    }
}
