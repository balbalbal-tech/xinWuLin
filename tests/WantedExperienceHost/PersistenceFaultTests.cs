using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class ExperienceHostSuite
{
    private readonly List<object> _persistenceFaults = [];

    private async Task ExperiencePersistenceFault(bool afterExperienceCommit)
    {
        string name = afterExperienceCommit ? "after-exp-commit" : "before-exp-commit";
        var fixture = Fixture(name, ExperienceCase.Find("exact86")); await fixture.Seed();
        var clock = new CombatClock(); var server = fixture.Server(clock);
        string save = Path.Combine(fixture.SavePath, "business-world.json");
        bool blocked = false, expWriteOffered = false, shutdownRejected = false;
        int deniedWrites = 0, observedModifyCalls = 0, attempts = 0;
        byte[]? durablePrefix = null; WantedCombatTargetRequest? lethalRequest = null;
        OnlineState Disk() => JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(save), BusinessStore.Json)!;
        try
        {
            fixture.SourceDraws(server); await server.StartAsync();
            await using var client = await fixture.Login(server); await using var other = await fixture.Login(server, 2);
            await AcceptAndStart(fixture, server, client, other);
            server.WantedLifecycle!.ObserveHostForTest = call => { if (call.Name == "ModifyExp") observedModifyCalls++; };
            server.Store.BeforeReplace = () =>
            {
                if (blocked) { deniedWrites++; throw new IOException("fixture_persistent_exp_checkpoint_failure"); }
                var current = server.Store.State; var profile = current.WantedLifecycles[1];
                var player = current.WantedCombat!.Players[1];
                if (profile.WorldOperation?.Kind != "death" || player.Experience != fixture.Case.After) return;
                if (profile.PendingEffect == "ModifyExp" && !expWriteOffered)
                {
                    var disk = Disk();
                    if (disk.WantedLifecycles[1].PendingEffect != "ModifyExp" || disk.WantedCombat!.Players[1].Experience != fixture.Case.Before)
                        return;
                    expWriteOffered = true;
                    if (afterExperienceCommit) return; // Permit the actual XP write, with its pending source-effect reservation.
                }
                else if (!afterExperienceCommit || !expWriteOffered) return;
                var durable = Disk();
                long expected = afterExperienceCommit ? fixture.Case.After : fixture.Case.Before;
                if (durable.WantedLifecycles[1].PendingEffect != "ModifyExp" || durable.WantedCombat!.Players[1].Experience != expected) return;
                durablePrefix = File.ReadAllBytes(save);
                blocked = true; deniedWrites++;
                throw new IOException("fixture_persistent_exp_checkpoint_failure");
            };
            bool hit = false;
            while (!blocked)
            {
                var snapshot = (await State(client)).Snapshot!;
                Check(snapshot.Player!.Hp > 0, "fault fixture uses actual living player HP");
                var target = snapshot.Entities.Single(e => e.Kind == "main");
                Check(target.Status == "fighting", "write fault waits for actual main combat");
                if (++attempts > 500) throw new InvalidOperationException("fixture_fault_combat_did_not_resolve");
                clock.Advance(TimeSpan.FromMilliseconds(600)); snapshot = (await State(client)).Snapshot!;
                target = snapshot.Entities.Single(e => e.Kind == "main");
                var request = Target(snapshot, target, "fault-actual-attack-" + attempts);
                var packet = await client.Call(WantedCombatOp.Attack, request);
                if (blocked)
                {
                    lethalRequest = request;
                    var failed = packet.Json<WantedCombatReply>();
                    hit |= failed.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
                    Check(!failed.Saved && failed.Snapshot!.Entities.Single().Hp == 0,
                        "actual lethal hit reports failed persistence honestly");
                    break;
                }
                if (Rejected(packet))
                {
                    string code = packet.Opcode == Op.Result ? packet.Json<ActionResult>().Error : packet.Json<WantedCombatReply>().Code;
                    Check(code is "wanted_combat_revision_stale" or "wanted_attack_cooldown", "fault fixture retries only real concurrency:" + code);
                    continue;
                }
                var reply = packet.Json<WantedCombatReply>();
                hit |= reply.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
            }
            Check(hit && observedModifyCalls == 1 && durablePrefix is not null && expWriteOffered,
                "one actual source ModifyExp reaches the precisely bounded persistent failure");
            Check(!fixture.LaterSourceLevelBranchObserved, "failed XP checkpoint stops source before later GetLevel and companions");
            Check(durablePrefix!.SequenceEqual(File.ReadAllBytes(save)), "all writes after first fault remain denied");
        }
        finally
        {
            // Keep the write fault installed through shutdown. Never repair or checkpoint
            // this process before restarting from the last successfully committed prefix.
            try { await server.DisposeAsync(); }
            catch (IOException error) when (blocked && error.Message == "shutdown_snapshot_failed") { shutdownRejected = true; }
        }
        Check(shutdownRejected && deniedWrites >= 2 && durablePrefix is not null && durablePrefix.SequenceEqual(File.ReadAllBytes(save)),
            "shutdown rejects continued writes and preserves exact last successful disk prefix");

        long expectedExperience = afterExperienceCommit ? fixture.Case.After : fixture.Case.Before;
        void CheckPrefix(OnlineState state)
        {
            var profile = state.WantedLifecycles[1]; var combat = state.WantedCombat!; var player = combat.Players[1];
            var main = combat.Entities.Values.Single();
            Check(player.Experience == expectedExperience && player.NextLevelExperience == fixture.Threshold && player.ObservedLevel == 86 &&
                state.Gameplay.Actors[1].Level == 86 && player.ExperienceFacts is { Selector: 0, Predicate5: false, Predicate6: false } &&
                combat.ExperiencePolicy?.ConfiguredGlobalCap == 99, "disk source policy and unchanged level bind the exact durable XP prefix");
            Check(profile.PendingEntry == "OnDeath" && profile.PendingEffect == "ModifyExp" && profile.RecoveryBlocked &&
                !profile.ScriptSucceeded && profile.ResultCode == "wanted_lifecycle_interrupted_call" && profile.WorldOperation?.Kind == "death" &&
                profile.Tasks[1100] == 2 && profile.Tasks[1106] == 1006 && profile.Timer500?.State == "running" &&
                !profile.Events.Any(e => e.Kind == "ModifyExp"), "canonical disk reservation retains original ordered pre-message death prefix");
            Check(main.Kind == "main" && main.Hp == 0 && main.Status == "dead" && main.Death is { State: "dispatching" } &&
                main.Death.SourceOperationId == profile.OperationId && player.LingShiCounters.Values.Sum() == 42 &&
                state.Gameplay.Actors[1].Economy!.Cash == 1234567 && profile.Reputation == 7,
                "durable real death has no fabricated companions spirit or officer rewards");
        }
        using (var persisted = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All)) CheckPrefix(persisted.State);
        int sourceCallsAfterRestart = 0;
        await using (var restarted = fixture.Server(clock))
        {
            restarted.WantedLifecycle!.ObserveHostForTest = _ => sourceCallsAfterRestart++;
            restarted.WantedLifecycle.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            await restarted.StartAsync(); await using var client = await fixture.Login(restarted);
            var snapshot = (await State(client)).Snapshot!; var lifecycle = await Lifecycle(client);
            Check(snapshot.Player is { Level: 86, ExperiencePolicy: "source-ordinary-exp-v1" } && snapshot.Player.Experience == expectedExperience &&
                snapshot.Entities.Count == 1 && !snapshot.Entities.Single().CanAttack && !snapshot.Entities.Single().CanTalk && lifecycle.Saved,
                "direct restarted TCP host exposes durable source XP and blocked dead target");
            var menu = (await client.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest {
                ProfileGeneration = lifecycle.ProfileGeneration, Revision = lifecycle.Revision })).Json<WantedLifecycleReply>();
            Check(!menu.ScriptSucceeded && menu.Code == "wanted_lifecycle_interrupted_call", "interrupted death cannot turn in or replay officer source");
            Check(Rejected(await client.Call(WantedCombatOp.Attack, lethalRequest! with { RequestId = "restart-lethal-replay" })),
                "restarted client cannot replay prior lethal attack");
            clock.Advance(TimeSpan.FromSeconds(30)); await State(client); await Lifecycle(client);
            CheckPrefix(restarted.Store.State);
            Check(sourceCallsAfterRestart == 0 && durablePrefix!.SequenceEqual(File.ReadAllBytes(save)),
                "fresh authenticated TCP requests do not redispatch source XP or companions");
        }
        Check(durablePrefix!.SequenceEqual(File.ReadAllBytes(save)), "clean restarted shutdown still preserves the original durable prefix");
        _persistenceFaults.Add(new { window = name, requestedDelta = ExperienceCase.Award, experienceBefore = fixture.Case.Before,
            experienceAfterRequested = fixture.Case.After, durableExperience = expectedExperience, actualLevel = 86,
            pendingEffect = "ModifyExp", deathState = "dispatching", companionCount = 0, sourceCallsAfterRestart,
            sourcePolicy = "source-ordinary-exp-v1", continuedWritesDeniedThroughShutdown = true, directDiskAndHostRestart = true,
            durablePrefixSha256 = Convert.ToHexString(SHA256.HashData(durablePrefix!)).ToLowerInvariant() });
    }
}
