using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed class Clock(long unixMs) : TimeProvider
{
    private long ticks = checked(unixMs * TimeSpan.TicksPerMillisecond);
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref ticks);
    internal Action? BeforeUtcRead;
    public override DateTimeOffset GetUtcNow(){BeforeUtcRead?.Invoke();return DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());}
    internal void Advance(int ms) => Interlocked.Add(ref ticks, checked((long)ms * TimeSpan.TicksPerMillisecond));
}
internal sealed class Wire : IAsyncDisposable
{
    private readonly TcpClient socket = new();
    internal readonly List<Packet> Observed = [];
    internal static async Task<Wire> Connect(int port)
    { var w = new Wire(); await w.socket.ConnectAsync("127.0.0.1",port); w.socket.NoDelay=true; return w; }
    internal async Task SendOnly(ushort op, Versioned request)
    {
        using var c = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        await FrameCodec.WriteAsync(socket.GetStream(),op,WireJson.Encode((object)request),c.Token);
    }
    internal async Task SendRaw(ushort op,byte[] payload)
    {
        using var c=new CancellationTokenSource(TimeSpan.FromSeconds(8));
        await FrameCodec.WriteAsync(socket.GetStream(),op,payload,c.Token);
    }
    internal async Task<Packet> Receive(string id)
    {
        using var c = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        for(;;)
        {
            var p=await FrameCodec.ReadAsync(socket.GetStream(),c.Token)??throw new IOException("test_peer_closed");Observed.Add(p);
            using var doc=JsonDocument.Parse(p.Payload);
            if(doc.RootElement.TryGetProperty("requestId",out var value)&&value.GetString()==id)return p;
        }
    }
    internal async Task<Packet?> CallWithin(ushort op,Versioned request,int milliseconds=1500)
    {
        if(request.RequestId.Length==0)request=request with{RequestId=Guid.NewGuid().ToString("N")};
        await SendOnly(op,request);var watch=System.Diagnostics.Stopwatch.StartNew();
        // Do not cancel a network read to observe an intentionally absent frame:
        // FrameCodec closes a cancelled transport. Poll readiness before reading,
        // so one missing response does not destroy the next independent request.
        while(watch.ElapsedMilliseconds<milliseconds)
        {
            if(socket.Available==0){await Task.Delay(5);continue;}
            using var c=new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var p=await FrameCodec.ReadAsync(socket.GetStream(),c.Token)??throw new IOException("test_peer_closed");Observed.Add(p);
            using var doc=JsonDocument.Parse(p.Payload);
            if(doc.RootElement.TryGetProperty("requestId",out var value)&&value.GetString()==request.RequestId)return p;
        }
        return null;
    }
    internal async Task<Packet> Call(ushort op,Versioned request)
    {if(request.RequestId.Length==0)request=request with{RequestId=Guid.NewGuid().ToString("N")};await SendOnly(op,request);return await Receive(request.RequestId);}
    public ValueTask DisposeAsync(){socket.Dispose();return ValueTask.CompletedTask;}
}
internal sealed class HostFixture : IAsyncDisposable
{
    internal readonly string Save, File;
    internal readonly uint Id;
    internal readonly Clock Clock;
    internal readonly BusinessServer Host;
    internal readonly AuthRequest Auth;
    internal string Token="";
    internal string Live => JsonSerializer.Serialize(Host.Store.State,BusinessStore.Json);
    internal byte[] Disk => System.IO.File.ReadAllBytes(File);
    internal HostFixture(string root,string maps,string save,byte[] input,AuthRequest auth,uint id,long now,bool enabled=true,bool navigation=true,bool lifecycle=false,bool questEnabled=true)
    {
        Save=save;File=Path.Combine(save,"business-world.json");Id=id;Auth=auth;Clock=new(now);
        Directory.CreateDirectory(save);if(!OperatingSystem.IsWindows())System.IO.File.SetUnixFileMode(save,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        System.IO.File.WriteAllBytes(File,input);if(!OperatingSystem.IsWindows())System.IO.File.SetUnixFileMode(File,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        string R(string component)=>Path.Combine(root,"server-business/Online",component,"Resources");
        Host=new(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
            WantedLifecycleRoot:lifecycle?Path.Combine(root,"server-business/Online/WantedQuest"):null,
            AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),StarterStoryRoot:R("StarterStory"),StarterStoryEnabled:true,
            CityTourRoot:R("CityTour"),StarterTrainingRoot:R("StarterTraining"),StarterTownRoot:R("StarterTown"),
            StarterTownTeacherGuardPolicy:"new-local-teacher-anti-enthrallment0-v1",NoviceHuntingRoot:R("NoviceHunting"),OrdinaryCraftingRoot:R("OrdinaryCrafting"),
            OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/player-growth"),OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"),
            ActiveSkillQaEnabled:true,OrdinaryCombatEnabled:true,OrdinaryStorageEnabled:true,
            Quest283Enabled:questEnabled,FactionTravelEnabled:enabled,ShaolinNavigationPath:navigation?Path.Combine(R("FactionTravel"),"shaolin-navigation.json.gz"):null),Clock);
    }
    internal async Task<Wire> Login(bool select=true)
    {
        var w=await Wire.Connect(Host.Port);
        var login=(await w.Call(Op.AuthLogin,Auth)).Json<AuthResult>();if(!login.Success)throw new InvalidOperationException("actual_login_failed");Token=login.Token;
        if(select&&!(await w.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=Id})).Json<ActionResult>().Success)throw new InvalidOperationException("actual_select_failed");
        await w.Call(Op.Ping,new EmptyRequest());return w;
    }
    internal async Task Gate(Wire wire,Action action)
    {
        string id=Guid.NewGuid().ToString("N");System.Runtime.ExceptionServices.ExceptionDispatchInfo? error=null;
        Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping||p.Json<EmptyRequest>().RequestId!=id)return;Host.BeforeHandle=null;try{action();}catch(Exception e){error=System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e);}};
        var response=await wire.Call(Op.Ping,new EmptyRequest{RequestId=id});
        if(response.Opcode!=Op.Pong)throw new InvalidOperationException("gate_ping_not_safe");error?.Throw();
    }
    internal async Task WalkNpc(Wire wire,string key)
    {
        var world=(await wire.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();var target=world.Npcs.Single(n=>n.Key==key).Position;
        await Walk(wire,target);
    }
    internal async Task Walk(Wire wire,Vec3 target)
    {
        var state=(await wire.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>().State!;
        var moved=(await wire.Call(AdventureMovementOp.Move,new AdventureMoveRequest{CharacterId=Id,CharacterGeneration=state.CharacterGeneration,Session=state.Session,
            Sequence=state.LastSequence+1,PolicyId=state.PolicyId,PolicyVersion=state.PolicyVersion,TargetX=target.X,TargetZ=target.Z})).Json<AdventureMovementReply>();
        if(!moved.Accepted)throw new InvalidOperationException("move_failed:"+moved.Code);
        for(int n=0;n<2000&&moved.State!.Moving;n++)
        {
            await Gate(wire,()=>{Clock.Advance(100);Host.AdventureMovement!.Tick(new HashSet<uint>{Id});});
            moved=(await wire.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>();
        }
        if(moved.State!.Moving||AdventureNavigation.Distance(moved.State.Position,target)>.401)throw new InvalidOperationException("actual_npc_walk_failed");
    }
    public ValueTask DisposeAsync()=>Host.DisposeAsync();
}
