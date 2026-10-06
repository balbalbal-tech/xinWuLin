using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("usage: WantedTurnIn.Tests repo-root");
string root = Path.GetFullPath(args[0]);
string data = Path.Combine(root, "server-business/Online/WantedQuest");
var catalog = WantedKillerCatalog.Load(Path.Combine(root, "server-business/Online/MonsterConfiguration/Sources"));
var clock = new FixedClock();
int assertions = 0;
void Check(bool value, string name) { assertions++; if (!value) throw new Exception("wanted_turnin:" + name); }
void Denied(Action action, string name)
{
    assertions++; try { action(); } catch (InvalidDataException) { return; }
    throw new Exception("wanted_turnin_missing_rejection:" + name);
}
byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
OnlineState Reload(byte[] bytes) => JsonSerializer.Deserialize<OnlineState>(bytes, BusinessStore.Json)!;
OnlineState Base(bool surrendered = true)
{
    var state = new OnlineState();
    for (uint id = 1; id <= 2; id++)
    {
        state.Characters.Add(id, new(id, "fixture", "测试侠客" + id, "new-test-fixture", "isolated test", []));
        state.Gameplay.Actors.Add(id, new() { Id = id, Generation = 1, Level = 70, Map = 100, X = 1, Y = 1, Skills = [], Economy = new() { Cash = 123 } });
    }
    var pick = catalog.ResolveSelection(70, 1036, catalog.EligiblePositions(70)[0].PositionId);
    WantedDialogueService.Import(state, new()
    {
        Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "explicit source context",
        Assignments = [new()
        {
            CharacterId = 1, CharacterGeneration = 1, TargetIdentity = 81, TargetGeneration = 7,
            TargetName = "杀手测试", PlayerSex = "少侠", SourceCommit = WantedQuestSource.Commit,
            KillerId = pick.Template.KillerId, PositionId = pick.Position.PositionId, TemplateName = pick.Template.TemplateName,
            Map = pick.Position.MapId, RawWorldX = pick.Position.RawWorldX, RawWorldY = pick.Position.RawWorldY,
            RawSpawnArguments = [pick.Position.MapId, pick.Position.RawWorldX, pick.Position.RawWorldY, -1, 1, 1, 450],
            ScriptBinding = WantedQuestContext.TalkScript, LifetimeSeconds = 1800, Timer500Handle = 9501,
            Timer500Active = true, Tasks = new() { [1100] = surrendered ? 2 : 1, [1105] = 81 }
        }]
    }, catalog);
    return state;
}
ImportedWantedTurnIn Input(OnlineState state, int level = 86, int points = 0) => new()
{
    CharacterId = 1, CharacterGeneration = 1, AssignmentId = state.Wanted[1].AssignmentId, AssignmentRevision = state.Wanted[1].Revision,
    OfficerAuthorized = true, Reputation = 5,
    InitialTasks = new() { [0] = 0, [1108] = 261005 * 256 + 19, [1110] = level, [1115] = points },
    VerificationBinding = new() { Kind = "known-nil", TaskId = null, Observation = "Explicitly injected isolated test nil; not inferred original runtime" },
    Calendar = new() { OffsetMinutes = 480, TimeZoneObservation = "Explicit fixed +08:00 test calendar observation" },
    MissionSlots = Enumerable.Repeat(0, 36).ToList(), TaskObserverMode = WantedTurnInService.ObserverMode,
    TaskAccessCodes = WantedTaskAccess.SupportedIds.ToDictionary(x => x, _ => 0),
    Inventory = new() { Version = 1, CompleteSnapshot = true, Width = 3, Height = 1, Grid = [1, 0, -1],
        MaximumWeight = 101, NextItemIndex = 2, Items = [new() { ItemIndex = 1, Genre = 2, Detail = 0, Particular = 338, Quantity = 1, RawStatus = 1 }] }
};
TrustedWantedTurnInImport Grant(ImportedWantedTurnIn input) => new()
{ Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "bounded observed test state", Profiles = [input] };
OnlineState Seed(int level = 86, int points = 0)
{
    var state = Base(); WantedTurnInService.Import(state, Grant(Input(state, level, points)), data); return state;
}
WantedTurnInFinishRequest Request(OnlineState state) => new()
{ AssignmentId = state.Wanted[1].AssignmentId, AssignmentRevision = state.Wanted[1].Revision, Revision = state.WantedTurnIns[1].Revision };
WantedTurnInService Service(OnlineState state, Action? save = null, Func<int, int, int>? random = null) =>
    new(state, data, save ?? (() => { }), clock, random ?? ((_, _) => 1));

