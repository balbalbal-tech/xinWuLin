using System.Text.Json;
using Jianxia2.Shared;
internal sealed partial class OrdinaryGrowthHostSuite
{
    private async Task CraftAfterTown(TrainingHostFixture f, TrainingHostWire c, uint id, string gender)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];var a=f.Host.Store.State.Gameplay.Actors[id];
        long exp=p.Experience,cash=a.Economy!.Cash!.Value;int level=a.Level;string tasks=JsonSerializer.Serialize(p.Tasks);
        for(int i=0;i<4;i++)
        {
            var before=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
            var request=new OrdinaryCraftingStartRequest {RequestId=Guid.NewGuid().ToString("N"),Generation=before.Generation,RecipeId=1,
                ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision};
            var started=(await c.Call(OrdinaryCraftingOp.Start,request)).Json<OrdinaryCraftingReply>();
            Check(started.Accepted&&started.Saved&&started.State!.Pending is not null,"normal278 craft start:"+i);
            var repeated=(await c.Call(OrdinaryCraftingOp.Start,request)).Json<OrdinaryCraftingReply>();
            Check(repeated.Accepted&&repeated.WasReplay,"normal pending replay:"+i);
            f.Clock.Advance(TimeSpan.FromSeconds(3)); OrdinaryCraftingReply? end=null;
            for(int attempt=0;attempt<30;attempt++)
            {await Task.Delay(120);end=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>();if(end.State!.Pending is null)break;}
            Check(end!.State is {Pending:null,LastReceipt.Status:"completed"}&&end.State.Stamina==100-2*(i+1),"normal scheduler exact output:"+i);
            var bag=await StoryState(c);Check(bag.State!.Items.Count(x=>x.Genre==1&&x.Detail==1&&x.Particular==1)==i+1,"real bag reflects output:"+i);
        }
        Check(p.Experience==exp&&a.Economy.Cash==cash&&a.Level==level&&tasks==JsonSerializer.Serialize(p.Tasks),"craft preserves earned growth and story");
        File.WriteAllText(Path.Combine(report,gender+"-earned-crafting.json"),JsonSerializer.Serialize(new{gender,source="real authenticated261–278 then source manual growth8 then four normal recipe1 crafts",
            stamina=p.OrdinaryCrafting!.Stamina,recipes=p.OrdinaryCrafting.Receipts,inventory=p.Inventory,Experience=p.Experience,Level=a.Level,Cash=a.Economy.Cash,OriginalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
    }
}
