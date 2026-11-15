using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed record BagMoveResult(bool Accepted,bool Saved,string Code,bool WasReplay=false,OrdinaryBagMoveAck? Ack=null,string Outcome="unknown");
internal sealed partial class OrdinaryStorageService
{
    internal BagMoveResult MoveBag(StorageCaller c,OrdinaryBagMoveRequest request)
    {
        bool knownUncommitted=false;
        BagMoveResult Deny(string reason)=>new(false,IsSaved&&saved(),reason,Outcome:knownUncommitted&&!faulted?"rejected":"unknown");
        if(!Owner(c,out var held,out var actor,out var code))return Deny(code);
        if(!OrdinaryBagMovePolicy.OrdinaryOwner(state,held))return Deny("bag_move_owner_unsupported");
        var q=request.Command;
        if(!OrdinaryCraftingPolicy.RequestValid(request.RequestId)||!OrdinaryBagMoveRules.Shape(q)||q.Generation!=c.Generation)return Deny("bag_move_invalid");
        code=Gate(c,held);if(code.Length!=0)return Deny(code);
        if(held.BandageUses?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_move_id_conflict");
        if(held.BandageDiscards?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_move_id_conflict");
        if(held.OrdinaryStorage?.EmptyMoves?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("storage_request_id_conflict");
        var prior=held.OrdinaryStorage?.BagMoves?.Receipts.SingleOrDefault(r=>r.RequestId==request.RequestId);
        if(prior is not null)
        {
            if(prior.Command!=q)return Deny("bag_move_id_conflict");
            if(View(c) is null)Open(c);
            return new(true,IsSaved&&saved(),"",true,new(prior.RequestId,prior.Command,prior.Command.ExpectedMoveRevision+1),"committed");
        }
        knownUncommitted=true;
        if(held.OrdinaryStorage?.Receipts.Any(r=>r.RequestId==request.RequestId)==true)return Deny("bag_move_id_conflict");
        if(!sessions.TryGetValue(c.OwnerToken,out var session)||session.Token!=request.Session||session.Character!=c.CharacterId||session.Generation!=c.Generation||session.Revision!=held.Revision||session.Position!=held.Position)return Deny("storage_session_stale");
        if(executing||!IsSaved||!saved())return Deny("storage_save_pending");
        if(q.ExpectedPlayerRevision!=held.Revision||q.ExpectedActorRevision!=actor.Revision||q.ExpectedMoveRevision!=(held.OrdinaryStorage?.BagMoves?.Receipts.Count??0))return Deny("storage_revision_stale");
        if(held.Revision>=AdventureInitialPolicy.MaximumRevision-OrdinaryStoragePolicy.ReservedRevisions(held)||actor.Revision>=long.MaxValue-OrdinaryStoragePolicy.ReservedRevisions(held))return Deny("storage_revision_exhausted");
        if(q.ExpectedMoveRevision>=OrdinaryBagMoveRules.MaximumReceipts)return Deny("bag_move_history_full");
        if(held.Inventory.BagSlots[q.SourceCell]!=q.SourceInstance||held.Inventory.BagSlots[q.TargetCell]!=q.TargetInstance)return Deny("bag_move_cells_changed");
        bool Admitted(long id,int generation)=>held.Inventory.Items.TryGetValue(id,out var i)&&i.Generation==generation&&OrdinaryStoragePolicy.Admitted(held,i)&&!held.Inventory.Equipment.Values.Contains(id)&&held.Inventory.StorageSlots?.Contains(id)!=true;
        var ready=OrdinaryBagMoveReplay.Ready(held);
        if(!ready.Contains(q.SourceInstance)||q.TargetInstance!=0&&!ready.Contains(q.TargetInstance))return Deny("bag_move_withdrawal_witness_required");
        if(!Admitted(q.SourceInstance,q.SourceGeneration)||q.TargetInstance!=0&&!Admitted(q.TargetInstance,q.TargetGeneration))return Deny("storage_item_unsupported");
        long pr=held.Revision,ar=actor.Revision;int published=0;bool handoff=false;executing=true;
        try
        {
            BusinessStore.Validate(state);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[c.CharacterId];var a=next.Gameplay.Actors[c.CharacterId];
            OrdinaryStoragePolicy.Adopt(p,p.Revision+1);
            p.OrdinaryStorage!.BagMoves??=new();
            p.Inventory.BagSlots[q.SourceCell]=q.TargetInstance;p.Inventory.BagSlots[q.TargetCell]=q.SourceInstance;
            p.OrdinaryStorage.BagMoves.Receipts.Add(new(request.RequestId,q));p.Revision++;a.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Deny("storage_snapshot_capacity");
            var nextSession=new Session(session.Token,c.CharacterId,c.Generation,p.Revision,p.Position);
            Action publish=()=>{if(++published!=1){faulted=true;return;}held.Inventory=p.Inventory;held.OrdinaryStorage=p.OrdinaryStorage;held.Revision=p.Revision;actor.Revision=a.Revision;sessions[c.OwnerToken]=nextSession;};
            code=Gate(c,held);if(code.Length!=0)return Deny(code);
            if(!saved())return Deny("storage_save_pending");
            if(!ReferenceEquals(state.AdventurePlayers.GetValueOrDefault(c.CharacterId),held)||!ReferenceEquals(state.Gameplay.Actors.GetValueOrDefault(c.CharacterId),actor)||held.Revision!=pr||actor.Revision!=ar||sessions.GetValueOrDefault(c.OwnerToken)!=session)return Deny("storage_revision_stale");
            handoff=true;commit(next,publish);
            if(published!=1||faulted){faulted=true;return Deny("bag_move_outcome_unknown");}
            return new(true,true,"",false,new(request.RequestId,q,q.ExpectedMoveRevision+1),"committed");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {if(handoff||published!=0)faulted=true;return Deny(faulted?"bag_move_outcome_unknown":"bag_move_admission_failed");}
        finally{executing=false;}
    }
}
