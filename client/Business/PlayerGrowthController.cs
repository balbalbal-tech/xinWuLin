using Jianxia2.Shared;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

// NEW manual growth. The authenticated selected actor and all effects belong to
// the server; this controller only echoes the server's five revision fences.
public partial class BusinessMain
{
    private bool _inPlayerGrowth, _applyingPlayerGrowth, _playerGrowthNeedsRefresh;
    private long _playerGrowthEpoch, _playerGrowthConnection, _playerGrowthAuthentication;
    private int _playerGrowthCharacterGeneration;
    private PlayerGrowthReply? _playerGrowthReply;
    private PlayerGrowthPending? _pendingPlayerGrowth;
    private sealed record PlayerGrowthPending(string Id, ushort Opcode, long Epoch, int CharacterGeneration,
        long ProfileGeneration, long Revision, long LifecycleRevision, long CombatRevision, long ActorRevision);
    private static readonly JsonSerializerOptions PlayerGrowthJson = new(JsonSerializerDefaults.Web)
    { NumberHandling = JsonNumberHandling.Strict, PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 24 };
    private static bool IsPlayerGrowthOpcode(ushort opcode) => opcode is PlayerGrowthOp.StateRequest or PlayerGrowthOp.Upgrade;
    internal event Action<PlayerGrowthReply>? PlayerGrowthReplyObserved;

