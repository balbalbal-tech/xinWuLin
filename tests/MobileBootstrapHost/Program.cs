using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.Shared.Packet;

if(args.Length==1&&args[0]=="--client-only"){await ClientOnlyTests.Run();return;}
if(args.Length!=4)throw new ArgumentException("repository maps-package source-projection-json report-directory");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),projectionPath=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
var projection=JsonSerializer.Deserialize<MobileBootstrapProjection>(File.ReadAllText(projectionPath),new JsonSerializerOptions(JsonSerializerDefaults.Web))??throw new InvalidDataException("projection_missing");
var passed=new List<string>();
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);passed.Add(name);}
var clock=new TestClock();
string save=Path.Combine(output,"private-save");
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
    AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
    MobileBootstrap:new(projection));
await using var host=new BusinessServer(options,clock);await host.StartAsync();
using var first=new MobileBootstrapClient();using var second=new MobileBootstrapClient();
try
{
    Check(!host.MobileBootstrapDiagnostics.LegacyTickerActive,"mobile_profile_never_starts_old100ms_lifecycle_ticker");
    Check(await first.ConnectAsync("127.0.0.1",host.Port),"production_game_connection_first");
    Check(await second.ConnectAsync("127.0.0.1",host.Port),"production_game_connection_second");
    var auth1=await Register(first);var auth2=await Register(second);
    Check(auth1.Success&&auth2.Success&&first.Phase==MobileBootstrapPhase.Authenticated&&second.Phase==MobileBootstrapPhase.Authenticated,"real_host_json_auth_profile");
    uint id1=await Create(first,"甲");uint id2=await Create(second,"乙");
    Check(id1!=id2&&id1!=0&&id2!=0,"normal_wire_creation_two_distinct_characters");
    await Select(first,id1);await Select(second,id2);
    Check(first.LoadCount==1&&second.LoadCount==1&&first.Objects.Count==0&&second.Objects.Count==0,"select_only44_no_hero_or_creature_before45");
    long epoch=first.ScopeEpoch;
    Check(!first.CompleteMapLoad(epoch-1)&&first.CompleteMapLoad(epoch),"old_loader_callback_rejected_current45_sent");
    Check(second.CompleteMapLoad(second.ScopeEpoch),"second_receiver_current45_sent");
    await Until(()=>first.Objects.ContainsKey(first.HeroGuid)&&second.Objects.ContainsKey(second.HeroGuid));
    Check(first.Objects.Count==1&&second.Objects.Count==1&&host.MobileBootstrapDiagnostics.Receivers==2,"two_receivers_self_hero_only_no_dynamic_player_membership");
    Check(first.Objects[first.HeroGuid].Body is HeroCreateBody h&&h.Values32[4]==1&&h.Values64[3]==100&&h.Values64[4]==100&&
        h.Unit.CharPrototypeId==projection.HeroPrototypeId&&h.Locatable.ModelId==projection.HeroModelId&&h.Player.CreateConfigId==projection.HeroCreateConfigId,
        "hero_source_config_model_known_properties_and_explicit_headless_prototype_input");
    await Until(()=>host.MobileBootstrapDiagnostics.Accepted==1);
    var before=host.MobileBootstrapDiagnostics;
    clock.Advance(55);await Task.Delay(35);first.Pump();second.Pump();
    var at55=host.MobileBootstrapDiagnostics;
    Check(at55.Accepted==before.Accepted&&at55.Cursor==before.Cursor&&at55.Samples==before.Samples,"source_gate55ms_rejected_no_sample_no_cursor_progress");
    clock.Advance(1);await Until(()=>host.MobileBootstrapDiagnostics.Accepted==before.Accepted+1);
    Check(host.MobileBootstrapDiagnostics.Cursor==1&&first.Objects.Count==1&&second.Objects.Count==1,"source_gate56ms_accepted_one_visit_no_catchup");
    var stable=host.MobileBootstrapDiagnostics;
    await Task.Delay(35);first.Pump();second.Pump();
    Check(host.MobileBootstrapDiagnostics.Accepted==stable.Accepted&&host.MobileBootstrapDiagnostics.Cursor==stable.Cursor&&host.MobileBootstrapDiagnostics.Samples==stable.Samples,"repeated_same_time_polls_cannot_advance_or_publish");
    clock.Advance(56);await Until(()=>first.Objects.Count==2&&second.Objects.Count==2);
    var creature=ObjGuid.Create(projection.CreatureSpawnId,10);
    Check(first.Objects.ContainsKey(creature)&&second.Objects.ContainsKey(creature)&&
        !first.Objects.ContainsKey(second.HeroGuid)&&!second.Objects.ContainsKey(first.HeroGuid),"same_fixed_creature_for_two_receivers_no_player_mutual_visibility_claim");
    Check(first.Objects[creature].Body is CreatureCreateBody c&&c.Unit.CharPrototypeId==projection.CreaturePrototypeId&&c.Locatable.ModelId==projection.CreatureModelId&&c.Creature.SpawnId==projection.CreatureSpawnId,"creature_exact_verified_source_ids");
    long creates1=first.CreateCount,creates2=second.CreateCount;var cursor=host.MobileBootstrapDiagnostics.Cursor;
    await first.Connection.SendPacketAsync(new(45,[]));await Task.Delay(30);first.Pump();second.Pump();
    Check(first.CreateCount==creates1&&second.CreateCount==creates2&&host.MobileBootstrapDiagnostics.Cursor==cursor,"duplicate45_does_not_create_or_reset_shared_cursor");
    clock.Advance(112);await Until(()=>host.MobileBootstrapDiagnostics.Accepted>=before.Accepted+4);
    Check(first.CreateCount==creates1&&second.CreateCount==creates2,"later_source_samples_do_not_repeat82_bootstrap");
    var leave=await Call(first,Op.CharacterLeave,new EmptyRequest());
    Check(leave.Json<ActionResult>().Success&&first.Objects.Count==0&&second.Objects.ContainsKey(creature)&&second.RemoveCount==0&&host.MobileBootstrapDiagnostics.Receivers==1,
        "one_receiver_leave_preserves_other_receivers_shared_creature");
    host.RetireMobileBootstrapObject();await Until(()=>second.RemoveCount==1);
    Check(!second.Objects.ContainsKey(creature)&&second.Objects.Count==1,"explicit_fixture_object_retire83_only_not_source_expiry_claim");
    clock.Advance(112);await Until(()=>host.MobileBootstrapDiagnostics.Accepted>=before.Accepted+6);
    Check(!second.Objects.ContainsKey(creature)&&second.CreateCount==creates2,"retired_static_subject_not_recreated_by_later_samples");
    ushort[] forbidden=[1901,2005,2013,2014,2703];
    Check(!first.ObservedOpcodes.Intersect(forbidden).Any()&&!second.ObservedOpcodes.Intersect(forbidden).Any(),"mobile_owner_no_legacy_world_double_send");
    Check(first.ObservedOpcodes.Where(x=>x<1000).Take(3).SequenceEqual(new ushort[]{44,42,82}),"mobile_bootstrap44_42_hero82_order");
    await RejectPacket(new(45,[0]),"45_nonempty_rejected_without_json_fallback");
    await RejectPacket(new(2011,WireJson.Encode(new EmptyRequest{RequestId="mixed"})),"legacy_world_input_rejected_mobile_profile");
    await RejectPacket(new(45,[]),"45_before_auth_selection_rejected");
    // Actual write-start fence: queue Hero82, log out the SAME exact ticket on
    // another resumed connection, then release the old queued binary frame.
    var queued=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    int blocked=0;
    host.BeforeOutboundWriteForTest=async(op,ct)=>
    {if(op==82&&Interlocked.CompareExchange(ref blocked,1,0)==0){queued.TrySetResult();await release.Task.WaitAsync(ct);}};
    try
    {
        await Select(first,id1);Check(first.CompleteMapLoad(first.ScopeEpoch),"write_fence_probe_ready");
        await queued.Task.WaitAsync(TimeSpan.FromSeconds(5));
        using var revoker=new MobileBootstrapClient();Check(await revoker.ConnectAsync("127.0.0.1",host.Port),"same_ticket_revoker_connected");
        var resumed=(await Call(revoker,Op.AuthResume,new ResumeRequest{Token=auth1.Token})).Json<AuthResult>();
        Check(resumed.Success,"same_exact_ticket_resumed");
        var logout=(await Call(revoker,Op.Logout,new EmptyRequest())).Json<ActionResult>();
        Check(logout.Success,"same_exact_ticket_revoked_by_real_logout");
        long originalCreates=first.CreateCount;release.TrySetResult();
        await Until(()=>!first.Connection.Connected);
        Check(first.CreateCount==originalCreates,"queued_binary_hero82_cannot_start_after_ticket_revocation");
    }
    finally{release.TrySetResult();host.BeforeOutboundWriteForTest=null;}

    // A separate immutable default-legacy profile still uses its existing JSON
    // authentication/selection/world path; a mobile facade refuses that profile.
    await using(var legacyHost=new BusinessServer(options with{SaveDirectory=Path.Combine(output,"private-save-legacy"),MobileBootstrap=null},new TestClock()))
    {
        await legacyHost.StartAsync();using var wire=new GameConnection();
        Check(await wire.ConnectAsync("127.0.0.1",legacyHost.Port),"legacy_profile_real_connection");
        var seen=new List<ushort>();
        var auth=(await RawCall(wire,Op.AuthRegister,new AuthRequest{Username="l"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")},seen)).Json<AuthResult>();
        Check(auth.Success&&auth.RuntimeMode=="gs-business-lua55-online-v1","legacy_json_auth_unchanged");
        var made=(await RawCall(wire,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="旧路新客",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1},seen)).Json<AdventureCreateResult>();
        Check(made.Accepted&&made.Saved,"legacy_normal_creation_unchanged");
        var selected=(await RawCall(wire,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=made.CharacterId},seen)).Json<ActionResult>();
        Check(selected.Success,"legacy_selection_unchanged");
        var world=(await RawCall(wire,AdventureOp.WorldRequest,new EmptyRequest(),seen)).Json<AdventureWorldState>();
        Check(world.CharacterId==made.CharacterId&&seen.Contains((ushort)1901)&&seen.Contains((ushort)2005)&&!seen.Any(op=>op<1000),"legacy_world_stays_json_no_mobile_double_send");
        using var mismatched=new MobileBootstrapClient();await mismatched.ConnectAsync("127.0.0.1",legacyHost.Port);
        mismatched.SendControl(Op.AuthRegister,new AuthRequest{Username="x"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});
        long deadline=Environment.TickCount64+5000;
        while(mismatched.Phase!=MobileBootstrapPhase.Failed&&Environment.TickCount64<deadline){mismatched.Pump();await Task.Delay(2);}
        Check(mismatched.Failure=="mobile_runtime_profile_mismatch","mobile_facade_rejects_legacy_profile_no_downgrade");
    }
    Check(typeof(GameConnection).Assembly==typeof(TestClock).Assembly,"test_links_real_production_game_connection_source");
    var summary=new {status="PASS",profile=MobileBootstrapClient.ExpectedRuntimeMode,tests=passed.Count,passed,
        boundaries=new[]{"No Godot UI","No LZ4","No dynamic player primary-chain membership","No live movement","NEW poll driver; source frame gate","Static region single creature; explicit retirement boundary"},
        diagnostics=new{host.MobileBootstrapDiagnostics.Accepted,host.MobileBootstrapDiagnostics.Rejected,host.MobileBootstrapDiagnostics.Samples,host.MobileBootstrapDiagnostics.NpcUpdates,host.MobileBootstrapDiagnostics.Cursor,host.MobileBootstrapDiagnostics.Receivers,host.MobileBootstrapDiagnostics.LegacyTickerActive},projectionSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(projectionPath))).ToLowerInvariant()};
    File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",tests=passed.Count,report=Path.Combine(output,"RESULT.json")}));
}
finally
{
    await host.DisposeAsync();
    foreach(string privatePath in new[]{save,Path.Combine(output,"private-save-legacy")})
        if(Directory.Exists(privatePath))Directory.Delete(privatePath,true);
}

