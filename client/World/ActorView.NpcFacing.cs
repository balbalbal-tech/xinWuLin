using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // The existing presentation owner alone writes heading. An NPC interaction
    // changes it once; the callback only retires that ownership, never rotates.
    private Func<bool>? _npcFacingOwner;
    private bool DirectionLocked => Dead || _trainingPlayback || SourceSkillHoldsAnimation || _actionTime > 0;
    internal bool CanAdmitNpcInteraction => !DirectionLocked;
    private bool MovementMayFace
    {
        get
        {
            if (DirectionLocked) { _npcFacingOwner = null; return false; }
            if (_npcFacingOwner is not null && !_npcFacingOwner()) _npcFacingOwner = null;
            return _npcFacingOwner is null;
        }
    }
    internal bool TryFaceNpcInteraction(Vector3 target, Func<bool> ownerCurrent)
    {
        if (_facing is null || DirectionLocked || !ownerCurrent() || !target.IsFinite() || !Position.IsFinite()) return false;
        var direction = target - Position; direction.Y = 0;
        // Original MoveableController.SetDirection zeroes Y, ignores lengths
        // below .01, then applies LookRotation immediately (no interpolation).
        if (direction.LengthSquared() < .0001f) return false;
        _npcFacingOwner = ownerCurrent;
        _heading = _desiredHeading = Mathf.Atan2(-direction.X, -direction.Z);
        _facing.Rotation = new Vector3(0, _heading, 0);
        return true;
    }
}
