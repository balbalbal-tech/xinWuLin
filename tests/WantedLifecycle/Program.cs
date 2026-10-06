using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("usage: WantedLifecycle.Tests repo-root");
string root = Path.GetFullPath(args[0]);
string data = Path.Combine(root, "server-business/Online/WantedQuest");
int assertions = 0;
void Check(bool yes, string what) { assertions++; if (!yes) throw new Exception("wanted_lifecycle:" + what); }
void Denied(Action action, string what) { assertions++; try { action(); } catch (InvalidDataException) { return; } throw new Exception("wanted_lifecycle_missing_rejection:" + what); }
byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
OnlineState Reload(byte[] bytes) => JsonSerializer.Deserialize<OnlineState>(bytes, BusinessStore.Json)!;
OnlineState Base()
{
    var state = new OnlineState();
    for (uint id = 1; id <= 2; id++)
    {
        state.Characters[id] = new(id, "fixture", "测试侠客" + id, "new-test-fixture", "explicit player fixture", []);
        state.Gameplay.Actors[id] = new() { Id = id, Generation = 1, Level = 70, Map = 100, X = 1, Y = 1, Skills = [], Economy = new() { Cash = 123 } };
    }
    return state;
}
ImportedWantedLifecycle Input() => new()
{
    CharacterId = 1, CharacterGeneration = 1, OfficerAuthorized = true, Reputation = 5, PlayerSex = "少侠",
    Tasks = WantedTaskAccess.LifecycleIds.ToDictionary(x => x, x => x == 1110 ? 70L : 0L),
    VerificationBinding = new() { Kind = "known-nil", TaskId = null, Observation = "explicit isolated fixture nil, not inferred live global" },
    Calendar = new() { OffsetMinutes = 0, TimeZoneObservation = "explicit UTC fixture" },
    MissionSlots = Enumerable.Repeat(0, 36).ToList(), TaskAccessCodes = WantedTaskAccess.LifecycleIds.ToDictionary(x => x, _ => 0),
    TaskObserverMode = WantedLifecycleService.ObserverMode,
    Inventory = new() { Version = 1, CompleteSnapshot = true, Width = 3, Height = 1, Grid = [0, 0, 0], MaximumWeight = 101, NextItemIndex = 1, Items = [] }
};
TrustedWantedLifecycleImport Grant(ImportedWantedLifecycle p) => new() { Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "explicit owned fixture player state; no assignment", Profiles = [p] };
OnlineState Seed(Action<ImportedWantedLifecycle>? change = null)
{
    var state = Base(); var input = Input(); change?.Invoke(input); WantedLifecycleService.Import(state, Grant(input), data); return state;
}
WantedLifecycleService Service(OnlineState state, MutableClock? clock = null, Action? save = null, Func<int, int, int>? random = null) => new(state, data, save ?? (() => { }), clock ?? new(), random ?? ((min, _) => min));
WantedLifecycleOpenRequest OpenRequest(OnlineState state) => new() { ProfileGeneration = state.WantedLifecycles[1].ProfileGeneration, Revision = state.WantedLifecycles[1].Revision };
WantedLifecycleChooseRequest Choice(WantedLifecycleReply menu, string contains) => new() { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
    Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options.Single(x => x.Text.Contains(contains, StringComparison.Ordinal)).Token };
