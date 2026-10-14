using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;

if (args.Length != 1) throw new ArgumentException("Pass the frozen CASES_EXPECTED.json path");
const string FrozenSourceSha256 = "4e4986666c43f59ad8b32d5bec07b72a7b0cbc1e76ed9be4e03fe19fcda59c16";
string[] frozenSourceIds =
[
    "C00_even_initial_no_sample", "C01_odd_select_first", "C02_even_middle_no_sample",
    "C03_last_select_self_then_wrap", "C04_worldA_minus1_skip", "C05_worldB_minus1_skip",
    "C06_inactive_skip", "C07_tail_activation18_decay", "C08_tail_activation1_decay",
    "C09_hidden_candidate_no_replacement", "C10_dead_with_positive_counter_suppress",
    "C11_dead_zero_counters_allowed", "C12_player_bypasses_corpse_filter",
    "C13_builder_state10_suppress", "C14_unattached_no_recipient",
    "C15_negative_link_nonself_filtered", "C16_negative_link_self_still_intent",
    "C17_flag4_nonself_filtered", "C18_flag4_self_still_intent",
    "C19_filtered_nodes_consume_budget100", "C20_type6_budget1024",
    "C21_empty_main_chain_tail_zero", "C22_repeat_same_frame_no_dedup",
    "C23_world_minus2_not_minus1_enters"
];
byte[] sourceBytes = File.ReadAllBytes(args[0]);
Check(Convert.ToHexString(SHA256.HashData(sourceBytes)).ToLowerInvariant() == FrozenSourceSha256,
    "Frozen fixture hash mismatch; editable manifests cannot override this code pin");
using var json = JsonDocument.Parse(sourceBytes);
var frozenRows = json.RootElement.GetProperty("cases").EnumerateArray().ToArray();
Check(frozenRows.Length == 24 && frozenRows.Select(x => x.GetProperty("id").GetString()).SequenceEqual(frozenSourceIds),
    "Exactly24 frozen source IDs in original order are required");
int cases = 0, extra = 0;
var reports = new List<object>();
foreach (var test in json.RootElement.GetProperty("cases").EnumerateArray())
{
    string id = test.GetProperty("id").GetString()!;
    var input = test.GetProperty("input");
    var expected = test.GetProperty("expected");
    var subjectList = new List<StableSourceSubject>();
    foreach (var node in input.GetProperty("subjects").EnumerateArray())
    {
        var state = new SourceSubjectState(B(node, "player") ? 0x200 : 0,
            B(node, "hidden") ? 2 : 0, I(node, "corpse_a"), I(node, "corpse_b"),
            I(node, "builder_state"), new(100, 200, 3, I(node, "action"), 90));
        subjectList.Add(new((uint)I(node, "id"), I(node, "type"), () => state));
    }
    var receivers = input.GetProperty("receivers").EnumerateArray().Where(x => B(x, "attached"))
        .Select(x => new SourceReceiver(I(x, "player_index"), (uint)I(x, "npc_id"), I(x, "link"), B(x, "flag4")));
    var sampler = new StableCurrentRegionSampler(0, I(input, "world_a"), I(input, "world_b"),
        I(input, "activation"), I(input, "cursor"), subjectList, receivers);
    // Unit fixture input only. The real-core integration below checks the
    // factory with a result obtained by KCoreServerShell itself.
    var accepted = AcceptedCoreFrame.From(new(true, I(input, "frame")), 0);
    var trace = new List<string>();
    var result = sampler.Visit(accepted,
        e => trace.Add($"sample:{e.SourceNpcId}:{e.RecipientPlayerIndex}"),
        (s, _) => trace.Add($"update:{s.SourceNpcId}"));
    Check(result.CursorBefore == I(input, "cursor"), id + ":cursor before");
    Check(result.CursorAfter == I(expected, "cursor_after"), id + ":cursor");
    Check(result.ActivationAfter == I(expected, "activation_after"), id + ":activation");
    Check(result.RegionVisited == B(expected, "region_visited"), id + ":visited");
    var eEvents = expected.GetProperty("events").EnumerateArray().ToArray();
    Check(result.Samples.Count == eEvents.Length, id + ":sample count");
    for (int i = 0; i < eEvents.Length; i++)
    {
        var e = eEvents[i]; var a = result.Samples[i];
        Check(a.SourceNpcId == (uint)I(e, "object_id") && a.RecipientPlayerIndex == I(e, "recipient_player_index") &&
            a.RecipientLink == I(e, "recipient_link"), id + ":sample value");
        int expectedAction = input.GetProperty("subjects").EnumerateArray().Single(n => (uint)I(n, "id") == a.SourceNpcId).GetProperty("action").GetInt32();
        Check(a.SourceLogicFrame == I(input, "frame") && a.SourceRegionIndex == 0 &&
            a.Sample == new ObjectSampleState(100, 200, 3, expectedAction, 90), id + ":complete sample fields");
        Check(trace.IndexOf($"sample:{a.SourceNpcId}:{a.RecipientPlayerIndex}") < trace.IndexOf($"update:{a.SourceNpcId}"), id + ":sample before update");
    }
    Check(result.NpcUpdateOrder.SequenceEqual(expected.GetProperty("npc_update_order").EnumerateArray().Select(x => x.GetUInt32())), id + ":update order");
    reports.Add(new { id, status = "PASS_CSHARP_CANDIDATE", result, trace }); cases++;
}

