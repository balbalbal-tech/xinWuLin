using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.HeadgearFocus;

internal sealed record HeadgearFocusCaller(uint CharacterId,int Generation,string Account,long OwnerToken);
internal sealed record HeadgearFocusResult(OrdinaryHeadgearFocusOutcome Outcome,string Code,HeadgearLocationReceipt? Receipt=null,bool Replay=false);
// Whole-root proposal, then durable write, then preallocated publication under the host gate.
internal sealed class HeadgearFocusTransaction(BusinessStore store,Func<HeadgearFocusCaller,bool,string?> authorize,
    Func<bool> otherSaved,TimeProvider clock)
{
    private bool executing,faulted;
    internal bool PublicationFaulted=>faulted;
    internal bool Faulted=>faulted||store.WholeTransitionUnpublished||store.SecondLessonUnpublished||store.HasUnpublishedDurableSnapshot?.Invoke()==true;
    internal HeadgearFocusResult Apply(HeadgearFocusCaller caller,OrdinaryHeadgearFocusCommand request)
    {
        bool absent=false,ownsHold=false,handoff=false;
        HeadgearFocusResult Reject(string code)=>new(absent&&!handoff&&!Faulted&&otherSaved()?OrdinaryHeadgearFocusOutcome.NotCommitted:OrdinaryHeadgearFocusOutcome.OutcomeUnknown,code);
        if(executing)return new(OrdinaryHeadgearFocusOutcome.OutcomeUnknown,"headgear_reentry");
        executing=true;
        try
        {
            if(Faulted)return Reject("headgear_cold_reload_required");
            Quest283Admission.RequireStoreAvailable(store);BusinessStore.Validate(store.State);
            if(request is null||!HeadgearFocusHistory.OperationValid(request.OperationId)||!OrdinaryHeadgearFocusDefinitions.Known(request.Identity)||
                caller is null||caller.OwnerToken<=0||caller.CharacterId!=request.CharacterId||caller.Generation!=request.Generation||
                !store.State.Characters.TryGetValue(caller.CharacterId,out var owned)||owned.Account!=caller.Account||
                !store.State.AdventurePlayers.TryGetValue(caller.CharacterId,out var player)||!store.State.Gameplay.Actors.TryGetValue(caller.CharacterId,out var actor)||
                actor.Generation!=caller.Generation||player.CharacterGeneration!=caller.Generation||!HeadgearBirthPolicy.Authorised(store.State,player)||
                request.Identity!=player.HeadgearFocusBirth!.Intent.Headgear)return Reject("headgear_owner_or_birth_required");
            var state=store.State;var inventory=player.Inventory;var bag=inventory.BagSlots;var equipment=inventory.Equipment;
            var items=inventory.Items;var ledger=player.HeadgearFocus;var birth=player.HeadgearFocusBirth;
            var identity=new Quest283SkillIdentity(state,caller.CharacterId);
            void Identity()
            {
                identity.RequireUnchanged(store.State,caller.CharacterId);
                if(!ReferenceEquals(store.State,state)||!ReferenceEquals(state.AdventurePlayers[caller.CharacterId],player)||
                    !ReferenceEquals(state.Gameplay.Actors[caller.CharacterId],actor)||!ReferenceEquals(player.Inventory,inventory)||
                    !ReferenceEquals(inventory.BagSlots,bag)||!ReferenceEquals(inventory.Equipment,equipment)||!ReferenceEquals(inventory.Items,items)||
                    !ReferenceEquals(player.HeadgearFocus,ledger)||!ReferenceEquals(player.HeadgearFocusBirth,birth))throw new InvalidOperationException("headgear_canonical_identity_changed");
            }
            string before=Quest283Admission.Fingerprint(state);
            string? code=authorize(caller,false);Identity();if(Quest283Admission.Fingerprint(state)!=before)throw new InvalidOperationException("headgear_preimage_stale");
            if(code is not null)return Reject(code);
            var prior=HeadgearFocusHistory.Find(player,request.OperationId);
            if(prior is not null)return prior.RequestSha256==HeadgearFocusHistory.RequestHash(request)&&prior.Command==request
                ?new(OrdinaryHeadgearFocusOutcome.Committed,"",prior,true):Reject("headgear_operation_conflict");
            absent=true;
            if(!otherSaved())return Reject("headgear_other_save_pending");
            code=authorize(caller,true);Identity();if(Quest283Admission.Fingerprint(state)!=before)throw new InvalidOperationException("headgear_preimage_stale");
            if(code is not null)return Reject(code);
            if(request.ActorRevision!=actor.Revision||request.PlayerRevision!=player.Revision||request.ActorRevision<1||request.PlayerRevision<1)return Reject("headgear_revision_stale");
            int reserve=FactionTravel.FactionTravelPolicy.ReservedRevisions(player);
            if(actor.Revision>=long.MaxValue-reserve||player.Revision>=AdventureInitialPolicy.MaximumRevision-reserve)return Reject("headgear_revision_exhausted");
            if(!Quest283SkillCompatibility.PersistedIdle(state,caller.CharacterId)||player.Hp<=0||
                OrdinaryCraftingPolicy.Pending(player) is not null||OrdinaryCraftingRestHistory.Pending(player) is not null||
                player.OrdinaryGrowth?.Receipts.Any(x=>!x.Timer.Completed)==true)return Reject("headgear_pending_activity");
            if((ledger?.Receipts.Count??0)>=OrdinaryHeadgearFocusDefinitions.MaximumReceipts)return Reject("headgear_history_full");
            if(!items.TryGetValue(request.InstanceId,out var item)||item.Generation!=request.InstanceGeneration||!HeadgearPolicy.OwnedCap(player,item)||
                !HeadgearPolicy.IsCap(item,2)||actor.Level<item.RequiredLevel)return Reject("headgear_item_not_eligible");
            bool equipped=equipment.TryGetValue(OrdinaryHeadgearFocusDefinitions.EquipmentLocation,out long equippedId)&&equippedId==item.InstanceId;
            if(equipped==request.Equip||request.Equip&&equipment.ContainsKey(OrdinaryHeadgearFocusDefinitions.EquipmentLocation))return Reject("headgear_location_stale");
            int cell=request.Equip?bag.IndexOf(item.InstanceId):bag.IndexOf(0);
            if(cell<0||inventory.StorageSlots?.Contains(item.InstanceId)==true)return Reject("headgear_bag_required");
            long now=clock.GetUtcNow().ToUnixTimeMilliseconds();
            if(now<0||now<birth!.CreatedUtc.ToUnixTimeMilliseconds()||now<Quest283SkillCompatibility.LatestCompatibleTime(state,caller.CharacterId)||
                ledger?.Receipts.Any(x=>x.UnixMs>now)==true)return Reject("headgear_clock_unsupported");
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[caller.CharacterId];var a=next.Gameplay.Actors[caller.CharacterId];
            if(request.Equip){p.Inventory.BagSlots[cell]=0;p.Inventory.Equipment.Add(OrdinaryHeadgearFocusDefinitions.EquipmentLocation,item.InstanceId);}
            else {p.Inventory.Equipment.Remove(OrdinaryHeadgearFocusDefinitions.EquipmentLocation);p.Inventory.BagSlots[cell]=item.InstanceId;}
            // Source item.EquipmentSlot remains zero. Only the canonical location map changes.
            p.Revision=checked(p.Revision+1);a.Revision=checked(a.Revision+1);
            p.HeadgearFocus??=new(){BirthSha256=HeadgearBirthPolicy.ManifestHash(p.HeadgearFocusBirth!)};
            var receipt=new HeadgearLocationReceipt(p.HeadgearFocus.Receipts.Count+1,request,HeadgearFocusHistory.RequestHash(request),a.Revision,p.Revision,cell,now,"");
            receipt=receipt with{ReceiptSha256=HeadgearFocusHistory.ReceiptHash(receipt)};p.HeadgearFocus.Receipts.Add(receipt);
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Reject("headgear_snapshot_capacity");
            var success=new HeadgearFocusResult(OrdinaryHeadgearFocusOutcome.Committed,"",receipt);
            void Fence()
            {
                Identity();if(Quest283Admission.Fingerprint(state)!=before)throw new InvalidOperationException("headgear_preimage_stale");
                string? denial=authorize(caller,true);Identity();if(denial is not null||!otherSaved()||Quest283Admission.Fingerprint(state)!=before)
                    throw new InvalidOperationException(denial??"headgear_preimage_stale");
            }
            Fence();ownsHold=true;handoff=true;store.WritePreparedWholeTransition(next,before,Fence);
            inventory.BagSlots=p.Inventory.BagSlots;inventory.Equipment=p.Inventory.Equipment;player.HeadgearFocus=p.HeadgearFocus;
            player.Revision=p.Revision;actor.Revision=a.Revision;store.CompletePreparedWholePublication();ownsHold=false;return success;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or JsonException or OverflowException)
        {
            if(handoff||store.WholeTransitionUnpublished||store.WholeTransitionReplacementAttempted)
            {faulted=true;store.LatchWholeTransitionRecoveryRequired();return new(OrdinaryHeadgearFocusOutcome.OutcomeUnknown,"headgear_cold_reload_required");}
            return new(OrdinaryHeadgearFocusOutcome.OutcomeUnknown,"headgear_admission_unknown");
        }
        finally
        {
            if(ownsHold&&!store.WholeTransitionUnpublished&&!store.WholeTransitionReplacementAttempted)store.CompletePreparedWholePublication();
            executing=false;
        }
    }
}
