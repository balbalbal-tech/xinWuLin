using System.Security.Cryptography;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G = XinWuLin.GenericNewQuest;
namespace OrdinaryGroundSmallWindow;

// Real source-backed Store/Core fixture. No Host, mock Store, forged life/root,
// input checkpoint edit, cold Resume or capacity stress loop.
internal static class ReceiptChecks
{
    internal static List<string> CompletedChecks { get; } = new();
    internal static void Check(bool condition, string code)
    {
        if (!condition) throw new InvalidOperationException("ground23_receipt_" + code);
        CompletedChecks.Add(code);
        if (CompletedChecks.Count > 160) throw new InvalidOperationException("ground23_receipt_check_report_budget");
    }
    private static void Reject<T>(Action action, string reason) where T : Exception
    {
        try { action(); }
        catch (T e) when (e.GetType() == typeof(T) && e.Message == reason) { Check(true, "exact_reject_" + reason); return; }
        throw new InvalidOperationException("ground23_receipt_expected_exact_reject_" + reason);
    }
    private static string Durable(string directory) => string.Join("\n", Directory.GetFiles(directory)
        .Where(p => !p.EndsWith(".lease", StringComparison.Ordinal)).Order(StringComparer.Ordinal)
        .Select(p => Path.GetFileName(p) + ":" + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));
    private static void ReadOnly(Fixture f, string directory, Action action)
    {
        var before = f.Store.Read(); string bytes = Durable(directory); action();
        Check(ReferenceEquals(before, f.Store.Read()) && bytes == Durable(directory), "observation_or_reject_wrote_root");
    }

