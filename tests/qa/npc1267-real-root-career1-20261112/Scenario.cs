using System.Collections.Immutable;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using Q = XinWuLin.NewQuest1201;
using QP = XinWuLin.NewQuest1201.Persistence;
using A = XinWuLin.NewQuest1201.Authority;
using G = XinWuLin.GenericNewQuest;

namespace Npc1267RealRoot;

internal sealed class Scenario : IDisposable, G.ITrustedWorld, A.ITrustedAuthorityBoundary
{
    private readonly Inputs inputs;
    private readonly Budget budget;
    private readonly int career;
    private readonly object boundaryGate = new();
    private readonly Clock clock = new();
    private readonly A.TransportHandle transport = new("private-fixture-transport");
    private readonly List<string> checks = [];
    private FreshCombatQuestStore? store;
    private MapJournal? journal;
    private WorldCombatCore? combat;
    private WorldCombatCore.OwnerHandle? combatOwner;
    private AggregateLease? lease;
    private QP.QuestWorldPosition position = new(1, 1, 0, 0, 0, 0);
    private OrdinaryGenericFreshCreationPolicy creation = null!;
    private bool disposed;
    private sealed record CallbackWorld(G.WorldContext World, QP.QuestWorldPosition Position);
    private CallbackWorld? callbackWorld;

    // Capture only this new run's actual Store state, before entering a Store API.
    // Store callbacks execute synchronously while this fixture scope is held.
    // Production still checks the expected root, owner, map and current projection.
    private T WithWorld<T>(Func<CombatQuestSnapshot, T> operation)
    {
        lock (boundaryGate)
        {
            if (disposed || callbackWorld is not null) throw new InvalidOperationException("fixture_world_scope_nested_or_closed");
            var s = Store.Read();
            callbackWorld = new(new(s.CharacterId, s.ConnectionGeneration, (uint)s.Position.MapId, s.Position.MapEpoch,
                s.Position.Revision, s.DerivedLevel, s.Quest.Genesis.CareerEnum, s.Quest.Genesis.Sect, 0, 0, s.PlayerLife?.Hp > 0), s.Position);
            try { return operation(s); }
            finally { callbackWorld = null; }
        }
    }
    private CallbackWorld CurrentCallbackWorld()
    {
        lock (boundaryGate)
        {
            if (disposed || callbackWorld is null) throw new InvalidOperationException("fixture_world_callback_outside_scope");
            return callbackWorld;
        }
    }
    private FreshCombatQuestStore Store => store ?? throw new InvalidOperationException("fixture_store_missing");
    private AggregateLease Lease => lease ?? throw new InvalidOperationException("fixture_lease_missing");
    internal IReadOnlyList<string> Checks => checks;
    internal object? Result { get; private set; }
    internal Scenario(Inputs inputs, Budget budget, int career)
    { this.inputs = inputs; this.budget = budget; this.career = career; }

    private void Check(bool value, string name)
    {
        if (!value || checks.Contains(name, StringComparer.Ordinal)) throw new InvalidOperationException("root_slice_check:" + name);
        checks.Add(name);
        if (checks.Count > 128) throw new InvalidOperationException("root_slice_check_budget");
    }
    private CombatQuestSnapshot Snapshot(string name)
    {
        budget.Observe(); Store.VerifyHistoryBytes(); var s = Store.Read();
        Check(Files.Hash(Store.ReadCommittedBytes()) == s.AggregateSha256, name + "_committed_bytes");
        budget.Emit("snapshot", name, s); return s;
    }
    private void NoChange(string name, Action action, bool mustReject = false)
    {
        budget.Observe(); var before = Store.Read(); var files = Files.Inventory(budget.Root); bool rejected = false;
        try { action(); }
        catch (Exception e) when (mustReject && (e is QP.QuestStoreConflictException or InvalidOperationException))
        { rejected = true; }
        // I/O, permission and parse errors are never accepted as expected business rejection.
        Check(!mustReject || rejected, name + (mustReject ? "_rejected" : "_completed"));
        var after = Store.Read();
        Check(after.StoreRevision == before.StoreRevision && after.AggregateSha256 == before.AggregateSha256 &&
            Files.Inventory(budget.Root).SequenceEqual(files) && !Store.IsFaulted, name + "_no_durable_write");
        budget.Observe();
    }
    private GuideWorldFence Fence()
    {
        var s = Store.Read(); return new(s.Position, s.ConnectionGeneration, s.PlayerLife?.Hp > 0);
    }
    private void Move(Q.Position point, string name)
    {
        var before = Store.Read();
        if (before.Position.Point == point) return;
        var next = before.Position with { Revision = checked(before.Position.Revision + 1), X = point.X, Y = point.Y, Z = point.Z };
        var moved = budget.Write("move_" + name, () => Store.UpdateWorld(Lease, before, next));
        position = moved.Position;
        Check(combat!.UpdateOwner(combatOwner!, 1, position.MapEpoch, position.Revision, position.X, position.Z, true), "move_" + name + "_core_pose");
        Check(moved.TotalExperience == before.TotalExperience && moved.SpentExperience == before.SpentExperience,
            "move_" + name + "_no_economy_change");
    }
    private void Move(G.NpcIdentity npc, string name) => Move(inputs.Npc(npc).Position, name);

