using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task LifecycleBranches(EarnedCheckpoint earned)
    {
        foreach(string kind in new[]{"leave","replace","disconnect","cold"})
        {
            string save=Path.Combine(temporary,"lifecycle-"+kind);CopySave(earned.Save,save);
            string? cold=null;int gas=0;ActiveSkillCastRequest accepted=null!;long ticks=0;long exp=0;
            await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks))
            {
                await f.Host.StartAsync();var c=await f.Login(earned.Auth);
                try
                {
                    await TrainingHostFixture.Select(c,earned.Id);var before=await Combat(c);exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;
                    accepted=CastIntent(before,earned.RabbitId);gas=before.Gas!.Value-1;
                    var cast=(await c.Call(ActiveSkillOp.Cast,accepted)).Json<ActiveSkillReply>();Check(cast.Accepted&&cast.Saved,"lifecycle genuine accepted cast "+kind);
                    if(kind=="cold") {cold=Path.Combine(temporary,"accepted-cold-image");CopySave(save,cold);ticks=f.Clock.GetTimestamp();}
                    else if(kind=="leave")
                    {
                        Check((await c.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"actual character leave");
                        f.Clock.Advance(TimeSpan.FromSeconds(10));await TrainingHostFixture.Select(c,earned.Id);
                        await AssertCancelled(c,f,earned,gas,exp,accepted,"leave");
                    }
                    else
                    {
                        if(kind=="disconnect")await c.DisposeAsync();
                        await using var replacement=await f.Login(earned.Auth);await TrainingHostFixture.Select(replacement,earned.Id);
                        f.Clock.Advance(TimeSpan.FromSeconds(10));await AssertCancelled(replacement,f,earned,gas,exp,accepted,kind);
                        if(kind=="replace")await Reject(f,c,ActiveSkillOp.Cast,accepted with{RequestId=Guid.NewGuid().ToString("N")},"character_required","active_owner_required");
                    }
                }
                finally {await c.DisposeAsync();}
            }
            if(cold is not null)
            {
                await using var f=new TrainingHostFixture(root,maps,cold,initialClockTicks:ticks+TimeSpan.FromSeconds(10).Ticks);
                await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
                await AssertCancelled(c,f,earned,gas,exp,accepted,"cold accepted-image reopen");
            }
        }
        // Lower HP here is earned by an actual prior basic hit. A lethal root
        // must cancel the child; no synthetic external death is necessary.
        string deathSave=Path.Combine(temporary,"root-terminal-before-child");CopySave(earned.Save,deathSave);
        await using(var f=new TrainingHostFixture(root,maps,deathSave,initialClockTicks:earned.Ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
            await Basic(f,c,earned.RabbitId);var before=await Combat(c);long exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;
            var cast=(await c.Call(ActiveSkillOp.Cast,CastIntent(before,earned.RabbitId))).Json<ActiveSkillReply>();Check(cast.Accepted&&cast.Saved,"root against genuinely basic-wounded HP40");
            f.Clock.Advance(TimeSpan.FromMilliseconds(400));var dead=await Until(c,s=>s.PendingCastId=="","lethal root cancels child");
            var stored=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.Casts.Single(x=>x.CastId==cast.State!.PendingCastId);
            Check(dead.RabbitTargets.Single(t=>t.EntityId==earned.RabbitId).Hp==0&&stored.Events.Single(e=>e.Kind=="Damage").Damage==40&&stored.Slots.Single(x=>x.Slot==3).Status=="cancelled","root death beforechild uses capped40 and cancels slot3");
            int events=stored.Events.Count;f.Clock.Advance(TimeSpan.FromSeconds(10));await Task.Delay(150);await Combat(c);
            Check(f.Host.Store.State.AdventurePlayers[earned.Id].Experience==exp+2&&stored.Events.Count==events&&stored.Events.Count(e=>e.Kind=="Death")==1,"no delayed child/no second EXP after target death");
            BusinessStore.Validate(f.Host.Store.State);
        }
        scenarios.Add("real leave, socket reconnect, authenticated owner replacement, accepted-image cold reopen; no offline impacts and single gas debit; genuine root lethal before child");
    }
    private async Task AssertCancelled(TrainingHostWire c,TrainingHostFixture f,EarnedCheckpoint earned,int gas,long exp,ActiveSkillCastRequest accepted,string label)
    {
        var view=await Until(c,s=>s.PendingCastId=="","cancel "+label);
        var stored=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.Casts.Single(x=>x.Intent.CastSequence==accepted.CastSequence);
        Check(view.Gas==gas&&view.RabbitTargets.Single(t=>t.EntityId==earned.RabbitId).Hp==50&&f.Host.Store.State.AdventurePlayers[earned.Id].Experience==exp,"cancel retains debit and no offline HP/EXP "+label);
        Check(stored.Events.Count(e=>e.Kind=="Interrupted")==1&&stored.Events.Count(e=>e.Kind=="Completed")==1&&stored.Events.All(e=>e.Kind is not("Damage" or "Death"))&&stored.Slots.All(s=>s.Status=="cancelled"),"single durable cancellation terminal "+label);
        string state=f.StateJson();var replay=(await c.Call(ActiveSkillOp.Cast,accepted)).Json<ActiveSkillReply>();
        Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==state,"durable accepted replay cannot resurrect cancelled cast "+label);
        var fresh=CastIntent(await Combat(c),earned.RabbitId);
        await Reject(f,c,ActiveSkillOp.Cast,fresh with {MovementSession=accepted.MovementSession,PositionRevision=accepted.PositionRevision},"ordinary_combat_cast_movement_fence_stale");
        BusinessStore.Validate(f.Host.Store.State);
    }

    private async Task SaveFaultBranches(EarnedCheckpoint rootReady,EarnedCheckpoint childReady)
    {
        await BeforeReplace(rootReady,false);await BeforeReplace(childReady,true);
        await AfterReplace(rootReady,false);await AfterReplace(childReady,true);
        await PendingImpactRevoked(rootReady);
    }
    private async Task<(ActiveSkillReply Cast,ActiveSkillState Before)> BeginBranch(TrainingHostFixture f,TrainingHostWire c,EarnedCheckpoint earned,bool child)
    {
        await TrainingHostFixture.Select(c,earned.Id);var before=await Combat(c);
        var cast=(await c.Call(ActiveSkillOp.Cast,CastIntent(before,earned.RabbitId))).Json<ActiveSkillReply>();
        Check(cast.Accepted&&cast.Saved,"fault branch genuine accepted root");
        if(child) {f.Clock.Advance(TimeSpan.FromMilliseconds(400));await Until(c,s=>s.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==1,"fault branch committed root49");}
        return(cast,before);
    }
    private async Task WaitHeld(TrainingHostFixture f,TrainingHostWire c,bool post)
    {
        for(int n=0;n<240;n++) {await Combat(c);if(post?f.Host.ActiveSkills!.WholeProposalFaulted:f.Host.ActiveSkills!.RetainedWholeProposal is not null)return;await Task.Delay(25);}
        throw new TimeoutException("live_rabbit_fault_seam_not_reached");
    }
    private async Task BeforeReplace(EarnedCheckpoint earned,bool child)
    {
        string name=child?"child":"root",save=Path.Combine(temporary,"before-replace-"+name);CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);
        await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);var started=await BeginBranch(f,c,earned,child);
        await f.Fault(c,true);string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);int received=c.Observed.Count;
        f.Clock.Advance(TimeSpan.FromMilliseconds(child?500:400));await WaitHeld(f,c,false);
        var held=f.Host.ActiveSkills!.RetainedWholeProposal!;string sealedHash=held.AfterSha256;var proposed=held.CopySnapshot();
        Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"pre-replace failure exposes no speculative HP/EXP/loot/RNG "+name);
        Check(!(await Combat(c)).Saved&&!held.Applied,"pre-replace failure marks pending save only "+name);
        await MutateNegative(f,c,()=>Check(!held.RabbitBasic&&!f.Host.ActiveSkills!.DiscardRejectedRabbitBasic(f.Host.Store,held)&&ReferenceEquals(f.Host.ActiveSkills!.RetainedWholeProposal,held),"basic-only discard cannot release retained source impact "+name));
        Check(c.Observed.Skip(received).Where(x=>x.Opcode==ActiveSkillOp.Changed).All(x=>!x.Json<ActiveSkillState>().Events.Any(e=>e.CastId==started.Cast.State!.PendingCastId&&e.StageSlot==(child?3:1)&&e.Kind is "Damage" or "Death")),"failed stage publishes no speculative combat event "+name);
        for(int n=0;n<3;n++) {await c.Call(Op.Ping,new EmptyRequest());await Task.Delay(110);}
        Check(ReferenceEquals(f.Host.ActiveSkills!.RetainedWholeProposal,held)&&held.AfterSha256==sealedHash&&f.StateJson()==before,"retained exact sealed proposal retries without reroll "+name);
        await f.Fault(c,false);await Until(c,s=>s.Saved&&s.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==(child?0:1),"retained stage recovery");
        Check(held.Applied&&f.Host.ActiveSkills!.RetainedWholeProposal is null&&f.StateJson()==JsonSerializer.Serialize(proposed,BusinessStore.Json),"recovery applies original retained proposal byte-equivalent once "+name);
        Check(File.ReadAllBytes(f.StoreFile).SequenceEqual(PreparedWholeTransition.Serialize(f.Host.Store.State)),"recovered state matches actual durable file "+name);
        var receipt=f.Host.Store.State.AdventurePlayers[earned.Id].NoviceHunting!.Combat!.Receipts.Last();
        Check(receipt.Source!.Slot==(child?3:1)&&receipt.Damage==(child?1:49)&&receipt.ExperienceAfter-receipt.ExperienceBefore==(child?2:0),"recovered source stage correct canonical damage/reward "+name);
        if(!child)await CancelByMovement(f,c,earned.RabbitId);
        BusinessStore.Validate(f.Host.Store.State);scenarios.Add("actual filesystem BeforeReplace "+name+" failure, zero speculative publication, retained immutable proposal recovery");
    }
    private async Task AfterReplace(EarnedCheckpoint earned,bool child)
    {
        string name=child?"child":"root",save=Path.Combine(temporary,"after-replace-"+name);CopySave(earned.Save,save);
        string reopen=Path.Combine(temporary,"after-replace-cold-"+name);long ticks=0;int gas=0;long exp=0;int hp=child?0:1;
        var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);bool shutdownRejected=false;
        try
        {
            await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);var started=await BeginBranch(f,c,earned,child);
            gas=started.Before.Gas!.Value-1;exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;
            await MutateNegative(f,c,()=>f.Host.Store.AfterWholeTransitionReplace=()=>throw new IOException("test_after_actual_atomic_replace_before_live_publish"));
            string before=f.StateJson();byte[] oldDisk=File.ReadAllBytes(f.StoreFile);
            f.Clock.Advance(TimeSpan.FromMilliseconds(child?500:400));await WaitHeld(f,c,true);
            Check(f.StateJson()==before&&!oldDisk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"post-replace fault has new disk and unchanged canonical live state "+name);
            var onDisk=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(f.StoreFile),BusinessStore.Json)!;BusinessStore.Validate(onDisk);
            Check(onDisk.AdventurePlayers[earned.Id].NoviceHunting!.Rabbits.Single(x=>x.Id==earned.RabbitId).Hp==hp&&onDisk.AdventurePlayers[earned.Id].Experience==exp+(child?2:0),"actual atomic replacement owns intended stage before publication "+name);
            var live=await Combat(c);Check(!live.Saved&&live.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==(child?1:50),"postreplace never claims speculative live HP "+name);
            CopySave(save,reopen);ticks=f.Clock.GetTimestamp();
        }
        finally
        {
            try {await f.DisposeAsync();}
            catch(Exception e) when(e is InvalidOperationException or AggregateException)
            {shutdownRejected=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);if(!shutdownRejected)throw;}
        }
        Check(shutdownRejected,"postreplace publication fault refuses stale shutdown checkpoint "+name);
        await using(var cold=new TrainingHostFixture(root,maps,reopen,initialClockTicks:ticks+TimeSpan.FromSeconds(10).Ticks))
        {
            await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);var state=await Combat(c);
            var p=cold.Host.Store.State.AdventurePlayers[earned.Id];
            Check(state.Saved&&state.Gas==gas&&state.PendingCastId==""&&state.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==hp&&p.Experience==exp+(child?2:0),"cold postreplace keeps durable stage once; no offline child/debit "+name);
            Check(p.NoviceHunting!.Rabbits.Single(x=>x.Id==earned.RabbitId).PickupRevision==0,"cold death does not invent tail pickup "+name);BusinessStore.Validate(cold.Host.Store.State);
        }
        scenarios.Add("actual filesystem AfterWholeTransitionReplace "+name+" failure, fail-closed live publication, cold durable-stage recovery; no process kill simulated");
    }
    private async Task PendingImpactRevoked(EarnedCheckpoint earned)
    {
        string save=Path.Combine(temporary,"retained-impact-logout");CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);
        var started=await BeginBranch(f,c,earned,false);await f.Fault(c,true);f.Clock.Advance(TimeSpan.FromMilliseconds(400));await WaitHeld(f,c,false);
        var impact=f.Host.ActiveSkills!.RetainedWholeProposal!;
        Check((await c.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"logout revokes session while exact impact remains unsaved");
        await f.Fault(c,false);f.Clock.Advance(TimeSpan.FromSeconds(10));
        for(int n=0;n<160&&f.Host.ActiveSkills!.RetainedWholeProposal is not null;n++) {await c.Call(Op.Ping,new EmptyRequest());await Task.Delay(25);}
        await TrainingHostFixture.Select(c,earned.Id);var state=await Combat(c);
        Check(!impact.Applied&&state.PendingCastId==""&&state.Gas==started.Before.Gas-1&&state.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50,"revoked owner supersedes retained impact with cancellation, no offline hit or refund");
        BusinessStore.Validate(f.Host.Store.State);scenarios.Add("logout after actual retained failed impact supersedes old-session proposal and forbids offline damage");
    }
}
