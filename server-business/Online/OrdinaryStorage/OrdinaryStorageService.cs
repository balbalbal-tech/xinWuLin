using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed record StorageCaller(uint CharacterId,int Generation,string Account,long OwnerToken);
internal sealed record StorageResult(bool Accepted,bool Saved,string Code,bool WasReplay=false);
internal sealed partial class OrdinaryStorageService
{
    private readonly OnlineState state;
    private readonly Func<StorageCaller,string?> authorize;
    private readonly Func<bool> saved;
    private readonly Action<OnlineState,Action> commit;
    private readonly Dictionary<long,Session> sessions=[];
    private sealed record Session(string Token,uint Character,int Generation,long Revision,AdventurePosition Position);
    private bool executing,faulted;
    internal bool Faulted=>faulted;
    internal bool IsSaved=>!faulted;
    internal OrdinaryStorageService(OnlineState state,Func<StorageCaller,string?> authorize,Func<bool> saved,Action<OnlineState,Action> commit)
    {this.state=state;this.authorize=authorize;this.saved=saved;this.commit=commit;BusinessStore.Validate(state);}
    internal void Invalidate(long owner){sessions.Remove(owner);pocketSessions.Remove(owner);}
    internal StorageResult Open(StorageCaller c)
    {
        if(!Owner(c,out var p,out _,out var code))return Reject(code);
        code=Gate(c,p);if(code.Length!=0){Invalidate(c.OwnerToken);return Reject(code);}
        sessions[c.OwnerToken]=new(Guid.NewGuid().ToString("N"),c.CharacterId,c.Generation,p.Revision,p.Position);
        return new(true,IsSaved&&saved(),"");
    }
    internal OrdinaryStorageState? View(StorageCaller c)
    {
        if(!Owner(c,out var p,out var a,out _)||Gate(c,p).Length!=0){Invalidate(c.OwnerToken);return null;}
        if(!sessions.TryGetValue(c.OwnerToken,out var session)||session.Character!=c.CharacterId||session.Generation!=c.Generation||session.Revision!=p.Revision||session.Position!=p.Position){Invalidate(c.OwnerToken);return null;}
        OrdinaryStorageItem Item(long id,int slot){var i=p.Inventory.Items[id];return new(i.InstanceId,i.Generation,i.Name,slot,i.Weight){Genre=i.Genre,Detail=i.Detail,Particular=i.Particular,Quantity=i.Quantity,SourceCatalogSha256=i.SourceCatalogSha256};}
        return new(c.CharacterId,c.Generation,a.Revision,p.Revision,OrdinaryStoragePolicy.Id,session.Token,24,true,
            (p.Inventory.StorageSlots??[]).Select((id,slot)=>(id,slot)).Where(x=>x.id!=0).Select(x=>Item(x.id,x.slot)).ToArray(),
            p.Inventory.BagSlots.Select((id,slot)=>(id,slot)).Where(x=>x.id!=0&&OrdinaryStoragePolicy.Admitted(p,p.Inventory.Items[x.id])).Select(x=>Item(x.id,x.slot)).ToArray())
            {BagEmptyMoveRevision=p.OrdinaryStorage?.EmptyMoves?.Receipts.Count??0,BagEmptyMoveEligibleCells=OrdinaryBagMovePolicy.OrdinaryOwner(state,p)?OrdinaryBagEmptyMovePolicy.Vacancies(p,a.Revision):[],BandageDiscardRevision=p.BandageDiscards?.Receipts.Count??0,BandageDiscardEligibleInstances=OrdinaryBagMovePolicy.OrdinaryOwner(state,p)?p.Inventory.BagSlots.Where(id=>id!=0&&OrdinaryBandageDiscardPolicy.Eligible(p,id)).ToArray():[],BagMoveEligibleInstances=OrdinaryBagMovePolicy.OrdinaryOwner(state,p)?OrdinaryBagMoveReplay.Ready(p).Order().ToArray():[],BagMoveEnabled=OrdinaryBagMovePolicy.OrdinaryOwner(state,p),BagMoveRevision=p.OrdinaryStorage?.BagMoves?.Receipts.Count??0,BagItems=p.Inventory.BagSlots.Select((id,slot)=>(id,slot)).Where(x=>x.id!=0).Select(x=>Item(x.id,x.slot)).ToArray()};
    }
    internal StorageResult Transfer(StorageCaller c,OrdinaryStorageRequest q)
    {
        if(!Owner(c,out var held,out var actor,out var code))return Reject(code);
        if(!OrdinaryCraftingPolicy.RequestValid(q.RequestId)||q.Generation!=c.Generation||q.Quantity!=1||q.ItemGeneration!=1||q.InstanceId<1||q.ExpectedActorRevision<1||q.ExpectedPlayerRevision<1)return Reject("storage_request_invalid");
        code=Gate(c,held);if(code.Length!=0){Invalidate(c.OwnerToken);return Reject(code);}
        if(held.OrdinaryStorage?.BagMoves?.Receipts.Any(r=>r.RequestId==q.RequestId)==true)return Reject("storage_request_id_conflict");
        if(held.BandageUses?.Receipts.Any(r=>r.RequestId==q.RequestId)==true)return Reject("storage_request_id_conflict");
        if(held.BandageDiscards?.Receipts.Any(r=>r.RequestId==q.RequestId)==true)return Reject("storage_request_id_conflict");
        if(held.OrdinaryStorage?.EmptyMoves?.Receipts.Any(r=>r.RequestId==q.RequestId)==true)return Reject("storage_request_id_conflict");
        var prior=held.OrdinaryStorage?.Receipts.SingleOrDefault(r=>r.RequestId==q.RequestId);
        if(prior is not null)
        {
            if(!Same(prior,q))return Reject("storage_request_id_conflict");
            // A durable retry may arrive after reconnect. Reauthorize contact and
            // mint a fresh ephemeral view only; never replay the inventory move.
            if(View(c) is null)Open(c);
            return new(true,IsSaved&&saved(),"",true);
        }
        if(!sessions.TryGetValue(c.OwnerToken,out var session)||session.Token!=q.Session||session.Character!=c.CharacterId||session.Generation!=c.Generation||session.Revision!=held.Revision||session.Position!=held.Position)return Reject("storage_session_stale");
        if(q.ExpectedActorRevision!=actor.Revision||q.ExpectedPlayerRevision!=held.Revision)return Reject("storage_revision_stale");
        if(executing||!IsSaved||!saved())return Reject("storage_save_pending");
        int receiptCount=held.OrdinaryStorage?.Receipts.Count??0;
        int storedCount=held.Inventory.StorageSlots?.Count(id=>id!=0)??0;
        // Each deposit reserves one future withdrawal receipt, so bounded history
        // can never strand already stored possessions. Withdrawal spends its reserve.
        if(receiptCount>=OrdinaryStoragePolicy.MaximumReceipts||q.Deposit&&receiptCount+storedCount+2>OrdinaryStoragePolicy.MaximumReceipts)return Reject("storage_history_capacity");
        if(held.Revision>=AdventureInitialPolicy.MaximumRevision||actor.Revision==long.MaxValue)return Reject("storage_revision_exhausted");
        if(!held.Inventory.Items.TryGetValue(q.InstanceId,out var item)||item.Generation!=q.ItemGeneration||!OrdinaryStoragePolicy.Admitted(held,item))return Reject("storage_item_unsupported");
        int bag=held.Inventory.BagSlots.IndexOf(q.Deposit?q.InstanceId:0),box=(held.Inventory.StorageSlots??Enumerable.Repeat(0L,24).ToList()).IndexOf(q.Deposit?0:q.InstanceId);
        if(q.Deposit&&bag<0)return Reject("storage_item_not_in_bag");
        if(!q.Deposit&&box<0)return Reject("storage_item_not_in_box");
        if(q.Deposit&&box<0)return Reject("storage_full");
        if(!q.Deposit&&bag<0)return Reject("storage_bag_full");
        if(!q.Deposit&&held.Inventory.CurrentWeight+item.Weight>held.Inventory.MaximumWeight)return Reject("storage_weight_exceeded");
        long pr=held.Revision,ar=actor.Revision;int published=0;bool handoff=false;executing=true;
        try
        {
            BusinessStore.Validate(state);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[c.CharacterId];var a=next.Gameplay.Actors[c.CharacterId];
            OrdinaryStoragePolicy.Adopt(p,p.Revision+1);
            p.Inventory.BagSlots[bag]=q.Deposit?0:q.InstanceId;p.Inventory.StorageSlots![box]=q.Deposit?q.InstanceId:0;
            p.OrdinaryStorage!.Receipts.Add(new(q.RequestId,c.Generation,ar,pr,q.InstanceId,q.ItemGeneration,q.Deposit,bag,box));p.Revision++;a.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Reject("storage_snapshot_capacity");
            var nextSession=new Session(session.Token,c.CharacterId,c.Generation,p.Revision,p.Position);
            Action publish=()=>{if(++published!=1){faulted=true;return;}held.Inventory=p.Inventory;held.OrdinaryStorage=p.OrdinaryStorage;held.Revision=p.Revision;actor.Revision=a.Revision;sessions[c.OwnerToken]=nextSession;};
            code=Gate(c,held);if(code.Length!=0)return Reject(code);
            if(!saved())return Reject("storage_save_pending");
            if(held.Revision!=pr||actor.Revision!=ar)return Reject("storage_revision_stale");
            handoff=true;commit(next,publish);
            if(published!=1||faulted){faulted=true;return Reject("storage_commit_contract_failed");}
            return new(true,true,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException){if(handoff||published!=0)faulted=true;return Reject(faulted?"storage_commit_contract_failed":"storage_save_failed");}
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or OverflowException or JsonException){if(handoff||published!=0)faulted=true;return Reject(faulted?"storage_commit_contract_failed":"storage_admission_failed");}
        finally{executing=false;}
    }
    private bool Owner(StorageCaller c,out StoredAdventurePlayer p,out LearningActor a,out string code)
    {
        p=null!;a=null!;code="storage_owner_required";
        if(c.OwnerToken<=0||!state.Characters.TryGetValue(c.CharacterId,out var owner)||owner.Account!=c.Account||owner.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||
           !state.AdventurePlayers.TryGetValue(c.CharacterId,out var player)||!state.Gameplay.Actors.TryGetValue(c.CharacterId,out var actor)||player.CharacterGeneration!=c.Generation||actor.Generation!=c.Generation)return false;
        p=player;a=actor;return true;
    }
    private string Gate(StorageCaller c,StoredAdventurePlayer p)
    {
        string? denial=authorize(c);if(denial is not null)return denial;
        if(!IsSaved||!saved())return "storage_save_pending";
        if(!OrdinaryStoragePolicy.Unlocked(p))return "storage_locked";
        if(p.Hp<=0||state.Gameplay.Actors[c.CharacterId].Travel is not{FightState:0})return "storage_actor_unavailable";
        if(OrdinaryCraftingPolicy.Pending(p) is not null || OrdinaryCraftingRestHistory.Pending(p) is not null)return "storage_craft_pending";
        if(p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is{Completed:false})return "storage_growth_pending";
        return "";
    }
    private static bool Same(StorageReceipt r,OrdinaryStorageRequest q)=>r.Generation==q.Generation&&r.ExpectedActorRevision==q.ExpectedActorRevision&&r.ExpectedPlayerRevision==q.ExpectedPlayerRevision&&r.InstanceId==q.InstanceId&&r.ItemGeneration==q.ItemGeneration&&r.Deposit==q.Deposit;
    private StorageResult Reject(string code)=>new(false,IsSaved&&saved(),code);
}