async Task Until(Func<bool> condition,int timeout=8000)
{
    long until=Environment.TickCount64+timeout;
    while(!condition())
    {
        first.Pump();second.Pump();
        if(first.Phase==MobileBootstrapPhase.Failed||second.Phase==MobileBootstrapPhase.Failed)
            throw new InvalidOperationException("client_failure:"+first.Failure+":"+second.Failure);
        if(Environment.TickCount64>=until)throw new TimeoutException("mobile_fixture_wait");
        await Task.Delay(2);
    }
    first.Pump();second.Pump();
}
async Task<Packet> Call(MobileBootstrapClient client,ushort op,Versioned request)
{
    string id=client.SendControl(op,request);Packet? match=null;
    await Until(()=>
    {
        client.Pump();
        while(client.ControlReplies.TryDequeue(out var packet))
        {
            using var d=JsonDocument.Parse(packet.Payload);
            if(d.RootElement.TryGetProperty("requestId",out var value)&&value.GetString()==id){match=packet;return true;}
        }
        return false;
    });return match!;
}
async Task<AuthResult> Register(MobileBootstrapClient client)=>
    (await Call(client,Op.AuthRegister,new AuthRequest{Username="m"+Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant(),Password=Convert.ToBase64String(RandomNumberGenerator.GetBytes(24))})).Json<AuthResult>();
