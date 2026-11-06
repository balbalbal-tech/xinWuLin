using System.Runtime.CompilerServices;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldProcess;

[assembly: InternalsVisibleTo("Tests")]
[assembly: InternalsVisibleTo("NewCombatWorldClientApp")]
namespace XinWuLin.NewCombatWorldClient;

public sealed record ClientAttempt(bool Accepted,bool Pending,string Code,WorldReply? Reply);
internal static class WorldClientTestHooks
{
    internal static Action<WorldReply>? BeforeAcknowledgment=null;
}

public sealed class WorldClientSession:IDisposable
{
    private readonly object gate=new();private readonly WorldOutbox outbox;private WorldPipeClient pipe;
    private readonly string dotnet,app,worldPath;private bool blocked,disposed;
    private WorldSnapshot current;
    public WorldSnapshot Current{get{lock(gate)return current;}}
    public WorldRequest? Pending{get{lock(gate)return outbox.Pending;}}
    public WorldReply? LastReply{get{lock(gate)return outbox.LastReply;}}
    public bool CanAct{get{lock(gate)return !disposed&&!blocked&&outbox.Pending is null;}}
    public string OutboxPath=>outbox.RootPath;
    public int ServiceProcessId=>pipe.ProcessId;
    private WorldClientSession(WorldOutbox store,WorldPipeClient transport,string host,string service,string path)
    {outbox=store;pipe=transport;dotnet=host;app=service;worldPath=path;current=transport.Welcome;}
    public static WorldClientSession Open(string dotnetPath,string serviceApp,string exactWorldPath,string ownedClientParent,string? witness=null)
    {
        var transport=WorldPipeClient.Start(dotnetPath,serviceApp,exactWorldPath,witness);
        try{var store=WorldOutbox.OpenOrCreate(ownedClientParent,transport.Welcome);return new(store,transport,Path.GetFullPath(dotnetPath),Path.GetFullPath(serviceApp),Path.GetFullPath(exactWorldPath));}
        catch{transport.Dispose();throw;}
    }
    public ClientAttempt Act(WorldAction action)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);if(blocked)return new(false,outbox.Pending is not null,"recovery_required",null);
            try
            {
                outbox.Recover();if(outbox.Pending is not null)return new(false,true,"original_request_still_pending",null);
                var request=WorldWire.Request(current,action);outbox.Prepare(current,request);return SendPending();
            }
            catch(Exception e)when(Recoverable(e)){blocked=true;return new(false,true,"request_outcome_requires_recovery:"+e.GetType().Name,null);}
        }
    }
    public ClientAttempt Retry()
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            try{outbox.Recover();if(outbox.Pending is null){blocked=false;return new(false,false,"no_pending_request",null);}return SendPending();}
            catch(Exception e)when(Recoverable(e)){blocked=true;return new(false,true,"retry_requires_recovery:"+e.GetType().Name,null);}
        }
    }
    private ClientAttempt SendPending()
    {
        var request=outbox.Pending??throw new InvalidOperationException("pending_required");var observation=outbox.PendingObservation??throw new InvalidDataException("observation_required");
        var reply=pipe.Exchange(request);
        if(!ClientCorrelation.Terminal(reply)){blocked=false;return new(false,true,reply.Code,reply);}
        if(!ClientCorrelation.ReplyMatches(outbox.Binding,observation,request,reply))throw new InvalidDataException("terminal_reply_does_not_match_intent");
        WorldClientTestHooks.BeforeAcknowledgment?.Invoke(reply);outbox.Acknowledge(reply);
        // Only a verified persisted ack publishes a terminal state to the caller.
        current=reply.Current!;blocked=false;return new(reply.Kind is WorldReplyKind.Committed or WorldReplyKind.Replay,false,reply.Code,reply);
    }
    public ClientAttempt ReadCurrent()
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            try
            {
                outbox.Recover();var reply=pipe.Exchange(WorldWire.Request(current,WorldAction.Read));
                if(reply.Kind!=WorldReplyKind.Snapshot||reply.Current is null||!outbox.Binding.Matches(reply.Current))return new(false,outbox.Pending is not null,reply.Code,reply);
                current=reply.Current;blocked=false;return new(true,outbox.Pending is not null,"read_does_not_abandon_pending",reply);
            }
            catch(Exception e)when(Recoverable(e)){blocked=true;return new(false,true,"read_requires_recovery:"+e.GetType().Name,null);}
        }
    }
    public ClientAttempt Reconnect(string? witness=null)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);blocked=true;
            try
            {
                pipe.Dispose();var next=WorldPipeClient.Start(dotnet,app,worldPath,witness);
                if(!outbox.Binding.Matches(next.Welcome)){next.Dispose();throw new InvalidDataException("reconnected_world_mismatch");}
                pipe=next;outbox.Recover();current=next.Welcome;blocked=false;return new(true,outbox.Pending is not null,"reconnected_original_identity_retained",null);
            }
            catch(Exception e)when(Recoverable(e)){return new(false,true,"reconnect_requires_recovery:"+e.GetType().Name,null);}
        }
    }
    private static bool Recoverable(Exception e)=>e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidOperationException or ArgumentException or TimeoutException;
    public void Dispose(){lock(gate){if(disposed)return;disposed=true;try{pipe.Dispose();}finally{outbox.Dispose();}}}
}
