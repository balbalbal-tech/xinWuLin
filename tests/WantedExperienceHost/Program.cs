using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

if (args is ["--serve", ..]) { await ExperienceServeFixture.Run(args[1..]); return; }
bool persistenceOnly = args is ["--persistence", ..];
if (persistenceOnly) args = args[1..];
if (args.Length != 3) throw new ArgumentException("repository-root maps-pak fresh-report-output");
await new ExperienceHostSuite(args).Run(persistenceOnly);

internal sealed partial class ExperienceHostSuite
{
    private readonly string _root, _maps, _output;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "wanted-experience-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private readonly List<object> _outcomes = [];
    private int _assertions;
    internal ExperienceHostSuite(string[] args)
    {
        _root = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]); _output = Path.GetFullPath(args[2]);
        if (Directory.Exists(_output)) throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_private); Directory.CreateDirectory(_output);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(_private, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    internal async Task Run(bool persistenceOnly = false)
    {
        try
        {
            if (!persistenceOnly)
            {
                await Test("trusted-context-import-rejects-missing-invalid-stale-and-replacement-atomically", ImportAuthority);
                await Test("startup-requires-source-catalog-and-correct-derived-threshold", StartupAuthority);
            }
            await Test("real-death-exp-write-fails-before-commit-direct-restart-no-replay", () => ExperiencePersistenceFault(afterExperienceCommit: false));
            await Test("real-death-exp-commits-before-checkpoint-fails-direct-restart-no-replay", () => ExperiencePersistenceFault(afterExperienceCommit: true));
            if (!persistenceOnly)
                foreach (var scenario in ExperienceCase.All)
                    await Test(scenario.Mode + "-real-source-accept-combat-reward-turnin-restart", () => Terminal(scenario));
            var report = new { success = true, scenarios = _passed.Count, assertions = _assertions, passed = _passed,
                scope = persistenceOnly ? "two real death experience persistence-failure prefixes and direct restart" : "complete source experience acceptance suite",
                outcomes = _outcomes, persistenceFaults = _persistenceFaults,
                transport = "Production BusinessServer authentication and complete source workflow over loopback TCP",
                fixture = "NEW explicit level86 player state only; idle task1100=0, no assignment, world target, completion or death is injected",
                trustedExperienceImport = true, sourceAcceptance = true, trustedHostArrival = true, actualHpDeath = true,
                sourceDeathReward = !persistenceOnly, sourceCompanions = !persistenceOnly, officerTurnIn = !persistenceOnly, diskReloadAndRestartedAuthentication = true,
                combatRngUnmodified = true, sourceDraws = "Existing friend-test seam only; post-ModifyExp source branch observes unchanged actual level86",
                manualLevelUpImplemented = false, privateFixtureRemoved = true,
                boundaries = new[] { "Finite actor ordinary EXP projection with explicit known native context", "Native bookkeeping and full GS execution remain outside scope", "TCP tests make no rendering or original UI parity claim", "No credentials, tokens or saves exported" } };
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            // Cleanup is part of success and happens before exporting the sanitized report.
            Directory.Delete(_private, true);
            File.WriteAllText(Path.Combine(_output, "report.json"), json + "\n"); Console.WriteLine(json);
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Check(bool condition, string message) { _assertions++; if (!condition) throw new InvalidOperationException("experience_host_assertion:" + message); }
    private async Task Test(string name, Func<Task> action) { await action(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private ExperienceFixture Fixture(string name, ExperienceCase scenario) => new(_root, _maps, Path.Combine(_private, name), scenario);
    private static string Bytes(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
    private static async Task<WantedLifecycleReply> Lifecycle(TcpFixture client) =>
        (await client.Call(WantedLifecycleOp.StateRequest, new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>();
    private static async Task<WantedCombatReply> State(TcpFixture client) =>
        (await client.Call(WantedCombatOp.StateRequest, new WantedCombatStateRequest())).Json<WantedCombatReply>();
    private static bool Rejected(Packet packet) => packet.Opcode == Op.Result ? !packet.Json<ActionResult>().Success : !packet.Json<WantedCombatReply>().Accepted;
    private static WantedCombatTargetRequest Target(WantedCombatSnapshot snapshot, WantedCombatEntityView entity, string id = "") => new()
    { RequestId = id, ProfileGeneration = snapshot.ProfileGeneration, ProfileRevision = snapshot.ProfileRevision,
        CombatRevision = snapshot.CombatRevision, EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration };
    private static WantedLifecycleChooseRequest OfficerChoice(WantedLifecycleReply menu, BusinessOption option, string id) => new()
    { RequestId = id, ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = option.Token };
    private async Task<WantedLifecycleReply> Officer(TcpFixture client)
    {
        var state = (await Lifecycle(client)).State!;
        var menu = (await client.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision })).Json<WantedLifecycleReply>();
        Check(menu.ScriptSucceeded && menu.Saved && menu.Dialogue is not null, "actual source officer dialogue"); return menu;
    }

    private async Task ImportAuthority()
    {
        var fixture = Fixture("import-authority", ExperienceCase.Find("exact86")); await fixture.Seed(importExperience: false);
        using var store = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All);
        var valid = fixture.Import(store); var actor = valid.Players.Single();
        void Reject(TrustedWantedExperienceImport input, string name)
        {
            string before = Bytes(store.State); bool denied = false;
            try { store.ImportWantedExperience(input, fixture.Catalog); }
            catch (Exception error) when (error is InvalidDataException or ArgumentException or NotSupportedException) { denied = true; }
            Check(denied && before == Bytes(store.State), name + " rejected without state mutation");
        }
        Reject(valid with { Policy = null! }, "missing policy");
        Reject(valid with { Policy = valid.Policy with { CatalogSha256 = new string('0', 64) } }, "wrong catalog");
        Reject(valid with { Players = [actor with { Facts = null! }] }, "missing facts");
        Reject(valid with { Players = [actor with { Facts = actor.Facts with { Selector = 1 } }] }, "unsupported selector");
        Reject(valid with { Players = [actor with { Facts = actor.Facts with { Observation = "" } }] }, "unknown observation");
        Reject(valid with { Players = [actor with { CharacterId = 999 }] }, "missing owner");
        Reject(valid with { Players = [actor with { CharacterGeneration = 2 }] }, "stale character generation");
        Reject(valid with { Players = [actor with { ExpectedCombatRevision = actor.ExpectedCombatRevision + 1 }] }, "stale combat revision");
        Reject(valid with { Players = [actor, actor] }, "duplicate player");
        foreach (string missing in new[] { "Predicate5", "Predicate6", "Selector" })
        {
            var raw = JsonNode.Parse(Bytes(valid))!;
            Check(raw["Players"]![0]!["Facts"]!.AsObject().Remove(missing), "test removes known context property " + missing);
            bool denied = false; try { JsonSerializer.Deserialize<TrustedWantedExperienceImport>(raw.ToJsonString(), BusinessStore.Json); }
            catch (JsonException) { denied = true; }
            Check(denied, "JSON missing " + missing + " remains unknown");
        }
        long revision = store.State.WantedCombat!.Players[1].Revision;
        store.ImportWantedExperience(valid, fixture.Catalog);
        var player = store.State.WantedCombat.Players[1];
        Check(player.Experience == fixture.Case.Before && player.NextLevelExperience == fixture.Threshold && player.Revision == revision + 1 &&
            player.Hp == 1500 && store.State.Gameplay.Actors[1].Level == 86 && store.State.WantedCombat.Players[2].ExperienceFacts is null,
            "trusted import derives threshold and preserves actor state and unimported legacy actor");
        Reject(fixture.Import(store), "replacement of known facts");
        var second = fixture.Import(store, 2);
        Reject(second with { Policy = second.Policy with { ConfiguredGlobalCap = 85 } }, "replacement of established global cap");
    }

    private async Task StartupAuthority()
    {
        var fixture = Fixture("startup-authority", ExperienceCase.Find("exact86")); await fixture.Seed();
        var clock = new CombatClock(); bool denied = false;
        try { await using var invalid = fixture.Server(clock, includeExperience: false); }
        catch (InvalidDataException error) when (error.Message == "wanted_experience_catalog_required_for_loaded_policy") { denied = true; }
        Check(denied, "known policy cannot start without configured verified catalog");
        using (var store = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        {
            // Deliberately corrupt only the derived threshold in an isolated negative-test save.
            // No task progression, entity, HP, death, reward or actual level is fabricated.
            store.State.WantedCombat!.Players[1].NextLevelExperience++; store.Save();
        }
        denied = false;
        try { await using var invalid = fixture.Server(clock); }
        catch (InvalidDataException error) when (error.Message == "wanted_experience_player_binding") { denied = true; }
        Check(denied, "host startup deep validation rejects wrong derived threshold");
    }

    private async Task AcceptAndStart(ExperienceFixture fixture, BusinessServer server, TcpFixture client, TcpFixture other)
    {
        var idle = (await Lifecycle(client)).State!; var snapshot = (await State(client)).Snapshot!;
        Check(idle.Stage == "idle" && idle.Tasks[1100] == 0 && idle.Selection is null && idle.Timer500 is null && idle.Region600 is null && snapshot.Entities.Count == 0,
            "fixture begins with no task completion or world target");
        Check(snapshot.Player!.Experience == fixture.Case.Before && snapshot.Player.NextLevelExperience == fixture.Threshold && snapshot.Player.Level == 86 &&
            snapshot.Player.ExperiencePolicy == (fixture.Case.Source ? "source-ordinary-exp-v1" : "explicit-known-no-level-change-v1"), "initial wire experience authority");
        Check((await State(other)).Snapshot!.Player is { Experience: 100, ExperiencePolicy: "explicit-known-no-level-change-v1" }, "no-context actor retains legacy mode");
        var menu = await Officer(client); var accept = OfficerChoice(menu, menu.Dialogue!.Options[0], "source-accept");
        var accepted = (await client.Call(WantedLifecycleOp.Choose, accept)).Json<WantedLifecycleReply>();
        Check(accepted.ScriptSucceeded && accepted.Saved && accepted.State!.Tasks[1100] == 1 && accepted.State.Stage == "waiting-arrival" &&
            accepted.State.Selection is { Map: 204, KillerId: 1036 }, "actual source acceptance chooses task target");
        string before = Bytes(server.Store.State); await client.Call(WantedLifecycleOp.Choose, accept);
        Check(before == Bytes(server.Store.State), "accept replay is inert");
        CombatFixture.Arrive(server); snapshot = (await State(client)).Snapshot!; var entity = snapshot.Entities.Single();
        var target = Target(snapshot, entity);
        before = Bytes(server.Store.State);
        Check(Rejected(await other.Call(WantedCombatOp.OpenTarget, target)), "foreign owner denied");
        Check(Rejected(await client.Call(WantedCombatOp.OpenTarget, target with { CombatRevision = target.CombatRevision - 1 })), "stale combat revision denied");
        Check(Rejected(await client.Call(WantedCombatOp.OpenTarget, target with { EntityGeneration = target.EntityGeneration + 1 })), "stale entity generation denied");
        foreach (string field in new[] { "experience", "level", "experienceFacts", "configuredGlobalCap", "predicate5", "selector" })
        {
            string raw = JsonSerializer.Serialize(target with { RequestId = "forged-" + field }, WireJson.Options);
            Check(Rejected(await client.Raw(WantedCombatOp.Attack, raw[..^1] + ",\"" + field + "\":1}")), "wire cannot set " + field);
        }
        Check(before == Bytes(server.Store.State), "denied requests preserve complete owned state");
        var dialogue = (await client.Call(WantedCombatOp.OpenTarget, target)).Json<WantedCombatReply>();
        Check(dialogue.Accepted && dialogue.Saved && dialogue.Dialogue?.Options.Count == 2, "real source target dialogue");
        var choice = new WantedCombatChooseRequest { RequestId = "source-fight", ProfileGeneration = dialogue.Snapshot!.ProfileGeneration,
            ProfileRevision = dialogue.Snapshot.ProfileRevision, CombatRevision = dialogue.Snapshot.CombatRevision,
            EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration, Session = dialogue.Dialogue!.Session,
            DialogueRevision = dialogue.Dialogue.Revision, Option = dialogue.Dialogue.Options[0].Token };
        before = Bytes(server.Store.State); Check(Rejected(await other.Call(WantedCombatOp.ChooseTarget, choice)) && before == Bytes(server.Store.State), "foreign dialogue session denied");
        var started = (await client.Call(WantedCombatOp.ChooseTarget, choice)).Json<WantedCombatReply>();
        Check(started.Accepted && started.Saved && started.Snapshot!.Entities.Single().Status == "fighting", "source starts actual combat");
    }

    private async Task KillAll(ExperienceFixture fixture, BusinessServer server, TcpFixture client, CombatClock clock)
    {
        int attempts = 0; bool hit = false, mainReward = false, replay = false;
        while (true)
        {
            var snapshot = (await State(client)).Snapshot!; var target = snapshot.Entities.FirstOrDefault(e => e.Status == "fighting");
            Check(snapshot.Player!.Hp > 0, "actual fixture player remains alive"); if (target is null) break;
            if (++attempts > 500) throw new InvalidOperationException("fixture_combat_did_not_resolve");
            clock.Advance(TimeSpan.FromMilliseconds(600)); snapshot = (await State(client)).Snapshot!;
            target = snapshot.Entities.Single(e => e.EntityId == target.EntityId);
            var request = Target(snapshot, target, "actual-attack-" + attempts); var packet = await client.Call(WantedCombatOp.Attack, request);
            if (Rejected(packet))
            {
                string code = packet.Opcode == Op.Result ? packet.Json<ActionResult>().Error : packet.Json<WantedCombatReply>().Code;
                Check(code is "wanted_combat_revision_stale" or "wanted_attack_cooldown", "only authoritative concurrency retry:" + code); continue;
            }
            var reply = packet.Json<WantedCombatReply>();
            hit |= reply.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
            if (!replay)
            {
                string before = Bytes(server.Store.State); var repeated = await client.Call(WantedCombatOp.Attack, request);
                Check(packet.Payload.SequenceEqual(repeated.Payload) && before == Bytes(server.Store.State), "attack replay does not repeat HP RNG or XP effects");
                Check(Rejected(await client.Call(WantedCombatOp.Attack, request with { RequestId = "stale-fresh-id" })) && before == Bytes(server.Store.State), "stale new request cannot duplicate award"); replay = true;
            }
            if (reply.Snapshot!.Entities.Single(e => e.Kind == "main").Status == "dead" && !mainReward)
            {
                mainReward = true; var lifecycle = (await Lifecycle(client)).State!;
                Check(lifecycle.Stage == "ready" && lifecycle.Tasks[1100] == 2 && lifecycle.Tasks[1106] == 1006 && lifecycle.Timer500?.State == "cancelled",
                    "actual death source progresses quest even when native XP gate denies award");
                Check(reply.Snapshot.Player!.Experience == fixture.Case.After && reply.Snapshot.Player.Level == 86 && reply.Snapshot.Player.NextLevelExperience == fixture.Threshold &&
                    reply.Snapshot.Entities.Count(e => e.Kind == "companion" && e.Status == "fighting") == 3, "source XP result and companion branch");
                Check(fixture.LaterSourceLevelBranchObserved && fixture.LaterSourceActualLevel == 86 && fixture.LaterSourceExperience == fixture.Case.After,
                    "source branch after third GetLevel observes unchanged actual level and committed XP");
                var effect = server.Store.State.WantedLifecycles[1].Events.Single(e => e.Kind == "ModifyExp");
                Check(effect.Value == fixture.Case.After - fixture.Case.Before &&
                    effect.Text == $"requested=88752; before={fixture.Case.Before}; after={fixture.Case.After}; applied={fixture.Case.After - fixture.Case.Before}; actualLevel=86",
                    "source effect records requested amount and actual before after applied delta");
            }
        }
        Check(hit && mainReward && server.Store.State.WantedCombat!.Entities.Values.All(e => e.Death is { State: "completed" }), "actual HP deaths dispatch original main and companion sources once");
    }

    private async Task Terminal(ExperienceCase scenario)
    {
        var fixture = Fixture(scenario.Mode, scenario); await fixture.Seed(); var clock = new CombatClock(); string savedCombat, savedLifecycle;
        await using (var server = fixture.Server(clock))
        {
            fixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server); await using var other = await fixture.Login(server, 2);
            await AcceptAndStart(fixture, server, client, other); await KillAll(fixture, server, client, clock);
            var menu = await Officer(client); var turnin = OfficerChoice(menu, menu.Dialogue!.Options.Single(o => o.Text == "我已经杀了"), "source-turn-in");
            var result = (await client.Call(WantedLifecycleOp.Choose, turnin)).Json<WantedLifecycleReply>();
            Check(result.ScriptSucceeded && result.Saved && result.State!.Stage == "completed", "actual source officer turnin");
            fixture.RequireTerminal(server.Store.State);
            string before = Bytes(server.Store.State); await client.Call(WantedLifecycleOp.Choose, turnin);
            Check(before == Bytes(server.Store.State), "turnin replay does not repeat rewards");
            savedCombat = Bytes(server.Store.State.WantedCombat!); savedLifecycle = Bytes(server.Store.State.WantedLifecycles);
            await client.Call(Op.Logout, new EmptyRequest()); await using var reconnected = await fixture.Login(server); await State(reconnected);
            Check(savedCombat == Bytes(server.Store.State.WantedCombat!) && savedLifecycle == Bytes(server.Store.State.WantedLifecycles), "relogin preserves final XP and terminal receipts");
        }
        using (var disk = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        {
            fixture.RequireTerminal(disk.State);
            Check(savedCombat == Bytes(disk.State.WantedCombat!) && savedLifecycle == Bytes(disk.State.WantedLifecycles), "independent stopped-store reload preserves exact state");
        }
        await using (var restarted = fixture.Server(clock))
        {
            restarted.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            await restarted.StartAsync(); await using var client = await fixture.Login(restarted); var snapshot = (await State(client)).Snapshot!; await Lifecycle(client);
            Check(snapshot.Player!.Experience == scenario.After && snapshot.Player.Level == 86 && savedCombat == Bytes(restarted.Store.State.WantedCombat!) &&
                savedLifecycle == Bytes(restarted.Store.State.WantedLifecycles), "fresh host authenticates without replaying death or leveling");
        }
        _outcomes.Add(new { mode = scenario.Mode, before = scenario.Before, requestedDelta = ExperienceCase.Award, appliedDelta = scenario.After - scenario.Before,
            after = scenario.After, nextLevelExperience = fixture.Threshold, actualLevel = 86,
            sourcePolicy = scenario.Source, nativeGateDenied = scenario.Mode.StartsWith("gate-", StringComparison.Ordinal),
            laterSourceLevelBranchObserved = fixture.LaterSourceLevelBranchObserved, persistenceAndRestartVerified = true });
    }
}