SourceSubjectState live = new(0, 0, 0, 0, 0, new(10, 20, 0, 0, 100));
StableSourceSubject One() => new(101, 5, () => live);
StableCurrentRegionSampler Make(int cursor = 1) => new(0, 1, 1, 19, cursor,
    new[] { One() }, new[] { new SourceReceiver(1, 102, 7, false) });
var frame = AcceptedCoreFrame.From(new(true, 1), 0);
// Subject update changes position; semantic sample must retain old position.
var positions = Make();
var positionResult = positions.Visit(frame, _ => { }, (_, _) => live = live with { Sample = live.Sample with { NativeX = 99 } });
Check(positionResult.Samples.Single().Sample.NativeX == 10 && live.Sample.NativeX == 99, "preupdate snapshot"); extra++;
// Exact repeated frame is not a dedup key: c0 -> c1 -> c0 on the same event.
var duplicateFrame = Make(0);
Check(duplicateFrame.Visit(frame, _ => { }, (_, _) => { }).Samples.Count == 0, "sameframe first");
Check(duplicateFrame.Visit(frame, _ => { }, (_, _) => { }).Samples.Count == 1, "sameframe second"); extra++;
// Attach/detach current-region part preserves shared cursor.
var attached = new StableCurrentRegionSampler(0, 1, 1, 0, 1, new[] { One() });
Check(attached.TryAttachReceiver(new(1, 102, 7, false)), "attach");
Check(attached.ActivationValue == 19 && attached.SharedCursor == 1, "attach activation/cursor");
Check(!attached.TryAttachReceiver(new(1, 102, 7, false)), "duplicate attach rejects");
Check(!attached.TryAttachReceiver(new(0, 102, 7, false)), "index0 rejects");
Check(!attached.TryAttachReceiver(new(1800, 102, 7, false)), "index1800 rejects");
Check(!attached.TryAttachReceiver(new(2, 102, 7, false), alreadyLinkedElsewhere: true), "foreign link rejects");
Check(attached.TryDetachReceiver(1) && attached.ActivationValue == 18 && attached.SharedCursor == 1, "detach"); extra++;
// Explicit unsupported domains fail instead of silently approximation.
Throws<NotSupportedException>(() => new StableSourceSubject(1, 4, () => live), "type4");
Throws<NotSupportedException>(() => new StableSourceSubject(1, 14, () => live), "type14");
Throws<NotSupportedException>(() => new StableCurrentRegionSampler(0, 1, 1, -1, 0, new[] { One() }), "negative activation");
Throws<NotSupportedException>(() => new StableCurrentRegionSampler(0, 1, 1, 19, 0, new[] { One() }, hasNeighborReceivers: true), "neighbors");
Throws<NotSupportedException>(() => new StableCurrentRegionSampler(0, 1, 1, 19, 0, new[] { One() }, hasAuxiliaryReceivers: true), "auxiliary");
Throws<NotSupportedException>(() => new StableCurrentRegionSampler(0, 1, 1, 19, 0, new[] { One() }, hasOtherRegionStages: true), "nonempty omitted stages");
Throws<ArgumentOutOfRangeException>(() => new StableCurrentRegionSampler(0, 1, 1, 19, 2, new[] { One() }), "cursor");
var expires = new StableCurrentRegionSampler(0, 1, 1, 19, 1,
    new[] { new StableSourceSubject(101, 5, () => live with { ExpiryFrame1840 = 999 }) });
