using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual.Wubu;
using Jianxia2.Client.World;

namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private WubuHitEffect? _mobileRootWubuImpact;
    private MobileBootstrapClient? _mobileRootWubuOwner;
    private MobileBootstrapViewBinding? _mobileRootWubuBinding;
    private New_OrdinaryObject? _mobileRootWubuEntry;
    private object? _mobileRootWubuCreation;
    private ActorView? _mobileRootWubuActor;
    private long _mobileRootWubuEffectOwner;
    private ulong _mobileRootWubuLastTick;
    private bool _mobileRootWubuWarningReported;

    private void PresentMobileRootWubuImpact(MobileBootstrapClient owner, MobileBootstrapViewBinding binding,
        MobileTumoDemoEvent receipt, ActorView target)
    {
        if (!MobileWubuImpactReceiptPolicy.Admits(receipt.Definition.SourceSkillId,
                receipt.Definition.DisplaySkillId, receipt.RootCombat, receipt.Definition.Level,
                receipt.AttackResult, receipt.Damage, receipt.ImpactOrdinal) ||
            receipt.Sequence <= 0 || !MobileCurrent(binding) || binding.ScopeEpoch != receipt.ScopeEpoch ||
            !owner.CurrentBladeRootCombatEvent(receipt) || owner.OrdinaryScope is not { } scope ||
            ordinaryObjects is null || !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(receipt.Target) ||
            !ReferenceEquals(ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation), target)) return;

        ClearMobileRootWubuImpact();
        var effect = new WubuHitEffect { Name = "MobileRootWubuConfirmedHit" };
        if (_held is null || !GodotObject.IsInstanceValid(_held) || _held.IsQueuedForDeletion()) return;
        _held.AddChild(effect);
        try
        {
            effect.Initialize(WubuHitSourceData.Load(), target, receipt.Sequence,
                unchecked((uint)receipt.Sequence ^ receipt.Target.Guid.Uid ^ (uint)receipt.ImpactOrdinal));
            _mobileRootWubuImpact = effect;
            _mobileRootWubuOwner = owner; _mobileRootWubuBinding = binding;
            _mobileRootWubuEntry = receipt.Target; _mobileRootWubuCreation = receipt.TargetCreation;
            _mobileRootWubuActor = target; _mobileRootWubuEffectOwner = receipt.Sequence;
            _mobileRootWubuLastTick = Time.GetTicksMsec();
            MobileTumoDemoVisualDiagnostic = "original_Wubu_Hit1_from_confirmed176;NEW_bounded_source_render_policy";
        }
        catch (Exception error)
        {
            if (!effect.Retire(receipt.Sequence) && GodotObject.IsInstanceValid(effect) && !effect.IsQueuedForDeletion())
                effect.QueueFree();
            if (!_mobileRootWubuWarningReported)
            {
                _mobileRootWubuWarningReported = true;
                GD.PushWarning("mobile_root_wubu_confirmed_hit_unavailable:" + error.GetType().Name);
            }
        }
    }

    private void AdvanceMobileRootWubuImpact(MobileBootstrapClient owner)
    {
        if (_mobileRootWubuImpact is not { } effect) return;
        if (!GodotObject.IsInstanceValid(effect) || effect.IsQueuedForDeletion() || effect.Finished)
        { ClearMobileRootWubuImpact(); return; }
        if (!ReferenceEquals(owner, _mobileRootWubuOwner) || _mobileRootWubuBinding is not { } binding ||
            !MobileCurrent(binding) || _mobileRootWubuEntry is not { } entry || _mobileRootWubuCreation is not { } creation ||
            _mobileRootWubuActor is not { } actor || ordinaryObjects is null || owner.OrdinaryScope is not { } scope ||
            !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(entry) ||
            !ReferenceEquals(entry.CreationIdentity, creation) ||
            !ReferenceEquals(ordinaryObjects.CurrentCombatActor(entry, creation), actor))
        { ClearMobileRootWubuImpact(); return; }

        ulong now = Time.GetTicksMsec();
        if (now < _mobileRootWubuLastTick)
        { ClearMobileRootWubuImpact(); return; }
        double delta = (now - _mobileRootWubuLastTick) / 1000d;
        _mobileRootWubuLastTick = now;
        if (delta > WubuHitTimeline.MaximumDelta || !effect.Advance(_mobileRootWubuEffectOwner, delta))
            ClearMobileRootWubuImpact();
    }

    private void ClearMobileRootWubuImpact()
    {
        var effect = _mobileRootWubuImpact;
        long owner = _mobileRootWubuEffectOwner;
        _mobileRootWubuImpact = null; _mobileRootWubuOwner = null; _mobileRootWubuBinding = null;
        _mobileRootWubuEntry = null; _mobileRootWubuCreation = null; _mobileRootWubuActor = null;
        _mobileRootWubuEffectOwner = 0; _mobileRootWubuLastTick = 0;
        if (effect is not null && GodotObject.IsInstanceValid(effect)) effect.Retire(owner);
    }
}
