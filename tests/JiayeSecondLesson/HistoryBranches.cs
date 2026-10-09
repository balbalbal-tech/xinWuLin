using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private async Task GrowOnce(TrainingHostFixture f,TrainingHostWire c)
    {
        var before=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
        var reply=(await c.Call(OrdinaryGrowthOp.Upgrade,new OrdinaryGrowthRequest{Generation=before.Generation,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision})).Json<OrdinaryGrowthReply>();
        Check(reply.Accepted&&reply.Saved&&reply.State!.Level==before.Level+1,"real growth for retained lesson history:"+reply.Code);
        f.Clock.Advance(TimeSpan.FromMilliseconds(1100));var current=reply.State!;
        for(int n=0;n<160;n++){current=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;if(!current.PendingTimer)break;await Task.Delay(25);}
        Check(!current.PendingTimer,"retained growth source timer completed");
    }
    private async Task<long> CraftOnce(TrainingHostFixture f,TrainingHostWire c)
    {
        var before=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
        var reply=(await c.Call(OrdinaryCraftingOp.Start,new OrdinaryCraftingStartRequest{Generation=before.Generation,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,RecipeId=1})).Json<OrdinaryCraftingReply>();
        Check(reply.Accepted&&reply.Saved,"real craft for retained lesson history:"+reply.Code);
        f.Clock.Advance(TimeSpan.FromMilliseconds(3100));var current=reply.State!;
        for(int n=0;n<160;n++){current=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;if(current.Pending is null)break;await Task.Delay(25);}
        Check(current.Pending is null&&current.LastReceipt is{Status:"completed"},"retained crafting source timer completed");return current.LastReceipt!.ItemInstanceId;
    }
    private async Task TransferOnce(TrainingHostFixture f,TrainingHostWire c,long item,bool deposit)
    {
        await WalkNpc(f,c,"storage");var opened=(await c.Call(OrdinaryStorageOp.Open,new EmptyRequest())).Json<OrdinaryStorageReply>();
        Check(opened.Accepted&&opened.Saved,"real storage contact for retained lesson history:"+opened.Code);var s=opened.State!;
        var reply=(await c.Call(OrdinaryStorageOp.Transfer,new OrdinaryStorageRequest{Session=s.Session,Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,
            ExpectedPlayerRevision=s.PlayerRevision,InstanceId=item,ItemGeneration=1,Quantity=1,Deposit=deposit})).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved,"real storage transfer around second lesson:"+reply.Code);
    }
    private async Task MatureHistoryBranch(Checkpoint earned)
    {
        string save=Path.Combine(temporary,"mature-history");CopySave(earned.Save,save);long ticks;
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:earned.Ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);
            foreach(int id in Enumerable.Range(1,10))
            {
                await Walk(f,c,(await Hunting(c)).Targets.Single(x=>x.TargetId==id).Position,"real retained rabbit death "+id);
                while((await Hunting(c)).Targets.Single(x=>x.TargetId==id).Hp>0)await Basic(f,c,id);
                var hunt=await Hunting(c);
                if(hunt.Targets.Single(x=>x.TargetId==id).LootAvailable)
                {
                    var pickup=(await c.Call(NoviceHuntingOp.Pickup,BasicIntent(hunt,id))).Json<NoviceHuntingReply>();
                    Check(pickup.Accepted&&pickup.Saved,"real retained tail pickup");
                }
            }
            await WalkNpc(f,c,"storage");var story=await Open(c,"storage");story=await Story(c,StarterStoryOp.Finish,Intent(story,279));
            Check(story.Accepted&&story.Saved,"real279 completion before second lesson");
            await GrowOnce(f,c);long loaf=await CraftOnce(f,c);await TransferOnce(f,c,loaf,true);
            await LearnSecond(f,c,earned.Id);
            var owner=f.Host.Store.State.ActiveSkills[earned.Id];string capture=SecondCombatLessonPolicy.Hash(owner.SecondLesson);
            await GrowOnce(f,c);await CraftOnce(f,c);await TransferOnce(f,c,loaf,false);
            Check(SecondCombatLessonPolicy.Hash(owner.SecondLesson)==capture,"later growth craft and storage retain exact full historical capture");
            Check(f.Host.Store.State.AdventurePlayers[earned.Id].Inventory.BagSlots.Contains(loaf),"pre-lesson deposited item withdraws through post-lesson receipt");
            string canonical=f.StateJson();
            foreach(string kind in new[]{"growth","craft","storage"})
            {
                var altered=JsonSerializer.Deserialize<OnlineState>(canonical,BusinessStore.Json)!;var second=altered.ActiveSkills[earned.Id].SecondLesson!;
                string changed=Guid.NewGuid().ToString("N");
                if(kind=="growth")second.PrefixPlayer.OrdinaryGrowth!.Receipts[0].RequestId=changed;
                else if(kind=="craft")second.PrefixPlayer.OrdinaryCrafting!.Receipts[0].RequestId=changed;
                else{var receipts=second.PrefixPlayer.OrdinaryStorage!.Receipts;receipts[0]=receipts[0] with{RequestId=changed};}
                second.PrefixPlayerSha256=SecondCombatLessonPolicy.Hash(second.PrefixPlayer);
                Jianxia2.BusinessHost.ActiveSkills.ActiveSkillService.ValidateSecondLessonLegacy(altered,earned.Id,second.PrefixPlayer,second.PrefixActor,second.PrefixOwner);
                bool denied=false;try{SecondCombatLessonPolicy.Validate(altered,earned.Id,altered.ActiveSkills[earned.Id]);}
                catch(InvalidDataException e){denied=e.Message=="second_lesson_"+kind+"_receipt_prefix";if(!denied)throw;}
                Check(denied,"independently valid rehashed "+kind+" history cannot fork after second lesson");
            }
            BusinessStore.Validate(f.Host.Store.State);ticks=f.Clock.GetTimestamp();
        }
        await using(var cold=new TrainingHostFixture(root,maps,save,initialClockTicks:ticks))
        {await cold.Host.StartAsync();await using var c=await cold.Login(earned.Auth);await TrainingHostFixture.Select(c,earned.Id);Check((await Combat(c)).LearnedSkills?.Count==2,"cold mature history remains two-skill owner");BusinessStore.Validate(cold.Host.Store.State);}
        scenarios.Add("genuine old live-v2 all10 rabbit deaths/pickups and279 consumption; completed growth/craft/storage before and after lesson; immutable capture, independent rehashed receipt fork negatives and cold replay");
    }
}
