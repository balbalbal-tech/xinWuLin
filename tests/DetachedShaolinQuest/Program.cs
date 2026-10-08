using System.Collections.Immutable;
using System.Text.Json;
using Jianxia2.DetachedShaolinQuest;

if (args.Length != 2) throw new ArgumentException("Usage: tests <StarterStory/Resources/original> <exact quest.txt>");
var catalog = ShaolinSourceCatalog.Load(args[0], args[1]); var planner = new ShaolinRulePlanner(catalog);
int checks = 0;
void Check(bool value, string name) { checks++; if (!value) throw new Exception(name); }
void Throws(Action run, string message) { checks++; try { run(); } catch (Exception e) when (e.Message == message) { return; } throw new Exception("expected:" + message); }
var facts = new ShaolinFacts(10, 0, 1, 0, 10, 500, ImmutableDictionary<ItemIdentity, int>.Empty);
var initial = DetachedRuleState.CreateFixture() with { Tasks = DetachedRuleState.CreateFixture().Tasks.SetItem(3359, 20) };
QuestRequest Request(DetachedRuleState s, int task, QuestAction action, string key) => new(key, s.CharacterId, s.Generation, s.Revision,
    task, action, action == QuestAction.Accept ? catalog.Quests[task].FromNpc : catalog.Quests[task].ToNpc);
