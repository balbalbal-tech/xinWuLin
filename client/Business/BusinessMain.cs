using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Explicit alternate scene: existing Main.tscn and legacy game mode unchanged.
public partial class BusinessMain : Node
{
    private GameConnection _connection = null!;
    private GameUi _ui = null!;
    private StationView _station = null!;
    private readonly SourceClickGesture _stationClick = new();
    private int _port = 9001;
    private long _connectionGeneration, _authenticationGeneration, _eventCursor;
    private uint _selected;
    private bool _authPending, _authenticated, _logoutPending, _leaving;
    private string? _pendingDialogue, _pendingSelection, _pendingEvents;
    private readonly Dictionary<string, Pending> _pending = [];
    private sealed record Pending(ushort Opcode, long Connection, long Authentication, uint Character);
    private readonly BusinessNpcIdentity _npc = new("gs-script:100:1607:2970:li-feng-shou", 1);

    private bool _configuredWorldEntry;
    public override void _Ready()
    {
        if (NewConfiguredWorldClientOptions.Requested(OS.GetCmdlineUserArgs()))
        {
            _configuredWorldEntry=true; SetProcess(false); SetPhysicsProcess(false); SetProcessInput(false); SetProcessUnhandledInput(false);
            AddChild(new NewConfiguredWorldMain()); return;
        }
        if (!ConfigureWorldProfile(OS.GetCmdlineUserArgs())) return;
        if (MobileBootstrapEnabled) { InitializeMobileBootstrap(); return; }
        _connection = new();
        _station = new(); AddChild(_station); _station.Changed += PresentationChanged;
        _ui = new() { BusinessUiEnabled = true, AdventureUiEnabled = !WantedEnvelopeProbeOnly || AdventureProbeEnabled, WantedEnvelopeProbeOnly = WantedEnvelopeProbeOnly }; AddChild(_ui);
        _ui.Authenticate += Authenticate; _ui.Logout += Logout; _ui.Request += OnRequest;
        _ui.BusinessAuthenticationCancelled += CancelPendingAuthentication;
        _ui.BusinessOpenRequested += () => Send(BusinessOp.NpcOpen, new BusinessOpenRequest { Npc = _npc });
        _ui.BusinessChoiceRequested += (dialogue, choice) => Send(BusinessOp.NpcChoose,
            new BusinessChooseRequest { Npc = _npc, Session = dialogue.Session, Revision = dialogue.Revision, Option = choice.Token });
        _ui.BusinessCloseRequested += CloseDialogue;
        _ui.BusinessLeaveRequested += LeaveCharacter;
        InitializeAdventure(); InitializeFactionTravel(); InitializeQuest283();
        InitializeCombatTest(); InitializeStarterStory(); InitializeOrdinaryCombat(); InitializeCombatSkills(); InitializeActiveSkills(); InitializeOrdinaryGrowth(); InitializeOrdinaryCrafting(); InitializeOrdinaryStorage(); InitializeOrdinarySparring(); InitializeOrdinaryBandageUse(); InitializeOrdinaryBandagePocketDiscard(); InitializeOrdinaryMapChat(); InitializeOrdinaryRetaliation(); InitializeOrdinaryLethalTraining(); InitializeOrdinaryEarlyGas(); InitializeOrdinaryLoafDiscard();
        _ui.OrdinaryPracticeBeginRequested+=BeginOrdinaryPractice;
        _ui.OrdinaryPracticeV2BeginRequested+=BeginOrdinaryPracticeV2;
        _ui.OrdinaryPracticeGrantRequested+=ClaimOrdinaryPracticeGrant;
        _ui.PracticeRepeatRequested+=TogglePracticeRepeat;
        InitializeTraining();
        InitializeWanted();
        InitializeWantedTurnIn();
        InitializeWantedLifecycle();
        InitializeWantedCombat();
        InitializeWantedWarrant();
        InitializeWantedRecovery();
        InitializePlayerGrowth();
        _ui.ShowBusinessLogin("本机开发服务器 · 注册或登录后创建侠客，从泉州出发");
    }

