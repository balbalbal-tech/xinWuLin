using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessHost.Quest293Planning;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 5) throw new ArgumentException("usage: Quest293Planning.Tests ORIGINAL_SOURCE_ROOT PRIVATE_EARNED282_CHECKPOINTS PRIVATE_AWAY204_CHECKPOINTS MAPS_S_PAK FRESH_REPORT");
new Suite(Path.GetFullPath(args[0]), Path.GetFullPath(args[1]), Path.GetFullPath(args[2]), Path.GetFullPath(args[3]), Path.GetFullPath(args[4])).Run();

internal sealed class FixedClock(long milliseconds) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
}

internal sealed class Fixture : IDisposable
{
    internal readonly string DirectoryPath, FilePath;
    internal BusinessStore Store;
    internal readonly uint Id;
    internal readonly Quest283Caller Caller;
    internal readonly long ClockMilliseconds;
    internal Fixture(string checkpoints, string label)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(checkpoints, label + "-manifest.json")));
        Id = manifest.RootElement.GetProperty("characterId").GetUInt32();
        ClockMilliseconds = manifest.RootElement.GetProperty("unixMs").GetInt64();
        byte[] bytes = File.ReadAllBytes(Path.Combine(checkpoints, label + ".json"));
        if (!manifest.RootElement.GetProperty("actualEarned282").GetBoolean() ||
            Quest293SourceCatalog.Hash(bytes) != manifest.RootElement.GetProperty("sha256").GetString())
            throw new InvalidDataException("private_earned282_checkpoint_mismatch");
        DirectoryPath = Path.Combine(Path.GetTempPath(), "quest293-preview-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(DirectoryPath);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(DirectoryPath, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        FilePath = Path.Combine(DirectoryPath, "business-world.json");
        File.WriteAllBytes(FilePath, bytes);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(FilePath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        Store = new(DirectoryPath);
        Caller = new(Id, Player.CharacterGeneration, Store.State.Characters[Id].Account, 1);
    }
    internal StoredAdventurePlayer Player => Store.State.AdventurePlayers[Id];
    internal Jianxia2.BusinessScripts.LearningActor Actor => Store.State.Gameplay.Actors[Id];
    internal Quest293PlanRequest Request(string id = "preview293") => new(id, Player.CharacterGeneration, Actor.Revision, Player.Revision);
    internal string Live => Quest283Admission.Fingerprint(Store.State);
    internal string Disk => Quest293SourceCatalog.Hash(File.ReadAllBytes(FilePath));
    internal void Advance283(Quest283Action action)
    {
        // Explicit isolated test authority/contact ONLY; does not prove real
        // selected session, map travel, Xuanci contact or any live293 interaction.
        var transaction = new Quest283Transaction(Store, (c, _) => c == Caller ? null : "test_owner",
            (_, _) => null, () => true, new FixedClock(ClockMilliseconds));
        var request = new Quest283Request(action == Quest283Action.Accept ? "actual-accept283" : "actual-finish283",
            Player.CharacterGeneration, Actor.Revision, Player.Revision);
        var result = transaction.Apply(Caller, action, request);
        if (!result.Accepted || !result.Saved) throw new InvalidOperationException("real283_fixture_transition_failed:" + result.Code);
    }
    internal void Complete283() { Advance283(Quest283Action.Accept); Advance283(Quest283Action.Finish); }
    internal void Cold() { Store.Dispose(); Store = new(DirectoryPath); }
    public void Dispose() { Store.Dispose(); Directory.Delete(DirectoryPath, true); }
}

