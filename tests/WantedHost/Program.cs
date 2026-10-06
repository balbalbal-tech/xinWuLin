using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args is ["--serve", ..])
{
    await WantedServeFixture.Run(args[1..]);
    return;
}
if (args.Length != 5) throw new ArgumentException("npc-data maps-pak original-wanted-source catalog-source fresh-report-output");
var suite = new WantedHostSuite(args);
await suite.Run();

internal sealed class WantedHostSuite
{
    private const string FightLabel = "我就是瞅了，你来宰我啊，我好怕怕！";
    private const string ExitLabel = "对不起，我只是路过！";
    private readonly string _data, _maps, _source, _catalogRoot, _output;
    private readonly string _fixtures = Path.Combine(Path.GetTempPath(), "wanted-host-" + Guid.NewGuid().ToString("N"));
    // Random fixture secret lives in memory only. Reports never contain credentials,
    // hashes, session tokens, assignment tokens, account snapshots or save files.
    private readonly string _password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    private readonly WantedKillerCatalog _catalog;
    private readonly List<string> _passed = [];
    private int _assertions;

    internal WantedHostSuite(string[] args)
    {
        _data = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]);
        _source = Path.GetFullPath(args[2]); _catalogRoot = Path.GetFullPath(args[3]);
        _output = Path.GetFullPath(args[4]);
        if (Directory.Exists(_output)) throw new InvalidOperationException("fresh_report_output_required");
        _catalog = WantedKillerCatalog.Load(_catalogRoot);
        Directory.CreateDirectory(_output); Directory.CreateDirectory(_fixtures);
    }

    internal async Task Run()
    {
        try
        {
            await Test("trusted-import-exact-source-tuple-and-single-store", ImportChecks);
            await Test("real-tcp-auth-selection-ownership-strict-payloads", AuthorityChecks);
            await Test("original-surrender-draw-91-persistent-order-and-relogin", () => Surrender(91));
            await Test("original-surrender-draw-100-persistent-order-and-relogin", () => Surrender(100));
            await Test("draw-90-preserves-source-prefix-without-combat-or-rewards", UnsupportedFight);
            await Test("original-task-and-target-guard-does-not-draw", SourceGuards);
            await Test("stale-expired-generation-and-revision-capabilities", ContextChecks);
            await Test("replace-close-logout-relogin-revoke-dialogue-capabilities", DetachChecks);
            await Test("failed-reservation-never-enters-random-or-source-effects", ReservationFailure);
            await Test("failed-random-checkpoint-remains-blocked-after-recovery", RecoverInterrupted);
            await Test("durable-interrupted-reservation-reload-prevents-reroll", ReloadInterrupted);
            await Test("older-save-without-wanted-preserves-business-and-training", OldSave);
            string report = JsonSerializer.Serialize(new
            {
                scenarios = _passed.Count, assertions = _assertions, passed = _passed,
                transport = "actual loopback TCP through BusinessServer and one BusinessStore",
                authentication = "real isolated local registration and password login; random memory-only fixture passwords",
                sourceCommit = WantedQuestSource.Commit,
                sourceRuntime = "official Lua 5.5.1 finite GBK wanted main/Fight/Exit module",
                fixture = "NEW explicit logical audited target context; no spawned world monster or original combat actor",
                verifiedTuple = new { level = 70, killerId = 1036, positionId = 1001, map = 204, x = 1453, y = 3468, rawArguments = new long[] { 204, 1453, 3468, -1, 1, 1, 450 } },
                boundaries = new[] { "No original GS process executed", "No original monster HP, movement, combat, kill attribution or rewards implemented", "No credentials, credential hashes, tokens or save snapshots exported" }
            }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(_output, "report.json"), report);
            Console.WriteLine(report);
        }
        finally
        {
            // All persistent fixture accounts are isolated and disposable. Keep only
            // the explicitly sanitized test report, including after a failed run.
            Directory.Delete(_fixtures, true);
        }
    }

    private void Check(bool value, string name)
    {
        _assertions++;
        if (!value) throw new InvalidOperationException("wanted_host_assertion:" + name);
    }
    private void Throws<T>(Action action, string name) where T : Exception
    {
        try { action(); }
        catch (T) { _assertions++; return; }
        throw new InvalidOperationException("wanted_host_missing_rejection:" + name);
    }
    private async Task Test(string name, Func<Task> action)
    {
        await action(); _passed.Add(name); Console.WriteLine("PASS " + name);
    }
    private BusinessServer Server(string path, TimeProvider? clock = null, bool wanted = true) =>
        new(new(_data, path, _maps, 0, wanted ? _source : null, wanted ? _catalogRoot : null), clock);
    private static string Snapshot(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
    private static string NonWanted(BusinessServer server) => Snapshot(new
    {
        server.Store.State.Characters, server.Store.State.Gameplay, server.Store.State.Training,
        server.Store.State.NextCharacterId, server.Store.State.Mode, server.Store.State.Version
    });
    private static bool Token(string value) => value.Length == 64 && value.All(c => char.IsAsciiDigit(c) || c is >= 'a' and <= 'f');

    private async Task<string> Register(string name)
    {
        string path = Path.Combine(_fixtures, name);
        await using var server = Server(path, wanted: false);
        await server.StartAsync();
        await using var a = await TcpFixture.Connect(server.Port);
        await using var b = await TcpFixture.Connect(server.Port);
        foreach (var entry in new[] { (a, "alice"), (b, "bobby") })
        {
            var reply = (await entry.Item1.Call(Op.AuthRegister, new AuthRequest { Username = entry.Item2, Password = _password })).Json<AuthResult>();
            Check(reply.Success && reply.Characters.Count == 0, "real registration invents no character");
        }
        Check(!File.ReadAllText(Path.Combine(path, "business-world.json")).Contains(_password, StringComparison.Ordinal), "fixture password never plaintext on disk");
        Throws<IOException>(() => { using var second = new BusinessStore(path); }, "live server excludes competing store/import owner");
        return path;
    }
    private static ImportedActor Actor(string account, string name) => new()
    {
        Account = account, Name = name, Level = 70, Map = 100, X = 1607, Y = 2970,
        AuthorizedBusinessNpcs = [NpcLearningService.LiFengShou.Token.Key],
        Skills = [new(3, 69, 79, 0)],
        Economy = new() { Cash = 1234567, ForgetTask1941 = 0, Skill3Recipes = [501, 502] },
        Travel = new() { FightState = 1, PartyId = null, InteractionDomain = "owned-npc-only" }
    };
    private static TrustedCharacterImport Characters() => new()
    {
        Version = 1, ProvenanceKind = "new-test-fixture",
        ProvenanceDescription = "Explicit NEW isolated level-70 actors at existing map-100 business station; no original initial values inferred",
        Characters = [Actor("alice", "通缉甲角色"), Actor("bobby", "通缉乙角色")]
    };
    private ImportedWantedAssignment Assignment(uint character) => new()
    {
        CharacterId = character, CharacterGeneration = 1, TargetIdentity = 8800 + character, TargetGeneration = 3,
        TargetName = character == 1 ? "通缉甲目标" : "通缉乙目标", PlayerSex = "少侠",
        SourceCommit = WantedQuestSource.Commit, KillerId = 1036, PositionId = 1001,
        TemplateName = _catalog.ResolveSelection(70, 1036, 1001).Template.TemplateName,
        Map = 204, RawWorldX = 1453, RawWorldY = 3468, RawSpawnArguments = [204, 1453, 3468, -1, 1, 1, 450],
        ScriptBinding = WantedQuestContext.TalkScript, LifetimeSeconds = 450,
        Timer500Handle = 9500 + character, Timer500Active = true,
        Tasks = new() { [1100] = 1, [1105] = 8800 + character }
    };
    private static TrustedWantedImport Import(params ImportedWantedAssignment[] assignments) => new()
    {
        Version = 1, ProvenanceKind = "new-test-fixture",
        ProvenanceDescription = "NEW logical audited target contexts from an explicit verified catalog tuple; not world spawns or original monster instances",
        Assignments = assignments.ToList()
    };
    private async Task<string> Prepare(string name, Action<ImportedWantedAssignment, ImportedWantedAssignment>? change = null)
    {
        string path = await Register(name);
        using var store = new BusinessStore(path);
        Check(store.Import(Characters()).SequenceEqual(new uint[] { 1, 2 }), "stopped-server trusted character import");
        var a = Assignment(1); var b = Assignment(2); change?.Invoke(a, b);
        Check(store.ImportWanted(Import(a, b), _catalog).SequenceEqual(new uint[] { 1, 2 }), "same-store trusted wanted import");
        return path;
    }
    private async Task<AuthResult> Login(TcpFixture client, string account, uint character)
    {
        var auth = (await client.Call(Op.AuthLogin, new AuthRequest { Username = account, Password = _password })).Json<AuthResult>();
        Check(auth.Success, "real password login");
        Check((await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character })).Json<ActionResult>().Success, "authenticated owned character selected");
        return auth;
    }
    private static async Task<WantedReply> State(TcpFixture client) =>
        (await client.Call(WantedOp.StateRequest, new EmptyRequest())).Json<WantedReply>();
    private static WantedOpenRequest OpenRequest(WantedStateView state) => new()
    {
        AssignmentId = state.AssignmentId, TargetGeneration = state.Target.Generation, Revision = state.Revision
    };
    private async Task<WantedReply> Open(TcpFixture client)
    {
        var state = (await State(client)).State!;
        var reply = (await client.Call(WantedOp.Open, OpenRequest(state))).Json<WantedReply>();
        Check(reply.ScriptSucceeded && reply.Saved && reply.Dialogue is not null && reply.Code == "", "original wanted source menu executes and saves");
        Check(Token(reply.State!.AssignmentId) && Token(reply.Dialogue!.Session) && reply.Dialogue.Options.All(x => Token(x.Token)), "assignment session and option capabilities are 64 lowercase hex");
        Check(reply.Dialogue!.Options.Select(x => x.Text).SequenceEqual(new[] { FightLabel, ExitLabel }), "exact source option text is GBK decoded");
        Check(reply.Dialogue.Options.Select(x => x.Token).Distinct().Count() == 2, "option capabilities distinct");
        return reply;
    }
    private static WantedChooseRequest Choice(WantedReply reply, string label = FightLabel) => new()
    {
        AssignmentId = reply.State!.AssignmentId, Session = reply.Dialogue!.Session,
        DialogueRevision = reply.Dialogue.Revision, Option = reply.Dialogue.Options.Single(x => x.Text == label).Token
    };
    private static async Task<WantedReply> Choose(TcpFixture client, WantedChooseRequest request) =>
        (await client.Call(WantedOp.Choose, request)).Json<WantedReply>();
    private static JsonObject Wire(Versioned value, string id) => JsonSerializer.SerializeToNode(value with { RequestId = id }, value.GetType(), WireJson.Options)!.AsObject();
    private void Rejected(Packet response, string code)
    {
        Check(response.Opcode == Op.Result && !response.Json<ActionResult>().Success && response.Json<ActionResult>().Error == code, "wire rejection:" + code);
    }
    private void WantedRejected(WantedReply response, string code) =>
        Check(!response.ScriptSucceeded && response.Code == code, "wanted rejection:" + code);

    private async Task ImportChecks()
    {
        string path = await Register("import");
        using var store = new BusinessStore(path);
        store.Import(Characters());
        string original = Snapshot(store.State.Wanted);
        byte[] disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
        foreach (Action<ImportedWantedAssignment> mutation in new Action<ImportedWantedAssignment>[]
        {
            x => x.CharacterId = 9, x => x.CharacterGeneration = 2, x => x.RawWorldX++,
            x => x.RawSpawnArguments[6] = 449, x => x.SourceCommit = new string('0', 40),
            x => x.TemplateName = "伪造模板", x => x.ScriptBinding = WantedQuestContext.FightScript,
            x => x.Tasks.Remove(1105), x => x.Timer500Handle = 0, x => x.LifetimeSeconds = 0,
            x => x.TargetIdentity = (long)int.MaxValue + 1,
            x => x.Tasks[1105] = (long)int.MaxValue + 1,
            x => x.Timer500Handle = (long)int.MaxValue + 1
        })
        {
            var candidate = Assignment(1); mutation(candidate);
            Throws<InvalidDataException>(() => store.ImportWanted(Import(candidate), _catalog), "unverified trusted assignment denied");
            Check(Snapshot(store.State.Wanted) == original && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))), "failed import atomic in memory and shared disk");
        }
        var missing = JsonSerializer.SerializeToNode(Import(Assignment(1)), BusinessStore.Json)!.AsObject();
        missing["Assignments"]![0]!.AsObject().Remove("Timer500Active");
        Throws<JsonException>(() => JsonSerializer.Deserialize<TrustedWantedImport>(missing.ToJsonString(), BusinessStore.Json), "missing explicit timer field denied");
        store.ImportWanted(Import(Assignment(1), Assignment(2)), _catalog);
        var imported = store.State.Wanted[1];
        Check(imported.ImportedLevel == 70 && imported.Map == 204 && imported.RawWorldX == 1453 && imported.RawWorldY == 3468, "audited tuple retained without map conversion");
        Check(Token(imported.AssignmentId) && imported.Tasks[1100] == 1 && imported.Tasks[1105] == imported.TargetIdentity, "explicit tasks and generated assignment capability persisted");
        Check(store.State.Gameplay.Actors[1].Map == 100, "logical wanted target does not move or spawn actor");
        Throws<InvalidDataException>(() => store.ImportWanted(Import(Assignment(1)), _catalog), "existing assignment cannot be overwritten by import");
    }

    private async Task AuthorityChecks()
    {
        string path = await Prepare("authority");
        await using var server = Server(path); await server.StartAsync();
        await using var a = await TcpFixture.Connect(server.Port); await using var b = await TcpFixture.Connect(server.Port);
        Rejected(await a.Call(WantedOp.StateRequest, new EmptyRequest()), "authentication_required");
        var auth = (await a.Call(Op.AuthLogin, new AuthRequest { Username = "alice", Password = _password })).Json<AuthResult>();
        Check(auth.Success, "authentication before selection succeeds");
        Rejected(await a.Call(WantedOp.StateRequest, new EmptyRequest()), "character_required");
        Check((await a.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 })).Json<ActionResult>().Success, "select own actor");
        await Login(b, "bobby", 2);
        Rejected(await a.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 2 }), "character_not_owned");
        int draws = 0; server.Wanted!.RandomForTest = (_, _) => { draws++; return 91; };
        var open = await Open(a); var choice = Choice(open); string before = Snapshot(server.Store.State.Wanted);
        WantedRejected((await b.Call(WantedOp.Open, OpenRequest(open.State!))).Json<WantedReply>(), "wanted_assignment_stale");
        WantedRejected(await Choose(b, choice), "wanted_session_stale");
        foreach (string field in new[] { "assignmentId", "session", "option" })
        {
            var request = Wire(choice, "null-" + field); request[field] = null;
            Rejected(await a.Raw(WantedOp.Choose, request.ToJsonString()), "malformed_payload");
        }
        foreach (string field in new[] { "playerId", "characterId", "targetIdentity", "entry" })
        {
            var request = Wire(choice, "inject-" + field);
            request[field] = field == "entry" ? JsonValue.Create("Killer_Fight") : JsonValue.Create(2);
            Rejected(await a.Raw(WantedOp.Choose, request.ToJsonString()), "malformed_payload");
        }
        var quotedChoice = Wire(choice, "quoted-choice-revision"); quotedChoice["dialogueRevision"] = "1";
        Rejected(await a.Raw(WantedOp.Choose, quotedChoice.ToJsonString()), "malformed_payload");
        var quotedOpen = Wire(OpenRequest(open.State!), "quoted-target-generation"); quotedOpen["targetGeneration"] = "3";
        Rejected(await a.Raw(WantedOp.Open, quotedOpen.ToJsonString()), "malformed_payload");
        Rejected(await a.Call(WantedOp.Choose, choice with { Option = "Killer_Fight" }), "malformed_payload");
        WantedRejected(await Choose(a, choice with { Option = new string('f', 64) }), "wanted_option_stale");
        Rejected(await a.Raw(WantedOp.StateRequest, "{\"version\":1,\"requestId\":\"duplicate\",\"requestId\":\"another\"}"), "duplicate_json_key");
        Check(before == Snapshot(server.Store.State.Wanted) && draws == 0, "hostile requests neither mutate state nor consume RNG");
        Check((await Choose(a, Choice(open, ExitLabel))).ScriptSucceeded, "legitimate source exit remains usable after hostile requests");
        Check(draws == 0, "exit never enters fight RNG");
        string received = string.Join('\n', a.Observed.Select(p => Encoding.UTF8.GetString(p.Payload)));
        Check(!received.Contains(_password, StringComparison.Ordinal) && !received.Contains("PasswordHash", StringComparison.Ordinal) && !received.Contains("Salt", StringComparison.Ordinal), "wire does not expose credentials or credential storage");
        Check(!received.Contains("bobby", StringComparison.Ordinal) && !received.Contains("通缉乙目标", StringComparison.Ordinal), "wire never returns another actor wanted context");
        Check(a.Observed.All(x => x.Opcode != Op.WorldSnapshot), "logical source dialogue emits no invented world snapshot");
    }

    private async Task Surrender(int draw)
    {
        string path = await Prepare("surrender-" + draw); string priorTicket; string persistedWanted; string unchanged;
        await using (var server = Server(path))
        {
            await server.StartAsync(); await using var a = await TcpFixture.Connect(server.Port);
            priorTicket = (await Login(a, "alice", 1)).Token;
            Check((await a.Call(TrainingOp.Start, new TrainingCommandRequest())).Json<TrainingReply>().Accepted, "existing training round established");
            unchanged = NonWanted(server); int draws = 0;
            server.Wanted!.RandomForTest = (minimum, maximum) => { Check(minimum == 1 && maximum == 100, "original random bounds"); draws++; return draw; };
            var open = await Open(a);
            Check(open.Dialogue!.Title == "<color=green>通缉甲目标<color>: 小子瞅啥了，没见过帅哥吗？你再瞅，信不信不宰了你？", "exact source main GBK text");
            var request = Choice(open) with { RequestId = "surrender-once" };
            var firstPacket = await a.Call(WantedOp.Choose, request); var result = firstPacket.Json<WantedReply>();
            Check(result.ScriptSucceeded && result.Saved && result.Code == "", "surrender source completed and persisted");
            Check(result.Events.Select(x => x.Kind).SequenceEqual(new[] { "Random", "Say", "SetTask", "TaskTip", "GetTrigger", "RemoveTrigger", "SetNpcScript", "SetNpcLifeTime" }), "original surrender callback order persisted");
            Check(result.Events[0].Value == draw && result.Events[2].TaskId == 1100 && result.Events[2].Value == 2, "draw and exact task write persisted");
            Check(result.Events[3].Text == "恭喜你完成了杀手任务!" && result.Events[4].Value == 9501 && result.Events[5].Value == 9501, "source task tip and exact timer identity preserved");
            Check(result.State!.Tasks[1100] == 2 && result.State.Tasks[1105] == 8801 && !result.State.Timer500Active && !result.State.Target.Active && result.State.Target.LifetimeSeconds == 0 && result.State.Target.ScriptBinding == "", "surrender terminal state truthful");
            Check(!result.State.CanOpen && result.State.AvailabilityCode == "wanted_target_inactive", "terminal target no longer openable");
            persistedWanted = Snapshot(server.Store.State.Wanted);
            var secondPacket = await a.Call(WantedOp.Choose, request);
            Check(firstPacket.Payload.SequenceEqual(secondPacket.Payload) && draws == 1 && Snapshot(server.Store.State.Wanted) == persistedWanted, "exact request replay is byte-identical without reroll or repeated effect");
            Rejected(await a.Call(WantedOp.Choose, request with { Option = new string('0', 64) }), "request_id_payload_conflict");
            WantedRejected(await Choose(a, request with { RequestId = "fresh-id-old-choice" }), "wanted_session_stale");
            Check(NonWanted(server) == unchanged, "wanted surrender changes no business actor economy skill position or training HP");
            Check(server.Store.State.Wanted[1].PendingEntry == "", "only complete source invocation clears reservation");
        }
        await using var reload = Server(path); await reload.StartAsync();
        await using var relog = await TcpFixture.Connect(reload.Port);
        Check(!(await relog.Call(Op.AuthResume, new ResumeRequest { Token = priorTicket })).Json<AuthResult>().Success, "server restart invalidates ephemeral auth ticket");
        await Login(relog, "alice", 1); var state = await State(relog);
        Check(state.Saved && state.State!.Tasks[1100] == 2 && !state.State.Timer500Active && state.Events.Count == 9, "password relog returns saved wanted tasks target and event history");
        Check(Snapshot(reload.Store.State.Wanted) == persistedWanted && NonWanted(reload) == unchanged, "single-store reload preserves exact wanted business and training snapshot");
    }

    private async Task UnsupportedFight()
    {
        string path = await Prepare("fight-90"); string persisted;
        await using (var server = Server(path))
        {
            await server.StartAsync(); await using var a = await TcpFixture.Connect(server.Port); await Login(a, "alice", 1);
            Check((await a.Call(TrainingOp.Start, new TrainingCommandRequest())).Json<TrainingReply>().Accepted, "training HP baseline established");
            string before = NonWanted(server); int draws = 0; server.Wanted!.RandomForTest = (_, _) => { draws++; return 90; };
            var open = await Open(a); var request = Choice(open) with { RequestId = "fight-once" };
            var first = await a.Call(WantedOp.Choose, request); var result = first.Json<WantedReply>();
            WantedRejected(result, "wanted_combat_unsupported");
            Check(result.Saved && result.Events.Select(x => x.Kind).SequenceEqual(new[] { "Random", "Say", "SetNpcScript" }), "unsupported native combat preserves earlier original script prefix");
            Check(result.State!.Tasks[1100] == 1 && result.State.Timer500Active && result.State.Target.Active && result.State.Target.LifetimeSeconds == 450 && result.State.Target.ScriptBinding == WantedQuestContext.FightScript, "unsupported fight does not fabricate task completion timer removal or target death");
            Check(NonWanted(server) == before && draws == 1, "unsupported combat changes no HP inventory economy rewards or kill state");
            Check((await a.Call(WantedOp.Choose, request)).Payload.SequenceEqual(first.Payload) && draws == 1, "unsupported fight duplicate cannot reroll");
            Check(server.Store.State.Wanted[1].PendingEntry == "Killer_Fight", "unsupported invocation leaves durable blocked reservation");
            persisted = Snapshot(server.Store.State.Wanted);
        }
        await using var reload = Server(path); await reload.StartAsync(); await using var client = await TcpFixture.Connect(reload.Port); await Login(client, "alice", 1);
        var state = await State(client); Check(!state.State!.CanOpen && state.State.AvailabilityCode == "wanted_interrupted_call", "unsupported fight remains blocked after restart");
        WantedRejected((await client.Call(WantedOp.Open, OpenRequest(state.State))).Json<WantedReply>(), "wanted_interrupted_call");
        Check(Snapshot(reload.Store.State.Wanted) == persisted, "blocked restart causes no compensation or rerun");
    }

    private async Task SourceGuards()
    {
        string path = await Prepare("guards", (a, b) => { a.Tasks[1105] = 9999; b.Tasks[1100] = 0; });
        await using var server = Server(path); await server.StartAsync(); int draws = 0;
        server.Wanted!.RandomForTest = (_, _) => { draws++; return 91; };
        await using var a = await TcpFixture.Connect(server.Port); await using var b = await TcpFixture.Connect(server.Port);
        await Login(a, "alice", 1); await Login(b, "bobby", 2);
        foreach (var client in new[] { a, b })
        {
            var open = await Open(client); var result = await Choose(client, Choice(open));
            Check(result.ScriptSucceeded && result.Saved && result.Events.Count == 1 && result.Events[0].Kind == "Say" && result.Events[0].Text.Contains("滚一边去", StringComparison.Ordinal), "original explicit task-target guard takes exact dialogue-only branch");
            Check(result.State!.Timer500Active && result.State.Target.Active && result.State.Target.ScriptBinding == WantedQuestContext.TalkScript, "guard branch does not fabricate completion");
        }
        Check(draws == 0, "task-target mismatch rejects before original random call");
    }

    private async Task ContextChecks()
    {
        string path = await Prepare("contexts"); var clock = new ManualClock();
        await using var server = Server(path, clock); await server.StartAsync(); await using var a = await TcpFixture.Connect(server.Port); await Login(a, "alice", 1);
        int draws = 0; server.Wanted!.RandomForTest = (_, _) => { draws++; return 91; };
        var initial = (await State(a)).State!;
        WantedRejected((await a.Call(WantedOp.Open, OpenRequest(initial) with { TargetGeneration = 2 })).Json<WantedReply>(), "wanted_assignment_stale");
        var first = await Open(a); var second = await Open(a);
        WantedRejected(await Choose(a, Choice(first)), "wanted_session_stale");
        WantedRejected(await Choose(a, Choice(second) with { DialogueRevision = second.Dialogue!.Revision + 1 }), "wanted_session_stale");
        clock.Advance(WantedDialogueService.SessionLifetime);
        WantedRejected(await Choose(a, Choice(second)), "wanted_session_expired");
        foreach (string context in new[] { "actor-generation", "target-generation", "actor-revision", "assignment-revision" })
        {
            var open = await Open(a); var actor = server.Store.State.Gameplay.Actors[1]; var target = server.Store.State.Wanted[1];
            int generation = actor.Generation; long actorRevision = actor.Revision, targetGeneration = target.TargetGeneration, assignmentRevision = target.Revision;
            try
            {
                if (context == "actor-generation") actor.Generation++;
                if (context == "target-generation") target.TargetGeneration++;
                if (context == "actor-revision") actor.Revision++;
                if (context == "assignment-revision") target.Revision++;
                WantedRejected(await Choose(a, Choice(open)), "wanted_context_stale");
            }
            finally { actor.Generation = generation; actor.Revision = actorRevision; target.TargetGeneration = targetGeneration; target.Revision = assignmentRevision; }
        }
        Check(draws == 0 && server.Store.State.Wanted[1].Tasks[1100] == 1, "all stale contexts stop before RNG or effects");
    }

    private async Task DetachChecks()
    {
        string path = await Prepare("detach"); await using var server = Server(path); await server.StartAsync();
        await using var old = await TcpFixture.Connect(server.Port); await Login(old, "alice", 1); var menu = await Open(old);
        await using var current = await TcpFixture.Connect(server.Port); await Login(current, "alice", 1);
        Rejected(await old.Call(WantedOp.Choose, Choice(menu)), "character_required");
        WantedRejected(await Choose(current, Choice(menu)), "wanted_session_stale");
        var closed = await Open(current); Check((await current.Call(WantedOp.Close, new EmptyRequest())).Json<WantedReply>().ScriptSucceeded, "close succeeds");
        WantedRejected(await Choose(current, Choice(closed)), "wanted_session_stale");
        var leaving = await Open(current); await current.Call(Op.CharacterLeave, new EmptyRequest());
        Rejected(await current.Call(WantedOp.Choose, Choice(leaving)), "character_required");
        await current.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 });
        WantedRejected(await Choose(current, Choice(leaving)), "wanted_session_stale");
        var loggedOut = await Open(current); await current.Call(Op.Logout, new EmptyRequest());
        Rejected(await current.Call(WantedOp.Choose, Choice(loggedOut)), "authentication_required");
        await Login(current, "alice", 1); WantedRejected(await Choose(current, Choice(loggedOut)), "wanted_session_stale");
    }

    private async Task ReservationFailure()
    {
        string path = await Prepare("reservation-failed"); await using var server = Server(path); await server.StartAsync();
        await using var a = await TcpFixture.Connect(server.Port); await Login(a, "alice", 1); var open = await Open(a);
        int draws = 0; server.Wanted!.RandomForTest = (_, _) => { draws++; return 91; };
        byte[] disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
        server.Store.BeforeReplace = () => throw new IOException("isolated wanted reservation fault");
        try
        {
            var result = await Choose(a, Choice(open)); WantedRejected(result, "wanted_save_failed");
            Check(!result.Saved && draws == 0 && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))), "failed reservation never calls source RNG or changes durable snapshot");
        }
        finally { server.Store.BeforeReplace = null; }
        var recovered = await State(a);
        Check(recovered.Saved && !recovered.State!.CanOpen && recovered.State.AvailabilityCode == "wanted_interrupted_call", "later checkpoint cannot execute interrupted request");
    }

    private async Task RecoverInterrupted()
    {
        string path = await Prepare("interrupted-recovery"); await using var server = Server(path); await server.StartAsync();
        await using var a = await TcpFixture.Connect(server.Port); await Login(a, "alice", 1); var open = await Open(a);
        int draws = 0, writes = 0; server.Wanted!.RandomForTest = (_, _) => { draws++; return 100; };
        server.Store.BeforeReplace = () => { if (++writes >= 2) throw new IOException("isolated wanted random checkpoint fault"); };
        var request = Choice(open) with { RequestId = "interrupted-once" };
        try
        {
            var result = await Choose(a, request); WantedRejected(result, "wanted_save_failed");
            Check(!result.Saved && draws == 1 && result.State!.Tasks[1100] == 1, "random checkpoint failure stops before surrender effects");
        }
        finally { server.Store.BeforeReplace = null; }
        var recovered = await State(a);
        Check(recovered.Saved && recovered.State!.AvailabilityCode == "wanted_interrupted_call", "recovered snapshot saves failed-call reservation");
        WantedRejected((await a.Call(WantedOp.Open, OpenRequest(recovered.State!))).Json<WantedReply>(), "wanted_interrupted_call");
        WantedRejected(await Choose(a, request with { RequestId = "retry-different-id" }), "wanted_session_stale");
        Check(draws == 1, "different request ID cannot reroll failed source invocation");
    }

    private async Task ReloadInterrupted()
    {
        string path = await Prepare("interrupted-reload"); var server = Server(path); await server.StartAsync();
        int draws = 0, writes = 0;
        await using (var a = await TcpFixture.Connect(server.Port))
        {
            await Login(a, "alice", 1); var open = await Open(a);
            server.Wanted!.RandomForTest = (_, _) => { draws++; return 91; };
            server.Store.BeforeReplace = () => { if (++writes >= 2) throw new IOException("isolated persistent checkpoint fault"); };
            WantedRejected(await Choose(a, Choice(open)), "wanted_save_failed");
            Check(draws == 1, "exactly one draw before durable interruption");
            using var document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path, "business-world.json")));
            var saved = document.RootElement.GetProperty("Wanted").GetProperty("1");
            Check(saved.GetProperty("PendingEntry").GetString() == "Killer_Fight" && saved.GetProperty("Events").GetArrayLength() == 1, "disk retains reservation preceding unsaved random event");
        }
        try { await server.DisposeAsync(); throw new InvalidOperationException("missing_shutdown_fault"); }
        catch (IOException exception) { Check(exception.Message == "shutdown_snapshot_failed", "failed final snapshot truthfully reported while releasing store"); }
        await using var reload = Server(path); await reload.StartAsync(); await using var a2 = await TcpFixture.Connect(reload.Port); await Login(a2, "alice", 1);
        int redraws = 0; reload.Wanted!.RandomForTest = (_, _) => { redraws++; return 100; };
        var state = await State(a2);
        Check(state.Saved && state.State!.Tasks[1100] == 1 && state.State.Timer500Active && state.State.AvailabilityCode == "wanted_interrupted_call", "restart exposes reserved interruption with untouched task and timer");
        WantedRejected((await a2.Call(WantedOp.Open, OpenRequest(state.State!))).Json<WantedReply>(), "wanted_interrupted_call");
        Check(redraws == 0, "restart cannot reroll interrupted accepted choice");
    }

    private async Task OldSave()
    {
        string path = await Register("old-save");
        using (var store = new BusinessStore(path)) store.Import(Characters());
        string file = Path.Combine(path, "business-world.json");
        var old = JsonNode.Parse(File.ReadAllBytes(file))!.AsObject(); old.Remove("Wanted");
        File.WriteAllText(file, old.ToJsonString(BusinessStore.Json));
        await using var server = Server(path); await server.StartAsync(); await using var a = await TcpFixture.Connect(server.Port); await Login(a, "alice", 1);
        var absent = await State(a); Check(absent.Code == "wanted_state_unknown" && absent.State is null && absent.Events.Count == 0, "older save invents no tasks timers or target context");
        var business = (await a.Call(BusinessOp.StateRequest, new EmptyRequest())).Json<BusinessActorState>();
        Check(business.Level == 70 && business.GsMap == 100 && business.Cash == 1234567 && business.Skills.Single().Level == 69, "existing business actor and economy load unchanged");
        Check((await a.Call(TrainingOp.Start, new TrainingCommandRequest())).Json<TrainingReply>().Accepted, "existing independent training remains operational");
        var businessMenu = (await a.Call(BusinessOp.NpcOpen, new BusinessOpenRequest { Npc = new(NpcLearningService.LiFengShou.Token.Key, 1) })).Json<BusinessResult>();
        Check(businessMenu.ScriptSucceeded && businessMenu.Saved && businessMenu.Dialogue is not null, "existing business source dialogue remains operational");
        Check(server.Store.State.Wanted.Count == 0, "old domains never fabricate wanted assignment");
    }
}

