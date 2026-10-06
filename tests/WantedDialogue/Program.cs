using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 2) throw new ArgumentException("repository-root original-source-root required");
var root = Path.GetFullPath(args[0]); var source = Path.GetFullPath(args[1]);
var catalog = WantedKillerCatalog.Load(Path.Combine(root, "server-business/Online/MonsterConfiguration/Sources"));
int assertions = 0;
void Check(bool value, string name) { assertions++; if (!value) throw new Exception("wanted_dialogue:" + name); }
void Denied(Action action, string name)
{
    assertions++; try { action(); } catch (InvalidDataException) { return; }
    throw new Exception("wanted_dialogue_missing_rejection:" + name);
}
byte[] CloneBytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
OnlineState Reload(byte[] bytes) => JsonSerializer.Deserialize<OnlineState>(bytes, BusinessStore.Json)!;
OnlineState Empty(int count = 2)
{
    var state = new OnlineState();
    for (uint i = 1; i <= count; i++)
    {
        state.Characters.Add(i, new(i, "fixture", "角色" + i, "trusted-existing-state", "isolated test", []));
        state.Gameplay.Actors.Add(i, new() { Id = i, Generation = 1, Level = 70, Map = 100, X = 1, Y = 1, Skills = [] });
    }
    return state;
}
ImportedWantedAssignment Input(uint actor = 1)
{
    var pick = catalog.ResolveSelection(70, 1036, catalog.EligiblePositions(70)[0].PositionId);
    return new()
    {
        CharacterId = actor, CharacterGeneration = 1, TargetIdentity = 80 + actor, TargetGeneration = 7,
        TargetName = "杀手测试", PlayerSex = "少侠", SourceCommit = WantedQuestSource.Commit,
        KillerId = pick.Template.KillerId, PositionId = pick.Position.PositionId, TemplateName = pick.Template.TemplateName,
        Map = pick.Position.MapId, RawWorldX = pick.Position.RawWorldX, RawWorldY = pick.Position.RawWorldY,
        RawSpawnArguments = [pick.Position.MapId, pick.Position.RawWorldX, pick.Position.RawWorldY, -1, 1, 1, 450],
        ScriptBinding = WantedQuestContext.TalkScript, LifetimeSeconds = 1800, Timer500Handle = 9500 + actor,
        Timer500Active = true, Tasks = new() { [1100] = 1, [1105] = 80 + actor }
    };
}
TrustedWantedImport Grant(params ImportedWantedAssignment[] items) => new()
{ Version = 1, ProvenanceKind = "trusted-existing-state", ProvenanceDescription = "explicit bounded source-dialogue test context", Assignments = items.ToList() };
OnlineState Seed()
{
    var state = Empty(); WantedDialogueService.Import(state, Grant(Input()), catalog); return state;
}
WantedOpenRequest OpenRequest(OnlineState state, uint actor = 1)
{
    var a = state.Wanted[actor]; return new() { AssignmentId = a.AssignmentId, TargetGeneration = a.TargetGeneration, Revision = a.Revision };
}
WantedChooseRequest ChooseRequest(OnlineState state, WantedReply reply, int option = 0, uint actor = 1) => new()
{
    AssignmentId = state.Wanted[actor].AssignmentId, Session = reply.Dialogue!.Session,
    DialogueRevision = reply.Dialogue.Revision, Option = reply.Dialogue.Options[option].Token
};

