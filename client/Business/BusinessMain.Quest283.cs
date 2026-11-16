using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private Quest283State? _quest283State;
    private Quest283Pending? _pendingQuest283;
    // Safety ownership survives closing display ownership. Only actually sent
    // commits are retained, bounded within this selection/physical connection.
    private readonly Dictionary<string, Quest283Pending> _quest283SentCommits = [];
    private const int Quest283SafetyBudget = 32;
    private StarterStoryMenu? _quest283PresentedMenu;
    private string _quest283View = "", _quest283NpcIntent = "";
    private bool _quest283ProbeAttempted, _quest283Unavailable, _quest283RefreshWanted;
    private long _quest283Epoch;
    private ulong _quest283NextReadAttempt;
    private ulong _quest283IntentDeadline;
    private Packet? _quest283DeferredStory;
    private string _quest283ReconcileRequest = "";
    private sealed record Quest283Pending(ushort Opcode, Versioned Request, long Connection, long Authentication,
        long AdventureEpoch, long Epoch, uint Character, int Generation, string MovementSession, string MapEpoch,
        long PositionRevision, long ActorRevision, long PlayerRevision, string NpcKey, ulong Sent);
    // Optional integration with the separately owned original NPC-facing slice.
    partial void Quest283OpenDispatched(string key);
    partial void ObserveQuest283Flow(string kind,Quest283Pending? owner,Quest283Reply? reply);
    private bool Quest283SessionOwner => AdventureGameplayReady && !OrdinaryCombatDeathBlocked && _inAdventure && _authenticated && !_leaving && _selected != 0 &&
        _ui.Page == "adventure" && _cachedBusinessState is { Adventure.Hp: > 0 } actor && actor.CharacterId == _selected &&
        _adventureMovement is { } movement && movement.CharacterId == _selected && movement.CharacterGeneration == actor.Generation;
    private bool Quest283Owner => Quest283SessionOwner && _adventureMovement is { } movement &&
        _adventure.ReadyFor(movement, _authenticationGeneration, _travelState?.MapEpoch);
    private bool Quest283ForeignBusy => _pendingTravel is not null || _pendingStarterTraining is not null || _pendingNoviceHunting is not null ||
        _pendingOrdinaryGrowth is not null || _pendingOrdinaryCrafting is not null || _pendingOrdinaryStorage is not null ||
        _ordinaryCraftingState?.Pending is not null || _pendingOrdinaryCombat is not null || _pendingActiveSkill is not null || _pendingCombatSkill is not null;
    private bool CanSendQuest283(bool storyReconciliation = false, bool readOnly = false) => (readOnly ? Quest283SessionOwner : Quest283Owner) && !_quest283Unavailable &&
        _pendingQuest283 is null && !Quest283ForeignBusy && (storyReconciliation || _pendingStarterStory is null) &&
        _pendingAdventureMovement is null && _adventureMovement is { Saved: true, Moving: false } &&
        _adventureWorld is { Saved: true, Self.Hp: > 0 };
    private void InitializeQuest283()
    {
        _ui.Quest283Requested += OpenQuest283FromStarter;
        _ui.Quest283JournalRequested += OpenQuest283Journal;
        _ui.Quest283NavigateRequested += NavigateQuest283Journal;
        _ui.Quest283TalkRequested += TalkQuest283Journal;
        _ui.Quest293Requested += OpenQuest293;
        _ui.Quest294Requested += OpenQuest294;
        _ui.Quest295Requested += OpenQuest295;
    }
    private void RetireQuest283()
    {
        RetireQuest293();
        CloseQuest283(); _quest283StarterRefreshTarget = null; _quest283State = null; _quest283ProbeAttempted = _quest283Unavailable = _quest283RefreshWanted = false;
        _quest283DeferredStory = null; _quest283SentCommits.Clear(); _quest283NextReadAttempt=0; _ui?.ResetQuest283Ui();
    }
    private void CloseQuest283()
    {
        if (_pendingQuest283 is not null) ObserveQuest283Flow("closed",_pendingQuest283,null);
        _quest283AwaitedChanged = null; _quest283CommitFlight = null; _quest283StarterRefreshRpc = "";
        bool owned = _quest283View.Length > 0;
        _quest283Epoch++; _quest283View = _quest283NpcIntent = ""; _quest283IntentDeadline = 0; _quest283PresentedMenu = null;
        if (_pendingQuest283 is { } p) _pending.Remove(p.Request.RequestId);
        _pendingQuest283 = null; _quest283DeferredStory = null; _quest283ReconcileRequest = "";
        if (_quest283State is { } state) _quest283State = state with { Menu = null };
        if (owned) { _ui?.CloseStarterStoryLocally(); _ui?.SetStarterStoryBusy(false); }
    }
    private void OpenQuest283FromStarter(StarterStoryMenu menu)
    {
        if (menu.NpcKey != Quest283Contract.Yesou || !ReferenceEquals(menu, _starterStoryReply?.Menu) ||
            _starterStoryView != "npc" || _quest283State is not { Enabled: true } state || state.CharacterId != menu.CharacterId ||
            state.Generation != menu.Generation || state.PlayerRevision != menu.Revision) return;
        OpenQuest283Npc(Quest283Contract.Yesou);
    }
    private void OpenQuest283Npc(string key)
    {
        if(_pending.Count>=32){_ui.SetAdventureNotice("请等待当前操作结束，再与任务人物交谈");return;}
        if (!CanSendQuest283() || !Quest283Envelope.NpcContact(_adventureWorld, _adventureMovement, key))
        { _ui.SetAdventureNotice(_quest283Unavailable ? "当前服务器尚未开放任务283" : "请等待场景就绪并停在对方身旁，再交谈"); return; }
        CancelFactionTravelNavigation(); CancelNpcApproach(); CloseStarterStory(); CloseActiveSkills(); CloseCombatSkills();
        _quest283View = "npc"; _quest283NpcIntent = key;
        _quest283IntentDeadline = Time.GetTicksMsec() + Quest283Contract.RpcTimeoutMilliseconds;
        RequestQuest283State();
    }
    private void OpenQuest283Journal()
    {
        if (_quest283View == "journal") { CloseQuest283(); return; }
        if(_pending.Count>=32){_ui.SetAdventureNotice("请等待当前操作结束，再打开任务283日志");return;}
        if (!CanSendQuest283(readOnly: true)) { _ui.SetAdventureNotice(_quest283Unavailable ? "当前服务器尚未开放任务283" : "请先停止行走并等待当前操作结束"); return; }
        CancelFactionTravelNavigation(); CancelNpcApproach(); CloseStarterStory(); CloseActiveSkills(); CloseCombatSkills();
        _quest283View = "journal"; RequestQuest283State();
    }
    private bool RequestQuest283State(bool reconcileStory = false)
    {
        ulong now=Time.GetTicksMsec();
        bool background=_quest283View.Length==0&&!reconcileStory;
        if (background&&now<_quest283NextReadAttempt || !CanSendQuest283(reconcileStory, readOnly: true)) return false;
        // Bound unsuccessful admission attempts; never write this timer after callbacks.
        if(background)_quest283NextReadAttempt=now+1000;
        return SendQuest283(Quest283Op.StateRequest, new Quest283StateRequest(), _quest283NpcIntent, reconcileStory);
    }
    private bool SendQuest283(ushort opcode, Versioned request, string key = "", bool reconcileStory = false)
    {
        if (!LegacyGameplayEnabled) return false;
        if (!CanSendQuest283(reconcileStory, readOnly: opcode == Quest283Op.StateRequest) || !_connection.Connected || _pending.Count >= 32 || !Quest283Envelope.IsRequest(opcode)) return false;
        if (opcode == Quest283Op.Commit && _quest283SentCommits.Count >= Quest283SafetyBudget)
        { _ui.SetAdventureNotice("本次连接的任务操作记录已满，请重新登录后核对状态"); return false; }
        var movement = _adventureMovement!; var actor = _cachedBusinessState!;
        request = request with { RequestId = Guid.NewGuid().ToString("N") };
        _pendingQuest283 = new(opcode, request, _connectionGeneration, _authenticationGeneration, _adventureEpoch, _quest283Epoch,
            _selected, actor.Generation, movement.Session, _travelState!.MapEpoch, movement.PositionRevision,
            _quest283State?.ActorRevision ?? actor.Revision, _quest283State?.PlayerRevision ?? _adventureWorld!.Self.Revision, key, Time.GetTicksMsec());
        _pending.Add(request.RequestId, new(opcode, _connectionGeneration, _authenticationGeneration, _selected));
        // Consume only an actually admitted read, before the first UI/observer callback.
        if(opcode==Quest283Op.StateRequest){_quest283ProbeAttempted=true;_quest283RefreshWanted=false;}
        if (opcode == Quest283Op.Commit)
        {
            _quest283SentCommits.Add(request.RequestId, _pendingQuest283);
            TrackQuest283CommitFlight(_pendingQuest283);
        }
        if (_quest283View.Length > 0) _ui.SetStarterStoryBusy(true);
        ObserveQuest283Flow("sent",_pendingQuest283,null);
        _ = _connection.SendAsync(opcode, request);
        if (opcode == Quest283Op.Open) Quest283OpenDispatched(key);
        return true;
    }
    private bool Quest283SafetyOwnerCurrent(Quest283Pending p) => _authenticated && !_leaving && _selected != 0 &&
        p.Connection == _connectionGeneration && p.Authentication == _authenticationGeneration && p.AdventureEpoch == _adventureEpoch &&
        p.Character == _selected && _cachedBusinessState is { } actor && actor.CharacterId == _selected && actor.Generation == p.Generation;
    private bool HandleQuest283ConnectionFailure(Packet packet)
    {
        // Do not retire or replace an existing physical path-fatal latch here.
        if (PathConnectionFaulted) return false;
        if (packet.Opcode is not (Op.Result or Quest283Op.Reply or Quest283Op.Changed)) return false;
        // Retire display deadlines first; preserve only the local safety identity
        // for a matching current read fatal, or the independent sent-write ledger.
        Quest283Pending? receivedOwner = _pendingQuest283;
        Quest283Reply? receivedReply = null;
        if(packet.Opcode==Quest283Op.Reply&&Quest283Envelope.TryReply(packet,out var decoded))
        {receivedReply=decoded;ObserveQuest283Flow("received",receivedOwner,decoded);}
        RetireExpiredQuest283();
        string id, operation = "", boundaryCode; ushort opcode;
        if (packet.Opcode == Op.Result)
        {
            if (!TryDecodeWantedLifecycleAction(packet, out var result) || result.Success || !(Quest283Envelope.FatalCode(result.Error) || Quest283Envelope.OwnerLostCode(result.Error)) || !Quest283Envelope.IsRequest(result.RequestOpcode)) return false;
            id = result.RequestId; opcode = result.RequestOpcode; boundaryCode = result.Error;
        }
        else if (packet.Opcode == Quest283Op.Reply)
        {
            if (receivedReply is not{} reply || reply.Accepted || !(Quest283Envelope.FatalCode(reply.Code) || Quest283Envelope.OwnerLostCode(reply.Code))) return false;
            id = reply.RequestId; opcode = reply.RequestOpcode; operation = reply.OperationId; boundaryCode = reply.Code;
        }
        else return false;
        Quest283Pending? owner = receivedOwner is { } pending && pending.Request.RequestId == id && pending.Opcode == opcode ? pending :
            _quest283SentCommits.TryGetValue(id, out var sent) && sent.Opcode == opcode ? sent : null;
        if (owner is null || !Quest283SafetyOwnerCurrent(owner) || packet.Opcode == Quest283Op.Reply &&
            owner.Request is Quest283CommitRequest commit && operation != commit.OperationId) return false;
        ObserveQuest283Flow("connection_"+boundaryCode,owner,receivedReply);
        CancelFactionTravelRecovery(true);
        ConnectionLost(Quest283Envelope.OwnerLostCode(boundaryCode) ? "角色选择已失效，任务操作可能已保存，请正常登录后核对结果" : "服务器任务保存状态需要恢复，请重新登录后核对结果");
        return true;
    }
    private static bool Quest283DeadlineExpired(ulong sent, ulong now) => unchecked(now - sent) >= Quest283Contract.RpcTimeoutMilliseconds;
    private bool Quest283StoryDeadlineExpired(ulong now, bool includeStory) =>
        (includeStory || _quest283DeferredStory is not null || _quest283ReconcileRequest.Length > 0) &&
        _pendingStarterStory is { } story && Quest283DeadlineExpired(story.Sent, now);
    private bool Quest283OwnerDeadlineExpired(ulong now, bool includeStory = false) =>
        _pendingQuest283 is { } pending && Quest283DeadlineExpired(pending.Sent, now) ||
        _quest283IntentDeadline > 0 && now >= _quest283IntentDeadline || Quest283StoryDeadlineExpired(now, includeStory);
    private bool RetireExpiredQuest283(bool includeStory = false)
    {
        // Each owner retains its original deadline. A second RPC or an already
        // verified cached fact never renews the earlier display-owner lifetime.
        ulong now = Time.GetTicksMsec();
        if (!Quest283OwnerDeadlineExpired(now, includeStory)) return false;
        bool storyExpired = Quest283StoryDeadlineExpired(now, includeStory);
        bool visible = _quest283View.Length > 0 || storyExpired && _starterStoryView.Length > 0;
        bool mutation = _pendingQuest283?.Opcode == Quest283Op.Commit;
        ObserveQuest283Flow("expired",_pendingQuest283,null);
        if (storyExpired) CloseStarterStory(false); else CloseQuest283();
        if (visible) _ui.SetAdventureNotice(mutation ? "尚未收到任务操作结果，请重新打开核对服务器状态" : "任务响应超时，请重新打开窗口核对", true);
        return true;
    }
    private bool Quest283PendingCurrent(Quest283Pending p) => !Quest283OwnerDeadlineExpired(Time.GetTicksMsec()) && !Quest283DeadlineExpired(p.Sent, Time.GetTicksMsec()) && (p.Opcode == Quest283Op.StateRequest ? Quest283SessionOwner : Quest283Owner) && p.Connection == _connectionGeneration &&
        p.Authentication == _authenticationGeneration && p.AdventureEpoch == _adventureEpoch && p.Epoch == _quest283Epoch &&
        p.Character == _selected && p.Generation == _cachedBusinessState!.Generation && _adventureMovement is { Saved: true, Moving: false } m &&
        p.MovementSession == m.Session && p.MapEpoch == _travelState!.MapEpoch &&
        (_quest283CommitFlight is { } flight && ReferenceEquals(flight.Pending, p)
            ? Quest283CommitFlightCurrent(flight) : p.PositionRevision == m.PositionRevision &&
                (p.NpcKey.Length == 0 || Quest283Envelope.NpcContact(_adventureWorld, m, p.NpcKey)));
    private bool Quest283SnapshotCurrent(Quest283State state) => Quest283SessionOwner && _adventureMovement is { } m &&
        Quest283Envelope.Matches(state, m, _travelState!.MapEpoch) && state.ActorRevision >= _cachedBusinessState!.Revision &&
        state.PlayerRevision >= (_adventureWorld?.Self.Revision ?? 0) && state.PositionRevision == m.PositionRevision;
    private bool Quest283RevisionsReady(Quest283State state) => Quest283SnapshotCurrent(state) && state.Saved &&
        state.ActorRevision == _cachedBusinessState!.Revision && state.PlayerRevision == _adventureWorld!.Self.Revision;
    private void ContinueQuest283Open()
    {
        if (_quest283View != "npc" || _quest283NpcIntent.Length == 0 || _pendingQuest283 is not null || !CanSendQuest283() ||
            _quest283State is not { Enabled: true } state || !Quest283RevisionsReady(state) ||
            !Quest283Envelope.NpcContact(_adventureWorld, _adventureMovement, _quest283NpcIntent)) return;
        SendQuest283(Quest283Op.Open, new Quest283OpenRequest { NpcKey = _quest283NpcIntent, Generation = state.Generation,
            ExpectedActorRevision = state.ActorRevision, ExpectedPlayerRevision = state.PlayerRevision, ExpectedPositionRevision = state.PositionRevision,
            MovementSession = state.MovementSession, MapEpoch = state.MapEpoch }, _quest283NpcIntent);
    }
    private void CommitQuest283(StarterStoryMenu displayed, StarterStoryTaskState task, bool finish)
    {
        if (!CanSendQuest283() || _quest283View != "npc" || !ReferenceEquals(displayed, _quest283PresentedMenu) ||
            _quest283State is not { Enabled: true, Menu: { } menu } state || !Quest283RevisionsReady(state) ||
            !ReferenceEquals(task, state.Task) || task.TaskId != 283 || !(finish ? task.CanFinish : task.CanAccept) ||
            menu.Action != (finish ? Quest283Contract.Finish : Quest283Contract.Accept) || menu.Token != displayed.Session ||
            menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() || !Quest283Envelope.NpcContact(_adventureWorld, _adventureMovement, menu.NpcKey)) return;
        SendQuest283(Quest283Op.Commit, new Quest283CommitRequest { OperationId = Guid.NewGuid().ToString("N"), Action = menu.Action,
            MenuToken = menu.Token, Generation = state.Generation, ExpectedActorRevision = menu.ActorRevision, ExpectedPlayerRevision = menu.PlayerRevision,
            ExpectedPositionRevision = menu.PositionRevision, MovementSession = state.MovementSession, MapEpoch = state.MapEpoch }, menu.NpcKey);
    }
    private bool HandleQuest283(Packet packet)
    {
        if (packet.Opcode is not (Quest283Op.Reply or Quest283Op.Changed)) return false;
        // Incoming is drained before _Process deadlines. Retire from the same
        // monotonic clock BEFORE an expired reply can acquire UI or report gain.
        if (RetireExpiredQuest283()) return true;
        if (packet.Opcode == Quest283Op.Changed)
        {
            if (!Quest283Envelope.TryChanged(packet, out var changed) || _quest283State is not { } prior || _pendingQuest283 is not null ||
                !Quest283Monotonic(prior, changed)) return true;
            if (!Quest283ChangedAuthorityProves(changed)) { DeferQuest283Changed(changed); return true; }
            // Never create UI ownership from an unsolicited message.
            CloseQuest283(); ObserveQuest283(changed); return true;
        }
        if (packet.Opcode != Quest283Op.Reply) return false;
        if (!Quest283Envelope.TryReply(packet, out var reply)) { ObserveQuest283Flow("rejected_envelope",_pendingQuest283,null); return true; }
        if (_pendingQuest283 is not { } p) { ObserveQuest283Flow("rejected_no_pending",null,reply); return true; }
        if (p.Request.RequestId != reply.RequestId || p.Opcode != reply.RequestOpcode) { ObserveQuest283Flow("rejected_request_identity",p,reply); return true; }
        if (!Quest283PendingCurrent(p)) { ObserveQuest283Flow("rejected_owner",p,reply); return true; }
        if (!Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) { ObserveQuest283Flow("rejected_rpc_owner",p,reply); return true; }
        if (p.Request.RequestId == _quest283StarterRefreshRpc && !Quest283StarterRefreshCurrent(_quest283StarterRefreshTarget))
        { ObserveQuest283Flow("rejected_starter_menu_owner",p,reply); CloseQuest283(); return true; }
        if (p.Request is Quest283CommitRequest command && (command.OperationId != reply.OperationId || reply.Accepted &&
            (reply.State is not { } committed || (command.Action == Quest283Contract.Accept ? committed.AcceptanceOperationId : committed.CompletionOperationId) != command.OperationId ||
             !reply.WasReplay && (committed.PlayerRevision <= command.ExpectedPlayerRevision || committed.ActorRevision <= command.ExpectedActorRevision))))
        {ObserveQuest283Flow("rejected_operation_proof",p,reply);return true;}
        // The first proved success also owns the slot against a later ordinary
        // negative/null-State reply. Safety-fatal/owner-lost packets have already
        // passed through HandleQuest283ConnectionFailure before this admission.
        if (_quest283CommitFlight is { Reply: { } original } held && ReferenceEquals(held.Pending, p) &&
            !Quest283Envelope.FatalCode(reply.Code) && !Quest283Envelope.OwnerLostCode(reply.Code) &&
            !original.Payload.SequenceEqual(packet.Payload))
        { ObserveQuest283Flow("rejected_held_commit_conflict",p,reply); return true; }
        if (reply.State is { } state)
        {
            if (_quest283CommitFlight is { } flight && ReferenceEquals(flight.Pending, p) && reply.Accepted)
            {
                if (!Quest283CommitReplyMatches(flight, reply))
                { ObserveQuest283Flow("rejected_commit_core",p,reply); return true; }
                if (!Quest283ChangedAuthorityProves(state))
                { HoldQuest283CommitReply(flight, packet, reply); return true; }
            }
            if(!Quest283SnapshotCurrent(state)){ObserveQuest283Flow("rejected_snapshot_revision",p,reply);return true;}
            if(_quest283State is{} previous&&!Quest283Monotonic(previous,state)){ObserveQuest283Flow("rejected_monotonic",p,reply);return true;}
        }
        if (reply.State?.Menu is { } menu && (p.Opcode != Quest283Op.Open || menu.NpcKey != p.NpcKey ||
            menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() || menu.ExpiresUnixMs > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + Quest283Contract.MenuLifetimeMilliseconds + 5000))
        {ObserveQuest283Flow("rejected_menu",p,reply);return true;}
        ObserveQuest283Flow("consumed",p,reply);
        _pending.Remove(reply.RequestId); _pendingQuest283 = null; _ui.SetStarterStoryBusy(false);
        if (reply.State is { } observed) ObserveQuest283(observed);
        if (p.Opcode == Quest283Op.StateRequest) ReplayQuest283DeferredStory();
        if (!reply.Accepted || !reply.Saved || reply.State is not { Enabled: true } current)
        {
            bool visible = _quest283View.Length > 0; CloseQuest283();
            if (reply.Code is "quest283_cold_reload_required" or "business_cold_reload_required")
            { CancelFactionTravelRecovery(true); ConnectionLost("任务保存状态需要重新载入，请重新登录后核对"); return true; }
            if (visible) _ui.SetAdventureNotice(reply.State is { Enabled: false } ? "当前服务器尚未开放任务283" : "任务操作尚未完成：" + reply.Code, true);
            return true;
        }
        if (p.Opcode == Quest283Op.Commit)
        {
            string notice = current.Phase == "completed" ? "任务已完成 · 已保存 · 经验 +" + current.CompletionExperience + " · 已加入少林" : "任务已接受 · 已保存，请前往少林玄慈处交付";
            CloseQuest283(); _ui.SetAdventureNotice(notice, current.Phase == "completed");
            ObserveQuest283Flow("ui_success",p,reply);
            // Read-only refresh of server authority; no local EXP/faction award,
            // automatic level-up, movement, acceptance, finish or task293 open.
            Send(BusinessOp.StateRequest, new EmptyRequest()); RequestAdventureWorld(); _quest283RefreshWanted = true;
            return true;
        }
        if (p.Opcode == Quest283Op.Open && current.Menu is { } shown && _quest283View == "npc")
        {
            _quest283NpcIntent = ""; _quest283IntentDeadline = 0;
            _quest283PresentedMenu = new(shown.Token, current.CharacterId, current.Generation, current.PlayerRevision,
                shown.NpcKey, shown.NpcName, shown.SourceSpawnId, shown.SourceEntryId, shown.ExpiresUnixMs, [current.Task]);
            _ui.ShowStarterStoryMenu(_quest283PresentedMenu, _cachedBusinessState!.Name);
        }
        else if (_quest283View == "journal") _ui.ShowQuest283Journal(current, _adventureWorld!.Npcs, _cachedBusinessState!.Name);
        else if (_quest283NpcIntent.Length > 0)
        {
            if (!Quest283RevisionsReady(current)) { Send(BusinessOp.StateRequest, new EmptyRequest()); RequestAdventureWorld(); }
            ContinueQuest283Open();
        }
        ReplayQuest283DeferredStory();
        return true;
    }
    private static bool Quest283Monotonic(Quest283State prior, Quest283State next) =>
        prior.CharacterId == next.CharacterId && prior.Generation == next.Generation && prior.MovementSession == next.MovementSession &&
        prior.MapEpoch == next.MapEpoch && prior.GsMap == next.GsMap && prior.ClientMap == next.ClientMap &&
        next.ActorRevision >= prior.ActorRevision && next.PlayerRevision >= prior.PlayerRevision && next.PositionRevision >= prior.PositionRevision &&
        (next.PlayerRevision != prior.PlayerRevision || next.Experience == prior.Experience && next.Sect == prior.Sect && next.Phase == prior.Phase) &&
        (prior.AcceptanceReceiptSha256.Length == 0 ? next.AcceptanceReceiptSha256.Length == 0 || next.ActorRevision > prior.ActorRevision && next.PlayerRevision > prior.PlayerRevision :
            prior.AcceptanceReceiptSha256 == next.AcceptanceReceiptSha256 && prior.AcceptanceOperationId == next.AcceptanceOperationId) &&
        (prior.CompletionReceiptSha256.Length == 0 ? next.CompletionReceiptSha256.Length == 0 || next.ActorRevision > prior.ActorRevision && next.PlayerRevision > prior.PlayerRevision :
            prior.CompletionReceiptSha256 == next.CompletionReceiptSha256 && prior.CompletionOperationId == next.CompletionOperationId && prior.CompletionExperience == next.CompletionExperience);
    private AdventureWorldState Quest283WorldObserved(AdventureWorldState world)
    {
        if (world.GsMap != 204) return world;
        bool enabled = Quest283Owner && _quest283State is { Enabled: true } state && world.Movement is { } movement &&
            Quest283Envelope.Matches(state, movement, _travelState!.MapEpoch);
        if (enabled) return world; // Still requires the exact server-provided flag.
        return world with { Npcs = world.Npcs.Select(n => n.Key == Quest283Contract.XuanCi ? n with { InteractionImplemented = false } : n).ToArray() };
    }
    private void ObserveQuest283(Quest283State state)
    {
        _quest283State = state; _ui.ObserveQuest283(state);
        // A disabled capability can revoke an existing affordance immediately.
        // Enabling waits for a fresh World carrying the real server flag; it is
        // never fabricated by the client from this state alone.
        if (!state.Enabled && _adventureWorld is { GsMap: 204 } world)
        { _adventureWorld = Quest283WorldObserved(world); if (!WantedEnvelopeProbeOnly) _adventure.ApplyWorld(_adventureWorld); }
    }
    private void Quest283MovementObserved()
    {
        if (RetireExpiredQuest283()) return;
        if (ReconcileQuest283Commit()) return;
        ReconcileQuest283Changed();
        if (_quest283View.Length == 0 && _pendingQuest283 is null) return;
        if (!Quest283SessionOwner || _quest283View == "npc" && !Quest283Owner || _adventureMovement is not { Saved: true, Moving: false } ||
            _pendingQuest283 is { } p && !Quest283PendingCurrent(p) ||
            _quest283State?.Menu is { } menu && !Quest283Envelope.NpcContact(_adventureWorld, _adventureMovement, menu.NpcKey)) CloseQuest283();
    }
    private void ProcessQuest283()
    {
        if (RetireExpiredQuest283()) return;
        Quest283MovementObserved();
        if (_quest283State?.Menu is { } menu && menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
        { CloseQuest283(); _ui.SetAdventureNotice("任务窗口已过期，请重新交谈"); return; }
        if (_quest283DeferredStory is not null && _quest283ReconcileRequest.Length == 0 && _pendingStarterStory is { } story &&
            RequestQuest283State(true)) _quest283ReconcileRequest = story.Id;
        if (_quest283NpcIntent.Length > 0) ContinueQuest283Open();
        else if ((!_quest283ProbeAttempted || _quest283RefreshWanted) && _quest283View.Length == 0)
        {
            if (_starterStoryView.Length == 0) RequestQuest283State();
            else RequestQuest283StarterRefresh();
        }
    }
    private bool Quest283ActionMatches(ActionResult result)
    {
        if (RetireExpiredQuest283()) return false;
        if (result.Success || _pendingQuest283 is not { } p || p.Request.RequestId != result.RequestId ||
            p.Opcode != result.RequestOpcode || !Quest283PendingCurrent(p)) return false;
        // HandleAction removes the generic RPC before calling ActionFailure, so
        // protect both owners at this earlier identity gate. Never mask safety.
        if (_quest283CommitFlight is { Reply: not null } held && ReferenceEquals(held.Pending, p) &&
            !Quest283Envelope.FatalCode(result.Error) && !Quest283Envelope.OwnerLostCode(result.Error))
        { ObserveQuest283Flow("rejected_held_commit_action_conflict",p,null); return false; }
        return true;
    }
    private bool Quest283ActionFailure(ActionResult result)
    {
        if (!Quest283Envelope.IsRequest(result.RequestOpcode)) return false;
        if (!Quest283ActionMatches(result)) return true;
        bool visible = _quest283View.Length > 0;
        CloseQuest283(); _quest283RefreshWanted = false;
        if (result.Error is "quest283_cold_reload_required" or "business_cold_reload_required" or "cold_reload_required")
        { CancelFactionTravelRecovery(true); ConnectionLost("任务保存状态需要重新载入，请重新登录后核对"); return true; }
        _quest283Unavailable = result.Error is "operation_unavailable_in_business_profile" or "map_operation_unavailable" or "quest283_disabled";
        if (visible) _ui.SetAdventureNotice(_quest283Unavailable ? "当前服务器尚未提供任务283接口" : "任务操作未完成：" + result.Error, true);
        return true;
    }
    private void TalkQuest283Journal(Quest283State displayed)
    {
        if (_quest283View != "journal" || !displayed.Enabled || !ReferenceEquals(displayed, _quest283State) || !CanSendQuest283() ||
            !Quest283RevisionsReady(displayed)) return;
        var npc = TaskJournalModel.Contact(displayed.Task, _adventureWorld!.Npcs);
        // This explicit talk action never falls back to movement if its contact became stale.
        if (npc is null || !npc.CanContact || !Quest283Envelope.NpcContact(_adventureWorld, _adventureMovement, npc.Key)) return;
        OpenQuest283Npc(npc.Key); // Existing read/open menu; no accept or finish commitment.
    }
    private void NavigateQuest283Journal(Quest283State displayed)
    {
        if (_quest283View != "journal" || !ReferenceEquals(displayed, _quest283State) || !CanSendQuest283() ||
            !Quest283RevisionsReady(displayed) || !CanSendAdventureMovement(AdventureMovementOp.Move)) return;
        var npc = TaskJournalModel.Contact(displayed.Task, _adventureWorld!.Npcs); if (npc is null) return;
        CloseQuest283(); MoveAdventure(npc.Position); _ui.SetAdventureNotice("前往" + npc.Name + "；到达后按 E 交谈");
    }
    private bool Quest283StoryCurrent(StarterStoryState story)
    {
        if (story.Quest283 is null)
            return _quest283State is not { Phase: "accepted" or "completed" } known || known.CharacterId != story.CharacterId ||
                known.Generation != story.Generation || known.PlayerRevision > story.Revision;
        return _quest283State is { Saved: true } quest && Quest283SnapshotCurrent(quest) && Quest283StoryRules.Matches(story.Quest283, quest);
    }
    private void ReconcileQuest283Story(Packet packet, StarterStoryState story)
    {
        if (RetireExpiredQuest283(includeStory: true)) return;
        if (story.Quest283 is null || _quest283Unavailable || _pendingStarterStory is not { } pending || _quest283ReconcileRequest == pending.Id) return;
        _quest283DeferredStory = packet;
        if (RequestQuest283State(true)) _quest283ReconcileRequest = pending.Id;
    }
    private void ReplayQuest283DeferredStory()
    {
        if (_quest283DeferredStory is not { } packet || RetireExpiredQuest283(includeStory: true)) return;
        _quest283DeferredStory = null; HandleStarterStoryPacket(packet);
    }
}