internal sealed class TcpFixture : IAsyncDisposable
{
    private readonly TcpClient _client = new();
    internal List<Packet> Observed { get; } = [];
    internal static async Task<TcpFixture> Connect(int port)
    {
        var client = new TcpFixture(); await client._client.ConnectAsync("127.0.0.1", port); client._client.NoDelay = true; return client;
    }
    internal Task<Packet> Call(ushort opcode, Versioned value)
    {
        if (value.RequestId.Length == 0) value = value with { RequestId = Guid.NewGuid().ToString("N") };
        return Send(opcode, WireJson.Encode((object)value), value.RequestId);
    }
    internal Task<Packet> Raw(ushort opcode, string value)
    {
        using var document = JsonDocument.Parse(value);
        string id = document.RootElement.TryGetProperty("requestId", out var property) ? property.GetString() ?? "" : "";
        return Send(opcode, Encoding.UTF8.GetBytes(value), id);
    }
    private async Task<Packet> Send(ushort opcode, byte[] bytes, string requestId)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await FrameCodec.WriteAsync(_client.GetStream(), opcode, bytes, timeout.Token);
        for (;;)
        {
            var packet = await FrameCodec.ReadAsync(_client.GetStream(), timeout.Token) ?? throw new IOException("wanted_fixture_server_disconnected");
            Observed.Add(packet);
            using var document = JsonDocument.Parse(packet.Payload);
            string id = document.RootElement.GetProperty("requestId").GetString() ?? "";
            if (id == requestId || (id == "" && packet.Opcode == Op.Result && packet.Json<ActionResult>().RequestOpcode == opcode && packet.Json<ActionResult>().Error is "duplicate_json_key" or "unsupported_version")) return packet;
        }
    }
    public ValueTask DisposeAsync() { _client.Dispose(); return ValueTask.CompletedTask; }
}

internal sealed class ManualClock : TimeProvider
{
    private DateTimeOffset _now = DateTimeOffset.Parse("2026-10-06T00:00:00Z");
    private long _ticks;
    public override DateTimeOffset GetUtcNow() => _now;
    public override long TimestampFrequency => 1000;
    public override long GetTimestamp() => _ticks;
    internal void Advance(TimeSpan duration) { _now += duration; _ticks += (long)duration.TotalMilliseconds; }
}
