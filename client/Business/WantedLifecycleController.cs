using Jianxia2.Shared;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool _inWantedLifecycle;
    private long _wantedLifecycleEpoch, _wantedLifecycleConnection, _wantedLifecycleAuthentication;
    private int _wantedLifecycleCharacterGeneration;
    private WantedLifecycleReply? _wantedLifecycleReply;
    private WantedLifecyclePending? _pendingWantedLifecycle;
    private static readonly JsonSerializerOptions WantedLifecycleJson = new(JsonSerializerDefaults.Web)
    { NumberHandling = JsonNumberHandling.Strict, PropertyNameCaseInsensitive = false };
    private sealed record WantedLifecyclePending(string Id, ushort Opcode, long Epoch,
        int CharacterGeneration, long ProfileGeneration, long Revision);
    private static bool IsWantedLifecycleOpcode(ushort opcode) => opcode is WantedLifecycleOp.StateRequest or
        WantedLifecycleOp.Open or WantedLifecycleOp.Choose or WantedLifecycleOp.Close;

    private void InitializeWantedLifecycle()
    {
        _ui.WantedLifecycleEnterRequested += EnterWantedLifecycle;
        _ui.WantedLifecycleRefreshRequested += () => RequestWantedLifecycle(WantedLifecycleOp.StateRequest);
        _ui.WantedLifecycleOpenRequested += () => RequestWantedLifecycle(WantedLifecycleOp.Open);
        _ui.WantedLifecycleChoiceRequested += ChooseWantedLifecycle;
        _ui.WantedLifecycleCloseRequested += CloseWantedLifecycleDialogue;
        _ui.WantedLifecycleReturnRequested += ReturnFromWantedLifecycle;
    }
    private void EnterWantedLifecycle()
    {
        if (_inWanted || _inTraining || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState?.CharacterId != _selected || _ui.Page != "business") return;
        CloseDialogue(); _ui.CloseBusinessLocally(); _stationClick.Cancel(); _station.Clear(false);
        _wantedLifecycleEpoch++; _inWanted = _inWantedLifecycle = true;
        _wantedLifecycleConnection = _connectionGeneration; _wantedLifecycleAuthentication = _authenticationGeneration;
        _wantedLifecycleCharacterGeneration = _cachedBusinessState.Generation;
        _wantedLifecycleReply = null; _pendingWantedLifecycle = null;
        _ui.ShowWantedLifecycle(_cachedBusinessState.Name); RequestWantedLifecycle(WantedLifecycleOp.StateRequest);
    }
    private void RetireWantedLifecycle()
    {
        _wantedLifecycleEpoch++; _inWantedLifecycle = false;
        if (_pendingWantedLifecycle is { } pending) _pending.Remove(pending.Id);
        _pendingWantedLifecycle = null; _wantedLifecycleReply = null; _ui?.ResetWantedLifecycleUi();
    }
    private void ReturnFromWantedLifecycle()
    {
        if (!_inWantedLifecycle) return;
        CloseWantedLifecycleDialogue(); RetireWanted();
        if (!_authenticated || _selected == 0 || _cachedBusinessState?.CharacterId != _selected) return;
        _ui.ShowBusinessState(_cachedBusinessState);
        if (!WantedEnvelopeProbeOnly) _station.Bind(_cachedBusinessState, _authenticationGeneration);
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private bool WantedLifecycleContextMatches() => _inWantedLifecycle && _inWanted && !_inWantedTurnIn && !_inTraining &&
        _authenticated && !_leaving && _selected != 0 && _cachedBusinessState?.CharacterId == _selected &&
        _wantedLifecycleConnection == _connectionGeneration && _wantedLifecycleAuthentication == _authenticationGeneration &&
        _wantedLifecycleCharacterGeneration == _cachedBusinessState.Generation;
    private bool CanSendWantedLifecycle(ushort opcode) => WantedLifecycleContextMatches() && _pendingWantedLifecycle is null &&
        (opcode == WantedLifecycleOp.StateRequest || _wantedLifecycleReply?.State is { } state &&
            (opcode == WantedLifecycleOp.Close || state.CanOpen && opcode is WantedLifecycleOp.Open or WantedLifecycleOp.Choose));
    private void RequestWantedLifecycle(ushort opcode)
    {
        if (!CanSendWantedLifecycle(opcode)) return;
        if (opcode == WantedLifecycleOp.StateRequest)
        {
            _ui.CloseWantedLocally();
            if (_wantedLifecycleReply is not null) _wantedLifecycleReply = _wantedLifecycleReply with { Dialogue = null };
            Send(opcode, new WantedLifecycleStateRequest()); return;
        }
        if (opcode == WantedLifecycleOp.Open && _wantedLifecycleReply?.State is { } state)
            Send(opcode, new WantedLifecycleOpenRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision });
    }
    private void ChooseWantedLifecycle(BusinessDialogue dialogue, BusinessOption option)
    {
        if (!CanSendWantedLifecycle(WantedLifecycleOp.Choose) || _wantedLifecycleReply?.State is not { } state ||
            _wantedLifecycleReply.Dialogue is not { } current || !ReferenceEquals(dialogue, current) ||
            !current.Options.Any(candidate => ReferenceEquals(candidate, option) && candidate.Available)) return;
        Send(WantedLifecycleOp.Choose, new WantedLifecycleChooseRequest { ProfileGeneration = state.ProfileGeneration,
            Revision = state.Revision, Session = current.Session, DialogueRevision = current.Revision, Option = option.Token });
    }
    private void CloseWantedLifecycleDialogue()
    {
        if (!WantedLifecycleContextMatches()) return;
        _wantedLifecycleEpoch++;
        if (_pendingWantedLifecycle is { } pending) _pending.Remove(pending.Id);
        _pendingWantedLifecycle = null; _ui.CloseWantedLocally();
        if (_wantedLifecycleReply is not null) _wantedLifecycleReply = _wantedLifecycleReply with { Dialogue = null };
        if (_wantedLifecycleReply?.State is { } state)
            Send(WantedLifecycleOp.Close, new WantedLifecycleCloseRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision });
        else RequestWantedLifecycle(WantedLifecycleOp.StateRequest);
        RefreshWantedLifecycleControls();
    }
    private void TrackWantedLifecycleRequest(string id, ushort opcode)
    {
        if (!IsWantedLifecycleOpcode(opcode)) return;
        var state = _wantedLifecycleReply?.State;
        _pendingWantedLifecycle = new(id, opcode, _wantedLifecycleEpoch, _cachedBusinessState!.Generation,
            state?.ProfileGeneration ?? 0, state?.Revision ?? 0);
        RefreshWantedLifecycleControls();
    }
    private void RefreshWantedLifecycleControls()
    {
        if (_inWantedLifecycle) _ui.SetWantedLifecycleControls(_wantedLifecycleReply?.State?.CanOpen == true, _pendingWantedLifecycle is not null);
    }

    // Required properties on the new records cover all snapshot numbers. The
    // older shared base/dialogue/event records need their own explicit checks.
    private static bool WantedLifecycleWireComplete(JsonElement root)
    {
        static bool Unique(JsonElement value)
        {
            if (value.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var field in value.EnumerateObject()) if (!names.Add(field.Name) || !Unique(field.Value)) return false;
            }
            else if (value.ValueKind == JsonValueKind.Array)
                foreach (var element in value.EnumerateArray()) if (!Unique(element)) return false;
            return true;
        }
        static bool Field(JsonElement value, string name, JsonValueKind kind) =>
            value.ValueKind == JsonValueKind.Object && value.TryGetProperty(name, out var field) && field.ValueKind == kind;
        if (!Unique(root) || !Field(root, "version", JsonValueKind.Number) || !root.GetProperty("version").TryGetInt32(out int version) || version != 1 ||
            !Field(root, "requestId", JsonValueKind.String) || !Field(root, "events", JsonValueKind.Array)) return false;
        if (root.TryGetProperty("state", out var state) && state.ValueKind == JsonValueKind.Object &&
            state.TryGetProperty("tasks", out var tasks) && tasks.ValueKind == JsonValueKind.Object)
            foreach (var task in tasks.EnumerateObject())
                if (!int.TryParse(task.Name, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int taskId) ||
                    taskId.ToString(System.Globalization.CultureInfo.InvariantCulture) != task.Name ||
                    task.Value.ValueKind != JsonValueKind.Number || !task.Value.TryGetInt32(out _)) return false;
        foreach (var entry in root.GetProperty("events").EnumerateArray())
        {
            if (!Field(entry, "sequence", JsonValueKind.Number) || !entry.GetProperty("sequence").TryGetInt64(out _) ||
                !Field(entry, "kind", JsonValueKind.String) || !Field(entry, "text", JsonValueKind.String) ||
                !Field(entry, "taskId", JsonValueKind.Number) || !entry.GetProperty("taskId").TryGetInt32(out _) ||
                !Field(entry, "value", JsonValueKind.Number) || !entry.GetProperty("value").TryGetInt64(out _)) return false;
        }
        if (!root.TryGetProperty("dialogue", out var dialogue)) return false;
        if (dialogue.ValueKind == JsonValueKind.Null) return true;
        if (!Field(dialogue, "session", JsonValueKind.String) || !Field(dialogue, "revision", JsonValueKind.Number) ||
            !dialogue.GetProperty("revision").TryGetInt32(out _) || !Field(dialogue, "title", JsonValueKind.String) ||
            !Field(dialogue, "options", JsonValueKind.Array)) return false;
        foreach (var option in dialogue.GetProperty("options").EnumerateArray())
            if (!Field(option, "token", JsonValueKind.String) || !Field(option, "text", JsonValueKind.String) ||
                !option.TryGetProperty("available", out var available) || available.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                !option.TryGetProperty("unavailableReason", out var reason) || reason.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)) return false;
        return true;
    }
    private bool TryDecodeWantedLifecycleAction(Packet packet, out ActionResult result)
    {
        result = null!;
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Select(field => field.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != root.EnumerateObject().Count()) return false;
            return TryDecodeWantedTurnInAction(packet, out result);
        }
        catch (JsonException) { return false; }
    }
    private void HandleWantedLifecyclePacket(Packet packet)
    {
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            if (!WantedLifecycleWireComplete(json.RootElement)) return;
            var reply = JsonSerializer.Deserialize<WantedLifecycleReply>(packet.Payload, WantedLifecycleJson);
            if (reply is not null) HandleWantedLifecycleReply(reply, packet.Opcode == WantedLifecycleOp.Changed);
        }
        catch (JsonException) { /* Unknown or malformed data never consumes busy. */ }
        catch (InvalidDataException) { }
    }
    private static bool WantedLifecycleStateValid(WantedLifecycleReply reply)
    {
        if (reply.Version != 1 || reply.Code is null || reply.Notice is null || reply.Events is null ||
            reply.Events.Any(entry => entry is null || entry.Sequence <= 0 || entry.Kind is null || entry.Text is null) ||
            reply.Events.Select(entry => entry.Sequence).Distinct().Count() != reply.Events.Count) return false;
        var state = reply.State;
        if (state is null) return reply.ProfileGeneration == 0 && reply.Revision == 0 && reply.Dialogue is null;
        if (state.ProfileGeneration < 1 || state.Revision < 1 || reply.ProfileGeneration != state.ProfileGeneration || reply.Revision != state.Revision ||
            string.IsNullOrWhiteSpace(state.Provenance) || string.IsNullOrWhiteSpace(state.Stage) || state.AvailabilityCode is null || state.PendingEntry is null ||
            state.Tasks is null || state.InventoryItems is null || state.FreeCells < 0 || state.CurrentWeight < 0 || state.MaxWeight < 0 ||
            state.InventoryItems.Any(item => item is null || string.IsNullOrEmpty(item.Key) || item.Name is null || item.Quantity < 1 || item.UnitWeight < 0) ||
            state.InventoryItems.Select(item => item.Key).Distinct(StringComparer.Ordinal).Count() != state.InventoryItems.Count ||
            new[] { 0 }.Concat(Enumerable.Range(1100, 16)).Any(task => !state.Tasks.ContainsKey(task)) ||
            state.Tasks.Any(task => task.Value < int.MinValue || task.Value > int.MaxValue) || state.Tasks[1100] is < 0 or > 2 ||
            state.Stage is not ("idle" or "ready" or "accepting" or "waiting-arrival" or "world-active" or "spawn-unsupported" or "cancelled" or "expired" or "completed" or "interrupted")) return false;
        if (state.Selection is { } selected && (selected.SurnameId < 1 || selected.FirstnameId < 1 || selected.KillerId < 1 || selected.PositionId < 1 ||
            string.IsNullOrWhiteSpace(selected.TargetName) || string.IsNullOrWhiteSpace(selected.TemplateName) || selected.Map < 1)) return false;
        static bool TriggerValid(WantedLifecycleTriggerView? trigger, int customId) => trigger is null ||
            trigger.Handle > 0 && trigger.CustomId == customId && trigger.TriggerId > 0 && trigger.State is ("registered" or "running" or "cancelled" or "fired") &&
            !string.IsNullOrWhiteSpace(trigger.Callback) && (trigger.DeadlineUtc is null || trigger.StartedAtUtc is not null && trigger.DeadlineUtc >= trigger.StartedAtUtc);
        if (!TriggerValid(state.Timer500, 500) || !TriggerValid(state.Region600, 600) || state.Region600?.State == "running" ||
            state.Timer500 is { State: "running" } timer && (timer.StartedAtUtc is null || timer.DeadlineUtc is null)) return false;
        if (reply.Dialogue is { } dialogue && (string.IsNullOrWhiteSpace(dialogue.Session) || dialogue.Revision < 1 || dialogue.Title is null || dialogue.Options is null ||
            dialogue.Options.Any(option => option is null || option.Text is null || string.IsNullOrWhiteSpace(option.Token)) ||
            dialogue.Options.Select(option => option.Token).Distinct(StringComparer.Ordinal).Count() != dialogue.Options.Count)) return false;
        return true;
    }
    private void HandleWantedLifecycleReply(WantedLifecycleReply reply, bool changed)
    {
        if (!WantedLifecycleContextMatches() || reply.CharacterId != _selected || reply.Generation != _cachedBusinessState?.Generation ||
            !WantedLifecycleStateValid(reply)) return;
        var shown = _wantedLifecycleReply?.State;
        if (reply.State is { } incoming && !WantedRecoveryLifecycleCurrent(incoming.ProfileGeneration, incoming.Revision)) return;
        if (changed)
        {
            // Unsolicited updates need a known profile and a newer revision. No
            // request ID is borrowed from the operation interrupted by a timer.
            if (reply.RequestId != "" || reply.RequestOpcode != WantedLifecycleOp.Changed || reply.Dialogue is not null ||
                reply.State is not { } state || shown is null || state.ProfileGeneration != shown.ProfileGeneration || state.Revision <= shown.Revision) return;
            if (_pendingWantedLifecycle is { } pending)
            {
                if (pending.Epoch != _wantedLifecycleEpoch || pending.CharacterGeneration != reply.Generation ||
                    pending.ProfileGeneration != state.ProfileGeneration || state.Revision <= pending.Revision ||
                    !Match(pending.Id, pending.Opcode, out var owner) || owner.Character != _selected) return;
                _pending.Remove(pending.Id); _pendingWantedLifecycle = null;
            }
        }
        else
        {
            if (string.IsNullOrEmpty(reply.RequestId) || _pendingWantedLifecycle is not { } pending || pending.Id != reply.RequestId ||
                pending.Opcode != reply.RequestOpcode || pending.Epoch != _wantedLifecycleEpoch || pending.CharacterGeneration != reply.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (reply.Dialogue is not null && pending.Opcode is not (WantedLifecycleOp.Open or WantedLifecycleOp.Choose)) return;
            if (pending.Opcode != WantedLifecycleOp.StateRequest &&
                (reply.State is null || reply.ProfileGeneration != pending.ProfileGeneration || reply.Revision < pending.Revision)) return;
            if (shown is not null && (reply.State is null || reply.ProfileGeneration < shown.ProfileGeneration ||
                reply.ProfileGeneration == shown.ProfileGeneration && reply.Revision < shown.Revision)) return;
            _pending.Remove(reply.RequestId); _pendingWantedLifecycle = null;
        }
        if (shown?.ProfileGeneration != reply.State?.ProfileGeneration) _ui.ResetWantedLifecycleEvents();
        _wantedLifecycleReply = reply; _ui.ShowWantedLifecycleReply(reply); RefreshWantedLifecycleControls();
    }
    private bool WantedLifecycleActionMatches(ActionResult result) => WantedLifecycleContextMatches() &&
        _pendingWantedLifecycle is { } pending && pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode &&
        pending.Epoch == _wantedLifecycleEpoch && pending.CharacterGeneration == _cachedBusinessState?.Generation &&
        Match(result.RequestId, result.RequestOpcode, out var owner) && owner.Character == _selected;
    private void WantedLifecycleActionFailure(ActionResult result)
    {
        if (_pendingWantedLifecycle is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode) return;
        _pendingWantedLifecycle = null;
        if (_wantedLifecycleReply is not null) _wantedLifecycleReply = _wantedLifecycleReply with { Dialogue = null };
        _ui.CloseWantedLocally(); _ui.SetStatus("捕头任务请求未完成：" + (result.Success ? "unexpected_wanted_lifecycle_result_envelope" : result.Error) + "。请刷新服务器实际状态。", true);
        RefreshWantedLifecycleControls();
    }
}
