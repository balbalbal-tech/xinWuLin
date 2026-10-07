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
        string? Value(string key){int i=Array.IndexOf(args,key);return i<0?null:i+1<args.Length?args[i+1]:throw new ArgumentException("missing_option_value:"+key);}
        if(args.Contains("--help")){Console.WriteLine("Business profile: --business-data SOURCE/npc-learning --maps VERIFIED/maps_s.pak --data-dir NEW_SAVE [--port 9001] [--import-characters TRUSTED.json]. Optional source-dialogue audit: --wanted-source VERIFIED_ORIGINAL_ROOT --wanted-catalog VERIFIED_CATALOG; stopped import: --import-wanted TRUSTED.json --wanted-catalog VERIFIED_CATALOG. Optional bounded officer handoff: --wanted-turnin-data VERIFIED_WANTED_QUEST_ROOT; stopped import: --import-wanted-turnin TRUSTED.json --wanted-turnin-data VERIFIED_WANTED_QUEST_ROOT. Optional actual acceptance/cancel/expiry: --wanted-lifecycle-data VERIFIED_WANTED_QUEST_ROOT; stop-only player-state import: --import-wanted-lifecycle TRUSTED.json with --wanted-lifecycle-data and --maps. Optional NEW world combat: --wanted-combat-config VERSIONED.json --wanted-death-data VERIFIED_DEATH_SOURCES, together with --wanted-lifecycle-data. Stop-only explicit HP/experience import: --import-wanted-combat TRUSTED.json with --wanted-combat-config, --wanted-lifecycle-data and --maps. Optional source EXP accumulation: --wanted-experience-data VERIFIED_EXPERIENCE_SOURCES. Stop-only context import: --import-wanted-experience TRUSTED.json with --wanted-experience-data, --wanted-lifecycle-data and --maps. Optional source VIP item travel: --wanted-warrant-data VERIFIED_WARRANT_SOURCES with --wanted-lifecycle-data. Stop-only VIP task1300/1301 observation: --import-wanted-warrant-vip TRUSTED.json with --wanted-lifecycle-data and --maps; requires declared new-utc-unix-seconds-int32-v1 clock policy and existing idle lifecycle. Optional NEW manual downed recovery: --wanted-recovery requires world combat and lifecycle; captures only future successful safe-station acceptance, old checkpoints remain Unknown. Optional NEW manual86-to87 growth: --player-growth-data VERIFIED_GROWTH_SOURCES requires lifecycle, world combat and ordinary experience sources. Stop-only explicit potential/context/policy import: --import-player-growth TRUSTED.json; old unknown facts are never filled automatically. Growth preserves HP; original refresh parity is not claimed. Old profiles stay in their declared legacy mode; known source mode never auto-levels. Without that optional world capability lifecycle creates no NPC. Loopback only; original GS 3D coordinate equivalence remains unproven. Optional normal NEW player creation and walking: --adventure-navigation VERIFIED/quanzhou-navigation.json.gz; fresh level1 profiles are server-owned and explicitly provisional. Existing imported characters keep their original mode. Main-story/skill completion is not implied. Optional source-pinned starter261-263: --starter-story-data VERIFIED_STARTER_RESOURCES requires --adventure-navigation. The original IsNewTaskSystemOpen is Unknown by default; --enable-starter-story explicitly opts into the NEW finite enabled policy. Task264 remains unavailable unless --city-tour-data VERIFIED_CITY_RESOURCES explicitly enables the finite male264/266/268-272 continuation. Source bag stays unopened; Body/growth and273/274 are not implemented. No automatic acceptance or level-up.");return 0;}
        string save=Value("--data-dir")??throw new ArgumentException("explicit_data_directory_required");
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
        using var stop=new CancellationTokenSource();Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
        using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
        await using BusinessServer server=new(new(data,save,maps,port,Value("--wanted-source"),Value("--wanted-catalog"),Value("--wanted-turnin-data"),lifecycleRoot,combatConfig,deathRoot,experienceRoot,warrantRoot,args.Contains("--wanted-recovery"),growthRoot,Value("--adventure-navigation"),Value("--starter-story-data"),args.Contains("--enable-starter-story"),Value("--city-tour-data")));await server.StartAsync();Console.WriteLine($"business-ui listening 127.0.0.1:{server.Port}; real account/character ownership; GS 3D projection unavailable; local test credentials only");
        try{await await Task.WhenAny(Task.Delay(Timeout.Infinite,stop.Token),server.WaitForBackgroundExit());}catch(OperationCanceledException)when(stop.IsCancellationRequested){}return 0;
    }
}
