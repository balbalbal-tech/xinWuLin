using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed record BandageDiscardResult(bool Accepted,bool Saved,string Code,bool WasReplay=false,OrdinaryBandageDiscardAck? Ack=null,string Outcome="unknown");
internal sealed partial class OrdinaryStorageService
{
    internal BandageDiscardResult DiscardBandage(StorageCaller c,OrdinaryBandageDiscardRequest request)
    {
        bool knownUncommitted=false;
        BandageDiscardResult Deny(string reason)=>new(false,IsSaved&&saved(),reason,Outcome:knownUncommitted&&!faulted?"rejected":"unknown");
        if(!Owner(c,out var held,out var actor,out var code))return Deny(code);
        if(!OrdinaryBagMovePolicy.OrdinaryOwner(state,held))return Deny("bandage_discard_owner_unsupported");
        var q=request.Command;
        if(!OrdinaryCraftingPolicy.RequestValid(request.RequestId)||!OrdinaryBandageDiscardRules.Shape(q)||q.Generation!=c.Generation)return Deny("bandage_discard_invalid");
        code=Gate(c,held);if(code.Length!=0)return Deny(code);
        if(held.OrdinaryStorage?.EmptyMoves?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("storage_request_id_conflict");
        if(held.BandageUses?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bandage_discard_id_conflict");
        var prior=held.BandageDiscards?.Receipts.SingleOrDefault(r=>r.RequestId==request.RequestId);
        if(prior is not null)
        {
            if(prior.Command!=q)return Deny("bandage_discard_id_conflict");
            if(View(c) is null)Open(c);
            return new(true,IsSaved&&saved(),"",true,new(prior.RequestId,prior.Command,prior.Command.ExpectedDiscardRevision+1),"committed");
        }
        knownUncommitted=true;
        if(held.OrdinaryStorage?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bandage_discard_id_conflict");
        if(!sessions.TryGetValue(c.OwnerToken,out var session)||session.Token!=request.Session||session.Character!=c.CharacterId||session.Generation!=c.Generation||session.Revision!=held.Revision||session.Position!=held.Position)return Deny("storage_session_stale");
        if(executing||!IsSaved||!saved())return Deny("storage_save_pending");
        if(q.ExpectedPlayerRevision!=held.Revision||q.ExpectedActorRevision!=actor.Revision||q.ExpectedDiscardRevision!=(held.BandageDiscards?.Receipts.Count??0))return Deny("storage_revision_stale");
        if(held.Revision>=AdventureInitialPolicy.MaximumRevision-OrdinaryStoragePolicy.ReservedRevisions(held)||actor.Revision>=long.MaxValue-OrdinaryStoragePolicy.ReservedRevisions(held))return Deny("storage_revision_exhausted");
        if(q.ExpectedDiscardRevision>=OrdinaryBandageDiscardRules.MaximumReceipts)return Deny("bandage_discard_history_full");
        if(q.BagCell>=held.Inventory.BagSlots.Count||held.Inventory.BagSlots[q.BagCell]!=q.InstanceId||!OrdinaryBandageDiscardPolicy.Eligible(held,q.InstanceId))return Deny("bandage_discard_item_changed");
        if(held.OrdinaryStorage?.BagMoves?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bandage_discard_id_conflict");
        long pr=held.Revision,ar=actor.Revision;int published=0;bool handoff=false;executing=true;
        try
        {
            BusinessStore.Validate(state);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[c.CharacterId];var a=next.Gameplay.Actors[c.CharacterId];
            var item=p.Inventory.Items[q.InstanceId];
            p.BandageDiscards??=new();
            p.BandageDiscards.Receipts.Add(new(request.RequestId,q,item));
            p.Inventory.BagSlots[q.BagCell]=0;p.Inventory.Items.Remove(q.InstanceId);p.Revision++;a.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Deny("storage_snapshot_capacity");
            var nextSession=new Session(session.Token,c.CharacterId,c.Generation,p.Revision,p.Position);
            Action publish=()=>{if(++published!=1){faulted=true;return;}held.Inventory=p.Inventory;held.BandageDiscards=p.BandageDiscards;held.Revision=p.Revision;actor.Revision=a.Revision;sessions[c.OwnerToken]=nextSession;};
            code=Gate(c,held);if(code.Length!=0)return Deny(code);
            if(!saved())return Deny("storage_save_pending");
            if(!ReferenceEquals(state.AdventurePlayers.GetValueOrDefault(c.CharacterId),held)||!ReferenceEquals(state.Gameplay.Actors.GetValueOrDefault(c.CharacterId),actor)||held.Revision!=pr||actor.Revision!=ar||sessions.GetValueOrDefault(c.OwnerToken)!=session)return Deny("storage_revision_stale");
            handoff=true;commit(next,publish);
            if(published!=1||faulted){faulted=true;return Deny("bandage_discard_outcome_unknown");}
            return new(true,true,"",false,new(request.RequestId,q,q.ExpectedDiscardRevision+1),"committed");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {if(handoff||published!=0)faulted=true;return Deny(faulted?"bandage_discard_outcome_unknown":"bandage_discard_admission_failed");}
        finally{executing=false;}
    }
}