// Source identity and finite module, retaining GBK rather than re-encoding Lua strings.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk = Encoding.GetEncoding(936);
byte[] module = WantedQuestSource.BuildBytes(source); string text = gbk.GetString(module);
Check(text.Contains("function WantedTargetMain()") && text.Contains("function Killer_Fight()") && text.Contains("function Killer_Exit()"), "finite entries");
Check(!text.Contains("Include(") && !text.Contains("function CreateKiller(") && !text.Contains("function Task_Confirm(") && !text.Contains("KillerAward()"), "no unsupported helper graph");
Check(module.AsSpan().IndexOf(gbk.GetBytes("大爷饶命")) >= 0 && module.AsSpan().IndexOf(Encoding.UTF8.GetBytes("大爷饶命")) < 0, "original GBK Lua strings");
string temp = Path.Combine(Path.GetTempPath(), "wanted-source-" + Guid.NewGuid().ToString("N"));
try
{
    string dir = Path.Combine(temp, "script/task/killer"); Directory.CreateDirectory(dir);
    foreach (string name in new[] { "killer_head.lua", "killer_talk.lua" }) File.Copy(Path.Combine(source, "script/task/killer", name), Path.Combine(dir, name));
    string talk = Path.Combine(dir, "killer_talk.lua"); var original = File.ReadAllBytes(talk);
    original[0] ^= 1; File.WriteAllBytes(talk, original);
    Denied(() => WantedQuestSource.BuildBytes(temp), "source byte tamper");
    File.WriteAllBytes(talk, new byte[128 * 1024 + 1]);
    Denied(() => WantedQuestSource.BuildBytes(temp), "source one byte over budget");
}
finally { Directory.Delete(temp, true); }

// Missing old-save context remains unknown. Explicit imports are atomic and source-bound.
{
    var state = Empty(); using var service = new WantedDialogueService(state, catalog, source, () => { });
    Check(service.State(1).State is null && service.State(1).Code == "wanted_state_unknown", "old save unknown");
    var bad = Input(); bad.Tasks.Remove(1105); Denied(() => WantedDialogueService.Import(state, Grant(bad), catalog), "missing task");
    Check(state.Wanted.Count == 0, "failed import atomic");
    bad = Input(); bad.RawSpawnArguments[6] = 449; Denied(() => WantedDialogueService.Import(state, Grant(bad), catalog), "spawn tuple tamper");
    bad = Input(); bad.TemplateName += "X"; Denied(() => WantedDialogueService.Import(state, Grant(bad), catalog), "template source binding");
    bad = Input(); bad.CharacterGeneration = 2; Denied(() => WantedDialogueService.Import(state, Grant(bad), catalog), "foreign generation import");
    bad = Input(); bad.PlayerSex = "男"; Denied(() => WantedDialogueService.Import(state, Grant(bad), catalog), "unsupported source GetPlayerSex result");
    bad = Input(); bad.Timer500Handle = 0; Denied(() => WantedDialogueService.Import(state, Grant(bad), catalog), "unknown timer handle");
    bad = Input(); bad.Tasks[1105] = 999; WantedDialogueService.Import(state, Grant(bad), catalog);
    Check(state.Wanted[1].Tasks[1105] == 999, "explicit source guard context retained");
    Denied(() => WantedDialogueService.Import(state, Grant(Input()), catalog), "cannot overwrite consumed assignment");
    var changed = Reload(CloneBytes(state)); changed.Wanted[1].TemplateName += "X";
    Denied(() => { using var unused = new WantedDialogueService(changed, catalog, source, () => { }); }, "reload revalidates source binding");
}

foreach (int draw in new[] { 91, 100 })
{
    var state = Seed(); int randomCalls = 0, saves = 0; byte[] durable = CloneBytes(state);
    using var service = new WantedDialogueService(state, catalog, source, () => { saves++; durable = CloneBytes(state); },
        random: (min, max) => { Check(min == 1 && max == 100, "original random interval"); randomCalls++; return draw; });
    var opened = service.Open(1, OpenRequest(state));
    Check(opened.ScriptSucceeded && opened.Saved && opened.Dialogue is { Options.Count: 2 } && opened.Dialogue.Title.Contains("杀手测试"), "source main dialogue " + draw);
    Check(randomCalls == 0, "main never draws");
    var request = ChooseRequest(state, opened); var chosen = service.Choose(1, request);
    Check(chosen.ScriptSucceeded && chosen.Saved && chosen.Code == "" && chosen.State!.Tasks[1100] == 2, "source noncombat success " + draw);
    Check(chosen.Events.Select(e => e.Kind).SequenceEqual(new[] { "Random", "Say", "SetTask", "TaskTip", "GetTrigger", "RemoveTrigger", "SetNpcScript", "SetNpcLifeTime" }), "ordered source effects " + draw);
    Check(chosen.Dialogue is { Options.Count: 0 } && chosen.Dialogue.Title.Contains("大爷饶命"), "result source message retained");
    Check(!chosen.State!.Timer500Active && !chosen.State.Target.Active && chosen.State.Target.LifetimeSeconds == 0 && chosen.State.Target.ScriptBinding == "", "logical target terminal");
    Check(service.Choose(1, request).Code == "wanted_session_stale" && randomCalls == 1, "consumed option replay blocked");
    using var restored = new WantedDialogueService(Reload(durable), catalog, source, () => { }, random: (_, _) => throw new Exception("reroll"));
    Check(restored.State(1).State!.Tasks[1100] == 2 && !restored.State(1).State!.CanOpen, "persisted terminal state");
    Check(saves >= 11, "reservation and ordered checkpoints");
}

