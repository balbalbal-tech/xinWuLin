using System.Diagnostics;
using Jianxia2.Shared;

static class PathSafetyTests
{
    private static PlayerState Self(WorldSnapshot s) => s.Players.Single(p => p.Id == s.SelfId);

    public static async Task ForcedDetour()
    {
        // Two-unit-wide L corridor. (0,0)->(4,4) crosses absent geometry,
        // but shared triangle edges provide a legal route via the (3,1) corner.
        const string nav = "{\"navigation\":{\"vertices\":[-1,-1,3,-1,3,1,-1,1,5,-1,5,1,3,5,5,5],\"indices\":[0,1,2,0,2,3,1,4,5,1,5,2,2,5,7,2,7,6]}}";
        await using var f = new Fixture(navigation: nav);
        await f.Start();
        await using var p = await f.Peer();
        await p.Register("pathfinder");
        uint id = await p.Create("绕障剑客");
        var start = await p.Select(id);
        var destination = new Vec3(4, 0, 4);
        Check.Success(await p.Action(Op.Move, new MoveRequest { Target = destination }), "Connected detour destination accepted");
        var samples = new List<WorldSnapshot> { start };
        var timer = Stopwatch.StartNew();
        while (timer.ElapsedMilliseconds < 5000)
        {
            var next = await p.Fresh(timeoutMs: 2000);
            samples.Add(next);
            if (!Self(next).Moving && Vec3.Distance(Self(next).Position, destination) < .02f) break;
        }
        Check.Near(4, Self(samples[^1]).Position.X, .02f, "Automatic path reaches target X around wall");
        Check.Near(4, Self(samples[^1]).Position.Z, .02f, "Automatic path reaches target Z around wall");
        Check.True(samples.All(s => { var v = Self(s).Position; return (v.X >= -1.001f && v.X <= 5.001f && v.Z >= -1.001f && v.Z <= 1.001f) || (v.X >= 2.999f && v.X <= 5.001f && v.Z >= 1 && v.Z <= 5.001f); }), "Every observed path position remains inside L corridor");
        Check.True(samples.Zip(samples.Skip(1)).All(pair => Vec3.Distance(Self(pair.First).Position, Self(pair.Second).Position) <= f.Rules.MoveSpeed * f.Rules.TickSeconds * (pair.Second.Tick - pair.First.Tick + 1) + .02f), "Automatic routing still obeys authoritative tick speed");
        Check.True(samples.Any(s => Self(s).Position.X >= 3 && Self(s).Position.Z <= 1.1f), "Path goes around required corner instead of crossing missing geometry");
        Check.True(!Self(samples[^1]).Moving, "Automatic movement finishes at destination");
    }

    public static async Task SpawnSafetyReviveProtection()
    {
        var rules = Fixture.QuietRules with
        {
            SpawnSafeRadius = 3,
            ReviveProtectionMs = 1600,
            MonsterSpawns = [new(5, 0, 0)],
            MonsterHp = 10000,
            MonsterAggroRange = 20,
            MonsterAttackRange = 20,
            MonsterMoveSpeed = 0,
            MonsterAttack = 25,
            MonsterAttackCooldownMs = 200,
            Skills = [new() { Id = "strike", Range = 20, MpCost = 0, CooldownMs = 100 }]
        };
        await using var f = new Fixture(rules);
        await f.Start();
        await using var p = await f.Peer();
        await p.Register("protected");
        uint id = await p.Create("安全复生");
        var s = await p.Select(id);
        await Task.Delay(350);
        s = await p.Fresh();
        Check.Equal(100, Self(s).Hp, "Safe spawn suppresses otherwise in-range monster damage");
        Check.True(Self(s).InSafeZone, "Server exposes safe-zone state at spawn");
        var cast = await p.Action(Op.Cast, new CastRequest { TargetId = s.Monsters.Single().Id });
        Check.True(!cast.Success && cast.Error.Contains("safe", StringComparison.Ordinal), "Safe spawn cannot be used for invulnerable monster farming");
        s = await p.Fresh();
        Check.Equal(10000, s.Monsters.Single().Hp, "Safe-zone rejected attack does not damage monster");
        Check.Success(await p.Action(Op.Move, new MoveRequest { Target = new(4, 0, 0) }), "Move outside safe spawn");
        s = await p.Fresh(x => Self(x).Hp < 100, 3000);
        Check.True(Self(s).Position.X > 3, "Monster damage starts only after leaving safe radius");
        Check.True(!Self(s).InSafeZone, "Server exposes unsafe state beyond radius");
        s = await p.Fresh(x => Self(x).Dead, 3000);
        Check.Equal(0, Self(s).Hp, "Outside safety zone player can die");
        Check.Success(await p.Action(Op.Revive, new EmptyRequest()), "Revive enters protection interval");
        var revived = await p.Snapshot(x => !Self(x).Dead && Self(x).Hp == 100 && Self(x).ProtectedUntilUnixMs > x.ServerUnixMs, 2000, s.Tick - 1);
        Check.Equal(rules.Spawn, Self(revived).Position, "Protected revive returns to spawn");
        Check.True(Self(revived).ProtectedUntilUnixMs - revived.ServerUnixMs <= rules.ReviveProtectionMs && Self(revived).ProtectedUntilUnixMs - revived.ServerUnixMs >= rules.ReviveProtectionMs - 150, "Revive protection duration is server assigned");
        Check.Success(await p.Action(Op.Move, new MoveRequest { Target = new(4, 0, 0) }), "Protected player may leave spawn");
        s = await p.Fresh(x => Self(x).Position.X >= 3.99f && !Self(x).Moving, 3000);
        Check.True(s.ServerUnixMs < Self(s).ProtectedUntilUnixMs, "Protection remains after reaching unsafe terrain");
        Check.Equal(100, Self(s).Hp, "Protection blocks damage outside spawn");
        await Task.Delay(200);
        s = await p.Fresh();
        Check.Equal(100, Self(s).Hp, "Repeated monster ticks cannot bypass active revive protection");
        var expiry = Self(s).ProtectedUntilUnixMs;
        s = await p.Fresh(x => Self(x).Hp < 100, 3000);
        Check.True(s.ServerUnixMs >= expiry, "Damage resumes after protection expires");
        Check.Equal(75, Self(s).Hp, "First post-protection monster hit has exact damage");
    }
}
