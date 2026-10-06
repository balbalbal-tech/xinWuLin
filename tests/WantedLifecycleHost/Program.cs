using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if(args is ["--serve",..]){await LifecycleServeFixture.Run(args[1..]);return;}
if(args.Length!=4)throw new ArgumentException("npc-data maps-pak lifecycle-data fresh-report-output");
await new LifecycleHostSuite(args).Run();

internal sealed partial class LifecycleHostSuite
{
    private readonly string _data,_maps,_root,_output;
    private readonly string _fixtures=Path.Combine(Path.GetTempPath(),"wanted-lifecycle-host-"+Guid.NewGuid().ToString("N"));
    private readonly string _password=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    private readonly List<string> _passed=[];
    private int _assertions;
    internal LifecycleHostSuite(string[] args)
    {
        _data=Path.GetFullPath(args[0]);_maps=Path.GetFullPath(args[1]);_root=Path.GetFullPath(args[2]);_output=Path.GetFullPath(args[3]);
        if(Directory.Exists(_output))throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_output);Directory.CreateDirectory(_fixtures);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(_fixtures,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
    }
    internal async Task Run()
    {
        try
        {
            await Test("explicit-player-import-without-assignment-or-triggers",ImportAndUnknown);
            await Test("real-auth-owned-menu-and-strict-wire-boundaries",Authority);
            await Test("source-acceptance-four-draws-warrant-and-durable-resources",Acceptance);
            await Test("source-cancel-and-new-acceptance-without-replay",Cancellation);
            await Test("actual-background-timeout-push-and-once-only-penalty",Expiry);
            await Test("offline-wall-time-catchup-after-process-reopen",OfflineExpiry);
            await Test("authoritative-held-world-entry-stops-at-real-spawn-boundary",Arrival);
            await Test("arrival-write-failure-retains-real-transition-and-retries-once",ArrivalWriteFailure);
            await Test("arrival-pre-store-failure-captured-and-dispatched-by-real-ticker",ArrivalBeforeStoreFailure);
            await Test("arrival-budget-refusal-survives-departure-and-reopen",ArrivalBlockedReopenAway);
            await Test("arrival-failed-dispatch-reservation-keeps-safe-nonreplayed-prefix",ArrivalReservationFailure);
            await Test("expiry-preempts-queued-arrival-without-late-spawn-attempt",ArrivalExpiryBeforeReplay);
            await Test("arrival-receipt-schema-negatives-preserve-canonical-state",ArrivalReceiptValidation);
            await Test("existing-target-map-residence-is-not-an-arrival",ArrivalNoTransition);
            await Test("archive-failure-before-movement-never-fabricates-arrival",ArrivalBeforeMovementFailure);
            await Test("expired-ticket-never-receives-new-pushed-state",ExpiredTicket);
            await Test("unexpected-ticker-fault-observable-and-all-owners-released",TickerFault);
            await Test("save-failure-retains-real-prefix-and-allows-fresh-acceptance",SaveFailure);
            await Test("shared-snapshot-admission-protects-two-real-timeout-owners",SharedSnapshotCapacity);
            await Test("required-history-archive-restores-protected-shared-headroom",SharedCapacityArchiveRecovery);
            await Test("shared-capacity-rejects-growth-and-preserves-staged-import-auth-legacy-state",SharedCapacityMutationChecks);
            var report=new{scenarios=_passed.Count,assertions=_assertions,passed=_passed,
                transport="Actual authenticated loopback TCP and real BusinessServer scheduler; no client clock/map/task injection",
                sourceCommit=WantedLifecycleSource.Commit,
                fixture="Explicit isolated player-state initialization only; no target assignment or trigger resources imported",
                boundaries=new[]{"NEW1800 wall-second scheduler continues offline","No original world NPC or combat created","Region observation follows trusted actual held-world position change","No original UI rendering or manual mouse acceptance","No credentials, tokens or private saves exported"}};
            string json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(_output,"report.json"),json);Console.WriteLine(json);
        }
        finally{Directory.Delete(_fixtures,true);}
    }
    private void Check(bool value,string text){_assertions++;if(!value)throw new InvalidOperationException("lifecycle_host_assertion:"+text);}
    private void Throws<T>(Action action,string text)where T:Exception{try{action();}catch(T){_assertions++;return;}throw new InvalidOperationException("missing_rejection:"+text);}
    private async Task Test(string text,Func<Task> action){await action();_passed.Add(text);Console.WriteLine("PASS "+text);}
    private static string Snapshot(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
    private BusinessServer Server(string path,ManualClock? clock=null,bool enabled=true)=>new(new(_data,path,_maps,0,WantedLifecycleRoot:enabled?_root:null),clock??new ManualClock());
    private async Task<string> Seed(string label,Action<TrustedWantedLifecycleImport>? change=null)
    {
        string path=Path.Combine(_fixtures,label);
        await using(var registration=Server(path,enabled:false))
        {
            await registration.StartAsync();await using var client=await TcpFixture.Connect(registration.Port);
            foreach(string name in new[]{"lifecycleqa","lifecycleqb"})Check((await client.Call(Op.AuthRegister,new AuthRequest{Username=name,Password=_password})).Json<AuthResult>().Success,"actual registration");
        }
        using(var store=new BusinessStore(path))
        {
            store.Import(FixtureData.Characters());var input=FixtureData.Profiles();change?.Invoke(input);store.ImportWantedLifecycle(input,_root);
            Check(store.State.Wanted.Count==0&&store.State.WantedTurnIns.Count==0,"no legacy target/assignment imported");
        }
        return path;
    }
    private async Task<TcpFixture> Login(BusinessServer server,string name="lifecycleqa",uint id=1)
    {
        var client=await TcpFixture.Connect(server.Port);
        Check((await client.Call(Op.AuthLogin,new AuthRequest{Username=name,Password=_password})).Json<AuthResult>().Success,"real local login");
        Check((await client.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"own selected character");
        return client;
    }
    private static async Task<WantedLifecycleReply> State(TcpFixture client)=>(await client.Call(WantedLifecycleOp.StateRequest,new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>();
    private async Task<WantedLifecycleReply> Open(TcpFixture client)
    {
        var state=(await State(client)).State!;
        var reply=(await client.Call(WantedLifecycleOp.Open,new WantedLifecycleOpenRequest{ProfileGeneration=state.ProfileGeneration,Revision=state.Revision})).Json<WantedLifecycleReply>();
        Check(reply.ScriptSucceeded&&reply.Saved&&reply.Dialogue is not null,"source officer menu");return reply;
    }
    private static WantedLifecycleChooseRequest Choice(WantedLifecycleReply menu,Func<BusinessOption,bool> select,string id="")=>new()
    {
        RequestId=id,ProfileGeneration=menu.ProfileGeneration,Revision=menu.Revision,Session=menu.Dialogue!.Session,
        DialogueRevision=menu.Dialogue.Revision,Option=menu.Dialogue.Options.Single(select).Token
    };
    private static async Task<WantedLifecycleReply> Choose(TcpFixture client,WantedLifecycleChooseRequest request)=>(await client.Call(WantedLifecycleOp.Choose,request)).Json<WantedLifecycleReply>();
    private async Task<WantedLifecycleReply> Accept(TcpFixture client)
    {
        var menu=await Open(client);Check(menu.Dialogue!.Options.Count>=1,"accept option present");
        var first=menu.Dialogue.Options[0];var accepted=await Choose(client,Choice(menu,x=>x.Token==first.Token));
        Check(accepted.ScriptSucceeded&&accepted.Saved&&accepted.State!.Tasks[1100]==1,"actual acceptance completed");return accepted;
    }
    private async Task<WantedLifecycleReply> Cancel(TcpFixture client)
    {
        var menu=await Open(client);var confirm=await Choose(client,Choice(menu,x=>x.Text=="我不杀了"));
        Check(confirm.ScriptSucceeded&&confirm.Dialogue is not null,"source cancellation confirmation");
        return await Choose(client,Choice(confirm,x=>x.Text.StartsWith("我就不杀",StringComparison.Ordinal)));
    }
    private static async Task Until(Func<bool> condition,string label)
    {
        var end=DateTimeOffset.UtcNow.AddSeconds(8);while(!condition()){if(DateTimeOffset.UtcNow>=end)throw new TimeoutException(label);await Task.Delay(20);}
    }
    private async Task ImportAndUnknown()
    {
        string path=await Seed("imports");
        using(var store=new BusinessStore(path))
        {
            var state=store.State;Check(state.WantedLifecycles.Values.All(p=>p.Timer500 is null&&p.Region600 is null&&p.Selection is null),"import contains no fabricated resources");
            string before=Snapshot(state);byte[] disk=File.ReadAllBytes(Path.Combine(path,"business-world.json"));
            Throws<InvalidDataException>(()=>store.ImportWantedLifecycle(FixtureData.Profiles(),_root),"cannot overwrite actual canonical player state");
            Check(before==Snapshot(store.State)&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path,"business-world.json"))),"failed import atomic");
            state.WantedLifecycles.Remove(2);store.Save();
        }
        Throws<InvalidDataException>(()=>{using var ignored=new DisposableServer(Server(path,enabled:false));},"loaded lifecycle requires explicit sources");
        await using var server=Server(path);await server.StartAsync();Throws<IOException>(()=>{using var second=new BusinessStore(path);},"live owner excludes offline writes");
        await using var a=await Login(server);var known=await State(a);Check(known.State is not null&&known.State.CanOpen&&!known.ScriptSucceeded,"fresh profile no invented prior execution");
        await using var b=await Login(server,"lifecycleqb",2);var absent=await State(b);Check(absent.State is null&&!absent.ScriptSucceeded&&absent.Code.Contains("unknown",StringComparison.Ordinal),"missing profile remains unknown");
    }
    private async Task Authority()
    {
        string path=await Seed("authority");await using var server=Server(path);await server.StartAsync();
        await using var anon=await TcpFixture.Connect(server.Port);Check((await anon.Call(WantedLifecycleOp.StateRequest,new WantedLifecycleStateRequest())).Json<ActionResult>().Error=="authentication_required","anonymous denied");
        await using var a=await Login(server);await using var b=await Login(server,"lifecycleqb",2);var menu=await Open(a);var first=menu.Dialogue!.Options[0];var req=Choice(menu,x=>x.Token==first.Token);
        string before=Snapshot(server.Store.State);var foreign=await Choose(b,req);Check(!foreign.ScriptSucceeded&&before==Snapshot(server.Store.State),"foreign menu cannot mutate either player");
        foreach(string body in new[]{
            "{\"version\":1,\"requestId\":\"badnull\",\"profileGeneration\":1,\"revision\":2,\"session\":null,\"dialogueRevision\":1,\"option\":null}",
            "{\"version\":1,\"requestId\":\"badquoted\",\"profileGeneration\":\"1\",\"revision\":2}",
            "{\"version\":1,\"requestId\":\"badactor\",\"profileGeneration\":1,\"revision\":2,\"characterId\":2}",
            "{\"version\":1,\"requestId\":\"badclock\",\"profileGeneration\":1,\"revision\":2,\"clock\":1800,\"map\":204}"})
        {
            var response=await a.Raw(WantedLifecycleOp.Choose,body);Check((response.Opcode==Op.Result&&!response.Json<ActionResult>().Success)||(response.Opcode==WantedLifecycleOp.Reply&&!response.Json<WantedLifecycleReply>().ScriptSucceeded&&response.Json<WantedLifecycleReply>().Code=="wanted_lifecycle_request_malformed"),"malformed or unknown fields rejected");
            Check(before==Snapshot(server.Store.State),"invalid request has no effects");
        }
        Check((await a.Call(WantedLifecycleOp.Changed,new EmptyRequest())).Json<ActionResult>().Error=="operation_unavailable_in_business_profile","client cannot dispatch server push");
    }
    private async Task Acceptance()
    {
        string path=await Seed("acceptance");string? retained=null;
        await using(var server=Server(path))
        {
            var draws=new List<(int,int)>();server.WantedLifecycle!.RandomForTest=(lo,hi)=>{draws.Add((lo,hi));return lo;};await server.StartAsync();await using var client=await Login(server);
            var menu=await Open(client);var req=Choice(menu,x=>x.Token==menu.Dialogue!.Options[0].Token,"stable-accept");var accepted=await Choose(client,req);var state=accepted.State!;
            Check(accepted.ScriptSucceeded&&accepted.Saved&&state.Tasks[1100]==1&&state.Stage=="waiting-arrival","actual source acceptance stage");
            Check(draws.SequenceEqual(new[]{(3,102),(3,102),(1,4),(1,329)}),"exact four source draws/order/bounds");
            Check(state.Cash==1234567&&state.Reputation==7&&state.Tasks[1110]==86&&state.Tasks[1105]==0,"no fee or fabricated target index");
            Check(state.Selection is{Map:204,PositionId:1001,KillerId:1036}&&state.Tasks[1101]==1001,"source selected data and PosID task");
            Check(state.Timer500 is{CustomId:500,TriggerId:400,State:"running"}&&state.Region600 is{CustomId:600,State:"registered"},"real owned resources allocated");
            Check(state.Timer500!.DeadlineUtc-state.Timer500.StartedAtUtc==TimeSpan.FromSeconds(1800),"explicit actual wall-time deadline");
            Check(state.InventoryItems.Single() is{Genre:2,Detail:0,Particular:338,Quantity:1}&&state.CurrentWeight==1&&state.FreeCells==3,"actual source warrant allocated");
            string before=Snapshot(server.Store.State);Check(Snapshot(await Choose(client,req))==Snapshot(accepted),"wire duplicate returns same receipt");
            await Choose(client,req with{RequestId="fresh-old-choice"});Check(before==Snapshot(server.Store.State)&&draws.Count==4,"old accepted revision cannot redraw");
            retained=Snapshot((await State(client)).State!);
        }
        await using(var server=Server(path))
        {
            server.WantedLifecycle!.RandomForTest=(_,_)=>throw new InvalidOperationException("reload must not redraw");await server.StartAsync();await using var client=await Login(server);
            Check(Snapshot((await State(client)).State!)==retained,"selection/resources/warrant survive reopen");
        }
    }
    private async Task Cancellation()
    {
        string path=await Seed("cancel");var clock=new ManualClock();await using var server=Server(path,clock);server.WantedLifecycle!.RandomForTest=(lo,_)=>lo;await server.StartAsync();await using var client=await Login(server);
        await Accept(client);var cancelled=await Cancel(client);var state=cancelled.State!;
        Check(cancelled.ScriptSucceeded&&cancelled.Saved&&state.Stage=="cancelled"&&state.Tasks[1100]==0&&state.Tasks[1107]==0,"source cancellation complete");
        Check(state.Reputation==5&&state.Cash==1234567&&state.InventoryItems.Count==0&&state.Timer500!.State=="cancelled"&&state.Region600!.State=="cancelled","punishment/item/resources real effects");
        Check(state.Tasks[1108]==261006*256,"cancellation does not increase completed daily counter");
        clock.Advance(TimeSpan.FromSeconds(2));var second=await Accept(client);Check(second.State!.Timer500!.Handle>state.Timer500!.Handle,"fresh quest allocates new real handles");
        await Cancel(client);Check((await State(client)).State!.Reputation==3,"fresh cancellation one more source penalty");
    }
    private async Task Expiry()
    {
        string path=await Seed("expiry");var clock=new ManualClock();await using var server=Server(path,clock);server.WantedLifecycle!.RandomForTest=(lo,_)=>lo;await server.StartAsync();await using var client=await Login(server);var accepted=await Accept(client);
        clock.Advance(TimeSpan.FromSeconds(1801));var push=(await client.WaitFor(WantedLifecycleOp.Changed)).Json<WantedLifecycleReply>();
        Check(push.RequestId==""&&push.RequestOpcode==WantedLifecycleOp.Changed&&push.Revision>accepted.Revision&&push.CharacterId==1,"actual scheduler owns typed changed push");
        Check(push.ScriptSucceeded&&push.Saved&&push.State!.Stage=="expired"&&push.State.Tasks[1100]==0&&push.State.Reputation==5&&push.State.InventoryItems.Count==0,"real timeout source applied");
        string before=Snapshot(server.Store.State);await Task.Delay(1200);Check(before==Snapshot(server.Store.State),"fired timer not dispatched twice");
    }
    private async Task OfflineExpiry()
    {
        string path=await Seed("offline");var clock=new ManualClock();
        await using(var server=Server(path,clock)){server.WantedLifecycle!.RandomForTest=(lo,_)=>lo;await server.StartAsync();await using var client=await Login(server);await Accept(client);await client.Call(Op.Logout,new EmptyRequest());}
        clock.Advance(TimeSpan.FromSeconds(1801));
        await using(var server=Server(path,clock))
        {
            await server.StartAsync();await Until(()=>server.WantedLifecycle!.State(1).State!.Stage=="expired","offline scheduler catchup");
            await using var client=await Login(server);var restored=await State(client);Check(restored.State!.Reputation==5&&restored.State.Tasks[1100]==0&&restored.State.InventoryItems.Count==0,"offline expiry persisted without selected peer");
        }
        using var store=new BusinessStore(path);Check(store.State.WantedLifecycles[1].Reputation==5,"exactly one offline penalty on disk");
    }
    private async Task Arrival()
    {
        string path=await Seed("arrival");await using(var server=Server(path))
        {
            server.WantedLifecycle!.RandomForTest=(lo,_)=>lo;await server.StartAsync();await using var client=await Login(server);var accepted=await Accept(client);var selection=accepted.State!.Selection!;
            var moved=server.SetPositionFromServer(1,selection.Map,selection.RawWorldX,selection.RawWorldY);Check(moved.ScriptSucceeded&&moved.Saved,"trusted update applies actual held-world membership");
            var push=(await client.WaitFor(WantedLifecycleOp.Changed)).Json<WantedLifecycleReply>();
            Check(!push.ScriptSucceeded&&push.State!.Stage=="spawn-unsupported"&&push.State.Tasks[1105]==0,"real CreateNpc boundary returns no invented index");
            Check(server.Store.State.Gameplay.Actors[1].Map==204&&server.Npc.WorldMemberships().Single(w=>w.Map==204).Actors.Contains(1),"actual actor and held index agree");
            long revision=push.Revision;server.SetPositionFromServer(1,204,selection.RawWorldX+1,selection.RawWorldY);
            Check((await State(client)).Revision==revision,"same-world position change cannot redispatch region");
            var cancelled=await Cancel(client);Check(cancelled.ScriptSucceeded&&cancelled.State!.Stage=="cancelled","cancel remains usable after unsupported spawn");
        }
        using(var worlds=TransferWorldCatalog.Load(_maps,WantedLifecycleWorlds.Resolve(_root)))
        using(var store=new BusinessStore(path,worlds.Snapshot().Select(w=>w.Map).ToHashSet()))Check(store.State.Gameplay.Actors[1].Map==204,"source world state reopen requires held profile");
        Throws<InvalidDataException>(()=>{using var old=new BusinessStore(path);},"default four-world mode not silently broadened");
    }
    private async Task ExpiredTicket()
    {
        string path=await Seed("ticket");var clock=new ManualClock();await using var server=Server(path,clock);server.WantedLifecycle!.RandomForTest=(lo,_)=>lo;await server.StartAsync();await using var client=await Login(server);await Accept(client);
        clock.Advance(TimeSpan.FromHours(2));await Until(()=>server.WantedLifecycle!.State(1).State!.Stage=="expired","ticket expiry timer");
        await client.Call(Op.Ping,new EmptyRequest());Check(!client.Observed.Any(p=>p.Opcode==WantedLifecycleOp.Changed),"expired identity receives no new push");
        var denied=(await client.Call(WantedLifecycleOp.StateRequest,new WantedLifecycleStateRequest())).Json<ActionResult>();Check(!denied.Success&&denied.Error is "authentication_required" or "session_expired_or_revoked","expired owner cannot read state");
    }
    private async Task TickerFault()
    {
        string path=await Seed("ticker-fault");var server=Server(path);await server.StartAsync();await using var client=await Login(server);
        server.BeforeLifecycleTick=()=>throw new ArithmeticException("isolated lifecycle ticker fault");
        try{await server.WaitForBackgroundExit().WaitAsync(TimeSpan.FromSeconds(8));throw new InvalidOperationException("missing ticker fault");}catch(ArithmeticException){_assertions++;}
        try{await server.DisposeAsync();throw new InvalidOperationException("missing observable shutdown fault");}catch(ArithmeticException){_assertions++;}
        using var reopened=new BusinessStore(path);Check(reopened.State.Characters.Count==2,"fault still releases snapshot owner");
    }
    private async Task SaveFailure()
    {
        string path=await Seed("save-failure");await using var server=Server(path);await server.StartAsync();await using var client=await Login(server);var menu=await Open(client);
        int draws=0;server.WantedLifecycle!.RandomForTest=(lo,_)=>{draws++;return lo;};server.Store.BeforeReplace=()=>throw new IOException("isolated reservation failure");
        try{var result=await Choose(client,Choice(menu,x=>x.Token==menu.Dialogue!.Options[0].Token));Check(!result.ScriptSucceeded&&!result.Saved&&draws==0&&result.State!.Tasks[1100]==0,"failed reservation has no source acceptance effects");}
        finally{server.Store.BeforeReplace=null;}
        var recovered=await State(client);Check(recovered.Saved&&recovered.State!.CanOpen,"retained pre-active prefix can recover after storage returns");
        var accepted=await Accept(client);Check(accepted.ScriptSucceeded&&draws==4,"explicit fresh menu progresses without replaying failed request");
    }
    private sealed class DisposableServer(BusinessServer server):IDisposable{public void Dispose()=>server.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
