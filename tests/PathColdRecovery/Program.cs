using System.Diagnostics;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("root maps report required");
await new Suite(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2])).Run();

internal sealed class Peer:IDisposable
{
    internal readonly GameConnection Connection=new();
    internal readonly List<Packet> Observed=[];
    internal PathMovementClientSession? Session;
    internal static async Task<Peer> Open(int port){var p=new Peer();if(!await p.Connection.ConnectAsync("127.0.0.1",port))throw new Exception("connect");return p;}
    internal void Drain()
    {
        while(Connection.Incoming.TryDequeue(out var packet))
        {
            Observed.Add(packet);
            if(packet.Opcode is >=PathMovementOp.Negotiate and <=PathMovementOp.HeartbeatAck)Session?.Receive(packet);
            else if(packet.Opcode==Op.Result)Session?.ReceiveFailure(packet.Json<ActionResult>());
        }
        Session?.Poll();
    }
    internal async Task Until(Func<bool> condition,string label)
    {var clock=Stopwatch.StartNew();while(clock.ElapsedMilliseconds<8000){Drain();if(condition())return;await Task.Delay(5);}throw new Exception("timeout "+label);}
    internal async Task<Packet> Call(ushort op,Versioned value)
    {
        string id=Guid.NewGuid().ToString("N");value=value with{RequestId=id};await Connection.SendAsync(op,value);
        Packet? result=null;await Until(()=>{result=Observed.FirstOrDefault(p=>p.Json<Versioned>().RequestId==id);return result is not null;},"reply "+op);return result!;
    }
    public void Dispose()=>Connection.Dispose();
}
internal sealed partial class Suite(string root,string maps,string report)
{
    private int checks;private readonly List<string> failures=[];private readonly List<object> scenarios=[];
    private void Require(bool value,string label){checks++;if(!value)throw new Exception("infrastructure "+label);}
    private void Expect(bool value,string label){checks++;if(!value)failures.Add(label);}
    private async Task Gate(AdventureFixture f,Peer control,Action action)
    {
        Exception? fault=null;f.Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping)return;f.Host.BeforeHandle=null;try{action();}catch(Exception e){fault=e;}};
        Require((await control.Call(Op.Ping,new EmptyRequest())).Opcode==Op.Pong,"gate_ping");if(fault is not null)throw fault;
    }
    private void Fault(AdventureFixture f)
    {
        var store=f.Host.Store;var proposed=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json),BusinessStore.Json)!;
        bool injected=false;store.AfterWholeTransitionReplace=()=>{injected=true;throw new IOException("combined_path_whole_replace_fault");};
        try{store.WritePreparedWholeTransition(proposed,PreparedWholeTransition.Fingerprint(store.State));}
        catch(IOException){}finally{store.AfterWholeTransitionReplace=null;}
        Require(injected&&store.WholeTransitionUnpublished,"real_replace_publication_fault");
    }
    internal async Task Run()
    {
        Guards();
        foreach(string name in new[]{"negotiate","intent","heartbeat","heartbeat-after-ack","queued-before-write","queued-after-check","within-command"})await Case(name);
        File.WriteAllText(report,JsonSerializer.Serialize(new{passed=failures.Count==0,checks,failures,scenarios,
            transport="actual production GameConnection + combined Host gate v2/Atomic v2 + new ordinary character",
            injection="actual durable replacement with identical valid snapshot, then explicit publication failure; no earned reward fabricated",
            scope="path explicitly enabled only in test fixture; real cold Host reconnect; no production default or registered quest283 activation"},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine(File.ReadAllText(report));if(failures.Count>0)Environment.ExitCode=1;
    }
    private async Task Case(string name)
    {
        string save=Path.Combine(Path.GetTempPath(),"path-cold-"+Guid.NewGuid().ToString("N"));
        var fixture=new AdventureFixture(root,maps,save,pathEnabled:true);await fixture.Host.StartAsync();
        var auth=AdventureFixture.Credentials();uint character;long now=0;
        using var document=JsonDocument.Parse(NavigationMesh.DecodePayload(File.ReadAllBytes(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")),true));
        var mesh=NavigationMesh.FromJson(document.RootElement.GetProperty("navigation"));string semantics=NavigationSemantics.Describe(document.RootElement);
        string recovery,reason;int sentBefore, sentAfter;bool consumedFatal;
        using(var peer=await Peer.Open(fixture.Host.Port))using(var control=await Peer.Open(fixture.Host.Port))
        {
            Require((await peer.Call(Op.AuthRegister,auth)).Json<AuthResult>().Success,"register");
            Require((await control.Call(Op.AuthLogin,auth)).Json<AuthResult>().Success,"control_login");
            var created=(await peer.Call(AdventureOp.Create,AdventureFixture.Intent())).Json<AdventureCreateResult>();Require(created.Accepted,"create");character=created.CharacterId;
            Require((await peer.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character})).Json<ActionResult>().Success,"select");
            var seed=(await peer.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>().State!;
            var sent=new List<PathWireMessage>();
            var session=new PathMovementClientSession(mesh,semantics,m=>{sent.Add(m);_ = peer.Connection.SendPathAsync(m);},()=>now,true);peer.Session=session;
            if(name=="negotiate")await Gate(fixture,control,()=>Fault(fixture));
            Require(session.Begin(seed),"begin");
            if(name!="negotiate")await peer.Until(()=>session.Phase==PathClientPhase.Active,"negotiated");
            var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            if(name.StartsWith("queued",StringComparison.Ordinal))
            {
                async Task Pause(ushort op,CancellationToken ct){if(op!=PathMovementOp.Accepted)return;paused.TrySetResult();await release.Task.WaitAsync(ct);}
                if(name=="queued-before-write")fixture.Host.BeforeOutboundWriteForTest=Pause;else fixture.Host.AfterOutboundCheckForTest=Pause;
                Require(session.Click(new(){X=AdventureFixture.Target("li-feng-shou").X,Z=AdventureFixture.Target("li-feng-shou").Z}),"queue_intent");
                await paused.Task.WaitAsync(TimeSpan.FromSeconds(8));session.Step(.1,1);
                await Gate(fixture,control,()=>Fault(fixture));release.TrySetResult();
                Require((await peer.Call(Op.Ping,new EmptyRequest())).Opcode==Op.Pong,"queue_drained");
                Require(!peer.Observed.Any(p=>p.Opcode==PathMovementOp.Accepted),"queued_acceptance_suppressed");
                fixture.Host.BeforeOutboundWriteForTest=null;fixture.Host.AfterOutboundCheckForTest=null;
            }
            else if(name=="within-command")
            {
                await Gate(fixture,control,()=>fixture.Host.AfterPathCommandForTest=()=>{fixture.Host.AfterPathCommandForTest=null;Fault(fixture);});
                Require(session.Click(new(){X=AdventureFixture.Target("li-feng-shou").X,Z=AdventureFixture.Target("li-feng-shou").Z}),"within_command_intent");
            }
            else if(name!="negotiate")
            {
                if(name=="heartbeat-after-ack")
                {
                    now=1000;session.Poll();var previous=(PathHeartbeat)sent[^1];
                    await peer.Until(()=>peer.Observed.Any(p=>p.Opcode==PathMovementOp.HeartbeatAck&&p.Json<Versioned>().RequestId==previous.RequestId),"successful_pre_fault_heartbeat_ack");
                    Require(session.LastServerSequence>0&&session.Phase==PathClientPhase.Active,"acked_heartbeat_remains_live_before_real_fault");
                }
                await Gate(fixture,control,()=>Fault(fixture));
                if(name=="intent")Require(session.Click(new(){X=AdventureFixture.Target("li-feng-shou").X,Z=AdventureFixture.Target("li-feng-shou").Z}),"faulted_intent");
            }
            sentBefore=sent.Count;
            if(name.StartsWith("heartbeat",StringComparison.Ordinal)||name.StartsWith("queued",StringComparison.Ordinal))
            {
                string? priorId=sent.LastOrDefault(m=>m is PathHeartbeat)?.RequestId;
                now+=1000;session.Poll();var next=(PathHeartbeat)sent[^1];
                Require(next.RequestId!=priorId,"next_one_second_poll_uses_fresh_heartbeat_id");
            }
            await peer.Until(()=>peer.Observed.Any(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().Error=="business_cold_reload_required"),"real_global_cold_reply");
            var failure=peer.Observed.Last(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().Error=="business_cold_reload_required").Json<ActionResult>();
            // Receive was already performed by the actual client drain seam.
            recovery=session.Recovery.ToString();reason=session.Reason;consumedFatal=session.Recovery==PathClientRecovery.ConnectionRequired;
            Expect(consumedFatal,name+": explicit global cold barrier becomes ConnectionRequired");
            Require(fixture.Host.UnpublishedRecoveryRequired,"sticky_global_gate");
            var position=session.Position;now+=1100;session.Step(.1,2);sentAfter=sent.Count;
            Expect(session.Position==position&&!session.WantsLocomotion,name+": fatal stops prediction");
            Expect(sentAfter==sent.Count&&sentAfter<=sentBefore+1,name+": no further heartbeat resend after fatal");
            using(var newcomer=await Peer.Open(fixture.Host.Port))
            {var denied=await newcomer.Call(Op.AuthLogin,auth);Require(denied.Opcode==Op.Result&&denied.Json<ActionResult>().Error=="business_cold_reload_required","same_faulted_host_new_socket_cannot_login");}
            Require((await peer.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"safe_leave");
            Require((await peer.Call(Op.Logout,new EmptyRequest())).Json<ActionResult>().Success,"safe_logout");
            Expect(!session.Begin(seed),name+": old socket authority cannot unlock fatal");
            Require(!peer.Observed.Any(p=>p.Opcode is PathMovementOp.Accepted or PathMovementOp.Correction or PathMovementOp.Stopped),"no_post_fault_path_authority");
        }
        bool refused=false;try{await fixture.Host.DisposeAsync();}catch(Exception e)when(e.ToString().Contains("unpublished_snapshot",StringComparison.Ordinal)){refused=true;}
        Require(refused,"old_host_shutdown_refuses_checkpoint");
        var cold=new AdventureFixture(root,maps,save,pathEnabled:true);await cold.Host.StartAsync();
        using(var peer=await Peer.Open(cold.Host.Port))
        {
            Require((await peer.Call(Op.AuthLogin,auth)).Json<AuthResult>().Success,"cold_login");
            Require((await peer.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character})).Json<ActionResult>().Success,"cold_select");
            var fresh=(await peer.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>().State!;
            var session=new PathMovementClientSession(mesh,semantics,m=>{_=peer.Connection.SendPathAsync(m);},()=>now,true);peer.Session=session;
            Require(session.Begin(fresh),"cold_new_session_begin");await peer.Until(()=>session.Phase==PathClientPhase.Active,"cold_new_session_active");
            Require(!cold.Host.UnpublishedRecoveryRequired,"only_cold_loaded_host_restores_path");
        }
        await cold.Host.DisposeAsync();Directory.Delete(save,true);
        scenarios.Add(new{name,recovery,reason,consumedFatal,sentBefore,sentAfter,coldReconnect=true});Console.WriteLine("COMPLETE "+name+" recovery="+recovery);
    }
}