// 1..90 preserves Say and script switch, then fails exactly at unsupported combat.
foreach (int draw in new[] { 1, 90 })
{
    var state = Seed(); int calls = 0; using var service = new WantedDialogueService(state, catalog, source, () => { }, random: (_, _) => { calls++; return draw; });
    var opened = service.Open(1, OpenRequest(state)); var request = ChooseRequest(state, opened); var reply = service.Choose(1, request);
    Check(!reply.ScriptSucceeded && reply.Saved && reply.Code == "wanted_combat_unsupported", "unsupported source combat " + draw);
    Check(reply.Events.Select(x => x.Kind).SequenceEqual(new[] { "Random", "Say", "SetNpcScript" }), "combat partial prefix " + draw);
    Check(reply.State!.Tasks[1100] == 1 && reply.State.Timer500Active && reply.State.Target.ScriptBinding == WantedQuestContext.FightScript && reply.State.Target.Active, "no fake combat success");
    Check(!service.Open(1, OpenRequest(state)).ScriptSucceeded && calls == 1, "cannot reopen and reroll");
}

// Original source guards run inside Lua, and never draw or mutate when false.
foreach (bool wrongTarget in new[] { false, true })
{
    var state = Seed(); if (wrongTarget) state.Wanted[1].Tasks[1105] = 999; else state.Wanted[1].Tasks[1100] = 0;
    using var service = new WantedDialogueService(state, catalog, source, () => { }, random: (_, _) => throw new Exception("guard drew"));
    var opened = service.Open(1, OpenRequest(state)); var reply = service.Choose(1, ChooseRequest(state, opened));
    Check(reply.ScriptSucceeded && reply.Events.Count == 1 && reply.Events[0].Kind == "Say" && reply.Events[0].Text.Contains("滚一边去"), "real Lua source guard");
    Check(reply.State!.Target.ScriptBinding == WantedQuestContext.TalkScript && reply.State.Timer500Active, "source guard no target effect");
}
{
    var state = Seed(); using var service = new WantedDialogueService(state, catalog, source, () => { }, random: (_, _) => throw new Exception("exit drew"));
    var opened = service.Open(1, OpenRequest(state)); var reply = service.Choose(1, ChooseRequest(state, opened, 1));
    Check(reply.ScriptSucceeded && reply.Events.Count == 0 && reply.Dialogue is null, "original empty exit");
}

