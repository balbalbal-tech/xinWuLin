using System.Globalization;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed record NewConfiguredWorldLaunch(string Configuration,string Assets,string Population,string Save,int Port,uint? StartMap,NewConfiguredWorldNavigationUse NavigationUse=NewConfiguredWorldNavigationUse.NativeOnly,string? NpcSource=null,string? QuestPolicy=null,string? CombatRegistry=null,bool GuideEnabled=false,string? All31Registry=null,bool ManualLevelEnabled=false) { public string? FieldAiConfiguration{get;init;} public bool NpcStatusEnabled{get;init;} public string? PlayerHealthConfiguration{get;init;} public string? PrototypeFieldConfiguration{get;init;} public string? FullRosterFieldConfiguration{get;init;} }
public static class NewConfiguredWorldEntry
{
    public const string FieldSaveOption="--configured-world-field-save-profile",FieldConfigurationOption="--configured-world-field-ai-config";
    public const string Flag="--configured-world-profile";
    public static bool Requested(string[] args)=>args.Any(a=>a.StartsWith("--configured-world",StringComparison.Ordinal));
    public static NewConfiguredWorldLaunch Parse(string[] args)
    {
        var allowed=new HashSet<string>(StringComparer.Ordinal){Flag,NewConfiguredPlayerHealthProtocol.ModeOption,NewConfiguredPlayerHealthProtocol.ConfigurationOption,FieldSaveOption,FieldConfigurationOption,NewConfiguredFieldPresentationV2.PolicyOption,NewNpcQuestStatusProtocol.Option,NewConfiguredFieldAiProtocol.ModeOption,NewConfiguredManualLevelProtocol.ModeOption,NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredAll31CombatProtocol.RegistryOption,NewConfiguredGuide1203Protocol.ModeOption,NewConfiguredCombatProtocol.ModeOption,NewConfiguredCombatProtocol.RegistryOption,NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.PolicyOption,NewConfiguredWorldNavigationUseParser.Option,NewConfiguredNpcReadProtocol.SourceOption,"--configured-world-config","--configured-world-assets","--configured-world-population","--configured-world-start-map","--data-dir","--port"};
        var options=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
        {
            if(!allowed.Contains(args[i])||i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||args[i+1].StartsWith("--",StringComparison.Ordinal)||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("configured_world_launch_option");
        }
        string Required(string key)=>options.GetValueOrDefault(key)??throw new ArgumentException("configured_world_required:"+key);
        if(Required(Flag)!=NewConfiguredWorldContract.Profile)throw new ArgumentException("configured_world_profile");
        string Absolute(string key){var v=Required(key);if(!Path.IsPathFullyQualified(v))throw new ArgumentException("configured_world_absolute:"+key);return Path.GetFullPath(v);}
        if(!int.TryParse(options.GetValueOrDefault("--port","9007"),NumberStyles.None,CultureInfo.InvariantCulture,out int port)||port is <1024 or >65535)throw new ArgumentException("configured_world_port");
        uint? map=null;if(options.TryGetValue("--configured-world-start-map",out var t)){if(!uint.TryParse(t,NumberStyles.None,CultureInfo.InvariantCulture,out uint m)||m==0)throw new ArgumentException("configured_world_start_map");map=m;}
        bool execution=options.ContainsKey(NewConfiguredQuest1201Protocol.ModeOption)||options.ContainsKey(NewConfiguredQuest1201Protocol.PolicyOption);
        if(execution&&(Required(NewConfiguredQuest1201Protocol.ModeOption)!=NewConfiguredQuest1201Protocol.Mode||!options.ContainsKey(NewConfiguredNpcReadProtocol.SourceOption)))throw new ArgumentException("quest1201_explicit_mode_source_required");
        bool combat=options.ContainsKey(NewConfiguredCombatProtocol.ModeOption)||options.ContainsKey(NewConfiguredCombatProtocol.RegistryOption);
        if(combat&&(!execution||Required(NewConfiguredCombatProtocol.ModeOption)!=NewConfiguredCombatProtocol.Mode||map is not null&&map!=1))throw new ArgumentException("combat1202_explicit_mode_map1");
        bool manual=options.ContainsKey(NewConfiguredManualLevelProtocol.ModeOption);
        bool all31=options.ContainsKey(NewConfiguredAll31CombatProtocol.ModeOption)||options.ContainsKey(NewConfiguredAll31CombatProtocol.RegistryOption);
        if(manual&&(!all31||Required(NewConfiguredManualLevelProtocol.ModeOption)!=NewConfiguredManualLevelProtocol.Mode))throw new ArgumentException("manual_level_explicit_all31_only");
        if(all31&&(!execution||combat||options.ContainsKey(NewConfiguredGuide1203Protocol.ModeOption)||Required(NewConfiguredAll31CombatProtocol.ModeOption)!=NewConfiguredAll31CombatProtocol.Mode))throw new ArgumentException("all31_explicit_isolated_mode");
        bool guide=options.ContainsKey(NewConfiguredGuide1203Protocol.ModeOption);
        if(guide&&(!combat||Required(NewConfiguredGuide1203Protocol.ModeOption)!=NewConfiguredGuide1203Protocol.Mode))throw new ArgumentException("guide1203_explicit_new_test_mode_required");
        bool npcStatus=options.ContainsKey(NewNpcQuestStatusProtocol.Option);
        if(npcStatus&&(!manual||Required(NewNpcQuestStatusProtocol.Option)!=NewNpcQuestStatusProtocol.Profile))throw new ArgumentException("npc_status_explicit_schema5_required");
        bool fullRoster=options.GetValueOrDefault(NewConfiguredFieldAiProtocol.ModeOption)==NewConfiguredFieldPresentationV3.Mode;
        bool prototype=!fullRoster&&(options.GetValueOrDefault(NewConfiguredFieldAiProtocol.ModeOption)==NewConfiguredFieldPresentationV2.Mode||options.ContainsKey(NewConfiguredFieldPresentationV2.PolicyOption));
        bool field=fullRoster||prototype||options.ContainsKey(FieldSaveOption)||options.ContainsKey(FieldConfigurationOption)||options.ContainsKey(NewConfiguredFieldAiProtocol.ModeOption);
        if(field&&(!manual||map!=3||Required(FieldSaveOption)!=(fullRoster?XinWuLin.All31Combat.PrototypeRuntimePolicy.FullRosterProfilePrefix.TrimEnd(':'):prototype?XinWuLin.All31Combat.PrototypeRuntimePolicy.ProfilePrefix.TrimEnd(':'):XinWuLin.All31ManualLevel.Persistence.FreshCombatQuestStore.FieldProfile)||Required(NewConfiguredFieldAiProtocol.ModeOption)!=(fullRoster?NewConfiguredFieldPresentationV3.Mode:prototype?NewConfiguredFieldPresentationV2.Mode:NewConfiguredFieldAiProtocol.Mode)||(prototype||fullRoster)&&options.ContainsKey(FieldConfigurationOption)))throw new ArgumentException("field_explicit_fresh_profile_manual_all31_map3_mode");
        bool playerHealth=options.ContainsKey(NewConfiguredPlayerHealthProtocol.ModeOption)||options.ContainsKey(NewConfiguredPlayerHealthProtocol.ConfigurationOption);
        if(playerHealth&&(!field||Required(NewConfiguredPlayerHealthProtocol.ModeOption)!=NewConfiguredPlayerHealthProtocol.Mode))throw new ArgumentException("player_health_explicit_field_mode_configuration_required");
        return new(Absolute("--configured-world-config"),Absolute("--configured-world-assets"),Absolute("--configured-world-population"),Absolute("--data-dir"),port,map,NewConfiguredWorldNavigationUseParser.Parse(options.GetValueOrDefault(NewConfiguredWorldNavigationUseParser.Option)),options.ContainsKey(NewConfiguredNpcReadProtocol.SourceOption)?Absolute(NewConfiguredNpcReadProtocol.SourceOption):null,execution?Absolute(NewConfiguredQuest1201Protocol.PolicyOption):null,combat?Absolute(NewConfiguredCombatProtocol.RegistryOption):null,guide,all31?Absolute(NewConfiguredAll31CombatProtocol.RegistryOption):null,manual){FieldAiConfiguration=field&&!prototype&&!fullRoster?Absolute(FieldConfigurationOption):null,PrototypeFieldConfiguration=prototype?Absolute(NewConfiguredFieldPresentationV2.PolicyOption):null,FullRosterFieldConfiguration=fullRoster?Absolute(NewConfiguredFieldPresentationV2.PolicyOption):null,NpcStatusEnabled=npcStatus,PlayerHealthConfiguration=playerHealth?Absolute(NewConfiguredPlayerHealthProtocol.ConfigurationOption):null};
    }
    public static async Task<int> RunAsync(string[] args)
    {
        var options=Parse(args); // Entire new profile admitted before touching any legacy store or GS initializer.
        if(NewConfiguredWorldAssets.RequiredPresentation(options.Assets) is string missingPresentation)throw new InvalidDataException(missingPresentation);
        var all=NewConfiguredWorldCatalog.Load(options.Configuration,Path.Combine(options.Assets,"assets","maps"),options.NavigationUse,semanticIdentity:options.All31Registry is not null);
        var availability=all.PlayableMaps.ToDictionary(m=>m.ClientMapId,m=>m.ExperimentalNavigation is null?NewConfiguredWorldAssets.Missing(m,options.Assets):NewConfiguredWorldRoadCandidateAssets.Missing(m,all.UnityRevision,options.Assets));
        // Report asset exclusions before the exact All31 scope guard can reject startup.
        foreach(var missing in availability.Where(x=>x.Value is not null).OrderBy(x=>x.Key))Console.WriteLine($"MAP_UNAVAILABLE id={missing.Key} resourceName={all.Find(missing.Key)!.ResourceName} reason={missing.Value}");
        var catalog=all.WithPlayableRestriction(availability.Where(p=>p.Value is null).Select(p=>p.Key).ToHashSet());
        if(catalog.PlayableMaps.Count==0)throw new InvalidDataException("configured_world_no_complete_map_assets");
        if(options.CombatRegistry is not null)catalog=catalog.WithPlayableRestriction(new HashSet<uint>{1});
        uint start=options.StartMap??(catalog.PlayableMaps.Any(m=>m.ClientMapId==25)?25u:catalog.PlayableMaps[0].ClientMapId);
        _=catalog.RequirePlayable(start);
        var population=NewConfiguredPopulationCatalog.Load(options.Population,semanticIdentity:options.All31Registry is not null);
        var npcSource=options.NpcSource is null?null:NewConfiguredNpcSourceCatalog.Load(options.NpcSource);
        if(npcSource is not null)foreach(var entity in population.AllEntities.Where(e=>e.IsNpc))npcSource.RequireEntity(entity);
        var originals=population.AllEntities.Where(e=>e.IsPortal)
            .Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
        var travel=new NewConfiguredWorldTravel(catalog,originals,includeNewWorldGuides:true);
        using var stop=new CancellationTokenSource();Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
        using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
        if(options.CombatRegistry is null&&options.NavigationUse!=NewConfiguredWorldNavigationUse.NativeOnly)
        {
            if(NewConfiguredWorldNavigationUseParser.RequiredRoadMapIds(options.NavigationUse).Any(id=>!catalog.PlayableMaps.Any(m=>m.ClientMapId==id)))throw new InvalidDataException("configured_world_road_test_assets_incomplete");
            Console.WriteLine("NEW SOURCE ROAD ISOLATED TEST: radius=0 point agent; NOT original NavMesh/radius/height/dynamic-obstacle recovery. Use a separate NEW save directory. Existing native29/ordinary/Blade saves are not migrated, deleted or reset.");
        }
        var fullRosterConfiguration=options.FullRosterFieldConfiguration is null?null:NewFieldV3Startup.LoadFile(options.FullRosterFieldConfiguration);
        var prototypeConfiguration=options.PrototypeFieldConfiguration is null?null:NewFieldPrototypeStartup.LoadFile(options.PrototypeFieldConfiguration);
        var fieldConfiguration=options.FieldAiConfiguration is null?null:NewFieldMonsterSkillConfiguration.LoadFile(options.FieldAiConfiguration);
        if(fieldConfiguration is not null&&!fieldConfiguration.Enabled)throw new InvalidDataException("field_configuration_explicit_enable_required_default_off");
        var playerHealthConfiguration=options.PlayerHealthConfiguration is null?null:NewFieldPlayerHealthConfiguration.LoadFile(options.PlayerHealthConfiguration);
        if(playerHealthConfiguration is not null&&!playerHealthConfiguration.Enabled)throw new InvalidDataException("player_health_configuration_explicit_enable_required_default_off");
        using INewConfiguredWorldPersistence save=options.ManualLevelEnabled?(fullRosterConfiguration is not null?new NewConfiguredManualLevelWorldSave(options.Save,catalog,start,options.QuestPolicy!,options.All31Registry!,population.IdentitySha256,npcSource!.IdentitySha256,fullRosterConfiguration):prototypeConfiguration is not null?new NewConfiguredManualLevelWorldSave(options.Save,catalog,start,options.QuestPolicy!,options.All31Registry!,population.IdentitySha256,npcSource!.IdentitySha256,prototypeConfiguration):new NewConfiguredManualLevelWorldSave(options.Save,catalog,start,options.QuestPolicy!,options.All31Registry!,population.IdentitySha256,npcSource!.IdentitySha256,fieldConfiguration is not null)):options.All31Registry is not null?new NewConfiguredAll31WorldSave(options.Save,catalog,start,options.QuestPolicy!,options.All31Registry,population.IdentitySha256,npcSource!.IdentitySha256):options.GuideEnabled?new NewConfiguredGuideWorldSave(options.Save,catalog,start,options.QuestPolicy!,options.CombatRegistry!,population.IdentitySha256,npcSource!.IdentitySha256):options.CombatRegistry is not null?new NewConfiguredCombatWorldSave(options.Save,catalog,start,options.QuestPolicy!,options.CombatRegistry!,population.IdentitySha256,npcSource!.IdentitySha256):options.QuestPolicy is null?new NewConfiguredNativePersistence(new NewConfiguredWorldSave(options.Save,catalog,start)):new NewConfiguredQuest1201Save(options.Save,catalog,start,options.QuestPolicy,population.IdentitySha256,npcSource!.IdentitySha256);
        if(fullRosterConfiguration is not null)Console.WriteLine("NEW FIELD V3: complete map3 164 source/health/pose identities; 156 explicitly configured NEW chase/strike candidates, 8 source no-attack stakes remain static/source-pose player targets. Independent policy-bound fresh save, source Respawn flags unchanged; no original GS AI/skill-level/damage formula claim. Optional session HP100/contact10 remains separate opt-in; no old-save migration.");
        if(prototypeConfiguration is not null)Console.WriteLine("NEW FIELD V2: explicit canonical configured prototype allowset, independent policy-bound fresh map3 save; full source roster/164-health identity preserved, runtime poses separate.1184 uses labeled NEW Wulai presentation fallback, not recovered original AI/skills. No default activation or old-save migration.");
        if(fieldConfiguration is not null){((NewConfiguredManualLevelWorldSave)save).ConfigureField(fieldConfiguration);Console.WriteLine("NEW FIELD TEST: separate fresh-only map3 save; 40 prototype1183 runtime chase/contact presentation; source spawn identity immutable; reconnect pose resets to spawn/no aggro; No original GS AI; player health remains off unless separately explicitly configured and mutually negotiated. Explicit mode/config required; default remains off.");}
        if(playerHealthConfiguration is not null){((NewConfiguredManualLevelWorldSave)save).ConfigurePlayerHealth(playerHealthConfiguration);Console.WriteLine("NEW SESSION PLAYER HEALTH: HP100/contact10; immediate current-contact damage, not an original formula or windup; death stops actions; explicit revive at map3 entry only after final ACK; reconnect full HP with no XP/item loss; no player-health save migration.");}
        if(options.ManualLevelEnabled)Console.WriteLine(NewConfiguredManualLevelProtocol.Notice);
        if(options.All31Registry is not null)Console.WriteLine("NEW ALL31 COMBAT: 6088 source-gated candidates, 9 readonly, 11 never respawn; map-local logical time pauses offline/inactive; stationary HP100 damage25 range1.5 cooldown750ms; source true respawn30s; explicit temporary Guide2, same aggregate rewards70+200+650; not original GS/AI/balance.");
        if(options.GuideEnabled)Console.WriteLine("NEW GUIDE1203 TEST REPLACEMENT: manual explicit Guide2 exploration confirmation, NOT original escort/combat/cutscene; 650 XP once; fresh schema2 save, no 1202 import. 临时NEW替代：不执行原陪同/战斗剧情，仅显式确认Guide2地点。");
        if(options.CombatRegistry is not null)Console.WriteLine("NEW COMBAT1202: map1 only, HP100 damage25 range1.5 cooldown750ms respawn30s; source1087 only; combined aggregate, fixed1201 XP70 +1202 XP200 once, no migration, not original balance.");
        if(options.QuestPolicy is not null&&options.CombatRegistry is null&&options.All31Registry is null)Console.WriteLine("NEW QUEST1201 EXECUTION: fresh-only single aggregate; XZ contact 1.5; fixed 70 XP once; NO original GS/Lua/probability/level-up; durability="+((NewConfiguredQuest1201Save)save).DurabilityContract+"; Windows is process-crash-only and Windows runtime NOT_RUN; no Windows power-loss claim.");
        Console.WriteLine($"NEW configured world: {all.Maps.Count} configured, {all.NativeNavigationCount} native-navigation, {catalog.PlayableMaps.Count} complete local asset bundles; start {save.Position.ClientMapId}. NOT original GS pairing. Old saves are never imported.");
        await NewConfiguredWorldHost.RunAsync(options.Port,catalog,population,travel,save,stop.Token,npcSource,options.NpcStatusEnabled);return save.IsFaulted ? 1 : 0;
    }
}