Throws<NotSupportedException>(() => expires.Visit(frame, _ => { }, (_, _) => { }), "expiry"); extra += 8;
var reentry = Make();
Throws<InvalidOperationException>(() => reentry.Visit(frame, _ => reentry.Visit(frame, _ => { }, (_, _) => { }), (_, _) => { }), "reentry");
var membership = Make();
Throws<InvalidOperationException>(() => membership.Visit(frame, _ => membership.TryDetachReceiver(1), (_, _) => { }), "membership during visit"); extra += 2;
// Real lifecycle composition: empty existing world update collection avoids
// double updating the same source NPC in the old RegionLoop and this slice.
var clock = new FakeClock();
var core = new KCoreServerShell(clock, new KSubWorldSet(Array.Empty<WorldLoop>()));
core.Init();
var realFirst = core.Breathe();
Check(realFirst.Advanced && realFirst.Frame == 1, "real accepted frame");
var firstAccepted = AcceptedCoreFrame.From(realFirst, clock.ElapsedMilliseconds);
var integrated = Make(); var integratedTrace = new List<string>(); int npcUpdates = 0;
integrated.Visit(firstAccepted, _ => integratedTrace.Add("sample"), (_, _) => { npcUpdates++; integratedTrace.Add("update"); });
Check(npcUpdates == 1 && integratedTrace.SequenceEqual(new[] { "sample", "update" }), "real accepted ordering and one update");
var rejected = core.Breathe();
Check(!rejected.Advanced, "real rejected gate");
Throws<ArgumentException>(() => AcceptedCoreFrame.From(rejected, clock.ElapsedMilliseconds), "rejected core result");
Check(npcUpdates == 1, "rejected frame did not update");
clock.ElapsedMilliseconds = 56;
var second = core.Breathe();
Check(second.Advanced && second.Frame == 2, "real second accepted");
integrated.Visit(AcceptedCoreFrame.From(second, clock.ElapsedMilliseconds), _ => integratedTrace.Add("sample"), (_, _) => npcUpdates++);
Check(npcUpdates == 2, "one update per supplied real frame"); extra++;
// NEW boundary tests, separate from the immutable24 source fixtures.
var boundaryReports = new List<string>();
SourceSubjectState later = new(0, 0, 0, 0, 0, new(31, 41, 0, 0, 100));
var laterSelection = new StableCurrentRegionSampler(0, 1, 1, 19, 3,
    new[] { One(), new StableSourceSubject(103, 5, () => later) }, new[] { new SourceReceiver(1, 999, 7, false) });
var laterResult = laterSelection.Visit(frame, _ => { }, (s, _) =>
{ if (s.SourceNpcId == 101) later = later with { Sample = later.Sample with { NativeX = 73 } }; });
Check(laterResult.Samples.Single().SourceNpcId == 103 && laterResult.Samples.Single().Sample.NativeX == 73,
    "Earlier NPC callback updates later subject before its selected source read; no full-list presnapshot");
boundaryReports.Add("PASS_NEW_BOUNDARY_EARLIER_CALLBACK_CHANGES_LATER_SELECTED_STATE"); extra++;
var appendReceiver = Make();
Check(appendReceiver.TryAttachReceiver(new(2, 999, 8, false)) && appendReceiver.ActivationValue == 20,
    "Attach activation19 to20");