// Owner, generation, assignment, revision, expiry and opaque option fences.
{
    var state = Seed(); var clock = new ManualClock(); int calls = 0;
    using var service = new WantedDialogueService(state, catalog, source, () => { }, clock, (_, _) => { calls++; return 100; });
    var opened = service.Open(1, OpenRequest(state)); var request = ChooseRequest(state, opened);
    Check(request.Session.Length == 64 && request.Option.Length == 64 && request.Option != request.Session, "opaque independent tokens");
    Check(service.Choose(2, request).Code == "wanted_session_stale", "foreign actor token");
    Check(service.Choose(1, request with { Option = "Killer_Fight" }).Code == "wanted_choice_malformed", "wire function forbidden");
    Check(service.Choose(1, request with { Option = new string('f', 64) }).Code == "wanted_option_stale", "unissued token");
    Check(service.Choose(1, request with { DialogueRevision = request.DialogueRevision + 1 }).Code == "wanted_session_stale", "dialogue revision");
    var staleOpen = OpenRequest(state); opened = service.Open(1, staleOpen);
    Check(service.Open(1, staleOpen).Code == "wanted_assignment_stale", "assignment revision");
    Check(service.Choose(1, request).Code == "wanted_session_stale", "replaced session");
    request = ChooseRequest(state, opened); clock.Advance(WantedDialogueService.SessionLifetime);
    Check(service.Choose(1, request).Code == "wanted_session_expired" && calls == 0, "exact expiry boundary");
    opened = service.Open(1, OpenRequest(state)); request = ChooseRequest(state, opened); state.Gameplay.Actors[1].Revision++;
    Check(service.Choose(1, request).Code == "wanted_context_stale" && calls == 0, "actor revision changed");
    opened = service.Open(1, OpenRequest(state)); request = ChooseRequest(state, opened); state.Wanted[1].TargetGeneration++;
    Check(service.Choose(1, request).Code == "wanted_context_stale", "target generation changed");
    opened = service.Open(1, OpenRequest(state)); request = ChooseRequest(state, opened); state.Gameplay.Actors[1].Generation++;
    Check(service.Choose(1, request).Code == "wanted_context_stale", "owner generation changed");
    state.Gameplay.Actors[1].Generation--; service.Detach(1);
    Check(service.Choose(1, request).Code == "wanted_session_stale", "logout detaches");
}

// Fail before reservation: no Lua message or random draw. Fail during effects:
// true memory prefix stays dirty, retry saves it, durable partial prefix never replays.
{
    var state = Seed(); bool fail = true; int calls = 0;
    using var service = new WantedDialogueService(state, catalog, source, () => { if (fail) throw new IOException("fixture save failure"); }, random: (_, _) => { calls++; return 91; });
    var result = service.Open(1, OpenRequest(state));
    Check(!result.ScriptSucceeded && !result.Saved && result.Dialogue is null && result.Events.Count == 0 && calls == 0, "reservation failure executes nothing");
    fail = false; result = service.State(1);
    Check(result.Saved && !result.State!.CanOpen && result.State.AvailabilityCode == "wanted_interrupted_call", "reservation retry remains fail stopped");
}
{
    var state = Seed(); bool fail = false; int calls = 0; byte[] durable = CloneBytes(state);
    using var service = new WantedDialogueService(state, catalog, source, () =>
    {
        if (fail && state.Wanted[1].Events.LastOrDefault()?.Kind == "SetNpcScript") throw new IOException("fixture partial save failure");
        durable = CloneBytes(state);
    }, random: (_, _) => { calls++; return 91; });
    var opened = service.Open(1, OpenRequest(state)); var request = ChooseRequest(state, opened); fail = true;
    var reply = service.Choose(1, request);
    Check(!reply.ScriptSucceeded && !reply.Saved && reply.Code == "wanted_save_failed", "partial save error surfaced");
    Check(reply.State!.Tasks[1100] == 2 && !reply.State.Timer500Active && reply.State.Target.ScriptBinding == "" && reply.State.Target.Active, "true unsaved partial prefix");
    Check(reply.Events.Last().Kind == "SetNpcScript" && !reply.Events.Any(x => x.Kind == "SetNpcLifeTime"), "stop exactly after failed checkpoint");
    var restoredState = Reload(durable); using var restored = new WantedDialogueService(restoredState, catalog, source, () => { }, random: (_, _) => throw new Exception("reload reroll"));
    Check(restored.State(1).State!.Tasks[1100] == 2 && !restored.State(1).State!.Timer500Active && restored.State(1).State!.Target.ScriptBinding == WantedQuestContext.TalkScript, "durable preceding prefix");
    Check(!restored.Open(1, OpenRequest(restoredState)).ScriptSucceeded, "durable pending call refuses replay");
    fail = false; reply = service.State(1);
    Check(reply.Saved && reply.State!.Target.ScriptBinding == "" && reply.State.Target.Active && !reply.State.CanOpen, "dirty retry saves actual partial state");
    Check(service.Choose(1, request).Code == "wanted_session_stale" && calls == 1, "save retry cannot replay consumed option");
}
{
    var state = Seed(); bool failRandom = false; int calls = 0;
    using var service = new WantedDialogueService(state, catalog, source, () =>
    { if (failRandom && state.Wanted[1].Events.LastOrDefault()?.Kind == "Random") throw new IOException("random checkpoint failure"); }, random: (_, _) => { calls++; return 90; });
    var opened = service.Open(1, OpenRequest(state)); failRandom = true;
    var reply = service.Choose(1, ChooseRequest(state, opened));
    Check(reply.Events.Count == 1 && reply.Events[0].Kind == "Random" && !reply.ScriptSucceeded, "random failure before Say");
    failRandom = false; Check(!service.Open(1, OpenRequest(state)).ScriptSucceeded && calls == 1, "random failure cannot reroll on reopen");
}