internal sealed class AwayFixture : IDisposable
{
    internal readonly string DirectoryPath, FilePath;
    internal readonly AdventureMapCatalog Maps;
    internal readonly uint Id;
    internal readonly long UnixMs;
    internal BusinessStore Store;
    internal AwayFixture(string directory, string label, string originalRoot)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, label + "-manifest.json")));
        byte[] bytes = File.ReadAllBytes(Path.Combine(directory, label + ".json"));
        if (Quest293SourceCatalog.Hash(bytes) != manifest.RootElement.GetProperty("sha256").GetString())
            throw new InvalidDataException("private_away204_checkpoint_hash");
        Id = manifest.RootElement.GetProperty("characterId").GetUInt32();
        UnixMs = manifest.RootElement.GetProperty("unixMs").GetInt64();
        string online = Path.GetFullPath(Path.Combine(originalRoot, "..", "..", ".."));
        Maps = new(AdventureNavigation.Load(Path.Combine(online, "Adventure/Resources/quanzhou-navigation.json.gz")),
            ShaolinTravelProfile.Load(Path.Combine(online, "FactionTravel/Resources/shaolin-navigation.json.gz")));
        DirectoryPath = Path.Combine(Path.GetTempPath(), "quest293-away-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(DirectoryPath);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(DirectoryPath, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        FilePath = Path.Combine(DirectoryPath, "business-world.json"); File.WriteAllBytes(FilePath, bytes);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(FilePath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        Store = Open();
    }
    private BusinessStore Open() => new(DirectoryPath, WantedLifecycleWorlds.Default.Append(204).ToHashSet(), Maps);
    internal StoredAdventurePlayer Player => Store.State.AdventurePlayers[Id];
    internal LearningActor Actor => Store.State.Gameplay.Actors[Id];
    internal Quest293PlanRequest Request() => new("real-away-preview293", Player.CharacterGeneration, Actor.Revision, Player.Revision);
    internal string Live => Quest283Admission.Fingerprint(Store.State);
    internal string Disk => Quest293SourceCatalog.Hash(File.ReadAllBytes(FilePath));
    internal void Cold() { Store.Dispose(); Store = Open(); }
    public void Dispose() { Store.Dispose(); Directory.Delete(DirectoryPath, true); }
}