    // These floors survive page navigation, and are scoped to the authenticated
    // owner. A late old recovery/combat packet cannot restore pre-upgrade stats.
    private PlayerGrowthReply? _observedPlayerGrowth;
    private uint _observedPlayerGrowthCharacter;
    private int _observedPlayerGrowthCharacterGeneration;
    private long _observedPlayerGrowthConnection, _observedPlayerGrowthAuthentication;
    private PlayerGrowthReply? ObservedPlayerGrowth => _observedPlayerGrowthCharacter == _selected &&
        _observedPlayerGrowthCharacterGeneration == _cachedBusinessState?.Generation &&
        _observedPlayerGrowthConnection == _connectionGeneration && _observedPlayerGrowthAuthentication == _authenticationGeneration ? _observedPlayerGrowth : null;
    private static bool PlayerGrowthDerivedProfileChanged(WantedCombatPlayerView? prior, WantedCombatPlayerView? next) =>
        prior is not null && next is not null && (prior.ProfileId != next.ProfileId || prior.ProfileRevision != next.ProfileRevision || prior.Stats != next.Stats);
    private bool PlayerGrowthCombatCurrent(WantedCombatSnapshot? snapshot)
    {
        if (ObservedPlayerGrowth?.Combat is not { Player: { } prior } observed) return true;
        if (snapshot is null || snapshot.ProfileGeneration < observed.ProfileGeneration) return false;
        if (snapshot.ProfileGeneration > observed.ProfileGeneration) return true;
        return snapshot.Player is { } player && player.ProfileRevision >= prior.ProfileRevision && player.Level >= prior.Level &&
            (player.ProfileRevision != prior.ProfileRevision || player.ProfileId == prior.ProfileId && player.Stats == prior.Stats);
    }
    private void InitializePlayerGrowth()
    {
        _ui.PlayerGrowthEnterRequested += EnterPlayerGrowth;
        _ui.PlayerGrowthRefreshRequested += RefreshPlayerGrowth;
        _ui.PlayerGrowthUpgradeRequested += UpgradePlayerGrowth;
        _ui.PlayerGrowthReturnRequested += ReturnFromPlayerGrowth;
    }
    private void EnterPlayerGrowth()
    {
        if (_inPlayerGrowth || _inTraining || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState?.CharacterId != _selected ||
            !(_ui.Page == "business" && !_inWanted || _ui.Page == "wanted-combat" && _inWantedCombat)) return;
        if (_inWantedCombat) { ObserveWantedCombat(_wantedCombatReply?.Snapshot); RetireWanted(); }
        else { CloseDialogue(); _ui.CloseBusinessLocally(); }
        _stationClick.Cancel(); _station.Clear(false);
        _playerGrowthEpoch++; _inWanted = _inPlayerGrowth = true;
        _playerGrowthConnection = _connectionGeneration; _playerGrowthAuthentication = _authenticationGeneration;
        _playerGrowthCharacterGeneration = _cachedBusinessState.Generation;
        _playerGrowthReply = null; _pendingPlayerGrowth = null; _playerGrowthNeedsRefresh = true;
        _ui.ShowPlayerGrowth(_cachedBusinessState.Name); Send(PlayerGrowthOp.StateRequest, new PlayerGrowthStateRequest());
    }
    private void RetirePlayerGrowth()
    {
        _playerGrowthEpoch++; _inPlayerGrowth = false;
        if (_pendingPlayerGrowth is { } pending) _pending.Remove(pending.Id);
        _pendingPlayerGrowth = null; _playerGrowthReply = null; _playerGrowthNeedsRefresh = true;
        _ui?.ResetPlayerGrowthUi();
    }
    private bool PlayerGrowthContextMatches() => _inPlayerGrowth && _inWanted && !_inWantedCombat && !_inWantedWarrant &&
        !_inWantedLifecycle && !_inWantedTurnIn && !_inWantedRecovery && !_inTraining && _authenticated && !_leaving && _selected != 0 &&
        _cachedBusinessState?.CharacterId == _selected && _playerGrowthCharacterGeneration == _cachedBusinessState.Generation &&
        _playerGrowthConnection == _connectionGeneration && _playerGrowthAuthentication == _authenticationGeneration;
    private bool CanSendPlayerGrowth(ushort opcode) => PlayerGrowthContextMatches() && _pendingPlayerGrowth is null &&
        (opcode == PlayerGrowthOp.StateRequest || opcode == PlayerGrowthOp.Upgrade && !_playerGrowthNeedsRefresh &&
            _playerGrowthReply?.State is { CanUpgrade: true, Blocked: false } state && state.ActorRevision == _cachedBusinessState!.Revision);
    private void RefreshPlayerGrowth()
    {
        if (!PlayerGrowthContextMatches()) return;
        // Explicitly read actual state; never resend an uncertain mutation.
        _playerGrowthEpoch++;
        if (_pendingPlayerGrowth is { } pending) _pending.Remove(pending.Id);
        _pendingPlayerGrowth = null; _playerGrowthNeedsRefresh = true;
        Send(PlayerGrowthOp.StateRequest, new PlayerGrowthStateRequest());
    }
    private void UpgradePlayerGrowth()
    {
        if (!CanSendPlayerGrowth(PlayerGrowthOp.Upgrade) || _playerGrowthReply?.State is not { } state) return;
        Send(PlayerGrowthOp.Upgrade, new PlayerGrowthRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision,
            LifecycleRevision = state.LifecycleRevision, CombatRevision = state.CombatRevision, ActorRevision = state.ActorRevision });
    }
    private void ReturnFromPlayerGrowth()
    {
        if (!_inPlayerGrowth) return;
        RetireWanted();
        if (!_authenticated || _selected == 0 || _cachedBusinessState?.CharacterId != _selected) return;
        _ui.ShowBusinessState(_cachedBusinessState);
        if (!WantedEnvelopeProbeOnly) _station.Bind(_cachedBusinessState, _authenticationGeneration);
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private void TrackPlayerGrowthRequest(string id, ushort opcode)
    {
        if (!IsPlayerGrowthOpcode(opcode)) return;
        var state = _playerGrowthReply?.State;
        _pendingPlayerGrowth = new(id, opcode, _playerGrowthEpoch, _cachedBusinessState!.Generation, state?.ProfileGeneration ?? 0,
            state?.Revision ?? 0, state?.LifecycleRevision ?? 0, state?.CombatRevision ?? 0, state?.ActorRevision ?? 0);
        RefreshPlayerGrowthControls();
    }
    private void RefreshPlayerGrowthControls()
    {
        if (_inPlayerGrowth) _ui.SetPlayerGrowthControls(CanSendPlayerGrowth(PlayerGrowthOp.Upgrade), _pendingPlayerGrowth is not null, _playerGrowthNeedsRefresh);
    }
    private static bool PlayerGrowthWireComplete(JsonElement root)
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
        if (!Unique(root) || root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("version", out var version) ||
            !version.TryGetInt32(out int actual) || actual != 1 || !root.TryGetProperty("requestId", out var id) || id.ValueKind != JsonValueKind.String ||
            !root.TryGetProperty("actor", out var actor) || !WantedWarrantActorWireComplete(actor)) return false;
        foreach (string component in new[] { "state", "lifecycle" })
            if (root.TryGetProperty(component, out var value) && value.ValueKind == JsonValueKind.Object &&
                value.TryGetProperty("tasks", out var tasks) && tasks.ValueKind == JsonValueKind.Object)
                foreach (var task in tasks.EnumerateObject())
                    if (!int.TryParse(task.Name, NumberStyles.None, CultureInfo.InvariantCulture, out int taskId) ||
                        taskId.ToString(CultureInfo.InvariantCulture) != task.Name || task.Value.ValueKind != JsonValueKind.Number || !task.Value.TryGetInt64(out _)) return false;
        return true;
    }
    private void HandlePlayerGrowthPacket(Packet packet)
    {
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            if (!PlayerGrowthWireComplete(json.RootElement)) return;
            var reply = JsonSerializer.Deserialize<PlayerGrowthReply>(packet.Payload, PlayerGrowthJson);
            if (reply is not null) HandlePlayerGrowthReply(reply, packet.Opcode == PlayerGrowthOp.Changed);
        }
        catch (JsonException) { }
        catch (InvalidOperationException) { }
        catch (InvalidDataException) { }
    }
    private static bool PlayerGrowthStateValid(PlayerGrowthReply reply)
    {
        if (reply.Version != 1 || reply.RequestId is null || reply.Code is null || reply.Notice is null) return false;
        if (reply.Actor is { } actor && (actor.Version != 1 || actor.RuntimeMode != "gs-business-lua55-online-v1" ||
            actor.CharacterId != reply.CharacterId || actor.Generation != reply.Generation || actor.Revision < 0 || actor.GsMap < 1 ||
            string.IsNullOrWhiteSpace(actor.Name) || string.IsNullOrWhiteSpace(actor.InitializationProvenance) || actor.Level is < 1 or > 99 ||
            actor.MapName is null || actor.CoordinateSpace is null || actor.Skills is null || actor.Skills.Any(skill => skill is null ||
                skill.Id < 1 || skill.Level < 0 || skill.Maximum < skill.Level) ||
            actor.FightState is not (null or 0 or 1) || actor.TravelKnown != (actor.FightState is not null))) return false;
        if (reply.State is not { } state) return reply.Lifecycle is null && reply.Combat is null && !reply.Accepted;
        if (state.ProfileGeneration < 1 || state.Revision < 1 || state.LifecycleRevision < 1 || state.CombatRevision < 0 || state.ActorRevision < 0 ||
            state.PolicyId != "new-manual-player-growth-86-87-v1" || string.IsNullOrWhiteSpace(state.Provenance) || state.AvailabilityCode is null ||
            state.Phase is not ("Unknown" or "Idle" or "Reserved" or "ArithmeticApplied" or "CallbackDispatching" or "Completed" or "Blocked") ||
            state.Level is < 1 or > 99 || state.Experience is < 0 or > 2_000_000_000 || state.NextLevelExperience is < 0 or > 2_000_000_000 || reply.Combat?.Player is not null && state.NextLevelExperience == 0 ||
            state.Potential is < 0 or > int.MaxValue || state.RefreshPolicy != "new-declared-base-plus-gains-preserve-hp-v1" || state.EffectPolicy != "new-destiny-flat-attack-poison-resistance-v1" || state.SetBytePolicy != "new-one-based-little-endian-byte-v1" ||
            state.Effects is null || state.Effects.Count > 32 || state.Effects.Any(effect => effect is null || string.IsNullOrWhiteSpace(effect.Name) ||
                effect.Policy != "new-destiny-flat-attack-poison-resistance-v1" ||
                effect.Name == "state_destiny_attack_point_add" && (effect.SourceId != 122745 || effect.Amount is < 74 or > 10074) ||
                effect.Name == "state_ignore_poison_damage" && (effect.SourceId != 222890 || effect.Amount != 100) ||
                effect.Name is not ("state_destiny_attack_point_add" or "state_ignore_poison_damage")) || state.Effects.Select(effect => effect.Name).Distinct(StringComparer.Ordinal).Count() != state.Effects.Count ||
            state.Tasks is null || state.Tasks.Count is not (0 or 3) || state.Tasks.Any(task => task.Key is not (1538 or 2499 or 3510) || task.Value is < int.MinValue or > int.MaxValue) ||
            state.Phase != "Unknown" && (state.Tasks.Count != 3 || !new[] { 1538, 2499, 3510 }.All(state.Tasks.ContainsKey)) || state.ReadSpeed is < 0 or > 9999999 ||
            state.SourceReceipts is null || state.SourceReceipts.Count > 64 || state.SourceReceipts.Any(string.IsNullOrWhiteSpace) ||
            reply.Actor is null || reply.Actor.Revision != state.ActorRevision || reply.Actor.Level != state.Level || reply.Lifecycle is not { } lifecycle ||
            lifecycle.ProfileGeneration != state.ProfileGeneration || lifecycle.Revision != state.LifecycleRevision ||
            !WantedLifecycleStateValid(new WantedLifecycleReply { ProfileGeneration = lifecycle.ProfileGeneration, Revision = lifecycle.Revision, State = lifecycle })) return false;
        if (reply.Combat is { } combat && (combat.ProfileGeneration != state.ProfileGeneration || combat.ProfileRevision != state.LifecycleRevision ||
            combat.CombatRevision != state.CombatRevision || !WantedCombatStateValid(new WantedCombatReply { Snapshot = combat }) ||
            combat.Player is { } player && (player.Level != state.Level || player.Experience != state.Experience || player.NextLevelExperience != state.NextLevelExperience ||
            player.SourceMap != reply.Actor.GsMap || player.RawWorldX != reply.Actor.X || player.RawWorldY != reply.Actor.Y))) return false;
        if (state.CanUpgrade && (state.Phase != "Idle" || state.Blocked || state.Level != 86 || state.Experience < 477_764_379 || state.NextLevelExperience != 477_764_379 ||
            state.Potential is null or > int.MaxValue - 11 || state.UpgradeForbidden != false || reply.Combat?.Player is not { Hp: > 0 } || state.ArithmeticApplied)) return false;
        string[] receipts = ["CreateTrigger2024", "ContinueTimer2024", "CastStateDestiny", "CastStatePoison", "SetTask1538", "SetReadSpeed", "SetTask2499"];
        if (!state.SourceReceipts.SequenceEqual(receipts.Take(state.SourceReceipts.Count)) ||
            state.ArithmeticApplied && state.Level != 87 ||
            state.Phase is ("ArithmeticApplied" or "CallbackDispatching") && !state.ArithmeticApplied ||
            state.CallbackCompleted && (!state.ArithmeticApplied || state.SourceReceipts.Count < 5 || state.Effects.Count != 2) ||
            state.Phase == "Completed" && (!state.ArithmeticApplied || !state.CallbackCompleted)) return false;
        if (state.Timer is { } timer && (timer.Handle <= 0 || timer.Policy != "new-online-deferred-one-shot-1000ms-no-replay-v1" ||
            timer.Phase is not ("Created" or "Waiting" or "Dispatching" or "Completed" or "Blocked") || timer.Phase == "Waiting" && timer.DueUtc is null || timer.TaskApplied && !timer.ReadSpeedApplied)) return false;
        return true;
    }
    private static bool PlayerGrowthNotOlder(PlayerGrowthStateView? state, PlayerGrowthStateView? prior) => prior is null ||
        state is not null && (state.ProfileGeneration > prior.ProfileGeneration || state.ProfileGeneration == prior.ProfileGeneration &&
            state.Revision >= prior.Revision && state.LifecycleRevision >= prior.LifecycleRevision && state.CombatRevision >= prior.CombatRevision && state.ActorRevision >= prior.ActorRevision);
    private void HandlePlayerGrowthReply(PlayerGrowthReply reply, bool changed)
    {
        if (!PlayerGrowthContextMatches() || reply.CharacterId != _selected || reply.Generation != _cachedBusinessState?.Generation || !PlayerGrowthStateValid(reply)) return;
        var state = reply.State; var shown = _playerGrowthReply?.State;
        if (!PlayerGrowthNotOlder(state, shown) || !PlayerGrowthNotOlder(state, ObservedPlayerGrowth?.State) ||
            !WantedCombatNotOlder(reply.Combat, ObservedWantedCombat) || !PlayerGrowthCombatCurrent(reply.Combat)) return;
        if (reply.Actor is { } equal && equal.Revision == _cachedBusinessState!.Revision &&
            (equal.Level != _cachedBusinessState.Level || equal.GsMap != _cachedBusinessState.GsMap || equal.X != _cachedBusinessState.X ||
             equal.Y != _cachedBusinessState.Y || equal.FightState != _cachedBusinessState.FightState)) return;
        if (changed)
        {
            if (reply.RequestId != "" || reply.RequestOpcode != PlayerGrowthOp.Changed || state is null || shown is null ||
                state.ProfileGeneration != shown.ProfileGeneration || state.Revision == shown.Revision && state.LifecycleRevision == shown.LifecycleRevision &&
                state.CombatRevision == shown.CombatRevision && state.ActorRevision == shown.ActorRevision) return;
            // Pushes display actual effects, but neither acknowledge a request
            // nor grant a second action. Only an explicit read can reconcile it.
            _playerGrowthNeedsRefresh = true;
        }
        else
        {
            if (string.IsNullOrEmpty(reply.RequestId) || _pendingPlayerGrowth is not { } pending || pending.Id != reply.RequestId ||
                pending.Opcode != reply.RequestOpcode || pending.Epoch != _playerGrowthEpoch || pending.CharacterGeneration != reply.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (pending.Opcode != PlayerGrowthOp.StateRequest && (state is null || state.ProfileGeneration != pending.ProfileGeneration ||
                state.Revision < pending.Revision || state.LifecycleRevision < pending.LifecycleRevision || state.CombatRevision < pending.CombatRevision || state.ActorRevision < pending.ActorRevision)) return;
            _pending.Remove(reply.RequestId); _pendingPlayerGrowth = null; _playerGrowthNeedsRefresh = false;
        }
        bool staleActor = reply.Actor is { } received && received.Revision < _cachedBusinessState!.Revision;
        _playerGrowthNeedsRefresh |= staleActor;
        _playerGrowthReply = reply; ObserveWantedCombat(reply.Combat);
        _observedPlayerGrowth = reply; _observedPlayerGrowthCharacter = _selected;
        _observedPlayerGrowthCharacterGeneration = _cachedBusinessState!.Generation;
        _observedPlayerGrowthConnection = _connectionGeneration; _observedPlayerGrowthAuthentication = _authenticationGeneration;
        if (reply.Actor is { } current && !staleActor)
        {
            _applyingPlayerGrowth = true;
            try { PresentBusinessState(current); }
            finally { _applyingPlayerGrowth = false; }
        }
        _ui.ShowPlayerGrowthReply(reply, _cachedBusinessState); RefreshPlayerGrowthControls(); PlayerGrowthReplyObserved?.Invoke(reply);
        if (staleActor && !changed && _pendingPlayerGrowth is null) Send(PlayerGrowthOp.StateRequest, new PlayerGrowthStateRequest());
    }
    private void PlayerGrowthActorObserved(BusinessActorState state)
    {
        if (_applyingPlayerGrowth || !PlayerGrowthContextMatches() || _playerGrowthReply is not { } reply) return;
        if (reply.State is { } shown && state.Revision > shown.ActorRevision) _playerGrowthNeedsRefresh = true;
        _ui.ShowPlayerGrowthReply(reply, state); RefreshPlayerGrowthControls();
    }
    private bool PlayerGrowthActionMatches(ActionResult result) => PlayerGrowthContextMatches() &&
        _pendingPlayerGrowth is { } pending && pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode &&
        pending.Epoch == _playerGrowthEpoch && pending.CharacterGeneration == _cachedBusinessState?.Generation &&
        Match(result.RequestId, result.RequestOpcode, out var owner) && owner.Character == _selected;
    private void PlayerGrowthActionFailure(ActionResult result)
    {
        if (_pendingPlayerGrowth is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode) return;
        _pendingPlayerGrowth = null; _playerGrowthNeedsRefresh = true;
        _ui.SetPlayerGrowthFailure(result.Success ? "unexpected_player_growth_result_envelope" : result.Error); RefreshPlayerGrowthControls();
    }
}
