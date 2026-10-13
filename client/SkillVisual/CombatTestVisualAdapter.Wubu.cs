using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Wubu;

namespace Jianxia2.Client.SkillVisual;

internal partial class CombatTestVisualAdapter
{
    private WubuHitEffect? _wubuHit;
    private long _wubuHitOwner;
    private (long Id, int Generation)? _wubuHitTarget;
    private ActorView? _wubuHitActor;
    internal WubuHitEffect? WubuHitForInspection => _wubuHit;
    internal int WubuHitVisibleCount => _wubuHit is not null && GodotObject.IsInstanceValid(_wubuHit) && !_wubuHit.Finished ? _wubuHit.VisibleCount : 0;

    private bool ShowWubuHit(PendingZhanmo pending)
    {
        // Shared original sfx_ks_hit:2360@500ms and2328@566ms; Saved receipts admitted first.
        // Damage/operation/skill/life are checked again here; Miss never creates Hit.
        var damage = pending.Batch.Events.SingleOrDefault(e => e.Kind == "Damage");
        var hurt = pending.Batch.Events.SingleOrDefault(e => e.Kind == "Hurt");
        if (damage is not { Damage: > 0 } || hurt is null ||
            damage.OperationId != pending.Batch.OperationId || hurt.OperationId != damage.OperationId ||
            pending.Batch.SkillId is not (2360 or 2328) || damage.SkillId != pending.Batch.SkillId || hurt.SkillId != pending.Batch.SkillId ||
            damage.TargetId != pending.Batch.TargetId || hurt.TargetId != damage.TargetId ||
            damage.TargetGeneration != pending.TargetGeneration || hurt.TargetGeneration != damage.TargetGeneration ||
            !Valid(pending.Caster) || pending.Caster.Dead || !Valid(pending.Target) || pending.Target.Dead)
            return false;
        FlushWubuHit();
        var data = WubuHitSourceData.Load(); // Do not allocate an ownerless node if parsing fails.
        var effect = new WubuHitEffect(); AddChild(effect);
        _wubuHit = effect; _wubuHitOwner = pending.Owner;
        _wubuHitTarget = (pending.Batch.TargetId, pending.TargetGeneration); _wubuHitActor = pending.Target;
        try
        {
            uint seed = unchecked((uint)pending.Batch.FirstEventId ^ (uint)pending.Batch.TargetId ^ (uint)pending.TargetGeneration);
            effect.Initialize(data, pending.Target, pending.Owner, seed);
            // A coarse frame can cross the selected original effect stage. Start at the actual visual-clock remainder,
            // never advance the new Hit by the whole pre-impact delta a second time.
            double feedbackTime = pending.Batch.SkillId == 2328 ? .566 : .5;
            double remainder = Math.Max(0, (_zhanmo?.Age ?? feedbackTime) - feedbackTime);
            if (remainder > 0) effect.Advance(pending.Owner, remainder);
            return true;
        }
        catch { FlushWubuHit(); throw; }
    }
    private void AdvanceWubuHit(double delta)
    {
        if (_wubuHit is null) return;
        if (!GodotObject.IsInstanceValid(_wubuHit) || _wubuHit.IsQueuedForDeletion() || _wubuHit.Finished)
        { _wubuHit = null; _wubuHitTarget = null; _wubuHitActor = null; _wubuHitOwner = 0; return; }
        if (_wubuHitTarget is not { } life || !_targets.TryGetValue(life, out var actor) ||
            !ReferenceEquals(actor, _wubuHitActor) || !Valid(actor) || _caster is null || !Valid(_caster) || _caster.Dead)
        { FlushWubuHit(); return; }
        // The same accepted lethal target may finish its Hit; a new life is never adopted.
        _wubuHit.Advance(_wubuHitOwner, delta);
    }
    private void FlushWubuHit()
    {
        var effect = _wubuHit; long owner = _wubuHitOwner;
        _wubuHit = null; _wubuHitOwner = 0; _wubuHitTarget = null; _wubuHitActor = null;
        if (effect is not null && GodotObject.IsInstanceValid(effect)) effect.Retire(owner);
    }
    private void RetireWubuHitTarget(long id, int generation)
    { if (_wubuHitTarget == (id, generation)) FlushWubuHit(); }
}