WantedLifecycleReply Accept(WantedLifecycleService service, OnlineState state)
{
    var menu = service.Open(1, OpenRequest(state));
    Check(menu.ScriptSucceeded && menu.Dialogue is { Options.Count: > 0 }, "officer source menu");
    // The source's first normal option points to Task_Confirm; labels remain original.
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    return service.Choose(1, request);
}
WantedLifecycleReply Cancel(WantedLifecycleService service, OnlineState state)
{
    var menu = service.Open(1, OpenRequest(state));
    var confirmation = service.Choose(1, Choice(menu, "我不杀了"));
    return service.Choose(1, Choice(confirmation, "我就不杀"));
}
{
    var state = Base(); using var service = Service(state);
    Check(service.State(1).State is null && !service.State(1).ScriptSucceeded, "missing profile stays unknown");
}
foreach (var change in new Action<ImportedWantedLifecycle>[] { p => p.Tasks.Remove(0), p => p.Tasks.Remove(1114), p => p.Tasks[1100] = 1,
    p => p.Calendar = null!, p => p.CharacterGeneration++, p => p.Inventory.CompleteSnapshot = false, p => p.MissionSlots[35] = 1,
    p => p.TaskAccessCodes[1103] = 1, p => p.PlayerSex = "", p => p.VerificationBinding.Observation = "" })
{
    var state = Base(); var input = Input(); change(input); byte[] before = Bytes(state);
    Denied(() => WantedLifecycleService.Import(state, Grant(input), data), "explicit complete player input");
    Check(Bytes(state).SequenceEqual(before), "invalid import atomic");
}
{
    var state = Seed(); byte[] before = Bytes(state);
    Denied(() => WantedLifecycleService.Import(state, Grant(Input()), data), "no profile overwrite");
    Check(Bytes(state).SequenceEqual(before), "overwrite no effect");
}
// Source gates and boundary minutes; date rollover/point writes may still precede rejection.
foreach (var sample in new[] { (0, 0, false), (1, 0, false), (1, 1, true), (23, 59, true) })
{
    var state = Seed(); var clock = new MutableClock { Now = new(2026, 10, 6, sample.Item1, sample.Item2, 0, TimeSpan.Zero) };
    using var service = Service(state, clock); var menu = service.Open(1, OpenRequest(state));
    Check(menu.ScriptSucceeded && (menu.Dialogue?.Options.Any(o => o.Text.Contains("坐视不理", StringComparison.Ordinal)) == true) == sample.Item3, "source minute gate " + sample);
    Check(state.WantedLifecycles[1].Tasks[1108] == 261006L * 256, "rollover preceding time gate");
}
foreach (string gate in new[] { "map", "switch", "level" })
{
    var state = Seed(); if (gate == "map") state.Gameplay.Actors[1].Map = 5100; if (gate == "level") state.Gameplay.Actors[1].Level = 69;
    using var service = Service(state); if (gate == "switch") service.SetSwitchForTest(0);
    var reply = service.Open(1, OpenRequest(state)); Check(reply.ScriptSucceeded && (reply.Dialogue is null || reply.Dialogue.Options.Count == 0), "gate " + gate);
}
{
    var state = Seed(); var clock = new MutableClock(); byte[] durable = Bytes(state); int draws = 0;
    var trace = new List<string>(); using var service = Service(state, clock, () => durable = Bytes(state), (min, _) => { draws++; return min; });
    service.ObserveHostForTest = call => trace.Add(call.Name);
    var menu = service.Open(1, OpenRequest(state)); var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    trace.Clear(); var reply = service.Choose(1, request); var p = state.WantedLifecycles[1];
    Check(reply.ScriptSucceeded && reply.Saved && reply.State!.Stage == "waiting-arrival", "real acceptance success");
    Check(draws == 4 && p.Draws.Select(x => (x.Minimum, x.Maximum)).SequenceEqual(new[] { (3, 102), (3, 102), (1, 4), (1, 329) }), "all ordered draw bounds");
    Check(p.Selection is not null && p.Tasks[1101] == p.Selection.PositionId && p.Tasks[1102] == p.Selection.KillerId && p.Tasks[1100] == 1, "actual selected task data");
    Check(p.Timer500 is { State: "running", CustomId: 500 } && p.Region600 is { State: "registered", CustomId: 600 } && p.Timer500.Handle != p.Region600.Handle, "actual distinct registrations");
    Check(p.Timer500!.DeadlineUtc - p.Timer500.StartedAtUtc == TimeSpan.FromSeconds(1800) && p.Tasks[1112] == clock.Now.ToUnixTimeSeconds(), "real clock deadline");
    Check(trace.IndexOf("ContinueTimer") < trace.LastIndexOf("GetTime"), "fresh acceptance time after timer starts");
    Check(p.Inventory.Items.Single().Particular == 338 && state.Gameplay.Actors[1].Economy!.Cash == 123, "actual warrant no fee");
    byte[] after = Bytes(state); var again = service.Choose(1, request);
    Check(again.ScriptSucceeded && draws == 4 && Bytes(state).SequenceEqual(after), "duplicate choice receipt no reroll");
    using var restarted = Service(Reload(durable), clock, random: (_, _) => throw new Exception("restart reroll"));
    Check(restarted.Choose(1, request).ScriptSucceeded, "restart exact receipt");
    Check(WireJson.Encode(reply with { RequestId = new string('a', 64) }).Length < FrameCodec.MaxPayload, "real wire cap");
    var cancelled = Cancel(service, state);
    Check(cancelled.ScriptSucceeded && p.Tasks[1100] == 0 && p.Tasks[1107] == 0 && p.Reputation == 3 && p.Inventory.Items.Count == 0, "source cancel effects");
    Check(p.Timer500.State == "cancelled" && p.Region600!.State == "cancelled" && cancelled.State!.Stage == "cancelled", "cancel removes actual resources");
    clock.Now += TimeSpan.FromHours(1); Check(service.TickDue().Count == 0 && p.Reputation == 3, "cancel prevents late timeout");
    Check(Accept(service, state).ScriptSucceeded && draws == 8, "fresh cycle can run after bounded receipt rotation");
}
foreach (int reputation in new[] { -5, 0, 1, 2, 5 })
{
    var state = Seed(p => p.Reputation = reputation); var clock = new MutableClock(); byte[] durable = Bytes(state);
    using (var service = Service(state, clock, () => durable = Bytes(state))) Check(Accept(service, state).ScriptSucceeded, "accepted before offline timeout");
    clock.Now += TimeSpan.FromSeconds(1800); var restoredState = Reload(durable);
    using var restarted = Service(restoredState, clock); var changed = restarted.TickDue(); var p = restoredState.WantedLifecycles[1];
    Check(changed.SequenceEqual(new uint[] { 1 }) && p.Stage == "expired" && p.Tasks[1100] == 0 && p.Tasks[1107] == 0, "offline restart deadline dispatch");
    Check(p.Reputation == (reputation < 0 ? reputation : Math.Max(0, reputation - 2)) && p.Inventory.Items.Count == 0, "source punishment domain " + reputation);
    Check(p.Timer500!.State == "fired" && p.Region600!.State == "cancelled" && restarted.TickDue().Count == 0, "one durable timer dispatch");
    Check(p.Events.Take(3).Select(x => x.Kind).SequenceEqual(new[] { "RemoveTrigger", "RemoveTrigger", "TaskTip" }), "timeout exact source prefix");
}
{
    var state = Seed(); var clock = new MutableClock(); using var service = Service(state, clock);
    Check(Accept(service, state).ScriptSucceeded, "accept before arrival"); var p = state.WantedLifecycles[1]; int old = state.Gameplay.Actors[1].Map;
    state.Gameplay.Actors[1].Map = p.Selection!.Map; state.Gameplay.Actors[1].Revision++;
    Check(service.ObserveAuthoritativeMap(1, old), "authoritative map event dispatched");
    var reply = service.State(1);
    Check(p.Stage == "spawn-unsupported" && p.ResultCode == "wanted_lifecycle_world_creation_unsupported" && p.Tasks[1105] == 0 && p.Region600!.State == "fired", "no fabricated NPC index");
    Check(!service.ObserveAuthoritativeMap(1, old), "failed spawn never retried");
    Check(Cancel(service, state).ScriptSucceeded && p.Reputation == 3, "safe source cancel after unsupported spawn");
}
// Explicit imported existing completion can use the same canonical inventory/wallet path.
{
    var state = Seed(p => { p.Tasks[1100] = 2; p.Tasks[1110] = 86; p.Tasks[1103] = 1; p.Tasks[1104] = 1; p.Tasks[1102] = 1036; p.Tasks[1101] = WantedLifecycleSource.LoadCatalog(Path.Combine(data, "LifecycleSources")).Positions[0].Id; }); using var service = Service(state);
    var menu = service.Open(1, OpenRequest(state));
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    var reply = service.Choose(1, request); var p = state.WantedLifecycles[1];
    Check(reply.ScriptSucceeded && p.Stage == "completed" && p.Tasks[1100] == 0 && p.Reputation == 15 && state.Gameplay.Actors[1].Economy!.Cash == 20123, "canonical actual turnin");
}
// Source daily limit, exact one-second cooldown, and no fee. Rejections still keep daily rollover writes.
foreach (string boundary in new[] { "daily20", "same-second", "one-second", "backward" })
{
    var clock = new MutableClock(); var state = Seed(p =>
    {
        p.Tasks[1108] = 261006L * 256 + (boundary == "daily20" ? 20 : 19);
        p.Tasks[1112] = clock.Now.ToUnixTimeSeconds() + (boundary == "backward" ? 1 : boundary == "one-second" ? -1 : 0);
    });
    int draws = 0; using var service = Service(state, clock, random: (min, _) => { draws++; return min; });
    var reply = Accept(service, state);
    Check(reply.ScriptSucceeded && (state.WantedLifecycles[1].Tasks[1100] == 1) == (boundary == "one-second"), "source callback rejection " + boundary);
    Check(draws == (boundary == "one-second" ? 4 : 0), "no draws before rejection " + boundary);
}
foreach (bool full in new[] { false, true })
{
    var state = Seed(p =>
    {
        p.Inventory.Width = 1; p.Inventory.Grid = [1]; p.Inventory.NextItemIndex = 2;
        p.Inventory.Items = [new() { ItemIndex = 1, Genre = 2, Detail = full ? 2 : 0, Particular = full ? 8 : 338, Quantity = 1, RawStatus = 1 }];
        p.Inventory.MaximumWeight = 1000;
    });
    using var service = Service(state); var reply = Accept(service, state); var p = state.WantedLifecycles[1];
    Check(reply.ScriptSucceeded && p.Tasks[1100] == 1 && p.Inventory.Items.Count == 1, "existing warrant or normal room refusal " + full);
    Check(full ? p.Events.Any(e => e.Kind == "AddItem" && e.Value == 0) : !p.Events.Any(e => e.Kind == "AddItem"), "normal AddItem refusal stays source success " + full);
}
// Durable effect reservations: failing any acceptance checkpoint can never repeat a draw.
int acceptanceSaves = 0;
{
    var state = Seed(); using var service = Service(state, save: () => acceptanceSaves++);
    var menu = service.Open(1, OpenRequest(state)); acceptanceSaves = 0;
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    Check(service.Choose(1, request).ScriptSucceeded && acceptanceSaves > 30, "acceptance per-effect checkpoints");
}
for (int failAt = 1; failAt <= acceptanceSaves; failAt++)
{
    var state = Seed(); byte[] durable = Bytes(state); int saves = 0, draws = 0; bool enabled = false;
    using var service = Service(state, save: () =>
    {
        if (enabled && ++saves == failAt) throw new IOException("fixture storage failure"); durable = Bytes(state);
    }, random: (min, _) => { draws++; return min; });
    var menu = service.Open(1, OpenRequest(state)); enabled = true;
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    var reply = service.Choose(1, request); Check(reply.Code == "wanted_lifecycle_save_failed", "checkpoint failure exposed " + failAt);
    service.State(1); int drawn = draws; byte[] after = Bytes(state); service.Choose(1, request);
    Check(draws == drawn && Bytes(state).SequenceEqual(after), "memory receipt no retry effects " + failAt);
    using var restarted = Service(Reload(durable), random: (_, _) => throw new Exception("interrupted restart reroll"));
    restarted.Choose(1, request); Check(true, "durable receipt no retry effects " + failAt);
}
// Callback admission itself retires expiry, even if the process loses power before source execution.
{
    var state = Seed(); var clock = new MutableClock(); byte[] durable = Bytes(state); bool crash = false;
    using var service = Service(state, clock, () => { durable = Bytes(state); if (crash) throw new IOException("persistent unavailable disk"); });
    Check(Accept(service, state).ScriptSucceeded, "timer crash fixture acceptance"); clock.Now += TimeSpan.FromSeconds(1800); crash = true;
    Check(service.TickDue().SequenceEqual(new uint[] { 1 }), "expiry admission persists fired reservation");
    var saved = Reload(durable); using var restarted = Service(saved, clock);
    Check(restarted.TickDue().Count == 0 && saved.WantedLifecycles[1].RecoveryBlocked && saved.WantedLifecycles[1].Reputation == 5, "never replay interrupted expiry penalty");
}
// Saving callbacks may not reenter even while the CLR monitor is reentrant.
{
    var state = Seed(); WantedLifecycleService? owner = null; bool enabled = false;
    using var service = owner = Service(state, save: () => { if (enabled) owner!.State(1); });
    var menu = service.Open(1, OpenRequest(state)); enabled = true;
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    var reply = service.Choose(1, request);
    Check(reply.Code == "wanted_lifecycle_save_failed" && state.WantedLifecycles[1].Draws.Count == 0, "checkpoint reentry fenced before source");
}

