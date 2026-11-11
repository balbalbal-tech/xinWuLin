using System.Reflection;
using System.Security.Cryptography;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G = XinWuLin.GenericNewQuest;
namespace OrdinaryGroundSmallWindow;

// Prepared source only. No capacity128 entry point, no704-request budget, no Host or cold Resume.
internal static class SmallWindowChecks
{
    internal static void Check(bool condition, string code)
    { if (!condition) throw new InvalidOperationException("ground23_small_" + code); }
    private static void Reject(Action action, string code)
    {
        try { action(); }
        catch (QuestStoreConflictException e) when (e.GetType() == typeof(QuestStoreConflictException) && e.Message == code) { return; }
        throw new InvalidOperationException("ground23_small_expected_reject_" + code);
    }
    private static string Durable(string directory) => string.Join("\n", Directory.GetFiles(directory)
        .Where(p => !p.EndsWith(".lease", StringComparison.Ordinal)).Order(StringComparer.Ordinal)
        .Select(p => Path.GetFileName(p) + ":" + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));

    internal static void Run(string primaryRoot, string foreignRoot, PinnedPolicy policy, All31Registry registry,
        G.Deployment normal, G.Deployment reviewed, Func<FreshCombatQuestStore, IServerHitGeometry> geometry, BudgetGate gate)
    {
        var creation = OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("地面闭环核验", 3);
        byte[] finalBytes; string finalHash, finalDisk, equipment; long revision;
        using (var f = Fixture.Create(primaryRoot, "primary", policy, registry, normal, reviewed, creation, geometry, gate))
        {
            Check(f.Store.IsOrdinaryGroundProfile && !f.Store.IsDefault1267Profile && f.Store.IsTrainingDamageProfile,
                "distinct23_preserves_explicit_combat_family");
            var initial = f.Store.Read();
            Check(initial.Ground is { Revision: 0 } && initial.Equipment is not null && initial.ReviewedGuides1267 is { Revision: 0 } &&
                initial.DerivedLevel == 1 && initial.TotalExperience == 0 && initial.Inventory.Count == 0, "fresh_partitions");
            var claimed = f.Write("claim_training", () => f.Store.ClaimTrainingWeapon(f.Lease, initial, Guid.NewGuid().ToString("N")));
            Check(claimed.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey] == 1 && claimed.Equipment!.ClaimReceipt is not null,
                "training1009_separate_store_api_not_npc_ui");
            equipment = G.Policy.Hash(claimed.Equipment);
            var beforeDeath = f.Store.Read(); var death = f.KillOnce(); var killed = f.Store.Read();
            Check(death.Death is not null && f.Core.OwnsDeath(death.Death) && f.CurrentTarget.Hp == 0, "real_death");
            Check(killed.Ground is { Revision: 1 } && killed.Ground.Decisions.Length == 1 && killed.Ground.Pickups.Length == 0 &&
                killed.Ground.Decisions[0].Death.DeathId == death.Death!.DeathId &&
                !killed.Inventory.ContainsKey(FreshCombatQuestStore.OrdinaryGroundItemKey), "durable_offer_not_inventory");
            var offer = f.Store.ReadOrdinaryGround(f.Lease, f.Journal, killed).Single();
            Check(offer.Kind == "Offer" && offer.ItemKey == FreshCombatQuestStore.OrdinaryGroundItemKey && offer.Quantity == 1,
                "one_source_whitelist_arrowhead");
            Check(offer.Death.RecordedAtStoreRevision == killed.StoreRevision && offer.Death.MutationSha256 == death.Death!.MutationSha256 &&
                killed.KillQuest.LastCombatMutation!.MutationSha256 == death.Death.MutationSha256 &&
                killed.Maps[3].AfterCheckpoint == f.Core.Checkpoint, "death_map_and_offer_same_durable_commit");
            string disk = Durable(primaryRoot);
            Reject(() => f.Write("reject_stale", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, beforeDeath,
                Guid.NewGuid().ToString("N"), offer.DecisionSha256)), "quest_store_compare_and_swap_conflict");
            Reject(() => f.Write("reject_unknown", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, killed,
                Guid.NewGuid().ToString("N"), new string('a', 64))), "ground23_offer_not_available");
            Check(Durable(primaryRoot) == disk && f.Store.Read().AggregateSha256 == killed.AggregateSha256, "rejections_no_write");

            // A real foreign Store/Core/opaque journal. Ownership rejection includes the foreign instance;
            // it is not mislabeled as isolating the private instance comparison.
            using (var foreign = Fixture.Create(foreignRoot, "foreign", policy, registry, normal, reviewed, creation, geometry, gate))
            {
                Check(foreign.Core.Snapshot().InstanceId != f.Core.Snapshot().InstanceId, "actual_distinct_instances");
                string foreignDisk = Durable(foreignRoot), checkpoint = f.Core.Checkpoint, foreignCheckpoint = foreign.Core.Checkpoint;
                Reject(() => f.Store.ReadOrdinaryGround(f.Lease, foreign.Journal, killed), "ground23_actual_live_map_owner");
                Reject(() => f.Write("reject_foreign", () => f.Store.PickupOrdinaryGround(f.Lease, foreign.Journal, killed,
                    Guid.NewGuid().ToString("N"), offer.DecisionSha256)), "ground23_actual_live_map_owner");
                Check(Durable(primaryRoot) == disk && Durable(foreignRoot) == foreignDisk && f.Core.Checkpoint == checkpoint &&
                    foreign.Core.Checkpoint == foreignCheckpoint, "foreign_scope_changes_neither_root_or_core");
            }
            CheckInstanceGuardOnly(killed, offer); // No root writes or forged runtime authority.
            Check(Durable(primaryRoot) == disk, "pure_instance_guard_no_disk");

            f.Move(f.Target.X + 2, f.Target.Z); var far = f.Store.Read(); disk = Durable(primaryRoot);
            Reject(() => f.Write("reject_range", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, far,
                Guid.NewGuid().ToString("N"), offer.DecisionSha256)), "ground23_pickup_map_epoch_instance_life_range");
            Check(Durable(primaryRoot) == disk, "range_no_write"); f.Move(f.Target.X, f.Target.Z);
            var beforePickup = f.Store.Read(); string operation = Guid.NewGuid().ToString("N");
            var picked = f.Write("pickup", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, beforePickup, operation, offer.DecisionSha256));
            Check(picked.StoreRevision == beforePickup.StoreRevision + 1 && picked.Ground!.Pickups.Length == 1 &&
                picked.Ground.Pickups[0].StoreRevision == picked.StoreRevision &&
                picked.Ground.Pickups[0].BeforeAggregateSha256 == beforePickup.AggregateSha256 &&
                picked.Inventory[FreshCombatQuestStore.OrdinaryGroundItemKey] == 1 &&
                f.Store.ReadOrdinaryGround(f.Lease, f.Journal, picked).Length == 0, "one_commit_pickup_and_inventory");
            Check(G.Policy.Hash(picked.Equipment) == equipment && picked.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey] == 1 &&
                G.Policy.Hash(picked.ReviewedGuides1267) == G.Policy.Hash(beforePickup.ReviewedGuides1267) &&
                picked.TotalExperience == beforePickup.TotalExperience && picked.DerivedLevel == beforePickup.DerivedLevel, "unrelated_partitions_preserved");
            disk = Durable(primaryRoot);
            Reject(() => f.Write("reject_operation_replay", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, picked, operation, offer.DecisionSha256)), "ground23_pickup_replay_or_budget");
            Reject(() => f.Write("reject_offer_replay", () => f.Store.PickupOrdinaryGround(f.Lease, f.Journal, picked,
                Guid.NewGuid().ToString("N"), offer.DecisionSha256)), "ground23_offer_not_available");
            Check(Durable(primaryRoot) == disk, "no_second_item");
            _ = f.Store.BindAuthenticatedOwner(picked.CharacterId);
            Reject(() => f.Store.ReadOrdinaryGround(f.Lease, f.Journal, picked), "retired_or_foreign_owner");
            Check(Durable(primaryRoot) == disk, "owner_retirement_no_write");
            finalBytes = f.Store.ReadCommittedBytes(); finalHash = picked.AggregateSha256; revision = picked.StoreRevision; finalDisk = disk;
        }
        Reject(() => gate.Run("primary", "reject22_open", () => { using var s = FreshCombatQuestStore.OpenDefault1267Fresh(primaryRoot, policy, registry, normal, reviewed, creation); return 0; }), "default1267_manifest_identity");
        Reject(() => gate.Run("primary", "reject14_open", () => { using var s = FreshCombatQuestStore.OpenTrainingDamageGeneric(primaryRoot, policy, registry, normal, creation); return 0; }), "ground23_foreign_marker");
        Check(Durable(primaryRoot) == finalDisk, "foreign_openers_no_migration");
        FreshCombatQuestStore? cold = null;
        try
        {
            _ = gate.Run("primary", "cold_open", () => cold = FreshCombatQuestStore.OpenOrdinaryGroundFresh(primaryRoot, policy, registry, normal, reviewed, creation));
            cold!.VerifyHistoryBytes(); var recovered = cold.Read();
            Check(cold.ReadCommittedBytes().SequenceEqual(finalBytes) && recovered.AggregateSha256 == finalHash && recovered.StoreRevision == revision &&
                recovered.Ground!.Pickups.Length == 1 && recovered.Inventory[FreshCombatQuestStore.OrdinaryGroundItemKey] == 1 &&
                G.Policy.Hash(recovered.Equipment) == equipment && Durable(primaryRoot) == finalDisk, "cold_bytes_history_no_replay");
        }
        finally { cold?.Dispose(); }
    }

    private static void CheckInstanceGuardOnly(CombatQuestSnapshot root, OrdinaryGroundDecision offer)
    {
        var method = typeof(FreshCombatQuestStore).GetMethod("RequirePickupScope", BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("ground23_small_missing_exact_scope_validator");
        _ = method.Invoke(null, new object[] { root, offer }); // Positive control on the exact real snapshot.
        var wrong = root with { Combat = root.Combat! with { InstanceId = Guid.NewGuid().ToString("N") } };
        try { _ = method.Invoke(null, new object[] { wrong, offer }); }
        catch (TargetInvocationException e) when (e.InnerException is { } inner &&
            inner.GetType() == typeof(QuestStoreConflictException) && inner.Message == "ground23_pickup_map_epoch_instance_life_range") { return; }
        throw new InvalidOperationException("ground23_small_expected_exact_instance_guard");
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
            var map = CombatMapRegistry.ForMap(registry, 3);
            Target = map.Monsters.Values.Where(m => m.PrototypeId == 1184 && m.Respawn && m.SourceJoinCombat && !m.SourceUndead).OrderBy(m => m.EntityId).First();
            position = new(3, 1, 0, Target.X, Target.Y, Target.Z); // Fixture source point, never product birth policy.
            _ = Write("create", () => Store = FreshCombatQuestStore.CreateOrdinaryGroundFresh(absentRoot, policy, position, registry, normal, reviewed, creation, clock));
            var before = Store.Read(); Lease = Store.BindAuthenticatedOwner(before.CharacterId);
            position = position with { MapEpoch = 2, Revision = 1 }; var sourceGeometry = geometry(Store);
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
        internal void Move(double x, double z)
        {
            var before = Store.Read(); position = position with { Revision = position.Revision + 1, X = x, Z = z };
            _ = Write("move", () => Store.UpdateWorld(Lease, before, position));
            Check(Core.UpdateOwner(coreOwner, 3, position.MapEpoch, position.Revision, position.X, position.Z, true), "owner_pose");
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
