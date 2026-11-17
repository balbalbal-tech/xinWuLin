using Jianxia2.Shared;

const string lCorridor = "{\"navigation\":{\"vertices\":[-1,-1,3,-1,3,1,-1,1,5,-1,5,1,3,5,5,5],\"indices\":[0,1,2,0,2,3,1,4,5,1,5,2,2,5,7,2,7,6]}}";
var sourceRules = WireJson.Decode<GameRules>(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "game_rules.json")));
Check.True(sourceRules.Skills.Single(s => s.Id == "power").RequiresLineOfSight,
    "shipped NEW power rule explicitly requires line of sight");
var rules = sourceRules with
{
    Spawn = new(0, 0, 0), SpawnSafeRadius = 0, TickSeconds = .05f,
    MonsterSpawns = [new(4, 0, 0), new(4, 0, 4)],
    MonsterAggroRange = 0, MonsterAttackRange = 0, MonsterAttack = 0
};

await using (var f = new Fixture(rules, lCorridor))
{
    await f.Start();
    await using var p = await f.Peer();
    await p.Register("power_los_nav");
    uint id = await p.Create("破阵测试");
    var start = await p.Select(id);
    uint clearTarget = start.Monsters.Single(m => m.Position.Z == 0).Id;
    uint blockedTarget = start.Monsters.Single(m => m.Position.Z == 4).Id;
    Check.Success(await p.Action(Op.Move, new MoveRequest { Target = new(.5f, 0, 0) }), "move out of spawn safe area");
    await p.Fresh(s => Math.Abs(Self(s).Position.X - .5f) < .02f && !Self(s).Moving);

    Check.Error(await p.Action(Op.Cast, new CastRequest { SkillId = "power", TargetId = blockedTarget }),
        "line_of_sight_blocked", "server rejects power across missing navigation geometry");
    var unchanged = await p.Fresh();
    Check.Equal(50, Self(unchanged).Mp, "blocked cast spends no MP");
    Check.Equal(45, unchanged.Monsters.Single(m => m.Id == blockedTarget).Hp, "blocked cast causes no damage");
    Check.Equal(0L, Self(unchanged).Skills.Single(s => s.Id == "power").ReadyAtUnixMs, "blocked cast starts no cooldown");

    Check.Success(await p.Action(Op.Cast, new CastRequest { SkillId = "power", TargetId = clearTarget }),
        "clear navigation segment still admits power");
    var committed = await p.Fresh(s => Self(s).Mp == 40 && s.Monsters.Single(m => m.Id == clearTarget).Hp < 45);
    Check.True(Self(committed).Skills.Single(s => s.Id == "power").ReadyAtUnixMs > committed.ServerUnixMs,
        "accepted cast spends resources and starts its server cooldown");
}

await using (var f = new Fixture(rules with { MonsterSpawns = [new(4, 0, 0)] }))
{
    await f.Start();
    await using var p = await f.Peer();
    await p.Register("power_los_missing");
    uint id = await p.Create("视线缺图测试");
    var start = await p.Select(id);
    uint target = start.Monsters.Single().Id;
    Check.Success(await p.Action(Op.Move, new MoveRequest { Target = new(.5f, 0, 0) }), "move without optional map");
    await p.Fresh(s => Math.Abs(Self(s).Position.X - .5f) < .02f && !Self(s).Moving);
    Check.Error(await p.Action(Op.Cast, new CastRequest { SkillId = "power", TargetId = target }),
        "line_of_sight_unavailable", "LOS-configured skill fails closed when navigation is unavailable");
    Check.Success(await p.Action(Op.Cast, new CastRequest { SkillId = "strike", TargetId = target }),
        "unconfigured skill keeps its existing cast path");
}

Console.WriteLine($"Power skill line-of-sight TCP: {Check.Assertions} assertions passed");

static PlayerState Self(WorldSnapshot snapshot) => snapshot.Players.Single(p => p.Id == snapshot.SelfId);
