using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;

if (args.Length != 3 || args[2] is not ("baseline" or "candidate"))
    throw new ArgumentException("actual isolated Host source root, new private output directory, baseline|candidate");
bool baseline = args[2] == "baseline";
Inputs.Initialize(args[0], args[1], baseline);
List<string> checks = [];
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidDataException("FAIL: " + name);
    checks.Add(name);
}
void Accepted(StarterStoryReply reply, string label) => Check(reply.Accepted && reply.Saved && reply.Code == "", label + ": " + reply.Code);
void Denied(Fixture f, Func<StarterStoryReply> operation, string code, string label,
    bool saved = true, int stagedExperienceCalls = 0, int replacementAttempts = 0, int commitAttempts = 0)
{
    string before = f.Snapshot(), disk = f.Disk(); int commits = f.Commits, writes = f.Writes, expCalls = f.ExperienceCalls, attempts = f.CommitAttempts;
    var reply = operation();
    Check(!reply.Accepted && reply.Saved == saved && reply.Code == code && reply.Effects.Count == 0, label + " code=" + reply.Code);
    Check(f.Snapshot() == before, label + " entire state unchanged, including task/economy/inventory/revisions/history");
    Check(f.Disk() == disk && f.Writes == writes + replacementAttempts && f.Commits == commits &&
        f.CommitAttempts == attempts + commitAttempts, label + " snapshot not replaced, exact handoff/write attempts");
    Check(f.ExperienceCalls == expCalls + stagedExperienceCalls && !f.Service.Faulted, label + " exact staged reward adapter calls, no service fault");
    Check(Directory.GetFiles(f.SaveRoot, "*.tmp").Length == 0, label + " no abandoned temporary snapshot");
}
void Report(string status)
{
    var result = new { status, mode = baseline ? "baseline-known-bug-reproduction" : "candidate-regression", testsRun = true, checks = checks.Count, details = checks,
        execution = "actual linked Host Catalog + ordinary StarterStoryService + BusinessStore",
        tested = baseline ? "only actual parser and ordinary Service Accept/Finish 3;1001 known-bug reproduction" :
            "configuration parsing, service admission, full effect order and Cash amounts, save/owner gate recheck, injected BeforeReplace IOException, atomic persistence and revision duplicate suppression",
        notTested = new[] { "TCP requestId cache", "authenticated socket login", "GUI", "original Lua execution", "mobile schema4 integration", "283/293 execution", "OS crash or real disk-full simulation", "TCP owner-gate concurrency", "original GS full admission order" } };
    Inputs.WriteNew(Path.Combine(Inputs.OutputRoot, "result.json"), JsonSerializer.SerializeToUtf8Bytes(result, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(status + " checks=" + checks.Count);
}

if (baseline)
{
    var c = Inputs.Catalog("baseline-finish", "3;50", "3;1001");
    Check(c.Definitions[261].FinishReserve == new TaskSpaceReserve(3, 1001), "baseline parser actually declares finish 3;1001");
    using (var f = new Fixture("baseline-finish", c))
    {
        Accepted(f.Accept(), "baseline acceptance");
        Check(f.Player.Inventory.MaximumWeight == 1000, "fixed profile ceiling 1000");
        Accepted(f.Finish(), "baseline contradictory finish succeeds despite 1001 requirement");
    }
    c = Inputs.Catalog("baseline-accept", "3;1001", "3;50");
    Check(c.Definitions[261].AcceptReserve == new TaskSpaceReserve(3, 1001), "baseline parser actually declares accept 3;1001");
    using (var f = new Fixture("baseline-accept", c)) Accepted(f.Accept(), "baseline contradictory acceptance succeeds");
    Report("BASELINE_REPRODUCED_IGNORED_RESERVE_NOT_FIXED");
    return;
}

// Actual loader: different phase values, empty reserves and malformed values.
var baselineCatalog = StarterStoryCatalog.Load(Path.Combine(Inputs.SourceRoot, "server-business/Online/StarterStory/Resources"));
Check(baselineCatalog.Definitions[261].AcceptReserve == new TaskSpaceReserve(3, 50) &&
      baselineCatalog.Definitions[261].FinishReserve == new TaskSpaceReserve(3, 50), "unmodified GS row remains 3;50 in both phases");
Check(StarterStoryPolicy.RequiredFreeCells == 3 && StarterStoryPolicy.RequiredWeight == 50, "shared pinned constants unchanged");
foreach (string invalid in new[] { "65;0", "3;2000000001", "-1;0", "3", "3;50;1" })
{
    string name = "invalid-" + checks.Count;
    var c = Inputs.Catalog(name, invalid, "3;50");
    Check(!c.Definitions.ContainsKey(261) && c.SourceAdmission!.Admissions.Single(x => x.Id == 261).Diagnostics
        .Contains("main:accept:reserve_policy_unsupported"), "invalid reserve rejected by actual parser: " + invalid);
}
var impossibleFinish = Inputs.Catalog("finish1001", "3;50", "3;1001");
Check(impossibleFinish.Definitions[261].FinishReserve == new TaskSpaceReserve(3, 1001), "1001 allowed as configured threshold, not silently clamped");
using (var f = new Fixture("finish1001", impossibleFinish))
{
    Accepted(f.Accept(), "accept uses separate 3;50 not finish 3;1001");
    Denied(f, () => f.Finish(), "starter_inventory_reserve", "finish 1001 above valid profile maximum");
    var view = f.Service.View(f.Caller, "yesou")!.Tasks.Single(t => t.TaskId == 261);
    Check(!view.CanFinish && view.FinishCode == "starter_inventory_reserve", "menu projection agrees with actual finish admission");
}
var impossibleAccept = Inputs.Catalog("accept1001", "3;1001", "0;0");
using (var f = new Fixture("accept1001", impossibleAccept))
{
    Denied(f, () => f.Accept(), "starter_inventory_reserve", "accept uses own 1001 despite finish 0");
    Denied(f, () => f.Accept(npc: "weapons"), "starter_wrong_npc", "existing wrong-NPC priority retained");
}
var exactMaximum = Inputs.Catalog("maximum-equality", "64;1000", "64;1000");
using (var f = new Fixture("maximum-equality", exactMaximum))
{
    string inventory = JsonSerializer.Serialize(f.Player.Inventory, BusinessStore.Json);
    Accepted(f.Accept(), "64 cells/1000 weight equality accepted");
    Accepted(f.Finish(), "64 cells/1000 weight equality finished");
    Check(JsonSerializer.Serialize(f.Player.Inventory, BusinessStore.Json) == inventory, "reserve is a predicate, no cell/weight/item deduction");
}
using (var f = new Fixture("maximum-minus-cell", exactMaximum))
{
    f.Capacity(63, 1000);
    Denied(f, () => f.Accept(), "starter_inventory_reserve", "64 required cells versus actual 63");
}
var exactWeight = Inputs.Catalog("weight-equality", "3;1000", "3;1000");
using (var f = new Fixture("weight-equality", exactWeight))
{
    Accepted(f.Accept(), "3;1000 sufficient under fixed 1000 profile");
    Accepted(f.Finish(), "3;1000 finish sufficient");
}
using (var f = new Fixture("weight-minus-one", exactWeight))
{
    f.Capacity(63, 999);
    Denied(f, () => f.Accept(), "starter_inventory_reserve", "weight one below configured 1000");
}
foreach (var pair in new[] { (Cells: 2, Weight: 50), (Cells: 3, Weight: 49), (Cells: 3, Weight: 50) })
{
    string name = "default-boundary-" + pair.Cells + "-" + pair.Weight;
    using var f = new Fixture(name, baselineCatalog);
    f.Capacity(pair.Cells, pair.Weight);
    if (pair.Cells < 3 || pair.Weight < 50) Denied(f, () => f.Accept(), "starter_inventory_reserve", name);
    else { Accepted(f.Accept(), name + " accept equality"); Accepted(f.Finish(), name + " finish equality"); }
}
var different = Inputs.Catalog("different-phases", "4;60", "1;35");
using (var f = new Fixture("different-phases", different))
{
    f.Capacity(3, 50); Denied(f, () => f.Accept(), "starter_inventory_reserve", "accept stricter than finish");
    f.Capacity(4, 60); Accepted(f.Accept(), "accept exact 4;60");
    f.Capacity(1, 35); Accepted(f.Finish(), "finish independently uses 1;35");
}
var finishBoundary = Inputs.Catalog("finish-boundary", "0;0", "3;50");
foreach (var pair in new[] { (Cells: 2, Weight: 50), (Cells: 3, Weight: 49), (Cells: 3, Weight: 50) })
{
    string name = "finish-boundary-" + pair.Cells + "-" + pair.Weight;
    using var f = new Fixture(name, finishBoundary); Accepted(f.Accept(), name + " acceptance");
    f.Capacity(pair.Cells, pair.Weight);
    if (pair.Cells < 3 || pair.Weight < 50) Denied(f, () => f.Finish(), "starter_inventory_reserve", name);
    else Accepted(f.Finish(), name + " equality");
}

// No item reward: zero/empty reserves do not reserve/consume storage or IDs.
foreach (string reserve in new[] { "0;0", "" })
{
    string name = reserve.Length == 0 ? "empty-reserve" : "zero-reserve";
    var c = Inputs.Catalog(name, reserve, reserve, finishActions: "");
    Check(c.Definitions[261].AcceptReserve == new TaskSpaceReserve(0, 0) &&
          c.Definitions[261].FinishReserve == new TaskSpaceReserve(0, 0), name + " actual parser 0;0");
    using var f = new Fixture(name, c); f.Capacity(0, 0, (long)int.MaxValue + 1);
    string inventory = JsonSerializer.Serialize(f.Player.Inventory, BusinessStore.Json);
    Accepted(f.Accept(), name + " no item acceptance on full/exhausted inventory");
    Accepted(f.Finish(), name + " no-reward finish on full/exhausted inventory");
    Check(f.ExperienceCalls == 0 && JsonSerializer.Serialize(f.Player.Inventory, BusinessStore.Json) == inventory,
        name + " no extra grant/experience/deduction/identity consumption");
}

// Preflight follows ordered SourceItem actions. Non-item effects before/between
// grants must not run when a later grant cannot fit or lacks an instance ID.
foreach (bool finish in new[] { false, true })
foreach (var scenario in new[]
{
    (Name: "single-full", Count: 1, Cells: 0, Weight: 1000, Id: 100L, Error: "starter_inventory_capacity"),
    (Name: "single-weight-low", Count: 1, Cells: 1, Weight: 34, Id: 100L, Error: "starter_inventory_capacity"),
    (Name: "single-exact", Count: 1, Cells: 1, Weight: 35, Id: 100L, Error: ""),
    (Name: "multi-cells-low", Count: 2, Cells: 1, Weight: 70, Id: 100L, Error: "starter_inventory_capacity"),
    (Name: "multi-weight-low", Count: 2, Cells: 2, Weight: 69, Id: 100L, Error: "starter_inventory_capacity"),
    (Name: "multi-exact", Count: 2, Cells: 2, Weight: 70, Id: 100L, Error: ""),
    (Name: "single-last-id", Count: 1, Cells: 2, Weight: 70, Id: (long)int.MaxValue, Error: ""),
    (Name: "single-id-exhausted", Count: 1, Cells: 2, Weight: 70, Id: (long)int.MaxValue + 1, Error: "starter_item_identity_exhausted"),
    (Name: "multi-one-id-left", Count: 2, Cells: 2, Weight: 70, Id: (long)int.MaxValue, Error: "starter_item_identity_exhausted"),
    (Name: "multi-two-ids-left", Count: 2, Cells: 2, Weight: 70, Id: (long)int.MaxValue - 1, Error: ""),
    (Name: "all-short-id-priority", Count: 1, Cells: 0, Weight: 0, Id: (long)int.MaxValue + 1, Error: "starter_item_identity_exhausted")
})
{
    string phase = finish ? "finish" : "accept", name = phase + "-" + scenario.Name;
    string actions = scenario.Count == 1 ? "243&245&244" : "243&245&244&657&1900001";
    var c = Inputs.Catalog(name, "0;0", "0;0", finish ? "241" : "241&" + actions,
        finish ? actions + "&964" : "", secondItem: scenario.Count == 2);
    var list = finish ? c.Definitions[261].Actions!.Finish : c.Definitions[261].Actions!.Accept;
    Check(list.Count(a => a.Kind == StarterStoryActionKind.SourceItem) == scenario.Count, name + " actual parsed SourceItem count");
    using var f = new Fixture(name, c);
    if (finish) Accepted(f.Accept(), name + " prerequisite acceptance");
    f.Capacity(scenario.Cells, scenario.Weight, scenario.Id);
    StarterStoryReply Operation() => finish ? f.Finish() : f.Accept();
    if (scenario.Error.Length != 0) Denied(f, Operation, scenario.Error, name);
    else
    {
        var sentinels = f.Player.Inventory.Items.ToDictionary(x => x.Key, x => JsonSerializer.Serialize(x.Value, BusinessStore.Json));
        int calls = f.ExperienceCalls;
        long cash = f.Store.State.Gameplay.Actors[1].Economy!.Cash!.Value, experience = f.Player.Experience;
        List<StarterStoryEffect> expectedEffects = finish
            ? [new("active-task-clear", 2968, 261, 0), new("active-task-clear", 2978, 0, 0),
               new("active-task-clear", 2988, 0, 0), new("active-task-clear", 2998, 0, 0),
               new("completion-bit-set", 261, 0, 4096)]
            : [new("completion-bit-clear", 261, 0, 0), new("active-task", 2968, 0, 261),
               new("task-variable-add", 241, 0, 1, "3359")];
        expectedEffects.Add(new("experience", 243, experience, experience + 10, StarterStoryPolicy.ExperiencePolicy));
        expectedEffects.Add(new("cash", 245, cash, cash + 50));
        expectedEffects.Add(new("item-grant", 244, 0, scenario.Id, list.Single(a => a.SourceId == 244).Text));
        if (scenario.Count == 2)
        {
            expectedEffects.Add(new("task-variable-set", 657, 0, 0, "3378"));
            expectedEffects.Add(new("item-grant", 1900001, 0, scenario.Id + 1, list.Single(a => a.SourceId == 1900001).Text));
        }
        if (finish) expectedEffects.Add(new("statistic", 964, 0, 1, "MainTask_New1B"));
        var reply = Operation(); Accepted(reply, name);
        Check(reply.Effects.SequenceEqual(expectedEffects), name + " entire effect sequence, values and source IDs exactly match configured order");
        Check(f.Store.State.Gameplay.Actors[1].Economy!.Cash == cash + 50 && f.Player.Experience == experience + 10,
            name + " exact Cash50 and Exp10, no extra award");
        Check(f.Player.Inventory.FreeCells == scenario.Cells - scenario.Count &&
            f.Player.Inventory.CurrentWeight == 1000 - scenario.Weight + scenario.Count * 35L &&
            f.Player.Inventory.NextInstanceId == scenario.Id + scenario.Count, name + " exact actual adapter capacity/ID consumption");
        Check(f.Player.Inventory.Items.Values.Count(i => i.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256) == scenario.Count,
            name + " exact instance grant count");
        Check(sentinels.All(x => JsonSerializer.Serialize(f.Player.Inventory.Items[x.Key], BusinessStore.Json) == x.Value), name + " no pre-existing item altered/deleted");
        Check(f.ExperienceCalls == calls + 1 && reply.Effects.Where(e => e.Kind == "item-grant").Select(e => e.SourceId)
            .SequenceEqual(scenario.Count == 1 ? new[] { 244 } : new[] { 244, 1900001 }), name + " effects retain configured action order");
    }
}

// Preserve b761 relative admission priorities, not a claim of the full original
// GS Lua admission order. The original Lua reserve check occurs earlier.
foreach (bool positiveReserve in new[] { false, true })
{
    string name = "accept-prerequisite-versus-capacity-" + positiveReserve;
    var c = Inputs.Catalog(name, positiveReserve ? "3;50" : "0;0", "0;0",
        acceptActions: "241&244", taskId: 262);
    using var f = new Fixture(name, c); f.Capacity(0, 1000);
    Denied(f, () => f.Accept(262), positiveReserve ? "starter_inventory_reserve" : "starter_prerequisite", name);
}
foreach (bool positiveReserve in new[] { false, true })
{
    string name = "finish-equipment-versus-capacity-" + positiveReserve;
    var c = Inputs.Catalog(name, "0;0", positiveReserve ? "3;50" : "0;0",
        finishActions: "243&244&964", finishConditions: "7000");
    using var f = new Fixture(name, c); Accepted(f.Accept(), name + " acceptance"); f.Capacity(0, 1000);
    Denied(f, () => f.Finish(), "starter_equipment_required", name);
}
foreach (bool positiveReserve in new[] { false, true })
{
    string name = "cash-overflow-versus-capacity-" + positiveReserve;
    var c = Inputs.Catalog(name, "0;0", positiveReserve ? "3;50" : "0;0", finishActions: "243&245&244&964");
    using var f = new Fixture(name, c); Accepted(f.Accept(), name + " acceptance"); f.Capacity(0, 1000);
    f.Store.State.Gameplay.Actors[1].Economy!.Cash = long.MaxValue - 49; f.PersistFixture();
    Denied(f, () => f.Finish(), positiveReserve ? "starter_inventory_reserve" : "starter_cash_overflow", name);
}

// Actual injectable API gates: initial saved=false blocks before staging;
// callback #2 changes owner/save gate just before durable handoff. These are
// synchronous fixture callbacks, not a claim of real host/TCP concurrency.
foreach (bool finish in new[] { false, true })
foreach (string gate in new[] { "initial-save-pending", "handoff-save-pending", "handoff-owner-revoked", "before-replace-io" })
{
    string name = (finish ? "finish-" : "accept-") + gate;
    var c = Inputs.Catalog(name, "0;0", "0;0", finish ? "241" : "241&243&245&244",
        finish ? "243&245&244&964" : "");
    using var f = new Fixture(name, c);
    if (finish) Accepted(f.Accept(), name + " acceptance");
    int authorizations = f.Authorizations;
    if (gate == "initial-save-pending") f.Saved = false;
    else if (gate == "handoff-save-pending") f.BeforeAuthorize = call => { if (call == authorizations + 2) f.Saved = false; };
    else if (gate == "handoff-owner-revoked") f.BeforeAuthorize = call => { if (call == authorizations + 2) f.Authenticated = false; };
    else f.FailBeforeReplace = true;
    StarterStoryReply Operation() => finish ? f.Finish() : f.Accept();
    string code = gate == "before-replace-io" ? "starter_save_failed" :
        gate == "handoff-owner-revoked" ? "fixture_owner_revoked" : "starter_existing_save_pending";
    Denied(f, Operation, code, name, saved: gate == "handoff-owner-revoked",
        stagedExperienceCalls: gate == "initial-save-pending" ? 0 : 1,
        replacementAttempts: gate == "before-replace-io" ? 1 : 0,
        commitAttempts: gate == "before-replace-io" ? 1 : 0);
    f.Saved = f.Authenticated = true; f.BeforeAuthorize = null; f.FailBeforeReplace = false;
    Accepted(Operation(), name + " retry after gate/failure restored");
    Check(f.Player.Inventory.Items.Count == 1 && f.Player.Experience == 10 &&
          f.Store.State.Gameplay.Actors[1].Economy!.Cash == 50, name + " retry grants exactly once");
}

// Original task262 reward route, rather than only a synthetic 261 item action.
var reward262 = Inputs.Catalog("original262", "0;0", "0;0", taskId: 262);
using (var f = new Fixture("original262", reward262))
{
    Accepted(f.Accept(), "original261 accept"); Accepted(f.Finish(), "original261 finish");
    Accepted(f.Accept(262), "original262 giver acceptance"); f.MoveTo("weapons"); f.Capacity(0, 1000);
    Denied(f, () => f.Finish(262, "weapons"), "starter_inventory_capacity", "original262 recipient full bag with zero reserve");
}
var noRewards = Inputs.Catalog("id-domain", "0;0", "0;0", finishActions: "");
foreach (long invalidId in new[] { (long)int.MaxValue + 2, long.MaxValue })
{
    using var f = new Fixture("invalid-id-" + invalidId, noRewards);
    f.Player.Inventory.NextInstanceId = invalidId; // Deliberately invalid in-memory fixture, never saved.
    Denied(f, () => f.Accept(), "starter_state_invalid", "invalid next-ID rejected before arithmetic: " + invalidId);
}

// Revisions/repeated commands, durable reopen and no regrant. Service has no
// network requestId; this deliberately does NOT claim TCP cache coverage.
var repeatCatalog = Inputs.Catalog("repeat", "0;0", "0;0", finishActions: "243&244&964");
string durableRoot, durableSnapshot, durableDisk;
using (var f = new Fixture("repeat", repeatCatalog))
{
    long acceptRevision = f.Player.Revision; Accepted(f.Accept(), "repeat initial accept");
    Denied(f, () => f.Accept(revision: acceptRevision), "starter_revision_stale", "same revision accept repeated");
    Denied(f, () => f.Accept(), "starter_task_already_accepted", "fresh revision accept repeated");
    long finishRevision = f.Player.Revision; Accepted(f.Finish(), "repeat initial finish");
    Denied(f, () => f.Finish(revision: finishRevision), "starter_revision_stale", "same revision finish repeated");
    Denied(f, () => f.Finish(), "starter_task_completed", "fresh revision finish repeated");
    Check(f.Commits == 2 && f.Player.Inventory.Items.Count == 1 && f.Player.Tasks[3359] == 1 && f.Player.Experience == 10,
        "exactly one acceptance, one completion, one reward");
    durableRoot = f.SaveRoot; durableSnapshot = f.Snapshot(); durableDisk = f.Disk();
}
using (var reopened = new BusinessStore(durableRoot))
{
    Check(JsonSerializer.Serialize(reopened.State, BusinessStore.Json) == durableSnapshot &&
          Inputs.Digest(File.ReadAllBytes(Path.Combine(durableRoot, "business-world.json"))) == durableDisk, "actual Store durable reopen preserves exact snapshot");
    int reopenedCommits = 0, reopenedWrites = 0;
    reopened.BeforeReplace = () => reopenedWrites++;
    var service = new StarterStoryService(reopened.State, repeatCatalog, Inputs.Navigation, _ => null,
        (proposal, publish) => { reopened.CommitStarterStory(proposal, publish); reopenedCommits++; }, () => true);
    var reply = service.Finish(new(1, 1, "reserveqa", 1), "yesou", 261, reopened.State.AdventurePlayers[1].Revision);
    Check(!reply.Accepted && reply.Code == "starter_task_completed" &&
          JsonSerializer.Serialize(reopened.State, BusinessStore.Json) == durableSnapshot, "reopened completed task cannot regrant");
    Check(reopenedCommits == 0 && reopenedWrites == 0 &&
          Inputs.Digest(File.ReadAllBytes(Path.Combine(durableRoot, "business-world.json"))) == durableDisk,
          "durable reopen replay leaves disk hash and commit/write counts unchanged");
}
Report("PASS_ORDINARY_STARTER_RESERVE_ACTUAL_SERVICE_NOT_TCP_OR_GUI");