    internal static void Run(string primaryRoot, string foreignRoot, PinnedPolicy policy, All31Registry registry,
        G.Deployment normal, G.Deployment reviewed, Func<FreshCombatQuestStore, IServerHitGeometry> geometry, BudgetGate gate)
    {
        var creation = OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("地面回执核验", 3);
        OrdinaryGroundPickupAttempt oldAttempt; byte[] finalBytes; string finalDisk;
        using (var f = Fixture.Create(primaryRoot, "primary", policy, registry, normal, reviewed, creation, geometry, gate))
        {
            Check(f.Store.IsOrdinaryGroundProfile && !f.Store.IsDefault1267Profile, "exact23_not22");
            var death = f.KillOnce(); var killed = f.Store.Read();
            Check(death.Death is not null && f.Core.OwnsDeath(death.Death) && killed.Ground!.Decisions.Length == 1 &&
                killed.Ground!.Decisions[0].Death.DeathId == death.Death!.DeathId && killed.Ground!.Pickups.Length == 0,
                "real_atomic_death_offer");
            var offer = f.Store.ReadOrdinaryGround(f.Lease, f.Journal, killed).Single();
            var captureRoot = f.Store.Read(); string captureDisk = Durable(primaryRoot);
            oldAttempt = f.Store.CaptureOrdinaryGroundPickup(f.Lease, f.Journal, killed, Guid.NewGuid().ToString("N"), offer.DecisionSha256);
            var missing = f.Store.ObserveOrdinaryGroundPickup(oldAttempt);
            Check(ReferenceEquals(captureRoot, f.Store.Read()) && captureDisk == Durable(primaryRoot), "capture_and_initial_observe_no_write");
            var flight = new OrdinaryGroundPickupFlight(oldAttempt);
            var epochFlight = new OrdinaryGroundPickupFlight(oldAttempt);
            var lifeFlight = new OrdinaryGroundPickupFlight(oldAttempt);
            var ownerFlight = new OrdinaryGroundPickupFlight(oldAttempt);
            var explicitRetired = new OrdinaryGroundPickupFlight(oldAttempt);
            ReadOnly(f, primaryRoot, () =>
            {
                Check(missing.Kind == OrdinaryGroundPickupObservationKind.NotObserved && missing.Receipt is null, "actual_not_observed");
                flight.Observe(missing);
                Check(flight.Phase == OrdinaryGroundPickupFlightPhase.Pending && flight.WriteUnresolved, "pending_absence_no_unlock");
                flight.MarkReplyMissing(); flight.Observe(missing);
                Check(flight.Phase == OrdinaryGroundPickupFlightPhase.OutcomeUnknown && flight.WriteUnresolved && flight.HistoricalConfirmation is null,
                    "unknown_absence_no_unlock_or_resend");
                explicitRetired.MarkReplyMissing(); explicitRetired.Retire(); explicitRetired.Retire(); explicitRetired.MarkReplyMissing();
                Reject<InvalidOperationException>(() => explicitRetired.Observe(missing), "ground23_flight_retired");
                Check(explicitRetired.Phase == OrdinaryGroundPickupFlightPhase.Retired && explicitRetired.WriteUnresolved, "retirement_does_not_prove_rejection");
                var other = f.Store.CaptureOrdinaryGroundPickup(f.Lease, f.Journal, killed, Guid.NewGuid().ToString("N"), offer.DecisionSha256);
                Reject<InvalidOperationException>(() => flight.Observe(f.Store.ObserveOrdinaryGroundPickup(other)), "ground23_flight_foreign_observation");
            });
            using (var foreign = Fixture.Create(foreignRoot, "foreign", policy, registry, normal, reviewed, creation, geometry, gate))
            {
                string foreignDisk = Durable(foreignRoot);
                ReadOnly(f, primaryRoot, () => Reject<QuestStoreConflictException>(
                    () => foreign.Store.ObserveOrdinaryGroundPickup(oldAttempt), "ground23_observation_foreign_attempt"));
                Check(Durable(foreignRoot) == foreignDisk && foreign.Store.Read().Ground!.Pickups.Length == 0, "foreign_read_never_writes");
            }
            // Dispatch exactly ONCE and deliberately discard its result. This is
            // committed-but-reply-lost, NOT an injected storage I/O failure.
            _ = f.Write("pickup", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, killed,
                oldAttempt.OperationId, oldAttempt.DecisionSha256));
            var committed = f.Store.ObserveOrdinaryGroundPickup(oldAttempt);
            ReadOnly(f, primaryRoot, () =>
            {
                flight.Observe(committed);
                Check(flight.Phase == OrdinaryGroundPickupFlightPhase.Committed && !flight.WriteUnresolved &&
                    ReferenceEquals(flight.HistoricalConfirmation, committed) && committed.Receipt is not null &&
                    committed.ObservedRoot.StoreRevision == killed.StoreRevision + 1 && committed.ObservedRoot.Ground!.Pickups.Length == 1 &&
                    committed.ObservedRoot.Inventory[FreshCombatQuestStore.OrdinaryGroundItemKey] == 1 &&
                    !committed.ObservedRoot.Inventory.ContainsKey(FreshCombatQuestStore.TrainingWeaponItemKey), "actual_receipt_closes_unknown");
                flight.Observe(missing); flight.MarkReplyMissing();
                Check(ReferenceEquals(flight.HistoricalConfirmation, committed) && flight.Phase == OrdinaryGroundPickupFlightPhase.Committed,
                    "old_missing_cannot_regress_root_or_phase");
            });
            f.DamagePlayerToDeath(); var dead = f.Store.Read();
            Check(dead.PlayerLife!.Hp == 0 && dead.PlayerLife!.LifeSequence == killed.PlayerLife!.LifeSequence, "real_same_life_death");
            var deadRead = f.Store.ObserveOrdinaryGroundPickup(oldAttempt);
            ReadOnly(f, primaryRoot, () =>
            {
                flight.Observe(deadRead); flight.Observe(committed);
                Check(ReferenceEquals(flight.HistoricalConfirmation, deadRead), "old_committed_root_cannot_roll_back_latest");
                var lateSameLife = new OrdinaryGroundPickupFlight(oldAttempt); lateSameLife.Observe(committed);
                Check(lateSameLife.Phase == OrdinaryGroundPickupFlightPhase.Committed, "same_life_dead_receipt_read_allowed");
                lateSameLife.Retire(); Reject<InvalidOperationException>(() => lateSameLife.Observe(deadRead), "ground23_flight_retired");
                Check(lateSameLife.HistoricalConfirmation == committed && !lateSameLife.WriteUnresolved, "retired_receipt_is_historical_only");
            });
            f.WarmDeadEntry(); var entered = f.Store.Read();
            Check(entered.Position.MapEpoch == dead.Position.MapEpoch + 1 && entered.PlayerLife == dead.PlayerLife &&
                entered.Combat!.InstanceId == dead.Combat!.InstanceId && entered.Maps[3].Kind == "Resume", "real_warm_dead_new_epoch_same_instance_life");
            ReadOnly(f, primaryRoot, () =>
            {
                Reject<QuestStoreConflictException>(() => f.Store.ObserveOrdinaryGroundPickup(oldAttempt), "ground23_observation_retired_scope");
                Reject<QuestStoreConflictException>(() => epochFlight.Observe(committed), "ground23_observation_retired_scope");
                Check(epochFlight.Phase == OrdinaryGroundPickupFlightPhase.Retired && epochFlight.HistoricalConfirmation is null &&
                    epochFlight.WriteUnresolved, "old_observation_after_epoch_rejected_and_retired");
                Reject<InvalidOperationException>(() => epochFlight.Observe(deadRead), "ground23_flight_retired");
                Reject<QuestStoreConflictException>(() => flight.Observe(deadRead), "ground23_observation_retired_scope");
                Check(flight.Phase == OrdinaryGroundPickupFlightPhase.Retired && ReferenceEquals(flight.HistoricalConfirmation, deadRead) &&
                    !flight.WriteUnresolved, "retired_committed_flight_preserves_history_not_current_authority");
            });
            f.RevivePlayer(); var revived = f.Store.Read();
            Check(revived.PlayerLife!.Hp == 100 && revived.PlayerLife!.LifeSequence == dead.PlayerLife!.LifeSequence + 1 &&
                revived.Position == entered.Position, "real_revive_new_life_no_synthetic_snapshot");
            ReadOnly(f, primaryRoot, () =>
            {
                Reject<QuestStoreConflictException>(() => lifeFlight.Observe(committed), "ground23_observation_retired_scope");
                Check(lifeFlight.Phase == OrdinaryGroundPickupFlightPhase.Retired && lifeFlight.HistoricalConfirmation is null,
                    "old_observation_after_real_revive_rejected");
                // A real revival necessarily follows a new epoch. This is not a
                // claim to isolate the life field while holding epoch unchanged.
                _ = f.Store.BindAuthenticatedOwner(revived.CharacterId);
                Reject<QuestStoreConflictException>(() => ownerFlight.Observe(committed), "retired_or_foreign_owner");
                Check(ownerFlight.Phase == OrdinaryGroundPickupFlightPhase.Retired, "old_observation_after_owner_retirement_rejected");
            });
            f.Store.VerifyHistoryBytes(); finalBytes = f.Store.ReadCommittedBytes(); finalDisk = Durable(primaryRoot);
        }
        FreshCombatQuestStore? cold = null;
        try
        {
            _ = gate.Run("primary", "cold_open", () => cold = FreshCombatQuestStore.OpenOrdinaryGroundFresh(primaryRoot, policy, registry, normal, reviewed, creation));
            cold!.VerifyHistoryBytes();
            Reject<QuestStoreConflictException>(() => cold.ObserveOrdinaryGroundPickup(oldAttempt), "ground23_observation_foreign_attempt");
            Check(cold.ReadCommittedBytes().SequenceEqual(finalBytes) && Durable(primaryRoot) == finalDisk, "cold_history_does_not_restore_attempt");
        }
        finally { cold?.Dispose(); }
    }

    private sealed class Fixture : IDisposable
    {
        private const int MaximumTotalAttacks = 16;
        internal FreshCombatQuestStore Store { get; private set; } = null!;
        internal AggregateLease Lease { get; private set; } = null!;
        internal MapJournal Journal { get; private set; } = null!;
        internal WorldCombatCore Core { get; private set; } = null!;
        internal MonsterRow Target { get; private set; } = null!;
        private WorldCombatCore.OwnerHandle coreOwner = null!;
        private readonly Clock clock = new(); private QuestWorldPosition position = null!; private long request;
        private readonly BudgetGate gate; private readonly string label;
        private CombatMapRegistry map = null!; private IServerHitGeometry sourceGeometry = null!;
        private Fixture(string label, BudgetGate gate) { this.label = label; this.gate = gate; }
        internal static Fixture Create(string absentRoot, string label, PinnedPolicy policy, All31Registry registry,
            G.Deployment normal, G.Deployment reviewed, OrdinaryGenericFreshCreationPolicy creation,
            Func<FreshCombatQuestStore, IServerHitGeometry> geometry, BudgetGate gate)
        {
            var f = new Fixture(label, gate);
            try { f.Initialize(absentRoot, policy, registry, normal, reviewed, creation, geometry); return f; }
            catch (Exception original)
            {
                try { f.Dispose(); } catch (Exception cleanup) { throw new AggregateException("fixture_init_and_cleanup_failed_preserve_roots", original, cleanup); }
                throw;
            }
        }
        private void Initialize(string absentRoot, PinnedPolicy policy, All31Registry registry, G.Deployment normal,
            G.Deployment reviewed, OrdinaryGenericFreshCreationPolicy creation, Func<FreshCombatQuestStore, IServerHitGeometry> geometry)
        {
            if (!Path.IsPathFullyQualified(absentRoot) || Directory.Exists(absentRoot) || File.Exists(absentRoot)) throw new IOException("fresh_explicit_root_required");
            map = CombatMapRegistry.ForMap(registry, 3);
            Target = map.Monsters.Values.Where(m => m.PrototypeId == 1184 && m.Respawn && m.SourceJoinCombat && !m.SourceUndead).OrderBy(m => m.EntityId).First();
            position = new(3, 1, 0, Target.X, Target.Y, Target.Z); // Fixture source point, never product birth policy.
            _ = Write("create", () => Store = FreshCombatQuestStore.CreateOrdinaryGroundFresh(absentRoot, policy, position, registry, normal, reviewed, creation, clock));
            var before = Store.Read(); Lease = Store.BindAuthenticatedOwner(before.CharacterId);
            position = position with { MapEpoch = 2, Revision = 1 }; sourceGeometry = geometry(Store);
            Journal = Store.PrepareMapEntry(Lease, before, () => new(before.CharacterId, 1, position, Store.Read().PlayerLife!.Hp > 0), sourceGeometry);
            _ = Write("map_genesis", () => Core = WorldCombatCore.CreateFresh(map, map.Monsters.Values.Select(m => new RuntimeMonsterObservation(m, 1, true)).ToArray(),
                position.MapEpoch, before.CharacterId, Journal, sourceGeometry, clock));
            coreOwner = Core.BindAuthenticatedOwner(before.CharacterId);
            Check(Core.UpdateOwner(coreOwner, 3, position.MapEpoch, position.Revision, position.X, position.Z, true), "core_owner");
        }
        internal T Write<T>(string operation, Func<T> action) => gate.Run(label, operation, action);
        internal TargetState CurrentTarget => Core.Snapshot().Targets.Single(t => t.Identity.EntityId == Target.EntityId);
        internal AttackOutcome KillOnce()
        {
            while (request < MaximumTotalAttacks)
            {
                clock.Advance(750); var target = CurrentTarget;
                var result = Write("attack", () => Core.AttackAtRuntimePose(coreOwner, new(++request, 3, position.MapEpoch, position.Revision,
                    Target.EntityId, target.Generation, target.Revision), Store.Read().OrdinaryPoses!.PoseRevision));
                Check(result.Code == "Committed" && (result.Damage == 25 || result.Damage == 0 && result.SourceDamageOutcome == "miss"), "real_source_hit_or_miss");
                if (result.Death is not null) return result;
            }
            throw new InvalidOperationException("ground23_small_16_attacks_exhausted_without_death_preserve_root");
        }
        internal void DamagePlayerToDeath()
        {
            var root = Store.Read(); var life = root.PlayerLife!;
            _ = Write("player_death", () => Store.DamageOrdinaryPlayer(Lease, root, life.LifeSequence, life.HealthRevision, life.Hp));
            Check(Core.RefreshOwnerPose(coreOwner, 3, position.MapEpoch, position.Revision, position.X, position.Z, false), "core_dead_pose");
        }
        internal void WarmDeadEntry()
        {
            // SAME still-open Store and lease, real trusted journal. This is not
            // cold Store reopen/owner recovery and not a Host revival route.
            var before = Store.Read(); Check(before.PlayerLife!.Hp == 0, "dead_entry_prerequisite");
            Core.Dispose(); Journal.Dispose();
            position = position with { MapEpoch = checked(position.MapEpoch + 1), Revision = checked(position.Revision + 1) };
            Journal = Store.PrepareMapEntry(Lease, before,
                () => new(before.CharacterId, before.ConnectionGeneration, position, Store.Read().PlayerLife!.Hp > 0), sourceGeometry);
            _ = Write("warm_dead_entry", () => Core = WorldCombatCore.RestoreCommitted(map, before.CharacterId, position.MapEpoch,
                Journal, sourceGeometry, clock));
            coreOwner = Core.BindAuthenticatedOwner(before.CharacterId);
            Check(Core.UpdateOwner(coreOwner, 3, position.MapEpoch, position.Revision, position.X, position.Z, false), "warm_dead_core_owner");
        }
        internal void RevivePlayer()
        {
            var root = Store.Read(); var life = root.PlayerLife!;
            _ = Write("revive", () => Store.ReviveOrdinaryPlayer(Lease, root, life.LifeSequence, life.HealthRevision, life.DeathNonce!, root.Position));
            Check(Core.RefreshOwnerPose(coreOwner, 3, position.MapEpoch, position.Revision, position.X, position.Z, true), "core_revived_pose");
        }
        public void Dispose()
        {
            var errors = new List<Exception>();
            foreach (IDisposable? resource in new IDisposable?[] { Core, Journal, Store })
                try { resource?.Dispose(); } catch (Exception e) { errors.Add(e); }
            if (errors.Count > 0) throw new AggregateException("fixture_cleanup_failed_preserve_roots", errors);
        }
    }
    private sealed class Clock : TimeProvider
    {
        private long now; public override long TimestampFrequency => 1000;
        public override long GetTimestamp() => now;
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddMilliseconds(now);
        internal void Advance(long milliseconds) => now = checked(now + milliseconds);
    }
}
