using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class StarterTownSuite
{
    private async Task CanonicalIdentityFailures(EarnedCheckpoint earned)
    {
        foreach(var scenario in new[]{(Actor:false,After:false),(Actor:false,After:true),(Actor:true,After:false)})
        {
            string label=(scenario.Actor?"actor":"player")+(scenario.After?"-postreplace":"-prereplace");
            string save=Path.Combine(temporary,"identity-"+label);CopySave(earned.Save,save);
            string coldSave=Path.Combine(temporary,"identity-cold-"+label);long ticks=0,exp=0;int gas=0;bool shutdownRejected=false;
            var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks);
            try
            {
                await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);var started=await BeginBranch(f,c,earned,false);
                string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);gas=started.Before.Gas!.Value-1;exp=f.Host.Store.State.AdventurePlayers[earned.Id].Experience;
                var detached=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;bool swapped=false;
                var oldPlayer=f.Host.Store.State.AdventurePlayers[earned.Id];var oldActor=f.Host.Store.State.Gameplay.Actors[earned.Id];
                void SwapEqualObject()
                {
                    // Negative identity-only injection: exact values from the
                    // genuinely earned accepted-prefix snapshot, no changed
                    // HP/EXP/skill/quest/gas/position/receipt or fabricated grant.
                    if(scenario.Actor)f.Host.Store.State.Gameplay.Actors[earned.Id]=detached.Gameplay.Actors[earned.Id];
                    else f.Host.Store.State.AdventurePlayers[earned.Id]=detached.AdventurePlayers[earned.Id];
                    swapped=true;
                }
                await MutateNegative(f,c,()=> {if(scenario.After)f.Host.Store.AfterWholeTransitionReplace=SwapEqualObject;else f.Host.Store.BeforeReplace=SwapEqualObject;});
                f.Clock.Advance(TimeSpan.FromMilliseconds(400));await WaitHeld(f,c,true);
                var current=f.Host.Store.State;var held=f.Host.ActiveSkills!.RetainedWholeProposal!;
                Check(swapped&&(scenario.Actor?!ReferenceEquals(oldActor,current.Gameplay.Actors[earned.Id]):!ReferenceEquals(oldPlayer,current.AdventurePlayers[earned.Id])),"injected byte-equal canonical object identity swap actually occurred "+label);
                Check(f.StateJson()==before,"identity failure publishes no partial HP/EXP/slot/RNG/revisions into stale or current graph "+label);
                Check(scenario.After?!disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)):disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"identity failure preserves correct actual durable side of replacement "+label);
                Check(f.Host.ActiveSkills!.WholeProposalFaulted&&f.Host.Store.WholeTransitionUnpublished&&!held.Applied&&!held.Discarded,"identity mismatch latches global recovery and never publishes proposal "+label);
                Check(!f.Host.ActiveSkills!.DiscardRejectedRabbitBasic(f.Host.Store,held),"identity-unsafe proposal cannot use basic discard "+label);
                var view=await Combat(c);Check(!view.Saved&&view.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==50,"wire never advertises speculative identity-swapped HP "+label);
                var actual=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(f.StoreFile),BusinessStore.Json)!;BusinessStore.Validate(actual);
                Check(actual.AdventurePlayers[earned.Id].NoviceHunting!.Rabbits.Single(x=>x.Id==earned.RabbitId).Hp==(scenario.After?1:50),"actual file contains only old prefix or committed root49 "+label);
                CopySave(save,coldSave);ticks=f.Clock.GetTimestamp();
            }
            finally
            {
                try {await f.DisposeAsync();}
                catch(Exception error)when(error is InvalidOperationException or AggregateException)
                {shutdownRejected=error.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);if(!shutdownRejected)throw;}
            }
            Check(shutdownRejected,"identity fault refuses stale checkpoint shutdown "+label);
            await using(var cold=new TrainingHostFixture(root,maps,coldSave,initialClockTicks:ticks+TimeSpan.FromSeconds(10).Ticks))
            {
                await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);var view=await Combat(c);
                Check(view.Saved&&view.PendingCastId==""&&view.Gas==gas&&view.RabbitTargets.Single(x=>x.EntityId==earned.RabbitId).Hp==(scenario.After?1:50)&&cold.Host.Store.State.AdventurePlayers[earned.Id].Experience==exp,
                    "cold recovery follows exact disk side and cancels remaining cast without offline damage "+label);
                BusinessStore.Validate(cold.Host.Store.State);
            }
            scenarios.Add("explicit byte-equal "+label+" identity injection at actual write seam: no partial live publication, fail-closed checkpoint, exact-file cold recovery");
        }
    }
}
