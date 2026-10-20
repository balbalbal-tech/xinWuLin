using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.World;
using Jianxia2.Shared;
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

        // Do not maintain a second per-skill allowlist here. The admitted exact
        // root descriptor owns routing; the receipt controller owns source FX,
        // silent-source behavior, ordinal/replay gates and creation-bound tails.
        var identity = new TumoDemoVisualIdentity(owner.OrdinaryScope!, receipt.CasterCreation, receipt.TargetCreation,
            receipt.CastSerial, receipt.CastInstance, receipt.Definition, receipt.RootCombat);
        ForwardMobileBladeRootConfirmedDamage(receipt.SkillId, _tumoVisual, _tumoVisualRoot, identity,
            receipt.Sequence, receipt.AttackResult, receipt.Damage, target, () =>
                MobileCurrent(binding) && owner.CurrentBladeRootCombatEvent(receipt) &&
                ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Target, receipt.TargetCreation), target),
            receipt.ImpactOrdinal, out _);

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
    // The production owner path above is the only dispatcher. A true return
    // means forwarded, NOT damage acceptance or a visible effect. The controller
    // independently rejects stale/duplicate/zero/miss events and intentionally
    // has no effect for source-empty roots. Tests exercise this exact seam rather
    // than bypassing it by calling ObserveConfirmedDamage directly.
    internal static bool ForwardMobileBladeRootConfirmedDamage(uint skillId, TumoDemoReceiptPresentation? visual,
        long root, TumoDemoVisualIdentity identity, long sequence, int attackResult, long damage,
        ActorView target, Func<bool> targetCurrent, int ordinal, out bool presented)
    {
        presented = false;
        if (identity is not { RootCombat: true, Definition: { } definition } ||
            definition.DisplaySkillId != skillId ||
            !(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition) ||
              MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition)) ||
            visual is null || !GodotObject.IsInstanceValid(visual) || visual.IsQueuedForDeletion())
            return false;
        presented = visual.ObserveConfirmedDamage(root, identity, sequence, attackResult, damage, target, targetCurrent, ordinal);
        return true;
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
