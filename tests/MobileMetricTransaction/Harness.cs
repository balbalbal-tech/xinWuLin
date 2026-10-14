using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;

internal sealed class TestClock:TimeProvider
{
    long ticks;
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>Interlocked.Read(ref ticks);
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal void Advance(long milliseconds)=>Interlocked.Add(ref ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));
    // Host production loop uses the same clock but does not race explicit polls.
    // Only the test invokes the real host PollMobileBootstrapOnce/Breathe seam.
    public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
    sealed class InertTimer:ITimer
    {public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
internal sealed class Wire:IDisposable
{
    internal readonly GameConnection Connection=new();
    internal readonly List<Packet> Observed=[];
    internal string Account="u"+Guid.NewGuid().ToString("N")[..16];
    internal readonly string Password=Guid.NewGuid().ToString("N");
    internal AuthResult? Authentication;
    internal async Task Connect(BusinessServer host){Observed.Clear();if(!await Connection.ConnectAsync("127.0.0.1",host.Port))throw new IOException("connect_failed");}
    internal async Task<AuthResult> Authenticate(bool register=true)
    {Authentication=(await Call(register?Op.AuthRegister:Op.AuthLogin,new AuthRequest{Username=Account,Password=Password})).Json<AuthResult>();return Authentication;}
    internal async Task<AdventureCreateResult> Create(string name)=>
        (await Call(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version})).Json<AdventureCreateResult>();
    internal async Task<ActionResult> Select(uint id)=>(await Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>();
    internal async Task<ActionResult> Leave()=>(await Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>();
    internal void Pump(){while(Connection.Incoming.TryDequeue(out var p))Observed.Add(p);}
    internal async Task Until(Func<bool> predicate,int timeout=5000)
    {long deadline=Environment.TickCount64+timeout;while(true){Pump();if(predicate())return;if(Environment.TickCount64>=deadline)throw new TimeoutException("wire_wait:"+Connection.CloseReason);await Task.Delay(2);}}
    internal async Task Ready(){int old=Observed.Count(p=>p.Opcode==82);await Connection.SendPacketAsync(new(45,[]));await Until(()=>Observed.Count(p=>p.Opcode==82)>old);}
    internal async Task<Packet> Call(ushort opcode,Versioned request)
    {
        string id=Guid.NewGuid().ToString("N");await Connection.SendAsync(opcode,request with{RequestId=id});
        Packet? found=null;await Until(()=>{foreach(var p in Observed.Where(p=>p.Opcode>=1000)){using var j=JsonDocument.Parse(p.Payload);if(j.RootElement.TryGetProperty("requestId",out var rid)&&rid.GetString()==id){found=p;return true;}}return false;});return found!;
    }
    public void Dispose()=>Connection.Dispose();
}
internal static class Assertions
{
 internal static long Count;
 internal static readonly List<string> Groups=[];
 internal static void Check(bool value,string name){Count++;if(!value)throw new InvalidOperationException("ASSERT:"+name);}
 internal static void Group(string name){Groups.Add(name);Console.WriteLine("PASS "+name+" assertions="+Count);}
 internal static object? Read(object value,string property)=>value.GetType().GetProperty(property,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)?.GetValue(value)??value.GetType().GetField(property,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)?.GetValue(value);
 internal static string Sha(string path)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