    // Each connection has its own receive queues. A retired reader can never
    // enqueue a late frame into the current connection's queue.
    private void RetireConnection()
    {
        if (MobileBootstrapEnabled) { MobileRetireConnection(); return; }
        _connectionGeneration++; _authenticationGeneration++; _keepalive.Retire();
        RetireAdventure();
        RetireWanted();
        RetireTraining(clearBusinessState: true);
        _station?.Clear(false); _stationClick.Cancel();
        var retired = _connection; _connection = new(); retired.Dispose();
        _pending.Clear(); _authPending = _authenticated = _logoutPending = _leaving = false;
        _pendingDialogue = _pendingSelection = _pendingEvents = null; _selected = 0; _eventCursor = 0;
    }
    private void CancelPendingAuthentication()
    {
        if (MobileBootstrapEnabled) { if (_authPending) MobileConnectionLost("已取消登录"); return; }
        if (_authPending || _travelReconnectRunning || _travelIntent is { ReconnectAttempted: true })
        { CancelFactionTravelRecovery(true); RetireConnection(); }
    }
    private async void Authenticate(string user, string password, bool register)
    {
        if (_configuredWorldEntry || _worldProfileRejected) return;
        if (MobileBootstrapEnabled) { MobileAuthenticate(user, password, register); return; }
        if (_authPending || _logoutPending || _authenticated) return;
        CancelFactionTravelRecovery(true); RetireConnection(); _authPending = true;
        var connection = _connection; long generation = _connectionGeneration, authentication = _authenticationGeneration;
        _ui.ClearBusinessPassword();
        bool connected = await connection.ConnectAsync("127.0.0.1", _port);
        if (!ReferenceEquals(connection, _connection) || generation != _connectionGeneration || authentication != _authenticationGeneration) return;
        if (!connected) { ConnectionLost("无法连接本机业务服务器"); return; }
        Send(register ? Op.AuthRegister : Op.AuthLogin, new AuthRequest { Username = user, Password = password });
    }
    private void OnRequest(ushort opcode, object request)
    {
        if (MobileBootstrapEnabled) { MobileOnRequest(opcode, request); return; }
        if (!_authenticated || _leaving || request is not Versioned value) return;
        if (value is CharacterSelectRequest selectionRetry)
        {
            if (RetryExpiredAdventureRead(selectionRetry.CharacterId)) return;
            if (_pendingSelection is not null || _selected != 0) return;
            RetireAdventure();
        }
        Send(opcode, value);
    }
    private void Send(ushort opcode, Versioned request)
    {
        if (!LegacyGameplayEnabled) return; // Mobile control writes belong only to its facade.
        if (!_connection.Connected) { ConnectionLost(); return; }
        if (opcode is >= OrdinaryLoafDiscardOp.Read and <= OrdinaryLoafDiscardOp.Reply) return;
        if (LoafBlocksItemOpcode(opcode)) return;
        if (opcode is >= OrdinaryEarlyGasOp.Read and <= OrdinaryEarlyGasOp.Reply) return; // Dedicated exact typed pending.
        if (opcode is >= OrdinaryLethalTrainingOp.Read and <= OrdinaryLethalTrainingOp.Check) return; // Dedicated exact typed pending.
        if (opcode is >= OrdinaryRetaliationOp.Read and <= OrdinaryRetaliationOp.Check) return; // Dedicated exact typed pending.
        if (IsCombatTestRequest(opcode)) return; // Dedicated immutable request owner.
        if (_inAdventure && !FactionTravelAllowsOpcode(opcode)) return;
        if (opcode is BusinessOp.NpcOpen or BusinessOp.NpcChoose && (_inTraining || _inWanted || !_authenticated || _selected == 0 || _pendingDialogue is not null)) return;
        if (IsAdventureCreationOpcode(opcode) && !CanSendAdventureCreation(opcode)) return;
        if (IsAdventureMovementOpcode(opcode) && !CanSendAdventureMovement(opcode)) return;
        if (IsStarterStoryOpcode(opcode) && !CanSendStarterStory(opcode)) return;
        if (opcode is >= Quest283Op.StateRequest and <= Quest283Op.Changed) return; // Dedicated immutable request owner.
        // Ordinary growth owns an immutable request ID across lost-reply retries.
        if (opcode is >= OrdinaryBandageUseOp.Read and <= OrdinaryBandageUseOp.Reply) return;
        if (opcode is >= OrdinaryBandagePocketDiscardOp.Open and <= OrdinaryBandagePocketDiscardOp.Reply) return;
        if (opcode is >= OrdinarySparringOp.Read and <= OrdinarySparringOp.Reply) return;
        if (opcode is >= OrdinaryStorageOp.Open and <= OrdinaryBagEmptyMoveOp.Reply) return;
        if (opcode is >= OrdinaryCraftingOp.StateRequest and <= OrdinaryCraftingOp.Changed) return;
        if (opcode is >= OrdinaryGrowthOp.StateRequest and <= OrdinaryGrowthOp.Changed) return;
        if (IsOrdinaryCombatRequest(opcode) && !CanSendOrdinaryCombat(opcode)) return;
        if (opcode is OrdinaryCombatOp.State or OrdinaryCombatOp.Reply or OrdinaryCombatOp.Changed or OrdinaryDummyRenewalOp.Reply or OrdinaryGasRecoveryOp.Reply) return;
        if (IsNoviceHuntingOpcode(opcode) && !CanSendNoviceHunting(opcode)) return;
        if (IsStarterTrainingOpcode(opcode) && !CanSendStarterTraining(opcode)) return;
        if (opcode is StarterTrainingOp.Reply or StarterTrainingOp.Changed) return;
        if (IsCombatSkillRequest(opcode) && !CanSendCombatSkill(opcode)) return;
        if (IsActiveSkillRequest(opcode) && !CanSendActiveSkill(opcode)) return;
        if (opcode is ActiveSkillOp.State or ActiveSkillOp.Reply or ActiveSkillOp.Changed) return;
        if (opcode is CombatSkillOp.State or CombatSkillOp.Reply or CombatSkillOp.Changed) return;
        if (opcode is StarterStoryOp.Reply or StarterStoryOp.Changed) return;
        if (opcode == AdventureOp.WorldRequest && !CanSendAdventureWorld()) return;
        if (opcode is OrdinaryHeadgearFocusOp.CreateResult or OrdinaryHeadgearFocusOp.State or OrdinaryHeadgearFocusOp.Reply or OrdinaryQuest295Op.State or OrdinaryQuest295Op.Reply or OrdinaryQuest294Op.State or OrdinaryQuest294Op.Reply or OrdinaryQuest293Op.CreateResult or OrdinaryQuest293Op.State or OrdinaryQuest293Op.Reply or AdventureOp.CreationCatalog or AdventureOp.CreateResult or AdventureOp.World or AdventureMovementOp.Reply or AdventureMovementOp.Changed) return;
        if (IsTrainingOpcode(opcode) && (!_inTraining || !_authenticated || _selected == 0 || _pendingTraining is not null)) return;
        if (IsWantedOpcode(opcode) && !CanSendWanted(opcode)) return;
        if (IsWantedTurnInOpcode(opcode) && !CanSendWantedTurnIn(opcode)) return;
        if (opcode is WantedLifecycleOp.Reply or WantedLifecycleOp.Changed or WantedCombatOp.Reply or WantedCombatOp.Changed or WantedWarrantOp.Reply or WantedWarrantOp.Changed or WantedRecoveryOp.Reply or WantedRecoveryOp.Changed or PlayerGrowthOp.Reply or PlayerGrowthOp.Changed) return;
        if (IsWantedRecoveryOpcode(opcode) && !CanSendWantedRecovery(opcode)) return;
        if (IsPlayerGrowthOpcode(opcode) && !CanSendPlayerGrowth(opcode)) return;
        if (IsWantedCombatOpcode(opcode) && !CanSendWantedCombat(opcode)) return;
        if (IsWantedWarrantOpcode(opcode) && !CanSendWantedWarrant(opcode)) return;
        if (IsWantedLifecycleOpcode(opcode) && !CanSendWantedLifecycle(opcode)) return;
        if (_pending.Count >= 32) { _ui.SetStatus("正在等待服务器回复，请稍后再试", true); return; }
        string id = Guid.NewGuid().ToString("N"); request = request with { RequestId = id };
        var starterStoryFence=IsStarterStoryOpcode(opcode)&&opcode!=StarterStoryOp.Close
            ?CaptureStarterStorySend(opcode,request):null;
        var ordinaryCastFence=opcode==ActiveSkillOp.Cast&&_ordinaryActiveSkill&&request is ActiveSkillCastRequest castRequest
            ?CaptureOrdinaryCastSend(castRequest):null;
        var paid36Transport=opcode==Ordinary36UpgradeOp.Commit?_connection:null;
        long paid36Connection=_connectionGeneration,paid36Authentication=_authenticationGeneration,paid36Epoch=_ordinaryCombatEpoch;
        uint paid36Character=_selected;
        _pending.Add(id, new(opcode, _connectionGeneration, _authenticationGeneration,
            request is CharacterSelectRequest selection ? selection.CharacterId : _selected));
        if(ordinaryCastFence is not null)ordinaryCastFence.Owner=_pending[id];
        if(starterStoryFence is not null)starterStoryFence.Owner=_pending[id];
        if (opcode is BusinessOp.NpcOpen or BusinessOp.NpcChoose) { _pendingDialogue = id; _ui.SetBusinessBusy(true); }
        if (opcode == Op.CharacterSelect) { _pendingSelection = id; _ui.SetBusinessBusy(true); }
        if (opcode == BusinessOp.EventsRequest) _pendingEvents = id;
        TrackAdventureCreationRequest(id, opcode);
        TrackAdventureMovementRequest(id, opcode);
        TrackAdventureWorldRequest(id, opcode);
        TrackStarterStoryRequest(id, opcode, request,starterStoryFence);
        TrackStarterTrainingRequest(id, opcode, request); TrackNoviceHuntingRequest(id, opcode, request);
        TrackCombatSkillRequest(id, opcode); TrackActiveSkillRequest(id, opcode,ordinaryCastFence); TrackOrdinaryCombatRequest(id, opcode);
        TrackTrainingRequest(id, opcode);
        TrackWantedRequest(id, opcode);
        TrackWantedTurnInRequest(id, opcode);
        TrackWantedLifecycleRequest(id, opcode);
        TrackWantedCombatRequest(id, opcode);
        TrackWantedWarrantRequest(id, opcode);
        TrackWantedRecoveryRequest(id, opcode);
        TrackPlayerGrowthRequest(id, opcode);
        if(starterStoryFence is not null)
        {
            if(LoafBlocksItemOpcode(opcode)||!StarterStorySendCurrent(starterStoryFence))
            {RetireUnsentStarterStory(starterStoryFence);return;}
            _ = starterStoryFence.Transport.SendAsync(opcode,request);return;
        }
        if(ordinaryCastFence is not null)
        {
            if(!OrdinaryCastSendCurrent(ordinaryCastFence))
            {RetireUnsentOrdinaryCast(ordinaryCastFence);return;}
            _ = ordinaryCastFence.Transport.SendAsync(opcode,request);return;
        }
        if(paid36Transport is not null)
        {
            // UI busy/lesson setters above may synchronously retire this payment.
            if(!ReferenceEquals(_connection,paid36Transport)||!paid36Transport.Connected||_connectionGeneration!=paid36Connection||
                _authenticationGeneration!=paid36Authentication||_ordinaryCombatEpoch!=paid36Epoch||_selected!=paid36Character||
                _ordinary36PaymentFence is not{} fence||!ReferenceEquals(fence.Transport,paid36Transport)||fence.Connection!=paid36Connection||
                fence.Authentication!=paid36Authentication||!ReferenceEquals(_pendingOrdinaryCombat,fence.Pending)||fence.Pending.Id!=id||
                !OrdinaryCombatPendingCurrent(fence.Pending)||!Match(id,opcode,out var paidOwner)||paidOwner.Character!=paid36Character)return;
            _ = paid36Transport.SendAsync(opcode,request);return;
        }
        _ = _connection.SendAsync(opcode, request);
    }
    private bool Match(string id, ushort opcode, out Pending pending)
    {
        if (_pending.TryGetValue(id, out var found) && found.Opcode == opcode && found.Connection == _connectionGeneration && found.Authentication == _authenticationGeneration)
        { pending = found; return true; }
        pending = null!; return false;
    }
    private void CloseDialogue()
    {
        if (_pendingDialogue is string id) _pending.Remove(id);
        _pendingDialogue = null; _ui.SetBusinessBusy(false);
        if (_authenticated && _selected != 0) Send(BusinessOp.NpcClose, new EmptyRequest());
    }
    private void LeaveCharacter()
    {
        if (MobileBootstrapEnabled) { MobileLeaveCharacter(); return; }
        if (!_authenticated || _leaving || _selected == 0) return;
        CancelFactionTravelRecovery(); RetireAdventure();
        RetireWanted();
        RetireTraining(clearBusinessState: true);
        _pending.Clear(); _pendingDialogue = _pendingSelection = _pendingEvents = null;
        _station.Clear(false); _stationClick.Cancel();
        _selected = 0; _leaving = true; _ui.CloseBusinessLocally(); _ui.SetBusinessBusy(true);
        Send(Op.CharacterLeave, new EmptyRequest());
    }
    private void Logout()
    {
        if (MobileBootstrapEnabled) { MobileLogout(); return; }
        if (_logoutPending) return;
        CancelFactionTravelRecovery(true);
        if (!_authenticated) { ConnectionLost("已取消登录"); return; }
        RetireAdventure();
        RetireWanted();
        RetireTraining(clearBusinessState: true);
        _authenticationGeneration++; _keepalive.Retire(); _pending.Clear(); _authPending = _authenticated = _leaving = false;
        _station.Clear(false); _stationClick.Cancel();
        _pendingDialogue = _pendingSelection = _pendingEvents = null; _selected = 0; _eventCursor = 0;
        _logoutPending = true; _ui.ResetBusinessUi(); _ui.ShowBusinessLogin("正在退出登录…");
        Send(Op.Logout, new EmptyRequest());
    }
    private void ConnectionLost(string message = "连接已断开。请重新登录；状态与保存结果需重新向服务器确认。")
    {
        if (MobileBootstrapEnabled) { MobileConnectionLost(message); return; }
        // Capture before retirement replaces the connection. Only local, fixed
        // transport codes reach the UI; never append a remote error or payload.
        string closeReason = _connection.CloseReason;
        bool transportClosed = !_connection.Connected;
        if (transportClosed && closeReason is not ("not_connected" or "connecting")) RecordConnectionDiagnostic(closeReason);
        if (TryFactionTravelConnectionLost()) return;
        if (transportClosed && closeReason is ("peer_closed" or "receive_queue_full" or "invalid_frame" or
            "receive_io_error" or "send_io_error" or "binary_send_io_error" or "path_send_io_error" or
            "connect_timeout" or "connect_failed")) message += "（连接原因：" + closeReason + "）";
        CancelFactionTravelRecovery(true); RetireConnection(); _ui.ResetBusinessUi(); _ui.ShowBusinessLogin(message);
    }

