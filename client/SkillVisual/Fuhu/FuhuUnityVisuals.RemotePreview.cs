using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Fuhu;

public partial class FuhuUnityVisuals
{
    internal int RemoteActiveCount { get { Prune(); return _active.Count; } }
    internal bool PlayRemoteChant(SkillVisualFence fence, long cast, long sequence,
        ActorView caster, ActorView target, MobileBootstrapClient owner, MobileRemoteCombatEvent receipt)
    {
        if (!MobileRemoteFuhuChantAdmission.IsCurrent(owner, receipt, fence.CharacterId, target.EntityId,
                fence.LifecycleRevision, cast, sequence, !Valid(caster) || caster.Dead) ||
            caster.EntityId != receipt.Caster.Guid.Uid || !Valid(target) || target.ModelPath != HumanoidImpactTargets.Model)
            return Reject("remote_confirmed_chant_owner_unavailable");
        return PlayChantCore(fence, cast, sequence, caster, target, allowConfirmedCorpse: true);
    }
    internal void RetireRemoteChant(SkillVisualFence fence, long cast) => RetireChant(fence, cast);
    // Caller owns its distinct remote/owner root proof; retirement itself only
    // touches this fence's animation, never a confirmed damage-sound tail.
    internal void RetireChant(SkillVisualFence fence, long cast)
    {
        if (!_enabled || fence != _fence || cast <= 0) return;
        //197 ends the action; a prior actual176's damage sound may finish.
        foreach (var item in _active.Where(item => item.Cast == cast && item.Node is FuhuSourceAnimation).ToArray())
        { Stop(item); _active.Remove(item); }
    }
}
