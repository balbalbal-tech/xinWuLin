using Jianxia2.Shared;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool _inWantedTurnIn;
    private long _wantedTurnInEpoch;
    private WantedTurnInReply? _wantedTurnInReply;
    private WantedTurnInPending? _pendingWantedTurnIn;
    private static readonly JsonSerializerOptions WantedTurnInJson = new(JsonSerializerDefaults.Web)
    { NumberHandling = JsonNumberHandling.Strict };
    private sealed record WantedTurnInPending(string Id, ushort Opcode, long Epoch,
        int CharacterGeneration, string Assignment, long AssignmentRevision, long Revision);
    private static bool IsWantedTurnInOpcode(ushort opcode) => opcode is WantedTurnInOp.StateRequest or WantedTurnInOp.Finish;

    private void InitializeWantedTurnIn()
    {
        _ui.WantedTurnInEnterRequested += EnterWantedTurnIn;
        _ui.WantedTurnInRefreshRequested += () => RequestWantedTurnIn(WantedTurnInOp.StateRequest);
        _ui.WantedTurnInFinishRequested += () => RequestWantedTurnIn(WantedTurnInOp.Finish);
        _ui.WantedTurnInCloseRequested += CloseWantedTurnInDialogue;
        _ui.WantedTurnInReturnRequested += ReturnToWanted;
    }
    private void EnterWantedTurnIn()
    {
        if (!_inWanted || _inWantedTurnIn || _inTraining || !_authenticated || _leaving ||
            _selected == 0 || _cachedBusinessState?.CharacterId != _selected || _ui.Page != "wanted" || _pendingWanted is not null) return;
        // The source-target session is retired before the separate officer handoff.
        // This creates no map NPC and asserts no radius or combat completion.
        CloseWantedDialogue(); RetireWanted(); _inWanted = true; _inWantedTurnIn = true;
        _ui.ShowWantedTurnIn(_cachedBusinessState.Name); RequestWantedTurnIn(WantedTurnInOp.StateRequest);
    }
    private void RetireWantedTurnIn()
    {
        _wantedTurnInEpoch++; _inWantedTurnIn = false;
        if (_pendingWantedTurnIn is { } pending) _pending.Remove(pending.Id);
        _pendingWantedTurnIn = null; _wantedTurnInReply = null; _ui?.ResetWantedTurnInUi();
    }
    private void ReturnToWanted()
    {
        if (!_inWantedTurnIn) return;
        RetireWantedTurnIn();
        if (!_inWanted || !_authenticated || _selected == 0 || _cachedBusinessState?.CharacterId != _selected) return;
        _ui.ShowWanted(_cachedBusinessState.Name); RequestWanted(WantedOp.StateRequest);
    }
    private bool CanSendWantedTurnIn(ushort opcode) => _inWanted && _inWantedTurnIn && !_inTraining &&
        _authenticated && !_leaving && _selected != 0 && _cachedBusinessState?.CharacterId == _selected &&
        _pendingWantedTurnIn is null && (opcode == WantedTurnInOp.StateRequest ||
        opcode == WantedTurnInOp.Finish && _wantedTurnInReply?.State?.CanFinish == true);
    private void RequestWantedTurnIn(ushort opcode)
    {
        if (!CanSendWantedTurnIn(opcode)) return;
        _ui.CloseWantedLocally();
        if (opcode == WantedTurnInOp.StateRequest) { Send(opcode, new EmptyRequest()); return; }
        if (_wantedTurnInReply?.State is not { } state) return;
        Send(opcode, new WantedTurnInFinishRequest { AssignmentId = state.AssignmentId,
            AssignmentRevision = state.AssignmentRevision, Revision = state.Revision });
    }
    private void CloseWantedTurnInDialogue()
    {
        if (!_inWantedTurnIn) return;
        _wantedTurnInEpoch++;
        if (_pendingWantedTurnIn is { } pending) _pending.Remove(pending.Id);
        _pendingWantedTurnIn = null; _ui.CloseWantedLocally();
        // Closing cannot undo a server mutation. Re-read its actual result while
        // preventing the retired envelope from reopening the dismissed dialog.
        RequestWantedTurnIn(WantedTurnInOp.StateRequest);
    }
    private void TrackWantedTurnInRequest(string id, ushort opcode)
    {
        if (!IsWantedTurnInOpcode(opcode)) return;
        var state = _wantedTurnInReply?.State;
        _pendingWantedTurnIn = new(id, opcode, _wantedTurnInEpoch, _cachedBusinessState!.Generation,
            state?.AssignmentId ?? "", state?.AssignmentRevision ?? 0, state?.Revision ?? 0);
        RefreshWantedTurnInControls();
    }
    private void RefreshWantedTurnInControls()
    {
        if (_inWantedTurnIn) _ui.SetWantedTurnInControls(_wantedTurnInReply?.State?.CanFinish == true, _pendingWantedTurnIn is not null);
    }
    private void HandleWantedTurnInPacket(Packet packet)
    {
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            if (json.RootElement.ValueKind != JsonValueKind.Object || !json.RootElement.TryGetProperty("version", out var version) ||
                version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int wireVersion) || wireVersion != 1) return;
            // WantedEventView is shared with the older target protocol, where
            // task/value are optional. This new reply must explicitly supply
            // every event value; omission must never fabricate task 0/value 0.
            if (!json.RootElement.TryGetProperty("events", out var events) || events.ValueKind != JsonValueKind.Array) return;
            foreach (var entry in events.EnumerateArray())
            {
                if (entry.ValueKind != JsonValueKind.Object ||
                    !entry.TryGetProperty("sequence", out var sequence) || sequence.ValueKind != JsonValueKind.Number || !sequence.TryGetInt64(out _) ||
                    !entry.TryGetProperty("kind", out var kind) || kind.ValueKind != JsonValueKind.String ||
                    !entry.TryGetProperty("text", out var text) || text.ValueKind != JsonValueKind.String ||
                    !entry.TryGetProperty("taskId", out var task) || task.ValueKind != JsonValueKind.Number || !task.TryGetInt32(out _) ||
                    !entry.TryGetProperty("value", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out _)) return;
            }
            var reply = JsonSerializer.Deserialize<WantedTurnInReply>(packet.Payload, WantedTurnInJson);
            if (reply is not null) HandleWantedTurnInReply(reply);
        }
        catch (JsonException) { /* A missing required field is unknown, never a zero-valued snapshot. */ }
        catch (InvalidDataException) { /* Null/malformed wire JSON cannot consume the outstanding request. */ }
    }
    private bool TryDecodeWantedTurnInAction(Packet packet, out ActionResult result)
    {
        result = null!;
        try
        {
            using var json = JsonDocument.Parse(packet.Payload); var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("version", out var version) || version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out int wireVersion) || wireVersion != 1 ||
                !root.TryGetProperty("requestId", out var id) || id.ValueKind != JsonValueKind.String ||
                !root.TryGetProperty("requestOpcode", out var opcode) || opcode.ValueKind != JsonValueKind.Number || !opcode.TryGetUInt16(out _) ||
                !root.TryGetProperty("success", out var success) || success.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                !root.TryGetProperty("error", out var error) || error.ValueKind != JsonValueKind.String) return false;
            var decoded = JsonSerializer.Deserialize<ActionResult>(packet.Payload, WantedTurnInJson);
            if (decoded is null) return false;
            result = decoded; return true;
        }
        catch (JsonException) { return false; }
    }
    private void HandleWantedTurnInReply(WantedTurnInReply reply)
    {
        if (!_inWantedTurnIn || !_inWanted || !_authenticated || _leaving || _selected == 0 ||
            reply.Version != 1 || string.IsNullOrEmpty(reply.RequestId) || reply.CharacterId != _selected ||
            _pendingWantedTurnIn is not { } pending || reply.RequestId != pending.Id ||
            reply.RequestOpcode != pending.Opcode || pending.Epoch != _wantedTurnInEpoch ||
            reply.Generation != pending.CharacterGeneration || reply.Generation != _cachedBusinessState?.Generation ||
            !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
        if (reply.Code is null || reply.Notice is null || reply.Events is null ||
            reply.Events.Any(entry => entry is null || entry.Sequence <= 0 || entry.Kind is null || entry.Text is null) ||
            reply.Events.Select(entry => entry.Sequence).Distinct().Count() != reply.Events.Count) return;
        var state = reply.State;
        if (state is not null && (string.IsNullOrWhiteSpace(state.AssignmentId) || state.AssignmentRevision < 1 || state.Revision < 1 ||
            string.IsNullOrWhiteSpace(state.Provenance) || state.AvailabilityCode is null || state.PendingEntry is null ||
            state.Tasks is null || state.InventoryItems is null || state.FreeCells < 0 || state.CurrentWeight < 0 || state.MaxWeight < 0 ||
            state.InventoryItems.Any(item => item is null || string.IsNullOrEmpty(item.Key) || item.Name is null || item.Quantity < 1 || item.UnitWeight < 0) ||
            state.InventoryItems.Select(item => item.Key).Distinct(StringComparer.Ordinal).Count() != state.InventoryItems.Count ||
            new[] { 0, 1100, 1108, 1110, 1115 }.Any(task => !state.Tasks.ContainsKey(task)) ||
            state.CanFinish && state.PendingEntry.Length > 0)) return;
        if (pending.Opcode == WantedTurnInOp.Finish && (state is null || state.AssignmentId != pending.Assignment ||
            state.AssignmentRevision < pending.AssignmentRevision || state.Revision < pending.Revision)) return;
        if (state is not null && _wantedTurnInReply?.State is { } shown && state.AssignmentId == shown.AssignmentId &&
            (state.AssignmentRevision < shown.AssignmentRevision || state.Revision < shown.Revision)) return;
        // Busy and the displayed authoritative snapshot change only after all
        // request, actor, epoch, assignment, revision and structural fences pass.
        _pending.Remove(reply.RequestId); _pendingWantedTurnIn = null;
        if (state?.AssignmentId != _wantedTurnInReply?.State?.AssignmentId) _ui.ResetWantedTurnInEvents();
        _wantedTurnInReply = reply; _ui.ShowWantedTurnInReply(reply); RefreshWantedTurnInControls();
    }
    private void WantedTurnInActionFailure(ActionResult result)
    {
        if (_pendingWantedTurnIn is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode ||
            pending.Epoch != _wantedTurnInEpoch || pending.CharacterGeneration != _cachedBusinessState?.Generation) return;
        _pendingWantedTurnIn = null;
        if (!_inWantedTurnIn) return;
        _ui.CloseWantedLocally();
        _ui.SetStatus("捕头交付请求未完成：" + (result.Success ? "unexpected_wanted_turnin_result_envelope" : result.Error) + "。请刷新服务器实际状态。", true);
        RefreshWantedTurnInControls();
    }
}
