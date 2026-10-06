using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class CompositionSuite
{
    private async Task UnknownVip()
    {
        var fixture = Fixture("unknown-vip", ExperienceCase.Find("exact86")); await fixture.Seed(knownVip: false);
        var clock = new WarrantClock(); await using var server = fixture.Server(clock);
        fixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        await Accept(server, client); int movementCalls = 0;
        server.WantedWarrant!.ObserveHostForTest = call => { if (call.Name is "NewWorld" or "SetFightState") movementCalls++; };
        var result = await Menu(client); var combat = (await Combat(client)).Snapshot!;
        Check(!result.ScriptSucceeded && result.Dialogue is null && !result.NewWorldApplied && !result.FightApplied &&
            result.Actor is { GsMap: 100, FightState: 0 } && movementCalls == 0 && combat.Entities.Count == 0 &&
            combat.Player is { Experience: 477675627, Level: 86, ExperiencePolicy: "source-ordinary-exp-v1" },
            "source experience facts never fill unknown VIP or fabricate source arrival");
        Check(server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedLifecycles[1].Inventory.Items.Count == 1,
            "unknown VIP retains source-owned warrant without movement or rewards");
        _outcomes.Add(new { mode = "unknown-vip", sourceExperiencePolicy = true, sourceTravelDenied = true, noArrivalOrEntity = true });
    }

    private async Task Terminal(ExperienceCase scenario)
    {
        var fixture = Fixture(scenario.Mode, scenario); await fixture.Seed(); var clock = new WarrantClock();
        string savedCombat, savedLifecycle, savedWarrant; WantedWarrantChooseRequest traveled;
        await using (var server = fixture.Server(clock))
        {
            fixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            await using var other = await fixture.Login(server, 2);
            var initial = (await Combat(client)).Snapshot!.Player!;
            Check(initial.Level == 86 && initial.Experience == scenario.Before && initial.NextLevelExperience == 477764379 && initial.ExperiencePolicy == "source-ordinary-exp-v1",
                "both optional modules expose imported source policy and derived threshold before acceptance");
            var foreign = (await Combat(other)).Snapshot!.Player!;
            Check(foreign.Level == 86 && foreign.Experience == 100 && foreign.NextLevelExperience == 10000000 && foreign.ExperiencePolicy != "source-ordinary-exp-v1",
                "second actor without source facts keeps explicit legacy ledger");
            bool denied = false;
            try { using var competing = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All); }
            catch (IOException) { denied = true; }
            Check(denied, "combined live host excludes concurrent stopped imports");
            await Accept(server, client);
            var held = await Warrant(client); string before = Bytes(server.Store.State);
            Check(WarrantRejected(await other.Call(WantedWarrantOp.Use, UseRequest(held, "foreign-warrant"))) && before == Bytes(server.Store.State),
                "source experience does not weaken actual warrant ownership");
            traveled = await Travel(server, fixture, client);
            Check((await Combat(client)).Snapshot!.Player!.Experience == scenario.Before,
                "source travel and real encounter creation do not grant experience");
            await StartFight(client); await KillAll(fixture, server, client, clock);
            var menu = await Officer(client);
            var turnin = OfficerChoice(menu, menu.Dialogue!.Options.Single(o => o.Text == "我已经杀了"), "source-turn-in");
            var result = (await client.Call(WantedLifecycleOp.Choose, turnin)).Json<WantedLifecycleReply>();
            Check(result.ScriptSucceeded && result.Saved && result.State!.Stage == "completed", "original officer turn-in follows composed source travel and reward");
            fixture.RequireTerminal(server.Store.State);
            var finalWarrant = await Warrant(client); var terminal = (await Combat(client)).Snapshot!.Player!;
            Check(!finalWarrant.State!.CanUse && finalWarrant.State.HeldItemIndexes.Count == 0 && terminal.Experience == scenario.After &&
                terminal.NextLevelExperience == 477764379 && terminal.Level == 86 && terminal.ExperiencePolicy == "source-ordinary-exp-v1",
                "consumed real warrant and final source experience policy both remain authoritative");
            savedCombat = Bytes(server.Store.State.WantedCombat!); savedLifecycle = Bytes(server.Store.State.WantedLifecycles); savedWarrant = Bytes(server.Store.State.WantedWarrants);
            await client.Call(WantedLifecycleOp.Choose, turnin);
            await client.Call(WantedWarrantOp.Choose, traveled with { RequestId = "after-turnin-old-travel" });
            Check(savedCombat == Bytes(server.Store.State.WantedCombat!) && savedLifecycle == Bytes(server.Store.State.WantedLifecycles) && savedWarrant == Bytes(server.Store.State.WantedWarrants),
                "replayed turn-in and obsolete travel cannot duplicate experience or source rewards");
            await client.Call(Op.Logout, new EmptyRequest()); await using var reconnected = await fixture.Login(server);
            await Warrant(reconnected); var relogged = (await Combat(reconnected)).Snapshot!.Player!;
            Check(relogged.Experience == scenario.After && relogged.ExperiencePolicy == "source-ordinary-exp-v1" && savedWarrant == Bytes(server.Store.State.WantedWarrants) &&
                savedCombat == Bytes(server.Store.State.WantedCombat!), "authenticated relogin preserves composed module results");
        }
        using (var disk = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        {
            fixture.RequireTerminal(disk.State);
            Check(savedCombat == Bytes(disk.State.WantedCombat!) && savedLifecycle == Bytes(disk.State.WantedLifecycles) && savedWarrant == Bytes(disk.State.WantedWarrants),
                "independent stopped-store reopen retains exact composition state");
        }
        await using (var restarted = fixture.Server(clock))
        {
            int sourceCalls = 0; restarted.WantedWarrant!.ObserveHostForTest = _ => sourceCalls++;
            restarted.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            await restarted.StartAsync(); await using var client = await fixture.Login(restarted);
            await Warrant(client); var reopened = (await Combat(client)).Snapshot!.Player!;
            await client.Call(WantedWarrantOp.Choose, traveled with { RequestId = "restart-old-travel" });
            fixture.RequireTerminal(restarted.Store.State);
            Check(sourceCalls == 0 && reopened.Level == 86 && reopened.Experience == scenario.After && reopened.ExperiencePolicy == "source-ordinary-exp-v1" &&
                savedCombat == Bytes(restarted.Store.State.WantedCombat!) && savedWarrant == Bytes(restarted.Store.State.WantedWarrants),
                "restarted authenticated host preserves EXP without replaying travel death or level-up");
        }
        await CompositionFreshProcess.Run(fixture, clock, scenario.Mode);
        Check(true, "separate OS process reopens authenticates and exposes both final module states");
        _outcomes.Add(new { mode = scenario.Mode, before = scenario.Before, requestedDelta = ExperienceCase.Award, appliedDelta = scenario.After - scenario.Before,
            after = scenario.After, nextLevelExperience = fixture.Experience.Threshold, actualLevel = 86, sourcePolicy = "source-ordinary-exp-v1",
            storageCap = fixture.Experience.Catalog.StorageCap, nativeGateDenied = scenario.Mode == "gate-cap", configuredGlobalCap = scenario.GlobalCap,
            laterSourceLevelBranchObserved = fixture.Experience.LaterSourceLevelBranchObserved,
            actualSourceTravel = true, actualHpDeath = true, companionSourceDeaths = 3, sourceTurnIn = true,
            stoppedReloadVerified = true, freshProcessAuthenticated = true });
    }
}
