using System.Text.Json;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.HeadgearFocus;
namespace Jianxia2.BusinessHost.Adventure;

// Called under the existing BusinessServer gate. Construction is a NEW staged
// transaction; it invokes no original login, quest, reward or growth source.
internal sealed class AdventureCreationService
{
    private readonly BusinessStore _store;
    private readonly NpcLearningService _npc;
    private readonly TimeProvider _clock;
    private readonly Func<AdventurePosition, bool> _validPosition;
    private bool _executing, _restCreationFaulted;
    internal bool Quest293Enabled {get;set;}
    internal bool HeadgearFocusEnabled {get;set;}
    internal bool Faulted=>_restCreationFaulted;
    internal bool RestEnabled=>_store.OrdinaryRestEnabled&&!_restCreationFaulted;
    internal AdventureCreationService(BusinessStore store, NpcLearningService npc, TimeProvider clock, Func<AdventurePosition, bool> validPosition)
    {
        _store = store; _npc = npc; _clock = clock; _validPosition = validPosition;
        Validate(store.State);
        foreach (var player in store.State.AdventurePlayers.Values)
            if (!_validPosition(player.Position)) throw new InvalidDataException("adventure_loaded_position_not_on_navigation");
    }
    internal AdventureCreationResult Create(string account, string creationId, string name, uint appearanceId, string gender, string policyId = AdventureInitialPolicy.Id, int policyVersion = AdventureInitialPolicy.Version)
        => CreateCore(account, creationId, name, appearanceId, gender, policyId, policyVersion, null);

    internal AdventureCreationResult CreateRest(string account,string creationId,string name,uint appearanceId,string gender,
        string policyId,int policyVersion,OrdinaryRestCreationIntent intent,bool freshProfileAllowed)=>
        CreateCore(account,creationId,name,appearanceId,gender,policyId,policyVersion,intent,freshProfileAllowed);

    internal AdventureCreationResult CreateQuest293(string account,string creationId,string name,uint appearanceId,string gender,
        string policyId,int policyVersion,OrdinaryQuest293Identity intent,bool freshProfileAllowed)=>
        CreateCore(account,creationId,name,appearanceId,gender,policyId,policyVersion,null,freshProfileAllowed,intent);

    internal AdventureCreationResult CreateHeadgearFocus(string account,string creationId,string name,uint appearanceId,string gender,
        string policyId,int policyVersion,OrdinaryHeadgearFocusIntent? intent,bool freshProfileAllowed)=>
        intent is null?new(false,_npc.IsSaved,"headgear_creation_intent"):CreateCore(account,creationId,name,appearanceId,gender,policyId,policyVersion,null,freshProfileAllowed,null,intent);