// Absent data is unknown; imports never replace current task state, owners or receipts.
{
    var state = Base(); using var service = Service(state);
    Check(service.State(1).State is null && service.State(1).Code == "wanted_turnin_state_unknown" && !service.State(1).ScriptSucceeded, "old saves unknown and no success claim");
    var input = Input(state); input.InitialTasks[1100] = 2;
    byte[] before = Bytes(state);
    Denied(() => WantedTurnInService.Import(state, Grant(input), data), "authoritative task cannot be overwritten");
    Check(Bytes(state).SequenceEqual(before), "invalid import atomic");
}
foreach (var mutate in new Action<ImportedWantedTurnIn>[]
{
    x => x.CharacterGeneration++, x => x.AssignmentRevision++, x => x.InitialTasks.Remove(0),
    x => x.Calendar = null!, x => x.Calendar.OffsetMinutes = 841, x => x.MissionSlots.RemoveAt(0),
    x => x.MissionSlots[35] = 1, x => x.TaskAccessCodes[0] = 1,
    x => x.VerificationBinding.Kind = "assumed-nil", x => x.VerificationBinding = new() { Kind = "known-value", TaskId = 1107, Observation = "unsupported" },
    x => x.Inventory.CompleteSnapshot = false, x => { x.Inventory.Width = 64; x.Inventory.Height = 2; x.Inventory.Grid = Enumerable.Repeat(0, 128).ToList(); }
})
{
    var state = Base(); var input = Input(state); mutate(input);
    Denied(() => WantedTurnInService.Import(state, Grant(input), data), "explicit profile field admission");
    Check(state.WantedTurnIns.Count == 0 && !state.Wanted[1].Tasks.ContainsKey(0), "failed profile leaves authoritative tasks alone");
}
{
    var state = Seed(); Denied(() => WantedTurnInService.Import(state, Grant(Input(state)), data), "no profile overwrite");
    using var service = Service(state); var request = Request(state);
    Check(service.Finish(2, request).Code == "wanted_turnin_state_unknown", "foreign actor isolated");
    Check(service.Finish(1, request with { AssignmentRevision = request.AssignmentRevision + 1 }).Code == "wanted_turnin_assignment_stale", "stale assignment");
    Check(service.Finish(1, request with { Revision = request.Revision + 1 }).Code == "wanted_turnin_assignment_stale", "stale profile");
    Check(service.Finish(1, request with { AssignmentId = "Task_Finish" }).Code == "wanted_turnin_request_malformed", "fixed entry only");
}
foreach (string boundary in new[] { "unknown", "officer", "task0", "revision", "actorrevision", "notready" })
{
    var state = Seed(); var p = state.WantedTurnIns[1];
    switch (boundary)
    {
        case "unknown": p.VerificationBinding.Kind = "unknown"; break;
        case "officer": p.OfficerAuthorized = false; break;
        case "task0": state.Wanted[1].Tasks[0] = 1; break;
        case "revision": p.Revision = WantedTurnInService.MaximumRevision; break;
        case "actorrevision": state.Gameplay.Actors[1].Revision = long.MaxValue; break;
        case "notready": state.Wanted[1].Tasks[1100] = 1; break;
    }
    int calls = 0; using var service = Service(state, random: (_, _) => { calls++; return 1; });
    byte[] before = Bytes(state); var reply = service.Finish(1, Request(state));
    Check(!reply.ScriptSucceeded && reply.Saved && !reply.State!.CanFinish && calls == 0, "pre-admission boundary " + boundary);
    Check(Bytes(state).SequenceEqual(before), "no reservation or effects at boundary " + boundary);
}