var appendResult = appendReceiver.Visit(frame, _ => { }, (_, _) => { });
Check(appendResult.Samples.Select(e => e.RecipientPlayerIndex).SequenceEqual(new[] { 1, 2 }), "Append receiver preserves tail order");
boundaryReports.Add("PASS_NEW_BOUNDARY_ATTACH19_TO20_AND_RECEIVER_TAIL_ORDER"); extra++;
var callbackFailure = Make(); var prefix = new List<string>();
Throws<ApplicationException>(() => callbackFailure.Visit(frame, _ =>
{ prefix.Add("sample"); throw new ApplicationException("fixture callback failure"); }, (_, _) => prefix.Add("update")), "Callback failure propagation");
Check(prefix.SequenceEqual(new[] { "sample" }) && callbackFailure.SharedCursor == 1 && callbackFailure.ActivationValue == 19,
    "Callback exception leaves emitted prefix but not tail cursor/activation mutation");
Check(callbackFailure.TryUpdateReceiver(new(1, 102, 7, false)), "Callback exception resets visit/reentry guard");
var afterFailure = callbackFailure.Visit(frame, _ => { }, (_, _) => { });
Check(afterFailure.Samples.Count == 1, "Explicit caller retry after exception is possible, not automatic source retry");
boundaryReports.Add("PASS_NEW_BOUNDARY_CALLBACK_EXCEPTION_PREFIX_TAIL_UNCHANGED_GUARD_RESET"); extra++;
// Supplemental source-boundary tests; frozen24 fixtures remain untouched.
// C20 only distinguishes >100. These pin the exact type6 budget1024 and
// consumption by filtered receiver nodes (64a61d/6d158f).
var supplementalSourceReports = new List<string>();
SourceReceiver[] boundaryReceivers = Enumerable.Range(1, 1025)
    .Select(i => new SourceReceiver(i, (uint)(2000 + i), i + 10, i < 1024)).ToArray();
var exact1024 = new StableCurrentRegionSampler(0, 1, 1, 19, 1,
    new[] { new StableSourceSubject(101, 6, () => live) }, boundaryReceivers);
var exactResult = exact1024.Visit(frame, _ => { }, (_, _) => { });
Check(exactResult.Samples.Count == 1 && exactResult.Samples[0].RecipientPlayerIndex == 1024,
    "Type6 filtered1023 consumes budget and only receiver1024 is emitted, not1025");
var ordinary100 = new StableCurrentRegionSampler(0, 1, 1, 19, 1,
    new[] { new StableSourceSubject(101, 5, () => live) }, boundaryReceivers);
Check(ordinary100.Visit(frame, _ => { }, (_, _) => { }).Samples.Count == 0,
    "Ordinary budget100 cannot reach eligible receiver1024");
var eligible1025 = new StableCurrentRegionSampler(0, 1, 1, 19, 1,
    new[] { new StableSourceSubject(101, 6, () => live) }, boundaryReceivers.Select(r => r with { Flag4 = false }));
var eligibleResult = eligible1025.Visit(frame, _ => { }, (_, _) => { });
Check(eligibleResult.Samples.Count == 1024 && eligibleResult.Samples[0].RecipientPlayerIndex == 1 &&
    eligibleResult.Samples[^1].RecipientPlayerIndex == 1024, "Exactly1024 of1025 eligible nodes emit");
supplementalSourceReports.Add("PASS_SOURCE_EXACT1024_BUDGET_FILTERED_AND_ELIGIBLE_BOUNDARIES"); extra++;
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS_CANDIDATE_TESTS_ONLY", cases, extra,
    sourceFixtureSha256 = FrozenSourceSha256, sourceCases = reports, newBoundaryTests = boundaryReports, supplementalSourceTests = supplementalSourceReports,
    originalGsExecuted = false, cpuEmulationUsed = false, hostOrMobileWireExecuted = false }, new JsonSerializerOptions { WriteIndented = true }));

static int I(JsonElement element, string key) => element.GetProperty(key).GetInt32();
static bool B(JsonElement element, string key) => element.GetProperty(key).GetBoolean();
static void Check(bool condition, string label) { if (!condition) throw new InvalidOperationException(label); }
static void Throws<T>(Action action, string label) where T : Exception
{ try { action(); } catch (T) { return; } throw new InvalidOperationException("Expected " + typeof(T).Name + ":" + label); }
sealed class FakeClock : IFrameClock
{
    public long ElapsedMilliseconds { get; set; }
    public long WallClockSeconds => 0;
}
