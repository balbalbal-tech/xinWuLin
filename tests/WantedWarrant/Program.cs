using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("usage: WantedWarrant.Tests repo-root maps-package result-path");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),resultPath=Path.GetFullPath(args[2]);
string data=Path.Combine(root,"server-business/Online/WantedQuest"),script=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),source=Path.Combine(data,"WarrantSources");
// The caller supplies the held native package and Lua library; no GS is run.
int assertions=0; List<string> checks=[];
void Check(bool condition,string label){assertions++;if(!condition)throw new Exception(label);}
void Rejected(Action action,string label){assertions++;try{action();}catch(InvalidDataException){return;}throw new Exception("missing rejection: "+label);}
var clock=new Clock();string temp=Path.Combine(Path.GetTempPath(),"wanted-warrant-unit-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
TrustedWantedWarrantVipImport Vip(BusinessStore store,int expiry)=>new(){Version=1,ProvenanceKind="new-test-fixture",ProvenanceDescription="Explicit synthetic VIP observation for isolated source authority tests",Observations=[new(){CharacterId=1,CharacterGeneration=1,ProfileGeneration=store.State.WantedLifecycles[1].ProfileGeneration,ObservationVersion=1,ObservationRevision=1,Task1300=-123,Task1301=expiry,ClockPolicyId=WantedWarrantService.ClockPolicyId,ObservedAtUtc=clock.Now}]};
string Seed(string name,bool known=true,bool heldIdle=false)
{
    string path=Path.Combine(temp,name);using var store=new BusinessStore(path,WantedLifecycleWorlds.All);
    foreach(string account in new[]{"lifecycleqa","lifecycleqb"}){var password=PasswordCredentials.Create("isolated-only-password");store.State.Accounts.Add(account,new(){Username=account,Salt=password.Salt,PasswordHash=password.Hash});}store.Save();
    var actors=FixtureData.Characters();foreach(var actor in actors.Characters)actor.Travel!.FightState=0;store.Import(actors);
    var profiles=FixtureData.Profiles();if(heldIdle){var inventory=profiles.Profiles[0].Inventory;inventory.Items.Add(new(){ItemIndex=1,Genre=2,Detail=0,Particular=338,Quantity=1,RawStatus=1});inventory.Grid[0]=1;inventory.NextItemIndex=2;}
    store.ImportWantedLifecycle(profiles,data);if(known)store.ImportWantedWarrantVip(Vip(store,checked((int)clock.Now.ToUnixTimeSeconds()+3600)));return path;
}
BusinessServer Server(string path)=>new(new(script,path,maps,0,WantedLifecycleRoot:data,WantedWarrantRoot:source),clock);
WantedLifecycleReply Accept(BusinessServer server)
{
    var p=server.Store.State.WantedLifecycles[1];server.WantedLifecycle!.RandomForTest=(min,max)=>min;
    var menu=server.WantedLifecycle.Open(1,new(){ProfileGeneration=p.ProfileGeneration,Revision=p.Revision});
    var result=server.WantedLifecycle.Choose(1,new(){ProfileGeneration=menu.ProfileGeneration,Revision=menu.Revision,Session=menu.Dialogue!.Session,DialogueRevision=menu.Dialogue.Revision,Option=menu.Dialogue.Options[0].Token});
    Check(result.ScriptSucceeded&&result.State!.Tasks[1100]==1,"real source acceptance");return result;
}
WantedWarrantReply Use(BusinessServer server)
{
    var state=server.WantedWarrant!.State(1);return server.WantedWarrant.Use(1,new(){ProfileGeneration=state.ProfileGeneration,Revision=state.Revision,LifecycleRevision=state.State!.LifecycleRevision,ActorRevision=state.State.ActorRevision,ItemIndex=state.State.HeldItemIndexes.Single()});
}
WantedWarrantChooseRequest Choice(WantedWarrantReply menu)=>new(){ProfileGeneration=menu.ProfileGeneration,Revision=menu.Revision,Session=menu.Dialogue!.Session,DialogueRevision=menu.Dialogue.Revision,Option=menu.Dialogue.Options.Single(o=>o.Text.Contains("传送",StringComparison.Ordinal)).Token};
try
{
    {
        string path=Seed("imports",known:false);using var store=new BusinessStore(path,WantedLifecycleWorlds.All);byte[] prior=JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json);
        foreach(string bad in new[]{"clock","generation","profile","version","revision","timestamp"})
        {
            var input=Vip(store,0);var v=input.Observations[0];switch(bad){case "clock":v.ClockPolicyId="original-unknown";break;case "generation":v.CharacterGeneration++;break;case "profile":v.ProfileGeneration++;break;case "version":v.ObservationVersion=0;break;case "revision":v.ObservationRevision=0;break;case "timestamp":v.ObservedAtUtc=default;break;}
            Rejected(()=>store.ImportWantedWarrantVip(input),bad);Check(prior.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json)),"atomic import "+bad);
        }
        store.ImportWantedWarrantVip(Vip(store,0));Check(store.State.WantedWarrants[1].Vip!.Task1301==0,"known expired zero preserved");Rejected(()=>store.ImportWantedWarrantVip(Vip(store,1)),"no overwrite");checks.Add("trusted stopped import validation and atomicity");
    }
    {
        await using var server=Server(Seed("idle-unknown",known:false,heldIdle:true));var reply=Use(server);
        Check(reply.ScriptSucceeded&&reply.Dialogue is {Options.Count:0}&&reply.State!.VipStatus=="unknown","idle source informational branch without VIP");checks.Add("unknown VIP idle informational branch");
    }
    {
        await using var server=Server(Seed("active-unknown",known:false));Accept(server);List<string> trace=[];server.WantedWarrant!.ObserveHostForTest=c=>trace.Add(c.Name+(c.Name=="GetTask"?":"+c.Arguments[0].RequireInteger():""));
        var reply=Use(server);Check(!reply.ScriptSucceeded&&reply.Code=="wanted_warrant_vip_unknown"&&reply.Dialogue is null,"unknown active refuses menu");Check(trace.Last()=="GetTask:1300"&&trace.Count(c=>c=="GetTime")==2,"unknown failure only on required read");checks.Add("active unknown VIP precise source read boundary");
    }
    {
        await using var server=Server(Seed("normal"));Accept(server);var item=server.Store.State.WantedLifecycles[1].Inventory.Items.Single();
        var state=server.WantedWarrant!.State(1);var wrong=server.WantedWarrant.Use(1,new(){ProfileGeneration=state.ProfileGeneration,Revision=state.Revision,LifecycleRevision=state.State!.LifecycleRevision,ActorRevision=state.State.ActorRevision,ItemIndex=item.ItemIndex+1});Check(!wrong.Accepted&&wrong.Code=="wanted_warrant_item_not_held","exact item identity");
        List<string> trace=[];server.WantedWarrant.ObserveHostForTest=c=>trace.Add(c.Name);var menu=Use(server);Check(menu.ScriptSucceeded&&menu.Dialogue!.Options.Count==2,"actual source VIP menu");Check(trace.SequenceEqual(new[]{"GetTask","GetTask","GetTask","GetTask","GetTask","GetTime","GetTime","GetTask","GetTask","Say"}),"exact ten-call opening trace");
        var choice=Choice(menu);trace.Clear();long actorRevision=server.Store.State.Gameplay.Actors[1].Revision;var result=server.WantedWarrant.Choose(1,choice);var p=server.Store.State.WantedLifecycles[1];var actor=server.Store.State.Gameplay.Actors[1];
        Check(result.Accepted&&result.ScriptSucceeded&&result.NewWorldApplied&&result.FightApplied&&result.Saved,"ordered actual travel success");Check(trace.SequenceEqual(new[]{"NewWorld","SetFightState"}),"two-call exact source travel trace");
        Check(actor.Map==p.Selection!.Map&&actor.X==p.Selection.RawWorldX+3&&actor.Y==p.Selection.RawWorldY+3&&actor.Travel!.FightState==1,"actual row plus3 and Fight1");
        Check(actor.Revision==actorRevision+2&&server.Store.State.WantedMapEntries[1].ActorRevision==actorRevision+1,"receipt exact movement revision before fight increment");
        Check(server.Npc.WorldMemberships().Single(w=>w.Map==100).Actors.Count==1&&server.Npc.WorldMemberships().Single(w=>w.Map==actor.Map).Actors.SequenceEqual(new long[]{1}),"real membership changed");
        Check(p.Inventory.Items.Single().ItemIndex==item.ItemIndex,"item not consumed");trace.Clear();Check(server.WantedWarrant.Choose(1,choice with{RequestId="changed"}).ScriptSucceeded&&trace.Count==0,"receipt replay no source even changed request ID");
        var sameMenu=Use(server);var same=server.WantedWarrant.Choose(1,Choice(sameMenu));Check(same.Code=="same_map_without_encounter"&&!same.Accepted,"same map no manufactured entry");checks.Add("actual authority movement membership receipt replay and same-map restriction");
    }
    foreach(string phase in new[]{"Reserved","NewWorldPending","NewWorldApplied","FightPending","FightApplied","Finished"})
    {
        string path=Seed("failure-"+phase);await using var server=Server(path);Accept(server);var menu=Use(server);var choice=Choice(menu);List<string> trace=[];bool blocked=true;
        server.WantedWarrant!.ObserveHostForTest=c=>trace.Add(c.Name);server.WantedWarrant.BeforePhaseForTest=p=>{if(blocked&&p==phase)throw new IOException("controlled checkpoint failure");};
        var result=server.WantedWarrant.Choose(1,choice);bool moved=phase is "NewWorldApplied" or "FightPending" or "FightApplied" or "Finished",fight=phase is "FightApplied" or "Finished";
        Check(!result.ScriptSucceeded&&!result.Saved&&result.NewWorldApplied==moved&&result.FightApplied==fight,"exact retained failure prefix "+phase);
        Check((server.Store.State.Gameplay.Actors[1].Map!=100)==moved&&(server.Store.State.Gameplay.Actors[1].Travel!.FightState==1)==fight,"real prefix "+phase);
        Check(phase!="Reserved"||trace.Count==0,"reservation failure has no source");Check(phase!="NewWorldApplied"||!trace.Contains("SetFightState"),"failed NewWorld save prevents Fight1");
        blocked=false;server.WantedWarrant.BeforePhaseForTest=null;Check(server.WantedWarrant.Checkpoint(),"checkpoint retained prefix "+phase);trace.Clear();server.WantedWarrant.Choose(1,choice);Check(trace.Count==0,"checkpoint never reruns source "+phase);
    }
    checks.Add("all six checkpoint boundaries retain exact prefix without replay");
    {
        await using var server=Server(Seed("expiry"));Accept(server);var menu=Use(server);var choice=Choice(menu);clock.Now+=TimeSpan.FromHours(2);var result=server.WantedWarrant!.Choose(1,choice);Check(!result.Accepted&&!result.NewWorldApplied&&result.Code=="wanted_warrant_session_expired","menu bounded expiry");clock.Now-=TimeSpan.FromHours(2);checks.Add("expired opaque menu rejected");
    }
    {
        await using var server=Server(Seed("capacity"));Accept(server);var state=server.Store.State;long baseProtected=OnlineSnapshotCapacity.ProtectedBytes(state);var menu=Use(server);var receipt=state.WantedWarrants[1].Receipt!;receipt.Phase="Reserved";receipt.ScriptSucceeded=false;
        Check(OnlineSnapshotCapacity.WarrantReserveBytes(state)==WantedWarrantService.SnapshotGrowthReserveBytes,"pending own operation reserve");Check(OnlineSnapshotCapacity.LifecycleReserveBytes(state,WantedLifecycleService.SnapshotGrowthReserveBytes)>=WantedLifecycleService.SnapshotGrowthReserveBytes,"lifecycle future reserve remains separately held");
        int room=checked((int)(OnlineSnapshotCapacity.MaximumBytes-OnlineSnapshotCapacity.ProtectedBytes(state)));Check(OnlineSnapshotCapacity.CanAdmit(state,room)&&!OnlineSnapshotCapacity.CanAdmit(state,room+1),"snapshot exact limit and one byte over with both reserves");receipt.Phase="Finished";receipt.ScriptSucceeded=true;Check(baseProtected>0,"real snapshot counted");checks.Add("separate warrant and lifecycle reserves exact snapshot boundary");
    }
    Directory.CreateDirectory(Path.GetDirectoryName(resultPath)!);File.WriteAllText(resultPath,JsonSerializer.Serialize(new{status="pass",assertions,checks,scope="NEW production authority with pinned warrant source; no original GS execution; TCP acceptance reported separately"},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(new{status="pass",assertions,checks=checks.Count}));
}
finally{Directory.Delete(temp,true);}
internal sealed class Clock:TimeProvider{internal DateTimeOffset Now=new(2026,10,6,12,0,0,TimeSpan.Zero);public override DateTimeOffset GetUtcNow()=>Now;}