ShaolinPlan Pass(DetachedRuleState s, ShaolinFacts f, int task, QuestAction action, string key)
{
    var result = planner.Plan(s, f, Request(s, task, action, key)); Check(result.Accepted && !result.IsReplay && result.Plan is not null, "plan:" + key); return result.Plan!;
}
void Denied(DetachedRuleState s, ShaolinFacts f, QuestRequest r, string code)
{
    var before = ShaolinRulePlanner.Fingerprint(s, f); var result = planner.Plan(s, f, r);
    Check(!result.Accepted && !result.IsReplay && result.Plan is null && result.Code == code, "denial:" + code);
    Check(before == ShaolinRulePlanner.Fingerprint(s, f), "denial leaves input immutable");
}
Check(catalog.VerifiedFiles == 11 && catalog.Quests.Count == 12, "source closure");
Check(catalog.Porridge.Cells.ContainsKey("保留（数字）") && catalog.Porridge.Cells.ContainsKey("保留（数字）[column18]"), "duplicate original reserved columns retained");
Check(catalog.Porridge.Line == 6 && catalog.Porridge["重量"] == "2" && catalog.Porridge["最大叠加数量"] == "1", "porridge exact");
foreach (int level in new[] { 1, 9, 10, 100 }) foreach (int rebirth in new[] { 0, 1 })
foreach (bool done282 in new[] { false, true }) foreach (int sex in new[] { 1, 2 })
foreach (int route in new[] { 0, 1, 4, 99 }) foreach (long counter in new[] { 0L, 19L, 20L, 21L })
{
    var s = initial with { Tasks = initial.Tasks.SetItem(3359, counter).SetItem(3017, done282 ? ShaolinRulePlanner.CompletionMask(282) : 0) };
    var f = facts with { Level = level, RebirthCount = rebirth, Sex = sex, Route = route };
    bool expected = (rebirth * 100 + level >= 10 || done282) && route != 4 && sex == 1 && counter <= 20;
    Check(planner.SourceAccepts(s, f, 283) == expected, "finite283");
}
foreach (int route in ShaolinSourceCatalog.ValidRoutes) Check(!planner.SourceAccepts(initial, facts with { Route = route }, 283), "valid route excludes283");
Check(ShaolinRulePlanner.CompletionBit(283) == 4 && ShaolinRulePlanner.CompletionBit(300) == 21 && ShaolinRulePlanner.CompletionBit(302) == 23 && ShaolinRulePlanner.CompletionBit(310) == 31, "31bit packing");
var accept = Pass(initial, facts, 283, QuestAction.Accept, "accept283");
Check(accept.ProposedRules.Tasks[3359] == 21 && initial.Tasks[3359] == 20, "283sets21 immutable");
Check(accept.Operations.Where(o => o.Kind == RuleOperationKind.SourcePrize).Select(o => o.SourceId).SequenceEqual(new[] { 969, 1098 }), "283action order");
Check(planner.IsFresh(accept, initial, facts), "fresh");
var descending = initial with { Tasks = initial.Tasks.WithComparers(Comparer<int>.Create((a, b) => b.CompareTo(a))) };
Check(ShaolinRulePlanner.Fingerprint(descending, facts) == ShaolinRulePlanner.Fingerprint(initial, facts), "task map comparer canonicalization");
Check(planner.IsFresh(accept, descending, facts), "equal maps retain same valid plan");
Check(!planner.IsFresh(accept, initial with { Revision = 2 }, facts), "revision fence");
Check(!planner.IsFresh(accept, initial with { Generation = 2 }, facts), "generation fence");
Check(!planner.IsFresh(accept, initial, facts with { FreeCells = 9 }), "inventory fence");
Check(!planner.IsFresh(accept, initial, facts with { Route = 4 }), "actor fence");
Check(!planner.IsFresh(accept with { Operations = accept.Operations.RemoveAt(accept.Operations.Length - 1) }, initial, facts), "operation tamper");
Check(!planner.IsFresh(accept with { ProposedRules = accept.ProposedRules with { Tasks = accept.ProposedRules.Tasks.SetItem(3359, 999) } }, initial, facts), "projection tamper");
Check(!planner.IsFresh(accept with { PlanSha256 = new string('0', 64) }, initial, facts), "digest tamper");
var retry = planner.Plan(accept.ProposedRules, facts, accept.Request); Check(retry.Accepted && retry.IsReplay && retry.Plan is null, "replay gives zero obligations");
Denied(accept.ProposedRules, facts, accept.Request with { TaskId = 293 }, "request_id_conflict");
Denied(initial, facts, accept.Request with { CharacterId = 2 }, "owner_generation_mismatch");
Denied(initial, facts, accept.Request with { Generation = 2 }, "owner_generation_mismatch");
Denied(initial, facts, accept.Request with { ExpectedRevision = 2 }, "revision_stale");
Denied(initial, facts, accept.Request with { NpcName = "玄慈" }, "source_npc_mismatch");
Denied(initial, facts, accept.Request with { Action = (QuestAction)99 }, "request_invalid");
Denied(initial, facts with { FreeCells = 2 }, accept.Request, "source_room_weight");
Denied(initial, facts with { RemainingWeight = 49 }, accept.Request, "source_room_weight");
Denied(initial, facts with { Sex = 2 }, accept.Request, "source_accept_condition");
Denied(initial, facts with { Level = 9 }, accept.Request, "source_accept_condition");
var lowCompleted = initial with { Tasks = initial.Tasks.SetItem(3017, ShaolinRulePlanner.CompletionMask(282)) };
Pass(lowCompleted, facts with { Level = 9 }, 283, QuestAction.Accept, "source-level9-completed282");
var filled = initial with { Tasks = initial.Tasks.SetItems(Enumerable.Range(2968, 10).Select((slot, n) => new KeyValuePair<int, long>(slot, 600 + n))) };
Denied(filled, facts, Request(filled, 283, QuestAction.Accept, "full"), "task_slots_full");
var dirty = initial with { Tasks = initial.Tasks.SetItem(2978, 1) };
Denied(dirty, facts, Request(dirty, 283, QuestAction.Accept, "dirty"), "slot_auxiliary_dirty");
Denied(accept.ProposedRules, facts, Request(accept.ProposedRules, 283, QuestAction.Accept, "duplicate"), "already_active");
var finished283 = Pass(accept.ProposedRules, facts, 283, QuestAction.Finish, "finish283");
var prizes283 = finished283.Operations.Where(o => o.Kind == RuleOperationKind.SourcePrize).ToArray();
Check(prizes283.Select(o => o.SourceId).SequenceEqual(new[] { 251, 783 }), "283exp thenfaction");
Check(prizes283[0].Arguments[0] == "500" && prizes283[1].Arguments[0] == "SetPlayerFaction(1)", "283literal effects");
Check(ShaolinRulePlanner.Completed(finished283.ProposedRules, 283) && finished283.ProposedRules.Tasks[2968] == 0, "283 completion projection");
Denied(finished283.ProposedRules, facts, Request(finished283.ProposedRules, 283, QuestAction.Accept, "repeat283"), "already_complete");

