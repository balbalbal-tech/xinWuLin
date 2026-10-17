using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost;

// The original request has no RPC sequence. OperationId is a NEW server-owned
// audit identity for an actually accepted use; it is never an inferred wire SN.
internal sealed record MobileHpMedicineUseReceipt(
    [property:JsonRequired] long Sequence,
    [property:JsonRequired] string OperationId,
    [property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] long InstanceId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] int QuantityBefore,
    [property:JsonRequired] int QuantityAfter,
    [property:JsonRequired] int HpBefore,
    [property:JsonRequired] int MaxHp,
    [property:JsonRequired] int HpAfter,
    [property:JsonRequired] long CooldownUntilMs,
    [property:JsonRequired] int AppliedCooldown,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long MetricRevision);

internal sealed record StoredMobileHpMedicine(
    [property:JsonRequired] string Policy,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] string SourceSha256,
    [property:JsonRequired] string ProfileSha256,
    [property:JsonRequired] int SourceGrade,
    [property:JsonRequired] MobileMedicineGrantReceipt Grant,
    [property:JsonRequired] IReadOnlyList<MobileHpMedicineUseReceipt> Uses);
