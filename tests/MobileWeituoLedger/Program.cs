using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

// A private-proposal/replay fixture, not live world/contact or TCP evidence.
// Input is a separately captured valid L2 practice save; it is never modified.
if (args.Length != 2) throw new ArgumentException("existing practice save JSON; fresh output directory");
string output = Path.GetFullPath(args[1]);
if (Directory.Exists(output)) throw new IOException("fresh output required");
Directory.CreateDirectory(output);
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label)
{
    try { action(); } catch (Exception e) when (e is InvalidOperationException or InvalidDataException or NotSupportedException or OverflowException)
    { Check(true, label); return; }
    throw new Exception("accepted: " + label);
}
T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
var proposal = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(args[0]), BusinessStore.Json)!;
BusinessStore.Validate(proposal);
uint id = proposal.MobileMetricRecords.Single(p => p.Value.PracticeSkill is not null).Key;
int generation = checked((int)proposal.MobileMetricRecords[id].CharacterGeneration);
StoredMobilePracticeSkill Skill() => proposal.MobileMetricRecords[id].PracticeSkill!;
Check(Skill().WeituoLearning is null && Skill().WenshuLearning is null && Skill().Casts.All(c => c.Status != "pending"), "unmodified valid input is idle and has no missile lessons");
string original = MobilePracticeSkillPolicy.PracticeHash(Skill());
long now = Math.Max(Skill().Learning.LearnedMs, Skill().Casts.Select(c => Math.Max(c.CooldownUntilMs, c.Impacts.Select(i => i.ResolvedMs).DefaultIfEmpty(0).Max())).DefaultIfEmpty(0).Max()) + 5000;
using var store = new BusinessStore(Path.Combine(output, "empty-owner"));
store.ConfigureMobileGrowth(true); store.ConfigureMobilePractice(true);
var contact = new MobilePracticeSupplyContact("declared-fixture-contact", 24849, 1);
var before = Skill();
var learned = store.StageMobilePracticeWeituoLearn(proposal, id, generation, "weituo-lesson", now, contact, 0x12345678);
Check(learned.SkillId == 38 && learned.SkillLevel == 1 && learned.SourceSha256 == MobilePracticeSkillPolicy.WeituoSourceSha256, "exact source-pinned Weituo learning proposal");
Check(MobilePracticeSkillPolicy.PracticeHash(learned.Prefix) == original && Skill().Gas == before.Gas && Skill().ProbabilitySeed == before.ProbabilitySeed && Skill().ByteSeed == before.ByteSeed && Skill().SelectionSeed == before.SelectionSeed, "learning preserves complete prefix and every existing resource/RNG owner");
Check(Skill().WeituoSelectionSeed == 0x12345678 && store.State.MobileMetricRecords.Count == 0, "new independent selector exists only in private proposal");
Check(store.StageMobilePracticeWeituoLearn(proposal, id, generation, "weituo-lesson", now, contact, 3) == learned, "idempotent lesson cannot reset selector");
Reject(() => store.StageMobilePracticeWeituoLearn(Clone(proposal), id, generation, "other-lesson", now, contact, 3), "different lesson operation rejected");
store.StageMobilePracticeWenshuLearn(proposal, id, generation, "wenshu-after-weituo", ++now, contact, 0x87654321);
if (Skill().SecondLearning is null) store.StageMobilePracticeSecondLearn(proposal, id, generation, "jiaye-after-weituo", ++now, contact);
if (Skill().FuhuLearning is null) store.StageMobilePracticeFuhuLearn(proposal, id, generation, "fuhu-after-weituo", ++now, contact);
Check(Skill().WeituoLearning is not null && Skill().WenshuLearning is not null && Skill().SecondLearning is not null && Skill().FuhuLearning is not null, "all four optional lessons validate together");
Check(Skill().WeituoSelectionSeed == 0x12345678 && Skill().SelectionSeed == 0x87654321, "second missile lesson does not reset first selector");
MobilePracticeSkillPolicy.Validate(proposal);
var target = new MobilePracticeTargetStamp("declared-fixture-world", 28735, 1, 1, 144, 144, 9);
var origin = new MobileWenshuOrigin(8, 1, 100 << 5, 100 << 5);
MobileWenshuAllocation[] Allocate(int root, int stage, long seq) => Enumerable.Range(0, stage == 0 ? 2 : 1).Select(i =>
{
    var a = MobilePracticeMissileSource.Allocation(root, stage, i);
    return new MobileWenshuAllocation(new(stage, i, seq * 10 + stage * 2 + i + 1), a.Prototype, a.DelayFrames, a.LifeFrames);
}).ToArray();
MobileWenshuCell[] Cells(int width, MobilePracticeTargetStamp? live) => Enumerable.Range(0, width * width).Select(i =>
    new MobileWenshuCell(100 - width / 2 + i / width, 100 - width / 2 + i % width,
        live is not null && i == width * width / 2 ? new[] { live } : Array.Empty<MobilePracticeTargetStamp>())).ToArray();
