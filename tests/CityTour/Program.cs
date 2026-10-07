using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.StarterStory;

if (args.Length != 2) throw new ArgumentException("usage: CityTour.Tests repository-root report-json");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
string temporary = Path.Combine(Path.GetTempPath(), "citytour-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary); int assertions = 0; List<string> checks = [];
void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException("city_assertion:" + name); }
void Reject(Action action, string name)
{
    assertions++; try { action(); } catch (Exception ex) when (ex is InvalidDataException or JsonException) { return; }
    throw new InvalidOperationException("city_accepted:" + name);
}
T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
string Dir(string name) => Path.Combine(temporary, name);
string cityRoot = Path.Combine(root, "server-business/Online", CityTourCatalog.ResourceRelativePath);
string starterRoot = Path.Combine(root, "server-business/Online", StarterStoryCatalog.ResourceRelativePath);
void Step(CityTourFixture f, int id, string giver, string recipient)
{
    f.At(giver); Check(f.Accept(id, giver).Accepted, "accept" + id);
    f.At(recipient); Check(f.Finish(id, recipient).Accepted, "finish" + id);
}
try
{
    var catalog = CityTourCatalog.Load(cityRoot);
    Check(catalog.Definitions.Keys.Order().SequenceEqual(CityTourPolicy.CityTaskIds), "exact seven male tasks only");
    Check(catalog.Definitions[266].PreviousTask == 264 && catalog.Definitions[268].PreviousTask == 266, "branch convergence does not use consecutive IDs");
    Check(catalog.Definitions[271].Story.FinishDialogue.Count == 8 && catalog.Definitions[272].Story.FinishDialogue.Count == 8, "full original guard and teacher dialogues retained");
    Check(catalog.Definitions[264].Story.FinishDialogue.Count == 0 && catalog.Definitions[268].Story.FinishDialogue.Count == 0, "original empty finish dialogue preserved");
    foreach (int id in new[] { 264, 266, 268 })
        Check(catalog.Definitions[id].Rewards.Select(r => r.Kind).SequenceEqual(new[] { "Item", "Exp" }), "item-before-EXP order" + id);
    Check(CityTourCatalog.Bag.SourceArguments == "2,96,1,1" && CityTourCatalog.Jade.Particular == 45 &&
        CityTourCatalog.Medicine.Quantity == 20 && CityTourCatalog.Medicine.MaximumStack == 999, "exact original unopened identities and20 medicine stack");
    Check(StarterStoryPolicy.CompletionMask(264) == 1L << 15 && StarterStoryPolicy.CompletionMask(272) == 1L << 23, "source3016 bit ordinals16 and24");
    checks.Add("complete byte-pinned task/dialogue/reward catalog, original branch and reward order");

    using (var legacy = new CityTourFixture(root, Dir("legacy"), city: false))
    {
        legacy.Through263();
        Check(legacy.Service.View(legacy.Caller)!.Tasks.Count == 3 && legacy.Player.CityTour is null && legacy.Player.Inventory.Version == 1, "legacy mode keeps exactly3tasks and inventory1");
        Check(legacy.Accept(264, "weapons").Code == "starter_task_unsupported" && legacy.Player.Experience == 30 && legacy.Actor.Economy!.Cash == 50, "city not silently enabled in first-slice mode");
    }

    string chain = Dir("chain");
    using (var f = new CityTourFixture(root, chain))
    {
        f.Through263();
        Check(f.Player.CityTour is null && f.Player.Inventory.Version == 1, "catalog loading and first3tasks do not auto-migrate");
        var playerRef = f.Player; var actorRef = f.Actor; var economyRef = f.Actor.Economy;
        long oldRevision = f.Player.Revision, oldNextId = f.Player.Inventory.NextInstanceId;
        var weapon = Copy(f.Player.Inventory.Items[1]); byte[] oldTasks = JsonSerializer.SerializeToUtf8Bytes(f.Player.Tasks);
        byte[] before = f.Bytes(); int writes = f.Writes;
        f.BeforeWrite = _ => throw new IOException("NEW injected migration save failure");
        var failed = f.Accept(264, "weapons");
        Check(failed.Code == "starter_save_failed" && !failed.Saved && f.Writes == writes && before.SequenceEqual(f.Bytes()) &&
            f.Player.CityTour is null && f.Player.Inventory.Version == 1, "failed264 acceptance rolls back adoption and all source effects");
        f.BeforeWrite = null;
        var accepted = f.Accept(264, "weapons");
        Check(accepted.Accepted && f.Player.CityTour is { Version: 1, AcceptedTask: 264, PreviousInventoryVersion: 1 } adoption &&
            adoption.PreviousPlayerRevision == oldRevision && adoption.CharacterId == 1 && adoption.CharacterGeneration == 1 &&
            adoption.Kind == CityTourPolicy.AdoptionKind && adoption.SourceCatalogSha256 == CityTourCatalog.SourceSha256, "explicit owned source-pinned migration record");
        Check(f.Player.Inventory.Version == 2 && f.Player.Inventory.NextInstanceId == oldNextId &&
            JsonSerializer.Serialize(f.Player.Inventory.Items[1]) == JsonSerializer.Serialize(weapon) &&
            f.Player.Inventory.Equipment[2] == 1 && f.Player.Experience == 30 && f.Actor.Level == 1 && f.Actor.Potential == 0 && f.Actor.Economy!.Cash == 50,
            "migration preserves real weapon EXP cash level potential equipment and ID allocator");
        Check(f.Player.Tasks[2968] == 264 && f.Player.Tasks[3359] == 4 && f.Player.Tasks[3016] == 28672 &&
            f.Player.Tasks.Count == AdventureInitialPolicy.TaskIds.Count && !oldTasks.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(f.Player.Tasks)), "only source acceptance tasks change; no invented task domain");
        Check(accepted.Effects.First().Kind == "city-adoption" && accepted.Effects.Count(e => e.Kind == "city-adoption") == 1, "single migration effect precedes source acceptance");
        var premature = Copy(f.Store.State); var prematurePlayer = premature.AdventurePlayers[1];
        long prematureId = prematurePlayer.Inventory.NextInstanceId++;
        prematurePlayer.Inventory.Items.Add(prematureId, new() { InstanceId = prematureId, Generation = 1,
            Genre = 1, Detail = 0, Particular = 2, Name = "金创散", Quantity = 20, Weight = 0, RequiredLevel = 1,
            EquipmentSlot = 0, SourceCatalogSha256 = CityTourCatalog.SourceSha256 });
        prematurePlayer.Inventory.BagSlots[prematurePlayer.Inventory.BagSlots.IndexOf(0)] = prematureId;
        Reject(() => BusinessStore.Validate(premature), "medicine cannot appear before its completed268 issuance");
        Check(f.Accept(264, "weapons").Code == "starter_task_already_accepted" && f.Player.CityTour!.PreviousPlayerRevision == oldRevision, "repeat acceptance cannot repeat migration");
        Check(f.Accept(265, "weapons").Code == "starter_task_unsupported" && f.Accept(267, "weapons").Code == "starter_task_unsupported", "female-only task branches unavailable to supported male profile");
        Check(f.Finish(264, "weapons").Code == "starter_wrong_npc", "264 must turn in at clothing shop");
        Check(f.Finish(264, "mens-clothing").Code == "starter_npc_contact_required", "NPC key does not bypass actual contact");
        f.At("mens-clothing");
        Check(f.Accept(266, "mens-clothing").Code == "starter_prerequisite", "266 blocked until264 completed");
        var finished = f.Finish(264, "mens-clothing");
        Check(finished.Accepted && finished.Effects.TakeLast(2).Select(e => e.Kind).SequenceEqual(new[] { "item-grant", "experience" }), "264 bag grant precedes20EXP");
        var bag = f.Player.Inventory.Items.Values.Single(i => i.Genre == 2 && i.Detail == 96 && i.Particular == 1);
        Check(bag.Name == "新手上衣包" && bag.Quantity == 1 && bag.EquipmentSlot == 0 && f.Player.Experience == 50,
            "source bag preserved unopened; not substituted by shirt/lower garment");
        Check(f.Service.Equip(f.Caller, bag.InstanceId, bag.Generation, 2, f.Player.Revision).Code == "starter_item_not_equippable", "bag cannot pass old weapon equipment endpoint");
        Step(f, 266, "mens-clothing", "accessories");
        Check(f.Player.Experience == 70 && f.Player.Inventory.Items.Values.Single(i => i.Detail == 102).Particular == 45 &&
            f.Player.Inventory.Equipment.Count == 1, "266 gives exact jade45 without requiring/opening/equipping previous rewards");
        Check(f.Service.View(f.Caller)!.MainTaskNew6B == 0, "268 telemetry absent before acceptance");
        var award268 = f.Accept(268, "accessories");
        Check(award268.Accepted && award268.Effects.Last().SourceId == 965 && award268.State!.MainTaskNew6B == 1, "source MainTask_New6B derives from accepted268");
        Check(ReferenceEquals(playerRef, f.Player) && ReferenceEquals(actorRef, f.Actor) && ReferenceEquals(economyRef, f.Actor.Economy), "production write/publish retains canonical object authorities");
        Check(File.ReadAllBytes(f.FilePath).SequenceEqual(f.Bytes()), "mid-chain durable bytes equal live state");
    }
    using (var f = new CityTourFixture(root, chain))
    {
        Check(f.Player.Inventory.Version == 2 && f.Player.Tasks[2968] == 268 && f.Service.View(f.Caller)!.MainTaskNew6B == 1, "cold reload retains explicit adoption and accepted268");
        var legacyCatalog = StarterStoryCatalog.Load(starterRoot);
        Reject(() => _ = new StarterStoryService(f.Store.State, legacyCatalog, f.Navigation, _ => null, (_, _) => { }, () => true), "adopted save requires city runtime on restart");
        f.At("medicine"); byte[] before = f.Bytes();
        f.BeforeWrite = _ => throw new IOException("NEW injected medicine reward save failure");
        Check(f.Finish(268, "medicine").Code == "starter_save_failed" && before.SequenceEqual(f.Bytes()) && f.Player.Experience == 70 &&
            !f.Player.Inventory.Items.Values.Any(i => i.Genre == 1 && i.Detail == 0 && i.Particular == 2), "save failure grants neither medicine EXP nor completion");
        f.BeforeWrite = null; var finished = f.Finish(268, "medicine");
        var medicine = f.Player.Inventory.Items.Values.Single(i => i.Genre == 1 && i.Detail == 0 && i.Particular == 2);
        Check(finished.Accepted && medicine.Quantity == 20 && f.Player.Inventory.Items.Count == 4 && f.Player.Inventory.BagSlots.Count(i => i != 0) == 3 &&
            f.Player.Inventory.CurrentWeight == 37 && f.Player.Experience == 110, "one actual20 medicine stack, bag and jade plus equipped source weapon");
        Check(finished.Effects.TakeLast(2).Select(e => e.Kind).SequenceEqual(new[] { "item-grant", "experience" }), "268 medicine precedes40EXP");
        var replayable = Copy(f.Store.State);
        replayable.AdventurePlayers[1].Tasks[3016] &= ~StarterStoryPolicy.CompletionMask(268);
        replayable.AdventurePlayers[1].Tasks[2968] = 268;
        Reject(() => BusinessStore.Validate(replayable), "268 issued reward with rewound completion cannot reenter finish");
        var duplicateInstance = Copy(f.Store.State); var duplicatedPlayer = duplicateInstance.AdventurePlayers[1];
        var duplicate = Copy(medicine); duplicate.InstanceId = duplicatedPlayer.Inventory.NextInstanceId++;
        duplicatedPlayer.Inventory.Items.Add(duplicate.InstanceId, duplicate);
        duplicatedPlayer.Inventory.BagSlots[duplicatedPlayer.Inventory.BagSlots.IndexOf(0)] = duplicate.InstanceId;
        Reject(() => BusinessStore.Validate(duplicateInstance), "second pinned medicine instance lacks issuance receipt");
        int writes = f.Writes; before = f.Bytes();
        Check(f.Finish(268, "medicine").Code == "starter_task_completed" && f.Writes == writes && before.SequenceEqual(f.Bytes()), "repeat268 cannot duplicate stack or EXP");
        Step(f, 269, "medicine", "general-store");
        var view270 = f.Service.View(f.Caller, "general-store")!.Tasks.Single(t => t.TaskId == 270);
        Check(view270.AcceptDialogue.Single().Contains("大侠回去找野叟", StringComparison.Ordinal) && !view270.AcceptDialogue.Single().Contains("<sex>", StringComparison.Ordinal), "source sex token uses verified大侠");
        Step(f, 270, "general-store", "yesou"); Step(f, 271, "yesou", "city-guard"); Step(f, 272, "city-guard", "martial-teacher");
        var view = f.Service.View(f.Caller, "martial-teacher")!;
        Check(view.Tasks.Count == 10 && view.Tasks.All(t => t.Completed && !t.Accepted) && f.Player.Tasks[3359] == 10 &&
            f.Player.Experience == 310 && f.Actor.Economy!.Cash == 200 && f.Actor.Level == 1 && f.Actor.Potential == 0, "entire source-rule male module chain closes with310EXP200copper and unchanged level/potential");
        Check(view.MainTaskNew6B == 1 && view.MainTaskNew1B == 1 && view.InventoryVersion == 2 && view.SourceCatalogSha256 == CityTourCatalog.SourceSha256,
            "city view reports correct source identity/adoption and derived source statistics");
        Check(view.Tasks.Single(t => t.TaskId == 272).FinishDialogue.Any(d => d.Contains("剧情测试", StringComparison.Ordinal)) &&
            view.Tasks.All(t => t.AcceptDialogue.Concat(t.FinishDialogue).All(d => !d.Contains("PlayerName", StringComparison.Ordinal))), "original player placeholder resolves actual owned character");
        Check(f.Player.Inventory.Items.Values.Single(i => i.Detail == 96).Quantity == 1 && medicine.Quantity == 20 && f.Player.Inventory.Equipment.Count == 1,
            "unopened bag/jade/medicine survive full tour without invented use requirements");
        Check(f.Accept(273, "martial-teacher").Code == "starter_task_unsupported" && f.Accept(274, "martial-teacher").Code == "starter_task_unsupported" &&
            f.Accept(652, "martial-teacher").Code == "starter_task_unsupported", "combat lightness and regional story not silently admitted");
        Check(f.Finish(272, "martial-teacher").Code == "starter_task_completed" && f.Player.Experience == 310, "terminal turn-in is not replayable");
        checks.Add("module first3→7city tasks (fixture positions, not transport movement), original reward order and quantities, no bag use/Body/growth bypass, real durable same-authority totals");
    }
    using (var f = new CityTourFixture(root, chain))
    {
        Check(f.Service.View(f.Caller)!.Tasks.All(t => t.Completed) && f.Player.Inventory.Items.Values.Single(i => i.Detail == 96).Quantity == 1 &&
            f.Player.Inventory.Items.Values.Single(i => i.Genre == 1).Quantity == 20 && f.Player.Experience == 310, "terminal cold restart reconstructs all owned rewards");
        var original = Copy(f.Store.State);
        var mutations = new (string, Action<OnlineState>)[] {
            ("adoption missing", s => s.AdventurePlayers[1].CityTour = null),
            ("old inventory with adoption", s => s.AdventurePlayers[1].Inventory.Version = 1),
            ("wrong migration owner", s => s.AdventurePlayers[1].CityTour!.CharacterId = 2),
            ("wrong migration generation", s => s.AdventurePlayers[1].CityTour!.CharacterGeneration = 2),
            ("foreign source", s => s.AdventurePlayers[1].CityTour!.SourceCatalogSha256 = new string('a',64)),
            ("future migration revision", s => s.AdventurePlayers[1].CityTour!.PreviousPlayerRevision = s.AdventurePlayers[1].Revision),
            ("wrong migration origin", s => s.AdventurePlayers[1].CityTour!.OriginalCreationPolicySha256 = new string('a',64)),
            ("missing completed reward receipt", s => s.AdventurePlayers[1].CityTour!.Completions.Remove(268)),
            ("wrong reward receipt owner", s => s.AdventurePlayers[1].CityTour!.Completions[268].CharacterId = 2),
            ("wrong issuance quantity", s => s.AdventurePlayers[1].CityTour!.Completions[268].ItemQuantity = 21),
            ("wrong EXP source amount", s => s.AdventurePlayers[1].CityTour!.Completions[272].RequestedExperience = 81),
            ("future completion receipt", s => s.AdventurePlayers[1].CityTour!.Completions[272].CompletedAtPlayerRevision = s.AdventurePlayers[1].Revision + 1),
            ("implicit female branch", s => s.AdventurePlayers[1].Tasks[3016] |= 1L << 16),
            ("task273 injected", s => s.AdventurePlayers[1].Tasks[2968] = 273),
            ("gap in original branch", s => s.AdventurePlayers[1].Tasks[3016] &= ~StarterStoryPolicy.CompletionMask(266)),
            ("duplicate accepted+complete", s => s.AdventurePlayers[1].Tasks[2968] = 272),
            ("medicine exceeds source cap", s => s.AdventurePlayers[1].Inventory.Items.Values.Single(i => i.Genre == 1).Quantity = 1000),
            ("equipment cannot stack", s => s.AdventurePlayers[1].Inventory.Items[1].Quantity = 2),
            ("same-name jade101", s => s.AdventurePlayers[1].Inventory.Items.Values.Single(i => i.Detail == 102).Particular = 101),
            ("bag relabelled shirt", s => s.AdventurePlayers[1].Inventory.Items.Values.Single(i => i.Detail == 96).Name = "侠少布衣"),
            ("wrong medicine source binding", s => s.AdventurePlayers[1].Inventory.Items.Values.Single(i => i.Genre == 1).SourceCatalogSha256 = new string('a',64))
        };
        foreach (var (name, change) in mutations) { var altered = Copy(original); change(altered); Reject(() => BusinessStore.Validate(altered), name); }
        var consumed = Copy(original); var p = consumed.AdventurePlayers[1];
        var item = p.Inventory.Items.Values.Single(i => i.Genre == 1); p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(item.InstanceId)] = 0; p.Inventory.Items.Remove(item.InstanceId);
        consumed.Gameplay.Actors[1].Economy!.Cash = 0; p.Experience = 0; BusinessStore.Validate(consumed);
        Check(p.Tasks[3359] == 10, "historical completion does not require retaining legitimately spent assets");
        checks.Add("migration ownership/provenance/version/revision, branch topology and exact source inventory tamper rejection, later legitimate spending preserved");
    }
    using (var f = new CityTourFixture(root, Dir("admission")))
    {
        f.Through263();
        Check(f.Service.Accept(f.Caller with { Account = "wrong" }, "weapons", 264, f.Player.Revision).Code == "starter_owner_required", "migration cannot cross account owner");
        Check(f.Service.Accept(f.Caller with { Generation = 2 }, "weapons", 264, f.Player.Revision).Code == "starter_owner_required", "migration cannot cross generation");
        Check(f.Service.Accept(f.Caller, "weapons", 264, f.Player.Revision - 1).Code == "starter_revision_stale", "stale action cannot initiate migration");
        f.Denied = "movement_save_failed";
        Check(f.Accept(264, "weapons").Code == "movement_save_failed" && f.Player.CityTour is null, "shared unsaved movement gate blocks migration"); f.Denied = null;
        while (f.Player.Inventory.FreeCells > 2) f.Filler(); f.Persist();
        Check(f.Accept(264, "weapons").Code == "starter_inventory_reserve" && f.Player.CityTour is null, "original3freecells required before migration");
        long remove = f.Player.Inventory.BagSlots.Last(id => id != 0); f.Player.Inventory.BagSlots[f.Player.Inventory.BagSlots.IndexOf(remove)] = 0; f.Player.Inventory.Items.Remove(remove); f.Persist();
        Check(f.Accept(264, "weapons").Accepted, "exact source3cells admits migration"); f.At("mens-clothing");
        f.Player.Inventory.NextInstanceId = (long)int.MaxValue + 1; f.Persist(); byte[] before = f.Bytes();
        Check(f.Finish(264, "mens-clothing").Code == "starter_item_identity_exhausted" && before.SequenceEqual(f.Bytes()), "exhausted instance allocator rejects whole reward");
        checks.Add("actual account/generation/revision/contact, save gate and inventory/allocator admission failures");
    }
    string copied = Dir("changed-city-sources");
    foreach (string path in Directory.EnumerateFiles(cityRoot, "*", SearchOption.AllDirectories))
    { string target = Path.Combine(copied, Path.GetRelativePath(cityRoot, path)); Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(path, target); }
    string changed = Path.Combine(copied, "original/settings/item/other.txt"); byte[] bytes = File.ReadAllBytes(changed); bytes[bytes.Length / 2] ^= 1; File.WriteAllBytes(changed, bytes);
    Reject(() => CityTourCatalog.Load(copied), "changed source bag table rejected");
    File.Copy(Path.Combine(cityRoot, "original/settings/item/other.txt"), changed, true);
    File.AppendAllText(Path.Combine(copied, "city-source-contract.json"), " "); Reject(() => CityTourCatalog.Load(copied), "changed normalized contract rejected");
    checks.Add("complete original source and extraction hash closure");
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);
    File.WriteAllText(report, JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Checks = checks, SourceCommit = StarterStoryCatalog.SourceCommit,
        SourceCatalogSha256 = CityTourCatalog.SourceSha256, Policy = CityTourPolicy.Id, OriginalExecuted = false, Scope = "module only; host/client integration separate" }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Report = report }));
}
finally { Directory.Delete(temporary, true); }
