using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

if (args is ["--serve", ..]) { await CombatServeFixture.Run(args[1..]); return; }
if (args.Length != 3) throw new ArgumentException("repository-root maps-pak fresh-report-output");
await new CombatHostSuite(args).Run();

internal sealed class CombatHostSuite
{
    private readonly string _root, _maps, _output;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "wanted-combat-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private int _assertions;
    internal CombatHostSuite(string[] args)
    {
        _root = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]); _output = Path.GetFullPath(args[2]);
        if (Directory.Exists(_output)) throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_private); Directory.CreateDirectory(_output);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(_private, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    internal async Task Run()
    {
        try
        {
            await Test("authenticated-owned-world-target-strict-wire-and-stale-replay", Authority);
            await Test("actual-hp-death-source-companions-officer-turnin-relogin-restart", () => Terminal("defeat"));
            await Test("source-surrender-no-death-reward-officer-turnin-restart", () => Terminal("surrender"));
            await Test("source-expiry-after-real-fight-no-death-or-rewards-restart", () => Terminal("expiry"));
            await Test("ordinary180hp-real-npc-cadence-downed-relogin-no-revival", Downed);
            var report = new { success = true, scenarios = _passed.Count, assertions = _assertions, passed = _passed,
                transport = "Production BusinessServer authentication, selection and combat over actual loopback TCP",
                fixture = "NEW idle task1100=0 with no assignment, timer, region or entity; explicit player stats, XP100, threshold10000000, six counters7",
                sourceAcceptance = true, trustedHostArrival = true, sourceTargetDialogue = true, actualHpDeath = true,
                sourceDeathReward = true, sourceCompanions = true, officerTurnIn = true, reloginAndRestart = true,
                acceptancePlayerMaxHp = 1500, separateOrdinaryDownedPlayerMaxHp = 180, combatRngUnmodified = true,
                sourceDraws = "fixed friend-test source draws only; production combat RNG remains private and authoritative",
                boundaries = new[] { "NEW provisional combat values; no original GS parity claim", "No client movement, clocks, task completion or damage injection", "No credentials, tokens or saves exported", "TCP suite does not prove rendering or manual input" } };
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(_output, "report.json"), json + "\n"); Console.WriteLine(json);
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Check(bool condition, string message) { _assertions++; if (!condition) throw new InvalidOperationException("combat_host_assertion:" + message); }
    private async Task Test(string name, Func<Task> action) { await action(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private async Task<CombatFixture> Seed(string name, bool ordinary = false)
    { var f = new CombatFixture(_root, _maps, Path.Combine(_private, name)); await f.Seed(ordinary); return f; }
    private static string Bytes(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
    private static async Task<WantedLifecycleReply> Lifecycle(TcpFixture client) =>
        (await client.Call(WantedLifecycleOp.StateRequest, new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>();
    private static async Task<WantedCombatReply> State(TcpFixture client) =>
        (await client.Call(WantedCombatOp.StateRequest, new WantedCombatStateRequest())).Json<WantedCombatReply>();
    private static WantedCombatTargetRequest Target(WantedCombatSnapshot snapshot, WantedCombatEntityView e, string id = "") => new()
    { RequestId = id, ProfileGeneration = snapshot.ProfileGeneration, ProfileRevision = snapshot.ProfileRevision,
        CombatRevision = snapshot.CombatRevision, EntityId = e.EntityId, EntityGeneration = e.EntityGeneration };
    private static WantedCombatChooseRequest Choice(WantedCombatReply menu, string id = "") => new()
    {
        RequestId = id, ProfileGeneration = menu.Snapshot!.ProfileGeneration, ProfileRevision = menu.Snapshot.ProfileRevision,
        CombatRevision = menu.Snapshot.CombatRevision, EntityId = menu.Snapshot.Entities.Single(e => e.Kind == "main").EntityId,
        EntityGeneration = menu.Snapshot.Entities.Single(e => e.Kind == "main").EntityGeneration,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token
    };
    private static bool Rejected(Packet packet) => packet.Opcode == Op.Result ? !packet.Json<ActionResult>().Success : !packet.Json<WantedCombatReply>().Accepted;
    private async Task<WantedLifecycleReply> Officer(TcpFixture client)
    {
        var state = (await Lifecycle(client)).State!;
        var reply = (await client.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision })).Json<WantedLifecycleReply>();
        Check(reply.ScriptSucceeded && reply.Saved && reply.Dialogue is not null, "actual source officer menu"); return reply;
    }
    private static WantedLifecycleChooseRequest OfficerChoice(WantedLifecycleReply menu, BusinessOption option, string id = "") => new()
    { RequestId = id, ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = option.Token };
    private async Task Accept(BusinessServer server, TcpFixture client)
    {
        var idle = await Lifecycle(client); var world = await State(client);
        Check(idle.State is { Stage: "idle", Selection: null, Timer500: null, Region600: null } && idle.State.Tasks[1100] == 0 &&
            world.Snapshot!.Entities.Count == 0 && world.Snapshot.Player is { Experience: 100, NextLevelExperience: 10000000 }, "NEW imported idle state only");
        var menu = await Officer(client); var request = OfficerChoice(menu, menu.Dialogue!.Options[0], "source-accept");
        var result = (await client.Call(WantedLifecycleOp.Choose, request)).Json<WantedLifecycleReply>();
        Check(result.ScriptSucceeded && result.Saved && result.State!.Tasks[1100] == 1 && result.State.Stage == "waiting-arrival" &&
            result.State.Tasks[1105] == 0 && result.State.Selection is { Map: 204, KillerId: 1036 } && server.Store.State.WantedLifecycles[1].Draws.Count == 4, "actual source acceptance four draws and no invented entity");
        string before = Bytes(server.Store.State.WantedLifecycles);
        await client.Call(WantedLifecycleOp.Choose, request);
        Check(before == Bytes(server.Store.State.WantedLifecycles), "accept replay does not duplicate source task");
        CombatFixture.Arrive(server);
        var snapshot = (await State(client)).Snapshot!; var e = snapshot.Entities.Single();
        Check(e.Kind == "main" && e.Status == "talk" && e.CanTalk && e.Hp == e.MaxHp && e.SourceMap == 204 &&
            e.RawWorldX == snapshot.Player!.RawWorldX && e.RawWorldY == snapshot.Player.RawWorldY, "source created actual entity at held raw coordinates");
    }
    private async Task<WantedCombatReply> Start(TcpFixture client)
    {
        var snapshot = (await State(client)).Snapshot!; var e = snapshot.Entities.Single(e => e.Kind == "main");
        var menu = (await client.Call(WantedCombatOp.OpenTarget, Target(snapshot, e))).Json<WantedCombatReply>();
        Check(menu.Accepted && menu.Saved && menu.Dialogue?.Options.Count == 2 && menu.Dialogue.Title.Contains(e.Name), "real source target dialogue");
        var reply = (await client.Call(WantedCombatOp.ChooseTarget, Choice(menu, "source-fight-choice"))).Json<WantedCombatReply>();
        Check(reply.Accepted && reply.Saved, "real source target choice"); return reply;
    }
    private async Task Authority()
    {
        var f = await Seed("authority"); var clock = new CombatClock(); await using var server = f.Server(clock);
        CombatFixture.SourceDraws(server, "defeat"); await server.StartAsync();
        await using var anonymous = await TcpFixture.Connect(server.Port);
        Check((await anonymous.Call(WantedCombatOp.StateRequest, new WantedCombatStateRequest())).Json<ActionResult>().Error == "authentication_required", "anonymous combat denied");
        await using var a = await f.Login(server); await using var b = await f.Login(server, 2); await Accept(server, a);
        var snapshot = (await State(a)).Snapshot!; var entity = snapshot.Entities.Single(); var request = Target(snapshot, entity);
        string before = Bytes(server.Store.State);
        Check(Rejected(await b.Call(WantedCombatOp.OpenTarget, request)), "foreign owner rejected");
        Check(Rejected(await a.Call(WantedCombatOp.OpenTarget, request with { EntityGeneration = entity.EntityGeneration + 1 })), "wrong entity generation rejected");
        Check(Rejected(await a.Call(WantedCombatOp.OpenTarget, request with { CombatRevision = snapshot.CombatRevision - 1 })), "old revision rejected");
        foreach (string field in new[] { "characterId", "damage", "hp", "clock", "map", "random", "taskState" })
        {
            string raw = JsonSerializer.Serialize(request with { RequestId = "forged-" + field }, WireJson.Options);
            raw = raw[..^1] + ",\"" + field + "\":2}";
            Check(Rejected(await a.Raw(WantedCombatOp.Attack, raw)), "client cannot set " + field);
        }
        Check((await a.Call(WantedCombatOp.Changed, new EmptyRequest())).Json<ActionResult>().Error == "operation_unavailable_in_business_profile", "client cannot forge server push");
        Check(before == Bytes(server.Store.State), "rejected requests have no task/HP/RNG/economy effects");
        var menu = (await a.Call(WantedCombatOp.OpenTarget, request)).Json<WantedCombatReply>(); var choice = Choice(menu, "fight-one");
        before = Bytes(server.Store.State);
        Check(Rejected(await b.Call(WantedCombatOp.ChooseTarget, choice)) && before == Bytes(server.Store.State), "foreign session has no source effects");
        var started = (await a.Call(WantedCombatOp.ChooseTarget, choice)).Json<WantedCombatReply>();
        Check(started.Accepted && started.Snapshot!.Entities.Single().Status == "fighting", "source starts actual combat");
        before = Bytes(server.Store.State); await a.Call(WantedCombatOp.ChooseTarget, choice);
        Check(before == Bytes(server.Store.State), "source choice replay no additional RNG or effect");
        snapshot = (await State(a)).Snapshot!; request = Target(snapshot, snapshot.Entities.Single(), "attack-once");
        var attack = await a.Call(WantedCombatOp.Attack, request); Check(attack.Json<WantedCombatReply>().Accepted, "actual authoritative attack accepted");
        before = Bytes(server.Store.State); var repeated = await a.Call(WantedCombatOp.Attack, request);
        Check(attack.Payload.SequenceEqual(repeated.Payload) && before == Bytes(server.Store.State), "network attack replay returns receipt without damage or RNG advance");
        Check(Rejected(await a.Call(WantedCombatOp.Attack, request with { RequestId = "old-attack-new-id" })) && before == Bytes(server.Store.State), "fresh id stale attack rejected");
        snapshot = (await State(a)).Snapshot!;
        Check(Rejected(await a.Call(WantedCombatOp.Attack, Target(snapshot, snapshot.Entities.Single()))) && before == Bytes(server.Store.State), "authoritative cooldown rejected without mutation");
    }
    private async Task KillAll(BusinessServer server, TcpFixture client, CombatClock clock)
    {
        int attacks = 0, attempts = 0; bool hit = false, mainRewardSeen = false;
        while (true)
        {
            var state = await State(client); var snapshot = state.Snapshot!;
            Check(snapshot.Player!.Hp > 0, "acceptance player remains alive with actual stored HP");
            var target = snapshot.Entities.FirstOrDefault(e => e.Status == "fighting"); if (target is null) break;
            if (++attempts > 500) throw new InvalidOperationException("fixture_combat_did_not_resolve");
            clock.Advance(TimeSpan.FromMilliseconds(600));
            snapshot = (await State(client)).Snapshot!; target = snapshot.Entities.Single(e => e.EntityId == target.EntityId);
            var packet = await client.Call(WantedCombatOp.Attack, Target(snapshot, target));
            if (packet.Opcode == Op.Result || !packet.Json<WantedCombatReply>().Accepted)
            {
                string code = packet.Opcode == Op.Result ? packet.Json<ActionResult>().Error : packet.Json<WantedCombatReply>().Code;
                Check(code is "wanted_combat_revision_stale" or "wanted_attack_cooldown", "only concurrent stale/cooldown attacks retry: " + code);
                continue;
            }
            attacks++; var reply = packet.Json<WantedCombatReply>();
            hit |= reply.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
            var main = reply.Snapshot!.Entities.Single(e => e.Kind == "main");
            if (main.Status == "dead" && !mainRewardSeen)
            {
                mainRewardSeen = true; var lifecycle = await Lifecycle(client);
                Check(lifecycle.State!.Stage == "ready" && lifecycle.State.Tasks[1100] == 2 && lifecycle.State.Tasks[1106] == 1006 &&
                    lifecycle.State.Timer500!.State == "cancelled", "actual main OnDeath source sets canonical completion and cancels timer");
                Check(reply.Snapshot.Player!.Experience == 100 + 86 * 86 * 12 && reply.Snapshot.Entities.Count(e => e.Kind == "companion" && e.Status == "fighting") == 3,
                    "actual source grants XP and creates three real companions");
            }
        }
        Check(attacks > 0 && hit && mainRewardSeen, "real attacks reduce HP and invoke actual death");
        var combat = server.Store.State.WantedCombat!;
        Check(combat.Entities.Values.All(e => e.Death is { State: "completed" }) && combat.Players[1].LingShiCounters.Values.Sum() == 43,
            "main and companions each persist once-only source death with one spirit reward total");
    }
    private async Task TurnIn(BusinessServer server, TcpFixture client)
    {
        long experience = server.Store.State.WantedCombat!.Players[1].Experience; var menu = await Officer(client);
        var request = OfficerChoice(menu, menu.Dialogue!.Options.Single(option => option.Text == "我已经杀了"), "source-turn-in");
        var terminal = (await client.Call(WantedLifecycleOp.Choose, request)).Json<WantedLifecycleReply>();
        Check(terminal.ScriptSucceeded && terminal.Saved && terminal.State is { Stage: "completed" } && terminal.State.Tasks[1100] == 0 &&
            terminal.State.Cash == 1254567 && terminal.State.Reputation == 17 && terminal.State.InventoryItems.Count == 1 &&
            terminal.State.InventoryItems.Single() is { Genre: 2, Detail: 2, Particular: 8, Quantity: 1 } && terminal.State.Tasks[1108] == 261006 * 256 + 1,
            "actual officer source pays reward increments daily count removes warrant");
        Check(server.Store.State.WantedCombat.Players[1].Experience == experience, "officer turnin does not repay death XP");
        string before = Bytes(server.Store.State); await client.Call(WantedLifecycleOp.Choose, request);
        Check(before == Bytes(server.Store.State), "officer replay cannot duplicate reward");
    }
    private async Task Terminal(string mode)
    {
        var f = await Seed(mode); var clock = new CombatClock(); string? savedCombat = null, savedLifecycle = null;
        await using (var server = f.Server(clock))
        {
            CombatFixture.SourceDraws(server, mode); await server.StartAsync(); await using var client = await f.Login(server);
            await Accept(server, client); var started = await Start(client);
            if (mode == "defeat") { await KillAll(server, client, clock); await TurnIn(server, client); }
            else if (mode == "surrender")
            {
                Check(started.Snapshot!.Entities.Single().Status == "expired" && started.Snapshot.Player!.Experience == 100 &&
                    (await Lifecycle(client)).State!.Tasks[1100] == 2, "real source surrender completes without fabricated death");
                await TurnIn(server, client);
            }
            else
            {
                var target = started.Snapshot!.Entities.Single(); Check(target.Status == "fighting", "expiry follows real source fight");
                clock.Advance(TimeSpan.FromSeconds(1801));
                await Until(async () => (await Lifecycle(client)).State!.Stage == "expired", "actual production timer expiry");
                var snapshot = (await State(client)).Snapshot!;
                await Until(async () => (await State(client)).Snapshot!.Entities.Single().Status == "expired", "actual world lifetime expiry");
                Check(Rejected(await client.Call(WantedCombatOp.Attack, Target(snapshot, snapshot.Entities.Single()))), "expired actual target cannot grant death reward");
            }
            CombatFixture.RequireTerminal(server.Store.State, mode);
            savedCombat = Bytes(server.Store.State.WantedCombat!); savedLifecycle = Bytes(server.Store.State.WantedLifecycles);
            await client.Call(Op.Logout, new EmptyRequest()); await using var reconnected = await f.Login(server);
            var state = await State(reconnected); Check(state.Saved && savedCombat == Bytes(server.Store.State.WantedCombat!) && savedLifecycle == Bytes(server.Store.State.WantedLifecycles), "terminal relogin preserves actual ledger and receipts");
        }
        using (var disk = new BusinessStore(f.SavePath, WantedLifecycleWorlds.All))
        { CombatFixture.RequireTerminal(disk.State, mode); Check(savedCombat == Bytes(disk.State.WantedCombat!) && savedLifecycle == Bytes(disk.State.WantedLifecycles), "fresh store reload exact combat and lifecycle persistence"); }
        await using (var restart = f.Server(clock))
        {
            restart.WantedLifecycle!.RandomForTest = (_, _) => throw new InvalidOperationException("fixture_restart_must_not_redraw");
            await restart.StartAsync(); await using var client = await f.Login(restart); await State(client); await Lifecycle(client);
            Check(savedCombat == Bytes(restart.Store.State.WantedCombat!) && savedLifecycle == Bytes(restart.Store.State.WantedLifecycles), "new production host auth does not replay terminal death or turnin");
        }
    }
    private async Task Downed()
    {
        var f = await Seed("downed", ordinary: true); var clock = new CombatClock();
        await using var server = f.Server(clock); CombatFixture.SourceDraws(server, "defeat"); await server.StartAsync();
        await using var client = await f.Login(server); await Accept(server, client); await Start(client);
        for (int tick = 0; tick < 250 && (await State(client)).Snapshot!.Player!.Hp > 0; tick++)
        { clock.Advance(TimeSpan.FromMilliseconds(1501)); await Task.Delay(110); }
        var snapshot = (await State(client)).Snapshot!;
        Check(snapshot.Player is { Hp: 0, MaxHp: 180 } && snapshot.Entities.Single().Hp == snapshot.Entities.Single().MaxHp, "actual NPC strikes down untouched180HP player");
        Check(server.Store.State.WantedCombat!.Players[1].Events.Any(e => e.Actor == "target" && e.Target == "player" && e.Hit && e.HpAfter < e.HpBefore), "actual NPC damage event evidence");
        Check(Rejected(await client.Call(WantedCombatOp.Attack, Target(snapshot, snapshot.Entities.Single()))), "downed player attack rejected");
        await client.Call(Op.Logout, new EmptyRequest()); await using var again = await f.Login(server);
        Check((await State(again)).Snapshot!.Player is { Hp: 0, Experience: 100 }, "relogin does not revive or reward downed player");
        Check(server.Store.State.WantedLifecycles[1].Tasks[1100] == 1 && server.Store.State.WantedCombat.Entities.Values.All(e => e.Death is null), "downed player has no fabricated target death");
    }
    private static async Task Until(Func<Task<bool>> condition, string message)
    { var end = DateTimeOffset.UtcNow.AddSeconds(10); while (!await condition()) { if (DateTimeOffset.UtcNow >= end) throw new TimeoutException(message); await Task.Delay(30); } }
}