var chain = finished283.ProposedRules;
foreach (int task in Enumerable.Range(293, 8))
{
    if (task > 293)
    {
        var missingPrevious = chain with { Tasks = chain.Tasks.SetItem(3017, chain.Tasks[3017] & ~ShaolinRulePlanner.CompletionMask(task - 1)) };
        Denied(missingPrevious, facts, Request(missingPrevious, task, QuestAction.Accept, "no-prev" + task), "source_accept_condition");
    }
    var take = Pass(chain, facts, task, QuestAction.Accept, "accept" + task);
    Check(take.ProposedRules.Tasks[3360] == task - 292, "3360 step" + task);
    var localFacts = facts;
    if (task is 297 or 298)
    {
        var item = task == 297 ? new ItemIdentity(1, 1, 1) : new ItemIdentity(2, 0, 5); int count = task == 297 ? 3 : 1;
        Denied(take.ProposedRules, facts, Request(take.ProposedRules, task, QuestAction.Finish, "missing" + task), "finish_items_missing");
        localFacts = facts with { ItemCounts = facts.ItemCounts.Add(item, count) };
        Denied(take.ProposedRules, localFacts with { FreeCells = 2 }, Request(take.ProposedRules, task, QuestAction.Finish, "full" + task), "source_room_weight");
    }
    var finish = Pass(take.ProposedRules, localFacts, task, QuestAction.Finish, "finish" + task);
    if (task is 297 or 298)
    {
        Check(finish.Operations[0].Kind == RuleOperationKind.ConsumeItem, "consumption before completion and rewards");
        Check(finish.Operations[0].Arguments[3] == (task == 297 ? "3" : "1"), "exact consume count");
        Check(finish.Operations.Where(o => o.Kind == RuleOperationKind.SourcePrize).Select(o => o.SourceId).SequenceEqual(task == 297 ? new[] { 246, 704 } : new[] { 246 }), "porridge source chain");
    }
    Check(finish.Operations.Any(o => o.Kind == RuleOperationKind.SourcePrize && o.SourceId == 246 && o.Arguments[0] == "20"), "source20exp");
    if (task == 299) Check(finish.Operations.Last().SourceId == 258 && finish.Operations.Last().Arguments[0] == "2,96,80,1", "299 original outfitbag obligation");
    chain = finish.ProposedRules;
}
Check(chain.Tasks[3360] == 8 && ShaolinRulePlanner.Completed(chain, 300), "eight accepts complete");
foreach (int branch in new[] { 301, 302, 303 })
{
    var take = Pass(chain, facts, branch, QuestAction.Accept, "choose" + branch);
    Check(take.ProposedRules.Tasks[3360] == 9, "branch8to9");
    foreach (int other in new[] { 301, 302, 303 }.Where(id => id != branch))
    {
        Denied(take.ProposedRules, facts, Request(chain, other, QuestAction.Accept, "stale" + other), "revision_stale");
        Denied(take.ProposedRules, facts, Request(take.ProposedRules, other, QuestAction.Accept, "competing" + other), "source_accept_condition");
    }
    var finish = Pass(take.ProposedRules, facts, branch, QuestAction.Finish, "finish" + branch);
    Check(finish.ProposedRules.Tasks[3360] == 9, "turnin keeps9");
    var bad8 = take.ProposedRules with { Tasks = take.ProposedRules.Tasks.SetItem(3360, 8) };
    Denied(bad8, facts, Request(bad8, branch, QuestAction.Finish, "bad8" + branch), "accepted_route_counter_invalid");
    if (branch == 302)
    {
        var ordered = finish.Operations.Where(o => o.Kind == RuleOperationKind.SourcePrize).ToArray();
        Check(ordered.Select(o => o.SourceId).SequenceEqual(new[] { 261, 981, 761, 793, 794, 782, 851 }), "all seven302 prizes");
        Check(ordered.Select(o => o.Arguments[0]).SequenceEqual(new[] { "0,0,10001,1,1,-1,-1,-1,-1,-1,-1", "MainTask_MenPai4E", "SetPlayerRoute(4)", "LearnSkill(33)", "LearnSkill(34)", "ResetProperty()", "2,96,105,1" }), "302 preserve raw arguments");
        Check(!ordered.Any(o => o.Name is "Exp" or "Money"), "302 no invented exp or fee");
        var finishReplay = planner.Plan(finish.ProposedRules, facts, finish.Request); Check(finishReplay.Accepted && finishReplay.IsReplay && finishReplay.Plan is null, "302 no duplicate effect issuance");
    }
}
// Unrelated source bits/auxiliary data must survive; this module never zeroes an
// entire completion word when setting one task's31-bit packed position.
var unrelated = initial with { Tasks = initial.Tasks.SetItem(3017, ShaolinRulePlanner.CompletionMask(310)).SetItem(2969, 700).SetItem(2979, 123) };
var keep = Pass(unrelated, facts, 283, QuestAction.Accept, "unrelated");
Check(ShaolinRulePlanner.Completed(keep.ProposedRules, 310) && keep.ProposedRules.Tasks[2979] == 123, "preserve unrelated state");
var exhausted = initial with { Revision = long.MaxValue };
Denied(exhausted, facts, Request(exhausted, 283, QuestAction.Accept, "overflow"), "revision_exhausted");
// Bounded abstract receipt journal: fresh24th is valid; fresh25th rejects;
// exact replay at capacity still returns no obligations. These synthetic receipts
// exercise shape/capacity guards, not authenticated production cold-save history.
var cap23 = initial with { Revision = 24, Receipts = Enumerable.Range(1, 23).Select(n => new RuleReceipt(
    new QuestRequest("synthetic" + n, initial.CharacterId, initial.Generation, n, 283, QuestAction.Accept, "野叟"),
    new string('0', 64), new string('1', 64))).ToImmutableArray() };