    internal void Run()
    {
        if (career is not (1 or 2 or 3)) throw new InvalidDataException("root_slice_career");
        creation = OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("核验侠客" + career, career);
        Q.Position start = career == 1 ? inputs.Policy.Publisher.Position : inputs.Npc(inputs.Normal.Get(career == 2 ? 1204u : 1207u).Publishers.Single()).Position;
        position = new(1, 1, 0, start.X, start.Y, start.Z); // Declared fixture contact, not an original birth rule.
        budget.Start();
        store = budget.Write("create", () => FreshCombatQuestStore.CreateDefault1267Fresh(budget.Root, inputs.Policy, position,
            inputs.Registry, inputs.Normal, inputs.Reviewed, creation, clock));
        var initial = Snapshot("fresh");
        Check(initial.DerivedLevel == 1 && initial.CreationSeedLevel == 1 && initial.TotalExperience == 0 &&
            initial.SpentExperience == 0 && initial.Quest.Genesis.CareerEnum == career && initial.ReviewedGuides1267?.Revision == 0,
            "real_fresh_level1_zero_xp");
        var retiredLease = Store.BindAuthenticatedOwner(initial.CharacterId);
        lease = Store.BindAuthenticatedOwner(initial.CharacterId);
        position = position with { MapEpoch = 2, Revision = 1 };
        var geometry = new NoAttacks();
        journal = Store.PrepareMapEntry(Lease, initial, () => new(initial.CharacterId, 1, position, Store.Read().PlayerLife!.Hp > 0), geometry);
        var map = CombatMapRegistry.ForMap(inputs.Registry, 1);
        combat = budget.Write("map_genesis", () => WorldCombatCore.CreateFresh(map,
            map.Monsters.Values.Select(x => new RuntimeMonsterObservation(x, 1, true)).ToArray(), position.MapEpoch,
            initial.CharacterId, journal, geometry, clock));
        combatOwner = combat.BindAuthenticatedOwner(initial.CharacterId);
        Check(combat.UpdateOwner(combatOwner, 1, position.MapEpoch, position.Revision, position.X, position.Z, true), "real_map_owner_pose");
        Check(Store.IsCurrentMapOwner(Lease, journal, initial.CharacterId, 1, 1, position.MapEpoch), "real_entered_map_owner");
        NoChange("retired_owner_lease", () => Store.PrepareLevelUpgrade(retiredLease, Store.Read(), Fence()), true);
        NoChange("stale_root_cas", () => Store.PrepareLevelUpgrade(Lease, Store.Read() with { StoreRevision = -1 }, Fence()), true);
        NoChange("insufficient_level_xp", () => Store.PrepareLevelUpgrade(Lease, Store.Read(), Fence()), true);
        NoChange("reviewed_below_level3", () => WithWorld(s => Store.AttachReviewedGuide1267(Lease, s, this, clock)), true);
        if (career == 1) Earn1201(); else EarnGeneric(career == 2 ? 1204u : 1207u);
        var earned = Snapshot("earned70");
        Check(earned.TotalExperience == 70 && earned.SpentExperience == 0 && earned.DerivedLevel == 1, "real_first_quest_reward70");
        var expired = Store.PrepareLevelUpgrade(Lease, earned, Fence()); clock.Advance(10_000);
        NoChange("expired_manual_capability", () => Store.ConfirmLevelUpgrade(Lease, earned, expired, Fence()), true);
        Upgrade(1, 10); Upgrade(2, 20);
        var level3 = Snapshot("level3");
        Check(level3.DerivedLevel == 3 && level3.CreationSeedLevel == 1 && level3.TotalExperience == 70 &&
            level3.SpentExperience == 30 && level3.AvailableExperience == 40, "real_level3_70_30_40");
        Check(level3.LevelProgress.Receipts.Length == 2 && level3.LevelProgress.Receipts[0].OperationId != level3.LevelProgress.Receipts[1].OperationId,
            "two_distinct_manual_receipts");
        Complete1267();
        var final = Snapshot("completed1267");
        Check(final.TotalExperience == 720 && final.SpentExperience == 30 && final.AvailableExperience == 690 && final.DerivedLevel == 3,
            "real_final_720_30_690");
        Check(final.ReviewedGuides1267!.Revision == 4 && final.ReviewedGuides1267.Transactions.Length == 4 &&
            final.ReviewedGuides1267.Transactions.Select(x => x.Transaction.Kind).SequenceEqual(new[] { "Genesis", "Accept", "GuideVisit", "Submit" }),
            "four_reviewed_business_writes");
        // All business bytes are hashed. The exact live lease is metadata-only, never opened.
        var history = Files.Inventory(budget.Root);
        Dispose();
        using (var cold = FreshCombatQuestStore.OpenDefault1267Fresh(budget.Root, inputs.Policy, inputs.Registry,
            inputs.Normal, inputs.Reviewed, creation, clock: clock))
        {
            cold.VerifyHistoryBytes(); var recovered = cold.Read();
            Check(recovered.AggregateSha256 == final.AggregateSha256 && recovered.StoreRevision == final.StoreRevision &&
                recovered.TotalExperience == 720 && recovered.SpentExperience == 30 && recovered.AvailableExperience == 690,
                "cold_verified_history_same_ledger");
            Check(recovered.LevelProgress.Receipts.Select(x => x.Sha256).SequenceEqual(final.LevelProgress.Receipts.Select(x => x.Sha256)) &&
                recovered.ReviewedGuides1267!.Transactions[^1].Transaction.TransactionSha256 == final.ReviewedGuides1267!.Transactions[^1].Transaction.TransactionSha256,
                "cold_exact_durable_receipts");
            // No Bind, map re-entry or mutation. This is verified read-only usage, not a claim that all Store APIs forbid rebinding.
            Check(Files.Inventory(budget.Root).SequenceEqual(history), "cold_read_same_business_bytes_and_lease_metadata");
        }
        budget.Observe(); Check(Files.Inventory(budget.Root).SequenceEqual(history), "cold_close_same_business_bytes_and_lease_metadata");
        Result = new { character = final.CharacterId, revision = final.StoreRevision, rootSha256 = final.AggregateSha256,
            earned = final.TotalExperience, spent = final.SpentExperience, available = final.AvailableExperience, level = final.DerivedLevel,
            levelReceipts = final.LevelProgress.Receipts.Select(x => new { x.OperationId, x.FromLevel, x.ToLevel, x.Cost, x.Sha256, x.CommittedAtStoreRevision }).ToArray(),
            reviewedTransactions = final.ReviewedGuides1267!.Transactions.Select(x => new { x.RootRevision, x.BeforeRootSha256, x.Transaction.Kind, x.Transaction.TransactionSha256 }).ToArray(),
            reward = final.ReviewedGuides1267!.Transactions[^1].Transaction.After.Rewards.Single() };
    }

