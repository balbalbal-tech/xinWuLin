using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    // The live owner must hold the BusinessServer serialization gate. Unlike
    // stopped imports this never replaces OnlineState or LearningState references.
    internal uint CreateAdventurePlayer(string account, string key, string nonceHash, string requestHash, string name, uint appearanceId, string gender,
        DateTimeOffset now, Func<long, int, Action> prepareMembership, OrdinaryRestCreationIntent? restIntent = null, Action? beforeRestPersist = null, OrdinaryQuest293Identity? quest293Intent=null, OrdinaryHeadgearFocusIntent? headgearIntent=null)
    {
        if(quest293Intent is not null&&(!Quest293Transactions.Quest293BirthPolicy.Known(quest293Intent,Quest293Transactions.Quest293BirthPolicy.SourceSha256)||restIntent is not null||beforeRestPersist is null))
            throw new InvalidDataException("quest293_creation_intent");
        if(headgearIntent is not null&&(!OrdinaryHeadgearFocusDefinitions.Known(headgearIntent)||restIntent is not null||quest293Intent is not null||beforeRestPersist is null||
            State.CombatTestWorld is not null||MobileTumoDemoEnabled||MobileFemaleProfileEnabled||MobileWeaponSupplyEnabled||MobileGrowthEnabled||_singleMapPlayerMap is not null||_freshMobileNavigation is not null))
            throw new InvalidDataException("headgear_creation_intent");
        if (PendingWantedMapEntry is not null) throw new InvalidOperationException("adventure_existing_map_entry_pending");
        // Explicit ordinary-root opt-in only. Loading/replay never sets this flag.
        if(restIntent is not null&&(!OrdinaryRestEnabled||!OrdinaryRestCreationPolicy.Known(restIntent)))
            throw new InvalidDataException("adventure_rest_creation_not_enabled");
        if(restIntent is not null&&beforeRestPersist is null)
            throw new InvalidOperationException("adventure_rest_creation_handoff_required");
        Validate(State);
        if(MobileTumoDemoEnabled&&(appearanceId!=1011||gender!="male"))throw new InvalidDataException("mobile_tumo_creation_identity_required");
        if(MobileFemaleProfileEnabled && (appearanceId!=AdventureInitialPolicy.FemaleAppearanceId||gender!="female"))throw new InvalidDataException("mobile_female_creation_identity_required");
        if(MobileWeaponSupplyEnabled&&State.NextCharacterId>=Jianxia2.Shared.MobileWeaponSupplyCatalog.CharacterLimitExclusive)throw new InvalidDataException("mobile_weapon_supply_character_domain");
        var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State, Json), Json)!;
        BindSingleMapPlayerContext(next);
        uint id = next.NextCharacterId, nextId = checked(id + 1);
        if(MobileFemaleEquipmentEnabled&&id>=Jianxia2.Shared.MobileFemaleEquipmentCatalog.CharacterLimitExclusive)throw new InvalidDataException("mobile_female_equipment_character_domain");
        var owned = new OwnedCharacter(id, account, name, AdventureInitialPolicy.ProvenanceKind, AdventureInitialPolicy.ProvenanceFor(gender), []);
        var actor = new LearningActor { Id = id, Generation = 1, Level = AdventureInitialPolicy.InitialLevel, Potential = 0,
            Map = AdventureInitialPolicy.Spawn.Map, X = AdventureInitialPolicy.Spawn.ScriptX, Y = AdventureInitialPolicy.Spawn.ScriptY,
            Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] }, Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" } };
        var player = AdventureInitialPolicy.NewPlayer(id, now, appearanceId, gender);
        if(_singleMapPlayerMap is{} singleMap){player.Position=CreationSpawn;player.MovementProfileId=singleMap.WorldPolicy;player.MovementProfileRevision=1;actor.Map=player.Position.Map;actor.X=player.Position.ScriptX;actor.Y=player.Position.ScriptY;}
        // Only this future fresh-creation transaction originates the zero-domain policy.
        player.TaskInitializationVersion = 1;
        var receipt = new StoredAdventureCreation { Account = account, NonceSha256 = nonceHash, RequestSha256 = requestHash, Name = name,
            CharacterId = id, CharacterGeneration = 1, AppearanceId = appearanceId, Gender = gender, PolicyId = player.PolicyId,
            PolicySha256 = player.PolicySha256, CreatedUtc = now };
        if (restIntent is not null) OrdinaryRestCreationPolicy.BindFresh(player, receipt, restIntent);
        if(headgearIntent is not null)HeadgearFocus.HeadgearBirthPolicy.BindFresh(player,receipt,headgearIntent);
        if(quest293Intent is not null)Quest293Transactions.Quest293BirthPolicy.BindFresh(player,receipt,quest293Intent,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        next.Characters.Add(id, owned); next.Gameplay.Actors.Add(id, actor); next.AdventurePlayers.Add(id, player); next.AdventureCreations.Add(key, receipt); next.NextCharacterId = nextId;
        if(MobileFemaleEquipmentEnabled){next.MobileFemaleEquipments!.Add(id,MobileFemaleEquipmentPolicy.Create(id,player.CharacterGeneration));State.MobileFemaleEquipments!.EnsureCapacity(State.MobileFemaleEquipments.Count+1);}
        if(MobileTumoDemoEnabled)
        {
            next.MobileTumoCasts!.Add(id,new(){Version=MobileTumoDemoPolicy.CastVersion(next),Character=id,Generation=player.CharacterGeneration,Gas=MobileBladeRootCombatPolicy.WorldEnabled(next)?MobileLuohanRootContract.InitialGas:null,GasRevision=MobileBladeRootCombatPolicy.WorldEnabled(next)?1L:null});
            if(MobileBladeRootCombatPolicy.WorldEnabled(next))
            {MobileBladeRootCombatPolicy.InitializeFresh(next,id);State.MobileBladeRootCombats!.EnsureCapacity(State.MobileBladeRootCombats.Count+1);}
            MobileTumoEquipmentPolicy.InitializeFresh(next,id,player.CharacterGeneration,now.ToUnixTimeMilliseconds(),MobileWeaponInstancePolicy.NewInputs(now.ToUnixTimeMilliseconds()));
            if(MobileBladeRootCombatPolicy.WorldEnabled(next))
            {
                // The private creation proposal is still unpublished. Apply the
                // known source30 contribution once without filling current HP/MP.
                MobileDachengPassivePolicy.InitializeFresh(next,id);
                State.MobileDachengPassives!.EnsureCapacity(State.MobileDachengPassives.Count+1);
            }
            State.MobileTumoCasts!.EnsureCapacity(State.MobileTumoCasts.Count+1);
            State.MobileTumoWeapons!.EnsureCapacity(State.MobileTumoWeapons.Count+1);
        }
        if(_singleMapPlayerMap is{} singlePlayerMap)
        {
            if(!_freshMobileNavigation!.Contains(new(singlePlayerMap.SpawnX,singlePlayerMap.SpawnZ)))throw new InvalidDataException("single_map_player_spawn_not_walkable");
            next.MobileMetricRecords.Add(id,MobileMetricStorePolicy.Create(next,id,true,singlePlayerMap));State.MobileMetricRecords.EnsureCapacity(State.MobileMetricRecords.Count+1);
        }
        else if(_freshMobileNavigation?.Map is { } freshMap && (MobileFemaleProfileEnabled || freshMap.MobileMapId==8 || freshMap.AllowsPortalTravel))
        {
            var map=_freshMobileNavigation.Map;var oldMetric=MobileRuntimePolicy.Metric(player.Position);
            var point=map.MobileMapId==25?Jianxia2.MobileMetric.MetricProjection.ImportInitialFixedMillion(oldMetric.X,oldMetric.Z):new Jianxia2.MobileMetric.MetricPoint(map.SpawnX,map.SpawnZ);
            if(!_freshMobileNavigation.Contains(point))throw new InvalidDataException("mobile_map8_spawn_not_walkable");
            if(map.MobileMapId==8)player.Position=MobileMetricStorePolicy.Mirror(point,map);
            var metricRecord=MobileMetricStorePolicy.Create(next,id,true,map);
            player.Position=MobileMetricStorePolicy.Mirror(point,map);
            if(!MobileFemaleProfileEnabled){player.MovementProfileId=map.WorldPolicy;player.MovementProfileRevision=1;}
            actor.Map=player.Position.Map;actor.X=player.Position.ScriptX;actor.Y=player.Position.ScriptY;
            next.MobileMetricRecords.Add(id,metricRecord);
            State.MobileMetricRecords.EnsureCapacity(State.MobileMetricRecords.Count+1);
        }
        if(MobileTaskFlowEnabled)InitializeMobileTaskFlow(next,id);
        else if(MobileGrowthEnabled)MobileMetricGrowthPolicy.MarkFresh(next,id);
        // Write() also removes resolved arrivals. Remove them from this private
        // proposal first so the exact old-owner deletions are prepared before the
        // durable write and can be mirrored without allocation after success.
        if(MobileEquipmentPreviewEnabled)
        {next.MobileEquipmentPreviews.Add(id,MobileEquipmentPreviewPolicy.Create(id,player.CharacterGeneration));State.MobileEquipmentPreviews.EnsureCapacity(State.MobileEquipmentPreviews.Count+1);}
        var resolved = WantedMapEntryPersistence.RemoveResolved(next);
        Validate(next); ValidateHeldDomain(next); OnlineSnapshotCapacity.RequireImportRoom(next);
        if (AdventureCreationService.SectionBytes(next) + AdventureInitialPolicy.CreationAdmissionReserveBytes > AdventureInitialPolicy.MaximumSectionBytes ||
            !OnlineSnapshotCapacity.CanAdmit(next, AdventureInitialPolicy.CreationAdmissionReserveBytes) || !OnlineSnapshotCapacity.CanAdmitActor(next, 1024))
            throw new InvalidDataException("adventure_creation_capacity");
        State.Characters.EnsureCapacity(State.Characters.Count + 1);
        State.Gameplay.Actors.EnsureCapacity(State.Gameplay.Actors.Count + 1);
        State.AdventurePlayers.EnsureCapacity(State.AdventurePlayers.Count + 1);
        State.AdventureCreations.EnsureCapacity(State.AdventureCreations.Count + 1);
        Action commitMembership = prepareMembership(id, actor.Map) ?? throw new InvalidOperationException("adventure_membership_preparation_missing");
        if(restIntent is not null||quest293Intent is not null||headgearIntent is not null)beforeRestPersist!();
        Write(next);
        // Everything below is preallocated and has no business validation/callback
        // beyond the trusted prepared HashSet add. No source script is invoked.
        State.Characters.Add(id, owned); State.Gameplay.Actors.Add(id, actor);
        State.AdventurePlayers.Add(id, player); State.AdventureCreations.Add(key, receipt); State.NextCharacterId = nextId;
        if(next.MobileMetricRecords.TryGetValue(id,out var metric))State.MobileMetricRecords.Add(id,metric);
        if(next.MobileEquipmentPreviews.TryGetValue(id,out var preview))State.MobileEquipmentPreviews.Add(id,preview);
        if(next.MobileFemaleEquipments?.TryGetValue(id,out var femaleEquipment)==true)State.MobileFemaleEquipments!.Add(id,femaleEquipment);
        if(next.MobileTumoWeapons?.TryGetValue(id,out var tumoWeapon)==true)State.MobileTumoWeapons!.Add(id,tumoWeapon);
        if(next.MobileTumoCasts?.TryGetValue(id,out var tumoCasts)==true)State.MobileTumoCasts!.Add(id,tumoCasts);
        if(next.MobileBladeRootCombats?.TryGetValue(id,out var bladeRoot)==true)State.MobileBladeRootCombats!.Add(id,bladeRoot);
        if(next.MobileDachengPassives?.TryGetValue(id,out var passive)==true)State.MobileDachengPassives!.Add(id,passive);
        foreach (var movement in resolved) State.WantedMapEntries.Remove(movement.CharacterId);
        commitMembership();
        return id;
    }
}
