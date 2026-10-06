using Jianxia2.Shared;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // QA can render the real model while retaining the existing explicit source
    // UI suppression. This is not evidence that the missing original UI loaded.
    internal bool WantedCombatRenderProbe { get; init; }
    internal event Action<WantedCombatReply>? WantedCombatReplyObserved;
    private WantedCombatView _wantedCombat = null!;
    private bool _inWantedCombat;
    private long _wantedCombatEpoch, _wantedCombatConnection, _wantedCombatAuthentication;
    private int _wantedCombatCharacterGeneration;
    private long _wantedCombatSelectedId, _wantedCombatSelectedGeneration;
    private WantedCombatReply? _wantedCombatReply;
    private WantedCombatPending? _pendingWantedCombat;
    private static readonly JsonSerializerOptions WantedCombatJson = new(JsonSerializerDefaults.Web)
    { NumberHandling = JsonNumberHandling.Strict, PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 24 };
    private sealed record WantedCombatPending(string Id, ushort Opcode, long Epoch, int CharacterGeneration,
        long ProfileGeneration, long ProfileRevision, long CombatRevision, long EntityId, long EntityGeneration);
    private static bool IsWantedCombatOpcode(ushort opcode) => opcode is WantedCombatOp.StateRequest or
        WantedCombatOp.OpenTarget or WantedCombatOp.ChooseTarget or WantedCombatOp.Attack or WantedCombatOp.CloseTarget;

    private void InitializeWantedCombat()
    {
        _wantedCombat = new(); AddChild(_wantedCombat); _wantedCombat.Changed += WantedCombatPresentationChanged;
        _wantedCombat.ReplayChanged += message => { if (_inWantedCombat) { _ui.SetWantedCombatPresentation(message); RefreshWantedCombatControls(); } };
        _ui.WantedCombatEnterRequested += EnterWantedCombat;
        _ui.WantedCombatRefreshRequested += () => RequestWantedCombat(WantedCombatOp.StateRequest);
        _ui.WantedCombatOpenRequested += () => RequestWantedCombat(WantedCombatOp.OpenTarget);
        _ui.WantedCombatAttackRequested += () => RequestWantedCombat(WantedCombatOp.Attack);
        _ui.WantedCombatChoiceRequested += ChooseWantedCombat;
        _ui.WantedCombatTargetSelected += SelectWantedCombatTarget;
        _ui.WantedCombatCloseRequested += CloseWantedCombatDialogue;
        _ui.WantedCombatReturnRequested += ReturnFromWantedCombat;
    }
    private void EnterWantedCombat()
    {
        if (_inWanted || _inTraining || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState?.CharacterId != _selected || _ui.Page != "business") return;
        CloseDialogue(); _ui.CloseBusinessLocally(); _stationClick.Cancel(); _station.Clear(false);
        _wantedCombatEpoch++; _inWanted = _inWantedCombat = true;
        _wantedCombatConnection = _connectionGeneration; _wantedCombatAuthentication = _authenticationGeneration;
        _wantedCombatCharacterGeneration = _cachedBusinessState.Generation;
        _wantedCombatReply = null; _pendingWantedCombat = null; _wantedCombatSelectedId = _wantedCombatSelectedGeneration = 0;
        _ui.ShowWantedCombat(_cachedBusinessState.Name);
        if (!WantedEnvelopeProbeOnly || WantedCombatRenderProbe) _wantedCombat.Bind(_selected);
        RequestWantedCombat(WantedCombatOp.StateRequest);
    }
    private void RetireWantedCombat()
    {
        _wantedCombatEpoch++; _inWantedCombat = false;
        if (_pendingWantedCombat is { } pending) _pending.Remove(pending.Id);
        _pendingWantedCombat = null; _wantedCombatReply = null; _wantedCombatSelectedId = _wantedCombatSelectedGeneration = 0; _wantedCombat?.Clear(false); _ui?.ResetWantedCombatUi();
    }
    private void ReturnFromWantedCombat()
    {
        if (!_inWantedCombat) return;
        CloseWantedCombatDialogue(); RetireWanted();
        if (!_authenticated || _selected == 0 || _cachedBusinessState?.CharacterId != _selected) return;
        _ui.ShowBusinessState(_cachedBusinessState);
        if (!WantedEnvelopeProbeOnly) _station.Bind(_cachedBusinessState, _authenticationGeneration);
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private bool WantedCombatContextMatches() => _inWantedCombat && _inWanted && !_inWantedLifecycle && !_inWantedTurnIn && !_inTraining &&
        _authenticated && !_leaving && _selected != 0 && _cachedBusinessState?.CharacterId == _selected &&
        _wantedCombatConnection == _connectionGeneration && _wantedCombatAuthentication == _authenticationGeneration &&
        _wantedCombatCharacterGeneration == _cachedBusinessState.Generation;
    private WantedCombatEntityView? WantedCombatTarget => _wantedCombatReply?.Snapshot?.Entities.FirstOrDefault(entity =>
        entity.EntityId == _wantedCombatSelectedId && entity.EntityGeneration == _wantedCombatSelectedGeneration);
    private void SelectWantedCombatTarget(long entityId, long generation)
    {
        if (!WantedCombatContextMatches() || _pendingWantedCombat is not null ||
            _wantedCombatReply?.Snapshot?.Entities.FirstOrDefault(entity => entity.EntityId == entityId && entity.EntityGeneration == generation) is not { } target) return;
        if (_wantedCombatSelectedId == target.EntityId && _wantedCombatSelectedGeneration == target.EntityGeneration) return;
        if (_wantedCombatReply.Dialogue is not null) { CloseWantedCombatDialogue(); return; }
        _wantedCombatSelectedId = target.EntityId; _wantedCombatSelectedGeneration = target.EntityGeneration;
        _ui.ShowWantedCombatReply(_wantedCombatReply, target.EntityId, target.EntityGeneration); RefreshWantedCombatControls();
    }
    private bool CanSendWantedCombat(ushort opcode)
    {
        if (!WantedCombatContextMatches() || _pendingWantedCombat is not null) return false;
        if (opcode == WantedCombatOp.StateRequest) return true;
        if (_wantedCombatReply?.Snapshot is null || WantedCombatTarget is not { } target) return false;
        if (opcode == WantedCombatOp.CloseTarget) return true;
        if ((!WantedEnvelopeProbeOnly || WantedCombatRenderProbe) && !_wantedCombat.IsReady) return false;
        return opcode switch {
            WantedCombatOp.OpenTarget => target.CanTalk,
            WantedCombatOp.ChooseTarget => target.CanTalk && _wantedCombatReply.Dialogue is not null,
            WantedCombatOp.Attack => target.CanAttack && _wantedCombatReply.Snapshot.Player is { Hp: > 0 },
            _ => false };
    }
    private WantedCombatTargetRequest WantedCombatCommand()
    {
        var state = _wantedCombatReply!.Snapshot!; var target = WantedCombatTarget!;
        return new() { ProfileGeneration = state.ProfileGeneration, ProfileRevision = state.ProfileRevision,
            CombatRevision = state.CombatRevision, EntityId = target.EntityId, EntityGeneration = target.EntityGeneration };
    }
    private void RequestWantedCombat(ushort opcode)
    {
        if (!CanSendWantedCombat(opcode)) return;
        if (opcode == WantedCombatOp.StateRequest)
        {
            _ui.CloseWantedLocally();
            if (_wantedCombatReply is not null) _wantedCombatReply = _wantedCombatReply with { Dialogue = null };
            Send(opcode, new WantedCombatStateRequest()); return;
        }
        if (opcode is WantedCombatOp.OpenTarget or WantedCombatOp.Attack) Send(opcode, WantedCombatCommand());
    }
    private void ChooseWantedCombat(BusinessDialogue dialogue, BusinessOption option)
    {
        if (!CanSendWantedCombat(WantedCombatOp.ChooseTarget) || _wantedCombatReply?.Dialogue is not { } current ||
            !ReferenceEquals(dialogue, current) || !current.Options.Any(candidate => ReferenceEquals(candidate, option) && candidate.Available)) return;
        var command = WantedCombatCommand();
        Send(WantedCombatOp.ChooseTarget, new WantedCombatChooseRequest {
            ProfileGeneration = command.ProfileGeneration, ProfileRevision = command.ProfileRevision, CombatRevision = command.CombatRevision,
            EntityId = command.EntityId, EntityGeneration = command.EntityGeneration, Session = current.Session,
            DialogueRevision = current.Revision, Option = option.Token });
    }
    private void CloseWantedCombatDialogue()
    {
        if (!WantedCombatContextMatches()) return;
        _wantedCombatEpoch++;
        if (_pendingWantedCombat is { } pending) _pending.Remove(pending.Id);
        _pendingWantedCombat = null; _ui.CloseWantedLocally(); _wantedCombat.CancelReplay();
        if (_wantedCombatReply is not null) _wantedCombatReply = _wantedCombatReply with { Dialogue = null };
        if (CanSendWantedCombat(WantedCombatOp.CloseTarget)) Send(WantedCombatOp.CloseTarget, WantedCombatCommand());
        else RequestWantedCombat(WantedCombatOp.StateRequest);
        RefreshWantedCombatControls();
    }
    private void TrackWantedCombatRequest(string id, ushort opcode)
    {
        if (!IsWantedCombatOpcode(opcode)) return;
        var state = _wantedCombatReply?.Snapshot; var target = WantedCombatTarget;
        _pendingWantedCombat = new(id, opcode, _wantedCombatEpoch, _cachedBusinessState!.Generation,
            state?.ProfileGeneration ?? 0, state?.ProfileRevision ?? 0, state?.CombatRevision ?? 0, target?.EntityId ?? 0, target?.EntityGeneration ?? 0);
        RefreshWantedCombatControls();
    }
    private void RefreshWantedCombatControls()
    {
        if (_inWantedCombat) _ui.SetWantedCombatControls(CanSendWantedCombat(WantedCombatOp.OpenTarget), CanSendWantedCombat(WantedCombatOp.Attack), _pendingWantedCombat is not null);
    }
    private void WantedCombatPresentationChanged(string phase, string message)
    {
        if (!_inWantedCombat || _ui.Page != "wanted-combat") return;
        _ui.SetWantedCombatPresentation(message);
        if (phase == "failed")
        {
            _wantedCombatEpoch++;
            if (_pendingWantedCombat is { } pending) _pending.Remove(pending.Id);
            _pendingWantedCombat = null; _wantedCombat.CancelReplay(); _ui.CloseWantedLocally();
            if (_wantedCombatReply is not null) _wantedCombatReply = _wantedCombatReply with { Dialogue = null };
        }
        RefreshWantedCombatControls();
    }
    private static bool WantedCombatWireComplete(JsonElement root)
    {
        static bool Unique(JsonElement value)
        {
            if (value.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var field in value.EnumerateObject()) if (!names.Add(field.Name) || !Unique(field.Value)) return false;
            }
            else if (value.ValueKind == JsonValueKind.Array)
                foreach (var child in value.EnumerateArray()) if (!Unique(child)) return false;
            return true;
        }
        static bool Field(JsonElement value, string key, JsonValueKind kind) => value.ValueKind == JsonValueKind.Object && value.TryGetProperty(key, out var field) && field.ValueKind == kind;
        if (!Unique(root) || !Field(root, "version", JsonValueKind.Number) || !root.GetProperty("version").TryGetInt32(out int version) || version != 1 ||
            !Field(root, "requestId", JsonValueKind.String) || !root.TryGetProperty("dialogue", out var dialogue)) return false;
        if (dialogue.ValueKind == JsonValueKind.Null) return true;
        if (!Field(dialogue, "session", JsonValueKind.String) || !Field(dialogue, "revision", JsonValueKind.Number) ||
            !dialogue.GetProperty("revision").TryGetInt32(out _) || !Field(dialogue, "title", JsonValueKind.String) || !Field(dialogue, "options", JsonValueKind.Array)) return false;
        foreach (var option in dialogue.GetProperty("options").EnumerateArray())
            if (!Field(option, "token", JsonValueKind.String) || !Field(option, "text", JsonValueKind.String) ||
                !option.TryGetProperty("available", out var available) || available.ValueKind is not (JsonValueKind.True or JsonValueKind.False) ||
                !option.TryGetProperty("unavailableReason", out var reason) || reason.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)) return false;
        return true;
    }
    private void HandleWantedCombatPacket(Packet packet)
    {
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            if (!WantedCombatWireComplete(json.RootElement)) return;
            var reply = JsonSerializer.Deserialize<WantedCombatReply>(packet.Payload, WantedCombatJson);
            if (reply is not null) HandleWantedCombatReply(reply, packet.Opcode == WantedCombatOp.Changed);
        }
        catch (JsonException) { }
        catch (InvalidDataException) { }
    }
    private static bool WantedCombatStatsValid(WantedCombatStatsView? stats, int maxHp) => stats is not null &&
        stats.MaxHp == maxHp && maxHp is >= 1 and <= 1_000_000 && stats.AttackMinimum is >= 1 and <= 100_000 &&
        stats.AttackMaximumExclusive > stats.AttackMinimum && stats.AttackMaximumExclusive <= 100_001 &&
        stats.Hit is >= 0 and <= 1_000_000 && stats.Dodge is >= 1 and <= 1_000_000 && stats.FixedDefense is >= 0 and <= 100_000 &&
        stats.PercentDefense is >= 0 and <= 100 && stats.PenetrationPercent is >= 0 and <= 100 && stats.Series == 0;
    private static bool WantedCombatExperienceValid(WantedCombatPlayerView player) => player.ExperiencePolicy switch
    {
        // Existing profiles retain their declared no-level-change boundary.
        "explicit-known-no-level-change-v1" => player.Level >= 1 && player.Experience >= 0 &&
            player.NextLevelExperience > player.Experience,
        // Ordinary source EXP is stored independently from actual level. A
        // crossed threshold is legal; only the host can change either value.
        "source-ordinary-exp-v1" => player.Level is >= 1 and <= 99 &&
            player.Experience is >= 0 and <= 2_000_000_000 &&
            player.NextLevelExperience is > 0 and <= 2_000_000_000,
        _ => false
    };
    private static bool WantedCombatStateValid(WantedCombatReply reply)
    {
        if (reply.Version != 1 || reply.Code is null || reply.Notice is null || reply.Events is null || reply.Events.Count > 256 ||
            reply.Events.Any(entry => entry is null || entry.Sequence <= 0 || entry.Kind is null || entry.Text is null ||
                entry.EntityId is < 0 or > int.MaxValue || entry.EntityGeneration < 0 ||
                ((entry.EntityId == 0 || entry.EntityGeneration == 0) && (entry.EntityId != 0 || entry.EntityGeneration != 0 || entry.Actor != "system" || entry.Target != "system")) ||
                entry.Kind is not ("spawn" or "attack" or "miss" or "hurt" or "death" or "source" or "expiry" or "error") || entry.Actor is not ("player" or "target" or "system") ||
                entry.Target is not ("player" or "target" or "system") || entry.Damage < 0 || entry.HpBefore < 0 || entry.HpAfter < 0 ||
                entry.Kind is ("attack" or "miss") && (entry.Actor == entry.Target || entry.Actor == "system" || entry.Target == "system" ||
                    entry.HpAfter != Math.Max(0, (long)entry.HpBefore - entry.Damage) || !entry.Hit && entry.Damage != 0 ||
                    entry.Kind == "attack" && !entry.Hit || entry.Kind == "miss" && entry.Hit)) ||
            reply.Events.Select(entry => entry.Sequence).Distinct().Count() != reply.Events.Count) return false;
        var state = reply.Snapshot;
        if (state is null) return reply.Dialogue is null && reply.Events.Count == 0 && !reply.Accepted;
        if (state.ProfileGeneration < 1 || state.ProfileRevision < 1 || state.CombatRevision < 0 || state.LastEventSequence < 0 ||
            string.IsNullOrWhiteSpace(state.ProfileSetId) || state.ConfigurationRevision < 1 || state.ConfigurationSha256 is not { Length: 64 } ||
            state.ConfigurationSha256.Any(c => !char.IsAsciiHexDigit(c)) || state.Entities is null || state.Entities.Count > 16 || state.Entities.Any(entity => entity is null) || state.Entities.Select(entity => entity.EntityId).Distinct().Count() != state.Entities.Count ||
            reply.Events.Any(entry => entry.Sequence > state.LastEventSequence)) return false;
        if (state.Player is { } player && (string.IsNullOrWhiteSpace(player.ProfileId) || player.ProfileRevision < 1 ||
            string.IsNullOrWhiteSpace(player.Provenance) || !WantedCombatStatsValid(player.Stats, player.MaxHp) || player.Hp < 0 || player.Hp > player.MaxHp || player.SourceMap < 1 ||
            !WantedCombatExperienceValid(player))) return false;
        foreach (var target in state.Entities)
            if (target is null || target.EntityId is <= 0 or > int.MaxValue || target.EntityGeneration <= 0 || target.TemplateId < 1 || target.Kind is not ("main" or "companion") ||
                string.IsNullOrWhiteSpace(target.Name) || string.IsNullOrWhiteSpace(target.ProfileId) || target.ProfileRevision < 1 || string.IsNullOrWhiteSpace(target.Provenance) ||
                target.SourceMap < 1 || target.Status is not ("spawning" or "talk" or "fighting" or "dead" or "expired" or "despawned" or "blocked") || !WantedCombatStatsValid(target.Stats, target.MaxHp) || target.Hp < 0 || target.Hp > target.MaxHp ||
                target.Status == "dead" && target.Hp != 0 || target.Hp == 0 && (target.CanTalk || target.CanAttack) || target.CanTalk && target.Status != "talk" || target.CanAttack && target.Status != "fighting" || target.CanAttack && (state.Player is not { Hp: > 0 } || target.CanTalk)) return false;
        if (reply.Dialogue is { } dialogue && (state.Entities.Count == 0 ||
            string.IsNullOrWhiteSpace(dialogue.Session) || dialogue.Revision < 1 || dialogue.Title is null || dialogue.Options is null ||
            dialogue.Options.Count > 64 || dialogue.Options.Count > 0 && !state.Entities.Any(entity => entity.CanTalk) || dialogue.Options.Any(option => option is null || option.Text is null || string.IsNullOrWhiteSpace(option.Token)) ||
            dialogue.Options.Select(option => option.Token).Distinct(StringComparer.Ordinal).Count() != dialogue.Options.Count)) return false;
        return true;
    }
    private void HandleWantedCombatReply(WantedCombatReply reply, bool changed)
    {
        if (!WantedCombatContextMatches() || reply.CharacterId != _selected || reply.Generation != _cachedBusinessState?.Generation || !WantedCombatStateValid(reply)) return;
        var shown = _wantedCombatReply?.Snapshot; var state = reply.Snapshot;
        if (!WantedCombatNotOlder(state, ObservedWantedCombat) || !PlayerGrowthCombatCurrent(state) ||
            state is not null && !WantedRecoveryLifecycleCurrent(state.ProfileGeneration, state.ProfileRevision)) return;
        if (shown is not null && (state is null || state.ProfileGeneration < shown.ProfileGeneration || state.ProfileGeneration == shown.ProfileGeneration &&
            (state.ProfileRevision < shown.ProfileRevision || state.CombatRevision < shown.CombatRevision || state.LastEventSequence < shown.LastEventSequence ||
             state.ProfileSetId != shown.ProfileSetId || state.ConfigurationRevision != shown.ConfigurationRevision || state.ConfigurationSha256 != shown.ConfigurationSha256))) return;
        if (shown is not null && state is not null && state.ProfileGeneration == shown.ProfileGeneration &&
            state.Entities.Any(entity => shown.Entities.Any(previous => previous.EntityId == entity.EntityId && previous.EntityGeneration > entity.EntityGeneration))) return;
        // A changed derived profile invalidates the old command/replay context.
        // An unsolicited push may retire it, but can never unlock its commands.
        if (changed && reply.RequestId == "" && reply.RequestOpcode == WantedCombatOp.Changed &&
            state is not null && shown is not null && state.ProfileGeneration == shown.ProfileGeneration &&
            state.CombatRevision > shown.CombatRevision && PlayerGrowthDerivedProfileChanged(shown.Player, state.Player))
        {
            ObserveWantedCombat(state); RetireWanted();
            _ui.ShowBusinessState(_cachedBusinessState!);
            _ui.SetStatus("角色派生属性已更新；旧攻击、对话与回放已结束，请重新核对服务器状态。", true);
            Send(BusinessOp.StateRequest, new EmptyRequest()); return;
        }
        if (changed)
        {
            if (reply.RequestId != "" || reply.RequestOpcode != WantedCombatOp.Changed || reply.Dialogue is not null || state is null || shown is null ||
                state.ProfileGeneration != shown.ProfileGeneration || state.CombatRevision == shown.CombatRevision && state.ProfileRevision == shown.ProfileRevision) return;
            if (_pendingWantedCombat is { } pending)
            {
                if (pending.Epoch != _wantedCombatEpoch || pending.CharacterGeneration != reply.Generation || pending.ProfileGeneration != state.ProfileGeneration ||
                    !Match(pending.Id, pending.Opcode, out var owner) || owner.Character != _selected) return;
                _pending.Remove(pending.Id); _pendingWantedCombat = null;
            }
        }
        else
        {
            if (string.IsNullOrEmpty(reply.RequestId) || _pendingWantedCombat is not { } pending || pending.Id != reply.RequestId ||
                pending.Opcode != reply.RequestOpcode || pending.Epoch != _wantedCombatEpoch || pending.CharacterGeneration != reply.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (reply.Dialogue is not null && pending.Opcode is not (WantedCombatOp.OpenTarget or WantedCombatOp.ChooseTarget)) return;
            if (pending.Opcode != WantedCombatOp.StateRequest && (state is null || state.ProfileGeneration != pending.ProfileGeneration ||
                state.ProfileRevision < pending.ProfileRevision || state.CombatRevision < pending.CombatRevision ||
                state.Entities.Any(target => target.EntityId == pending.EntityId && target.EntityGeneration != pending.EntityGeneration))) return;
            if (reply.Dialogue is not null && state?.Entities.Any(target => target.EntityId == pending.EntityId && target.EntityGeneration == pending.EntityGeneration && (target.CanTalk || reply.Dialogue.Options.Count == 0)) != true) return;
            _pending.Remove(reply.RequestId); _pendingWantedCombat = null;
        }
        if (shown?.ProfileGeneration != state?.ProfileGeneration) { _ui.ResetWantedCombatEvents(); _wantedCombatSelectedId = _wantedCombatSelectedGeneration = 0; }
        _wantedCombatReply = reply;
        ObserveWantedCombat(state);
        if (WantedCombatTarget is null)
        {
            var selected = state?.Entities.OrderBy(entity => entity.Kind == "main" ? 0 : 1).ThenBy(entity => entity.EntityId).FirstOrDefault();
            _wantedCombatSelectedId = selected?.EntityId ?? 0; _wantedCombatSelectedGeneration = selected?.EntityGeneration ?? 0;
        }
        // Authoritative HP text changes before cosmetic replay starts.
        _ui.ShowWantedCombatReply(reply, _wantedCombatSelectedId, _wantedCombatSelectedGeneration);
        bool replay = state is not null && shown?.ProfileGeneration == state.ProfileGeneration &&
            (changed || reply.RequestOpcode is WantedCombatOp.Attack or WantedCombatOp.ChooseTarget or WantedCombatOp.StateRequest);
        _wantedCombat.Apply(state, reply.Events, replay);
        RefreshWantedCombatControls(); WantedCombatReplyObserved?.Invoke(reply);
    }
    private bool TryDecodeWantedCombatAction(Packet packet, out ActionResult result) => TryDecodeWantedLifecycleAction(packet, out result);
    private bool WantedCombatActionMatches(ActionResult result) => WantedCombatContextMatches() &&
        _pendingWantedCombat is { } pending && pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode &&
        pending.Epoch == _wantedCombatEpoch && pending.CharacterGeneration == _cachedBusinessState?.Generation &&
        Match(result.RequestId, result.RequestOpcode, out var owner) && owner.Character == _selected;
    private void WantedCombatActionFailure(ActionResult result)
    {
        if (_pendingWantedCombat is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode) return;
        _pendingWantedCombat = null; _wantedCombat.CancelReplay();
        if (_wantedCombatReply is not null) _wantedCombatReply = _wantedCombatReply with { Dialogue = null };
        _ui.CloseWantedLocally(); _ui.SetStatus("通缉战斗请求未完成：" + (result.Success ? "unexpected_wanted_combat_result_envelope" : result.Error) + "。请刷新服务器实际状态。", true);
        RefreshWantedCombatControls();
    }
}