    private void RetireUnknownLegacyMove(GameConnection expected,long connection,long authentication,bool stopping=false,string? message=null)
    {
        if(!ReferenceEquals(_connection,expected)||_connectionGeneration!=connection||_authenticationGeneration!=authentication)return;
        // Publish a fresh disconnected owner before any UI retirement callbacks.
        // Dispose only the captured transport, never a later reentrant connection.
        var replacement=new GameConnection();_connection=replacement;
        long retiredConnection=++_connectionGeneration,retiredAuthentication=++_authenticationGeneration;
        _keepalive.Retire();_pending.Clear();
        _authenticated=_logoutPending=_leaving=false;_authPending=true;
        _pendingDialogue=_pendingSelection=_pendingEvents=null;_selected=0;_eventCursor=0;
        expected.Dispose();
        bool Current()=>ReferenceEquals(_connection,replacement)&&_connectionGeneration==retiredConnection&&_authenticationGeneration==retiredAuthentication;
        // Local-only ticket/intent retirement; deliberately bypass automatic travel resume.
        CancelFactionTravelRecovery(true);if(!Current())return;
        RetireAdventure();if(!Current())return;
        RetireOrdinaryMapChat();if(!Current())return;
        RetireOrdinaryRetaliation();if(!Current())return;
        RetireOrdinaryLethalTraining();if(!Current())return;
        RetireOrdinaryEarlyGas();if(!Current())return;
        RetireOrdinaryLoafDiscard();if(!Current())return;
        RetireWanted();if(!Current())return;
        RetireTraining(clearBusinessState:true);if(!Current())return;
        _station?.Clear(false);if(!Current())return;_stationClick.Cancel();
        _authPending=false;
        _ui.ResetBusinessUi();if(!Current())return;
        _ui.ShowBusinessLogin(message??(stopping
            ? "停止请求结果未知，已退出当前连接。请手动重新登录核对位置；未重发停止，也不代表服务器已停止。"
            : "行走请求结果未知，已退出当前连接。请手动重新登录核对位置；未自动重发行走，也不代表服务器已停止。"));
    }

