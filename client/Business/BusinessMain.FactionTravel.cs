using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Authentication tickets and bounded reconnect intent live ONLY in memory.
    // They are never logged, serialized, persisted or populated with passwords.
    private string _travelResumeTicket = "", _travelAccount = "", _travelNpcIntent = "";
    private FactionTravelState? _travelState;
    private TravelPending? _pendingTravel;
    private TravelIntent? _travelIntent;
    private bool _travelReconnectRunning, _travelPreflight, _travelGameplayStarted;
    private long _travelEpoch;
    private ulong _travelNextState, _travelRecoveryDeadline;
    private sealed record TravelPending(ushort Opcode, Versioned Request, long Connection, long Authentication,
        long Epoch, uint Character, int Generation, string MovementSession, ulong Sent);
    private sealed record TravelIntent(string Account, uint Character, int Generation, string OperationId,
        string Action, bool ReconnectAttempted = false, string CommittedReceipt = "");
    private bool TravelGeometrySuppressed => _pendingTravel?.Opcode == FactionTravelOp.Commit || _travelReconnectRunning;
    private bool AdventureGameplayReady => !OrdinaryEarlyGasActionBlocked && !OrdinaryLethalActionBlocked && AdventureWorldScopeReady;
    private bool AdventureWorldScopeReady => !TravelGeometrySuppressed && !PathConnectionFaulted &&
        _travelState is { Saved: true, Phase: "ready" or "disabled" } state && _adventureMovement is { } movement &&
        FactionTravelEnvelope.Matches(state, movement) && (!state.Enabled || _adventure.ReadyFor(movement, _authenticationGeneration, state.MapEpoch));
    private bool QuanzhouGameplayReady => AdventureGameplayReady && _adventureMovement?.GsMap == 100;
    private bool FactionTravelAllowsOpcode(ushort opcode)
    {
        if (opcode is Op.CharacterLeave or Op.Logout or AdventureMovementOp.StateRequest or AdventureOp.WorldRequest or BusinessOp.StateRequest or BusinessOp.EventsRequest) return !TravelGeometrySuppressed || opcode is Op.CharacterLeave or Op.Logout;
        if(opcode==AdventureMovementOp.Stop)return AdventureWorldScopeReady;
        if(opcode is >= OrdinaryEarlyGasOp.Read and <= OrdinaryEarlyGasOp.Check)return EarlyGasReadReady;
        if(opcode is >= OrdinaryLethalTrainingOp.Read and <= OrdinaryLethalTrainingOp.Check)return LethalReadReady;
        if(opcode==OrdinaryMapChatOp.Send)return OrdinaryMapChatAllowed();
        if(opcode is >= OrdinaryRetaliationOp.Read and <= OrdinaryRetaliationOp.Check)return RetaliationOwner && !TravelGeometrySuppressed && !PathConnectionFaulted && _travelState is {Phase:"ready" or "disabled"} state && _adventureMovement is {} movement && FactionTravelEnvelope.Matches(state,movement) && (!state.Enabled || _adventure.ReadyFor(movement,_authenticationGeneration,state.MapEpoch));
        if (!AdventureGameplayReady) return false;
        if (opcode is AdventureMovementOp.Move or AdventureMovementOp.Stop) return true;
        return QuanzhouGameplayReady;
    }
    private bool TravelOwner => _authenticated && !_leaving && _selected != 0 && _inAdventure && !PathConnectionFaulted &&
        _cachedBusinessState?.CharacterId == _selected && _adventureMovement is { } movement && movement.CharacterGeneration == _cachedBusinessState.Generation;
    private bool TravelForeignBusy => NpcApproachMutationBusy || _pendingAdventureMovement is not null ||
        _pendingOrdinaryGrowth is not null || _pendingOrdinaryCrafting is not null || _pendingOrdinaryStorage is not null;
    private void InitializeFactionTravel()
    {
        _ui.FactionTravelChosen += CommitFactionTravel;
        _ui.FactionTravelQuestJournalRequested += OpenFactionTravelQuestJournal;
        _ui.FactionTravelClosed += CloseFactionTravel;
        _ui.FactionTravelRetryLoad += RetryFactionTravelLoad;
        _ui.FactionTravelRecoveryReturn += RecoverFactionTravelReturn;
        _ui.FactionTravelNavigation += CancelFactionTravelNavigation;
    }
    private void RetireFactionTravel()
    {
        _travelEpoch++; _travelState = null; _travelNpcIntent = ""; _travelPreflight = _travelGameplayStarted = false; _travelNextState = 0;
        if (_pendingTravel is { } pending) _pending.Remove(pending.Request.RequestId);
        _pendingTravel = null; _ui?.CloseFactionTravelLocally();
    }
    private void CancelFactionTravelRecovery(bool clearTicket = false)
    {
        _travelIntent = null; _travelReconnectRunning = false; _travelRecoveryDeadline = 0;
        if (clearTicket) _travelResumeTicket = _travelAccount = "";
        RetireFactionTravel();
    }
    private void CloseFactionTravel()
    {
        if (_pendingTravel?.Opcode == FactionTravelOp.Commit) return;
        if (_ui.FactionTravelOpen && _travelState is { Phase: "loading" } && _adventure.Phase == "failed")
        { LeaveCharacter(); return; }
        _travelNpcIntent = ""; _travelEpoch++; _travelPreflight = false;
        if (_pendingTravel is { } pending)
        { _pending.Remove(pending.Request.RequestId); _pendingTravel = null; }
        if (_travelState is { } state) _travelState = state with { Menu = null };
        _ui.CloseFactionTravelLocally();
    }
    private void CancelFactionTravelNavigation()
    {
        // A newer user navigation retires an unseen NPC read/preflight too.
        // Loading Ready and receipt reconciliation have no NPC intent and remain
        // owned by the map lifecycle rather than incidental panel transitions.
        if (_travelNpcIntent.Length > 0 || _travelPreflight || _pendingTravel?.Opcode == FactionTravelOp.Open ||
            _ui.FactionTravelOpen && _travelState is { Phase: "ready", Menu: not null })
            CloseFactionTravel();
    }
    private bool TravelStateCurrent(FactionTravelState state) => TravelOwner && _adventureMovement is { } movement &&
        FactionTravelEnvelope.Matches(state, movement) && state.CharacterId == _selected && state.Generation == _cachedBusinessState!.Generation;
    private void RequestFactionTravelState()
    {
        if (!TravelOwner || _pendingTravel is not null || TravelGeometrySuppressed) return;
        SendFactionTravel(FactionTravelOp.StateRequest, new FactionTravelStateRequest { OperationId = _travelIntent?.OperationId ?? "" });
    }
    private void SendFactionTravel(ushort opcode, Versioned request)
    {
        if (!LegacyGameplayEnabled) return;
        if (!TravelOwner || _pendingTravel is not null || _pending.Count >= 32 || !_connection.Connected) return;
        request = request with { RequestId = Guid.NewGuid().ToString("N") };
        _pendingTravel = new(opcode, request, _connectionGeneration, _authenticationGeneration, _travelEpoch,
            _selected, _cachedBusinessState!.Generation, _adventureMovement!.Session, Time.GetTicksMsec());
        _pending.Add(request.RequestId, new(opcode, _connectionGeneration, _authenticationGeneration, _selected));
        _ = _connection.SendAsync(opcode, request);
        if (opcode == FactionTravelOp.Open && request is FactionTravelOpenRequest open) FaceDispatchedNpc(open.NpcKey);
    }
    private bool TravelPendingCurrent(TravelPending p) => TravelOwner && p.Connection == _connectionGeneration &&
        p.Authentication == _authenticationGeneration && p.Epoch == _travelEpoch && p.Character == _selected &&
        p.Generation == _cachedBusinessState!.Generation && p.MovementSession == _adventureMovement!.Session;
    private void OpenFactionTravelNpc(string key)
    {
        if (!AdventureGameplayReady || _travelPreflight || !FactionTravelAssets.IsTravelNpc(key) || TravelForeignBusy || _pendingTravel is not null ||
            _adventureMovement is not { Moving: false, Saved: true } ||
            _adventureWorld?.Npcs.Any(n => n.Key == key && n.CanContact && n.InteractionImplemented) != true) return;
        CancelNpcApproach(); CloseStarterStory(); CloseActiveSkills(); CloseCombatSkills(); CloseFactionTravel();
        _travelNpcIntent = key; RequestFactionTravelState();
    }
    private async void ContinueFactionTravelOpen(FactionTravelState state)
    {
        string key = _travelNpcIntent;
        if (!TravelStateCurrent(state) || !state.Enabled || state.Phase != "ready" || key.Length == 0 || _travelPreflight || TravelForeignBusy) return;
        long epoch = _travelEpoch, connection = _connectionGeneration, authentication = _authenticationGeneration;
        var movement = _adventureMovement!; _travelPreflight = true;
        try
        {
            // Do not offer departure until its finite destination dependencies exist.
            // Actual native scene construction still occurs after committed cold select.
            if (key == FactionTravelContract.Guide)
            {
                _ui.SetAdventureNotice("正在检查少林场景资源…");
                string project = ProjectSettings.GlobalizePath("res://");
                await Task.Run(() => { FactionTravelAssets.VerifyMap(project, AdventureMapProfiles.Shaolin, CancellationToken.None); FactionTravelAssets.VerifyNpcs(project, 204, CancellationToken.None); });
            }
            if (epoch != _travelEpoch || connection != _connectionGeneration || authentication != _authenticationGeneration ||
                !TravelStateCurrent(state) || _travelNpcIntent != key || _adventureMovement is not { Moving: false, Saved: true } current ||
                current.PositionRevision != movement.PositionRevision || TravelForeignBusy ||
                _adventureWorld?.Npcs.Any(n => n.Key == key && n.CanContact && n.InteractionImplemented) != true) return;
            SendFactionTravel(FactionTravelOp.Open, new FactionTravelOpenRequest { NpcKey = key, Generation = state.Generation,
                ExpectedPlayerRevision = state.PlayerRevision, MovementSession = state.MovementSession });
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException)
        { if (epoch == _travelEpoch) { _travelNpcIntent = ""; _ui.SetAdventureNotice("少林资源未完整安装，暂不能出发。请修复资源后重试", true); } }
        finally { if (epoch == _travelEpoch) _travelPreflight = false; }
    }
    private void CommitFactionTravel(FactionTravelMenu menu)
    {
        if (!AdventureGameplayReady || !TravelOwner || TravelForeignBusy || _pendingTravel is not null ||
            _travelState is not { Enabled: true, Saved: true, Phase: "ready" } state || !ReferenceEquals(menu, state.Menu) ||
            menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() || _adventureMovement is not { Moving: false, Saved: true } ||
            _adventureWorld?.Npcs.Any(n => n.Key == menu.NpcKey && n.CanContact && n.InteractionImplemented) != true) return;
        BeginFactionTravelCommit(state, menu.Action, menu.Token);
    }
    private void BeginFactionTravelCommit(FactionTravelState state, string action, string token)
    {
        if (!TravelStateCurrent(state) || _pendingTravel is not null || PathConnectionFaulted) return;
        var intent = new TravelIntent(_travelAccount, _selected, state.Generation, Guid.NewGuid().ToString("N"), action);
        _travelIntent = intent; _travelNpcIntent = "";
        CancelNpcApproach(); RetirePathMovement();
        if (PathConnectionFaulted) { _travelIntent = null; _ui.SetAdventureNotice("当前连接需要恢复，请重新登录后再传送"); return; }
        CloseStarterStory(); CloseActiveSkills(); CloseCombatSkills();
        _ui.CloseFactionTravelLocally(); _adventureClick.Cancel();
        SendFactionTravel(FactionTravelOp.Commit, new FactionTravelCommitRequest { OperationId = intent.OperationId, Action = action,
            Generation = state.Generation, ExpectedActorRevision = state.ActorRevision, ExpectedPlayerRevision = state.PlayerRevision,
            MovementSession = state.MovementSession, MenuToken = token });
        _ui.SetAdventureNotice(action == FactionTravelContract.Depart ? "正在确认前往少林…" : "正在确认返回本次出发地（NEW临时规则）…");
    }
    private void RecoverFactionTravelReturn()
    {
        if (TravelOwner && !TravelForeignBusy && _pendingTravel is null && _travelState is { RecoveryReturnAllowed: true, Phase: "loading" } state &&
            TravelStateCurrent(state) && !_adventure.IsReady)
            BeginFactionTravelCommit(state, FactionTravelContract.Return, state.MapLoadToken);
    }
    private void RetryFactionTravelLoad()
    {
        if (!TravelOwner || _pendingTravel is not null || _travelState is not { Phase: "loading" } state || !TravelStateCurrent(state)) return;
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;
        long travelEpoch=_travelEpoch,adventureEpoch=_adventureEpoch;
        uint character=_selected;var actor=_cachedBusinessState;var movement=_adventureMovement;
        string? worldRead=_pendingAdventureWorld;
        bool CurrentReload()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&
            authentication==_authenticationGeneration&&travelEpoch==_travelEpoch&&adventureEpoch==_adventureEpoch&&
            character==_selected&&ReferenceEquals(actor,_cachedBusinessState)&&ReferenceEquals(movement,_adventureMovement)&&
            ReferenceEquals(state,_travelState)&&TravelStateCurrent(state)&&_pendingTravel is null&&
            _pendingAdventureWorld==worldRead;
        _ui.CloseFactionTravelLocally();
        if(!CurrentReload())return;
        _adventure.Clear(false);
        if(!CurrentReload())return;
        if (!WantedEnvelopeProbeOnly) _adventure.Apply(actor!, movement!, authentication, state.MapEpoch);
        if(!CurrentReload())return;
        // Explicit reload needs a fresh World for the rebuilt actors. Retire only
        // this read, never a movement/transfer command or any Saved authority.
        if(!RetireWorldReadForExplicitMapReload(worldRead))return;
        RequestAdventureWorld();
    }
    private void MaybeReadyFactionTravel()
    {
        if (!TravelOwner || _pendingTravel is not null || _travelState is not { Enabled: true, Phase: "loading" } state ||
            !TravelStateCurrent(state) || !_adventure.ReadyFor(_adventureMovement!, _authenticationGeneration, state.MapEpoch)) return;
        SendFactionTravel(FactionTravelOp.Ready, new FactionTravelReadyRequest { Generation = state.Generation,
            MapLoadToken = state.MapLoadToken, MapEpoch = state.MapEpoch, MovementSession = state.MovementSession,
            GsMap = state.GsMap, ClientMap = state.ClientMap, ProfileId = state.ProfileId, ProfileRevision = state.ProfileRevision,
            ProfileSemanticSha256 = state.ProfileSemanticSha256, NavigationSha256 = state.NavigationSha256 });
    }
    private bool HandleFactionTravel(Packet packet)
    {
        if (packet.Opcode == FactionTravelOp.Changed)
        {
            if (TravelGeometrySuppressed || !FactionTravelEnvelope.TryChanged(packet, out var state) || !TravelStateCurrent(state) ||
                _travelState is { } old && (old.MapEpoch != state.MapEpoch || state.ActorRevision < old.ActorRevision || state.PlayerRevision < old.PlayerRevision)) return true;
            // Unsolicited publication never creates menu ownership.
            ObserveFactionTravel(state with { Menu = null }); return true;
        }
        if (packet.Opcode != FactionTravelOp.Reply) return false;
        if (!FactionTravelEnvelope.TryReply(packet, out var reply) || _pendingTravel is not { } pending ||
            !TravelPendingCurrent(pending) || pending.Request.RequestId != reply.RequestId || pending.Opcode != reply.RequestOpcode ||
            !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return true;
        if (reply.State is { } s && (s.CharacterId != _selected || s.Generation != pending.Generation)) return true;
        if (pending.Opcode == FactionTravelOp.Commit && reply.Accepted)
        {
            if (_travelIntent is not { } intent || reply.State is not { Phase: "reconnect", Saved: true } committed ||
                committed.LastOperationId != intent.OperationId || !FactionTravelEnvelope.Hex(committed.LastReceiptSha256, 64) ||
                committed.GsMap != (intent.Action == FactionTravelContract.Depart ? 204 : 100)) return true;
            _pending.Remove(reply.RequestId); _pendingTravel = null;
            _travelIntent = intent with { CommittedReceipt = committed.LastReceiptSha256 };
            BeginFactionTravelReconnect(); return true;
        }
        if (reply.State is { } described && !TravelStateCurrent(described)) return true;
        if (pending.Opcode == FactionTravelOp.Ready && reply.Accepted && (reply.State is not { Phase: "ready" } ready ||
            pending.Request is not FactionTravelReadyRequest request || ready.MapEpoch != request.MapEpoch || ready.MovementSession != request.MovementSession ||
            !_adventure.ReadyFor(_adventureMovement!, _authenticationGeneration, ready.MapEpoch))) return true;
        _pending.Remove(reply.RequestId); _pendingTravel = null;
        if (pending.Opcode == FactionTravelOp.Commit) _travelIntent = null;
        if (reply.State is { } current) ObserveFactionTravel(current);
        if (!reply.Accepted)
        {
            _travelNpcIntent = "";
            if (IsFactionTravelColdFailure(reply.Code) || IsFactionTravelOwnerLost(reply.Code))
            { CancelFactionTravelRecovery(true); ConnectionLost("服务器状态需重新登录确认，传送结果以重新载入的存档为准"); return true; }
            _ui.SetAdventureNotice("传送尚未完成：" + reply.Code, true); return true;
        }
        if (pending.Opcode == FactionTravelOp.StateRequest && _travelIntent is { ReconnectAttempted: true } recovery && reply.State is { } recovered)
        {
            if (recovered.QueriedOperationId != recovery.OperationId || recovered.QueriedOperationCommitted && recovered.QueriedOperationAction != recovery.Action || recovery.CommittedReceipt.Length > 0 &&
                (!recovered.QueriedOperationCommitted || recovered.QueriedReceiptSha256 != recovery.CommittedReceipt))
            { ConnectionLost("传送回执核对失败，请重新登录确认角色状态"); return true; }
            _travelIntent = null;
            if (!recovered.QueriedOperationCommitted) _ui.SetAdventureNotice("本次传送未提交，已载入服务器实际保存的地图", true);
        }
        if (pending.Opcode == FactionTravelOp.StateRequest && _travelNpcIntent.Length > 0 && reply.State is { } available) ContinueFactionTravelOpen(available);
        if (pending.Opcode == FactionTravelOp.Open && reply.State?.Menu is { } menu && menu.NpcKey == _travelNpcIntent)
        { _travelNpcIntent = ""; ShowFactionTravelMenuWithQuest(menu); }
        MaybeReadyFactionTravel(); return true;
    }
    private void ObserveFactionTravel(FactionTravelState state)
    {
        bool changedLoad = _travelState is null || _travelState.MapEpoch != state.MapEpoch;
        if (!ReferenceEquals(_travelState, state)) _travelNextState = Time.GetTicksMsec() + 500;
        _travelState = state;
        if (changedLoad && !WantedEnvelopeProbeOnly && _adventureMovement is { } movement && _cachedBusinessState is { } actor)
            _adventure.Apply(actor, movement, _authenticationGeneration, state.MapEpoch);
        if (state.Phase == "loading" && _adventure.Phase == "failed") ShowFactionTravelLoadFailure(state);
        if (AdventureGameplayReady && !_travelGameplayStarted)
        {
            _travelGameplayStarted = true;
            if (state.GsMap == 100) { RequestStarterStoryState(); RequestOrdinaryGrowthState(); RequestOrdinaryCombatState(); RequestEvents(); }
            else if(state.GsMap==105) _ui.SetAdventureNotice("泉州府西测试场 · 怪物、伤害与资源均由服务器确认；可随时请求返回泉州");
            else _ui.SetAdventureNotice("少林 · 可自由行走；净圆提供返回本次出发地（NEW临时规则）。任务283状态请查看任务日志，开放与接交条件以服务器确认结果为准。");
        }
    }
    private void ProcessFactionTravel()
    {
        if (!LegacyGameplayEnabled) return;
        if (_travelIntent is { ReconnectAttempted: true } && _travelRecoveryDeadline > 0 && Time.GetTicksMsec() >= _travelRecoveryDeadline)
        { CancelFactionTravelRecovery(true); ConnectionLost("传送状态确认超时，请正常登录后核对角色存档"); return; }
        if (!TravelOwner) return;
        if (_pendingTravel is { } pending && Time.GetTicksMsec() - pending.Sent >= 5000)
        {
            if (pending.Opcode == FactionTravelOp.Commit) { BeginFactionTravelReconnect(); return; }
            if (!TravelPendingCurrent(pending)) return;
            _pendingTravel = pending with { Sent = Time.GetTicksMsec() };
            _ = _connection.SendAsync(pending.Opcode, pending.Request); // Same bounded read/Ready identity.
        }
        if ((_travelState is null || !_travelState.Saved) && _pendingTravel is null && Time.GetTicksMsec() >= _travelNextState) RequestFactionTravelState();
        MaybeReadyFactionTravel();
        if (_travelState is { } state) ObserveFactionTravel(state);
        if (_travelState?.Menu is { } menu && (menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() || _adventureMovement?.Moving != false ||
            _adventureWorld?.Npcs.Any(n => n.Key == menu.NpcKey && n.CanContact) != true)) CloseFactionTravel();
        else if (_ui.FactionTravelOpen && _travelState is { Enabled: true, Saved: true, Phase: "ready", Menu: { } shown })
            ShowFactionTravelMenuWithQuest(shown);
    }
    private void BeginFactionTravelReconnect()
    {
        if (!LegacyGameplayEnabled) return;
        if (_travelIntent is not { ReconnectAttempted: false } intent || _travelReconnectRunning) return;
        if (_travelResumeTicket.Length == 0) { CancelFactionTravelRecovery(); ConnectionLost("传送结果需重新确认，请登录后选择同一角色"); return; }
        _travelIntent = intent with { ReconnectAttempted = true }; _travelReconnectRunning = true;
        _travelRecoveryDeadline = Time.GetTicksMsec() + 30000;
        RetireConnection(); _authPending = true;
        _ui.ResetBusinessUi(); _ui.ShowBusinessLogin("正在重新连接并确认传送结果…可取消后正常登录");
        ResumeFactionTravel(_connection, _connectionGeneration, _authenticationGeneration, _travelResumeTicket);
    }
    private async void ResumeFactionTravel(GameConnection connection, long generation, long authentication, string ticket)
    {
        if (!LegacyGameplayEnabled) return;
        bool connected = await connection.ConnectAsync("127.0.0.1", _port);
        if (!ReferenceEquals(connection, _connection) || generation != _connectionGeneration || authentication != _authenticationGeneration || _travelIntent is null) return;
        if (!connected) { CancelFactionTravelRecovery(); ConnectionLost("连接失败，请正常登录后核对传送结果"); return; }
        Send(Op.AuthResume, new ResumeRequest { Token = ticket });
    }
    private bool TryFactionTravelConnectionLost()
    {
        if (_travelIntent is not { ReconnectAttempted: false } || _logoutPending || PathConnectionFaulted) return false;
        BeginFactionTravelReconnect(); return _travelReconnectRunning;
    }
    private bool FinishFactionTravelAuthentication(AuthResult auth)
    {
        if (auth.Token is null || auth.Token.Length > 1024 || auth.Username is null || auth.Characters is null)
        { CancelFactionTravelRecovery(true); ConnectionLost("登录响应无效，请重新登录"); return true; }
        _travelResumeTicket = auth.Token; _travelAccount = auth.Username;
        if (!_travelReconnectRunning) return false;
        if (_travelIntent is not { } intent || !StringComparer.Ordinal.Equals(intent.Account, auth.Username) || auth.Characters.All(c => c.Id != intent.Character))
        { CancelFactionTravelRecovery(true); ConnectionLost("恢复身份不匹配，请正常登录"); return true; }
        _travelReconnectRunning = false; _adventureAccount = auth.Username;
        Send(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = intent.Character }); return true;
    }
    private static bool IsFactionTravelColdFailure(string code) => code is "cold_reload_required" or "business_cold_reload_required";
    private static bool IsFactionTravelOwnerLost(string code) => code is "not_selected" or "session_expired_or_revoked" or "authentication_required";
    private void ShowFactionTravelLoadFailure(FactionTravelState state)
    {
        string binding=$"{_connectionGeneration}:{_authenticationGeneration}:{state.CharacterId}:{state.Generation}:{state.MovementSession}:{state.MapEpoch}:{_adventure.LoadEpoch}";
        if(state.GsMap==105&&CombatTestMapScopeCurrent)_ui.ShowCombatTestMapFailure(binding);
        else _ui.ShowFactionTravelLoadFailure(state.RecoveryReturnAllowed,binding);
    }
    private bool HandleFactionTravelConnectionFailure(Packet packet)
    {
        // Recovery-only Host replies are connection-level ActionResults, including
        // AuthResume. They must be consumed before geometry suppression, but only
        // for a request owned by this physical connection and authentication epoch.
        if (PathConnectionFaulted || packet.Opcode != Op.Result || !TryDecodeWantedLifecycleAction(packet, out var result) || result.Success ||
            !IsFactionTravelColdFailure(result.Error) || !Match(result.RequestId, result.RequestOpcode, out _) ||
            !(_authPending && result.RequestOpcode is Op.AuthLogin or Op.AuthRegister or Op.AuthResume ||
                FactionTravelEnvelope.IsRequest(result.RequestOpcode) || _travelIntent is { ReconnectAttempted: true })) return false;
        CancelFactionTravelRecovery(true);
        ConnectionLost("服务器需恢复后重新登录，传送结果以重新载入的存档为准"); return true;
    }
    private bool FactionTravelActionFailure(ActionResult result)
    {
        if (!FactionTravelEnvelope.IsRequest(result.RequestOpcode) || _pendingTravel is not { } pending ||
            pending.Request.RequestId != result.RequestId || pending.Opcode != result.RequestOpcode || !TravelPendingCurrent(pending)) return false;
        _pendingTravel = null; if (pending.Opcode == FactionTravelOp.Commit) _travelIntent = null;
        if (IsFactionTravelColdFailure(result.Error) || IsFactionTravelOwnerLost(result.Error))
        { CancelFactionTravelRecovery(true); ConnectionLost("服务器状态需重新登录确认，传送结果以重新载入的存档为准"); return true; }
        _travelNpcIntent = ""; _ui.SetAdventureNotice("传送状态未确认：" + result.Error, true); return true;
    }
}