// Once-only persistence failures are still terminal for the accepted invocation.
foreach (string failAt in new[] { "Random", "SetTask", "completion" })
{
    var state = Seed(); bool armed = false, failed = false; int calls = 0; byte[] durable = CloneBytes(state);
    using var service = new WantedDialogueService(state, catalog, source, () =>
    {
        var a = state.Wanted[1];
        if (armed && !failed && (failAt == "completion" ? a.PendingEntry == "" : a.Events.LastOrDefault()?.Kind == failAt))
        { failed = true; throw new IOException("once-only checkpoint failure"); }
        durable = CloneBytes(state);
    }, random: (_, _) => { calls++; return 91; });
    var opened = service.Open(1, OpenRequest(state)); var request = ChooseRequest(state, opened); armed = true;
    var reply = service.Choose(1, request);
    Check(failed && reply.Code == "wanted_save_failed" && calls == 1, "one-time failure surfaced " + failAt);
    Check(reply.ScriptSucceeded == (failAt == "completion"), "actual source completion " + failAt);
    Check(reply.Saved == (failAt != "completion"), "true snapshot save status " + failAt);
    if (failAt == "Random") Check(reply.Events.Count == 1 && reply.State!.Tasks[1100] == 1, "no post-draw effects on failure");
    if (failAt == "SetTask") Check(reply.State!.Tasks[1100] == 2 && reply.State.Timer500Active && reply.Events.Last().Kind == "SetTask", "set-task stopped prefix");
    if (failAt == "completion") Check(reply.State!.Tasks[1100] == 2 && !reply.State.Target.Active, "completion failure keeps full effects");
    var restoredState = Reload(durable);
    using var restored = new WantedDialogueService(restoredState, catalog, source, () => { }, random: (_, _) => throw new Exception("once-only reload reroll"));
    Check(!restored.Open(1, OpenRequest(restoredState)).ScriptSucceeded, "one-time failure reload cannot execute " + failAt);
    Check(service.State(1).Saved && !service.Open(1, OpenRequest(state)).ScriptSucceeded && calls == 1, "one-time failure retry cannot reroll " + failAt);
}

