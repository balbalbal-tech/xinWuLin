using System.Text.Json;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.PlayerGrowth;
namespace Jianxia2.BusinessHost;
public static class BusinessEntry
{
    public static async Task<int> RunAsync(string[] args)
    {
        if (SourceItems.NewRebindUnifiedHostLaunch.Requested(args)) return await SourceItems.NewRebindUnifiedHostLaunch.RunConsoleAsync(args);
        if (ConfiguredWorld.NewConfiguredWorldEntry.Requested(args)) return await ConfiguredWorld.NewConfiguredWorldEntry.RunAsync(args);
        string? Value(string key){int i=Array.IndexOf(args,key);return i<0?null:i+1<args.Length?args[i+1]:throw new ArgumentException("missing_option_value:"+key);}
        if(args.Contains("--help")){Console.WriteLine("NEW headgear --enable-headgear-focus-fresh defaults off and controls NEW male birth plus headgear read/equip/unequip entry, not a kill-switch. Already persisted birth policy and equipped location16 keep scoped +5 ATTACK INPUT after restart without this flag; old characters receive no grant. Source defense12/4 is metadata only, not incoming damage mitigation. Historical admission snapshots are never erased or replaced by null when changing this flag.");Console.WriteLine("Optional default-off NEW-GS105-source-display-v1: --mobile-bootstrap-profile NEW-GS105-source-display-v1 --mobile-source-world-config ABS_JSON [--mobile-source-world-contract-out ABS_NEW_JSON]; source-map DISPLAY VALIDATION ONLY, no damage/AI/drop/respawn. Requires verified source files, maps_s.pak, visual evidence, both navigation inputs, projection, independent save and matching client contract.");Console.WriteLine("Optional NEW registered-root targets: --mobile-registered-skill-targets true (Host and Godot client), absent/false off; isolated root-endurance only, source144/native540, GS3/24/27/107/110 primary only; no task-mode combination, ordinary health-v2, chase/AI or all26 registered-target support.");Console.WriteLine("Optional current task equipment/cash schema4: --mobile-task-flow-version 4 (Host and Godot client), default absent/0 off; requires explicit task-only equipment-crossmap, starter261, manual-level and starter source options. Old versions2/3, --mobile-task-flow-v2 and root/combat/registered combinations are rejected; fresh current saves only.");Console.WriteLine("Optional NEW configured equipment combat: --configured-equipment-combat-admission ABSOLUTE_JSON, only explicit root-endurance profile; default off, existing isolated save/account/character/source approval required; no automatic grant.");Console.WriteLine("Business profile: --business-data SOURCE/npc-learning --maps VERIFIED/maps_s.pak --data-dir NEW_SAVE [--port 9001] [--import-characters TRUSTED.json]. Optional NEW static Godot bootstrap: --mobile-bootstrap-profile godot-static-bootstrap-v1 --mobile-bootstrap-projection SOURCE_PROJECTION.json with --adventure-navigation and a separate absolute --data-dir; no gameplay feature flags or offline imports. Ordinary defaults are unchanged. Optional source-dialogue audit: --wanted-source VERIFIED_ORIGINAL_ROOT --wanted-catalog VERIFIED_CATALOG; stopped import: --import-wanted TRUSTED.json --wanted-catalog VERIFIED_CATALOG. Optional bounded officer handoff: --wanted-turnin-data VERIFIED_WANTED_QUEST_ROOT; stopped import: --import-wanted-turnin TRUSTED.json --wanted-turnin-data VERIFIED_WANTED_QUEST_ROOT. Optional actual acceptance/cancel/expiry: --wanted-lifecycle-data VERIFIED_WANTED_QUEST_ROOT; stop-only player-state import: --import-wanted-lifecycle TRUSTED.json with --wanted-lifecycle-data and --maps. Optional NEW world combat: --wanted-combat-config VERSIONED.json --wanted-death-data VERIFIED_DEATH_SOURCES, together with --wanted-lifecycle-data. Stop-only explicit HP/experience import: --import-wanted-combat TRUSTED.json with --wanted-combat-config, --wanted-lifecycle-data and --maps. Optional source EXP accumulation: --wanted-experience-data VERIFIED_EXPERIENCE_SOURCES. Stop-only context import: --import-wanted-experience TRUSTED.json with --wanted-experience-data, --wanted-lifecycle-data and --maps. Optional source VIP item travel: --wanted-warrant-data VERIFIED_WARRANT_SOURCES with --wanted-lifecycle-data. Stop-only VIP task1300/1301 observation: --import-wanted-warrant-vip TRUSTED.json with --wanted-lifecycle-data and --maps; requires declared new-utc-unix-seconds-int32-v1 clock policy and existing idle lifecycle. Optional NEW manual downed recovery: --wanted-recovery requires world combat and lifecycle; captures only future successful safe-station acceptance, old checkpoints remain Unknown. Optional NEW manual86-to87 growth: --player-growth-data VERIFIED_GROWTH_SOURCES requires lifecycle, world combat and ordinary experience sources. Stop-only explicit potential/context/policy import: --import-player-growth TRUSTED.json; old unknown facts are never filled automatically. Growth preserves HP; original refresh parity is not claimed. Old profiles stay in their declared legacy mode; known source mode never auto-levels. Without that optional world capability lifecycle creates no NPC. Loopback only; original GS 3D coordinate equivalence remains unproven. Optional normal NEW player creation and walking: --adventure-navigation VERIFIED/quanzhou-navigation.json.gz; fresh level1 profiles are server-owned and explicitly provisional. Existing imported characters keep their original mode. Main-story/skill completion is not implied. Optional task283 via explicit --enable-quest283 requires all starter/novice and Shaolin navigation sources; default off. Actual male completed282 subset only; new writes require real selected Ready/contact. Original 500 EXP is cumulative, no auto-level or skill grant. Optional source-pinned starter261-263: --starter-story-data VERIFIED_STARTER_RESOURCES requires --adventure-navigation. The original IsNewTaskSystemOpen is Unknown by default; --enable-starter-story explicitly opts into the NEW finite enabled policy. Tasks264/265 remain unavailable unless --city-tour-data VERIFIED_CITY_RESOURCES explicitly enables male264/266 and female265/267, converging at268-272; female creation uses its explicit v2 policy and verified cosmetic identity. Source bag stays unopened; Body/growth and274 are not implemented. Optional source274-278 via --starter-town-data VERIFIED_TOWN_RESOURCES requires training and explicit --starter-town-teacher-policy new-local-teacher-anti-enthrallment0-v1: NEW omitted7001/7002 ledger, ordinary-teacher3378 contact, exact dialogue/rewards and persistent owned solo teams. No Skill20 grant/charge or279+ storage. Native anti-enthrallment remains Unknown. Optional source273 via --starter-training-data VERIFIED_TRAINING_RESOURCES requires city tour: three NEW owned HP30 training targets, fixed10 attack every700ms, no killEXP/drops/incoming damage; source80EXP+500cash only at teacher turn-in. No automatic acceptance or level-up. Optional ordinary manual1-12 growth: --ordinary-growth-data VERIFIED_PLAYER_GROWTH_SOURCES --ordinary-growth-experience-data VERIFIED_EXPERIENCE_SOURCES with adventure navigation. Own normal profiles only; frozen HP, source EXP/potential, actual Lua low-level callback and NEW one-shot1000ms timer, no skill/quest unlock grants. Optional isolated GS1228 host QA: --combat-skills-data VERIFIED_COMBAT_RESOURCES --enable-isolated-combat-qa --combat-qa-seed UINT. This creates no teacher placement, faction or learned skill for ordinary actors; only explicit private QA profiles can exercise the finite service. Optional isolated active GS35 L1 primary: --enable-active-skill-qa --active-skill-qa-seed UINT, with adventure navigation. Explicit QA preparation only; original main-stage numeric/state rules plus named NEW timing/target policy; not full chain or normal acquisition.");return 0;}
        // Immutable profile selection and strict source preflight precede every offline import and save open.
        var mobile=MobileBootstrapLaunch.Parse(args);
        string save=Value("--data-dir")??throw new ArgumentException("explicit_data_directory_required");
        string? configuredCombatAdmission=Jianxia2.Shared.ConfiguredWeaponCombatLaunch.ServerAdmission(args,mobile?.EnableBladeRootEndurance==true);
        if(configuredCombatAdmission is not null)_=ConfiguredWeaponCombatAdmission.Prepare(configuredCombatAdmission,save);
        string? lifecycleRoot=Value("--wanted-lifecycle-data");
        string? combatConfig=Value("--wanted-combat-config"),deathRoot=Value("--wanted-death-data"),experienceRoot=Value("--wanted-experience-data"),warrantRoot=Value("--wanted-warrant-data"),growthRoot=Value("--player-growth-data");
        string[] importOptions=["--import-characters","--import-wanted","--import-wanted-turnin","--import-wanted-lifecycle","--import-wanted-combat","--import-wanted-experience","--import-wanted-warrant-vip","--import-player-growth"];
        bool importing=importOptions.Any(key=>Value(key) is not null);
        if(importOptions.Count(key=>Value(key) is not null)>1)throw new ArgumentException("choose_one_offline_import");
        using var importWorlds=importing&&lifecycleRoot is not null?TransferWorldCatalog.Load(Value("--maps")??throw new ArgumentException("explicit_maps_required_for_lifecycle_import"),WantedLifecycleWorlds.Resolve(lifecycleRoot)):null;
        BusinessStore OpenImportStore()=>new(save,importWorlds?.Snapshot().Select(w=>w.Map).ToHashSet());
        if(Value("--import-player-growth") is string growthImport)
        {
            if(lifecycleRoot is null)throw new ArgumentException("explicit_wanted_lifecycle_data_required");
            _=VerifiedPlayerGrowthEntry.Read(growthRoot??throw new ArgumentException("explicit_player_growth_data_required"));
            var catalog=OrdinaryExperienceCatalog.Load(experienceRoot??throw new ArgumentException("explicit_wanted_experience_data_required"));
            using BusinessStore store=OpenImportStore();
            var input=JsonSerializer.Deserialize<TrustedPlayerGrowthImport>(BoundedFile.Read(growthImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_player_growth_import");
            var ids=store.ImportPlayerGrowth(input,catalog);
            Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-explicit-player-growth",policy=PlayerGrowthPolicy.Contract}));return 0;
        }
        if(Value("--import-wanted-warrant-vip") is string warrantImport)
        {
            if(lifecycleRoot is null)throw new ArgumentException("explicit_wanted_lifecycle_data_required");
            using BusinessStore store=OpenImportStore();
            var input=JsonSerializer.Deserialize<TrustedWantedWarrantVipImport>(BoundedFile.Read(warrantImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_wanted_warrant_vip_import");
            var ids=store.ImportWantedWarrantVip(input);
            Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-warrant-vip-observation",clockPolicy=WantedWarrantService.ClockPolicyId}));return 0;
        }
        if(Value("--import-wanted-experience") is string experienceImport)
        {
            if(lifecycleRoot is null)throw new ArgumentException("explicit_wanted_lifecycle_data_required");
            var catalog=OrdinaryExperienceCatalog.Load(experienceRoot??throw new ArgumentException("explicit_wanted_experience_data_required"));
            using BusinessStore store=OpenImportStore();
            var input=JsonSerializer.Deserialize<TrustedWantedExperienceImport>(BoundedFile.Read(experienceImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_wanted_experience_import");
            var ids=store.ImportWantedExperience(input,catalog);
            Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-known-experience-context-import"}));return 0;
        }
        if(Value("--import-wanted-combat") is string combatImport)
        {
            if(lifecycleRoot is null)throw new ArgumentException("explicit_wanted_lifecycle_data_required");
            var profiles=WantedCombatProfiles.Load(combatConfig??throw new ArgumentException("explicit_wanted_combat_config_required"));
            using BusinessStore store=OpenImportStore();
            var input=JsonSerializer.Deserialize<TrustedWantedCombatImport>(BoundedFile.Read(combatImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_wanted_combat_import");
            var ids=store.ImportWantedCombat(input,profiles);
            Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-explicit-combat-player-import",kind=input.ProvenanceKind}));return 0;
        }
        if(Value("--import-wanted-lifecycle") is string lifecycleImport)
        {
            string root=lifecycleRoot??throw new ArgumentException("explicit_wanted_lifecycle_data_required");
            using BusinessStore store=OpenImportStore();var input=JsonSerializer.Deserialize<TrustedWantedLifecycleImport>(BoundedFile.Read(lifecycleImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_wanted_lifecycle_import");
            var ids=store.ImportWantedLifecycle(input,root);Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-wanted-player-state-import",kind=input.ProvenanceKind}));return 0;
        }
        if(Value("--import-wanted-turnin") is string turnInImport)
        {
            string root=Value("--wanted-turnin-data")??throw new ArgumentException("explicit_wanted_turnin_data_required");
            using BusinessStore store=OpenImportStore();var input=JsonSerializer.Deserialize<TrustedWantedTurnInImport>(BoundedFile.Read(turnInImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_wanted_turnin_import");
            var ids=store.ImportWantedTurnIn(input,root);Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-wanted-turnin-import",kind=input.ProvenanceKind}));return 0;
        }
        if(Value("--import-wanted") is string wantedImport)
        {
            string catalogRoot=Value("--wanted-catalog")??throw new ArgumentException("explicit_wanted_catalog_required");
            using BusinessStore store=OpenImportStore();var input=JsonSerializer.Deserialize<TrustedWantedImport>(BoundedFile.Read(wantedImport,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_wanted_import");
            var ids=store.ImportWanted(input,WantedKillerCatalog.Load(catalogRoot));Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-wanted-import",kind=input.ProvenanceKind}));return 0;
        }
        if(Value("--import-characters") is string import)
        {
            using BusinessStore store=OpenImportStore();var input=JsonSerializer.Deserialize<TrustedCharacterImport>(BoundedFile.Read(import,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_import");var ids=store.Import(input);Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-import",kind=input.ProvenanceKind}));return 0;
        }
        string data=Value("--business-data")??throw new ArgumentException("explicit_business_script_data_required"),maps=Value("--maps")??throw new ArgumentException("explicit_maps_required");int port=int.Parse(Value("--port")??"9001",System.Globalization.CultureInfo.InvariantCulture);
        // Root-only source preflight precedes profile markers; the constructor keeps its independent check.
        if(mobile is { } skillOptions&&(skillOptions.EnableBladeRootCombat||skillOptions.EnableBladeRootField||skillOptions.EnableBladeRootEndurance))RuntimeSkillCostSource.ValidateStartup();
        if(mobile?.SourceWorld is{} sourceStartup)
        {
            sourceStartup=sourceStartup.Revalidate(maps,mobile.MobileMapId==25?Value("--adventure-navigation")??throw new InvalidDataException("source_world_navigation_required"):mobile.MobileNavigationPath!);
            if(sourceStartup.FixedTaskContacts is not null&&(Value("--starter-story-data")!=sourceStartup.FixedTaskResourceRoot||Value("--ordinary-growth-data") is null||Value("--ordinary-growth-experience-data") is null))throw new InvalidDataException("fixed_task_entry_sources");
            BusinessServer.ValidateSourceFixedTaskInputs(sourceStartup,Value("--starter-story-data"),Value("--ordinary-growth-data"),Value("--ordinary-growth-experience-data"));
            if(mobile.SourceWorldContractOutputPath is{} contractOutput)sourceStartup.ExportPublicContract(contractOutput);
            MobileBootstrapLaunch.PrepareSourceWorldSave(save,sourceStartup);
        }
        else if(mobile is not null)MobileBootstrapLaunch.PrepareSaveDirectory(save,mobile.Audience,mobile.MobileMapId,mobile.EnableTumoDemo,mobile.EnableBladeActionDemo,mobile.EnableBladeRootCombat,mobile.EnableBladeRootField,mobile.EnableBladeRootEndurance,mobile.EnableQiongtuSurvivalCap,mobile.EnableWuchangKnockback);
        using var stop=new CancellationTokenSource();Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
        using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
        await using BusinessServer server=CreateServer(new(data,save,maps,port,Value("--wanted-source"),Value("--wanted-catalog"),Value("--wanted-turnin-data"),lifecycleRoot,combatConfig,deathRoot,experienceRoot,warrantRoot,args.Contains("--wanted-recovery"),growthRoot,Value("--adventure-navigation"),Value("--starter-story-data"),args.Contains("--enable-starter-story"),Value("--city-tour-data"),CombatSkillRoot:Value("--combat-skills-data"),CombatIsolatedQaEnabled:args.Contains("--enable-isolated-combat-qa"),CombatQaInitialSeed:Value("--combat-qa-seed") is string combatSeed?uint.Parse(combatSeed,System.Globalization.CultureInfo.InvariantCulture):null,ActiveSkillQaEnabled:args.Contains("--enable-active-skill-qa"),ActiveSkillQaInitialSeed:Value("--active-skill-qa-seed") is string activeSeed?uint.Parse(activeSeed,System.Globalization.CultureInfo.InvariantCulture):null,StarterTrainingRoot:Value("--starter-training-data"),StarterTownRoot:Value("--starter-town-data"),StarterTownTeacherGuardPolicy:Value("--starter-town-teacher-policy"),OrdinaryGrowthRoot:Value("--ordinary-growth-data"),OrdinaryGrowthExperienceRoot:Value("--ordinary-growth-experience-data"),NoviceHuntingRoot:Value("--novice-hunting-data"),OrdinaryCraftingRoot:Value("--ordinary-crafting-data"),OrdinaryStorageEnabled:args.Contains("--enable-ordinary-storage"),OrdinaryCombatEnabled:args.Contains("--enable-ordinary-combat"),AdventurePathEnabled:args.Contains("--enable-path-movement-qa"),FactionTravelEnabled:args.Contains("--enable-shaolin-travel"),ShaolinNavigationPath:Value("--shaolin-navigation"),Quest283Enabled:args.Contains("--enable-quest283"),CombatTestEnabled:args.Contains("--enable-combat-test"),CombatTestMapRoot:Value("--combat-test-map-data"),CombatTestItemRoot:Value("--combat-test-item-data"),CombatTestRulesPath:Value("--combat-test-rules"),MobileBootstrap:mobile,ConfiguredWeaponCombatAdmissionPath:configuredCombatAdmission,CombatTestSkillRangeEnabled:args.Contains("--enable-combat-test-skill-range-v1"),OrdinaryRestEnabled:args.Contains("--enable-ordinary-rest"),Quest293Enabled:args.Contains("--enable-quest293-fresh"),Quest294Enabled:args.Contains("--enable-quest294"),HeadgearFocusEnabled:args.Contains("--enable-headgear-focus-fresh"),Quest295Enabled:args.Contains("--enable-quest295")));await server.StartAsync();
        if(mobile is not null)Console.WriteLine($"mobile bootstrap: {mobile.Audience}; {(mobile.Audience is MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission or MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission?"NEW repeated clear-segment movement4/18 enabled; no automatic correction":mobile.Audience==MobileBootstrapAudience.GodotSingleHeroMetricAdmission?"NEW one-path metric movement4/18 enabled":"movement disabled; NEW managed idle admission only when explicitly opted in")}; Hero prototype is an unused diagnostic");
        Console.WriteLine($"business-ui listening 127.0.0.1:{server.Port}; real account/character ownership; GS 3D projection unavailable; local test credentials only");
        try{await await Task.WhenAny(Task.Delay(Timeout.Infinite,stop.Token),server.WaitForBackgroundExit());}catch(OperationCanceledException)when(stop.IsCancellationRequested){}return 0;
    }
    internal static BusinessServer CreateServer(BusinessServerOptions options,Action<BusinessServer.StartupScope>? beforeInitializeForTest=null)
    {
        if(options.MobileBootstrap?.SourceWorld?.FixedPopulation?.MembershipProfile is null)return new(options);
        var scope=BusinessServer.CreateUninitialized(options);
        try{beforeInitializeForTest?.Invoke(scope);return scope.Initialize();}
        catch(Exception initialization)
        {
            var failures=new List<Exception>{initialization};
            try{scope.RetryCleanup();}catch(Exception first)
            {
                failures.Add(first);
                try{scope.RetryCleanup();}catch(Exception second)
                {failures.Add(second);throw new BusinessServer.StartupCleanupFailure(scope,failures);}
            }
            if(failures.Count>1)throw new AggregateException("business_startup_cleanup_recovered",failures);
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(initialization).Throw();throw;
        }
    }

}

