namespace Jianxia2.Client.Networking.MobileBootstrap;

// Proof for an actual remote193, never a fabricated Hero188/owner receipt.
// A later same-Pump death of this exact target creation does not veto its cast.
public static class MobileRemoteFuhuChantAdmission
{
    public static bool IsCurrent(MobileBootstrapClient owner, MobileRemoteCombatEvent receipt,
        uint casterId, uint targetId, long scopeEpoch, long cast, long sequence, bool casterDead)
        => !casterDead && owner.CanUseRemoteCombatFuhuPreview && owner.CurrentRemoteCombatEvent(receipt) &&
            receipt.Kind == MobileRemoteCombatEventKind.Chant && receipt.DisplaySkillId == 11046 &&
            receipt.Sequence > 0 && receipt.Sequence == sequence && receipt.CastId == cast && cast == sequence &&
            receipt.CastSerial != 0 && receipt.CastInstance != 0 && receipt.ScopeEpoch == scopeEpoch &&
            receipt.Caster.Guid != owner.HeroGuid && receipt.Caster.Guid.Uid == casterId && receipt.Target.Guid.Uid == targetId &&
            owner.RemoteCombatEvents.Any(actual => ReferenceEquals(actual, receipt));
}