    // New opt-in and exact durable replays use the same paired creation proposal.
    private AdventureCreationResult CreateCore(string account, string creationId, string name, uint appearanceId, string gender, string policyId, int policyVersion, OrdinaryRestCreationIntent? restIntent, bool freshProfileAllowed=true,OrdinaryQuest293Identity? quest293Intent=null,OrdinaryHeadgearFocusIntent? headgearIntent=null)
    {
        if (_restCreationFaulted) return new(false,false,"adventure_creation_result_unknown");
        if (_executing) throw new InvalidOperationException("adventure_creation_reentry");
        if (account is null || !BusinessStore.AccountNameValid(account) || !_store.State.Accounts.ContainsKey(account)) return new(false, true, "adventure_account_unknown");
        if (creationId is not { Length: 32 } || !creationId.All(char.IsAsciiHexDigit))
            return new(false, true, "adventure_creation_nonce_invalid");
        if (name is null) return new(false, true, restIntent is null?"adventure_character_name_invalid":"adventure_rest_creation_intent");
        if(restIntent is not null&&!OrdinaryRestCreationPolicy.Known(restIntent)) return new(false,_npc.IsSaved,"adventure_rest_creation_intent");
        if(quest293Intent is not null&&(!Quest293BirthPolicy.Known(quest293Intent,Quest293BirthPolicy.SourceSha256)||restIntent is not null||gender!="male"))return new(false,false,"quest293_creation_intent");
        if(headgearIntent is not null&&(!OrdinaryHeadgearFocusDefinitions.Known(headgearIntent)||restIntent is not null||quest293Intent is not null||gender!="male"||appearanceId!=1011))return new(false,false,"headgear_creation_intent");
        bool policyValid=AdventureInitialPolicy.RequestPolicyValid(policyId,policyVersion,gender);
        string nonce = AdventureInitialPolicy.Digest(creationId.ToLowerInvariant());
        string request = restIntent is not null&&!policyValid?"":OrdinaryRestCreationPolicy.RequestDigest(name, appearanceId, gender, policyId, policyVersion, restIntent);
        if(quest293Intent is not null)request=policyValid?Quest293BirthPolicy.RequestDigest(name,appearanceId,gender,policyId,policyVersion,quest293Intent):"";
        if(headgearIntent is not null)request=policyValid?HeadgearBirthPolicy.RequestDigest(name,appearanceId,gender,policyId,policyVersion,headgearIntent):"";
        string key = AdventureInitialPolicy.CreationKey(account, nonce);
        if (_store.State.AdventureCreations.TryGetValue(key, out var prior))
        {
            if(headgearIntent is not null)
            {
                if(prior.RequestSha256!=request||prior.HeadgearFocusBirth?.Intent!=headgearIntent)return new(false,_npc.IsSaved,"adventure_creation_nonce_conflict");
                if(!_store.State.AdventurePlayers.TryGetValue(prior.CharacterId,out var hPlayer)||!HeadgearBirthPolicy.PairValid(hPlayer,prior))return new(false,false,"adventure_creation_result_unknown");
                return new(true,_npc.IsSaved,"",prior.CharacterId,true);
            }
            if(prior.HeadgearFocusBirth is not null)return new(false,_npc.IsSaved,"adventure_creation_nonce_conflict");
            if(quest293Intent is not null)
            {
                if(prior.RequestSha256!=request||prior.Quest293Birth?.Identity!=quest293Intent)return new(false,_npc.IsSaved,"adventure_creation_nonce_conflict");
                if(!_store.State.AdventurePlayers.TryGetValue(prior.CharacterId,out var qPlayer)||!Quest293BirthPolicy.PairValid(qPlayer,prior,Quest293BirthPolicy.SourceSha256))return new(false,false,"adventure_creation_result_unknown");
                return new(true,_npc.IsSaved,"",prior.CharacterId,true);
            }
            if(prior.Quest293Birth is not null)return new(false,_npc.IsSaved,"adventure_creation_nonce_conflict");
            if (!OrdinaryRestCreationPolicy.ReplayMatches(prior, request, restIntent)) return new(false, _npc.IsSaved, "adventure_creation_nonce_conflict");
            if(restIntent is not null)
            {
                if(!_store.State.AdventurePlayers.TryGetValue(prior.CharacterId,out var created)||!OrdinaryRestCreationPolicy.PairValid(created,prior))
                    return new(false,false,"adventure_creation_result_unknown");
                return new(true,_npc.IsSaved,"",prior.CharacterId,true);
            }
            return policyValid?new(true,_npc.IsSaved,"",prior.CharacterId,true):new(false,_npc.IsSaved,"adventure_policy_mismatch");
        }
        if(headgearIntent is not null&&(!policyValid||!freshProfileAllowed||!HeadgearFocusEnabled||headgearIntent.Quest293 is not null&&!Quest293Enabled))return new(false,_npc.IsSaved,"headgear_creation_not_enabled");
        if(quest293Intent is not null&&(!policyValid||!freshProfileAllowed||!Quest293Enabled))return new(false,_npc.IsSaved,"quest293_creation_not_enabled");
        if(restIntent is not null&&(!policyValid||!freshProfileAllowed))return new(false,_npc.IsSaved,"adventure_policy_mismatch");
        if(restIntent is not null&&!RestEnabled)return new(false,_npc.IsSaved,"adventure_rest_creation_not_enabled");
        if (!BusinessStore.CharacterNameValid(name)) return new(false, true, "adventure_character_name_invalid");
        if (!AdventureInitialPolicy.PresentationValid(appearanceId, gender)) return new(false, true, "adventure_presentation_unsupported");
        if (!AdventureInitialPolicy.RequestPolicyValid(policyId, policyVersion, gender)) return new(false, true, "adventure_policy_mismatch");
        if (!_npc.IsSaved || _store.PendingWantedMapEntry is not null) return new(false, false, "adventure_existing_save_pending");
        if (_store.State.Characters.Values.Count(c => c.Account == account) >= AdventureInitialPolicy.MaximumCharactersPerAccount)
            return new(false, true, "adventure_character_slots_full");
        if (_store.State.SingleMapPlayerIdentity is not null&&_store.State.Characters.Count>=1)return new(false,true,"single_map_player_character_capacity");
        if (_store.State.Characters.Count >= AdventureInitialPolicy.MaximumPlayers || _store.State.NextCharacterId == uint.MaxValue)
            return new(false, true, "adventure_character_capacity");
        if (_store.State.Characters.Values.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))) return new(false, true, "adventure_character_name_taken");
        if (!_validPosition(_store.CreationSpawn)) return new(false, true, "adventure_spawn_not_on_navigation");
        var now = _clock.GetUtcNow();
        if (now.Offset != TimeSpan.Zero || now < DateTimeOffset.UnixEpoch) return new(false, true, "adventure_creation_clock_unsupported");
        _executing = true; bool restHandoff=false;
        try
        {
            uint id = _store.CreateAdventurePlayer(account, key, nonce, request, name, appearanceId, gender, now,
                (actorId, map) => _npc.PrepareNewActorMembership(actorId, map), restIntent,
                beforeRestPersist:restIntent is null&&quest293Intent is null&&headgearIntent is null?null:()=>restHandoff=true,quest293Intent:quest293Intent,headgearIntent:headgearIntent);
            return new(true, true, "", id);
        }
        catch(Exception) when((restIntent is not null||quest293Intent is not null||headgearIntent is not null)&&restHandoff)
        { _restCreationFaulted=true;return new(false,false,"adventure_creation_result_unknown"); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { return new(false, false, "adventure_creation_save_failed"); }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or OverflowException)
        {
            string code = ex.Message.StartsWith("adventure_", StringComparison.Ordinal) ? ex.Message : "adventure_creation_admission_failed";
            return new(false, _npc.IsSaved, code);
        }
        finally { _executing = false; }
    }

    internal static void Validate(OnlineState state)
    {
        if (state.AdventurePlayers is null || state.AdventureCreations is null || state.AdventurePlayers.Count > AdventureInitialPolicy.MaximumPlayers ||
            state.AdventureCreations.Count != state.AdventurePlayers.Count) throw new InvalidDataException("adventure_store_schema");
        foreach (var (id, p) in state.AdventurePlayers)
        {
            if (p is not null && p.TaskInitializationVersion != 1)
                throw new InvalidDataException("adventure_task_initialization_unsupported_new_save_required");
            if (p is null || p.CharacterId != id || !state.Characters.TryGetValue(id, out var owned) || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
                owned.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind || owned.ProvenanceDescription != AdventureInitialPolicy.ProvenanceFor(p.Gender) ||
                p.CharacterGeneration != actor.Generation || !AdventureInitialPolicy.ProfileValid(p) || p.Revision is < 1 or > AdventureInitialPolicy.MaximumRevision ||
                p.CreatedUtc.Offset != TimeSpan.Zero || p.CreatedUtc < DateTimeOffset.UnixEpoch || p.Experience is < 0 or > 2000000000 || p.Sect is < 0 or > 255 || p.Route is < 0 or > 255 ||
                p.MaxHp is < 1 or > 1000000 || p.Hp < 0 || p.Hp > p.MaxHp || actor.Level is < 1 or > 99 || actor.Potential is null ||
                actor.Economy is not { Cash: not null, ForgetTask1941: not null, Skill3Recipes: not null } || actor.Travel is null ||
                !(state.CombatTestWorld?.Players.ContainsKey(id) == true
                    ? CombatTestMap.CombatTestPositionBinding.Valid(state, id)
                    : SingleMapPlayerStorePolicy.Binding(state,id)||MobileMetricStorePolicy.PortalBinding(state,id)||MobileMetricStorePolicy.Map8Binding(state,id)||FactionTravel.FactionTravelPolicy.CurrentBindingValid(p)) || actor.Map != p.Position.Map || actor.X != p.Position.ScriptX || actor.Y != p.Position.ScriptY ||
                p.Tasks is null || !NoviceHunting.NovicePolicy.TaskDomainValid(p) ||
                p.Tasks.Values.Any(value => value is < int.MinValue or > int.MaxValue))
                throw new InvalidDataException("adventure_player_schema");
            if (state.Wanted.ContainsKey(id) || state.WantedTurnIns.ContainsKey(id) || state.WantedLifecycles.ContainsKey(id) ||
                state.WantedCombat?.Players.ContainsKey(id) == true || state.WantedWarrants.ContainsKey(id) || state.WantedRecoveries.ContainsKey(id) ||
                state.WantedMapEntries.ContainsKey(id) || state.PlayerGrowth.ContainsKey(id)) throw new InvalidDataException("adventure_parallel_authority_forbidden");
            // Training rounds are independent diagnostic fixtures, not actual HP/EXP/task authority.
            if (state.CombatTestWorld?.Players.ContainsKey(id) == true)
            {
                if (!CombatTestMap.CombatTestPositionBinding.Valid(state, id)) throw new InvalidDataException("combat_test_position_binding");
            }
            else if(!SingleMapPlayerStorePolicy.Binding(state,id))FactionTravel.FactionTravelPolicy.Validate(p, actor);
            if (state.CombatTestWorld?.Players.TryGetValue(id, out var testPlayer) == true)
            {
                if (CombatTest.CombatTestService.FreshProfileCode(state, id).Length != 0) throw new InvalidDataException("combat_test_mixed_ordinary_history");
                CombatTestItems.CombatTestItemPolicy.ValidatePlayer(p, testPlayer, actor.Level);
            }
            else
            {
                CityTour.CityTourPolicy.ValidateAdoption(p);
                ValidateInventory(p.Inventory, actor.Level, state.MobileMetricRecords.TryGetValue(id,out var mobileMetric)&&MobileMedicineInventoryPolicy.HasMedicine(mobileMetric), MobileRootMedicinePolicy.HasMedicine(state,id), HeadgearBirthPolicy.Authorised(state,p));
                HeadgearFocusHistory.Validate(p,actor.Revision);
            }
        }
        if (state.Characters.Values.Any(c => c.ProvenanceKind == AdventureInitialPolicy.ProvenanceKind && !state.AdventurePlayers.ContainsKey(c.Id)))
            throw new InvalidDataException("adventure_origin_without_player");
        HashSet<uint> receipts = [];
        foreach (var (key, r) in state.AdventureCreations)
        {
            if (r is null || !BusinessStore.AccountNameValid(r.Account) || !state.Accounts.ContainsKey(r.Account) ||
                !AdventureInitialPolicy.HashValid(r.NonceSha256) || !AdventureInitialPolicy.HashValid(r.RequestSha256) ||
                key != AdventureInitialPolicy.CreationKey(r.Account, r.NonceSha256) || !receipts.Add(r.CharacterId) ||
                !state.AdventurePlayers.TryGetValue(r.CharacterId, out var player) || !state.Characters.TryGetValue(r.CharacterId, out var owned) ||
                r.Account != owned.Account || r.Name != owned.Name || r.CharacterGeneration != player.CharacterGeneration ||
                r.AppearanceId != player.AppearanceId || r.Gender != player.Gender || r.PolicyId != player.PolicyId || r.PolicySha256 != player.PolicySha256 ||
                r.CreatedUtc != player.CreatedUtc || !OrdinaryRestCreationPolicy.PairValid(player, r) ||
                !Quest293BirthPolicy.PairValid(player,r,Quest293BirthPolicy.SourceSha256) || !HeadgearBirthPolicy.PairValid(player,r) ||
                r.RequestSha256 != (r.HeadgearFocusBirth is{} hBirth?HeadgearBirthPolicy.RequestDigest(r.Name,r.AppearanceId,r.Gender,player.PolicyId,player.PolicyVersion,hBirth.Intent):r.Quest293Birth is { } qBirth?Quest293BirthPolicy.RequestDigest(r.Name,r.AppearanceId,r.Gender,player.PolicyId,player.PolicyVersion,qBirth.Identity):OrdinaryRestCreationPolicy.RequestDigest(r.Name, r.AppearanceId, r.Gender, player.PolicyId, player.PolicyVersion, r.RestCreation?.Intent)))
                throw new InvalidDataException("adventure_creation_receipt_schema");
        }
        OrdinarySparring.OrdinarySparringPolicy.Validate(state);
        if (SectionBytes(state) + OrdinarySparring.OrdinarySparringPolicy.ReserveBytes(state) + (OrdinaryGrowth.OrdinaryGrowthService.ReserveBytes(state) + OrdinaryCrafting.OrdinaryCraftingService.ReserveBytes(state) + OrdinaryStorage.OrdinaryStoragePolicy.ReserveBytes(state) + FactionTravel.FactionTravelPolicy.ReserveBytes(state)) > AdventureInitialPolicy.MaximumSectionBytes) throw new InvalidDataException("adventure_store_budget");
    }
    internal static int SectionBytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(new { state.AdventurePlayers, state.AdventureCreations }, BusinessStore.Json).Length;
    internal static void ValidateInventory(StoredAdventureInventory? inventory, int level, bool allowMobileMedicine=false, bool allowRootMedicine=false, bool allowHeadgearFocus=false)
    {
        if (inventory is null || inventory.Version is not (1 or 2) || inventory.Width != AdventureInitialPolicy.BagWidth || inventory.Height != AdventureInitialPolicy.BagHeight ||
            inventory.MaximumWeight != AdventureInitialPolicy.MaximumWeight || inventory.NextInstanceId is < 1 or > (long)int.MaxValue + 1 ||
            inventory.BagSlots is not { Count: AdventureInitialPolicy.BagWidth * AdventureInitialPolicy.BagHeight } ||
            inventory.Equipment is null || inventory.Equipment.Count > 16 || inventory.Items is null || inventory.Items.Count > 104)
            throw new InvalidDataException("adventure_inventory_schema");
        foreach (var (id, item) in inventory.Items)
            if (item is null || id < 1 || id >= inventory.NextInstanceId || id > int.MaxValue || item.InstanceId != id || item.Generation < 1 ||
                item.Genre is < 0 or > 1000000 || item.Detail is < 0 or > 1000000 || item.Particular is < 0 or > 1000000 ||
                item.Name is not { Length: >= 1 and <= 128 } || item.Name.Any(char.IsControl) || !(allowMobileMedicine&&MobileMedicineInventoryPolicy.ItemShape(item)||allowRootMedicine&&MobileRootMedicinePolicy.ItemShape(item)||CityTour.CityTourPolicy.QuantityValid(item, inventory.Version)) || item.Weight is < 0 or > 1000000 ||
                (item.RequiredLevel is < 1 or > 99)&&!(allowMobileMedicine&&MobileMedicineInventoryPolicy.ItemShape(item)||allowRootMedicine&&MobileRootMedicinePolicy.ItemShape(item)) || item.EquipmentSlot is < 0 or > 16 || !AdventureInitialPolicy.HashValid(item.SourceCatalogSha256))
                throw new InvalidDataException("adventure_item_schema");
        HashSet<long> located = [];
        foreach (long id in inventory.BagSlots)
            if (id != 0 && (!inventory.Items.ContainsKey(id) || !located.Add(id))) throw new InvalidDataException("adventure_bag_ownership");
        foreach (var (slot, id) in inventory.Equipment)
            if (slot is < 1 or > 16 || !inventory.Items.TryGetValue(id, out var item) || (item.EquipmentSlot != slot && !(allowHeadgearFocus && slot==OrdinaryHeadgearFocusDefinitions.EquipmentLocation && Headgear.HeadgearPolicy.IsCap(item,2))) || item.RequiredLevel > level || !located.Add(id))
                throw new InvalidDataException("adventure_equipment_ownership");
        if (inventory.StorageSlots is not null)
        {
            if(inventory.StorageSlots.Count!=24)throw new InvalidDataException("storage_slot_schema");
            foreach(long id in inventory.StorageSlots)
                if(id!=0&&(!inventory.Items.ContainsKey(id)||!located.Add(id)))throw new InvalidDataException("storage_location_conflict");
        }
        if (located.Count != inventory.Items.Count || inventory.CurrentWeight > inventory.MaximumWeight) throw new InvalidDataException("adventure_inventory_capacity");
    }
}
