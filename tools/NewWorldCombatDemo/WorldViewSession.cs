using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldClient;
using XinWuLin.NewCombatWorldProcess;
namespace XinWuLin.NewWorldCombatDemo;

// UI-thread facade over the serialized real client. All blocking pipe work is off the UI thread.
public sealed class WorldViewSession:IDisposable
{
    private WorldClientSession? client;private bool disposed,blocked;
    private readonly string dotnet,app,world,parent;private readonly string? witness;
    public bool Busy{get;private set;}
    public long Generation{get;private set;}
    public WorldSnapshot? Snapshot{get;private set;}
    public WorldRequest? Pending{get;private set;}
    public WorldReply? LastReply{get;private set;}
    public string Status{get;private set;}="Not connected.";
    public bool CanAct=>!disposed&&!Busy&&!blocked&&client is not null&&Pending is null;
    public bool CanOperate=>!disposed&&!Busy&&client is not null;
    public bool CanReconnect=>!disposed&&!Busy;
    public WorldViewSession(string dotnetPath,string serviceApp,string exactWorld,string ownedClientParent,string? serviceWitness=null)
    {dotnet=dotnetPath;app=serviceApp;world=exactWorld;parent=ownedClientParent;witness=serviceWitness;}
    public void InvalidateHeldInput()=>Generation++;
    public async Task<bool> Connect()
    {
        if(!CanReconnect)return false;
        if(client is not null)return await Run(c=>c.Reconnect());
        Busy=true;Generation++;Status="Opening explicit NEW world...";
        try
        {
            var next=await Task.Run(()=>WorldClientSession.Open(dotnet,app,world,parent,witness));
            if(disposed){next.Dispose();return false;}
            client=next;Snapshot=next.Current;Pending=next.Pending;LastReply=next.LastReply;blocked=!next.CanAct&&Pending is null;
            Status=Pending is null?"Connected to NEW local service.":"Original saved intent still pending. Retry to resolve it.";return true;
        }
        catch(Exception e)when(Recoverable(e)){blocked=true;Status="Open blocked: "+e.GetType().Name;return false;}
        finally{Busy=false;}
    }
    public Task<bool> Act(WorldAction action)=>CanAct?Run(c=>c.Act(action)):Task.FromResult(false);
    public Task<bool> Retry()=>CanOperate?Run(c=>c.Retry()):Task.FromResult(false);
    public Task<bool> Read()=>CanOperate?Run(c=>c.ReadCurrent()):Task.FromResult(false);
    private async Task<bool> Run(Func<WorldClientSession,ClientAttempt> operation)
    {
        if(!CanOperate)return false;var active=client!;Busy=true;Generation++;Status="Waiting for NEW service...";
        try
        {
            var result=await Task.Run(()=>
            {var a=operation(active);return(a,s:active.Current,p:active.Pending,r:active.LastReply,can:active.CanAct);});
            if(disposed)return false;
            Snapshot=result.s;Pending=result.p;LastReply=result.r;blocked=!result.can&&Pending is null;Status=result.a.Code;
            return result.a.Accepted;
        }
        catch(Exception e)when(Recoverable(e)){blocked=true;Status="Operation requires recovery: "+e.GetType().Name;return false;}
        finally{Busy=false;if(disposed){active.Dispose();client=null;}}
    }
    private static bool Recoverable(Exception e)=>e is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or TimeoutException or System.Text.Json.JsonException or System.ComponentModel.Win32Exception;
    public void Dispose()
    {
        if(disposed)return;disposed=true;Generation++;
        // Never interrupt an exchange between intent publication and its acknowledgement.
        if(!Busy){client?.Dispose();client=null;}
    }
}
