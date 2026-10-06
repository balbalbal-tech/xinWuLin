using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if(args is ["--serve",..]) { await TurnInServeFixture.Run(args[1..]); return; }
if(args.Length!=6)throw new ArgumentException("npc-data maps-pak wanted-source catalog-source turnin-data fresh-report-output");
await new TurnInHostSuite(args).Run();

internal sealed class TurnInHostSuite
{
    private readonly string _data,_maps,_source,_catalog,_turnIn,_output;
    private readonly string _fixtures=Path.Combine(Path.GetTempPath(),"wanted-turnin-"+Guid.NewGuid().ToString("N"));
    private readonly string _password=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    private int _assertions;
    private readonly List<string> _passed=[];
    internal TurnInHostSuite(string[] a)
    {
        _data=Path.GetFullPath(a[0]);_maps=Path.GetFullPath(a[1]);_source=Path.GetFullPath(a[2]);
        _catalog=Path.GetFullPath(a[3]);_turnIn=Path.GetFullPath(a[4]);_output=Path.GetFullPath(a[5]);
        if(Directory.Exists(_output))throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_output);Directory.CreateDirectory(_fixtures);
    }
    internal async Task Run()
    {
        try
        {
            await Test("original-task-access-pins-and-final-int32-truncation",TaskAccessChecks);
            await Test("trusted-stop-only-import-is-atomic-and-explicit",ImportChecks);
            await Test("actual-tcp-auth-ownership-and-malformed-payloads",AuthorityChecks);
            await Test("absent-turnin-profile-is-explicit-unknown",UninitializedProfile);
            await Test("source-surrender-to-actual-turnin-reload-and-deduplication",()=>Success(1,0));
            await Test("last-weighted-prize-and-final-sum-330",()=>Success(9501,100));
            await Test("source-room-rejection-still-resets-and-completes",RoomFailure);
            await Test("unknown-binding-blocks-before-any-effect",UnknownBinding);
            await Test("source-level100-retains-ordered-error-prefix",Level100);
            await Test("failed-reservation-never-enters-source-or-random",ReservationFailure);
            await Test("actual-cash-prefix-save-failure-no-reward-replay",CashFailure);
            await Test("ticket-expiry-denies-turnin-and-cached-replay",TicketExpiry);
            var report=new{scenarios=_passed.Count,assertions=_assertions,passed=_passed,
                transport="Actual authenticated loopback TCP through BusinessServer; one authoritative BusinessStore",
                runtime="Official Lua 5.5.1 source-derived Task_Finish and reward/daily helpers",
                fixture="NEW known-nil verification observation, explicit UTC calendar, actual imported inventory/tasks/wallet; not original production initial state",
                boundaries=new[]{"No original GS execution or original monster kill","NEW free-cell placement and warrant deletion policies","No original UI rendering or manual mouse acceptance","No credentials, tokens, account hashes or saves in report"}};
            string json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});
            File.WriteAllText(Path.Combine(_output,"report.json"),json);Console.WriteLine(json);
        }
        finally{Directory.Delete(_fixtures,true);}
    }
    private void Check(bool value,string label){_assertions++;if(!value)throw new InvalidOperationException("turnin_host_assertion:"+label);}
    private void Throws<T>(Action action,string label)where T:Exception
    {try{action();}catch(T){_assertions++;return;}throw new InvalidOperationException("turnin_host_missing_rejection:"+label);}
    private async Task Test(string name,Func<Task> action){await action();_passed.Add(name);Console.WriteLine("PASS "+name);}
    private BusinessServer Server(string path,TimeProvider? clock=null,bool wanted=true,bool turnIn=true)=>
        new(new(_data,path,_maps,0,wanted?_source:null,wanted?_catalog:null,wanted&&turnIn?_turnIn:null),clock??new ManualClock());
    private static string Snapshot(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
    private async Task<string> Seed(string label,Action<TrustedWantedTurnInImport>? change=null)
    {
        string path=Path.Combine(_fixtures,label);
        await using(var server=Server(path,wanted:false))
        {
            await server.StartAsync();await using var client=await TcpFixture.Connect(server.Port);
            foreach(string account in new[]{"turninqa","turninqb"})
                Check((await client.Call(Op.AuthRegister,new AuthRequest{Username=account,Password=_password})).Json<AuthResult>().Success,"fixture registration");
        }
        using(var store=new BusinessStore(path))
        {
            store.Import(FixtureData.Characters());store.ImportWanted(FixtureData.Assignments(WantedKillerCatalog.Load(_catalog)),WantedKillerCatalog.Load(_catalog));
            var profile=FixtureData.TurnIns(store.State);change?.Invoke(profile);store.ImportWantedTurnIn(profile,_turnIn);
        }
        return path;
    }
    private async Task<TcpFixture> Login(BusinessServer server,string account="turninqa",uint id=1)
    {
        var client=await TcpFixture.Connect(server.Port);
        Check((await client.Call(Op.AuthLogin,new AuthRequest{Username=account,Password=_password})).Json<AuthResult>().Success,"real login");
        Check((await client.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"owned selection");
        return client;
    }
    private async Task Surrender(BusinessServer server,TcpFixture client)
    {
        server.Wanted!.RandomForTest=(_,_)=>91;
        var state=(await client.Call(WantedOp.StateRequest,new EmptyRequest())).Json<WantedReply>().State!;
        var menu=(await client.Call(WantedOp.Open,new WantedOpenRequest{AssignmentId=state.AssignmentId,Revision=state.Revision,TargetGeneration=state.Target.Generation})).Json<WantedReply>();
        Check(menu.ScriptSucceeded&&menu.Dialogue?.Options.Count==2,"source original menu");
        var choice=menu.Dialogue!.Options.Single(x=>x.Text=="我就是瞅了，你来宰我啊，我好怕怕！");
        var result=(await client.Call(WantedOp.Choose,new WantedChooseRequest{AssignmentId=state.AssignmentId,Session=menu.Dialogue.Session,
            DialogueRevision=menu.Dialogue.Revision,Option=choice.Token})).Json<WantedReply>();
        Check(result.ScriptSucceeded&&result.Saved&&result.State!.Tasks[1100]==2&&!result.State.Target.Active,"actual surrender source persisted");
    }
    private static WantedTurnInFinishRequest Request(WantedTurnInStateView state,string id="")=>new()
    {RequestId=id,AssignmentId=state.AssignmentId,AssignmentRevision=state.AssignmentRevision,Revision=state.Revision};
    private static async Task<WantedTurnInReply> Read(TcpFixture client)=>(await client.Call(WantedTurnInOp.StateRequest,new EmptyRequest())).Json<WantedTurnInReply>();
    private static async Task<WantedTurnInReply> Finish(TcpFixture client,WantedTurnInFinishRequest request)=>(await client.Call(WantedTurnInOp.Finish,request)).Json<WantedTurnInReply>();

    private Task TaskAccessChecks()
    {
        var access=WantedTaskAccess.LoadVerified(Path.Combine(_turnIn,"TaskSources"));
        foreach(int id in WantedTaskAccess.SupportedIds)Check(access.Allows(id),"loaded explicit task access");
        Check(!access.Allows(1)&&!access.Allows(65535),"unsupported tasks not default allowed");
        foreach(var v in new[]{(0d,0),(100d,330)})
        {
            double sum=v.Item1+100*2.3;int expected=v.Item1==0?229:v.Item2;
            Check(WantedTaskAccess.ToInt32(WantedValue.Num(sum))==expected,"final binary64 sum conversion");
        }
        Check(WantedTaskAccess.ToInt32(WantedValue.Num(-2.9))==-2,"negative toward zero");
        Check(WantedTaskAccess.ToInt32(WantedValue.Num(2147483647.9))==int.MaxValue,"upper fractional representable");
        Check(WantedTaskAccess.ToInt32(WantedValue.Num(-2147483648.9))==int.MinValue,"lower fractional representable");
        Check(WantedTaskAccess.ToInt32(WantedValue.Nil,true)==0,"explicitnil taskid zero");
        foreach(double n in new[]{double.NaN,double.PositiveInfinity,2147483648d,-2147483649d})
            Throws<InvalidDataException>(()=>WantedTaskAccess.ToInt32(WantedValue.Num(n)),"unsupported numeric domain");
        Throws<InvalidDataException>(()=>WantedTaskAccess.ToInt32(WantedValue.Nil),"nil value not invented");
        Throws<InvalidDataException>(()=>WantedTaskAccess.ToInt32(WantedValue.Bool(false),true),"boolean not number");
        string root=Path.Combine(_fixtures,"task-access-tamper");Directory.CreateDirectory(root);
        byte[] bytes=File.ReadAllBytes(Path.Combine(_turnIn,"TaskSources",WantedTaskAccess.FileName));bytes[^3]^=1;
        File.WriteAllBytes(Path.Combine(root,WantedTaskAccess.FileName),bytes);
        Throws<InvalidDataException>(()=>WantedTaskAccess.LoadVerified(root),"source tamper rejected");
        return Task.CompletedTask;
    }
    private async Task ImportChecks()
    {
        string path=await Seed("imports");
        using(var store=new BusinessStore(path))
        {
            string before=Snapshot(store.State);byte[] disk=File.ReadAllBytes(Path.Combine(path,"business-world.json"));
            Throws<InvalidDataException>(()=>store.ImportWantedTurnIn(FixtureData.TurnIns(store.State),_turnIn),"no duplicate overwriting profile");
            Check(before==Snapshot(store.State)&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path,"business-world.json"))),"failed import atomic");
            Throws<IOException>(()=>{using var other=new BusinessStore(path);},"offline import exclusive owner");
        }
        Throws<InvalidDataException>(()=>{using var ignored=new DisposableServer(Server(path,turnIn:false));},"loadedprofile requires actual sources");
        await using var server=Server(path);await server.StartAsync();
        Throws<IOException>(()=>{using var other=new BusinessStore(path);},"live host prevents offline import");
        await using var client=await Login(server);var view=await Read(client);
        Check(view.State is not null&&!view.State.CanFinish&&view.State.Cash==1234567&&view.State.Reputation==7,"profile real state before completion");
        Check(view.State!.InventoryItems.Single().Particular==338&&view.State.CurrentWeight==1&&view.State.FreeCells==3,"held inventory actual imported record");
    }
    private async Task AuthorityChecks()
    {
        string path=await Seed("authority");await using var server=Server(path);await server.StartAsync();
        await using var anonymous=await TcpFixture.Connect(server.Port);
        Check((await anonymous.Call(WantedTurnInOp.StateRequest,new EmptyRequest())).Json<ActionResult>().Error=="authentication_required","anonymous denied");
        await using var a=await Login(server);await using var b=await Login(server,"turninqb",2);
        await Surrender(server,a);var sa=(await Read(a)).State!;var sb=(await Read(b)).State!;
        string before=Snapshot(server.Store.State);
        var cross=await Finish(b,Request(sa));Check(!cross.ScriptSucceeded&&before==Snapshot(server.Store.State),"foreignassignment cannot mutate");
        foreach(string payload in new[]{
            "{\"version\":1,\"requestId\":\"badnull\",\"assignmentId\":null,\"assignmentRevision\":1,\"revision\":1}",
            "{\"version\":1,\"requestId\":\"badquoted\",\"assignmentId\":\""+sa.AssignmentId+"\",\"assignmentRevision\":\""+sa.AssignmentRevision+"\",\"revision\":1}",
            "{\"version\":1,\"requestId\":\"badactor\",\"assignmentId\":\""+sa.AssignmentId+"\",\"assignmentRevision\":1,\"revision\":1,\"characterId\":2}",
            "{\"version\":1,\"requestId\":\"badreward\",\"assignmentId\":\""+sa.AssignmentId+"\",\"assignmentRevision\":1,\"revision\":1,\"cash\":9999999}"})
        {
            var response=await a.Raw(WantedTurnInOp.Finish,payload);Check(response.Opcode==Op.Result&&!response.Json<ActionResult>().Success,"malformed request rejected");
            Check(before==Snapshot(server.Store.State),"malformed has no effect");
        }
        Check((await Read(b)).State!.AssignmentId==sb.AssignmentId,"second profile ownership maintained");
    }
    private async Task UninitializedProfile()
    {
        string path=await Seed("absent-profile");
        using(var store=new BusinessStore(path)){store.State.WantedTurnIns.Remove(1);store.Save();}
        await using var server=Server(path);await server.StartAsync();await using var client=await Login(server);
        string before=Snapshot(server.Store.State);var result=await Read(client);
        Check(result.State is null&&!result.ScriptSucceeded&&result.Code=="wanted_turnin_state_unknown","no implicit profile or successful execution");
        Check(before==Snapshot(server.Store.State)&&result.Events.Count==0,"unknown read does not initialize values");
    }

    private async Task Success(int draw,int points)
    {
        string path=await Seed("success-"+draw,p=>p.Profiles[0].InitialTasks[1115]=points);
        string? final=null;
        await using(var server=Server(path))
        {
            int randomCalls=0;server.WantedTurnIn!.RandomForTest=(_,_)=>{randomCalls++;return draw;};await server.StartAsync();
            await using var client=await Login(server);await Surrender(server,client);
            var state=(await Read(client)).State!;Check(state.CanFinish,"known prerequisites admit handoff");
            var request=Request(state,"stable-finish");var result=await Finish(client,request);
            Check(result.ScriptSucceeded&&result.Saved&&result.Code.Length==0,"source turnin complete and saved");
            var done=result.State!;Check(done.Cash==1254567&&done.Reputation==17,"same actual wallet and reputation changed");
            Check(done.Tasks[1100]==0&&done.Tasks[0]==0&&done.Tasks[1108]==66817537&&done.Tasks[1115]==(points==0?229:330),"exact resets daily and binary64 final points");
            Check(done.InventoryItems.Count==1&&done.InventoryItems[0].Quantity==1&&done.InventoryItems[0].Particular==(draw==1?8:195),"weighted source item held warrant removed");
            Check(done.FreeCells==3&&done.CurrentWeight==0&&done.MaxWeight==101&&!done.CanFinish,"inventory true counts and no repeatfinish");
            Check(randomCalls==1,"exactly one source reward draw");
            string after=Snapshot(server.Store.State);var duplicate=await Finish(client,request);
            Check(Snapshot(result)==Snapshot(duplicate)&&after==Snapshot(server.Store.State)&&randomCalls==1,"same wire request cached without replay");
            var freshDuplicate=await Finish(client,request with{RequestId="fresh-duplicate"});
            Check(after==Snapshot(server.Store.State)&&randomCalls==1,"fresh stale request cannot duplicate reward");
            var business=(await client.Call(BusinessOp.StateRequest,new EmptyRequest())).Json<BusinessActorState>();
            Check(business.Cash==done.Cash&&business.Saved,"business reads same wallet");
            final=Snapshot((await Read(client)).State!);
        }
        await using(var server=Server(path))
        {
            server.WantedTurnIn!.RandomForTest=(_,_)=>throw new InvalidOperationException("reload_must_not_draw");await server.StartAsync();
            await using var client=await Login(server);Check(Snapshot((await Read(client)).State!)==final,"reopened snapshot exact authoritative state");
            var state=(await Read(client)).State!;await Finish(client,Request(state));
            Check(Snapshot((await Read(client)).State!)==final,"reopened completed receipt cannot replay");
        }
    }
    private async Task RoomFailure()
    {
        string path=await Seed("room-failure",p=>{var i=p.Profiles[0].Inventory;i.Width=1;i.Height=1;i.Grid=[1];});
        await using var server=Server(path);server.WantedTurnIn!.RandomForTest=(_,_)=>throw new InvalidOperationException("room failure must not draw");await server.StartAsync();
        await using var client=await Login(server);await Surrender(server,client);var result=await Finish(client,Request((await Read(client)).State!));
        Check(result.ScriptSucceeded&&result.Saved,"normal reward return0 does not stop source suffix");
        Check(result.State!.Cash==1234567&&result.State.Reputation==7&&result.State.InventoryItems.Count==0,"no reward and warrant still consumed by suffix");
        Check(result.State.Tasks[1100]==0&&result.State.Tasks[1108]==66817537&&result.State.Tasks[1115]==229,"source reset daily points after roomfailure");
    }
    private async Task UnknownBinding()
    {
        string path=await Seed("unknown",p=>p.Profiles[0].VerificationBinding=new(){Kind="unknown",TaskId=null,Observation="Source declaration not found; explicit unknown production prerequisite"});
        await using var server=Server(path);await server.StartAsync();await using var client=await Login(server);await Surrender(server,client);
        var before=Snapshot(server.Store.State);var state=(await Read(client)).State!;Check(!state.CanFinish,"unknown binding notavailable");
        var result=await Finish(client,Request(state));Check(!result.ScriptSucceeded&&before==Snapshot(server.Store.State),"unknown binding refuses before any reward");
    }
    private async Task Level100()
    {
        string path=await Seed("level100",p=>p.Profiles[0].InitialTasks[1110]=100);
        await using var server=Server(path);server.WantedTurnIn!.RandomForTest=(_,_)=>1;await server.StartAsync();await using var client=await Login(server);await Surrender(server,client);
        var result=await Finish(client,Request((await Read(client)).State!));Check(!result.ScriptSucceeded&&result.Saved,"source missing coefficient errors after savedprefix");
        Check(result.State!.Cash==1254567&&result.State.Reputation==17&&result.State.Tasks[1100]==0&&result.State.Tasks[1108]==66817537,"source earlierreward reset daily retained");
        Check(result.State.Tasks[1115]==0&&result.State.InventoryItems.Any(i=>i.Particular==338)&&result.State.InventoryItems.Any(i=>i.Particular==8),"pointwrite warrantdelete notinvented");
    }
    private async Task ReservationFailure()
    {
        string path=await Seed("reservation-failure");await using var server=Server(path);await server.StartAsync();await using var client=await Login(server);await Surrender(server,client);
        var state=(await Read(client)).State!;int draws=0;server.WantedTurnIn!.RandomForTest=(_,_)=>{draws++;return 1;};
        server.Store.BeforeReplace=()=>throw new IOException("injected reservation failure");
        try{var result=await Finish(client,Request(state));Check(!result.ScriptSucceeded&&!result.Saved&&draws==0,"failedreservation doesn'trunLua");Check(result.State!.Cash==state.Cash&&result.State.Reputation==state.Reputation,"no effects before durable entry");}
        finally{server.Store.BeforeReplace=null;}
        Check(!(await Read(client)).State!.CanFinish,"retry onlypersists blockedreservation");
    }
    private async Task CashFailure()
    {
        string path=await Seed("cash-failure");
        await using(var server=Server(path))
        {
            await server.StartAsync();await using var client=await Login(server);await Surrender(server,client);var state=(await Read(client)).State!;
            int draws=0;server.WantedTurnIn!.RandomForTest=(_,_)=>{draws++;return 1;};
            server.Store.BeforeReplace=()=>{if(server.Store.State.Gameplay.Actors[1].Economy!.Cash==1254567)throw new IOException("injected after actual cash prefix");};
            try{var result=await Finish(client,Request(state));Check(!result.ScriptSucceeded&&!result.Saved&&result.State!.Cash==1254567,"cash failure reports actual retainedprefix");Check(draws==0&&result.State!.Reputation==7,"stops before reputation and draw");
                var business=(await client.Call(BusinessOp.StateRequest,new EmptyRequest())).Json<BusinessActorState>();Check(business.Cash==1254567&&!business.Saved,"shared wallet dirty disclosed");}
            finally{server.Store.BeforeReplace=null;}
            var saved=await Read(client);Check(saved.Saved&&!saved.State!.CanFinish&&saved.State.Cash==1254567,"retry persists prefix only");
        }
        await using(var server=Server(path))
        {
            await server.StartAsync();await using var client=await Login(server);var state=(await Read(client)).State!;
            server.WantedTurnIn!.RandomForTest=(_,_)=>throw new InvalidOperationException("must not replay");await Finish(client,Request(state));
            Check((await Read(client)).State!.Cash==1254567,"reloadedreceipt no doublecredit");
        }
    }
    private async Task TicketExpiry()
    {
        string path=await Seed("expiry");var clock=new ManualClock();await using var server=Server(path,clock);await server.StartAsync();await using var client=await Login(server);await Surrender(server,client);
        var request=new EmptyRequest{RequestId="cached-state"};await client.Call(WantedTurnInOp.StateRequest,request);string before=Snapshot(server.Store.State);clock.Advance(TimeSpan.FromHours(2));
        var expired=(await client.Call(WantedTurnInOp.StateRequest,request)).Json<ActionResult>();
        Check(!expired.Success&&expired.Error=="session_expired_or_revoked"&&before==Snapshot(server.Store.State),"expired ticket rejects cached reply before replay");
    }
    private sealed class DisposableServer(BusinessServer server):IDisposable
    {public void Dispose()=>server.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