// Actual source draw endpoints, real inventory, exact Lua binary64 final-sum conversion.
foreach (var sample in new[] { (1, 2, 2, 8), (4400, 2, 2, 8), (4401, 2, 2, 7), (8400, 2, 2, 7),
    (8401, 1, 0, 32), (9400, 1, 0, 32), (9401, 2, 1, 1009), (9500, 2, 1, 1009), (9501, 2, 1, 195), (10000, 2, 1, 195) })
{
    var state = Seed(); int draws = 0; byte[] durable = Bytes(state); var trace = new List<string>();
    using var service = Service(state, () => durable = Bytes(state), (min, max) => { Check(min == 1 && max == 10000, "real draw interval"); draws++; return sample.Item1; });
    service.ObserveHostForTest = call => trace.Add(call.Name);
    var request = Request(state); long actorRevision = state.Gameplay.Actors[1].Revision;
    var reply = service.Finish(1, request); var p = state.WantedTurnIns[1]; var tasks = state.Wanted[1].Tasks;
    Check(reply.ScriptSucceeded && reply.Saved && reply.Code == "", "complete source success " + sample.Item1);
    Check(reply.State!.Cash == 20123 && state.Gameplay.Actors[1].Economy!.Cash == 20123 && p.Reputation == 15, "same actual wallet and reputation");
    Check(state.Gameplay.Actors[1].Revision == actorRevision + 1 && p.Revision == request.Revision + 1 && state.Wanted[1].Revision == request.AssignmentRevision + 1, "all admission revisions");
    Check(tasks[0] == 0 && tasks[1100] == 0 && tasks[1108] == 261006 * 256 + 1 && tasks[1115] == 229, "daily rollover and exact 86 truncation");
    var item = p.Inventory.Items.Single();
    Check((item.Genre, item.Detail, item.Particular) == (sample.Item2, sample.Item3, sample.Item4) && item.ItemIndex == 2 && item.Quantity == 1 && item.RawStatus == 1, "real exact selected reward");
    Check(p.Inventory.Grid.Contains(2) && !p.Inventory.Grid.Contains(1) && p.Inventory.NextItemIndex == 3, "stable reward and actual warrant deletion");
    Check(p.Events.Count(e => e.Kind == "SetTask" && e.TaskId == 0) == 2 && p.Events.Where(e => e.Kind == "SetTask" && e.TaskId == 1108).Select(e => e.Value).SequenceEqual(new long[] { 261006 * 256, 261006 * 256 + 1 }), "both nil writes and rollover prefix");
    Check(trace.Take(5).SequenceEqual(new[] { "GetTask", "Say", "GetTask", "GetTask", "GetTask" }) && trace.IndexOf("random") > trace.IndexOf("ModifyReputation"), "original lazy order");
    Check(WireJson.Encode(reply with { RequestId = new string('a', 64) }).Length < FrameCodec.MaxPayload, "bounded actual wire payload");
    var again = service.Finish(1, request);
    Check(again.ScriptSucceeded && again.Saved && again.Events.SequenceEqual(reply.Events) && draws == 1, "duplicate receipt without effects");
    using var restored = Service(Reload(durable), random: (_, _) => throw new Exception("reward reroll"));
    Check(restored.Finish(1, request).ScriptSucceeded && !restored.State(1).State!.CanFinish, "restart replays receipt only");
}
foreach (var point in new[] { (86, 0, 229), (86, 1, 230), (86, 100, 330), (85, 0, 220), (89, 0, 229), (90, 0, 240) })
{
    var state = Seed(point.Item1, point.Item2); using var service = Service(state);
    Check(service.Finish(1, Request(state)).ScriptSucceeded && state.Wanted[1].Tasks[1115] == point.Item3, "final sum exact " + point);
}

