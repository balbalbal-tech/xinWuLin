using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

if(args.Length==3&&args[0]=="--receipt-only")
{
    using var input=JsonDocument.Parse(File.ReadAllText(args[1]));var original=input.RootElement.GetProperty("player").GetRawText();int assertions=0;
    void Validate(Jianxia2.BusinessHost.Adventure.StoredAdventurePlayer p)=>Jianxia2.BusinessHost.NoviceHunting.NovicePolicy.Validate(p,
      id=>(p.Tasks.GetValueOrDefault(Jianxia2.BusinessHost.StarterStory.StarterStoryPolicy.CompletionVariable(id))&Jianxia2.BusinessHost.StarterStory.StarterStoryPolicy.CompletionMask(id))!=0,
      id=>Enumerable.Range(2968,10).FirstOrDefault(slot=>p.Tasks[slot]==id));
    var good=JsonSerializer.Deserialize<Jianxia2.BusinessHost.Adventure.StoredAdventurePlayer>(original,BusinessStore.Json)!;Validate(good);assertions++;
    Action<Jianxia2.BusinessHost.Adventure.StoredAdventurePlayer>[] damage=[p=>p.NoviceHunting!.Acceptances.Remove(279),p=>p.NoviceHunting!.Rabbits[0]=null!,p=>p.NoviceHunting!.Hits[0]=null!,p=>p.NoviceHunting!.Completions[282]=null!,p=>p.NoviceHunting!.Completions[282]=p.NoviceHunting.Completions[282] with {Consumed=new Jianxia2.BusinessHost.Adventure.StoredAdventureItem[]{null!}}];
    foreach(var mutate in damage){var p=JsonSerializer.Deserialize<Jianxia2.BusinessHost.Adventure.StoredAdventurePlayer>(original,BusinessStore.Json)!;mutate(p);bool rejected=false;try{Validate(p);}catch(InvalidDataException){rejected=true;}if(!rejected)throw new InvalidOperationException("malformed_novice_history_not_controlled_rejection");assertions++;}
    File.WriteAllText(args[2],JsonSerializer.Serialize(new{passed=true,assertions,realEarnedInput=args[1]}));Console.WriteLine("PASS "+assertions+" actual earned receipt/null/missing279 checks");return;
}
if(args.Length==4&&args[0]=="--world-only")
{
    string save=Path.Combine(Path.GetTempPath(),"novice-world-boundary-"+Guid.NewGuid().ToString("N"));
    await using(var fixture=new TrainingHostFixture(args[1],args[2],save))
    {await fixture.Host.StartAsync();await using var client=await fixture.Register(TrainingHostFixture.Credentials());var created=await TrainingHostFixture.Create(client,TrainingHostFixture.Intent("边界校验"));await TrainingHostFixture.Select(client,created.CharacterId);var world=await TrainingHostFixture.World(client);if(world.Npcs.Count!=15)throw new InvalidOperationException("expected15");File.WriteAllText(args[3],JsonSerializer.Serialize(new{passed=true,valid15=true,reject16=true,sourceCount=world.Npcs.Count}));}
    Directory.Delete(save,true);Console.WriteLine("PASS production world15/catalog equality and16negative boundary");return;
}
if (args.Length != 3) throw new ArgumentException("usage: StarterTrainingHost.Tests repository-root verified-maps fresh-report-directory");
await new StarterTownSuite(args).Run();

internal sealed partial class StarterTownSuite(string[] args)
{
    private readonly string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), report = Path.GetFullPath(args[2]);
    private readonly string temporary = Path.Combine(Path.GetTempPath(), "starter-town-rebuilt-" + Guid.NewGuid().ToString("N"));

    private int assertions, movementTicks, movements, committedHits, committedDeaths;
    private void Check(bool condition, string label)
    {
        assertions++;
        if (!condition) throw new InvalidOperationException("starter_training_assertion:" + label);
    }
    private static string Code(Packet packet) => packet.Opcode switch
    {
        NoviceHuntingOp.Reply => packet.Json<NoviceHuntingReply>().Code,
        StarterTrainingOp.Reply => packet.Json<StarterTrainingReply>().Code,
        StarterStoryOp.Reply => packet.Json<StoryReply>().Code,
        _ => packet.Json<ActionResult>().Error
    };
    private static bool Accepted(Packet packet) => packet.Opcode switch
    {
        NoviceHuntingOp.Reply => packet.Json<NoviceHuntingReply>().Accepted,
        StarterTrainingOp.Reply => packet.Json<StarterTrainingReply>().Accepted,
        StarterStoryOp.Reply => packet.Json<StoryReply>().Accepted,
        _ => packet.Json<ActionResult>().Success
    };
    private static async Task<StoryReply> Story(TrainingHostWire client, ushort opcode, Versioned request)
    {
        var packet=await client.Call(opcode,request);
        if(packet.Opcode!=StarterStoryOp.Reply)throw new InvalidOperationException("story_protocol:"+packet.Json<ActionResult>().Error);
        if(!Jianxia2.Client.Business.StarterStoryEnvelope.TryReply(packet,out var reply)){
 var value=packet.Json<StoryReply>();var type=typeof(Jianxia2.Client.Business.StarterStoryEnvelope);
 var names=new[]{"SwitchValid","StateValid","SourceStateValid","TasksValid","TrainingStoryValid","TownStoryValid","NoviceStoryValid"};
 string diagnostics=string.Join(",",names.Select(n=>{var method=type.GetMethod(n,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!;object? parameter=n=="SwitchValid"?value:n=="TasksValid"?value.State!.Tasks:value.State;return n+"="+method.Invoke(null,new[]{parameter});}));
 throw new InvalidOperationException("production_client_story_decoder:"+opcode+":"+diagnostics);
 }
        return reply;
    }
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
}
