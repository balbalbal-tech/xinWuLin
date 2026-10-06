using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class RecoverySuite
{
    private async Task Terminal(string mode)
    {
        var fixture = Fixture("terminal-" + mode, mode); await fixture.Seed(); var clock = new WarrantClock();
        string saved = ""; List<string> source = [];
        await using (var server = fixture.Server(clock))
        {
            RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            await AcceptAndTravel(server, client); await Down(server, client, clock, mode == "earned");
            var eligible = await Recovery(client); var request = RecoverRequest(eligible.State!, "normal-manual-recovery");
            Check(eligible.State!.CanRecover, "actual_downed_actor_has_recovery_available");
            string before = Bytes(server.Store.State);
            foreach (var stale in new[] { request with { ProfileGeneration = request.ProfileGeneration + 1 }, request with { LifecycleRevision = request.LifecycleRevision + 1 },
                request with { CombatRevision = request.CombatRevision + 1 }, request with { ActorRevision = request.ActorRevision + 1 }, request with { Revision = request.Revision + 1 } })
                Check(Rejected(await client.Call(WantedRecoveryOp.Recover, stale with { RequestId = Guid.NewGuid().ToString("N") })) && before == Bytes(server.Store.State), "each_stale_revision_fence_inert");
            string forged = System.Text.Encoding.UTF8.GetString(WireJson.Encode(request with { RequestId = "client-authored-effects" }));
            forged = forged[..^1] + ",\"hp\":1500,\"map\":100,\"characterId\":2}";
            Check(Rejected(await client.Raw(WantedRecoveryOp.Recover, forged)) && before == Bytes(server.Store.State), "wire_cannot_supply_hp_position_or_owner");
            await using (var other = await fixture.Login(server, 2))
                Check(Rejected(await other.Call(WantedRecoveryOp.Recover, request with { RequestId = "foreign-owner" })) && before == Bytes(server.Store.State), "cross_owner_cannot_recover_target");
            var p = server.Store.State.WantedLifecycles[1]; var combat = server.Store.State.WantedCombat!.Players[1];
            long cooldownTask = p.Tasks[1112], completedCounter = p.Tasks[1108], earnedExperience = combat.Experience;
            var playerCooldown = combat.NextPlayerAttackUtc; string lingShi = Bytes(combat.LingShiCounters);
            string inventory = Bytes(p.Inventory.Items.Where(i => !(i.Genre == 2 && i.Detail == 0 && i.Particular == 338)).ToArray());
            server.WantedLifecycle!.ObserveHostForTest = c => source.Add(c.Name);
            var reply = (await client.Call(WantedRecoveryOp.Recover, request)).Json<WantedRecoveryReply>();
            server.WantedLifecycle.ObserveHostForTest = null;
            Check(reply.Accepted && reply.Saved && reply.State is { Phase: "Completed", CancelApplied: true, CleanupApplied: true, ReturnApplied: true, HpRestored: true }, "recovery_all_durable_phases_complete");
            RecoveryFixture.RequireTerminal(server.Store.State, mode);
            var after = server.Store.State.WantedLifecycles[1]; var player = server.Store.State.WantedCombat.Players[1];
            Check(after.Tasks[1112] == cooldownTask && after.Tasks[1108] == completedCounter && player.NextPlayerAttackUtc == playerCooldown, "original_task_and_player_attack_cooldowns_preserved");
            Check(after.Timer500?.State == "cancelled" && (after.Region600?.State is "fired" or "cancelled") && source.Count(n => n == "ModifyReputation") == 1 && source.Count(n => n == "DelItem") == 1,
                "original_source_cancel_penalty_warrant_and_timers_once");
            Check(player.Experience == earnedExperience && Bytes(player.LingShiCounters) == lingShi && Bytes(after.Inventory.Items.ToArray()) == inventory && !source.Any(n => n is "Earn" or "AddItem" or "ModifyExp"), "prior_exp_items_retained_no_turnin_or_recovery_reward");
            Check(server.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(1) && server.Npc.WorldMemberships().Where(w => w.Map != 100).All(w => !w.Actors.Contains(1)), "actual_return_world_membership");
            saved = Bytes(server.Store.State);
            await client.Call(WantedRecoveryOp.Recover, request);
            await client.Call(WantedRecoveryOp.Recover, request with { RequestId = "new-id-old-recovery" });
            Check(saved == Bytes(server.Store.State), "same_and_changed_id_replays_have_no_side_effect");
            var oldEntity = eligible.Combat!.Entities.First();
            await client.Call(WantedCombatOp.Attack, Target(eligible.Combat, oldEntity));
            clock.Advance(TimeSpan.FromSeconds(8)); await Task.Delay(180); await Recovery(client);
            Check(saved == Bytes(server.Store.State), "old_attack_and_scheduler_cannot_damage_or_reward_after_cleanup");
            await client.Call(Op.Logout, new EmptyRequest());
            await using var relogged = await fixture.Login(server);
            Check((await Recovery(relogged)).State is { Phase: "Completed", CanRecover: false }, "authenticated_relogin_retains_completed_recovery");
        }
        using (var disk = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        { RecoveryFixture.RequireTerminal(disk.State, mode); Check(saved == Bytes(disk.State), "stopped_reopen_exact_completed_state"); }
        await RecoveryFreshProcess.Run(fixture, clock);
        _outcomes.Add(new { mode, sourceTrace = source, actualDowned = true, sourceCancellation = true, actualSafeReturn = true, fullHp = RecoveryFixture.MaxHp,
            retainedExperience = mode == "earned" ? 88852 : 100, freshProcessAuthenticated = true });
    }
    private async Task UnknownPoint()
    {
        var fixture = Fixture("old-unknown"); await fixture.Seed(); var clock = new WarrantClock();
        await using (var old = fixture.Server(clock, enabled: false))
        {
            RecoveryFixture.SourceDraws(old); await old.StartAsync(); await using var client = await fixture.Login(old);
            await AcceptAndTravel(old, client, checkpoint: false);
            // This authentic old deployment has no recovery opcode. The same real
            // source fight and NPC scheduler produce HP0 before its clean shutdown.
            await StartFight(client);
            for (int n = 0; (await Combat(client)).Snapshot!.Player!.Hp > 0; n++)
            { Check(n < 30, "old_actual_downing_bounded"); clock.Advance(TimeSpan.FromMilliseconds(1600)); await Task.Delay(130); }
        }
        await using var server = fixture.Server(clock); await server.StartAsync(); await using var reopened = await fixture.Login(server);
        var state = await Recovery(reopened); string before = Bytes(server.Store.State);
        Check(state.State is { Phase: "Unknown", TrustedReturnPoint: null, CanRecover: false } && state.State.AvailabilityCode == "wanted_recovery_return_point_unknown", "missing_old_checkpoint_stays_unknown");
        Check(Rejected(await reopened.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State!))) && before == Bytes(server.Store.State), "old_no_point_never_fabricates_safe_return_or_hp");
    }
    private async Task<WantedLifecycleReply> Cancel(TcpFixture client)
    {
        var menu = await Officer(client);
        var option = menu.Dialogue!.Options.Single(o => o.Text == "我不杀了");
        var confirmation = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, option))).Json<WantedLifecycleReply>();
        var confirm = confirmation.Dialogue!.Options.Single(o => o.Text.Contains("不杀"));
        return (await client.Call(WantedLifecycleOp.Choose, Choice(confirmation, confirm))).Json<WantedLifecycleReply>();
    }
    private async Task AlreadyTerminal(string mode)
    {
        var fixture = Fixture("already-" + mode); await fixture.Seed(); var clock = new WarrantClock();
        await using (var server = fixture.Server(clock))
        {
            RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            await AcceptAndTravel(server, client); await Down(server, client, clock);
            if (mode == "cancelled") Check((await Cancel(client)).ScriptSucceeded, "original_preexisting_cancel_succeeded");
            else
            {
                clock.Advance(TimeSpan.FromSeconds(1801)); await Task.Delay(180);
                Check((await Lifecycle(client)).State!.Stage == "expired", "actual_source_timer_expired");
            }
            var before = (await Recovery(client)); int sourceCalls = 0;
            Check(before.Lifecycle!.Tasks[1100] == 0 && before.Lifecycle.Reputation == 5 && before.State!.CanRecover, "terminal_source_retains_same_return_point");
            server.WantedLifecycle!.ObserveHostForTest = _ => sourceCalls++;
            var reply = (await client.Call(WantedRecoveryOp.Recover, RecoverRequest(before.State!))).Json<WantedRecoveryReply>();
            Check(reply.Accepted && reply.Saved && reply.State!.Phase == "Completed" && sourceCalls == 0 && reply.Lifecycle!.Reputation == 5, "terminal_source_no_second_cancellation_or_penalty");
            RecoveryFixture.RequireTerminal(server.Store.State, "downed");
        }
        await RecoveryFreshProcess.Run(fixture, clock);
    }
}
