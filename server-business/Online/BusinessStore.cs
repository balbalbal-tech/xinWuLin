using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatSkills;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

internal sealed class LocalAccount
{
    [JsonRequired]public string Username{get;set;}="";[JsonRequired]public string Salt{get;set;}="";[JsonRequired]public string PasswordHash{get;set;}="";[JsonRequired]public int Iterations{get;set;}=PasswordCredentials.Iterations;
}
internal sealed record OwnedCharacter([property:JsonRequired]uint Id,[property:JsonRequired]string Account,[property:JsonRequired]string Name,[property:JsonRequired]string ProvenanceKind,[property:JsonRequired]string ProvenanceDescription,[property:JsonRequired]List<string> AuthorizedBusinessNpcs);
internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileTumoWorld? MobileTumoWorld {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredTumoWeaponOwner>? MobileTumoWeapons {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileTumoCasts>? MobileTumoCasts {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileBladeRootCombat>? MobileBladeRootCombats {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileDachengPassiveOwner>? MobileDachengPassives {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileFemaleProfile? MobileFemaleProfile {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredFemaleEquipmentOwner>? MobileFemaleEquipments {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileEquipmentCombatWorld? MobileEquipmentCombatWorld {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileLoginHistory>? MobileLoginHistories {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileIronSpear>? MobileIronSpears {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileWeaponSupplies>? MobileWeaponSupplies {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredMobileWeaponInstance>? MobileWeaponInstances {get;set;}
    public Dictionary<uint,StoredMobileEquipmentPreview> MobileEquipmentPreviews {get;set;}=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CombatTest.StoredCombatTestWorld? CombatTestWorld { get; set; }
    [JsonRequired]public string Mode{get;set;}=BusinessStore.Mode;[JsonRequired]public int Version{get;set;}=1;[JsonRequired]public uint NextCharacterId{get;set;}=1;
    [JsonRequired]public Dictionary<string,LocalAccount> Accounts{get;set;}=[];[JsonRequired]public Dictionary<uint,OwnedCharacter> Characters{get;set;}=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public Jianxia2.Shared.SourceWorld.SourceSingleMapPlanIdentity? SingleMapIdentity {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerIdentity? SingleMapPlayerIdentity {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? SingleMapPersistenceSchema {get;set;}
    [JsonIgnore]internal MobileMapDefinition? SingleMapPlayerMap {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public SourceSingleMapPopulationIdentity? SingleMapPopulationIdentity {get;set;}
    [JsonRequired]public LearningState Gameplay{get;set;}=new(){Parties=[],WorldProfile=TransferWorldCatalog.PackageSha256};
    // Additive optional field: old saves contain no training rounds. This never
    // supplies missing production actor HP or combat initialization values.
    public Dictionary<uint,StoredTrainingRound> Training{get;set;}=[];
    // Absent in older saves means no trusted wanted-dialogue assignment.
    // It never supplies missing tasks, native monster attributes or kill rights.
    public Dictionary<uint,StoredWantedAssignment> Wanted{get;set;}=[];
    // Optional additive profile. Absence leaves turn-in prerequisites Unknown.
    public Dictionary<uint,StoredWantedTurnIn> WantedTurnIns{get;set;}=[];
    // Canonical lifecycle player state is mutually exclusive with those legacy profiles.
    public Dictionary<uint,StoredWantedLifecycle> WantedLifecycles{get;set;}=[];
    // Optional additive receipts of actual trusted map transitions. No import or
    // client request can supply these; absence in an old save means no arrival.
    public Dictionary<uint,StoredWantedMapEntry> WantedMapEntries{get;set;}=[];
    // Optional, explicit own-world combat state. Old saves retain Unknown player
    // combat values; enabling the mode never creates a fixture profile.
    public StoredWantedCombat? WantedCombat{get;set;}
    // Independent, bounded journal survives lifecycle spawn/death journal replacement.
    public Dictionary<uint,StoredWantedWarrantState> WantedWarrants{get;set;}=[];
    public Dictionary<uint,StoredWantedRecovery> WantedRecoveries{get;set;}=[];
    public Dictionary<uint,StoredPlayerGrowth> PlayerGrowth{get;set;}=[];
    // Explicit fresh-player policy; old imports receive no inferred actor values.
    public Dictionary<uint,StoredAdventurePlayer> AdventurePlayers{get;set;}=[];
    public Dictionary<uint,StoredMobileMetric> MobileMetricRecords{get;set;}=[];
    public Dictionary<uint,StoredMobileRuntime> MobileRuntimeRecords{get;set;}=[];
    public Dictionary<string,StoredAdventureCreation> AdventureCreations{get;set;}=[];
    // Optional combat ownership is separate from life skills. Missing means none.
    public StoredCombatSkillWorld? CombatSkillWorld{get;set;}
    public Dictionary<uint,StoredCombatSkills> CombatSkills{get;set;}=[];
    public StoredActiveSkillWorld? ActiveSkillWorld{get;set;}
    public Dictionary<uint,StoredActiveSkillOwner> ActiveSkills{get;set;}=[];
}
public sealed class ImportedEconomy
{
    [JsonRequired]public long? Cash{get;set;}[JsonRequired]public long? ForgetTask1941{get;set;}[JsonRequired]public List<long>? Skill3Recipes{get;set;}
}
public sealed class ImportedActor
{
    [JsonRequired]public string Account{get;set;}="";[JsonRequired]public string Name{get;set;}="";[JsonRequired]public int Level{get;set;}[JsonRequired]public int Map{get;set;}[JsonRequired]public int X{get;set;}[JsonRequired]public int Y{get;set;}
    [JsonRequired]public List<string> AuthorizedBusinessNpcs{get;set;}=[];
    [JsonRequired]public List<LifeSkill> Skills{get;set;}=[];[JsonRequired]public ImportedEconomy? Economy{get;set;}[JsonRequired]public ActorTravelState? Travel{get;set;}
}
public sealed class TrustedCharacterImport
{
    [JsonRequired]public int Version{get;set;}[JsonRequired]public string ProvenanceKind{get;set;}="";[JsonRequired]public string ProvenanceDescription{get;set;}="";[JsonRequired]public List<ImportedActor> Characters{get;set;}=[];
}
internal sealed partial class BusinessStore:IDisposable
{
    internal const string Mode="gs-business-lua55-online-v1";internal const int MetadataLimit=512*1024;
    internal static readonly JsonSerializerOptions Json=new(){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,Converters={new CombatKnownJson()}};
    private readonly string _file;private readonly FileStream _lease;private readonly HashSet<int> _permittedWorlds;internal OnlineState State{get;private set;}
    internal Action? BeforeReplace{get;set;}
    internal Func<bool>? HasIncompleteSourceSlice{get;set;}
    internal Func<bool>? HasUnpublishedDurableSnapshot{get;set;}
    internal bool OrdinaryRestEnabled {get;}
    internal WantedMapEntryPersistence.Movement? PendingWantedMapEntry{get;set;}
    private readonly bool openedSubSkillProfile;
    private readonly FactionTravel.AdventureMapCatalog? _travelMaps;
    private readonly CityTour.CityTourCatalog? _cityTourCatalog;
    private readonly Jianxia2.MobileMetric.MetricNavigation? _freshMobileNavigation;
    private readonly IReadOnlyDictionary<uint,Jianxia2.MobileMetric.MetricNavigation>? _portalNavigations;
    internal BusinessStore(string directory,IReadOnlySet<int>? permittedWorlds=null,FactionTravel.AdventureMapCatalog? travelMaps=null,bool combatTestEnabled=false,Jianxia2.MobileMetric.MetricNavigation? freshMobileNavigation=null,IReadOnlyDictionary<uint,Jianxia2.MobileMetric.MetricNavigation>? portalNavigations=null,bool weaponSupplyEnabled=false,bool weaponInstanceEnabled=false,bool equipmentCombatEnabled=false,bool femaleProfileEnabled=false,bool femaleEquipmentEnabled=false,bool femaleTwoPlayersEnabled=false,bool tumoDemoEnabled=false,bool bladeRootCombatEnabled=false,bool bladeRootFieldEnabled=false,bool bladeRootEnduranceEnabled=false,StarterStory.StarterStoryMobileV2Catalog? mobileTaskFlowCatalog=null,MobileNpcLifecycleDomainV1? npcLifecycleDomain=null,bool registeredSkillTargets=false,SourceSingleMapStartup? singleMap=null,bool jingangSubSkillProfile=false,Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerIdentity? singleMapPlayer=null,bool ordinaryRestEnabled=false,bool qiongtuSurvivalCap=false,bool wuchangKnockback=false)
        : this(null,directory,permittedWorlds,travelMaps,combatTestEnabled,freshMobileNavigation,portalNavigations,weaponSupplyEnabled,weaponInstanceEnabled,equipmentCombatEnabled,femaleProfileEnabled,femaleEquipmentEnabled,femaleTwoPlayersEnabled,tumoDemoEnabled,bladeRootCombatEnabled,bladeRootFieldEnabled,bladeRootEnduranceEnabled,mobileTaskFlowCatalog,npcLifecycleDomain,registeredSkillTargets,singleMap,jingangSubSkillProfile,singleMapPlayer,ordinaryRestEnabled,qiongtuSurvivalCap,wuchangKnockback) {}

    internal BusinessStore(CityTour.CityTourCatalog? cityTourCatalog,string directory,IReadOnlySet<int>? permittedWorlds=null,FactionTravel.AdventureMapCatalog? travelMaps=null,bool combatTestEnabled=false,Jianxia2.MobileMetric.MetricNavigation? freshMobileNavigation=null,IReadOnlyDictionary<uint,Jianxia2.MobileMetric.MetricNavigation>? portalNavigations=null,bool weaponSupplyEnabled=false,bool weaponInstanceEnabled=false,bool equipmentCombatEnabled=false,bool femaleProfileEnabled=false,bool femaleEquipmentEnabled=false,bool femaleTwoPlayersEnabled=false,bool tumoDemoEnabled=false,bool bladeRootCombatEnabled=false,bool bladeRootFieldEnabled=false,bool bladeRootEnduranceEnabled=false,StarterStory.StarterStoryMobileV2Catalog? mobileTaskFlowCatalog=null,MobileNpcLifecycleDomainV1? npcLifecycleDomain=null,bool registeredSkillTargets=false,SourceSingleMapStartup? singleMap=null,bool jingangSubSkillProfile=false,Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerIdentity? singleMapPlayer=null,bool ordinaryRestEnabled=false,bool qiongtuSurvivalCap=false,bool wuchangKnockback=false)
    {
        if(ordinaryRestEnabled&&(combatTestEnabled||freshMobileNavigation is not null||portalNavigations is not null||
            weaponSupplyEnabled||weaponInstanceEnabled||equipmentCombatEnabled||femaleProfileEnabled||femaleEquipmentEnabled||
            femaleTwoPlayersEnabled||tumoDemoEnabled||bladeRootCombatEnabled||bladeRootFieldEnabled||bladeRootEnduranceEnabled||qiongtuSurvivalCap||wuchangKnockback||
            mobileTaskFlowCatalog is not null||npcLifecycleDomain is not null||registeredSkillTargets||singleMap is not null||jingangSubSkillProfile||singleMapPlayer is not null))
            throw new InvalidDataException("ordinary_rest_store_profile_forbidden");
        OrdinaryRestEnabled=ordinaryRestEnabled;
        _cityTourCatalog=cityTourCatalog;
        _singleMapFresh=singleMap is not null;
        openedSubSkillProfile=jingangSubSkillProfile;
        if(_singleMapFresh&&jingangSubSkillProfile)throw new InvalidDataException("single_map_subskill_profile_forbidden");
        _singleMapPersistent=Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerContract.IsPersistent(singleMapPlayer);
        _singleMapExpectedPopulation=singleMap?.Population?.Identity;
        if(singleMapPlayer is not null){Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerContract.Validate(singleMapPlayer);if(singleMap is null||singleMap.Plan.Identity!=singleMapPlayer.Domain||singleMap.Population?.Identity.PreparationSha256!=singleMapPlayer.PopulationPreparationSha256)throw new InvalidDataException("single_map_player_store_identity");_singleMapPlayerIdentity=singleMapPlayer;_singleMapPlayerMap=singleMap.Plan.Definition;}
        openedNpcLifecycleDomain=npcLifecycleDomain;openedRegisteredTargets=registeredSkillTargets;
        _mobileTaskFlowCatalog=mobileTaskFlowCatalog;
        MobileTumoDemoEnabled=tumoDemoEnabled||bladeRootCombatEnabled||bladeRootFieldEnabled||bladeRootEnduranceEnabled;MobileFemaleProfileEnabled=femaleProfileEnabled;MobileFemaleEquipmentEnabled=femaleEquipmentEnabled;_travelMaps=travelMaps;_freshMobileNavigation=freshMobileNavigation;_portalNavigations=portalNavigations;MobileWeaponSupplyEnabled=weaponSupplyEnabled;MobileWeaponInstanceEnabled=weaponInstanceEnabled;MobileEquipmentCombatEnabled=equipmentCombatEnabled;
        _permittedWorlds=(permittedWorlds??WantedLifecycleWorlds.Default).ToHashSet();
        var permittedDomain=(combatTestEnabled&&travelMaps?.CombatTestLoaded==true)||(freshMobileNavigation?.Map.MobileMapId==8||portalNavigations is not null)?WantedLifecycleWorlds.All.Append(105).ToHashSet():WantedLifecycleWorlds.All;
        if(singleMap is not null)
        {
            if(!_permittedWorlds.SetEquals([singleMap.Plan.Definition.SourceGsMapId]) ||
                !ReferenceEquals(freshMobileNavigation,singleMap.Prepared.Navigation))throw new InvalidDataException("single_map_store_domain");
            RequireSafeFreshDirectory(directory);
            if(Directory.Exists(directory)&&Directory.EnumerateFileSystemEntries(directory).Any())
            {
                if(!_singleMapPersistent)throw new InvalidDataException("single_map_store_fresh_required");
                var entries=Directory.EnumerateFileSystemEntries(directory).Take(3).ToArray();
                if(entries.Length!=2||entries.Any(p=>Path.GetFileName(p) is not ("business-world.json" or "business-world.lock")||!File.Exists(p)||(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0))
                    throw new InvalidDataException("single_map_persistent_directory_shape");
                _singleMapReopened=true;
            }
        }
        else if(!_permittedWorlds.IsSubsetOf(permittedDomain)||!_permittedWorlds.IsSupersetOf(WantedLifecycleWorlds.Default))throw new InvalidDataException("online_world_profile_domain");
        Directory.CreateDirectory(directory);if(new[]{"state.json","business-state.json","npc-learning-state.json"}.Any(f=>File.Exists(Path.Combine(directory,f))))throw new InvalidDataException("other_profile_save_directory_rejected");
        _file=Path.Combine(directory,"business-world.json");_lease=new(Path.Combine(directory,"business-world.lock"),_singleMapReopened?FileMode.Open:_singleMapFresh?FileMode.CreateNew:FileMode.OpenOrCreate,FileAccess.ReadWrite,_singleMapFresh?FileShare.Read|FileShare.Delete:FileShare.None);
        try{
            if(_singleMapFresh)
            {
                _singleMapLockIdentity=FreshFileIdentity(_lease);
                // FileShare.Read does not reject another writer on Linux. Hold an actual exclusive flock.
                if(_singleMapPersistent&&OperatingSystem.IsLinux()&&PersistentFlock(_lease.SafeFileHandle.DangerousGetHandle().ToInt32(),6)!=0)
                    throw new IOException("single_map_persistent_writer_lease_busy");
                if(_singleMapReopened){if(_lease.Length!=16)throw new InvalidDataException("single_map_persistent_lock_shape");_singleMapLockToken=new byte[16];_lease.ReadExactly(_singleMapLockToken);}
                else{_singleMapLockToken=Guid.NewGuid().ToByteArray();_lease.Write(_singleMapLockToken);_lease.Flush(true);}
            }
            if(_singleMapFresh&&!_singleMapReopened&&File.Exists(_file))throw new InvalidDataException("single_map_store_existing_world");
            State=_singleMapReopened?ReadPersistentSingleMapWorld():_singleMapFresh?new(){SingleMapIdentity=singleMap!.Plan.Identity,SingleMapPopulationIdentity=singleMap.Population?.Identity,SingleMapPlayerIdentity=singleMapPlayer,SingleMapPersistenceSchema=_singleMapPersistent?Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerContract.PersistenceSchema:null}:File.Exists(_file)?JsonSerializer.Deserialize<OnlineState>(BoundedFile.Read(_file,8*1024*1024),Json)??throw new InvalidDataException("empty_world_save"):new();
            if(!_singleMapFresh&&(State.SingleMapIdentity is not null||State.SingleMapPopulationIdentity is not null||State.SingleMapPlayerIdentity is not null||State.SingleMapPersistenceSchema is not null))throw new InvalidDataException("single_map_save_not_legacy_domain");
            NpcLifecyclePersistence.Open(State,openedNpcLifecycleDomain,File.Exists(_file));
            RegisteredSkillTargetStore.Open(State,registeredSkillTargets,File.Exists(_file));
            MobileTaskFlowPolicy.Open(State,_mobileTaskFlowCatalog,File.Exists(_file));
            MobileFemaleProfilePolicy.Open(State,femaleProfileEnabled,File.Exists(_file),femaleEquipmentEnabled,femaleTwoPlayersEnabled);
            MobileTumoDemoPolicy.Open(State,tumoDemoEnabled||bladeRootCombatEnabled||bladeRootFieldEnabled||bladeRootEnduranceEnabled,File.Exists(_file),bladeRootCombatEnabled||bladeRootFieldEnabled||bladeRootEnduranceEnabled,bladeRootFieldEnabled,bladeRootEnduranceEnabled,qiongtuSurvivalCap,wuchangKnockback);
            MobileSubSkillProfile.Open(State,jingangSubSkillProfile,File.Exists(_file));
            // NEW opt-in24-bit domain is read-validated before any save or service initialization.
            if(weaponSupplyEnabled&&State.Characters is not null)MobileWeaponSupplyCatalog.RequireCharacterDomain(State.Characters.Keys,State.NextCharacterId);
            if(State.MobileWeaponSupplies is not null&&!weaponSupplyEnabled)throw new InvalidDataException("mobile_weapon_supply_capability_required_for_save");
            if(weaponInstanceEnabled&&!weaponSupplyEnabled)throw new InvalidDataException("mobile_weapon_instance_requires_weapon_supply");
            MobileWeaponInstancePolicy.RequireCapability(State,weaponInstanceEnabled);
            if(equipmentCombatEnabled&&!weaponInstanceEnabled)throw new InvalidDataException("mobile_equipment_combat_requires_weapon_instance");
            MobileEquipmentCombatPolicy.RequireCapability(State,equipmentCombatEnabled);
            // Decide the mode before any level/inventory/map-specific validation.
            // A failed opt-in/open never rewrites an existing player's save.
            if(State.CombatTestWorld is not null&&!combatTestEnabled)throw new InvalidDataException("combat_test_mode_required_for_existing_save");
            if(combatTestEnabled&&State.CombatTestWorld is null&&(State.Characters is {Count:>0}||State.AdventurePlayers is {Count:>0}||State.Gameplay?.Actors is {Count:>0}))
                throw new InvalidDataException("combat_test_empty_save_required");
            BindSingleMapPlayerContext(State);if(MobileWuchangKnockbackStorePolicy.ColdRecover(State))Save();Validate(State);ValidateMobileTaskFlow(State);ValidateHeldDomain(State);if(_singleMapFresh&&!_singleMapReopened||!File.Exists(_file))Save();}catch{Dispose();throw;}
    }
    internal static string NormalizeAccount(string s)=>s.Trim().ToLowerInvariant();
    internal static bool AccountNameValid(string s)=>s.Length is >=3 and <=32&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.')&&s==NormalizeAccount(s);
    internal static bool CharacterNameValid(string s)=>s.Length is >=2 and <=20&&s==s.Trim()&&!s.Any(char.IsControl);
    internal static int MetadataBytes(OnlineState s)=>JsonSerializer.SerializeToUtf8Bytes(new{s.Accounts,s.Characters,s.NextCharacterId},Json).Length;
    internal static void Validate(OnlineState s)
    {
        ValidateMobileLoginHistories(s);
        MobileEquipmentCombatPolicy.ValidateWorld(s);
        ConfiguredWeaponPolicy.ValidateWorld(s);
        NpcLifecyclePersistence.Validate(s);
        RegisteredSkillTargetStore.Validate(s);
        MobileSubSkillProfile.Validate(s);
        if(s.Version!=1||s.Accounts is null||s.Characters is null||s.Gameplay is null||s.Accounts.Count>1000||s.Characters.Count>1000||s.NextCharacterId<1)throw new InvalidDataException("online_save_schema");
        NpcLearningService.Validate(s.Gameplay,true);
        if(s.Gameplay.Parties is not{Count:0}||s.Gameplay.WorldProfile!=TransferWorldCatalog.PackageSha256)throw new InvalidDataException("online_party_profile_unsupported");
        foreach(var p in s.Accounts){var a=p.Value;if(a is null||p.Key!=a.Username||!AccountNameValid(a.Username)||a.Iterations!=PasswordCredentials.Iterations||Convert.FromBase64String(a.Salt).Length!=16||Convert.FromBase64String(a.PasswordHash).Length!=32)throw new InvalidDataException("online_account_schema");}
        HashSet<string> names=new(StringComparer.OrdinalIgnoreCase);
        foreach(var p in s.Characters){var c=p.Value;if(c is null||c.Id!=p.Key||c.Id<1||c.Id>=s.NextCharacterId||!CharacterNameValid(c.Name)||c.ProvenanceKind is not("new-test-fixture" or "trusted-existing-state" or AdventureInitialPolicy.ProvenanceKind)||c.ProvenanceDescription.Length is <1 or >512||c.AuthorizedBusinessNpcs is null||c.AuthorizedBusinessNpcs.Count>1||c.AuthorizedBusinessNpcs.Any(n=>n!=NpcLearningService.LiFengShou.Token.Key)||!names.Add(c.Name)||!s.Accounts.ContainsKey(c.Account)||!s.Gameplay.Actors.TryGetValue(c.Id,out var a)||a.Generation!=1||a.Travel?.PartyId is not null||!SingleMapPlayerStorePolicy.Binding(s,c.Id)&&!WantedLifecycleWorlds.All.Contains(a.Map)&&!(a.Map==105&&(CombatTestMap.CombatTestPositionBinding.Valid(s,c.Id)||MobileMetricStorePolicy.Map8Binding(s,c.Id))))throw new InvalidDataException("online_character_ownership");}
        if(s.Gameplay.Actors.Count!=s.Characters.Count||s.Characters.Values.GroupBy(c=>c.Account).Any(g=>g.Count()>4))throw new InvalidDataException("online_character_membership");
        if(MetadataBytes(s)>MetadataLimit)throw new InvalidDataException("online_metadata_budget");
        TrainingService.Validate(s.Training,s);
        WantedDialogueService.Validate(s.Wanted,s);
        WantedTurnInService.Validate(s.WantedTurnIns,s);
        WantedLifecycleService.Validate(s.WantedLifecycles,s);
        WantedMapEntryPersistence.Validate(s);
        WantedWorldService.Validate(s.WantedCombat,s);
        WantedWarrantService.Validate(s);
        WantedRecoveryService.Validate(s);
        PlayerGrowthService.Validate(s);
        AdventureCreationService.Validate(s);
        MobileFemaleProfilePolicy.Validate(s);
        MobileTumoDemoPolicy.Validate(s);
        MobileAggregatedQiStorePolicy.Validate(s);MobileAggregatedQiExtensionStorePolicy.Validate(s);MobileAggregatedQiRecoveryStorePolicy.Validate(s);MobileLieyangSlowStorePolicy.Validate(s);
        MobileRuntimePolicy.Validate(s);
        MobileMetricStorePolicy.Validate(s);
        MobileEquipmentPreviewPolicy.Validate(s);
        MobileIronSpearPolicy.Validate(s);
        MobileWeaponSupplyPolicy.Validate(s);
        MobileWeaponInstancePolicy.Validate(s);
        OrdinaryGrowth.OrdinaryGrowthService.Validate(s);
        OrdinaryCrafting.OrdinaryCraftingService.Validate(s);
        StarterStory.StarterStoryService.Validate(s);
        Quest295Transactions.Quest295Validation.Validate(s,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest294Transactions.Quest294Validation.Validate(s,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest293Transactions.Quest293Validation.Validate(s,Quest293Transactions.Quest293BirthPolicy.SourceSha256);
        Quest283Transactions.Quest283Policy.Validate(s);
        OrdinaryStorage.OrdinaryStoragePolicy.Validate(s);
        Headgear.HeadgearPolicy.Validate(s);
        CombatSkillService.Validate(s);
        OrdinaryPractice.OrdinaryPracticePolicy.Validate(s);
        ActiveSkillService.Validate(s);
        OrdinaryCombat.OrdinaryThirdLessonPolicy.Validate(s);
        OrdinaryRetaliation.OrdinaryRetaliationValidation.Validate(s);
        OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.Validate(s);
        CombatTest.CombatTestService.Validate(s);
        CombatTestItems.CombatTestItemPolicy.Validate(s);
    }
    private readonly bool _singleMapFresh;
    private readonly bool _singleMapPersistent,_singleMapReopened;
    private readonly SourceSingleMapPopulationIdentity? _singleMapExpectedPopulation;
    private readonly Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerIdentity? _singleMapPlayerIdentity;
    private readonly MobileMapDefinition? _singleMapPlayerMap;
    internal AdventurePosition CreationSpawn=>_singleMapPlayerMap is{} map?MobileMetricStorePolicy.Mirror(new(map.SpawnX,map.SpawnZ),map):AdventureInitialPolicy.Spawn;
    private void BindSingleMapPlayerContext(OnlineState state)
    {
        if(state.SingleMapPlayerIdentity!=_singleMapPlayerIdentity||_singleMapPlayerIdentity is not null&&state.SingleMapIdentity!=_singleMapPlayerIdentity.Domain)throw new InvalidDataException("single_map_player_store_scope_changed");
        if(state.SingleMapPersistenceSchema!=(_singleMapPersistent?Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerContract.PersistenceSchema:null)||
            _singleMapFresh&&state.SingleMapPopulationIdentity!=_singleMapExpectedPopulation)throw new InvalidDataException("single_map_persistent_schema_or_population");
        if(_singleMapPersistent&&(state.Characters.Count>1||state.AdventurePlayers.Count!=state.Characters.Count||
            state.AdventurePlayers.Keys.Any(id=>!state.Characters.ContainsKey(id))||
            state.MobileMetricRecords.Count!=state.Characters.Count||state.MobileMetricRecords.Keys.Any(id=>!state.Characters.ContainsKey(id))))throw new InvalidDataException("single_map_persistent_single_character_binding");
        state.SingleMapPlayerMap=_singleMapPlayerMap;
        foreach(var record in state.MobileMetricRecords.Values)record.PreparedSingleMap=_singleMapPlayerMap;
    }
    private OnlineState ReadPersistentSingleMapWorld()
    {
        if(!_singleMapPersistent||!_singleMapReopened||(File.GetAttributes(_file)&FileAttributes.ReparsePoint)!=0)
            throw new InvalidDataException("single_map_persistent_open_scope");
        _singleMapOwnedWorldHandle=new FileStream(_file,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete);
        _singleMapWorldIdentity=FreshFileIdentity(_singleMapOwnedWorldHandle);
        if(_singleMapOwnedWorldHandle.Length is <1 or >OnlineSnapshotCapacity.MaximumBytes)throw new InvalidDataException("single_map_persistent_world_budget");
        byte[] bytes=new byte[(int)_singleMapOwnedWorldHandle.Length];_singleMapOwnedWorldHandle.ReadExactly(bytes);
        if(_singleMapOwnedWorldHandle.ReadByte()!=-1)throw new InvalidDataException("single_map_persistent_world_changed");
        _singleMapWrittenSha=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
        using(var document=JsonDocument.Parse(bytes))
        {
            var root=document.RootElement;
            static void Unique(JsonElement value)
            {
                if(value.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var property in value.EnumerateObject()){if(!names.Add(property.Name))throw new InvalidDataException("single_map_persistent_duplicate_json_field");if(property.Name is "SingleMapPlayerMap" or "PreparedSingleMap")throw new InvalidDataException("single_map_persistent_map_DTO_forbidden");Unique(property.Value);}}
                else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())Unique(item);
            }
            Unique(root);
            if(root.ValueKind!=JsonValueKind.Object||root.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()!=root.EnumerateObject().Count()||
                !root.TryGetProperty(nameof(OnlineState.SingleMapPersistenceSchema),out var schema)||schema.ValueKind!=JsonValueKind.String||schema.GetString()!=Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerContract.PersistenceSchema||
                !root.TryGetProperty(nameof(OnlineState.SingleMapIdentity),out var domain)||domain.Deserialize<Jianxia2.Shared.SourceWorld.SourceSingleMapPlanIdentity>(Json)!=_singleMapPlayerIdentity!.Domain||
                !root.TryGetProperty(nameof(OnlineState.SingleMapPlayerIdentity),out var player)||player.Deserialize<Jianxia2.Shared.SourceWorld.SourceSingleMapPlayerIdentity>(Json)!=_singleMapPlayerIdentity||
                !root.TryGetProperty(nameof(OnlineState.SingleMapPopulationIdentity),out var population)||population.Deserialize<SourceSingleMapPopulationIdentity>(Json)!=_singleMapExpectedPopulation)
                throw new InvalidDataException("single_map_persistent_header_identity");
        }
        RequireOwnedSingleMapReplacement();
        return JsonSerializer.Deserialize<OnlineState>(bytes,Json)??throw new InvalidDataException("single_map_persistent_empty_world");
    }
    private void RequirePersistentLease()
    {
        RequireSafeFreshDirectory(Path.GetDirectoryName(_file)!);
        if(_singleMapPersistent)
        {
            string lockPath=Path.Combine(Path.GetDirectoryName(_file)!,"business-world.lock");
            if((File.GetAttributes(lockPath)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("single_map_persistent_lock_link");
            if(OperatingSystem.IsLinux())
            {
                if(PersistentLinuxPathIdentity(lockPath)!=_singleMapLockIdentity||!PersistentHeldLockMatches())
                    throw new InvalidDataException("single_map_persistent_lock_replaced");
            }
            else
            {
                using var currentLock=new FileStream(lockPath,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
                if(FreshFileIdentity(currentLock)!=_singleMapLockIdentity||currentLock.Length!=16||_singleMapLockToken is null||
                    Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(currentLock))!=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(_singleMapLockToken)))
                    throw new InvalidDataException("single_map_persistent_lock_replaced");
            }
        }
    }
    private void RequireOwnedSingleMapReplacement()
    {
        RequireSafeFreshDirectory(Path.GetDirectoryName(_file)!);
        RequirePersistentLease();
        if((File.GetAttributes(_file)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("single_map_player_world_link");
        using var current=new FileStream(_file,FileMode.Open,FileAccess.Read,_singleMapPersistent&&OperatingSystem.IsWindows()?FileShare.ReadWrite|FileShare.Delete:FileShare.Read|FileShare.Delete);
        if(FreshFileIdentity(current)!=_singleMapWorldIdentity||current.Length>OnlineSnapshotCapacity.MaximumBytes||Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(current))!=_singleMapWrittenSha)throw new InvalidDataException("single_map_player_world_replaced");
    }
    private byte[]? _singleMapLockToken;
    private string? _singleMapWrittenSha;
    private string? _singleMapWorldIdentity,_singleMapLockIdentity;
    private FileStream? _singleMapOwnedWorldHandle;
    private bool _singleMapCommitted;
    internal void CommitSingleMapInitialization(){if(_singleMapFresh)_singleMapCommitted=true;}
    internal void Save(){PendingWantedMapEntry?.Capture(State);Write(State);}
    private void Write(OnlineState state, string? wholeBeforeSha256 = null, Action? validateWholeContext = null, bool thirdLessonCommit = false)
    {
        if(thirdLessonWriting != thirdLessonCommit)throw new InvalidOperationException("third_lesson_nested_write_forbidden");
        OrdinaryCombat.OrdinaryThirdLessonPolicy.RequireRetained(State,state);
        if(_singleMapFresh&&_singleMapWrittenSha is not null&&_singleMapPlayerIdentity is null)throw new InvalidOperationException("single_map_initialize_only_no_save_mutation");
        if (SecondLessonUnpublished || WholeTransitionUnpublished || wholeTransitionPending && wholeBeforeSha256 is null)
            throw new InvalidOperationException("whole_proposal_unpublished_snapshot_write_forbidden");
        if(HasUnpublishedDurableSnapshot?.Invoke()==true)throw new InvalidOperationException("ordinary_growth_unpublished_snapshot_write_forbidden");
        if(HasIncompleteSourceSlice?.Invoke()==true)throw new InvalidOperationException("combat_incomplete_slice_checkpoint_forbidden");
        if(MobileWeaponSupplyEnabled)MobileWeaponSupplyCatalog.RequireCharacterDomain(state.Characters.Keys,state.NextCharacterId);
        MobileWeaponInstancePolicy.RequireCapability(state,MobileWeaponInstanceEnabled);
        BindSingleMapPlayerContext(state);Validate(state);ValidateMobileTaskFlow(state);ValidateHeldDomain(state);ValidateCombatTestExtra?.Invoke(state);
        var resolved=WantedMapEntryPersistence.RemoveResolved(state);
        try
        {
            byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(state,Json);if(bytes.Length>OnlineSnapshotCapacity.MaximumBytes)throw new InvalidDataException("online_snapshot_budget");
            string temp=_file+"."+Guid.NewGuid().ToString("N")+".tmp";
            string? ownedIdentity=null;FileStream? ownedStream=null;
            try{ownedStream=new FileStream(temp,FileMode.CreateNew,FileAccess.ReadWrite,_singleMapFresh?FileShare.Read|FileShare.Delete:FileShare.None);
                if(_singleMapFresh)ownedIdentity=FreshFileIdentity(ownedStream);ownedStream.Write(bytes);ownedStream.Flush(true);
                if(!_singleMapFresh){ownedStream.Dispose();ownedStream=null;}BeforeReplace?.Invoke();
                if (wholeBeforeSha256 is not null && PreparedWholeTransition.Fingerprint(State) != wholeBeforeSha256)
                    throw new InvalidOperationException("whole_proposal_stale_before_replace");
                validateWholeContext?.Invoke();
                if(wholeBeforeSha256 is not null)WholeTransitionReplacementAttempted=true;
                if(secondLessonWriting)secondLessonReplacementAttempted=true;
                if(thirdLessonWriting)thirdLessonReplacementAttempted=true;
                bool ownedReplacement=_singleMapFresh&&_singleMapWrittenSha is not null;
                if(ownedReplacement)RequireOwnedSingleMapReplacement();
                else if(_singleMapPersistent)RequirePersistentLease();
                File.Move(temp,_file,!_singleMapFresh||ownedReplacement);
                if(ownedReplacement){_singleMapOwnedWorldHandle?.Dispose();_singleMapOwnedWorldHandle=null;}
                if(_singleMapFresh){_singleMapOwnedWorldHandle=ownedStream;ownedStream=null;_singleMapWorldIdentity=ownedIdentity;_singleMapWrittenSha=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));}}finally{try{if(_singleMapFresh)DeleteFreshOwnedFile(temp,ownedIdentity,Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)),OnlineSnapshotCapacity.MaximumBytes);else if(File.Exists(temp))File.Delete(temp);}finally{ownedStream?.Dispose();}}
        }
        catch{WantedMapEntryPersistence.Restore(state,resolved);throw;}
    }
    // Stop-only operation: constructing another owner while the server is live
    // fails its exclusive lease. No network opcode reaches this method.
    internal IReadOnlyList<uint> Import(TrustedCharacterImport input)
    {
        if(input.Version!=1||input.ProvenanceKind is not("new-test-fixture" or "trusted-existing-state")||input.ProvenanceDescription.Length is <1 or >512||input.Characters is not{Count:>=1 and <=100})throw new InvalidDataException("trusted_import_schema");
        OnlineState next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;List<uint> added=[];
        foreach(var entry in input.Characters)
        {
            if(entry is null||!next.Accounts.ContainsKey(entry.Account)||!CharacterNameValid(entry.Name)||entry.Skills is null||entry.AuthorizedBusinessNpcs is null||entry.Travel?.PartyId is not null)throw new InvalidDataException("trusted_import_actor");
            uint id=next.NextCharacterId;next.NextCharacterId=checked(id+1);next.Characters.Add(id,new(id,entry.Account,entry.Name,input.ProvenanceKind,input.ProvenanceDescription,entry.AuthorizedBusinessNpcs.ToList()));
            next.Gameplay.Actors.Add(id,new(){Id=id,Generation=1,Level=entry.Level,Map=entry.Map,X=entry.X,Y=entry.Y,Skills=entry.Skills.ToDictionary(s=>s.Id),Economy=entry.Economy is null?null:new(){Cash=entry.Economy.Cash,ForgetTask1941=entry.Economy.ForgetTask1941,Skill3Recipes=entry.Economy.Skill3Recipes?.ToList()},Travel=entry.Travel is null?null:new(){FightState=entry.Travel.FightState,PartyId=entry.Travel.PartyId,InteractionDomain=entry.Travel.InteractionDomain}});added.Add(id);
        }
        OnlineSnapshotCapacity.RequireImportRoom(next);Write(next);State=next;return added;
    }
    internal IReadOnlyList<uint> ImportWanted(TrustedWantedImport input,WantedKillerCatalog catalog)
    {
        // Same stop-only exclusive store lease and whole-snapshot commit as actor import.
        OnlineState next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;
        var added=WantedDialogueService.Import(next,input,catalog);
        OnlineSnapshotCapacity.RequireImportRoom(next);Write(next);State=next;return added;
    }
    internal IReadOnlyList<uint> ImportWantedTurnIn(TrustedWantedTurnInImport input,string dataRoot)
    {
        // Same exclusive stopped-server lease. No wire command supplies this state.
        OnlineState next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;
        var added=WantedTurnInService.Import(next,input,dataRoot);
        OnlineSnapshotCapacity.RequireImportRoom(next);Write(next);State=next;return added;
    }
    internal IReadOnlyList<uint> ImportWantedLifecycle(TrustedWantedLifecycleImport input,string dataRoot)
    {
        OnlineState next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)!;
        var added=WantedLifecycleService.Import(next,input,dataRoot);
        OnlineSnapshotCapacity.RequireImportRoom(next);Write(next);State=next;return added;
    }
    private void ValidateHeldDomain(OnlineState state)
    {
        if(state.AdventurePlayers.Values.Any(p=>p.CityTour is not null))
        {if(_cityTourCatalog is null)throw new InvalidDataException("city_catalog_required_for_existing_state");_cityTourCatalog.RequireSavedProjections(state);}

        if(state.CombatTestWorld is{} combatWorld)
        {if(_travelMaps is null)throw new InvalidDataException("combat_test_navigation_profile_required");_travelMaps.RequireCombatNavigationGeometry(combatWorld.NavigationGeometryIdentity);}

        if(_singleMapPersistent&&(_freshMobileNavigation is null||!ReferenceEquals(_freshMobileNavigation.Map,_singleMapPlayerMap)||
            state.MobileMetricRecords.Values.Any(record=>!_freshMobileNavigation.Contains(MobileMetricStorePolicy.Point(record)))))
            throw new InvalidDataException("single_map_persistent_saved_navigation");
        NpcLifecyclePersistence.RequireExpected(state,openedNpcLifecycleDomain);
        RegisteredSkillTargetStore.Open(state,openedRegisteredTargets,true);
        MobileSubSkillProfile.Open(state,openedSubSkillProfile,true);
        if(MobileFemaleProfileEnabled)
        {
            if(_freshMobileNavigation is not {Map.MobileMapId:25,Map.AllowsPortalTravel:false})throw new InvalidDataException("mobile_female_map25_navigation_required");
            if(state.MobileMetricRecords.Values.Any(r=>!_freshMobileNavigation.Contains(MobileMetricStorePolicy.Point(r))))throw new InvalidDataException("mobile_female_saved_position_not_walkable");
        }
        foreach(var (id,r) in state.MobileMetricRecords)
        {
            if(MobileMetricStorePolicy.MapOf(r).AllowsPortalTravel)
            {
                var map=MobileMetricStorePolicy.MapOf(r);
                if(_portalNavigations is null||!_portalNavigations.TryGetValue(map.MobileMapId,out var nav)||!nav.Map.AllowsPortalTravel||!nav.Contains(MobileMetricStorePolicy.Point(r)))throw new InvalidDataException("mobile_portal_profile_navigation_required");
                continue;
            }
            if(MobileMetricStorePolicy.MapOf(r).MobileMapId==8 && (_freshMobileNavigation?.Map.MobileMapId!=8 || !_freshMobileNavigation.Contains(MobileMetricStorePolicy.Point(r))))throw new InvalidDataException("mobile_map8_profile_navigation_required");
        }
        if(_portalNavigations is not null && state.Characters.Keys.Any(id=>!MobileMetricStorePolicy.PortalBinding(state,id)))throw new InvalidDataException("mobile_portal_no_save_migration");
        if(_portalNavigations is null && _freshMobileNavigation?.Map.MobileMapId==8 && state.Characters.Keys.Any(id=>!MobileMetricStorePolicy.Map8Binding(state,id)))throw new InvalidDataException("mobile_map8_no_save_migration");
        if(state.Gameplay.Actors.Values.Any(a=>!_permittedWorlds.Contains(a.Map)))throw new InvalidDataException("online_actor_world_profile_not_enabled");
        foreach(var p in state.AdventurePlayers.Values.Where(p=>p.FactionTravel is not null))
        {
            if(_travelMaps?.ShaolinLoaded!=true||!_permittedWorlds.Contains(204))throw new InvalidDataException("travel_profile_required_for_existing_history");
            if(!_travelMaps.BindingMatches(p)||!_travelMaps.Contains(p.Position))throw new InvalidDataException("travel_current_position_invalid");
            foreach(var r in p.FactionTravel!.Receipts)
                if(!_travelMaps.Contains(r.Data.BeforePosition)||!_travelMaps.Contains(r.Data.AfterPosition)||
                    r.Data.Request.Action==FactionTravelContract.Depart&&!_travelMaps.CanContactGuide(r.Data.BeforePosition))
                    throw new InvalidDataException("travel_history_geometry_invalid");
        }
    }
    internal static void RequireSafeFreshDirectory(string directory)
    {
        if(!OperatingSystem.IsWindows()&&!(OperatingSystem.IsLinux()&&System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture==System.Runtime.InteropServices.Architecture.X64))
            throw new PlatformNotSupportedException("single_map_file_identity_platform_unverified");
        if(!Path.IsPathFullyQualified(directory))throw new InvalidDataException("single_map_absolute_save_required");
        for(string? path=Path.GetFullPath(directory);path is not null;path=Path.GetDirectoryName(path))
            if((File.Exists(path)||Directory.Exists(path))&&(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
                throw new InvalidDataException("single_map_save_link_forbidden");
    }
    private static void DeleteFreshOwnedFile(string path,string? expectedIdentity,string? expectedHash,int maximumBytes)
    {
        if(expectedIdentity is null||expectedHash is null||!File.Exists(path))return;
        try
        {
            RequireSafeFreshDirectory(Path.GetDirectoryName(path)!);
            if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return;
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
            {
                if(FreshFileIdentity(file)!=expectedIdentity||file.Length<0||file.Length>maximumBytes)return;
                byte[] content=new byte[(int)file.Length];file.ReadExactly(content);
                if(file.ReadByte()!=-1||Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(content))!=expectedHash)return;
            }
            File.Delete(path);
        }
        catch(InvalidDataException){/* A replacement/link is not ours; leave it untouched. */}
    }
    [System.Runtime.InteropServices.DllImport("libc",EntryPoint="flock",SetLastError=true)]
    private static extern int PersistentFlock(int fd,int operation);
    [System.Runtime.InteropServices.DllImport("libc",EntryPoint="lstat",SetLastError=true)]
    private static extern int PersistentLStat(string path,IntPtr output);
    private static string PersistentLinuxPathIdentity(string path)
    {
        if(!OperatingSystem.IsLinux()||System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture!=System.Runtime.InteropServices.Architecture.X64)
            throw new PlatformNotSupportedException("single_map_persistent_path_identity_platform");
        IntPtr memory=System.Runtime.InteropServices.Marshal.AllocHGlobal(256);
        try{if(PersistentLStat(path,memory)!=0)throw new IOException("single_map_persistent_path_identity_failed");return $"linux-x64:{System.Runtime.InteropServices.Marshal.ReadInt64(memory,0)}:{System.Runtime.InteropServices.Marshal.ReadInt64(memory,8)}";}
        finally{System.Runtime.InteropServices.Marshal.FreeHGlobal(memory);}
    }
    private bool PersistentHeldLockMatches()
    {
        if(_singleMapLockToken is null||_lease.Length!=16||FreshFileIdentity(_lease)!=_singleMapLockIdentity)return false;
        _lease.Position=0;byte[] bytes=new byte[16];_lease.ReadExactly(bytes);return bytes.AsSpan().SequenceEqual(_singleMapLockToken);
    }
    private void DeletePersistentOwnedLock()
    {
        string path=Path.Combine(Path.GetDirectoryName(_file)!,"business-world.lock");
        RequireSafeFreshDirectory(Path.GetDirectoryName(_file)!);
        if(_singleMapLockIdentity is null||_singleMapLockToken is null||!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return;
        if(PersistentLinuxPathIdentity(path)==_singleMapLockIdentity&&PersistentHeldLockMatches())File.Delete(path);
    }
    [System.Runtime.InteropServices.DllImport("libc",EntryPoint="fstat",SetLastError=true)]
    private static extern int FreshFStat(int fd,IntPtr output);
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct FreshWindowsFileInfo
    {public uint Attributes,CreationLow,CreationHigh,AccessLow,AccessHigh,WriteLow,WriteHigh,Volume,SizeHigh,SizeLow,Links,IndexHigh,IndexLow;}
    [System.Runtime.InteropServices.DllImport("kernel32.dll",SetLastError=true)]
    [return:System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static extern bool GetFileInformationByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle handle,out FreshWindowsFileInfo info);
    private static string FreshFileIdentity(FileStream file)
    {
        if(OperatingSystem.IsWindows())
        {
            if(!GetFileInformationByHandle(file.SafeFileHandle,out var info))throw new IOException("single_map_file_identity_failed");
            return $"windows:{info.Volume}:{info.IndexHigh}:{info.IndexLow}";
        }
        if(OperatingSystem.IsLinux()&&System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture==System.Runtime.InteropServices.Architecture.X64)
        {
            IntPtr memory=System.Runtime.InteropServices.Marshal.AllocHGlobal(256);
            try
            {
                if(FreshFStat(file.SafeFileHandle.DangerousGetHandle().ToInt32(),memory)!=0)throw new IOException("single_map_file_identity_failed");
                return $"linux-x64:{System.Runtime.InteropServices.Marshal.ReadInt64(memory,0)}:{System.Runtime.InteropServices.Marshal.ReadInt64(memory,8)}";
            }
            finally{System.Runtime.InteropServices.Marshal.FreeHGlobal(memory);}
        }
        throw new PlatformNotSupportedException("single_map_file_identity_platform_unverified");
    }
    public void Dispose()
    {
        if(!_singleMapFresh||_singleMapCommitted||_singleMapReopened){_singleMapOwnedWorldHandle?.Dispose();_singleMapOwnedWorldHandle=null;_lease.Dispose();return;}
        // Content equality is not ownership. A replaced file (even identical bytes) or any link is retained.
        DeleteFreshOwnedFile(_file,_singleMapWorldIdentity,_singleMapWrittenSha,OnlineSnapshotCapacity.MaximumBytes);_singleMapWorldIdentity=null;_singleMapWrittenSha=null;
        if(_singleMapPersistent&&OperatingSystem.IsLinux())DeletePersistentOwnedLock();
        else DeleteFreshOwnedFile(Path.Combine(Path.GetDirectoryName(_file)!,"business-world.lock"),_singleMapLockIdentity,
            _singleMapLockToken is null?null:Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(_singleMapLockToken)),16);
        _singleMapLockIdentity=null;_singleMapLockToken=null;
        _singleMapOwnedWorldHandle?.Dispose();_singleMapOwnedWorldHandle=null;_lease.Dispose();
    }
}

