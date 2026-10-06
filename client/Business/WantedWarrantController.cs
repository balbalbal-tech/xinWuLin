using Jianxia2.Shared;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

// Item identity and opaque source menu are the only client inputs. Travel and
// encounter creation remain independent, authoritative server observations.
public partial class BusinessMain
{
    private bool _inWantedWarrant, _applyingWantedWarrant;
    private long _wantedWarrantEpoch, _wantedWarrantConnection, _wantedWarrantAuthentication;
    private int _wantedWarrantCharacterGeneration;
    private WantedWarrantReply? _wantedWarrantReply;
    private WantedWarrantPending? _pendingWantedWarrant;
    private sealed record WantedWarrantPending(string Id, ushort Opcode, long Epoch, int CharacterGeneration,
        long ProfileGeneration, long Revision, long LifecycleRevision, long ActorRevision);
    private static readonly JsonSerializerOptions WantedWarrantJson = new(JsonSerializerDefaults.Web)
    { NumberHandling = JsonNumberHandling.Strict, PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 24 };
    private static bool IsWantedWarrantOpcode(ushort opcode) => opcode is WantedWarrantOp.StateRequest or
        WantedWarrantOp.Use or WantedWarrantOp.Choose or WantedWarrantOp.Close;

    private void InitializeWantedWarrant()
    {
        _ui.WantedWarrantEnterRequested += EnterWantedWarrant;
        _ui.WantedWarrantRefreshRequested += RefreshWantedWarrant;
        _ui.WantedWarrantUseRequested += UseWantedWarrant;
        _ui.WantedWarrantChoiceRequested += ChooseWantedWarrant;
        _ui.WantedWarrantCloseRequested += CloseWantedWarrantDialogue;
        _ui.WantedWarrantReturnRequested += ReturnFromWantedWarrant;
        _ui.WantedWarrantEncounterRequested += ViewWantedWarrantEncounter;
    }
    private void EnterWantedWarrant()
    {
        if (_inWantedWarrant || _inTraining || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState?.CharacterId != _selected ||
            !(_ui.Page == "business" && !_inWanted || _ui.Page == "wanted-lifecycle" && _inWantedLifecycle)) return;
        if (_inWantedLifecycle) { CloseWantedLifecycleDialogue(); RetireWanted(); }
        else { CloseDialogue(); _ui.CloseBusinessLocally(); }
        _stationClick.Cancel(); _station.Clear(false);
        _wantedWarrantEpoch++; _inWanted = _inWantedWarrant = true;
        _wantedWarrantConnection = _connectionGeneration; _wantedWarrantAuthentication = _authenticationGeneration;
        _wantedWarrantCharacterGeneration = _cachedBusinessState.Generation;
        _wantedWarrantReply = null; _pendingWantedWarrant = null;
        _ui.ShowWantedWarrant(_cachedBusinessState.Name); RequestWantedWarrant(WantedWarrantOp.StateRequest);
    }
    private void RetireWantedWarrant()
    {
        _wantedWarrantEpoch++; _inWantedWarrant = false;
        if (_pendingWantedWarrant is { } pending) _pending.Remove(pending.Id);
        _pendingWantedWarrant = null; _wantedWarrantReply = null; _ui?.ResetWantedWarrantUi();
    }
    private void ReturnFromWantedWarrant()
    {
        if (!_inWantedWarrant) return;
        CloseWantedWarrantDialogue(); RetireWanted();
        if (!_authenticated || _selected == 0 || _cachedBusinessState?.CharacterId != _selected) return;
        _ui.ShowBusinessState(_cachedBusinessState);
        if (!WantedEnvelopeProbeOnly) _station.Bind(_cachedBusinessState, _authenticationGeneration);
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private void ViewWantedWarrantEncounter()
    {
        if (!WantedWarrantContextMatches() || _pendingWantedWarrant is not null) return;
        ReturnFromWantedWarrant(); EnterWantedCombat();
    }
    private bool WantedWarrantContextMatches() => _inWantedWarrant && _inWanted && !_inWantedCombat && !_inWantedLifecycle &&
        !_inWantedTurnIn && !_inTraining && _authenticated && !_leaving && _selected != 0 &&
        _cachedBusinessState?.CharacterId == _selected && _wantedWarrantCharacterGeneration == _cachedBusinessState.Generation &&
        _wantedWarrantConnection == _connectionGeneration && _wantedWarrantAuthentication == _authenticationGeneration;
    private bool CanSendWantedWarrant(ushort opcode) => WantedWarrantContextMatches() && _pendingWantedWarrant is null &&
        (opcode == WantedWarrantOp.StateRequest || _wantedWarrantReply?.State is { } state &&
            (opcode == WantedWarrantOp.Close || !state.RecoveryBlocked && state.ActorRevision == _cachedBusinessState!.Revision &&
                (opcode == WantedWarrantOp.Use && state.CanUse || opcode == WantedWarrantOp.Choose && _wantedWarrantReply.Dialogue is not null)));
    private static bool WantedWarrantItemIndex(WantedTurnInItemView item, out int index) =>
        int.TryParse(item.Key, NumberStyles.None, CultureInfo.InvariantCulture, out index) && index > 0 &&
        index.ToString(CultureInfo.InvariantCulture) == item.Key && item.Genre == 2 && item.Detail == 0 && item.Particular == 338 && item.Quantity == 1;
    private void RequestWantedWarrant(ushort opcode)
    {
        if (opcode != WantedWarrantOp.StateRequest || !CanSendWantedWarrant(opcode)) return;
        _ui.CloseWantedLocally();
        if (_wantedWarrantReply is not null) _wantedWarrantReply = _wantedWarrantReply with { Dialogue = null };
        Send(opcode, new WantedWarrantStateRequest());
    }
    private void RetireWantedWarrantMenu()
    {
        _wantedWarrantEpoch++;
        if (_pendingWantedWarrant is { } pending) _pending.Remove(pending.Id);
        _pendingWantedWarrant = null; _ui.CloseWantedLocally();
        if (_wantedWarrantReply is not null) _wantedWarrantReply = _wantedWarrantReply with { Dialogue = null };
    }
    private void RefreshWantedWarrant()
    {
        if (!WantedWarrantContextMatches()) return;
        RetireWantedWarrantMenu(); RequestWantedWarrant(WantedWarrantOp.StateRequest);
    }
    private void UseWantedWarrant(WantedTurnInItemView item)
    {
        if (!CanSendWantedWarrant(WantedWarrantOp.Use) || _wantedWarrantReply?.State is not { } state ||
            _wantedWarrantReply.Lifecycle?.InventoryItems.Any(current => ReferenceEquals(current, item)) != true ||
            !WantedWarrantItemIndex(item, out int index) || !state.HeldItemIndexes.Contains(index)) return;
        // A newly opened item retires any older menu before sending. Repeated
        // clicks are bounded by the pending request, without a local mutation.
        RetireWantedWarrantMenu();
        Send(WantedWarrantOp.Use, new WantedWarrantUseRequest { ProfileGeneration = state.ProfileGeneration,
            Revision = state.Revision, LifecycleRevision = state.LifecycleRevision, ActorRevision = state.ActorRevision, ItemIndex = index });
    }
    private void ChooseWantedWarrant(BusinessDialogue dialogue, BusinessOption option)
    {
        if (!CanSendWantedWarrant(WantedWarrantOp.Choose) || _wantedWarrantReply?.State is not { } state ||
            _wantedWarrantReply.Dialogue is not { } current || !ReferenceEquals(current, dialogue) ||
            !current.Options.Any(candidate => ReferenceEquals(candidate, option) && candidate.Available)) return;
        Send(WantedWarrantOp.Choose, new WantedWarrantChooseRequest { ProfileGeneration = state.ProfileGeneration,
            Revision = state.Revision, Session = current.Session, DialogueRevision = current.Revision, Option = option.Token });
    }
    private void CloseWantedWarrantDialogue()
    {
        if (!WantedWarrantContextMatches()) return;
        RetireWantedWarrantMenu();
        if (_wantedWarrantReply?.State is { } state)
            Send(WantedWarrantOp.Close, new WantedWarrantCloseRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision });
        else RequestWantedWarrant(WantedWarrantOp.StateRequest);
        RefreshWantedWarrantControls();
    }
    private void TrackWantedWarrantRequest(string id, ushort opcode)
    {
        if (!IsWantedWarrantOpcode(opcode)) return;
        var state = _wantedWarrantReply?.State;
        _pendingWantedWarrant = new(id, opcode, _wantedWarrantEpoch, _cachedBusinessState!.Generation,
            state?.ProfileGeneration ?? 0, state?.Revision ?? 0, state?.LifecycleRevision ?? 0, state?.ActorRevision ?? 0);
        RefreshWantedWarrantControls();
    }
    private void RefreshWantedWarrantControls()
    {
        if (_inWantedWarrant) _ui.SetWantedWarrantControls(CanSendWantedWarrant(WantedWarrantOp.Use), _pendingWantedWarrant is not null);
    }

