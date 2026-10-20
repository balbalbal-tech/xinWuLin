using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileCombatNumbers? _bladeRootNumbers;
    private bool _bladeRootWubuGapReported, _bladeRootHurtGapReported;
    private void ClearMobileBladeRootNumbers()
    {
        if (_bladeRootNumbers is { } numbers && GodotObject.IsInstanceValid(numbers))
        { numbers.GetParent()?.RemoveChild(numbers); numbers.QueueFree(); }
        _bladeRootNumbers = null;
    }

    private void ObserveMobileBladeRootHurt(MobileBootstrapClient owner, MobileBootstrapViewBinding binding, MobileTumoDemoEvent receipt)
    {
        if (_held is null || !MobileCurrent(binding) || !owner.CurrentBladeRootCombatEvent(receipt) ||
            binding.ScopeEpoch != receipt.ScopeEpoch || ordinaryObjects is null ||
            !ReferenceEquals(ordinaryObjects.Scope, owner.OrdinaryScope) ||
            ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } target) return;
        if (_bladeRootNumbers is null || !GodotObject.IsInstanceValid(_bladeRootNumbers) || _bladeRootNumbers.IsQueuedForDeletion())
        { _bladeRootNumbers = new MobileCombatNumbers(); _held.AddChild(_bladeRootNumbers); }
        // Own bounded queue/cursor reuses the original BattleTip style. An equal
        // number from another actual event is not merged. Current corpses are valid.
        _bladeRootNumbers.Observe(0, owner, binding, receipt.Sequence, target, receipt.AttackResult, receipt.Damage, () =>
            MobileCurrent(binding) && owner.CurrentBladeRootCombatEvent(receipt) &&
            ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Target, receipt.TargetCreation), target));

        // Original basic yjpfqB, wcgfB/dmwjB or Luohan mesh/lhq requires this admitted actual176.
        // Current corpses remain valid; the closure retires the sound on83/new creation.
        if (receipt.SkillId is (11001 or 11017 or 11277 or 11041 or 11038 or 11069 or 11070 or 11072 or 11073 or 11075 or 11046) && _tumoVisual is { } visual && GodotObject.IsInstanceValid(visual) && !visual.IsQueuedForDeletion())
        {
            var identity = new TumoDemoVisualIdentity(owner.OrdinaryScope!, receipt.CasterCreation, receipt.TargetCreation,
                receipt.CastSerial, receipt.CastInstance, receipt.Definition, receipt.RootCombat);
            visual.ObserveConfirmedDamage(_tumoVisualRoot, identity, receipt.Sequence, receipt.AttackResult, receipt.Damage, target, () =>
                MobileCurrent(binding) && owner.CurrentBladeRootCombatEvent(receipt) &&
                ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Target, receipt.TargetCreation), target), receipt.ImpactOrdinal);
        }

        if (receipt.Damage <= 0) return;
        if (receipt.FinalHp > 0 && !target.Dead && !receipt.Target.Snapshot().Body.Unit.IsDead)
        {
            try { PlayMobileBladeRootLivingHurt(target, receipt.Damage, receipt.FinalHp, receipt.Target.Snapshot().Body.Unit.IsDead); }
            catch (Exception error) when (error is InvalidDataException or InvalidOperationException)
            { if (!_bladeRootHurtGapReported) { _bladeRootHurtGapReported = true; GD.PushWarning("blade_root_actual176_hurt_clip_unavailable:" + error.GetType().Name); } }
        }
        // Tumo1038 has no originalHit. Wubu's legacy renderer uses a documented
        // NEW origin fallback for3 null-Sprite layers; do not claim that as sourceFX.
        if (receipt.SkillId == 11027 && !_bladeRootWubuGapReported)
        {
            _bladeRootWubuGapReported = true;
            GD.PushWarning("BladeRootCombat11027/sfx_ks_hit：Shape19 Sprite未绑定，原null发射语义未恢复；真实伤害数字照常显示。");
        }
    }
    // This seam receives only an admitted actual176 from the caller above. It is
    // also exercised with synthetic receipts by the narrow original-node probe.
    internal static bool PlayMobileBladeRootLivingHurt(ActorView target, long damage, long finalHp, bool entryDead)
    {
        if (damage <= 0 || finalHp <= 0 || entryDead || target.Dead) return false;
        if (!GodotObject.IsInstanceValid(target) || !target.IsInsideTree() || target.IsQueuedForDeletion() ||
            !target.NativePresentation || target.ModelPath != MobileBootstrapAssets.CombatHumanoidModel ||
            target.TrainingClipTrackCount("hurt") == 0)
            throw new InvalidDataException("blade_root_original_hurt_actor_unavailable");
        target.ReplayMobileBladeRootHurt();
        return true;
    }

}