    private void Upgrade(int from, long cost)
    {
        var before = Store.Read(); var world = Fence(); var cap = Store.PrepareLevelUpgrade(Lease, before, world);
        Check(cap.QuotedExperienceCost == cost && before.DerivedLevel == from, "manual_quote_" + from);
        var after = budget.Write("manual_" + from, () => Store.ConfirmLevelUpgrade(Lease, before, cap, world));
        var receipt = after.LevelProgress.Receipts[^1];
        using var resource = typeof(FreshCombatQuestStore).Assembly.GetManifestResourceStream("level-table.bin")!;
        using var bytes = new MemoryStream(); resource.CopyTo(bytes);
        Check(receipt.FromLevel == from && receipt.ToLevel == from + 1 && receipt.Cost == cost && receipt.EarnedBefore == 70 &&
            receipt.BeforeAggregateSha256 == before.AggregateSha256 && receipt.CommittedAtStoreRevision == after.StoreRevision &&
            receipt.SourceTableSha256 == Files.Hash(bytes.ToArray()), "manual_receipt_" + from);
        NoChange("manual_replay_" + from, () => Store.ConfirmLevelUpgrade(Lease, after, cap, Fence()), true);
    }

    private A.IntentFence Intent(Q.NpcIdentity npc, string request)
    {
        var s = Store.Read(); return new() { RequestId = request, SchemaVersion = 1, PolicySha256 = inputs.Policy.Sha256, QuestId = 1201,
            ExpectedQuestRevision = s.Quest.Revision, ExpectedQuestCheckpoint = s.Quest.CheckpointSha256,
            MapId = 1, MapEpoch = s.Position.MapEpoch, EntityGeneration = 1, TargetEntityId = npc.EntityId };
    }
    private void Earn1201()
    {
        var authority = new A.QuestAuthority(inputs.Policy, Store.Quest1201View(Lease), this, clock);
        var accepted = budget.Write("1201_accept", () => authority.ApplyIntent(transport,
            new() { Fence = Intent(inputs.Policy.Publisher, "accept"), Action = Q.QuestAction.Accept, OperationId = "root_accept_1201" }));
        Check(accepted.Status == A.AuthorityStatus.Committed && accepted.Commit?.PersistenceAcknowledged == true, "1201_real_accept");
        Move(inputs.Policy.Verifier.Position, "1201_talk");
        var page = authority.BeginTalk(transport, Intent(inputs.Policy.Verifier, "talk"));
        Check(page.Status == A.AuthorityStatus.PageIssued && page.Page?.SourceTextSha256 == A.QuestAuthority.TalkTextSha256,
            "1201_real_page_issued");
        var issued = page.Page!;
        var ack = new A.LastPageAck { SchemaVersion = 1, DeliveryId = issued.DeliveryId, PageIndex = issued.PageIndex, CompletionNonce = issued.CompletionNonce };
        var talked = budget.Write("1201_talk", () => authority.AcknowledgeLastPage(transport, ack));
        Check(talked.Status == A.AuthorityStatus.Committed && talked.Commit?.PersistenceAcknowledged == true, "1201_real_page_ack");
        var submitted = budget.Write("1201_submit", () => authority.ApplyIntent(transport,
            new() { Fence = Intent(inputs.Policy.Verifier, "submit"), Action = Q.QuestAction.Submit, OperationId = "root_submit_1201" }));
        Check(submitted.Status == A.AuthorityStatus.Committed && submitted.Commit?.PersistenceAcknowledged == true, "1201_real_submit");
        var s = Store.Read();
        Check(s.Quest.Phase == Q.QuestPhase.Completed && s.Quest.Experience == 70 && s.Quest.Receipts.Count(x => x.ExperienceDelta == 70) == 1,
            "1201_unique_reward_receipt");
    }
    private void EarnGeneric(uint id)
    {
        var q = inputs.Normal.Get(id);
        _ = budget.Write("generic_genesis", () => WithWorld(s => Store.AttachGeneric(Lease, s, this, clock)));
        foreach (var (action, npc) in new[] { (G.ActionKind.Accept, q.Publishers.Single()), (G.ActionKind.Talk, q.TalkTargets.Single()), (G.ActionKind.Submit, q.Verifiers.Single()) })
        {
            Move(npc, "generic_" + action);
            var cap = WithWorld(s => Store.PrepareGeneric(Lease, s, id, action, npc));
            var result = budget.Write("generic_" + action, () => WithWorld(s => Store.ConfirmGeneric(Lease, s, cap)));
            Check(result.Status == "Applied" && result.Acknowledged is not null, "generic_real_" + action);
        }
        var after = Store.Read().GenericRoot!.Transaction.After;
        Check(after.Quests.Single().QuestId == id && after.Quests.Single().Phase == G.QuestPhase.Completed &&
            after.Rewards.Length == 1 && after.Rewards[0].QuestId == id && after.Rewards[0].Experience == 70, "generic_unique_reward_receipt");
    }