    private static bool WantedWarrantActorWireComplete(JsonElement actor)
    {
        if (actor.ValueKind == JsonValueKind.Null) return true;
        static bool Field(JsonElement value, string name, params JsonValueKind[] kinds) => value.ValueKind == JsonValueKind.Object &&
            value.TryGetProperty(name, out var field) && kinds.Contains(field.ValueKind);
        foreach (string field in new[] { "version", "characterId", "generation", "level", "gsMap", "x", "y", "revision" })
            if (!Field(actor, field, JsonValueKind.Number)) return false;
        foreach (string field in new[] { "requestId", "runtimeMode", "name", "initializationProvenance", "mapName", "coordinateSpace" })
            if (!Field(actor, field, JsonValueKind.String)) return false;
        foreach (string field in new[] { "cash", "forgetTask1941", "fightState", "partyId" })
            if (!Field(actor, field, JsonValueKind.Number, JsonValueKind.Null)) return false;
        foreach (string field in new[] { "travelKnown", "saved", "canContactLiFengShou" })
            if (!Field(actor, field, JsonValueKind.True, JsonValueKind.False)) return false;
        if (!Field(actor, "recipes", JsonValueKind.Array, JsonValueKind.Null) || !Field(actor, "skills", JsonValueKind.Array) ||
            !Field(actor, "presentationStation", JsonValueKind.Object, JsonValueKind.Null)) return false;
        foreach (var skill in actor.GetProperty("skills").EnumerateArray())
            foreach (string field in new[] { "id", "level", "maximum" }) if (!Field(skill, field, JsonValueKind.Number)) return false;
        var station = actor.GetProperty("presentationStation");
        return station.ValueKind == JsonValueKind.Null || Field(station, "id", JsonValueKind.String) &&
            Field(station, "version", JsonValueKind.Number) && Field(station, "configurationSha256", JsonValueKind.String);
    }
    private void HandleWantedWarrantPacket(Packet packet)
    {
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            // Reuse recursive duplicate, required event and opaque menu checks.
            if (!WantedLifecycleWireComplete(json.RootElement) || !json.RootElement.TryGetProperty("actor", out var actor) ||
                !WantedWarrantActorWireComplete(actor)) return;
            if (json.RootElement.TryGetProperty("lifecycle", out var lifecycle) && lifecycle.ValueKind == JsonValueKind.Object &&
                lifecycle.TryGetProperty("tasks", out var tasks) && tasks.ValueKind == JsonValueKind.Object)
                foreach (var task in tasks.EnumerateObject())
                    if (!int.TryParse(task.Name, NumberStyles.None, CultureInfo.InvariantCulture, out int id) ||
                        id.ToString(CultureInfo.InvariantCulture) != task.Name || task.Value.ValueKind != JsonValueKind.Number || !task.Value.TryGetInt32(out _)) return;
            var reply = JsonSerializer.Deserialize<WantedWarrantReply>(packet.Payload, WantedWarrantJson);
            if (reply is not null) HandleWantedWarrantReply(reply, packet.Opcode == WantedWarrantOp.Changed);
        }
        catch (JsonException) { /* Malformed envelopes never unlock a pending action. */ }
        catch (InvalidDataException) { }
    }
    private static bool WantedWarrantStateValid(WantedWarrantReply reply)
    {
        if (reply.Version != 1 || reply.RequestId is null || reply.Code is null || reply.Notice is null ||
            reply.Events is null || reply.Events.Count > 256 ||
            reply.Events.Any(entry => entry is null || entry.Sequence <= 0 || entry.Kind is null || entry.Text is null) ||
            reply.Events.Select(entry => entry.Sequence).Distinct().Count() != reply.Events.Count || reply.Actor is null || reply.FightApplied && !reply.NewWorldApplied) return false;
        if (reply.Actor is { } actor && (actor.Version != 1 || actor.RuntimeMode != "gs-business-lua55-online-v1" ||
            actor.CharacterId != reply.CharacterId || actor.Generation != reply.Generation || actor.Revision < 0 || actor.GsMap < 1 ||
            string.IsNullOrWhiteSpace(actor.Name) || string.IsNullOrWhiteSpace(actor.InitializationProvenance) || actor.Level < 1 ||
            actor.MapName is null || actor.CoordinateSpace is null || actor.Skills is null || actor.Skills.Any(skill => skill is null ||
                skill.Id < 1 || skill.Level < 0 || skill.Maximum < skill.Level) ||
            actor.FightState is not (null or 0 or 1) || actor.TravelKnown != (actor.FightState is not null))) return false;
        var state = reply.State;
        if (state is null) return reply.ProfileGeneration == 0 && reply.Revision == 0 && reply.Lifecycle is null && reply.Dialogue is null && !reply.Accepted;
        if (state.ProfileGeneration < 1 || state.Revision < 1 || state.LifecycleRevision < 1 || state.ActorRevision < 0 ||
            reply.ProfileGeneration != state.ProfileGeneration || reply.Revision != state.Revision || state.AvailabilityCode is null ||
            state.VipStatus is not ("unknown" or "active" or "expired") || state.Phase is not ("Idle" or "Reserved" or "NewWorldPending" or "NewWorldApplied" or "FightPending" or "FightApplied" or "Finished" or "Interrupted") ||
            state.HeldItemIndexes is null || state.HeldItemIndexes.Count > 256 || state.HeldItemIndexes.Any(index => index <= 0) ||
            state.HeldItemIndexes.Distinct().Count() != state.HeldItemIndexes.Count || state.CanUse && (state.RecoveryBlocked || state.HeldItemIndexes.Count == 0) ||
            reply.Actor is null || reply.Actor.Revision != state.ActorRevision || reply.Lifecycle is not { } lifecycle ||
            lifecycle.ProfileGeneration != state.ProfileGeneration || lifecycle.Revision != state.LifecycleRevision) return false;
        if (!WantedLifecycleStateValid(new WantedLifecycleReply { ProfileGeneration = lifecycle.ProfileGeneration, Revision = lifecycle.Revision,
            State = lifecycle, Events = reply.Events })) return false;
        if (state.HeldItemIndexes.Any(index => !lifecycle.InventoryItems.Any(item => WantedWarrantItemIndex(item, out int actual) && actual == index))) return false;
        if (reply.Dialogue is { } dialogue && (state.RecoveryBlocked || string.IsNullOrWhiteSpace(dialogue.Session) || dialogue.Revision < 1 ||
            dialogue.Title is null || dialogue.Options is null || dialogue.Options.Count > 64 ||
            dialogue.Options.Any(option => option is null || option.Text is null || string.IsNullOrWhiteSpace(option.Token)) ||
            dialogue.Options.Select(option => option.Token).Distinct(StringComparer.Ordinal).Count() != dialogue.Options.Count)) return false;
        return true;
    }
    private void HandleWantedWarrantReply(WantedWarrantReply reply, bool changed)
    {
        if (!WantedWarrantContextMatches() || reply.CharacterId != _selected || reply.Generation != _cachedBusinessState?.Generation ||
            !WantedWarrantStateValid(reply)) return;
        var shown = _wantedWarrantReply?.State; var state = reply.State;
        if (state is not null && !WantedRecoveryLifecycleCurrent(state.ProfileGeneration, state.LifecycleRevision)) return;
        if (shown is not null && (state is null || state.ProfileGeneration < shown.ProfileGeneration ||
            state.ProfileGeneration == shown.ProfileGeneration && (state.Revision < shown.Revision || state.LifecycleRevision < shown.LifecycleRevision || state.ActorRevision < shown.ActorRevision))) return;
        if (changed)
        {
            if (reply.RequestId != "" || reply.RequestOpcode != WantedWarrantOp.Changed || reply.Dialogue is not null ||
                state is null || shown is null || state.ProfileGeneration != shown.ProfileGeneration) return;
            // Ephemeral menu expiry has no durable revision of its own. A same-
            // revision push may retire an active menu/request, but cannot reopen
            // one or bootstrap an unknown profile.
            if (state.Revision == shown.Revision && state.LifecycleRevision == shown.LifecycleRevision &&
                state.ActorRevision == shown.ActorRevision && _wantedWarrantReply?.Dialogue is null && _pendingWantedWarrant is null) return;
            if (_pendingWantedWarrant is { } pending)
            {
                if (pending.Epoch != _wantedWarrantEpoch || pending.CharacterGeneration != reply.Generation || pending.ProfileGeneration != state.ProfileGeneration ||
                    !Match(pending.Id, pending.Opcode, out var owner) || owner.Character != _selected) return;
                _pending.Remove(pending.Id); _pendingWantedWarrant = null;
            }
            _wantedWarrantEpoch++;
        }
        else
        {
            if (string.IsNullOrEmpty(reply.RequestId) || _pendingWantedWarrant is not { } pending || pending.Id != reply.RequestId ||
                pending.Opcode != reply.RequestOpcode || pending.Epoch != _wantedWarrantEpoch || pending.CharacterGeneration != reply.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (reply.Dialogue is not null && pending.Opcode is not (WantedWarrantOp.Use or WantedWarrantOp.Choose)) return;
            if (pending.Opcode != WantedWarrantOp.StateRequest && (state is null || state.ProfileGeneration != pending.ProfileGeneration ||
                state.Revision < pending.Revision || state.LifecycleRevision < pending.LifecycleRevision || state.ActorRevision < pending.ActorRevision)) return;
            _pending.Remove(reply.RequestId); _pendingWantedWarrant = null;
        }
        bool staleActor = reply.Actor is { } received && received.Revision < _cachedBusinessState!.Revision;
        if (shown?.ProfileGeneration != state?.ProfileGeneration) _ui.ResetWantedWarrantEvents();
        if (staleActor) reply = reply with { Dialogue = null };
        _wantedWarrantReply = reply;
        if (reply.Actor is { } current && !staleActor)
        {
            _applyingWantedWarrant = true;
            try { PresentBusinessState(current); }
            finally { _applyingWantedWarrant = false; }
        }
        _ui.ShowWantedWarrantReply(reply, _cachedBusinessState); RefreshWantedWarrantControls();
        // A newer Business State may arrive before an older correlated item
        // response. Consume that owned response, keep the newer actor, retire
        // its obsolete menu and reconcile once; never strand busy forever.
        if (staleActor) RequestWantedWarrant(WantedWarrantOp.StateRequest);
    }
    private void WantedWarrantActorObserved(BusinessActorState state)
    {
        if (_applyingWantedWarrant || !WantedWarrantContextMatches() || _wantedWarrantReply is not { } reply) return;
        if (reply.State is { } shown && state.Revision > shown.ActorRevision)
        {
            _ui.CloseWantedLocally(); _wantedWarrantReply = reply = reply with { Dialogue = null };
        }
        _ui.ShowWantedWarrantReply(reply, state); RefreshWantedWarrantControls();
        if (_pendingWantedWarrant is null && reply.State is { } prior && state.Revision > prior.ActorRevision)
            RequestWantedWarrant(WantedWarrantOp.StateRequest);
    }
    private bool WantedWarrantActionMatches(ActionResult result) => WantedWarrantContextMatches() &&
        _pendingWantedWarrant is { } pending && pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode &&
        pending.Epoch == _wantedWarrantEpoch && pending.CharacterGeneration == _cachedBusinessState?.Generation &&
        Match(result.RequestId, result.RequestOpcode, out var owner) && owner.Character == _selected;
    private void WantedWarrantActionFailure(ActionResult result)
    {
        if (_pendingWantedWarrant is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode) return;
        _pendingWantedWarrant = null;
        if (_wantedWarrantReply is not null) _wantedWarrantReply = _wantedWarrantReply with { Dialogue = null };
        _ui.CloseWantedLocally(); _ui.SetStatus("通缉令请求未完成：" + (result.Success ? "unexpected_wanted_warrant_result_envelope" : result.Error) + "。请刷新服务器实际状态。", true);
        RefreshWantedWarrantControls();
    }
}
