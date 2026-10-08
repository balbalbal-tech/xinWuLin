using Jianxia2.Client.Business;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

if (args.Length != 3) throw new ArgumentException("usage: StarterStoryHost.Tests repository-root verified-maps fresh-report-directory");
await new StarterStoryHostSuite(args).Run();

internal sealed class StarterStoryHostSuite
{
    private readonly string root, maps, report;
    private readonly string temporary = Path.Combine(Path.GetTempPath(), "starter-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> passed = [];
    private int assertions, movementTicks;
    internal StarterStoryHostSuite(string[] args)
    {
        root = Path.GetFullPath(args[0]); maps = Path.GetFullPath(args[1]); report = Path.GetFullPath(args[2]);
        if (Directory.Exists(report)) throw new InvalidOperationException("starter_host_fresh_report_required");
        Directory.CreateDirectory(report); Directory.CreateDirectory(temporary);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(temporary, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    private void Check(bool condition, string label)
    { assertions++; if (!condition) throw new InvalidOperationException("starter_host_assertion:" + label); }
    private async Task Test(string name, Func<Task> test)
    { await test(); passed.Add(name); Console.WriteLine("PASS " + name); }
    private StarterHostFixture Fixture(string name, bool enabled = true, bool includeData = true) => new(root, maps, Path.Combine(temporary, name), enabled, includeData);
    private static string Code(Packet packet) => packet.Opcode == StarterStoryOp.Reply ? packet.Json<StoryReply>().Code : packet.Json<ActionResult>().Error;
    private static bool Accepted(Packet packet) => packet.Opcode == StarterStoryOp.Reply ? packet.Json<StoryReply>().Accepted : packet.Json<ActionResult>().Success;
    private static Task<StoryReply> State(StarterHostWire client) => Story(client, StarterStoryOp.StateRequest, new EmptyRequest());
    private static async Task<StoryReply> Story(StarterHostWire client, ushort op, Versioned request) =>
        (await client.Call(op, request)).Json<StoryReply>();
    private static StarterStoryTaskRequest TaskIntent(StoryReply state, int task) => new()
    { Session = state.Menu!.Session, ExpectedRevision = state.State!.Revision, TaskId = task };
    private static StarterStoryEquipmentRequest ItemIntent(StoryReply state) => new()
    {
        Session = state.InventoryContext!.Session, ExpectedRevision = state.State!.Revision,
        InstanceId = state.State.Items.Single().InstanceId, ItemGeneration = state.State.Items.Single().Generation, EquipmentSlot = 2
    };
    private static async Task<StoryReply> Open(StarterHostWire client, string key)
    {
        var state = await State(client);
        return await Story(client, StarterStoryOp.Open, new StarterStoryOpenRequest { NpcKey = key, ExpectedRevision = state.State!.Revision });
    }
    private async Task<Packet> Reject(StarterHostFixture fixture, StarterHostWire client, ushort op, Versioned request, string expected)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var result = await client.Call(op, request);
        Check(!Accepted(result) && Code(result) == expected, expected);
        Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), expected + " leaves live and durable state unchanged");
        return result;
    }
    private async Task Walk(StarterHostFixture fixture, StarterHostWire client, string key)
    {
        var initial = await StarterHostFixture.State(client);
        var moving = (await client.Call(AdventureMovementOp.Move, StarterHostFixture.Move(initial, StarterHostFixture.Target(key)))).Json<AdventureMovementReply>();
        Check(moving.Accepted, "production movement intent accepted toward " + key);
        var current = moving.State!;
        for (int count = 0; current.Moving && count < 1000; count++)
        {
            var previous = current; current = await fixture.Step(client, previous); movementTicks++;
            Check(AdventureNavigation.Distance(previous.Position, current.Position) <= .400001 && current.Saved,
                "production movement uses saved bounded steps");
        }
        Check(!current.Moving && fixture.Navigation.CanContact(new(current.GsMap, current.XQ16, current.YQ16), key), "actual server contact reached at " + key);
    }
    private async Task<StoryReply> WriteFailureThenRetry(StarterHostFixture fixture, StarterHostWire client, ushort op, Versioned command)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        await fixture.Fault(client, true);
        var failed = await Story(client, op, command);
        Check(!failed.Accepted && !failed.Saved && failed.Code == "starter_save_failed", "real pre-replace failure is reported for " + op);
        Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "failed staged transaction leaves no partial effect for " + op);
        await fixture.Fault(client, false);
        var succeeded = await Story(client, op, command with { RequestId = Guid.NewGuid().ToString("N") });
        Check(succeeded.Accepted && succeeded.Saved, "same intent with fresh transport id succeeds after failure " + op);
        return succeeded;
    }
    internal async Task Run()
    {
        try
        {
            await Test("explicit-new-switch-default-and-constructor-dependencies", Defaults);
            await Test("real-tcp-normal-creation-starter-chain-and-owned-equipment", FullChain);
            await Test("menu-expiry-close-leave-replacement-and-logout", SessionBoundaries);
            await Test("npc-deadline-committed-reward-delayed-over-five-seconds-and-reopen", DelayedCommittedReward);
            await Test("strict-wire-authority-injection-and-host-live-gates", WireAndGates);
            Directory.Delete(temporary, true);
            File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
            {
                passed = true, assertions, scenarios = passed, movementTicks,
                transport = "Real loopback TCP, random temporary accounts, production normal Adventure creation and production scheduler movement",
                authority = "No actor import, teleport, direct movement tick, response injection, original GS execution, or worlddb authority; negative-only HP/combat gate fixtures are declared separately",
                persistence = "Real BusinessStore BeforeReplace faults, complete live/disk comparisons, cold host reopen with authenticated login",
                originalGsExecuted = false, privateStateRemoved = true
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, movementTicks }));
        }
        catch (Exception error)
        {
            File.WriteAllText(Path.Combine(report, "failure.json"), JsonSerializer.Serialize(new
            { passed = false, assertions, scenarios = passed, error = error.GetType().Name, message = error.Message }, new JsonSerializerOptions { WriteIndented = true }));
            throw;
        }
        finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
    }
    private async Task Defaults()
    {
        foreach (bool includeData in new[] { false, true })
        {
            await using var fixture = Fixture("disabled-" + includeData, false, includeData); await fixture.Host.StartAsync();
            await using var client = await fixture.Register(StarterHostFixture.Credentials());
            uint id = (await StarterHostFixture.Create(client, StarterHostFixture.Intent())).CharacterId;
            await StarterHostFixture.Select(client, id);
            var reply = await State(client);
            Check(!reply.Enabled && !reply.Accepted && reply.Code == "starter_not_enabled" && reply.SwitchPolicy == "original-switch-unknown", "disabled global remains explicitly unknown");
            Check(fixture.Host.Store.State.AdventurePlayers[id].Tasks.Values.All(v => v == 0), "disabled does not autoaccept any task");
            Check((await StarterHostFixture.World(client)).Npcs.All(n => !n.InteractionImplemented), "disabled NPC capabilities unchanged");
        }
        string script = Path.Combine(root, "server-business/ModernLua/data/npc-learning");
        foreach (var options in new[]
        {
            new BusinessServerOptions(script, Path.Combine(temporary, "invalid-no-data"), maps, 0, StarterStoryEnabled: true),
            new BusinessServerOptions(script, Path.Combine(temporary, "invalid-no-nav"), maps, 0, StarterStoryRoot: Path.Combine(root, "server-business/Online/StarterStory/Resources"))
        })
        {
            bool denied = false;
            try { await using var unexpected = new BusinessServer(options); }
            catch (InvalidDataException e) when (e.Message is "starter_source_data_required" or "starter_requires_adventure_navigation") { denied = true; }
            Check(denied, "constructor rejects incomplete explicit dependencies");
        }
    }
    private async Task DelayedCommittedReward()
    {
        await using var fixture = Fixture("npc-deadline"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(StarterHostFixture.Credentials());
        uint id = (await StarterHostFixture.Create(client, StarterHostFixture.Intent())).CharacterId;
        await StarterHostFixture.Select(client,id); await Walk(fixture,client,"yesou");
        var menu = await Open(client,"yesou");
        var accepted = await Story(client,StarterStoryOp.Accept,TaskIntent(menu,261));
        var finish = TaskIntent(accepted,261) with { RequestId = Guid.NewGuid().ToString("N") };
        var started = System.Diagnostics.Stopwatch.StartNew();
        var late = (await client.DelayedRead(StarterStoryOp.Finish,finish,TimeSpan.FromMilliseconds(5200))).Json<StoryReply>();
        Check(started.ElapsedMilliseconds >= 5000 && late.Accepted && late.Saved && !late.WasReplay,"real committed finish delivered after client five-second deadline");
        Check(late.State!.Tasks.Single(t=>t.TaskId==261).Completed && late.Effects.Count>0,"late reply represents actual durable source reward");
        long experience=late.State.Experience,cash=late.State.Cash,revision=late.State.Revision;
        await Story(client,StarterStoryOp.Close,new StarterStoryCloseRequest{Session=accepted.Menu!.Session});
        var reopened=await Open(client,"yesou");
        Check(reopened.State!.Experience==experience && reopened.State.Cash==cash && reopened.State.Revision==revision && reopened.State.Tasks.Single(t=>t.TaskId==261).Completed,"reopen refresh preserves committed reward without rollback");
        Check(reopened.Menu!.Session!=accepted.Menu.Session,"reopen acquires fresh NPC serial");
        string before=fixture.StateJson();
        var replay=await Story(client,StarterStoryOp.Finish,finish);
        Check(replay.WasReplay && replay.Effects.Count==0 && fixture.StateJson()==before,"same delayed intent replay cannot duplicate durable reward");
        var duplicate=await Story(client,StarterStoryOp.Finish,TaskIntent(reopened,261));
        Check(!duplicate.Accepted && duplicate.Code=="starter_task_completed" && fixture.StateJson()==before,"new click on already completed task cannot award again");
    }
    private async Task FullChain()
    {
        var credentials = StarterHostFixture.Credentials();
        uint actorId; long finalRevision; string oldInventoryToken; long itemId;
        await using (var fixture = Fixture("chain"))
        {
            await fixture.Host.StartAsync();
            await using var client = await StarterHostWire.Connect(fixture.Host.Port);
            Check(Code(await client.Call(StarterStoryOp.StateRequest, new EmptyRequest())) == "authentication_required", "anonymous actor cannot access story");
            Check((await client.Call(Op.AuthRegister, credentials)).Json<AuthResult>().Success, "real registration succeeds");
            Check(Code(await client.Call(StarterStoryOp.StateRequest, new EmptyRequest())) == "character_required", "registered account needs selected actor");
            actorId = (await StarterHostFixture.Create(client, StarterHostFixture.Intent())).CharacterId;
            await StarterHostFixture.Select(client, actorId);
            var state = await State(client);
            Check(state.Accepted && state.Enabled && state.State is { Experience: 0, Cash: 0, Level: 1, Task3359: 0 }, "new actor retains actual fresh defaults");
            byte[] beforeJournal = File.ReadAllBytes(fixture.StoreFile);
            var journalRead = await State(client);
            Check(journalRead.State!.Revision == state.State!.Revision && beforeJournal.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "journal refresh is durable read-only");
            Check(state.State!.Tasks.All(t => !t.Accepted && !t.Completed) && state.State.Items.Count == 0 && state.Menu is null && state.InventoryContext is not null,
                "state provides inventory context without implicit quest acceptance or dialogue");
            await Reject(fixture, client, StarterStoryOp.Open, new StarterStoryOpenRequest { NpcKey = "weapons", ExpectedRevision = state.State.Revision }, "starter_npc_contact_required");
            await Reject(fixture, client, StarterStoryOp.Open, new StarterStoryOpenRequest { NpcKey = "li-feng-shou", ExpectedRevision = state.State.Revision }, "starter_npc_unsupported");
            await Walk(fixture, client, "yesou"); state = await Open(client, "yesou");
            Check(state.Accepted && state.Menu is { NpcName: "野叟", SourceSpawnId: 24849, SourceEntryId: 1116 }, "menu bound to actual pinned source NPC identity");
            Check(state.Menu!.Tasks.Single(t => t.TaskId == 261).CanAccept && state.Menu.Tasks.All(t => t.TaskId != 264), "only finite source task261 enabled");
            var catalog = StarterStoryCatalog.Load(Path.Combine(root, "server-business/Online/StarterStory/Resources"));
            foreach (var task in state.Menu.Tasks)
            {
                var original = catalog.Definitions[task.TaskId];
                Check(task.AcceptDialogue.SequenceEqual(original.AcceptDialogue.Select(s => s.Replace("NpcName", "<color=green>" + original.FromNpc + "<color>", StringComparison.Ordinal))) &&
                    task.FinishDialogue.SequenceEqual(original.FinishDialogue.Select(s => s.Replace("NpcName", "<color=green>" + original.ToNpc + "<color>", StringComparison.Ordinal))),
                    "wire preserves pinned source dialogue and empty pages for " + task.TaskId);
            }
            await Reject(fixture, client, StarterStoryOp.Accept, TaskIntent(state, 264), "starter_task_unsupported");
            await Reject(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 261), "starter_task_not_accepted");
            await Reject(fixture, client, StarterStoryOp.Accept, TaskIntent(state, 262), "starter_prerequisite");
            await Reject(fixture, client, StarterStoryOp.Accept, TaskIntent(state, 261) with { Session = state.InventoryContext!.Session }, "starter_session_stale");
            await Reject(fixture, client, StarterStoryOp.Accept, TaskIntent(state, 261) with { ExpectedRevision = state.State!.Revision - 1 }, "starter_revision_stale");
            state = await WriteFailureThenRetry(fixture, client, StarterStoryOp.Accept, TaskIntent(state, 261));
            Check(state.State!.Tasks.Single(t => t.TaskId == 261).Accepted && state.State.Experience == 0 && state.State.Task3359 == 1, "accept261 records source task without rewards");
            Check(TaskJournalModel.Ordered(state.State!).First().TaskId == 261 && TaskJournalModel.Status(state.State!.Tasks.Single(t => t.TaskId == 261)) == "目标已达成 · 待交付", "journal projects live accepted objective without NPC CanFinish inference");
            var finish261 = TaskIntent(state, 261) with { RequestId = Guid.NewGuid().ToString("N") };
            state = await WriteFailureThenRetry(fixture, client, StarterStoryOp.Finish, finish261);
            Check(state.State!.Experience == 10 && state.State.MainTaskNew1B == 1 && state.State.Level == 1, "finish261 adds10 actual EXP and metric without level-up");
            Check(TaskJournalModel.Status(state.State!.Tasks.Single(t => t.TaskId == 261)) == "已完成" && TaskJournalModel.ContactKey(state.State!.Tasks.Single(t => t.TaskId == 261)) == "", "journal completed source bit disables repeat navigation");
            var accept262 = TaskIntent(state, 262) with { RequestId = Guid.NewGuid().ToString("N") };
            state = await Story(client, StarterStoryOp.Accept, accept262);
            Check(state.Accepted && state.State!.Task3359 == 2, "explicit accept262 follows completed261");
            string beforeReplay = fixture.StateJson(); var replay = await Story(client, StarterStoryOp.Accept, accept262);
            Check(replay.Accepted && replay.WasReplay && replay.Effects.Count == 0 && fixture.StateJson() == beforeReplay, "request cache replays acceptance with no duplicate source effects");
            await Reject(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 262), "starter_wrong_npc");
            string oldMenu = state.Menu!.Session;
            var movement = await StarterHostFixture.State(client);
            var moving = (await client.Call(AdventureMovementOp.Move, StarterHostFixture.Move(movement, StarterHostFixture.Target("weapons")))).Json<AdventureMovementReply>();
            Check(moving.Accepted, "movement starts through actual network authority");
            Check(Code(await client.Call(StarterStoryOp.Finish, TaskIntent(state, 262))) == "starter_movement_active", "effects reject moving actor before first movement tick");
            await client.Call(AdventureMovementOp.Stop, StarterHostFixture.Stop(moving.State!));
            await Reject(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 262) with { Session = oldMenu }, "starter_session_stale");
            await Walk(fixture, client, "weapons"); state = await Open(client, "weapons");
            Check(state.Menu!.Tasks.Single(t => t.TaskId == 262).CanFinish, "recipient current menu allows262 finish");
            state = await WriteFailureThenRetry(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 262));
            Check(state.State!.Experience == 20 && state.State.Items.Count == 1 && state.State.Items[0] is { Name: "侠少护腕", Particular: 10015, Quantity: 1, EquipmentSlot: 0, Weight: 35 },
                "finish262 commits exact pinned reward as one actual bag instance");
            itemId = state.State.Items.Single().InstanceId;
            replay = await Story(client, StarterStoryOp.Accept, accept262);
            Check(replay.WasReplay && replay.State!.Experience == 20 && replay.State.Items.Count == 1 && replay.Menu!.NpcKey == "weapons", "old request replay returns current inventory and menu rather than stale state");
            state = await Story(client, StarterStoryOp.Accept, TaskIntent(state, 263));
            Check(state.Accepted && state.State!.Task3359 == 3 && state.State.Task3378 == 0, "task263 explicitly accepted at weapons NPC");
            await Reject(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 263), "starter_equipment_required");
            await Reject(fixture, client, StarterStoryOp.Equip, ItemIntent(state) with { Session = state.Menu!.Session }, "starter_inventory_session_stale");
            await Reject(fixture, client, StarterStoryOp.Equip, ItemIntent(state) with { InstanceId = itemId + 1 }, "starter_item_not_owned");
            await Reject(fixture, client, StarterStoryOp.Equip, ItemIntent(state) with { ItemGeneration = 2 }, "starter_item_not_owned");
            await Reject(fixture, client, StarterStoryOp.Equip, ItemIntent(state) with { EquipmentSlot = 1 }, "starter_equipment_slot_unsupported");
            // Move away with the production scheduler, then equip through inventory.
            movement = await StarterHostFixture.State(client);
            moving = (await client.Call(AdventureMovementOp.Move, StarterHostFixture.Move(movement, StarterHostFixture.Target("yesou")))).Json<AdventureMovementReply>();
            for (int i = 0; i < 7; i++) { moving = moving with { State = await fixture.Step(client, moving.State!) }; movementTicks++; }
            await client.Call(AdventureMovementOp.Stop, StarterHostFixture.Stop(moving.State!));
            state = await State(client);
            Check(!(await StarterHostFixture.World(client)).Npcs.Single(n => n.Key == "weapons").CanContact && state.Menu is null, "actual movement leaves NPC contact and clears conversation");
            state = await WriteFailureThenRetry(fixture, client, StarterStoryOp.Equip, ItemIntent(state));
            Check(state.State!.Items.Single().EquipmentSlot == 2 && state.State.Items.Single().BagCell == -1 && state.State.Tasks.Single(t => t.TaskId == 263).ObjectiveMet,
                "owned inventory equipment works away from NPC and updates source condition7000");
            var equipped = ItemIntent(state) with { RequestId = Guid.NewGuid().ToString("N") };
            state = await Story(client, StarterStoryOp.Unequip, equipped);
            Check(state.Accepted && state.State!.Items.Single().EquipmentSlot == 0 && !state.State.Tasks.Single(t => t.TaskId == 263).ObjectiveMet, "unequip updates actual location and live objective");
            var equip = ItemIntent(state) with { RequestId = Guid.NewGuid().ToString("N") };
            state = await Story(client, StarterStoryOp.Equip, equip);
            Check(state.Accepted, "source-owned item can be equipped again");
            beforeReplay = fixture.StateJson(); replay = await Story(client, StarterStoryOp.Equip, equip);
            Check(replay.WasReplay && replay.Accepted && replay.Effects.Count == 0 && fixture.StateJson() == beforeReplay, "equipment replay has one actual location and no extra effects");
            await Walk(fixture, client, "weapons"); state = await Open(client, "weapons");
            state = await WriteFailureThenRetry(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 263));
            Check(state.State is { Experience: 30, Cash: 50, Level: 1, Task3359: 3, Task3378: 0, MainTaskNew1B: 1 } && state.State.Tasks.All(t => t.Completed && !t.Accepted),
                "all three actual completions yield exactly30EXP50cash with level1 unchanged");
            Check(state.State!.Items.Single().InstanceId == itemId && state.State.Items.Single().EquipmentSlot == 2 && state.State.Tasks.All(t => !t.CanAccept), "equipped reward remains owned and no264 opens");
            await Reject(fixture, client, StarterStoryOp.Finish, TaskIntent(state, 263), "starter_task_completed");
            await Reject(fixture, client, StarterStoryOp.Accept, TaskIntent(state, 264), "starter_task_unsupported");
            await client.Call(Op.Ping, new EmptyRequest());
            var resultIndex = client.Observed.FindLastIndex(p => p.Opcode == StarterStoryOp.Reply && p.Json<StoryReply>().RequestOpcode == StarterStoryOp.Finish && p.Json<StoryReply>().Accepted);
            var changedIndex = client.Observed.FindIndex(resultIndex + 1, p => p.Opcode == StarterStoryOp.Changed);
            Check(resultIndex >= 0 && changedIndex > resultIndex, "accepted result precedes changed snapshots on actual socket");
            var persisted = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(fixture.StoreFile), BusinessStore.Json)!;
            Check(persisted.AdventurePlayers[actorId].Experience == 30 && persisted.Gameplay.Actors[actorId].Economy!.Cash == 50 &&
                persisted.AdventurePlayers[actorId].Inventory.Equipment[2] == itemId, "real durable snapshot matches final rewards and equipment");
            Check(fixture.Host.Store.State.Gameplay.Actors[actorId].Potential == 0, "no potential points or level-up invented");
            finalRevision = state.State.Revision; oldInventoryToken = state.InventoryContext!.Session;
        }
        await using (var reopened = Fixture("chain"))
        {
            await reopened.Host.StartAsync(); await using var client = await reopened.Login(credentials);
            await StarterHostFixture.Select(client, actorId); var state = await State(client);
            Check(state.State is { Experience: 30, Cash: 50, Level: 1 } && state.State.Revision == finalRevision && state.State.Items.Single().InstanceId == itemId && state.Menu is null,
                "cold host reopen retains exact real rewards without importing or moving actor");
            await Reject(reopened, client, StarterStoryOp.Unequip, ItemIntent(state) with { Session = oldInventoryToken }, "starter_inventory_session_stale");
        }
    }
    private async Task SessionBoundaries()
    {
        await using var fixture = Fixture("sessions"); await fixture.Host.StartAsync();
        var credentials = StarterHostFixture.Credentials();
        await using var client = await fixture.Register(credentials);
        uint id = (await StarterHostFixture.Create(client, StarterHostFixture.Intent())).CharacterId;
        await StarterHostFixture.Select(client, id); await Walk(fixture, client, "yesou");
        var state = await Open(client, "yesou"); var command = TaskIntent(state, 261);
        await using var other = await fixture.Register(StarterHostFixture.Credentials());
        uint otherId = (await StarterHostFixture.Create(other, StarterHostFixture.Intent("旁观侠客"))).CharacterId;
        await StarterHostFixture.Select(other, otherId); await Walk(fixture, other, "yesou");
        var otherMenu = await Open(other, "yesou");
        await Reject(fixture, other, StarterStoryOp.Accept, command with { ExpectedRevision = otherMenu.State!.Revision }, "starter_session_stale");
        Check((await State(other)).Menu!.Session == otherMenu.Menu!.Session, "foreign token cannot close victim's current menu");
        await Reject(fixture, client, StarterStoryOp.Close, new StarterStoryCloseRequest { Session = "foreign" }, "starter_session_stale");
        var closed = await Story(client, StarterStoryOp.Close, new StarterStoryCloseRequest { Session = state.Menu!.Session });
        Check(closed.Accepted && closed.Menu is null && closed.InventoryContext is not null, "close removes menu and retains purpose-separated inventory access");
        await Reject(fixture, client, StarterStoryOp.Accept, command, "starter_session_stale");
        state = await Open(client, "yesou"); command = TaskIntent(state, 261);
        fixture.Clock.Advance(TimeSpan.FromSeconds(61));
        string before = fixture.StateJson(); var expired = await client.Call(StarterStoryOp.Accept, command);
        Check(!Accepted(expired) && Code(expired) is "starter_session_expired" or "starter_session_stale" && before == fixture.StateJson(), "monotonic60second menu expiry blocks original intent");
        state = await Open(client, "yesou"); command = TaskIntent(state, 261);
        await client.Call(Op.CharacterLeave, new EmptyRequest()); await StarterHostFixture.Select(client, id);
        await Reject(fixture, client, StarterStoryOp.Accept, command, "starter_session_stale");
        state = await Open(client, "yesou"); command = TaskIntent(state, 261);
        await using var replacement = await fixture.Login(credentials); await StarterHostFixture.Select(replacement, id);
        Check(Code(await client.Call(StarterStoryOp.Accept, command)) == "character_required", "replaced selected owner loses story authority");
        await Reject(fixture, replacement, StarterStoryOp.Accept, command, "starter_session_stale");
        state = await Open(replacement, "yesou"); command = TaskIntent(state, 261);
        await replacement.Call(Op.Logout, new EmptyRequest());
        Check(Code(await replacement.Call(StarterStoryOp.Accept, command)) == "authentication_required", "logout revokes story requests");
        Check((await replacement.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success, "same account authenticates again normally");
        await StarterHostFixture.Select(replacement, id);
        await Reject(fixture, replacement, StarterStoryOp.Accept, command, "starter_session_stale");
        Check(fixture.Host.Store.State.AdventurePlayers[id].Tasks.Values.All(v => v == 0) && fixture.Host.Store.State.AdventurePlayers[otherId].Tasks.Values.All(v => v == 0),
            "stale foreign expired and replaced sessions never accept261");
    }
    private async Task WireAndGates()
    {
        await using var fixture = Fixture("gates"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(StarterHostFixture.Credentials());
        uint id = (await StarterHostFixture.Create(client, StarterHostFixture.Intent())).CharacterId;
        await StarterHostFixture.Select(client, id); await Walk(fixture, client, "yesou");
        var state = await Open(client, "yesou"); var command = TaskIntent(state, 261);
        foreach ((string field, JsonNode? value) in new (string, JsonNode?)[]
        {
            ("characterId", JsonValue.Create(id)), ("generation", JsonValue.Create(1)), ("account", JsonValue.Create("other")),
            ("ownerToken", JsonValue.Create(1)), ("hp", JsonValue.Create(100)), ("cash", JsonValue.Create(5000)),
            ("experience", JsonValue.Create(5000)), ("tasks", new JsonObject()), ("position", new JsonObject()),
            ("itemDefinition", new JsonObject()), ("quantity", JsonValue.Create(50)), ("npcKey", JsonValue.Create("yesou"))
        })
        {
            var raw = JsonSerializer.SerializeToNode(command with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options)!.AsObject(); raw[field] = value;
            string before = fixture.StateJson(); var reply = await client.Raw(StarterStoryOp.Accept, raw.ToJsonString());
            Check(!Accepted(reply) && Code(reply) == "malformed_payload" && fixture.StateJson() == before, "network authority injection rejected: " + field);
        }
        string wire = JsonSerializer.Serialize(command with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options);
        Check(Code(await client.Raw(StarterStoryOp.Accept, wire[..^1] + ",\"taskId\":263}")) == "duplicate_json_key", "duplicate task fields are rejected before effects");
        var request = command with { RequestId = Guid.NewGuid().ToString("N") };
        await Reject(fixture, client, StarterStoryOp.Accept, request with { Session = "invalid" }, "starter_session_stale");
        Check(Code(await client.Call(StarterStoryOp.Accept, request)) == "request_id_payload_conflict", "existing request cache refuses changed payload under same id");
        fixture.Clock.Advance(TimeSpan.FromSeconds(1));
        // Negative-only trusted gate controls. Normal actor creation and movement
        // still use the production network path; no successful quest uses injected
        // player state. Every temporary health/combat override is restored first.
        async Task Control(Action action)
        {
            string marker = Guid.NewGuid().ToString("N");
            fixture.Host.BeforeHandle = packet =>
            {
                if (packet.Opcode == Op.Ping && packet.Json<EmptyRequest>().RequestId == marker)
                { action(); fixture.Host.BeforeHandle = null; }
            };
            await client.Call(Op.Ping, new EmptyRequest { RequestId = marker });
        }
        int hp = fixture.Host.Store.State.AdventurePlayers[id].Hp;
        await Control(() => fixture.Host.Store.State.AdventurePlayers[id].Hp = 0);
        var denied = await Story(client, StarterStoryOp.Accept, command);
        Check(!denied.Accepted && denied.Code == "starter_actor_unavailable" && fixture.Host.Store.State.AdventurePlayers[id].Tasks.Values.All(v => v == 0), "real request from downed canonical actor cannot accept");
        await Control(() => fixture.Host.Store.State.AdventurePlayers[id].Hp = hp);
        state = await Open(client, "yesou"); command = TaskIntent(state, 261);
        await Control(() => fixture.Host.Store.State.Gameplay.Actors[id].Travel!.FightState = 1);
        denied = await Story(client, StarterStoryOp.Accept, command);
        Check(!denied.Accepted && denied.Code == "starter_actor_unavailable" && fixture.Host.Store.State.AdventurePlayers[id].Tasks.Values.All(v => v == 0), "real request from combat actor cannot accept");
        await Control(() => fixture.Host.Store.State.Gameplay.Actors[id].Travel!.FightState = 0);
        state = await Open(client, "yesou"); command = TaskIntent(state, 261);
        await Control(() => { fixture.Host.Npc.BeforeSave = () => throw new IOException("starter_host_controlled_shared_save_failure"); fixture.Host.Npc.Checkpoint(); });
        var dirty = await Story(client, StarterStoryOp.Accept, command);
        Check(!dirty.Accepted && !dirty.Saved && dirty.Code == "starter_existing_save_pending" && fixture.Host.Store.State.AdventurePlayers[id].Tasks.Values.All(v => v == 0),
            "shared legacy dirty producer blocks story and cannot report saved success");
        await Control(() => { fixture.Host.Npc.BeforeSave = null; fixture.Host.Npc.Checkpoint(); });
        state = await Open(client, "yesou");
        Check(state.Accepted && state.Saved, "actual shared checkpoint restores honest story admission");
        var movement = await StarterHostFixture.State(client);
        var moving = (await client.Call(AdventureMovementOp.Move, StarterHostFixture.Move(movement, StarterHostFixture.Target("weapons")))).Json<AdventureMovementReply>();
        await fixture.Fault(client, true); var failedMovement = await fixture.Step(client, moving.State!);
        Check(!failedMovement.Saved, "actual movement checkpoint failure established");
        var pending = await Story(client, StarterStoryOp.StateRequest, new EmptyRequest());
        Check(!pending.Accepted && !pending.Saved && pending.Code == "starter_existing_save_pending" && pending.State is null && pending.Menu is null && pending.InventoryContext is null,
            "pending movement cannot leak an actionable or falsely saved story state");
        await fixture.Fault(client, false); fixture.Clock.Advance(TimeSpan.FromMilliseconds(100)); await Task.Delay(150);
        Check((await State(client)).Saved, "production scheduler recovery restores saved state");
        Check(fixture.Host.Store.State.AdventurePlayers[id].Tasks.Values.All(v => v == 0), "all negative-only gate controls leave canonical starter tasks untouched");
    }
}
