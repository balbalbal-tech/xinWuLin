using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Call only once, after a new Open has passed the real send gate. Original
    // Creature.OnClick dispatches its function before Locatable.OnClick faces the
    // target; neither the eventual reply nor a transport retry faces it again.
    private void FaceDispatchedNpc(string key)
    {
        // Busy is an admission rule, not the lifetime of an already applied
        // orientation. Accept/Finish/Equip do not constitute a new walk.
        if (NpcApproachMutationBusy || OrdinaryCombatDeathBlocked) return;
        if (_adventureMovement is not { Saved: true, Moving: false } movement ||
            _cachedBusinessState is not { Adventure.Hp: > 0 } actor || actor.CharacterId != _selected ||
            actor.Generation != movement.CharacterGeneration || _adventureWorld is not { Self.Hp: > 0 } world ||
            world.CharacterId != _selected || world.CharacterGeneration != actor.Generation ||
            world.Movement is not { Saved: true, Moving: false } observed || !SameNpcFacingMovement(observed, movement) ||
            world.Npcs.SingleOrDefault(n => n.Key == key && n.CanContact && n.InteractionImplemented) is not { } npc) return;
        long connection = _connectionGeneration, authentication = _authenticationGeneration, epoch = _adventureEpoch;
        string mapEpoch = _travelState?.MapEpoch ?? "";
        var path = _pathClient;
        // Incoming replies are handled before the frame's path poll. Refresh
        // the existing single lease/expiry authority at this one-shot boundary.
        if (PathOwnsInput) path?.Poll();
        long input = path?.LastInputSequence ?? 0;
        bool Current() => AdventureGameplayReady && _inAdventure && _authenticated && !_leaving && _ui.Page == "adventure" &&
            _connection.Connected && connection == _connectionGeneration && authentication == _authenticationGeneration && epoch == _adventureEpoch &&
            _selected == actor.CharacterId && _cachedBusinessState is { Adventure.Hp: > 0 } current && current.Generation == actor.Generation &&
            _pendingAdventureMovement is null && _travelState?.MapEpoch == mapEpoch &&
            _adventureMovement is { Saved: true, Moving: false } latest && SameNpcFacingMovement(latest, movement) &&
            _adventureWorld is { Self.Hp: > 0 } latestWorld && latestWorld.CharacterId == _selected && latestWorld.CharacterGeneration == actor.Generation &&
            latestWorld.Npcs.Any(n => n.Key == key && n.Position == npc.Position && n.CanContact && n.InteractionImplemented) &&
            (!PathOwnsInput || ReferenceEquals(path, _pathClient) && path is not null && NpcFacingPathIsConfirmedIdle(path, movement, input));
        if (Current()) _adventure.FaceDispatchedNpc(key, movement, authentication, mapEpoch, Current);
    }
    private static bool NpcFacingPathIsConfirmedIdle(PathMovementClientSession path, AdventureMovementState movement, long input) =>
        // PredictionFrozen also becomes true after .5s of ordinary idle. No
        // prediction is required to turn a confirmed saved idle actor. Keep the
        // real lease/phase fence and reject every unconfirmed or moving input;
        // a heartbeat alone never supplies the authority checked here.
        path.Phase == PathClientPhase.Active && path.LastInputSequence == input &&
        (input == 0 ? path.ActivationAuthority is { Saved: true, Moving: false } initial && SameNpcFacingMovement(initial, movement) :
            path.AuthorityInputSequence == input && path.Authority is { Saved: true, Moving: false } authority &&
            authority.PositionRevision == movement.PositionRevision && authority.XQ16 == movement.XQ16 && authority.YQ16 == movement.YQ16);
    private static bool SameNpcFacingMovement(AdventureMovementState a, AdventureMovementState b) =>
        a.CharacterId == b.CharacterId && a.CharacterGeneration == b.CharacterGeneration && a.Session == b.Session &&
        a.GsMap == b.GsMap && a.ClientMap == b.ClientMap && a.PositionRevision == b.PositionRevision &&
        a.LastSequence == b.LastSequence && a.Position == b.Position && a.XQ16 == b.XQ16 && a.YQ16 == b.YQ16;
}
