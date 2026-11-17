using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _tumoVisualOwner;
    private MobileBootstrapViewBinding? _tumoVisualBinding;
    private TumoDemoReceiptPresentation? _tumoVisual;
    private TumoDemoVisualIdentity? _tumoVisualIdentity;
    private long _tumoVisualLastEvent, _tumoVisualRoot;
    private OriginalTargetSelection? _tumoTargetMarker;
    private ActorView? _tumoIdleHeadingActor;
    private object? _tumoIdleHeadingToken;
    private void ClearMobileTumoIdleHeading()
    {
        if (_tumoIdleHeadingActor is { } actor && GodotObject.IsInstanceValid(actor) && _tumoIdleHeadingToken is { } token)
            actor.ClearMobileBladeIdleHeading(token);
        _tumoIdleHeadingActor = null; _tumoIdleHeadingToken = null;
    }
    internal string MobileTumoDemoVisualDiagnostic { get; private set; } = "inactive";
    internal void ClearMobileTumoDemoVisual()
    { ClearMobileWuxiangObserverVisual(); ClearMobileWuxiangVisual(); ClearMobileSelfSupportVisual(); ClearMobileTumoOwnerVisual(); ClearMobileBladeObserverVisual(); ClearMobileBladeEnemyCombat(); }
    private void ClearMobileTumoOwnerVisual()
    {
        ClearMobileTumoIdleHeading(); ClearMobileBladeRootNumbers(); ClearMobileRootWubuImpact();
        if (_tumoVisual is { } visual && GodotObject.IsInstanceValid(visual))
        { visual.Retire(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        _tumoVisual = null; _tumoVisualBinding = null; _tumoVisualIdentity = null; _tumoVisualRoot = 0;
        MobileTumoDemoVisualDiagnostic = "retired";
    }
    internal void ProcessMobileTumoDemo(MobileBootstrapClient owner)
    {
        AdvanceMobileRootWubuImpact(owner);
        ProcessMobileWuxiangObserver(owner);
        ProcessMobileWuxiangVisual(owner);
        ProcessMobileSelfSupportVisual(owner);
        ProcessMobileBladeObserver(owner);
        ProcessMobileBladeEnemyCombat(owner);
        if (!ReferenceEquals(_tumoVisualOwner, owner))
        { ClearMobileTumoOwnerVisual(); _tumoVisualOwner = owner; _tumoVisualLastEvent = 0; }
        if (!(owner.CanUseBladeActionDemo || owner.CanUseBladeRootCombat || owner.CanUseBladeRootField || owner.CanUseBladeRootEndurance) || !HeroReady || _player is null || _player.Dead || _held is null ||
            _mobileBinding is not { } binding || !MobileCurrent(binding) || binding.ScopeEpoch != owner.ScopeEpoch ||
            owner.Presentation.Hero is not { } hero || hero.Guid != binding.HeroGuid || owner.OrdinaryScope is not { } scope ||
            ordinaryObjects is null || !ReferenceEquals(ordinaryObjects.Scope, scope))
        { ClearMobileTumoOwnerVisual(); return; }
        if (_tumoVisualBinding is not null && _tumoVisualBinding != binding) ClearMobileTumoOwnerVisual();
        foreach (var receipt in owner.TumoDemoEvents)
        {
            if (receipt.Sequence <= _tumoVisualLastEvent) continue;
            _tumoVisualLastEvent = receipt.Sequence; // A missing actor/asset cannot replay this receipt later.
            if (receipt.ScopeEpoch != binding.ScopeEpoch || receipt.CasterGuid != hero.Guid ||
                !ReferenceEquals(receipt.CasterCreation, hero) || receipt.CastSerial == 0 || receipt.CastInstance == 0) continue;
            if (receipt.RootCombat != (owner.CanUseBladeRootCombat || owner.CanUseBladeRootField || owner.CanUseBladeRootEndurance)) continue;
            if (receipt.Kind == MobileTumoDemoEventKind.Hurt)
            { ObserveMobileBladeRootHurt(owner, binding, receipt); continue; }
            var identity = new TumoDemoVisualIdentity(scope, hero, receipt.TargetCreation, receipt.CastSerial, receipt.CastInstance, receipt.Definition, receipt.RootCombat);
            if (receipt.Kind == MobileTumoDemoEventKind.Chant)
            {
                if (!scope.Current(receipt.Target) || !ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) ||
                    ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is null)
                { MobileTumoDemoVisualDiagnostic = "actual193_current_target_actor_unavailable"; continue; }
                var direction = receipt.Direction;
                if (!float.IsFinite(direction.X) || !float.IsFinite(direction.Z) || direction.Y != 0 || direction.X == 0 && direction.Z == 0)
                { MobileTumoDemoVisualDiagnostic = "actual193_direction_unavailable"; continue; }
                if (_tumoVisual is null || !GodotObject.IsInstanceValid(_tumoVisual) || _tumoVisual.IsQueuedForDeletion())
                { _tumoVisual = new TumoDemoReceiptPresentation(); _held.AddChild(_tumoVisual); }
                if (!_tumoVisual.BindAccepted188(receipt.Sequence, identity, _player))
                { MobileTumoDemoVisualDiagnostic = "actual193_visual_owner_rejected"; continue; }
                _tumoVisualBinding = binding; _tumoVisualRoot = receipt.Sequence; _tumoVisualIdentity = identity;
                ClearMobileTumoIdleHeading();
                _tumoIdleHeadingActor = _player; _tumoIdleHeadingToken = new object();
                _player.SetMobileBladeIdleHeading(_tumoIdleHeadingToken, Mathf.RadToDeg(Mathf.Atan2(direction.X, direction.Z)));
            }
            if (_tumoVisualIdentity is not { } held || _tumoVisual is null || !GodotObject.IsInstanceValid(_tumoVisual) ||
                !ReferenceEquals(held.Scope, scope) || !ReferenceEquals(held.CasterCreation, hero) ||
                !ReferenceEquals(held.TargetCreation, receipt.TargetCreation) || held.Serial != receipt.CastSerial || held.Instance != receipt.CastInstance || !Equals(held.Definition, receipt.Definition))
                continue;
            ushort opcode = receipt.Kind switch
            { MobileTumoDemoEventKind.Chant => 193, MobileTumoDemoEventKind.Channel => 194, MobileTumoDemoEventKind.Cast => 195, MobileTumoDemoEventKind.Stop => 197, _ => 0 };
            _tumoVisual.Observe(_tumoVisualRoot, identity, receipt.Sequence, opcode, checked((int)receipt.AnimationTime), receipt.IsCanceled, receipt.TargetPosition);
            MobileTumoDemoVisualDiagnostic = _tumoVisual.Diagnostic;
            if (receipt.Kind == MobileTumoDemoEventKind.Stop)
            { _tumoVisualIdentity = null; _tumoVisualRoot = 0; }
            // Matching Hero197 retires animation only. No packet-position/smooth branch.
        }
    }
    internal void ClearMobileTumoDemoTarget()
    { if (_tumoTargetMarker is { } marker && GodotObject.IsInstanceValid(marker)) marker.Clear(); }
    internal void SyncMobileTumoDemoTarget(New_OrdinaryRenderScope scope, New_OrdinaryObject entry, object selectionIdentity)
    {
        if (!HeroReady || ordinaryObjects is null || !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(entry) ||
            ordinaryObjects.CurrentCombatActor(entry, entry.CreationIdentity) is not { Dead: false } actor || entry.Snapshot().Body.Unit.IsDead)
        { ClearMobileTumoDemoTarget(); return; }
        if (_tumoTargetMarker is null || !GodotObject.IsInstanceValid(_tumoTargetMarker) || _tumoTargetMarker.IsQueuedForDeletion())
        { _tumoTargetMarker = new OriginalTargetSelection { Name = "MobileTumoTarget_sfx_ty1003" }; ordinaryObjects.AddChild(_tumoTargetMarker); }
        _tumoTargetMarker.BindLocal(selectionIdentity, actor);
    }
}
