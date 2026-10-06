using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class GrowthSuite
{
    private async Task MixedDirtyDrain(bool turnIn)
    {
        string mode = turnIn ? "mixed-turnin" : "mixed-wanted";
        var fixture = Fixture(mode, mode); var clock = new CombatClock(); await fixture.Seed(clock);
        await using var server = fixture.Server(clock); await server.StartAsync();
        await using var canonical = await fixture.Login(server); await using var legacy = await fixture.Login(server, 2);
        await Upgrade(server, canonical, fixture);
        int draws = 0; server.Wanted!.RandomForTest = (_, _) => { draws++; return 91; };
        server.WantedTurnIn!.RandomForTest = (_, _) => { draws++; return 1; };
        var state = (await legacy.Call(WantedOp.StateRequest, new EmptyRequest())).Json<WantedReply>().State!;
        var menu = (await legacy.Call(WantedOp.Open, new WantedOpenRequest { AssignmentId = state.AssignmentId,
            Revision = state.Revision, TargetGeneration = state.Target.Generation })).Json<WantedReply>();
        Check(menu.ScriptSucceeded && menu.Dialogue is not null, "real_legacy_source_menu_before_dirty_case");
        var choice = new WantedChooseRequest { AssignmentId = state.AssignmentId, Session = menu.Dialogue!.Session,
            DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
        WantedTurnInStateView? handoff = null;
        if (turnIn)
        {
            var surrendered = (await legacy.Call(WantedOp.Choose, choice)).Json<WantedReply>();
            Check(surrendered.ScriptSucceeded && surrendered.Saved && surrendered.State!.Tasks[1100] == 2, "real_legacy_surrender_before_turnin_failure");
            handoff = (await legacy.Call(WantedTurnInOp.StateRequest, new EmptyRequest())).Json<WantedTurnInReply>().State!;
        }
        int beforeDraws = draws;
        server.Store.BeforeReplace = () => throw new IOException("fixture_transient_legacy_save_failure");
        try
        {
            if (turnIn)
            {
                var failed = (await legacy.Call(WantedTurnInOp.Finish, new WantedTurnInFinishRequest {
                    AssignmentId = handoff!.AssignmentId, AssignmentRevision = handoff.AssignmentRevision, Revision = handoff.Revision })).Json<WantedTurnInReply>();
                Check(!failed.Saved && !server.WantedTurnIn.IsSaved, "actual_legacy_turnin_dirty_flag_set");
            }
            else
            {
                var failed = (await legacy.Call(WantedOp.Choose, choice)).Json<WantedReply>();
                Check(!failed.Saved && !server.Wanted.IsSaved, "actual_legacy_wanted_dirty_flag_set");
            }
            int canonicalSourceCalls = 0; server.WantedLifecycle!.ObserveHostForTest = _ => canonicalSourceCalls++;
            var dirtySnapshot = await Combat(canonical);
            var dirtyActor = (await canonical.Call(BusinessOp.StateRequest, new EmptyRequest())).Json<BusinessActorState>();
            Check(!dirtySnapshot.Saved && !dirtyActor.Saved && dirtySnapshot.Snapshot!.Player!.Level == 87 && canonicalSourceCalls == 0,
                "read_only_dirty_snapshot_remains_visible_without_source_dispatch");
            clock.Advance(TimeSpan.FromSeconds(2)); await Task.Delay(200);
            Check(server.Store.State.PlayerGrowth[1].Timer?.Phase == "Waiting", "unrelated_growth_timer_waits_during_real_failed_save");
        }
        finally { server.Store.BeforeReplace = null; }
        // No more request is sent to the dirty legacy service. The owning ticker
        // must checkpoint its retained prefix and let the canonical timer run.
        for (int n = 0; server.Store.State.PlayerGrowth[1].Timer?.Phase != "Completed"; n++)
        { Check(n < 60, "scheduler_alone_drains_legacy_dirty_state"); await Task.Delay(50); }
        Check(server.Wanted.IsSaved && server.WantedTurnIn.IsSaved && draws == beforeDraws,
            "legacy_flags_saved_without_reexecuting_source");
        GrowthFixture.RequireCompleted(await GrowthFixture.State(canonical), 0);
        Check(server.Store.State.Gameplay.Actors[2].Level == 86 && server.Store.State.Gameplay.Actors[2].Economy!.Cash == 1234567,
            "legacy_failed_source_earns_no_growth_or_reward");
    }
    private async Task DeferredGrowthPush(string phase)
    {
        var fixture = Fixture("deferred-" + phase); var clock = new CombatClock(); await fixture.Seed(clock);
        await using var server = fixture.Server(clock); await server.StartAsync(); await using var client = await fixture.Login(server);
        var state = await GrowthFixture.State(client); bool reached = false;
        server.PlayerGrowth!.BeforePhaseForTest = observed =>
        {
            if (observed != phase || reached) return;
            reached = true; server.Store.BeforeReplace = () => throw new IOException("fixture_transient_growth_phase_failure");
        };
        try
        {
            var failed = (await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(state.State!))).Json<PlayerGrowthReply>();
            Check(reached && !failed.Saved, "real_deferred_growth_phase_failed_" + phase);
            // A normal combat-page request retires the growth-page context in the
            // real controller mode. Here TCP observes the same page-independent
            // state stream, without another growth read or mutation to resume it.
            await Combat(client); client.Observed.Clear();
        }
        finally { server.Store.BeforeReplace = null; server.PlayerGrowth.BeforePhaseForTest = null; }
        for (int n = 0; server.Store.State.PlayerGrowth[1].Receipt?.Phase != "Completed"; n++)
        { Check(n < 60, "scheduler_resumes_retained_growth_phase"); await Task.Delay(50); }
        var pushedCombat = (await client.WaitFor(WantedCombatOp.Changed)).Json<WantedCombatReply>();
        var pushedActor = client.Observed.Where(p => p.Opcode == BusinessOp.State).Select(p => p.Json<BusinessActorState>()).LastOrDefault();
        Check(pushedActor is { Level: 87, Saved: true } && pushedCombat.Saved &&
            pushedCombat.Snapshot!.Player is { Level: 87, MaxHp: 1620 } && pushedCombat.Snapshot.Player.Stats.AttackMinimum == 169,
            "scheduler_pushes_actual_actor_and_derived_combat_after_" + phase);
        Check(pushedActor!.RequestId == "" && pushedCombat.RequestId == "", "deferred_updates_are_uncorrelated_server_pushes");
    }
    private async Task CompletedSaveRetry()
    {
        var fixture = Fixture("completed-save-retry"); var clock = new CombatClock(); await fixture.Seed(clock);
        await using var server = fixture.Server(clock); await server.StartAsync(); await using var client = await fixture.Login(server);
        int calls = 0; bool reached = false; server.PlayerGrowth!.ObserveHostForTest = _ => calls++;
        var initial = await GrowthFixture.State(client);
        server.PlayerGrowth.BeforePhaseForTest = phase =>
        {
            if (phase != "Completed" || reached) return;
            reached = true; server.Store.BeforeReplace = () => throw new IOException("fixture_transient_final_growth_save_failure");
        };
        try
        {
            var failed = (await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(initial.State!))).Json<PlayerGrowthReply>();
            Check(reached && !failed.Saved && failed.State is { Phase: "Completed", CallbackCompleted: true } &&
                failed.Code == "player_growth_save_failed", "actual_final_save_failure_reports_transient_code");
        }
        finally { server.Store.BeforeReplace = null; server.PlayerGrowth.BeforePhaseForTest = null; }
        int sourceCallsBeforeRetry = calls;
        for (int n = 0; !server.PlayerGrowth.IsSaved; n++)
        { Check(n < 60, "scheduler_retries_final_completed_snapshot"); await Task.Delay(50); }
        var recovered = await GrowthFixture.State(client);
        GrowthFixture.RequireCompleted(recovered, 0, timer: false);
        Check(recovered.Code == "" && calls == sourceCallsBeforeRetry && recovered.State!.SourceReceipts.Count == 5,
            "successful_completed_save_retry_clears_only_transient_error_and_never_replays_source");
    }

}
