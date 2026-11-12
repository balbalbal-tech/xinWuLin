namespace Jianxia2.Client.Networking.MobileBootstrap;
// Presentation proof only. It neither admits a packet nor mutates combat state.
public static class MobileCombatNumberAdmission
{
    public static bool Current(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt) =>
        receipt.Kind == MobileCombatPracticeEventKind.Hurt && owner.CanUseCombatPractice &&
        owner.CombatPracticeEvents.Any(e => ReferenceEquals(e, receipt)) &&
        receipt.ScopeEpoch == owner.ScopeEpoch && owner.Presentation.Hero?.Guid == receipt.CasterGuid &&
        owner.OrdinaryScope is { } scope && scope.Current(receipt.Target) &&
        ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) &&
        receipt.Target.RefreshCount == receipt.TargetRefreshCount;
    public static bool Current(MobileBootstrapClient owner, MobileRemoteCombatEvent receipt) =>
        receipt.Kind == MobileRemoteCombatEventKind.Hurt &&
        owner.RemoteCombatEvents.Any(e => ReferenceEquals(e, receipt)) && owner.CurrentRemoteCombatEvent(receipt);
}