// Source task storage is signed int32 even though the generic Lua ABI is int64.
{
    var state = Empty(); var input = Input(); input.TargetIdentity = int.MaxValue; input.Tasks[1105] = int.MaxValue;
    input.Tasks[1114] = int.MaxValue; input.Tasks[1115] = int.MinValue; input.Timer500Handle = int.MaxValue;
    WantedDialogueService.Import(state, Grant(input), catalog);
    using var service = new WantedDialogueService(state, catalog, source, () => { }, random: (_, _) => 100);
    var opened = service.Open(1, OpenRequest(state)); var reply = service.Choose(1, ChooseRequest(state, opened));
    Check(reply.ScriptSucceeded && reply.State!.Tasks[1100] == 2, "int32 maximum target/task still equal in source");
    Check(reply.State!.Tasks[1114] == int.MaxValue && reply.State.Tasks[1115] == int.MinValue, "signed task bounds retained");
    Check(reply.Events.Single(x => x.Kind == "RemoveTrigger").Value == int.MaxValue, "NEW timer int32 maximum admitted");
    var restoredState = Reload(CloneBytes(state));
    using var restored = new WantedDialogueService(restoredState, catalog, source, () => { });
    Check(restored.State(1).State!.Tasks[1115] == int.MinValue, "negative unrelated task survives reload");
}
{
    var state = Empty(); var input = Input(); input.Tasks[1105] = int.MinValue;
    WantedDialogueService.Import(state, Grant(input), catalog);
    using var service = new WantedDialogueService(state, catalog, source, () => { }, random: (_, _) => throw new Exception("negative guard drew"));
    var opened = service.Open(1, OpenRequest(state)); var reply = service.Choose(1, ChooseRequest(state, opened));
    Check(reply.ScriptSucceeded && reply.Events.Count == 1 && reply.State!.Tasks[1105] == int.MinValue, "negative target task reaches original false guard");
}
foreach (long value in new[] { (long)int.MinValue - 1, (long)int.MaxValue + 1 })
{
    foreach (int task in new[] { 1105, 1115 })
    {
        var state = Empty(); var input = Input(); input.Tasks[task] = value;
        Denied(() => WantedDialogueService.Import(state, Grant(input), catalog), "one-past signed task import " + task + ":" + value);
        var loaded = Seed(); loaded.Wanted[1].Tasks[task] = value;
        Denied(() => { using var unused = new WantedDialogueService(Reload(CloneBytes(loaded)), catalog, source, () => { }); }, "one-past task reload " + task + ":" + value);
    }
}
foreach (long value in new[] { 0L, (long)int.MinValue, (long)int.MaxValue + 1 })
{
    var state = Empty(); var input = Input(); input.TargetIdentity = value;
    Denied(() => WantedDialogueService.Import(state, Grant(input), catalog), "out-of-range target import " + value);
    var loaded = Seed(); loaded.Wanted[1].TargetIdentity = value;
    Denied(() => { using var unused = new WantedDialogueService(Reload(CloneBytes(loaded)), catalog, source, () => { }); }, "out-of-range target reload " + value);
    input = Input(); input.Timer500Handle = value;
    Denied(() => WantedDialogueService.Import(state, Grant(input), catalog), "NEW timer range import " + value);
    loaded = Seed(); loaded.Wanted[1].Timer500Handle = value;
    Denied(() => { using var unused = new WantedDialogueService(Reload(CloneBytes(loaded)), catalog, source, () => { }); }, "NEW timer range reload " + value);
}

// Save callbacks must not reenter even outside active Lua execution. These callbacks
// propagate the rejection so no attempted reservation/completion/retry is called saved.
foreach (string phase in new[] { "reservation", "completion", "retry" })
foreach (string operation in new[] { "State", "Open", "Close", "Dispose" })
{
    var state = Seed(); WantedDialogueService? service = null; bool armed = true, initialRetryFailure = phase == "retry", rejected = false;
    int attempted = 0, randomCalls = 0;
    service = new WantedDialogueService(state, catalog, source, () =>
    {
        if (initialRetryFailure) { initialRetryFailure = false; throw new IOException("prime dirty retry"); }
        bool shouldAttempt = phase is "reservation" or "retry" || state.Wanted[1].PendingEntry == "";
        if (!armed || !shouldAttempt) return;
        attempted++;
        try
        {
            switch (operation)
            {
                case "State": service!.State(1); break;
                case "Open": service!.Open(1, OpenRequest(state)); break;
                case "Close": service!.Close(1); break;
                case "Dispose": service!.Dispose(); break;
            }
        }
        catch (InvalidOperationException ex) when (ex.Message == "wanted_service_reentry") { rejected = true; throw; }
    }, random: (_, _) => { randomCalls++; return 100; });
    using (service)
    {
        var reply = service.Open(1, OpenRequest(state));
        if (phase == "retry") reply = service.State(1);
        Check(attempted == 1 && rejected && randomCalls == 0, "checkpoint reentry rejected " + phase + ":" + operation);
        Check(!reply.Saved && reply.Code == "wanted_save_failed", "checkpoint reentry not marked saved " + phase + ":" + operation);
        Check(reply.ScriptSucceeded == (phase == "completion"), "checkpoint phase source status " + phase + ":" + operation);
        Check(reply.Events.Count == (phase == "completion" ? 1 : 0), "checkpoint reentry has no extra source effects " + phase + ":" + operation);
        armed = false;
        Check(service.State(1).Saved && service.Close(1).Saved, "checkpoint fence finally clears and disposal was rejected " + phase + ":" + operation);
    }
}