async Task<uint> Create(MobileBootstrapClient client,string suffix)
{
    var result=(await Call(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新客"+suffix,
        AppearanceId=AdventureInitialPolicy.AppearanceId,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version})).Json<AdventureCreateResult>();
    if(!result.Accepted||!result.Saved)throw new InvalidOperationException("normal_creation_failed:"+result.Code);return result.CharacterId;
}
async Task Select(MobileBootstrapClient client,uint id)
{
    var result=(await Call(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>();
    if(!result.Success)throw new InvalidOperationException("selection_failed:"+result.Error);
    await Until(()=>client.Phase==MobileBootstrapPhase.Loading);
}
async Task RejectPacket(Packet packet,string testName)
{
    using var connection=new GameConnection();
    if(!await connection.ConnectAsync("127.0.0.1",host.Port))throw new IOException("bad_probe_connect");
    await connection.SendPacketAsync(packet);
    long deadline=Environment.TickCount64+3000;
    while(connection.Notices.IsEmpty&&Environment.TickCount64<deadline)await Task.Delay(5);
    Check(!connection.Connected,testName);
}

async Task<Packet> RawCall(GameConnection connection,ushort opcode,Versioned request,List<ushort> observed)
{
    string id=Guid.NewGuid().ToString("N");await connection.SendAsync(opcode,request with{RequestId=id});
    long deadline=Environment.TickCount64+8000;
    while(Environment.TickCount64<deadline)
    {
        while(connection.Incoming.TryDequeue(out var packet))
        {observed.Add(packet.Opcode);using var d=JsonDocument.Parse(packet.Payload);if(d.RootElement.TryGetProperty("requestId",out var rid)&&rid.GetString()==id)return packet;}
        if(!connection.Connected)throw new IOException("legacy_fixture_disconnected");await Task.Delay(2);
    }
    throw new TimeoutException("legacy_fixture_reply");
}

internal sealed class TestClock:TimeProvider
{
    private long _ticks;
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal void Advance(long milliseconds)=>Interlocked.Add(ref _ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));
}
