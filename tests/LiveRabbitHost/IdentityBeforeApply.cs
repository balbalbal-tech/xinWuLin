using System.Text.Json;
using Jianxia2.BusinessHost;

internal sealed partial class StarterTownSuite
{
    private async Task IdentityBeforeApply(EarnedCheckpoint earned)
    {
        foreach(bool retry in new[]{false,true})
        {
            string label=retry?"between-retries":"between-issue-and-first-apply",save=Path.Combine(temporary,"identity-"+label);CopySave(earned.Save,save);
            string coldSave=Path.Combine(temporary,"identity-cold-"+label);long ticks=0,exp=0;int gas=0;bool shutdownRejected=false;
            var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);
            try
            {
                await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await PrepareBasicTerminal(f,c,earned);
                string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);var copy=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;
                exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;gas=(await Combat(c)).Gas!.Value;
                await MutateNegative(f,c,()=>
                {
                    var service=f.Host.ActiveSkills!;var proposal=service.PrepareRabbitBasic(service.CurrentWholeProposalContext(earned.Id),earned.RabbitId,f.Clock.GetUtcNow().ToUnixTimeMilliseconds());
                    if(retry)
                    {
                        f.Host.Store.BeforeReplace=()=>throw new IOException("identity_probe_initial_definite_write_failure");
                        try {Check(!service.ApplyWholeTransition(f.Host.Store,proposal).Applied&&ReferenceEquals(service.RetainedWholeProposal,proposal),"genuine first write failure retains original issued identity anchors");}
                        finally {f.Host.Store.BeforeReplace=null;}
                    }
                    var original=f.Host.Store.State.AdventurePlayers[earned.Id];f.Host.Store.State.AdventurePlayers[earned.Id]=copy.AdventurePlayers[earned.Id];
                    Check(!ReferenceEquals(original,f.Host.Store.State.AdventurePlayers[earned.Id])&&f.StateJson()==before,"negative byte-equal identity swap occurs outside store callback "+label);
                    var result=service.ApplyWholeTransition(f.Host.Store,proposal);
                    Check(!result.Applied&&!result.Saved&&result.Code=="whole_proposal_commit_faulted"&&service.WholeProposalFaulted&&f.Host.Store.WholeTransitionUnpublished,"issuance identity anchors reject byte-equal drift "+label);
                    Check(!proposal.Applied&&!proposal.Discarded&&!service.DiscardRejectedRabbitBasic(f.Host.Store,proposal),"identity-unsafe basic cannot publish or be declared definitely discarded "+label);
                });
                Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"identity drift outside write never mutates HP/EXP/RNG/cooldown or durable bytes "+label);
                CopySave(save,coldSave);ticks=f.Clock.GetTimestamp();
            }
            finally
            {
                try {await f.DisposeAsync();}
                catch(Exception error)when(error is InvalidOperationException or AggregateException)
                {shutdownRejected=error.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);if(!shutdownRejected)throw;}
            }
            Check(shutdownRejected,"unsafe issued identity forbids stale checkpoint "+label);
            await using(var cold=new TrainingHostFixture(root,maps,coldSave,initialClockTicks:ticks))
            {
                await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);var view=await Combat(c);
                Check(view.Saved&&view.Gas==gas&&view.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==1&&cold.Host.Store.State.AdventurePlayers[earned.Id].Experience==exp,
                    "cold original prefix survives unsafe unpublished basic without hit/death/EXP "+label);BusinessStore.Validate(cold.Host.Store.State);
            }
            scenarios.Add("explicit byte-equal player identity replacement "+label+": issuance-time weak anchors block first apply/retry before any write, nondiscardable recovery, unchanged-file cold verification");
        }
    }
}
