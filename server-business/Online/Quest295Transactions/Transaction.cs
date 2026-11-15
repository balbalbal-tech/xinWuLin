using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Quest295Transactions;

internal sealed record Quest295Caller(uint CharacterId,int Generation,string Account,long OwnerToken);
internal sealed record Quest295Result(bool Accepted,bool Saved,string Code,StoredQuest295Receipt? Receipt=null,bool WasReplay=false);

// Actual whole-root transaction adapter. Host supplies same-gate authority and
// exact NEW Huogong/Xuanming contact. No readonly planner is invoked or relaxed.
internal sealed class Quest295Transaction(BusinessStore store,Quest295SourceCatalog source,
    Func<Quest295Caller,bool,string?> authorize,
    Func<Quest295Caller,OrdinaryQuest295Action,string?> contact,
    Func<bool> otherSaved,TimeProvider clock)
{
    private bool executing,faulted;
    internal bool PublicationFaulted=>faulted;
    internal bool Faulted=>faulted||store.WholeTransitionUnpublished||store.SecondLessonUnpublished||
        store.HasUnpublishedDurableSnapshot?.Invoke()==true;
    internal Quest295Result Apply(Quest295Caller caller,OrdinaryQuest295Action action,OrdinaryQuest295Command request)
    {
        if(executing)return Reject("quest295_reentry");
        executing=true;bool ownsHold=false;
        try
        {
            if(Faulted)return Reject("quest295_cold_reload_required",false);
            Quest295Validation.RequireLoadedSource(source);
            Quest283Admission.RequireStoreAvailable(store);
            if(action is not (OrdinaryQuest295Action.Accept or OrdinaryQuest295Action.Finish)||request is null||
                !OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(request.RequestId)||
                !Quest293BirthPolicy.Known(request.Identity,Quest293BirthPolicy.SourceSha256)||request.Generation<1||
                request.ActorRevision<1||request.PlayerRevision<1)
                return Reject("quest295_request_invalid");
            BusinessStore.Validate(store.State);
            if(caller is null||caller.OwnerToken<=0||caller.CharacterId!=request.CharacterId||
                !store.State.Characters.TryGetValue(caller.CharacterId,out var owned)||owned.Account!=caller.Account||
                owned.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||
                !store.State.AdventurePlayers.TryGetValue(caller.CharacterId,out var heldPlayer)||
                !store.State.Gameplay.Actors.TryGetValue(caller.CharacterId,out var heldActor)||
                caller.Generation!=heldPlayer.CharacterGeneration||caller.Generation!=heldActor.Generation||
                request.Generation!=caller.Generation||heldPlayer.Quest293Birth is not { } birth||birth.Identity!=request.Identity)
                return Reject("quest295_owner_or_birth_required");
            var heldState = store.State; var heldGameplay = heldState.Gameplay;
            var heldPlayers = heldState.AdventurePlayers; var heldActors = heldGameplay.Actors;
            var heldCharacters = heldState.Characters; var heldAccounts = heldState.Accounts;
            var heldAccount = heldAccounts[caller.Account];
            var heldInventory = heldPlayer.Inventory; var heldEconomy = heldActor.Economy;
            var heldSkills = heldActor.Skills; var heldTravel = heldActor.Travel;
            var heldTasks = heldPlayer.Tasks; var heldGrowth = heldPlayer.OrdinaryGrowth;
            var heldGrowthReceipts = heldGrowth?.Receipts;
            var heldHunting = heldPlayer.NoviceHunting; var heldCrafting = heldPlayer.OrdinaryCrafting;
            var heldProgression = heldPlayer.OrdinaryProgression; var heldQuest = heldPlayer.Quest283;
            var held293 = heldPlayer.Quest293; var held294 = heldPlayer.Quest294; var held295 = heldPlayer.Quest295; var heldBirth = heldPlayer.Quest293Birth;
            var heldResources = heldPlayer.CombatResources; var heldStorage = heldPlayer.OrdinaryStorage;
            var heldHeadgear = heldPlayer.HeadgearUse; var heldCity = heldPlayer.CityTour;
            var heldTraining = heldPlayer.StarterTraining; var heldTown = heldPlayer.StarterTown;
            var heldJournal = heldPlayer.FactionTravel; var heldJournalReceipts = heldJournal?.Receipts;
            var heldSkillIdentity = new Quest283SkillIdentity(heldState,caller.CharacterId);
            var heldBag = heldInventory.BagSlots; var heldEquipment = heldInventory.Equipment;
            var heldItems = heldInventory.Items; var heldStorageSlots = heldInventory.StorageSlots;
            void RequireHeldIdentity()
            {
                heldSkillIdentity.RequireUnchanged(store.State,caller.CharacterId);
                if (!ReferenceEquals(store.State, heldState) || !ReferenceEquals(heldState.Gameplay, heldGameplay) ||
                    !ReferenceEquals(heldState.AdventurePlayers, heldPlayers) || !ReferenceEquals(heldGameplay.Actors, heldActors) ||
                    !ReferenceEquals(heldState.Characters, heldCharacters) || !ReferenceEquals(heldState.Accounts, heldAccounts) ||
                    !heldPlayers.TryGetValue(caller.CharacterId, out var currentPlayer) || !ReferenceEquals(currentPlayer, heldPlayer) ||
                    !heldActors.TryGetValue(caller.CharacterId, out var currentActor) || !ReferenceEquals(currentActor, heldActor) ||
                    !heldCharacters.TryGetValue(caller.CharacterId, out var currentCharacter) || !ReferenceEquals(currentCharacter, owned) ||
                    !heldAccounts.TryGetValue(caller.Account, out var currentAccount) || !ReferenceEquals(currentAccount, heldAccount) ||
                    !ReferenceEquals(heldPlayer.Inventory, heldInventory) || !ReferenceEquals(heldActor.Economy, heldEconomy) ||
                    !ReferenceEquals(heldActor.Skills, heldSkills) || !ReferenceEquals(heldActor.Travel, heldTravel) ||
                    !ReferenceEquals(heldPlayer.Tasks, heldTasks) || !ReferenceEquals(heldPlayer.FactionTravel, heldJournal) ||
                    !ReferenceEquals(heldJournal?.Receipts, heldJournalReceipts) || !ReferenceEquals(heldPlayer.OrdinaryGrowth, heldGrowth) ||
                    !ReferenceEquals(heldGrowth?.Receipts, heldGrowthReceipts) || !ReferenceEquals(heldPlayer.NoviceHunting, heldHunting) ||
                    !ReferenceEquals(heldPlayer.OrdinaryCrafting, heldCrafting) || !ReferenceEquals(heldPlayer.OrdinaryProgression, heldProgression) ||
                    !ReferenceEquals(heldPlayer.Quest283, heldQuest) || !ReferenceEquals(heldPlayer.Quest293, held293) || !ReferenceEquals(heldPlayer.Quest294, held294) || !ReferenceEquals(heldPlayer.Quest295, held295) || !ReferenceEquals(heldPlayer.Quest293Birth, heldBirth) || !ReferenceEquals(heldPlayer.CombatResources, heldResources) ||
                    !ReferenceEquals(heldPlayer.OrdinaryStorage, heldStorage) || !ReferenceEquals(heldPlayer.HeadgearUse, heldHeadgear) ||
                    !ReferenceEquals(heldPlayer.CityTour, heldCity) || !ReferenceEquals(heldPlayer.StarterTraining, heldTraining) ||
                    !ReferenceEquals(heldPlayer.StarterTown, heldTown) || !ReferenceEquals(heldInventory.BagSlots, heldBag) ||
                    !ReferenceEquals(heldInventory.Equipment, heldEquipment) || !ReferenceEquals(heldInventory.Items, heldItems) ||
                    !ReferenceEquals(heldInventory.StorageSlots, heldStorageSlots))
                    throw new InvalidOperationException("quest295_canonical_identity_changed");
            }
            string? denied=authorize(caller,false);RequireHeldIdentity();if(denied is not null)return Reject(denied);
            var previous=Quest295ReceiptCodec.Find(heldPlayer.Quest295,request.RequestId);
            if(previous is not null)return Quest295ReceiptCodec.SameRequest(previous,action,request)
                ?new(true,otherSaved(),"",previous,true):Reject("quest295_request_id_conflict");
            if(!otherSaved())return Reject("quest295_other_save_pending",false);
            denied=authorize(caller,true)??contact(caller,action);RequireHeldIdentity();if(denied is not null)return Reject(denied);
            long now=clock.GetUtcNow().ToUnixTimeMilliseconds();
            if(heldPlayer.Revision!=request.PlayerRevision||heldActor.Revision!=request.ActorRevision)
                return Reject("quest295_revision_stale");
            int reserve=FactionTravel.FactionTravelPolicy.ReservedRevisions(heldPlayer);
            if(heldPlayer.Revision>=AdventureInitialPolicy.MaximumRevision-reserve||heldActor.Revision>=long.MaxValue-reserve)
                return Reject("quest295_revision_exhausted");
            if(heldPlayer.Quest294?.Completion is not { } completed294||completed294.Sha256!=request.Completion294Sha256||
                heldPlayer.Sect!=1||heldPlayer.Route!=0||heldPlayer.Hp<=0)
                return Reject("quest295_completed294_required");
            if(!Quest283SkillCompatibility.PersistedIdle(store.State,caller.CharacterId)||
                heldPlayer.OrdinaryGrowth?.Receipts.Any(g=>!g.Timer.Completed)==true||
                OrdinaryCraftingPolicy.Pending(heldPlayer) is not null||OrdinaryCraftingRestHistory.Pending(heldPlayer) is not null)
                return Reject("quest295_pending_activity");
            if(now<completed294.Data.UnixMs||now<Quest283SkillCompatibility.LatestCompatibleTime(store.State,caller.CharacterId)||
                heldPlayer.OrdinaryGrowth?.Receipts.Any(g=>g.Timer.CompletedUnixMs>now)==true||
                heldPlayer.OrdinaryCrafting?.Receipts.Any(c=>c.TerminalUnixMs>now)==true||
                OrdinaryCraftingRestHistory.Times(heldPlayer).Any(t=>t>now))return Reject("quest295_clock_unsupported");
            if(action==OrdinaryQuest295Action.Accept?(heldPlayer.Quest295 is not null||request.AcceptanceSha256 is not null):
                (heldPlayer.Quest295?.Acceptance is not { } acceptance||heldPlayer.Quest295.Completion is not null||
                 request.AcceptanceSha256!=acceptance.Sha256||now<acceptance.Data.UnixMs))
                return Reject("quest295_phase_mismatch");
            string before=Quest283Admission.Fingerprint(store.State);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[caller.CharacterId];var a=next.Gameplay.Actors[caller.CharacterId];
            int cells=p.Inventory.FreeCells;long weight=checked((long)p.Inventory.MaximumWeight-p.Inventory.CurrentWeight);
            var delta=action==OrdinaryQuest295Action.Accept?Quest295SourceDelta.Accept(p.Tasks,p.Experience,cells,weight):
                Quest295SourceDelta.Finish(p.Tasks,p.Experience,p.Quest295!.Acceptance.Data.ActiveSlot,
                    p.Quest295.Acceptance.Data.CounterAfter,cells,weight);
            p.Tasks=delta.Tasks.ToDictionary(x=>x.Key,x=>x.Value);p.Experience=delta.ExperienceAfter;
            p.Revision=checked(p.Revision+1);a.Revision=checked(a.Revision+1);
            var growth=p.OrdinaryGrowth?.Receipts??[];
            var receipt=Quest295ReceiptCodec.Create(new(action,request,Quest293BirthPolicy.ManifestHash(birth),
                action==OrdinaryQuest295Action.Accept?"":p.Quest295!.Acceptance.Sha256,now,a.Revision,p.Revision,
                delta.ActiveSlot,delta.CounterBefore,delta.CounterAfter,delta.ExperienceBefore,delta.ExperienceAfter,
                cells,weight,growth.Count,OrdinaryProgressionPolicy.HistoryDigest(growth)));
            if(action==OrdinaryQuest295Action.Accept)p.Quest295=new(){Acceptance=receipt};else p.Quest295!.Completion=receipt;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(store.State))||
                !OnlineSnapshotCapacity.CanAdmitActor(next,0))return Reject("quest295_snapshot_capacity");
            var success=new Quest295Result(true,true,"",receipt);
            void Fence()
            {
                RequireHeldIdentity();
                if(Quest283Admission.Fingerprint(store.State)!=before)throw new InvalidOperationException("quest295_preimage_stale");
                string? code=authorize(caller,true)??contact(caller,action);
                if(code is not null)throw new InvalidOperationException(code);
                if(!otherSaved())throw new InvalidOperationException("quest295_other_save_pending");
                RequireHeldIdentity();
                if(Quest283Admission.Fingerprint(store.State)!=before)throw new InvalidOperationException("quest295_preimage_stale");
            }
            Fence();ownsHold=true;store.WritePreparedWholeTransition(next,before,Fence);
            heldPlayer.Tasks=p.Tasks;heldPlayer.Experience=p.Experience;heldPlayer.Quest295=p.Quest295;
            heldPlayer.Revision=p.Revision;heldActor.Revision=a.Revision;
            store.CompletePreparedWholePublication();ownsHold=false;return success;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or JsonException or OverflowException)
        {
            if(store.WholeTransitionUnpublished||store.WholeTransitionReplacementAttempted)
            {faulted=true;store.LatchWholeTransitionRecoveryRequired();return Reject("quest295_cold_reload_required",false);}
            return Reject("quest295_admission_or_save_failed",false);
        }
        finally
        {
            if(ownsHold&&!store.WholeTransitionUnpublished&&!store.WholeTransitionReplacementAttempted)store.CompletePreparedWholePublication();
            if(ownsHold&&(store.WholeTransitionUnpublished||store.WholeTransitionReplacementAttempted))faulted=true;
            executing=false;
        }
    }
    private static Quest295Result Reject(string code,bool saved=true)=>new(false,saved,code);
}
