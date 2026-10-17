using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Admission for an already-confirmed195, never permission to submit a new cast.
// Current target death is deliberately not a veto: the same Pump may have applied
// its later171. View/connection watermark and visual replay/owner leases remain
// with their existing consumers; no HP, death, creation or gameplay state changes.
public static class MobileFuhuConfirmedCastAdmission
{
    public static bool IsCurrent(New_OrdinaryRenderScope scope, MobileCombatPracticeEvent receipt,
        uint casterId, long scopeEpoch, long cast, long sequence, bool casterDead)
        => !casterDead && receipt.Kind == MobileCombatPracticeEventKind.Cast && receipt.SkillId == 11046 &&
            sequence > 0 && receipt.Sequence == sequence && cast == sequence && receipt.FinalHp > 0 &&
            receipt.CastSerial != 0 && receipt.CastInstance != 0 && receipt.ScopeEpoch == scopeEpoch &&
            scope.Instance.MapId == 8 && scope.Hero == receipt.CasterGuid && casterId == receipt.CasterGuid.Uid &&
            scope.Current(receipt.Target) && ReferenceEquals(receipt.TargetCreation, receipt.Target.CreationIdentity) &&
            scope.Project(receipt.Target).Asset == OrdinaryAssetContract.Creature1183;
    // Separate actual193 admission; target life may already reflect a later
    // same-pump176/171, while its exact creation and caster lease remain current.
    public static bool IsCurrentChant(New_OrdinaryRenderScope scope, MobileCombatPracticeEvent receipt,
        uint casterId, long scopeEpoch, long cast, long sequence, bool casterDead)
        => !casterDead && receipt.Kind == MobileCombatPracticeEventKind.Chant && receipt.SkillId == 11046 &&
            sequence > 0 && receipt.Sequence == sequence && cast == sequence &&
            receipt.CastSerial != 0 && receipt.CastInstance != 0 && receipt.ScopeEpoch == scopeEpoch &&
            scope.Instance.MapId == 8 && scope.Hero == receipt.CasterGuid && casterId == receipt.CasterGuid.Uid &&
            scope.Current(receipt.Target) && ReferenceEquals(receipt.TargetCreation, receipt.Target.CreationIdentity) &&
            scope.Project(receipt.Target).Asset == OrdinaryAssetContract.Creature1183;
}
