using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatProcess;

namespace XinWuLin.NewCombatDemo;

/// <summary>Explicit trusted-local service mode. No damage calculation or combat-journal write here.</summary>
public sealed class ServiceSession : IDisposable
{
    private readonly string parent, dotnet, application;
    private readonly ClientOutbox outbox;
    private PipeClient? pipe;
    private Guid? selected;
    private bool disposed, storageBlocked;
    public bool Busy { get; private set; }
    public long Generation { get; private set; }
    public ArenaSnapshot? Snapshot { get; private set; }
    public Reply? LastReceiptReply { get; private set; }
    public Request? Pending => outbox.Pending;
    public string Status { get; private set; } = "Service not connected.";
    public bool CanNew => !disposed && !Busy && !storageBlocked && Pending is null && pipe is not null;
    public bool CanAttack => CanNew && Snapshot is not null && Snapshot.Actors.All(x => x.CurrentHp > 0);
    public bool CanRetry => !disposed && !Busy && !storageBlocked && Pending is not null && pipe is not null;
    public Guid? RememberedScenario => Pending?.ScenarioId ?? Snapshot?.ScenarioId ?? outbox.LastReply?.ScenarioId;
    // Explicit QA scene only: observe the real service reply before durable acknowledgment.
    internal Action<Reply>? BeforeAcknowledgmentForTest { get; set; }

    public ServiceSession(string ownedParent, string dotnetExecutable, string serviceApplication)
    {
        parent=Path.GetFullPath(ownedParent);dotnet=Path.GetFullPath(dotnetExecutable);application=Path.GetFullPath(serviceApplication);
        outbox=ClientOutbox.OpenOrCreate(parent);
    }
    public void InvalidateHeldInput() => Generation++;
    public bool Reconnect()
    {
        if(disposed||Busy)return false;
        Generation++;Snapshot=null;selected=null;
        pipe?.Dispose();pipe=null;
        try
        {
            outbox.Recover();storageBlocked=false;
            pipe=PipeClient.Start(dotnet,application,parent);
            Status=Pending is null?"Connected. Open/read verifies current HP; saved receipts are historical.":
                $"Retained {Pending.Operation} {Pending.RequestId}. Only retry can resolve it.";
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {storageBlocked=true;Status="Reconnect blocked: "+e.GetType().Name;return false;}
    }
    public Task<bool> Create(int firstLevel,int secondLevel,uint seed)
    {
        Guid id=Guid.NewGuid();return Submit(new(Protocol.Version,id,Operation.Create,id,firstLevel,secondLevel,seed));
    }
    public Task<bool> Open(Guid scenario) => Submit(new(Protocol.Version,Guid.NewGuid(),Operation.Open,scenario));
    public Task<bool> Read()
    {
        Guid? scenario=RememberedScenario;
        return scenario is null?Task.FromResult(false):Submit(new(Protocol.Version,Guid.NewGuid(),Operation.Read,scenario.Value));
    }
    public Task<bool> Attack(int slot)
    {
        if(!CanAttack||slot is <0 or >1)return Task.FromResult(false);
        var s=Snapshot!;
        return Submit(new(Protocol.Version,Guid.NewGuid(),Operation.Attack,s.ScenarioId,AttackerSlot:slot,
            ExpectedArenaRevision:s.Revision,ExpectedAttackerRevision:s.Actors[slot].Revision,ExpectedTargetRevision:s.Actors[1-slot].Revision));
    }
    public Task<bool> Retry() => CanRetry?Resolve(null):Task.FromResult(false);
    private Task<bool> Submit(Request request)
    {
        if(!CanNew||!Protocol.ShapeValid(request))return Task.FromResult(false);
        return Resolve(request);
    }
    private async Task<bool> Resolve(Request? newRequest)
    {
        Busy=true;Generation++;Snapshot=null;
        try
        {
            if(newRequest is not null)outbox.Prepare(newRequest);
            Request request=outbox.Pending??throw new InvalidOperationException("no_pending_request");
            if((request.Operation is Operation.Attack or Operation.Read)&&selected!=request.ScenarioId)
            {
                Reply? open=await pipe!.Exchange(new(Protocol.Version,Guid.NewGuid(),Operation.Open,request.ScenarioId));
                if(disposed)return false;
                if(open is null||open.Kind!=ReplyKind.Opened)
                {Status="Cannot verify service selection. Exact request stays pending.";return false;}
                selected=request.ScenarioId;
            }
            Reply? reply=await pipe!.Exchange(request);
            if(disposed)return false;
            if(reply is null){Status="Service reply unavailable. Reconnect then retry the retained request.";return false;}
            if(!reply.Terminal){Status=reply.Kind+": "+reply.Code+". Exact request stays pending.";return false;}
            BeforeAcknowledgmentForTest?.Invoke(reply);
            outbox.Acknowledge(reply);
            // Publish UI state only after the exact terminal reply has a durable client ack.
            Snapshot=reply.Snapshot;if(reply.Snapshot is not null)selected=reply.ScenarioId;
            if(reply.Receipt is not null)LastReceiptReply=reply;
            else if(LastReceiptReply?.ScenarioId!=reply.ScenarioId)LastReceiptReply=null;
            Status=reply.Kind+": "+reply.Code;
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or System.Text.Json.JsonException)
        {storageBlocked=true;Status="Client storage/operation unresolved: "+e.GetType().Name+". Reconnect to reread; no request is discarded.";return false;}
        finally
        {
            Busy=false;
            if(disposed){pipe?.Dispose();pipe=null;outbox.Dispose();}
        }
    }
    public void Dispose()
    {
        if(disposed)return;disposed=true;Generation++;
        // Never dispose the pipe semaphore underneath an Exchange continuation. A request
        // already flushed stays pending if the UI exits while its response is in flight.
        if(!Busy){pipe?.Dispose();pipe=null;outbox.Dispose();}
    }
}
