using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("usage: root maps report");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),report=Path.GetFullPath(args[2]);
string save=Path.Combine(Path.GetTempPath(),"craft-host-"+Guid.NewGuid().ToString("N"));int assertions=0;
void Check(bool b,string m){assertions++;if(!b)throw new Exception("craft_host:"+m);}
async Task<OrdinaryCraftingReply> State(ActiveHostWire c)=>(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>();
OrdinaryCraftingStartRequest Intent(OrdinaryCraftingState s,string? id=null)=>new(){RequestId=id??Guid.NewGuid().ToString("N"),Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,RecipeId=1};
async Task<OrdinaryCraftingReply> Start(ActiveHostWire c,OrdinaryCraftingStartRequest q)=>(await c.Call(OrdinaryCraftingOp.Start,q)).Json<OrdinaryCraftingReply>();
async Task<OrdinaryCraftingReply> Terminal(ActiveHostWire c){for(int i=0;i<25;i++){var s=await State(c);if(s.State!.Pending is null)return s;await Task.Delay(150);}throw new Exception("terminal timeout");}
var authA=ActiveHostFixture.Credentials();var authB=ActiveHostFixture.Credentials();uint a,b;OrdinaryCraftingStartRequest coldIntent;
try
{
    await using(var f=new CumulativeHostFixture(root,maps,save))
    {
        await f.Host.StartAsync();await using var ca=await f.Authenticate(authA,true);await using var cb=await f.Authenticate(authB,true);
        a=(await ActiveHostFixture.Create(ca,ActiveHostFixture.Intent("制作少侠"))).CharacterId;
        b=(await ActiveHostFixture.Create(cb,ActiveHostFixture.Intent("制作女侠") with{Gender="female",AppearanceId=AdventureInitialPolicy.FemaleAppearanceId,PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=AdventureInitialPolicy.FemaleVersion})).CharacterId;
        await ActiveHostFixture.Select(ca,a);await ActiveHostFixture.Select(cb,b);
        var sa=(await State(ca)).State!;var sb=(await State(cb)).State!;
        var ia=Intent(sa,"shared-craft-id");var ib=Intent(sb,"shared-craft-id");
        Check((await Start(ca,ia)).Accepted&&(await Start(cb,ib)).Accepted,"separate owners same request id");
        string pendingSnapshot="";
        await f.Gate(ca,()=>pendingSnapshot=JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[a]));
        Check((await ca.Call(StarterStoryOp.StateRequest,new EmptyRequest())).Json<StarterStoryReply>().Accepted,"story state remains readable while craft pending");
        Check((await ca.Call(StarterTrainingOp.StateRequest,new EmptyRequest())).Json<StarterTrainingReply>().Accepted,"training state remains readable while craft pending");
        Check((await ca.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().Accepted,"hunting state remains readable while craft pending");
        await f.Gate(ca,()=>Check(pendingSnapshot==JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[a]),"pending read refresh leaves all player revisions stamina inventory receipts unchanged"));
        foreach(ushort op in new[]{StarterTrainingOp.Attack,NoviceHuntingOp.Attack,NoviceHuntingOp.Pickup,StarterStoryOp.Finish})
            Check((await ca.Call(op,new EmptyRequest())).Json<ActionResult>().Error=="craft_pending","pending continues to block mutation "+op);
        var movement=await ActiveHostFixture.State(ca);
        var blocked=await ca.Call(AdventureMovementOp.Move,ActiveHostFixture.Move(movement,movement.Position));
        Check(blocked.Opcode==Op.Result&&blocked.Json<ActionResult>().Error=="craft_pending","pending locks movement");
        Check((await Start(ca,ia)).WasReplay,"wire pending replay");
        await f.Fault(ca,true);
        Check((await ca.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"logout allowed with failed refund");
        await f.Fault(cb,false);
        await f.Advance(cb,3000);await f.Ticks(cb);
        var doneB=await Terminal(cb);Check(doneB.State!.LastReceipt!.Status=="completed"&&doneB.State.Stamina==98,"other sameID unaffected by interrupted owner");
        await ActiveHostFixture.Select(ca,a);await f.Ticks(ca);var doneA=await Terminal(ca);
        Check(doneA.State!.LastReceipt!.Status=="cancelled"&&doneA.State.Stamina==100,"sameconnection reselect refunds failed logout");
        Check(f.Host.Store.State.AdventurePlayers[a].Inventory.Items.Count==0&&f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==1,"only ownerB has one loaf");
        Check((await Start(cb,ib)).WasReplay&&f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==1,"completed wire replay no duplicate");
        coldIntent=Intent(doneB.State);Check((await Start(cb,coldIntent)).Accepted,"second pending before hard close");
        await f.Gate(cb,()=>
        {
            Check(OrdinaryCraftingService.ReserveBytes(f.Host.Store.State)==2048,"one pending global reserve");
            Check(OnlineSnapshotCapacity.ProtectedBytes(f.Host.Store.State)==OnlineSnapshotCapacity.Bytes(f.Host.Store.State)+2048,"global exact reserve");
        });
        // Fail shutdown interruption persist so cold loader receives a genuine paid pending receipt.
        await f.Fault(cb,true);f.ExpectShutdownFailure=true;
    }
    await using(var f=new CumulativeHostFixture(root,maps,save,10000))
    {
        await f.Host.StartAsync();await using var cb=await f.Authenticate(authB,false);await ActiveHostFixture.Select(cb,b);await f.Ticks(cb);
        var cold=await Terminal(cb);Check(cold.State!.Stamina==98&&cold.State.LastReceipt!.Status=="cancelled","cold epoch refunds paid pending, no offline output");
        Check(f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==1&&(await Start(cb,coldIntent)).WasReplay,"cold pending replay terminal receipt no grant");
        var sa=(await State(cb)).State!;var q=Intent(sa);Check((await Start(cb,q)).Accepted,"new after reconnect");await f.Fault(cb,true);await f.Advance(cb,13000);await f.Ticks(cb);
        Check((await State(cb)).State!.Pending is not null&&f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==1,"terminal failed save retains durable pending");
        await f.Fault(cb,false);await f.Ticks(cb);var ready=await Terminal(cb);
        Check(ready.State!.Stamina==96&&f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==2,"scheduler retries exactly one output");
        Check(cb.Observed.Any(p=>p.Opcode==OrdinaryCraftingOp.Changed&&p.Json<OrdinaryCraftingReply>().State?.LastReceipt?.Status=="completed"),"unsolicited completion push");
        Check(cb.Observed.Any(p=>p.Opcode==StarterStoryOp.Changed&&p.Json<StarterStoryReply>().State?.Items.Count(i=>i.Genre==1&&i.Detail==1&&i.Particular==1)==2),"normal inventory pushes output");
        await using var ca=await f.Authenticate(authA,false);await ActiveHostFixture.Select(ca,a);
        await f.Gate(ca,()=>{f.Host.Store.State.AdventurePlayers[a].Experience=100;f.Host.Store.Save();}); // Explicit cross-service test funding, not earned quest proof.
        var growth=(await ca.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
        var gi=new OrdinaryGrowthRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=growth.Generation,ExpectedActorRevision=growth.ActorRevision,ExpectedPlayerRevision=growth.PlayerRevision};
        Check((await ca.Call(OrdinaryGrowthOp.Upgrade,gi)).Json<OrdinaryGrowthReply>().Accepted,"separate owner source growth buys pending callback");
        var cq=Intent((await State(cb)).State!);Check((await Start(cb,cq)).Accepted,"craft coexists with other owner pending growth");
        await f.Gate(cb,()=>Check(OnlineSnapshotCapacity.ProtectedBytes(f.Host.Store.State)==OnlineSnapshotCapacity.Bytes(f.Host.Store.State)+2048+Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.TimerReserveBytes,"both source-growth and craft commitments reserved"));
        await f.Fault(cb,true);await f.Advance(cb,14000);await f.Ticks(cb);
        await f.Advance(cb,16000);await f.Ticks(cb);
        Check((await State(cb)).State!.Pending is not null&&f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==2,"other owner failed growth source blocks craft publication");
        await f.Fault(cb,false);await f.Ticks(cb,4);var both=await Terminal(cb);
        Check(both.State!.Stamina==94&&f.Host.Store.State.AdventurePlayers[b].Inventory.Items.Count==3&&f.Host.Store.State.Gameplay.Actors[a].Level==2&&f.Host.Store.State.AdventurePlayers[a].OrdinaryGrowth!.Receipts[0].Timer.Completed,"retry resolves both callbacks without overwrite");
        Check((await Start(cb,cq)).WasReplay&&(await ca.Call(OrdinaryGrowthOp.Upgrade,gi)).Json<OrdinaryGrowthReply>().WasReplay,"cross-service lost replies replay each durable operation once");
    }
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,assertions,transport="actual authenticated TCP and production scheduler",source="fresh male/female ordinary characters; no quest progress pregrants",newPolicies="100stamina initial family1/recipe1,2cost,3000ms,no offline completion,singletons"},new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine($"PASS {assertions} host crafting assertions");
}
finally{if(Directory.Exists(save))Directory.Delete(save,true);}
