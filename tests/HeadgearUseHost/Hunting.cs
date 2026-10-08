using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private static async Task<NoviceHuntingState> Hunting(TrainingHostWire c)=>(await c.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State??throw new InvalidOperationException("hunting_state");
    private static NoviceHuntingAttackRequest RabbitIntent(NoviceHuntingState s,int id)=>new(){RequestId=Guid.NewGuid().ToString("N"),Session=s.Session,ExpectedRevision=s.Revision,TargetId=id,TargetGeneration=1};
    private async Task HuntAndQuest(TrainingHostFixture f,TrainingHostWire c,uint id,string gender)
    {
        var story=await Open(c,"storage");await SaveFailure(f,c,StarterStoryOp.Accept,Intent(story,279));story=await Open(c,"storage");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,279));Check(story.Accepted,"accept279 adoption");
        var originalDeck=f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Rabbits.Select(r=>r.DropsTail).ToArray();
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,279),"novice_actual_items_required");
        var hunt=await Hunting(c);await Reject(f,c,NoviceHuntingOp.Attack,RabbitIntent(hunt,1),"rabbit_out_of_range");
        for(int rabbit=1;rabbit<=10;rabbit++)
        {
            hunt=await Hunting(c);await Walk(f,c,hunt.Targets.Single(t=>t.TargetId==rabbit).Position,"rabbit"+rabbit);
            for(int hit=1;hit<=5;hit++)
            {
                f.Clock.Advance(TimeSpan.FromMilliseconds(700));hunt=await Hunting(c);var intent=RabbitIntent(hunt,rabbit);
                if(rabbit==1&&hit==1)await SaveFailure(f,c,NoviceHuntingOp.Attack,intent);
                hunt=await Hunting(c);intent=RabbitIntent(hunt,rabbit);
                var reply=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
                Check(reply.Accepted&&reply.Saved&&reply.State!.Targets.Single(t=>t.TargetId==rabbit).Hp==50-hit*10,"committed rabbit hit");
                long revision=reply.State!.Revision;var replay=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
                Check(replay.WasReplay&&replay.State!.Revision==revision,"same request no repeated damage/death");
                if(hit<5)await Reject(f,c,NoviceHuntingOp.Attack,RabbitIntent(reply.State!,rabbit),"rabbit_cooldown");
            }
            hunt=await Hunting(c);await Reject(f,c,NoviceHuntingOp.Attack,RabbitIntent(hunt,rabbit),"rabbit_dead");
            if(hunt.Targets.Single(t=>t.TargetId==rabbit).LootAvailable)
            {
                var pickup=RabbitIntent(hunt,rabbit);await SaveFailure(f,c,NoviceHuntingOp.Pickup,pickup);hunt=await Hunting(c);pickup=RabbitIntent(hunt,rabbit);
                var reply=(await c.Call(NoviceHuntingOp.Pickup,pickup)).Json<NoviceHuntingReply>();Check(reply.Accepted&&reply.Saved,"actual tail pickup");
                long revision=reply.State!.Revision;var replay=(await c.Call(NoviceHuntingOp.Pickup,pickup)).Json<NoviceHuntingReply>();Check(replay.WasReplay&&replay.State!.Revision==revision,"pickup cached replay");
                await Reject(f,c,NoviceHuntingOp.Pickup,RabbitIntent(reply.State!,rabbit),"rabbit_already_picked");
            }
        }
        var p=f.Host.Store.State.AdventurePlayers[id];Check(p.Experience==1130&&p.Inventory.Items.Values.Count(i=>i.Name=="兔尾")==5,"10 deaths actual20EXP and5tail items");
        Check(originalDeck.SequenceEqual(p.NoviceHunting!.Rabbits.Select(r=>r.DropsTail)),"precommitted drop deck retained");
        await WalkNpc(f,c,"storage");story=await Open(c,"storage");await SaveFailure(f,c,StarterStoryOp.Finish,Intent(story,279));story=await Open(c,"storage");
        story=await Story(c,StarterStoryOp.Finish,Intent(story,279));Check(story.Accepted&&story.State!.Experience==1430&&story.State.Items.All(i=>i.Name!="兔尾")&&story.Effects.Any(e=>e.SourceId==7003),"source279 consumes five actual tails and awards300 once; unknown7003 disclosed");
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,279),"starter_task_completed");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,280));Check(story.Accepted,"accept280 across task3017");
        await WalkNpc(f,c,"baixiaosheng");story=await Open(c,"baixiaosheng");story=await Story(c,StarterStoryOp.Finish,Intent(story,280));Check(story.Accepted&&story.State is {Experience:1930,Cash:900},"280500EXP50cash");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,281));Check(story.Accepted,"accept281 source no invented quiz");
        await WalkNpc(f,c,"yesou");story=await Open(c,"yesou");story=await Story(c,StarterStoryOp.Finish,Intent(story,281));Check(story.Accepted&&story.State is {Experience:2430,Cash:900}&&story.State.Items.Count(i=>i.Particular==79&&i.Detail==96)==1,"281 actual unopened headgear");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,282));Check(story.Accepted,"accept282");await Reject(f,c,StarterStoryOp.Finish,Intent(story,282),"novice_actual_items_required");
        var craftState=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
        var craftRequest=new OrdinaryCraftingStartRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=craftState.Generation,ExpectedActorRevision=craftState.ActorRevision,ExpectedPlayerRevision=craftState.PlayerRevision,RecipeId=1};
        var started=(await c.Call(OrdinaryCraftingOp.Start,craftRequest)).Json<OrdinaryCraftingReply>();Check(started.Accepted&&started.State!.Pending is not null,"actual recipe1 craft started");
        await Reject(f,c,StarterStoryOp.UseHeadgear,new StarterHeadgearRequest{OperationId=Guid.NewGuid().ToString("N"),InstanceId=p.NoviceHunting!.Completions[281].GrantedItem,ItemGeneration=1},"craft_pending");
        f.Clock.Advance(TimeSpan.FromMilliseconds(3100));
        for(int wait=0;wait<100;wait++){await Task.Delay(30);craftState=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;if(craftState.Pending is null)break;}
        Check(craftState.Pending is null&&craftState.LastReceipt?.Status=="completed","actual scheduler completed loaf");
        story=await Open(c,"yesou");Check(story.State!.Items.Count(i=>i.Name=="窝头")==1,"real crafted loaf owned");
        await SaveFailure(f,c,StarterStoryOp.Finish,Intent(story,282));story=await Open(c,"yesou");
        story=await Story(c,StarterStoryOp.Finish,Intent(story,282));Check(story.Accepted&&story.State is {Experience:2930,Cash:900,Task3359:20}&&story.State.Items.All(i=>i.Name!="窝头"),"282 consumes genuine receipt-backed loaf plus500EXP once");
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,282),"starter_task_completed");
        var damaged=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(f.Host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
        damaged.AdventurePlayers[id].OrdinaryCrafting=null;bool forgedRejected=false;
        try{BusinessStore.Validate(damaged);}catch(InvalidDataException){forgedRejected=true;}
        Check(forgedRejected,"consumed-only loaf without crafting receipt rejected cold");
        string actualInventory=JsonSerializer.Serialize(p.Inventory,BusinessStore.Json);int hp=p.Hp;long copper=f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash!.Value;
        for(int level=1;gender=="male"&&level<10;level++)
        {
            var growth=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
            Check(growth.Level==level&&growth.CanUpgrade&&!growth.PendingTimer,"manual growth readiness");
            var request=new OrdinaryGrowthRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=growth.Generation,ExpectedActorRevision=growth.ActorRevision,ExpectedPlayerRevision=growth.PlayerRevision};
            var upgraded=(await c.Call(OrdinaryGrowthOp.Upgrade,request)).Json<OrdinaryGrowthReply>();
            Check(upgraded.Accepted&&upgraded.Saved&&upgraded.State!.Level==level+1&&upgraded.State.Experience==growth.Experience-growth.NextCost,"manual exact source cost purchase");
            var pendingStory=await StoryState(c);
            await Reject(f,c,StarterStoryOp.UseHeadgear,new StarterHeadgearRequest{OperationId=Guid.NewGuid().ToString("N"),InstanceId=p.NoviceHunting!.Completions[281].GrantedItem,ItemGeneration=1,
                Session=pendingStory.InventoryContext!.Session,ExpectedRevision=pendingStory.State!.Revision,ExpectedActorRevision=f.Host.Store.State.Gameplay.Actors[id].Revision},"headgear_growth_pending");
            f.Clock.Advance(TimeSpan.FromMilliseconds(1000));
            for(int wait=0;wait<100;wait++){await Task.Delay(20);growth=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;if(!growth.PendingTimer)break;}
            Check(!growth.PendingTimer,"source2024 timer finishes once");
            var replay=(await c.Call(OrdinaryGrowthOp.Upgrade,request)).Json<OrdinaryGrowthReply>();Check(replay.Accepted&&replay.WasReplay,"historical manual upgrade lost-reply retry");
        }
        var finalActor=f.Host.Store.State.Gameplay.Actors[id];
        Check(finalActor.Level==(gender=="female"?1:10)&&finalActor.Potential==(gender=="female"?0:28)&&p.Experience==(gender=="female"?2930:358)&&p.Hp==hp&&finalActor.Economy!.Cash==copper&&JsonSerializer.Serialize(p.Inventory,BusinessStore.Json)==actualInventory,"earned level10/358EXP/28potential preserves900cash HP and actual inventory");
        var wrongOrder=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(f.Host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
        var wrongPlayer=wrongOrder.AdventurePlayers[id];wrongPlayer.OrdinaryCrafting!.Receipts.Single(r=>r.Status=="completed").TerminalPlayerRevision=wrongPlayer.Revision;
        bool causalityRejected=false;try{BusinessStore.Validate(wrongOrder);}catch(InvalidDataException){causalityRejected=true;}Check(causalityRejected,"craft terminal cannot follow282consumption even after real later growth");
        BusinessStore.Validate(f.Host.Store.State);
        File.WriteAllText(Path.Combine(report,gender+"-hunting281.json"),JsonSerializer.Serialize(new{player=p,state=story.State},BusinessStore.Json));
        Console.WriteLine("PASS "+gender+" real279–282, all10dead,5tail picked+consumed;282 consumed actual completed-receipt crafted loaf");
    }
}
