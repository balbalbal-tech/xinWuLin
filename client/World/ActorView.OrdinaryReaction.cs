using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // NEW visual consumer, invoked only after current server reaction and complete
    // health admission. This is not a damage callback and does not pick a target.
    internal bool ApplyOrdinaryMonsterFacing(NewConfiguredEntityPresentation source,
        long life, long revision, double directionX, double directionZ)
    {
        double norm = directionX * directionX + directionZ * directionZ;
        if (source.Role != "Monster" || !source.CombatEnabled || source.EntityId != EntityId ||
            NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(source) ||
            _configuredNpcIdleWasBound || _configuredNpcIdleOwner is not null ||
            _npcFacingOwner is not null || !NativePresentation || Dead || !Visible || !IsVisibleInTree() ||
            !IsInsideTree() || IsQueuedForDeletion() || _trainingPlayback || SourceSkillHoldsAnimation ||
            _predictedMotion is not null || _snapshotMotion is not null ||
            _newConfiguredCombatLife != life || life <= 0 || revision <= 0 ||
            _overheadHealth?.State is not { HasValue: true } hp || hp.EntityId != EntityId ||
            hp.Generation != life || hp.Revision != revision || hp.Hp <= 0 ||
            !(HasConfiguredRetainedBody() || AllowsConfiguredWulaiFallback()) ||
            !GodotObject.IsInstanceValid(_facing) || !IsAncestorOf(_facing) ||
            !double.IsFinite(directionX) || !double.IsFinite(directionZ) ||
            !double.IsFinite(norm) || Math.Abs(norm - 1) > 1e-6)
            return false;
        // Server ground (X,Z) becomes Godot (X,-Z); existing rendered -Z forward.
        // Preserve source hurt/death playback owner and action timer exactly.
        _desiredHeading = Mathf.Atan2(-(float)directionX, (float)directionZ);
        return true;
    }
}