// Normal award refusal is ignored by Task_Finish. Room zero short circuits weight reads.
foreach (bool noRoom in new[] { true, false })
{
    var state = Seed(); var p = state.WantedTurnIns[1];
    if (noRoom) { p.Inventory.Width = 1; p.Inventory.Grid = [1]; } else p.Inventory.MaximumWeight = 100;
    var trace = new List<string>(); using var service = Service(state, random: (_, _) => throw new Exception("refusal drew"));
    service.ObserveHostForTest = call => trace.Add(call.Name);
    var reply = service.Finish(1, Request(state));
    Check(reply.ScriptSucceeded && reply.Saved && reply.Events.Any(e => e.Kind == "Talk") && reply.State!.Cash == 123 && reply.State.Reputation == 5, "ordinary award return0 proceeds");
    Check(state.Wanted[1].Tasks[1100] == 0 && state.Wanted[1].Tasks[1115] == 229 && p.Inventory.Items.Count == 0, "refused reward still completes and deletes warrant");
    Check(!noRoom || !trace.Contains("GetMaxItemWeight") && !trace.Contains("GetCurItemWeight"), "room short circuit");
}
{
    var state = Seed(100); using var service = Service(state); var reply = service.Finish(1, Request(state));
    Check(!reply.ScriptSucceeded && reply.Saved && reply.Code == "wanted_turnin_script_failed", "level100 original missing coefficient error");
    Check(reply.State!.Cash == 20123 && reply.State.Reputation == 15 && state.Wanted[1].Tasks[1100] == 0 && state.Wanted[1].Tasks[1108] == 261006 * 256 + 1, "level100 prefix retained");
    Check(state.Wanted[1].Tasks[1115] == 0 && state.WantedTurnIns[1].Inventory.Items.Count == 2 && reply.State.PendingEntry == "Task_Finish", "level100 warrant remains and blocked receipt");
}
{
    var state = Seed(86, int.MaxValue); using var service = Service(state); var reply = service.Finish(1, Request(state));
    Check(!reply.ScriptSucceeded && state.Wanted[1].Tasks[1115] == int.MaxValue && state.WantedTurnIns[1].Inventory.Items.Count == 2, "out-of-range final write rejected before effect");
}
{
    var state = Seed(); state.WantedTurnIns[1].VerificationBinding = new() { Kind = "known-value", TaskId = 1100, Observation = "explicit supported binding test" };
    using var service = Service(state); var reply = service.Finish(1, Request(state));
    Check(reply.ScriptSucceeded && reply.Events.Count(e => e.Kind == "SetTask" && e.TaskId == 1100) == 2 && reply.Events.Count(e => e.Kind == "SetTask" && e.TaskId == 0) == 1, "known-value binding is actual task");
}

// Each actual host error retains exactly the source prefix and permanently consumes the operation.
foreach (string failAt in new[] { "Earn", "ModifyReputation", "random", "AddItem", "GetWantedVerificationBinding", "date", "DelItem" })
{
    var state = Seed(); int draws = 0; using var service = Service(state, random: (_, _) => { draws++; return 1; });
    var request = Request(state); service.ObserveHostForTest = call => { if (call.Name == failAt) throw new InvalidOperationException("fixture exact host stop"); };
    var reply = service.Finish(1, request); byte[] after = Bytes(state); int drawn = draws;
    Check(!reply.ScriptSucceeded && reply.Saved && reply.State!.PendingEntry == "Task_Finish", "host error prefix " + failAt);
    Check(reply.State!.Cash == (failAt == "Earn" ? 123 : 20123), "cash source prefix " + failAt);
    Check(!reply.Events.Any(e => e.Kind == failAt), "failed host never publishes effect " + failAt);
    service.ObserveHostForTest = null; var replay = service.Finish(1, request);
    Check(!replay.ScriptSucceeded && Bytes(state).SequenceEqual(after) && draws == drawn, "failed operation never rerun " + failAt);
}

// Failure at EVERY reservation/effect/completion save, then retry/restart: no repeated RNG/reward.
int baselineSaves = 0;
{
    var state = Seed(); using var service = Service(state, () => baselineSaves++);
    Check(service.Finish(1, Request(state)).ScriptSucceeded && baselineSaves >= 25, "per-effect before/after checkpoints");
}
for (int failAt = 1; failAt <= baselineSaves; failAt++)
{
    var state = Seed(); byte[] durable = Bytes(state); int saves = 0, draws = 0; bool failed = false;
    using var service = Service(state, () =>
    {
        if (++saves == failAt) { failed = true; throw new IOException("fixture one-shot storage failure"); }
        durable = Bytes(state);
    }, (_, _) => { draws++; return 1; });
    var request = Request(state); var reply = service.Finish(1, request);
    Check(failed && reply.Code == "wanted_turnin_save_failed", "checkpoint failure exposed " + failAt);
    if (failAt == 1) Check(draws == 0 && reply.Events.Count == 0 && reply.State!.Cash == 123, "reservation failure never executes");
    if (failAt == baselineSaves) Check(reply.ScriptSucceeded && !reply.Saved, "completion failure separates script and disk");
    var status = service.State(1); Check(status.Saved && !status.State!.CanFinish, "save retry cannot reopen " + failAt);
    int drawn = draws; byte[] after = Bytes(state); var again = service.Finish(1, request);
    Check(draws == drawn && Bytes(state).SequenceEqual(after), "retry never repeats mutation " + failAt);
    using var restored = Service(Reload(durable), random: (_, _) => throw new Exception("restart reroll"));
    Check(restored.Finish(1, request).ScriptSucceeded == again.ScriptSucceeded && !restored.State(1).State!.CanFinish, "durable receipt stable " + failAt);
}

