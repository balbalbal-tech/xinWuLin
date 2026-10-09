using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private async Task ZeroGasBranch(Checkpoint earned)
    {
        string save=Path.Combine(temporary,"zero-gas");CopySave(earned.Save,save);long ticks;
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
            var active=await Combat(c);await Walk(f,c,active.Target!.Position,"spend finite gas via actual accepted/cancelled casts");
            uint seed=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ProbabilitySeed,bytes=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ByteSeed;
            for(int n=0;n<10;n++)
            {
                f.Clock.Advance(TimeSpan.FromMilliseconds(2100));await Task.Delay(125);active=await Combat(c);
                var cast=(await c.Call(ActiveSkillOp.Cast,CastIntent(active,35))).Json<ActiveSkillReply>();Check(cast.Accepted,"finite gas root admission "+n);
                await Walk(f,c,active.Target!.Position,"real movement interrupts pending cast");
            }
            Check((await Combat(c)).Gas==0&&f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ProbabilitySeed==seed&&f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ByteSeed==bytes,"ten debits/no impacts leave gas0 and exact RNG");
            await LearnSecond(f,c,earned.Id);Check((await Combat(c)).Gas==0,"gas0 may learn36 without refill");
            await Walk(f,c,(await Combat(c)).Target!.Position,"gas0 practice");active=await Combat(c);
            await Reject(f,c,ActiveSkillOp.Cast,CastIntent(active,36),"active_gas_insufficient");BusinessStore.Validate(f.Host.Store.State);ticks=f.Clock.GetTimestamp();
        }
        await using(var cold=new TrainingHostFixture(root,maps,save,initialClockTicks:ticks))
        {await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);Check((await Combat(c)).Gas==0,"cold second lesson still gas0");}
        scenarios.Add("genuine ten35 accepted/cancelled casts, gas0 may learn36, no RNG draw/refill, rejected36 remains gas0, cold persisted");
    }
    private async Task BeforePromotionBranch(Checkpoint earned)
    {
        string save=Path.Combine(temporary,"before-promotion");CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
        await LearnSecond(f,c,earned.Id);await CastAndResolve(f,c,36,null);await WalkNpc(f,c,"martial-teacher");await Through279(f,c);await CastAndResolve(f,c,36,1);
        Check(f.Host.Store.State.AdventurePlayers[earned.Id].NoviceHunting!.Combat!.PrefixOwner.SecondLesson is not null,"v1 rabbit promotion after36 captures valid second-lesson ownership");
        BusinessStore.Validate(f.Host.Store.State);
        var changed=SecondCombatLessonPolicy.Copy(f.Host.Store.State);changed.ActiveSkills[earned.Id].SecondLesson!.Receipt.RequestId=Guid.NewGuid().ToString("N");
        bool denied=false;try{BusinessStore.Validate(changed);}catch(InvalidDataException e){denied=e.Message=="live_rabbit_owner_prefix";if(!denied)throw;}
        Check(denied,"promotion after lesson binds the same captured second receipt in both directions");
        scenarios.Add("learn36 before town/rabbit adoption, original v1 prefix and nested source provenance replay; independently valid replacement second receipt rejected against promotion capture");
    }
    private async Task LessonFaultBranches(Checkpoint earned)
    {
        foreach(bool post in new[]{false,true})
        {
            string save=Path.Combine(temporary,"lesson-fault-"+post);CopySave(earned.Save,save);string coldPath=Path.Combine(temporary,"lesson-cold-"+post);long ticks=0;
            var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);bool rejectedShutdown=false;
            try
            {
                await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);var intent=await OpenLesson(c,36);
                if(post)await MutateNegative(f,c,()=>f.Host.Store.AfterSecondLessonReplace=()=>throw new IOException("second_lesson_after_actual_replace"));else await f.Fault(c,true);
                string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);var result=(await c.Call(OrdinaryCombatOp.Learn,intent)).Json<OrdinaryCombatReply>();
                Check(!result.Accepted&&f.StateJson()==before,"failed lesson no live grant/refill "+post);
                if(post)
                {
                    Check(!disk.SequenceEqual(File.ReadAllBytes(f.StoreFile))&&!result.Saved,"postreplace lesson new disk with uncertain live publication");
                    var onDisk=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(f.StoreFile),BusinessStore.Json)!;BusinessStore.Validate(onDisk);
                    Check(onDisk.ActiveSkills[earned.Id].SecondLesson is not null&&SecondCombatLessonPolicy.Hash(onDisk.AdventurePlayers[earned.Id].CombatResources)==SecondCombatLessonPolicy.Hash(f.Host.Store.State.AdventurePlayers[earned.Id].CombatResources),"postreplace second ownership exact saved no gas mutation");
                    CopySave(save,coldPath);ticks=f.Clock.GetTimestamp();
                }
                else
                {
                    Check(disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"pre-replace second lesson preserves exact old file");await f.Fault(c,false);
                    var retry=(await c.Call(OrdinaryCombatOp.Learn,intent)).Json<OrdinaryCombatReply>();Check(retry.Accepted&&retry.Saved&&!retry.WasReplay,"same command may retry definite pre-replace failure once");
                    BusinessStore.Validate(f.Host.Store.State);
                }
            }
            finally
            {
                f.Host.Store.AfterSecondLessonReplace=null;
                try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){rejectedShutdown=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);if(!post||!rejectedShutdown)throw;}
            }
            if(post)
            {
                Check(rejectedShutdown,"uncertain lesson never overwrites new disk on shutdown");
                await using var cold=new TrainingHostFixture(root,maps,coldPath,initialClockTicks:ticks);await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
                Check((await Combat(c)).LearnedSkills?.Count==2,"postreplace cold actual second ownership exactly once");BusinessStore.Validate(cold.Host.Store.State);
            }
        }
        scenarios.Add("second lesson filesystem pre/post-replace faults: no live partial grant, exact old/new disk, no stale shutdown overwrite, cold recovery");
    }
    private async Task WaitHeld(TrainingHostFixture f,TrainingHostWire c,bool post)
    {for(int n=0;n<240;n++){await Combat(c);if(post?f.Host.ActiveSkills!.WholeProposalFaulted:f.Host.ActiveSkills!.RetainedWholeProposal is not null)return;await Task.Delay(25);}throw new TimeoutException("36 actual atomic seam not reached");}
    private async Task FaultBranches(Checkpoint earned)
    {
        foreach(bool child in new[]{false,true})foreach(bool post in new[]{false,true})
        {
            string label=child+"-"+post,save=Path.Combine(temporary,"impact-"+label);CopySave(earned.Save,save);string coldPath=Path.Combine(temporary,"impact-cold-"+label);long ticks=0;OnlineState? onDisk=null;
            var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);bool rejectedShutdown=false;
            try
            {
                await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);var active=await Combat(c);
                var admitted=(await c.Call(ActiveSkillOp.Cast,CastIntent(active,36,earned.Rabbit))).Json<ActiveSkillReply>();Check(admitted.Accepted&&admitted.Saved,"fault branch36 root admitted");string castId=admitted.State!.PendingCastId;
                if(child){f.Clock.Advance(TimeSpan.FromMilliseconds(300));await Until(c,s=>s.Events.Any(e=>e.CastId==castId&&e.StageSlot==1&&e.Kind is "Damage" or "Miss"),"fault child committed root");}
                if(post)await MutateNegative(f,c,()=>f.Host.Store.AfterWholeTransitionReplace=()=>throw new IOException("36_after_actual_replace"));else await f.Fault(c,true);
                string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);f.Clock.Advance(TimeSpan.FromMilliseconds(300));await WaitHeld(f,c,post);
                Check(f.StateJson()==before,"36 staged impact live remains exact prefix "+label);
                if(post)
                {
                    Check(!disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"36 postreplace actual disk differs");onDisk=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(f.StoreFile),BusinessStore.Json)!;BusinessStore.Validate(onDisk);
                    CopySave(save,coldPath);ticks=f.Clock.GetTimestamp();
                }
                else
                {
                    var held=f.Host.ActiveSkills!.RetainedWholeProposal!;var exact=held.CopySnapshot();string seal=held.AfterSha256;
                    Check(disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"36 prereplace exact durable prefix");await c.Call(Op.Ping,new EmptyRequest());await Task.Delay(150);
                    Check(held.AfterSha256==seal&&f.StateJson()==before,"36 retained proposal immutable/no reroll");await f.Fault(c,false);
                    await Until(c,s=>s.Saved&&f.Host.ActiveSkills!.RetainedWholeProposal is null,"36 exact retry");
                    Check(held.Applied&&f.StateJson()==JsonSerializer.Serialize(exact,BusinessStore.Json),"36 exact after-image retry commits once");
                    Check(File.ReadAllBytes(f.StoreFile).SequenceEqual(PreparedWholeTransition.Serialize(f.Host.Store.State)),"36 actual file equals applied proposal");
                    if(!child)await Walk(f,c,(await Hunting(c)).Targets.Single(x=>x.TargetId==earned.Rabbit).Position,"cancel fault branch pending child");
                }
            }
            finally
            {
                try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){rejectedShutdown=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);if(!post||!rejectedShutdown)throw;}
            }
            if(post)
            {
                Check(rejectedShutdown,"36 postreplace refuses stale shutdown");await using var cold=new TrainingHostFixture(root,maps,coldPath,initialClockTicks:ticks+TimeSpan.FromSeconds(10).Ticks);
                await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
                var current=cold.Host.Store.State;Check(current.AdventurePlayers[earned.Id].CombatResources!.Gas==onDisk!.AdventurePlayers[earned.Id].CombatResources!.Gas&&
                    current.AdventurePlayers[earned.Id].NoviceHunting!.Rabbits.Single(x=>x.Id==earned.Rabbit).Hp==onDisk.AdventurePlayers[earned.Id].NoviceHunting!.Rabbits.Single(x=>x.Id==earned.Rabbit).Hp&&
                    current.ActiveSkills[earned.Id].Whole!.ProbabilitySeed==onDisk.ActiveSkills[earned.Id].Whole!.ProbabilitySeed&&current.ActiveSkills[earned.Id].Whole!.ByteSeed==onDisk.ActiveSkills[earned.Id].Whole!.ByteSeed,"36 cold stage preserves exact gas HP RNG without offline next stage");BusinessStore.Validate(current);
            }
        }
        scenarios.Add("36 root and179 child pre/post-replace filesystem faults, immutable retained retries and actual committed cold image/no offline extra impacts");
    }
    private async Task LifecycleBranches(Checkpoint earned)
    {
        foreach(string action in new[]{"leave","replace","disconnect","cold"})
        {
            string save=Path.Combine(temporary,"lifecycle36-"+action);CopySave(earned.Save,save);string? coldPath=null;long ticks=0;int gas=0;
            await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks))
            {
                await f.Host.StartAsync();var c=await f.Login(earned.Auth);
                try
                {
                    await TrainingHostFixture.Select(c,earned.Id);var view=await Combat(c);gas=view.Gas!.Value-1;var intent=CastIntent(view,36,earned.Rabbit);
                    var cast=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();Check(cast.Accepted,"36 lifecycle accepted "+action);
                    if(action=="cold"){coldPath=Path.Combine(temporary,"36-accepted-cold");CopySave(save,coldPath);ticks=f.Clock.GetTimestamp();}
                    else
                    {
                        if(action=="leave"){Check((await c.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"actual36 leave");await TrainingHostFixture.Select(c,earned.Id);}
                        else
                        {
                            if(action=="disconnect")await c.DisposeAsync();await using var replacement=await f.Login(earned.Auth);await TrainingHostFixture.Select(replacement,earned.Id);
                            if(action=="replace")await Reject(f,c,ActiveSkillOp.Cast,intent with{RequestId=Guid.NewGuid().ToString("N")},"character_required","active_owner_required");
                        }
                        f.Clock.Advance(TimeSpan.FromSeconds(10));await Task.Delay(150);
                        var owner=f.Host.Store.State.ActiveSkills[earned.Id];var stored=owner.Whole!.Casts.Last();
                        Check(owner.PendingCastId==""&&stored.Events.All(e=>e.Kind is not("Damage" or "Death"))&&f.Host.Store.State.AdventurePlayers[earned.Id].CombatResources!.Gas==gas,"36 lifecycle no offline impacts or refund "+action);BusinessStore.Validate(f.Host.Store.State);
                    }
                }
                finally{await c.DisposeAsync();}
            }
            if(coldPath is not null)
            {
                await using var cold=new TrainingHostFixture(root,maps,coldPath,initialClockTicks:ticks+TimeSpan.FromSeconds(10).Ticks);await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
                var view=await Combat(c);Check(view.PendingCastId==""&&view.Gas==gas&&view.RabbitTargets.Single(x=>x.EntityId==earned.Rabbit).Hp==50,"cold accepted36 no offline root");BusinessStore.Validate(cold.Host.Store.State);
            }
        }
        scenarios.Add("pending36 genuine leave/replacement/socket reconnect/cold accepted snapshot cancel without offline impact or resource refund");
    }
}
