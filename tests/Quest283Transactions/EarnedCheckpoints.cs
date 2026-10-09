using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.Quest283Transactions;

// Reuses the published full TCP261–282 journey unchanged except for optional
// observation hooks. Positive profiles are never seeded, backdated or rewritten.
internal sealed partial class StarterTownSuite
{
    private readonly List<object> quest283Checkpoints = [];
    private int quest283Assertions;
    private void QCheck(bool yes, string label)
    {
        quest283Assertions++;
        Check(yes, "quest283:" + label);
    }
    private static Quest283Request Request(BusinessStore store, uint id) => new("read-only-283", 1,
        store.State.Gameplay.Actors[id].Revision, store.State.AdventurePlayers[id].Revision);

    partial void ObserveQuest283Checkpoint(TrainingHostFixture fixture, uint characterId, string label)
    {
        // Exact already committed bytes. BusinessStore's actual bounded reader,
        // strict JSON/schema and exclusive lease are exercised on a private copy.
        byte[] committed = File.ReadAllBytes(fixture.StoreFile);
        string liveBefore = Quest283Admission.Fingerprint(fixture.Host.Store.State);
        string isolated = Path.Combine(temporary, "quest283-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(isolated);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(isolated, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        string coldFile = Path.Combine(isolated, "business-world.json");
        File.WriteAllBytes(coldFile, committed);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(coldFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        try
        {
            using var cold = new BusinessStore(isolated);
            var p = cold.State.AdventurePlayers[characterId]; var a = cold.State.Gameplay.Actors[characterId];
            long now = fixture.Clock.GetUtcNow().ToUnixTimeMilliseconds();
            QCheck(Quest283Admission.Fingerprint(cold.State) == liveBefore, label + " actual durable and live full state agree");
            var request = Request(cold, characterId);
            var result = Quest283Admission.PrepareAccept(cold, characterId, request, now);
            bool pending = label.StartsWith("pending-", StringComparison.Ordinal);
            QCheck(pending ? !result.Ready && result.Code == "quest283_growth_timer_pending" : result.Ready,
                label + " exact admission outcome=" + result.Code);
            int actualHistory = p.OrdinaryGrowth?.Receipts.Count ?? 0;
            QCheck(actualHistory == a.Level - 1, label + " actual growth count matches actual level");
            QCheck(a.Potential == Enumerable.Range(2, a.Level - 1).Sum(OrdinaryGrowthPolicy.Potential), label + " actual earned potential");
            QCheck(p.Experience == 2930 - Enumerable.Range(2, a.Level - 1).Sum(level => OrdinaryGrowthPolicy.Costs[level]), label + " no experience funding or283award");
            QCheck(p.NoviceHunting!.Completions[282].Consumed.Count == 1 &&
                p.OrdinaryCrafting!.Receipts.Any(r => r.Status == "completed" && r.ItemInstanceId == p.NoviceHunting.Completions[282].Consumed[0].InstanceId),
                label + " real282 consumed actual completed craft");
            if (!pending)
            {
                var ready = result.Prepared!;
                ready.RequireUnchanged(cold);
                QCheck(ready.GrowthReceiptCount == actualHistory && ready.Potential == a.Potential &&
                    ready.GrowthHistorySha256 == OrdinaryProgressionPolicy.HistoryDigest(p.OrdinaryGrowth?.Receipts ?? []),
                    label + " immutable preparation binds real historical prefix");
                QCheck(ready.NextActorRevision == a.Revision + 1 && ready.NextPlayerRevision == p.Revision + 1 &&
                    !ready.ProductionAdmission, label + " one next revision recorded without committing");
                QCheck(p.Sect == 0 && p.OrdinaryProgression is null && p.Tasks[3359] == 20 && p.Tasks[3017] == 7 &&
                    Enumerable.Range(2968, 10).All(slot => p.Tasks[slot] == 0), label + " no283bits stat faction or active slot invented");
                if (a.Level == 1)
                    QCheck(p.OrdinaryGrowth is null && actualHistory == 0 && ready.Potential == 0,
                        "real completed282 level1 admits NULL history; no manufactured upgrade or empty object");
                if (a.Level is 1 or 9 or 10) Negatives(cold, characterId, request, now, ready);
            }
            QCheck(Quest283Admission.Fingerprint(cold.State) == liveBefore && File.ReadAllBytes(coldFile).SequenceEqual(committed),
                label + " prepare and all negative probes leave entire cold memory/disk unchanged");
            QCheck(Quest283Admission.Fingerprint(fixture.Host.Store.State) == liveBefore && File.ReadAllBytes(fixture.StoreFile).SequenceEqual(committed),
                label + " real live host and durable input unchanged");
            if (fixtureExport is not null)
            {
                if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("private_checkpoints_unix_only");
                // Exact own-test save bytes for subsequent transaction tests only.
                // Never log, publish or send this private checkpoint directory.
                string checkpointRoot = Path.Combine(fixtureExport, "quest283-checkpoints");
                Directory.CreateDirectory(checkpointRoot, PrivateDirectoryMode);
                WritePrivate(Path.Combine(checkpointRoot, label + ".json"), committed);
                WritePrivate(Path.Combine(checkpointRoot, label + "-manifest.json"), JsonSerializer.SerializeToUtf8Bytes(new
                {
                    schema = "quest283-real-earned-checkpoint-v1", label, characterId,
                    unixMs = now, sha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(committed)).ToLowerInvariant(),
                    actualEarned282 = true, level = a.Level, growthReceiptCount = actualHistory, pending
                }));
            }
            quest283Checkpoints.Add(new
            {
                label, level = a.Level, experience = p.Experience, potential = a.Potential,
                growthReceipts = actualHistory, pending, ready = result.Ready, code = result.Code,
                fullBusinessStoreColdLoad = true, exactDurableBytesUnchanged = true,
                actual282CraftConsumed = true, productionAdmission = false
            });
            File.WriteAllText(Path.Combine(report, "quest283-prerequisites.json"), JsonSerializer.Serialize(new
            {
                schema = "quest283-earned-prerequisite-checkpoints-v1", checkpointChecksPassed = true,
                wholeJourneyPassRequiresExitZeroAndFinalReport = true,
                assertions = quest283Assertions, checkpoints = quest283Checkpoints,
                sourceCommit = Quest283Admission.SourceCommit,
                evidence = "Each checkpoint is exact committed bytes from fresh authenticated TCP creation, earned261–282, and real explicit upgrade/timer. Private BusinessStore cold reader; no imported profiles or test EXP funding.",
                targetCoverage = "L1..L10 actual completed282; pending L2..L10; actual completed coverage is the checkpoints array",
                limits = new[] { "Level11/12 not earned or tested", "No283 writes", "No live283 owner/session authority", "No10007/玄慈/warp", "No283 opcode or UI", "No claim of original GS execution or source signature" }
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("PASS Quest283 actual BusinessStore checkpoint " + label + " ready=" + result.Ready + " actualGrowthReceipts=" + actualHistory);
        }
        finally { Directory.Delete(isolated, true); }
    }

    private void Negatives(BusinessStore store, uint id, Quest283Request request, long now, PreparedQuest283Prerequisites ready)
    {
        string original = JsonSerializer.Serialize(store.State, BusinessStore.Json);
        var p = store.State.AdventurePlayers[id]; var a = store.State.Gameplay.Actors[id];
        QCheck(Quest283Admission.SourceLevelOrCompleted282(1, 0, true) &&
            Quest283Admission.SourceLevelOrCompleted282(9, 0, true) &&
            Quest283Admission.SourceLevelOrCompleted282(10, 0, false) &&
            Quest283Admission.SourceLevelOrCompleted282(1, 1, false) &&
            !Quest283Admission.SourceLevelOrCompleted282(9, 0, false), "source347 OR302 includes low-level282 and level10 without282");
        void Rejected(Quest283Request req, long at, string code)
        {
            var result = Quest283Admission.PrepareAccept(store, id, req, at);
            QCheck(!result.Ready && result.Prepared is null && result.Code == code, "request rejection " + code + " actual=" + result.Code);
        }
        Rejected(request with { RequestId = "invalid request" }, now, "quest283_request_invalid");
        Rejected(request with { Generation = 2 }, now, "quest283_generation_stale");
        Rejected(request with { ExpectedActorRevision = a.Revision - 1 }, now, "quest283_revision_stale");
        Rejected(request with { ExpectedPlayerRevision = p.Revision - 1 }, now, "quest283_revision_stale");
        Rejected(request, p.CreatedUtc.ToUnixTimeMilliseconds() - 1, "quest283_clock_unsupported");
        QCheck(!Quest283Admission.PrepareAccept(store, uint.MaxValue, request, now).Ready, "unknown actor rejected");
        long revision = p.Revision;
        p.Revision++;
        bool stale = false; try { ready.RequireUnchanged(store); } catch (InvalidOperationException e) { stale = e.Message == "quest283_preimage_stale"; }
        p.Revision = revision;
        QCheck(stale, "future transaction preimage fence detects any intervening actor movement/change");
        int hp = p.Hp; p.Hp = 0; Rejected(request, now, "quest283_actor_unavailable"); p.Hp = hp;
        int fight = a.Travel!.FightState; a.Travel.FightState = 1; Rejected(request, now, "quest283_actor_unavailable"); a.Travel.FightState = fight;
        var crafting = p.OrdinaryCrafting; p.OrdinaryCrafting = null;
        Rejected(request, now, "quest283_state_invalid"); p.OrdinaryCrafting = crafting;
        long mask = p.Tasks[3017]; p.Tasks[3017] = mask & ~4L;
        Rejected(request, now, "quest283_state_invalid"); p.Tasks[3017] = mask;
        var completion = p.NoviceHunting!.Completions[282]; p.NoviceHunting.Completions.Remove(282);
        Rejected(request, now, "quest283_state_invalid"); p.NoviceHunting.Completions.Add(282, completion);
        var growth = p.OrdinaryGrowth;
        if (a.Level == 1)
        {
            p.OrdinaryGrowth = new(); Rejected(request, now, "quest283_state_invalid"); p.OrdinaryGrowth = growth;
        }
        else
        {
            p.OrdinaryGrowth = null; Rejected(request, now, "quest283_growth_history_required"); p.OrdinaryGrowth = growth;
            Rejected(request, growth!.Receipts[^1].Timer.CompletedUnixMs - 1, "quest283_clock_unsupported");
        }
        store.HoldPreparedWholeTransition();
        Rejected(request, now, "quest283_store_transition_pending");
        store.CompletePreparedWholePublication();
        store.LatchWholeTransitionRecoveryRequired();
        Rejected(request, now, "quest283_cold_reload_required");
        bool blocked = false; try { ready.RequireUnchanged(store); } catch (InvalidOperationException e) { blocked = e.Message == "quest283_cold_reload_required"; }
        QCheck(blocked, "future transaction cannot consume preparation during unpublished durable fault");
        store.CompletePreparedWholePublication(); // Reversible test-only latch arrangement, no write was attempted.
        QCheck(JsonSerializer.Serialize(store.State, BusinessStore.Json) == original, "all negative arrangements restored exactly");
    }
}