void RunRoot(int rootSkill)
{
    now += 3000;
    int gas = Skill().Gas; uint otherSelection = rootSkill == 38 ? Skill().SelectionSeed!.Value : Skill().WeituoSelectionSeed!.Value;
    long start = 100; int hp = 144; long revision = 1;
    var root = store.StageMobilePracticeRoot(proposal, id, generation, "root-" + rootSkill, now, target, rootSkill);
    Check(root.RootSkill == rootSkill && root.GasAfter == gas - 2 && root.Impacts.Count == 0, "source root stages once with gas2 " + rootSkill);
    root = store.StageMobileWenshuDispatch(proposal, id, generation, root.Sequence, now, start, 0, origin, Allocate(rootSkill, 0, root.Sequence), target);
    for (long frame = start; frame <= start + 30 && root.Status == "pending"; frame++)
    {
        long tick = now + frame - start;
        if (frame == start + MobilePracticeMissileSource.NextWait(rootSkill))
            root = store.StageMobileWenshuDispatch(proposal, id, generation, root.Sequence, tick, frame, 1, origin, Allocate(rootSkill, 1, root.Sequence), target with { Hp = Math.Max(1, hp), Revision = revision });
        foreach (var dispatch in root.MissileLedger!.Events.Where(e => e.Kind == "dispatch").ToArray())
        foreach (var allocation in dispatch.Allocations!)
        {
            var events = root.MissileLedger!.Events;
            if (events.Any(e => e.Kind == "retire" && e.Missile == allocation.Key)) continue;
            long? activated = events.FirstOrDefault(e => e.Kind == "activate" && e.Missile == allocation.Key)?.Frame;
            long? collided = events.FirstOrDefault(e => e.Kind == "collision" && e.Missile == allocation.Key && e.Cells!.Count > 0)?.Frame;
            var action = MobilePracticeMissileSource.InspectTick(rootSkill, allocation.Key.StageOrdinal, allocation.Key.MissileOrdinal, dispatch.Frame, frame, activated, collided);
            if (action == MobileWenshuCollision.TickAction.Wait) continue;
            if (action == MobileWenshuCollision.TickAction.Activate)
                root = store.StageMobileWenshuActivate(proposal, id, generation, root.Sequence, tick, frame, allocation.Key);
            else if (action == MobileWenshuCollision.TickAction.Retire)
                root = store.StageMobileWenshuRetire(proposal, id, generation, root.Sequence, tick, frame, allocation.Key, collided.HasValue ? "collision" : "expired");
            else
            {
                int width = MobilePracticeMissileSource.Allocation(rootSkill, allocation.Key.StageOrdinal, allocation.Key.MissileOrdinal).Width;
                var cells = Cells(width, hp > 0 ? target with { Hp = hp, Revision = revision } : null);
                root = store.StageMobileWenshuCollision(proposal, id, generation, root.Sequence, tick, frame, allocation.Key, cells, hp > 0 ? cells : Array.Empty<MobileWenshuCell>());
                foreach (var hit in root.MissileLedger!.Events.Last().Cells!) { hp = hit.Impact.HpAfter; revision++; }
            }
        }
    }
    Check(root.Status == "resolved" && root.MissileLedger!.Events.Count(e => e.Kind == "dispatch") == 2, "actual staged ledger naturally retires all allocations " + rootSkill);
    var impacts = MobilePracticeSkillPolicy.DamageImpacts(root);
    Check(impacts.Count > 0 && impacts.All(i => i.StageSkill == rootSkill || i.StageSkill == MobilePracticeMissileSource.StageSkill(rootSkill, 1)) && impacts.All(i => i.TargetBefore.TargetUid == 28735), "source impacts project through shared damage consumer " + rootSkill);
    Check((rootSkill == 38 ? Skill().SelectionSeed : Skill().WeituoSelectionSeed) == otherSelection, "other missile RNG stream stays unchanged " + rootSkill);
    Check(root.MissileLedger!.Events.Single(e => e.Kind == "dispatch" && e.StageOrdinal == 1).DispatchSub is { SecondDraw: not null, Probability: 0 }, "next owns three zero-probability sub draws " + rootSkill);
    MobilePracticeSkillPolicy.Validate(proposal);
}
RunRoot(38);
var weituoRoot = Skill().Casts.Last();
var stable = Clone(proposal);
void RejectRoot(Func<MobilePracticeRootReceipt, MobilePracticeRootReceipt> mutate, string label)
{
    var forged = Clone(stable); var metric = forged.MobileMetricRecords[id]; var skill = metric.PracticeSkill!;
    forged.MobileMetricRecords[id] = metric with { PracticeSkill = skill with { Casts = skill.Casts.Take(skill.Casts.Count - 1).Append(mutate(skill.Casts.Last())).ToArray() } };
    Reject(() => MobilePracticeSkillPolicy.Validate(forged), label);
}
RejectRoot(r => r with { MissileLedger = r.MissileLedger! with { Policy = MobilePracticeSkillPolicy.WenshuLedgerPolicy } }, "38 cannot replay under39 ledger policy");
RejectRoot(r => r with { MissileLedger = r.MissileLedger! with { Events = r.MissileLedger.Events.Select(e => e.Kind == "dispatch" && e.StageOrdinal == 1 ? e with { StageSkill = 183 } : e).ToArray() } }, "forged183 stage rejected");
RejectRoot(r => r with { MissileLedger = r.MissileLedger! with { Events = r.MissileLedger.Events.Select(e => e.Kind == "dispatch" && e.StageOrdinal == 1 ? e with { Frame = 106 } : e).ToArray() } }, "Weituo child cannot borrow Wenshu six-frame gate");
RejectRoot(r => r with { MissileLedger = r.MissileLedger! with { Events = r.MissileLedger.Events.Select(e => e.Kind == "dispatch" && e.StageOrdinal == 1 ? e with { DispatchTarget = e.DispatchTarget! with { CreationGeneration = 2 } } : e).ToArray() } }, "next cannot replace target creation");
RejectRoot(r => r with { MissileLedger = r.MissileLedger! with { Events = r.MissileLedger.Events.Select(e => e.Kind == "dispatch" && e.StageOrdinal == 0 ? e with { Allocations = e.Allocations!.Select(a => a with { Prototype = 76 }).ToArray() } : e).ToArray() } }, "38 cannot borrow39 prototype");
Reject(() => MobileWenshuCollision.Resolve(Cells(3, target), 1), "legacy39 still rejects Weituo rectangle");
Reject(() => MobileWenshuCollision.Resolve(Cells(5, target), 1, rootSkill: 38), "38 rejects legacy39 rectangle");
Reject(() => MobilePracticeSkillPolicy.StageCount(weituoRoot), "38 cannot enter fixed-stage consumer");
Reject(() => MobilePracticeSkillPolicy.ImpactDelayMs(weituoRoot, 0), "38 cannot use invented millisecond impact delay");
RunRoot(39);
now += 3000;
var pending = store.StageMobilePracticeRoot(proposal, id, generation, "cancelled38", now, target, 38);
Check(store.StageMobilePracticeCancel(proposal, id, generation, now + 1), "38 cancellation commits ledger event");
Check(Skill().Casts.Last().Status == "cancelled" && Skill().Casts.Last().MissileLedger!.Events.Last().Kind == "cancel" && Skill().Casts.Last().GasAfter == pending.GasAfter, "cancel keeps debit and completed prefix");
var bytes = JsonSerializer.SerializeToUtf8Bytes(proposal, BusinessStore.Json);
File.WriteAllBytes(Path.Combine(output, "staged-proposal.json"), bytes);
var cold = JsonSerializer.Deserialize<OnlineState>(bytes, BusinessStore.Json)!;
BusinessStore.Validate(cold);
Check(MobilePracticeSkillPolicy.PracticeHash(cold.MobileMetricRecords[id].PracticeSkill) == MobilePracticeSkillPolicy.PracticeHash(Skill()), "serialized proposal cold revalidates complete old/new ledger without reset");
Check(store.State.MobileMetricRecords.Count == 0, "fixture never mutated published store or input save");
Console.WriteLine($"FINALPASS {checks} private-proposal Weituo ledger checks; no live world/TCP/visual claim");