// Reentrant saves fail closed in reservation, effects, completion and dirty retry.
foreach (int reenterAt in new[] { 1, 2, 3, baselineSaves })
{
    var state = Seed(); int saves = 0; bool reentered = false; WantedTurnInService? owner = null;
    using var service = owner = Service(state, () => { if (++saves == reenterAt) { reentered = true; owner!.State(1); } });
    var reply = service.Finish(1, Request(state));
    Check(reentered && reply.Code == "wanted_turnin_save_failed" && !reply.State!.CanFinish, "checkpoint reentry fenced " + reenterAt);
}

// Requested original source draw93 surrender flows into the same assignment/profile turn-in.
{
    var state = Base(false); using var dialogue = new WantedDialogueService(state, catalog, Path.Combine(data, "Sources"), () => { }, clock, (_, _) => 93);
    var a = state.Wanted[1]; var opened = dialogue.Open(1, new() { AssignmentId = a.AssignmentId, Revision = a.Revision, TargetGeneration = a.TargetGeneration });
    var surrendered = dialogue.Choose(1, new() { AssignmentId = a.AssignmentId, Session = opened.Dialogue!.Session,
        DialogueRevision = opened.Dialogue.Revision, Option = opened.Dialogue.Options[0].Token });
    Check(surrendered.ScriptSucceeded && a.Tasks[1100] == 2 && !a.Active && a.LifetimeSeconds == 0, "original93 surrender exact logical assignment");
    WantedTurnInService.Import(state, Grant(Input(state)), data); using var turnIn = Service(state);
    Check(turnIn.Finish(1, Request(state)).ScriptSucceeded && state.WantedTurnIns[1].Inventory.Items.Single().Particular == 8, "same inactive surrendered assignment completes actual reward");
}

