using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task CrossOwner(EarnedCheckpoint earned)
    {
        string save=Path.Combine(temporary,"genuine-two-owner");CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();
        await using var b=await f.Login(earned.Auth);await TrainingHostFixture.Select(b,earned.Id);
        var freshAuth=TrainingHostFixture.Credentials();var a=await f.Register(freshAuth);uint second;
        try
        {
            var created=await TrainingHostFixture.Create(a,TrainingHostFixture.Intent("旁观新客"));Check(created.Accepted,"second owner genuinely registered/created, no copied or remapped identity");
            second=created.CharacterId;await TrainingHostFixture.Select(a,second);
            Check(second!=earned.Id&&!f.Host.ActiveSkills!.HasWholeProposalContext(second)&&!f.Host.Store.State.ActiveSkills.ContainsKey(second),"fresh second ordinary owner has no active context or manufactured lesson");
            var started=await BeginBranch(f,b,earned,false);await f.Fault(b,true);f.Clock.Advance(TimeSpan.FromMilliseconds(400));await WaitHeld(f,b,false);
            var held=f.Host.ActiveSkills!.RetainedWholeProposal!;string canonical=f.StateJson();
            Check((await a.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"unaffected no-context owner leaves while B impact held");
            await a.DisposeAsync();await f.Fault(b,false);
            var recovered=await Until(b,s=>s.Saved&&s.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==1,"B is not starved by A departure");
            Check(held.Applied&&f.Host.ActiveSkills!.HeldWholeOwner is null&&recovered.Gas==started.Before.Gas-1,"B retained exact proposal applies once despite A logout");
            Check(f.Host.Store.State.AdventurePlayers[second].Hp==100&&f.Host.Store.State.AdventurePlayers[second].NoviceHunting is null&&f.Host.Store.State.AdventurePlayers[second].CombatResources is null,"A remains genuine untouched fresh owner");
            Check(f.StateJson()!=canonical,"only actual B committed stage progresses");
            await using var reconnect=await f.Login(freshAuth);await TrainingHostFixture.Select(reconnect,second);
            Check((await TrainingHostFixture.World(reconnect)).CharacterId==second,"A reselects cleanly after B recovery without residual context deadlock");
            await Reject(f,reconnect,Op.CharacterSelect,new CharacterSelectRequest {CharacterId=earned.Id},"character_not_owned");
            await CancelByMovement(f,b,earned.RabbitId);BusinessStore.Validate(f.Host.Store.State);
        }
        finally {await a.DisposeAsync();}
        scenarios.Add("genuine second account/character no-context departure cannot starve another owner's retained actual root impact; clean reconnect and foreign-owner selection denial");
    }

    private async Task LifecyclePreseal(EarnedCheckpoint earned)
    {
        string save=Path.Combine(temporary,"injected-lifecycle-preseal");CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);
        var started=await BeginBranch(f,c,earned,false);var move=await TrainingHostFixture.State(c);
        string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);bool sawHeldUnsealed=false,sawUnchangedBeforeRetry=false;
        var request=TrainingHostFixture.Move(move,move.Position) with {RequestId=Guid.NewGuid().ToString("N")};
        // Dedicated one-shot engine seam: failure after retiring context and
        // holding lifecycle intent but before cloning/sealing an after-image.
        // It does not change any player/receipt or invoke a filesystem failure.
        f.Host.BeforeHandle=packet=>
        {
            if(packet.Opcode!=AdventureMovementOp.Move||packet.Json<AdventureMoveRequest>().RequestId!=request.RequestId)return;
            f.Host.ActiveSkills!.InjectNextLifecyclePreparationFailure=true;
            f.Host.BeforeHandle=null;
            f.Host.BeforeLifecycleTick=()=>
            {
                sawHeldUnsealed=f.Host.ActiveSkills!.HeldWholeOwner==earned.Id&&f.Host.ActiveSkills!.RetainedWholeProposal is null&&f.Host.ActiveSkills!.WholeProposalHasLifecycle;
                sawUnchangedBeforeRetry=f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk);
                f.Host.BeforeLifecycleTick=null;
            };
        };
        var result=(await c.Call(AdventureMovementOp.Move,request)).Json<AdventureMovementReply>();
        Check(!result.Accepted&&result.Code=="whole_proposal_save_pending","valid move reports injected preseal failure without routing");
        // Read directly before the next tick when available; the callback above
        // also captures the same pre-retry state under the production host gate.
        sawHeldUnsealed|=f.Host.ActiveSkills!.HeldWholeOwner==earned.Id&&f.Host.ActiveSkills!.RetainedWholeProposal is null&&f.Host.ActiveSkills!.WholeProposalHasLifecycle;
        if(!sawHeldUnsealed) {await Task.Delay(125);await Combat(c);}
        Check(sawHeldUnsealed,"held lifecycle owner exists while retained sealed proposal is null");
        var done=await Until(c,s=>s.Saved&&s.PendingCastId=="","retry unsealed lifecycle");
        Check(sawUnchangedBeforeRetry,"injected preseal failure leaves live and durable canonical state untouched before retry");
        Check(done.Gas==started.Before.Gas-1&&done.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50,"unsealed lifecycle retry cancels without refund or impact");
        Check(f.Host.ActiveSkills!.HeldWholeOwner is null&&!f.Host.ActiveSkills!.WholeProposalHasLifecycle,"unsealed lifecycle retry releases global hold");
        var cast=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.Casts.Single(x=>x.CastId==started.Cast.State!.PendingCastId);
        Check(cast.Events.Count(x=>x.Kind=="Interrupted")==1&&cast.Events.Last().TerminalReason=="movement"&&cast.Slots.All(x=>x.Status=="cancelled"),"one durable movement cancellation after injected preparation failure");
        Check(before!=f.StateJson()&&!disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"only successful cancellation later reaches durable file");
        f.Clock.Advance(TimeSpan.FromSeconds(10));await Task.Delay(150);Check((await Combat(c)).RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50,"no overdue root/child after preseal recovery");
        BusinessStore.Validate(f.Host.Store.State);scenarios.Add("injected one-shot engine lifecycle preparation failure before sealing: HeldWholeOwner/nonexistent retained proposal retries to durable cancellation; not a filesystem crash test");
    }
}
