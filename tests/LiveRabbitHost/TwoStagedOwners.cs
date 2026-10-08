using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task TwoStagedOwners(EarnedCheckpoint earned)
    {
        string save=Path.Combine(temporary,"two-genuinely-earned-staged-owners");CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();
        await using var a=await f.Login(earned.Auth);await TrainingHostFixture.Select(a,earned.Id);
        var aBefore=await Combat(a);
        var aCast=(await a.Call(ActiveSkillOp.Cast,CastIntent(aBefore,earned.RabbitId))).Json<ActiveSkillReply>();
        Check(aCast.Accepted&&aCast.Saved,"lower-ID original owner genuinely enters staged rabbit context");
        await CancelByMovement(f,a,earned.RabbitId);
        Check(f.Host.ActiveSkills!.HasWholeProposalContext(earned.Id)&&(await Combat(a)).PendingCastId=="","lower-ID A has real staged context with no pending cast");
        int aGas=(await Combat(a)).Gas!.Value;
        // The higher-ID account is registered, created, moved, trained, and
        // taught through the same real production TCP route. No owner IDs,
        // quest receipts, skill grants, seeds or saved ledgers are remapped.
        var secondAuth=TrainingHostFixture.Credentials();await using var b=await f.Register(secondAuth);
        uint id;
        using(var stopDrain=new CancellationTokenSource())
        {
            // One reader owns A while B's real journey broadcasts World states.
            // Drain via genuine Ping/reply boundaries, respecting the bounded
            // host queue. Join it before any subsequent explicit A request.
            async Task DrainA()
            {
                while(!stopDrain.IsCancellationRequested)
                {
                    await a.Call(Op.Ping,new EmptyRequest());
                    try {await Task.Delay(100,stopDrain.Token);}
                    catch(OperationCanceledException)when(stopDrain.IsCancellationRequested){break;}
                }
            }
            Task draining=DrainA();
            try
            {
                var created=await TrainingHostFixture.Create(b,TrainingHostFixture.Intent("并行猎兔客"));Check(created.Accepted,"higher-ID B real character creation");
                id=created.CharacterId;Check(id>earned.Id,"A sorts before B in ordinary owner enumeration");await TrainingHostFixture.Select(b,id);
                await EarnSecondLesson(f,b);await Through279(f,b);
                var hunt=await Hunting(b);await Walk(f,b,hunt.Targets.Single(x=>x.TargetId==1).Position,"second earned owner's canonical rabbit1");
            }
            finally {stopDrain.Cancel();await draining;}
        }
        var before=await Combat(b);var intent=CastIntent(before,1);
        var cast=(await b.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();
        Check(cast.Accepted&&cast.Saved&&f.Host.ActiveSkills!.HasWholeProposalContext(id),"higher-ID B genuinely enters staged rabbit context");
        await f.Fault(b,true);f.Clock.Advance(TimeSpan.FromMilliseconds(400));await WaitHeld(f,b,false);
        var held=f.Host.ActiveSkills!.RetainedWholeProposal!;
        Check(held.CharacterId==id&&f.Host.ActiveSkills!.HeldWholeOwner==id,"global retained impact belongs to higher-ID B");
        var expected=held.CopySnapshot();
        Check((await a.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"lower-ID staged A logout queues behind higher-ID B retained impact");
        Check(!held.Applied&&f.Host.ActiveSkills!.HeldWholeOwner==id,"A departure cannot overwrite B held proposal");
        await f.Fault(b,false);
        var done=await Until(b,s=>s.Saved&&s.Events.Any(e=>e.CastId==cast.State!.PendingCastId&&e.StageSlot==1&&e.Kind is "Damage" or "Miss"),"higher-ID retained impact survives lower-ID context logout");
        Check(held.Applied&&f.Host.ActiveSkills!.HeldWholeOwner is null&&done.Gas==before.Gas-1,"held-owner priority releases B then cleans A without deadlock");
        Check(done.RabbitTargets.Single(x=>x.EntityId==1).Hp==expected.AdventurePlayers[id].NoviceHunting!.Rabbits.Single(x=>x.Id==1).Hp&&
            f.Host.Store.State.AdventurePlayers[id].Experience==expected.AdventurePlayers[id].Experience,"B exact sealed source hit-or-miss applies with original RNG, no forced seed");
        await using var rejoin=await f.Login(earned.Auth);await TrainingHostFixture.Select(rejoin,earned.Id);var old=await Combat(rejoin);
        Check(old.PendingCastId==""&&old.Gas==aGas&&old.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50,"lower-ID A reconnects with own cancellation, gas and canonical rabbit untouched");
        await CancelByMovement(f,b,1);BusinessStore.Validate(f.Host.Store.State);
        scenarios.Add("two independently genuine261–279+武师 owners: lower-ID staged A logout while higher-ID B retains failed source impact; held-owner-first retry, exact hit/miss RNG, independent reconnect");
    }

    private async Task EarnSecondLesson(TrainingHostFixture f,TrainingHostWire c)
    {
        var story=await OrdinaryChain(f,c,"male");story=await Story(c,StarterStoryOp.Accept,Intent(story,273));Check(story.Accepted,"second actual273 accepted");
        foreach(int target in new[]{1,2,3})
        {
            await Walk(f,c,(await Training(c)).Targets.Single(x=>x.TargetId==target).Position,"second training target"+target);
            for(int n=0;n<3;n++)await Hit(f,c,target);
        }
        await WalkNpc(f,c,"martial-teacher");story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Finish,Intent(story,273));
        Check(story.Accepted&&story.State is {Experience:390,Cash:700,Task3359:11},"second genuine273 complete");
        var state=await Lesson(c);var opened=(await c.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest {
            Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision})).Json<OrdinaryCombatReply>();
        Check(opened.Accepted&&opened.State!.CanLearn,"second genuine 武师 contact");state=opened.State!;
        var learned=(await c.Call(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest {Generation=state.Generation,MovementSession=state.MovementSession,
            PositionRevision=state.PositionRevision,LearningToken=state.LearningToken,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision})).Json<OrdinaryCombatReply>();
        Check(learned.Accepted&&learned.Saved&&learned.State!.Learned.Single()==new CombatLearnedSkill(35,1,1),"second independently earned GS35L1, no remapped grants");
    }
}
