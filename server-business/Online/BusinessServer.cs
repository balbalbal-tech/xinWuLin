using Jianxia2.MobileSourceMovementOrder;
using System.Net;
using System.Runtime.ExceptionServices;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Channels;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.WantedCombat.Experience;
namespace Jianxia2.BusinessHost;

public sealed record BusinessServerOptions(string ScriptData,string SaveDirectory,string MapsPackage,int Port=9001,
    string? WantedSourceRoot=null,string? WantedCatalogRoot=null,string? WantedTurnInRoot=null,string? WantedLifecycleRoot=null,
    string? WantedCombatConfig=null,string? WantedDeathSourceRoot=null,string? WantedExperienceRoot=null,string? WantedWarrantRoot=null,bool WantedRecoveryEnabled=false,string? PlayerGrowthRoot=null,string? AdventureNavigationPath=null,string? StarterStoryRoot=null,bool StarterStoryEnabled=false,string? CityTourRoot=null,string? CombatSkillRoot=null,bool CombatIsolatedQaEnabled=false,uint? CombatQaInitialSeed=null,bool ActiveSkillQaEnabled=false,uint? ActiveSkillQaInitialSeed=null,string? StarterTrainingRoot=null,string? StarterTownRoot=null,string? StarterTownTeacherGuardPolicy=null,string? OrdinaryGrowthRoot=null,string? OrdinaryGrowthExperienceRoot=null,string? NoviceHuntingRoot=null,string? OrdinaryCraftingRoot=null,bool OrdinaryStorageEnabled=false,bool OrdinaryCombatEnabled=false,bool AdventurePathEnabled=false,bool FactionTravelEnabled=false,string? ShaolinNavigationPath=null,bool Quest283Enabled=false,bool CombatTestEnabled=false,string? CombatTestMapRoot=null,string? CombatTestItemRoot=null,string? CombatTestRulesPath=null,MobileBootstrapOptions? MobileBootstrap=null,string? ConfiguredWeaponCombatAdmissionPath=null,bool CombatTestSkillRangeEnabled=false,bool OrdinaryRestEnabled=false,bool Quest293Enabled=false,bool Quest294Enabled=false,bool HeadgearFocusEnabled=false,bool Quest295Enabled=false);