    private void Complete1267()
    {
        var q = inputs.Reviewed.Get(1267); Move(q.Publishers.Single(), "1267_publisher");
        var genesis = budget.Write("1267_genesis", () => WithWorld(s => Store.AttachReviewedGuide1267(Lease, s, this, clock)));
        var attached = Store.Read();
        Check(genesis.Revision == 0 && attached.ReviewedGuides1267!.Revision == 1 && attached.TotalExperience == 70, "real_reviewed_genesis_write");
        NoChange("cancel_after_genesis", () => WithWorld(s => { Store.CancelReviewedGuide1267(Lease, s); return true; }));
        Check(Store.Read().ReviewedGuides1267!.Revision == 1, "cancel_retains_genesis");
        var cap = WithWorld(s => Store.PrepareReviewedGuide1267(Lease, s));
        var accept = budget.Write("1267_accept", () => WithWorld(s => Store.ConfirmReviewedGuide1267(Lease, s, cap)));
        Check(accept.Status == "Applied" && accept.Acknowledged?.Quests.Single().Phase == G.QuestPhase.Active, "real_reviewed_accept");
        var target = q.Guide!; Move(new Q.Position(target.X, target.Y, target.Z), "1267_landmark");
        var visitCap = WithWorld(s => Store.PrepareReviewedGuide1267Visit(Lease, s));
        var visit = budget.Write("1267_visit", () => WithWorld(s => Store.ConfirmReviewedGuide1267Visit(Lease, s, visitCap)));
        Check(visit.Status == "Applied" && visit.Acknowledged?.Quests.Single().Phase == G.QuestPhase.Ready &&
            Store.Read().TotalExperience == 70 && Store.Read().ReviewedGuides1267!.Revision == 3, "real_visit_zero_reward");
        Move(q.Verifiers.Single(), "1267_verifier");
        var submitCap = WithWorld(s => Store.PrepareReviewedGuide1267Submit(Lease, s));
        var submitted = budget.Write("1267_submit", () => WithWorld(s => Store.ConfirmReviewedGuide1267(Lease, s, submitCap)));
        Check(submitted.Status == "Applied" && submitted.Acknowledged?.Quests.Single().Phase == G.QuestPhase.Completed, "real_reviewed_submit");
        var current = Store.Read(); var after = current.ReviewedGuides1267!.Transactions[^1].Transaction.After;
        var receipt = after.Rewards.Single(); var instance = after.Quests.Single().InstanceId;
        var outcome = Store.ReadReviewedGuide1267Submit(Lease, current, instance);
        Check(receipt.QuestId == 1267 && receipt.Experience == 650 && receipt.InstanceId == instance && outcome is not null && outcome.Receipt == receipt &&
            outcome.RootRevision == current.StoreRevision && outcome.TransactionSha256 == current.ReviewedGuides1267!.Transactions[^1].Transaction.TransactionSha256,
            "real_unique650_receipt_and_outcome");
        NoChange("reviewed_submit_replay", () => WithWorld(s => Store.ConfirmReviewedGuide1267(Lease, s, submitCap)), true);
        NoChange("reviewed_second_submit_prepare", () => WithWorld(s => Store.PrepareReviewedGuide1267Submit(Lease, s)), true);
        Check(Store.Read().ReviewedGuides1267!.Transactions[^1].Transaction.After.Rewards.Length == 1, "replays_do_not_duplicate650");
    }

