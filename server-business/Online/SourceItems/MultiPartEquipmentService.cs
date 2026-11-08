using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;

public enum MultiPartMoveAction { Equip, Unequip }
public sealed record MultiPartMoveRequest(long RequestId,long StoreRevision,string AggregateSha256,string InstanceId,int Generation,MultiPartMoveAction Action);
public sealed record MultiPartMoveTicket(Guid Token,long ExpiresAtMilliseconds);

// Server-side service entry, not registered with a TCP opcode. The caller owns the
// authenticated lease and shared host lock; NPC reward issuance is deliberately absent.
public sealed class MultiPartEquipmentService:IDisposable
{
    readonly object gate;readonly FreshCombatQuestStore store;readonly AggregateLease lease;
    readonly Func<bool> active;readonly Func<long> clock;readonly string owner;readonly long connection;
    long watermark,lastClock;bool closed;Pending? pending;
    sealed record Pending(MultiPartMoveTicket Ticket,MultiPartMoveRequest Request,CombatQuestSnapshot Root);
    public MultiPartEquipmentService(object hostGate,FreshCombatQuestStore store,AggregateLease authenticatedLease,Func<bool> isCurrentSession,Func<long>? milliseconds=null)
    {
        ArgumentNullException.ThrowIfNull(hostGate);ArgumentNullException.ThrowIfNull(store);ArgumentNullException.ThrowIfNull(authenticatedLease);ArgumentNullException.ThrowIfNull(isCurrentSession);
        gate=hostGate;this.store=store;lease=authenticatedLease;active=isCurrentSession;clock=milliseconds??(()=>Environment.TickCount64);
        lock(gate){var root=store.Read();if(!store.IsMultiPartEquipmentProfile)throw new InvalidOperationException("multipart_service_profile");owner=root.CharacterId;connection=root.ConnectionGeneration;}
    }
    long Now(){long n=clock();if(n<0||n<lastClock)throw new InvalidOperationException("multipart_service_clock");lastClock=n;return n;}
    CombatQuestSnapshot Capture()
    {
        if(closed||!active())throw new InvalidOperationException("multipart_service_retired");
        var root=store.Read();if(root.CharacterId!=owner||root.ConnectionGeneration!=connection||root.PlayerLife?.Hp is not >0)throw new InvalidOperationException("multipart_service_scope");return root;
    }
    void Sequence(long id){if(id<1||id<=watermark)throw new InvalidOperationException("multipart_service_sequence");watermark=id;}
    public MultiPartMoveTicket Prepare(MultiPartMoveRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        lock(gate)
        {
            pending=null;var root=Capture();Sequence(request.RequestId);
            var p=root.MultiEquipment;var i=p?.Instance;
            if(!Enum.IsDefined(request.Action)||root.StoreRevision!=request.StoreRevision||root.AggregateSha256!=request.AggregateSha256||i is null||i.InstanceId!=request.InstanceId||i.Generation!=request.Generation||p!.Locations[0]!=(request.Action==MultiPartMoveAction.Equip?"bag:0":"worn:2"))throw new InvalidOperationException("multipart_service_request");
            var ticket=new MultiPartMoveTicket(Guid.NewGuid(),checked(Now()+10_000));pending=new(ticket,request,root);return ticket;
        }
    }
    // The client can return only the ticket: action, identity and root are server-captured.
    public CombatQuestSnapshot Confirm(long requestId,Guid ticket)
    {
        lock(gate)
        {
            var cap=pending;pending=null;var root=Capture();Sequence(requestId);
            if(cap is null||ticket==Guid.Empty||ticket!=cap.Ticket.Token||Now()>=cap.Ticket.ExpiresAtMilliseconds||!ReferenceEquals(root,cap.Root))throw new InvalidOperationException("multipart_service_ticket");
            string operation=Guid.NewGuid().ToString("N");var r=cap.Request;
            return r.Action==MultiPartMoveAction.Equip?store.EquipMultiPartTrainingWeapon(lease,root,operation,r.InstanceId,r.Generation):store.UnequipMultiPartTrainingWeapon(lease,root,operation,r.InstanceId,r.Generation);
        }
    }
    public void Cancel(){lock(gate){pending=null;}}
    public void Dispose(){lock(gate){pending=null;closed=true;}}
}