public sealed partial class BusinessServer:IAsyncDisposable
{
    private static readonly JsonSerializerOptions Strict=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=16};
    private readonly object _gate=new();private readonly BusinessStore _store;private readonly TransferWorldCatalog _worlds;private readonly NpcLearningService _npc;private readonly TimeProvider _time;
    private readonly Dictionary<long,Peer> _peers=[];private readonly Dictionary<uint,long> _selected=[];private readonly Dictionary<string,Ticket> _tickets=[];private readonly List<Task> _tasks=[];
    private readonly CancellationTokenSource _stop=new();private readonly TcpListener _listener;private Task? _accept;private bool _started,_disposed;private long _nextPeer;
    private sealed class Ticket(string account,long expires)
    {
        internal readonly string Account=account;
        internal readonly Dictionary<uint,MobileLoginHistoryAdmission> MobileLoginHistories=[];
        internal readonly long Expires=expires;
        internal readonly object PublicationGate=new();
        internal bool Revoked;
    }
    private void RevokeTicket(string hash)
    {
        if(!_tickets.TryGetValue(hash,out var ticket))return;
        // Only the host gate mutates the ticket dictionary. Writers retain the
        // exact ticket object and use this same narrow gate to start a write.
        // Only the current authenticated ticket owner can revoke queued output.
        // Resume clears the replaced peer's ticket before it can issue Logout.
        lock(ticket.PublicationGate){ticket.Revoked=true;_tickets.Remove(hash);}
    }
    public int Port=>_started?((IPEndPoint)_listener.LocalEndpoint).Port:0;
    internal Action<Packet>? BeforeHandle{get;set;}
    internal Func<ushort,CancellationToken,Task>? BeforeOutboundWriteForTest{get;set;}
    internal Func<ushort,CancellationToken,Task>? AfterOutboundCheckForTest{get;set;}
    internal Action? AfterAccept{get;set;}
    internal NpcLearningService Npc=>_npc;internal BusinessStore Store=>_store;
    private readonly TrainingService _training;
    internal TrainingService Training=>_training;
    private readonly WantedDialogueService? _wanted;
    internal WantedDialogueService? Wanted=>_wanted;
    private readonly WantedTurnInService? _wantedTurnIn;
    internal WantedTurnInService? WantedTurnIn=>_wantedTurnIn;
    private bool OtherNonMovementBusinessSaved=>_ordinaryLoafDiscard?.Faulted!=true&&_ordinaryLethalTraining?.Faulted!=true&&_ordinaryRetaliation?.Faulted!=true&&_headgearFocus?.PublicationFaulted!=true&&_quest295?.PublicationFaulted!=true&&_quest294?.PublicationFaulted!=true&&_quest293?.PublicationFaulted!=true&&_adventureCreation?.Faulted!=true&&_combatTest?.Faulted!=true&&!_ordinaryCombatFaulted&&_ordinaryStorage?.Faulted!=true&&_starterStory?.Faulted!=true&&_npc.IsSaved&&(_wanted?.IsSaved??true)&&(_wantedTurnIn?.IsSaved??true)&&(_wantedLifecycle?.IsSaved??true)&&(_wantedWorld?.IsSaved??true)&&(_wantedWarrant?.IsSaved??true)&&(_wantedRecovery?.IsSaved??true)&&(_playerGrowth?.IsSaved??true)&&(_combatSkills?.IsSaved??true)&&(_activeSkills?.IsSaved??true);
    private bool NonMovementBusinessSaved=>OtherNonMovementBusinessSaved&&(_ordinaryGrowth?.IsSaved??true)&&(_ordinaryCrafting?.IsSaved??true);
    private bool OtherBusinessSaved=>OtherNonMovementBusinessSaved&&(_adventureMovement?.IsSaved??true);
    private bool AllBusinessSaved=>!_unpublishedRecoveryRequired&&!UnpublishedStateSignaled&&NonMovementBusinessSaved&&(_adventureMovement?.IsSaved??true);
    private readonly OrdinaryExperienceCatalog? _experienceCatalog;
    public BusinessServer(BusinessServerOptions options,TimeProvider? time=null):this(options,time,null) {}
    internal BusinessServer(BusinessServerOptions options,TimeProvider? time,StarterStory.StarterStoryMobileV2Catalog? taskFlowFixture)
        :this(options,time,taskFlowFixture,false) {}
    private BusinessServer(BusinessServerOptions options,TimeProvider? time,StarterStory.StarterStoryMobileV2Catalog? taskFlowFixture,bool deferred)
    {
        if(options.OrdinaryRestEnabled&&(options.MobileBootstrap is not null||options.ConfiguredWeaponCombatAdmissionPath is not null||
            options.CombatTestEnabled||options.CombatIsolatedQaEnabled||options.ActiveSkillQaEnabled||
            options.AdventureNavigationPath is null||options.OrdinaryCraftingRoot is null||!options.StarterStoryEnabled||options.StarterStoryRoot is null))
            throw new InvalidDataException("ordinary_rest_requires_explicit_ordinary_profile");
        if(!deferred&&options.MobileBootstrap?.SingleMap is not null)
            throw new InvalidOperationException("single_map_startup_scope_required");
        _singleMapStartup=options.MobileBootstrap?.SingleMap;
        if(_singleMapStartup is not null)ValidateSingleMapOptions(options);
        if(!deferred&&options.MobileBootstrap?.SourceWorld?.FixedPopulation?.MembershipProfile is not null)
            throw new InvalidOperationException("fixed_shared_startup_scope_required");
        _sourceSkills = global::Jianxia2.BusinessHost.ActiveSkills.SourceSkillConfiguration.Current;
        _sourceWorldStartup=options.MobileBootstrap?.SourceWorld?.Revalidate(options.MapsPackage,(options.MobileBootstrap.MobileMapId==25?options.AdventureNavigationPath:options.MobileBootstrap.MobileNavigationPath)??throw new InvalidDataException("source_world_navigation_required"));
        _configuredCombatAdmission=ConfiguredWeaponCombatAdmission.Prepare(options.ConfiguredWeaponCombatAdmissionPath,options.SaveDirectory);
        ValidateMobileBootstrapOptions(options);
        _mobileTaskFlowV2Catalog=PrepareMobileTaskFlow(options);
        if(_sourceWorldStartup?.FixedTaskContacts is not null&&(_mobileTaskFlowV2Catalog?.Identity!=_sourceWorldStartup.FixedTaskCatalog?.Identity||options.StarterStoryRoot!=_sourceWorldStartup.FixedTaskResourceRoot||options.OrdinaryGrowthRoot is null||options.OrdinaryGrowthExperienceRoot is null))throw new InvalidDataException("fixed_task_host_sources");
        if(_sourceWorldStartup is not null)
        {
            ValidateSourceFixedTaskInputs(_sourceWorldStartup,options.StarterStoryRoot,options.OrdinaryGrowthRoot,options.OrdinaryGrowthExperienceRoot);
            MobileBootstrapLaunch.PrepareSourceWorldSave(options.SaveDirectory,_sourceWorldStartup);
        }
        if(taskFlowFixture is not null){if(_mobileTaskFlowV2Catalog is null||taskFlowFixture.ExperienceRulesVersion!=_mobileTaskFlowV2Catalog.ExperienceRulesVersion)throw new InvalidDataException("mobile_task_v2_fixture_options");_mobileTaskFlowV2Catalog=taskFlowFixture;}
        if(options.AdventurePathEnabled&&options.AdventureNavigationPath is null)throw new InvalidDataException("path_navigation_required");
        if(options.Port is <0 or >65535)throw new ArgumentOutOfRangeException(nameof(options));_time=time??TimeProvider.System;
        if(options.StarterStoryEnabled&&options.StarterStoryRoot is null)throw new InvalidDataException("starter_source_data_required");
        if(options.StarterStoryRoot is not null&&options.AdventureNavigationPath is null)throw new InvalidDataException("starter_requires_adventure_navigation");
        if(options.CityTourRoot is not null&&(!options.StarterStoryEnabled||options.StarterStoryRoot is null))throw new InvalidDataException("city_requires_enabled_starter_sources");
        if(options.StarterTrainingRoot is not null&&options.CityTourRoot is null)throw new InvalidDataException("starter_training_requires_city_sources");
        if(options.StarterTownRoot is not null&&options.StarterTrainingRoot is null)throw new InvalidDataException("starter_town_requires_training_sources");
        if(options.StarterTownRoot is not null&&options.StarterTownTeacherGuardPolicy!=StarterTown.StarterTownPolicy.TeacherGuardId)throw new InvalidDataException("starter_town_explicit_teacher_policy_required");
        _starterStoryEnabled=options.StarterStoryEnabled||options.MobileBootstrap?.EnableStarter261==true;
        _ordinaryCombatEnabled=options.OrdinaryCombatEnabled;
        if(_ordinaryCombatEnabled&&options.StarterTrainingRoot is null)throw new InvalidDataException("ordinary_combat_training_sources_required");
        if(LuaVm.Version!="Lua 5.5.1")throw new InvalidOperationException("official_lua_version_mismatch");
        _quest283Enabled=options.Quest283Enabled;
        _headgearFocusEnabled=options.HeadgearFocusEnabled;
        if(_headgearFocusEnabled&&(!options.OrdinaryCombatEnabled||options.NoviceHuntingRoot is null||options.StarterTrainingRoot is null||options.StarterStoryRoot is null||options.OrdinaryRestEnabled||options.MobileBootstrap is not null||options.CombatTestEnabled||options.ConfiguredWeaponCombatAdmissionPath is not null))throw new InvalidDataException("headgear_ordinary_fresh_profile_required");
        _quest293Enabled=options.Quest293Enabled;
        _quest294Enabled=options.Quest294Enabled;
        if(_quest294Enabled&&!_quest293Enabled)throw new InvalidDataException("quest294_requires_quest293");
        _quest295Enabled=options.Quest295Enabled;
        if(_quest295Enabled&&!_quest294Enabled)throw new InvalidDataException("quest295_requires_quest294");
        if(_quest293Enabled&&(!options.Quest283Enabled||!options.FactionTravelEnabled||options.MobileBootstrap is not null||options.ConfiguredWeaponCombatAdmissionPath is not null||options.CombatTestEnabled))throw new InvalidDataException("quest293_ordinary_fresh_profile_required");
        if(_quest283Enabled&&(!options.StarterStoryEnabled||options.StarterStoryRoot is null||options.NoviceHuntingRoot is null||options.ShaolinNavigationPath is null))
            throw new InvalidDataException("quest283_requires_story_novice_shaolin_sources");
        _factionTravelEnabled=options.FactionTravelEnabled;
        if(options.FactionTravelEnabled&&(options.AdventureNavigationPath is null||options.ShaolinNavigationPath is null))throw new InvalidDataException("travel_navigation_required");
        if(options.ShaolinNavigationPath is not null&&options.AdventureNavigationPath is null)throw new InvalidDataException("travel_quanzhou_navigation_required");
        if(options.CombatTestEnabled)
        {
            if(options.AdventureNavigationPath is null)throw new InvalidDataException("combat_test_navigation_required");
            _combatTestMap=CombatTestMap.CombatTestMapCatalog.Load(options.CombatTestMapRoot??Path.Combine(AppContext.BaseDirectory,CombatTestMap.CombatTestMapCatalog.ResourceRelativePath));
        }
        if(options.AdventureNavigationPath is not null)
        {
            _adventureNavigation=AdventureNavigation.Load(options.AdventureNavigationPath);
            _adventureMaps=new(_adventureNavigation,options.ShaolinNavigationPath is null?null:FactionTravel.ShaolinTravelProfile.Load(options.ShaolinNavigationPath),_combatTestMap?.Navigation);
        }
        if(options.MobileBootstrap is { } skillOptions&&(skillOptions.EnableBladeRootCombat||skillOptions.EnableBladeRootField||skillOptions.EnableBladeRootEndurance))RuntimeSkillCostSource.ValidateStartup();
        if(_singleMapStartup is not null){_mobileActiveMap=_singleMapStartup.Plan.Definition;_mobileMetricNavigation=_singleMapStartup.Prepared.Navigation;}
        IReadOnlyCollection<int> requestedWorlds=options.WantedLifecycleRoot is null?WantedLifecycleWorlds.Default:WantedLifecycleWorlds.Resolve(options.WantedLifecycleRoot);
        if(options.MobileBootstrap?.Audience is MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission)
        {
            _mobilePortalNavigations=new Dictionary<uint,Jianxia2.MobileMetric.MetricNavigation>
            {
                [25]=Jianxia2.MobileMetric.MetricNavigation.Load(options.AdventureNavigationPath!,Jianxia2.Shared.MobileMapDefinition.Resolve(25,true)),
                [8]=Jianxia2.MobileMetric.MetricNavigation.Load(options.MobileBootstrap.MobileNavigationPath!,Jianxia2.Shared.MobileMapDefinition.Resolve(8,true))
            };
            _mobileMetricNavigation=_mobilePortalNavigations[options.MobileBootstrap.MobileMapId];
        }
        else if(options.MobileBootstrap?.Audience is MobileBootstrapAudience.GodotFemaleMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission)_mobileMetricNavigation=Jianxia2.MobileMetric.MetricNavigation.Load(options.AdventureNavigationPath!,Jianxia2.Shared.MobileMapDefinition.Default);
        else if(_singleMapStartup is null&&options.MobileBootstrap?.MobileMapId==8)_mobileMetricNavigation=Jianxia2.MobileMetric.MetricNavigation.Load(options.MobileBootstrap.MobileNavigationPath!,Jianxia2.Shared.MobileMapDefinition.Resolve(8));
        if(options.CombatTestEnabled||options.MobileBootstrap?.MobileMapId==8||_mobilePortalNavigations is not null)requestedWorlds=requestedWorlds.Append(105).Distinct().ToHashSet();
        // Parse once before opening a store; this same immutable catalog later backs
        // the service, so resource replacement cannot switch the admitted task rules.
        var cityTourCatalog=options.CityTourRoot is null?null:CityTour.CityTourCatalog.Load(options.CityTourRoot,includeFemale:true);
        _worlds=_singleMapStartup?.LoadWorlds()??TransferWorldCatalog.Load(options.MapsPackage,options.ShaolinNavigationPath is null?requestedWorlds:requestedWorlds.Append(204).Distinct().ToHashSet());
        try{_store=new(cityTourCatalog,options.SaveDirectory,_worlds.Snapshot().Select(w=>w.Map).ToHashSet(),_adventureMaps,options.CombatTestEnabled,_mobileMetricNavigation,_mobilePortalNavigations,weaponSupplyEnabled:options.MobileBootstrap?.EnableWeaponSupply==true,weaponInstanceEnabled:options.MobileBootstrap?.EnableWeaponInstance==true,equipmentCombatEnabled:options.MobileBootstrap?.EnableEquipmentCombat==true,femaleProfileEnabled:options.MobileBootstrap?.Audience is MobileBootstrapAudience.GodotFemaleMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission,femaleEquipmentEnabled:options.MobileBootstrap?.Audience is MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission,femaleTwoPlayersEnabled:options.MobileBootstrap?.Audience==MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission,tumoDemoEnabled:options.MobileBootstrap?.EnableBladeActionDemo==true||options.MobileBootstrap?.EnableBladeRootCombat==true,bladeRootCombatEnabled:options.MobileBootstrap?.EnableBladeRootCombat==true,bladeRootFieldEnabled:options.MobileBootstrap?.EnableBladeRootField==true,bladeRootEnduranceEnabled:options.MobileBootstrap?.EnableBladeRootEndurance==true,mobileTaskFlowCatalog:_mobileTaskFlowV2Catalog,npcLifecycleDomain:options.MobileBootstrap is{EnableGsNpcHealthV2:true} or{EnableRegisteredSkillTargets:true}?OrdinaryGsLifecycleDomains.Current.For(OrdinaryGsHealthDomains.Current.Active):null,registeredSkillTargets:options.MobileBootstrap?.EnableRegisteredSkillTargets==true,singleMap:_singleMapStartup,jingangSubSkillProfile:options.MobileBootstrap?.EnableJingangSubSkillProfile==true,singleMapPlayer:options.MobileBootstrap?.SingleMapPlayer,ordinaryRestEnabled:options.OrdinaryRestEnabled,qiongtuSurvivalCap:options.MobileBootstrap?.EnableQiongtuSurvivalCap==true,wuchangKnockback:options.MobileBootstrap?.EnableWuchangKnockback==true);}catch{_worlds.Dispose();throw;}
        try{_npc=new(options.ScriptData,_store.State.Gameplay,Path.Combine(options.SaveDirectory,"business-history"),s=>{if(!ReferenceEquals(s,_store.State.Gameplay))throw new InvalidOperationException("snapshot_owner_mismatch");_store.Save();},_worlds,_time,
            entry=>OnlineSnapshotCapacity.NpcAdmission(_store.State,entry));}catch{_store.Dispose();_worlds.Dispose();throw;}
        _training=new(_store,_npc);
        try
        {
            _store.ConfigureMobileIronSpear(options.MobileBootstrap?.EnableIronSpear==true);
            _store.MobileEquipmentPreviewEnabled=!SourceWorldEnabled&&options.MobileBootstrap?.EnableBladeActionDemo!=true&&options.MobileBootstrap?.EnableBladeRootCombat!=true&&options.MobileBootstrap?.EnableBladeRootField!=true&&options.MobileBootstrap?.EnableBladeRootEndurance!=true&&(options.MobileBootstrap?.Audience is MobileBootstrapAudience.GodotEquipmentPreviewAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
            _store.ConfigureMobileWeaponSupplies(options.MobileBootstrap?.EnableWeaponSupply==true);
            if(_store.MobileEquipmentPreviewEnabled ? _store.State.Characters.Keys.Any(id=>!_store.State.MobileEquipmentPreviews.ContainsKey(id)) : _store.State.MobileEquipmentPreviews.Count!=0)throw new InvalidDataException("mobile_equipment_preview_fresh_profile_required");
            if(options.StarterTownRoot is null&&_store.State.AdventurePlayers.Values.Any(p=>p.StarterTown is not null))
                throw new InvalidDataException("starter_town_catalog_required_for_existing_state");
            if(options.StarterTrainingRoot is null&&_store.State.AdventurePlayers.Values.Any(p=>p.StarterTraining is not null))
                throw new InvalidDataException("starter_training_sources_required_for_loaded_state");
            if(options.CityTourRoot is null&&!_store.MobileFemaleProfileEnabled&&_store.State.AdventurePlayers.Values.Any(p=>p.Gender=="female"))
                throw new InvalidDataException("female_sources_required_for_loaded_state");
            if(options.CityTourRoot is null&&_store.State.AdventurePlayers.Values.Any(p=>p.CityTour is not null))
                throw new InvalidDataException("city_sources_required_for_loaded_state");
            if(options.WantedSourceRoot is not null||options.WantedCatalogRoot is not null)
            {
                if(options.WantedSourceRoot is null||options.WantedCatalogRoot is null)throw new InvalidDataException("wanted_source_and_catalog_required");
                _wanted=new(_store.State,WantedKillerCatalog.Load(options.WantedCatalogRoot),options.WantedSourceRoot,_store.Save,_time);
            }
            else if(_store.State.Wanted.Count!=0)throw new InvalidDataException("wanted_sources_required_for_loaded_assignments");
            if(options.WantedTurnInRoot is not null)
            {
                if(_wanted is null)throw new InvalidDataException("wanted_dialogue_sources_required_for_turnin");
                _wantedTurnIn=new(_store.State,options.WantedTurnInRoot,_store.Save,_time);
            }
            else if(_store.State.WantedTurnIns.Count!=0)throw new InvalidDataException("wanted_turnin_sources_required_for_loaded_profiles");
            if(options.WantedCombatConfig is not null||options.WantedDeathSourceRoot is not null)
            {
                if(options.WantedCombatConfig is null||options.WantedDeathSourceRoot is null||options.WantedLifecycleRoot is null)
                    throw new InvalidDataException("wanted_combat_sources_and_lifecycle_required");
                WantedLuaVm.RequireDeathApi();
                _experienceCatalog=options.WantedExperienceRoot is null?null:OrdinaryExperienceCatalog.Load(options.WantedExperienceRoot);
                _wantedWorld=new(_store.State,WantedCombatProfiles.Load(options.WantedCombatConfig),_store.Save,_time,_experienceCatalog);
            }
            else if(_store.State.WantedCombat is not null)throw new InvalidDataException("wanted_combat_config_required_for_loaded_state");
            else if(options.WantedExperienceRoot is not null)throw new InvalidDataException("wanted_experience_requires_world_combat");
            if(options.WantedLifecycleRoot is not null)
                _wantedLifecycle=new(_store.State,options.WantedLifecycleRoot,_store.Save,_time,world:_wantedWorld,deathSourceRoot:options.WantedDeathSourceRoot);
            else if(_store.State.WantedLifecycles.Count!=0)throw new InvalidDataException("wanted_lifecycle_sources_required_for_loaded_profiles");
            if(options.WantedWarrantRoot is not null)
            {
                if(_wantedLifecycle is null)throw new InvalidDataException("wanted_warrant_requires_lifecycle");
                _wantedWarrant=new(_store.State,_npc,_wantedLifecycle,options.WantedWarrantRoot,ActorState,_time);
            }
            else if(_store.State.WantedWarrants.Count!=0)throw new InvalidDataException("wanted_warrant_sources_required_for_loaded_state");
            if(options.WantedRecoveryEnabled)
            {
                if(_wantedLifecycle is null||_wantedWorld is null)throw new InvalidDataException("wanted_recovery_requires_lifecycle_and_combat");
                _wantedRecovery=new(_store.State,_npc,_wantedLifecycle,_wantedWorld,ActorState);
            }
            else if(_store.State.WantedRecoveries.Count!=0)throw new InvalidDataException("wanted_recovery_required_for_loaded_state");
            if(options.PlayerGrowthRoot is not null)
            {
                if(_wantedLifecycle is null||_wantedWorld is null||_experienceCatalog is null)
                    throw new InvalidDataException("player_growth_requires_lifecycle_combat_and_experience");
                _playerGrowth=new(_store.State,_npc,_wantedLifecycle,_wantedWorld,ActorState,options.PlayerGrowthRoot,_experienceCatalog,_time);
            }
            else if(_store.State.PlayerGrowth.Count!=0)throw new InvalidDataException("player_growth_required_for_loaded_state");
            if(options.AdventureNavigationPath is not null)
            {
                _adventureCreation=new(_store,_npc,_time,p=>(p.Map==105 && _mobileMetricNavigation?.Map.MobileMapId==8)||_mobilePortalNavigations is not null
                    ? p==AdventureInitialPolicy.Spawn&&_adventureMaps!.Contains(p)||_store.State.MobileMetricRecords.Values.Any(r=>MobileMetricStorePolicy.Mirror(MobileMetricStorePolicy.Point(r),MobileMetricStorePolicy.MapOf(r))==p && (_mobilePortalNavigations is not null?_mobilePortalNavigations[MobileMetricStorePolicy.MapOf(r).MobileMapId]:_mobileMetricNavigation!).Contains(MobileMetricStorePolicy.Point(r)))
                    : _adventureMaps!.Contains(p));
                _adventureMovement=new(_store.State,_adventureNavigation!,_store.Save,AdventureMovementAdmission,_time,_adventureMaps);
                InitializeAdventurePath(options.AdventureNavigationPath!,options.AdventurePathEnabled);
            }
            else if(options.MobileBootstrap?.SingleMapPlayer is not null)
                _adventureCreation=new(_store,_npc,_time,SingleMapCreationPositionAllowed);
            else if(_store.State.AdventurePlayers.Count!=0)throw new InvalidDataException("adventure_navigation_required_for_loaded_players");
            if(options.CombatSkillRoot is not null)
            {
                if(_adventureMovement is null)throw new InvalidDataException("combat_adventure_navigation_required");
                _combatSkills=new(_store.State,options.CombatSkillRoot,_store.Save,_time,options.CombatIsolatedQaEnabled,options.CombatQaInitialSeed,ObserveCombatHpRevision);
                _store.HasIncompleteSourceSlice=()=>_combatSkills?.Faulted==true;
            }
            else if(_store.State.CombatSkillWorld is not null||_store.State.CombatSkills.Count!=0)throw new InvalidDataException("combat_sources_required_for_loaded_ownership");
            if(options.ActiveSkillQaEnabled||options.OrdinaryCombatEnabled)
            {
                if(_adventureMovement is null)throw new InvalidDataException("active_adventure_navigation_required");
                _activeSkills=new(_store.State,_store.Save,_time,options.ActiveSkillQaInitialSeed??(options.OrdinaryCombatEnabled?BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4)):null));
                _activeSkills.ConfigureWholeSessionFence(_store, CaptureWholeHostSession, CaptureWholeProposalSourcesSaved);
                if(!options.OrdinaryCombatEnabled&&_store.State.ActiveSkills.Values.Any(s=>s.OrdinaryTraining is not null))throw new InvalidDataException("ordinary_combat_enabled_required_for_loaded_ownership");
                if(!options.ActiveSkillQaEnabled&&_store.State.ActiveSkills.Values.Any(s=>s.OrdinaryTraining is null))throw new InvalidDataException("active_qa_enabled_required_for_loaded_ownership");
            }
            else if(_store.State.ActiveSkillWorld is not null||_store.State.ActiveSkills.Count!=0)throw new InvalidDataException("active_qa_required_for_loaded_ownership");
            if(options.OrdinaryGrowthRoot is not null || options.OrdinaryGrowthExperienceRoot is not null)
            {
                if(options.OrdinaryGrowthRoot is null || options.OrdinaryGrowthExperienceRoot is null || _adventureMovement is null)
                    throw new InvalidDataException("ordinary_growth_sources_and_adventure_required");
                _ordinaryGrowth=new(_store.State,options.OrdinaryGrowthRoot,options.OrdinaryGrowthExperienceRoot,
                    OrdinaryGrowthAdmission,()=>OtherBusinessSaved,
                    options.MobileBootstrap?.EnableManualLevelUp==true?CommitMobileManualGrowth:_store.CommitStarterStory,_time);
                _store.HasUnpublishedDurableSnapshot=()=>_ordinaryLoafDiscard?.Faulted==true||_ordinaryLethalTraining?.Faulted==true||_headgearFocus?.PublicationFaulted==true||_ordinaryGrowth.Faulted;
            }
            else if(_store.State.AdventurePlayers.Values.Any(p=>p.OrdinaryGrowth is not null))
                throw new InvalidDataException("ordinary_growth_sources_required_for_loaded_state");
            if(options.OrdinaryCraftingRoot is not null)
            {
                if(_adventureMovement is null)throw new InvalidDataException("craft_movement_required");
                _ordinaryCrafting=new(_store.State,options.OrdinaryCraftingRoot,CraftAdmission,()=>OtherCraftingSaved,_store.CommitStarterStory,_time,restEnabled:options.OrdinaryRestEnabled);
            }
            else if(_store.State.AdventurePlayers.Values.Any(p=>p.OrdinaryCrafting is not null))throw new InvalidDataException("craft_sources_required_for_loaded_state");
            _store.HasUnpublishedDurableSnapshot=()=>_ordinaryLoafDiscard?.Faulted==true||_ordinaryLethalTraining?.Faulted==true||_headgearFocus?.PublicationFaulted==true||_ordinaryGrowth?.Faulted==true||_ordinaryCrafting?.Faulted==true||_starterStory?.Faulted==true||_ordinaryStorage?.Faulted==true||_ordinaryCombatFaulted||_adventureCreation?.Faulted==true;
            if(options.StarterStoryRoot is not null)
            {
                var storyCatalog=_mobileTaskFlowV2Catalog?.Story??(options.MobileBootstrap is { EnableStarter261: true, TaskFlowVersion: 0 }
                    ? StarterStory.StarterStoryCatalog.LoadOrdinaryMobileProfile(options.StarterStoryRoot)
                    : StarterStory.StarterStoryCatalog.Load(options.StarterStoryRoot));
                if(cityTourCatalog is not null)storyCatalog=storyCatalog.WithCityTour(cityTourCatalog);
                if(options.StarterTrainingRoot is not null)storyCatalog=storyCatalog.WithStarterTraining(options.StarterTrainingRoot);
                if(options.StarterTownRoot is not null)storyCatalog=storyCatalog.WithStarterTown(options.StarterTownRoot);
                if(options.NoviceHuntingRoot is not null)storyCatalog=storyCatalog.WithNovice(options.NoviceHuntingRoot);
                _starterStory=new(_store.State,storyCatalog,_adventureNavigation!,
                    StarterStoryAdmission,options.MobileBootstrap?.EnableStarter261==true?CommitMobileManualGrowth:_store.CommitStarterStory,()=>AllBusinessSaved,time:_time,storageEnabled:options.OrdinaryStorageEnabled,mobileTaskFlow:_mobileTaskFlowV2Catalog);
            }
            if(_quest283Enabled)Quest283Transactions.Quest283HostSource.Verify(options.StarterStoryRoot!);
            if(_adventureMaps?.ShaolinLoaded==true&&_starterStory is not null)
                _quest283=new(_store,(caller,full)=>_peers.TryGetValue(caller.OwnerToken,out var peer)&&peer.Account==caller.Account?
                    Quest283Authority(peer,caller.CharacterId,full):"not_selected",(caller,action)=>Quest283Contact(caller.CharacterId,action),TravelSourcesSaved,_time);
            if(_quest293Enabled)
            {
                var source293=Quest293Planning.Quest293SourceCatalog.Load(Path.Combine(options.StarterStoryRoot!,"original"));
                Quest293Transactions.Quest293Validation.RequireLoadedSource(source293);
                _quest293=new(_store,source293,(caller,full)=>_peers.TryGetValue(caller.OwnerToken,out var owner)&&owner.Account==caller.Account?Quest293Authority(owner,caller.CharacterId,full):"not_selected",(caller,action)=>Quest293Contact(caller.CharacterId,action),TravelSourcesSaved,_time);
                if(_adventureCreation is null)throw new InvalidDataException("quest293_creation_required");
                _adventureCreation.Quest293Enabled=true;
            }
            if(_quest294Enabled)
            {
                var source294=Quest294Transactions.Quest294SourceCatalog.Load(Path.Combine(options.StarterStoryRoot!,"original"));
                Quest294Transactions.Quest294Validation.RequireLoadedSource(source294);
                _quest294=new(_store,source294,(caller,full)=>_peers.TryGetValue(caller.OwnerToken,out var owner)&&owner.Account==caller.Account?Quest294Authority(owner,caller.CharacterId,full):"not_selected",(caller,action)=>Quest294Contact(caller.CharacterId,action),TravelSourcesSaved,_time);
            }
            if(_headgearFocusEnabled)
            {
                if(_adventureCreation is null||_starterStory?.NoviceHuntingEnabled!=true)throw new InvalidDataException("headgear_creation_sources_required");
                _headgearFocus=new(_store,HeadgearFocusAuthority,TravelSourcesSaved,_time);
                _adventureCreation.HeadgearFocusEnabled=true;
            }
            if(_quest295Enabled)
            {
                var source295=Quest295Transactions.Quest295SourceCatalog.Load(Path.Combine(options.StarterStoryRoot!,"original"));
                Quest295Transactions.Quest295Validation.RequireLoadedSource(source295);
                _quest295=new(_store,source295,(caller,full)=>_peers.TryGetValue(caller.OwnerToken,out var owner)&&owner.Account==caller.Account?Quest295Authority(owner,caller.CharacterId,full):"not_selected",(caller,action)=>Quest295Contact(caller.CharacterId,action),TravelSourcesSaved,_time);
            }
            if(options.OrdinaryStorageEnabled)
            {
                if(_starterStory?.NoviceHuntingEnabled!=true)throw new InvalidDataException("storage_novice_sources_required");
                _ordinaryStorage=new(_store.State,StorageAdmission,()=>AllBusinessSaved,_store.CommitStarterStory);
                _ordinaryLoafDiscard=new(_store.State,()=>AllBusinessSaved,()=>Now,_store.CommitSecondCombatLesson);
            }
            else if(_store.State.AdventurePlayers.Values.Any(p=>p.OrdinaryStorage is not null||p.LoafDiscards is not null))throw new InvalidDataException("storage_enabled_required_for_loaded_state");
            if(_store.State.AdventurePlayers.Values.Any(p=>p.NoviceHunting?.Combat is not null)&&!RabbitHostEnabled)throw new InvalidDataException("live_rabbit_flags_required_for_loaded_ownership");
            InitializeCombatTest(options);
            // Process restart ends every old ordinary execution session. Preserve
            // accepted debit/history, but never execute a delayed offline impact.
            if(_ordinaryCombatEnabled)foreach(var owner in _store.State.ActiveSkills.Where(x=>x.Value.OrdinaryTraining is not null&&x.Value.PendingCastId.Length>0).Select(x=>x.Key).ToArray())
                if(!_activeSkills!.RecoverColdOrdinaryOwner(_store,owner,Now).Applied)throw new IOException("ordinary_cold_cancellation_save_failed");
        }
        catch{_wantedWarrant?.Dispose();_wantedLifecycle?.Dispose();_wantedTurnIn?.Dispose();_wanted?.Dispose();_npc.Dispose();_store.Dispose();_worlds.Dispose();throw;}
        if(_adventureMaps?.ShaolinLoaded==true)
            _factionTravel=new(_store,_npc,_adventureMaps,(caller,request)=>
                _peers.TryGetValue(caller.OwnerToken,out var owner)&&owner.Account==caller.Account?
                    TravelAuthority(owner,caller.CharacterId,request,true):"not_selected",TravelSourcesSaved,_time);
        if(_ordinaryCombatEnabled)_ordinaryRetaliation=new(_store.State,RetaliationAuthority,
            c=>_adventureMovement?.State(c.CharacterId,c.OwnerToken),()=>AllBusinessSaved,()=>Now,_store.CommitStarterStory,RetaliationSafeCut);
        if(_ordinaryCombatEnabled)_ordinaryLethalTraining=new(_store.State,LethalAuthority,
            c=>_adventureMovement?.State(c.CharacterId,c.Peer),LethalIdle,()=>AllBusinessSaved,()=>Now,_store.CommitStarterStory);
        _listener=new TcpListener(IPAddress.Loopback,options.Port);
        if(!deferred)InitializeDeferredMobile(options);
    }
    private bool _initializationComplete;
    internal Action<string>? SharedProfileFaultForTest {get;set;}
    private bool UsesSharedFixedProfile=>_sourceWorldStartup?.FixedPopulation?.MembershipProfile is not null;
    private void InitializeDeferredMobile(BusinessServerOptions options)
    {
        InitializeMobileBootstrap(options.MobileBootstrap,options.AdventureNavigationPath,options.MapsPackage);
        if(UsesSharedFixedProfile||_singleMapStartup is not null)SharedProfileFaultForTest?.Invoke("after-bootstrap");
        _store.ConfigureMobileGrowth(options.MobileBootstrap?.EnableManualLevelUp==true);
        _store.ConfigureMobilePractice(options.MobileBootstrap?.EnableCombatPractice==true);
        _store.ConfigureMobileBasicAttack(options.MobileBootstrap?.EnableCombatBasicAttack==true,options.MobileBootstrap?.EnableGsNpcHealthV2==true?OrdinaryGsHealthDomains.Current.Active:null);
        _store.ConfigureMobileMedicine(options.MobileBootstrap?.EnableCombatMedicine==true,options.MobileBootstrap?.EnableCombatMedicine==true?MobileMedicineSource.Load(Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources","usable.txt")):null);
        _store.ConfigureMobileHpMedicine(options.MobileBootstrap?.EnableCombatHpMedicine==true,
            options.MobileBootstrap?.EnableCombatHpMedicine==true?MobileHpMedicineSource.Load(Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources","usable.txt")):null);
        _store.ConfigureMobileMedicineShortcut(options.MobileBootstrap?.EnableCombatMedicineShortcut==true);
        _store.ConfigureMobileHpMedicineShortcut(options.MobileBootstrap?.EnableCombatHpMedicineShortcut==true);
        InitializeMobileTaskConfiguration();
        InitializeOriginalNpcDialogueStartup(options);
        _initializationComplete=true;
    }
    public Task StartAsync(){lock(_gate){ObjectDisposedException.ThrowIf(_disposed,this);if(_singleMapStartup is not null)throw new InvalidOperationException("single_map_start_forbidden");if(!_initializationComplete)throw new InvalidOperationException("business_initialization_incomplete");if(_started)throw new InvalidOperationException("already_started");if(_offlineMobileCoreAttempted)throw new InvalidOperationException("offline_mobile_core_cannot_start_listener");_listener.Start();_started=true;StartMobileBootstrapLoop();_accept=Task.Run(AcceptLoop);if(_mobileOptions is null&&(_wantedLifecycle is not null||_adventureMovement is not null))_lifecycleTick=Task.Run(LifecycleLoop);return Task.CompletedTask;}}
    public sealed class StartupCleanupFailure : AggregateException
    {
        public StartupScope Scope {get;}
        internal StartupCleanupFailure(StartupScope scope,IEnumerable<Exception> errors):base("business_startup_cleanup_pending",errors){Scope=scope;}
        public void RetryCleanup()=>Scope.RetryCleanup();
    }
    public sealed class StartupScope : IDisposable
    {
        private readonly object gate=new();
        private BusinessServer? server;
        private readonly BusinessServerOptions options;
        private bool attempted,transferred,closed;
        private StartupScope(BusinessServer server,BusinessServerOptions options){this.server=server;this.options=options;}
        internal static StartupScope Create(BusinessServerOptions options,TimeProvider? time)
        {
            if(options.MobileBootstrap?.SingleMap is null && options.MobileBootstrap?.SourceWorld?.FixedPopulation?.MembershipProfile!=SourceFixedPopulationPlan.SharedStationaryMembershipProfile)
                throw new InvalidOperationException("shared_profile_scope_required");
            return new(new BusinessServer(options,time,null,true),options);
        }
        public BusinessServer Initialize()
        {
            lock(gate)
            {
                if(attempted||closed||transferred)throw new InvalidOperationException("business_startup_scope_state");
                attempted=true;server!.InitializeDeferredMobile(options);
                server._store.CommitSingleMapInitialization();
                var result=server;transferred=true;server=null;return result;
            }
        }
        public void RetryCleanup()
        {
            lock(gate)
            {
                if(closed||transferred)return;
                attempted=true;server!.CloseSharedProfileResources();closed=true;server=null;
            }
        }
        public void Dispose()=>RetryCleanup();
    }
    public static StartupScope CreateUninitialized(BusinessServerOptions options,TimeProvider? time=null)=>StartupScope.Create(options,time);
    private List<MobileOrdinaryMapEntry>? _sharedStartupEntries;
    private readonly HashSet<string> _sharedCleanupCompleted=[];
    // Successful steps are never repeated; failed dependency steps keep backing reachable.
    private void CloseSharedProfileResources()
    {
        lock(_gate)
        {
            void Once(string key,Action action){if(_sharedCleanupCompleted.Contains(key))return;SharedProfileFaultForTest?.Invoke("cleanup:"+key);action();_sharedCleanupCompleted.Add(key);}
            Once("observations",()=>_mobileSourceObservations?.Dispose());
            Once("timechain",()=>_mobileOriginalTimeChain?.Dispose());
            Once("entries",()=>
            {
                List<Exception> errors=[];
                if(_mobileOrdinaryMaps is not null){try{_mobileOrdinaryMaps.Dispose();}catch(Exception e){errors.Add(e);}}
                else if(_sharedStartupEntries is not null)foreach(var entry in _sharedStartupEntries){try{entry.Dispose();}catch(Exception e){errors.Add(e);}}
                else {try{_mobileOrdinaryCreature?.Dispose();}catch(Exception e){errors.Add(e);}}
                // A partially initialized Population may not yet have joined the entry list.
                try{_sourceWorldPopulation?.RetrySharedFixedCleanup();}catch(Exception e){errors.Add(e);}
                if(errors.Count>0)throw new AggregateException("shared_population_entries_cleanup",errors);
            });
            Once("session",()=>_sourceWorldPopulation?.CloseSharedFixed());
            Once("worlds",DisposeMobileTypedRegions);
            Once("registries",()=>{if(_mobilePortalRegistries.Count>0){foreach(var registry in _mobilePortalRegistries.Values)registry.Dispose();}else _mobileRegistry?.Dispose();});
            Once("playerpool",()=>_mobilePortalPlayerPool?.Dispose());
            Once("talkswitch",()=>_mobileNpcTalkSubsystemSwitch?.Dispose());
            Once("originalnpc",()=>_mobileOriginalNpcRuntime?.Dispose());
            Once("taskconfig",()=>_mobileTaskConfiguration?.Dispose());
            Once("wantedwarrant",()=>_wantedWarrant?.Dispose());Once("wantedlifecycle",()=>_wantedLifecycle?.Dispose());
            Once("wantedturnin",()=>_wantedTurnIn?.Dispose());Once("wanted",()=>_wanted?.Dispose());
            Once("npc",_npc.Dispose);Once("store",_store.Dispose);Once("catalog",_worlds.Dispose);Once("stop",_stop.Dispose);
        }
    }
    private sealed class OwnedTransportOwner(IDisposable resource) : IDisposable
    {
        private IDisposable? current=resource;
        public void Dispose()
        {
            var owner=Interlocked.Exchange(ref current,null);if(owner is null)return;
            try{owner.Dispose();}catch(Exception e)when(e is IOException or ObjectDisposedException){}
        }
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Stream,object> _ownedTransports=new();
    private long Now=>_time.GetUtcNow().ToUnixTimeMilliseconds();
    private async Task AcceptLoop()
    {
        try
        {
            while(!_stop.IsCancellationRequested)
            {
                var client=await _listener.AcceptTcpClientAsync(_stop.Token);
                try{client.NoDelay=true;AfterAccept?.Invoke();_=StartOwnedTransport(client.GetStream(),client);}
                catch{client.Dispose();throw;}
            }
        }
        catch(Exception e)when(e is OperationCanceledException or SocketException or ObjectDisposedException){if(!_stop.IsCancellationRequested)throw;}
    }
    // Internal transport seam only: ownership is transferred, never authentication or world authority.
    // Tests supply a bounded duplex Stream; production still uses AcceptTcpClient/NoDelay/GetStream.
    internal Task AttachOwnedStreamAsync(Stream transport)
    {
        ArgumentNullException.ThrowIfNull(transport);
        return StartOwnedTransport(transport,transport);
    }
    private Task StartOwnedTransport(Stream transport,IDisposable owner)
    {
        lock(_ownedTransports){if(_ownedTransports.TryGetValue(transport,out _))throw new InvalidOperationException("transport_already_owned");_ownedTransports.Add(transport,new object());}
        try{if(!transport.CanRead||!transport.CanWrite)throw new ArgumentException("duplex_transport_required");}catch{owner.Dispose();throw;}
        owner=new OwnedTransportOwner(owner);
        var start=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task? task=null;
        try
        {
            lock(_gate)
            {
                if(_singleMapStartup is not null&&!SingleMapPlayerEnabled)throw new InvalidOperationException("single_map_transport_forbidden");
                if(_initializationComplete&&!_disposed&&!_stop.IsCancellationRequested&&_peers.Count<16)
                {
                    var peer=new Peer(checked(++_nextPeer),transport,owner,ObserveUnpublishedRecovery,
                        (op,ct)=>BeforeOutboundWriteForTest?.Invoke(op,ct)??Task.CompletedTask,
                        (op,ct)=>AfterOutboundCheckForTest?.Invoke(op,ct)??Task.CompletedTask,()=>Now,
                        _mobileOptions is not null,_mobileOptions?.EnableSourceMovementBuffer==true);
                    _peers.Add(peer.Id,peer);
                    // Track before allowing Run to start, so concurrent disposal cannot miss this owner.
                    task=Task.Run(async()=>{await start.Task;await Run(peer);});
                    _tasks.RemoveAll(t=>t.IsCompletedSuccessfully);_tasks.Add(task);
                }
            }
        }
        catch{owner.Dispose();throw;}
        // Stream disposal may wake arbitrary continuations: never call it while holding the Host mutex.
        if(task is null){owner.Dispose();return Task.CompletedTask;}
        start.SetResult();return task;
    }

    private async Task Run(Peer p)
    {
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(_stop.Token,p.Stop.Token);Task close=p.CloseLoop();Task writer=p.WriteLoop(linked.Token);
        try
        {
            while(!linked.IsCancellationRequested)
            {
                using var timeout=CancellationTokenSource.CreateLinkedTokenSource(linked.Token);timeout.CancelAfter(TimeSpan.FromMinutes(5));
                var packet=await FrameCodec.ReadAsync(p.Stream,timeout.Token);if(packet is null){p.RecordCloseReason(MobileCloseReason.EndOfStream);break;}
                if(p.MobileBootstrap)
                {
                    if(!await DispatchMobileAtOuterPhaseAsync(p,packet,linked.Token))break;
                }
                else
                {
                    bool limited=false;ExceptionDispatchInfo? dispatchFault=null;
                    lock(_gate)
                    {
                        if(Now-p.Window>=1000){p.Window=Now;p.Count=0;}
                        limited=++p.Count>60;
                        if(!limited)
                        {
                            try{BeforeHandle?.Invoke(packet);if(!TryHandleMobileProfile(p,packet))Handle(p,packet);}
                            catch(Exception ex){dispatchFault=ExceptionDispatchInfo.Capture(ex);}
                        }
                    }
                    // Retain and rethrow the original unexpected failure only after
                    // the mutex has exited normally; do not turn it into success.
                    dispatchFault?.Throw();
                    if(limited){p.Close(MobileCloseReason.RateLimited);break;}
                }
            }
        }
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException)
        {
            p.RecordCloseReason(_stop.IsCancellationRequested?MobileCloseReason.ServiceStop:
                e is InvalidDataException?MobileCloseReason.ProtocolInvalid:
                e is OperationCanceledException?(p.IsClosing?MobileCloseReason.PeerClosed:MobileCloseReason.ReadTimeout):MobileCloseReason.TransportFailure,e);
        }
        catch(Exception e){p.RecordCloseReason(MobileCloseReason.InternalException,e);throw;}
        finally
        {
            lock(_gate){p.ReportClose();Unselect(p);_ordinaryRetaliation?.ForgetPeer(p.Id);_ordinaryLethalTraining?.ForgetPeer(p.Id);_peers.Remove(p.Id);}p.Close();
            try{await close;}
            finally{try{await writer;}catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException){}finally{p.TransportOwner.Dispose();p.Stop.Dispose();}}
        }
    }
    private static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,Strict)??throw new InvalidDataException("null_request");
    private static void CheckJson(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){HashSet<string> keys=new(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("duplicate_json_key");CheckJson(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var item in e.EnumerateArray())CheckJson(item);
    }
    private void Handle(Peer p,Packet packet)
    {
        p.RecoveryResponseSent=false;
        var previousQuestRpc=_quest283Rpc;_quest283Rpc=null;
        string id="",hash=Convert.ToHexString(SHA256.HashData(packet.Payload));
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload,new(){MaxDepth=16});CheckJson(doc.RootElement);
            int wireVersion=doc.RootElement.GetProperty("version").GetInt32();
            if(wireVersion!=1 && !(wireVersion==OrdinaryGrowthWire.ExtendedVersion && OrdinaryGrowthOpcode(packet.Opcode) && !p.MobileBootstrap))throw new InvalidDataException("unsupported_version");id=doc.RootElement.GetProperty("requestId").GetString()??"";
            if(id.Length is <1 or >64||id.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c is not('_' or '-' or '.')))throw new InvalidDataException("invalid_request_id");
            CaptureQuest283Rpc(p,packet,id,doc.RootElement);
            if(HandleRecoveryOnly(p,packet,id))return;
            PruneOrdinaryGrowthRetries();
            PruneLoafDiscardAdmissions();
            if(p.Account is not null&&(!(_tickets.TryGetValue(p.TokenHash??"",out var live)&&live.Account==p.Account&&live.Expires>Now)))
            {
                Unselect(p);if(ObserveUnpublishedRecovery()){SendRecoveryResult(p,packet.Opcode,id);return;}p.Account=null;p.SkillCostConfigurationSha256=null;p.TokenHash=null;p.ClearReplies();
                if(packet.Opcode is not(Op.AuthRegister or Op.AuthLogin or Op.AuthResume)){Result(p,packet.Opcode,id,false,"session_expired_or_revoked");return;}
            }
            if(HandleTravelTerminal(p,packet,id))return;
            // Authenticated dialogue attempts retire the old optional quest
            // capability even when the current map will reject that operation.
            // Read-only bag/state requests keep it; no operation is newly allowed.
            if(p.Account is not null&&packet.Opcode is StarterStoryOp.Open or FactionTravelOp.Open or OrdinaryCombatOp.Open or OrdinaryStorageOp.Open or BusinessOp.NpcOpen)
                _quest283Menus.Remove(p.Id);
            if(CombatTestIsolated(p)&&!CombatTestIsolationAllows(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"combat_test_isolated_mode");return;}
            if(p.Character is uint travelCharacter&&!TravelAllowsBusiness(p,travelCharacter,packet.Opcode)&&
                packet.Opcode is not(Op.Ping or Op.Logout or Op.CharacterLeave or Op.CharacterList or Op.CharacterSelect or Op.AuthLogin or Op.AuthResume))
            {Result(p,packet.Opcode,id,false,_travelSelections[p.Id].Ready?"map_operation_unavailable":"map_loading");return;}
            // Path authority must fail closed BEFORE cached replies can replay.
            if(PathClientOpcode(packet.Opcode)&&PathAuthorityFaulted)
            {if(p.Character is uint faulted&&TryResetAdventurePath(p,faulted,"path_authority_unpublished",id))return;
                Result(p,packet.Opcode,id,false,"path_authority_unpublished");return;}
            if(TryHandleMobileChanyuan(p,packet,id))return;
            if(MobileRootWeaponSupplyContract.IsRequestOpcode(packet.Opcode)&&p.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256){HandleMobileRootWeaponSupply(p,packet,id);return;}
            if(packet.Opcode==MobileRootMedicineContract.Request){HandleRootMedicine(p,packet,id);return;}
            if(packet.Opcode==MobileBladeGasSupplyContract.Request)
            {if(p.Replies.TryGetValue(id,out var previousSupplyId)&&(previousSupplyId.Op!=packet.Opcode||previousSupplyId.Hash!=hash)){Result(p,packet.Opcode,id,false,"request_id_payload_conflict");return;}
                HandleMobileBladeGasSupply(p,packet,id);return;}
            if(packet.Opcode==MobileTumoDemoOp.StateRequest)
            {if(p.Replies.TryGetValue(id,out var previousStateId)&&(previousStateId.Op!=packet.Opcode||previousStateId.Hash!=hash)){Result(p,packet.Opcode,id,false,"request_id_payload_conflict");return;}
                Read<EmptyRequest>(packet);PublishMobileTumoState(p,id);return;}
            if(packet.Opcode is OrdinaryLoafDiscardOp.Read or OrdinaryLoafDiscardOp.Discard or OrdinaryLoafDiscardOp.Check){HandleOrdinaryLoafDiscard(p,packet,id);return;}
            if(packet.Opcode is OrdinaryEarlyGasOp.Read or OrdinaryEarlyGasOp.Recover or OrdinaryEarlyGasOp.Check){HandleOrdinaryEarlyGas(p,packet,id);return;}
            if(OrdinaryLethalTrainingOpcode(packet.Opcode)){HandleOrdinaryLethalTraining(p,packet,id);return;}
            if(OrdinaryRetaliationOpcode(packet.Opcode)){HandleOrdinaryRetaliation(p,packet,id);return;}
            if(packet.Opcode==OrdinaryMapChatOp.Send){HandleOrdinaryMapChat(p,packet,id);return;}
            if(p.Replies.TryGetValue(id,out var prior)){if(prior.Op!=packet.Opcode||prior.Hash!=hash){Result(p,packet.Opcode,id,false,"request_id_payload_conflict");return;}if(!ReplayHeadgearFocus(p,packet,id)&&!ReplayMobileFemaleEquipment(p,prior)&&!ReplayCombatTest(p,packet,id,prior)&&!ReplayQuest283(p,packet,id,prior)&&!ReplayOrdinaryCombat(p,packet,id)&&!ReplayPocketDiscard(p,packet,id)&&!ReplayOrdinaryStorage(p,packet,id)&&!ReplayOrdinaryCrafting(p,packet,id,prior)&&!ReplayOrdinaryGrowth(p,packet,id,prior)&&!ReplayActiveSkill(p,packet,id,prior)&&!ReplayStarterStory(p,prior)&&!ReplayStarterTraining(p,prior)&&!ReplayNoviceHunting(p,prior))foreach(var f in prior.Frames)p.Enqueue(f);return;}
            p.Capture=[];
            switch(packet.Opcode)
            {
                case Op.AuthRegister:case Op.AuthLogin:Authenticate(p,Read<AuthRequest>(packet),packet.Opcode==Op.AuthRegister,id);return;
                case Op.AuthResume:Resume(p,Read<ResumeRequest>(packet),id);return;
                case Op.Ping:Read<EmptyRequest>(packet);Send(p,Op.Pong,new ActionResult{RequestId=id,RequestOpcode=Op.Ping,Success=true});return;
                case Op.Logout:Read<EmptyRequest>(packet);Unselect(p);if(ObserveUnpublishedRecovery())return;if(p.TokenHash is not null)RevokeTicket(p.TokenHash);p.TokenHash=null;p.Account=null;p.SkillCostConfigurationSha256=null;p.ClearReplies();Result(p,packet.Opcode,id,true,"");return;
            }
            if(p.Account is null){Result(p,packet.Opcode,id,false,"authentication_required");return;}
            switch(packet.Opcode)
            {
                case AdventureOp.CreationCatalogRequest:Read<EmptyRequest>(packet);AdventureCatalog(p,id);return;
                case OrdinaryHeadgearFocusOp.Create:CreateHeadgearFocusAdventure(p,Read<OrdinaryHeadgearFocusCreateRequest>(packet),id);return;
                case OrdinaryQuest293Op.Create:CreateQuest293Adventure(p,Read<OrdinaryQuest293CreateRequest>(packet),id);return;
                case AdventureOp.Create:CreateAdventure(p,Read<AdventureCreateRequest>(packet),id);return;
                case OrdinaryRestOp.CreateCharacter:CreateAdventure(p,Read<AdventureCreateRequest>(packet),id,OrdinaryRestOp.CreateCharacter);return;
                case Op.CharacterList:Read<EmptyRequest>(packet);Send(p,Op.CharacterListResult,new CharacterListResult{RequestId=id,Characters=Characters(p.Account)});return;
                case Op.CharacterCreate:Read<CharacterCreateRequest>(packet);Result(p,packet.Opcode,id,false,"trusted_character_import_required");return;
                case Op.CharacterSelect:Select(p,Read<CharacterSelectRequest>(packet),id);return;
                case Op.CharacterLeave:Read<EmptyRequest>(packet);Unselect(p);if(ObserveUnpublishedRecovery())return;p.ClearReplies();Result(p,packet.Opcode,id,true,"");return;
            }
            if(p.Character is not uint cid||!_selected.TryGetValue(cid,out long peer)||peer!=p.Id){Result(p,packet.Opcode,id,false,"character_required");return;}
            if(CombatTestOpcode(packet.Opcode)){HandleCombatTest(p,packet,id);return;}
            if(TravelOpcode(packet.Opcode)){HandleFactionTravel(p,cid,packet,id);return;}
            if(Quest283Opcode(packet.Opcode)){HandleQuest283(p,cid,packet,id);return;}
            if(HeadgearFocusOpcode(packet.Opcode)){HandleHeadgearFocus(p,cid,packet,id);return;}
            if(Quest293Opcode(packet.Opcode)){HandleQuest293(p,cid,packet,id);return;}
            if(Quest294Opcode(packet.Opcode)){HandleQuest294(p,cid,packet,id);return;}
            if(Quest295Opcode(packet.Opcode)){HandleQuest295(p,cid,packet,id);return;}
            // Story has its own synchronous read-only admission for every shared
            // dirty producer and transition. It never checkpoints a denied request.
            if(packet.Opcode is PathMovementOp.Negotiate or PathMovementOp.Heartbeat){HandleAdventurePath(p,cid,packet);return;}
            if(OrdinaryBandagePocketDiscardOpcode(packet.Opcode)){HandleOrdinaryBandagePocketDiscard(p,packet,id);return;}
            if(OrdinaryStorageOpcode(packet.Opcode)){HandleOrdinaryStorage(p,packet,id);return;}
            if(OrdinaryCraftingOpcode(packet.Opcode)){HandleOrdinaryCrafting(p,packet,id);return;}
            if((_ordinaryCrafting?.HasPending(cid)==true||_ordinaryCrafting?.Faulted==true)&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"craft_pending");return;}
            if(OrdinaryGrowthOpcode(packet.Opcode)){HandleOrdinaryGrowth(p,packet,id);return;}
            if(Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthService.TimerRevisionReserved(_store.State,cid)&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"ordinary_growth_timer_revision_reserved");return;}
            if(_ordinaryGrowth is not null&&!_ordinaryGrowth.IsSaved&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"ordinary_growth_save_pending");return;}
            if(StarterStoryOpcode(packet.Opcode)){HandleStarterStory(p,packet,id);return;}
            if(StarterTrainingOpcode(packet.Opcode)){HandleStarterTraining(p,packet,id);return;}
            if(NoviceHuntingOpcode(packet.Opcode)){HandleNoviceHunting(p,packet,id);return;}
            if(MobileFemaleEquipmentOpcode(packet.Opcode)){HandleMobileFemaleEquipment(p,packet,id);return;}
            if(MobileIronSpearOpcode(packet.Opcode)){HandleMobileIronSpear(p,packet,id);return;}
            if(MobileMedicineOpcode(packet.Opcode)){HandleMobileMedicine(p,packet,id);return;}
            if(OrdinaryCombatOpcode(packet.Opcode)){HandleOrdinaryCombat(p,packet,id);return;}
            if(ActiveSkillOpcode(packet.Opcode)){HandleActiveSkill(p,cid,packet,id);return;}
            if(packet.Opcode is PathMovementOp.Intent or PathMovementOp.Stop&&_activeSkills?.HasWholeProposalContext(cid)==true)
            {HandleAdventurePath(p,cid,packet);return;}
            if(packet.Opcode is AdventureMovementOp.Move or AdventureMovementOp.Stop&&_activeSkills?.HasWholeProposalContext(cid)==true)
            {HandleAdventureMovement(p,cid,packet,id);return;}
            if(!RetryHostWholeProposals()&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"whole_proposal_save_pending");return;}
            if(ObserveUnpublishedRecovery())return;
            if(_activeSkills is not null&&!_activeSkills.Checkpoint()&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"active_save_pending");return;}
            if(ObserveUnpublishedRecovery())return;
            if(CombatSkillOpcode(packet.Opcode)){HandleCombatSkill(p,cid,packet,id);return;}
            if(_combatSkills is not null&&!_combatSkills.Checkpoint()&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"combat_save_pending");return;}
            if(ObserveUnpublishedRecovery())return;
            if(_adventureMovement is not null&&!_adventureMovement.IsSaved&&packet.Opcode is not (AdventureMovementOp.StateRequest or AdventureMovementOp.Stop or PathMovementOp.Stop or AdventureOp.WorldRequest or BusinessOp.StateRequest or BusinessOp.EventsRequest))
            {Result(p,packet.Opcode,id,false,"movement_save_failed");return;}
            if((_wantedRecovery is not null||_playerGrowth is not null||_adventureMovement is not null)&&!RetryLegacySourceCheckpoints()&&!SnapshotReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"business_source_save_failed");return;}
            if(ObserveUnpublishedRecovery())return;
            if(_wantedRecovery is not null&&!_wantedRecovery.Checkpoint()&&!RecoveryReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"wanted_recovery_save_failed");return;}
            if(ObserveUnpublishedRecovery())return;
            if(WantedRecoveryService.IsIsolated(_store.State,cid)&&!RecoveryReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"wanted_recovery_in_progress");return;}
            if(_playerGrowth is not null&&!_playerGrowth.Checkpoint()&&!GrowthReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"player_growth_save_failed");return;}
            if(ObserveUnpublishedRecovery())return;
            if(PlayerGrowthService.IsIsolated(_store.State,cid)&&!GrowthReadOnlyOpcode(packet.Opcode))
            {Result(p,packet.Opcode,id,false,"player_growth_in_progress");return;}
            if(_wantedWarrant is not null&&!_wantedWarrant.Checkpoint()&&packet.Opcode is not (WantedWarrantOp.StateRequest or BusinessOp.StateRequest))
            {Result(p,packet.Opcode,id,false,"wanted_warrant_save_failed");return;}
            if(ObserveUnpublishedRecovery())return;
            // A committed earlier kill is dispatched before a later command can
            // cancel or replace its task. This also closes the restart window.
            if(_wantedWorld is not null&&(_wantedWarrant?.IsSaved??true)&&(_wantedRecovery?.IsSaved??true)&&(_playerGrowth?.IsSaved??true)&&
                ((_wantedRecovery is null&&_playerGrowth is null&&_adventureMovement is null)||AllBusinessSaved))
                foreach(uint changed in RequireLifecycle().DispatchPendingDeaths())
                    if(changed!=cid)PublishCombatChanged(changed);
            if(ObserveUnpublishedRecovery())return;
            var actor=new ActorToken(cid,_store.State.Gameplay.Actors[cid].Generation);
            switch(packet.Opcode)
            {
                case PathMovementOp.Intent:case PathMovementOp.Stop:HandleAdventurePath(p,cid,packet);break;
                case AdventureOp.WorldRequest:Read<EmptyRequest>(packet);AdventureWorld(p,id);break;
                case AdventureMovementOp.StateRequest:case AdventureMovementOp.Move:case AdventureMovementOp.Stop:HandleAdventureMovement(p,cid,packet,id);break;
                case PlayerGrowthOp.StateRequest:case PlayerGrowthOp.Upgrade:
                    HandleGrowth(p,cid,packet,id);break;
                case WantedRecoveryOp.StateRequest:case WantedRecoveryOp.Recover:
                    HandleRecovery(p,cid,packet,id);break;
                case WantedWarrantOp.StateRequest:case WantedWarrantOp.Use:case WantedWarrantOp.Choose:case WantedWarrantOp.Close:
                    HandleWarrant(p,cid,packet,id);break;
                case WantedCombatOp.StateRequest:case WantedCombatOp.OpenTarget:case WantedCombatOp.ChooseTarget:
                case WantedCombatOp.Attack:case WantedCombatOp.CloseTarget:
                    HandleCombat(p,cid,packet,id);break;
                case WantedLifecycleOp.StateRequest:Read<WantedLifecycleStateRequest>(packet);LifecycleReply(p,packet.Opcode,id,RequireLifecycle().State(cid));break;
                case WantedLifecycleOp.Open:LifecycleReply(p,packet.Opcode,id,RequireLifecycle().Open(cid,Read<WantedLifecycleOpenRequest>(packet)));break;
                case WantedLifecycleOp.Choose:LifecycleReply(p,packet.Opcode,id,RequireLifecycle().Choose(cid,Read<WantedLifecycleChooseRequest>(packet)));State(p,"");break;
                case WantedLifecycleOp.Close:var lifecycleClosed=RequireLifecycle().Close(cid,Read<WantedLifecycleCloseRequest>(packet));p.ClearReplies();LifecycleReply(p,packet.Opcode,id,lifecycleClosed);break;
                case WantedTurnInOp.StateRequest:Read<EmptyRequest>(packet);TurnInReply(p,packet.Opcode,id,RequireTurnIn().State(cid));break;
                case WantedTurnInOp.Finish:
                    var turnIn=Read<WantedTurnInFinishRequest>(packet);
                    if(turnIn.AssignmentId is not{Length:64}||turnIn.AssignmentRevision<1||turnIn.Revision<1)throw new InvalidDataException("malformed_payload");
                    TurnInReply(p,packet.Opcode,id,RequireTurnIn().Finish(cid,turnIn));State(p,"");break;
                case WantedOp.StateRequest:Read<EmptyRequest>(packet);WantedReply(p,packet.Opcode,id,RequireWanted().State(cid));break;
                case WantedOp.Open:
                    var wantedOpen=Read<WantedOpenRequest>(packet);
                    if(wantedOpen.AssignmentId is not{Length:64}||wantedOpen.TargetGeneration<1||wantedOpen.Revision<1)throw new InvalidDataException("malformed_payload");
                    WantedReply(p,packet.Opcode,id,RequireWanted().Open(cid,wantedOpen));break;
                case WantedOp.Choose:
                    var wantedChoose=Read<WantedChooseRequest>(packet);
                    if(wantedChoose.AssignmentId is not{Length:64}||wantedChoose.Session is not{Length:64}||wantedChoose.Option is not{Length:64}||wantedChoose.DialogueRevision<1)throw new InvalidDataException("malformed_payload");
                    WantedReply(p,packet.Opcode,id,RequireWanted().Choose(cid,wantedChoose));break;
                case WantedOp.Close:Read<EmptyRequest>(packet);var wantedClosed=RequireWanted().Close(cid);p.ClearReplies();WantedReply(p,packet.Opcode,id,wantedClosed);break;
                case TrainingOp.StateRequest:Read<EmptyRequest>(packet);Send(p,TrainingOp.Reply,_training.Read(cid,packet.Opcode,id));break;
                case TrainingOp.Start:Send(p,TrainingOp.Reply,_training.Start(cid,Read<TrainingCommandRequest>(packet),packet.Opcode,id));break;
                case TrainingOp.Strike:Send(p,TrainingOp.Reply,_training.Strike(cid,Read<TrainingCommandRequest>(packet),packet.Opcode,id));break;
                case BusinessOp.StateRequest:Read<EmptyRequest>(packet);State(p,id);break;
                case BusinessOp.EventsRequest:var events=Read<BusinessEventsRequest>(packet);Events(p,actor,events.After,id);break;
                case BusinessOp.NpcOpen:
                    var open=Read<BusinessOpenRequest>(packet);CheckNpc(open.Npc);var a=_npc.ActorSnapshot(actor);
                    if(!HasContactGrant(cid)||a.Map!=100||a.X!=1607||a.Y!=2970){Result(p,packet.Opcode,id,false,"npc_contact_context_unverified");break;}
                    BusinessReply(p,packet.Opcode,id,_npc.Open(actor,NpcLearningService.LiFengShou.Token));break;
                case BusinessOp.NpcChoose:
                    var choice=Read<BusinessChooseRequest>(packet);CheckNpc(choice.Npc);if(choice.Session is not{Length:32}||choice.Option is not{Length:32}||choice.Revision<1)throw new InvalidDataException("malformed_payload");
                    BusinessReply(p,packet.Opcode,id,_npc.Choose(actor,NpcLearningService.LiFengShou.Token,choice.Session,choice.Revision,choice.Option));break;
                case BusinessOp.NpcClose:Read<EmptyRequest>(packet);_npc.Detach(actor);p.ClearReplies();Result(p,packet.Opcode,id,true,"");break;
                default:Result(p,packet.Opcode,id,false,"operation_unavailable_in_business_profile");break;
            }
        }
        catch(Exception e)when(e is JsonException or InvalidDataException or ArgumentException or OverflowException or KeyNotFoundException or InvalidOperationException or FormatException)
        {Result(p,packet.Opcode,id,false,packet.Opcode==CombatTestSkillSyncOp.Query?(e is InvalidDataException && e.Message.StartsWith("combat_test_skill_sync_",StringComparison.Ordinal)?"combat_test_skill_projection_invalid":"combat_test_skill_request_invalid"):e is JsonException or KeyNotFoundException or FormatException?"malformed_payload":e.Message);}
        finally
        {
            if(ObserveUnpublishedRecovery())
            {
                p.Capture=null;
                string safeId=id.Length is >=1 and <=64&&id.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.')?id:"";
                SendRecoveryResult(p,packet.Opcode,safeId);
            }
            else if(p.Capture is { } frames){p.Cache(id,packet.Opcode,hash,frames);p.Capture=null;}
            _quest283Rpc=previousQuestRpc;
        }
    }
    private static void CheckNpc(BusinessNpcIdentity? npc){if(npc is null||npc.Key!=NpcLearningService.LiFengShou.Token.Key||npc.Generation!=NpcLearningService.LiFengShou.Token.Generation)throw new InvalidOperationException("unknown_or_stale_npc");}
    private WantedDialogueService RequireWanted()=>_wanted??throw new InvalidOperationException("wanted_source_profile_not_enabled");
    private void WantedReply(Peer p,ushort op,string id,WantedReply reply)=>Send(p,WantedOp.Reply,reply with{RequestId=id,RequestOpcode=op,Saved=reply.Saved&&AllBusinessSaved});
    private WantedTurnInService RequireTurnIn()=>_wantedTurnIn??throw new InvalidOperationException("wanted_turnin_profile_not_enabled");
    private void TurnInReply(Peer p,ushort op,string id,WantedTurnInReply reply)=>Send(p,WantedTurnInOp.Reply,reply with{RequestId=id,RequestOpcode=op,Saved=reply.Saved&&AllBusinessSaved});
    private void Authenticate(Peer p,AuthRequest request,bool register,string id)
    {
        if(!SingleMapPlayerAuthentication(request.SingleMapPlayer)){AuthFailure(p,id,"single_map_player_capability_mismatch");return;}
        if(SingleMapPlayerEnabled?request.SourceWorld is not null:!SourceWorldAuthentication(request.SourceWorld)){AuthFailure(p,id,"source_world_capability_mismatch");return;}
        if(SingleMapPlayerEnabled?request.SourceFixed is not null:!SourceFixedAuthentication(request.SourceFixed)){AuthFailure(p,id,"source_fixed_capability_mismatch");return;}
        if(!ValidateSourceOwnerMotionVersion(request.SourceOwnerMotionVersion)){AuthFailure(p,id,"source_owner_motion_capability");return;}
        try{MobileSubSkillProfile.RequireHandshake(_mobileOptions?.EnableJingangSubSkillProfile==true,request.JingangSubSkillProfileSha256);}catch(InvalidDataException){AuthFailure(p,id,"sub_skill_profile_capability_mismatch");return;}
        if(request.RegisteredSkillTargetsSha256!=(RegisteredTargetsEnabled?RegisteredSkillTargets.Sha256:null)){AuthFailure(p,id,"registered_targets_capability_mismatch");return;}
        if(!ConfiguredWeaponAuthentication.TryEvaluate(request.ConfiguredEquipmentSha256,MobileBladeRootCombatEnabled&&(request.BladeRootCombat||request.BladeRootField||request.BladeRootEndurance),out var configuredDecision)){AuthFailure(p,id,"configured_equipment_capability_mismatch");return;}
        if(!ConfiguredWeaponCombatContract.TryEvaluate(request.ConfiguredCombatSha256,configuredDecision,MobileBladeRootCombatPolicy.CatalogVersion(_store.State),_configuredCombatAdmission is not null,out var configuredCombatDecision)){AuthFailure(p,id,"configured_combat_capability_mismatch");return;}
        if(!PreflightMobileTaskFlow(request.TaskFlowVersion,request.Starter261,request.ManualLevelUp,out var taskFlowDecision,out var taskFlowError)){AuthFailure(p,id,taskFlowError);return;}
        if(!PreflightFixedTaskAdapter(request.FixedTaskAdapter,request.TaskFlowVersion,out var fixedTaskDecision)){AuthFailure(p,id,"fixed_task_adapter_mismatch");return;}
        if(request.TumoDemo){AuthFailure(p,id,MobileBladeActionContract.LegacyReplacementError);return;}
        if(request.BladeActionDemo!=MobileBladeActionDemoEnabled||request.BladeRootCombat!=MobileBladeRootCombatSingleEnabled||request.BladeRootField!=MobileBladeRootFieldEnabled||request.BladeRootEndurance!=MobileBladeRootEnduranceEnabled){AuthFailure(p,id,"mobile_blade_action_capability_mismatch");return;}
        if(!MobileSkillCostDomains.MatchesAuthentication(MobileBladeRootCombatEnabled,request.PlayerRootCatalogVersion,request.SkillCostConfigurationSha256)){AuthFailure(p,id,"skill_cost_authentication_identity");return;}
        if(!MobileSkillCostDomains.AcceptsClientCatalog(MobileBladeRootCombatEnabled,MobileBladeRootCombatPolicy.CatalogVersion(_store.State),request.PlayerRootCatalogVersion)){AuthFailure(p,id,MobilePlayerRootExtensionContract.UpgradeError);return;}
        if(request.FemaleEquipment!=MobileFemaleEquipmentEnabled){AuthFailure(p,id,"mobile_female_equipment_capability_mismatch");return;}
        if(request.FemaleProfile!=MobileFemaleProfileEnabled){AuthFailure(p,id,"mobile_female_profile_capability_mismatch");return;}
        if(!MobileMultiCornerPathRequestAllowed(request.MultiCornerPath)){AuthFailure(p,id,"mobile_multicorner_path_capability_mismatch");return;}
        if(request.WeaponSupplyVersion is not(0 or MobileWeaponSupplyCatalog.Version)){AuthFailure(p,id,"mobile_weapon_supply_version");return;}
        if(Now-p.AuthWindow>=60000){p.AuthWindow=Now;p.AuthAttempts=0;}if(++p.AuthAttempts>10){AuthFailure(p,id,"auth_rate_limited");return;}
        string user=BusinessStore.NormalizeAccount(request.Username??""),password=request.Password??"";
        if(!BusinessStore.AccountNameValid(user)||password.Length is <8 or >128){AuthFailure(p,id,"invalid_credentials_format");return;}
        bool exists=_store.State.Accounts.TryGetValue(user,out var account);
        if(!register&&(!exists||!PasswordCredentials.Verify(password,account!.Salt,account.PasswordHash,account.Iterations))){AuthFailure(p,id,"invalid_credentials");return;}
        if(!NegotiateRootMedicine(user,request.RootMedicineMaxVersion,request.BladeRootMedicine,out int medicineVersion,out string medicineError)){AuthFailure(p,id,medicineError);return;}
        var gsNpcHealthDecision=DecideMobileGsNpcHealth(request.GsNpcHealthVersion,request.CombatPractice,request.CombatBasicAttack);
        if(gsNpcHealthDecision.Error is {} gsHealthError){AuthFailure(p,id,gsHealthError);return;}
        foreach(var key in _tickets.Where(t=>t.Value.Expires<=Now).Select(t=>t.Key).ToArray())RevokeTicket(key);
        if(_tickets.Count>=256&&!(p.TokenHash is not null&&_tickets.ContainsKey(p.TokenHash))){AuthFailure(p,id,"session_capacity");return;}
        if(register){if(exists){AuthFailure(p,id,"account_exists");return;}if(_store.State.Accounts.Count>=1000||BusinessStore.MetadataBytes(_store.State)>BusinessStore.MetadataLimit-1024){AuthFailure(p,id,"account_capacity");return;}
            if(!OnlineSnapshotCapacity.CanAdmit(_store.State,OnlineSnapshotCapacity.AccountGrowthBytes)){AuthFailure(p,id,"online_snapshot_budget");return;}
            var created=PasswordCredentials.Create(password);account=new(){Username=user,Salt=created.Salt,PasswordHash=created.Hash};_store.State.Accounts.Add(user,account);
            if(!_npc.Checkpoint()){_store.State.Accounts.Remove(user);AuthFailure(p,id,"registration_save_failed");return;}}

        Unselect(p);if(ObserveUnpublishedRecovery())return;p.ClearReplies();if(p.TokenHash is not null)RevokeTicket(p.TokenHash);
        string token=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));string hash=TokenHash(token);_tickets.Add(hash,new(user,checked(Now+2*60*60*1000)));p.Account=user;p.TokenHash=hash;
        p.FemaleProfileAccepted=request.FemaleProfile&&MobileFemaleProfileEnabled;p.FemaleEquipmentAccepted=request.FemaleEquipment&&MobileFemaleEquipmentEnabled;
        p.BladeRootCombatAccepted=request.BladeRootCombat&&MobileBladeRootCombatSingleEnabled;
        p.BladeRootFieldAccepted=request.BladeRootField&&MobileBladeRootFieldEnabled;
        p.RegisteredTargetsAccepted=RegisteredTargetsEnabled;
        p.BladeRootEnduranceAccepted=request.BladeRootEndurance&&MobileBladeRootEnduranceEnabled;
        p.BladeRootEnduranceCampAccepted=!RegisteredTargetsEnabled&&p.BladeRootEnduranceAccepted&&request.BladeRootEnduranceCamp&&request.BladeRootEnduranceCampVersion==MobileBladeEnduranceCampContract.CatalogVersion;
        p.BladeRootObserverAccepted=request.BladeRootObserver&&(p.BladeRootCombatAccepted||p.BladeRootFieldAccepted||p.BladeRootEnduranceAccepted);
        p.BladeRootObserverGloveGroupAccepted=p.BladeRootObserverAccepted&&request.BladeRootObserverGloveGroup;
        p.BladeRootObserverCompleteAccepted=p.BladeRootObserverAccepted&&request.BladeRootObserverComplete;
        p.WuxiangObserverAcceptedVersion=p.BladeRootObserverAccepted&&MobileWuxiangObserverContract.IsCapability(request.WuxiangObserverVersion,request.WuxiangObserverSha256)?MobileWuxiangObserverContract.PolicyVersion:0;
        p.WuxiangObserverSha256=p.WuxiangObserverAcceptedVersion>0?MobileWuxiangObserverContract.CapabilitySha256:null;
        p.BladeRootEnemyCombatAccepted=p.BladeRootObserverAccepted&&request.BladeRootEnemyCombat;
        p.BladeRootEnemyChaseAccepted=p.BladeRootEnemyCombatAccepted&&request.BladeRootEnemyChase;
        p.BladeRootBasicAttackAccepted=p.BladeRootObserverAccepted&&request.BladeRootBasicAttack;
        p.BladeRootBladeBasicAttackAccepted=p.BladeRootBasicAttackAccepted&&request.BladeRootBladeBasicAttack;
        p.BladeRootGloveBasicAttackAccepted=p.BladeRootBasicAttackAccepted&&request.BladeRootGloveBasicAttack;
        p.BladeRootStaffBasicAttackAccepted=p.BladeRootBasicAttackAccepted&&request.BladeRootStaffBasicAttack;
        p.TumoDemoAccepted=request.BladeActionDemo&&MobileBladeActionDemoEnabled||p.BladeRootCombatAccepted||p.BladeRootFieldAccepted||p.BladeRootEnduranceAccepted;
        p.ChanyuanAccepted=MobileBladeRootCombatEnabled&&p.TumoDemoAccepted&&MobileChanyuanLearningContract.Capability(request.ChanyuanPolicyId,request.ChanyuanVersion,request.ChanyuanSha256);
        p.BladeRootMedicineAccepted=MobileBladeRootCombatEnabled&&p.TumoDemoAccepted&&request.BladeRootMedicine;
        p.ConfiguredEquipmentSha256=configuredDecision;p.ConfiguredCombatSha256=configuredCombatDecision;p.SkillCostConfigurationSha256=request.SkillCostConfigurationSha256;
        p.RootWeaponSupplySha256=MobileBladeRootCombatEnabled&&p.TumoDemoAccepted&&request.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256?MobileRootWeaponSupplyContract.Sha256:null;
        p.MultiCornerPathAccepted=request.MultiCornerPath&&MobileMultiCornerPathEnabled;
        p.TaskValueNotificationsAccepted=AcceptTaskValueNotifications(p,request.TaskValueNotifications);
        p.ManualLevelUpAccepted=AcceptMobileManualLevelUp(p,request.ManualLevelUp);
        p.Starter261Accepted=AcceptMobileStarter261(p,request.Starter261);
        CommitMobileTaskFlowDecision(p,taskFlowDecision);
        p.FixedTaskAdapter=fixedTaskDecision; p.FixedTaskMenu=null; p.FixedTaskState=null;
        p.CombatPracticeAccepted=AcceptMobileCombatPractice(p,request.CombatPractice);
        p.CombatDensityAccepted=request.CombatDensity&&p.CombatPracticeAccepted&&MobileCombatDensityEnabled;
        p.CombatSecondAccepted=request.CombatSecond&&p.CombatPracticeAccepted&&MobileCombatSecondEnabled;
        p.CombatFieldAccepted=request.CombatField&&p.CombatDensityAccepted&&MobileCombatFieldEnabled;
        p.CombatRetaliationAccepted=request.CombatRetaliation&&p.CombatPracticeAccepted&&MobileCombatRetaliationEnabled;
        p.CombatReviveAccepted=request.CombatRevive&&p.CombatRetaliationAccepted&&MobileCombatReviveEnabled;
        p.CombatRemoteLifeAccepted=request.CombatRemoteLife&&p.CombatReviveAccepted&&MobileCombatRemoteLifeEnabled;
        p.CombatFuhuAccepted=request.CombatFuhu&&p.CombatPracticeAccepted&&MobileCombatFuhuEnabled;
        p.CombatFuhuTimingAccepted=request.CombatFuhuTiming&&p.CombatFuhuAccepted&&MobileCombatFuhuTimingEnabled;
        p.CombatLuohanTimingAccepted=request.CombatLuohanTiming&&p.CombatPracticeAccepted&&MobileCombatLuohanTimingEnabled;
        p.CombatLuohanStopAccepted=request.CombatLuohanStop&&p.CombatLuohanTimingAccepted&&MobileCombatLuohanStopEnabled;
        p.CombatFuhuStopAccepted=request.CombatFuhuStop&&p.CombatFuhuTimingAccepted&&MobileCombatFuhuStopEnabled;
        p.RemoteCombatPreviewAccepted=request.RemoteCombatPreview&&p.CombatPracticeAccepted&&MobileRemoteCombatPreviewEnabled;
        p.RemoteCombatJiayePreviewAccepted=request.RemoteCombatJiayePreview&&p.RemoteCombatPreviewAccepted&&MobileRemoteCombatJiayePreviewEnabled;
        p.RemoteCombatFuhuPreviewAccepted=request.RemoteCombatFuhuPreview&&p.RemoteCombatPreviewAccepted&&MobileRemoteCombatFuhuPreviewEnabled;
        p.CombatJiayeTimingAccepted=request.CombatJiayeTiming&&p.CombatSecondAccepted&&MobileCombatJiayeTimingEnabled;
        p.CombatJiayeStopAccepted=request.CombatJiayeStop&&p.CombatJiayeTimingAccepted&&MobileCombatJiayeStopEnabled;p.CombatBasicAttackAccepted=MobileCombatBasicAttackEnabled&&p.CombatPracticeAccepted&&request.CombatBasicAttack;
        p.CombatWenshuAccepted=request.CombatWenshu&&p.CombatPracticeAccepted&&MobileCombatWenshuEnabled;
        p.CombatWeituoAccepted=request.CombatWeituo&&p.CombatPracticeAccepted&&MobileCombatWeituoEnabled;
        p.CombatDaxumiAccepted=request.CombatDaxumi&&p.CombatWeituoAccepted&&MobileCombatDaxumiEnabled;
        p.IronSpearAccepted=request.IronSpear&&p.Starter261Accepted&&p.CombatPracticeAccepted&&MobileIronSpearEnabled;
        p.WeaponSupplyAcceptedVersion=AcceptWeaponSupplyVersion(p,request.WeaponSupplyVersion);
        p.WeaponInstanceAccepted=request.WeaponInstance&&MobileWeaponInstanceEnabled&&MobileWeaponSupplyAdmitted(p);
        p.EquipmentCombatAccepted=request.EquipmentCombat&&MobileEquipmentCombatEnabled&&p.WeaponInstanceAccepted&&p.CombatPracticeAccepted;
        p.CombatMedicineAccepted=request.CombatMedicine&&p.CombatPracticeAccepted&&MobileCombatMedicineEnabled;
        p.CombatHpMedicineAccepted=request.CombatHpMedicine&&p.CombatMedicineAccepted&&MobileCombatHpMedicineEnabled;
        p.CombatMedicineShortcutAccepted=request.CombatMedicineShortcut&&p.CombatMedicineAccepted&&MobileCombatMedicineShortcutEnabled;
        p.CombatHpMedicineShortcutAccepted=request.CombatHpMedicineShortcut&&p.CombatHpMedicineAccepted&&p.CombatMedicineShortcutAccepted&&MobileCombatHpMedicineShortcutEnabled;
        p.CombatWanderAccepted=request.CombatWander&&p.CombatPracticeAccepted&&MobileCombatWanderEnabled;
        p.CombatDensityWanderAccepted=request.CombatDensityWander&&p.CombatWanderAccepted&&p.CombatDensityAccepted&&MobileCombatDensityWanderEnabled;
        p.CombatFieldWanderAccepted=request.CombatFieldWander&&p.CombatDensityWanderAccepted&&p.CombatFieldAccepted&&MobileCombatFieldWanderEnabled;
        p.CombatChaseAccepted=request.CombatChase&&p.CombatWanderAccepted&&p.CombatRetaliationAccepted&&MobileCombatChaseEnabled;
        p.CombatDensityChaseAccepted=request.CombatDensityChase&&p.CombatChaseAccepted&&p.CombatDensityWanderAccepted&&MobileCombatDensityChaseEnabled;
        p.RootMedicineVersion=medicineVersion;
        p.SourceWorldAccepted=request.SourceWorld;
        p.SourceFixedAccepted=request.SourceFixed;
        p.SourceOwnerMotionAccepted=SourceOwnerMotionEnabled&&request.SourceOwnerMotionVersion==SourceOwnerMotionProtocolVersion;p.SourceOwnerMotionVersion=p.SourceOwnerMotionAccepted?SourceOwnerMotionProtocolVersion:0;
        Send(p,Op.AuthResult,new AuthResult{JingangSubSkillProfileSha256=_mobileOptions?.EnableJingangSubSkillProfile==true?MobileSubSkillProfile.Hash:null,RequestId=id,RuntimeMode=AuthenticationRuntimeMode,Success=true,GsLifeSkillJournalVersion=MobileGsLifeSkillJournalEnabled?1:0,SingleMapPlayerAccepted=_mobileOptions?.SingleMapPlayer,SourceWorldAccepted=p.SourceWorldAccepted,SourceFixedAccepted=p.SourceFixedAccepted,SourceOwnerMotionVersionAccepted=p.SourceOwnerMotionVersion,RegisteredTargetHealthDomain=RegisteredTargetsEnabled?MobileGsNpcHealthDomain:null,RegisteredSkillTargetsSha256=p.RegisteredTargetsAccepted?RegisteredSkillTargets.Sha256:null,ConfiguredEquipmentSha256=p.ConfiguredEquipmentSha256,ConfiguredCombatSha256=p.ConfiguredCombatSha256,ConfiguredSourceOffer=p.ConfiguredCombatSha256 is null?null:ConfiguredWeaponSourceRegistry.Shipping.Offer,SkillCostConfigurationSha256=p.SkillCostConfigurationSha256,PlayerRootCatalogVersion=MobileBladeRootCombatEnabled?MobileBladeRootCombatPolicy.CatalogVersion(_store.State):0,FemaleProfileAccepted=p.FemaleProfileAccepted,FemaleEquipmentAccepted=p.FemaleEquipmentAccepted,BladeActionDemoAccepted=p.TumoDemoAccepted&&!p.BladeRootCombatAccepted&&!p.BladeRootFieldAccepted&&!p.BladeRootEnduranceAccepted,BladeRootCombatAccepted=p.BladeRootCombatAccepted,BladeRootFieldAccepted=p.BladeRootFieldAccepted,BladeRootEnduranceAccepted=p.BladeRootEnduranceAccepted,BladeRootEnduranceCampAccepted=p.BladeRootEnduranceCampAccepted,BladeRootEnduranceCampVersion=p.BladeRootEnduranceCampAccepted?MobileBladeEnduranceCampContract.CatalogVersion:0,BladeRootObserverAccepted=p.BladeRootObserverAccepted,BladeRootObserverGloveGroupAccepted=p.BladeRootObserverGloveGroupAccepted,BladeRootObserverCompleteAccepted=p.BladeRootObserverCompleteAccepted,WuxiangObserverAcceptedVersion=p.WuxiangObserverAcceptedVersion,WuxiangObserverSha256=p.WuxiangObserverSha256,BladeRootEnemyCombatAccepted=p.BladeRootEnemyCombatAccepted,BladeRootEnemyChaseAccepted=p.BladeRootEnemyChaseAccepted,BladeRootBasicAttackAccepted=p.BladeRootBasicAttackAccepted,BladeRootBladeBasicAttackAccepted=p.BladeRootBladeBasicAttackAccepted,BladeRootGloveBasicAttackAccepted=p.BladeRootGloveBasicAttackAccepted,BladeRootStaffBasicAttackAccepted=p.BladeRootStaffBasicAttackAccepted,BladeRootMedicineAccepted=p.BladeRootMedicineAccepted,RootMedicineSelectedVersion=p.RootMedicineVersion>=2?p.RootMedicineVersion:0,RootWeaponSupplySha256=p.RootWeaponSupplySha256,ChanyuanPolicyId=p.ChanyuanAccepted?MobileChanyuanContract.PolicyId:null,ChanyuanVersion=p.ChanyuanAccepted?MobileChanyuanLearningContract.Version:0,ChanyuanSha256=p.ChanyuanAccepted?MobileChanyuanLearningContract.CapabilitySha256:null,MultiCornerPathAccepted=p.MultiCornerPathAccepted,TaskValueNotificationsAccepted=p.TaskValueNotificationsAccepted,ManualLevelUpAccepted=p.ManualLevelUpAccepted,Starter261Accepted=p.Starter261Accepted,FixedTaskAdapterAccepted=p.FixedTaskAdapter,TaskFlowVersionAccepted=p.TaskFlowVersionAccepted,TaskFlowCatalogIdentity=p.TaskFlowCatalogIdentity,TaskFlowExperienceDomain=p.TaskFlowExperienceDomain,TaskFlowNpcRoles=p.TaskFlowNpcRoles,TaskItemPolicyIdentity=p.TaskItemPolicyIdentity,TaskItemCapabilities=p.TaskItemCapabilities,TaskItemBindings=p.TaskItemBindings,TaskEquipmentEnabled=p.TaskEquipmentEnabled,TaskCashCapabilities=p.TaskCashCapabilities,CombatPracticeAccepted=p.CombatPracticeAccepted,CombatDensityAccepted=p.CombatDensityAccepted,CombatSecondAccepted=p.CombatSecondAccepted,CombatFieldAccepted=p.CombatFieldAccepted,CombatRetaliationAccepted=p.CombatRetaliationAccepted,CombatReviveAccepted=p.CombatReviveAccepted,CombatRemoteLifeAccepted=p.CombatRemoteLifeAccepted,CombatFuhuAccepted=p.CombatFuhuAccepted,CombatFuhuTimingAccepted=p.CombatFuhuTimingAccepted,CombatLuohanTimingAccepted=p.CombatLuohanTimingAccepted,CombatLuohanStopAccepted=p.CombatLuohanStopAccepted,CombatJiayeStopAccepted=p.CombatJiayeStopAccepted,CombatFuhuStopAccepted=p.CombatFuhuStopAccepted,RemoteCombatPreviewAccepted=p.RemoteCombatPreviewAccepted,RemoteCombatJiayePreviewAccepted=p.RemoteCombatJiayePreviewAccepted,RemoteCombatFuhuPreviewAccepted=p.RemoteCombatFuhuPreviewAccepted,CombatJiayeTimingAccepted=p.CombatJiayeTimingAccepted,CombatBasicAttackAccepted=p.CombatBasicAttackAccepted,GsNpcHealthAcceptedVersion=gsNpcHealthDecision.Version,GsNpcHealthDomainV2=gsNpcHealthDecision.Domain,ConfiguredPopulationDigest=MobileConfiguredPoolEnabled?MobileConfiguredSpawnCatalog.Digest:null,ConfiguredNonCombatNpcUids=_mobileConfiguredSpawns.Where(d=>d.Role==MobileConfiguredSpawnRole.NonCombatNpc).Select(d=>d.RuntimeUid).ToArray(),CombatWenshuAccepted=p.CombatWenshuAccepted,CombatWeituoAccepted=p.CombatWeituoAccepted,CombatDaxumiAccepted=p.CombatDaxumiAccepted,IronSpearAccepted=p.IronSpearAccepted,WeaponSupplyAcceptedVersion=p.WeaponSupplyAcceptedVersion,WeaponInstanceAccepted=p.WeaponInstanceAccepted,EquipmentCombatAccepted=p.EquipmentCombatAccepted,CombatMedicineAccepted=p.CombatMedicineAccepted,CombatHpMedicineAccepted=p.CombatHpMedicineAccepted,CombatMedicineShortcutAccepted=p.CombatMedicineShortcutAccepted,CombatHpMedicineShortcutAccepted=p.CombatHpMedicineShortcutAccepted,CombatWanderAccepted=p.CombatWanderAccepted,CombatDensityWanderAccepted=p.CombatDensityWanderAccepted,CombatFieldWanderAccepted=p.CombatFieldWanderAccepted,CombatChaseAccepted=p.CombatChaseAccepted,CombatDensityChaseAccepted=p.CombatDensityChaseAccepted,Username=user,Token=token,Characters=Characters(user)});
    }
    private void Resume(Peer p,ResumeRequest request,string id)
    {
        if(!SingleMapPlayerAuthentication(request.SingleMapPlayer)){AuthFailure(p,id,"single_map_player_capability_mismatch");return;}
        if(SingleMapPlayerEnabled?request.SourceWorld is not null:!SourceWorldAuthentication(request.SourceWorld)){AuthFailure(p,id,"source_world_capability_mismatch");return;}
        if(SingleMapPlayerEnabled?request.SourceFixed is not null:!SourceFixedAuthentication(request.SourceFixed)){AuthFailure(p,id,"source_fixed_capability_mismatch");return;}
        if(!ValidateSourceOwnerMotionVersion(request.SourceOwnerMotionVersion)){AuthFailure(p,id,"source_owner_motion_capability");return;}
        try{MobileSubSkillProfile.RequireHandshake(_mobileOptions?.EnableJingangSubSkillProfile==true,request.JingangSubSkillProfileSha256);}catch(InvalidDataException){AuthFailure(p,id,"sub_skill_profile_capability_mismatch");return;}
        if(request.RegisteredSkillTargetsSha256!=(RegisteredTargetsEnabled?RegisteredSkillTargets.Sha256:null)){AuthFailure(p,id,"registered_targets_capability_mismatch");return;}
        if(!ConfiguredWeaponAuthentication.TryEvaluate(request.ConfiguredEquipmentSha256,MobileBladeRootCombatEnabled&&(request.BladeRootCombat||request.BladeRootField||request.BladeRootEndurance),out var configuredDecision)){AuthFailure(p,id,"configured_equipment_capability_mismatch");return;}
        if(!ConfiguredWeaponCombatContract.TryEvaluate(request.ConfiguredCombatSha256,configuredDecision,MobileBladeRootCombatPolicy.CatalogVersion(_store.State),_configuredCombatAdmission is not null,out var configuredCombatDecision)){AuthFailure(p,id,"configured_combat_capability_mismatch");return;}
        if(!PreflightMobileTaskFlow(request.TaskFlowVersion,request.Starter261,request.ManualLevelUp,out var taskFlowDecision,out var taskFlowError)){AuthFailure(p,id,taskFlowError);return;}
        if(!PreflightFixedTaskAdapter(request.FixedTaskAdapter,request.TaskFlowVersion,out var fixedTaskDecision)){AuthFailure(p,id,"fixed_task_adapter_mismatch");return;}
        if(request.TumoDemo){AuthFailure(p,id,MobileBladeActionContract.LegacyReplacementError);return;}
        if(request.BladeActionDemo!=MobileBladeActionDemoEnabled||request.BladeRootCombat!=MobileBladeRootCombatSingleEnabled||request.BladeRootField!=MobileBladeRootFieldEnabled||request.BladeRootEndurance!=MobileBladeRootEnduranceEnabled){AuthFailure(p,id,"mobile_blade_action_capability_mismatch");return;}
        if(!MobileSkillCostDomains.MatchesAuthentication(MobileBladeRootCombatEnabled,request.PlayerRootCatalogVersion,request.SkillCostConfigurationSha256)){AuthFailure(p,id,"skill_cost_authentication_identity");return;}
        if(!MobileSkillCostDomains.AcceptsClientCatalog(MobileBladeRootCombatEnabled,MobileBladeRootCombatPolicy.CatalogVersion(_store.State),request.PlayerRootCatalogVersion)){AuthFailure(p,id,MobilePlayerRootExtensionContract.UpgradeError);return;}
        if(request.FemaleEquipment!=MobileFemaleEquipmentEnabled){AuthFailure(p,id,"mobile_female_equipment_capability_mismatch");return;}
        if(request.FemaleProfile!=MobileFemaleProfileEnabled){AuthFailure(p,id,"mobile_female_profile_capability_mismatch");return;}
        if(!MobileMultiCornerPathRequestAllowed(request.MultiCornerPath)){AuthFailure(p,id,"mobile_multicorner_path_capability_mismatch");return;}
        if(request.WeaponSupplyVersion is not(0 or MobileWeaponSupplyCatalog.Version)){AuthFailure(p,id,"mobile_weapon_supply_version");return;}
        if(request.Token is not{Length:>=20 and <=128}){AuthFailure(p,id,"invalid_session");return;}
        string hash=TokenHash(request.Token);
        if(!_tickets.TryGetValue(hash,out var ticket)||ticket.Expires<=Now){AuthFailure(p,id,"invalid_session");return;}
        var gsNpcHealthDecision=DecideMobileGsNpcHealth(request.GsNpcHealthVersion,request.CombatPractice,request.CombatBasicAttack);
        if(gsNpcHealthDecision.Error is {} gsHealthError){AuthFailure(p,id,gsHealthError);return;}
        if(!NegotiateRootMedicine(ticket.Account,request.RootMedicineMaxVersion,request.BladeRootMedicine,out int medicineVersion,out string medicineError)){AuthFailure(p,id,medicineError);return;}
        Unselect(p);if(ObserveUnpublishedRecovery())return;
        // A successful resume transfers this exact ticket, not every login for
        // its account. The host gate serializes retirement before new selection.
        foreach(var old in _peers.Values.Where(x=>x.Id!=p.Id&&x.TokenHash==hash).ToArray())
        {
            Unselect(old);if(ObserveUnpublishedRecovery())return;
            old.Account=null;old.SkillCostConfigurationSha256=null;old.TokenHash=null;old.ClearReplies();old.RetireSessionReplies();
            Result(old,Op.CharacterSelect,"",false,"session_replaced");
        }
        p.ClearReplies();p.RetireSessionReplies();p.Account=ticket.Account;p.TokenHash=hash;
        p.FemaleProfileAccepted=request.FemaleProfile&&MobileFemaleProfileEnabled;p.FemaleEquipmentAccepted=request.FemaleEquipment&&MobileFemaleEquipmentEnabled;
        p.BladeRootCombatAccepted=request.BladeRootCombat&&MobileBladeRootCombatSingleEnabled;
        p.BladeRootFieldAccepted=request.BladeRootField&&MobileBladeRootFieldEnabled;
        p.RegisteredTargetsAccepted=RegisteredTargetsEnabled;
        p.BladeRootEnduranceAccepted=request.BladeRootEndurance&&MobileBladeRootEnduranceEnabled;
        p.BladeRootEnduranceCampAccepted=!RegisteredTargetsEnabled&&p.BladeRootEnduranceAccepted&&request.BladeRootEnduranceCamp&&request.BladeRootEnduranceCampVersion==MobileBladeEnduranceCampContract.CatalogVersion;
        p.BladeRootObserverAccepted=request.BladeRootObserver&&(p.BladeRootCombatAccepted||p.BladeRootFieldAccepted||p.BladeRootEnduranceAccepted);
        p.BladeRootObserverGloveGroupAccepted=p.BladeRootObserverAccepted&&request.BladeRootObserverGloveGroup;
        p.BladeRootObserverCompleteAccepted=p.BladeRootObserverAccepted&&request.BladeRootObserverComplete;
        p.WuxiangObserverAcceptedVersion=p.BladeRootObserverAccepted&&MobileWuxiangObserverContract.IsCapability(request.WuxiangObserverVersion,request.WuxiangObserverSha256)?MobileWuxiangObserverContract.PolicyVersion:0;
        p.WuxiangObserverSha256=p.WuxiangObserverAcceptedVersion>0?MobileWuxiangObserverContract.CapabilitySha256:null;
        p.BladeRootEnemyCombatAccepted=p.BladeRootObserverAccepted&&request.BladeRootEnemyCombat;
        p.BladeRootEnemyChaseAccepted=p.BladeRootEnemyCombatAccepted&&request.BladeRootEnemyChase;
        p.BladeRootBasicAttackAccepted=p.BladeRootObserverAccepted&&request.BladeRootBasicAttack;
        p.BladeRootBladeBasicAttackAccepted=p.BladeRootBasicAttackAccepted&&request.BladeRootBladeBasicAttack;
        p.BladeRootGloveBasicAttackAccepted=p.BladeRootBasicAttackAccepted&&request.BladeRootGloveBasicAttack;
        p.BladeRootStaffBasicAttackAccepted=p.BladeRootBasicAttackAccepted&&request.BladeRootStaffBasicAttack;
        p.TumoDemoAccepted=request.BladeActionDemo&&MobileBladeActionDemoEnabled||p.BladeRootCombatAccepted||p.BladeRootFieldAccepted||p.BladeRootEnduranceAccepted;
        p.ChanyuanAccepted=MobileBladeRootCombatEnabled&&p.TumoDemoAccepted&&MobileChanyuanLearningContract.Capability(request.ChanyuanPolicyId,request.ChanyuanVersion,request.ChanyuanSha256);
        p.BladeRootMedicineAccepted=MobileBladeRootCombatEnabled&&p.TumoDemoAccepted&&request.BladeRootMedicine;
        p.ConfiguredEquipmentSha256=configuredDecision;p.ConfiguredCombatSha256=configuredCombatDecision;p.SkillCostConfigurationSha256=request.SkillCostConfigurationSha256;
        p.RootWeaponSupplySha256=MobileBladeRootCombatEnabled&&p.TumoDemoAccepted&&request.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256?MobileRootWeaponSupplyContract.Sha256:null;
        p.MultiCornerPathAccepted=request.MultiCornerPath&&MobileMultiCornerPathEnabled;
        p.TaskValueNotificationsAccepted=AcceptTaskValueNotifications(p,request.TaskValueNotifications);
        p.ManualLevelUpAccepted=AcceptMobileManualLevelUp(p,request.ManualLevelUp);
        p.Starter261Accepted=AcceptMobileStarter261(p,request.Starter261);
        CommitMobileTaskFlowDecision(p,taskFlowDecision);
        p.FixedTaskAdapter=fixedTaskDecision; p.FixedTaskMenu=null; p.FixedTaskState=null;
        p.CombatPracticeAccepted=AcceptMobileCombatPractice(p,request.CombatPractice);
        p.CombatDensityAccepted=request.CombatDensity&&p.CombatPracticeAccepted&&MobileCombatDensityEnabled;
        p.CombatSecondAccepted=request.CombatSecond&&p.CombatPracticeAccepted&&MobileCombatSecondEnabled;
        p.CombatFieldAccepted=request.CombatField&&p.CombatDensityAccepted&&MobileCombatFieldEnabled;
        p.CombatRetaliationAccepted=request.CombatRetaliation&&p.CombatPracticeAccepted&&MobileCombatRetaliationEnabled;
        p.CombatReviveAccepted=request.CombatRevive&&p.CombatRetaliationAccepted&&MobileCombatReviveEnabled;
        p.CombatRemoteLifeAccepted=request.CombatRemoteLife&&p.CombatReviveAccepted&&MobileCombatRemoteLifeEnabled;
        p.CombatFuhuAccepted=request.CombatFuhu&&p.CombatPracticeAccepted&&MobileCombatFuhuEnabled;
        p.CombatFuhuTimingAccepted=request.CombatFuhuTiming&&p.CombatFuhuAccepted&&MobileCombatFuhuTimingEnabled;
        p.CombatLuohanTimingAccepted=request.CombatLuohanTiming&&p.CombatPracticeAccepted&&MobileCombatLuohanTimingEnabled;
        p.CombatLuohanStopAccepted=request.CombatLuohanStop&&p.CombatLuohanTimingAccepted&&MobileCombatLuohanStopEnabled;
        p.CombatFuhuStopAccepted=request.CombatFuhuStop&&p.CombatFuhuTimingAccepted&&MobileCombatFuhuStopEnabled;
        p.RemoteCombatPreviewAccepted=request.RemoteCombatPreview&&p.CombatPracticeAccepted&&MobileRemoteCombatPreviewEnabled;
        p.RemoteCombatJiayePreviewAccepted=request.RemoteCombatJiayePreview&&p.RemoteCombatPreviewAccepted&&MobileRemoteCombatJiayePreviewEnabled;
        p.RemoteCombatFuhuPreviewAccepted=request.RemoteCombatFuhuPreview&&p.RemoteCombatPreviewAccepted&&MobileRemoteCombatFuhuPreviewEnabled;
        p.CombatJiayeTimingAccepted=request.CombatJiayeTiming&&p.CombatSecondAccepted&&MobileCombatJiayeTimingEnabled;
        p.CombatJiayeStopAccepted=request.CombatJiayeStop&&p.CombatJiayeTimingAccepted&&MobileCombatJiayeStopEnabled;p.CombatBasicAttackAccepted=MobileCombatBasicAttackEnabled&&p.CombatPracticeAccepted&&request.CombatBasicAttack;
        p.CombatWenshuAccepted=request.CombatWenshu&&p.CombatPracticeAccepted&&MobileCombatWenshuEnabled;
        p.CombatWeituoAccepted=request.CombatWeituo&&p.CombatPracticeAccepted&&MobileCombatWeituoEnabled;
        p.CombatDaxumiAccepted=request.CombatDaxumi&&p.CombatWeituoAccepted&&MobileCombatDaxumiEnabled;
        p.IronSpearAccepted=request.IronSpear&&p.Starter261Accepted&&p.CombatPracticeAccepted&&MobileIronSpearEnabled;
        p.WeaponSupplyAcceptedVersion=AcceptWeaponSupplyVersion(p,request.WeaponSupplyVersion);
        p.WeaponInstanceAccepted=request.WeaponInstance&&MobileWeaponInstanceEnabled&&MobileWeaponSupplyAdmitted(p);
        p.EquipmentCombatAccepted=request.EquipmentCombat&&MobileEquipmentCombatEnabled&&p.WeaponInstanceAccepted&&p.CombatPracticeAccepted;
        p.CombatMedicineAccepted=request.CombatMedicine&&p.CombatPracticeAccepted&&MobileCombatMedicineEnabled;
        p.CombatHpMedicineAccepted=request.CombatHpMedicine&&p.CombatMedicineAccepted&&MobileCombatHpMedicineEnabled;
        p.CombatMedicineShortcutAccepted=request.CombatMedicineShortcut&&p.CombatMedicineAccepted&&MobileCombatMedicineShortcutEnabled;
        p.CombatHpMedicineShortcutAccepted=request.CombatHpMedicineShortcut&&p.CombatHpMedicineAccepted&&p.CombatMedicineShortcutAccepted&&MobileCombatHpMedicineShortcutEnabled;
        p.CombatWanderAccepted=request.CombatWander&&p.CombatPracticeAccepted&&MobileCombatWanderEnabled;
        p.CombatDensityWanderAccepted=request.CombatDensityWander&&p.CombatWanderAccepted&&p.CombatDensityAccepted&&MobileCombatDensityWanderEnabled;
        p.CombatFieldWanderAccepted=request.CombatFieldWander&&p.CombatDensityWanderAccepted&&p.CombatFieldAccepted&&MobileCombatFieldWanderEnabled;
        p.CombatChaseAccepted=request.CombatChase&&p.CombatWanderAccepted&&p.CombatRetaliationAccepted&&MobileCombatChaseEnabled;
        p.CombatDensityChaseAccepted=request.CombatDensityChase&&p.CombatChaseAccepted&&p.CombatDensityWanderAccepted&&MobileCombatDensityChaseEnabled;
        p.RootMedicineVersion=medicineVersion;
        p.SourceWorldAccepted=request.SourceWorld;
        p.SourceFixedAccepted=request.SourceFixed;
        p.SourceOwnerMotionAccepted=SourceOwnerMotionEnabled&&request.SourceOwnerMotionVersion==SourceOwnerMotionProtocolVersion;p.SourceOwnerMotionVersion=p.SourceOwnerMotionAccepted?SourceOwnerMotionProtocolVersion:0;
        Send(p,Op.AuthResult,new AuthResult{JingangSubSkillProfileSha256=_mobileOptions?.EnableJingangSubSkillProfile==true?MobileSubSkillProfile.Hash:null,RequestId=id,RuntimeMode=AuthenticationRuntimeMode,Success=true,GsLifeSkillJournalVersion=MobileGsLifeSkillJournalEnabled?1:0,SingleMapPlayerAccepted=_mobileOptions?.SingleMapPlayer,SourceWorldAccepted=p.SourceWorldAccepted,SourceFixedAccepted=p.SourceFixedAccepted,SourceOwnerMotionVersionAccepted=p.SourceOwnerMotionVersion,RegisteredTargetHealthDomain=RegisteredTargetsEnabled?MobileGsNpcHealthDomain:null,RegisteredSkillTargetsSha256=p.RegisteredTargetsAccepted?RegisteredSkillTargets.Sha256:null,ConfiguredEquipmentSha256=p.ConfiguredEquipmentSha256,ConfiguredCombatSha256=p.ConfiguredCombatSha256,ConfiguredSourceOffer=p.ConfiguredCombatSha256 is null?null:ConfiguredWeaponSourceRegistry.Shipping.Offer,SkillCostConfigurationSha256=p.SkillCostConfigurationSha256,PlayerRootCatalogVersion=MobileBladeRootCombatEnabled?MobileBladeRootCombatPolicy.CatalogVersion(_store.State):0,FemaleProfileAccepted=p.FemaleProfileAccepted,FemaleEquipmentAccepted=p.FemaleEquipmentAccepted,BladeActionDemoAccepted=p.TumoDemoAccepted&&!p.BladeRootCombatAccepted&&!p.BladeRootFieldAccepted&&!p.BladeRootEnduranceAccepted,BladeRootCombatAccepted=p.BladeRootCombatAccepted,BladeRootFieldAccepted=p.BladeRootFieldAccepted,BladeRootEnduranceAccepted=p.BladeRootEnduranceAccepted,BladeRootEnduranceCampAccepted=p.BladeRootEnduranceCampAccepted,BladeRootEnduranceCampVersion=p.BladeRootEnduranceCampAccepted?MobileBladeEnduranceCampContract.CatalogVersion:0,BladeRootObserverAccepted=p.BladeRootObserverAccepted,BladeRootObserverGloveGroupAccepted=p.BladeRootObserverGloveGroupAccepted,BladeRootObserverCompleteAccepted=p.BladeRootObserverCompleteAccepted,WuxiangObserverAcceptedVersion=p.WuxiangObserverAcceptedVersion,WuxiangObserverSha256=p.WuxiangObserverSha256,BladeRootEnemyCombatAccepted=p.BladeRootEnemyCombatAccepted,BladeRootEnemyChaseAccepted=p.BladeRootEnemyChaseAccepted,BladeRootBasicAttackAccepted=p.BladeRootBasicAttackAccepted,BladeRootBladeBasicAttackAccepted=p.BladeRootBladeBasicAttackAccepted,BladeRootGloveBasicAttackAccepted=p.BladeRootGloveBasicAttackAccepted,BladeRootStaffBasicAttackAccepted=p.BladeRootStaffBasicAttackAccepted,BladeRootMedicineAccepted=p.BladeRootMedicineAccepted,RootMedicineSelectedVersion=p.RootMedicineVersion>=2?p.RootMedicineVersion:0,RootWeaponSupplySha256=p.RootWeaponSupplySha256,ChanyuanPolicyId=p.ChanyuanAccepted?MobileChanyuanContract.PolicyId:null,ChanyuanVersion=p.ChanyuanAccepted?MobileChanyuanLearningContract.Version:0,ChanyuanSha256=p.ChanyuanAccepted?MobileChanyuanLearningContract.CapabilitySha256:null,MultiCornerPathAccepted=p.MultiCornerPathAccepted,TaskValueNotificationsAccepted=p.TaskValueNotificationsAccepted,ManualLevelUpAccepted=p.ManualLevelUpAccepted,Starter261Accepted=p.Starter261Accepted,FixedTaskAdapterAccepted=p.FixedTaskAdapter,TaskFlowVersionAccepted=p.TaskFlowVersionAccepted,TaskFlowCatalogIdentity=p.TaskFlowCatalogIdentity,TaskFlowExperienceDomain=p.TaskFlowExperienceDomain,TaskFlowNpcRoles=p.TaskFlowNpcRoles,TaskItemPolicyIdentity=p.TaskItemPolicyIdentity,TaskItemCapabilities=p.TaskItemCapabilities,TaskItemBindings=p.TaskItemBindings,TaskEquipmentEnabled=p.TaskEquipmentEnabled,TaskCashCapabilities=p.TaskCashCapabilities,CombatPracticeAccepted=p.CombatPracticeAccepted,CombatDensityAccepted=p.CombatDensityAccepted,CombatSecondAccepted=p.CombatSecondAccepted,CombatFieldAccepted=p.CombatFieldAccepted,CombatRetaliationAccepted=p.CombatRetaliationAccepted,CombatReviveAccepted=p.CombatReviveAccepted,CombatRemoteLifeAccepted=p.CombatRemoteLifeAccepted,CombatFuhuAccepted=p.CombatFuhuAccepted,CombatFuhuTimingAccepted=p.CombatFuhuTimingAccepted,CombatLuohanTimingAccepted=p.CombatLuohanTimingAccepted,CombatLuohanStopAccepted=p.CombatLuohanStopAccepted,CombatJiayeStopAccepted=p.CombatJiayeStopAccepted,CombatFuhuStopAccepted=p.CombatFuhuStopAccepted,RemoteCombatPreviewAccepted=p.RemoteCombatPreviewAccepted,RemoteCombatJiayePreviewAccepted=p.RemoteCombatJiayePreviewAccepted,RemoteCombatFuhuPreviewAccepted=p.RemoteCombatFuhuPreviewAccepted,CombatJiayeTimingAccepted=p.CombatJiayeTimingAccepted,CombatBasicAttackAccepted=p.CombatBasicAttackAccepted,GsNpcHealthAcceptedVersion=gsNpcHealthDecision.Version,GsNpcHealthDomainV2=gsNpcHealthDecision.Domain,ConfiguredPopulationDigest=MobileConfiguredPoolEnabled?MobileConfiguredSpawnCatalog.Digest:null,ConfiguredNonCombatNpcUids=_mobileConfiguredSpawns.Where(d=>d.Role==MobileConfiguredSpawnRole.NonCombatNpc).Select(d=>d.RuntimeUid).ToArray(),CombatWenshuAccepted=p.CombatWenshuAccepted,CombatWeituoAccepted=p.CombatWeituoAccepted,CombatDaxumiAccepted=p.CombatDaxumiAccepted,IronSpearAccepted=p.IronSpearAccepted,WeaponSupplyAcceptedVersion=p.WeaponSupplyAcceptedVersion,WeaponInstanceAccepted=p.WeaponInstanceAccepted,EquipmentCombatAccepted=p.EquipmentCombatAccepted,CombatMedicineAccepted=p.CombatMedicineAccepted,CombatHpMedicineAccepted=p.CombatHpMedicineAccepted,CombatMedicineShortcutAccepted=p.CombatMedicineShortcutAccepted,CombatHpMedicineShortcutAccepted=p.CombatHpMedicineShortcutAccepted,CombatWanderAccepted=p.CombatWanderAccepted,CombatDensityWanderAccepted=p.CombatDensityWanderAccepted,CombatFieldWanderAccepted=p.CombatFieldWanderAccepted,CombatChaseAccepted=p.CombatChaseAccepted,CombatDensityChaseAccepted=p.CombatDensityChaseAccepted,Username=p.Account,Token=request.Token,Characters=Characters(p.Account)});
    }
    private void AuthFailure(Peer p,string id,string code)=>Send(p,Op.AuthResult,new AuthResult{JingangSubSkillProfileSha256=_mobileOptions?.EnableJingangSubSkillProfile==true?MobileSubSkillProfile.Hash:null,RequestId=id,RuntimeMode=AuthenticationRuntimeMode,Error=code});
    private static string TokenHash(string token)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    private List<CharacterSummary> Characters(string user)=>_store.State.Characters.Values.Where(c=>c.Account==user).OrderBy(c=>c.Id).Select(c=>
    {
        _store.State.AdventurePlayers.TryGetValue(c.Id,out var player);
        return new CharacterSummary{Id=c.Id,Name=c.Name,Level=_store.State.Gameplay.Actors[c.Id].Level,
            MapId=checked((uint)_store.State.Gameplay.Actors[c.Id].Map),Archetype=player is null?"sword":"adventure",
            AppearanceId=player?.AppearanceId??1011,Gender=player?.Gender??"male"};
    }).ToList();
    private void Select(Peer p,CharacterSelectRequest request,string id)
    {
        if(!_store.State.Characters.TryGetValue(request.CharacterId,out var c)||c.Account!=p.Account){Result(p,Op.CharacterSelect,id,false,"character_not_owned");return;}
        if(MobileIronSpearEnabled&&!p.IronSpearAccepted){Result(p,Op.CharacterSelect,id,false,"mobile_iron_spear_capability_required");return;}
        if(MobileWeaponInstanceEnabled&&!p.WeaponInstanceAccepted){Result(p,Op.CharacterSelect,id,false,"mobile_weapon_instance_capability_required");return;}
        if(MobileEquipmentCombatEnabled&&!p.EquipmentCombatAccepted){Result(p,Op.CharacterSelect,id,false,"mobile_equipment_combat_capability_required");return;}
        if(MobileWeaponSupplyEnabled&&p.WeaponSupplyAcceptedVersion!=MobileWeaponSupplyCatalog.Version){Result(p,Op.CharacterSelect,id,false,"mobile_weapon_supply_capability_required");return;}
        if(!MobileSelectionSupported(p,c.Id,out string selectionRejection)){Result(p,Op.CharacterSelect,id,false,selectionRejection);return;}
        Unselect(p);if(ObserveUnpublishedRecovery())return;p.ClearReplies();
        if(_selected.TryGetValue(c.Id,out long prior)&&_peers.TryGetValue(prior,out var old)){Unselect(old);if(ObserveUnpublishedRecovery())return;old.ClearReplies();Result(old,Op.CharacterSelect,"",false,"session_replaced");}
        p.WholeSelectionEpoch=checked(++_wholeSelectionEpoch);p.Character=c.Id;_selected[c.Id]=p.Id;
        if(_store.State.AdventurePlayers.GetValueOrDefault(c.Id)?.Position.Map==100&&(_activeSkills?.HasWholeProposalContext(c.Id)==true||_store.State.AdventurePlayers.GetValueOrDefault(c.Id)?.NoviceHunting?.Combat is not null||_store.State.AdventurePlayers.GetValueOrDefault(c.Id)?.OrdinaryPractice?.Rounds.Any(r=>r.SkillTimeline is not null)==true))
        {try{EnsureWholeHostContext(c.Id);}catch(IOException){_selected.Remove(c.Id);p.Character=null;Result(p,Op.CharacterSelect,id,false,"whole_proposal_save_pending");return;}}
        if(ObserveUnpublishedRecovery())return;
        // This optional capability restriction belongs ONLY to validated adventure
        // travel history. Legacy trusted/Wanted actors may independently own GS204.
        p.TravelMap=_store.State.AdventurePlayers.TryGetValue(c.Id,out var traveling)&&
            FactionTravel.FactionTravelPolicy.Away(traveling)?204:0;
        if(!p.MobileBootstrap&&_store.State.AdventurePlayers.ContainsKey(c.Id)){_adventureMovement!.Bind(c.Id,p.Id);BindTravelSelection(p,c.Id);}
        // Bind only after every selection prerequisite succeeds, and before
        // the first actor-bearing view. A failed preflight grants no capability.
        p.AuthorizeQuest283Publication(_tickets[p.TokenHash!]);
        if(p.MobileBootstrap)
        {
            try { BeginMobileSelection(p,c.Id); }
            catch(Exception ex) when(ex is IOException or InvalidDataException or InvalidOperationException)
            {
                _mobileLastFailure=ex.Message;p.ReportAdmission(ex);Unselect(p);Result(p,Op.CharacterSelect,id,false,"mobile_runtime_admission_failed");return;
            }
            Result(p,Op.CharacterSelect,id,true,"");SendMobileSelectionLoad(p);return;
        }
        Result(p,Op.CharacterSelect,id,true,"");
        State(p,"");PublishOrdinaryGrowthChanged(p);PublishOrdinaryCraftingChanged(p);PublishActiveSkillMutations();PublishAdventureWorlds();
    }
    private void Unselect(Peer p)
    {
        _ordinaryLoafDiscard?.Retire(p.Id,p.Character);
        RetireOrdinaryEarlyGas(p.Id,p.Character);
        _ordinaryRetaliation?.Retire(p.Id,p.Character);
        _ordinaryLethalTraining?.Retire(p.Id,p.Character);
        CommitMobilePracticeDeparture(p);
        CommitMobileBladeRootDeparture(p);
        RetireMobileSelection(p);
        p.SkillSync = null; p.WorldSyncSkillSession = null; p.WorldSyncScope = null;
        p.RevokeQuest283PublicationAuthority();
        if(ObserveUnpublishedRecovery()){DetachPeerForRecovery(p);return;}
        if(p.TravelTerminal){DetachTravelPeer(p);PublishAdventureWorlds();return;}
        _combatTest?.Invalidate(p.Id);
        _travelSelections.Remove(p.Id);
        _ordinaryStorage?.Invalidate(p.Id);
        _combatLessonContacts.Remove(p.Id);
        InvalidateStarterSessions(p);
        if(p.Character is uint id&&_selected.TryGetValue(id,out long owner)&&owner==p.Id)
        {
            var craftCaller=CraftCaller(p);if(craftCaller is not null)_ordinaryCrafting?.Interrupt(craftCaller);
            if(ObserveUnpublishedRecovery()){DetachPeerForRecovery(p);return;}
            _selected.Remove(id);p.Character=null;
            _ = StageHostWholeLifecycle(id,Jianxia2.BusinessHost.ActiveSkills.WholeLifecycleChange.Logout);
            if(ObserveUnpublishedRecovery()){DetachPeerForRecovery(p);return;}
            _npc.Detach(new(id,_store.State.Gameplay.Actors[id].Generation));
            if(ObserveUnpublishedRecovery()){DetachPeerForRecovery(p);return;}
            _wanted?.Detach(id);_wantedTurnIn?.Detach(id);_wantedLifecycle?.Detach(id);
            if(ObserveUnpublishedRecovery()){DetachPeerForRecovery(p);return;}
            _wantedWorld?.Detach(id);_wantedWarrant?.Detach(id);
            if(ObserveUnpublishedRecovery()){DetachPeerForRecovery(p);return;}
            _adventurePath?.Forget(id,p.Id);
            _adventureMovement?.Unbind(id,p.Id);
        }
        p.Character=null;p.TravelMap=0;PruneOrdinaryGrowthRetries();PublishAdventureWorlds();
    }
    private bool HasContactGrant(uint id)=>_store.State.Characters[id].AuthorizedBusinessNpcs.Contains(NpcLearningService.LiFengShou.Token.Key);
    private void State(Peer p,string id)=>Send(p,BusinessOp.State,ActorState(p.Character!.Value) with{RequestId=id});
    private BusinessActorState ActorState(uint cid)
    {
        var a=_npc.ActorSnapshot(new(cid,_store.State.Gameplay.Actors[cid].Generation));
        bool canContact=HasContactGrant(cid)&&a.Map==100&&a.X==1607&&a.Y==2970;
        return new BusinessActorState{Adventure=AdventureSummary(cid),PresentationStation=canContact?new(BusinessPresentationContract.StationId,BusinessPresentationContract.Version,BusinessPresentationContract.ConfigurationSha256):null,CharacterId=cid,Generation=a.Generation,Name=_store.State.Characters[cid].Name,InitializationProvenance=_store.State.Characters[cid].ProvenanceKind,Level=a.Level,GsMap=a.Map,MapName=_worlds.Snapshot().SingleOrDefault(w=>w.Map==a.Map)?.Stem.Split('\\').Last()??"待证地图",X=a.X,Y=a.Y,Revision=a.Revision,Cash=a.Economy?.Cash,ForgetTask1941=a.Economy?.ForgetTask1941,Recipes=a.Economy?.Skill3Recipes,Skills=a.Skills.Values.Select(s=>new BusinessSkill(s.Id,s.Level,s.Maximum)).ToArray(),FightState=a.Travel?.FightState,PartyId=a.Travel?.PartyId,TravelKnown=a.Travel is not null,Saved=AllBusinessSaved,CanContactLiFengShou=canContact};
    }
    private void Events(Peer p,ActorToken actor,long after,string id)
    {
        var page=_npc.PlayerEvents(actor);if(after<0||after>page.Last){Result(p,BusinessOp.EventsRequest,id,false,"invalid_event_cursor");return;}
        var entries=page.Events.Where(e=>e.Sequence>after).Take(16).ToArray();foreach(var e in entries)Send(p,BusinessOp.Event,new Jianxia2.Shared.BusinessEvent{CharacterId=checked((uint)actor.Id),Sequence=e.Sequence,ChoiceCount=e.ChoicesBase64.Count,Kind=e.Kind,Text=NpcLearningService.Decode(e.TextBase64),SourceTextBase64=e.TextBase64,SkillId=e.SkillId,Value=e.Value,X=e.PositionX,Y=e.PositionY});
        bool more=entries.Length==16&&page.Events.Any(e=>e.Sequence>entries[^1].Sequence);long cursor=more?entries[^1].Sequence:page.Last;
        Send(p,BusinessOp.EventsPage,new BusinessEventsPage{CharacterId=checked((uint)actor.Id),RequestId=id,Cursor=cursor,More=more,RetainedHistoryGap=after<page.First-1});
    }
    private void BusinessReply(Peer p,ushort op,string id,LearningResult result)
    {
        BusinessDialogue? d=result.Dialogue is not{ } view?null:new(view.Session,view.Revision,NpcLearningService.Decode(view.TitleBase64),view.Options.Select(o=>new BusinessOption(o.Token,NpcLearningService.Decode(o.LabelBase64),o.Available,o.UnavailableReason)).ToArray());
        Send(p,BusinessOp.Result,new BusinessResult{CharacterId=p.Character!.Value,RequestId=id,RequestOpcode=op,ScriptSucceeded=result.ScriptSucceeded,Saved=result.Saved&&AllBusinessSaved,Code=result.Code,Dialogue=d});State(p,"");
    }
    private void Result(Peer p,ushort op,string id,bool success,string code)
    {
        if(!success&&code is not ("path_not_negotiated" or "path_context_mismatch" or "request_id_payload_conflict")&&PathClientOpcode(op)&&p.Character is uint character&&TryResetAdventurePath(p,character,code=="path_lease_expired"?code:"path_command_denied",id))return;
        if(!success&&op==CombatTestSkillRangeOp.Query){SendCombatTestSkillRangeFailure(p,id,"combat_test_range_request_rejected");return;}
        if(!success&&op==CombatTestSkillSyncOp.Query){SendCombatTestSkillFailure(p,id,code);return;}
        if(!success&&SendQuest283ActorFreeFailure(p,op,id,code))return;
        Send(p,Op.Result,new ActionResult{RequestId=id,RequestOpcode=op,Success=success,Error=code,ConfiguredEquipment=success&&op==Op.CharacterSelect?ConfiguredEquipmentSelectionView(p):null});
    }
    private static void Send<T>(Peer p,ushort op,T value)where T:Versioned
    {
        value=FitOptionalRootRanges(value);
        byte[] frame=FrameCodec.EncodeJson(op,value);
        if(p.Quest283PublicationFrames is{} pending)
        {
            // A committed283 publication contains at most Reply, Changed,
            // legacyStory, State and World. It is never an unbounded outbox.
            if(pending.Count>=8)throw new InvalidOperationException("quest283_publication_frame_budget");
            pending.Add(frame);
        }
        else p.Enqueue(frame,actorFree:value is Quest283Reply{Accepted:false,State:null} or FactionTravelReply{Accepted:false,State:null} or CombatTestReply{Accepted:false,State:null} or CombatTestSkillSyncReply{Accepted:false,CharacterId:0} or CombatTestSkillRangeReply{Accepted:false,CharacterId:0});
        p.Capture?.Add(frame);
    }
    private sealed record Cached(ushort Op,string Hash,byte[][] Frames,int Bytes);
    private sealed record OutboundFrame(byte[] Bytes,bool RecoverySafe,bool TravelSafe,object SelectionStamp,bool ActorBound,Ticket? ExactTicket,object SessionStamp,long SourceOrderSequence=0);
    private sealed partial class Peer(long id,Stream transport,IDisposable transportOwner,Func<bool> observeRecovery,Func<ushort,CancellationToken,Task> beforeWrite,Func<ushort,CancellationToken,Task> afterCheck,Func<long> utcNow,bool mobileBootstrap=false,bool sourceMovementBuffer=false)
    {
        internal readonly bool MobileBootstrap=mobileBootstrap;
        internal bool TaskValueNotificationsAccepted;
        internal bool ManualLevelUpAccepted;
        internal bool Starter261Accepted;
        internal bool CombatPracticeAccepted;
        internal bool CombatDensityAccepted;
        internal bool CombatSecondAccepted;
        internal bool CombatFieldAccepted;
        internal bool CombatRetaliationAccepted;
        internal bool CombatReviveAccepted;
        internal bool CombatRemoteLifeAccepted;
        internal bool CombatFuhuAccepted;
        internal bool CombatFuhuTimingAccepted;
        internal bool CombatLuohanTimingAccepted;
        internal bool CombatLuohanStopAccepted;
        internal bool CombatJiayeStopAccepted;
        internal bool CombatFuhuStopAccepted;
        internal bool RemoteCombatPreviewAccepted;
        internal bool RemoteCombatJiayePreviewAccepted;
        internal bool RemoteCombatFuhuPreviewAccepted;
        internal bool CombatJiayeTimingAccepted;
        internal bool CombatBasicAttackAccepted;
        internal bool CombatWenshuAccepted;
        internal bool CombatWeituoAccepted;internal bool CombatDaxumiAccepted;
        internal bool IronSpearAccepted;internal int WeaponSupplyAcceptedVersion;internal bool WeaponInstanceAccepted;internal bool EquipmentCombatAccepted;
        internal bool CombatMedicineAccepted;
        internal bool CombatHpMedicineAccepted;
        internal bool CombatMedicineShortcutAccepted;
        internal bool CombatHpMedicineShortcutAccepted;
        internal bool CombatWanderAccepted;
        internal bool CombatDensityWanderAccepted;
        internal bool CombatFieldWanderAccepted;
        internal bool FemaleProfileAccepted;internal bool FemaleEquipmentAccepted;
        internal bool TumoDemoAccepted;
        internal bool BladeRootCombatAccepted;
        internal bool BladeRootFieldAccepted;
        internal bool BladeRootEnduranceAccepted;
        internal bool BladeRootEnduranceCampAccepted;
        internal bool BladeRootObserverAccepted;
        internal bool BladeRootObserverGloveGroupAccepted;
        internal bool BladeRootObserverCompleteAccepted;
        internal int WuxiangObserverAcceptedVersion;
        internal string? WuxiangObserverSha256;
        internal bool WuxiangObserverAccepted=>MobileWuxiangObserverContract.IsCapability(WuxiangObserverAcceptedVersion,WuxiangObserverSha256);
        internal bool BladeRootEnemyCombatAccepted;
        internal bool BladeRootEnemyChaseAccepted;
        internal bool BladeRootBasicAttackAccepted;
        internal bool BladeRootBladeBasicAttackAccepted;
        internal bool BladeRootGloveBasicAttackAccepted;
        internal bool BladeRootStaffBasicAttackAccepted;
        internal bool BladeRootMedicineAccepted;
        internal int RootMedicineVersion;
        internal string? RootWeaponSupplySha256;
        internal bool MultiCornerPathAccepted;
        internal bool CombatChaseAccepted;
        internal bool CombatDensityChaseAccepted;
        internal long MedicineUseAttemptSequence;
        internal MobileSelection? MobileWorld;
        internal long WholeSelectionEpoch;
        internal string? WorldSyncSkillSession;
        internal CombatTestWorldScope? WorldSyncScope;
        internal global::Jianxia2.BusinessHost.CombatTest.CombatTestSkillStream? SkillSync;
        internal List<byte[]>? Quest283PublicationFrames;
        private sealed record Quest283SendAuthority(object SelectionStamp,Ticket Ticket);
        private object _sessionReplyStamp=new();
        internal void RetireSessionReplies(){lock(_sendGate)_sessionReplyStamp=new();}
        private object _quest283SelectionStamp=new();
        private Quest283SendAuthority? _quest283SendAuthority;
        internal void AuthorizeQuest283Publication(Ticket ticket)
        {
            lock(_sendGate){_quest283SendAuthority=new(_quest283SelectionStamp,ticket);}
        }
        internal void RevokeQuest283PublicationAuthority()
        {
            // Same synchronization point as starting a write; old game frames
            // retain their original selection identity and cannot be revived.
            lock(_sendGate){_quest283SelectionStamp=new();_quest283SendAuthority=null;}
        }
        private bool ConnectionOnlyReply(ushort op)=>(MobileBootstrap&&op==4)||op is Op.Result or Op.Pong or Op.AuthResult or Op.CharacterListResult
            or AdventureOp.CreationCatalog or AdventureOp.CreateResult;

        internal readonly long Id=id;internal readonly IDisposable TransportOwner=transportOwner;internal readonly Stream Stream=transport;internal readonly CancellationTokenSource Stop=new();
        private readonly TaskCompletionSource _close=new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Channel<OutboundFrame> _out=Channel.CreateBounded<OutboundFrame>(64);private int _queuedBytes,_cachedBytes,_recoveryMode;
        private readonly object _sendGate=new();
        private int _travelTerminal;
        internal int TravelMap;
        internal long TravelTerminalSince;
        internal bool TravelTerminal=>Volatile.Read(ref _travelTerminal)!=0;
        internal void EnterTravelTerminal()
        {
            lock(_sendGate)Volatile.Write(ref _travelTerminal,1);
            ClearReplies();Capture=null;
        }
        private static bool Map204OutboundAllowed(ushort op)=>op is Op.Result or Op.Pong or Op.AuthResult or Op.CharacterListResult or BusinessOp.State or
            AdventureOp.World or AdventureMovementOp.Reply or AdventureMovementOp.Changed or FactionTravelOp.Reply or FactionTravelOp.Changed or Quest283Op.Reply or Quest283Op.Changed or OrdinaryMapChatOp.Reply or OrdinaryMapChatOp.Line or OrdinaryBandagePocketDiscardOp.Reply or OrdinaryRetaliationOp.Reply or OrdinaryRetaliationOp.Changed or OrdinaryLethalTrainingOp.Reply or OrdinaryLethalTrainingOp.Changed or OrdinaryEarlyGasOp.Reply or OrdinaryLoafDiscardOp.Reply;
        internal bool RecoveryResponseSent;
        internal void EnterRecoveryMode()
        {
            // Serializes the fatal latch with the exact start of each socket write.
            // The writer never takes the host gate and never awaits under this gate.
            lock(_sendGate)Volatile.Write(ref _recoveryMode,1);
            ClearReplies();Capture?.Clear();
        }
        internal ulong MobileNpcRpcSequence;
        internal string? Account,TokenHash;internal uint? Character;internal long Window,AuthWindow;internal int Count,AuthAttempts;internal List<byte[]>? Capture;internal readonly Dictionary<string,Cached> Replies=[];
        // Dictionary enumeration is not FIFO after removals: a new entry can reuse
        // the oldest entry's storage slot and be evicted by the next request. Long
        // ordinary journeys saturate this cache, so keep explicit insertion order.
        private readonly LinkedList<string> _replyOrder = new();
        internal void ClearReplies(){Replies.Clear();_replyOrder.Clear();_cachedBytes=0;}
        internal void Cache(string id,ushort op,string hash,List<byte[]> frames)
        {
            int bytes=frames.Sum(f=>f.Length);if(id.Length==0||bytes>2*1024*1024)return;
            if(Replies.Remove(id,out var previous)){_cachedBytes-=previous.Bytes;_replyOrder.Remove(id);}
            while(Replies.Count>=128||_cachedBytes+bytes>2*1024*1024)
            {
                string oldest=_replyOrder.First!.Value;_replyOrder.RemoveFirst();
                _cachedBytes-=Replies[oldest].Bytes;Replies.Remove(oldest);
            }
            Replies.Add(id,new(op,hash,frames.ToArray(),bytes));_replyOrder.AddLast(id);_cachedBytes+=bytes;
        }
        private static bool KnownActorFreeRefusal(byte[] frame)
        {
            // Cache stores bytes, so recover only these explicit typed refusal
            // contracts on server-generated bytes, not untrusted network input.
            ushort opcode=System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2));
            return opcode switch
            {
                Quest283Op.Reply => WireJson.Decode<Quest283Reply>(frame.AsSpan(4)) is {Accepted:false,State:null},
                FactionTravelOp.Reply => WireJson.Decode<FactionTravelReply>(frame.AsSpan(4)) is {Accepted:false,State:null},
                CombatTestOp.Reply => WireJson.Decode<CombatTestReply>(frame.AsSpan(4)) is {Accepted:false,State:null},
                CombatTestSkillRangeOp.Reply => WireJson.Decode<CombatTestSkillRangeReply>(frame.AsSpan(4)) is {Accepted:false,CharacterId:0},
                CombatTestSkillSyncOp.Reply => WireJson.Decode<CombatTestSkillSyncReply>(frame.AsSpan(4)) is {Accepted:false,CharacterId:0},
                _ => false
            };
        }
        internal bool Enqueue(byte[] frame,bool recoverySafe=false,bool travelSafe=false,bool actorFree=false,New_SourceWalkEnvelope? source=null,bool chanyuanTyped=false,LieyangSlowWireProof? lieyangSlow=null)
        {
            if(Stop.IsCancellationRequested)return false;
            ushort outboundOpcode=System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2));
            bool typedChanyuan=chanyuanTyped&&AllowsChanyuanReply(frame);
            if(chanyuanTyped&&!typedChanyuan)return false;
            bool taskNotification=outboundOpcode==TaskValueNotificationCodec.Opcode;
            bool typedSourceOwner=SourceOwnerFrameAuthorized(frame);
            bool typedSourceRoster=ReferenceEquals(frame,sourceRosterAuthorizedFrame)&&SourceWorldAccepted is not null&&MobileWorld is{Ready:true}&&outboundOpcode is Jianxia2.Shared.SourceWorld.SourceWorldWire.RosterBegin or Jianxia2.Shared.SourceWorld.SourceWorldWire.RosterChunk or Jianxia2.Shared.SourceWorld.SourceWorldWire.RosterCommit;
            typedSourceRoster=typedSourceRoster||SourceFixedRosterFrameAuthorized(frame,outboundOpcode);
            bool typedShopPreview=FixedShopPreviewFrameAuthorized(frame,outboundOpcode);
            bool typedTextPreview=FixedTextPreviewFrameAuthorized(frame,outboundOpcode);
            // Distinct internal producer permissions never compose into a general outbound bypass.
            if(chanyuanTyped&&lieyangSlow is not null)return false;
            if(lieyangSlow is not null){if(source is not null)throw new InvalidOperationException("lieyang_slow_source_proof_forbidden");lieyangSlow.Validate(this,frame);}
            if(taskNotification&&(!MobileBootstrap||!TaskValueNotificationsAccepted||MobileWorld?.Runtime is null))return false;
            if(MobileBootstrap&&!taskNotification&&!typedChanyuan&&!typedSourceRoster&&!typedSourceOwner&&!typedShopPreview&&!typedTextPreview&&lieyangSlow is null&&!MobileOutboundAllowed(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)),MobileWorld?.SpeedEpoch>0,MobileWorld?.OwnerHpAdmission==true,MobileWorld is{Ready:true,CreatureKnown:true,OrdinaryCreatureAttributes:true},MobileWorld is{Ready:true,CreatureKnown:true,OrdinaryCreatureMotion:true},MobileWorld is{Ready:true,RemotePlayers:true},MobileWorld is{Ready:true,EquipmentPreview:true},MobileWorld is{Ready:true,NpcDialogueTest:true},ManualLevelUpAccepted&&MobileWorld is{Ready:true},Starter261Accepted&&MobileWorld is{Ready:true},CombatPracticeAccepted&&MobileWorld is{Ready:true},CombatReviveAccepted&&MobileWorld is{Ready:true},CombatMedicineAccepted&&MobileWorld is{Ready:true},CombatWanderAccepted&&MobileWorld is{Ready:true},CombatMedicineShortcutAccepted&&MobileWorld is{Ready:true},IronSpearAccepted&&MobileWorld is{Ready:true},CombatFuhuTimingAccepted&&MobileWorld is{Ready:true},CombatLuohanTimingAccepted&&MobileWorld is{Ready:true},CombatJiayeTimingAccepted&&MobileWorld is{Ready:true},CombatBasicAttackAccepted&&MobileWorld is{Ready:true},RemoteCombatPreviewAccepted&&MobileWorld is{Ready:true},(CombatLuohanStopAccepted||CombatJiayeStopAccepted||CombatFuhuStopAccepted)&&MobileWorld is{Ready:true},FemaleEquipmentAccepted&&MobileWorld is{Ready:true},TumoDemoAccepted&&MobileWorld is{Ready:true},(BladeRootCombatAccepted||BladeRootFieldAccepted||BladeRootEnduranceAccepted)&&MobileWorld is{Ready:true},BladeRootObserverAccepted&&MobileWorld is{Ready:true},BladeRootEnemyCombatAccepted&&MobileWorld is{Ready:true},BladeRootEnemyChaseAccepted&&MobileWorld is{Ready:true},BladeRootMedicineAccepted&&MobileWorld is{Ready:true},RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256&&MobileWorld is{Ready:true}))return false;
            bool knownActorFree=KnownActorFreeRefusal(frame);
            if(actorFree&&!knownActorFree)throw new InvalidOperationException("actor_free_contract_mismatch");
            actorFree=knownActorFree;
            // All producers/cache/path reach this boundary under the host gate.
            // Writer thread reads only a peer latch, never canonical game state.
            if(!recoverySafe&&observeRecovery())return false;
            if(Volatile.Read(ref _recoveryMode)!=0&&!recoverySafe)return false;
            if(TravelTerminal&&!travelSafe&&!recoverySafe)return false;
            if(TravelMap==204&&!recoverySafe&&!travelSafe&&!Map204OutboundAllowed(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))))return false;
            lock(_sendGate)
            {
                bool actorBound=!recoverySafe&&!actorFree&&!ConnectionOnlyReply(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)));
                var authority=_quest283SendAuthority;
                Ticket? exactTicket=authority is not null&&ReferenceEquals(authority.SelectionStamp,_quest283SelectionStamp)?authority.Ticket:null;
                // Missing authority is an actor-publication failure, never a
                // connection-only fallback. Capture the exact object now.
                if(actorBound&&exactTicket is null)return false;
                if(_sourceOrder is not null)
                    return EnqueueSourceOrdered(new(frame,recoverySafe,travelSafe,_quest283SelectionStamp,actorBound,exactTicket,_sessionReplyStamp),source);
                if(source is not null)throw new InvalidOperationException("source_order_disabled");
                if(Interlocked.Add(ref _queuedBytes,frame.Length)>1024*1024||!_out.Writer.TryWrite(new(frame,recoverySafe,travelSafe,_quest283SelectionStamp,actorBound,exactTicket,_sessionReplyStamp)))
                {Close(MobileCloseReason.OutboundCapacity);return false;}
                return true;
            }
        }
        // NEW ordered visible batch. The caller holds the Host gate and has
        // validated every source/recipient object. Reentrant Enqueue retains all
        // per-frame gates. This is queue ordering, never a socket transaction.
        internal bool EnqueueOrderedVisibleBatch(IReadOnlyList<byte[]> frames)
        {
            lock(_sendGate)
            {
                if(Stop.IsCancellationRequested)return false;
                long bytes=0;
                foreach(var frame in frames)
                {
                    if(frame is null||frame.Length<4)throw new ArgumentException("visible_batch_frame");
                    bytes+=frame.Length;
                }
                if(frames.Count is <1 or >64||(_sourceOrder is not null?!_sourceOrder.CanReserve(frames.Count,bytes):
                    !_out.Reader.CanCount||_out.Reader.Count+frames.Count>64||bytes+Volatile.Read(ref _queuedBytes)>1024*1024))
                {Close(MobileCloseReason.OutboundCapacity);return false;}
                foreach(var frame in frames)
                    if(!Enqueue(frame)){Close(MobileCloseReason.PeerClosed);return false;}
                return true;
            }
        }
        internal async Task WriteLoop(CancellationToken ct)
        {
            try
            {
                await foreach(var frame in _out.Reader.ReadAllAsync(ct))
                {
                    New_OrderedWrite? sourceWrite=null;bool sourceWriteSucceeded=false;
                    try
                    {
                        if(!await WaitSourceOrderAsync(frame,ct))continue;
                        await beforeWrite(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.Bytes.AsSpan(2)),ct);
                        if(Volatile.Read(ref _recoveryMode)!=0&&!frame.RecoverySafe||TravelTerminal&&!frame.TravelSafe&&!frame.RecoverySafe)continue;
                        await afterCheck(System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.Bytes.AsSpan(2)),ct);
                        ValueTask write;
                        lock(_sendGate)
                        {
                            if(_sourceOrder?.Closed==true)continue;
                            // The optimistic check above is NOT the send authority.
                            // Starting the write and entering recovery share this gate;
                            // once started, bytes are in flight and cannot be recalled.
                            if(_recoveryMode!=0&&!frame.RecoverySafe||_travelTerminal!=0&&!frame.TravelSafe&&!frame.RecoverySafe)continue;
                            // Native4 belongs to this socket's clock probe, not an account
                            // session. Resume may retire auth replies while this pong is
                            // queued; dropping it leaves the source no-retry probe pending.
                            bool connectionClock=MobileBootstrap&&System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.Bytes.AsSpan(2))==4;
                            if(!frame.RecoverySafe&&!frame.TravelSafe&&!connectionClock&&!ReferenceEquals(frame.SessionStamp,_sessionReplyStamp))continue;
                            Ticket? ticket=null;
                            if(frame.ActorBound)
                            {
                                var authority=_quest283SendAuthority;
                                if(!ReferenceEquals(frame.SelectionStamp,_quest283SelectionStamp)||frame.ExactTicket is null||
                                    authority is null||!ReferenceEquals(authority.SelectionStamp,frame.SelectionStamp)||
                                    !ReferenceEquals(authority.Ticket,frame.ExactTicket))continue;
                                ticket=frame.ExactTicket;
                            }
                            if(!frame.ActorBound){sourceWrite=BeginSourceOrder(frame);write=Stream.WriteAsync(frame.Bytes,ct);}
                            else lock(ticket!.PublicationGate)
                            {
                                // No Store/dictionary/host lock is touched here.
                                // Revocation and the exact write start serialize on
                                // the shared ticket, including other resumed peers.
                                if(ticket.Revoked||utcNow()>=ticket.Expires)
                                { _travelTerminal=1;Close(MobileCloseReason.TicketExpired);continue; }
                                sourceWrite=BeginSourceOrder(frame);write=Stream.WriteAsync(frame.Bytes,ct);
                            }
                        }
                        await write;sourceWriteSucceeded=true;
                    }
                    finally{CompleteSourceOrder(frame,sourceWrite,sourceWriteSucceeded);Interlocked.Add(ref _queuedBytes,-frame.Bytes.Length);}
                }
            }
            catch(Exception error)
            {
                RecordCloseReason(error is OperationCanceledException ? MobileCloseReason.PeerClosed :
                    error is IOException or SocketException or ObjectDisposedException ? MobileCloseReason.TransportFailure : MobileCloseReason.InternalException,error);
                throw;
            }
            finally
            {
                // A retired writer must retire its reader/socket too. Run otherwise
                // observes writer failure only after its independent read loop ends.
                // Signal the existing idempotent close loop; preserve the original fault.
                Close();
            }
        }
        // A capacity failure can be detected under the service mutex. Signal only;
        // all cancellation callbacks and socket shutdown run outside that mutex.
        internal bool IsClosing=>_close.Task.IsCompleted;
        private readonly MobilePeerDiagnostics _diagnostics = new();
        private MobilePeerPhase DiagnosticPhase => MobileWorld is {Ready:true}?MobilePeerPhase.Ready:
            MobileWorld is not null?MobilePeerPhase.Loading:Account is not null?MobilePeerPhase.Authenticated:MobilePeerPhase.Connected;
        internal void RecordCloseReason(MobileCloseReason reason,Exception? error=null)=>_diagnostics.Record(reason,DiagnosticPhase,error);
        internal void ReportClose()=>_diagnostics.ReportClose(Id,DiagnosticPhase,Console.Error);
        internal void ReportAdmission(Exception error)=>_diagnostics.ReportAdmission(Id,DiagnosticPhase,error,Console.Error);
        internal void Close(MobileCloseReason? reason=null){if(reason is {} value)RecordCloseReason(value);CloseSourceOrder();_close.TrySetResult();}
        internal async Task CloseLoop(){await _close.Task;try{Stop.Cancel();}finally{_out.Writer.TryComplete();TransportOwner.Dispose();}}
    }
    private readonly SemaphoreSlim _sharedDisposeGate=new(1,1);
    public async ValueTask DisposeAsync()
    {
        if(!UsesSharedFixedProfile){await DisposeCoreAsync();return;}
        await _sharedDisposeGate.WaitAsync();
        try{await DisposeCoreAsync();}finally{_sharedDisposeGate.Release();}
    }
    private async ValueTask DisposeCoreAsync()
    {
        Peer[] peers;lock(_gate){if(_disposed){if(UsesSharedFixedProfile)CloseSharedProfileResources();return;}_disposed=true;peers=_peers.Values.ToArray();foreach(var peer in peers)peer.RecordCloseReason(MobileCloseReason.ServiceStop);}
        List<ExceptionDispatchInfo> errors=[];
        try
        {
            try{_stop.Cancel();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
            try{_listener.Stop();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
            foreach(var p in peers)p.Close(MobileCloseReason.ServiceStop);
            // A failed accept loop does not excuse joining all active peers.
            // Preserve accept errors first, then every peer fault in task order.
            if(_accept is not null)try{await _accept;}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
            if(_lifecycleTick is not null)try{await _lifecycleTick;}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
            if(_mobileLoop is not null)try{await _mobileLoop;}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
            Task[] tasks;lock(_gate)tasks=_tasks.ToArray();Task joined=Task.WhenAll(tasks);
            try{await joined;}catch(Exception ex)
            {
                if(joined.Exception is { } aggregate)foreach(var fault in aggregate.Flatten().InnerExceptions)errors.Add(ExceptionDispatchInfo.Capture(fault));
                else errors.Add(ExceptionDispatchInfo.Capture(ex));
            }
        }
        finally
        {
            lock(_gate)
            {
                // Never replace an already durable proposal with stale live state
                // after a violated publication contract. Cold reload owns recovery.
                if(ObserveUnpublishedRecovery())errors.Add(ExceptionDispatchInfo.Capture(new InvalidOperationException("ordinary_unpublished_snapshot_shutdown")));
                else
                {
                    try{if(!RetryHostWholeProposals())errors.Add(ExceptionDispatchInfo.Capture(new IOException("active_shutdown_proposal_pending")));}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                    if(!ObserveUnpublishedRecovery())try{if(_activeSkills is not null&&!_activeSkills.Checkpoint())errors.Add(ExceptionDispatchInfo.Capture(new IOException("active_shutdown_checkpoint_pending")));}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                    if(!ObserveUnpublishedRecovery())try{if(_combatSkills is not null&&!_combatSkills.Checkpoint())errors.Add(ExceptionDispatchInfo.Capture(new IOException("combat_shutdown_checkpoint_pending")));}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                    if(_singleMapStartup is null&&!ObserveUnpublishedRecovery())try{if(!_npc.Checkpoint())errors.Add(ExceptionDispatchInfo.Capture(new IOException("shutdown_snapshot_failed")));}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                }
                if(_unpublishedRecoveryRequired&&!errors.Any(e=>e.SourceException.Message=="ordinary_unpublished_snapshot_shutdown"))
                    errors.Add(ExceptionDispatchInfo.Capture(new InvalidOperationException("ordinary_unpublished_snapshot_shutdown")));
                if(!UsesSharedFixedProfile)
                {
                try{_mobileSourceObservations?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_mobileOriginalTimeChain?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_wanted?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_wantedTurnIn?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_wantedWarrant?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_wantedLifecycle?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                }
                RevokeMobilePlayerConnectionsForShutdown();
                if(UsesSharedFixedProfile)
                {try{CloseSharedProfileResources();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}}
                else
                {
                try{if(_mobileOrdinaryMaps is not null)_mobileOrdinaryMaps.Dispose();else _mobileOrdinaryCreature?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{DisposeMobileTypedRegions();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{if(_mobilePortalRegistries.Count>0){foreach(var registry in _mobilePortalRegistries.Values)registry.Dispose();}else _mobileRegistry?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_mobilePortalPlayerPool?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_mobileNpcTalkSubsystemSwitch?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_mobileOriginalNpcRuntime?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_mobileTaskConfiguration?.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_npc.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_store.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_worlds.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                try{_stop.Dispose();}catch(Exception ex){errors.Add(ExceptionDispatchInfo.Capture(ex));}
                }
            }
        }
        if(errors.Count==1)errors[0].Throw();
        if(errors.Count>1)throw new AggregateException("business_shutdown_failures",errors.Select(e=>e.SourceException));
    }
}

