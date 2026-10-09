using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
internal sealed partial class TravelSuite
{
    private async Task SessionReplies()
    {
        await using var f=New("v3-controls");await f.Host.StartAsync();await using var old=await f.Login();await Ready(old);await f.WalkNpc(old,FactionTravelContract.Guide);
        var depart=await Open(old,FactionTravelContract.Guide);Check((await old.Call(FactionTravelOp.Commit,depart)).Json<FactionTravelReply>().Accepted,"real departure for session replies");
        await using var away=await Resume(f,depart.OperationId);var results=new List<bool>();
        foreach(bool ready in new[]{false,true})
        {
            if(ready)await Ready(away);
            var list=await away.CallWithin(Op.CharacterList,new EmptyRequest());
            bool listed=list?.Opcode==Op.CharacterListResult&&list.Json<CharacterListResult>().Characters.Any(c=>c.Id==id&&c.MapId==204);
            results.Add(listed);Console.WriteLine($"OBSERVE 204 ready={ready} CharacterListResult received={listed}");
            var resume=await away.CallWithin(Op.AuthResume,new ResumeRequest{Token=new string('a',44)});
            bool resumeFailed=resume?.Opcode==Op.AuthResult&&resume.Json<AuthResult>() is{Success:false,Error:"invalid_session",Characters.Count:0};
            results.Add(resumeFailed);Console.WriteLine($"OBSERVE 204 ready={ready} invalid AuthResume AuthResult received={resumeFailed}");
            var login=await away.CallWithin(Op.AuthLogin,new AuthRequest{Username=auth.Username,Password="intentional-wrong-test-password"});
            bool loginFailed=login?.Opcode==Op.AuthResult&&login.Json<AuthResult>() is{Success:false,Characters.Count:0};
            results.Add(loginFailed);Console.WriteLine($"OBSERVE 204 ready={ready} invalid AuthLogin AuthResult received={loginFailed}");
            var state=await State(away);Check(state.CharacterId==id&&state.GsMap==204&&state.Phase==(ready?"ready":"loading"),"failed authentication retained original selection");
        }
        Check(results.All(x=>x),"every allowed204 session request has its actor-safe paired reply");
    }
    private async Task Trusted204()
    {
        string directory=Path.Combine(temporary,"legacy204-import");Directory.CreateDirectory(directory);File.WriteAllBytes(Path.Combine(directory,"business-world.json"),input);
        uint trusted;byte[] saved;
        using(var store=new BusinessStore(directory,WantedLifecycleWorlds.All))
        {
            trusted=store.Import(new TrustedCharacterImport{Version=1,ProvenanceKind="new-test-fixture",ProvenanceDescription="Explicit legacy trusted204 compatibility fixture; not earned adventure or travel history",
                Characters=[new ImportedActor{Account=auth.Username,Name="旧少林角色",Level=30,Map=204,X=1501,Y=3328,Skills=[],AuthorizedBusinessNpcs=[],
                    Economy=new(){Cash=1000,ForgetTask1941=0,Skill3Recipes=[]},Travel=new(){FightState=1,InteractionDomain="owned-npc-only"}}]}).Single();
            store.ImportWantedLifecycle(new(){Version=1,ProvenanceKind="new-test-fixture",ProvenanceDescription="Explicit legacy wanted profile used only for protocol compatibility",
                Profiles=[new(){CharacterId=trusted,CharacterGeneration=1,OfficerAuthorized=false,Reputation=0,PlayerSex="少侠",
                    Tasks=WantedTaskAccess.LifecycleIds.ToDictionary(k=>k,k=>0L),TaskAccessCodes=WantedTaskAccess.LifecycleIds.ToDictionary(k=>k,k=>0),
                    VerificationBinding=new(){Kind="known-nil",Observation="explicit test known nil"},Calendar=new(){OffsetMinutes=0,TimeZoneObservation="explicit UTC test"},
                    MissionSlots=Enumerable.Repeat(0,36).ToList(),TaskObserverMode=WantedLifecycleService.ObserverMode,
                    Inventory=new(){Version=1,CompleteSnapshot=true,Width=8,Height=8,Grid=Enumerable.Repeat(0,64).ToList(),MaximumWeight=1000,NextItemIndex=1}}]},Path.Combine(root,"server-business/Online/WantedQuest"));
            saved=File.ReadAllBytes(Path.Combine(directory,"business-world.json"));
        }
        await using var f=new HostFixture(root,maps,Path.Combine(temporary,"legacy204-host"),saved,auth,trusted,now,enabled:false,navigation:false,lifecycle:true);
        await f.Host.StartAsync();await using var w=await f.Login();
        Check(!f.Host.Store.State.AdventurePlayers.ContainsKey(trusted),"trusted204 is not an adventure travel actor");
        var events=await w.CallWithin(BusinessOp.EventsRequest,new BusinessEventsRequest{After=0});
        var training=await w.CallWithin(TrainingOp.StateRequest,new EmptyRequest());
        var wanted=await w.CallWithin(WantedLifecycleOp.StateRequest,new WantedLifecycleStateRequest());
        var list=await w.CallWithin(Op.CharacterList,new EmptyRequest());
        Console.WriteLine($"OBSERVE defaultoff trusted204 events={events?.Opcode} training={training?.Opcode} wanted={wanted?.Opcode} list={list?.Opcode}");
        Check(events?.Opcode==BusinessOp.EventsPage&&training?.Opcode==TrainingOp.Reply&&wanted?.Opcode==WantedLifecycleOp.Reply&&list?.Opcode==Op.CharacterListResult,
            "legacy204 defaultoff retains Events/Training/WantedLifecycle/CharacterList responses");
        Check(training!.Json<TrainingReply>().CharacterId==trusted&&wanted!.Json<WantedLifecycleReply>().CharacterId==trusted,"legacy selected identity retained");
        Check((await w.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"legacy204 leave responds");
        Check((await w.Call(Op.Logout,new EmptyRequest())).Json<ActionResult>().Success,"legacy204 logout responds");
    }
    private async Task ColdRelations()
    {
        await using var f=New("cold-relations");await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,FactionTravelContract.Guide);
        var depart=await Open(w,FactionTravelContract.Guide);Check((await w.Call(FactionTravelOp.Commit,depart)).Json<FactionTravelReply>().Accepted,"actual immediate departure checkpoint");
        byte[] departure=f.Disk;
        await using var away=await Resume(f,depart.OperationId);var s=await State(away);
        var request=new FactionTravelCommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,
            ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession,MenuToken=s.MapLoadToken};
        Check((await away.Call(FactionTravelOp.Commit,request)).Json<FactionTravelReply>().Accepted,"actual immediate return checkpoint");byte[] returned=f.Disk;
        var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
        var catalog=new AdventureMapCatalog(nav,ShaolinTravelProfile.Load(Path.Combine(root,"server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz")));
        int example=0;var outcomes=new List<bool>();
        void Reject(byte[] bytes,Action<OnlineState> mutate,string label)
        {
            var state=JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)!;mutate(state);
            bool staticRejected=false,coldRejected=false;try{BusinessStore.Validate(state);}catch(InvalidDataException){staticRejected=true;}
            string save=Path.Combine(temporary,"corrupt-cold-"+(example++));Directory.CreateDirectory(save);File.WriteAllBytes(Path.Combine(save,"business-world.json"),JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));
            try{using var load=new BusinessStore(save,WantedLifecycleWorlds.All,catalog);}catch(InvalidDataException){coldRejected=true;}
            Console.WriteLine($"OBSERVE {label}: staticRejected={staticRejected}, coldRejected={coldRejected}");outcomes.Add(staticRejected&&coldRejected);
        }
        foreach(var pair in new[]{(departure,"depart"),(returned,"return")})
        {
            Reject(pair.Item1,state=>{var p=state.AdventurePlayers[id];p.Position=p.Position with{XQ16=p.Position.XQ16+1};var a=state.Gameplay.Actors[id];a.X=p.Position.ScriptX;a.Y=p.Position.ScriptY;},pair.Item2+" same integer but changed Q16 at equal revisions");
            Reject(pair.Item1,state=>{var p=state.AdventurePlayers[id];p.Position=p.Position with{XQ16=p.Position.XQ16+1};p.Revision++;var a=state.Gameplay.Actors[id];a.X=p.Position.ScriptX;a.Y=p.Position.ScriptY;},pair.Item2+" equal actor revision blocks Q16 despite higher player revision");
        }
        Reject(returned,state=>state.Gameplay.Actors[id].Travel!.FightState=1,"return equal actor revision fight mismatch");
        Reject(returned,state=>{var p=state.AdventurePlayers[id];var rs=p.FactionTravel!.Receipts;var last=rs[1];rs[1]=FactionTravelPolicy.Receipt(last.Data with{BeforePosition=last.Data.BeforePosition with{XQ16=last.Data.BeforePosition.XQ16+1}});},"adjacent equal-revision Q16 mismatch despite rehash");
        Check(outcomes.All(x=>x),"all real receipt equal-revision relations reject static and actual cold load");
        // Genuine movement remains legal. The existing full happy chain exercises
        // different revisions and current positions on actual native navigation.
    }
}
