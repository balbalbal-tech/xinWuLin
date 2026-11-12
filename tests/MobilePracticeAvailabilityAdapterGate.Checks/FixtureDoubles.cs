// Deliberate non-Host fixtures. No credentials, sockets, durable Store or real registry.
// Receipt/growth/admission boundaries FAIL CLOSED; none returns a learned/eligible success.
namespace Jianxia2.BusinessHost;
internal sealed class FixtureBoundaryException(string boundary) : NotSupportedException(boundary) {}
internal static class BoundaryProbe
{
    internal static int GrowthCalls, SkillCalls, AdmissionCalls;
    internal static void Reset() => (GrowthCalls, SkillCalls, AdmissionCalls) = (0, 0, 0);
}
internal static class MobileMetricGrowthPolicy
{
    internal const string Id = "new-mobile-task261-earned10-level1to2-v1";
    internal static bool Eligible(OnlineState state, uint id)
    { BoundaryProbe.GrowthCalls++; throw new FixtureBoundaryException("growth_validation_not_in_fixture"); }
}
internal static partial class MobilePracticeSkillPolicy
{
    private static void ValidateSkill(OnlineState state, uint id, StoredMobileMetric metric, StoredMobilePracticeSkill skill)
    { BoundaryProbe.SkillCalls++; throw new FixtureBoundaryException("receipt_graph_not_in_fixture"); }
}
internal sealed class OnlineState
{
    internal Dictionary<uint, PlayerState> AdventurePlayers { get; } = [];
    internal Dictionary<uint, StoredMobileMetric> MobileMetricRecords { get; } = [];
    internal GameplayState Gameplay { get; } = new();
    internal object? MobileEquipmentCombatWorld { get; set; }
}
internal sealed class GameplayState { internal Dictionary<uint, ActorState> Actors { get; } = []; }
internal sealed class PlayerState
{
    internal int CharacterGeneration { get; set; } = 7;
    internal int Sect { get; set; } = 0;
    internal int Route { get; set; } = 0;
    internal long Revision { get; set; } = 13;
    internal GrowthState? OrdinaryGrowth { get; set; } = new();
}
internal sealed class GrowthState { internal List<GrowthReceipt> Receipts { get; } = [new()]; }
internal sealed class GrowthReceipt { internal int Cost { get; set; } = 10; internal int TargetLevel { get; set; } = 2; }
internal sealed class ActorState
{
    internal int Generation { get; set; } = 7;
    internal int Level { get; set; } = 2;
    internal int Potential { get; set; } = 3;
    internal long Revision { get; set; } = 11;
}
internal sealed class StoredMobileMetric
{
    internal int CharacterGeneration { get; set; } = 7;
    internal long Revision { get; set; } = 17;
    internal string GrowthPolicy { get; set; } = MobileMetricGrowthPolicy.Id;
    internal StoredMobilePracticeSkill? PracticeSkill { get; set; }
}
internal sealed class StoredMobilePracticeSkill
{
    internal object? WenshuLearning { get; set; }
    internal List<CastState> Casts { get; } = [];
}
internal sealed class CastState { internal string Status { get; set; } = "pending"; internal long CooldownUntilMs { get; set; } = 100; }
internal sealed class StoreFixture
{
    internal OnlineState State { get; } = new();
    internal bool WholeTransitionUnpublished { get; set; }
}
internal sealed class NewMobileRuntimeHandle { internal long SlotGeneration { get; set; } = 19; }
internal sealed class PlayerBacking
{
    internal object PlayerLifetime { get; set; } = new();
    internal ulong PlayerAddress { get; set; } = 123;
    internal long SlotGeneration { get; set; } = 19;
}
internal sealed class NewMobileRuntimeRegistry
{
    internal PlayerBacking Backing { get; } = new();
    internal bool Current { get; set; } = true;
    internal Exception? Failure { get; set; }
    internal int CurrentChecks { get; private set; }
    internal int BackingReads { get; private set; }
    internal bool IsPlayerConnectionCurrent(NewMobileRuntimeHandle runtime, object lease, int link)
    { CurrentChecks++; if (Failure is not null) throw Failure; return Current; }
    internal PlayerBacking InspectPlayerBacking(NewMobileRuntimeHandle runtime)
    { BackingReads++; return Backing; }
}
public sealed partial class BusinessServer
{
    private readonly object _gate = new();
    private readonly StoreFixture _store = new();
    private readonly Dictionary<long, (object Scope, string Token)> _mobilePracticeSessions = [];
    private readonly MobilePlayerSenderLease?[] _mobilePlayerLinks = new MobilePlayerSenderLease?[1800];
    private readonly Dictionary<long, Peer> _peers = [];
    private bool _disposed = false;
    private bool AllBusinessSaved { get; set; } = true; // Aggregated saved-state input, not real Store execution.
    private bool MobileMetricEnabled { get; set; } = true;
    private bool MobileCombatWenshuEnabled => true; // Unreachable after fail-closed growth validation.
    private bool MobileEquipmentCombatEnabled => false;
    private long Now => 100; // Unreachable clock input in this gate-only suite.
    private bool MobileAuthority(Peer peer) => peer.Authority; // External authority input, NOT authentication proof.
    private string? MobilePracticeAdmission(Peer peer, bool idle)
    { BoundaryProbe.AdmissionCalls++; throw new FixtureBoundaryException("practice_admission_not_in_fixture"); }
    private sealed class Peer
    {
        internal long Id { get; set; } = 3;
        internal uint? Character { get; set; } = 1;
        internal long WholeSelectionEpoch { get; set; } = 5;
        internal bool CombatWenshuAccepted { get; set; } = true;
        internal bool Authority { get; set; } = true;
        internal CancellationTokenSource Stop { get; } = new();
        internal MobileSelection? MobileWorld { get; set; }
    }
    private sealed class MobileSelection
    {
        internal bool Ready { get; set; } = true;
        internal bool SpeedReady { get; set; } = true;
        internal uint Character { get; set; } = 1;
        internal MobilePlayerSenderLease? PlayerConnection { get; set; }
        internal NewMobileRuntimeHandle? Runtime { get; set; } = new();
        internal NewMobileRuntimeRegistry Registry { get; set; } = new();
    }
}
