using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed partial class AdventureHostSuite
{
    private async Task MovementBoundaries()
    {
        await using var fixture = Fixture("movement-boundaries"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(AdventureFixture.Credentials());
        var created = await AdventureFixture.Create(client, AdventureFixture.Intent());
        var state = await AdventureFixture.Select(client, created.CharacterId);
        await using var other = await fixture.Register(AdventureFixture.Credentials());
        var otherCreated = await AdventureFixture.Create(other, AdventureFixture.Intent("旁观新客"));
        var otherState = await AdventureFixture.Select(other, otherCreated.CharacterId);
        Check((await AdventureFixture.World(client)).Players.Count == 2, "world visibility follows actual selected owned players");
        var request = AdventureFixture.Move(state, AdventureFixture.Target("weapons")); string before = fixture.StateJson();
        foreach (var invalid in new[]
        {
            request with { CharacterId = otherCreated.CharacterId }, request with { CharacterGeneration = 2 },
            request with { Session = "forged" }, request with { PolicyId = "unrecognized" }, request with { PolicyVersion = 2 },
            request with { Sequence = 0 }, request with { Sequence = -1 }, request with { Sequence = long.MaxValue }
        }) Check(Denied(await client.Call(AdventureMovementOp.Move, invalid)) && fixture.StateJson() == before, "movement context or sequence atomic rejection");
        Check(Code(await other.Call(AdventureMovementOp.Move, request)) == "movement_context_mismatch" && fixture.StateJson() == before, "cross-account selected actor cannot use owner packet");
        foreach ((string member, JsonNode? value) in new (string, JsonNode?)[]
        {
            ("targetX", null), ("targetX", JsonValue.Create("NaN")), ("targetX", JsonValue.Create("Infinity")),
            ("targetX", JsonValue.Create(true)), ("targetX", JsonNode.Parse("1e999")), ("targetZ", JsonValue.Create("-Infinity")),
            ("session", null), ("sequence", JsonValue.Create("1")), ("characterId", null),
            ("position", new JsonObject()), ("speed", JsonValue.Create(500)), ("map", JsonValue.Create(101)),
            ("xQ16", JsonValue.Create(99999999)), ("clientTime", JsonValue.Create(long.MaxValue))
        })
        {
            var raw = JsonSerializer.SerializeToNode(request with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options)!.AsObject();
            raw[member] = value;
            Check(Denied(await client.Raw(AdventureMovementOp.Move, raw.ToJsonString())) && fixture.StateJson() == before, "invalid or authority-injecting movement field:" + member);
        }
        foreach (var invalid in new[] { request with { TargetX = double.MaxValue }, request with { TargetX = -1000, TargetZ = -1000 } })
            Check(Denied(await client.Call(AdventureMovementOp.Move, invalid)) && fixture.StateJson() == before, "too-far or nonwalkable target refused");
        string wire = JsonSerializer.Serialize(request with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options);
        Check(Code(await client.Raw(AdventureMovementOp.Move, wire[..^1] + ",\"targetX\":0}")) == "duplicate_json_key", "duplicate target rejected");
        Check(Code(await client.Call(Op.Move, new MoveRequest { Target = AdventureFixture.Target("weapons") })) == "operation_unavailable_in_business_profile", "old move opcode cannot inject new authoritative position");
        fixture.Clock.Advance(TimeSpan.FromSeconds(1));
        for (int n = 1; n <= 10; n++) Check((await client.Call(AdventureMovementOp.Move, request with { Sequence = n })).Json<AdventureMovementReply>().Accepted, "first ten intents admitted");
        Check(Code(await client.Call(AdventureMovementOp.Move, request with { Sequence = 11 })) == "movement_rate_limited", "eleventh intent limited");
        Check(fixture.StateJson() == before, "intent flood never mints a position step");
        var stopped = (await client.Call(AdventureMovementOp.Stop, AdventureFixture.Stop(state, 11))).Json<AdventureMovementReply>();
        Check(stopped.Accepted && !stopped.State!.Moving && stopped.State.LastSequence == 11, "stop remains available at movement rate limit");
        fixture.Clock.Advance(TimeSpan.FromSeconds(1));
        var moving = (await client.Call(AdventureMovementOp.Move, request with { Sequence = 12 })).Json<AdventureMovementReply>();
        Check(moving.Accepted && moving.State!.PositionRevision == state.PositionRevision, "new rate window admits intent without teleport");
        var advanced = await fixture.Step(client, moving.State!);
        Check(advanced.PositionRevision == state.PositionRevision + 1 && AdventureNavigation.Distance(state.Position, advanced.Position) <= .400001,
            "real production scheduler advances one bounded step");
        Check(Code(await client.Call(AdventureMovementOp.Move, request with { Sequence = 12 })) == "movement_sequence_stale", "same sequence with fresh transport ID rejected");
        fixture.Clock.Advance(TimeSpan.FromSeconds(30));
        var lagged = await client.ChangedAfter(advanced.PositionRevision);
        Check(AdventureNavigation.Distance(advanced.Position, lagged.Position) <= .400001, "30 second monotonic lag cannot accumulate teleport budget");
        var cancelled = (await client.Call(AdventureMovementOp.Stop, AdventureFixture.Stop(lagged))).Json<AdventureMovementReply>();
        Check(cancelled.Accepted && !cancelled.State!.Moving, "cancel clears pending destination");
        fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
        Check(Position(await AdventureFixture.State(client)) == Position(cancelled.State!), "cancelled route never resumes after time passes");
        Check(Position(await AdventureFixture.State(other)) == Position(otherState), "cross actor remains at own position");
    }

    private async Task NavigationRoute()
    {
        await using var fixture = Fixture("navigation-route"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(AdventureFixture.Credentials());
        uint id = (await AdventureFixture.Create(client, AdventureFixture.Intent())).CharacterId;
        var state = await AdventureFixture.Select(client, id); Vec3 target = AdventureFixture.Target("weapons");
        Check(AdventureNavigation.TryQuantize(target.X, target.Z, out var targetFixed) &&
            !fixture.Navigation.ContainsSegment(Position(state), targetFixed), "selected target lies behind real original-navigation obstruction");
        Check(fixture.Navigation.TryPlan(Position(state), target.X, target.Z, out var plan, out _), "real original-navigation route exists around obstruction");
        var accepted = (await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(state, target))).Json<AdventureMovementReply>();
        Check(accepted.Accepted && Position(accepted.State!) == Position(state), "blocked direct line is routed without immediate position commit");
        int ticks = 0; double distance = 0; var previous = accepted.State!;
        while (previous.Moving && ticks++ < 1000)
        {
            var current = await fixture.Step(client, previous);
            double step = AdventureNavigation.Distance(previous.Position, current.Position); distance += step;
            Check(step <= .400001 && step > 0, "every real pushed step obeys server speed");
            Check(fixture.Navigation.ContainsSegment(Position(previous), Position(current)), "every real pushed segment stays inside original navigation");
            Check(current.Saved && current.CharacterId == id && current.PositionRevision == previous.PositionRevision + 1,
                "every position push is owned monotonic and durably saved");
            var actor = fixture.Host.Store.State.Gameplay.Actors[id];
            Check(actor.Map == current.GsMap && actor.X == Position(current).ScriptX && actor.Y == Position(current).ScriptY, "business integer mirror derives from sole fixed position");
            previous = current;
        }
        Check(ticks < 1000 && !previous.Moving && fixture.Navigation.CanContact(Position(previous), "weapons"), "real scheduler arrives within original NPC contact geometry");
        Check(AdventureNavigation.Distance(previous.Position, target) <= .0002 && distance >= AdventureNavigation.Distance(state.Position, target), "route reaches original endpoint without crossing obstruction");
        var world = await AdventureFixture.World(client);
        Check(world.Npcs.Single(n => n.Key == "weapons").CanContact && !world.Npcs.Single(n => n.Key == "weapons").InteractionImplemented,
            "network contact geometry updates honestly without invented shop callback");
        var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(fixture.StoreFile), BusinessStore.Json)!;
        Check(disk.AdventurePlayers[id].Position == Position(previous) && fixture.Host.Store.State.WantedMapEntries.Count == 0,
            "final real route durable with no NewWorld or arrival receipt");
        _evidence.Add(new { scenario = "navigation-obstruction-route", ticks, travelled = distance, planned = plan!.Length,
            start = state.Position, destination = target, final = previous.Position, directSegmentBlocked = true });
    }

    private async Task MovementFailure()
    {
        await using var fixture = Fixture("movement-save"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(AdventureFixture.Credentials());
        uint id = (await AdventureFixture.Create(client, AdventureFixture.Intent())).CharacterId;
        var binding = await AdventureFixture.Select(client, id);
        var moving = (await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(binding, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>().State!;
        var committed = await fixture.Step(client, moving); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        await fixture.Fault(client, true);
        var failed = await fixture.Step(client, committed);
        Check(!failed.Saved && !failed.Moving && failed.Code == "movement_save_failed" && failed.PositionRevision == committed.PositionRevision + 1,
            "actual scheduler save fault publishes frozen unsaved prefix");
        Check(disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "failed movement replacement leaves previous disk snapshot");
        fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
        var frozen = await AdventureFixture.State(client);
        Check(Position(frozen) == Position(failed) && frozen.PositionRevision == failed.PositionRevision && !frozen.Saved,
            "failed checkpoint does not advance or reapply step");
        Check(Code(await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(frozen, AdventureFixture.Target("yesou")))) == "movement_save_failed", "new movement cannot overtake unsaved position");
        var stopped = (await client.Call(AdventureMovementOp.Stop, AdventureFixture.Stop(frozen))).Json<AdventureMovementReply>();
        Check(stopped.Accepted && !stopped.State!.Moving && !stopped.State.Saved, "stop works while position save is blocked");
        int recoveryPackets = client.Observed.Count;
        await fixture.Fault(client, false);
        fixture.Clock.Advance(TimeSpan.FromMilliseconds(100)); await Task.Delay(150);
        var recovered = await AdventureFixture.State(client);
        Check(recovered.Saved && !recovered.Moving && Position(recovered) == Position(failed) && recovered.PositionRevision == failed.PositionRevision,
            "real background retry commits exactly the failed prefix without route restart");
        var loaded = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(fixture.StoreFile), BusinessStore.Json)!;
        Check(loaded.AdventurePlayers[id].Position == Position(failed) && loaded.AdventurePlayers[id].Revision == failed.PositionRevision,
            "disk exactly matches recovered fixed position and revision");
        bool recoveryPush = client.Observed.Skip(recoveryPackets).Any(p => p.Opcode == AdventureMovementOp.Changed &&
            p.Json<AdventureMovementReply>() is { RequestId: "", RequestOpcode: AdventureMovementOp.Changed, State: { Saved: true, Code: "" } } reply &&
            reply.State!.PositionRevision == failed.PositionRevision);
        Check(recovered.Code.Length == 0, "successful movement checkpoint clears transient save failure code");
        Check(recoveryPush, "successful movement checkpoint publishes unsolicited saved recovery without another position change");
        _evidence.Add(new { scenario = "movement-checkpoint-recovery", recovered.Saved, recovered.Code,
            changedPushObserved = recoveryPush });
        fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
        Check(Position(await AdventureFixture.State(client)) == Position(recovered), "checkpoint recovery never resurrects cancelled movement");
    }
}
