using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server;
using Jianxia2.Shared;

static class Check
{
    public static int Assertions;
    public static void True(bool value,string message){Assertions++;if(!value)throw new Exception(message);}
    public static void Equal<T>(T expected,T actual,string message){Assertions++;if(!EqualityComparer<T>.Default.Equals(expected,actual))throw new Exception($"{message}: expected={expected}, actual={actual}");}
    public static void Near(float expected,float actual,float tolerance,string message){Assertions++;if(!float.IsFinite(actual)||Math.Abs(expected-actual)>tolerance)throw new Exception($"{message}: expected={expected} +/- {tolerance}, actual={actual}");}
    public static async Task Throws<T>(Func<Task> action,string message) where T:Exception{Assertions++;try{await action();}catch(T){return;}throw new Exception(message+": expected "+typeof(T).Name);}
    public static void Bytes(byte[] expected,byte[] actual,string message){Assertions++;if(!expected.SequenceEqual(actual))throw new Exception(message+": byte mismatch");}
    public static void Success(ActionResult result,string message)=>True(result.Success,$"{message}: {result.Error}");
    public static void Error(ActionResult result,string expected,string message){True(!result.Success,message+": unexpectedly succeeded");Equal(expected,result.Error,message);}
}

sealed class TcpPeer:IAsyncDisposable
{
    private readonly TcpClient _client;
    private readonly CancellationTokenSource _stop=new();
    private readonly List<Packet> _messages=[];
    private readonly SemaphoreSlim _changed=new(0);
    private readonly Task _reader;
    private int _serial;
    private readonly string _requestPrefix=Guid.NewGuid().ToString("N")[..12];
    private bool _disposed;
    public NetworkStream Stream{get;}
    public WorldSnapshot? Latest{get;private set;}
    public Exception? ReadError{get;private set;}
    public bool Ended{get;private set;}
    private TcpPeer(TcpClient client){_client=client;Stream=client.GetStream();_reader=ReadLoop();}
    public static async Task<TcpPeer> Connect(int port){var c=new TcpClient(){NoDelay=true};await c.ConnectAsync(IPAddress.Loopback,port);return new(c);}
    private async Task ReadLoop()
    {
        try{while(!_stop.IsCancellationRequested){var p=await FrameCodec.ReadAsync(Stream,_stop.Token);if(p==null)break;lock(_messages){if(p.Opcode==Op.WorldSnapshot)Latest=p.Json<WorldSnapshot>();_messages.Add(p);if(_messages.Count>4096)_messages.RemoveAt(0);}_changed.Release();}}
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException){ReadError=e;}
        finally{Ended=true;_changed.Release();}
    }
    public async Task<Packet> Wait(Func<Packet,bool> predicate,int timeoutMs=5000)
    {
        using var timeout=new CancellationTokenSource(timeoutMs);
        while(true)
        {
            lock(_messages){int index=_messages.FindIndex(p=>predicate(p));if(index>=0){var p=_messages[index];_messages.RemoveAt(index);return p;}}
            if(Ended)throw new IOException("Peer closed before expected response",ReadError);
            try{await _changed.WaitAsync(timeout.Token);}catch(OperationCanceledException){throw new TimeoutException("Expected TCP packet was not received");}
        }
    }
    public async Task<Packet> Request<T>(ushort op,T request,int timeoutMs=5000)where T:Versioned
    {
        string id=_requestPrefix+"-"+Interlocked.Increment(ref _serial);var value=request with{RequestId=id};
        await FrameCodec.WriteJsonAsync(Stream,op,value);
        return await Wait(p=>p.Opcode>=1000&&p.Json<Versioned>().RequestId==id,timeoutMs);
    }
    public async Task<ActionResult> Action<T>(ushort op,T request,int timeoutMs=5000)where T:Versioned
    {var p=await Request(op,request,timeoutMs);Check.Equal(Op.Result,p.Opcode,"Action response opcode");var result=p.Json<ActionResult>();Check.Equal(op,result.RequestOpcode,"Action request opcode");return result;}
    public async Task<WorldSnapshot> Snapshot(Func<WorldSnapshot,bool>? predicate=null,int timeoutMs=5000,long afterTick=-1)
    {
        var p=await Wait(p=>p.Opcode==Op.WorldSnapshot&&p.Json<WorldSnapshot>() is var s&&s.Tick>afterTick&&(predicate==null||predicate(s)),timeoutMs);return p.Json<WorldSnapshot>();
    }
    public async Task<WorldSnapshot> Fresh(Func<WorldSnapshot,bool>? predicate=null,int timeoutMs=5000)=>await Snapshot(predicate,timeoutMs,Latest?.Tick??-1);
    public async Task<AuthResult> Register(string username)
    {
        var p=await Request(Op.AuthRegister,new AuthRequest{Username=username,Password=Fixture.Password});Check.Equal(Op.AuthResult,p.Opcode,"Register opcode");var r=p.Json<AuthResult>();Check.True(r.Success,"Register "+r.Error);Check.Equal(username,r.Username,"Registered account identity");Check.True(r.Token.Length>=32,"Session token entropy length");return r;
    }
    public async Task<uint> Create(string name)
    {
        var p=await Request(Op.CharacterCreate,new CharacterCreateRequest{Name=name});
        if(p.Opcode==Op.Result)Check.Success(p.Json<ActionResult>(),"Create character");
        var list=(await Request(Op.CharacterList,new EmptyRequest())).Json<CharacterListResult>();Check.True(list.Success,"Character list success");var c=list.Characters.Single(c=>c.Name==name);Check.True(c.Id>0,"Character assigned identity");Check.Equal((uint)1011,c.AppearanceId,"Character appearance retained");return c.Id;
    }
    public async Task<WorldSnapshot> Select(uint id){Check.Success(await Action(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}),"Select character");return await Fresh(s=>s.SelfId==id&&s.Players.Any(p=>p.Id==id));}
    public async ValueTask DisposeAsync(){if(_disposed)return;_disposed=true;_stop.Cancel();_client.Dispose();try{await _reader;}catch{} _stop.Dispose();}
}