// Ownership fences and authentic callback timing: choice does not recheck the opening clock gate.
{
    var state = Seed(); var clock = new MutableClock { Now = new(2026, 10, 6, 23, 59, 59, TimeSpan.Zero) };
    using var service = Service(state, clock); var open = OpenRequest(state); var menu = service.Open(1, open);
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    byte[] before = Bytes(state);
    Check(service.Choose(2, request).Code == "wanted_lifecycle_state_unknown", "foreign actor isolated");
    Check(service.Choose(1, request with { Option = new string('f', 64) }).Code == "wanted_lifecycle_option_stale", "forged callback token");
    Check(service.Choose(1, request with { Revision = request.Revision + 1 }).Code == "wanted_lifecycle_revision_stale", "stale revision");
    Check(Bytes(state).SequenceEqual(before), "rejected identity requests do not retire valid session");
    clock.Now += TimeSpan.FromSeconds(2);
    Check(service.Choose(1, request).ScriptSucceeded && state.WantedLifecycles[1].Tasks[1100] == 1, "original callback no extra midnight gate");
    Check(state.WantedLifecycles[1].Tasks[1109] == 261007 && state.WantedLifecycles[1].Tasks[1108] == 261007L * 256, "separate callback calendar rollover");
}
{
    var state = Seed(); using var service = Service(state); var menu = service.Open(1, OpenRequest(state));
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    state.Gameplay.Actors[1].Revision++;
    Check(service.Choose(1, request).Code == "wanted_lifecycle_context_stale" && state.WantedLifecycles[1].Tasks[1100] == 0, "actual actor change invalidates menu");
}
// Source error preserves the observed effect prefix; safe cancellation is still available.
{
    var state = Seed(); var clock = new MutableClock(); using var service = Service(state, clock);
    service.ObserveHostForTest = call => { if (call.Name == "AddItem") throw new InvalidOperationException("fixture suffix error"); };
    var reply = Accept(service, state); var p = state.WantedLifecycles[1];
    Check(!reply.ScriptSucceeded && p.Tasks[1100] == 1 && p.Timer500 is { State: "running" } && p.Inventory.Items.Count == 0, "failed acceptance retains actual prefix");
    service.ObserveHostForTest = null;
    Check(Cancel(service, state).ScriptSucceeded && p.Tasks[1100] == 0 && p.Reputation == 3, "cancel recovers known acceptance prefix");
}
// The lock serializes cancel against an already due timeout, leaving exactly one penalty.
{
    var state = Seed(); var clock = new MutableClock(); using var service = Service(state, clock); Check(Accept(service, state).ScriptSucceeded, "race fixture accepted");
    clock.Now += TimeSpan.FromSeconds(1799);
    var menu = service.Open(1, OpenRequest(state)); var confirmation = service.Choose(1, Choice(menu, "我不杀了"));
    var cancel = Choice(confirmation, "我就不杀"); clock.Now += TimeSpan.FromSeconds(1);
    Parallel.Invoke(() => service.TickDue(), () => service.Choose(1, cancel));
    Check(state.WantedLifecycles[1].Reputation == 3 && state.WantedLifecycles[1].Tasks[1100] == 0 && service.TickDue().Count == 0, "one serialized terminal penalty");
}

