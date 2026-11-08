using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using Jianxia2.Shared.ConfiguredWorld;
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
            var ticket=new MultiPartMoveTicket(Guid.NewGuid(),checked(Now()+NewMultiPartEquipmentProtocol.CapabilityLifetimeMilliseconds));pending=new(ticket,request,root);return ticket;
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
    // Compiled byte boundary for an authenticated service instance; no global opcode route.
    public byte[] HandleFrame(ReadOnlySpan<byte> frame)
    {
        var request=NewMultiPartEquipmentProtocol.Decode(frame);
        lock(gate)
        {
            NewMultiPartEquipmentReply Reply(NewMultiPartReplyCode code,Guid ticket=default,int lifetime=0,NewMultiPartEquipmentView? state=null)=>new(1,NewMultiPartEquipmentProtocol.Mode,request.RequestId,code,ticket,lifetime,state);
            static NewMultiPartEquipmentView View(CombatQuestSnapshot root)
            {
                var p=root.MultiEquipment??throw new InvalidOperationException("multipart_view_partition");var i=p.Instance??throw new InvalidOperationException("multipart_view_instance");
                var receipt=p.Moves is{} moves&&!moves.IsDefaultOrEmpty?moves[^1]:p.Claim??throw new InvalidOperationException("multipart_view_claim");
                return new(root.StoreRevision,root.AggregateSha256,i.InstanceId,i.Generation,p.Locations[0],receipt.ReceiptSha256);
            }
            bool committed=false;
            try
            {
                NewMultiPartEquipmentReply reply;
                if(request.Operation==NewMultiPartOperation.Prepare)
                {
                    var ticket=Prepare(new(request.RequestId,request.StoreRevision,request.AggregateSha256,request.InstanceId,request.Generation,request.Action==NewMultiPartAction.Equip?MultiPartMoveAction.Equip:MultiPartMoveAction.Unequip));
                    reply=Reply(NewMultiPartReplyCode.Prepared,ticket.Token,NewMultiPartEquipmentProtocol.CapabilityLifetimeMilliseconds,View(Capture()));
                }
                else if(request.Operation==NewMultiPartOperation.Confirm)
                {
                    var root=Confirm(request.RequestId,request.Ticket);committed=true;reply=Reply(NewMultiPartReplyCode.Committed,state:View(root));
                }
                else {pending=null;_=Capture();Sequence(request.RequestId);reply=Reply(NewMultiPartReplyCode.Cancelled);}
                return NewMultiPartEquipmentProtocol.EncodeReply(reply);
            }
            catch(Exception e) when(e is InvalidOperationException or QuestStoreConflictException or QuestStoreFaultedException or IOException)
            {
                pending=null;bool unknown=committed||store.IsFaulted||e is QuestStoreFaultedException;
                if(unknown)closed=true;
                return NewMultiPartEquipmentProtocol.EncodeReply(Reply(unknown?NewMultiPartReplyCode.OutcomeUnknown:NewMultiPartReplyCode.Rejected));
            }
        }
    }
    public void Cancel(){lock(gate){pending=null;}}
    public void Dispose(){lock(gate){pending=null;closed=true;}}
}
