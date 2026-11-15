using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.FactionTravel;

internal sealed record FactionTravelCaller(uint CharacterId, int Generation, string Account, long OwnerToken);
internal sealed record FactionTravelResult(bool Accepted, bool Saved, string Code, bool WasReplay = false);

// All methods/callbacks run synchronously under the single owning Host gate.
// authorize repeats CURRENT owner, stopped, readiness/menu/contact and other-save
// checks. A receipt is proof of history, never an authentication capability.
internal sealed class FactionTravelTransaction(BusinessStore store, NpcLearningService npc, AdventureMapCatalog maps,
    Func<FactionTravelCaller,FactionTravelRequest,string?> authorize, Func<bool> otherSaved, TimeProvider clock)
{
    private bool executing;
    internal FactionTravelResult Apply(FactionTravelCaller caller, FactionTravelRequest request)
    {
        if(executing)return new(false,false,"busy");
        executing=true;bool ownsHold=false;
        try
        {
            if(store.WholeTransitionUnpublished||store.SecondLessonUnpublished||store.HasUnpublishedDurableSnapshot?.Invoke()==true)
                return new(false,false,"cold_reload_required");
            if(store.HasPreparedWholeHold||store.PendingWantedMapEntry is not null||!otherSaved())return new(false,false,"not_saved");
            if(!FactionTravelPolicy.IdValid(request.OperationId)||!FactionTravelPolicy.IdValid(request.MovementSession)||
                request.Action is not(FactionTravelContract.Depart or FactionTravelContract.Return))return new(false,true,"invalid_request");
            BusinessStore.Validate(store.State);
            if(caller.OwnerToken<=0||!store.State.Characters.TryGetValue(caller.CharacterId,out var owned)||owned.Account!=caller.Account||
                owned.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||!store.State.AdventurePlayers.TryGetValue(caller.CharacterId,out var heldPlayer)||
                !store.State.Gameplay.Actors.TryGetValue(caller.CharacterId,out var heldActor)||caller.Generation!=heldPlayer.CharacterGeneration||
                heldActor.Generation!=caller.Generation)return new(false,true,"not_selected");
            var heldState=store.State;var heldGameplay=heldState.Gameplay;var heldPlayers=heldState.AdventurePlayers;var heldActors=heldGameplay.Actors;
            var heldCharacters=heldState.Characters;var heldAccounts=heldState.Accounts;var heldAccount=heldAccounts[caller.Account];
            var heldInventory=heldPlayer.Inventory;var heldEconomy=heldActor.Economy;var heldSkills=heldActor.Skills;var heldTravel=heldActor.Travel;
            var heldTasks=heldPlayer.Tasks;var heldGrowth=heldPlayer.OrdinaryGrowth;var heldGrowthReceipts=heldGrowth?.Receipts;
            var heldHunting=heldPlayer.NoviceHunting;var heldCrafting=heldPlayer.OrdinaryCrafting;var heldProgression=heldPlayer.OrdinaryProgression;
            var heldQuest=heldPlayer.Quest283;var heldResources=heldPlayer.CombatResources;var heldStorage=heldPlayer.OrdinaryStorage;
            var heldHeadgear=heldPlayer.HeadgearUse;var heldCity=heldPlayer.CityTour;var heldTraining=heldPlayer.StarterTraining;var heldTown=heldPlayer.StarterTown;
            var heldBag=heldInventory.BagSlots;var heldEquipment=heldInventory.Equipment;var heldItems=heldInventory.Items;var heldStorageSlots=heldInventory.StorageSlots;
            var heldJournal=heldPlayer.FactionTravel;var heldReceipts=heldJournal?.Receipts;
            var heldActive=heldState.ActiveSkills;var heldActiveOwner=heldActive.GetValueOrDefault(caller.CharacterId);
            var heldCombat=heldState.CombatSkills;var heldCombatOwner=heldCombat.GetValueOrDefault(caller.CharacterId);
            void Identity()
            {
                if(!ReferenceEquals(store.State,heldState)||!ReferenceEquals(heldState.Gameplay,heldGameplay)||
                    !ReferenceEquals(heldState.AdventurePlayers,heldPlayers)||!ReferenceEquals(heldGameplay.Actors,heldActors)||
                    !ReferenceEquals(heldState.Characters,heldCharacters)||!ReferenceEquals(heldState.Accounts,heldAccounts)||
                    !ReferenceEquals(heldPlayers.GetValueOrDefault(caller.CharacterId),heldPlayer)||!ReferenceEquals(heldActors.GetValueOrDefault(caller.CharacterId),heldActor)||
                    !ReferenceEquals(heldCharacters.GetValueOrDefault(caller.CharacterId),owned)||!ReferenceEquals(heldAccounts.GetValueOrDefault(caller.Account),heldAccount)||
                    !ReferenceEquals(heldPlayer.Inventory,heldInventory)||!ReferenceEquals(heldActor.Economy,heldEconomy)||
                    !ReferenceEquals(heldActor.Skills,heldSkills)||!ReferenceEquals(heldActor.Travel,heldTravel)||!ReferenceEquals(heldPlayer.Tasks,heldTasks)||
                    !ReferenceEquals(heldPlayer.OrdinaryGrowth,heldGrowth)||!ReferenceEquals(heldGrowth?.Receipts,heldGrowthReceipts)||
                    !ReferenceEquals(heldPlayer.NoviceHunting,heldHunting)||!ReferenceEquals(heldPlayer.OrdinaryCrafting,heldCrafting)||
                    !ReferenceEquals(heldPlayer.OrdinaryProgression,heldProgression)||!ReferenceEquals(heldPlayer.Quest283,heldQuest)||
                    !ReferenceEquals(heldPlayer.CombatResources,heldResources)||!ReferenceEquals(heldPlayer.OrdinaryStorage,heldStorage)||
                    !ReferenceEquals(heldPlayer.HeadgearUse,heldHeadgear)||!ReferenceEquals(heldPlayer.CityTour,heldCity)||
                    !ReferenceEquals(heldPlayer.StarterTraining,heldTraining)||!ReferenceEquals(heldPlayer.StarterTown,heldTown)||
                    !ReferenceEquals(heldInventory.BagSlots,heldBag)||!ReferenceEquals(heldInventory.Equipment,heldEquipment)||
                    !ReferenceEquals(heldInventory.Items,heldItems)||!ReferenceEquals(heldInventory.StorageSlots,heldStorageSlots)||
                    !ReferenceEquals(heldPlayer.FactionTravel,heldJournal)||!ReferenceEquals(heldJournal?.Receipts,heldReceipts)||
                    !ReferenceEquals(heldState.ActiveSkills,heldActive)||!ReferenceEquals(heldActive.GetValueOrDefault(caller.CharacterId),heldActiveOwner)||
                    !ReferenceEquals(heldState.CombatSkills,heldCombat)||!ReferenceEquals(heldCombat.GetValueOrDefault(caller.CharacterId),heldCombatOwner))
                    throw new InvalidOperationException("travel_canonical_identity_changed");
            }
            string before=Quest283Admission.Fingerprint(store.State);
            if(request.Generation!=caller.Generation)return new(false,true,"stale_generation");
            var previous=heldReceipts?.FirstOrDefault(r=>r.Data.Request.OperationId==request.OperationId);
            // Host authenticates owner before calling. Replay is an immutable result,
            // while its wire State is separately generated from CURRENT authority.
            if(previous is not null)return previous.Data.Request==request?new(true,true,"replayed",true):new(false,true,"operation_conflict");
            string? code=authorize(caller,request);Identity();
            if(Quest283Admission.Fingerprint(store.State)!=before)throw new InvalidOperationException("travel_preimage_stale");
            if(code is not null)return new(false,otherSaved(),code);
            if(request.ExpectedPlayerRevision!=heldPlayer.Revision)return new(false,true,"stale_player_revision");
            if(request.ExpectedActorRevision!=heldActor.Revision)return new(false,true,"stale_actor_revision");
            bool depart=request.Action==FactionTravelContract.Depart;
            if(!maps.ShaolinLoaded)return new(false,true,"profile_unavailable");
            if(depart?heldPlayer.Position.Map!=100||FactionTravelPolicy.Away(heldPlayer):!FactionTravelPolicy.Away(heldPlayer)||heldPlayer.Position.Map!=204)
                return new(false,true,"invalid_request");
            if(heldPlayer.Hp<=0||heldActor.Travel is null||heldActor.Travel.PartyId is not null||
                heldPlayer.OrdinaryGrowth?.Receipts.Any(r=>!r.Timer.Completed)==true||(OrdinaryCrafting.OrdinaryCraftingPolicy.Pending(heldPlayer) is not null || Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(heldPlayer) is not null))
                return new(false,true,"busy");
            int historyReserve=depart?2:1;
            // Return spends the existing Away reservation; departure adds itself and its return.
            int revisionReserve=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(heldPlayer)+FactionTravelPolicy.ReservedRevisions(heldPlayer)+(depart?2:0);
            if(heldPlayer.Revision>AdventureInitialPolicy.MaximumRevision-revisionReserve||heldActor.Revision>long.MaxValue-revisionReserve||
                (heldReceipts?.Count??0)>FactionTravelPolicy.MaximumReceipts-historyReserve)return new(false,true,"history_capacity");
            long now=clock.GetUtcNow().ToUnixTimeMilliseconds();
            if(now<heldPlayer.CreatedUtc.ToUnixTimeMilliseconds()||now<(FactionTravelPolicy.Last(heldPlayer)?.Data.UnixMs??0))return new(false,true,"invalid_request");
            var destination=depart?ShaolinTravelProfile.Arrival:FactionTravelPolicy.Last(heldPlayer)!.Data.BeforePosition;
            if(!maps.Contains(destination)||!maps.Contains(heldPlayer.Position))return new(false,true,"profile_unavailable");
            var membership=npc.PrepareAdventureTransferMembership(new(caller.CharacterId,caller.Generation),destination.Map);
            Identity();
            if(Quest283Admission.Fingerprint(store.State)!=before)throw new InvalidOperationException("travel_preimage_stale");
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[caller.CharacterId];var a=next.Gameplay.Actors[caller.CharacterId];
            var from=maps.Descriptor(p.Position.Map);var to=maps.Descriptor(destination.Map);var prior=FactionTravelPolicy.Last(p);
            int fight=depart?1:prior!.Data.BeforeFightState;
            var receipt=FactionTravelPolicy.Receipt(new(caller.CharacterId,request,now,p.Position,destination,a.Travel!.FightState,fight,
                from.PolicyId,to.PolicyId,from.SemanticSha256,to.SemanticSha256,a.Revision+1,p.Revision+1,
                depart?request.OperationId:prior!.Data.JourneyId,prior?.Sha256??""));
            p.FactionTravel??=new(){CharacterId=caller.CharacterId,Generation=caller.Generation};p.FactionTravel.Receipts.Add(receipt);
            p.Position=destination;p.MovementProfileId=to.PolicyId;p.MovementProfileRevision=to.PolicyRevision;p.Revision++;
            a.Map=destination.Map;a.X=destination.ScriptX;a.Y=destination.ScriptY;a.Travel.FightState=fight;a.Revision++;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(store.State))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))
                return new(false,true,"history_capacity");
            var success=new FactionTravelResult(true,true,"committed");
            void Fence()
            {
                Identity();membership.Validate();
                if(store.PendingWantedMapEntry is not null||store.SecondLessonUnpublished||store.HasUnpublishedDurableSnapshot?.Invoke()==true)throw new InvalidOperationException("travel_concurrent_source_pending");
                if(Quest283Admission.Fingerprint(store.State)!=before)throw new InvalidOperationException("travel_preimage_stale");
                string? failure=authorize(caller,request);
                if(failure is not null||!otherSaved())throw new InvalidOperationException(failure??"not_saved");
                Identity();membership.Validate();
                if(store.PendingWantedMapEntry is not null||store.SecondLessonUnpublished||store.HasUnpublishedDurableSnapshot?.Invoke()==true)throw new InvalidOperationException("travel_concurrent_source_pending");
                if(Quest283Admission.Fingerprint(store.State)!=before)throw new InvalidOperationException("travel_preimage_stale");
            }
            Fence();ownsHold=true;store.WritePreparedWholeTransition(next,before,Fence);
            // Only preallocated value/reference assignments after durable replace.
            heldPlayer.Position=p.Position;heldPlayer.MovementProfileId=p.MovementProfileId;heldPlayer.MovementProfileRevision=p.MovementProfileRevision;
            heldPlayer.FactionTravel=p.FactionTravel;heldPlayer.Revision=p.Revision;
            heldActor.Map=a.Map;heldActor.X=a.X;heldActor.Y=a.Y;heldTravel!.FightState=a.Travel.FightState;heldActor.Revision=a.Revision;
            membership.Publish();store.CompletePreparedWholePublication();ownsHold=false;return success;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or JsonException or OverflowException)
        {
            if(store.WholeTransitionUnpublished||store.WholeTransitionReplacementAttempted)
            {store.LatchWholeTransitionRecoveryRequired();return new(false,false,"cold_reload_required");}
            return new(false,false,e is IOException or UnauthorizedAccessException?"save_failed":"invalid_request");
        }
        finally
        {
            if(ownsHold&&!store.WholeTransitionUnpublished&&!store.WholeTransitionReplacementAttempted)store.CompletePreparedWholePublication();
            executing=false;
        }
    }
}
