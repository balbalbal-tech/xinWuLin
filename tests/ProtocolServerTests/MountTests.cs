using Jianxia2.Shared;

static class MountTests
{
    private static PlayerState Self(WorldSnapshot s) => s.Players.Single(p => p.Id == s.SelfId);

    public static async Task MountMovementCombatPersistence()
    {
        var rules = Fixture.QuietRules with
        {
            MountSpeedMultiplier = 1.5f,
            MonsterSpawns = [new(1, 0, 0)],
            MonsterAggroRange = 0,
            MonsterHp = 60
        };
        await using var f = new Fixture(rules);
        await f.Start();
        var p = await f.Peer();
        await p.Register("rider");
        uint id = await p.Create("骑乘剑客");
        var start = await p.Select(id);
        Check.True(!Self(start).Mounted, "New character starts dismounted");
        Check.Near(5, Self(start).MoveSpeed, .001f, "Unmounted movement speed");
        Check.Success(await p.Action(Op.Mount, new MountRequest { Mounted = true }), "Mount owned active character");
        var s = await p.Fresh(x => Self(x).Mounted);
        Check.Near(7.5f, Self(s).MoveSpeed, .001f, "Mounted speed is server rule multiplier");
        Check.Success(await p.Action(Op.Mount, new MountRequest { Mounted = true }), "Repeated mount remains safe");
        s = await p.Fresh();
        Check.Near(7.5f, Self(s).MoveSpeed, .001f, "Repeated mount cannot stack speed multiplier");
        start = s;
        Check.Success(await p.Action(Op.Move, new MoveRequest { Target = new(10, 0, 0) }), "Mounted destination accepted");
        s = await p.Fresh(x => Self(x).Position.X > 0);
        Check.True(Self(s).Position.X < 10, "Mounted move does not teleport");
        Check.True(Self(s).Position.X <= 7.5f * rules.TickSeconds * (s.Tick - start.Tick + 1) + .01f, "Mounted tick displacement bounded by multiplied speed");
        s = await p.Fresh(x => !Self(x).Moving && Self(x).Position.X >= 9.99f, 3000);
        Check.Near(10, Self(s).Position.X, .01f, "Mounted movement reaches destination");
        Check.Error(await p.Action(Op.Cast, new CastRequest { TargetId = s.Monsters.Single().Id }), "out_of_range", "Invalid mounted attack rejected");
        s = await p.Fresh();
        Check.True(Self(s).Mounted, "Failed cast does not silently dismount");
        Check.Success(await p.Action(Op.Move, new MoveRequest { Target = new() }), "Ride back to valid combat range");
        s = await p.Fresh(x => !Self(x).Moving && Vec3.Distance(Self(x).Position, new()) < .01f, 3000);
        Check.Success(await p.Action(Op.Cast, new CastRequest { TargetId = s.Monsters.Single().Id }), "Successful cast while mounted");
        s = await p.Fresh(x => !Self(x).Mounted);
        Check.Near(5, Self(s).MoveSpeed, .001f, "Successful cast dismounts and restores base speed");
        Check.Equal(40, s.Monsters.Single().Hp, "Dismounting cast still applies exact damage");
        Check.Success(await p.Action(Op.Mount, new MountRequest { Mounted = true }), "Remount before persistence check");
        await p.Fresh(x => Self(x).Mounted);
        await p.DisposeAsync();
        await f.Restart();
        await using var restored = await f.Peer();
        var login = (await restored.Request(Op.AuthLogin, new AuthRequest { Username = "rider", Password = Fixture.Password })).Json<AuthResult>();
        Check.True(login.Success, "Mounted character account persists");
        s = await restored.Select(id);
        Check.True(Self(s).Mounted, "Mounted state persists into new GameServer");
        Check.Near(7.5f, Self(s).MoveSpeed, .001f, "Restored mount retains authoritative speed");
        Check.Success(await restored.Action(Op.Mount, new MountRequest { Mounted = false }), "Explicit dismount");
        s = await restored.Fresh(x => !Self(x).Mounted);
        Check.Near(5, Self(s).MoveSpeed, .001f, "Explicit dismount restores base speed");
        Check.Success(await restored.Action(Op.CharacterLeave, new EmptyRequest()), "Leave mounted test world");
        Check.Error(await restored.Action(Op.Mount, new MountRequest { Mounted = true }), "character_required", "Mount requires active owned character");
    }
}
