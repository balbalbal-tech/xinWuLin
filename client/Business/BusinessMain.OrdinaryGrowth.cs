using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private OrdinaryGrowthState? _ordinaryGrowthState;
    private OrdinaryGrowthPending? _pendingOrdinaryGrowth;
    private AdventurePlayerSummary? _ordinaryGrowthPlayer;
    private uint _ordinaryGrowthCharacter;
    private int _ordinaryGrowthGeneration;
    private long _ordinaryGrowthConnection, _ordinaryGrowthAuthentication, _ordinaryGrowthActorRevision, _ordinaryGrowthPlayerRevision;
    private bool _ordinaryGrowthNeedsRefresh;
    private string _ordinaryGrowthStatus = "";
    private ulong _ordinaryGrowthNextRefreshMs;
    private sealed record OrdinaryGrowthPending(string Id, ushort Opcode, long Connection, long Authentication,
        uint Character, int Generation, Versioned Request, ulong SentMs, int Attempts);
    internal Action<OrdinaryGrowthReply>? OrdinaryGrowthObservedForQa { get; set; }
    private static bool IsOrdinaryGrowthRequest(ushort opcode) => opcode is OrdinaryGrowthOp.StateRequest or OrdinaryGrowthOp.Upgrade;
    private void InitializeOrdinaryGrowth() => _ui.OrdinaryGrowthUpgradeRequested += UpgradeOrdinaryGrowth;
    private bool OrdinaryGrowthOwnerCurrent => !_combatTestMode && QuanzhouGameplayReady && _authenticated && !_leaving && _selected != 0 &&
        _ordinaryGrowthCharacter == _selected && _ordinaryGrowthGeneration == _cachedBusinessState?.Generation &&
        _ordinaryGrowthConnection == _connectionGeneration && _ordinaryGrowthAuthentication == _authenticationGeneration;
    private bool OrdinaryGrowthPendingCurrent(OrdinaryGrowthPending pending) => OrdinaryGrowthOwnerCurrent && pending.Character == _selected &&
        pending.Generation == _ordinaryGrowthGeneration && pending.Connection == _connectionGeneration && pending.Authentication == _authenticationGeneration;
    private bool OrdinaryGrowthFresh => _ordinaryGrowthState is { } state && state.ActorRevision >= _ordinaryGrowthActorRevision && state.PlayerRevision >= _ordinaryGrowthPlayerRevision;
    private void RetireOrdinaryGrowth()
    {
        RetireOrdinaryStorage(); RetireOrdinaryCrafting();
        if (_pendingOrdinaryGrowth is { } pending) _pending.Remove(pending.Id);
        _pendingOrdinaryGrowth = null; _ordinaryGrowthState = null; _ordinaryGrowthPlayer = null;
        _ordinaryGrowthCharacter = 0; _ordinaryGrowthGeneration = 0; _ordinaryGrowthActorRevision = _ordinaryGrowthPlayerRevision = 0;
        _ordinaryGrowthNeedsRefresh = false; _ordinaryGrowthNextRefreshMs = 0;
        _ordinaryGrowthStatus = "";
        _ui?.ShowOrdinaryGrowth(null, false, false, "正在同步升级条件");
    }
    // Actor revisions govern level; player revisions govern EXP. An old actor
    // packet may still carry a newer player branch, which is observed separately.
    private bool OrdinaryGrowthActorObserved(BusinessActorState actor)
    {
        if (actor.Adventure is null || actor.CharacterId != _selected || !AdventureEnvelope.PlayerValid(actor.Adventure) ||
            actor.Adventure.CharacterId != actor.CharacterId || actor.Adventure.CharacterGeneration != actor.Generation) return true;
        bool sameOwner = _ordinaryGrowthCharacter == actor.CharacterId && _ordinaryGrowthConnection == _connectionGeneration && _ordinaryGrowthAuthentication == _authenticationGeneration;
        if (sameOwner && actor.Generation < _ordinaryGrowthGeneration) return false;
        if (!sameOwner || actor.Generation != _ordinaryGrowthGeneration)
        {
            RetireOrdinaryGrowth();
            _ordinaryGrowthCharacter = actor.CharacterId; _ordinaryGrowthGeneration = actor.Generation;
            _ordinaryGrowthConnection = _connectionGeneration; _ordinaryGrowthAuthentication = _authenticationGeneration;
            _ordinaryGrowthNeedsRefresh = true;
        }
        ObserveOrdinaryGrowthPlayer(actor.Adventure);
        if (actor.Revision < _ordinaryGrowthActorRevision || _ordinaryGrowthState is { } known && actor.Revision == known.ActorRevision && actor.Level != known.Level) return false;
        if (actor.Revision > _ordinaryGrowthActorRevision) { _ordinaryGrowthActorRevision = actor.Revision; _ordinaryGrowthNeedsRefresh = true; }
        RefreshOrdinaryGrowthControls(); return true;
    }
    private void ObserveOrdinaryGrowthPlayer(AdventurePlayerSummary player)
    {
        if (player.CharacterId != _ordinaryGrowthCharacter || player.CharacterGeneration != _ordinaryGrowthGeneration || player.Revision < _ordinaryGrowthPlayerRevision) return;
        if (player.Revision == _ordinaryGrowthPlayerRevision && _ordinaryGrowthPlayer is { } same && player.Experience != same.Experience) return;
        if (player.Revision > _ordinaryGrowthPlayerRevision) { _ordinaryGrowthPlayerRevision = player.Revision; _ordinaryGrowthNeedsRefresh = true; }
        _ordinaryGrowthPlayer = player;
        _ui.UpdateAdventurePlayer(player); RefreshOrdinaryGrowthControls();
    }
    private AdventurePlayerSummary CurrentOrdinaryGrowthPlayer(AdventurePlayerSummary player) =>
        _ordinaryGrowthPlayer is { } current && current.CharacterId == player.CharacterId && current.CharacterGeneration == player.CharacterGeneration && current.Revision >= player.Revision
            ? current : player;
    private AdventureWorldState OrdinaryGrowthWorldObserved(AdventureWorldState world)
    {
        ObserveOrdinaryGrowthPlayer(world.Self);
        return world with { Self = CurrentOrdinaryGrowthPlayer(world.Self) };
    }
    private bool OrdinaryGrowthStoryCurrent(StarterStoryState state) =>
        state.CharacterId != _ordinaryGrowthCharacter || state.Generation != _ordinaryGrowthGeneration ||
        state.Revision >= _ordinaryGrowthPlayerRevision && (state.Revision != _ordinaryGrowthPlayerRevision || _ordinaryGrowthPlayer is null || state.Experience == _ordinaryGrowthPlayer.Experience);
    private void OrdinaryGrowthStoryObserved(StarterStoryState state)
    {
        if (_ordinaryGrowthPlayer is not { } player || state.CharacterId != player.CharacterId || state.Generation != player.CharacterGeneration || !OrdinaryGrowthStoryCurrent(state)) return;
        ObserveOrdinaryGrowthPlayer(player with { Revision = state.Revision, Experience = state.Experience });
    }
    private void RequestOrdinaryGrowthState()
    {
        if (!OrdinaryGrowthOwnerCurrent || !_inAdventure || _ui.Page != "adventure" || _pendingOrdinaryGrowth is not null || Time.GetTicksMsec() < _ordinaryGrowthNextRefreshMs) return;
        SendOrdinaryGrowth(OrdinaryGrowthOp.StateRequest);
    }
    private void UpgradeOrdinaryGrowth()
    {
        if (!OrdinaryGrowthOwnerCurrent || !_inAdventure || _ui.Page != "adventure" || _pendingOrdinaryGrowth is not null || _ordinaryGrowthNeedsRefresh || !OrdinaryGrowthFresh ||
            _ordinaryGrowthState is not { CanUpgrade: true, PendingTimer: false } || _pendingStarterStory is not null || _pendingStarterTraining is not null || _pendingNoviceHunting is not null ||
            _pendingAdventureMovement is not null || _adventureMovement is not { Moving: false, Saved: true }) return;
        SendOrdinaryGrowth(OrdinaryGrowthOp.Upgrade);
    }
    private void SendOrdinaryGrowth(ushort opcode)
    {
        if (!LegacyGameplayEnabled) return;
        if (!_connection.Connected) { ConnectionLost(); return; }
        if (_pending.Count >= 32 || _pendingOrdinaryGrowth is not null) return;
        // This is the whole intent. No character ID, EXP, level, potential or
        // combat attribute can be supplied by the client.
        string id = Guid.NewGuid().ToString("N");
        Versioned request = opcode == OrdinaryGrowthOp.StateRequest ? new EmptyRequest { Version = OrdinaryGrowthWire.ExtendedVersion, RequestId = id } :
            new OrdinaryGrowthRequest { Version = OrdinaryGrowthWire.ExtendedVersion, RequestId = id, Generation = _ordinaryGrowthGeneration,
                ExpectedActorRevision = _ordinaryGrowthState?.ActorRevision ?? _ordinaryGrowthActorRevision,
                ExpectedPlayerRevision = _ordinaryGrowthState?.PlayerRevision ?? _ordinaryGrowthPlayerRevision };
        _pendingOrdinaryGrowth = new(request.RequestId, opcode, _connectionGeneration, _authenticationGeneration, _selected,
            _ordinaryGrowthGeneration, request, Time.GetTicksMsec(), 1);
        _pending.Add(request.RequestId, new(opcode, _connectionGeneration, _authenticationGeneration, _selected));
        _ordinaryGrowthNeedsRefresh = false;
        RefreshOrdinaryGrowthControls("");
        _ = _connection.SendAsync(opcode, request);
    }
    private void HandleOrdinaryGrowthPacket(Packet packet)
    {
        if (!OrdinaryGrowthEnvelope.TryReply(packet, out var reply) || !OrdinaryGrowthOwnerCurrent || !_inAdventure || _ui.Page != "adventure") return;
        bool changed = packet.Opcode == OrdinaryGrowthOp.Changed; var pending = _pendingOrdinaryGrowth;
        if (!changed && (pending is null || !OrdinaryGrowthPendingCurrent(pending) || pending.Id != reply.RequestId || pending.Opcode != reply.RequestOpcode ||
            !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected)) return;
        var state = reply.State;
        if (state is not null && (state.CharacterId != _selected || state.Generation != _ordinaryGrowthGeneration)) return;
        // A matching delayed reply resolves its request, but cannot roll either
        // revision stream back after a newer Changed, story or world snapshot.
        bool fresh = state is not null && state.ActorRevision >= _ordinaryGrowthActorRevision && state.PlayerRevision >= _ordinaryGrowthPlayerRevision;
        if (fresh && _ordinaryGrowthState is { } prior &&
            (state!.ActorRevision == prior.ActorRevision && (state.Level != prior.Level || state.Potential != prior.Potential) ||
             state.PlayerRevision == prior.PlayerRevision && state.Experience != prior.Experience)) return;
        if (fresh && _ordinaryGrowthPlayer is { } same && state!.PlayerRevision == same.Revision && state.Experience != same.Experience) return;
        if (fresh && _cachedBusinessState is { } actor && state!.ActorRevision == actor.Revision && state.Level != actor.Level) return;
        if (!changed) { _pending.Remove(reply.RequestId); _pendingOrdinaryGrowth = null; }
        if (fresh)
        {
            _ordinaryGrowthState = state; _ordinaryGrowthActorRevision = state!.ActorRevision; _ordinaryGrowthPlayerRevision = state.PlayerRevision;
            if (_ordinaryGrowthPlayer is { } player) _ordinaryGrowthPlayer = player with { Revision = state.PlayerRevision, Experience = state.Experience };
            _ordinaryGrowthNeedsRefresh = !reply.Saved; _ordinaryGrowthNextRefreshMs = Time.GetTicksMsec() + 1000;
        }
        else { _ordinaryGrowthNeedsRefresh = true; _ordinaryGrowthNextRefreshMs = Time.GetTicksMsec() + 250; }
        OrdinaryGrowthObservedForQa?.Invoke(reply);
        string notice = reply.Accepted ? !reply.Saved ? "保存待确认" : state is { PendingTimer: true } ? "升级计时中…" :
            reply.RequestOpcode == OrdinaryGrowthOp.Upgrade ? "升级已确认 · 已保存" : "" : OrdinaryGrowthNotice(reply.Code);
        RefreshOrdinaryGrowthControls(notice);
        if (!changed && pending?.Opcode == OrdinaryGrowthOp.Upgrade) _ui.SetAdventureNotice(notice.Length > 0 ? notice : "升级状态已同步");
    }
    private void InvalidateOrdinaryGrowthConditions()
    { if (OrdinaryGrowthOwnerCurrent) _ordinaryGrowthNeedsRefresh = true; }
    private void RefreshOrdinaryGrowthControls(string? notice = null)
    {
        if (notice is not null) _ordinaryGrowthStatus = notice;
        bool busy = _pendingOrdinaryGrowth is not null;
        bool ready = OrdinaryGrowthFresh && !_ordinaryGrowthNeedsRefresh;
        if (_ordinaryGrowthState is { } state && state.CanUpgrade &&
            (_pendingStarterStory is not null || _pendingStarterTraining is not null || _pendingNoviceHunting is not null || _pendingAdventureMovement is not null || _adventureMovement is not { Moving: false, Saved: true })) ready = false;
        _ui.ShowOrdinaryGrowth(_ordinaryGrowthState, busy, ready, _ordinaryGrowthStatus);
    }
    private void ProcessOrdinaryGrowth()
    {
        if (!LegacyGameplayEnabled) return;
        if (!OrdinaryGrowthOwnerCurrent || !_inAdventure) return;
        ulong now = Time.GetTicksMsec();
        if (_pendingOrdinaryGrowth is { } pending)
        {
            if (!OrdinaryGrowthPendingCurrent(pending)) { RetireOrdinaryGrowth(); return; }
            ulong retryAfter = (ulong)Math.Min(8000, 3000 + Math.Min(pending.Attempts, 5) * 1000);
            if (now - pending.SentMs >= retryAfter && _connection.Connected)
            {
                // Never generate another intent while the result is uncertain.
                _pendingOrdinaryGrowth = pending with { SentMs = now, Attempts = Math.Min(pending.Attempts + 1, 6) };
                _ = _connection.SendAsync(pending.Opcode, pending.Request);
                RefreshOrdinaryGrowthControls("正在重试确认…");
            }
            return;
        }
        if (_ordinaryGrowthState is { PendingTimer: true } timer && timer.TimerDueUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
            _ordinaryGrowthNeedsRefresh = true; // The server alone completes timers.
        if (_ordinaryGrowthNeedsRefresh) RequestOrdinaryGrowthState();
        RefreshOrdinaryGrowthControls();
    }
    private bool OrdinaryGrowthActionMatches(ActionResult result) => _pendingOrdinaryGrowth is { } pending && OrdinaryGrowthPendingCurrent(pending) &&
        pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode;
    private void OrdinaryGrowthActionFailure(ActionResult result)
    {
        if (!IsOrdinaryGrowthRequest(result.RequestOpcode) || !OrdinaryGrowthActionMatches(result)) return;
        _pendingOrdinaryGrowth = null; _ordinaryGrowthNeedsRefresh = true; _ordinaryGrowthNextRefreshMs = Time.GetTicksMsec() + 1000;
        string notice = OrdinaryGrowthNotice(result.Error); RefreshOrdinaryGrowthControls(notice); _ui.SetAdventureNotice(notice);
    }
    private static string OrdinaryGrowthNotice(string code) => code switch
    {
        "ordinary_growth_experience_insufficient" or "ordinary_growth_insufficient_exp" => "经验不足",
        "ordinary_growth_level_cap" => "已达开放等级上限",
        "ordinary_growth_progression_required" => "继续升到13级前，请先完成现有入门流程；不会自动入派或授予技能。",
        "ordinary_growth_timer_pending" => "升级计时中…",
        "ordinary_growth_actor_revision_stale" or "ordinary_growth_player_revision_stale" or "ordinary_growth_revision_stale" => "状态已变化，正在同步…",
        "ordinary_growth_movement_active" => "请先停止行走",
        _ => "升级条件待确认，请稍候"
    };
}
