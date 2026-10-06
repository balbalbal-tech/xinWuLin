using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class RecoverySuite
{
    private async Task ReturnToPlay()
    {
        var fixture = Fixture("return-to-play"); await fixture.Seed(); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        await AcceptAndTravel(server, client); await Down(server, client, clock);
        var oldPoint = server.Store.State.WantedRecoveries[1].ReturnPoint!;
        string oldOperation = oldPoint.AcceptanceOperationId, oldRegion = oldPoint.RegionRegistrationId;
        long acceptedAt = server.Store.State.WantedLifecycles[1].Tasks[1112];
        var state = await Recovery(client);
        await client.Call(WantedRecoveryOp.Recover, RecoverRequest(state.State!));
        RecoveryFixture.RequireTerminal(server.Store.State, "downed");
        Check(server.Store.State.WantedLifecycles[1].Tasks[1112] == acceptedAt, "return_to_play_preserves_original_task1112_cooldown_timestamp");
        // Pinned source computes 1-(GetTime()-task1112), despite its 5-minute
        // comment. Real NPC cadence1500ms already expires this one-second gate.
        Check(clock.GetUtcNow().ToUnixTimeSeconds() - acceptedAt >= 1, "actual_downing_elapsed_beyond_pinned_one_second_source_gate");
        await AcceptAndTravel(server, client, initial: false, expectedHp: RecoveryFixture.MaxHp);
        var newPoint = server.Store.State.WantedRecoveries[1].ReturnPoint!;
        Check(newPoint.AcceptanceOperationId != oldOperation && newPoint.RegionRegistrationId != oldRegion &&
            server.Store.State.WantedRecoveries[1].Receipt is null, "new_source_assignment_replaces_old_return_capture_and_receipt");
        await StartFight(client);
        int attacks = 0; bool damage = false;
        while (!damage)
        {
            Check(attacks++ < 8, "bounded_new_assignment_real_attack");
            var snapshot = (await Combat(client)).Snapshot!; var entity = snapshot.Entities.Single();
            var reply = (await client.Call(WantedCombatOp.Attack, Target(snapshot, entity))).Json<WantedCombatReply>();
            Check(reply.Accepted && reply.Saved && reply.Events.Any(e => e.Actor == "player" && e.Kind is "attack" or "miss"), "normal_attack_request_works_after_recovery_and_new_travel");
            damage = reply.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
            if (!damage) clock.Advance(TimeSpan.FromMilliseconds(600));
        }
        Check(server.Store.State.WantedCombat!.Players[1].Hp > 0 && server.Store.State.WantedLifecycles[1].Tasks[1100] == 1 &&
            server.Store.State.WantedLifecycles[1].Reputation == 5, "recovered_actor_really_returns_to_play_without_added_penalty");
        _outcomes.Add(new { mode = "return-to-play", originalCooldownSeconds = 1, realNpcCadenceMilliseconds = 1500,
            preservedCooldownTask = 1112, actualNewAcceptance = true, freshSameAssignmentCapture = true, actualNewWarrantTravel = true, actualNewDamageStrike = true });
    }
    private async Task Cooldown()
    {
        var fixture = Fixture("original-cooldown"); await fixture.Seed(); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); RecoveryFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        var menu = await Officer(client);
        var accepted = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options[0]))).Json<WantedLifecycleReply>();
        Check(accepted.ScriptSucceeded && accepted.State!.Tasks[1100] == 1, "cooldown_actual_source_acceptance");
        long acceptedAt = accepted.State!.Tasks[1112];
        Check((await Cancel(client)).ScriptSucceeded, "cooldown_actual_immediate_source_cancel");
        menu = await Officer(client);
        var denied = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options[0]))).Json<WantedLifecycleReply>();
        Check(denied.ScriptSucceeded && denied.State!.Tasks[1100] == 0 && denied.State.Tasks[1112] == acceptedAt &&
            !denied.State.InventoryItems.Any(i => i is { Genre: 2, Detail: 0, Particular: 338 }), "source_gate_rejects_reaccept_before_one_second_without_task_or_warrant");
        clock.Advance(TimeSpan.FromSeconds(2));
        menu = await Officer(client);
        var next = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options[0]))).Json<WantedLifecycleReply>();
        Check(next.ScriptSucceeded && next.State!.Tasks[1100] == 1 && next.State.Tasks[1112] == acceptedAt + 2 && next.State.Reputation == 5,
            "clock_only_elapsed_enables_original_reacceptance_no_extra_penalty");
        Check((await Recovery(client)).State!.TrustedReturnPoint is { SourceMap: 100, RawWorldX: 1607, RawWorldY: 2970 }, "fresh_safe_capture_after_original_cooldown");
    }
}
