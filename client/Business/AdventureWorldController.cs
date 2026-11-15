using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private AdventureWorldState? _adventureWorld;
    private string? _pendingAdventureWorld;
    private long _pendingAdventureWorldEpoch;
    private double _adventureWorldElapsed;
    private int _pendingAdventureWorldGeneration;
    private string _pendingAdventureWorldSession = "";
    private bool AdventureActorObserved(BusinessActorState actor)
    {
        if (!LegacyGameplayEnabled) return false;
        if (actor.Adventure is null)
        {
            if (_inAdventure || _pendingAdventureMovement is not null) RetireAdventureMovement();
            return false;
        }
        if (!AdventureEnvelope.PlayerValid(actor.Adventure) || actor.Adventure.CharacterId != actor.CharacterId || actor.Adventure.CharacterGeneration != actor.Generation)
        { RetireAdventureMovement(); _ui.SetStatus("角色世界状态无效，请重新选择角色", true); return true; }
        if (_adventureMovement is { } old && old.CharacterGeneration != actor.Generation || _pendingAdventureMovement is { } pending && pending.Generation != actor.Generation) RetireAdventureMovement();
        if (!_inAdventure && _pendingAdventureMovement is null) RequestAdventureMovementState();
        if (_inAdventure && _adventureMovement is { } movement) _ui.UpdateAdventureWorld(actor, movement);
        return true;
    }
    private void RetireAdventureWorld()
    {
        if (_pendingAdventureWorld is { } id) _pending.Remove(id);
        _pendingAdventureWorld = null; _adventureWorld = null; _adventureWorldElapsed = 0; _pendingAdventureWorldSession = "";
        _ui?.ResetOrdinarySceneNpcList();
        _ui?.ResetOrdinaryNpcMinimap();
    }
    private bool RetireWorldReadForExplicitMapReload(string? expected)
    {
        if(_pendingAdventureWorld!=expected)return false;
        if(expected is null)return true;
        if(_adventureMovement is not{} movement||_cachedBusinessState is not{} actor||
            _pendingAdventureWorldEpoch!=_adventureEpoch||_pendingAdventureWorldGeneration!=actor.Generation||
            _pendingAdventureWorldSession!=movement.Session||
            !Match(expected,AdventureOp.WorldRequest,out var pending)||pending.Character!=_selected)return false;
        _pending.Remove(expected);_pendingAdventureWorld=null;
        return true;
    }
    private bool CanSendAdventureWorld() => LegacyGameplayEnabled && OrdinarySkillRecoveryAllowsWorld && _inAdventure && _authenticated && !_leaving && _selected != 0 &&
        _cachedBusinessState?.CharacterId == _selected && _adventureMovement is not null && _pendingAdventureWorld is null;
    private void TrackAdventureWorldRequest(string id, ushort opcode)
    {
        if (opcode != AdventureOp.WorldRequest) return;
        _pendingAdventureWorld = id; _pendingAdventureWorldEpoch = _adventureEpoch;
        _pendingAdventureWorldGeneration = _cachedBusinessState!.Generation; _pendingAdventureWorldSession = _adventureMovement!.Session;
        NpcApproachWorldRequested(id);
    }
    private void RequestAdventureWorld()
    { if (CanSendAdventureWorld()) Send(AdventureOp.WorldRequest, new EmptyRequest()); }
    private void ProcessAdventureWorld(double delta)
    {
        ObserveOrdinarySceneNpcList();
        if (!LegacyGameplayEnabled) return;
        if (!_inAdventure) return;
        _adventureWorldElapsed += delta;
        if (_adventureWorldElapsed >= .5 && CanSendAdventureWorld()) { _adventureWorldElapsed = 0; RequestAdventureWorld(); }
    }
    private void HandleAdventureWorld(Packet packet)
    {
        if (!LegacyGameplayEnabled) return;
        if (TravelGeometrySuppressed || !AdventureEnvelope.TryWorld(packet, out var world) || !_inAdventure || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState is not { } actor || _adventureMovement is not { } movement || world.CharacterId != _selected ||
            world.CharacterGeneration != actor.Generation || world.Movement is not { } ownMovement || ownMovement.CharacterId != _selected ||
            ownMovement.CharacterGeneration != actor.Generation || !AdventureMapProfiles.Same(ownMovement, movement) || !AdventureMapProfiles.Matches(world, ownMovement) || ownMovement.Session != movement.Session || !AdventureEnvelope.SamePlayerIdentity(world.Self,actor.Adventure)) return;
        if (world.RequestId.Length == 0)
        { if (_adventureWorld is null || world.Sequence <= _adventureWorld.Sequence) return; }
        else if (world.RequestId != _pendingAdventureWorld || _pendingAdventureWorldEpoch != _adventureEpoch ||
            _pendingAdventureWorldGeneration != actor.Generation || _pendingAdventureWorldSession != movement.Session ||
            !Match(world.RequestId, AdventureOp.WorldRequest, out var pending) || pending.Character != _selected) return;
        if (_adventureWorld is { } prior && (world.Sequence < prior.Sequence || world.Self.Revision < prior.Self.Revision)) return;
        if (world.RequestId.Length > 0) { _pending.Remove(world.RequestId); _pendingAdventureWorld = null; }
        world = Quest283WorldObserved(OrdinaryGrowthWorldObserved(world));
        _adventureWorld = world;
        long npcMinimapEpoch = _adventureEpoch;
        ObserveCombatTestWorld(world);
        // World polling can establish a recovered persistence state even if no
        // position tick occurred. Keep command ownership and busy untouched.
        if (ownMovement.PositionRevision >= movement.PositionRevision && ownMovement.LastSequence >= movement.LastSequence &&
            (ownMovement.PositionRevision != movement.PositionRevision || ownMovement.Position == movement.Position))
        {
            _adventureMovement = ownMovement; _adventureSequence = Math.Max(_adventureSequence, ownMovement.LastSequence);
            _ui.UpdateAdventureWorld(actor, ownMovement);
            if (!movement.Saved && ownMovement.Saved) _ui.SetAdventureNotice("位置已重新确认保存");
            if (!WantedEnvelopeProbeOnly) _adventure.Apply(actor, ownMovement, _authenticationGeneration, _travelState?.MapEpoch ?? "");
        }
        OrdinarySkillRecoveryWorldObserved(world);
        NpcApproachWorldObserved(world);
        _ui.UpdateAdventurePlayer(world.Self);
        StarterStoryMovementObserved(); Quest283MovementObserved();
        StarterTrainingMovementObserved(); NoviceHuntingMovementObserved(); OrdinaryCombatMovementObserved();
        if (!WantedEnvelopeProbeOnly) _adventure.ApplyWorld(world);
        // Recheck the current admitted world before each subsequent UI projection.
        if (npcMinimapEpoch == _adventureEpoch && ReferenceEquals(world, _adventureWorld))
            _ui.ObserveOrdinaryNpcMinimap(world);
        if(npcMinimapEpoch==_adventureEpoch&&ReferenceEquals(world,_adventureWorld))RefreshJournalWorldContacts(world);
    }
    private void RefreshJournalWorldContacts(AdventureWorldState world)
    {
        var reply=_starterStoryReply;var movement=_adventureMovement;var transport=_connection;
        long epoch=_starterStoryEpoch,connection=_connectionGeneration,authentication=_authenticationGeneration;
        bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            epoch==_starterStoryEpoch&&ReferenceEquals(reply,_starterStoryReply)&&ReferenceEquals(world,_adventureWorld)&&
            ReferenceEquals(movement,_adventureMovement)&&LegacyGameplayEnabled&&_authenticated&&!_leaving&&_inAdventure&&
            !TravelGeometrySuppressed&&_starterStoryView=="journal"&&_pendingStarterStory is null&&
            reply is{Saved:true,State:{} state}&&world.Saved&&movement is{Saved:true,Moving:false}&&
            state.CharacterId==_selected&&state.Generation==_cachedBusinessState?.Generation&&
            world.CharacterId==state.CharacterId&&world.CharacterGeneration==state.Generation&&world.Self.Revision==state.Revision&&
            movement.CharacterId==state.CharacterId&&movement.CharacterGeneration==state.Generation&&
            world.Movement is{} own&&own.Session==movement.Session&&AdventureMapProfiles.Same(own,movement)&&
            own.PositionRevision==movement.PositionRevision&&own.Position==movement.Position&&movement.GsMap==100&&
            _ui.Page=="adventure";
        if(Current())_ui.RefreshTaskJournalContacts(reply!.State!,world.Npcs,Current);
    }
    private void AdventureWorldActionFailure(ActionResult result)
    {
        if (result.RequestId != _pendingAdventureWorld || result.RequestOpcode != AdventureOp.WorldRequest || _pendingAdventureWorldEpoch != _adventureEpoch) return;
        NpcApproachWorldFailed(result.RequestId);
        _pendingAdventureWorld = null; _ui.SetAdventureNotice("世界状态未取得：" + result.Error);
    }
}
