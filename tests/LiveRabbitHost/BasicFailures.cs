using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task PrepareBasicTerminal(TrainingHostFixture f,TrainingHostWire c,EarnedCheckpoint earned)
    {
        await BeginBranch(f,c,earned,false);f.Clock.Advance(TimeSpan.FromMilliseconds(400));
        await Until(c,s=>s.RabbitTargets.Single(t=>t.EntityId==earned.RabbitId).Hp==1,"basic fault source49 prefix");
        await CancelByMovement(f,c,earned.RabbitId);
        f.Clock.Advance(TimeSpan.FromMilliseconds(3100));await Task.Delay(150);await Combat(c);
        Check((await Hunting(c)).Targets.Single(t=>t.TargetId==earned.RabbitId).Hp==1,"basic failure branch starts with genuinely earned canonical HP1");
    }
    private async Task BasicFailureContract(EarnedCheckpoint earned)
    {
        await BasicDefinitelyRejected(earned);await BasicRecoveryRequired(earned);
    }
    private async Task BasicDefinitelyRejected(EarnedCheckpoint earned)
    {
        string save=Path.Combine(temporary,"basic-definite-pre-replace-reject");CopySave(earned.Save,save);
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);
        await PrepareBasicTerminal(f,c,earned);var hunt=await Hunting(c);var intent=BasicIntent(hunt,earned.RabbitId);
        string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);long exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;
        await f.Fault(c,true);
        var rejected=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
        Check(!rejected.Accepted&&!rejected.Saved&&!rejected.WasReplay&&rejected.Code=="rabbit_save_failed"&&rejected.Recovery is null,"definite basic pre-replace failure is rejected, not an accepted future hit");
        Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"rejected basic leaves HP/EXP/death/loot/RNG/revisions/cooldown exactly unchanged");
        Check(f.Host.ActiveSkills!.RetainedWholeProposal is null&&f.Host.ActiveSkills!.HeldWholeOwner is null&&!f.Host.Store.WholeTransitionReplacementAttempted&&!f.Host.Store.WholeTransitionUnpublished,"definitely rejected basic discards hold before any replacement attempt");
        await f.Fault(c,false);f.Clock.Advance(TimeSpan.FromSeconds(10));await Task.Delay(225);
        await Combat(c);Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"rejected basic never retries as a background hit after writer recovery/time passage");
        var retry=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
        Check(!retry.Accepted&&retry.WasReplay&&retry.Code=="rabbit_save_failed"&&retry.Recovery is null&&f.StateJson()==before,"same transport request remains rejected after recovery");
        // Explicit engine-capability negative probe, not a synthetic TCP reply:
        // obtain a real sealed basic proposal, fail its real store write, discard
        // it, then prove the original issued capability cannot apply afterward.
        await MutateNegative(f,c,()=>
        {
            var service=f.Host.ActiveSkills!;var cap=service.PrepareRabbitBasic(service.CurrentWholeProposalContext(earned.Id),earned.RabbitId,f.Clock.GetUtcNow().ToUnixTimeMilliseconds());
            Check(cap.RabbitBasic&&!cap.Lifecycle&&!cap.Discarded,"issued capability marks basic-only transition kind");
            var competing=service.PrepareRabbitBasic(service.CurrentWholeProposalContext(earned.Id),earned.RabbitId,f.Clock.GetUtcNow().ToUnixTimeMilliseconds());
            f.Host.Store.BeforeReplace=()=>throw new IOException("basic_capability_before_replace");
            try
            {
                var failed=service.ApplyWholeTransition(f.Host.Store,cap);Check(!failed.Applied&&!cap.Applied,"issued basic capability genuinely fails before replace");
                Check(!service.DiscardRejectedRabbitBasic(f.Host.Store,competing)&&!competing.Discarded&&ReferenceEquals(service.RetainedWholeProposal,cap),"different issued basic cannot discard another held capability");
                Check(service.DiscardRejectedRabbitBasic(f.Host.Store,cap)&&cap.Discarded,"narrow capability discard succeeds for definite pre-replace failure");
            }
            finally {f.Host.Store.BeforeReplace=null;}
            var replay=service.ApplyWholeTransition(f.Host.Store,cap);
            Check(!replay.Applied&&replay.Code=="whole_proposal_discarded"&&!cap.Applied,"discarded issued basic capability can never be applied later");
            Check(!service.DiscardRejectedRabbitBasic(f.Host.Store,cap),"discarded capability cannot be discarded twice");
            Check(service.DiscardRejectedRabbitBasic(f.Host.Store,competing)&&competing.Discarded,"unused competing basic can be discarded once no other hold remains");
        });
        Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"discard-capability probe has no canonical/durable effects");
        await MutateNegative(f,c,()=>
        {
            var service=f.Host.ActiveSkills!;var cap=service.PrepareRabbitBasic(service.CurrentWholeProposalContext(earned.Id),earned.RabbitId,f.Clock.GetUtcNow().ToUnixTimeMilliseconds());
            f.Clock.Advance(TimeSpan.FromHours(2)+TimeSpan.FromSeconds(1));
            var refused=service.ApplyWholeTransition(f.Host.Store,cap);
            Check(!refused.Applied&&refused.Code=="whole_proposal_session_stale"&&service.IsSaved&&service.RetainedWholeProposal is null&&!f.Host.Store.HasPreparedWholeHold&&!f.Host.Store.WholeTransitionReplacementAttempted,"session expiry rejects an unattempted capability before store hold or replacement");
            Check(service.DiscardRejectedRabbitBasic(f.Host.Store,cap)&&cap.Discarded,"unattempted session-refused basic safely discards without pending proposal");
            Check(service.ApplyWholeTransition(f.Host.Store,cap).Code=="whole_proposal_discarded","session-refused discarded capability never regains authority");
        });
        Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"early session refusal and discard preserve exact canonical/durable state");
        Check((await c.Call(Op.AuthLogin,earned.Auth)).Json<AuthResult>().Success,"real reauthentication after intentionally expired test session");
        await TrainingHostFixture.Select(c,earned.Id);
        await Basic(f,c,earned.RabbitId);
        Check(f.Host.Store.State.AdventurePlayers[earned.Id].Experience==exp+2&&(await Hunting(c)).Targets.Single(t=>t.TargetId==earned.RabbitId).Hp==0,"only new explicit basic request commits capped1 and +2EXP exactly once");
        BusinessStore.Validate(f.Host.Store.State);scenarios.Add("basic real pre-replace failure is definitive rejection: no automatic hit, old request stays rejected, discarded issued capability cannot apply, new request commits once");
    }
    private async Task BasicRecoveryRequired(EarnedCheckpoint earned)
    {
        string save=Path.Combine(temporary,"basic-post-replace-recovery");CopySave(earned.Save,save);
        string coldSave=Path.Combine(temporary,"basic-post-replace-cold");long ticks=0,exp=0;int gas=0;long receiptCount=0;
        var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);bool shutdownRejected=false;NoviceHuntingAttackRequest intent=null!;
        try
        {
            await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await PrepareBasicTerminal(f,c,earned);
            var hunt=await Hunting(c);intent=BasicIntent(hunt,earned.RabbitId);var active=await Combat(c);
            string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;gas=active.Gas!.Value;
            receiptCount=f.Host.Store.State.AdventurePlayers[earned.Id].NoviceHunting!.Combat!.Receipts.Count;
            await MutateNegative(f,c,()=>f.Host.Store.AfterWholeTransitionReplace=()=>throw new IOException("basic_after_actual_replace_before_publication"));
            var reply=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
            Check(reply.Accepted&&!reply.Saved&&!reply.WasReplay&&reply.State is null&&reply.Code=="rabbit_commit_recovery_required"&&
                reply.Recovery is {Version:2,PolicyId:NoviceHuntingRecovery.ContractPolicy} recovery&&recovery.Target==active.RabbitTargets.Single(t=>t.EntityId==earned.RabbitId).RabbitTarget&&recovery.ExpectedPlayerRevision==hunt.Revision,
                "postreplace basic exposes explicit typed recovery DTO, not rejection or speculative HP snapshot");
            var held=f.Host.ActiveSkills!.RetainedWholeProposal!;
            Check(held.RabbitBasic&&!held.Discarded&&!held.Applied&&f.Host.ActiveSkills!.WholeProposalFaulted&&f.Host.Store.WholeTransitionReplacementAttempted&&f.Host.Store.WholeTransitionUnpublished,"postreplace uncertainty retains basic capability and publication fault, cannot discard");
            Check(!f.Host.ActiveSkills!.DiscardRejectedRabbitBasic(f.Host.Store,held),"narrow discard refuses possibly committed basic");
            Check(f.StateJson()==before&&!disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"basic postreplace has new durable bytes with unchanged live HP/EXP/cooldown/RNG");
            var saved=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(f.StoreFile),BusinessStore.Json)!;BusinessStore.Validate(saved);
            Check(saved.AdventurePlayers[earned.Id].NoviceHunting!.Rabbits.Single(t=>t.Id==earned.RabbitId).Hp==0&&saved.AdventurePlayers[earned.Id].Experience==exp+2,
                "actual postreplace file owns basic capped1/death/EXP transition exactly once");
            var repeat=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
            Check(repeat.Accepted&&!repeat.Saved&&repeat.WasReplay&&repeat.State is null&&repeat.Code=="rabbit_commit_recovery_required"&&repeat.Recovery==reply.Recovery&&f.StateJson()==before,"same-ID recovery replay keeps typed identity and never claims uncommitted canonical HP");
            f.Clock.Advance(TimeSpan.FromSeconds(10));await Task.Delay(150);
            Check(f.StateJson()==before,"faulted basic cannot auto-publish later speculative live damage");
            CopySave(save,coldSave);ticks=f.Clock.GetTimestamp();
        }
        finally
        {
            try {await f.DisposeAsync();}
            catch(Exception error)when(error is InvalidOperationException or AggregateException)
            {shutdownRejected=error.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);if(!shutdownRejected)throw;}
        }
        Check(shutdownRejected,"basic uncertain commit prevents stale live checkpoint on shutdown");
        await using(var cold=new TrainingHostFixture(root,maps,coldSave,initialClockTicks:ticks))
        {
            await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
            var p=cold.Host.Store.State.AdventurePlayers[earned.Id];var hunt=await Hunting(c);var active=await Combat(c);
            Check(hunt.Targets.Single(t=>t.TargetId==earned.RabbitId).Hp==0&&p.Experience==exp+2&&active.Gas==gas&&
                p.NoviceHunting!.Combat!.Receipts.Count==receiptCount+1&&p.NoviceHunting.Rabbits.Single(t=>t.Id==earned.RabbitId).PickupRevision==0,"cold actual file reconciles basic death/EXP once with no gas debit or invented pickup");
            string before=cold.StateJson();var old=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
            Check(!old.Accepted&&old.Recovery is null&&cold.StateJson()==before,"old session request after cold reopen cannot replay basic damage");
            await Reject(cold,c,NoviceHuntingOp.Attack,BasicIntent(await Hunting(c),earned.RabbitId),"rabbit_dead");BusinessStore.Validate(cold.Host.Store.State);
        }
        scenarios.Add("basic actual postreplace publication failure returns explicit version2 recovery token; same-ID uncertainty persists; cold file reconciles single death/+2EXP without loot duplication");
    }
}