// A proven pre-active failure stays consumed but can progress through a fresh officer choice.
{
    var state = Seed(); int draws = 0; using var service = Service(state, random: (min, _) => { draws++; return min; });
    var menu = service.Open(1, OpenRequest(state));
    var oldRequest = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    service.ObserveHostForTest = call => { if (call.Name == "GetLevel") throw new InvalidOperationException("fixture pre-active failure"); };
    var failed = service.Choose(1, oldRequest); var p = state.WantedLifecycles[1];
    Check(!failed.ScriptSucceeded && p.Tasks[1100] == 0 && p.Timer500 is null && p.PreActiveFailure is { Draws.Count: 2 }, "bounded failed acceptance prefix retained");
    string failedOperation = p.OperationId; service.ObserveHostForTest = null;
    Check(!service.Choose(1, oldRequest).ScriptSucceeded && draws == 2, "failed accepted request never rerun");
    var fresh = service.Open(1, OpenRequest(state));
    Check(p.PreActiveFailure!.OperationId == failedOperation && p.PreActiveFailure.Events.Count > 0, "recovery evidence survives a fresh source menu");
    var freshRequest = new WantedLifecycleChooseRequest { ProfileGeneration = fresh.ProfileGeneration, Revision = fresh.Revision,
        Session = fresh.Dialogue!.Session, DialogueRevision = fresh.Dialogue.Revision, Option = fresh.Dialogue.Options[0].Token };
    Check(service.Choose(1, oldRequest).Code == "wanted_lifecycle_revision_stale" && draws == 2, "old revision stays rejected after recovery menu");
    Check(service.Choose(1, freshRequest).ScriptSucceeded && draws == 6 && p.Tasks[1100] == 1 && !p.RecoveryRequired, "explicit fresh acceptance recovers safely");
}
// Failed daily/cooldown rejection messages retain an idle proof at both save boundaries.
foreach (string rejection in new[] { "daily20", "cooldown" })
foreach (bool afterMessage in new[] { false, true })
{
    var clock = new MutableClock();
    var state = Seed(p => { p.Tasks[1108] = 261006L * 256 + (rejection == "daily20" ? 20 : 0); p.Tasks[1112] = clock.Now.ToUnixTimeSeconds(); });
    int draws = 0; bool enabled = false, failed = false; byte[] durable = Bytes(state);
    using var service = Service(state, clock, () =>
    {
        var p = state.WantedLifecycles[1];
        bool atMessage = afterMessage ? p.PendingEffect == "" && p.Events.LastOrDefault()?.Kind == "Talk" : p.PendingEffect == "Talk";
        if (enabled && !failed && atMessage) { failed = true; throw new IOException("fixture rejected acceptance message save"); }
        durable = Bytes(state);
    }, (min, _) => { draws++; return min; });
    var menu = service.Open(1, OpenRequest(state)); enabled = true;
    var oldRequest = new WantedLifecycleChooseRequest { ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision,
        Session = menu.Dialogue!.Session, DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
    var reply = service.Choose(1, oldRequest); var profile = state.WantedLifecycles[1];
    Check(failed && !reply.ScriptSucceeded && profile.Tasks[1100] == 0 && profile.PreActiveFailure is { Entry: "Task_Confirm" }, "failed rejection Talk preserves idle proof " + rejection + afterMessage);
    Check(!service.Choose(1, oldRequest).ScriptSucceeded && draws == 0, "failed rejection request stays consumed");
    // Recover by changing only the explicit test clock: source rolls the daily counter itself.
    clock.Now += rejection == "daily20" ? TimeSpan.FromDays(1) : TimeSpan.FromSeconds(2);
    var restored = Reload(durable); using var restarted = Service(restored, clock, random: (min, _) => { draws++; return min; });
    var fresh = restarted.Open(1, OpenRequest(restored));
    Check(fresh.ScriptSucceeded && restarted.Choose(1, oldRequest).Code == "wanted_lifecycle_revision_stale", "old rejection token denied after restart and new menu");
    var freshRequest = new WantedLifecycleChooseRequest { ProfileGeneration = fresh.ProfileGeneration, Revision = fresh.Revision,
        Session = fresh.Dialogue!.Session, DialogueRevision = fresh.Dialogue.Revision, Option = fresh.Dialogue.Options[0].Token };
    Check(restarted.Choose(1, freshRequest).ScriptSucceeded && draws == 4 && restored.WantedLifecycles[1].Tasks[1100] == 1, "fresh acceptance after rejected message failure " + rejection + afterMessage);
}
// Initial officer failures before reading level or around Say do not poison future acceptance.
foreach (string point in new[] { "read", "before-say", "after-say" })
{
    var state = Seed(); bool failed = false; int draws = 0;
    using var service = Service(state, save: () =>
    {
        var p = state.WantedLifecycles[1];
        bool atMessage = point == "before-say" ? p.PendingEffect == "Say" : point == "after-say" && p.PendingEffect == "" && p.Events.LastOrDefault()?.Kind == "Say";
        if (!failed && atMessage) { failed = true; throw new IOException("fixture initial menu save"); }
    }, random: (min, _) => { draws++; return min; });
    service.ObserveHostForTest = call => { if (point == "read" && !failed && call.Name == "GetLevel") { failed = true; throw new InvalidOperationException("fixture initial menu read"); } };
    var oldRequest = OpenRequest(state); var reply = service.Open(1, oldRequest);
    Check(failed && !reply.ScriptSucceeded && state.WantedLifecycles[1].PreActiveFailure is { Entry: "WantedOfficerMain" }, "failed initial menu classified " + point);
    byte[] after = Bytes(state); service.Open(1, oldRequest);
    Check(Bytes(state).SequenceEqual(after) && draws == 0, "same failed initial request has no repeated effects");
    service.ObserveHostForTest = null; var fresh = service.Open(1, OpenRequest(state));
    Check(fresh.ScriptSucceeded && service.Open(1, oldRequest).Code == "wanted_lifecycle_revision_stale", "fresh initial menu invalidates failed request");
    var freshRequest = new WantedLifecycleChooseRequest { ProfileGeneration = fresh.ProfileGeneration, Revision = fresh.Revision,
        Session = fresh.Dialogue!.Session, DialogueRevision = fresh.Dialogue.Revision, Option = fresh.Dialogue.Options[0].Token };
    Check(service.Choose(1, freshRequest).ScriptSucceeded && draws == 4, "accept after initial source failure " + point);
}
foreach (string callback in new[] { "Task_Show", "Task_Backdrop", "Taks_Exit" })
foreach (bool afterMessage in new[] { false, true })
{
    var state = Seed(); bool enabled = false, failed = false;
    using var service = Service(state, save: () =>
    {
        var p = state.WantedLifecycles[1];
        bool atBoundary = callback == "Taks_Exit" ? p.PendingEntry == callback :
            afterMessage ? p.PendingEffect == "" && p.Events.LastOrDefault()?.Kind == "Talk" : p.PendingEffect == "Talk";
        if (enabled && !failed && atBoundary) { failed = true; throw new IOException("fixture help or exit save"); }
    });
    var menu = service.Open(1, OpenRequest(state)); enabled = true;
    var oldRequest = Choice(menu, callback == "Task_Show" ? "任务流程" : callback == "Task_Backdrop" ? "任务背景" : "在下还有要事");
    var reply = service.Choose(1, oldRequest); service.State(1);
    Check(failed && !reply.ScriptSucceeded && state.WantedLifecycles[1].Tasks[1100] == 0, "idle help or exit failed " + callback + afterMessage);
    Check(!service.Choose(1, oldRequest).ScriptSucceeded, "old help/exit request remains consumed");
    var fresh = service.Open(1, OpenRequest(state));
    Check(fresh.ScriptSucceeded && service.Choose(1, oldRequest).Code == "wanted_lifecycle_revision_stale", "new help/exit menu rejects old token");
    var request = new WantedLifecycleChooseRequest { ProfileGeneration = fresh.ProfileGeneration, Revision = fresh.Revision,
        Session = fresh.Dialogue!.Session, DialogueRevision = fresh.Dialogue.Revision, Option = fresh.Dialogue.Options[0].Token };
    Check(service.Choose(1, request).ScriptSucceeded && state.WantedLifecycles[1].Tasks[1100] == 1, "fresh accept after help/exit failure " + callback + afterMessage);
}
// Message-only appearance is insufficient: a failed terminal prefix can never reopen acceptance.
{
    var state = Seed(); using var service = Service(state); Check(Accept(service, state).ScriptSucceeded, "terminal lockout fixture accepted");
    service.ObserveHostForTest = call => { if (call.Name == "GetReputation") throw new InvalidOperationException("fixture cancel after state reset and Say"); };
    var failed = Cancel(service, state); var p = state.WantedLifecycles[1];
    Check(!failed.ScriptSucceeded && p.Tasks[1100] == 0 && p.RecoveryBlocked && p.PreActiveFailure is null, "terminal message prefix never qualifies as idle recovery");
    service.ObserveHostForTest = null;
    Check(service.Open(1, OpenRequest(state)).Code == "wanted_lifecycle_interrupted_call", "terminal at-most-once fence preserved");
}

// A retained real transition can dispatch after later departure, but only through its exact owned registration.
foreach (bool expired in new[] { false, true })
{
    var state = Seed(); var clock = new MutableClock(); using var service = Service(state, clock);
    Check(Accept(service, state).ScriptSucceeded, "persisted map-entry fixture accepted");
    var p = state.WantedLifecycles[1]; var actor = state.Gameplay.Actors[1];
    Check(WantedMapEntryPersistence.Prepare(state, 1, p.Selection!.Map, 123, 456, out var movement) == "" && movement is not null, "actual transition receipt prepared");
    actor.Map = p.Selection.Map; actor.X = 123; actor.Y = 456; actor.Revision++; movement!.Capture(state);
    var receipt = state.WantedMapEntries[1];
    actor.Map = 100; actor.X = 1; actor.Y = 1; actor.Revision++; // Actual later departure preserves the earlier receipt.
    WantedMapEntryPersistence.Validate(state);
    var copy = JsonSerializer.Deserialize<StoredWantedMapEntry>(JsonSerializer.SerializeToUtf8Bytes(receipt, BusinessStore.Json), BusinessStore.Json)!;
    byte[] before = Bytes(state);
    Check(!service.ObserveAuthoritativeMapEntry(copy) && Bytes(state).SequenceEqual(before), "equal unowned receipt copy cannot dispatch");
    foreach (var mutate in new Action<StoredWantedMapEntry>[] { r => r.CharacterGeneration++, r => r.ProfileGeneration++, r => r.RegionHandle++,
        r => r.RegionRegistrationId = new string('f', 64), r => r.ActorRevision = actor.Revision + 1, r => r.ActorRevision = 1,
        r => r.ProfileRevision = p.Revision + 1, r => r.ProfileRevision = 1, r => r.ActorRevision = actor.Revision,
        r => r.PreviousMap = r.EnteredMap, r => r.PreviousMap = 0, r => r.PreviousMap = 999999, r => r.EnteredMap = 100 })
    {
        var invalid = JsonSerializer.Deserialize<StoredWantedMapEntry>(JsonSerializer.SerializeToUtf8Bytes(receipt, BusinessStore.Json), BusinessStore.Json)!;
        mutate(invalid); state.WantedMapEntries[1] = invalid; byte[] invalidBefore = Bytes(state);
        Check(!service.ObserveAuthoritativeMapEntry(invalid) && Bytes(state).SequenceEqual(invalidBefore), "receipt binding failure has no side effects");
    }
    state.WantedMapEntries[1] = receipt;
    if (expired) clock.Now += TimeSpan.FromSeconds(1800);
    Check(service.ObserveAuthoritativeMapEntry(receipt), "stored actual arrival survives departure and dispatches once");
    Check(expired ? p.Stage == "expired" && p.Timer500!.State == "fired" : p.Stage == "spawn-unsupported" && p.Region600!.State == "fired",
        "receipt honors expiry precedence and genuine unsupported spawn boundary");
    Check(p.Tasks[1105] == 0 && !service.ObserveAuthoritativeMapEntry(receipt), "retained receipt cannot create fake identity or repeat dispatch");
}

Console.WriteLine("WantedLifecycle: " + assertions + " assertions passed");

sealed class MutableClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2026, 10, 6, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}