    G.WorldContext G.ITrustedWorld.Read() => CurrentCallbackWorld().World;
    bool G.ITrustedWorld.IsContact(G.NpcIdentity npc)
    {
        var observed = CurrentCallbackWorld(); var target = inputs.Npc(npc); var p = observed.Position;
        return observed.World.Alive && p.MapId == npc.MapId &&
            Math.Pow(p.X - target.Position.X, 2) + Math.Pow(p.Y - target.Position.Y, 2) + Math.Pow(p.Z - target.Position.Z, 2) <= 2.25;
    }
    A.AuthorityReply A.ITrustedAuthorityBoundary.WithCurrent(A.TransportHandle handle, long entity, Func<A.TrustedAuthorityContext, A.AuthorityReply> body)
    {
        lock (boundaryGate)
        {
            if (handle != transport) return A.AuthorityReply.Reject(A.AuthorityDenial.SessionUnavailable);
            var npc = entity == inputs.Policy.Publisher.EntityId ? inputs.Policy.Publisher : entity == inputs.Policy.Verifier.EntityId ? inputs.Policy.Verifier : null;
            if (npc is null) return A.AuthorityReply.Reject(A.AuthorityDenial.WrongNpc);
            var actual = inputs.Npc(new(npc.EntityId, npc.SpawnId, npc.PrototypeId, (uint)npc.MapId, npc.SourceRecordSha256));
            if (actual.Position != npc.Position) throw new InvalidDataException("root_slice_policy_npc_position");
            var s = Store.Read(); return body(new(new("fixture-session", s.CharacterId, s.ConnectionGeneration, true, true), s.Position, 1, npc));
        }
    }
    public void Dispose()
    {
        if (disposed) return; disposed = true; var failures = new List<Exception>();
        foreach (IDisposable? resource in new IDisposable?[] { combat, journal, store })
            try { resource?.Dispose(); } catch (Exception e) { failures.Add(e); }
        if (failures.Count > 0) throw new AggregateException("root_slice_cleanup_failed_preserve", failures);
    }
    private sealed class NoAttacks : IServerHitGeometry { public bool Admits(HitSegment _) => false; }
    private sealed class Clock : TimeProvider, G.IMonotonicClock
    {
        public long Milliseconds { get; private set; }
        public override long TimestampFrequency => 1000;
        public override long GetTimestamp() => Milliseconds;
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddMilliseconds(Milliseconds);
        internal void Advance(long milliseconds) => Milliseconds = checked(Milliseconds + milliseconds);
    }
}
