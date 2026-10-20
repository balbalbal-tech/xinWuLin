using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _bladeObserverVisualOwner;
    private MobileBootstrapViewBinding? _bladeObserverBinding;
    private MobileBladeObserverEvent? _bladeObserverVisualSeed;
    private TumoDemoReceiptPresentation? _bladeObserverVisual;
    private TumoDemoVisualIdentity? _bladeObserverIdentity;
    private MobileCombatNumbers? _bladeObserverNumbers;
    private long _bladeObserverCursor, _bladeObserverVisualId;
    internal string BladeObserverVisualDiagnostic { get; private set; } = "inactive";
    private void ClearMobileBladeObserverVisual()
    {
        if (_bladeObserverVisual is { } visual && GodotObject.IsInstanceValid(visual))
        { visual.Retire(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        if (_bladeObserverNumbers is { } numbers && GodotObject.IsInstanceValid(numbers))
        { numbers.GetParent()?.RemoveChild(numbers); numbers.QueueFree(); }
        _bladeObserverVisual = null; _bladeObserverNumbers = null; _bladeObserverVisualSeed = null;
        _bladeObserverIdentity = null; _bladeObserverBinding = null; _bladeObserverVisualId = 0;
        BladeObserverVisualDiagnostic = "retired";
    }
    private void ProcessMobileBladeObserver(MobileBootstrapClient owner)
    {
        if (!ReferenceEquals(owner, _bladeObserverVisualOwner))
        { ClearMobileBladeObserverVisual(); _bladeObserverVisualOwner = owner; _bladeObserverCursor = 0; }
        if (!owner.CanUseBladeObserver || _held is null || _mobileBinding is not { } binding || !MobileCurrent(binding) ||
            remotePlayers is null || ordinaryObjects is null || !ReferenceEquals(remotePlayers.Scope, owner.RemotePlayerScope) ||
            !ReferenceEquals(ordinaryObjects.Scope, owner.OrdinaryScope))
        { ClearMobileBladeObserverVisual(); return; }
        if (_bladeObserverBinding is not null && _bladeObserverBinding != binding ||
            _bladeObserverVisualSeed is { } previous && !owner.CurrentBladeObserverEvent(previous)) ClearMobileBladeObserverVisual();
        foreach (var receipt in owner.BladeObserverEvents)
        {
            if (receipt.Sequence <= _bladeObserverCursor) continue;
            _bladeObserverCursor = receipt.Sequence; // Loading a missing actor later never replays a receipt.
            if (!owner.CurrentBladeObserverEvent(receipt) ||
                remotePlayers.CurrentRemoteCombatActor(receipt.Caster, receipt.CasterCreation) is not { } caster ||
                ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } target) continue;
            var identity = new TumoDemoVisualIdentity(owner.RemotePlayerScope!, receipt.CasterCreation, receipt.TargetCreation,
                receipt.Start.CastSerial, receipt.Start.CastInstance, receipt.Start.Definition, true);
            if (receipt.Kind == MobileTumoDemoEventKind.Chant)
            {
                if (_bladeObserverVisual is null || !GodotObject.IsInstanceValid(_bladeObserverVisual) || _bladeObserverVisual.IsQueuedForDeletion())
                    _bladeObserverVisual = new TumoDemoReceiptPresentation();
                if (_bladeObserverVisual.GetParent() is null) _held.AddChild(_bladeObserverVisual);
                if (!_bladeObserverVisual.BindObservedRoot(receipt.Sequence, identity, caster))
                { BladeObserverVisualDiagnostic = "public_root_visual_rejected"; continue; }
                _bladeObserverBinding = binding; _bladeObserverVisualSeed = receipt;
                _bladeObserverIdentity = identity; _bladeObserverVisualId = receipt.Sequence;
            }
            if (receipt.Kind == MobileTumoDemoEventKind.Hurt)
            {
                if (_bladeObserverNumbers is null || !GodotObject.IsInstanceValid(_bladeObserverNumbers) || _bladeObserverNumbers.IsQueuedForDeletion())
                    _bladeObserverNumbers = new MobileCombatNumbers();
                if (_bladeObserverNumbers.GetParent() is null) _held.AddChild(_bladeObserverNumbers);
                bool Current() => MobileCurrent(binding) && owner.CurrentBladeObserverEvent(receipt) &&
                    ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Target, receipt.TargetCreation), target);
                _bladeObserverNumbers.Observe(0, owner, binding, receipt.Sequence, target, receipt.AttackResult, receipt.Damage, Current);
                if (_bladeObserverVisual is { } impactVisual && _bladeObserverIdentity is not null &&
                    _bladeObserverVisualSeed?.Start.PublicationId == receipt.Start.PublicationId)
                    impactVisual.ObserveConfirmedDamage(_bladeObserverVisualId, identity, receipt.Sequence, receipt.AttackResult,
                        receipt.Damage, target, Current, receipt.ImpactOrdinal);
                if (receipt.Damage > 0 && receipt.FinalHp > 0 && !target.Dead && !receipt.Target.Snapshot().Body.Unit.IsDead)
                    {
                    try { PlayMobileBladeRootLivingHurt(target, receipt.Damage, receipt.FinalHp, false); }
                    catch (Exception error) { BladeObserverVisualDiagnostic = "confirmed_hurt_resource_unavailable:" + error.GetType().Name; }
                }
                continue; // Original85/171, not this receipt, own HP/death.
            }
            if (_bladeObserverVisual is not { } active || _bladeObserverIdentity is null ||
                _bladeObserverVisualSeed?.Start.PublicationId != receipt.Start.PublicationId) continue;
            ushort opcode = receipt.Kind switch { MobileTumoDemoEventKind.Chant => 193, MobileTumoDemoEventKind.Channel => 194,
                MobileTumoDemoEventKind.Cast => 195, MobileTumoDemoEventKind.Stop => 197, _ => 0 };
            active.Observe(_bladeObserverVisualId, identity, receipt.Sequence, opcode, checked((int)receipt.AnimationTime), receipt.IsCanceled, receipt.TargetPosition);
            BladeObserverVisualDiagnostic = active.Diagnostic;
            if (receipt.Kind == MobileTumoDemoEventKind.Stop) _bladeObserverIdentity = null;
            // Normal197 retires this action; its already-confirmed Hit/audio tail
            // remains owned by the exact caster and target creations until expiry.
        }
    }
}
