using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Fuhu;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private LuohanUnityVisuals? _mobileCombatVisual;
    private JiayeUnityVisuals? _mobileCombatJiayeVisual;
    private FuhuUnityVisuals? _mobileCombatFuhuVisual;
    private MobileBootstrapClient? _mobileCombatVisualOwner;
    private MobileBootstrapViewBinding? _mobileCombatVisualBinding;
    private object? _mobileCombatVisualHero;
    private SkillVisualFence _mobileCombatVisualFence;
    private long _mobileCombatVisualEpoch, _mobileCombatVisualLastSequence, _mobileCombatCastSequence;
    private uint _mobileCombatCastDisplayId;
    private New_OrdinaryObject? _mobileCombatCastTarget;
    private object? _mobileCombatCastTargetCreation;
    internal string MobileCombatVisualDiagnostic { get; private set; } = "inactive";

    internal void ClearMobileCombatVisual()
    {
        if (_mobileCombatVisual is { } visual && GodotObject.IsInstanceValid(visual))
        { visual.Invalidate(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        if (_mobileCombatJiayeVisual is { } jiaye && GodotObject.IsInstanceValid(jiaye))
        { jiaye.Invalidate(); jiaye.GetParent()?.RemoveChild(jiaye); jiaye.QueueFree(); }
        if (_mobileCombatFuhuVisual is { } fuhu && GodotObject.IsInstanceValid(fuhu))
        { fuhu.Invalidate(); fuhu.GetParent()?.RemoveChild(fuhu); fuhu.QueueFree(); }
        _mobileCombatVisual = null; _mobileCombatJiayeVisual = null; _mobileCombatFuhuVisual = null;
        _mobileCombatVisualOwner = null; _mobileCombatVisualBinding = null;
        _mobileCombatVisualHero = null; _mobileCombatCastSequence = 0; _mobileCombatCastDisplayId = 0;
        _mobileCombatCastTarget = null; _mobileCombatCastTargetCreation = null;
        MobileCombatVisualDiagnostic = "retired";
    }

    internal void ObserveMobileCombatEvent(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt)
    {
        if (!ReferenceEquals(_mobileCombatVisualOwner, owner)) _mobileCombatVisualLastSequence = 0;
        if (receipt.Sequence <= _mobileCombatVisualLastSequence) return;
        _mobileCombatVisualLastSequence = receipt.Sequence;
        if (receipt.Kind == MobileCombatPracticeEventKind.Cast)
        {
            _mobileCombatCastSequence = 0; _mobileCombatCastDisplayId = 0;
            _mobileCombatCastTarget = null; _mobileCombatCastTargetCreation = null;
        }
        // Consume the actual event even if its exact source actor is still loading.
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
            //171 and the canonical object projection own death. CorpseHP1 never revives it.
            MobileCombatVisualDiagnostic = "actual171_death_snapshot_owned"; return;
        }
        if (receipt.SkillId is not (11069 or 11070 or 11046) || _player.Dead ||
            receipt.SkillId == 11070 && !owner.CanUseCombatSecond || receipt.SkillId == 11046 && !owner.CanUseCombatFuhu) return;
        try
        {
            if (!ReferenceEquals(_mobileCombatVisualOwner, owner) || _mobileCombatVisualBinding != binding ||
                !ReferenceEquals(_mobileCombatVisualHero, hero) || _mobileCombatVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatVisual) || _mobileCombatVisual.IsQueuedForDeletion() ||
                _mobileCombatJiayeVisual is null || !GodotObject.IsInstanceValid(_mobileCombatJiayeVisual) ||
                _mobileCombatJiayeVisual.IsQueuedForDeletion() || _mobileCombatFuhuVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatFuhuVisual) || _mobileCombatFuhuVisual.IsQueuedForDeletion())
            {
                ClearMobileCombatVisual();
                _mobileCombatVisualOwner = owner; _mobileCombatVisualBinding = binding; _mobileCombatVisualHero = hero;
                _mobileCombatVisual = new LuohanUnityVisuals
                { ApplyWorldOrderCompatibility = true, ImpactPlacement = LuohanImpactPlacement.Humanoid };
                _mobileCombatJiayeVisual = new JiayeUnityVisuals
                { ApplyWorldOrderCompatibility = true, ImpactPlacement = JiayeImpactPlacement.Humanoid };
                _mobileCombatFuhuVisual = new FuhuUnityVisuals();
                _held.AddChild(_mobileCombatVisual); _held.AddChild(_mobileCombatJiayeVisual); _held.AddChild(_mobileCombatFuhuVisual);
                // Local renderer lease, not an invented server generation.
                _mobileCombatVisualFence = new(hero.Guid.Uid, checked(++_mobileCombatVisualEpoch), binding.ScopeEpoch);
                if (!_mobileCombatVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatVisual.Diagnostic);
                if (!_mobileCombatJiayeVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatJiayeVisual.Diagnostic);
                if (!_mobileCombatFuhuVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatFuhuVisual.Diagnostic);
            }
            bool second = receipt.SkillId == 11070, fuhu = receipt.SkillId == 11046;
            if (receipt.Kind == MobileCombatPracticeEventKind.Cast)
            {
                if (receipt.CastDirection is not { } direction || !float.IsFinite(direction.X) ||
                    !float.IsFinite(direction.Z) || direction.X == 0 && direction.Z == 0)
                { MobileCombatVisualDiagnostic = "actual195_heading_unavailable"; return; }
                _mobileCombatCastSequence = receipt.Sequence;
                _mobileCombatCastDisplayId = receipt.SkillId;
                _mobileCombatCastTarget = receipt.Target; _mobileCombatCastTargetCreation = receipt.TargetCreation;
                _player.SetSourceHeading(Mathf.RadToDeg(Mathf.Atan2(direction.X, direction.Z)));
                if (fuhu) _mobileCombatFuhuVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else if (second) _mobileCombatJiayeVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
                else _mobileCombatVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
            }
            else if (receipt.Kind == MobileCombatPracticeEventKind.Hurt && receipt.Damage > 0 &&
                _mobileCombatCastSequence > 0 && _mobileCombatCastDisplayId == receipt.SkillId &&
                ReferenceEquals(_mobileCombatCastTarget, receipt.Target) &&
                ReferenceEquals(_mobileCombatCastTargetCreation, receipt.TargetCreation))
            {
                // Actual176 selects the resource family captured by actual195.
                // A newly clicked HUD slot cannot redirect a pending impact.
                if (fuhu) _mobileCombatFuhuVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else if (second) _mobileCombatJiayeVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else _mobileCombatVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                if (!target.Dead && !receipt.Target.Snapshot().Body.Unit.IsDead)
                    target.Action("hurt", target.TrainingClipLength("hurt"));
            }
            MobileCombatVisualDiagnostic = fuhu ? _mobileCombatFuhuVisual.Diagnostic : second ? _mobileCombatJiayeVisual.Diagnostic : _mobileCombatVisual.Diagnostic;
        }
        catch (Exception error)
        {
            ClearMobileCombatVisual();
            MobileCombatVisualDiagnostic = "original_combat_visual_failed:" + error.GetType().Name + ":" + error.Message;
            GD.PushWarning(MobileCombatVisualDiagnostic);
        }
    }
}
