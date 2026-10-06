using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args is ["--serve", ..]) { await GrowthServeFixture.Run(args[1..]); return; }
if (args is ["--verify", ..]) { await GrowthFreshProcess.Verify(args[1..]); return; }
bool warrantOnly = args is ["--warrant", ..]; if (warrantOnly) args = args[1..];
if (args.Length != 3) throw new ArgumentException("repository-root maps-pak fresh-report-output");
await new GrowthSuite(args).Run(warrantOnly);

internal sealed partial class GrowthSuite
{
    private readonly string _root, _maps, _output;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "player-growth-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private readonly List<object> _outcomes = [];
    private int _assertions;
    internal GrowthSuite(string[] args)
    {
        _root = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]); _output = Path.GetFullPath(args[2]);
        if (Directory.Exists(_output)) throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_private); Directory.CreateDirectory(_output);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(_private, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    internal async Task Run(bool warrantOnly = false)
    {
        try
        {
            if (warrantOnly) await Test("actual-growth-source-warrant-travel-next-level87-reward-fresh-process", () => Success("warrant"));
            else
            {
            await Test("trusted-import-facts-owner-revisions-and-atomic-rejections", ImportAuthority);
            foreach (string mode in new[] { "exact", "surplus" }) await Test(mode + "-upgrade-real-next-wanted-reward-fresh-process", () => Success(mode));
            foreach (string mode in new[] { "insufficient", "forbidden", "unknown" }) await Test(mode + "-atomic-refusal-fresh-process", () => Refusal(mode));
            foreach (string sub in new[] { "number", "true", "false", "nil" }) await Test("source-timer-lua-truthiness-" + sub, () => Truthiness(sub));
            await Test("runtime-pk-potential-revision-cooldown-refusals", RuntimeBoundaries);
            await Test("genuine-source-combat-and-npc-downed-refusals", CombatBoundary);
            await Test("mixed-legacy-wanted-failure-scheduler-drains-without-source-replay", () => MixedDirtyDrain(false));
            await Test("mixed-legacy-turnin-failure-scheduler-drains-without-source-replay", () => MixedDirtyDrain(true));
            foreach (string phase in new[] { "Reserved", "ArithmeticApplied" })
                await Test("scheduler-resume-publishes-business-and-combat-" + phase, () => DeferredGrowthPush(phase));
            await Test("completed-save-retry-clears-transient-code-without-source-replay", CompletedSaveRetry);
            await DurableFailures();
            }
            var report = new { success = true, warrantOnly,
                travel = warrantOnly ? "Actual source-created owned warrant, opaque VIP travel choice, durable NewWorld then SetFightState; no trusted test host arrival" : "Canonical reward cases use trusted private host arrival; this is not user-driven warrant travel",
                scenarios = _passed.Count, assertions = _assertions, passed = _passed, outcomes = _outcomes,
                transport = "Production authenticated loopback TCP and actual source wanted acceptance/combat/death/turn-in after manual growth",
                fixture = warrantOnly ? "NEW explicit level86/potential37/FightState0 and known VIP initial facts only; no assignment, entity, arrival, completed task, death, held warrant or reward imported" : "NEW explicit level86 initial facts. Canonical actor1 has no imported assignment, entity, arrival, completed task, death or reward. Separate mixed-compatibility actor2 has an explicitly imported legacy logical target and held warrant; neither is used by the canonical growth/reward workflow.",
                exactUpgrade = "477764379 EXP consumed, potential37 to48, actual level86 to87, next threshold554206680",
                refreshPolicy = "NEW base-plus-gains and source destiny flat-attack effect with preserved HP; not original GS refresh parity",
                separateAuthenticatedOsReopen = true, originalGsExecuted = false, originalUiRendered = false, privateFixtureRemoved = true };
            Directory.Delete(_private, true);
            File.WriteAllText(Path.Combine(_output, "report.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine(JsonSerializer.Serialize(report));
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Check(bool condition, string message) { _assertions++; if (!condition) throw new InvalidOperationException("growth_assertion:" + message); }
    private async Task Test(string name, Func<Task> action) { await action(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private GrowthFixture Fixture(string name, string mode = "exact") => new(_root, _maps, Path.Combine(_private, name), mode);
    private static string Bytes(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
    private static bool Denied(Packet p) => p.Opcode == Op.Result ? !p.Json<ActionResult>().Success : !p.Json<PlayerGrowthReply>().Accepted;
    private static string Code(Packet p) => p.Opcode == Op.Result ? p.Json<ActionResult>().Error : p.Json<PlayerGrowthReply>().Code;
    private static async Task<WantedLifecycleReply> Lifecycle(TcpFixture client) =>
        (await client.Call(WantedLifecycleOp.StateRequest, new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>();
    private static async Task<WantedCombatReply> Combat(TcpFixture client) =>
        (await client.Call(WantedCombatOp.StateRequest, new WantedCombatStateRequest())).Json<WantedCombatReply>();
    private static WantedCombatTargetRequest Target(WantedCombatSnapshot s, WantedCombatEntityView e, string id = "") => new() {
        RequestId = id, ProfileGeneration = s.ProfileGeneration, ProfileRevision = s.ProfileRevision,
        CombatRevision = s.CombatRevision, EntityId = e.EntityId, EntityGeneration = e.EntityGeneration };
    private static WantedLifecycleChooseRequest Choice(WantedLifecycleReply menu, BusinessOption option, string id) => new() {
        RequestId = id, ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = option.Token };
    private async Task<WantedLifecycleReply> Officer(TcpFixture client)
    {
        var p = (await Lifecycle(client)).State!;
        var menu = (await client.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest { ProfileGeneration = p.ProfileGeneration, Revision = p.Revision })).Json<WantedLifecycleReply>();
        Check(menu.ScriptSucceeded && menu.Saved && menu.Dialogue is not null, "source_officer_dialogue"); return menu;
    }
    private async Task ImportAuthority()
    {
        var fixture = Fixture("imports", "unknown"); var clock = new CombatClock(); await fixture.Seed(clock);
        using var store = new BusinessStore(fixture.SavePath);
        var valid = fixture.Import(store, clock); var player = valid.Players.Single();
        void Reject(Jianxia2.BusinessHost.PlayerGrowth.TrustedPlayerGrowthImport input, string name)
        {
            string before = Bytes(store.State); bool rejected = false;
            try { store.ImportPlayerGrowth(input, fixture.Experience.Catalog); }
            catch (Exception e) when (e is InvalidDataException or ArgumentException or NotSupportedException) { rejected = true; }
            Check(rejected && before == Bytes(store.State), "atomic_import_refusal_" + name);
        }
        Reject(valid with { Players = [player, player] }, "duplicate_owner");
        Reject(valid with { Players = [player with { CharacterId = 999 }] }, "unknown_owner");
        Reject(valid with { Players = [player with { CharacterGeneration = 2 }] }, "character_generation");
        Reject(valid with { Players = [player with { ProfileGeneration = player.ProfileGeneration + 1 }] }, "profile_generation");
        Reject(valid with { Players = [player with { ExpectedActorRevision = player.ExpectedActorRevision + 1 }] }, "actor_revision");
        Reject(valid with { Players = [player with { ExpectedLifecycleRevision = player.ExpectedLifecycleRevision + 1 }] }, "lifecycle_revision");
        Reject(valid with { Players = [player with { ExpectedCombatRevision = player.ExpectedCombatRevision + 1 }] }, "combat_revision");
        Reject(valid with { Players = [player with { Potential = -1 }] }, "potential");
        Reject(valid with { Players = [player with { Context = player.Context with { OwnedBook = player.Context.OwnedBook! with { CharacterId = 2 } } }] }, "foreign_equipped_book");
        foreach (string member in new[] { "UpgradeForbidden", "PkEnmity", "Tasks", "ReadSpeed", "OwnedBook" })
        {
            var raw = JsonNode.Parse(Bytes(valid))!; raw["Players"]![0]!["Context"]!.AsObject().Remove(member);
            bool rejected = false;
            try { JsonSerializer.Deserialize<Jianxia2.BusinessHost.PlayerGrowth.TrustedPlayerGrowthImport>(raw.ToJsonString(), BusinessStore.Json); }
            catch (JsonException) { rejected = true; }
            Check(rejected, "missing_explicit_fact_unknown_" + member);
        }
        store.ImportPlayerGrowth(valid, fixture.Experience.Catalog);
        Check(store.State.Gameplay.Actors[1].Potential == 37 && store.State.Gameplay.Actors[1].Level == 86 && store.State.WantedCombat!.Players[1].Experience == fixture.Balance, "import_preserves_actual_arithmetic");
        Reject(fixture.Import(store, clock), "established_facts_replacement");
    }
    private async Task Fences(BusinessServer server, TcpFixture client, TcpFixture other, PlayerGrowthStateView g)
    {
        var request = GrowthFixture.Request(g); string before = Bytes(server.Store.State);
        foreach (var pair in new[] {
            ("profile", request with { ProfileGeneration = g.ProfileGeneration + 1 }),
            ("growth", request with { Revision = g.Revision + 1 }),
            ("actor", request with { ActorRevision = g.ActorRevision + 1 }),
            ("lifecycle", request with { LifecycleRevision = g.LifecycleRevision + 1 }),
            ("combat", request with { CombatRevision = g.CombatRevision + 1 }) })
            Check(Denied(await client.Call(PlayerGrowthOp.Upgrade, pair.Item2)) && before == Bytes(server.Store.State), "stale_" + pair.Item1 + "_is_atomic");
        Check(Denied(await other.Call(PlayerGrowthOp.Upgrade, request)) && before == Bytes(server.Store.State), "foreign_account_cannot_upgrade_owner");
        foreach (string member in new[] { "profileGeneration", "revision", "actorRevision", "lifecycleRevision", "combatRevision" })
        {
            var raw = JsonNode.Parse(JsonSerializer.Serialize(request with { RequestId = "missing-" + member }, WireJson.Options))!.AsObject();
            raw.Remove(member);
            Check(Denied(await client.Raw(PlayerGrowthOp.Upgrade, raw.ToJsonString())) && before == Bytes(server.Store.State), "missing_request_fence_" + member);
        }
        var duplicated = JsonSerializer.Serialize(request with { RequestId = "duplicate-revision" }, WireJson.Options);
        Check(Denied(await client.Raw(PlayerGrowthOp.Upgrade, duplicated[..^1] + ",\"revision\":1}")) && before == Bytes(server.Store.State), "duplicate_request_fence_rejected");
        foreach (string member in new[] { "level", "experience", "potential", "characterId", "tasks", "refreshPolicy", "upgradeForbidden", "profile" })
        {
            string raw = JsonSerializer.Serialize(request with { RequestId = "forged-" + member }, WireJson.Options);
            Check(Denied(await client.Raw(PlayerGrowthOp.Upgrade, raw[..^1] + ",\"" + member + "\":1}")) && before == Bytes(server.Store.State), "wire_cannot_inject_" + member);
        }
    }
    private async Task<PlayerGrowthReply> Upgrade(BusinessServer server, TcpFixture client, GrowthFixture fixture)
    {
        var before = await GrowthFixture.State(client); var old = before.Combat!.Player!;
        Check(before.Saved && before.State!.CanUpgrade && before.State.Potential == 37 && old.Level == 86, "known_server_growth_eligibility");
        var request = GrowthFixture.Request(before.State!, "actual-growth");
        var packet = await client.Call(PlayerGrowthOp.Upgrade, request); var upgraded = packet.Json<PlayerGrowthReply>();
        Check(upgraded.Accepted && upgraded.Saved, "actual_upgrade_accepted_and_durable");
        GrowthFixture.RequireCompleted(upgraded, fixture.Remaining, timer: false);
        Check(upgraded.Combat!.Player!.Hp == old.Hp && upgraded.Combat.Player.Stats.AttackMinimum == old.Stats.AttackMinimum + 12 + 97 &&
            upgraded.Combat.Player.Stats.AttackMaximumExclusive == old.Stats.AttackMaximumExclusive + 12 + 97 &&
            upgraded.Combat.Player.Stats.Hit == old.Stats.Hit + 10 && upgraded.Combat.Player.Stats.Dodge == old.Stats.Dodge + 2 &&
            upgraded.Combat.Player.Stats.FixedDefense == old.Stats.FixedDefense + 1, "declared_refresh_and_destiny_effect_preserve_hp");
        Check(server.WantedWorld!.FilterIncomingPlayerDamage(1, "poison", 123) == 0 &&
            server.WantedWorld!.FilterIncomingPlayerDamage(1, "physical", 123) == 123 &&
            (!server.Store.State.WantedCombat!.Players.ContainsKey(2) || server.WantedWorld!.FilterIncomingPlayerDamage(2, "poison", 123) == 123), "declared_poison_filter_effect_is_owner_bound_and_preserves_physical_damage");
        string state = Bytes(server.Store.State); var duplicate = await client.Call(PlayerGrowthOp.Upgrade, request);
        Check(packet.Payload.SequenceEqual(duplicate.Payload) && state == Bytes(server.Store.State), "request_replay_byte_identical_no_double_growth");
        await client.Call(PlayerGrowthOp.Upgrade, request with { RequestId = "repeat-fresh-id" });
        Check(state == Bytes(server.Store.State), "fresh_id_replay_cannot_apply_second_upgrade");
        return upgraded;
    }
    private async Task Timer(BusinessServer server, TcpFixture client, CombatClock clock, long experience, bool reads = true)
    {
        clock.Advance(TimeSpan.FromMilliseconds(1100));
        PlayerGrowthReply reply;
        for (int n = 0;; n++)
        {
            reply = await GrowthFixture.State(client);
            if (reply.State!.Timer?.Phase == "Completed") break;
            Check(n < 50, "bounded_real_growth_timer_completion"); await Task.Delay(50);
        }
        GrowthFixture.RequireCompleted(reply, experience, reads: reads);
        string before = Bytes(server.Store.State); clock.Advance(TimeSpan.FromSeconds(5)); await Task.Delay(150); await GrowthFixture.State(client);
        Check(before == Bytes(server.Store.State), "one_shot_timer_no_repeat_after_due");
    }
    private async Task Refusal(string mode)
    {
        var fixture = Fixture(mode, mode); var clock = new CombatClock(); await fixture.Seed(clock);
        await using (var server = fixture.Server(clock))
        {
            await server.StartAsync(); await using var client = await fixture.Login(server);
            var state = await GrowthFixture.State(client); string before = Bytes(server.Store.State);
            Check(state.Saved && state.State is { CanUpgrade: false }, "server_refuses_" + mode);
            var reply = await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(state.State!));
            Check(Denied(reply) && before == Bytes(server.Store.State), "refusal_mutates_nothing_" + mode);
            Check(state.Actor!.Level == 86 && state.Combat!.Player!.Experience == fixture.Balance &&
                state.State!.Potential == (mode == "unknown" ? null : 37), "unknown_does_not_invent_potential_" + mode);
            _outcomes.Add(new { mode, code = Code(reply), balance = fixture.Balance });
        }
        await GrowthFreshProcess.Run(fixture, clock, "refused", fixture.Balance);
    }
    private async Task Truthiness(string subData)
    {
        var fixture = Fixture("truth-" + subData); var clock = new CombatClock(); await fixture.Seed(clock, subData);
        var calls = new List<WantedHostCall>();
        await using (var server = fixture.Server(clock))
        {
            server.PlayerGrowth!.ObserveHostForTest = calls.Add;
            await server.StartAsync(); await using var client = await fixture.Login(server);
            await Upgrade(server, client, fixture); await Timer(server, client, clock, fixture.Remaining, subData is "number" or "true");
            Check(!calls.Any(c => c.Name == "SetTask" && c.Arguments[0].RequireInteger() == 3510), "task3510_is_read_only_in_real_source");
            Check(calls.Count(c => c.Name == "SetReadSpeed") == (subData is "number" or "true" ? 1 : 0), "actual_lua_truthiness_" + subData);
            Check(calls.Any(c => c.Name == "GetSubData") && calls.Any(c => c.Name == "GetTask" && c.Arguments[0].RequireInteger() == 3510), "real_source_calls_observed");
            var names = calls.Select(c => c.Name).ToList();
            Check(names.IndexOf("CreateTrigger") < names.IndexOf("ContinueTimer") && names.IndexOf("ContinueTimer") < names.IndexOf("CastState") &&
                names.LastIndexOf("CastState") < names.IndexOf("SetTask") && names.IndexOf("SetTask") < names.IndexOf("GetPKEnmityState"), "real_source_callback_effect_order");
        }
        await GrowthFreshProcess.Run(fixture, clock, "completed", 0, reads: subData is "number" or "true");
    }
    private async Task Success(string mode)
    {
        var fixture = Fixture(mode, mode); var clock = new CombatClock(); await fixture.Seed(clock);
        await using (var server = fixture.Server(clock))
        {
            fixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server); await using var other = await fixture.Login(server, 2);
            var state = await GrowthFixture.State(client); await Fences(server, client, other, state.State!);
            await Upgrade(server, client, fixture); await Timer(server, client, clock, fixture.Remaining);
            await WantedAfterGrowth(fixture, server, client, clock);
            GrowthFixture.RequireCompleted(await GrowthFixture.State(client), fixture.Remaining + GrowthFixture.Award87);
        }
        await GrowthFreshProcess.Run(fixture, clock, "rewarded", fixture.Remaining + GrowthFixture.Award87);
        _outcomes.Add(new { mode, actualLevel = 87, potentialBefore = 37, potentialAfter = 48, consumed = GrowthFixture.Cost,
            surplusRetained = fixture.Remaining, testHostArrivalUsed = mode != "warrant", nextWantedAward = GrowthFixture.Award87, nextThreshold = GrowthFixture.Next, separateAuthenticatedOsReopen = true });
    }
}
