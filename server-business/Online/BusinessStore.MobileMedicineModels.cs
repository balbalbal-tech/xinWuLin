using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost;

internal sealed record MobileMedicineGrantReceipt(
    [property:JsonRequired] string OperationId,
    [property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] MobilePracticeSupplyContact Contact,
    [property:JsonRequired] long InstanceId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] int InventorySlot,
    [property:JsonRequired] uint WireSlot,
    [property:JsonRequired] uint WireGuid,
    [property:JsonRequired] int Quantity,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long MetricRevision);

// The original request has no RPC sequence. OperationId is a NEW server-owned
// audit identity for an actually accepted use; it is never an inferred wire SN.
internal sealed record MobileMedicineUseReceipt(
    [property:JsonRequired] long Sequence,
    [property:JsonRequired] string OperationId,
    [property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] long InstanceId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] int QuantityBefore,
    [property:JsonRequired] int QuantityAfter,
    [property:JsonRequired] int MpBefore,
    [property:JsonRequired] int MaxMp,
    [property:JsonRequired] int MpAfter,
    [property:JsonRequired] long CooldownUntilMs,
    [property:JsonRequired] int AppliedCooldown,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long MetricRevision);

internal sealed record StoredMobileMedicine(
    [property:JsonRequired] string Policy,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] string SourceSha256,
    [property:JsonRequired] string ProfileSha256,
    [property:JsonRequired] int SourceGrade,
    [property:JsonRequired] MobileMedicineGrantReceipt Grant,
    [property:JsonRequired] IReadOnlyList<MobileMedicineUseReceipt> Uses);
