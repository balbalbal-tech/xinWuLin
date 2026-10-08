using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

if (args.Length != 3) throw new ArgumentException("usage: FemaleCreationStory.Tests repository-root verified-maps fresh-report-directory");
await new FemaleCreationStorySuite(args).Run();

internal sealed class FemaleCreationStorySuite
{
    private readonly string root, maps, report;
    private readonly string temporary = Path.Combine(Path.GetTempPath(), "female-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> passed = [];
    private int assertions, movementTicks, movements;
    internal FemaleCreationStorySuite(string[] args)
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
    private static AdventureCreateRequest Female(string name = "泉州女侠") => CityHostFixture.Intent(name) with
    { AppearanceId = AdventureInitialPolicy.FemaleAppearanceId, Gender = "female", PolicyId = AdventureInitialPolicy.FemaleId, PolicyVersion = AdventureInitialPolicy.FemaleVersion };
    private void InvalidState(OnlineState source, Action<OnlineState> alter, string label)
    {
        var copy = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(source, BusinessStore.Json), BusinessStore.Json)!;
        alter(copy); assertions++;
        try { BusinessStore.Validate(copy); }
        catch (Exception e) when (e is InvalidDataException or JsonException) { return; }
        throw new InvalidOperationException("female_invalid_state_accepted:" + label);
    }
    internal async Task Run()
    {
        try
        {
            VerifyCatalog(); passed.Add("pinned-female-source-closure-and-unchanged-male-catalog");
            await Defaults(); passed.Add("legacy-default-catalog-and-female-policy-fence");
            await CreationAndStory(); passed.Add("normal-auth-female-creation-full-exact-source-branch-and-mixed-profile-reopen");
            File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
            {
                passed = true, assertions, movementTicks, movements, scenarios = passed,
                authority = "Real TCP normal auth/create/select, actual production movement scheduler and contact; no happy-path imported actor or direct position mutation",
                originalGsExecuted = false, godotExecuted = false, bodyInferred = false,
                sourceCommit = StarterStoryCatalog.SourceCommit, femaleSourceSha256 = FemaleStoryCatalog.SourceSha256,
                femalePolicySha256 = AdventureInitialPolicy.FemaleSha256, privateStateRemoved = true
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, movementTicks, movements }));
        }
        catch (Exception error)
        {
            File.WriteAllText(Path.Combine(report, "failure.json"), JsonSerializer.Serialize(new { passed = false, assertions, error = error.ToString() }));
            throw;
        }
        finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
    }
    private void VerifyCatalog()
    {
        string city = Path.Combine(root, "server-business/Online/CityTour/Resources");
        var original = CityTourCatalog.Load(city);
        var extended = CityTourCatalog.Load(city, includeFemale: true);
        Check(original.Definitions.Keys.Order().SequenceEqual(CityTourPolicy.CityTaskIds) && extended.Definitions.Count == 9,
            "female source extension retains unchanged male catalog identity");
        Check(extended.Definitions[265].Story.ToKey == "womens-clothing" && extended.Definitions[267].Story.FromKey == "womens-clothing" &&
            extended.Definitions[265].Story.FinishDialogue.Count == 0 && extended.Definitions[267].Story.FinishDialogue.Count == 0,
            "exact female source NPC branch and empty original finish dialogue");
        Check(AdventureInitialPolicy.SourceSex("male") == 1 && AdventureInitialPolicy.SourceSex("female") == 2 &&
            StarterStoryPolicy.CompletionMask(265) == 1L << 16 && StarterStoryPolicy.CompletionMask(267) == 1L << 18,
            "exact source Sex values and female completion-bit ordinals");
        string copy = Path.Combine(temporary, "source-tamper");
        foreach (string source in Directory.EnumerateFiles(city, "*", SearchOption.AllDirectories))
        {
            string destination = Path.Combine(copy, Path.GetRelativePath(city, source));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!); File.Copy(source, destination);
        }
        foreach (string filename in new[] { "female-source-contract.json", "female-visual-identity.json" })
        {
            string file = Path.Combine(copy, filename); File.AppendAllText(file, " "); bool denied = false;
            try { CityTourCatalog.Load(copy, includeFemale: true); } catch (InvalidDataException) { denied = true; }
            Check(denied, "tampered female source or visual identity rejected:" + filename);
            File.Copy(Path.Combine(city, filename), file, true);
        }
    }
    private async Task Defaults()
    {
        await using var fixture = Fixture("defaults", city: false); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(CityHostFixture.Credentials());
        var catalog = (await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
        Check(catalog.Choices.Count == 1 && catalog.Choices[0].Gender == "male" && catalog.PolicyVersion == 1, "old default remains one male v1 choice");
        Check(!(await CityHostFixture.Create(client, Female())).Accepted && fixture.Host.Store.State.AdventurePlayers.Count == 0, "female requires explicitly loaded city sources");
    }
    private async Task CreationAndStory()
    {
        var credentials = CityHostFixture.Credentials(); var female = Female(); uint id = 0, male = 0;
        string maleSnapshot = "", maleActorSnapshot = "", save = Path.Combine(temporary, "chain");
        await using (var fixture = new CityHostFixture(root, maps, save))
        {
            await fixture.Host.StartAsync();
            await using var client = await fixture.Register(credentials);
            var catalog = (await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
            Check(catalog.Choices.Count == 2 && catalog.PolicyId == AdventureInitialPolicy.Id && catalog.PolicyVersion == 1 &&
                catalog.Choices.Single(c => c.Gender == "female") is { AppearanceId: 10212, PolicyVersion: 2 } choice &&
                choice.PolicySha256 == AdventureInitialPolicy.FemaleSha256, "source female choice carries explicit v2 while old catalog root remains v1");
            var createdMale = await CityHostFixture.Create(client, CityHostFixture.Intent("旧制男客"));
            Check(createdMale.Accepted, "ordinary male v1 creation remains supported"); male = createdMale.CharacterId;
            maleSnapshot = JsonSerializer.Serialize(fixture.Host.Store.State.AdventurePlayers[male], BusinessStore.Json);
            maleActorSnapshot = JsonSerializer.Serialize(fixture.Host.Store.State.Gameplay.Actors[male], BusinessStore.Json);
            string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
            foreach (var forged in new[] { female with { AppearanceId = 1012 }, female with { AppearanceId = 1011 },
                female with { Gender = "male" }, female with { PolicyVersion = 1 }, female with { PolicyId = AdventureInitialPolicy.Id },
                female with { Gender = "Female" }, female with { AppearanceId = 2042 } })
                Check(!(await CityHostFixture.Create(client, forged)).Accepted && fixture.StateJson() == before, "forged appearance/gender/policy combination is atomic rejection");
            var raw = System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(female with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options))!.AsObject();
            raw["body"] = 2;
            Check(!(await client.Raw(AdventureOp.Create, raw.ToJsonString())).Json<ActionResult>().Success && fixture.StateJson() == before, "creation cannot smuggle source Body");
            await fixture.Fault(client, true);
            var failed = await CityHostFixture.Create(client, female);
            Check(!failed.Accepted && !failed.Saved && failed.Code == "adventure_creation_save_failed" && fixture.StateJson() == before &&
                disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "female creation save failure leaves no actor receipt or membership");
            await fixture.Fault(client, false);
            var created = await CityHostFixture.Create(client, female);
            Check(created.Accepted && created.Saved && !created.WasReplay, "normal authenticated female creation"); id = created.CharacterId;
            var replay = await CityHostFixture.Create(client, female);
            Check(replay.Accepted && replay.WasReplay && replay.CharacterId == id, "same creation intent returns owned female once");
            Check((await CityHostFixture.Create(client, female with { Name = "另一女侠" })).Code == "adventure_creation_nonce_conflict", "creation nonce binds requested name gender and appearance");
            var player = fixture.Host.Store.State.AdventurePlayers[id]; var actor = fixture.Host.Store.State.Gameplay.Actors[id];
            Check(player is { Gender: "female", AppearanceId: 10212, PolicyVersion: 2, Sect: 0, Route: 0, Experience: 0, Hp: 100, MaxHp: 100 } &&
                actor.Level == 1 && actor.Potential == 0 && actor.Economy!.Cash == 0 && actor.Skills.Count == 0 && player.Inventory.Items.Count == 0,
                "source visual row grants no faction route skills level items or implicit GS Body");
            Check(player.PolicySha256 == AdventureInitialPolicy.FemaleSha256 && fixture.Host.Store.State.AdventureCreations.Values.Single(c => c.CharacterId == id).Gender == "female",
                "female policy and creation ownership persist together");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].Gender = "male", "gender cannot rewrite old policy");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].AppearanceId = 1011, "appearance cannot cross source identity");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].PolicySha256 = AdventureInitialPolicy.Sha256, "female cannot claim v1 eligibility");
            InvalidState(fixture.Host.Store.State, s => s.AdventureCreations.Values.Single(c => c.CharacterId == id).Account = "foreign", "receipt must belong to current owner");
            await using (var outsider = await fixture.Register(CityHostFixture.Credentials()))
                Check(!(await outsider.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = id })).Json<ActionResult>().Success,
                    "other account cannot select female owner");
            Check((await CityHostFixture.Create(client, Female("容量女客甲"))).Accepted && (await CityHostFixture.Create(client, Female("容量女客乙"))).Accepted,
                "mixed profile slots count all old and new owners");
            Check((await CityHostFixture.Create(client, Female("容量女客丙"))).Code == "adventure_character_slots_full", "female honors same bounded creation capacity");
            await CityHostFixture.Select(client, id);
            var world = await CityHostFixture.World(client);
            Check(world.Self.Gender == "female" && world.Self.AppearanceId == 10212 && world.Npcs.Count == 11 &&
                world.Npcs.Single(n => n.Key == "womens-clothing").ModelResource == "npc_10073" && world.Npcs.All(n => n.Key != "mens-clothing"),
                "female source display identity and exact women shop bind into real world");
            var state = await FirstThree(fixture, client);
            Console.WriteLine("PASS normal female creation and original starter261-263 equipment gate");
            Check(state.State!.Tasks.Select(t => t.TaskId).SequenceEqual(CityTourPolicy.FemaleFullTaskIds), "female projects exact265267 branch and shared convergence");
            await Reject(fixture, client, StarterStoryOp.Accept, Intent(state, 264), "starter_task_unsupported");
            ModuleCapacity(fixture, id);
            state = await Open(client, "weapons");
            state = await FailWriteThenRetry(fixture, client, StarterStoryOp.Accept, Intent(state, 265));
            Check(player.CityTour is { Version: 2, AcceptedTask: 265 } adoption && adoption.SourceCatalogSha256 == FemaleStoryCatalog.SourceSha256 &&
                adoption.OriginalCreationPolicySha256 == AdventureInitialPolicy.FemaleSha256, "female adoption is owned versioned and durably source-bound");
            await Walk(fixture, client, "womens-clothing"); state = await Open(client, "womens-clothing");
            Check(state.Menu is { SourceSpawnId: 24878, SourceEntryId: 1442 }, "exact original female NPC menu identity");
            state = await FailWriteThenRetry(fixture, client, StarterStoryOp.Finish, Intent(state, 265));
            Check(state.State!.Experience == 50 && state.State.Items.Single(i => i.Detail == 96).Name == "新手上衣包", "female receives source bag unopened before20EXP");
            var bag = state.State.Items.Single(i => i.Detail == 96);
            await Reject(fixture, client, StarterStoryOp.Equip, new StarterStoryEquipmentRequest { Session = state.InventoryContext!.Session,
                ExpectedRevision = state.State.Revision, InstanceId = bag.InstanceId, ItemGeneration = bag.Generation, EquipmentSlot = 2 }, "starter_item_not_equippable");
            state = await Step(fixture, client, 267, "womens-clothing", "accessories");
            Check(state.State!.Experience == 70 && state.State.Items.Single(i => i.Detail == 102).Particular == 45, "female exact jade45 reward");
            state = await Story(client, StarterStoryOp.Accept, Intent(state, 268));
            Check(state.Accepted && player.Tasks[2968] == 268 && player.CityTour!.Completions.Count == 2, "female267 converges to268 with durable history");
            Console.WriteLine("PASS exact female265-267 rewards, save faults and268 convergence");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].Tasks[3016] |= StarterStoryPolicy.CompletionMask(264), "male completion forged into female topology");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].CityTour!.Completions[265].SourceCatalogSha256 = CityTourCatalog.SourceSha256,
                "male source receipt cannot replace female issuance");
            Check(JsonSerializer.Serialize(fixture.Host.Store.State.AdventurePlayers[male], BusinessStore.Json) == maleSnapshot &&
                JsonSerializer.Serialize(fixture.Host.Store.State.Gameplay.Actors[male], BusinessStore.Json) == maleActorSnapshot, "female work never rewrites existing male save");
        }
        await using (var fixture = new CityHostFixture(root, maps, save))
        {
            await fixture.Host.StartAsync();
            await using var client = await fixture.Login(credentials); await CityHostFixture.Select(client, id);
            var player = fixture.Host.Store.State.AdventurePlayers[id]; var state = await State(client);
            Check(player.Tasks[2968] == 268 && player.CityTour!.Completions.ContainsKey(267) && state.State!.MainTaskNew6B == 1,
                "female accepted268 and source receipts survive cold restart");
            await Walk(fixture, client, "medicine"); state = await Open(client, "medicine");
            state = await FailWriteThenRetry(fixture, client, StarterStoryOp.Finish, Intent(state, 268));
            Check(state.State!.Experience == 110 && state.State.Items.Single(i => i.Genre == 1).Quantity == 20, "female source medicine stack20 and40EXP after durable retry");
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(state, 268), "starter_task_completed");
            state = await Step(fixture, client, 269, "medicine", "general-store");
            Check(state.State!.Tasks.Single(t => t.TaskId == 270).AcceptDialogue.Single().Contains("女侠回去找野叟", StringComparison.Ordinal), "source Sex2 renders女侠 token");
            state = await Step(fixture, client, 270, "general-store", "yesou");
            state = await Step(fixture, client, 271, "yesou", "city-guard");
            state = await Step(fixture, client, 272, "city-guard", "martial-teacher");
            Check(state.State is { Experience: 310, Cash: 200, Level: 1, Task3359: 10 } && state.State.Tasks.All(t => t.Completed) &&
                player.CityTour!.Completions.Count == 7 && player.Sect == 0 && player.Route == 0 && player.Inventory.Items.Count == 4,
                "full female source chain closes without faction route level or bag-use inventions");
            Console.WriteLine("PASS female268-272 after cold restart;310EXP200copper, no school or level grant");
            foreach (int task in new[] { 264, 266, 273, 292 })
                await Reject(fixture, client, StarterStoryOp.Accept, Intent(state, task), "starter_task_unsupported");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].CityTour!.Completions.Remove(267), "completed female task requires durable issuance receipt");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].CityTour!.AcceptedTask = 264, "adoption cannot cross branches");
            InvalidState(fixture.Host.Store.State, s => s.AdventurePlayers[id].Inventory.Items.Values.Single(i => i.Genre == 1).Quantity = 21, "medicine exceeds exact issued quantity");
            Check(JsonSerializer.Serialize(fixture.Host.Store.State.AdventurePlayers[male], BusinessStore.Json) == maleSnapshot, "old male profile identical after mixed cold reopen and full female chain");
        }
        await using (var fixture = new CityHostFixture(root, maps, save))
        {
            await fixture.Host.StartAsync();
            await using var client = await fixture.Login(credentials); await CityHostFixture.Select(client, id);
            Check((await State(client)).State!.Tasks.All(t => t.Completed), "female terminal receipts reopen without replay");
            await using var replacement = await fixture.Login(credentials); await CityHostFixture.Select(replacement, id);
            var old = await client.Call(StarterStoryOp.StateRequest, new EmptyRequest());
            Check(!Accepted(old), "superseded selected owner cannot access female state");
        }
    }
    private void ModuleCapacity(CityHostFixture fixture, uint id)
    {
        // Negative-only isolated proposals; the real happy-path state is untouched.
        foreach (bool weight in new[] { false, true })
        {
            var copy = JsonSerializer.Deserialize<OnlineState>(fixture.StateJson(), BusinessStore.Json)!;
            var player = copy.AdventurePlayers[id];
            do
            {
                long itemId = player.Inventory.NextInstanceId++;
                player.Inventory.Items.Add(itemId, new() { InstanceId = itemId, Generation = 1, Genre = 9, Detail = 1, Particular = 1,
                    Name = "NEW capacity fixture", Quantity = 1, Weight = weight ? 930 : 0, RequiredLevel = 1, EquipmentSlot = 0, SourceCatalogSha256 = new string('a', 64) });
                player.Inventory.BagSlots[player.Inventory.BagSlots.IndexOf(0)] = itemId;
            } while (!weight && player.Inventory.FreeCells > 2);
            BusinessStore.Validate(copy);
            var catalog = StarterStoryCatalog.Load(Path.Combine(root, "server-business/Online/StarterStory/Resources"))
                .WithCityTour(Path.Combine(root, "server-business/Online/CityTour/Resources"));
            var service = new StarterStoryService(copy, catalog, fixture.Navigation, _ => null, (_, _) => throw new InvalidOperationException("capacity must reject before commit"), () => true);
            var reply = service.Accept(new(id, player.CharacterGeneration, copy.Characters[id].Account, 1), "weapons", 265, player.Revision);
            Check(reply.Code == "starter_inventory_reserve" && player.CityTour is null, "female adoption requires exact source free-cell and weight reserve");
        }
    }
}