// Real near-limit snapshots pass the complete store validator, then refuse admission
// before touching revisions, disk, Lua, random draws, or shared scalar values.
void AddOwned(OnlineState state, uint id, bool recipes = false)
{
    state.Characters[id] = new(id, "fixture", "预算角色" + id, "new-test-fixture", "explicit capacity fixture", []);
    state.Gameplay.Actors[id] = new() { Id = id, Generation = 1, Level = 70, Map = 100, X = 1, Y = 1,
        Skills = recipes ? new() { [3] = new(3, 1, 99, 1) } : [],
        Economy = new() { Cash = 0, Skill3Recipes = recipes ? Enumerable.Range(0, 256).Select(i => long.MaxValue - i).ToList() : null } };
}
void ValidOwners(OnlineState state)
{
    foreach (uint id in state.Characters.Keys.ToArray())
    {
        string account = "fixture" + ((id - 1) / 4).ToString();
        state.Characters[id] = state.Characters[id] with { Account = account };
        state.Accounts.TryAdd(account, new() { Username = account, Salt = Convert.ToBase64String(new byte[16]), PasswordHash = Convert.ToBase64String(new byte[32]) });
    }
    state.NextCharacterId = state.Characters.Keys.Max() + 1;
}
void RefusedBudget(OnlineState state, string code)
{
    ValidOwners(state); BusinessStore.Validate(state); byte[] before = Bytes(state);
    Check(before.Length < WantedTurnInService.MaximumSnapshotBytes, "near-limit fixture is a writable whole snapshot");
    string file = Path.Combine(Path.GetTempPath(), "wanted-turnin-capacity-" + Guid.NewGuid().ToString("N") + ".json");
    try
    {
        File.WriteAllBytes(file, before); int saves = 0, draws = 0;
        using var service = Service(state, () => { saves++; BusinessStore.Validate(state); File.WriteAllBytes(file, Bytes(state)); }, (_, _) => { draws++; return 1; });
        var reply = service.Finish(1, Request(state));
        Check(!reply.ScriptSucceeded && reply.Saved && reply.Code == code, "near-limit capability refusal " + code);
        Check(saves == 0 && draws == 0 && reply.Events.Count == 0, "budget rejected before entry and all checkpoints " + code);
        Check(Bytes(state).SequenceEqual(before) && File.ReadAllBytes(file).SequenceEqual(before), "memory and actual disk unchanged " + code);
    }
    finally { File.Delete(file); }
}
{
    var state = Seed(); uint id = 3;
    while (NpcLearningService.ActorDataBytes(state.Gameplay) <= NpcLearningService.MaximumActorDataBytes) AddOwned(state, id++, true);
    var recipes = state.Gameplay.Actors[id - 1].Economy!.Skill3Recipes!;
    int over = NpcLearningService.ActorDataBytes(state.Gameplay) - NpcLearningService.MaximumActorDataBytes;
    int full = NpcLearningService.ActorDataBytes(state.Gameplay); recipes.RemoveAt(recipes.Count - 1);
    int perRecipe = full - NpcLearningService.ActorDataBytes(state.Gameplay);
    int additional = Math.Max(0, (over + perRecipe - 1) / perRecipe - 1);
    recipes.RemoveRange(recipes.Count - additional, additional);
    int bytes = NpcLearningService.ActorDataBytes(state.Gameplay);
    Check(bytes <= NpcLearningService.MaximumActorDataBytes && bytes > NpcLearningService.MaximumActorDataBytes - WantedTurnInService.ActorGrowthReserveBytes,
        "genuine actor section within64bytes of2MiB");
    RefusedBudget(state, "wanted_turnin_actor_data_budget");
}
{
    var state = Seed(); var a = state.Wanted[1];
    int Size() => JsonSerializer.SerializeToUtf8Bytes(state.Wanted, BusinessStore.Json).Length;
    while (Size() <= WantedDialogueService.MaximumBytes)
    {
        a.Events.Add(new(a.NextEventSequence++, "Say", new string('中', 4096)));
    }
    var last = a.Events[^1]; a.Events[^1] = last with { Text = "" };
    int remaining = WantedDialogueService.MaximumBytes - Size();
    a.Events[^1] = last with { Text = new string('中', remaining / 6) + new string('a', remaining % 6) };
    Check(Size() == WantedDialogueService.MaximumBytes, "genuine assignment section exactly512KiB");
    RefusedBudget(state, "wanted_turnin_assignment_data_budget");
}
{
    var state = Seed(); uint id = 3;
    while (JsonSerializer.SerializeToUtf8Bytes(state.WantedTurnIns, BusinessStore.Json).Length < WantedTurnInService.MaximumBytes - 8192)
    {
        AddOwned(state, id);
        var a = JsonSerializer.Deserialize<StoredWantedAssignment>(JsonSerializer.SerializeToUtf8Bytes(state.Wanted[1], BusinessStore.Json), BusinessStore.Json)!;
        a.CharacterId = id; a.AssignmentId = id.ToString("x64"); a.TargetIdentity = 100 + id; a.Tasks[1105] = a.TargetIdentity;
        state.Wanted[id] = a;
        var p = JsonSerializer.Deserialize<StoredWantedTurnIn>(JsonSerializer.SerializeToUtf8Bytes(state.WantedTurnIns[1], BusinessStore.Json), BusinessStore.Json)!;
        p.CharacterId = id; p.AssignmentId = a.AssignmentId; p.ProvenanceDescription = new string('中', 512);
        state.WantedTurnIns[id] = p; id++;
    }
    RefusedBudget(state, "wanted_turnin_metadata_budget");
}
Console.WriteLine("WantedTurnIn: " + assertions + " assertions passed");

sealed class FixedClock : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(2026, 10, 5, 17, 0, 0, TimeSpan.Zero);
}
