using System.Collections.Immutable;
using System.Text.Json.Serialization;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.All31ManualLevel.Persistence;

// NEW bounded single-owner experiment. Source item metadata is not a source drop table.
public sealed record OrdinaryGroundDecision(
    ConsumedDeath Death, long MapEpoch, uint PrototypeId, double X, double Z,
    string Kind, string? ItemKey, int Quantity, string PolicySha256, string DecisionSha256);

public sealed record OrdinaryGroundPickup(
    string OperationId, string DecisionSha256, string CharacterId, long ConnectionGeneration,
    QuestWorldPosition Position, long PlayerLifeSequence, long StoreRevision,
    string BeforeAggregateSha256, string BeforeInventorySha256, string AfterInventorySha256,
    string ReceiptSha256);

public sealed record OrdinaryGroundPartition(
    [property:JsonRequired] string Namespace,
    [property:JsonRequired] int Version,
    [property:JsonRequired] long Revision,
    [property:JsonRequired] ImmutableArray<OrdinaryGroundDecision> Decisions,
    [property:JsonRequired] ImmutableArray<OrdinaryGroundPickup> Pickups)
{
    public static OrdinaryGroundPartition Fresh => new("OrdinaryGround", 1, 0,
        ImmutableArray<OrdinaryGroundDecision>.Empty, ImmutableArray<OrdinaryGroundPickup>.Empty);
}
