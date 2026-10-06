using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args is ["--serve", ..]) { await CompositionServeFixture.Run(args[1..]); return; }
if (args is ["--verify", ..]) { await CompositionFreshProcess.Verify(args[1..]); return; }
if (args.Length != 3) throw new ArgumentException("repository-root maps-pak fresh-report-output");
await new CompositionSuite(args).Run();

internal sealed partial class CompositionSuite
{
    private readonly string _root, _maps, _output;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "wanted-warrant-experience-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private readonly List<object> _outcomes = [];
    private int _assertions;
    internal CompositionSuite(string[] args)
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
            await Test("source-experience-does-not-grant-unknown-vip-travel", UnknownVip);
            foreach (string mode in new[] { "exact86", "already-ready", "capped", "at-cap", "gate-cap" })
                await Test(mode + "-owned-warrant-source-travel-death-exp-turnin-fresh-process", () => Terminal(ExperienceCase.Find(mode)));
            Directory.Delete(_private, true);
            var report = new { success = true, scenarios = _passed.Count, assertions = _assertions, passed = _passed, outcomes = _outcomes,
                transport = "Real authenticated production BusinessServer TCP; both optional modules in one host and save",
                fixture = "NEW explicit level86 idle actors, actual stopped authority imports, empty inventory and no assignment, target, death, arrival or reward",
                configuredModules = new[] { "WantedWarrantRoot", "WantedExperienceRoot" }, sourceExperiencePolicy = ExperienceAuthority.SourcePolicy,
                sourceThreshold87 = 477764379L, sourceRequestedAward = 88752L, sourceStorageCap = 2000000000L,
                actualLevel = 86, sourcePolicyVisibleOnWire = true, implicitLevelUp = false, manualLevelUpImplemented = false,
                actualSourceAcceptance = true, ownedCanonicalItem = true, opaqueSourceTravel = true, durableSourceNewWorldReceipt = true,
                testHostArrivalUsed = false, clientCoordinateWrites = false, injectedResponses = false,
                actualHpDeath = true, originalDeathAndCompanionScripts = true, originalOfficerTurnIn = true,
                stoppedReopenAndAuthenticatedRestart = true, separateOsProcessAuthenticated = true,
                vipObservation = "Explicit NEW signed-int32 task1300=0/task1301 observation only; omitted VIP remains Unknown",
                clockPolicy = WarrantFixture.ClockPolicy, combatRngUnmodified = true,
                sourceDraws = "Existing finite friend-test minimum draw; post-ModifyExp branch observes unchanged actual level86",
                priorTestsModified = false, productionCodeModified = false, privateFixtureRemoved = !Directory.Exists(_private),
                boundaries = new[] { "No original GS execution or stopped NPC16 / oldLua branches", "No native LevelUp bookkeeping or original client UI parity", "TCP composition is distinct from rendered/manual client proof", "No credentials, tokens, raw saves or logs exported" } };
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(_output, "report.json"), json + "\n"); Console.WriteLine(json);
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Check(bool condition, string name) { _assertions++; if (!condition) throw new InvalidOperationException("composition_assertion:" + name); }
    private async Task Test(string name, Func<Task> action) { await action(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private CompositionFixture Fixture(string name, ExperienceCase scenario) => new(_root, _maps, Path.Combine(_private, name), scenario);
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

    private async Task<WantedWarrantChooseRequest> Travel(BusinessServer server, CompositionFixture fixture, TcpFixture client)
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
        _outcomes.Add(new { mode = fixture.Case.Mode, sourceTrace = trace, durableReceiptBeforeFight = durableAtFight,
            sourceMap = selected.Map, sourceBaseX = selected.RawWorldX, sourceBaseY = selected.RawWorldY,
            actualX = reply.Actor!.X, actualY = reply.Actor.Y, actualFightState = reply.Actor.FightState,
            arrivalDispatchAfterSourceUnwinds = true, sourceTargetCount = 1 });
        return choice;
    }    private async Task KillAll(CompositionFixture fixture, BusinessServer server, TcpFixture client, WarrantClock clock)
    {
        int attempts = 0; bool hit = false, mainReward = false, replay = false;
        while (true)
        {
            var snapshot = (await Combat(client)).Snapshot!; var target = snapshot.Entities.FirstOrDefault(e => e.Status == "fighting");
            Check(snapshot.Player!.Hp > 0, "actual fixture player remains alive"); if (target is null) break;
            if (++attempts > 500) throw new InvalidOperationException("fixture_combat_did_not_resolve");
            clock.Advance(TimeSpan.FromMilliseconds(600)); snapshot = (await Combat(client)).Snapshot!;
            target = snapshot.Entities.Single(e => e.EntityId == target.EntityId);
            var request = Target(snapshot, target, "actual-attack-" + attempts); var packet = await client.Call(WantedCombatOp.Attack, request);
            if (CombatRejected(packet))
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
                Check(CombatRejected(await client.Call(WantedCombatOp.Attack, request with { RequestId = "stale-fresh-id" })) && before == Bytes(server.Store.State), "stale new request cannot duplicate award"); replay = true;
            }
            if (reply.Snapshot!.Entities.Single(e => e.Kind == "main").Status == "dead" && !mainReward)
            {
                mainReward = true; var lifecycle = (await Lifecycle(client)).State!;
                Check(lifecycle.Stage == "ready" && lifecycle.Tasks[1100] == 2 && lifecycle.Tasks[1106] == 1006 && lifecycle.Timer500?.State == "cancelled",
                    "actual death source progresses quest even when native XP gate denies award");
                Check(reply.Snapshot.Player!.ExperiencePolicy == "source-ordinary-exp-v1", "wire death reward preserves explicit source experience policy");
                Check(reply.Snapshot.Player!.Experience == fixture.Case.After && reply.Snapshot.Player.Level == 86 && reply.Snapshot.Player.NextLevelExperience == fixture.Experience.Threshold &&
                    reply.Snapshot.Entities.Count(e => e.Kind == "companion" && e.Status == "fighting") == 3, "source XP result and companion branch");
                Check(fixture.Experience.LaterSourceLevelBranchObserved && fixture.Experience.LaterSourceActualLevel == 86 && fixture.Experience.LaterSourceExperience == fixture.Case.After,
                    "source branch after third GetLevel observes unchanged actual level and committed XP");
                var effect = server.Store.State.WantedLifecycles[1].Events.Single(e => e.Kind == "ModifyExp");
                Check(effect.Value == fixture.Case.After - fixture.Case.Before &&
                    effect.Text == $"requested=88752; before={fixture.Case.Before}; after={fixture.Case.After}; applied={fixture.Case.After - fixture.Case.Before}; actualLevel=86",
                    "source effect records requested amount and actual before after applied delta");
            }
        }
        Check(hit && mainReward && server.Store.State.WantedCombat!.Entities.Values.All(e => e.Death is { State: "completed" }), "actual HP deaths dispatch original main and companion sources once");
    }


}
