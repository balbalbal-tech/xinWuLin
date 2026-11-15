using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed record BagEmptyMoveResult(bool Accepted,bool Saved,string Code,bool WasReplay=false,OrdinaryBagEmptyMoveAck? Ack=null,string Outcome="unknown");
internal sealed partial class OrdinaryStorageService
{
    internal BagEmptyMoveResult MoveBagToEmpty(StorageCaller c,OrdinaryBagEmptyMoveRequest request)
    {
        bool knownUncommitted=false;
        BagEmptyMoveResult Deny(string reason)=>new(false,IsSaved&&saved(),reason,Outcome:knownUncommitted&&!faulted?"rejected":"unknown");
        if(!Owner(c,out var held,out var actor,out var code))return Deny(code);
        if(!OrdinaryBagMovePolicy.OrdinaryOwner(state,held))return Deny("bag_empty_move_owner_unsupported");
        var q=request.Command;
        if(!OrdinaryCraftingPolicy.RequestValid(request.RequestId)||!OrdinaryBagEmptyMoveRules.Shape(q)||q.Generation!=c.Generation)return Deny("bag_empty_move_invalid");
        code=Gate(c,held);if(code.Length!=0)return Deny(code);
        if(held.BandageUses?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_empty_move_id_conflict");
        if(held.BandageDiscards?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_empty_move_id_conflict");
        var prior=held.OrdinaryStorage?.EmptyMoves?.Receipts.SingleOrDefault(r=>r.RequestId==request.RequestId);
        if(prior is not null)
        {
            if(prior.Command!=q)return Deny("bag_empty_move_id_conflict");
            if(View(c) is null)Open(c);
            return new(true,IsSaved&&saved(),"",true,new(prior.RequestId,prior.Command,prior.Command.ExpectedMoveRevision+1),"committed");
        }
        knownUncommitted=true;
        if(held.OrdinaryStorage?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_empty_move_id_conflict");
        if(!sessions.TryGetValue(c.OwnerToken,out var session)||session.Token!=request.Session||session.Character!=c.CharacterId||session.Generation!=c.Generation||session.Revision!=held.Revision||session.Position!=held.Position)return Deny("storage_session_stale");
        if(executing||!IsSaved||!saved())return Deny("storage_save_pending");
        if(q.ExpectedPlayerRevision!=held.Revision||q.ExpectedActorRevision!=actor.Revision||q.ExpectedMoveRevision!=(held.OrdinaryStorage?.EmptyMoves?.Receipts.Count??0))return Deny("storage_revision_stale");
        if(held.Revision>=AdventureInitialPolicy.MaximumRevision-OrdinaryStoragePolicy.ReservedRevisions(held)||actor.Revision>=long.MaxValue-OrdinaryStoragePolicy.ReservedRevisions(held))return Deny("storage_revision_exhausted");
        if(q.ExpectedMoveRevision>=OrdinaryBagEmptyMoveRules.MaximumReceipts)return Deny("bag_empty_move_history_full");
        if(q.SourceCell>=held.Inventory.BagSlots.Count||q.TargetCell>=held.Inventory.BagSlots.Count||held.Inventory.BagSlots[q.SourceCell]!=q.SourceInstance||held.Inventory.BagSlots[q.TargetCell]!=0)return Deny("bag_empty_move_cells_changed");
        if(!OrdinaryBagMoveReplay.Ready(held).Contains(q.SourceInstance)||!OrdinaryBagEmptyMovePolicy.VacancyAt(held,held.Revision,actor.Revision,q.TargetCell))return Deny("bag_empty_move_witness_required");
        if(!held.Inventory.Items.TryGetValue(q.SourceInstance,out var item)||item.Generation!=q.SourceGeneration||!OrdinaryStoragePolicy.Admitted(held,item)||item.EquipmentSlot!=0||held.Inventory.Equipment.Values.Contains(item.InstanceId)||held.Inventory.StorageSlots?.Contains(item.InstanceId)==true)return Deny("storage_item_unsupported");
        if(held.OrdinaryStorage?.BagMoves?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_empty_move_id_conflict");
        long pr=held.Revision,ar=actor.Revision;int published=0;bool handoff=false;executing=true;
        try
        {
            BusinessStore.Validate(state);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[c.CharacterId];var a=next.Gameplay.Actors[c.CharacterId];
            OrdinaryStoragePolicy.Adopt(p,p.Revision+1);
            p.OrdinaryStorage!.EmptyMoves??=new();
            p.Inventory.BagSlots[q.SourceCell]=0;p.Inventory.BagSlots[q.TargetCell]=q.SourceInstance;
            p.OrdinaryStorage.EmptyMoves.Receipts.Add(new(request.RequestId,q));p.Revision++;a.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Deny("storage_snapshot_capacity");
            var nextSession=new Session(session.Token,c.CharacterId,c.Generation,p.Revision,p.Position);
            Action publish=()=>{if(++published!=1){faulted=true;return;}held.Inventory=p.Inventory;held.OrdinaryStorage=p.OrdinaryStorage;held.Revision=p.Revision;actor.Revision=a.Revision;sessions[c.OwnerToken]=nextSession;};
            code=Gate(c,held);if(code.Length!=0)return Deny(code);
            if(!saved())return Deny("storage_save_pending");
            if(!ReferenceEquals(state.AdventurePlayers.GetValueOrDefault(c.CharacterId),held)||!ReferenceEquals(state.Gameplay.Actors.GetValueOrDefault(c.CharacterId),actor)||held.Revision!=pr||actor.Revision!=ar||sessions.GetValueOrDefault(c.OwnerToken)!=session)return Deny("storage_revision_stale");
            handoff=true;commit(next,publish);
            if(published!=1||faulted){faulted=true;return Deny("bag_empty_move_outcome_unknown");}
            return new(true,true,"",false,new(request.RequestId,q,q.ExpectedMoveRevision+1),"committed");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {if(handoff||published!=0)faulted=true;return Deny(faulted?"bag_empty_move_outcome_unknown":"bag_empty_move_admission_failed");}
        finally{executing=false;}
    }
}
