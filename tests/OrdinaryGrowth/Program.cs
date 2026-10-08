using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessScripts;

if (args.Length != 2) throw new ArgumentException("usage: OrdinaryGrowth.Tests candidate-root fresh-report-json");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
string temporary = Path.Combine(Path.GetTempPath(), "ordinary-growth-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temporary);
int assertions = 0; List<string> checks = [];
void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("ordinary_growth_assertion:" + label); }
void Reject(Action run, string label) { assertions++; try { run(); } catch (Exception e) when (e is InvalidDataException or JsonException) { return; } throw new InvalidOperationException("ordinary_growth_unexpected_accept:" + label); }
T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
string Dir(string label) => Path.Combine(temporary, label);
try
{
    var catalog = OrdinaryExperienceCatalog.Load(Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"));
    Check(Enumerable.Range(2, 11).All(level => catalog.Threshold(level) == OrdinaryGrowthPolicy.Costs[level] && catalog.Potential(level) == OrdinaryGrowthPolicy.Potential(level)), "all11 target rows are exact source values");
    for (int target = 2; target <= 12; target++)
    {
        using var f = new GrowthFixture(root, Dir("boundary" + target), fixtureExperience: 100_000);
        for (int level = 2; level < target; level++) { Check(f.Upgrade().Accepted, "prior fixture level" + level); Check(f.Fire().Accepted, "prior source timer" + level); }
        f.Player.Experience = catalog.Threshold(target) - 1; f.Store.Save(); byte[] before = f.Bytes();
        Check(f.Upgrade().Code == "ordinary_growth_experience_insufficient" && before.SequenceEqual(f.Bytes()), "cost-minus-one target" + target);
        f.Player.Experience++; f.Player.Hp = 37; f.Store.Save(); var intent = f.Intent();
        Check(f.Service.Upgrade(f.Caller, intent).Accepted && f.Player.Experience == 0 && f.Actor.Level == target && f.Player.Hp == 37 && f.Player.MaxHp == 100 && f.Actor.Economy!.Cash == 850, "exact cost onelevel frozenHP noautoheal target" + target);
        Check(f.Service.LastTrace.SequenceEqual(new[] { "GetLevel", "CreateTrigger", "ContinueTimer" }), "actual source order target" + target);
        Check(f.Upgrade().Code == "ordinary_growth_timer_pending", "new request blocked before timer" + target);
        Check(f.Service.Upgrade(f.Caller, intent).WasReplay, "accepted receipt replays while timer pending" + target);
        Check(f.Service.Tick(f.Caller).Code == "ordinary_growth_timer_not_due", "timer before due" + target);
        Check(f.Fire().Accepted, "timer exactly due" + target);
        Check(f.Service.LastTrace.SequenceEqual(new[] { "PIdx2NpcIdx", "GetNpcBehaveStatus", "GetPlayerEquipIndex", "GetTime", "GetTask", "GetSubData" }), "actual nil timer source path has no reading mutation" + target);
        Check(f.Service.Tick(f.Caller).Code == "ordinary_growth_timer_not_due", "no second timer fire" + target);
        if (target == 12) Check(f.Upgrade().Code == "ordinary_growth_level_cap" && f.Actor.Potential == 36, "target13 cap and accumulated36potential");
    }
    checks.Add("all target2–12 cost boundaries, exact source callback order, Lua nil empty-book path, finite at-most-once timers, no HP/cash mutation");
    foreach (string gender in new[] { "male", "female" })
    {
        string directory = Dir("fixture1110-" + gender); var clock = new GrowthClock(); Jianxia2.Shared.OrdinaryGrowthRequest? last = null;
        using (var f = new GrowthFixture(root, directory, 1110, gender, clock))
        {
            var stateRef = f.Store.State; var playerRef = f.Player; var actorRef = f.Actor; var economyRef = f.Actor.Economy; var inventoryRef = f.Player.Inventory;
            byte[] tasks = JsonSerializer.SerializeToUtf8Bytes(f.Player.Tasks);
            for (int i = 0; i < 7; i++) { last = f.Intent(); Check(f.Service.Upgrade(f.Caller, last).Accepted && f.Fire().Accepted, "fixture1110 manual step" + i); }
            Check(f.Actor.Level == 8 && f.Player.Experience == 146 && f.Actor.Potential == 21 && f.Actor.Economy!.Cash == 850 && f.Upgrade().Code == "ordinary_growth_experience_insufficient", "labelled1110 arithmetic fixture outcome:" + gender);
            Check(ReferenceEquals(stateRef, f.Store.State) && ReferenceEquals(playerRef, f.Player) && ReferenceEquals(actorRef, f.Actor) && ReferenceEquals(economyRef, f.Actor.Economy) && ReferenceEquals(inventoryRef, f.Player.Inventory), "live object identity retained:" + gender);
            Check(tasks.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(f.Player.Tasks)) && f.Bytes().SequenceEqual(File.ReadAllBytes(f.FilePath)), "quests inventory untouched and durable snapshot identical:" + gender);
        }
        using (var f = new GrowthFixture(root, directory, clock: clock))
        { Check(f.Actor.Level == 8 && f.Player.Experience == 146 && f.Actor.Potential == 21 && f.Service.Upgrade(f.Caller, last!).WasReplay, "coldload durable operation receipt:" + gender); }
    }
    checks.Add("explicit1110EXP domain fixtures male/female reach8/146/21, cash850, identities and cold replay; not claimed as earned quest journey");
    using (var f = new GrowthFixture(root, Dir("authority"), 100))
    {
        var intent = f.Intent(); byte[] before = f.Bytes();
        Check(f.Service.Upgrade(f.Caller with { Account = "otheruser" }, intent).Code == "ordinary_growth_owner_required", "wrong account");
        Check(f.Service.Upgrade(f.Caller with { OwnerToken = 101 }, intent).Code == "ordinary_growth_owner_replaced", "stale session owner");
        Check(f.Service.Upgrade(f.Caller with { Generation = 2 }, intent).Code == "ordinary_growth_owner_required", "wrong generation caller");
        Check(f.Service.Upgrade(f.Caller, intent with { Generation = 2 }).Code == "ordinary_growth_generation_stale", "wrong wire generation");
        Check(f.Service.Upgrade(f.Caller, intent with { ExpectedActorRevision = 2 }).Code == "ordinary_growth_revision_stale", "stale actor revision");
        Check(f.Service.Upgrade(f.Caller, intent with { ExpectedPlayerRevision = 2 }).Code == "ordinary_growth_revision_stale", "stale EXP player revision");
        Check(f.Service.Upgrade(f.Caller, intent with { RequestId = "../bad" }).Code == "ordinary_growth_request_invalid", "malformed request");
        f.Denied = "ordinary_growth_movement_active"; Check(f.Upgrade().Code == f.Denied, "shared movement gate"); f.Denied = null;
        f.Saved = false; Check(f.Upgrade().Code == "ordinary_growth_save_pending", "dirty source gate"); f.Saved = true;
        f.Player.Hp = 0; Check(f.Upgrade().Code == "ordinary_growth_actor_unavailable", "cannot level revive"); f.Player.Hp = 100;
        Check(before.SequenceEqual(f.Bytes()), "rejected requests preserve entire state");
        Check(f.Service.Upgrade(f.Caller, intent).Accepted, "original request accepts once");
        Check(f.Service.Upgrade(f.Caller, intent with { ExpectedPlayerRevision = 2 }).Code == "ordinary_growth_request_id_conflict", "durable ID payload conflict");
    }
    foreach (string fault in new[] { "before-write", "replace", "callback-before-continue" })
    {
        using var f = new GrowthFixture(root, Dir(fault), 100); byte[] before = f.Bytes(), disk = File.ReadAllBytes(f.FilePath);
        if (fault == "before-write") f.BeforeCommit = _ => throw new IOException("controlled before-write fault");
        if (fault == "replace") f.Store.BeforeReplace = () => throw new IOException("controlled replace fault");
        if (fault == "callback-before-continue") f.Service.BeforeHostCall = name => { if (name == "ContinueTimer") throw new InvalidDataException("controlled callback fault"); };
        var reply = f.Upgrade(); Check(!reply.Accepted && reply.Code is "ordinary_growth_save_failed" or "ordinary_growth_admission_failed", fault + " rejects");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.FilePath)) && f.Player.OrdinaryGrowth is null, fault + " no partial arithmetic adoption timer");
        f.BeforeCommit = null; f.Store.BeforeReplace = null; f.Service.BeforeHostCall = null;
        Check(f.Upgrade().Accepted, fault + " clean retry");
    }
    using (var f = new GrowthFixture(root, Dir("revision-interleave"), 100))
    {
        int checksAtHandoff = 0;
        f.OnAuthorize = () => { if (++checksAtHandoff == 2) { f.Player.Experience += 10; f.Player.Revision++; f.Actor.Revision++; f.Store.Save(); } };
        Check(f.Upgrade().Code == "ordinary_growth_revision_stale" && f.Actor.Level == 1 && f.Player.Experience == 110 && f.Player.OrdinaryGrowth is null,
            "reward changes revision before durable handoff; staged spend cannot overwrite newer EXP");
    }
    using (var f = new GrowthFixture(root, Dir("book-adapter"), 100))
    {
        f.Player.Inventory.NextInstanceId = 2;
        f.Player.Inventory.Items[1] = new() { InstanceId = 1, Generation = 1, Genre = 2, Detail = 1, Particular = 1, Name = "NEW unsupported book fixture",
            Quantity = 1, Weight = 0, RequiredLevel = 1, EquipmentSlot = 11, SourceCatalogSha256 = new string('a', 64) };
        f.Player.Inventory.Equipment[11] = 1; f.Store.Save();
        Check(f.Upgrade().Code == "ordinary_growth_book_unsupported", "actual owned nonempty book slot cannot claim nil");
        f.Player.Inventory.Equipment.Remove(11); f.Player.Inventory.BagSlots[0] = 1; f.Store.Save();
        Check(f.Upgrade().Accepted, "book in bag does not fake equipped slot");
        f.Player.Inventory.BagSlots[0] = 0; f.Player.Inventory.Equipment[11] = 1; f.Player.Revision++; f.Actor.Revision++; f.Store.Save();
        Check(f.Fire().Code == "ordinary_growth_book_unsupported" && f.Player.OrdinaryGrowth!.Receipts[0].Timer.Completed == false,
            "book equipped before due visibly suspends unsupported callback");
    }
    using (var f = new GrowthFixture(root, Dir("timer-save-retry"), 100))
    {
        Check(f.Upgrade().Accepted, "timer fault precondition"); byte[] before = f.Bytes();
        f.Store.BeforeReplace = () => throw new IOException("controlled timer replacement fault");
        Check(f.Fire().Code == "ordinary_growth_save_failed" && !f.Service.IsSaved && before.SequenceEqual(f.Bytes()), "failed timer save leaves pending obligation unconsumed and global mutation latch");
        Check(f.Upgrade().Code == "ordinary_growth_save_pending", "failed timer save blocks next mutation");
        f.Store.BeforeReplace = null;
        Check(f.Service.Tick(f.Caller).Accepted && f.Service.IsSaved && f.Service.Tick(f.Caller).Code == "ordinary_growth_timer_not_due", "timer retries once after durable recovery");
    }
    using (var f = new GrowthFixture(root, Dir("offline-retry-release"), 100))
    {
        Check(f.Upgrade().Accepted, "offline release purchase");
        f.Store.BeforeReplace = () => throw new IOException("controlled offline retry failure");
        Check(f.Fire().Code == "ordinary_growth_save_failed" && !f.Service.IsSaved, "offline release failed private proposal");
        byte[] before = f.Bytes(), disk = File.ReadAllBytes(f.FilePath);
        Check(f.Service.ReleaseUnownedRetries(new HashSet<uint> { 1 }).Count == 0 && !f.Service.IsSaved, "live or replacement owner retains retry save barrier");
        Check(f.Service.ReleaseUnownedRetries(new HashSet<uint>()).SequenceEqual(new uint[] { 1 }) && f.Service.IsSaved &&
            before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.FilePath)) && !f.Player.OrdinaryGrowth!.Receipts[0].Timer.Completed,
            "offline release drops only volatile retry marker, no callback or receipt change");
        f.Store.BeforeReplace = null; f.Store.Save();
        Check(f.Service.Tick(f.Caller).Accepted && f.Player.OrdinaryGrowth!.Receipts.Count == 1 && f.Actor.Level == 2 && f.Actor.Potential == 3,
            "reauthenticated pending source timer commits once after release");
    }
    foreach (bool actorLimit in new[] { false, true })
    {
        using var f = new GrowthFixture(root, Dir("terminal-revision-" + actorLimit), 100);
        if (actorLimit) f.Actor.Revision = long.MaxValue - 2; else f.Player.Revision = AdventureInitialPolicy.MaximumRevision - 2;
        f.Store.Save();
        Check(f.Upgrade().Accepted && OrdinaryGrowthService.TimerRevisionReserved(f.Store.State, 1), "purchase retains final terminal revision:" + actorLimit);
        Check(f.Fire().Accepted && f.Player.OrdinaryGrowth!.Receipts[0].Timer.Completed && !OrdinaryGrowthService.TimerRevisionReserved(f.Store.State, 1), "timer completes at last supported revision:" + actorLimit);
        Check(f.Upgrade().Code == "ordinary_growth_revision_exhausted", "no further operation after terminal revision:" + actorLimit);
    }
    using (var f = new GrowthFixture(root, Dir("capacity-reservation"), 100))
    {
        // Real valid 2MiB actor-section saturation, not a mocked capacity answer.
        // Other actors are explicitly isolated budget fixtures; no gameplay grant.
        var world = f.Store.State; LearningActor lastActor = null!;
        for (uint id = 2; id < 1000; id++)
        {
            string account = "budget" + id;
            var credentials = Copy(world.Accounts["growthtest"]); credentials.Username = account; world.Accounts.Add(account, credentials);
            world.Characters.Add(id, new(id, account, "容量测试" + id, "new-test-fixture", "NEW actor-budget saturation fixture", []));
            lastActor = new() { Id = id, Generation = 1, Level = 1, Map = 100, X = 1450, Y = 2805,
                Skills = new() { [3] = new(3, 1, 1, 1) }, Economy = new() { Cash = 0, ForgetTask1941 = 0,
                    Skill3Recipes = Enumerable.Range(0, 256).Select(i => long.MaxValue - i).ToList() } };
            world.Gameplay.Actors.Add(id, lastActor); world.NextCharacterId = id + 1;
            if (NpcLearningService.ActorDataBytes(world.Gameplay) > NpcLearningService.MaximumActorDataBytes) break;
        }
        while (NpcLearningService.ActorDataBytes(world.Gameplay) > NpcLearningService.MaximumActorDataBytes)
            lastActor.Economy!.Skill3Recipes!.RemoveAt(lastActor.Economy.Skill3Recipes.Count - 1);
        Check(NpcLearningService.MaximumActorDataBytes - NpcLearningService.ActorDataBytes(world.Gameplay) < 128, "valid actor capacity leaves less than terminal reservation");
        f.Store.Save(); byte[] before = f.Bytes();
        Check(f.Upgrade().Code == "ordinary_growth_snapshot_capacity" && before.SequenceEqual(f.Bytes()) && f.Player.OrdinaryGrowth is null,
            "complete private proposal rejected if terminal timer reservation cannot fit");
        lastActor.Economy!.Skill3Recipes!.Clear(); f.Store.Save();
        Check(f.Upgrade().Accepted && OrdinaryGrowthService.ReserveBytes(world) == 2048, "freed capacity admits purchase with protected timer bytes");
        Check(OnlineSnapshotCapacity.ProtectedBytes(world) - OnlineSnapshotCapacity.Bytes(world) >= 2048, "other snapshot producers retain the timer obligation reserve");
        Check(f.Fire().Accepted && OrdinaryGrowthService.ReserveBytes(world) == 0, "terminal timer can use and retire its reserved capacity");
    }
    string offline = Dir("offline"); var offlineClock = new GrowthClock();
    using (var f = new GrowthFixture(root, offline, 100, clock: offlineClock)) Check(f.Upgrade().Accepted, "offline purchase");
    offlineClock.Advance(60_000);
    using (var f = new GrowthFixture(root, offline, clock: offlineClock))
    {
        byte[] before = f.Bytes(); Check(f.Player.OrdinaryGrowth!.Receipts[0].Timer.Completed == false && before.SequenceEqual(File.ReadAllBytes(f.FilePath)), "cold construction does not execute offline timer");
        Check(f.Service.Tick(f.Caller with { OwnerToken = 999 }).Code == "ordinary_growth_owner_replaced", "offline timer requires authenticated owner");
        Check(f.Service.Tick(f.Caller).Accepted && f.Service.Tick(f.Caller).Code == "ordinary_growth_timer_not_due", "overdue authentic session executes once without catchup");
    }
    string uncertain = Dir("uncertain"); var uncertainClock = new GrowthClock(); Jianxia2.Shared.OrdinaryGrowthRequest? uncertainRequest = null;
    using (var f = new GrowthFixture(root, uncertain, 100, clock: uncertainClock))
    {
        f.SkipPublish = true; uncertainRequest = f.Intent();
        Check(f.Service.Upgrade(f.Caller, uncertainRequest).Code == "ordinary_growth_commit_contract_failed" && f.Service.Faulted && f.Actor.Level == 1, "durable-but-unpublished contract fails closed");
        byte[] durable = File.ReadAllBytes(f.FilePath); bool blocked = false;
        Check(f.Service.ReleaseUnownedRetries(new HashSet<uint>()).Count == 0 && f.Service.Faulted && !f.Service.IsSaved,
            "offline release cannot clear ambiguous durable-publication fault");
        try { f.Store.Save(); } catch (InvalidOperationException e) { blocked = e.Message == "ordinary_growth_unpublished_snapshot_write_forbidden"; }
        Check(blocked && durable.SequenceEqual(File.ReadAllBytes(f.FilePath)), "shared checkpoint cannot overwrite durable receipt with unpublished live state");
    }
    using (var f = new GrowthFixture(root, uncertain, clock: uncertainClock))
    { Check(f.Actor.Level == 2 && f.Service.Upgrade(f.Caller, uncertainRequest!).WasReplay, "restart resolves durable commit and replays without repurchase"); }
    checks.Add("owner/generation/revision/ID gates, save/source-stage faults, failed timer-save retry, offline cold due-on-login, ambiguous publish recovery");
    using (var f = new GrowthFixture(root, Dir("schema"), 100))
    {
        byte[] legacy = f.Bytes(); Check(f.Player.OrdinaryGrowth is null && f.Service.View(f.Caller)!.CanUpgrade && legacy.SequenceEqual(f.Bytes()), "view never adopts known level1 profile");
        f.Actor.Level = 2; Check(f.Upgrade().Code == "ordinary_growth_history_unknown", "unknown advanced history is not inferred"); f.Actor.Level = 1;
        f.Actor.Potential = null; Check(f.Upgrade().Code == "ordinary_growth_profile_unsupported", "unknown potential is never backfilled"); f.Actor.Potential = 0;
        Check(f.Upgrade().Accepted && f.Fire().Accepted, "schema valid base");
        var original = Copy(f.Store.State);
        foreach (Action<OnlineState> corrupt in new Action<OnlineState>[] {
            s => s.AdventurePlayers[1].OrdinaryGrowth!.PolicyId = "other",
            s => s.Gameplay.Actors[1].Potential = 4,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[0].Cost = 9,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[0].Timer.Handle = 7,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[0].Timer.Task2499 = 1,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[0].Timer.Completed = false,
            s => s.AdventurePlayers[1].Tasks[2499] = 0 })
        { var bad = Copy(original); corrupt(bad); Reject(() => BusinessStore.Validate(bad), "cold schema corruption"); }
        var json = JsonNode.Parse(JsonSerializer.Serialize(original, BusinessStore.Json))!;
        json["AdventurePlayers"]!["1"]!["OrdinaryGrowth"]!["Receipts"]![0]!["Timer"]!.AsObject().Remove("Task2499");
        Reject(() => JsonSerializer.Deserialize<OnlineState>(json.ToJsonString(), BusinessStore.Json), "missing required timer context is not defaulted");
    }
    using (var vm = new PlayerGrowthLuaVm(call => [WantedValue.Num(call.Arguments[0].RequireInteger() == 1 ? 123 : throw new InvalidDataException("previous-level-wrong"))]))
    { Check(vm.Load("function OnLevelUp(previousLevel) GetNpcBehaveStatus(previousLevel) end"u8.ToArray()).Success && vm.InvokeOrdinaryLevelUp(1, 2).Success, "protected ordinary ABI passes previousLevel1 for target2"); }
    foreach (string relative in new[] { "server-business/Online/WantedCombat/ExperienceSources", "server-business/ModernLua/data/player-growth" })
    {
        string source = Path.Combine(root, relative), copy = Dir("corrupt-" + Path.GetFileName(relative));
        foreach (string path in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        { string destination = Path.Combine(copy, Path.GetRelativePath(source, path)); Directory.CreateDirectory(Path.GetDirectoryName(destination)!); File.Copy(path, destination); }
        string file = Path.Combine(copy, relative.EndsWith("ExperienceSources", StringComparison.Ordinal) ? "settings/uplevel.txt" : "script/global/player_level_up.lua");
        File.AppendAllText(file, " ");
        if (relative.EndsWith("ExperienceSources", StringComparison.Ordinal)) Reject(() => OrdinaryExperienceCatalog.Load(copy), "corrupt uplevel bytes");
        else Reject(() => VerifiedPlayerGrowthEntry.Read(copy), "corrupt source Lua bytes");
    }
    checks.Add("cold required-schema tampering, nonadoption of unknown history, priorLevel argument, exact source hash corruption rejection");
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);
    File.WriteAllText(report, JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Checks = checks,
        Policy = OrdinaryGrowthPolicy.Id, SourceCommit = OrdinaryExperienceCatalog.SourceCommit, OriginalGsExecuted = false,
        RealEarned278Journey = "NOT_RUN in domain suite; separate TCP integration required", FullOriginalSkillCount = 0 }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Report = report }));
}
finally { Directory.Delete(temporary, true); }
