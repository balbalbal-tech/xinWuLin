using Jianxia2.Shared;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Client.Business;

// NEW policy UI. The host owns eligibility and every effect; the client echoes
// only the five server revisions. No HP, position, money or task input exists.
public partial class BusinessMain
{
    private bool _inWantedRecovery, _applyingWantedRecovery, _wantedRecoveryNeedsRefresh;
    private long _wantedRecoveryEpoch, _wantedRecoveryConnection, _wantedRecoveryAuthentication;
    private int _wantedRecoveryCharacterGeneration;
    private WantedRecoveryReply? _wantedRecoveryReply;
    private WantedRecoveryPending? _pendingWantedRecovery;
    private sealed record WantedRecoveryPending(string Id, ushort Opcode, long Epoch, int CharacterGeneration,
        long ProfileGeneration, long Revision, long LifecycleRevision, long CombatRevision, long ActorRevision);
    private static readonly JsonSerializerOptions WantedRecoveryJson = new(JsonSerializerDefaults.Web)
    { NumberHandling = JsonNumberHandling.Strict, PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 24 };
    private static bool IsWantedRecoveryOpcode(ushort opcode) => opcode is WantedRecoveryOp.StateRequest or WantedRecoveryOp.Recover;

    // Survives page navigation, but not an owner/authentication replacement.
    // Otherwise returning to combat could display an older pre-recovery HP.
    private WantedCombatSnapshot? _wantedObservedCombat;
    private WantedRecoveryStateView? _wantedObservedRecovery;
    private uint _wantedObservedCharacter;
    private int _wantedObservedCharacterGeneration;
    private long _wantedObservedConnection, _wantedObservedAuthentication;
    private WantedCombatSnapshot? ObservedWantedCombat =>
        _wantedObservedCharacter == _selected && _wantedObservedCharacterGeneration == _cachedBusinessState?.Generation &&
        _wantedObservedConnection == _connectionGeneration && _wantedObservedAuthentication == _authenticationGeneration ? _wantedObservedCombat : null;
    private WantedRecoveryStateView? ObservedWantedRecovery =>
        _wantedObservedCharacter == _selected && _wantedObservedCharacterGeneration == _cachedBusinessState?.Generation &&
        _wantedObservedConnection == _connectionGeneration && _wantedObservedAuthentication == _authenticationGeneration ? _wantedObservedRecovery : null;
    private bool WantedRecoveryLifecycleCurrent(long profile, long revision) => ObservedWantedRecovery is not { } prior ||
        profile > prior.ProfileGeneration || profile == prior.ProfileGeneration && revision >= prior.LifecycleRevision;
    private static bool WantedCombatNotOlder(WantedCombatSnapshot? value, WantedCombatSnapshot? prior) => prior is null ||
        value is not null && (value.ProfileGeneration > prior.ProfileGeneration || value.ProfileGeneration == prior.ProfileGeneration &&
        value.ProfileRevision >= prior.ProfileRevision && value.CombatRevision >= prior.CombatRevision && value.LastEventSequence >= prior.LastEventSequence &&
        value.ProfileSetId == prior.ProfileSetId && value.ConfigurationRevision == prior.ConfigurationRevision && value.ConfigurationSha256 == prior.ConfigurationSha256 &&
        !value.Entities.Any(entity => prior.Entities.Any(old => old.EntityId == entity.EntityId && old.EntityGeneration > entity.EntityGeneration)));
    private void ObserveWantedCombat(WantedCombatSnapshot? snapshot)
    {
        if (snapshot is null || !WantedCombatNotOlder(snapshot, ObservedWantedCombat)) return;
        if (ObservedWantedRecovery is null) _wantedObservedRecovery = null;
        _wantedObservedCombat = snapshot; _wantedObservedCharacter = _selected;
        _wantedObservedCharacterGeneration = _cachedBusinessState!.Generation;
        _wantedObservedConnection = _connectionGeneration; _wantedObservedAuthentication = _authenticationGeneration;
    }
    private void InitializeWantedRecovery()
    {
        _ui.WantedRecoveryEnterRequested += EnterWantedRecovery;
        _ui.WantedRecoveryRefreshRequested += RefreshWantedRecovery;
        _ui.WantedRecoveryRequested += RecoverWantedPlayer;
        _ui.WantedRecoveryReturnRequested += ReturnFromWantedRecovery;
    }
    private void EnterWantedRecovery()
    {
        if (_inWantedRecovery || _inTraining || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState?.CharacterId != _selected ||
            !(_ui.Page == "business" && !_inWanted || _ui.Page == "wanted-combat" && _inWantedCombat)) return;
        // Retire even an in-flight attack and every cosmetic replay before the
        // recovery page can request movement. Late combat replies are fenced.
        if (_inWantedCombat) { ObserveWantedCombat(_wantedCombatReply?.Snapshot); RetireWanted(); }
        else { CloseDialogue(); _ui.CloseBusinessLocally(); }
        _stationClick.Cancel(); _station.Clear(false);
        _wantedRecoveryEpoch++; _inWanted = _inWantedRecovery = true;
        _wantedRecoveryConnection = _connectionGeneration; _wantedRecoveryAuthentication = _authenticationGeneration;
        _wantedRecoveryCharacterGeneration = _cachedBusinessState.Generation;
        _wantedRecoveryReply = null; _pendingWantedRecovery = null; _wantedRecoveryNeedsRefresh = true;
        _ui.ShowWantedRecovery(_cachedBusinessState.Name); Send(WantedRecoveryOp.StateRequest, new WantedRecoveryStateRequest());
    }
    private void RetireWantedRecovery()
    {
        _wantedRecoveryEpoch++; _inWantedRecovery = false;
        if (_pendingWantedRecovery is { } pending) _pending.Remove(pending.Id);
        _pendingWantedRecovery = null; _wantedRecoveryReply = null; _wantedRecoveryNeedsRefresh = true;
        _ui?.ResetWantedRecoveryUi();
    }
    private bool WantedRecoveryContextMatches() => _inWantedRecovery && _inWanted && !_inWantedCombat && !_inWantedWarrant &&
        !_inWantedLifecycle && !_inWantedTurnIn && !_inTraining && _authenticated && !_leaving && _selected != 0 &&
        _cachedBusinessState?.CharacterId == _selected && _wantedRecoveryCharacterGeneration == _cachedBusinessState.Generation &&
        _wantedRecoveryConnection == _connectionGeneration && _wantedRecoveryAuthentication == _authenticationGeneration;
    private bool CanSendWantedRecovery(ushort opcode) => WantedRecoveryContextMatches() && _pendingWantedRecovery is null &&
        (opcode == WantedRecoveryOp.StateRequest || opcode == WantedRecoveryOp.Recover && !_wantedRecoveryNeedsRefresh &&
            _wantedRecoveryReply?.State is { CanRecover: true, RecoveryBlocked: false } state &&
            state.ActorRevision == _cachedBusinessState!.Revision && _wantedRecoveryReply.Combat?.Player is { Hp: 0 });
    private void RefreshWantedRecovery()
    {
        if (!WantedRecoveryContextMatches()) return;
        // Refresh is an explicit read, never a resend of an uncertain mutation.
        _wantedRecoveryEpoch++;
        if (_pendingWantedRecovery is { } pending) _pending.Remove(pending.Id);
        _pendingWantedRecovery = null; _wantedRecoveryNeedsRefresh = true;
        Send(WantedRecoveryOp.StateRequest, new WantedRecoveryStateRequest());
    }
    private void RecoverWantedPlayer()
    {
        if (!CanSendWantedRecovery(WantedRecoveryOp.Recover) || _wantedRecoveryReply?.State is not { } state) return;
        Send(WantedRecoveryOp.Recover, new WantedRecoveryRequest { ProfileGeneration = state.ProfileGeneration,
            Revision = state.Revision, LifecycleRevision = state.LifecycleRevision, CombatRevision = state.CombatRevision, ActorRevision = state.ActorRevision });
    }
    private void ReturnFromWantedRecovery()
    {
        if (!_inWantedRecovery) return;
        RetireWanted();
        if (!_authenticated || _selected == 0 || _cachedBusinessState?.CharacterId != _selected) return;
        _ui.ShowBusinessState(_cachedBusinessState);
        if (!WantedEnvelopeProbeOnly) _station.Bind(_cachedBusinessState, _authenticationGeneration);
        Send(BusinessOp.StateRequest, new EmptyRequest());
    }
    private void TrackWantedRecoveryRequest(string id, ushort opcode)
    {
        if (!IsWantedRecoveryOpcode(opcode)) return;
        var state = _wantedRecoveryReply?.State;
        _pendingWantedRecovery = new(id, opcode, _wantedRecoveryEpoch, _cachedBusinessState!.Generation,
            state?.ProfileGeneration ?? 0, state?.Revision ?? 0, state?.LifecycleRevision ?? 0, state?.CombatRevision ?? 0, state?.ActorRevision ?? 0);
        RefreshWantedRecoveryControls();
    }
    private void RefreshWantedRecoveryControls()
    {
        if (_inWantedRecovery) _ui.SetWantedRecoveryControls(CanSendWantedRecovery(WantedRecoveryOp.Recover),
            _pendingWantedRecovery is not null, _wantedRecoveryNeedsRefresh);
    }
    private static bool WantedRecoveryWireComplete(JsonElement root)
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
        if (root.TryGetProperty("lifecycle", out var lifecycle) && lifecycle.ValueKind == JsonValueKind.Object &&
            lifecycle.TryGetProperty("tasks", out var tasks) && tasks.ValueKind == JsonValueKind.Object)
            foreach (var task in tasks.EnumerateObject())
                if (!int.TryParse(task.Name, NumberStyles.None, CultureInfo.InvariantCulture, out int taskId) ||
                    taskId.ToString(CultureInfo.InvariantCulture) != task.Name || task.Value.ValueKind != JsonValueKind.Number || !task.Value.TryGetInt32(out _)) return false;
        return true;
    }
    private void HandleWantedRecoveryPacket(Packet packet)
    {
        try
        {
            using var json = JsonDocument.Parse(packet.Payload);
            if (!WantedRecoveryWireComplete(json.RootElement)) return;
            var reply = JsonSerializer.Deserialize<WantedRecoveryReply>(packet.Payload, WantedRecoveryJson);
            if (reply is not null) HandleWantedRecoveryReply(reply, packet.Opcode == WantedRecoveryOp.Changed);
        }
        catch (JsonException) { }
        catch (InvalidOperationException) { }
        catch (InvalidDataException) { }
    }
    private static bool WantedRecoveryStateValid(WantedRecoveryReply reply)
    {
        if (reply.Version != 1 || reply.RequestId is null || reply.Code is null || reply.Notice is null) return false;
        if (reply.Actor is { } actor && (actor.Version != 1 || actor.RuntimeMode != "gs-business-lua55-online-v1" ||
            actor.CharacterId != reply.CharacterId || actor.Generation != reply.Generation || actor.Revision < 0 || actor.GsMap < 1 ||
            string.IsNullOrWhiteSpace(actor.Name) || string.IsNullOrWhiteSpace(actor.InitializationProvenance) || actor.Level < 1 ||
            actor.MapName is null || actor.CoordinateSpace is null || actor.Skills is null || actor.Skills.Any(skill => skill is null ||
                skill.Id < 1 || skill.Level < 0 || skill.Maximum < skill.Level) ||
            actor.FightState is not (null or 0 or 1) || actor.TravelKnown != (actor.FightState is not null))) return false;
        if (reply.State is not { } state) return reply.Lifecycle is null && reply.Combat is null && !reply.Accepted;
        if (state.ProfileGeneration < 1 || state.Revision < 1 || state.LifecycleRevision < 1 || state.CombatRevision < 0 || state.ActorRevision < 0 ||
            state.PolicyId != "new-manual-downed-safe-return-v1" || state.AvailabilityCode is null ||
            state.Phase is not ("Unknown" or "Idle" or "Reserved" or "Cancelling" or "Cancelled" or "Cleaned" or "Returned" or "Completed" or "Blocked") ||
            reply.Actor is null || reply.Actor.Revision != state.ActorRevision || reply.Lifecycle is not { } lifecycle ||
            lifecycle.ProfileGeneration != state.ProfileGeneration || lifecycle.Revision != state.LifecycleRevision ||
            !WantedLifecycleStateValid(new WantedLifecycleReply { ProfileGeneration = lifecycle.ProfileGeneration, Revision = lifecycle.Revision, State = lifecycle })) return false;
        if (state.TrustedReturnPoint is { } point && (point.SourceMap != 100 || point.RawWorldX != 1607 || point.RawWorldY != 2970 ||
            string.IsNullOrWhiteSpace(point.Provenance))) return false;
        if (reply.Combat is { } combat && (combat.ProfileGeneration != state.ProfileGeneration || combat.ProfileRevision != state.LifecycleRevision ||
            combat.CombatRevision != state.CombatRevision || !WantedCombatStateValid(new WantedCombatReply { Snapshot = combat }))) return false;
        if (state.CanRecover && (state.RecoveryBlocked || state.TrustedReturnPoint is null || reply.Combat?.Player is not { Hp: 0 })) return false;
        if (state.HpRestored && !state.ReturnApplied || state.ReturnApplied && !state.CleanupApplied || state.CleanupApplied && !state.CancelApplied) return false;
        if (state.Phase == "Cancelled" && !state.CancelApplied || state.Phase == "Cleaned" && !state.CleanupApplied ||
            state.Phase == "Returned" && !state.ReturnApplied || state.Phase == "Completed" && !state.HpRestored) return false;
        if (reply.Combat?.Player is { } player && (player.SourceMap != reply.Actor.GsMap || player.RawWorldX != reply.Actor.X || player.RawWorldY != reply.Actor.Y)) return false;
        return true;
    }
    private static bool WantedRecoveryNotOlder(WantedRecoveryStateView? state, WantedRecoveryStateView? prior) => prior is null ||
        state is not null && (state.ProfileGeneration > prior.ProfileGeneration || state.ProfileGeneration == prior.ProfileGeneration &&
        state.Revision >= prior.Revision && state.LifecycleRevision >= prior.LifecycleRevision && state.CombatRevision >= prior.CombatRevision && state.ActorRevision >= prior.ActorRevision);
    private void HandleWantedRecoveryReply(WantedRecoveryReply reply, bool changed)
    {
        if (!WantedRecoveryContextMatches() || reply.CharacterId != _selected || reply.Generation != _cachedBusinessState?.Generation || !WantedRecoveryStateValid(reply)) return;
        var state = reply.State; var shown = _wantedRecoveryReply?.State;
        if (!WantedRecoveryNotOlder(state, shown) || !WantedRecoveryNotOlder(state, ObservedWantedRecovery) || !WantedCombatNotOlder(reply.Combat, ObservedWantedCombat) || !PlayerGrowthCombatCurrent(reply.Combat)) return;
        if (reply.Actor is { } equal && equal.Revision == _cachedBusinessState!.Revision &&
            (equal.GsMap != _cachedBusinessState.GsMap || equal.X != _cachedBusinessState.X || equal.Y != _cachedBusinessState.Y || equal.FightState != _cachedBusinessState.FightState)) return;
        if (changed)
        {
            if (reply.RequestId != "" || reply.RequestOpcode != WantedRecoveryOp.Changed || state is null || shown is null ||
                state.ProfileGeneration != shown.ProfileGeneration || state.Revision == shown.Revision && state.LifecycleRevision == shown.LifecycleRevision &&
                state.CombatRevision == shown.CombatRevision && state.ActorRevision == shown.ActorRevision) return;
            // A push can show actual effects, never acknowledge an action or
            // grant a new manual action. The user can explicitly refresh.
            _wantedRecoveryNeedsRefresh = true;
        }
        else
        {
            if (string.IsNullOrEmpty(reply.RequestId) || _pendingWantedRecovery is not { } pending || pending.Id != reply.RequestId ||
                pending.Opcode != reply.RequestOpcode || pending.Epoch != _wantedRecoveryEpoch || pending.CharacterGeneration != reply.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (pending.Opcode != WantedRecoveryOp.StateRequest && (state is null || state.ProfileGeneration != pending.ProfileGeneration ||
                state.Revision < pending.Revision || state.LifecycleRevision < pending.LifecycleRevision || state.CombatRevision < pending.CombatRevision || state.ActorRevision < pending.ActorRevision)) return;
            _pending.Remove(reply.RequestId); _pendingWantedRecovery = null; _wantedRecoveryNeedsRefresh = false;
        }
        bool staleActor = reply.Actor is { } received && received.Revision < _cachedBusinessState!.Revision;
        _wantedRecoveryNeedsRefresh |= staleActor;
        _wantedRecoveryReply = reply; ObserveWantedCombat(reply.Combat);
        if (ObservedWantedRecovery is null && ObservedWantedCombat is null) _wantedObservedCombat = null;
        _wantedObservedRecovery = state; _wantedObservedCharacter = _selected;
        _wantedObservedCharacterGeneration = _cachedBusinessState!.Generation;
        _wantedObservedConnection = _connectionGeneration; _wantedObservedAuthentication = _authenticationGeneration;
        if (reply.Actor is { } current && !staleActor)
        {
            _applyingWantedRecovery = true;
            try { PresentBusinessState(current); }
            finally { _applyingWantedRecovery = false; }
        }
        _ui.ShowWantedRecoveryReply(reply, _cachedBusinessState); RefreshWantedRecoveryControls();
        if (staleActor && !changed && _pendingWantedRecovery is null) Send(WantedRecoveryOp.StateRequest, new WantedRecoveryStateRequest());
    }
    private void WantedRecoveryActorObserved(BusinessActorState state)
    {
        if (_applyingWantedRecovery || !WantedRecoveryContextMatches() || _wantedRecoveryReply is not { } reply) return;
        if (reply.State is { } shown && state.Revision > shown.ActorRevision) _wantedRecoveryNeedsRefresh = true;
        _ui.ShowWantedRecoveryReply(reply, state); RefreshWantedRecoveryControls();
    }
    private bool WantedRecoveryActionMatches(ActionResult result) => WantedRecoveryContextMatches() &&
        _pendingWantedRecovery is { } pending && pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode &&
        pending.Epoch == _wantedRecoveryEpoch && pending.CharacterGeneration == _cachedBusinessState?.Generation &&
        Match(result.RequestId, result.RequestOpcode, out var owner) && owner.Character == _selected;
    private void WantedRecoveryActionFailure(ActionResult result)
    {
        if (_pendingWantedRecovery is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode) return;
        _pendingWantedRecovery = null; _wantedRecoveryNeedsRefresh = true;
        _ui.SetWantedRecoveryFailure(result.Success ? "unexpected_wanted_recovery_result_envelope" : result.Error);
        RefreshWantedRecoveryControls();
    }
}
