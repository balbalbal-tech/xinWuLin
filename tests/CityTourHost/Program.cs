using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

if (args.Length != 3) throw new ArgumentException("usage: CityTourHost.Tests repository-root verified-maps fresh-report-directory");
await new CityTourHostSuite(args).Run();

internal sealed class CityTourHostSuite
{
    private readonly string root, maps, report;
    private readonly string temporary = Path.Combine(Path.GetTempPath(), "city-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> passed = [];
    private int assertions, movementTicks, movements;
    internal CityTourHostSuite(string[] args)
    {
        root = Path.GetFullPath(args[0]); maps = Path.GetFullPath(args[1]); report = Path.GetFullPath(args[2]);
        if (Directory.Exists(report)) throw new InvalidOperationException("city_host_fresh_report_required");
        Directory.CreateDirectory(report); Directory.CreateDirectory(temporary);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(temporary, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    private void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("city_host_assertion:" + label); }
    private CityHostFixture Fixture(string name, bool city = true, bool enabled = true, bool includeData = true) =>
        new(root, maps, Path.Combine(temporary, name), enabled, includeData, city);
    private static string Code(Packet p) => p.Opcode == StarterStoryOp.Reply ? p.Json<StoryReply>().Code : p.Json<ActionResult>().Error;
    private static bool Accepted(Packet p) => p.Opcode == StarterStoryOp.Reply ? p.Json<StoryReply>().Accepted : p.Json<ActionResult>().Success;
    private static async Task<StoryReply> Story(CityHostWire client, ushort opcode, Versioned request) => (await client.Call(opcode, request)).Json<StoryReply>();
    private static Task<StoryReply> State(CityHostWire client) => Story(client, StarterStoryOp.StateRequest, new EmptyRequest());
    private static StarterStoryTaskRequest Intent(StoryReply state, int task) => new() { Session = state.Menu!.Session, ExpectedRevision = state.State!.Revision, TaskId = task };
    private static async Task<StoryReply> Open(CityHostWire client, string key)
    {
        var state = await State(client);
        return await Story(client, StarterStoryOp.Open, new StarterStoryOpenRequest { NpcKey = key, ExpectedRevision = state.State!.Revision });
    }
    private async Task Reject(CityHostFixture fixture, CityHostWire client, ushort opcode, Versioned command, string expected)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var p = await client.Call(opcode, command);
        Check(!Accepted(p) && Code(p) == expected, expected);
        Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), expected + " leaves live and disk unchanged");
    }
    private async Task Walk(CityHostFixture fixture, CityHostWire client, string npc)
    {
        var world = await CityHostFixture.World(client);
        var target = world.Npcs.Single(n => n.Key == npc).Position;
        var state = await CityHostFixture.State(client);
        var moved = (await client.Call(AdventureMovementOp.Move, CityHostFixture.Move(state, target))).Json<AdventureMovementReply>();
        Check(moved.Accepted, "production move accepted: " + npc); movements++;
        state = moved.State!;
        for (int i = 0; state.Moving && i < 1000; i++)
        {
            var prior = state; state = await fixture.Step(client, prior); movementTicks++;
            Check(state.Saved && AdventureNavigation.Distance(prior.Position, state.Position) <= .400001,
                "actual scheduler saved bounded movement");
        }
        Check(!state.Moving && (await CityHostFixture.World(client)).Npcs.Single(n => n.Key == npc).CanContact,
            "actual authoritative NPC contact: " + npc);
    }
    private async Task<StoryReply> FailWriteThenRetry(CityHostFixture fixture, CityHostWire client, ushort opcode, Versioned command)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        await fixture.Fault(client, true);
        var failed = await Story(client, opcode, command);
        Check(!failed.Accepted && !failed.Saved && failed.Code == "starter_save_failed", "production pre-replacement save failure");
        Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "migration/rewards/receipt all absent after failed save");
        await fixture.Fault(client, false);
        var result = await Story(client, opcode, command with { RequestId = Guid.NewGuid().ToString("N") });
        Check(result.Accepted && result.Saved, "retry succeeds exactly once after save failure");
        return result;
    }
    private async Task<StoryReply> FirstThree(CityHostFixture fixture, CityHostWire client)
    {
        await Walk(fixture, client, "yesou"); var state = await Open(client, "yesou");
        state = await Story(client, StarterStoryOp.Accept, Intent(state, 261)); Check(state.Accepted, "accept261");
        state = await Story(client, StarterStoryOp.Finish, Intent(state, 261)); Check(state.Accepted && state.State!.Experience == 10, "finish261");
        state = await Story(client, StarterStoryOp.Accept, Intent(state, 262)); Check(state.Accepted, "accept262");
        await Walk(fixture, client, "weapons"); state = await Open(client, "weapons");
        state = await Story(client, StarterStoryOp.Finish, Intent(state, 262)); Check(state.Accepted && state.State!.Items.Single().Particular == 10015, "finish262 actual reward");
        state = await Story(client, StarterStoryOp.Accept, Intent(state, 263)); Check(state.Accepted, "accept263");
        await Reject(fixture, client, StarterStoryOp.Finish, Intent(state, 263), "starter_equipment_required");
        var item = state.State!.Items.Single();
        state = await Story(client, StarterStoryOp.Equip, new StarterStoryEquipmentRequest { Session = state.InventoryContext!.Session,
            ExpectedRevision = state.State.Revision, InstanceId = item.InstanceId, ItemGeneration = item.Generation, EquipmentSlot = 2 });
        Check(state.Accepted && state.State!.Items.Single().EquipmentSlot == 2, "real owned equipment transfer");
        state = await Story(client, StarterStoryOp.Finish, Intent(state, 263));
        Check(state.Accepted && state.State is { Experience: 30, Cash: 50, Level: 1, Task3359: 3, InventoryVersion: 1 }, "first three close before city migration");
        return state;
    }
    private async Task<StoryReply> Step(CityHostFixture fixture, CityHostWire client, int task, string from, string to, bool failFinish = false)
    {
        await Walk(fixture, client, from); var state = await Open(client, from);
        state = await Story(client, StarterStoryOp.Accept, Intent(state, task)); Check(state.Accepted, "source accept" + task);
        await Walk(fixture, client, to); state = await Open(client, to);
        state = failFinish ? await FailWriteThenRetry(fixture, client, StarterStoryOp.Finish, Intent(state, task)) : await Story(client, StarterStoryOp.Finish, Intent(state, task));
        Check(state.Accepted, "source finish" + task);
        return state;
    }
    internal async Task Run()
    {
        try
        {
            await Defaults(); passed.Add("old-default-five-NPC-and-three-task-mode"); Console.WriteLine("PASS old-default-five-NPC-and-three-task-mode");
            await FullCityChain(); passed.Add("ordinary-account-real-TCP-production-movement-full-city-chain-cold-restart");
            Console.WriteLine("PASS ordinary-account-real-TCP-production-movement-full-city-chain-cold-restart");
            Directory.Delete(temporary, true);
            File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
            {
                passed = true, assertions, movementTicks, movements, scenarios = passed,
                transport = "Real loopback TCP, random private accounts, normal AdventureOp.Create, actual production background movement scheduler",
                authority = "No happy-path actor import, teleport, direct position mutation, synthetic reply or direct movement tick",
                persistence = "Actual BeforeReplace failures; accepted268 and completed272 cold host restarts; disconnected peer replacement; source reward receipt replay rejection",
                scope = "Server/module/real TCP only; no Godot or visual acceptance", sourceCommit = StarterStoryCatalog.SourceCommit,
                sourceCatalogSha256 = CityTourCatalog.SourceSha256, originalGsExecuted = false, godotExecuted = false, privateStateRemoved = true
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, movementTicks, movements }));
        }
        catch (Exception error)
        {
            File.WriteAllText(Path.Combine(report, "failure.json"), JsonSerializer.Serialize(new { passed = false, assertions, movementTicks, movements,
                scenarios = passed, error = error.GetType().Name, message = error.Message }, new JsonSerializerOptions { WriteIndented = true }));
            throw;
        }
        finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
    }
    private async Task Defaults()
    {
        foreach (bool enabled in new[] { false, true })
        {
            await using var fixture = Fixture("old-" + enabled, city: false, enabled: enabled); await fixture.Host.StartAsync();
            await using var client = await fixture.Register(CityHostFixture.Credentials());
            uint id = (await CityHostFixture.Create(client, CityHostFixture.Intent("旧模式新客"))).CharacterId;
            await CityHostFixture.Select(client, id);
            var world = await CityHostFixture.World(client); var state = await State(client);
            Check(world.Npcs.Count == 5 && world.Npcs.All(n => !CityTourContacts.Npcs.Any(c => c.Key == n.Key)), "old defaults have exactly original5NPC");
            Check(fixture.Host.Store.State.AdventurePlayers[id].CityTour is null, "legacy player is not auto-adopted");
            if (!enabled)
                Check(!state.Enabled && !state.Accepted && state.Code == "starter_not_enabled" && state.SwitchPolicy == "original-switch-unknown" && world.Npcs.All(n => !n.InteractionImplemented), "old unknown switch remains disabled");
            else
            {
                Check(state.State!.Tasks.Count == 3 && state.SwitchPolicy == "new-explicit-starter261-263-enable-v1", "old enabled scope remains3tasks");
                state = await FirstThree(fixture, client);
                await Reject(fixture, client, StarterStoryOp.Accept, Intent(state, 264), "starter_task_unsupported");
                Check(fixture.Host.Store.State.AdventurePlayers[id].CityTour is null && state.State!.InventoryVersion == 1, "old real chain never starts city migration");
            }
        }
        var script = Path.Combine(root, "server-business/ModernLua/data/npc-learning");
        bool denied = false;
        try { await using var unexpected = new BusinessServer(new(script, Path.Combine(temporary, "bad-config"), maps, 0,
            CityTourRoot: Path.Combine(root, "server-business/Online/CityTour/Resources"))); }
        catch (InvalidDataException e) when (e.Message == "city_requires_enabled_starter_sources") { denied = true; }
        Check(denied, "city cannot bypass original explicit enable/data requirements");
    }
    private async Task FullCityChain()
    {
        var credentials = CityHostFixture.Credentials(); uint actorId; string oldToken; long oldRevision;
        byte[] middle268 = [];
        await using (var fixture = Fixture("city"))
        {
            await fixture.Host.StartAsync(); await using var client = await fixture.Register(credentials);
            actorId = (await CityHostFixture.Create(client, CityHostFixture.Intent("城内新客"))).CharacterId;
            await CityHostFixture.Select(client, actorId);
            var world = await CityHostFixture.World(client); var state = await State(client);
            Check(world.Npcs.Count == 11 && world.Npcs.Count(n => n.InteractionImplemented) == 8 && state.State!.Tasks.Count == 10,
                "explicit city mode shows6additional NPC and seven additional tasks");
            Check(state.SwitchPolicy == "new-explicit-starter261-272-enable-v1" && state.State!.SourceCatalogSha256 == CityTourCatalog.SourceSha256,
                "wire explicitly identifies city policy and source catalog");
            foreach (var binding in CityTourContacts.Npcs)
            {
                var npc = world.Npcs.Single(n => n.Key == binding.Key);
                Check(npc.Name == binding.Name && npc.Position == binding.Position && npc.ModelResource == binding.ModelResource && npc.HeadingDegrees == 180, "source visual/New semantic NPC binding" + binding.Key);
            }
            state = await FirstThree(fixture, client);
            var player = fixture.Host.Store.State.AdventurePlayers[actorId];
            Check(player.CityTour is null, "normal first3 preserve legacy schema until explicit264 acceptance");
            oldRevision = player.Revision;
            state = await FailWriteThenRetry(fixture, client, StarterStoryOp.Accept, Intent(state, 264));
            Check(player.CityTour is { AcceptedTask: 264, PreviousInventoryVersion: 1 } adoption && adoption.PreviousPlayerRevision == oldRevision &&
                adoption.CharacterId == actorId && adoption.CharacterGeneration == player.CharacterGeneration && player.Inventory.Version == 2,
                "real264 acceptance atomically records owner-bound migration");
            await Reject(fixture, client, StarterStoryOp.Accept, Intent(state, 265), "starter_task_unsupported");
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(state, 264), "starter_wrong_npc");
            await Walk(fixture, client, "mens-clothing"); state = await Open(client, "mens-clothing");
            Check(state.Menu is { SourceSpawnId: 24831, SourceEntryId: 1441 }, "new NPC token binds exact selected source visual identity");
            await Reject(fixture, client, StarterStoryOp.Accept, Intent(state, 266), "starter_prerequisite");
            state = await FailWriteThenRetry(fixture, client, StarterStoryOp.Finish, Intent(state, 264));
            Check(state.Effects.TakeLast(2).Select(e => e.Kind).SequenceEqual(new[] { "item-grant", "experience" }) &&
                state.State!.Items.Any(i => i is { Genre: 2, Detail: 96, Particular: 1, Quantity: 1, Name: "新手上衣包" }), "real264 preserves source bag beforeEXP");
            Check(player.CityTour!.Completions.Count == 1 && player.CityTour.Completions[264].ItemInstanceId == state.State!.Items.Single(i => i.Detail == 96).InstanceId,
                "actual issued bag bound to completion receipt");
            state = await Step(fixture, client, 266, "mens-clothing", "accessories");
            Check(state.State!.Experience == 70 && state.State.Items.Any(i => i is { Genre: 0, Detail: 102, Particular: 45, Quantity: 1 }), "actual266 source jade45");
            state = await Story(client, StarterStoryOp.Accept, Intent(state, 268));
            Check(state.Accepted && state.State!.MainTaskNew6B == 1 && player.CityTour.Completions.Count == 2, "268 acceptance metric precedes reward");
            oldToken = state.Menu!.Session; oldRevision = state.State!.Revision;
            Check(player.Tasks[2968] == 268 && player.Experience == 70, "accepted268 durable before cold restart");
        }
        bool wrongRuntimeDenied = false;
        try { await using var unexpected = Fixture("city", city: false); }
        catch (InvalidDataException e) when (e.Message == "city_sources_required_for_loaded_state") { wrongRuntimeDenied = true; }
        Check(wrongRuntimeDenied, "adopted cold save cannot run with old city-disabled host");
        await using (var fixture = Fixture("city"))
        {
            await fixture.Host.StartAsync(); await using var client = await fixture.Login(credentials); await CityHostFixture.Select(client, actorId);
            var state = await State(client); var player = fixture.Host.Store.State.AdventurePlayers[actorId];
            Check(state.State is { Experience: 70, Cash: 50, MainTaskNew6B: 1, InventoryVersion: 2 } && player.Tasks[2968] == 268 && player.CityTour!.Completions.Count == 2,
                "cold host restores accepted268 migration items and metric without reward replay");
            await Reject(fixture, client, StarterStoryOp.Finish, new StarterStoryTaskRequest { Session = oldToken, ExpectedRevision = oldRevision, TaskId = 268 }, "starter_session_stale");
            await Walk(fixture, client, "medicine"); state = await Open(client, "medicine");
            var command = Intent(state, 268) with { RequestId = Guid.NewGuid().ToString("N") };
            state = await FailWriteThenRetry(fixture, client, StarterStoryOp.Finish, command);
            Check(state.State is { Experience: 110, Cash: 50 } && state.State.Items.Single(i => i.Genre == 1).Quantity == 20 && state.State.Items.Count == 4 &&
                state.State.Items.Count(i => i.BagCell >= 0) == 3 && state.State.CurrentWeight == 37, "actual268 one20-medicine stack and exact final grant inventory");
            Check(player.CityTour!.Completions[268] is { ItemPrizeId: 255, ItemQuantity: 20, RequestedExperience: 40 }, "actual268 receipt exact quantities");
            middle268 = File.ReadAllBytes(fixture.StoreFile);
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(state, 268), "starter_task_completed");
            var medicine = state.State!.Items.Single(i => i.Genre == 1);
            await Reject(fixture, client, StarterStoryOp.Equip, new StarterStoryEquipmentRequest { Session = state.InventoryContext!.Session, ExpectedRevision = state.State.Revision,
                InstanceId = medicine.InstanceId, ItemGeneration = medicine.Generation, EquipmentSlot = 2 }, "starter_item_not_equippable");
            await client.DisposeAsync();
            await using var reconnected = await fixture.Login(credentials); await CityHostFixture.Select(reconnected, actorId);
            state = await Open(reconnected, "medicine");
            Check(state.State!.Items.Single(i => i.Genre == 1).Quantity == 20 && state.State.Experience == 110, "disconnect/login preserves owned stack and source reward");
            await Reject(fixture, reconnected, StarterStoryOp.Finish, Intent(state, 268), "starter_task_completed");
            state = await Step(fixture, reconnected, 269, "medicine", "general-store", failFinish: true);
            Check(state.State is { Experience: 150, Cash: 100 }, "real monetary reward rolls back/retries as one transaction");
            state = await Step(fixture, reconnected, 270, "general-store", "yesou");
            state = await Step(fixture, reconnected, 271, "yesou", "city-guard");
            Check(state.Menu is { SourceSpawnId: 24854, SourceEntryId: 1484 }, "guard contact uses documented chosen visual actor");
            Check(state.State!.Tasks.Single(t => t.TaskId == 271).FinishDialogue.Count == 8, "full original guard dialogue retained on wire");
            state = await Step(fixture, reconnected, 272, "city-guard", "martial-teacher");
            Check(state.State is { Experience: 310, Cash: 200, Level: 1, Task3359: 10, InventoryVersion: 2, MainTaskNew6B: 1 } &&
                state.State.Tasks.All(t => t.Completed && !t.Accepted) && player.CityTour.Completions.Count == 7 && fixture.Host.Store.State.Gameplay.Actors[actorId].Potential == 0,
                "actual ordinary player finishes all10tasks with310EXP200copper and seven receipts, no auto level/potential");
            Check(state.State!.Items.Single(i => i.Detail == 96).Quantity == 1 && state.State.Items.Single(i => i.Detail == 102).Particular == 45 &&
                state.State.Items.Single(i => i.Genre == 1).Quantity == 20 && state.State.Items.Single(i => i.Particular == 10015).EquipmentSlot == 2,
                "source bag remains unopened, jade and20medicines remain actually owned");
            foreach (int unsupported in new[] { 265, 267, 273, 274, 652 })
                await Reject(fixture, reconnected, StarterStoryOp.Accept, Intent(state, unsupported), "starter_task_unsupported");
            var replayIntent = Intent(state, 272) with { RequestId = Guid.NewGuid().ToString("N") };
            await Reject(fixture, reconnected, StarterStoryOp.Finish, replayIntent, "starter_task_completed");
            string before = fixture.StateJson(); var replay = await Story(reconnected, StarterStoryOp.Finish, replayIntent);
            Check(replay.WasReplay && !replay.Accepted && replay.Effects.Count == 0 && fixture.StateJson() == before, "current-state rejected finish replay does not issue rewards");
            Check(File.ReadAllBytes(fixture.StoreFile).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(fixture.Host.Store.State, BusinessStore.Json)), "whole durable snapshot equals held state");
        }
        await using (var fixture = Fixture("city"))
        {
            await fixture.Host.StartAsync(); await using var client = await fixture.Login(credentials); await CityHostFixture.Select(client, actorId);
            var state = await State(client);
            Check(state.State is { Experience: 310, Cash: 200, Task3359: 10 } && state.State.Tasks.All(t => t.Completed) &&
                state.State.Items.Single(i => i.Genre == 1).Quantity == 20 && fixture.Host.Store.State.AdventurePlayers[actorId].CityTour!.Completions.Count == 7,
                "terminal cold host restart retains complete city closure");
        }
        // Negative-only private cold snapshot: reproduce the reviewed partial-save
        // rewind without creating a rewarded actor or changing a running host.
        var malformed = JsonSerializer.Deserialize<OnlineState>(middle268, BusinessStore.Json)!;
        malformed.AdventurePlayers[actorId].Tasks[3016] &= ~StarterStoryPolicy.CompletionMask(268);
        malformed.AdventurePlayers[actorId].Tasks[2968] = 268;
        string tampered = Path.Combine(temporary, "rewound"); Directory.CreateDirectory(tampered);
        File.WriteAllBytes(Path.Combine(tampered, "business-world.json"), JsonSerializer.SerializeToUtf8Bytes(malformed, BusinessStore.Json));
        bool receiptDenied = false;
        try { await using var unexpected = Fixture("rewound"); }
        catch (InvalidDataException e) when (e.Message == "city_completion_receipt_required") { receiptDenied = true; }
        Check(receiptDenied, "real cold host rejects reward-present268 completion rewind");
    }
}
