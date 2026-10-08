using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

if (args.Length != 3) throw new ArgumentException("usage: StarterTrainingHost.Tests repository-root verified-maps fresh-report-directory");
await new StarterTrainingSuite(args).Run();

internal sealed partial class StarterTrainingSuite(string[] args)
{
    private readonly string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), report = Path.GetFullPath(args[2]);
    private readonly string temporary = Path.Combine(Path.GetTempPath(), "starter-training-host-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> passed = [];
    private int assertions, movementTicks, movements, committedHits, committedDeaths;
    private void Check(bool condition, string label)
    {
        assertions++;
        if (!condition) throw new InvalidOperationException("starter_training_assertion:" + label);
    }
    private async Task Scenario(string name, Func<Task> run)
    {
        await run(); passed.Add(name); Console.WriteLine("PASS " + name);
    }
    private TrainingHostFixture Fixture(string name, bool training = true) => new(root, maps, Path.Combine(temporary, name), training: training);
    private static string Code(Packet packet) => packet.Opcode switch
    {
        StarterTrainingOp.Reply => packet.Json<StarterTrainingReply>().Code,
        StarterStoryOp.Reply => packet.Json<StoryReply>().Code,
        _ => packet.Json<ActionResult>().Error
    };
    private static bool Accepted(Packet packet) => packet.Opcode switch
    {
        StarterTrainingOp.Reply => packet.Json<StarterTrainingReply>().Accepted,
        StarterStoryOp.Reply => packet.Json<StoryReply>().Accepted,
        _ => packet.Json<ActionResult>().Success
    };
    private static async Task<StoryReply> Story(TrainingHostWire client, ushort opcode, Versioned request) => (await client.Call(opcode, request)).Json<StoryReply>();
    private static Task<StoryReply> StoryState(TrainingHostWire client) => Story(client, StarterStoryOp.StateRequest, new EmptyRequest());
    private static async Task<StarterTrainingState> Training(TrainingHostWire client) =>
        (await client.Call(StarterTrainingOp.StateRequest, new EmptyRequest())).Json<StarterTrainingReply>().State
            ?? throw new InvalidOperationException("starter_training_state_absent");
    private static StarterStoryTaskRequest Intent(StoryReply state, int task) => new()
    { Session = state.Menu!.Session, ExpectedRevision = state.State!.Revision, TaskId = task };
    private static StarterTrainingAttackRequest AttackIntent(StarterTrainingState state, int target, string? requestId = null) => new()
    {
        Session = state.Session, ExpectedRevision = state.Revision, TargetId = target,
        TargetGeneration = state.Targets.Single(t => t.TargetId == target).Generation,
        RequestId = requestId ?? Guid.NewGuid().ToString("N")
    };
    private static async Task<StoryReply> Open(TrainingHostWire client, string npc)
    {
        var state = await StoryState(client);
        return await Story(client, StarterStoryOp.Open, new StarterStoryOpenRequest { NpcKey = npc, ExpectedRevision = state.State!.Revision });
    }
    private async Task Reject(TrainingHostFixture fixture, TrainingHostWire client, ushort opcode, Versioned request, params string[] expected)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var packet = await client.Call(opcode, request);
        Check(!Accepted(packet) && expected.Contains(Code(packet)), "rejection:" + string.Join("|", expected) + ":actual=" + Code(packet));
        Check(fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "rejection preserves live and durable state");
    }
    private async Task Walk(TrainingHostFixture fixture, TrainingHostWire client, Vec3 target, string label)
    {
        var state = await TrainingHostFixture.State(client);
        var moved = (await client.Call(AdventureMovementOp.Move, TrainingHostFixture.Move(state, target))).Json<AdventureMovementReply>();
        Check(moved.Accepted, "production movement accepted:" + label); movements++; state = moved.State!;
        for (int i = 0; state.Moving && i < 1500; i++)
        {
            var prior = state; state = await fixture.Step(client, prior); movementTicks++;
            Check(state.Saved && AdventureNavigation.Distance(prior.Position, state.Position) <= .400001, "actual scheduler saved bounded movement");
        }
        Check(!state.Moving && AdventureNavigation.Distance(state.Position, target) <= .401, "authoritative destination:" + label);
    }
    private async Task WalkNpc(TrainingHostFixture fixture, TrainingHostWire client, string npc)
    {
        var world = await TrainingHostFixture.World(client);
        await Walk(fixture, client, world.Npcs.Single(n => n.Key == npc).Position, npc);
        Check((await TrainingHostFixture.World(client)).Npcs.Single(n => n.Key == npc).CanContact, "real NPC contact:" + npc);
    }
    private async Task MutateNegative(TrainingHostFixture fixture, TrainingHostWire client, Action mutation)
    {
        // Negative fault arrangements only. No client ever supplies HP, a death,
        // position, quest bit or reward; positive journeys always use real TCP.
        string requestId = Guid.NewGuid().ToString("N");
        fixture.Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != requestId) return;
            mutation(); fixture.Host.BeforeHandle = null;
        };
        await client.Call(Op.Ping, new EmptyRequest { RequestId = requestId });
    }
    private async Task<StarterTrainingReply> Hit(TrainingHostFixture fixture, TrainingHostWire client, int target, bool advance = true)
    {
        if (advance) fixture.Clock.Advance(TimeSpan.FromMilliseconds(700));
        var before = await Training(client);
        var previousTarget = before.Targets.Single(t => t.TargetId == target);
        int observed = client.Observed.Count;
        var reply = (await client.Call(StarterTrainingOp.Attack, AttackIntent(before, target))).Json<StarterTrainingReply>();
        Check(reply.Accepted && reply.Saved && !reply.WasReplay, "real training attack accepted and committed");
        var after = reply.State!;
        var actualTarget = after.Targets.Single(t => t.TargetId == target);
        Check(actualTarget.Hp == previousTarget.Hp - 10 && after.Revision == before.Revision + 1, "server10 damage updates real target once");
        Check(after.KillCount == before.KillCount + (actualTarget.Hp == 0 ? 1 : 0), "only alive to dead transition adds one credit");
        Check(after.Targets.Where(t => t.TargetId != target).All(t => t.Hp == before.Targets.Single(p => p.TargetId == t.TargetId).Hp), "hit never changes other targets");
        await AssertAttackRevisionHandoff(client, reply, observed);
        committedHits++; if (actualTarget.Hp == 0) committedDeaths++;
        return reply;
    }
    private async Task AssertAttackRevisionHandoff(TrainingHostWire client, StarterTrainingReply reply, int observed)
    {
        var state = reply.State!;
        var movement = await TrainingHostFixture.State(client);
        var world = await TrainingHostFixture.World(client);
        Check(world.Movement is { Moving: false } worldMovement && state.PositionRevision == state.Revision && movement.PositionRevision == state.Revision &&
            world.Self.Revision == state.Revision && worldMovement.PositionRevision == state.Revision && state.MovementSession == movement.Session && !movement.Moving,
            "successful attack reply and subsequent movement/world share stopped canonical revision");
        var packets = client.Observed.Skip(observed).ToArray();
        int replyIndex = Array.FindIndex(packets, p => p.Opcode == StarterTrainingOp.Reply && p.Json<StarterTrainingReply>().RequestId == reply.RequestId);
        int trainingChanged = Array.FindIndex(packets, p => p.Opcode == StarterTrainingOp.Changed && p.Json<StarterTrainingReply>().State?.Revision == state.Revision);
        int worldIndex = Array.FindIndex(packets, p => p.Opcode == AdventureOp.World && p.Json<AdventureWorldState>().Self.Revision == state.Revision);
        Check(replyIndex >= 0 && trainingChanged > replyIndex && worldIndex > replyIndex, "successful attack reply precedes new-revision training/world snapshots");
    }
    internal async Task Run()
    {
        if (Directory.Exists(report)) throw new InvalidOperationException("fresh_report_required");
        Directory.CreateDirectory(report); Directory.CreateDirectory(temporary);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(temporary, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        try
        {
            await Scenario("explicit-enable-and-authentication-fences", Defaults);
            await Scenario("bounded-cache-over128-retains-recent-replays-and-clears-on-reselect", RecentCacheCapacity);
            await Scenario("ordinary-male261-272-to-real273-three-deaths-restart-and-reward", () => Journey("male", true));
            await Scenario("ordinary-female261-272-to-real273-three-deaths-restart-and-reward", () => Journey("female", false));
            File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
            {
                passed = true, assertions, movements, movementTicks, committedHits, committedDeaths, scenarios = passed,
                authority = "Real production TCP registration/create/select; complete ordinary source261-272; actual movement scheduler and three owned target deaths; actual 武师 turn-in",
                newPolicy = "starter-training-targets-v1: HP30, server10 damage,700ms cooldown, stationary owned targets, no incoming attack, no killEXP or drops",
                sourceRule = "task273; three committed 新手练功木桩 deaths; trigger1806/custom6731; source80EXP then500铜 at 武师",
                sourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c",
                originalGsExecuted = false, originalSkillCompleted = false, godotExecuted = false,
                importedCharacters = false, happyPathQuestBitInjection = false, privateStateRemoved = true
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, movements, movementTicks, committedHits, committedDeaths }));
        }
        catch (Exception error)
        {
            string reason = error.Message.StartsWith("starter_training_assertion:", StringComparison.Ordinal) ? error.Message : error.GetType().Name;
            File.WriteAllText(Path.Combine(report, "failure.json"), JsonSerializer.Serialize(new { passed = false, assertions, reason, completedScenarios = passed }));
            throw;
        }
        finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }
    }
    private async Task Defaults()
    {
        await using var fixture = Fixture("default-disabled", false); await fixture.Host.StartAsync();
        await using var unauthenticated = await TrainingHostWire.Connect(fixture.Host.Port);
        Check(Code(await unauthenticated.Call(StarterTrainingOp.StateRequest, new EmptyRequest())) == "authentication_required", "unauthenticated training read fenced");
        await using var client = await fixture.Register(TrainingHostFixture.Credentials());
        var created = await TrainingHostFixture.Create(client, TrainingHostFixture.Intent("默认新客")); Check(created.Accepted, "normal default creation");
        await TrainingHostFixture.Select(client, created.CharacterId);
        await Reject(fixture, client, StarterTrainingOp.Attack, new StarterTrainingAttackRequest(), "starter_training_not_enabled");
    }
    private async Task RecentCacheCapacity()
    {
        await using var fixture = Fixture("cache-capacity"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(TrainingHostFixture.Credentials());
        var created = await TrainingHostFixture.Create(client, TrainingHostFixture.Intent("缓存新客")); Check(created.Accepted, "cache regression uses ordinary creation");
        await TrainingHostFixture.Select(client, created.CharacterId);
        for (int i = 0; i < 130; i++)
        {
            if (i % 20 == 0) fixture.Clock.Advance(TimeSpan.FromSeconds(1));
            Check((await client.Call(Op.Ping, new EmptyRequest())).Json<ActionResult>().Success, "fill bounded reply cache through realTCP");
        }
        var request = new EmptyRequest { RequestId = Guid.NewGuid().ToString("N") };
        var initial = (await client.Call(StarterTrainingOp.StateRequest, request)).Json<StarterTrainingReply>();
        Check(initial.Accepted && !initial.WasReplay, "fresh state request admitted after128 cache entries");
        for (int i = 0; i < 8; i++) await client.Call(Op.Ping, new EmptyRequest());
        var replay = (await client.Call(StarterTrainingOp.StateRequest, request)).Json<StarterTrainingReply>();
        Check(replay.Accepted && replay.WasReplay && replay.State!.CharacterId == created.CharacterId, "boundedFIFO retains recent request after subsequent insertions");
        var malformed = JsonSerializer.SerializeToNode(request, WireJson.Options)!.AsObject(); malformed["unexpected"] = 1;
        Check(Code(await client.Raw(StarterTrainingOp.StateRequest, malformed.ToJsonString())) == "request_id_payload_conflict", "retained request rejects changed bytes before decoding");
        Check((await client.Call(Op.CharacterLeave, new EmptyRequest())).Json<ActionResult>().Success, "real leave clears bounded cache");
        await TrainingHostFixture.Select(client, created.CharacterId);
        var reselected = (await client.Call(StarterTrainingOp.StateRequest, request)).Json<StarterTrainingReply>();
        Check(reselected.Accepted && !reselected.WasReplay && reselected.State!.MovementSession != initial.State!.MovementSession,
            "leave/reselect never revives prior cached owner context");
    }
}
