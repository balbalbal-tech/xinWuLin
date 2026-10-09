using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private bool NpcFacingViewCurrent(AdventureMovementState state, long authentication, string mapEpoch) =>
        ReadyFor(state, authentication, mapEpoch) && _pathFatalPose is null && _pathRecoveryPose is null &&
        _pathRecoveryOwner is null && _pathResetCursor is null && _self?.Hp > 0 &&
        _latest is { Saved: true, Moving: false } latest && SamePathActor(latest, state) &&
        latest.PositionRevision == state.PositionRevision && latest.LastSequence == state.LastSequence &&
        latest.Position == state.Position && latest.XQ16 == state.XQ16 && latest.YQ16 == state.YQ16;

    internal bool FaceDispatchedNpc(string key, AdventureMovementState state, long authentication, string mapEpoch, Func<bool> controllerCurrent)
    {
        if (!NpcFacingViewCurrent(state, authentication, mapEpoch) || _player is not { } player ||
            !_npcs.TryGetValue(key, out var target) || target.Dead ||
            _world?.Npcs.SingleOrDefault(n => n.Key == key && n.CanContact && n.InteractionImplemented) is not { } npc) return false;
        var binding = _binding;
        // NEW lifetime fence for async rebuilt transport. This does not defer the
        // original immediate facing to a menu response or detach path prediction.
        bool Current() => _binding == binding && ReferenceEquals(_player, player) &&
            NpcFacingViewCurrent(state, authentication, mapEpoch) && controllerCurrent() &&
            _npcs.TryGetValue(key, out var shown) && ReferenceEquals(shown, target) &&
            _world?.Npcs.Any(n => n.Key == key && n.Position == npc.Position && n.CanContact && n.InteractionImplemented) == true;
        // The source calls sound_i022 after dispatch and before base.OnClick faces
        // the target. One fresh admitted dispatch owns this presentation event.
        // Audio failure and a zero planar heading never block one another.
        if (player.CanAdmitNpcInteraction && Current()) PlayDispatchedNpcAudio(Current, player, target);
        return player.TryFaceNpcInteraction(target.Position, Current);
    }
}
