using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private LuohanUnityVisuals? _mobileCombatVisual;
    private MobileBootstrapClient? _mobileCombatVisualOwner;
    private MobileBootstrapViewBinding? _mobileCombatVisualBinding;
    private object? _mobileCombatVisualHero;
    private SkillVisualFence _mobileCombatVisualFence;
    private long _mobileCombatVisualEpoch, _mobileCombatVisualLastSequence, _mobileCombatCastSequence;
    internal string MobileCombatVisualDiagnostic { get; private set; } = "inactive";

    internal void ClearMobileCombatVisual()
    {
        if (_mobileCombatVisual is { } visual && GodotObject.IsInstanceValid(visual))
        { visual.Invalidate(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        _mobileCombatVisual = null; _mobileCombatVisualOwner = null; _mobileCombatVisualBinding = null;
        _mobileCombatVisualHero = null; _mobileCombatCastSequence = 0;
        MobileCombatVisualDiagnostic = "retired";
    }

    internal void ObserveMobileCombatEvent(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt)
    {
        if (!ReferenceEquals(_mobileCombatVisualOwner, owner)) _mobileCombatVisualLastSequence = 0;
        if (receipt.Sequence <= _mobileCombatVisualLastSequence) return;
        _mobileCombatVisualLastSequence = receipt.Sequence;
        // Receipt is consumed even if an exact source actor is still loading.
        if (!HeroReady || _player is null || _held is null || _mobileBinding is not { } binding ||
            !MobileCurrent(binding) || !owner.CanUseCombatPractice || owner.Presentation.Hero is not { } hero ||
            hero.Guid != receipt.CasterGuid || receipt.ScopeEpoch != binding.ScopeEpoch ||
            owner.OrdinaryScope is not { } scope || ordinaryObjects is null ||
            !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(receipt.Target) ||
            !ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) ||
            ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } target)
        { MobileCombatVisualDiagnostic = "current_source_actor_unavailable"; return; }
        if (receipt.Kind == MobileCombatPracticeEventKind.Death)
        {
            //171 and the canonical object projection own the death animation.
            // A subsequent source corpse HP1 update is not a resurrection.
            MobileCombatVisualDiagnostic = "actual171_death_snapshot_owned"; return;
        }
        if (receipt.SkillId != 11069 || _player.Dead) return;
        try
        {
            if (!ReferenceEquals(_mobileCombatVisualOwner, owner) || _mobileCombatVisualBinding != binding ||
                !ReferenceEquals(_mobileCombatVisualHero, hero) || _mobileCombatVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatVisual) || _mobileCombatVisual.IsQueuedForDeletion())
            {
                ClearMobileCombatVisual();
                _mobileCombatVisualOwner = owner; _mobileCombatVisualBinding = binding; _mobileCombatVisualHero = hero;
                _mobileCombatVisual = new LuohanUnityVisuals
                { ApplyWorldOrderCompatibility = true, ImpactPlacement = LuohanImpactPlacement.Humanoid };
                _held.AddChild(_mobileCombatVisual);
                // Local renderer lease, not a synthesized server generation.
                _mobileCombatVisualFence = new(hero.Guid.Uid, checked(++_mobileCombatVisualEpoch), binding.ScopeEpoch);
                if (!_mobileCombatVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatVisual.Diagnostic);
            }
            if (receipt.Kind == MobileCombatPracticeEventKind.Cast)
            {
                if (receipt.CastDirection is not { } direction || !float.IsFinite(direction.X) ||
                    !float.IsFinite(direction.Z) || direction.X == 0 && direction.Z == 0)
                { MobileCombatVisualDiagnostic = "actual195_heading_unavailable"; return; }
                _mobileCombatCastSequence = receipt.Sequence;
                _player.SetSourceHeading(Mathf.RadToDeg(Mathf.Atan2(direction.X, direction.Z)));
                _mobileCombatVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
            }
            else if (receipt.Kind == MobileCombatPracticeEventKind.Hurt && receipt.Damage > 0 && _mobileCombatCastSequence > 0)
            {
                // Actual176 damage alone permits the original hit and sound.
                // No animation timer, sent request or HP delta invents this event.
                _mobileCombatVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                if (!target.Dead && !receipt.Target.Snapshot().Body.Unit.IsDead)
                    target.Action("hurt", target.TrainingClipLength("hurt"));
            }
            MobileCombatVisualDiagnostic = _mobileCombatVisual.Diagnostic;
        }
        catch (Exception error)
        {
            ClearMobileCombatVisual();
            MobileCombatVisualDiagnostic = "original_combat_visual_failed:" + error.GetType().Name + ":" + error.Message;
            GD.PushWarning(MobileCombatVisualDiagnostic);
        }
    }
}
