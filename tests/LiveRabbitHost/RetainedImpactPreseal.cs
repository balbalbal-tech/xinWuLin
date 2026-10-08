using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task RetainedImpactPreseal(EarnedCheckpoint earned)
    {
        foreach(bool logout in new[]{false,true})
        {
            string mode=logout?"logout":"movement",save=Path.Combine(temporary,"retained-impact-preseal-"+mode);CopySave(earned.Save,save);
            await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);
            var started=await BeginBranch(f,c,earned,false);await f.Fault(c,true);f.Clock.Advance(TimeSpan.FromMilliseconds(400));await WaitHeld(f,c,false);
            var oldImpact=f.Host.ActiveSkills!.RetainedWholeProposal!;string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
            uint probability=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ProbabilitySeed,bytes=f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ByteSeed;
            bool sawRetiredContextWithOldImpact=false,sawUnchanged=false;
            ushort opcode=logout?Op.CharacterLeave:AdventureMovementOp.Move;
            Versioned request=logout?new EmptyRequest {RequestId=Guid.NewGuid().ToString("N")}:
                TrainingHostFixture.Move(await TrainingHostFixture.State(c),(await TrainingHostFixture.State(c)).Position) with {RequestId=Guid.NewGuid().ToString("N")};
            f.Host.BeforeHandle=packet=>
            {
                if(packet.Opcode!=opcode)return;
                f.Host.ActiveSkills!.InjectNextLifecyclePreparationFailure=true;f.Host.BeforeHandle=null;
                f.Host.BeforeLifecycleTick=()=>
                {
                    sawRetiredContextWithOldImpact=f.Host.ActiveSkills!.NeedsWholeLifecycleSeal&&f.Host.ActiveSkills!.HeldWholeOwner==earned.Id&&ReferenceEquals(f.Host.ActiveSkills!.RetainedWholeProposal,oldImpact);
                    sawUnchanged=f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk);f.Host.BeforeLifecycleTick=null;
                };
            };
            var result=await c.Call(opcode,request);
            if(logout)Check(result.Json<ActionResult>().Success,"actual logout remains valid despite injected sealing failure over old impact");
            else {var movement=result.Json<AdventureMovementReply>();Check(!movement.Accepted&&movement.Code=="whole_proposal_save_pending","movement waits for injected lifecycle reseal over held impact");}
            sawRetiredContextWithOldImpact|=f.Host.ActiveSkills!.NeedsWholeLifecycleSeal&&ReferenceEquals(f.Host.ActiveSkills!.RetainedWholeProposal,oldImpact);
            await f.Fault(c,false);
            for(int n=0;n<200&&f.Host.ActiveSkills!.HeldWholeOwner is not null;n++) {await c.Call(Op.Ping,new EmptyRequest());await Task.Delay(25);}
            if(logout)await TrainingHostFixture.Select(c,earned.Id);
            var done=await Until(c,s=>s.Saved&&s.PendingCastId=="","reseal replacement lifecycle over old impact");
            Check(sawRetiredContextWithOldImpact&&sawUnchanged,"unsealed newer lifecycle can coexist with old retained impact without canonical change "+mode);
            Check(!oldImpact.Applied&&f.Host.ActiveSkills!.HeldWholeOwner is null&&!f.Host.ActiveSkills!.NeedsWholeLifecycleSeal,"current lifecycle resealed rather than applying stale impact "+mode);
            Check(done.Gas==started.Before.Gas-1&&done.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50&&
                f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ProbabilitySeed==probability&&f.Host.Store.State.ActiveSkills[earned.Id].Whole!.ByteSeed==bytes,"reseal cancellation preserves one gas debit and original canonical HP/RNG "+mode);
            f.Clock.Advance(TimeSpan.FromSeconds(10));await Task.Delay(150);Check((await Combat(c)).RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50,"no offline/overdue impact after reseal "+mode);
            BusinessStore.Validate(f.Host.Store.State);scenarios.Add("actual failed retained root plus injected newer lifecycle preseal failure ("+mode+"): old nonnull proposal cannot bypass new cancellation/context");
        }
    }
}