sealed class Fixture:IAsyncDisposable
{
    // Synthetic fixture credential. Never use a real account or network endpoint.
    public const string Password="LocalQa-Only-42!";
    public string Root{get;}=Path.Combine(Path.GetTempPath(),"jianxia2-network-qa-"+Guid.NewGuid().ToString("N"));
    public GameServer Server{get;private set;}=null!;
    public GameRules Rules{get;}
    public Func<ServerOptions,ServerOptions>? ConfigureOptions {get;set;}
    private readonly string? _navigation;
    public Fixture(GameRules? rules=null,string? navigation=null){Rules=rules??QuietRules;_navigation=navigation;Directory.CreateDirectory(Root);}
    public static GameRules QuietRules=>new(){TickSeconds=.05f,MonsterSpawns=[],ChatCooldownMs=700};
    public async Task Start()
    {
        var rulesPath=Path.Combine(Root,"rules.json");File.WriteAllBytes(rulesPath,WireJson.Encode(Rules));
        string? navPath=null;if(_navigation!=null){navPath=Path.Combine(Root,"nav.json");File.WriteAllText(navPath,_navigation);}
        var options=new ServerOptions{Port=0,DataDirectory=Path.Combine(Root,"data"),RulesPath=rulesPath,NavigationPath=navPath};
        Server=new(ConfigureOptions?.Invoke(options)??options);await Server.StartAsync();Check.True(Server.Port>0,"Ephemeral TCP port bound");
    }
    public Task<TcpPeer> Peer()=>TcpPeer.Connect(Server.Port);
    public async Task Restart(Action<JsonObject>? offlineFixture=null){await Server.DisposeAsync();if(offlineFixture!=null){string path=Path.Combine(Root,"data","state.json");var data=JsonNode.Parse(File.ReadAllText(path))!.AsObject();offlineFixture(data);File.WriteAllText(path,data.ToJsonString(WireJson.Options));}await Start();}
    public async ValueTask DisposeAsync(){if(Server!=null)await Server.DisposeAsync();try{Directory.Delete(Root,true);}catch(IOException){}}
}

sealed class BytewiseStream:MemoryStream
{
    public BytewiseStream(byte[] bytes):base(bytes){}
    public override ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default)=>base.ReadAsync(buffer[..Math.Min(1,buffer.Length)],token);
}