internal sealed class Suite(string originalRoot, string checkpoints, string awayCheckpoints, string mapsPak, string report)
{
    private int checks;
    private readonly List<string> scenarios = [];
    private readonly Quest293SourceCatalog source = Quest293SourceCatalog.Load(originalRoot);
    private void Check(bool value, string name) { checks++; if (!value) throw new InvalidOperationException("FAIL " + name); }
    private void Scenario(string name, Action action) { action(); scenarios.Add(name); Console.WriteLine("PASS " + name); }
    private void Throws(Action action, string name)
    {
        bool thrown = false;
        try { action(); } catch (Exception e) when (e is InvalidDataException or InvalidOperationException or IOException) { thrown = true; }
        Check(thrown, name);
    }
    internal void Run()
    {
        if (File.Exists(report)) throw new InvalidOperationException("fresh_report_required");
        Scenario("source-closure-and-literal-boundaries", Source);
        Scenario("two-phase-plus-return-revision-budget-arithmetic", RevisionBudget);
        foreach (string label in new[] { "earned282-level1", "earned-level9", "earned-level10" })
            Scenario(label + "-real283-readonly293-flow-cold-revalidation", () => Happy(label));
        foreach (string label in new[] { "after-F-A-F-35-36", "after-F-35-36-A-F" })
            Scenario(label + "-real-away204-cold-plan-budget-and-return", () => Away(label));
        Scenario("reject-missing283-and-bit-only-forgery", Origin);
        Scenario("reject-owner-generation-revision-and-unsupported-input", Fences);
        Scenario("reject-receipt-state-tampering", Tamper);
        Scenario("fault-and-host-aggregate-callback-fail-closed", Fault);
        Scenario("snapshot-hash-changes-without-revision-are-stale", Stale);
        Scenario("every-pinned-source-byte-contract-fails-closed", SourceTamper);
        File.WriteAllText(report, JsonSerializer.Serialize(new
        {
            status = "PASS_READONLY_QUEST293_PLAN_ONLY", checks, scenarios,
            sourceCommit = Quest293SourceCatalog.SourceCommit, sourceDigest = source.SourceDigest,
            verifiedSourceFiles = source.VerifiedFileCount,
            sourceReward = "prize246 requests20; give_exp→gf_Modify→ModifyExp(20), no Lua multiplier; native engine not executed",
            completed283Input = "private earned282 L1/L9/L10 checkpoints, real isolated283 transactions, complete BusinessStore validation and cold read",
            sourceInventory = "current validated Inventory.FreeCells and MaximumWeight-CurrentWeight; boundary arithmetic tested separately",
            rewardCap = "NEW existing reconstruction cap, separately tested arithmetic; no forged cap balances passed as real input",
            revisionBudget = "two planned transactions plus current FactionTravel return reserve; actual204 cold states tested, extreme revision-counter arrangements leave earned quest/travel/EXP history unchanged",
            actualAwayInput = "two private actual Host guide/Ready/Xuanci-navigation/internal283 committed snapshots, with and without actual35/36; original snapshots read-only",
            effects = "readonly acceptance/completion projection only; no293 writes, schema, receipts, saves or publication",
            contact = "L1/L9/L10 setup uses283 test callbacks; extra Away checkpoints were generated by actual Host guide/Ready/Xuanci navigation. No live293/Xuanming contact or client tested",
            planColdRevalidation = true, quest293DurableCommit = "NOT_IMPLEMENTED", productionRegistration = false,
            originalGsExecuted = false, existingSkill3536State = "real cold Away state validates and plans without mutation; not new293/skills transactions",
            actualReturnAfterPreview = "real FactionTravelTransaction from unchanged283 Away state, isolated test authority; not post293 return, because293 is not persisted"
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("PASS_READONLY_QUEST293_PLAN_ONLY " + checks);
    }
    private void Source()
    {
        Check(source.VerifiedFileCount == 6, "six exact files");
        Check(Quest293SourceCatalog.SourceCompletionPredicate(8), "283 bit sufficient for literal source predicate");
        Check(Quest293SourceCatalog.SourceCompletionPredicate(15), "earlier bits preserved");
        Check(!Quest293SourceCatalog.SourceCompletionPredicate(4096), "292 does not replace283");
        Check(!Quest293SourceCatalog.SourceCompletionPredicate(7), "282 does not replace283");
        Check(!Quest293SourceCatalog.SourceCompletionPredicate(-1), "negative completion rejected");
        Check(!Quest293SourceCatalog.SourceCompletionPredicate((long)int.MaxValue + 1), "not31bit rejected");
        for (int cells = 0; cells <= 5; cells++)
            foreach (long weight in new long[] { -1, 0, 49, 50, 51, long.MaxValue })
                Check(Quest293SourceCatalog.SourceReserveSatisfied(cells, weight) == (cells >= 3 && weight >= 50), "source reserve boundary");
        foreach (long balance in new long[] { 0, 123, StarterStoryPolicy.ExperienceCap - 21,
            StarterStoryPolicy.ExperienceCap - 20, StarterStoryPolicy.ExperienceCap - 1, StarterStoryPolicy.ExperienceCap })
            Check(StarterStoryPolicy.AwardExperience(balance, Quest293SourceCatalog.RequestedExperience) ==
                Math.Min(StarterStoryPolicy.ExperienceCap, balance + 20), "NEW cap arithmetic only");
        Throws(PreparedQuest293Flow.RequireProductionAdmission, "production always closed");
        Check(PreparedQuest293Flow.MissingRuntimeDependencies.Length >= 6, "runtime dependencies explicit");
    }
    private void Happy(string label)
    {
        using var f = new Fixture(checkpoints, label); f.Complete283();
        string live = f.Live, disk = f.Disk;
        var request = f.Request();
        var result = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, request);
        Check(result.Prepared && result.Code == "" && result.Plan is not null, "actual283 prepares plan");
        var plan = result.Plan!;
        Check(!plan.ProductionAdmission && plan.CharacterId == f.Id && plan.Request == request, "bound readonly plan");
        Check(plan.BeforeSha256 == live && plan.Completed283ReceiptSha256 == f.Player.Quest283!.Completion!.Sha256, "full preimage and real283 receipt binding");
        Check(plan.SourceDigest == source.SourceDigest, "source binding");
        Check(plan.ObservedFreeCells == f.Player.Inventory.FreeCells &&
            plan.ObservedRemainingWeight == f.Player.Inventory.MaximumWeight - f.Player.Inventory.CurrentWeight, "actual inventory read");
        Check(plan.ReturnRevisionReserve == FactionTravelPolicy.ReservedRevisions(f.Player), "actual current return reserve binding");
        Check(!f.Player.Tasks.ContainsKey(3360), "base state not silently migrated");
        var accept = plan.Acceptance; var finish = plan.Completion;
        Check(accept.RequiredNpc == "玄慈" && finish.RequiredNpc == "玄明", "source npc labels, not contacts");
        Check(accept.ExpectedActorRevision == f.Actor.Revision && accept.ExpectedPlayerRevision == f.Player.Revision &&
            accept.NextActorRevision == f.Actor.Revision + 1 && accept.NextPlayerRevision == f.Player.Revision + 1 &&
            finish.ExpectedActorRevision == accept.NextActorRevision && finish.ExpectedPlayerRevision == accept.NextPlayerRevision &&
            finish.NextActorRevision == f.Actor.Revision + 2 && finish.NextPlayerRevision == f.Player.Revision + 2, "two distinct hypothetical transactions");
        Check(accept.TaskWrites.Length == 3 && accept.TaskWrites[0].Variable == 3017 &&
            accept.TaskWrites[1].Variable == 2968 && accept.TaskWrites[2] is { Variable: 3360, ExistedBefore: false, Before: 0, After: 1 }, "source accept operation order and absent counter");
        Check(accept.ProposedTasks[2968] == 293 && accept.ProposedTasks[3360] == 1 &&
            accept.ProposedTasks[3017] == f.Player.Tasks[3017], "acceptance clears only293 bit, sets slot, increments counter");
        Check(accept.RequestedExperience == 0 && accept.ExperienceBefore == f.Player.Experience &&
            accept.ExperienceAfter == f.Player.Experience, "acceptance gives no exp");
        Check(finish.TaskWrites.Select(w => w.Variable).SequenceEqual(new[] { 2968, 2978, 2988, 2998, 3017 }), "finish clears four slot banks then marks completed");
        Check(finish.ProposedTasks[2968] == 0 && finish.ProposedTasks[2978] == 0 && finish.ProposedTasks[2988] == 0 &&
            finish.ProposedTasks[2998] == 0 && finish.ProposedTasks[3017] == (f.Player.Tasks[3017] | 8192L) &&
            finish.ProposedTasks[3360] == 1, "finish bit and counter exact");
        Check(finish.RequestedExperience == 20 && finish.ExperienceBefore == f.Player.Experience &&
            finish.ExperienceAfter == f.Player.Experience + 20, "source20 with earned balance");
        foreach (var (id, value) in f.Player.Tasks.Where(p => p.Key is not (2968 or 2978 or 2988 or 2998 or 3017)))
            Check(accept.ProposedTasks[id] == value && finish.ProposedTasks[id] == value, "unrelated task unchanged" + id);
        Check(f.Live == live && f.Disk == disk && !f.Player.Tasks.ContainsKey(3360), "no live or disk changes");
        Check(plan.Revalidate(f.Store, source) == "", "same snapshot revalidates");
        var repeat = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, request);
        Check(repeat.Plan!.PlanSha256 == plan.PlanSha256 && f.Live == live && f.Disk == disk, "repeated preview deterministic with no reward");
        var changedId = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, request with { PlanId = "different-preview" });
        Check(changedId.Prepared && changedId.Plan!.PlanSha256 != plan.PlanSha256, "plan identity bound");
        f.Cold();
        Check(f.Live == live && f.Disk == disk && plan.Revalidate(f.Store, source) == "", "cold store preserves actual283 and revalidates same readonly plan");
        Check(f.Player.Quest283!.Completion is not null && (f.Player.Tasks[3017] & 8192) == 0, "cold still has no293 completion");
    }
    private void Origin()
    {
        using var f = new Fixture(checkpoints, "earned282-level1");
        Check(PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Code == "quest293_completed283_receipt_required", "earned282 alone denied");
        f.Player.Tasks[3017] |= 8;
        Check(!PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Prepared, "forged283 bit not authority");
        f.Cold(); f.Advance283(Quest283Action.Accept);
        Check(PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Code == "quest293_completed283_receipt_required", "accepted283 is not completed283");
    }
    private void Away(string label)
    {
        using var f = new AwayFixture(awayCheckpoints, label, originalRoot);
        Check(f.Player.Position.Map == 204 && f.Actor.Map == 204 && FactionTravelPolicy.Away(f.Player) &&
            f.Player.Quest283?.Completion is not null && FactionTravelPolicy.ReservedRevisions(f.Player) == 1,
            "actual cold completed283 Away204 receipt state");
        Check(f.Store.State.ActiveSkills.ContainsKey(f.Id) == (label == "after-F-35-36-A-F"), "actual source skill branch matches label");
        string live = f.Live, disk = f.Disk;
        var result = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request());
        Check(result.Prepared && result.Plan is not null, "real204 current stored state prepares readonly293 plan");
        var plan = result.Plan!;
        Check(plan.ReturnRevisionReserve == FactionTravelPolicy.ReservedRevisions(f.Player) &&
            plan.Completion.NextPlayerRevision <= AdventureInitialPolicy.MaximumRevision - plan.ReturnRevisionReserve &&
            plan.Completion.NextActorRevision <= long.MaxValue - plan.ReturnRevisionReserve, "both projected revision counters retain actual return budget");
        Check(f.Live == live && f.Disk == disk, "Away planning does not change earned state or disk");
        f.Cold();
        Check(plan.Revalidate(f.Store, source) == "" && f.Live == live && f.Disk == disk, "Away real cold read revalidates unchanged plan");

