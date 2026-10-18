using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Fuhu;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    private RemoteCombatUnityVisuals? _remoteCombatVisual;
    private FuhuUnityVisuals? _remoteCombatFuhuVisual;
    private MobileBootstrapClient? _remoteCombatVisualOwner;
    private MobileBootstrapViewBinding? _remoteCombatVisualBinding;
    private MobileRemoteCombatEvent? _remoteCombatVisualRoot;
    private SkillVisualFence _remoteCombatFence;
    private long _remoteCombatVisualEpoch, _remoteCombatVisualCast;
    private bool _remoteCombatActionOpen;
    internal string RemoteCombatVisualDiagnostic { get; private set; } = "inactive";
    internal void ClearRemoteCombatPreview()
    {
        remotePlayers?.ClearRemoteCombatHeading();
        if (_remoteCombatVisual is { } visual && GodotObject.IsInstanceValid(visual))
        { visual.Invalidate(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        if (_remoteCombatFuhuVisual is { } fuhu && GodotObject.IsInstanceValid(fuhu))
        { fuhu.Invalidate(); fuhu.GetParent()?.RemoveChild(fuhu); fuhu.QueueFree(); }
        _remoteCombatFuhuVisual = null;
        _remoteCombatVisual = null; _remoteCombatVisualOwner = null; _remoteCombatVisualBinding = null;
        _remoteCombatVisualRoot = null; _remoteCombatVisualCast = 0; _remoteCombatActionOpen = false;
        RemoteCombatVisualDiagnostic = "retired";
    }
    private bool RemoteVisualRoom(int nodes) => (_remoteCombatVisual?.ActiveCount ?? 0) + (_remoteCombatFuhuVisual?.RemoteActiveCount ?? 0) + nodes <= LuohanUnityVisuals.MaximumActiveVisuals;
    internal void ReconcileRemoteCombatPreview(MobileBootstrapClient owner)
    {
        if (_remoteCombatVisualRoot is not { } root) return;
        if (!ReferenceEquals(owner, _remoteCombatVisualOwner) || _mobileBinding != _remoteCombatVisualBinding ||
            _mobileBinding is not { } binding || !MobileCurrent(binding) || !owner.CurrentRemoteCombatEvent(root) ||
            remotePlayers?.CurrentRemoteCombatActor(root.Caster, root.CasterCreation) is not { } actor)
        { ClearRemoteCombatPreview(); return; }
        if (_remoteCombatActionOpen) actor.SetSourceHeading(Mathf.RadToDeg(Mathf.Atan2(root.Direction.X, root.Direction.Z)));
    }
    internal void ObserveRemoteCombatEvent(MobileBootstrapClient owner, MobileRemoteCombatEvent receipt)
    {
        ObserveRemoteCombatNumber(owner, receipt); // Actual176 text survives unrelated FX load failure.
        // BusinessMain consumes first, including while either actual asset is still
        // loading. Loading completion can never replay an old action or hit.
        if (_held is null || _mobileBinding is not { } binding || !MobileCurrent(binding) ||
            !owner.CurrentRemoteCombatEvent(receipt) || remotePlayers is null || ordinaryObjects is null ||
            !ReferenceEquals(remotePlayers.Scope, owner.RemotePlayerScope) || !ReferenceEquals(ordinaryObjects.Scope, owner.OrdinaryScope) ||
            remotePlayers.CurrentRemoteCombatActor(receipt.Caster, receipt.CasterCreation) is not { } caster ||
            ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } target)
        { RemoteCombatVisualDiagnostic = "current_remote_actor_unavailable"; return; }
        try
        {
            if (receipt.Kind == MobileRemoteCombatEventKind.Chant)
            {
                if (!ReferenceEquals(owner, _remoteCombatVisualOwner) || _remoteCombatVisualBinding != binding ||
                    _remoteCombatVisualRoot is { } old && !ReferenceEquals(old.CasterCreation, receipt.CasterCreation) ||
                    _remoteCombatVisual is null || !GodotObject.IsInstanceValid(_remoteCombatVisual))
                {
                    ClearRemoteCombatPreview();
                    _remoteCombatVisualOwner = owner; _remoteCombatVisualBinding = binding;
                    _remoteCombatVisual = new RemoteCombatUnityVisuals();
                    _held.AddChild(_remoteCombatVisual);
                    _remoteCombatFence = new(receipt.Caster.Guid.Uid, checked(++_remoteCombatVisualEpoch), binding.ScopeEpoch);
                    if (!_remoteCombatVisual.Activate(_remoteCombatFence)) throw new InvalidDataException(_remoteCombatVisual.Diagnostic);
                }
                _remoteCombatVisualRoot = receipt; _remoteCombatVisualCast = receipt.CastId; _remoteCombatActionOpen = true;
                caster.SetSourceHeading(Mathf.RadToDeg(Mathf.Atan2(receipt.Direction.X, receipt.Direction.Z)));
                if (receipt.DisplaySkillId == 11046)
                {
                    if (_remoteCombatFuhuVisual is null)
                    {
                        _remoteCombatFuhuVisual = new FuhuUnityVisuals(); _held.AddChild(_remoteCombatFuhuVisual);
                        if (!_remoteCombatFuhuVisual.Activate(_remoteCombatFence)) throw new InvalidDataException(_remoteCombatFuhuVisual.Diagnostic);
                    }
                    _remoteCombatActionOpen = RemoteVisualRoom(1) && _remoteCombatFuhuVisual.PlayRemoteChant(
                        _remoteCombatFence, receipt.CastId, receipt.Sequence, caster, target, owner, receipt);
                }
                else _remoteCombatActionOpen = RemoteVisualRoom(1) && _remoteCombatVisual.PlayChant(receipt.DisplaySkillId, _remoteCombatFence, receipt.CastId, receipt.Sequence, caster);
                if (_remoteCombatActionOpen) remotePlayers.BindRemoteCombatHeading(receipt, () =>
                    ReferenceEquals(owner, _remoteCombatVisualOwner) && _remoteCombatVisualBinding == binding &&
                    _remoteCombatActionOpen && owner.CurrentRemoteCombatEvent(receipt));
                RemoteCombatVisualDiagnostic = receipt.DisplaySkillId == 11046 ? _remoteCombatFuhuVisual!.Diagnostic : _remoteCombatVisual.Diagnostic;
                return;
            }
            if (_remoteCombatVisualRoot is not { } root || _remoteCombatVisual is null ||
                receipt.DisplaySkillId != root.DisplaySkillId || receipt.CastId != _remoteCombatVisualCast || root.CastSerial != receipt.CastSerial || root.CastInstance != receipt.CastInstance ||
                !ReferenceEquals(root.CasterCreation, receipt.CasterCreation) || !ReferenceEquals(root.TargetCreation, receipt.TargetCreation)) return;
            switch (receipt.Kind)
            {
                case MobileRemoteCombatEventKind.Hurt when receipt.Damage > 0:
                    if (!RemoteVisualRoom(receipt.DisplaySkillId == 11046 ? 1 : 2))
                    { RemoteCombatVisualDiagnostic = "visual_capacity"; break; }
                    if (receipt.DisplaySkillId == 11046)
                    {
                        _remoteCombatFuhuVisual?.PlayImpact(_remoteCombatFence, receipt.CastId, receipt.Sequence, caster, target);
                        RemoteCombatVisualDiagnostic = _remoteCombatFuhuVisual?.Diagnostic ?? "remote_fuhu_chant_required";
                    }
                    else
                    {
                        _remoteCombatVisual.PlayImpact(receipt.DisplaySkillId, _remoteCombatFence, receipt.CastId, receipt.Sequence, caster, target);
                        RemoteCombatVisualDiagnostic = _remoteCombatVisual.Diagnostic;
                    }
                    break;
                case MobileRemoteCombatEventKind.Channel:
                    RemoteCombatVisualDiagnostic = "actual194_original_soundGo_empty"; break;
                case MobileRemoteCombatEventKind.Cast:
                    RemoteCombatVisualDiagnostic = "actual195_original_animIdGo_empty_no_restart"; break;
                case MobileRemoteCombatEventKind.Stop:
                    // Original SpellStop ends the casting action for either
                    // terminal kind. HealthComponent's already-confirmed hit SFX
                    // and sound are independent; actor/scope retirement still
                    // invalidates them through the existing ownership fence.
                    if (receipt.DisplaySkillId == 11046) _remoteCombatFuhuVisual?.RetireRemoteChant(_remoteCombatFence, receipt.CastId);
                    else _remoteCombatVisual.RetireChant(receipt.DisplaySkillId, receipt.CastId);
                    _remoteCombatActionOpen = false;
                    remotePlayers.ClearRemoteCombatHeading(receipt.CastId);
                    RemoteCombatVisualDiagnostic = receipt.IsCanceled ? "actual197_cancelled" : "actual197_completed"; break;
            }
        }
        catch (Exception error) when (error is InvalidDataException or InvalidOperationException or IOException)
        { ClearRemoteCombatPreview(); RemoteCombatVisualDiagnostic = "remote_original_visual_failed:" + error.Message; }
    }
}
