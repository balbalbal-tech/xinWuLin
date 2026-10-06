using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args is ["--serve", ..]) { await WarrantServeFixture.Run(args[1..]); return; }
if (args is ["--verify", ..]) { await WarrantFreshProcess.Verify(args[1..]); return; }
bool persistenceOnly = args is ["--persistence", ..];
if (persistenceOnly) args = args[1..];
if (args.Length != 3) throw new ArgumentException("repository-root maps-pak fresh-report-output");
await new WarrantHostSuite(args).Run(persistenceOnly);

internal sealed partial class WarrantHostSuite
{
    private readonly string _root, _maps, _output;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "wanted-warrant-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private readonly List<object> _outcomes = [];
    private int _assertions;
    internal WarrantHostSuite(string[] args)
    {
        _root = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]); _output = Path.GetFullPath(args[2]);
        if (Directory.Exists(_output)) throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_private); Directory.CreateDirectory(_output);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(_private, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    internal async Task Run(bool persistenceOnly)
    {
        try
        {
            if (!persistenceOnly)
            {
                await Test("stop-only-vip-import-atomic-required-observations-and-generation-fences", ImportAuthority);
                foreach (string mode in new[] { "nonvip", "expired", "unknown" })
                    await Test(mode + "-original-item-use-fails-closed-without-arrival", () => Ineligible(mode));
                await Test("authenticated-ownership-strict-wire-stale-close-and-replay", Authority);
                await Test("vip-expiry-revalidated-at-choice", () => ExpiredChoice(vip: true));
                await Test("deadline-equality-timeout-before-choice", () => ExpiredChoice(vip: false));
                await Test("same-map-without-encounter-no-fabricated-arrival", SameMapWithoutEncounter);
                await Test("validated-near-warrant-capacity-use-denies-with-other-owner-reserve", CapacityDenial);
                await Test("real-source-item-travel-arrival-combat-turnin-and-fresh-restart", Terminal);
            }
            await PersistenceFaults();
            Directory.Delete(_private, true);
            var report = new { success = true, scenarios = _passed.Count, assertions = _assertions, passed = _passed, outcomes = _outcomes,
                transport = "Production BusinessServer authentication and opaque warrant Use/Choose over loopback TCP",
                fixture = "NEW idle task1100=0, no held item, assignment, receipt, target, death or reward imported",
                vipObservation = "NEW isolated signed-int32 task1300=0 and explicit task1301; absence remains Unknown",
                clockPolicyId = WarrantFixture.ClockPolicy, testClock = WarrantClock.Epoch,
                sourceAcceptance = !persistenceOnly, sourceNewWorld = true, sourceFightState = true,
                testHostArrivalUsed = false, clientCoordinatesAccepted = false,
                playerProfile = WarrantFixture.PlayerProfile, playerMaxHp = 1500, initialFightState = 0,
                combatConfiguration = "config/wanted-combat-v1.json; explicitly NEW provisional own combat values",
                combatRngUnmodified = true, sourceDraws = "Existing finite friend-test source draw seam chooses minimum; no combat RNG or HP writes",
                fullOriginalGsOrUiParity = false, privateFixtureRemoved = !Directory.Exists(_private),
                boundaries = new[] { "No walking, terrain collision or GS-to-Unity coordinate proof", "No original GS runtime or prohibited NPC/oldLua branch executed", "No credentials, opaque tokens, raw logs or saves exported" } };
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(_output, "report.json"), json + "\n"); Console.WriteLine(json);
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Check(bool condition, string name) { _assertions++; if (!condition) throw new InvalidOperationException("warrant_host_assertion:" + name); }
    private async Task Test(string name, Func<Task> action) { await action(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private WarrantFixture Fixture(string name) => new(_root, _maps, Path.Combine(_private, name));
    private static string Bytes(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
    private static async Task<WantedLifecycleReply> Lifecycle(TcpFixture client) =>
        (await client.Call(WantedLifecycleOp.StateRequest, new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>();
    private static async Task<WantedCombatReply> Combat(TcpFixture client) =>
        (await client.Call(WantedCombatOp.StateRequest, new WantedCombatStateRequest())).Json<WantedCombatReply>();
    private static async Task<WantedWarrantReply> Warrant(TcpFixture client) =>
        (await client.Call(WantedWarrantOp.StateRequest, new WantedWarrantStateRequest())).Json<WantedWarrantReply>();
    private static bool WarrantRejected(Packet packet) => packet.Opcode == Op.Result ? !packet.Json<ActionResult>().Success : !packet.Json<WantedWarrantReply>().Accepted;
    private static bool CombatRejected(Packet packet) => packet.Opcode == Op.Result ? !packet.Json<ActionResult>().Success : !packet.Json<WantedCombatReply>().Accepted;
    private static WantedWarrantUseRequest UseRequest(WantedWarrantReply reply, string id = "")
    {
        var state = reply.State!;
        // This is the original canonical inventory instance identity, never a GDP-derived id.
        var item = reply.Lifecycle!.InventoryItems.Single(item => item is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 });
        int index = int.Parse(item.Key, NumberStyles.None, CultureInfo.InvariantCulture);
        if (index <= 0 || index.ToString(CultureInfo.InvariantCulture) != item.Key || !state.HeldItemIndexes.Contains(index))
            throw new InvalidOperationException("fixture_canonical_item_identity_failed");
        return new() { RequestId = id, ProfileGeneration = state.ProfileGeneration, LifecycleRevision = state.LifecycleRevision,
            ActorRevision = state.ActorRevision, Revision = state.Revision, ItemIndex = index };
    }
    private static WantedWarrantChooseRequest Choice(WantedWarrantReply menu, int option = 0, string id = "") => new()
    { RequestId = id, ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[option].Token };
    private static WantedLifecycleChooseRequest OfficerChoice(WantedLifecycleReply menu, BusinessOption option, string id = "") => new()
    { RequestId = id, ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = option.Token };
    private async Task<WantedLifecycleReply> Officer(TcpFixture client)
    {
        var state = (await Lifecycle(client)).State!;
        var menu = (await client.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision })).Json<WantedLifecycleReply>();
        Check(menu.ScriptSucceeded && menu.Saved && menu.Dialogue is not null, "source officer menu succeeds"); return menu;
    }
    private async Task<WantedLifecycleReply> Accept(BusinessServer server, TcpFixture client)
    {
        var idle = (await Lifecycle(client)).State!; var before = await Combat(client);
        Check(idle is { Stage: "idle", Selection: null, Timer500: null, Region600: null } && idle.Tasks[1100] == 0 && idle.InventoryItems.Count == 0 && before.Snapshot!.Entities.Count == 0,
            "honest idle fixture has no warrant assignment or target");
        var menu = await Officer(client); var request = OfficerChoice(menu, menu.Dialogue!.Options[0], "source-accept");
        var accepted = (await client.Call(WantedLifecycleOp.Choose, request)).Json<WantedLifecycleReply>();
        Check(accepted.ScriptSucceeded && accepted.Saved && accepted.State!.Tasks[1100] == 1 && accepted.State.Stage == "waiting-arrival" &&
            accepted.State.Selection is { Map: 204, KillerId: 1036 } && accepted.State.InventoryItems.Count(i => i is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 }) == 1,
            "actual source acceptance creates exact placed warrant and selection");
        string saved = Bytes(server.Store.State); await client.Call(WantedLifecycleOp.Choose, request);
        Check(saved == Bytes(server.Store.State) && server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedCombat!.Entities.Count == 0,
            "accept replay inert and acceptance alone is not arrival");
        return accepted;
    }
    private async Task<WantedWarrantReply> Menu(TcpFixture client)
    {
        var reply = await Warrant(client);
        Check(reply.State!.CanUse && reply.Actor!.Saved, "owned held item exposes use");
        return (await client.Call(WantedWarrantOp.Use, UseRequest(reply))).Json<WantedWarrantReply>();
    }
    private static string Trace(WantedHostCall call) => call.Name == "GetTask" ? "GetTask(" + call.Arguments[0].RequireInteger() + ")" : call.Name;

    private async Task ImportAuthority()
    {
        var fixture = Fixture("import"); await fixture.Seed(importVip: false);
        using var store = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All);
        var valid = fixture.Import(store, checked((int)WarrantClock.Epoch.ToUnixTimeSeconds()) + 7200);
        void Reject(Action<JsonObject> change, string name)
        {
            var node = JsonNode.Parse(Bytes(valid))!.AsObject(); change(node); string before = Bytes(store.State); bool denied = false;
            try { store.ImportWantedWarrantVip(JsonSerializer.Deserialize<TrustedWantedWarrantVipImport>(node.ToJsonString(), BusinessStore.Json)!); }
            catch (Exception error) when (error is InvalidDataException or ArgumentException or JsonException) { denied = true; }
            Check(denied && before == Bytes(store.State), name + " fails atomically");
        }
        foreach (string field in new[] { "Task1300", "Task1301", "ClockPolicyId", "ObservedAtUtc", "ObservationVersion", "ObservationRevision" })
            Reject(node => node["Observations"]![0]!.AsObject().Remove(field), "missing " + field);
        Reject(node => node["Observations"]![0]!["ClockPolicyId"] = "unproved-native-epoch", "unknown clock policy");
        Reject(node => node["Observations"]![0]!["Task1301"] = 2147483648L, "out of int32 expiry");
        Reject(node => node["Observations"]![0]!["CharacterId"] = 999, "missing owner");
        Reject(node => node["Observations"]![0]!["CharacterGeneration"] = 2, "stale actor generation");
        Reject(node => node["Observations"]![0]!["ProfileGeneration"] = 999, "stale profile generation");
        Reject(node => node["Observations"]!.AsArray().Add(node["Observations"]![0]!.DeepClone()), "duplicate owner");
        store.ImportWantedWarrantVip(valid);
        Reject(_ => { }, "established observation replacement");
        Check(store.State.Gameplay.Actors[1].Map == 100 && store.State.WantedLifecycles[1].Tasks[1100] == 0 && store.State.WantedLifecycles[1].Inventory.Items.Count == 0,
            "VIP import never fabricates inventory task or movement");
    }

    private async Task Ineligible(string mode)
    {
        var fixture = Fixture(mode); await fixture.Seed(mode); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); WarrantFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        await Accept(server, client); List<string> trace = []; server.WantedWarrant!.ObserveHostForTest = c => trace.Add(Trace(c));
        var menu = await Menu(client);
        Check(menu.Saved && !menu.NewWorldApplied && !menu.FightApplied && menu.Actor is { GsMap: 100, FightState: 0 }, mode + " cannot travel");
        if (mode == "unknown") Check(!menu.ScriptSucceeded && menu.Dialogue is null, "unknown never becomes explicit zero/non-VIP");
        else Check(menu.ScriptSucceeded && menu.Dialogue?.Options.Count == 1 && !menu.Dialogue.Options[0].Text.Contains("传送", StringComparison.Ordinal), "source non-VIP has only close option");
        Check(!trace.Contains("NewWorld") && !trace.Contains("SetFightState") && server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedCombat!.Entities.Count == 0 &&
            server.Store.State.WantedLifecycles[1].Inventory.Items.Count == 1, "ineligible keeps actual warrant and has no fabricated arrival");
        _outcomes.Add(new { mode, noMovement = true, noEntity = true, sourceTrace = trace });
    }

    private async Task Authority()
    {
        var fixture = Fixture("authority"); await fixture.Seed(); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); WarrantFixture.SourceDraws(server); await server.StartAsync();
        await using var anonymous = await TcpFixture.Connect(server.Port);
        Check(WarrantRejected(await anonymous.Call(WantedWarrantOp.StateRequest, new WantedWarrantStateRequest())), "anonymous warrant state denied");
        Check((await anonymous.Call(Op.AuthLogin, new AuthRequest { Username = fixture.First, Password = fixture.Password })).Json<AuthResult>().Success, "unselected authenticates");
        Check(WarrantRejected(await anonymous.Call(WantedWarrantOp.StateRequest, new WantedWarrantStateRequest())), "unselected warrant state denied");
        await using var client = await fixture.Login(server); await using var other = await fixture.Login(server, 2);
        var empty = await Warrant(client);
        Check(!empty.State!.CanUse && empty.State.HeldItemIndexes.Count == 0, "idle without actual warrant unavailable");
        await Accept(server, client); var current = await Warrant(client); var use = UseRequest(current, "owned-use");
        List<string> trace = []; server.WantedWarrant!.ObserveHostForTest = c => trace.Add(Trace(c));
        string before = Bytes(server.Store.State);
        Check(WarrantRejected(await other.Call(WantedWarrantOp.Use, use with { RequestId = "foreign-use" })), "foreign inventory cannot use owner item");
        foreach (var invalid in new[] { use with { ItemIndex = 999 }, use with { ProfileGeneration = use.ProfileGeneration + 1 },
            use with { Revision = use.Revision - 1 }, use with { LifecycleRevision = use.LifecycleRevision - 1 }, use with { ActorRevision = use.ActorRevision - 1 } })
            Check(WarrantRejected(await client.Call(WantedWarrantOp.Use, invalid with { RequestId = Guid.NewGuid().ToString("N") })), "stale item/profile/lifecycle/actor fence denied");
        foreach (string field in new[] { "map", "x", "y", "task1301", "vip", "time", "callback", "characterId", "quantity" })
        {
            string raw = JsonSerializer.Serialize(use with { RequestId = "forged-" + field }, WireJson.Options);
            Check(WarrantRejected(await client.Raw(WantedWarrantOp.Use, raw[..^1] + ",\"" + field + "\":1}")), "strict wire denies " + field);
        }
        string duplicate = JsonSerializer.Serialize(use with { RequestId = "duplicate-key" }, WireJson.Options);
        Check(WarrantRejected(await client.Raw(WantedWarrantOp.Use, duplicate[..^1] + ",\"itemIndex\":1}")), "duplicate field denied");
        Check(before == Bytes(server.Store.State) && trace.Count == 0, "authority failures execute no source and mutate no owned state");
        var menu = (await client.Call(WantedWarrantOp.Use, use)).Json<WantedWarrantReply>();
        Check(menu.Accepted && menu.ScriptSucceeded && menu.Saved && menu.Dialogue?.Options.Count == 2 && !menu.NewWorldApplied && !menu.FightApplied, "source VIP menu is informational until chosen");
        Check(trace.SequenceEqual(new[] { "GetTask(1100)", "GetTask(1103)", "GetTask(1104)", "GetTask(1101)", "GetTask(1112)", "GetTime", "GetTime", "GetTask(1300)", "GetTask(1301)", "Say" }), "exact source OnUse reads both clocks and VIP tasks");
        Check(menu.Dialogue!.Options.All(o => !o.Token.Contains("go_to", StringComparison.Ordinal) && !o.Token.Contains('(')), "wire options are opaque");
        var choice = Choice(menu, id: "stale-choice");
        Check(WarrantRejected(await other.Call(WantedWarrantOp.Choose, choice)), "foreign opaque menu denied");
        await client.Call(WantedWarrantOp.Close, new WantedWarrantCloseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision });
        Check(WarrantRejected(await client.Call(WantedWarrantOp.Choose, choice)), "closed menu cannot be chosen");
        menu = await Menu(client); choice = Choice(menu, id: "logout-choice");
        await client.Call(Op.Logout, new EmptyRequest()); await using var reconnected = await fixture.Login(server);
        Check(WarrantRejected(await reconnected.Call(WantedWarrantOp.Choose, choice)), "logout retires old opaque menu");
        menu = await Menu(reconnected); choice = Choice(menu, id: "rotated-choice");
        await Menu(reconnected);
        Check(WarrantRejected(await reconnected.Call(WantedWarrantOp.Choose, choice)), "newer item menu retires prior menu");
        Check(server.Store.State.Gameplay.Actors[1].Map == 100 && server.Store.State.WantedCombat!.Entities.Count == 0, "stale menu scenarios never cause arrival");
        menu = await Menu(reconnected); choice = Choice(menu, id: "cancelled-quest-choice");
        var officer = await Officer(reconnected);
        var confirm = (await reconnected.Call(WantedLifecycleOp.Choose, OfficerChoice(officer, officer.Dialogue!.Options.Single(o => o.Text.Contains("我不杀了", StringComparison.Ordinal))))).Json<WantedLifecycleReply>();
        var cancelled = (await reconnected.Call(WantedLifecycleOp.Choose, OfficerChoice(confirm, confirm.Dialogue!.Options.Single(o => o.Text.Contains("我就不杀", StringComparison.Ordinal))))).Json<WantedLifecycleReply>();
        Check(cancelled.ScriptSucceeded && cancelled.Saved && cancelled.State!.Tasks[1100] == 0 && cancelled.State.Stage == "cancelled" && cancelled.State.InventoryItems.Count == 0,
            "actual source cancellation removes held warrant and task");
        Check(WarrantRejected(await reconnected.Call(WantedWarrantOp.Choose, choice)) && server.Store.State.Gameplay.Actors[1].Map == 100 && server.Store.State.WantedCombat!.Entities.Count == 0,
            "cancelled and removed warrant cannot execute stale travel choice");
    }

    private async Task ExpiredChoice(bool vip)
    {
        var fixture = Fixture(vip ? "vip-expired-choice" : "quest-expired-choice"); await fixture.Seed(vip ? "short-vip" : "vip"); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); WarrantFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        await Accept(server, client); var menu = await Menu(client); var choice = Choice(menu);
        Check(menu.Dialogue?.Options.Count == 2, "unexpired menu initially offers source travel");
        clock.Advance(TimeSpan.FromSeconds(vip ? 60 : 1800));
        Check(WarrantRejected(await client.Call(WantedWarrantOp.Choose, choice)), "expiry rechecked at choice equality");
        Check(server.Store.State.Gameplay.Actors[1].Map == 100 && server.Store.State.Gameplay.Actors[1].Travel!.FightState == 0 &&
            server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedCombat!.Entities.Count == 0, "expiry never becomes travel or target");
        var lifecycle = (await Lifecycle(client)).State!;
        Check(vip ? lifecycle.Tasks[1100] == 1 : lifecycle is { Stage: "expired", Timer500.State: "fired" } && lifecycle.Tasks[1100] == 0,
            "VIP expiry preserves live quest while deadline equality runs original timeout first");
    }

    private async Task SameMapWithoutEncounter()
    {
        var fixture = Fixture("same-map-without-encounter"); await fixture.Seed(originMap: 204); var clock = new WarrantClock();
        await using var server = fixture.Server(clock); WarrantFixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        await Accept(server, client); var menu = await Menu(client); string actor = Bytes(server.Store.State.Gameplay.Actors[1]);
        var packet = await client.Call(WantedWarrantOp.Choose, Choice(menu));
        Check(WarrantRejected(packet), "same-map pending region without real encounter rejected");
        string code = packet.Opcode == Op.Result ? packet.Json<ActionResult>().Error : packet.Json<WantedWarrantReply>().Code;
        Check(code.Contains("same_map_without_encounter", StringComparison.Ordinal) && actor == Bytes(server.Store.State.Gameplay.Actors[1]) &&
            server.Store.State.WantedMapEntries.Count == 0 && server.Store.State.WantedCombat!.Entities.Count == 0,
            "no fake leave/reentry or direct target creation");
    }

    private async Task<WantedWarrantChooseRequest> Travel(BusinessServer server, WarrantFixture fixture, TcpFixture client)
    {
        var selected = (await Lifecycle(client)).State!.Selection!; List<string> trace = []; bool durableAtFight = false;
        server.WantedWarrant!.ObserveHostForTest = call =>
        {
            trace.Add(Trace(call));
            if (call.Name != "SetFightState") return;
            var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json")), BusinessStore.Json)!;
            var actor = disk.Gameplay.Actors[1]; var p = disk.WantedLifecycles[1];
            durableAtFight = actor.Map == selected.Map && actor.X == selected.RawWorldX + 3 && actor.Y == selected.RawWorldY + 3 && actor.Travel?.FightState == 0 &&
                disk.WantedMapEntries.TryGetValue(1, out var receipt) && receipt.PreviousMap == 100 && receipt.EnteredMap == selected.Map && receipt.ActorRevision == actor.Revision &&
                p.Region600?.State == "registered" && disk.WantedCombat!.Entities.Count == 0;
        };
        var menu = await Menu(client); Check(menu.Dialogue?.Options.Count == 2, "real held VIP warrant has travel plus close");
        trace.Clear(); var choice = Choice(menu, id: "source-warrant-travel"); int observedBeforeTravel = client.Observed.Count;
        var reply = (await client.Call(WantedWarrantOp.Choose, choice)).Json<WantedWarrantReply>();
        Check(!client.Observed.Skip(observedBeforeTravel).TakeWhile(p => p.Opcode != WantedWarrantOp.Reply).Any(p =>
            p.Opcode is WantedWarrantOp.Changed or WantedLifecycleOp.Changed or WantedCombatOp.Changed),
            "correlated source-travel reply precedes its owned arrival and revision pushes");
        Check(reply.Accepted && reply.ScriptSucceeded && reply.NewWorldApplied && reply.FightApplied && reply.Saved, "source NewWorld and Fight1 fully committed");
        Check(trace.SequenceEqual(new[] { "NewWorld", "SetFightState" }) && durableAtFight, "exact source effect order with real durable pre-Fight arrival receipt and no reentrant spawn");
        Check(reply.Actor is { Saved: true, FightState: 1 } && reply.Actor.GsMap == selected.Map && reply.Actor.X == selected.RawWorldX + 3 && reply.Actor.Y == selected.RawWorldY + 3,
            "reply gives actual committed row-plus3 and Fight1");
        Check(!server.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(1) && server.Npc.WorldMemberships().Single(w => w.Map == selected.Map).Actors.Contains(1), "actual membership moved exactly once");
        var combat = (await Combat(client)).Snapshot!; var entity = combat.Entities.Single(e => e.Kind == "main");
        Check(entity.CanTalk && server.Store.State.WantedLifecycles[1].Stage == "world-active" && server.Store.State.WantedMapEntries.Count == 0,
            "normal deferred receipt dispatch creates one reachable source entity and resolves receipt");
        string before = Bytes(server.Store.State); await client.Call(WantedWarrantOp.Choose, choice);
        Check(before == Bytes(server.Store.State) && trace.Count == 2, "same request replay does not move/fight/spawn again after lifecycle journal changed");
        await client.Call(WantedWarrantOp.Choose, choice with { RequestId = "changed-id-replay" });
        Check(before == Bytes(server.Store.State) && trace.Count == 2, "changed requestId cannot replay source travel");
        server.WantedWarrant.ObserveHostForTest = null;
        _outcomes.Add(new { mode = "vip", sourceTrace = trace, durableReceiptBeforeFight = durableAtFight,
            sourceMap = selected.Map, sourceBaseX = selected.RawWorldX, sourceBaseY = selected.RawWorldY,
            actualX = reply.Actor!.X, actualY = reply.Actor.Y, actualFightState = reply.Actor.FightState,
            arrivalDispatchAfterSourceUnwinds = true, sourceTargetCount = 1 });
        return choice;
    }
}
