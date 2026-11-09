using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31Combat;
using XinWuLin.NewQuest1201.Persistence;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.SourceItems;

public enum CombinedMoveAction { Equip, Unequip, Claim }
public sealed record CombinedMoveRequest(long RequestId,long StoreRevision,string AggregateSha256,string InstanceId,int Generation,CombinedMoveAction Action);
public sealed record CombinedMoveTicket(Guid Token,long ExpiresAtMilliseconds);

// Server-side service entry, not registered with a TCP opcode. The caller owns the
// authenticated map capability and shared host lock. Claim is a fixed-source,
// once-per-character training item, not an NPC reward or arbitrary item grant.
internal sealed class CombinedEquipmentService:IDisposable
{
    readonly object gate;readonly CombinedMapEntrySession map;
    readonly Func<long> clock;readonly string owner;readonly long connection;
    long watermark,lastClock;bool closed;Pending? pending;
    sealed record Pending(CombinedMoveTicket Ticket,CombinedMoveRequest Request,CombatQuestSnapshot Root);
    internal CombinedEquipmentService(CombinedMapEntrySession entered,Func<long>? milliseconds=null)
    {
        ArgumentNullException.ThrowIfNull(entered);map=entered;gate=map.Gate;clock=milliseconds??(()=>Environment.TickCount64);
        lock(gate){var root=map.ReadCurrent();owner=root.CharacterId;connection=root.ConnectionGeneration;}
    }
    long Now(){long n=clock();if(n<0||n<lastClock)throw new InvalidOperationException("combined_service_clock");lastClock=n;return n;}
    CombatQuestSnapshot Capture()
    {
        if(closed)throw new InvalidOperationException("combined_service_retired");
        var root=map.ReadCurrent();if(root.CharacterId!=owner||root.ConnectionGeneration!=connection||root.PlayerLife?.Hp is not >0)throw new InvalidOperationException("combined_service_scope");return root;
    }
    void Sequence(long id){if(id<1||id<=watermark)throw new InvalidOperationException("combined_service_sequence");watermark=id;}
    public CombinedMoveTicket Prepare(CombinedMoveRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        lock(gate)
        {
            pending=null;var root=Capture();Sequence(request.RequestId);
            var p=root.MultiEquipment;var i=p?.Instance;
            if(!Enum.IsDefined(request.Action)||root.StoreRevision!=request.StoreRevision||root.AggregateSha256!=request.AggregateSha256||(request.Action==CombinedMoveAction.Claim?p is not{Version:1,Revision:0,Instance:null,Claim:null}||request.InstanceId!=""||request.Generation!=0:i is null||i.InstanceId!=request.InstanceId||i.Generation!=request.Generation||p!.Locations[0]!=(request.Action==CombinedMoveAction.Equip?"bag:0":"worn:2")))throw new InvalidOperationException("combined_service_request");
            var ticket=new CombinedMoveTicket(Guid.NewGuid(),checked(Now()+NewCombinedEquipmentProtocol.CapabilityLifetimeMilliseconds));pending=new(ticket,request,root);return ticket;
        }
    }
    // The client can return only the ticket: action, identity and root are server-captured.
    public CombatQuestSnapshot Confirm(long requestId,Guid ticket)
    {
        lock(gate)
        {
            var cap=pending;pending=null;var root=Capture();Sequence(requestId);
            if(cap is null||ticket==Guid.Empty||ticket!=cap.Ticket.Token||Now()>=cap.Ticket.ExpiresAtMilliseconds||!ReferenceEquals(root,cap.Root))throw new InvalidOperationException("combined_service_ticket");
            string operation=Guid.NewGuid().ToString("N");var r=cap.Request;
            if(r.Action==CombinedMoveAction.Claim)return map.WithCurrent((store,lease,journal,current)=>store.ClaimCombinedTrainingWeapon(lease,root,operation));
            return r.Action==CombinedMoveAction.Equip?map.WithCurrent((store,lease,journal,current)=>store.EquipCombinedTrainingWeapon(lease,root,operation,r.InstanceId,r.Generation)):map.WithCurrent((store,lease,journal,current)=>store.UnequipCombinedTrainingWeapon(lease,root,operation,r.InstanceId,r.Generation));
        }
    }
    // Both initial Join and later replies use the same actual owned-instance check.
    internal static NewCombinedEquipmentView View(CombatQuestSnapshot root)
    {
        var p=root.MultiEquipment??throw new InvalidOperationException("combined_view_partition");
        var i=p.Instance??throw new InvalidOperationException("combined_view_instance");
        var claim=p.Claim??throw new InvalidOperationException("combined_view_claim");
        NewOwnedTrainingWeaponPolicy.Validate(i,root.CharacterId,claim.ReceiptSha256);
        if(i.SourceRowSha256!=NewCombinedEquipmentSource.RowSha256||NewOwnedTrainingWeaponPolicy.FileSha256!=NewCombinedEquipmentSource.TableSha256||p.Locations.Length!=1||p.Locations[0] is not("bag:0" or "worn:2"))throw new InvalidDataException("combined_display_source_identity");
        var receipt=p.Moves is{} moves&&!moves.IsDefaultOrEmpty?moves[^1]:claim;
        return new(root.StoreRevision,root.AggregateSha256,i.InstanceId,i.Generation,p.Locations[0],receipt.ReceiptSha256);
    }
    // Compiled byte boundary for an authenticated service instance; no global opcode route.
    public byte[] HandleFrame(ReadOnlySpan<byte> frame)
    {
        var request=NewCombinedEquipmentProtocol.Decode(frame);
        lock(gate)
        {
            NewCombinedEquipmentReply Reply(NewCombinedReplyCode code,Guid ticket=default,int lifetime=0,NewCombinedEquipmentView? state=null)=>new(1,NewCombinedEquipmentProtocol.Mode,request.RequestId,code,ticket,lifetime,state);
            bool committed=false;
            try
            {
                NewCombinedEquipmentReply reply;
                if(request.Operation==NewCombinedOperation.Prepare)
                {
                    var ticket=Prepare(new(request.RequestId,request.StoreRevision,request.AggregateSha256,request.InstanceId,request.Generation,request.Action==NewCombinedAction.Claim?CombinedMoveAction.Claim:request.Action==NewCombinedAction.Equip?CombinedMoveAction.Equip:CombinedMoveAction.Unequip));
                    reply=Reply(NewCombinedReplyCode.Prepared,ticket.Token,NewCombinedEquipmentProtocol.CapabilityLifetimeMilliseconds,request.Action==NewCombinedAction.Claim?null:View(Capture()));
                }
                else if(request.Operation==NewCombinedOperation.Confirm)
                {
                    var root=Confirm(request.RequestId,request.Ticket);committed=true;reply=Reply(NewCombinedReplyCode.Committed,state:View(root));
                }
                else {pending=null;_=Capture();Sequence(request.RequestId);reply=Reply(NewCombinedReplyCode.Cancelled);}
                return NewCombinedEquipmentProtocol.EncodeReply(reply);
            }
            catch(Exception e) when(e is InvalidOperationException or QuestStoreConflictException or QuestStoreFaultedException or IOException)
            {
                pending=null;bool unknown=committed||map.IsFaulted||e is QuestStoreFaultedException;
                if(unknown)closed=true;
                return NewCombinedEquipmentProtocol.EncodeReply(Reply(unknown?NewCombinedReplyCode.OutcomeUnknown:NewCombinedReplyCode.Rejected));
            }
        }
    }
    public void Cancel(){lock(gate){pending=null;}}
    public void Dispose(){lock(gate){pending=null;closed=true;}}
}
