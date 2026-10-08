using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed partial class TrainingSkillsSuite
{
    private static async Task<StarterTrainingState> Training(MergedHostWire c)
    {
        var reply=await Read<StarterTrainingReply>(c,StarterTrainingOp.StateRequest,new EmptyRequest());
        return reply.Accepted&&reply.Saved&&reply.State is{} state?state:throw new InvalidOperationException("training_state:"+reply.Code);
    }
    private static StarterTrainingAttackRequest TrainingIntent(StarterTrainingState s,int target=1)=>new()
    {RequestId=Guid.NewGuid().ToString("N"),Session=s.Session,ExpectedRevision=s.Revision,TargetId=target,TargetGeneration=s.Targets.Single(t=>t.TargetId==target).Generation};
    private async Task TrainingWalk(MergedHostFixture f,MergedHostWire c,Vec3 target)
    {
        var before=await MergedHostFixture.State(c);
        var started=await Read<AdventureMovementReply>(c,AdventureMovementOp.Move,MergedHostFixture.Move(before,target));
        Check(started.Accepted&&started.State is{Saved:true},"training real movement admitted");var s=started.State!;
        for(int i=0;s.Moving&&i<1000;i++)
        {var old=s;f.Clock.Advance(TimeSpan.FromMilliseconds(100));movementTicks++;s=await c.ChangedAfter(s.PositionRevision);Check(s.Saved&&AdventureNavigation.Distance(old.Position,s.Position)<=.400001,"training uses actual bounded saved scheduler");}
        Check(!s.Moving&&Vec3.Distance(s.Position,target)<.001,"training reached target through actual movement");
    }
    private async Task TrainingDenied(MergedHostWire c,StarterTrainingAttackRequest request,string expected)
    {
        var reply=await Read<StarterTrainingReply>(c,StarterTrainingOp.Attack,request);
        Check(!reply.Accepted&&reply.Code==expected,"training rejects "+expected);
    }
    private async Task<ActiveSkillCastRequest> BeginTraining(MergedHostFixture f,MergedHostWire male,MergedHostWire female,MergedHostWire passive,MergedHostWire active,uint[] ids,
        StarterTrainingAttackRequest[] first,long[] cooldown)
    {
        foreach(var c in new[]{male,female})
        {
            var before=await Training(c);Check(!before.Adopted&&!before.QuestAccepted&&before.Targets.Count==0,"ordinary city completion has not auto-adopted273");
            var accepted=await Accept(c,"martial-teacher",273);
            Check(accepted.State is{Experience:310,Cash:200,Task3359:11}&&accepted.State.StarterTraining is{Adopted:true},"source273 explicitly accepted without granting reward");
        }
        // Only the pre-existing explicit passive QA owner receives a controlled
        // HP95 fixture. Ordinary protagonists keep their authentic untouched HP.
        await Mutate(f,passive,()=>{f.Host.Store.State.AdventurePlayers[ids[2]].Hp=95;f.Host.Store.Save();});
        var clients=new[]{male,female};
        for(int i=0;i<2;i++)
        {
            var s=await Training(clients[i]);await TrainingWalk(f,clients[i],s.Targets.Single(t=>t.TargetId==1).Position);
        }
        var maleState=await Training(male);var femaleState=await Training(female);
        Check(maleState.CharacterId==ids[0]&&femaleState.CharacterId==ids[1]&&maleState.Session!=femaleState.Session,"same local post IDs carry distinct authenticated owner contexts");
        await TrainingDenied(female,TrainingIntent(maleState),"starter_training_session_stale");
        foreach(var c in new[]{passive,active})
        {
            var denied=await Read<StarterTrainingReply>(c,StarterTrainingOp.Attack,TrainingIntent(maleState));
            Check(!denied.Accepted&&f.Host.Store.State.AdventurePlayers[ids[c==passive?2:3]].StarterTraining is null,"mature QA owner cannot borrow ordinary training context");
        }
        var forged=TrainingIntent(maleState);string raw=JsonSerializer.Serialize(forged,WireJson.Options);raw=raw[..^1]+",\"hp\":0}";
        Check((await male.Raw(StarterTrainingOp.Attack,raw)).Json<ActionResult>().Error=="malformed_payload","training client cannot supply authoritative HP");
        await TrainingDenied(male,TrainingIntent(maleState) with{TargetId=int.MaxValue},"starter_training_target_stale");
        await ProbePassiveTrainingBarrier(f,male,passive,ids[0],ids[2]);
        var pending=await ProbeActiveTrainingBarrier(f,male,active,ids[0],ids[3]);
        for(int i=0;i<2;i++)
        {
            var s=await Training(clients[i]);first[i]=TrainingIntent(s);
            if(i==0)
            {
                await f.Fault(clients[i],true);byte[] before=File.ReadAllBytes(f.StoreFile);
                var failed=await Read<StarterTrainingReply>(clients[i],StarterTrainingOp.Attack,first[i]);
                Check(!failed.Accepted&&!failed.Saved&&failed.Code=="starter_save_failed"&&before.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"training hit failure leaves all-producer disk snapshot unchanged");
                await f.Fault(clients[i],false);first[i]=TrainingIntent(await Training(clients[i]));
            }
            var hit=await Read<StarterTrainingReply>(clients[i],StarterTrainingOp.Attack,first[i]);
            Check(hit.Accepted&&hit.Saved&&hit.State!.Targets.Single(t=>t.TargetId==1).Hp==20&&hit.State.KillCount==0,"training first hit applies10 damage with both skill producers enabled");
            cooldown[i]=hit.State!.NextAttackUnixMs;
            var replay=await Read<StarterTrainingReply>(clients[i],StarterTrainingOp.Attack,first[i]);
            Check(replay.Accepted&&replay.WasReplay&&replay.State!.Targets.Single(t=>t.TargetId==1).Hp==20,"recent training reply survives saturated128-entry journey FIFO and applies once");
            var conflict=await clients[i].Call(StarterTrainingOp.Attack,first[i] with{TargetId=2});
            Check(conflict.Json<ActionResult>().Error=="request_id_payload_conflict","training same requestID conflicting target rejected");
            Check(f.Host.Store.State.AdventurePlayers[ids[i]].StarterTraining is{Hits.Count:1,Deaths.Count:0},"one authoritative durable hit receipt");
        }
        Check((await Active(active)).Target!.Hp==71&&f.Host.Store.State.ActiveSkills.Count==1&&f.Host.Store.State.CombatSkills.Count==1,"training hits preserve active target and independent QA registries");
        Passed("ordinary273-owner-context-fault-replay-and-partial-hits-beside-two-skill-producers");
        return pending;
    }
    private async Task CheckTrainingCold(MergedHostFixture f,MergedHostWire male,MergedHostWire female,uint[] ids,StarterTrainingAttackRequest[] first,long[] cooldown)
    {
        var clients=new[]{male,female};
        for(int i=0;i<2;i++)
        {
            var s=await Training(clients[i]);
            Check(s.Targets.Single(t=>t.TargetId==1).Hp==20&&s.KillCount==0&&s.NextAttackUnixMs==cooldown[i]&&s.Session!=first[i].Session,"cold shared restart keeps partial HP/cooldown and rotates owner token");
            await TrainingDenied(clients[i],first[i],"starter_training_session_stale");
            Check(f.Host.Store.State.AdventurePlayers[ids[i]].StarterTraining is{Hits.Count:1,Deaths.Count:0},"old cold attack intent cannot add receipt");
        }
        Passed("training-partial-damage-cold-restart-beside-pending-active-impact-and-passive-aggregate");
    }
    private async Task CompleteTraining(MergedHostFixture f,MergedHostWire male,MergedHostWire female,MergedHostWire passive,MergedHostWire active,uint[] ids)
    {
        var passiveBefore=await Passive(passive);
        string activeBefore=JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[ids[3]],BusinessStore.Json);
        var clients=new[]{male,female};
        for(int i=0;i<2;i++)
        {
            string inventory=JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[ids[i]].Inventory,BusinessStore.Json);
            for(int target=1;target<=3;target++)
            {
                var s=await Training(clients[i]);if(target>1)await TrainingWalk(f,clients[i],s.Targets.Single(t=>t.TargetId==target).Position);
                for(int remaining=target==1?2:3;remaining>0;remaining--)
                {
                    f.Clock.Advance(TimeSpan.FromMilliseconds(700));s=await Training(clients[i]);
                    var hit=await Read<StarterTrainingReply>(clients[i],StarterTrainingOp.Attack,TrainingIntent(s,target));
                    Check(hit.Accepted&&hit.Saved&&hit.State!.Targets.Single(t=>t.TargetId==target).Hp==10*(remaining-1),"training expected saved10HP transition");
                }
                var done=await Training(clients[i]);Check(done.KillCount==target&&done.TriggerCompleted==(target==3),"only distinct fatal transitions grant source count");
            }
            var player=f.Host.Store.State.AdventurePlayers[ids[i]];
            Check(player.Experience==310&&f.Host.Store.State.Gameplay.Actors[ids[i]].Economy!.Cash==200&&player.Hp==100&&inventory==JsonSerializer.Serialize(player.Inventory,BusinessStore.Json),"training deaths give no killEXP cash damage or inventory changes");
            await TrainingWalk(f,clients[i],(await MergedHostFixture.World(clients[i])).Npcs.Single(n=>n.Key=="martial-teacher").Position);
            var menu=await Open(clients[i],"martial-teacher");var finish=TaskIntent(menu,273) with{RequestId=Guid.NewGuid().ToString("N")};
            var reply=await Read<StarterStoryReply>(clients[i],StarterStoryOp.Finish,finish);
            Check(reply.Accepted&&reply.Saved&&reply.Effects.Count(e=>e.Kind=="experience")==1&&reply.Effects.Count(e=>e.Kind=="cash")==1,"source80EXP500cash rewards committed once at actual teacher");
            var replay=await Read<StarterStoryReply>(clients[i],StarterStoryOp.Finish,finish);
            Check(replay.Accepted&&replay.WasReplay&&replay.Effects.Count==0,"training turn-in replay emits no duplicate reward effects");
            await CheckTrainingComplete(f,clients[i],ids[i]);await NoGrant(f,clients[i],ids[i],i==0?"male":"female");
        }
        var passiveAfter=await Passive(passive);
        Check(passiveAfter.Experience==passiveBefore.Experience&&passiveAfter.Cash==passiveBefore.Cash&&passiveAfter.GlobalRandomSeed==passiveBefore.GlobalRandomSeed&&passiveAfter.PointContribution==passiveBefore.PointContribution&&activeBefore==JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[ids[3]],BusinessStore.Json),"all training transactions preserve existing skill ownership resource records while passive frames advance");
        Check((await Active(active)).Target!.Hp==0&&(await Passive(passive)).PointContribution==25,"both skill services remain queryable after full training");
        Passed("both-ordinary-training-journeys-nine-hits-three-deaths-source-turnin-and-idempotence");
    }
    private async Task CheckTrainingComplete(MergedHostFixture f,MergedHostWire c,uint id)
    {
        var story=await StoryState(c);var training=await Training(c);var player=f.Host.Store.State.AdventurePlayers[id];
        Check(story.State is{Experience:390,Cash:700,Level:1,Task3359:11,InventoryVersion:2}&&story.State.Tasks.All(t=>t.Completed&&!t.Accepted)&&story.State.Items.Count==4,"both source city and273 rewards persist exactly without levelup or inventory loss");
        Check(training is{QuestCompleted:true,QuestAccepted:false,KillCount:3,TriggerCompleted:true}&&training.Targets.All(t=>t.Hp==0&&t.DeathCredited)&&player.StarterTraining is{Hits.Count:9,Deaths.Count:3,Completion:not null},"terminal training ledger survives shared save and reopen");
    }
}
