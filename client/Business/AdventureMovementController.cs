using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private AdventureView _adventure = null!;
    private readonly SourceClickGesture _adventureClick = new();
    private AdventureMovementState? _adventureMovement;
    private AdventureMovementPending? _pendingAdventureMovement;
    private AdventureMovementPending? _expiredAdventureRead;
    private long _adventureEpoch, _adventureSequence;
    private bool _inAdventure, _adventureStopQueued;
    private sealed record AdventureMovementPending(string Id, ushort Opcode, long Epoch, uint Character, int Generation, string Session, long SentMs=0, long Connection=0, long Authentication=0, Jianxia2.Client.Networking.GameConnection? Transport=null);
    private static bool IsAdventureMovementOpcode(ushort opcode) => opcode is AdventureMovementOp.StateRequest or AdventureMovementOp.Move or AdventureMovementOp.Stop;

    private void InitializeAdventureMovement()
    {
        _adventure = new(); AddChild(_adventure); _adventure.Changed += AdventurePresentationChanged;
        _ui.AdventureLeaveRequested += LeaveCharacter;
        _ui.AdventureStopRequested += StopAdventureMovement;
    }
    private void RetireAdventureMovement(bool preserveCombatSkills = false)
    {
        RetireOrdinaryBandageUse();
        RetireOrdinarySparring();
        RetireCombatTest(preserveCombatSkills);
        CancelStaticTransferSelection();
        RetireQuest283(); RetireFactionTravel(); RetirePathMovement();
        CancelNpcApproach();
        RetireOrdinaryCombat(); RetireStarterStory(); RetireStarterTraining(); RetireNoviceHunting(); RetireCombatSkills(); CloseActiveSkills(); RetireOrdinaryGrowth();
        _adventureEpoch++; _inAdventure = false; RetireAdventureWorld();
        if (_pendingAdventureMovement is { } pending) _pending.Remove(pending.Id);
        _pendingAdventureMovement = null; _expiredAdventureRead = null; _adventureMovement = null; _adventureSequence = 0;
        _adventureStopQueued = false;
        _adventureClick.Cancel(); _adventure?.Clear(false); _ui?.ResetAdventureWorld();
    }
    private bool CanSendAdventureMovement(ushort opcode) => LegacyGameplayEnabled && !CombatTestMutationPending && !PathConnectionFaulted && _authenticated && !_leaving && _selected != 0 &&
        _cachedBusinessState?.CharacterId == _selected && AdventureEnvelope.PlayerValid(_cachedBusinessState.Adventure) && _pendingAdventureMovement is null &&
        (opcode == AdventureMovementOp.StateRequest || _pendingQuest283 is not { Opcode: Quest283Op.Commit } && (opcode == AdventureMovementOp.Stop ? AdventureWorldScopeReady : AdventureGameplayReady) && _inAdventure && _adventureMovement is { } movement &&
            movement.CharacterGeneration == _cachedBusinessState.Generation && (opcode == AdventureMovementOp.Stop || movement.Saved));
    private void TrackAdventureMovementRequest(string id, ushort opcode)
    {
        if (!IsAdventureMovementOpcode(opcode)) return;
        // A newly admitted explicit Move replaces an older, unsent Stop intent.
        // Clear before UI invalidations: a new Stop raised by their callbacks must survive.
        // Send has already passed connection, movement admission and pending-capacity checks.
        if (opcode == AdventureMovementOp.Move) { _adventureStopQueued = false; InvalidateOrdinaryCombat(); CloseStarterStory(); InvalidateStarterTraining(); InvalidateNoviceHunting(); CloseActiveSkills(); }
        if (opcode == AdventureMovementOp.StateRequest) _expiredAdventureRead = null;
        _pendingAdventureMovement = new(id, opcode, _adventureEpoch, _selected, _cachedBusinessState!.Generation, _adventureMovement?.Session ?? "",System.Environment.TickCount64,_connectionGeneration,_authenticationGeneration,_connection);
    }
    // A live control heartbeat does not acknowledge a gameplay Move. Never replay
    // an unknown command or infer that a later World snapshot cancelled it.
    private bool ProcessLegacyMoveDeadline()
    {
        if(_pendingAdventureMovement is not {Transport:not null} pending||
            pending.Epoch!=_adventureEpoch||pending.Character!=_selected||pending.Generation!=_cachedBusinessState?.Generation||
            pending.Connection!=_connectionGeneration||pending.Authentication!=_authenticationGeneration||
            !ReferenceEquals(pending.Transport,_connection))return true;
        long now=System.Environment.TickCount64;
        if(now<pending.SentMs||now-pending.SentMs<30000)return true;
        if(pending.Opcode==AdventureMovementOp.StateRequest)
        {
            _pending.Remove(pending.Id);_pendingAdventureMovement=null;
            _expiredAdventureRead=pending; // Blocks passive ActorObserved polling until explicit retry.
            _ui.SetStatus(_ui.Page=="characters"
                ? "行走状态读取超时，尚未进入地图。请再次点击同一角色的进入游戏，仅重新读取状态。"
                : "行走状态读取超时，尚未恢复操作资格。请手动重新登录核对。",true);
            return false;
        }
        RetireUnknownLegacyMove(pending.Transport,pending.Connection,pending.Authentication,pending.Opcode==AdventureMovementOp.Stop);
        return false; // No continuation of this frame's old owner, even after UI reentry.
    }
    private void RequestAdventureMovementState()
    { if (_expiredAdventureRead is null && CanSendAdventureMovement(AdventureMovementOp.StateRequest)) Send(AdventureMovementOp.StateRequest, new EmptyRequest()); }
    private bool RetryExpiredAdventureRead(uint character)
    {
        if(_expiredAdventureRead is not { } read||_ui.Page!="characters"||_inAdventure||
            character!=_selected||read.Character!=character||read.Generation!=_cachedBusinessState?.Generation||
            read.Epoch!=_adventureEpoch||read.Connection!=_connectionGeneration||read.Authentication!=_authenticationGeneration||
            !ReferenceEquals(read.Transport,_connection)||!CanSendAdventureMovement(AdventureMovementOp.StateRequest))return false;
        // Send/Track must actually admit a new request before clearing the retry marker.
        Send(AdventureMovementOp.StateRequest,new EmptyRequest());
        return true;
    }
    internal Action<AdventureMoveRequest>? AdventureMoveRequestedForQa { get; set; }
    private void MoveAdventure(Vec3 destination)
    {
        CancelOrdinarySkillPreinput("新的移动意图");
        if (!LegacyGameplayEnabled) return;
        CancelCombatTestNpc();
        CancelFactionTravelNavigation();
        CancelNpcApproach();
        if (TryPathMove(destination)) return;
        if (!destination.IsFinite || !CanSendAdventureMovement(AdventureMovementOp.Move) || _adventureMovement is not { } state) return;
        if (_adventureSequence >= long.MaxValue - 1) return;
        var request = new AdventureMoveRequest
        {
            CharacterId = _selected, CharacterGeneration = state.CharacterGeneration, Session = state.Session,
            PolicyId = state.PolicyId, PolicyVersion = state.PolicyVersion, Sequence = ++_adventureSequence,
            TargetX = destination.X, TargetZ = destination.Z
        };
        Send(AdventureMovementOp.Move, request);
        if (_pendingAdventureMovement is { Opcode: AdventureMovementOp.Move }) AdventureMoveRequestedForQa?.Invoke(request);
    }
    private void StopAdventureMovement()
    {
        CancelOrdinarySkillPreinput("显式停止操作");
        if (!LegacyGameplayEnabled) return;
        CancelCombatTestClickAttack("explicit_movement_stop");
        CancelCombatTestNpc();
        CancelFactionTravelNavigation();
        CancelNpcApproach();
        if (TryPathStop()) return;
        if (!_inAdventure || _adventureMovement is null) return;
        if (_pendingAdventureMovement is not null) { _adventureStopQueued = true; return; }
        if (!CanSendAdventureMovement(AdventureMovementOp.Stop) || _adventureSequence >= long.MaxValue - 1) return;
        _adventureStopQueued = false; var state = _adventureMovement;
        Send(AdventureMovementOp.Stop, new AdventureStopRequest
        {
            CharacterId = _selected, CharacterGeneration = state.CharacterGeneration, Session = state.Session,
            PolicyId = state.PolicyId, PolicyVersion = state.PolicyVersion, Sequence = ++_adventureSequence
        });
    }
    private void HandleAdventureMovementPacket(Packet packet)
    {
        if (!LegacyGameplayEnabled) return;
        if (TravelGeometrySuppressed || !AdventureEnvelope.TryMovement(packet, out var reply) || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState is not { } actor || actor.CharacterId != _selected || !AdventureEnvelope.PlayerValid(actor.Adventure)) return;
        bool changed = packet.Opcode == AdventureMovementOp.Changed;
        if (changed)
        {
            if (!_inAdventure || reply.RequestId.Length != 0 || reply.RequestOpcode != AdventureMovementOp.Changed ||
                _adventureMovement is null || reply.State is null || reply.State.Session != _adventureMovement.Session) return;
        }
        else
        {
            if (_pendingAdventureMovement is not { } pending || pending.Id != reply.RequestId || pending.Opcode != reply.RequestOpcode ||
                pending.Epoch != _adventureEpoch || pending.Character != _selected || pending.Generation != actor.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (pending.Session.Length != 0 && reply.State is { } next && next.Session != pending.Session) return;
        }
        if (reply.State is { } state)
        {
            if (state.CharacterId != _selected || state.CharacterGeneration != actor.Generation || state.GsMap != actor.GsMap) return;
            if (_adventureMovement is { } prior && (!AdventureMapProfiles.Same(state, prior) || state.Session != prior.Session || state.PositionRevision < prior.PositionRevision ||
                state.LastSequence < prior.LastSequence || state.PositionRevision == prior.PositionRevision && state.Position != prior.Position)) return;
        }
        else if (reply.Accepted || changed) return;
        // Retire only this rejected legacy approach before any UI callback can replace it.
        if (!changed && !reply.Accepted && reply.State is null && reply.RequestOpcode == AdventureMovementOp.Move)
            RetireNpcApproachRejectedMove(reply.RequestId);
        if (!changed) { _pending.Remove(reply.RequestId); _pendingAdventureMovement = null; }
        if (!reply.Accepted) CancelCombatTestClickAttack("matched_movement_rejected");
        if (reply.State is null)
        {
            if (_inAdventure) _ui.SetAdventureNotice("行走状态未取得：" + reply.Code);
            return;
        }
        _adventureMovement = reply.State; _adventureSequence = Math.Max(_adventureSequence, reply.State.LastSequence);
        if (!_inAdventure)
        {
            RetireWanted(); RetireTraining(); _station.Clear(false); _stationClick.Cancel();
            OrdinaryGrowthActorObserved(actor);
            _inAdventure = true; _ui.ShowAdventureWorld(actor); RequestAdventureWorld();
            RequestFactionTravelState();
        }
        _ui.UpdateAdventureWorld(actor, reply.State);
        StarterStoryMovementObserved(); Quest283MovementObserved();
        StarterTrainingMovementObserved(); NoviceHuntingMovementObserved(); OrdinaryCombatMovementObserved();
        if (!WantedEnvelopeProbeOnly) _adventure.Apply(actor, reply.State, _authenticationGeneration, _travelState?.MapEpoch ?? "");
        if (!reply.Accepted) { CancelNpcApproach(); _ui.SetAdventureNotice("行走请求未完成：" + reply.Code); }
        else if (reply.State.Code.Length > 0) _ui.SetAdventureNotice("行走已停止：" + reply.State.Code);
        if (_adventureStopQueued && _pendingAdventureMovement is null) StopAdventureMovement();
    }
    private void AdventureMovementActionFailure(ActionResult result)
    {
        if (_pendingAdventureMovement is not { } pending || pending.Id != result.RequestId || pending.Opcode != result.RequestOpcode ||
            pending.Epoch != _adventureEpoch || pending.Generation != _cachedBusinessState?.Generation) return;
        _pendingAdventureMovement = null; CancelNpcApproach(); CancelCombatTestClickAttack("matched_movement_action_failure");
        if (_inAdventure) _ui.SetAdventureNotice("行走请求未完成：" + result.Error);
    }
    private void AdventurePresentationChanged(string phase, string message)
    {
        if (!_inAdventure || !_authenticated || _selected == 0 || _ui.Page != "adventure") return;
        _ui.SetAdventureNotice(message);
        if (phase == "ready") MaybeReadyFactionTravel();
        if (phase == "failed" && _travelState is { Phase: "loading" } travel) ShowFactionTravelLoadFailure(travel);
        if (phase != "ready") { CancelStaticTransferSelection(); _adventureClick.Cancel(); if (phase == "failed" && _adventureMovement?.Moving == true) StopAdventureMovement(); }
    }
    private bool AdventureInput(InputEvent e)
    {
        if (!LegacyGameplayEnabled) return false;
        if (!_inAdventure || _ui.Page != "adventure") return false;
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        { LeaveCharacter(); GetViewport().SetInputAsHandled(); return true; }
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Space } && !_ui.TextFocused)
        { StopAdventureMovement(); GetViewport().SetInputAsHandled(); return true; }
        if (e is not InputEventMouseButton mouse || mouse.ButtonIndex != MouseButton.Left) return false;
        if (!AdventureGameplayReady || !_adventure.IsReady || _ui.ModalOpen || _ui.TextFocused || SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
        { _adventureClick.Cancel(); return false; }
        if (mouse.Pressed) { CancelCombatTestClickAttack("explicit_ground_click"); _adventureClick.Begin(mouse, GetViewport().GetScreenTransform()); return true; }
        if (_adventureClick.TryRelease(mouse) && _adventure.TryDestination(mouse.Position, out var destination))
        { MoveAdventure(destination); GetViewport().SetInputAsHandled(); return true; }
        return false;
    }
}