// Explicit budgets and retained history do not discard current invocation results.
{
    var state = Seed(); using var service = new WantedDialogueService(state, catalog, source, () => { });
    for (int i = 0; i < WantedDialogueService.MaximumEvents + 2; i++)
    {
        var reply = service.Open(1, OpenRequest(state));
        Check(reply.ScriptSucceeded && reply.Events.Count == 1, "current open event retained " + i);
    }
    Check(state.Wanted[1].Events.Count == WantedDialogueService.MaximumEvents && state.Wanted[1].Events[0].Sequence == 3, "bounded explicit recent journal");
    state.Wanted[1].Revision = WantedDialogueService.MaximumRevision;
    Check(service.Open(1, OpenRequest(state)).Code == "wanted_revision_budget", "revision admission");
    state.Wanted[1].Revision = 1; state.Wanted[1].Events.Add(state.Wanted[1].Events[^1]);
    Denied(() => WantedDialogueService.Validate(state.Wanted, state), "event count schema");
    Denied(() => WantedDialogueService.Validate(null, state), "null is not old empty state");
}
{
    var state = Empty(400); var templateState = Seed();
    var template = templateState.Wanted[1]; template.ProvenanceDescription = new string('a', 512);
    int bytes = 0; uint id = 1;
    while (bytes <= WantedDialogueService.MaximumBytes - WantedDialogueService.InvocationReserveBytes)
    {
        var item = JsonSerializer.Deserialize<StoredWantedAssignment>(JsonSerializer.SerializeToUtf8Bytes(template, BusinessStore.Json), BusinessStore.Json)!;
        item.CharacterId = id; item.TargetIdentity = 80 + id; item.AssignmentId = id.ToString("x64"); item.Tasks[1105] = item.TargetIdentity;
        state.Wanted.Add(id++, item); bytes = JsonSerializer.SerializeToUtf8Bytes(state.Wanted, BusinessStore.Json).Length;
    }
    WantedDialogueService.Validate(state.Wanted, state);
    Check(bytes <= WantedDialogueService.MaximumBytes && bytes > WantedDialogueService.MaximumBytes - WantedDialogueService.InvocationReserveBytes, "real near-limit valid snapshot");
    int before = state.Wanted.Count;
    Denied(() => WantedDialogueService.Import(state, Grant(Input(id)), catalog), "import must preserve invocation reserve");
    Check(state.Wanted.Count == before, "near-limit import atomic");
    using var service = new WantedDialogueService(state, catalog, source, () => throw new Exception("budget admission must precede save"));
    Check(service.Open(1, OpenRequest(state)).Code == "wanted_metadata_budget" && state.Wanted[1].Revision == 1, "metadata budget before reservation/effects");
}
{
    var state = Empty(WantedDialogueService.MaximumSessions + 1);
    var items = Enumerable.Range(1, WantedDialogueService.MaximumSessions + 1).Select(i => Input((uint)i)).ToArray();
    foreach (var batch in items.Chunk(100)) WantedDialogueService.Import(state, Grant(batch), catalog);
    using var service = new WantedDialogueService(state, catalog, source, () => { });
    for (uint actor = 1; actor <= WantedDialogueService.MaximumSessions; actor++)
        Check(service.Open(actor, OpenRequest(state, actor)).ScriptSucceeded, "session admitted " + actor);
    uint overflow = WantedDialogueService.MaximumSessions + 1;
    Check(service.Open(overflow, OpenRequest(state, overflow)).Code == "wanted_session_budget", "session cap before Lua");
    service.Detach(1);
    Check(service.Open(overflow, OpenRequest(state, overflow)).ScriptSucceeded, "detach frees session capacity");
}
Console.WriteLine(JsonSerializer.Serialize(new { success = true, assertions,
    scope = "pinned GBK original main/Fight/Exit in protected Lua55; logical trusted-import state, bounded opaque sessions, ordered fail-stop persistence; no original GS or combat" }));

sealed class ManualClock : TimeProvider
{
    private DateTimeOffset _now = new(2026, 10, 6, 0, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now;
    internal void Advance(TimeSpan duration) => _now += duration;
}
