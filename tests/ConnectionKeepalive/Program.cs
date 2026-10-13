using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;

if (args.Length is not (3 or 4)) throw new ArgumentException("SOURCE_ROOT MAPS_PACKAGE FRESH_OUTPUT_DIRECTORY [serve]");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
var checks=new List<string>();bool passed=false;string? failure=null;
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);Console.WriteLine("PASS CONNECTION_KEEPALIVE "+label);}
Packet Reply(EmptyRequest request,bool success=true,string error="",ushort opcode=Op.Pong)=>new(opcode,WireJson.Encode(new ActionResult{RequestId=request.RequestId,RequestOpcode=Op.Ping,Success=success,Error=error}));
try
{
    var owner=new ConnectionKeepalive();
    Check(owner.Update(0,1,1,false) is null&&owner.Pending is null,"disconnected_no_ping");
    Check(owner.Update(0,1,1,true) is null&&owner.Update(999,1,1,true) is null,"connected_waits_one_second");
    var first=owner.Update(1000,1,1,true)!;
    Check(first.RequestId.Length==32&&owner.Update(5999,1,1,true) is null&&owner.SentCount==1,"one_inflight_before_timeout");
    Check(!owner.Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId="business",RequestOpcode=Op.CharacterSelect,Success=true})),2000,1,1)&&owner.Pending==first,"business_reply_cannot_ack_ping");
    Check(owner.Handle(Reply(first with{RequestId=new string('f',32)}),2000,1,1)&&owner.Pending==first,"wrong_id_pong_cannot_ack");
    Check(owner.Handle(new(Op.Pong,System.Text.Encoding.UTF8.GetBytes("{\"version\":1,\"version\":1}")),2000,1,1)&&owner.Pending==first,"malformed_pong_cannot_ack");
    var retry=owner.Update(6000,1,1,true);
    Check(ReferenceEquals(retry,first)&&owner.Attempts==2&&owner.SentCount==2,"one_identical_retry_after_five_seconds");
    Check(owner.Update(10999,1,1,true) is null&&owner.Update(11000,1,1,true) is null&&owner.Failure=="keepalive_ack_timeout","bounded_ten_second_failure");
    owner.Retire();owner.Update(20000,2,2,true);var second=owner.Update(21000,2,2,true)!;
    owner.Handle(Reply(first),21001,2,2);Check(owner.Pending==second,"old_request_does_not_ack_new_connection");
    owner.Handle(Reply(second),21002,1,2);Check(owner.Pending==second,"old_connection_generation_does_not_ack");
    owner.Handle(Reply(second),21003,2,1);Check(owner.Pending==second,"old_auth_generation_does_not_ack");
    owner.Handle(Reply(second),21020,2,2);Check(owner.Pending is null&&owner.AckCount==1&&owner.LastRttMs==20,"matching_pong_records_rtt");
    owner.Update(22000,2,2,true);var authOld=owner.Pending!;owner.Update(22001,2,3,true);
    Check(owner.Pending is null&&owner.LastRttMs==-1,"auth_change_retires_old_pending");
    owner.Update(23001,2,3,true);owner.Handle(Reply(authOld),23002,2,3);Check(owner.Pending is not null,"old_auth_pong_ignored_after_rebind");
    owner.Handle(Reply(owner.Pending!,false,"session_expired_or_revoked",Op.Result),23003,2,3);
    Check(owner.Failure=="keepalive_session_expired_or_revoked","correlated_1009_expired_ticket_fails_immediately");
    owner.Retire();owner.Update(0,1,1,true);var late=owner.Update(1000,1,1,true)!;owner.Update(6000,1,1,true);owner.Handle(Reply(late),6002,1,1);
    Check(owner.Pending is null&&owner.LastRttMs==-1&&owner.AckCount==1,"retry_ack_is_valid_without_ambiguous_rtt");
    owner.Retire();owner.Update(0,1,1,true);owner.Update(1000,1,1,true);owner.Update(30000,1,1,true);
    Check(owner.Failure=="keepalive_ack_timeout"&&owner.SentCount==1,"late_scheduler_does_not_extend_deadline_or_burst_retry");

    owner.Retire();owner.Update(0,1,1,true);var strict=owner.Update(1000,1,1,true)!;
    string valid=System.Text.Encoding.UTF8.GetString(WireJson.Encode(new ActionResult{RequestId=strict.RequestId,RequestOpcode=Op.Ping,Success=true}));
    foreach(string malformed in new[]{valid.Replace("\"version\":1","\"version\":2"),valid.Replace("\"success\":true","\"success\":\"true\""),valid.Replace("\"error\":\"\"","\"error\":null"),valid[..^1]+",\"extra\":1}",valid[..^1]+",\"requestId\":\""+strict.RequestId+"\"}"})
    {
        owner.Handle(new(Op.Pong,System.Text.Encoding.UTF8.GetBytes(malformed)),1001,1,1);
        Check(owner.Pending==strict&&owner.AckCount==0,"strict_pong_shape_"+checks.Count);
    }
    Check(!owner.Handle(Reply(strict,opcode:Op.Result),1002,1,1)&&owner.Pending==strict,"success_1009_is_not_pong");
    owner.Handle(Reply(strict),1003,1,1);Check(owner.AckCount==1,"same_owner_pong_after_auth_reply_is_only_liveness");
    owner.Update(2000,1,1,true);var preLogout=owner.Pending!;owner.Retire();owner.Handle(Reply(preLogout),2001,1,2);
    Check(owner.Pending is null&&owner.Failure.Length==0,"logout_epoch_old_pong_same_drain_ignored");
    owner.Update(2001,1,2,true);Check(owner.Update(3001,1,2,true) is not null,"logout_pending_connected_socket_gets_fresh_control_owner");
    if(args.Length==3)
    {
        using var listener=new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,0);listener.Start();int port=((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        using var reused=new GameConnection();await reused.ConnectAsync("127.0.0.1",port);using var oldSocket=await listener.AcceptTcpClientAsync();
        var sendLock=(SemaphoreSlim)typeof(GameConnection).GetField("_sendLock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(reused)!;
        await sendLock.WaitAsync();Task oldSend=reused.SendAsync(Op.Ping,new EmptyRequest{RequestId="old_queued"});
        await reused.ConnectAsync("127.0.0.1",port);using var newSocket=await listener.AcceptTcpClientAsync();oldSocket.Dispose();sendLock.Release();await oldSend;
        await reused.SendAsync(Op.Ping,new EmptyRequest{RequestId="new_only"});
        using var readDeadline=new CancellationTokenSource(3000);var only=await FrameCodec.ReadAsync(newSocket.GetStream(),readDeadline.Token);
        Check(reused.Connected&&only?.Json<EmptyRequest>().RequestId=="new_only"&&reused.Notices.IsEmpty,"retired_queued_send_cancel_cannot_write_or_close_reconnected_socket");
        await newSocket.GetStream().WriteAsync(new byte[]{3,0,0,0});
        long limit=Environment.TickCount64+3000;while(reused.Notices.IsEmpty&&Environment.TickCount64<limit)await Task.Delay(10);
        Check(!reused.Connected&&reused.CloseReason=="invalid_frame","transport_invalid_frame_reason_is_classified");
        int unobserved=0;
        void Unobserved(object? sender,UnobservedTaskExceptionEventArgs error){Interlocked.Increment(ref unobserved);error.SetObserved();}
        TaskScheduler.UnobservedTaskException+=Unobserved;
        try
        {
            for(int iteration=0;iteration<8;iteration++)
            {
                var disposable=new GameConnection();await disposable.ConnectAsync("127.0.0.1",port);using var remote=await listener.AcceptTcpClientAsync();
                var held=(SemaphoreSlim)typeof(GameConnection).GetField("_sendLock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(disposable)!;
                await held.WaitAsync();Task waiting=disposable.SendAsync(Op.Ping,new EmptyRequest{RequestId="dispose_waiter"});
                var start=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                Task delivery=Task.Run(async()=>
                {
                    await start.Task;
                    try{await FrameCodec.WriteJsonAsync(remote.GetStream(),Op.Pong,new ActionResult{RequestId=new string('a',32),RequestOpcode=Op.Ping,Success=true});}
                    catch(Exception error)when(error is IOException or SocketException or ObjectDisposedException){}
                });
                Task disposal=Task.Run(async()=>{await start.Task;disposable.Dispose();});
                start.SetResult();
                try{await Task.WhenAll(delivery,disposal,waiting).WaitAsync(TimeSpan.FromSeconds(3));}
                catch(TimeoutException){throw new InvalidDataException($"dispose_race_timeout iteration={iteration} delivery={delivery.Status} disposal={disposal.Status} waiting={waiting.Status}");}
                Check(!disposable.Connected&&waiting.IsCompletedSuccessfully&&disposable.Notices.IsEmpty,"dispose_concurrent_receive_and_waiting_send_"+iteration);
            }
            await Task.Delay(50);GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await Task.Delay(50);
            Check(Volatile.Read(ref unobserved)==0,"concurrent_dispose_no_unobserved_task_exception");
        }
        finally{TaskScheduler.UnobservedTaskException-=Unobserved;}
    }

    QaEnvironment.Initialize(root);string save=Path.Combine(output,"private-save");
    const string password="KeepaliveLocalFixtureOnly";uint cityId,fieldId;
    using(var store=QaEnvironment.OpenStore(save,true))
    {
        var clock=TimeProvider.System;var rules=CombatTestCombatRules.Load(null);
        var service=new CombatTestService(store,true,(_,_)=>null,_=>null,()=>true,clock);QaEnvironment.HookService(service,rules,clock);
        uint Create(string account,string name)
        {
            var credential=PasswordCredentials.Create(password);store.State.Accounts.Add(account,new(){Username=account,Salt=credential.Salt,PasswordHash=credential.Hash});store.Save();
            string nonce=AdventureInitialPolicy.Digest("keepalive-"+account);
            return store.CreateAdventurePlayer(account,AdventureInitialPolicy.CreationKey(account,nonce),nonce,AdventureInitialPolicy.RequestDigest(name,1011,"male"),name,1011,"male",DateTimeOffset.UtcNow,(_,_)=>()=>{});
        }
        cityId=Create("keepalivecity","连接城内核验");fieldId=Create("keepalivefield","连接野外核验");
        var caller=new CombatTestCaller(fieldId,1,"keepalivefield",1);int n=0;
        foreach(string action in new[]{"level-60","learn-all-skills","travel-out"})
        {
            if(service.Open(caller) is not{Accepted:true,Saved:true})throw new InvalidDataException("fixture_open");var state=service.View(caller)!;
            var result=service.Command(caller,new CombatTestActionRequest{RequestId=(++n).ToString("x32"),OperationId=n.ToString("x32"),Action=action,
                Generation=1,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,ExpectedTestRevision=state.Revision,MenuToken=state.MenuToken,TargetMap=action=="travel-out"?105:0});
            Check(result.Accepted&&result.Saved,"fixture_saved_"+action);
        }
    }
    var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
        AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),CombatTestEnabled:true,
        CombatTestMapRoot:Path.Combine(root,"server-business/Online/CombatTestMap/Resources"),CombatTestItemRoot:Path.Combine(root,"server-business/Online/CombatTestItems/Resources"));
    await using var host=new BusinessServer(options);await host.StartAsync();
    if(args.Length==4)
    {
        File.WriteAllText(Path.Combine(output,"ready.json"),JsonSerializer.Serialize(new{port=host.Port,cityId,fieldId}));
        Console.WriteLine("HOST_READY");while(!File.Exists(Path.Combine(output,"stop")))await Task.Delay(100);passed=true;
    }
    else
    {
        using var wire=new GameConnection();Check(await wire.ConnectAsync("127.0.0.1",host.Port),"actual_host_tcp_connect");
        async Task<Packet> Ask(ushort opcode,Versioned request)
        {
            await wire.SendAsync(opcode,request);using var deadline=new CancellationTokenSource(10000);var observed=new List<ushort>();
            try
            {
                while(true){while(wire.Incoming.TryDequeue(out var packet)){observed.Add(packet.Opcode);using var j=JsonDocument.Parse(packet.Payload);if(j.RootElement.GetProperty("requestId").GetString()==request.RequestId)return packet;}await Task.Delay(10,deadline.Token);}
            }
            catch(OperationCanceledException){throw new InvalidDataException($"ask_timeout opcode={opcode} connected={wire.Connected} reason={wire.CloseReason} notice_count={wire.Notices.Count} seen={string.Join(',',observed)}");}
        }
        owner=new();owner.Update(0,1,1,true);var pre=owner.Update(1000,1,1,true)!;var pong=await Ask(Op.Ping,pre);owner.Handle(pong,1005,1,1);
        Check(owner.AckCount==1&&pong.Opcode==Op.Pong,"actual_host_pre_auth_pong");
        var auth=(await Ask(Op.AuthLogin,new AuthRequest{RequestId="login",Username="keepalivecity",Password=password})).Json<AuthResult>();Check(auth.Success,"actual_host_auth");
        Check((await Ask(Op.CharacterSelect,new CharacterSelectRequest{RequestId="select",CharacterId=cityId})).Json<ActionResult>().Success,"actual_host_selected");
        owner.Update(2000,1,1,true);pong=await Ask(Op.Ping,owner.Pending!);owner.Handle(pong,2005,1,1);
        Check(owner.AckCount==2,"actual_host_loading_pong");
        Check(wire.LastSentMs>=0&&wire.LastReceivedMs>=0&&wire.ReceiveQueuePeak>0,"transport_metadata_without_payload_log");
        // Leave by the real protocol before this particular revocation case. An
        // actor frame still queued at revoke correctly closes its peer instead
        // of promising a later 1009; that separate branch is tested below.
        Check((await Ask(Op.CharacterLeave,new EmptyRequest{RequestId="leave_before_revoke"})).Json<ActionResult>().Success,"actual_host_leave_before_deterministic_1009");
        using(var revoker=new GameConnection())
        {
            await revoker.ConnectAsync("127.0.0.1",host.Port);
            async Task<Packet> RevokeAsk(ushort opcode,Versioned request)
            {
                await revoker.SendAsync(opcode,request);using var deadline=new CancellationTokenSource(10000);
                while(true){while(revoker.Incoming.TryDequeue(out var packet)){using var j=JsonDocument.Parse(packet.Payload);if(j.RootElement.GetProperty("requestId").GetString()==request.RequestId)return packet;}await Task.Delay(10,deadline.Token);}
            }
            Check((await RevokeAsk(Op.AuthResume,new ResumeRequest{RequestId="resume",Token=auth.Token})).Json<AuthResult>().Success,"actual_host_revoker_resumed");
            Check((await RevokeAsk(Op.Logout,new EmptyRequest{RequestId="logout"})).Json<ActionResult>().Success,"actual_host_revoker_logout_completed");
        }
        owner.Update(3000,1,1,true);var expired=await Ask(Op.Ping,owner.Pending!);owner.Handle(expired,3005,1,1);
        Check(expired.Opcode==Op.Result&&owner.Failure=="keepalive_session_expired_or_revoked","actual_host_expired_ticket_1009_owner_failure");
        async Task<Packet> Exchange(GameConnection connection,ushort opcode,Versioned request)
        {
            await connection.SendAsync(opcode,request);using var deadline=new CancellationTokenSource(10000);
            while(true){while(connection.Incoming.TryDequeue(out var packet)){using var j=JsonDocument.Parse(packet.Payload);if(j.RootElement.GetProperty("requestId").GetString()==request.RequestId)return packet;}await Task.Delay(10,deadline.Token);}
        }
        using(var victim=new GameConnection())
        using(var revoker=new GameConnection())
        {
            await victim.ConnectAsync("127.0.0.1",host.Port);
            var victimAuth=(await Exchange(victim,Op.AuthLogin,new AuthRequest{RequestId="victim_login",Username="keepalivefield",Password=password})).Json<AuthResult>();
            Check(victimAuth.Success,"actual_host_queued_actor_victim_login");
            var blockedWrite=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var releaseWrite=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            host.BeforeOutboundWriteForTest=async(op,ct)=>{if(op==BusinessOp.State){blockedWrite.TrySetResult();await releaseWrite.Task.WaitAsync(ct);}};
            try
            {
                Check((await Exchange(victim,Op.CharacterSelect,new CharacterSelectRequest{RequestId="victim_select",CharacterId=fieldId})).Json<ActionResult>().Success,"actual_host_queued_actor_selected");
                await blockedWrite.Task.WaitAsync(TimeSpan.FromSeconds(10));
                await revoker.ConnectAsync("127.0.0.1",host.Port);
                Check((await Exchange(revoker,Op.AuthResume,new ResumeRequest{RequestId="victim_resume",Token=victimAuth.Token})).Json<AuthResult>().Success,"queued_actor_revoker_resumed");
                Check((await Exchange(revoker,Op.Logout,new EmptyRequest{RequestId="victim_revoke"})).Json<ActionResult>().Success,"queued_actor_ticket_revoked_before_write");
                releaseWrite.SetResult();long deadline=Environment.TickCount64+3000;
                while(victim.Connected&&Environment.TickCount64<deadline)await Task.Delay(10);
                Check(!victim.Connected&&victim.CloseReason is "peer_closed" or "receive_io_error","revoked_queued_actor_frame_closes_connection_with_reason");
                Check(victim.Incoming.All(p=>p.Opcode is not (BusinessOp.State or AdventureOp.World)),"revoked_actor_state_is_not_delivered");
            }
            finally{releaseWrite.TrySetResult();host.BeforeOutboundWriteForTest=null;}
        }
        // Controlled Host lifecycle fault only, under the real host gate. No wire
        // bypass is added to production. Exercise its existing terminal boundary.
        object gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
        lock(gate)
        {
            var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
            foreach(var peer in peers.Values)
            {
                peer!.GetType().GetField("TravelTerminalSince",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(peer,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                peer.GetType().GetMethod("EnterTravelTerminal",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(peer,null);
            }
        }
        var terminal=await Ask(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")});
        Check(terminal.Opcode==Op.Pong&&terminal.Json<ActionResult>().Success,"actual_host_terminal_control_pong");
        var blocked=await Ask(BusinessOp.StateRequest,new EmptyRequest{RequestId="terminal_block"});
        Check(blocked.Opcode==Op.Result&&blocked.Json<ActionResult>().Error=="reconnect_required","terminal_pong_does_not_enable_gameplay");
        lock(gate)typeof(BusinessServer).GetField("_unpublishedRecoveryRequired",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(host,true);
        var recovery=await Ask(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")});
        Check(recovery.Opcode==Op.Pong&&recovery.Json<ActionResult>().Success,"actual_host_recovery_control_pong");
        blocked=await Ask(BusinessOp.StateRequest,new EmptyRequest{RequestId="recovery_block"});
        Check(blocked.Json<ActionResult>().Error=="business_cold_reload_required","recovery_pong_does_not_enable_gameplay");
        try { await host.DisposeAsync(); throw new InvalidDataException("recovery_shutdown_must_report_fault"); }
        catch (InvalidOperationException error) when(error.Message=="ordinary_unpublished_snapshot_shutdown")
        { Check(true,"recovery_host_shutdown_remains_fail_closed"); }
        passed=true;
    }
}
catch(Exception error){passed=false;failure=error.ToString();Console.Error.WriteLine(failure);}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed,checks=checks.Count,labels=checks,failure,actualHostTcp=args.Length==3,hostTerminalAndRecoveryStateInjection=true,renderedUi=false},new JsonSerializerOptions{WriteIndented=true}));
return passed?0:1;
