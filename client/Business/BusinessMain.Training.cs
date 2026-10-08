using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private TrainingView _training = null!;
    private BusinessActorState? _cachedBusinessState;
    private TrainingReply? _trainingReply;
    private long _trainingEpoch;
    private bool _inTraining;
    private TrainingPending? _pendingTraining;
    private sealed record TrainingPending(string Id, ushort Opcode, long Epoch, int CharacterGeneration);
    private static bool IsTrainingOpcode(ushort opcode) => opcode is TrainingOp.StateRequest or TrainingOp.Start or TrainingOp.Strike;

    private void InitializeTraining()
    {
        _training = new(); AddChild(_training); _training.Changed += TrainingPresentationChanged;
        _training.ReplayChanged += message => { if (_inTraining) { _ui.SetTrainingReplay(message); RefreshTrainingControls(); } };
        _ui.TrainingEnterRequested += EnterTraining;
        _ui.TrainingStartRequested += () => RequestTraining(TrainingOp.Start);
        _ui.TrainingStrikeRequested += () => RequestTraining(TrainingOp.Strike);
        _ui.TrainingReturnRequested += ReturnFromTraining;
    }
    private void EnterTraining()
    {
        if (_inTraining || _inWanted || !_authenticated || _leaving || _selected == 0 || _cachedBusinessState?.CharacterId != _selected || _ui.Page != "business") return;
        CloseDialogue(); _ui.CloseBusinessLocally(); _stationClick.Cancel(); _station.Clear(false);
        _trainingEpoch++; _inTraining = true; _trainingReply = null; _pendingTraining = null;
        _ui.ShowTraining(); _training.Bind(); RequestTraining(TrainingOp.StateRequest);
    }
    private void RetireTraining(bool clearBusinessState = false)
    {
        _trainingEpoch++; _inTraining = false;
        if (_pendingTraining is { } pending) _pending.Remove(pending.Id);
        _pendingTraining = null; _trainingReply = null; _training?.Clear(false);
        if (clearBusinessState) _cachedBusinessState = null;
    }
    private void ReturnFromTraining()
    {
        if (!_inTraining) return;
        RetireTraining();
        if (!_authenticated || _selected == 0) return;
        if (_cachedBusinessState is { } state && state.CharacterId == _selected)
        { _ui.ShowBusinessState(state); if(!WantedEnvelopeProbeOnly)_station.Bind(state, _authenticationGeneration); }
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private void RequestTraining(ushort opcode)
    {
        if (!_inTraining || !_authenticated || _selected == 0 || _leaving || _pendingTraining is not null || _training.Phase == "failed") return;
        if (opcode != TrainingOp.StateRequest && (!_training.IsReady || _trainingReply is null)) return;
        if (opcode == TrainingOp.Strike && (_trainingReply?.Round?.Status != "active" || _training.Replaying)) return;
        if (opcode == TrainingOp.Start)
        { _training.CancelReplay(); _ui.SetTrainingReplay("正在向服务器请求新一轮训练…"); }
        var round = _trainingReply?.Round;
        Send(opcode, opcode == TrainingOp.StateRequest ? new EmptyRequest() : new TrainingCommandRequest { RoundId = round?.RoundId ?? "", Revision = round?.Revision ?? 0 });
    }
    private void TrackTrainingRequest(string id, ushort opcode)
    {
        if (!IsTrainingOpcode(opcode)) return;
        _pendingTraining = new(id, opcode, _trainingEpoch, _cachedBusinessState!.Generation); RefreshTrainingControls();
    }
    private void RefreshTrainingControls()
    {
        if (!_inTraining) return;
        bool ready = _training.IsReady && _trainingReply is not null;
        _ui.SetTrainingControls(ready, ready && _trainingReply?.Round?.Status == "active" && !_training.Replaying, _pendingTraining is not null);
    }
    private void HandleTrainingReply(TrainingReply reply)
    {
        if (!_inTraining || !_authenticated || _leaving || _selected == 0 || reply.CharacterId != _selected ||
            _pendingTraining is not { } pending || reply.RequestId != pending.Id || reply.RequestOpcode != pending.Opcode || pending.Epoch != _trainingEpoch ||
            reply.Generation != pending.CharacterGeneration || reply.Generation != _cachedBusinessState?.Generation ||
            !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
        // A matched envelope is still required before changing busy/state. An
        // unrelated or stale response cannot unlock an in-flight command.
        _pending.Remove(reply.RequestId); _pendingTraining = null;
        if (reply.Profile is null) { _ui.SetStatus("服务器训练档案缺失，请返回后重试", true); RefreshTrainingControls(); return; }
        if (_trainingReply?.Round is { } shown && (reply.Round is null || reply.Round.Revision < shown.Revision))
        {
            _ui.SetStatus("忽略旧训练快照；当前HP与版本保持不变", true); RefreshTrainingControls();
            if (reply.RequestOpcode != TrainingOp.StateRequest) RequestTraining(TrainingOp.StateRequest);
            return;
        }
        _trainingReply = reply; _ui.ShowTrainingReply(reply);
        _training.Apply(reply.Round, reply.Accepted && reply.RequestOpcode == TrainingOp.Strike);
        RefreshTrainingControls();
        if (!reply.Accepted && reply.RequestOpcode != TrainingOp.StateRequest) RequestTraining(TrainingOp.StateRequest);
    }
    private void TrainingActionFailure(ActionResult result)
    {
        if (_pendingTraining is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode || pending.Epoch != _trainingEpoch) return;
        _pendingTraining = null;
        if (_inTraining) { _training.CancelReplay(); _ui.SetStatus("训练请求未完成：" + result.Error + "。可返回后重新同步。", true); RefreshTrainingControls(); if (result.RequestOpcode != TrainingOp.StateRequest) RequestTraining(TrainingOp.StateRequest); }
    }
    private void TrainingPresentationChanged(string phase, string message)
    {
        if (!_inTraining || _ui.Page != "training") return;
        _ui.SetTrainingPresentation(message);
        if (phase == "failed")
        {
            _trainingEpoch++;
            if (_pendingTraining is { } pending) _pending.Remove(pending.Id);
            _pendingTraining = null; _training.CancelReplay();
        }
        RefreshTrainingControls();
    }
    private void PresentBusinessState(BusinessActorState state)
    {
        if (!OrdinaryGrowthActorObserved(state)) return;
        // Within one character generation, older snapshots cannot undo committed travel.
        if (_cachedBusinessState is { } newer && newer.CharacterId == state.CharacterId && newer.Generation == state.Generation &&
            state.Revision < newer.Revision) return;
        bool changed = _cachedBusinessState is { } old && (old.CharacterId != state.CharacterId || old.Generation != state.Generation);
        bool moved = _cachedBusinessState is { } prior && (prior.GsMap != state.GsMap || prior.X != state.X || prior.Y != state.Y);
        bool levelChanged = _cachedBusinessState is { } oldLevel && oldLevel.Level != state.Level;
        if (state.Adventure is { } self) state = state with { Adventure = CurrentOrdinaryGrowthPlayer(self) };
        _cachedBusinessState = state;
        if (levelChanged && (_pendingDialogue is not null || _ui.BusinessDialogue is not null)) { CloseDialogue(); _ui.CloseBusinessLocally(); }
        if (_inTraining && (changed || levelChanged)) RetireTraining();
        if (_inWanted && (changed || _inWantedCombat && (moved || levelChanged))) RetireWanted();
        bool adventure = AdventureActorObserved(state);
        if (!adventure && !_inTraining && !_inWanted) { _ui.ShowBusinessState(state); if(!WantedEnvelopeProbeOnly)_station.Bind(state, _authenticationGeneration); }
        WantedWarrantActorObserved(state);
        WantedRecoveryActorObserved(state);
        PlayerGrowthActorObserved(state);
        RequestEvents();
    }
}