var lastRoom = Pass(cap23, facts, 283, QuestAction.Accept, "capacity24");
Check(lastRoom.ProposedRules.Receipts.Length == 24 && ShaolinRulePlanner.Fingerprint(lastRoom.ProposedRules, facts).Length == 64, "24receipt proposal is valid");
Denied(lastRoom.ProposedRules, facts, Request(lastRoom.ProposedRules, 283, QuestAction.Finish, "capacity25"), "receipt_capacity");
var fullReplay = planner.Plan(lastRoom.ProposedRules, facts, lastRoom.Request);
Check(fullReplay.Accepted && fullReplay.IsReplay && fullReplay.Plan is null, "replay at capacity");
var negativeAux = initial with { Tasks = initial.Tasks.SetItem(2978, -1) };
Throws(() => ShaolinRulePlanner.Fingerprint(negativeAux, facts), "detached_rule_schema");
var overflowAux = initial with { Tasks = initial.Tasks.SetItem(2978, (long)int.MaxValue + 1) };
Throws(() => ShaolinRulePlanner.Fingerprint(overflowAux, facts), "detached_rule_schema");
var badChronology = cap23 with { Receipts = cap23.Receipts.SetItem(1, cap23.Receipts[1] with { Request = cap23.Receipts[1].Request with { ExpectedRevision = 1 } }) };
Throws(() => ShaolinRulePlanner.Fingerprint(badChronology, facts), "detached_rule_history");
Throws(() => ShaolinRulePlanner.Fingerprint(initial with { Tasks = initial.Tasks.Remove(2978) }, facts), "detached_rule_schema");
Throws(() => ShaolinRulePlanner.Fingerprint(initial with { Tasks = initial.Tasks.Add(9999, 0) }, facts), "detached_rule_schema");
Throws(() => ShaolinRulePlanner.Fingerprint(initial with { Tasks = initial.Tasks.SetItem(2968, 700).SetItem(2969, 700) }, facts), "detached_rule_history");
var duplicateReceipt = cap23 with { Receipts = cap23.Receipts.SetItem(1, cap23.Receipts[1] with { Request = cap23.Receipts[1].Request with { RequestId = cap23.Receipts[0].Request.RequestId } }) };
Throws(() => ShaolinRulePlanner.Fingerprint(duplicateReceipt, facts), "detached_rule_history");
var maxCounter = finished283.ProposedRules with { Tasks = finished283.ProposedRules.Tasks.SetItem(3360, int.MaxValue) };
Denied(maxCounter, facts, Request(maxCounter, 293, QuestAction.Accept, "countermax"), "task_counter_exhausted");
Throws(() => ShaolinRulePlanner.Fingerprint(initial with { Tasks = initial.Tasks.SetItem(3360, -1) }, facts), "detached_rule_schema");
Throws(() => ShaolinRulePlanner.Fingerprint(initial with { Tasks = initial.Tasks.SetItem(3360, (long)int.MaxValue + 1) }, facts), "detached_rule_schema");
Throws(ShaolinRulePlanner.RequireProductionAdmission, "shaolin_production_admission_closed");
// Same-length original-byte corruption is rejected before source row extraction.
string corrupt = Path.Combine(Path.GetTempPath(), "shaolin-quest-corrupt-" + Guid.NewGuid().ToString("N"));
try
{
    byte[] original = File.ReadAllBytes(args[1]); original[100] ^= 1; File.WriteAllBytes(corrupt, original);
    Throws(() => ShaolinSourceCatalog.Load(args[0], corrupt), "shaolin_source_sha256");
    File.WriteAllBytes(corrupt, original[..^1]);
    Throws(() => ShaolinSourceCatalog.Load(args[0], corrupt), "shaolin_source_length");
}
finally { if (File.Exists(corrupt)) File.Delete(corrupt); }
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS_DETACHED_ONLY", checks, verifiedSources = catalog.VerifiedFiles, productionAdmission = false, actualRewardIssuance = false, coldSaveTests = "NOT_RUN", hostTests = "NOT_RUN", originalGsExecuted = false }));
