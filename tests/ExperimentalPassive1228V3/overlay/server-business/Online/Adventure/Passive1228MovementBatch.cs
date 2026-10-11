using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Adventure;

// Host-only producer evidence. None of these delegates or records is a wire DTO.
internal sealed record Passive1228MovementAdmission(
    uint CharacterId, long OwnerToken, AdventureRouteSnapshot Before, AdventureRouteSnapshot After,
    long ActorRevision, AdventureNavigationPlan? Plan, Passive1228MovementAdmissionSource Source);
internal sealed record Passive1228MovementAdvance(
    Vec3 Waypoint, AdventurePosition From, AdventureNavigationStep Result,
    double BudgetBefore, double DistanceUsed);
internal sealed record Passive1228MovementCheckpoint(
    uint CharacterId, long OwnerToken, AdventureRouteSnapshot Before, AdventureRouteSnapshot After,
    AdventurePosition BeforePosition, AdventurePosition AfterPosition,
    Passive1228MovementSource Source, IReadOnlyList<Passive1228MovementAdvance> ActualSteps);
internal sealed record Passive1228CapacityStop(
    uint CharacterId,long OwnerToken,AdventureRouteSnapshot Before,AdventureRouteSnapshot After,
    Passive1228CapacityStopSource Source);
internal sealed record Passive1228MovementBatch(
    IReadOnlyList<Passive1228MovementAdmission> Admissions,
    IReadOnlyList<Passive1228MovementCheckpoint> Checkpoints,
    Action<OnlineState> ApplyCandidate, Action Validate, Action Publish,
    IReadOnlyList<Passive1228CapacityStop> CapacityStops);