        // Explicit synthetic counter-boundary arrangements ON a real history.
        // No receipt, map, coordinate, item, EXP or earned task is fabricated.
        long originalActor = f.Actor.Revision, originalPlayer = f.Player.Revision;
        string history = JsonSerializer.Serialize(new { f.Player.FactionTravel, f.Player.Quest283,
            f.Player.NoviceHunting, f.Player.Experience }, BusinessStore.Json);
        foreach (bool actorLimit in new[] { false, true })
        {
            f.Actor.Revision = actorLimit ? long.MaxValue - 2 : originalActor;
            f.Player.Revision = actorLimit ? originalPlayer : AdventureInitialPolicy.MaximumRevision - 2;
            BusinessStore.Validate(f.Store.State);
            Check(PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Code == "quest293_revision_exhausted",
                "actual Away domain rejects old two-only capacity edge");
        }
        f.Actor.Revision = long.MaxValue - 3; f.Player.Revision = AdventureInitialPolicy.MaximumRevision - 3;
        BusinessStore.Validate(f.Store.State);
        var exact = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request());
        Check(exact.Prepared && exact.Plan!.Completion.NextActorRevision == long.MaxValue - 1 &&
            exact.Plan.Completion.NextPlayerRevision == AdventureInitialPolicy.MaximumRevision - 1,
            "actual Away domain permits exact two plus return capacity");
        Check(JsonSerializer.Serialize(new { f.Player.FactionTravel, f.Player.Quest283,
            f.Player.NoviceHunting, f.Player.Experience }, BusinessStore.Json) == history && f.Disk == disk,
            "boundary arrangements do not forge history or persist counters");
        f.Actor.Revision = originalActor; f.Player.Revision = originalPlayer;
        Check(f.Live == live && plan.Revalidate(f.Store, source) == "", "restore actual counter values before genuine return");

        string root = Path.GetFullPath(Path.Combine(originalRoot, "..", "..", "..", "..", ".."));
        using var worlds = TransferWorldCatalog.Load(mapsPak, new[] { 204 });
        var clock = new FixedClock(f.UnixMs);
        using var npc = new NpcLearningService(Path.Combine(root, "server-business/ModernLua/data/npc-learning"),
            f.Store.State.Gameplay, Path.Combine(f.DirectoryPath, "history"), _ => f.Store.Save(), worlds, clock);
        // Explicit isolated test authority only. The original snapshot already
        // has a real committed departure. No runtime JingYuan contact is claimed.
        var tx = new FactionTravelTransaction(f.Store, npc, f.Maps, (_, _) => null, () => true, clock);
        var returned = tx.Apply(new(f.Id, f.Player.CharacterGeneration, f.Store.State.Characters[f.Id].Account, 1),
            new(Guid.NewGuid().ToString("N"), FactionTravelContract.Return, f.Player.CharacterGeneration,
                f.Actor.Revision, f.Player.Revision, Guid.NewGuid().ToString("N")));
        Check(returned.Accepted && returned.Saved && !FactionTravelPolicy.Away(f.Player) && f.Player.Position.Map == 100,
            "genuine return from unchanged283 Away state succeeds after readonly293 preview");
        Check(f.Player.Quest283!.Completion is not null && (f.Player.Tasks[3017] & Quest293SourceCatalog.CompletionMask) == 0,
            "return does not imply293 was completed");
    }
    private void RevisionBudget()
    {
        long maxPlayer = AdventureInitialPolicy.MaximumRevision;
        foreach (int reserved in new[] { 0, 1 })
        {
            long actorBoundary = long.MaxValue - 2 - reserved, playerBoundary = maxPlayer - 2 - reserved;
            Check(PreparedQuest293Flow.RevisionBudgetAvailable(actorBoundary, playerBoundary, reserved), "exact two-phase plus return budget allowed");
            Check(PreparedQuest293Flow.RevisionBudgetAvailable(actorBoundary - 1, playerBoundary - 1, reserved), "extra revision budget allowed");
            Check(!PreparedQuest293Flow.RevisionBudgetAvailable(actorBoundary + 1, playerBoundary, reserved), "actor consumes return reserve denied");
            Check(!PreparedQuest293Flow.RevisionBudgetAvailable(actorBoundary, playerBoundary + 1, reserved), "player consumes return reserve denied");
            Check(!PreparedQuest293Flow.RevisionBudgetAvailable(long.MaxValue, 1, reserved), "actor maximum denied");
            Check(!PreparedQuest293Flow.RevisionBudgetAvailable(1, maxPlayer, reserved), "player maximum denied");
        }
        Check(!PreparedQuest293Flow.RevisionBudgetAvailable(long.MaxValue - 2, maxPlayer - 2, 1), "old Away two-only bug denied");
        Check(!PreparedQuest293Flow.RevisionBudgetAvailable(1, 1, -1), "negative reserve denied");
        Check(!PreparedQuest293Flow.RevisionBudgetAvailable(1, 1, int.MaxValue), "oversized future reserve no overflow");
        Check(!PreparedQuest293Flow.RevisionBudgetAvailable(0, 1, 0), "zero actor denied");
        Check(!PreparedQuest293Flow.RevisionBudgetAvailable(1, 0, 0), "zero player denied");
    }
    private void Fences()
    {
        using var f = new Fixture(checkpoints, "earned282-level1"); f.Complete283();
        var request = f.Request(); string live = f.Live, disk = f.Disk;
        Check(PreparedQuest293Flow.Prepare(f.Store, source, 0, request).Code == "quest293_ordinary_origin_required", "unknown owner");
        foreach (var bad in new[] { request with { PlanId = "" }, request with { PlanId = "bad id" },
            request with { PlanId = new string('x', 65) }, request with { Generation = 0 }, request with { ExpectedActorRevision = 0 } })
            Check(!PreparedQuest293Flow.Prepare(f.Store, source, f.Id, bad).Prepared, "invalid request");
        Check(PreparedQuest293Flow.Prepare(f.Store, source, f.Id, request with { Generation = request.Generation + 1 }).Code == "quest293_generation_stale", "wrong generation");
        foreach (var bad in new[] { request with { ExpectedActorRevision = request.ExpectedActorRevision - 1 },
            request with { ExpectedPlayerRevision = request.ExpectedPlayerRevision + 1 } })
            Check(PreparedQuest293Flow.Prepare(f.Store, source, f.Id, bad).Code == "quest293_revision_stale", "wrong revision");
        Check(f.Live == live && f.Disk == disk, "denials don't mutate");
    }
    private void Tamper()
    {
        Action<Fixture>[] changes =
        [
            f => f.Player.Quest283 = null,
            f => f.Player.Quest283!.Completion = null,
            f => f.Player.Quest283!.Completion!.Sha256 = new string('0', 64),
            f => f.Player.Quest283!.Completion!.Data = f.Player.Quest283!.Completion!.Data with { ExperienceAfter = 999 },
            f => f.Player.Quest283!.Completion!.Data = f.Player.Quest283!.Completion!.Data with { ParentReceiptSha256 = new string('0', 64) },
            f => f.Player.Tasks[3017] &= ~8L,
            f => f.Player.Tasks[3017] |= 8192L,
            f => f.Player.Tasks[2968] = 293,
            f => f.Player.Tasks[2978] = 1,
            f => f.Player.Tasks[3360] = 1,
            f => f.Player.Experience++,
            f => f.Player.Sect = 0,
            f => f.Player.Route = 4,
            f => f.Player.OrdinaryProgression = null,
            f => f.Player.NoviceHunting!.Completions.Remove(282)
        ];
        foreach (var change in changes)
        {
            using var f = new Fixture(checkpoints, "earned282-level1"); f.Complete283();
            string disk = f.Disk; change(f); string corrupt = f.Live;
            Check(!PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Prepared, "tampered stored history denied");
            Check(f.Live == corrupt && f.Disk == disk, "invalid state not repaired or persisted");
        }
    }
    private void Fault()
    {
        using var f = new Fixture(checkpoints, "earned282-level1"); f.Complete283();
        var plan = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Plan!;
        string disk = f.Disk;
        int callbacks = 0; f.Store.HasUnpublishedDurableSnapshot = () => { callbacks++; throw new InvalidOperationException("must_not_be_called"); };
        Check(plan.Revalidate(f.Store, source) == "quest293_transition_pending" && callbacks == 0, "configured host callbacks fail closed without executing");
        f.Store.HasUnpublishedDurableSnapshot = null;
        f.Store.HoldPreparedWholeTransition();
        Check(plan.Revalidate(f.Store, source) == "quest293_transition_pending", "prepared whole hold denied");
        f.Store.CompletePreparedWholePublication();
        Check(plan.Revalidate(f.Store, source) == "", "released hold permits unchanged preview");
        f.Store.LatchWholeTransitionRecoveryRequired();
        Check(plan.Revalidate(f.Store, source) == "quest293_cold_reload_required", "faulted store denied");
        Check(f.Disk == disk, "fault inspection has no persistence");
        f.Cold(); Check(plan.Revalidate(f.Store, source) == "", "actual cold reload required for recovery");
    }
    private void Stale()
    {
        using var f = new Fixture(checkpoints, "earned282-level1"); f.Complete283();
        var plan = PreparedQuest293Flow.Prepare(f.Store, source, f.Id, f.Request()).Plan!;
        // Full-state fingerprint must detect even an otherwise legal change that
        // carries no revisions; this is a preview fence, not mutation authority.
        int hp = f.Player.Hp; f.Player.Hp = hp - 1;
        BusinessStore.Validate(f.Store.State);
        Check(plan.Revalidate(f.Store, source) == "quest293_preimage_stale", "same revisions with changed state stale");
        f.Player.Hp = hp;
        Check(plan.Revalidate(f.Store, source) == "", "unchanged bytes permit preview again");
    }
    private void SourceTamper()
    {
        string root = Path.Combine(Path.GetTempPath(), "quest293-source-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            foreach (var file in Quest293SourceCatalog.Files)
            {
                string path = Path.Combine(root, file.Path); Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.Copy(Path.Combine(originalRoot, file.Path), path);
            }
            Check(Quest293SourceCatalog.Load(root).SourceDigest == source.SourceDigest, "independent exact source copy");
            foreach (var file in Quest293SourceCatalog.Files)
            {
                string path = Path.Combine(root, file.Path); byte[] original = File.ReadAllBytes(path);
                byte[] corrupt = (byte[])original.Clone(); corrupt[^1] ^= 1; File.WriteAllBytes(path, corrupt);
                Throws(() => Quest293SourceCatalog.Load(root), "any byte drift denied:" + file.Path);
                File.WriteAllBytes(path, original[..^1]);
                Throws(() => Quest293SourceCatalog.Load(root), "truncation denied:" + file.Path);
                File.WriteAllBytes(path, original);
            }
            File.Delete(Path.Combine(root, Quest293SourceCatalog.Files[0].Path));
            Throws(() => Quest293SourceCatalog.Load(root), "missing input denied");
        }
        finally { Directory.Delete(root, true); }
    }
}
