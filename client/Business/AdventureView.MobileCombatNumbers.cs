using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    private MobileCombatNumbers? _mobileCombatNumbers;
    private MobileCombatNumbers? CurrentMobileCombatNumbers()
    {
        if (_held is null) return null;
        if (_mobileCombatNumbers is { } old && GodotObject.IsInstanceValid(old) && !old.IsQueuedForDeletion() &&
            ReferenceEquals(old.GetParent(), _held)) return old;
        _mobileCombatNumbers = new MobileCombatNumbers(); _held.AddChild(_mobileCombatNumbers); return _mobileCombatNumbers;
    }
    private void ObserveMobileCombatNumber(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt)
    {
        if (receipt.Kind != MobileCombatPracticeEventKind.Hurt || _mobileBinding is not { } binding ||
            !MobileCurrent(binding) || !MobileCombatNumberAdmission.Current(owner, receipt) || receipt.ScopeEpoch != binding.ScopeEpoch ||
            owner.Presentation.Hero is not { } hero || hero.Guid != receipt.CasterGuid ||
            owner.OrdinaryScope is not { } scope || ordinaryObjects is null ||
            !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(receipt.Target) ||
            !ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) ||
            receipt.Target.RefreshCount != receipt.TargetRefreshCount ||
            ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } actor) return;
        int refresh = receipt.TargetRefreshCount;
        // Current corpse is valid: authoritative171 can be processed in the same
        // Pump as lethal176. Full82/83/scope replacement can never inherit a number.
        CurrentMobileCombatNumbers()?.Observe(0, owner, binding, receipt.Sequence, actor, receipt.AttackResult, receipt.Damage, () =>
            MobileCurrent(binding) && MobileCombatNumberAdmission.Current(owner, receipt) && owner.ScopeEpoch == receipt.ScopeEpoch &&
            ReferenceEquals(owner.Presentation.Hero, hero) && ReferenceEquals(owner.OrdinaryScope, scope) &&
            scope.Current(receipt.Target) && ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) &&
            receipt.Target.RefreshCount == refresh &&
            ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Target, receipt.TargetCreation), actor));
    }
    private void ObserveRemoteCombatNumber(MobileBootstrapClient owner, MobileRemoteCombatEvent receipt)
    {
        if (receipt.Kind != MobileRemoteCombatEventKind.Hurt || _mobileBinding is not { } binding ||
            !MobileCurrent(binding) || !MobileCombatNumberAdmission.Current(owner, receipt) || ordinaryObjects is null || remotePlayers is null ||
            !ReferenceEquals(ordinaryObjects.Scope, owner.OrdinaryScope) || !ReferenceEquals(remotePlayers.Scope, owner.RemotePlayerScope) ||
            remotePlayers.CurrentRemoteCombatActor(receipt.Caster, receipt.CasterCreation) is not { } caster ||
            ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } actor) return;
        CurrentMobileCombatNumbers()?.Observe(1, owner, binding, receipt.Sequence, actor, receipt.AttackResult, receipt.Damage, () =>
            MobileCurrent(binding) && MobileCombatNumberAdmission.Current(owner, receipt) &&
            ReferenceEquals(remotePlayers?.CurrentRemoteCombatActor(receipt.Caster, receipt.CasterCreation), caster) &&
            ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Target, receipt.TargetCreation), actor));
    }
}