    public override void _Process(double delta)
    {
        ObserveOrdinarySkillPreinputFrame();
        if (_configuredWorldEntry || _worldProfileRejected) return;
        if (MobileBootstrapEnabled) { ProcessMobileBootstrap(delta); return; }
        if (!ProcessOrdinaryMapChat()) return;
        if (!ProcessOrdinaryRetaliation()) return;
        if (!ProcessOrdinaryLethalTraining()) return;
        if (!ProcessOrdinaryLoafDiscard()) return;
        if (!ProcessOrdinaryEarlyGas()) return;
        var connection = _connection; long generation = _connectionGeneration;
        var received = ConnectionReceiveDispatcher.Drain(connection,
            () => ReferenceEquals(connection, _connection) && generation == _connectionGeneration,
            Handle, () => ConnectionLost());
        if (received.Stop is ReceiveDrainStop.Closed or ReceiveDrainStop.OwnerChanged) return;
        if (!ProcessConnectionKeepalive()) return;
        if (!ProcessLegacyMoveDeadline()) return;
        ProcessFactionTravel(); ProcessPathMovement(); ProcessQuest283(); ProcessCombatTest();
        ProcessActiveSkillCooldown(); ProcessOrdinaryCombat();
        if(!ReferenceEquals(connection,_connection)||generation!=_connectionGeneration)return;
        ProcessAdventureWorld(delta); ProcessStarterStory(); ProcessStarterTraining();
        if(!ProcessOrdinaryBandagePocketDiscard()||!ReferenceEquals(connection,_connection)||generation!=_connectionGeneration)return;
        if(!ProcessOrdinaryBandageUse()||!ReferenceEquals(connection,_connection)||generation!=_connectionGeneration)return;
        if(!ProcessOrdinarySparring()||!ReferenceEquals(connection,_connection)||generation!=_connectionGeneration)return;
        if(!ProcessNoviceHunting()||!ReferenceEquals(connection,_connection)||generation!=_connectionGeneration)return;
        ProcessOrdinaryGrowth(); ProcessOrdinaryCrafting(); ProcessOrdinaryStorage();
        _adventure.SetStarterTrainingLabelsVisible(_inAdventure && _ui.Page=="adventure" && !_ui.ModalOpen);
        _adventure.SetNoviceHuntingLabelsVisible(_inAdventure && _ui.Page=="adventure" && !_ui.ModalOpen);
    }
    private void Handle(Packet packet)
    {
        if (!LegacyGameplayEnabled) return;
        if (HandleBusinessColdReload(packet)) return;
        if (HandleOrdinaryRetaliation(packet)) return;
        if (HandleOrdinaryLethalTraining(packet)) return;
        if (HandleOrdinaryLoafDiscard(packet)) return;
        if (HandleOrdinaryEarlyGas(packet)) return;
        if (HandleOrdinaryMapChat(packet)) return;
        if (HandleConnectionKeepalive(packet)) return;
        if (HandleQuest283ConnectionFailure(packet)) return;
        if (HandleOrdinarySkillWaitBeforePacket(packet)) return;
        if (HandleFactionTravelConnectionFailure(packet)) return;
        if (HandleFactionTravel(packet)) return;
        if (packet.Opcode == CombatTestSkillRangeOp.Reply) { HandleCombatTestSkillRange(packet); return; }
        if (packet.Opcode is CombatTestSkillSyncOp.Reply or CombatTestSkillSyncOp.Changed) { HandleIndependentSkillPacket(packet); return; }
        if (TravelGeometrySuppressed && packet.Opcode != Op.AuthResult)
        {
            if (packet.Opcode != Op.Result || !TryDecodeWantedLifecycleAction(packet, out var travelFailure) ||
                _pendingTravel?.Request.RequestId != travelFailure.RequestId || _pendingTravel.Opcode != travelFailure.RequestOpcode) return;
        }
        if (HandlePathMovement(packet)) return;
        if (HandleQuest283(packet)) return;
        switch (packet.Opcode)
        {
            case Op.AuthResult:
            {
                var auth = packet.Json<AuthResult>();
                if (!_authPending || !(_pending.TryGetValue(auth.RequestId, out var p) && p.Opcode is Op.AuthLogin or Op.AuthRegister or Op.AuthResume && Match(auth.RequestId, p.Opcode, out _))) return;
                _pending.Remove(auth.RequestId); _authPending = false;
                if (auth.RuntimeMode != "gs-business-lua55-online-v1") { ConnectionLost("服务器不是已选择的业务模式"); return; }
                if (!auth.Success) { if (_travelReconnectRunning) ConnectionLost("登录票据已失效，请正常登录后核对传送结果"); else _ui.SetStatus(auth.Error, true); return; }
                _authenticated = true; if (FinishFactionTravelAuthentication(auth)) break; _ui.ShowCharacters(auth.Characters, auth.Username); AdventureAuthenticated(auth.Username); break;
            }
            case Op.CharacterListResult:
            {
                var list = packet.Json<CharacterListResult>();
                if (!_authenticated || _selected != 0 || _leaving || !Match(list.RequestId, Op.CharacterList, out _)) return;
                _pending.Remove(list.RequestId);
                if (!list.Success) { _ui.SetStatus(list.Error, true); return; }
                _ui.ShowCharacters(list.Characters, "已认证账号"); if (!WantedEnvelopeProbeOnly || AdventureProbeEnabled) RequestAdventureCatalog(); break;
            }
            case Op.Result:
                if (_pendingCombatTest is not null || _pendingQuest283 is not null || _pendingOrdinaryCombat is not null || _pendingOrdinaryStorage is not null || _pendingOrdinaryCrafting is not null || _pendingOrdinaryGrowth is not null || _pendingStarterTraining is not null || _pendingNoviceHunting is not null || _pendingActiveSkill is not null || _pendingCombatSkill is not null || _pendingStarterStory is not null || _pendingAdventureCatalog is not null || _pendingAdventureCreate is not null || _pendingAdventureMovement is not null || _pendingAdventureWorld is not null || _pendingTravel is not null)
                {
                    if (TryDecodeWantedLifecycleAction(packet, out var adventureAction)) HandleAction(adventureAction);
                }
                else if (_inPlayerGrowth)
                {
                    if (TryDecodeWantedLifecycleAction(packet, out var growthAction)) HandleAction(growthAction);
                }
                else if (_inWantedRecovery)
                {
                    if (TryDecodeWantedLifecycleAction(packet, out var recoveryAction)) HandleAction(recoveryAction);
                }
                else if (_inWantedWarrant)
                {
                    if (TryDecodeWantedLifecycleAction(packet, out var warrantAction)) HandleAction(warrantAction);
                }
                else if (_inWantedCombat)
                {
                    if (TryDecodeWantedCombatAction(packet, out var combatAction)) HandleAction(combatAction);
                }
                else if (_inWantedLifecycle)
                {
                    if (TryDecodeWantedLifecycleAction(packet, out var lifecycleAction)) HandleAction(lifecycleAction);
                }
                else if (_inWantedTurnIn && _pendingWantedTurnIn is not null)
                {
                    if (TryDecodeWantedTurnInAction(packet, out var turnInAction)) HandleAction(turnInAction);
                }
                else HandleAction(packet.Json<ActionResult>());
                break;
            case AdventureOp.CreationCatalog: HandleAdventureCatalog(packet); break;
            case AdventureOp.CreateResult: HandleAdventureCreateResult(packet); break;
            case OrdinaryHeadgearFocusOp.State: HandleHeadgearFocusState(packet); break;
            case OrdinaryHeadgearFocusOp.Reply: HandleHeadgearFocusReply(packet); break;
            case OrdinaryHeadgearFocusOp.CreateResult: HandleHeadgearFocusCreateResult(packet); break;
            case OrdinaryQuest293Op.CreateResult: HandleQuest293CreateResult(packet); break;
            case OrdinaryQuest293Op.State: HandleQuest293State(packet); break;
            case OrdinaryQuest293Op.Reply: HandleQuest293Reply(packet); break;
            case OrdinaryQuest294Op.State: HandleQuest294State(packet); break;
            case OrdinaryQuest294Op.Reply: HandleQuest294Reply(packet); break;
            case OrdinaryQuest295Op.State: HandleQuest295State(packet); break;
            case OrdinaryQuest295Op.Reply: HandleQuest295Reply(packet); break;
            case CombatTestOp.Reply: HandleCombatTestPacket(packet); break;
            case AdventureOp.World: HandleAdventureWorld(packet); break;
            case OrdinaryCombatOp.State:
            case OrdinaryCombatOp.Reply:
            case OrdinaryGasRecoveryOp.Reply:
            case OrdinaryDummyRenewalOp.Reply:
            case OrdinaryCombatOp.Changed: HandleOrdinaryCombatPacket(packet); break;
            case ActiveSkillOp.State:
            case ActiveSkillOp.Reply:
            case ActiveSkillOp.Changed: HandleActiveSkillPacket(packet); break;
            case CombatSkillOp.State:
            case CombatSkillOp.Reply:
            case CombatSkillOp.Changed: HandleCombatSkillPacket(packet); break;
            case StarterStoryOp.Reply:
            case StarterStoryOp.Changed: HandleStarterStoryPacket(packet); break;
            case OrdinaryBandageDiscardOp.Reply: HandleOrdinaryBandageDiscardPacket(packet); break;
            case OrdinaryBagEmptyMoveOp.Reply: HandleOrdinaryBagEmptyMovePacket(packet); break;
            case OrdinaryBagMoveOp.Reply: HandleOrdinaryBagMovePacket(packet); break;
            case OrdinaryBandagePocketDiscardOp.Reply: HandleOrdinaryBandagePocketDiscard(packet); break;
            case OrdinaryBandageUseOp.Reply: HandleOrdinaryBandageUse(packet); break;
            case OrdinarySparringOp.Reply: HandleOrdinarySparring(packet); break;
            case OrdinaryStorageOp.Reply: HandleOrdinaryStoragePacket(packet); break;
            case OrdinaryCraftingOp.Reply:
            case OrdinaryCraftingOp.Changed: HandleOrdinaryCraftingPacket(packet); break;
            case OrdinaryGrowthOp.Reply:
            case OrdinaryGrowthOp.Changed: HandleOrdinaryGrowthPacket(packet); break;
            case NoviceHuntingOp.Reply:
            case NoviceHuntingOp.Changed: HandleNoviceHuntingPacket(packet); break;
            case StarterTrainingOp.Reply:
            case StarterTrainingOp.Changed: HandleStarterTrainingPacket(packet); break;
            case AdventureMovementOp.Reply:
            case AdventureMovementOp.Changed: HandleAdventureMovementPacket(packet); break;
            case TrainingOp.Reply: HandleTrainingReply(packet.Json<TrainingReply>()); break;
            case WantedOp.Reply: HandleWantedReply(packet.Json<WantedReply>()); break;
            case WantedTurnInOp.Reply: HandleWantedTurnInPacket(packet); break;
            case WantedWarrantOp.Reply:
            case WantedWarrantOp.Changed: HandleWantedWarrantPacket(packet); break;
            case PlayerGrowthOp.Reply:
            case PlayerGrowthOp.Changed: HandlePlayerGrowthPacket(packet); break;
            case WantedRecoveryOp.Reply:
            case WantedRecoveryOp.Changed: HandleWantedRecoveryPacket(packet); break;
            case WantedCombatOp.Reply:
            case WantedCombatOp.Changed: HandleWantedCombatPacket(packet); break;
            case WantedLifecycleOp.Reply:
            case WantedLifecycleOp.Changed: HandleWantedLifecyclePacket(packet); break;
            case BusinessOp.State:
            {
                var state = packet.Json<BusinessActorState>();
                if (!_authenticated || _leaving || _selected == 0 || _selected != state.CharacterId) return;
                if (state.RequestId.Length > 0) { if (!Match(state.RequestId, BusinessOp.StateRequest, out _)) return; _pending.Remove(state.RequestId); }
                PresentBusinessState(state); break;
            }
            case BusinessOp.Result:
            {
                var result = packet.Json<BusinessResult>();
                if (!_authenticated || result.CharacterId != _selected || result.RequestId != _pendingDialogue || !Match(result.RequestId, result.RequestOpcode, out _)) return;
                _pending.Remove(result.RequestId); _pendingDialogue = null; _ui.SetBusinessBusy(false); _ui.ShowBusinessDialogue(result.Dialogue);
                string message = result.ScriptSucceeded ? "服务器操作已完成" : "操作未完成：" + result.Code;
                message += result.Saved ? "；当前状态已保存" : "；当前状态尚未确认保存，请查看服务器状态和事件";
                _ui.SetStatus(message, !result.Saved || !result.ScriptSucceeded); break;
            }
            case BusinessOp.Event:
            {
                var entry = packet.Json<Jianxia2.Shared.BusinessEvent>();
                if (_authenticated && entry.CharacterId == _selected && _pendingEvents is not null && entry.Sequence > _eventCursor) _ui.AddBusinessEvent(entry);
                break;
            }
            case BusinessOp.EventsPage:
            {
                var page = packet.Json<BusinessEventsPage>();
                if (!_authenticated || page.CharacterId != _selected || page.RequestId != _pendingEvents || !Match(page.RequestId, BusinessOp.EventsRequest, out _)) return;
                _pending.Remove(page.RequestId); _pendingEvents = null; _eventCursor = page.Cursor;
                if (page.RetainedHistoryGap) _ui.SetStatus("部分旧事件已归档；当前角色状态已同步，消息只显示保留窗口。", true);
                if (page.More) RequestEvents(); break;
            }
        }
    }
    private void HandleAction(ActionResult result)
    {
        if (!LegacyGameplayEnabled) return;
        if (IsCombatTestRequest(result.RequestOpcode) && !CombatTestActionMatches(result)) return;
        if (IsOrdinaryStorageRequest(result.RequestOpcode) && !OrdinaryStorageActionMatches(result)) return;
        if (IsOrdinaryCraftingRequest(result.RequestOpcode) && !OrdinaryCraftingActionMatches(result)) return;
        if (IsOrdinaryGrowthRequest(result.RequestOpcode) && !OrdinaryGrowthActionMatches(result)) return;
        if (IsStarterStoryOpcode(result.RequestOpcode) && !StarterStoryActionMatches(result)) return;
        if (Quest283Envelope.IsRequest(result.RequestOpcode) && !Quest283ActionMatches(result)) return;
        if (IsActiveSkillRequest(result.RequestOpcode) && !ActiveSkillActionMatches(result)) return;
        if (IsOrdinaryCombatRequest(result.RequestOpcode) && !OrdinaryCombatActionMatches(result)) return;
        if (IsNoviceHuntingOpcode(result.RequestOpcode) && !NoviceHuntingActionMatches(result)) return;
        if (IsStarterTrainingOpcode(result.RequestOpcode) && !StarterTrainingActionMatches(result)) return;
        if (IsCombatSkillRequest(result.RequestOpcode) && !CombatSkillActionMatches(result)) return;
        if(result.Version!=1||result.RequestId is null||result.Error is null)return;
        if (result.RequestId.Length == 0 && result.Error == "session_replaced" && _authenticated) { ConnectionLost("角色会话已被另一连接接替，请重新登录"); return; }
        if (IsWantedWarrantOpcode(result.RequestOpcode) && !WantedWarrantActionMatches(result)) return;
        if (IsWantedRecoveryOpcode(result.RequestOpcode) && !WantedRecoveryActionMatches(result)) return;
        if (IsPlayerGrowthOpcode(result.RequestOpcode) && !PlayerGrowthActionMatches(result)) return;
        if (IsWantedCombatOpcode(result.RequestOpcode) && !WantedCombatActionMatches(result)) return;
        if (IsWantedLifecycleOpcode(result.RequestOpcode) && !WantedLifecycleActionMatches(result)) return;
        if (!Match(result.RequestId, result.RequestOpcode, out var pending)) return;
        _pending.Remove(result.RequestId);
        if (!result.Success && result.Error is "session_expired_or_revoked" or "authentication_required") { ConnectionLost("登录已失效：" + result.Error); return; }
        if (IndependentSkillFailure(result)) return;
        if (CombatTestActionFailure(result)) return;
        if (FactionTravelActionFailure(result)) return;
        if (Quest283ActionFailure(result)) return;
        AdventureActionFailure(result);
        OrdinaryCombatActionFailure(result); StarterStoryActionFailure(result); StarterTrainingActionFailure(result); NoviceHuntingActionFailure(result); CombatSkillActionFailure(result); ActiveSkillActionFailure(result); OrdinaryGrowthActionFailure(result); OrdinaryCraftingActionFailure(result); OrdinaryStorageActionFailure(result);
        TrainingActionFailure(result);
        WantedActionFailure(result);
        WantedTurnInActionFailure(result);
        WantedLifecycleActionFailure(result);
        WantedCombatActionFailure(result);
        WantedWarrantActionFailure(result);
        WantedRecoveryActionFailure(result);
        PlayerGrowthActionFailure(result);
        if (result.RequestId == _pendingDialogue)
        {
            _pendingDialogue = null; _ui.SetBusinessBusy(false); _ui.CloseBusinessLocally();
            _ui.SetStatus("操作未完成：" + result.Error + "。请重新与NPC交谈。", true);
        }
        if (result.RequestId == _pendingSelection)
        {
            _pendingSelection = null; _ui.SetBusinessBusy(false);
            if (result.Success) { _selected = pending.Character; _eventCursor = 0; _pendingEvents = null; }
            else if (_travelIntent is not null) { CancelFactionTravelRecovery(true); ConnectionLost("角色恢复失败，请正常登录后核对传送结果"); return; }
            else if (!WantedEnvelopeProbeOnly || AdventureProbeEnabled) RequestAdventureCatalog();
        }
        if (result.RequestId == _pendingEvents) _pendingEvents = null;
        if (!result.Success) { _ui.SetStatus("操作未完成：" + result.Error, true); if (result.RequestOpcode == Op.CharacterLeave) _leaving = false; return; }
        if (result.RequestOpcode == Op.Logout && _logoutPending) { ConnectionLost("已退出登录"); return; }
        if (result.RequestOpcode == Op.CharacterLeave && _leaving) { _leaving = false; _eventCursor = 0; _ui.ResetBusinessUi(); Send(Op.CharacterList, new EmptyRequest()); }
    }
    private void RequestEvents()
    { if (_pendingEvents is null && _authenticated && _selected != 0 && (_cachedBusinessState?.Adventure is null || QuanzhouGameplayReady)) Send(BusinessOp.EventsRequest, new BusinessEventsRequest { After = _eventCursor }); }
    private void PresentationChanged(string phase,string message)
    {
        if(!_authenticated||_selected==0||_ui.Page!="business")return;
        _ui.SetBusinessPresentation(phase=="ready",message);
        if(phase is "loading" or "failed" or "hidden")
        {
            _stationClick.Cancel();
            if(_pendingDialogue is not null||_ui.BusinessDialogue is not null){CloseDialogue();_ui.CloseBusinessLocally();}
        }
    }
    public override void _Input(InputEvent e)
    { ObservePracticeRepeatInput(e); ObserveOrdinarySkillPreinputInput(e); if (MobileBootstrapEnabled) { ObserveMobileNpcInput(e); return; } if (!LegacyGameplayEnabled) return; if(_ui.OrdinaryLoafDiscardOpen||OrdinaryMapChatCapturesInput()||_ui.OrdinaryEarlyGasOpen||OrdinaryEarlyGasActionBlocked||OrdinaryLethalActionBlocked)return; _stationClick.Observe(e,GetViewport().GetScreenTransform()); _adventureClick.Observe(e,GetViewport().GetScreenTransform()); _starterNpcClick.Observe(e,GetViewport().GetScreenTransform()); _starterTrainingClick.Observe(e,GetViewport().GetScreenTransform()); _rabbitTrainingClick.Observe(e,GetViewport().GetScreenTransform());ObserveOrdinaryTargetInput(e); ObserveCombatTestTargetInput(e); ObserveStaticTransferInput(e, AdventureGameplayReady); }
    public override void _UnhandledInput(InputEvent e)
    {
        if (_configuredWorldEntry || _worldProfileRejected) return;
        if (MobileBootstrapEnabled) { MobileUnhandledInput(e); return; }
        if (e is InputEventKey { Pressed: true, Keycode: Key.F12 })
        {
            string folder = OS.GetEnvironment("BUSINESS_SCREENSHOT_DIRECTORY");
            if (folder.Length > 0 && System.IO.Directory.Exists(folder))
            {
                using var image = GetViewport().GetTexture().GetImage();
                string file = System.IO.Path.Combine(folder, "business-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".png");
                if (image.SavePng(file) != Error.Ok) GD.PushError("Business screenshot save failed");
            }
            GetViewport().SetInputAsHandled(); return;
        }
        if(OrdinaryLoafRecoveryInput(e)){GetViewport().SetInputAsHandled();return;}
        if(OrdinaryMapChatUnhandledInput(e))return;
        if(_ui.HandleOrdinaryLoafDiscardInput(e)){GetViewport().SetInputAsHandled();return;}
        if(_ui.HandleOrdinaryEarlyGasInput(e)){GetViewport().SetInputAsHandled();return;}
        if(_ui.OrdinaryLoafDiscardOpen||OrdinaryLethalActionBlocked||OrdinaryEarlyGasActionBlocked||_ui.OrdinaryEarlyGasOpen)
        {
            // GUI gets first refusal. Block combat/target input, not explicit stop,
            // leaving or locally closing a panel. Receipt handlers are unaffected.
            if(e is InputEventKey {Pressed:true,Keycode:Key.Space}){AdventureInput(e);return;}
            if(e is InputEventKey {Pressed:true,Keycode:Key.Escape})
            {if(_ui.ModalOpen){_ui.CloseModal();GetViewport().SetInputAsHandled();}else AdventureInput(e);}
            return;
        }
        if (CombatTestInput(e) || OrdinaryCombatInput(e) || OrdinaryStorageInput(e) || OrdinaryCraftingInput(e) || ActiveSkillInput(e) || CombatSkillInput(e) || StarterStoryInput(e) || NoviceHuntingInput(e) || StarterTrainingInput(e) || StaticTransferInput(e, AdventureGameplayReady) || AdventureInput(e)) return;
        if (e is InputEventKey { Pressed: true, Keycode: Key.Escape } && _inWantedWarrant &&
            (_pendingWantedWarrant is not null || _wantedWarrantReply?.Dialogue is not null))
        { CloseWantedWarrantDialogue(); _stationClick.Cancel(); GetViewport().SetInputAsHandled(); return; }
        if (e is InputEventKey { Pressed: true, Keycode: Key.Escape } && _ui.ModalOpen) { _ui.CloseModal(); _stationClick.Cancel(); GetViewport().SetInputAsHandled(); return; }
        if(e is not InputEventMouseButton mouse||mouse.ButtonIndex!=MouseButton.Left)return;
        if(!_authenticated||_selected==0||_ui.Page!="business"||_ui.ModalOpen||_ui.BusinessBusy||!_station.IsReady||_station.Character!=_selected){_stationClick.Cancel();return;}
        if(SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position)){_stationClick.Cancel();return;}
        if(mouse.Pressed){_stationClick.Begin(mouse,GetViewport().GetScreenTransform());return;}
        if(_stationClick.TryRelease(mouse)&&_station.HitNpc(mouse.Position))
        {Send(BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=_npc});GetViewport().SetInputAsHandled();}
    }
    public override void _ExitTree() { if (_configuredWorldEntry) return; if (_configuredWorldEntry || _worldProfileRejected) return; if (MobileBootstrapEnabled) { _mobileExiting = true; MobileRetireConnection(); return; } CancelFactionTravelRecovery(true); RetireAdventure(); RetireWanted(); RetireTraining(clearBusinessState: true); _connectionGeneration++; _authenticationGeneration++; _keepalive.Retire(); _station?.Clear(false); _stationClick.Cancel(); _connection.Dispose(); RetireOrdinaryMapChat(); RetireOrdinaryRetaliation(); RetireOrdinaryLethalTraining(); RetireOrdinaryEarlyGas(); RetireOrdinaryLoafDiscard(); }
}
