using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class WarrantHostSuite
{
    private static WantedCombatTargetRequest Target(WantedCombatSnapshot snapshot, WantedCombatEntityView entity, string id = "") => new()
    { RequestId = id, ProfileGeneration = snapshot.ProfileGeneration, ProfileRevision = snapshot.ProfileRevision,
        CombatRevision = snapshot.CombatRevision, EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration };

    private async Task StartFight(TcpFixture client)
    {
        var snapshot = (await Combat(client)).Snapshot!; var entity = snapshot.Entities.Single(e => e.Kind == "main");
        var menu = (await client.Call(WantedCombatOp.OpenTarget, Target(snapshot, entity))).Json<WantedCombatReply>();
        Check(menu.Accepted && menu.Saved && menu.Dialogue?.Options.Count == 2, "source-created target opens original talk menu");
        var choice = new WantedCombatChooseRequest { ProfileGeneration = menu.Snapshot!.ProfileGeneration,
            ProfileRevision = menu.Snapshot.ProfileRevision, CombatRevision = menu.Snapshot.CombatRevision,
            EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration,
            Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
        var result = (await client.Call(WantedCombatOp.ChooseTarget, choice)).Json<WantedCombatReply>();
        Check(result.Accepted && result.Saved && result.Snapshot!.Entities.Single().Status == "fighting", "original source choice starts actual owned combat");
    }

    private async Task KillAll(BusinessServer server, TcpFixture client, WarrantClock clock)
    {
        int attempts = 0; bool hit = false, reward = false;
        while (true)
        {
            var snapshot = (await Combat(client)).Snapshot!; var target = snapshot.Entities.FirstOrDefault(e => e.Status == "fighting");
            Check(snapshot.Player!.Hp > 0, "explicit acceptance profile remains genuinely alive"); if (target is null) break;
            if (++attempts > 500) throw new InvalidOperationException("fixture_combat_did_not_resolve");
            clock.Advance(TimeSpan.FromMilliseconds(600)); snapshot = (await Combat(client)).Snapshot!;
            target = snapshot.Entities.Single(e => e.EntityId == target.EntityId);
            var request = Target(snapshot, target, "actual-attack-" + attempts); var packet = await client.Call(WantedCombatOp.Attack, request);
            if (CombatRejected(packet))
            {
                string code = packet.Opcode == Op.Result ? packet.Json<ActionResult>().Error : packet.Json<WantedCombatReply>().Code;
                Check(code is "wanted_combat_revision_stale" or "wanted_attack_cooldown", "only real authoritative attack concurrency retries:" + code); continue;
            }
            var reply = packet.Json<WantedCombatReply>();
            hit |= reply.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
            if (reply.Snapshot!.Entities.Single(e => e.Kind == "main").Status == "dead" && !reward)
            {
                reward = true; var lifecycle = (await Lifecycle(client)).State!;
                Check(lifecycle is { Stage: "ready", Timer500.State: "cancelled" } && lifecycle.Tasks[1100] == 2 && lifecycle.Tasks[1106] == 1006,
                    "real HP death executes original task completion");
                Check(reply.Snapshot.Player!.Experience == 100 + 86 * 86 * 12 && reply.Snapshot.Player.Level == 86 &&
                    reply.Snapshot.Entities.Count(e => e.Kind == "companion" && e.Status == "fighting") == 3,
                    "source main death awards exact experience and three real companions");
            }
        }
        Check(hit && reward && server.Store.State.WantedCombat!.Entities.Values.All(e => e.Death is { State: "completed" }),
            "actual main and companion HP deaths fully dispatch their original sources");
    }

    private async Task Terminal()
    {
        var fixture = Fixture("terminal"); await fixture.Seed(); var clock = new WarrantClock();
        string savedCombat, savedLifecycle, savedWarrant; WantedWarrantChooseRequest traveled;
        await using (var server = fixture.Server(clock))
        {
            WarrantFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
            bool leaseDenied = false;
            try { using var competing = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All); }
            catch (IOException) { leaseDenied = true; }
            Check(leaseDenied, "live host exclusive save lease forbids trusted import");
            await Accept(server, client); traveled = await Travel(server, fixture, client);

            // Reusing the held item in its real destination does not synthesize map entry.
            var snapshot = (await Combat(client)).Snapshot!; long originalEntity = snapshot.Entities.Single().EntityId;
            var menu = await Menu(client); int moveCalls = 0, fightCalls = 0;
            server.WantedWarrant!.ObserveHostForTest = call => { if (call.Name == "NewWorld") moveCalls++; if (call.Name == "SetFightState") fightCalls++; };
            var same = (await client.Call(WantedWarrantOp.Choose, Choice(menu))).Json<WantedWarrantReply>();
            Check(same.ScriptSucceeded && same.Saved && same.NewWorldApplied && same.FightApplied && moveCalls == 1 && fightCalls == 1 &&
                server.Store.State.WantedMapEntries.Count == 0 && (await Combat(client)).Snapshot!.Entities.Single().EntityId == originalEntity,
                "same-map actual encounter permits source reposition without second arrival or spawn");
            server.WantedWarrant.ObserveHostForTest = null;
            await StartFight(client); await KillAll(server, client, clock);
            menu = await Menu(client);
            Check(menu.ScriptSucceeded && menu.Saved && menu.Dialogue is null && !menu.NewWorldApplied && !menu.FightApplied,
                "completed-task source item branch is informational and does not move");
            var officer = await Officer(client); var turnin = OfficerChoice(officer, officer.Dialogue!.Options.Single(o => o.Text == "我已经杀了"), "source-turn-in");
            var result = (await client.Call(WantedLifecycleOp.Choose, turnin)).Json<WantedLifecycleReply>();
            Check(result.ScriptSucceeded && result.Saved && result.State!.Stage == "completed", "original officer turn-in completes real quest");
            WarrantFixture.RequireTerminal(server.Store.State);
            var finalWarrant = await Warrant(client);
            Check(!finalWarrant.State!.CanUse && finalWarrant.State.HeldItemIndexes.Count == 0, "source-consumed actual warrant cannot be used after turn-in");
            var rewardItem = finalWarrant.Lifecycle!.InventoryItems.Single();
            Check(WarrantRejected(await client.Call(WantedWarrantOp.Use, new WantedWarrantUseRequest {
                ProfileGeneration = finalWarrant.State.ProfileGeneration, Revision = finalWarrant.State.Revision,
                LifecycleRevision = finalWarrant.State.LifecycleRevision, ActorRevision = finalWarrant.State.ActorRevision,
                ItemIndex = int.Parse(rewardItem.Key, System.Globalization.CultureInfo.InvariantCulture) })),
                "actual source reward item with another GDP cannot impersonate warrant");
            savedCombat = Bytes(server.Store.State.WantedCombat!); savedLifecycle = Bytes(server.Store.State.WantedLifecycles); savedWarrant = Bytes(server.Store.State.WantedWarrants);
            await client.Call(WantedLifecycleOp.Choose, turnin);
            Check(savedCombat == Bytes(server.Store.State.WantedCombat!) && savedLifecycle == Bytes(server.Store.State.WantedLifecycles), "turnin replay preserves all actual rewards");
            await client.Call(Op.Logout, new EmptyRequest()); await using var reconnected = await fixture.Login(server);
            await Warrant(reconnected); await Combat(reconnected);
            Check(savedWarrant == Bytes(server.Store.State.WantedWarrants) && savedCombat == Bytes(server.Store.State.WantedCombat!), "relogin retains independent warrant receipt and combat result");
        }
        using (var disk = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        {
            WarrantFixture.RequireTerminal(disk.State);
            Check(savedCombat == Bytes(disk.State.WantedCombat!) && savedLifecycle == Bytes(disk.State.WantedLifecycles) && savedWarrant == Bytes(disk.State.WantedWarrants),
                "fresh stopped-store reopen retains exact final lifecycle combat and warrant");
        }
        await using (var restarted = fixture.Server(clock))
        {
            int calls = 0; restarted.WantedWarrant!.ObserveHostForTest = _ => calls++;
            restarted.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            await restarted.StartAsync(); await using var client = await fixture.Login(restarted); await Warrant(client); await Combat(client);
            await client.Call(WantedWarrantOp.Choose, traveled with { RequestId = "restart-old-source-choice" });
            WarrantFixture.RequireTerminal(restarted.Store.State);
            Check(calls == 0 && savedCombat == Bytes(restarted.Store.State.WantedCombat!) && savedWarrant == Bytes(restarted.Store.State.WantedWarrants),
                "fresh process-equivalent authenticated host never reruns accepted or rotated source travel");
        }
        await WarrantFreshProcess.Run(fixture, clock, "vip");
        Check(true, "separate operating-system process reopens exact save and authenticates without source replay");
        _outcomes.Add(new { mode = "complete-chain", actualSourceAcceptance = true, actualSourceTravel = true, sameMapNoSecondEntry = true,
            actualHpDeath = true, sourceCompanionDeaths = 3, sourceRewards = true, originalOfficerTurnIn = true,
            diskReloadAndRestartedAuth = true, actualFreshProcessAuthenticated = true, experienceBefore = 100, experienceAfter = 100 + 86 * 86 * 12, actualLevel = 86 });
    }
}
