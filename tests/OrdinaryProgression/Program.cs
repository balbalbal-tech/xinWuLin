using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.Shared;
using Jianxia2.BusinessScripts;

if (args.Length != 2) throw new ArgumentException("usage: OrdinaryProgression.Tests candidate-root report-json");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
string temporary = Path.Combine(Path.GetTempPath(), "ordinary-progression-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary); int assertions = 0; List<string> checks = [];
bool realEarnedV1SavesChecked = false;
void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("profile_assertion:" + label); }
void Reject(Action run, string label) { assertions++; try { run(); } catch (Exception e) when (e is InvalidDataException or JsonException) { return; } throw new InvalidOperationException("profile_unexpected_accept:" + label); }
T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
byte[] Bytes<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json);
string Dir(string label) => Path.Combine(temporary, label);
OrdinaryProgressionRequest Intent(GrowthFixture f, string id = "school-profile") => new(id, 1, f.Actor.Revision, f.Player.Revision);
OrdinaryProgressionService Migration(GrowthFixture f)
{
    var service = new OrdinaryProgressionService(f.Store.State, (caller, mutation) =>
    {
        if (caller.OwnerToken != f.Owner) return "profile_owner_replaced";
        if (mutation) { f.OnAuthorize?.Invoke(); return f.Denied; } return null;
    }, () => f.Saved && f.Service.IsSaved, (next, publish) =>
    { f.BeforeCommit?.Invoke(next); f.Store.CommitStarterStory(next, () => { if (!f.SkipPublish) publish(); }); }, f.Clock);
    f.Store.HasUnpublishedDurableSnapshot = () => f.Service.Faulted || service.Faulted;
    return service;
}
List<OrdinaryGrowthRequest> Grow(GrowthFixture f, int target, bool finish = true)
{
    List<OrdinaryGrowthRequest> requests = [];
    while (f.Actor.Level < target) { var r = f.Intent(); Check(f.Service.Upgrade(f.Caller, r).Accepted, "real source manual purchase"); requests.Add(r); if (f.Actor.Level < target || finish) Check(f.Fire().Accepted, "real source completed timer"); }
    return requests;
}
try
{
    string? realSaveRoot = Environment.GetEnvironmentVariable("JIANXIA_PRIVATE_GROWTH_SAVES");
    if (!string.IsNullOrEmpty(realSaveRoot))
    {
        foreach (string gender in new[] { "male", "female" })
        {
            string source = Path.Combine(realSaveRoot, gender + "-earned-growth8.json"), directory = Dir("real-earned-" + gender);
            byte[] original = File.ReadAllBytes(source); Directory.CreateDirectory(directory); File.WriteAllBytes(Path.Combine(directory,"business-world.json"), original);
            using var store = new BusinessStore(directory); BusinessStore.Validate(store.State);
            var p = store.State.AdventurePlayers.Values.Single(); var a = store.State.Gameplay.Actors[p.CharacterId];
            Check(p.Gender == gender && a.Level == 8 && p.Experience == 146 && a.Potential == 21 && a.Economy!.Cash == 850 && p.OrdinaryGrowth!.Receipts.Count == 7 && p.OrdinaryGrowth.Receipts.All(r=>r.Timer.Completed), "actual TCP-earned278/manual8 snapshot shape:"+gender);
            Check(p.OrdinaryProgression is null && p.Sect == 0 && p.Route == 0 && original.SequenceEqual(Bytes(store.State)), "actual earned v1 full snapshot byte-identical validation:"+gender);
            store.Save(); Check(original.SequenceEqual(File.ReadAllBytes(Path.Combine(directory,"business-world.json"))), "actual earned v1 load/save preserves every task/item/stat/history byte:"+gender);
        }
        realEarnedV1SavesChecked = true;
        checks.Add("Separately generated fresh real TCP male/female261–278/manual1→8 saves cold-load/validate/save byte-identically; no source-earned level10 or283 claim.");
    }
    foreach (string gender in new[] { "male", "female" }) foreach (int target in new[] { 8, 10 })
    {
        string directory = Dir(gender + target); var clock = new GrowthClock(); byte[] original;
        using (var f = new GrowthFixture(root, directory, 100_000, gender, clock))
        {
            Grow(f, target); f.Player.Hp = 37; f.Store.Save(); original = f.Bytes();
            BusinessStore.Validate(f.Store.State); Check(f.Player.OrdinaryProgression is null && original.SequenceEqual(f.Bytes()), "v1 untouched in memory");
            foreach (Action<OnlineState> corrupt in new Action<OnlineState>[] {
                s => s.AdventurePlayers[1].Sect = 1, s => s.AdventurePlayers[1].Route = 4,
                s => s.AdventurePlayers[1].MaxHp = 120, s => s.Gameplay.Actors[1].Potential = null,
                s => s.AdventurePlayers[1].OrdinaryGrowth = null,
                s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[0].Cost++,
                s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[1].Timer.Handle = 1 })
            {
                var bad = Copy(f.Store.State); corrupt(bad);
                // Legacy acceptance of an absent growth history at higher level is
                // unchanged; growth Eligibility still refuses unknown history.
                if (bad.AdventurePlayers[1].OrdinaryGrowth is null) continue;
                Reject(() => BusinessStore.Validate(bad), "v1 inadmissible mutation");
            }
            if (gender == "female") Check(Migration(f).AdoptShaolinProfile(f.Caller, Intent(f)).Code == "ordinary_progression_shaolin_unavailable", "female truthful Shaolin unavailable");
        }
        using (var f = new GrowthFixture(root, directory, clock: clock))
            Check(original.SequenceEqual(f.Bytes()) && original.SequenceEqual(File.ReadAllBytes(f.FilePath)), "v1 cold load exact full state unchanged");
    }
    checks.Add("Male/female v1 level8 and10 domain saves cold-load byte-identically; source growth purchases/timers are genuine but starting EXP is an explicit fixture, not quest earnings.");
    string migratedDirectory = Dir("migrated"); var migratedClock = new GrowthClock(); List<OrdinaryGrowthRequest> oldRequests;
    OrdinaryProgressionRequest migrationIntent; byte[] historical;
    using (var f = new GrowthFixture(root, migratedDirectory, 100_000, clock: migratedClock))
    {
        oldRequests = Grow(f, 10); f.Player.Hp = 37; f.Store.Save(); historical = Bytes(f.Player.OrdinaryGrowth);
        var m = Migration(f); migrationIntent = Intent(f); byte[] tasks = Bytes(f.Player.Tasks), inventory = Bytes(f.Player.Inventory), provenance = Bytes(f.Store.State.AdventureCreations);
        long exp = f.Player.Experience, cash = f.Actor.Economy!.Cash!.Value; var player = f.Player; var actor = f.Actor;
        Check(m.AdoptShaolinProfile(f.Caller, migrationIntent) is { Accepted: true, Saved: true, WasReplay: false }, "atomic infrastructure migration");
        Check(ReferenceEquals(player, f.Player) && ReferenceEquals(actor, f.Actor), "held object identities preserved");
        Check(f.Player.Sect == 1 && f.Player.Route == 0 && f.Player.Experience == exp && f.Player.Hp == 37 && f.Player.MaxHp == 100 && f.Actor.Potential == 28 && f.Actor.Economy.Cash == cash,
            "no quest reward, heal, HP rebuild, spend, potential rewrite or early route");
        Check(historical.SequenceEqual(Bytes(f.Player.OrdinaryGrowth)) && tasks.SequenceEqual(Bytes(f.Player.Tasks)) && inventory.SequenceEqual(Bytes(f.Player.Inventory)) && provenance.SequenceEqual(Bytes(f.Store.State.AdventureCreations)), "history, tasks, inventory, creation exact bytes preserved");
        Check(f.Bytes().SequenceEqual(File.ReadAllBytes(f.FilePath)), "durable snapshot matches published state");
        byte[] committed = f.Bytes();
        foreach (var request in oldRequests) Check(f.Service.Upgrade(f.Caller, request).WasReplay && committed.SequenceEqual(f.Bytes()), "all historical upgrade IDs replay unchanged after adoption");
        Check(m.AdoptShaolinProfile(f.Caller, migrationIntent).WasReplay && committed.SequenceEqual(f.Bytes()), "lost migration reply replay unchanged");
        Check(m.AdoptShaolinProfile(f.Caller, migrationIntent with { ExpectedActorRevision = 1 }).Code == "ordinary_progression_request_id_conflict", "migration reused ID conflict");
        Check(m.AdoptShaolinProfile(f.Caller, Intent(f, "competing-school")).Code == "ordinary_progression_already_adopted", "competing transition rejected");
        Check(f.Service.Upgrade(f.Caller, oldRequests[0] with { ExpectedActorRevision = 3 }).Code == "ordinary_growth_request_id_conflict", "old growth reused ID conflict remains");
        f.Actor.Travel!.FightState = 1; f.Store.Save(); Check(f.Upgrade().Code == "ordinary_growth_actor_unavailable", "school growth retains fightstate gate"); f.Actor.Travel.FightState = 0; f.Store.Save();
        Grow(f, 12); Check(f.Actor.Potential == 36 && f.Player.Hp == 37 && f.Player.MaxHp == 100 && f.Player.Route == 0, "source growth after migration preserves HP and potential earned conservation");
        Check(historical.SequenceEqual(Bytes(new StoredOrdinaryGrowth { Receipts = f.Player.OrdinaryGrowth!.Receipts.Take(9).ToList() })), "historical receipt prefix remains byte-identical after further growth");
        Check(f.Service.Tick(f.Caller).Code == "ordinary_growth_timer_not_due" && f.Upgrade().Code == "ordinary_growth_level_cap", "later timers at most once and finite cap retained");
        BusinessStore.Validate(f.Store.State);
        foreach (Action<OnlineState> corrupt in new Action<OnlineState>[] {
            s => s.AdventurePlayers[1].OrdinaryProgression = null,
            s => s.AdventurePlayers[1].OrdinaryProgression!.Version = 1,
            s => s.AdventurePlayers[1].OrdinaryProgression!.PolicyId = "qa",
            s => s.AdventurePlayers[1].OrdinaryProgression!.SourceSha256 = new('0',64),
            s => s.AdventurePlayers[1].OrdinaryProgression!.CreationSha256 = new('0',64),
            s => s.AdventurePlayers[1].OrdinaryProgression!.Generation = 2,
            s => s.AdventurePlayers[1].OrdinaryProgression!.FromSect = 1,
            s => s.AdventurePlayers[1].OrdinaryProgression!.ToRoute = 4,
            s => s.AdventurePlayers[1].OrdinaryProgression!.AllocatedPotential = 1,
            s => s.AdventurePlayers[1].OrdinaryProgression!.EarnedPotentialAtAdoption = 27,
            s => s.AdventurePlayers[1].OrdinaryProgression!.HistoricalReceiptCount = 8,
            s => s.AdventurePlayers[1].OrdinaryProgression!.HistoricalReceiptsSha256 = new('0',64),
            s => s.AdventurePlayers[1].OrdinaryProgression!.ExpectedActorRevision = 1,
            s => s.AdventurePlayers[1].OrdinaryProgression!.ExpectedPlayerRevision = long.MaxValue,
            s => s.AdventurePlayers[1].OrdinaryProgression!.AcceptedUnixMs = 1,
            s => s.AdventurePlayers[1].Sect = 0, s => s.AdventurePlayers[1].Route = 4,
            s => s.AdventurePlayers[1].MaxHp = 120,
            s => s.AdventurePlayers[1].CombatResources = new(),
            s => s.AdventurePlayers[1].OrdinaryGrowth = null,
            s => s.Gameplay.Actors[1].Potential = null,
            s => s.Gameplay.Actors[1].Potential = 28,
            s => s.Gameplay.Actors[1].Level = 120,
            s => s.CombatSkills[1] = new(),
            s => s.ActiveSkills[1] = new(),
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Version = 2,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[0].Cost++,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[1].Timer.Handle = 1,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[9].ExpectedActorRevision = 1,
            s => s.AdventurePlayers[1].OrdinaryGrowth!.Receipts[10].Timer.Completed = false,
            s => s.AdventurePlayers[1].Tasks[3360] = 0,
            s => s.AdventurePlayers[1].PolicyId = "unknown" })
        { var bad = Copy(f.Store.State); corrupt(bad); Reject(() => BusinessStore.Validate(bad), "v2 domain corruption rejected"); }
        var profileNode = JsonNode.Parse(Bytes(f.Store.State))!;
        foreach (string field in profileNode["AdventurePlayers"]!["1"]!["OrdinaryProgression"]!.AsObject().Select(x => x.Key).ToArray())
        { var bad = profileNode.DeepClone(); bad["AdventurePlayers"]!["1"]!["OrdinaryProgression"]!.AsObject().Remove(field); Reject(() => JsonSerializer.Deserialize<OnlineState>(bad.ToJsonString(), BusinessStore.Json), "every profile field required:" + field); }
    }
    using (var f = new GrowthFixture(root, migratedDirectory, clock: migratedClock))
    {
        var m = Migration(f); byte[] original = f.Bytes();
        Check(f.Player.Sect == 1 && f.Actor.Level == 12 && m.AdoptShaolinProfile(f.Caller, migrationIntent).WasReplay, "cold committed profile restored and lostreply replay");
        foreach (var request in oldRequests) Check(f.Service.Upgrade(f.Caller, request).WasReplay, "cold historical source receipt replay");
        Check(original.SequenceEqual(f.Bytes()), "cold replay changes nothing");
    }
    checks.Add("Atomic internal profile migration with no283 activation; immutable v1 receipt digest, creation identity, current stats/items/tasks; continued source growth10→12, stance gate, cold replay, all required fields and tamper fences.");
    using (var f = new GrowthFixture(root, Dir("pending"), 100_000))
    {
        Grow(f, 10, false); var m = Migration(f); byte[] before = f.Bytes();
        Check(m.AdoptShaolinProfile(f.Caller, Intent(f)).Code == "ordinary_progression_timer_pending" && before.SequenceEqual(f.Bytes()) && OrdinaryGrowthService.ReserveBytes(f.Store.State) == 2048, "pending2024 migration defer retains exact timer and reservation");
        f.Store.BeforeReplace = () => throw new IOException("timer checkpoint failed");
        Check(!f.Fire().Accepted && !f.Player.OrdinaryGrowth!.Receipts[^1].Timer.Completed, "failed timer save remains durable pending");
        Check(m.AdoptShaolinProfile(f.Caller, Intent(f)).Code == "ordinary_progression_save_pending", "timer retry save barrier blocks migration");
        f.Store.BeforeReplace = null; Check(f.Service.Tick(f.Caller).Accepted, "one original continuation after failure");
        Check(m.AdoptShaolinProfile(f.Caller, Intent(f)).Accepted && f.Service.Tick(f.Caller).Code == "ordinary_growth_timer_not_due", "migration after one completion no extra timer");
    }
    foreach (string fault in new[] { "before-write", "before-replace" })
    {
        using var f = new GrowthFixture(root, Dir(fault), 100_000); Grow(f, 10); var m = Migration(f); var intent = Intent(f); byte[] before = f.Bytes(), disk = File.ReadAllBytes(f.FilePath);
        if (fault == "before-write") f.BeforeCommit = _ => throw new IOException("injected checkpoint failure");
        else f.Store.BeforeReplace = () => throw new IOException("injected replacement failure");
        Check(m.AdoptShaolinProfile(f.Caller, intent).Code == "ordinary_progression_save_failed" && before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.FilePath)), "migration save failure atomic:" + fault);
        f.BeforeCommit = null; f.Store.BeforeReplace = null; Check(m.AdoptShaolinProfile(f.Caller, intent).Accepted, "same request retry commits once:" + fault);
    }
    string uncertain = Dir("uncertain"); var uncertainClock = new GrowthClock(); OrdinaryProgressionRequest uncertainIntent;
    using (var f = new GrowthFixture(root, uncertain, 100_000, clock: uncertainClock))
    {
        Grow(f,10); var m = Migration(f); uncertainIntent = Intent(f); f.SkipPublish = true;
        Check(m.AdoptShaolinProfile(f.Caller, uncertainIntent).Code == "ordinary_progression_commit_contract_failed" && m.Faulted && f.Player.Sect == 0, "durable unpublished proposal faults closed");
        bool blocked = false; try { f.Store.Save(); } catch (InvalidOperationException) { blocked = true; }
        Check(blocked, "unpublished state cannot overwrite migrated durable snapshot");
    }
    using (var f = new GrowthFixture(root, uncertain, clock: uncertainClock))
    { var m = Migration(f); Check(f.Player.Sect == 1 && m.AdoptShaolinProfile(f.Caller, uncertainIntent).WasReplay, "cold reload resolves ambiguous publication with one profile"); }
    using (var f = new GrowthFixture(root, Dir("authority"), 100_000))
    {
        Grow(f,10); var m = Migration(f); var intent = Intent(f); byte[] before = f.Bytes();
        Check(m.AdoptShaolinProfile(f.Caller with { Account = "wrong" }, intent).Code == "ordinary_progression_owner_required", "wrong owner");
        Check(m.AdoptShaolinProfile(f.Caller with { OwnerToken = 101 }, intent).Code == "profile_owner_replaced", "replaced authenticated owner");
        Check(m.AdoptShaolinProfile(f.Caller, intent with { Generation = 2 }).Code == "ordinary_progression_generation_stale", "stale generation");
        Check(m.AdoptShaolinProfile(f.Caller, intent with { ExpectedPlayerRevision = 1 }).Code == "ordinary_progression_revision_stale", "stale player");
        Check(m.AdoptShaolinProfile(f.Caller, intent with { ExpectedActorRevision = 1 }).Code == "ordinary_progression_revision_stale", "stale actor");
        f.Denied = "quest283_not_admitted"; Check(m.AdoptShaolinProfile(f.Caller, intent).Code == f.Denied, "owning adapter may deny missing quest evidence"); f.Denied = null;
        Check(before.SequenceEqual(f.Bytes()), "authority refusals preserve whole state");
        int calls = 0; f.OnAuthorize = () => { if (++calls == 2) { f.Actor.Revision++; f.Player.Revision++; f.Store.Save(); } };
        Check(m.AdoptShaolinProfile(f.Caller, intent).Code == "ordinary_progression_revision_stale" && f.Player.Sect == 0, "handoff rechecks newer shared mutation");
    }
    using (var f = new GrowthFixture(root, Dir("capacity"), 100_000))
    {
        Grow(f, 10); f.Actor.Revision = 99; // Explicit capacity fault fixture: next revision needs one byte.
        var world = f.Store.State; LearningActor lastActor = null!;
        for (uint id = 2; id < 1000; id++)
        {
            string account = "budget" + id;
            var credentials = Copy(world.Accounts["growthtest"]); credentials.Username = account; world.Accounts.Add(account, credentials);
            world.Characters.Add(id, new(id, account, "容量测试" + id, "new-test-fixture", "NEW isolated actor capacity fixture", []));
            lastActor = new() { Id = id, Generation = 1, Level = 1, Map = 100, X = 1, Y = 1,
                Skills = new() { [3] = new(3,1,1,1) }, Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = Enumerable.Range(0,256).Select(i => long.MaxValue-i).ToList() } };
            world.Gameplay.Actors.Add(id,lastActor); world.NextCharacterId = id+1;
            if (NpcLearningService.ActorDataBytes(world.Gameplay) > NpcLearningService.MaximumActorDataBytes) break;
        }
        while (NpcLearningService.ActorDataBytes(world.Gameplay) > NpcLearningService.MaximumActorDataBytes)
            lastActor.Economy!.Skill3Recipes!.RemoveAt(lastActor.Economy.Skill3Recipes.Count-1);
        int gap = NpcLearningService.MaximumActorDataBytes - NpcLearningService.ActorDataBytes(world.Gameplay);
        long Number(int digits) => long.Parse("1" + new string('0', digits-1));
        int delta = Math.Min(gap,18); lastActor.Revision = Number(delta+1); gap -= delta;
        delta = Math.Min(gap,18); lastActor.Economy!.Cash = Number(delta+1); gap -= delta;
        Check(gap == 0 && NpcLearningService.ActorDataBytes(world.Gameplay) == NpcLearningService.MaximumActorDataBytes, "actual valid actor section exactly saturated");
        f.Store.Save(); var m = Migration(f); var intent = Intent(f); byte[] before = f.Bytes(), disk = File.ReadAllBytes(f.FilePath);
        Check(m.AdoptShaolinProfile(f.Caller,intent).Code is "ordinary_progression_snapshot_capacity" or "ordinary_progression_admission_failed", "actual one-byte capacity overflow rejects migration");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.FilePath)) && f.Player.Sect == 0, "capacity rejection leaves original save/history/faction intact");
        lastActor.Economy.Skill3Recipes!.Clear(); f.Store.Save(); Check(m.AdoptShaolinProfile(f.Caller,intent).Accepted, "freed capacity allows exact original migration request");
    }
    using (var f = new GrowthFixture(root,Dir("future-profile"),100_000))
    {
        Grow(f,10); Check(Migration(f).AdoptShaolinProfile(f.Caller,Intent(f)).Accepted, "future-clock fixture profile established");
        f.Player.OrdinaryProgression!.AcceptedUnixMs = f.Clock.GetUtcNow().ToUnixTimeMilliseconds()+1;
        Reject(() => new OrdinaryGrowthService(f.Store.State, Path.Combine(root,"server-business/ModernLua/data/player-growth"),
            Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"), (_,_)=>null, ()=>true, (_,_)=>{}, f.Clock), "startup rejects future profile clock");
    }
    string pendingDirectory = Dir("pending-cold"); var pendingClock = new GrowthClock(); byte[] pendingHistory;
    using (var f = new GrowthFixture(root,pendingDirectory,100_000,clock:pendingClock))
    {
        Grow(f,10,false); pendingHistory = Bytes(f.Player.OrdinaryGrowth); var m = Migration(f);
        Check(m.AdoptShaolinProfile(f.Caller,Intent(f)).Code == "ordinary_progression_timer_pending", "pending migration never writes adoption");
    }
    using (var f = new GrowthFixture(root,pendingDirectory,clock:pendingClock))
    {
        var m = Migration(f); Check(pendingHistory.SequenceEqual(Bytes(f.Player.OrdinaryGrowth)) && OrdinaryGrowthService.ReserveBytes(f.Store.State)==2048, "cold load retains exact pending history and reserved bytes");
        Check(f.Fire().Accepted && m.AdoptShaolinProfile(f.Caller,Intent(f)).Accepted && !f.Service.Tick(f.Caller).Accepted, "cold original pending timer completes once before adoption");
    }
    foreach (bool actorLimit in new[] { true, false })
    {
        using var f = new GrowthFixture(root,Dir("revision-"+actorLimit),100_000); Grow(f,10);
        if(actorLimit) f.Actor.Revision = long.MaxValue; else f.Player.Revision = AdventureInitialPolicy.MaximumRevision;
        f.Store.Save(); var m = Migration(f); byte[] before = f.Bytes();
        Check(m.AdoptShaolinProfile(f.Caller,Intent(f)).Code == "ordinary_progression_revision_exhausted" && before.SequenceEqual(f.Bytes()), "no revision overflow at profile transition");
    }
    checks.Add("Actual valid 2MiB actor-section saturation rejects one-byte transition overflow without mutation; freeing capacity admits same request. Pending cold reload retains one original timer and2048 reserved bytes. Actor/player revision exhaustion rejects.");
    checks.Add("Pending timer/retry deferral, checkpoint failure rollback, commit-publication fail-closed and cold recovery, owner/generation/revision/admission callback gates.");
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);
    File.WriteAllText(report, JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Checks = checks, OriginalGsExecuted = false, Quest283Activated = false, Quest283PlayableFlowCompleted = false,
        Route302Implemented = false, OrdinaryAllocationOrResetImplemented = false, RealEarnedV1SavesChecked = realEarnedV1SavesChecked, EvidenceScope = "Versioned profile infrastructure and explicitly funded domain fixtures only" }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { Passed = true, Assertions = assertions, Report = report }));
}
finally { Directory.Delete(temporary, true); }
