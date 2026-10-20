using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Wuxiang;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _wuxiangObserverVisualOwner;
    private MobileBootstrapViewBinding? _wuxiangObserverVisualBinding;
    private MobileWuxiangObserverEvent? _wuxiangObserverVisualSeed;
    private WuxiangReceiptPresentation? _wuxiangObserverVisual;
    private long _wuxiangObserverVisualCursor;
    internal string WuxiangObserverVisualDiagnostic { get; private set; } = "inactive";
    private void ClearMobileWuxiangObserverVisual()
    {
        if (_wuxiangObserverVisual is {} visual && GodotObject.IsInstanceValid(visual))
        { visual.Retire(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        _wuxiangObserverVisual = null; _wuxiangObserverVisualSeed = null; _wuxiangObserverVisualBinding = null;
        WuxiangObserverVisualDiagnostic = "retired";
    }
    private void ProcessMobileWuxiangObserver(MobileBootstrapClient owner)
    {
        if (!ReferenceEquals(owner, _wuxiangObserverVisualOwner))
        { ClearMobileWuxiangObserverVisual(); _wuxiangObserverVisualOwner = owner; _wuxiangObserverVisualCursor = 0; }
        if (!owner.CanUseWuxiangObserver || _held is null || _mobileBinding is not {} binding || !MobileCurrent(binding) ||
            remotePlayers is null || !ReferenceEquals(remotePlayers.Scope, owner.RemotePlayerScope))
        { ClearMobileWuxiangObserverVisual(); return; }
        if (_wuxiangObserverVisualBinding is not null && _wuxiangObserverVisualBinding != binding ||
            _wuxiangObserverVisualSeed is {} old && !owner.CurrentWuxiangObserverEvent(old)) ClearMobileWuxiangObserverVisual();
        foreach (var e in owner.WuxiangObserverEvents)
        {
            if (e.Sequence <= _wuxiangObserverVisualCursor) continue;
            _wuxiangObserverVisualCursor = e.Sequence; // Missing actor never receives delayed replay.
            if (!owner.CurrentWuxiangObserverEvent(e) || remotePlayers.CurrentRemoteCombatActor(e.Caster, e.Creation) is not {} actor) continue;
            if (e.Opcode == 193)
            {
                ClearMobileWuxiangObserverVisual();
                _wuxiangObserverVisual = new WuxiangReceiptPresentation(); _held.AddChild(_wuxiangObserverVisual);
                _wuxiangObserverVisualSeed = e; _wuxiangObserverVisualBinding = binding;
            }
            if (_wuxiangObserverVisual is not {} active || _wuxiangObserverVisualSeed?.Start.PublicationId != e.Start.PublicationId) continue;
            // Reuse only the validated source renderer. The identity object is
            // this remote creation, never the observer's own Hero or request.
            active.Observe(new(e.Sequence, e.ScopeEpoch, e.Creation, e.Caster.Guid, e.Start.CastSerial, e.Start.CastInstance, e.Opcode, e.Cancelled), actor);
            WuxiangObserverVisualDiagnostic = active.Diagnostic;
        }
    }
}
