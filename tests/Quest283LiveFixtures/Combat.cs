using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private static async Task<ActiveSkillState> Combat(TrainingHostWire c) =>
        (await c.Call(ActiveSkillOp.StateRequest, new EmptyRequest())).Json<ActiveSkillState>();
    private static async Task<NoviceHuntingState> Hunting(TrainingHostWire c) =>
        (await c.Call(NoviceHuntingOp.StateRequest, new EmptyRequest())).Json<NoviceHuntingReply>().State ?? throw new InvalidDataException("hunting_state_missing");
    private static NoviceHuntingAttackRequest RabbitIntent(NoviceHuntingState s, int id) => new()
    {
        RequestId = Guid.NewGuid().ToString("N"), Session = s.Session, ExpectedRevision = s.Revision,
        TargetId = id, TargetGeneration = s.Targets.Single(t => t.TargetId == id).Generation
    };

    private async Task Learn(TrainingHostFixture f, TrainingHostWire c, uint id, int? skill)
    {
        var state = (await c.Call(OrdinaryCombatOp.StateRequest, new EmptyRequest())).Json<OrdinaryCombatState>();
        var opened = (await c.Call(OrdinaryCombatOp.Open, new OrdinaryCombatOpenRequest
        {
            LessonSkillId = skill, Generation = state.Generation,
            MovementSession = state.MovementSession, PositionRevision = state.PositionRevision
        })).Json<OrdinaryCombatReply>();
        Check(opened.Accepted && opened.State!.CanLearn, "real teacher contact:" + opened.Code);
        state = opened.State!;
        var learned = (await c.Call(OrdinaryCombatOp.Learn, new OrdinaryCombatLearnRequest
        {
            LessonSkillId = skill, Generation = state.Generation, MovementSession = state.MovementSession,
            PositionRevision = state.PositionRevision, LearningToken = state.LearningToken,
            ExpectedActorRevision = state.ActorRevision, ExpectedPlayerRevision = state.PlayerRevision
        })).Json<OrdinaryCombatReply>();
        Check(learned.Accepted && learned.Saved && f.Host.Store.State.ActiveSkills[id].Learned.ContainsKey(skill ?? 35), "real lesson saved:" + learned.Code);
    }

    private async Task Basic(TrainingHostFixture f, TrainingHostWire c, int id)
    {
        f.Clock.Advance(TimeSpan.FromMilliseconds(700));
        await Task.Delay(35);
        var before = await Hunting(c); int hp = before.Targets.Single(t => t.TargetId == id).Hp;
        var reply = (await c.Call(NoviceHuntingOp.Attack, RabbitIntent(before, id))).Json<NoviceHuntingReply>();
        Check(reply.Accepted && reply.Saved && reply.State!.Targets.Single(t => t.TargetId == id).Hp == hp - Math.Min(10, hp), "real rabbit basic damage:" + reply.Code);
    }

    private async Task Pickup(TrainingHostWire c, int id)
    {
        var state = await Hunting(c);
        Check(state.Targets.Single(t => t.TargetId == id) is { Hp: 0, LootAvailable: true, PickedUp: false }, "real carrier death made loot");
        var reply = (await c.Call(NoviceHuntingOp.Pickup, RabbitIntent(state, id))).Json<NoviceHuntingReply>();
        Check(reply.Accepted && reply.Saved && reply.State!.Targets.Single(t => t.TargetId == id).PickedUp, "real tail pickup:" + reply.Code);
    }

    private async Task KillWithSkill(TrainingHostFixture f, TrainingHostWire c, uint id, int rabbit)
    {
        while ((await Hunting(c)).Targets.Single(t => t.TargetId == rabbit).Hp > 0)
        {
            await Settle(f, c);
            var before = await Combat(c);
            Check(before.Gas > ReservedGas, "finite gas insufficient for natural skill death while reserving two gas; no refill permitted");
            var target = before.RabbitTargets.Single(t => t.EntityId == rabbit);
            var request = new ActiveSkillCastRequest
            {
                RequestId = Guid.NewGuid().ToString("N"), CasterGeneration = before.Generation,
                CastSequence = before.NextCastSequence, ExpectedRevision = before.Revision,
                SkillId = 35, SkillLevel = 1, TargetId = target.EntityId, TargetGeneration = target.Generation,
                TargetRevision = target.Revision, RabbitTarget = target.RabbitTarget,
                MovementSession = before.MovementSession, PositionRevision = before.PositionRevision
            };
            var reply = (await c.Call(ActiveSkillOp.Cast, request)).Json<ActiveSkillReply>();
            Check(reply.Accepted && reply.Saved && reply.State!.Gas == before.Gas - 1, "real skill cast debits one gas:" + reply.Code);
            // Advance time only. The host's real lifecycle scheduler owns impacts.
            f.Clock.Advance(TimeSpan.FromMilliseconds(1600));
            bool completed = false;
            for (int n = 0; n < 240; n++)
            {
                await Task.Delay(25);
                var state = await Combat(c);
                if (state.PendingCastId == "") { completed = true; break; }
            }
            Check(completed, "real skill scheduler terminal");
        }
        var p = f.Host.Store.State.AdventurePlayers[id];
        Check(p.NoviceHunting is { Version: 2, Combat: not null } &&
            p.NoviceHunting.Combat.Receipts.Any(r => r.Target.LocalId == rabbit && r.Source is not null && r.Death is not null && r.HpAfter == 0),
            "actual source-bearing skill death receipt and LiveRabbit promotion");
        Check(p.CombatResources!.Gas >= ReservedGas, "finite gas remains for283 pre/post combat");
        BusinessStore.Validate(f.Host.Store.State);
        Console.WriteLine("PASS real skill rabbit death and LiveRabbit receipts; finite gas reserve retained");
    }

    private async Task Settle(TrainingHostFixture f, TrainingHostWire c)
    {
        f.Clock.Advance(TimeSpan.FromMilliseconds(3100));
        for (int n = 0; n < 240; n++)
        {
            await Task.Delay(25);
            var state = await Combat(c);
            if (state.PendingCastId == "" && f.Host.Store.State.AdventurePlayers[state.CharacterId].NoviceHunting?.Combat?.Targets.Values.All(t => t.FetterCount == 0) != false) return;
        }
        throw new TimeoutException("real_combat_lifecycle_did_not_settle");
    }
}
