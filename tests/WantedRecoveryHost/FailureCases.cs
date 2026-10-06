using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class RecoverySuite
{
    // A deliberately persistent write fault also rejects the host's final
    // shutdown checkpoint. Only that precise expected error is suppressed.
    private sealed class FailedSaveHost(BusinessServer server, Func<bool> expected) : IAsyncDisposable
    {
        internal BusinessServer Server => server;
        public async ValueTask DisposeAsync()
        {
            try { await server.DisposeAsync(); }
            catch (IOException error) when (expected() && error.Message == "shutdown_snapshot_failed") { }
        }
    }
    private static OnlineState Disk(RecoveryFixture fixture) => JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json")), BusinessStore.Json)!;
    private async Task PhaseFailure(string phase)
    {
        var fixture = Fixture("phase-" + phase); await fixture.Seed(); var clock = new WarrantClock(); bool reached = false;
        string prefix = ""; long eventsBefore = 0;
        await using (var lease = new FailedSaveHost(fixture.Server(clock), () => reached))
        {
            var server = lease.Server;
            RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            await AcceptAndTravel(server, client); await Down(server, client, clock);
            var state = await Recovery(client);
            server.WantedRecovery!.BeforePhaseForTest = observed =>
            {
                if (observed != phase) return;
                reached = true; prefix = Bytes(Disk(fixture));
                server.Store.BeforeReplace = () => throw new IOException("NEW isolated durable recovery phase write fault");
            };
            var reply = (await client.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State!))).Json<WantedRecoveryReply>();
            Check(reached && !reply.Saved, "requested_durable_phase_fault_reached_" + phase);
            Check(prefix == Bytes(Disk(fixture)), "phase_failure_preserves_exact_disk_prefix_" + phase);
            eventsBefore = server.Store.State.WantedCombat!.Players[1].NextEventSequence;
            clock.Advance(TimeSpan.FromSeconds(8)); await Task.Delay(180);
            Check(server.Store.State.WantedCombat.Players[1].NextEventSequence == eventsBefore && prefix == Bytes(Disk(fixture)), "no_attack_or_reward_while_partial_phase_unsaved_" + phase);
            // Keep the storage failure active through host disposal. A fresh host
            // must recover the real durable prefix, never an in-memory projection.
        }
        await using (var restarted = fixture.Server(clock))
        {
            RecoveryFixture.SourceDraws(restarted); await restarted.StartAsync(); await using var client = await fixture.Login(restarted);
            var state = await Recovery(client);
            if (state.State!.Phase == "Idle")
                await client.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State));
            for (int n = 0; (await Recovery(client)).State!.Phase != "Completed"; n++)
            { Check(n < 30, "phase_restart_finishes_" + phase); await Task.Delay(100); }
            RecoveryFixture.RequireTerminal(restarted.Store.State, "downed");
        }
        await RecoveryFreshProcess.Run(fixture, clock);
        _outcomes.Add(new { mode = "phase-fault", phase, reached, exactDurablePrefixPreserved = true, noPartialAttacks = true, authenticatedRestartCompleted = true });
    }

    private async Task CancellationPrefixes()
    {
        int durableWrites = 0;
        var baseline = Fixture("source-prefix-baseline"); await baseline.Seed(); var baselineClock = new WarrantClock();
        await using (var server = baseline.Server(baselineClock))
        {
            RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await baseline.Login(server);
            await AcceptAndTravel(server, client); await Down(server, client, baselineClock);
            var state = await Recovery(client);
            server.Store.BeforeReplace = () =>
            {
                var p = server.Store.State.WantedLifecycles[1];
                if (server.Store.State.WantedRecoveries[1].Receipt is { Phase: "Cancelling", CancelOperationId.Length: > 0 }) durableWrites++;
            };
            var result = (await client.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State!))).Json<WantedRecoveryReply>();
            server.Store.BeforeReplace = null;
            Check(result.Saved && result.State!.Phase == "Completed" && durableWrites >= 15, "count_actual_source_reservation_and_effect_durable_writes");
        }
        for (int index = 1; index <= durableWrites; index++)
        {
            int target = index;
            await Test("source-cancel-durable-prefix-" + target + "-restart", () => SourcePrefix(target));
        }
        _outcomes.Add(new { mode = "source-durable-prefixes", durableWrites, allPrefixesRestarted = true, blindReplayForbidden = true });
    }
    private async Task SourcePrefix(int failAt)
    {
        var fixture = Fixture("source-prefix-" + failAt); await fixture.Seed(); var clock = new WarrantClock();
        bool failed = false; int seen = 0; string prefix = ""; OnlineState? reachedDisk = null;
        await using (var lease = new FailedSaveHost(fixture.Server(clock), () => failed))
        {
            var server = lease.Server;
            RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            await AcceptAndTravel(server, client); await Down(server, client, clock);
            var state = await Recovery(client);
            server.Store.BeforeReplace = () =>
            {
                if (!failed && server.Store.State.WantedRecoveries[1].Receipt is { Phase: "Cancelling", CancelOperationId.Length: > 0 } && ++seen == failAt)
                { failed = true; reachedDisk = Disk(fixture); prefix = Bytes(reachedDisk); }
                if (failed) throw new IOException("NEW isolated source cancellation durable-prefix failure");
            };
            await client.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State!));
            Check(failed && reachedDisk is not null && prefix == Bytes(Disk(fixture)), "exact_source_prefix_durable_after_failure_" + failAt);
            var player = server.Store.State.WantedCombat!.Players[1]; long sequence = player.NextEventSequence;
            Check(player.Hp == 0, "no_hp_restore_after_partial_source_" + failAt);
            clock.Advance(TimeSpan.FromSeconds(8)); await Task.Delay(150);
            Check(sequence == server.Store.State.WantedCombat.Players[1].NextEventSequence && prefix == Bytes(Disk(fixture)), "no_attack_reward_or_source_progress_during_failed_save_" + failAt);
        }
        var diskReceipt = reachedDisk!.WantedRecoveries[1].Receipt!;
        bool canResume = diskReceipt.CancelOperationId.Length == 0 || reachedDisk.WantedLifecycles[1] is { ScriptSucceeded: true, PendingEntry: "" };
        await using (var restarted = fixture.Server(clock))
        {
            int sourceCalls = 0; RecoveryFixture.SourceDraws(restarted); restarted.WantedLifecycle!.ObserveHostForTest = _ => sourceCalls++;
            await restarted.StartAsync(); await using var client = await fixture.Login(restarted);
            WantedRecoveryReply state = await Recovery(client);
            for (int n = 0; state.State!.Phase is not ("Completed" or "Blocked"); n++)
            { Check(n < 30, "source_prefix_restart_reconciles_" + failAt); await Task.Delay(100); state = await Recovery(client); }
            if (canResume)
            {
                Check(state.State.Phase == "Completed", "unexecuted_or_completed_source_can_resume_new_phases_" + failAt);
                RecoveryFixture.RequireTerminal(restarted.Store.State, "downed");
            }
            else
            {
                Check(state.State.Phase == "Blocked" && state.Combat!.Player!.Hp == 0 && !state.State.ReturnApplied && !state.State.HpRestored && sourceCalls == 0,
                    "partial_source_never_blind_replays_or_revives_" + failAt);
                var before = reachedDisk.WantedLifecycles[1]; var after = restarted.Store.State.WantedLifecycles[1];
                Check(Bytes(before) == Bytes(after) && after.Reputation is 5 or 7 && state.Actor!.GsMap != 100,
                    "exact_partial_source_effects_retained_after_restart_" + failAt);
                string saved = Bytes(restarted.Store.State);
                await client.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State));
                clock.Advance(TimeSpan.FromSeconds(8)); await Task.Delay(150);
                Check(saved == Bytes(restarted.Store.State), "blocked_prefix_recovery_and_scheduler_inert_" + failAt);
            }
        }
    }
}
