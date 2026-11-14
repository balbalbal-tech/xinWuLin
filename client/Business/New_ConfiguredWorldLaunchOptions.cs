using System.Globalization;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewConfiguredWorldClientOptions(string Configuration,string Population,string TokenFile,int Port,NewConfiguredWorldNavigationUse NavigationUse=NewConfiguredWorldNavigationUse.NativeOnly,string? NpcSource=null,string? QuestPolicy=null,bool CombatEnabled=false,string? CombatRegistry=null,bool GuideEnabled=false,bool SourceMotionEnabled=false,bool All31CombatEnabled=false,string? All31CombatRegistry=null,bool All31MotionEnabled=false,bool ManualLevelEnabled=false)
{
    public NewKillExperienceAgreement? KillExperience {get;init;}
    public NewDefault1267Agreement? Default1267 {get;init;}
    public string? SourceContracts {get;init;}
    // Internal rollout switch; normal BAT remains unchanged until end-to-end acceptance.
    public bool OrdinaryLobbyEnabled { get; init; }
    public bool PreparedStrikeEnabled { get; init; }
    public bool ObservedPreparedStrikeEnabled { get; init; }
    public const string ObservedPreparedStrikeOption="--configured-world-observed-prepared-strike";
    public bool StagedNativeMapPreparationEnabled { get; init; }
    public const string StagedNativeMapPreparationOption="--new-staged-native-map";
    public bool BackgroundNativeMapPreparationEnabled { get; init; }
    public const string BackgroundNativeMapPreparationOption="--new-background-native-map";
    public bool BackgroundNativeMapPreparationModeAllowed=>KillExperience is null&&Default1267 is null&&OrdinaryLobbyEnabled&&ManualLevelEnabled&&All31CombatEnabled&&!FieldAiEnabled&&!PlayerHealthEnabled&&!CombatEnabled&&GenericDeployment is null&&SourceContracts is null;
    public bool TravelResultEnabled { get; init; }
    public bool OrdinaryWarningEnabled { get; init; }
    public const string OrdinaryWarningOption="--new-ordinary-warning";
    public string? DirectoryTokenFile { get; init; }
    public const string OrdinaryLobbyOption=NewOrdinaryCharacterDirectoryLaunch.Option;
    public const string DirectoryTokenFileOption=NewOrdinaryCharacterDirectoryLaunch.TokenFileOption;
    public bool InventoryReadEnabled { get; init; }
    public string? KillSource { get; init; }
    public bool KillTaskEnabled=>GenericDeployment is not null&&GenericTalkMode==NewConfiguredKillTask.Mode;
    public string? GenericDeployment { get; init; }
    public string? GenericDialogue { get; init; }
    public string? GenericTalkMode { get; init; }
    public bool TalkFamilyEnabled=>GenericDeployment is not null&&GenericTalkMode==NewConfiguredTalkFamily.Mode;
    public bool GenericTalkEnabled=>GenericDeployment is not null&&!TalkFamilyEnabled&&!KillTaskEnabled;
    public bool FieldAiEnabled { get; init; }
    public bool FieldAiV2Enabled { get; init; }
    public bool FieldAiV3Enabled { get; init; }
    public bool FieldAiV4Enabled { get; init; }
    public string? FieldAiPolicyFile { get; init; }
    public bool NpcStatusEnabled { get; init; }
    public bool PlayerHealthEnabled { get; init; }
    public bool WindupPresentationEnabled { get; init; }
    public bool WindupFeedbackEnabled { get; init; }
    public const string All31MotionOption="--configured-world-all31-source-motion";
    public const string All31MotionMode="NEW-all31-receipt-source-finished-v1";
    public const string SourceMotionOption="--configured-world-source-motion";
    public const string SourceMotionMode="new-server-receipt-source-v1";
    public static bool Requested(string[] args)=>args.Any(a=>a.StartsWith("--configured-world",StringComparison.Ordinal));
    public static NewConfiguredWorldClientOptions Parse(string[] args)
    {
        var parsed=NewDefault1267LaunchIntent.Parse(args).Options;
        if(parsed.StagedNativeMapPreparationEnabled&&(!parsed.BackgroundNativeMapPreparationEnabled||!parsed.BackgroundNativeMapPreparationModeAllowed))throw new InvalidDataException("staged_native_map_requires_supported_background");
        if(parsed.BackgroundNativeMapPreparationEnabled&&!parsed.BackgroundNativeMapPreparationModeAllowed)throw new InvalidDataException("background_native_map_explicit_ordinary_required");
        return parsed;
    }
    internal static NewConfiguredWorldClientOptions ParseLegacy(string[] args)
    {
        int stagedFlags=args.Count(a=>a==StagedNativeMapPreparationOption);
        if(stagedFlags>1)throw new InvalidDataException("staged_native_map_duplicate_option");
        bool stagedNativeMap=stagedFlags==1;args=args.Where(a=>a!=StagedNativeMapPreparationOption).ToArray();
        int backgroundFlags=args.Count(a=>a==BackgroundNativeMapPreparationOption);
        if(backgroundFlags>1)throw new InvalidDataException("background_native_map_duplicate_option");
        bool backgroundNativeMap=backgroundFlags==1;
        args=args.Where(a=>a!=BackgroundNativeMapPreparationOption).ToArray();
        if(stagedNativeMap&&!backgroundNativeMap)throw new InvalidDataException("staged_native_map_requires_supported_background");
        int warningFlags=args.Count(a=>a==OrdinaryWarningOption);
        if(warningFlags>1)throw new InvalidDataException("ordinary_warning_duplicate_option");
        bool ordinaryWarning=warningFlags==1;
        args=args.Where(a=>a!=OrdinaryWarningOption).ToArray();
        var allowed=new HashSet<string>(StringComparer.Ordinal){NewKillExperienceLaunch.Option,NewConfiguredTravelResultProtocol.Option,ObservedPreparedStrikeOption,"--configured-world-prepared-strike",NewConfiguredMapSourceContracts.LaunchOption,NewFieldWindupPresentation.Option,NewFieldWindupFeedback.Option,OrdinaryLobbyOption,DirectoryTokenFileOption,NewConfiguredInventoryRead.Option,NewConfiguredKillTaskTransport.SourceOption,NewGenericTalk1204Protocol.ModeOption,NewGenericTalk1204Protocol.DeploymentOption,NewGenericTalk1204Protocol.DialogueOption,NewConfiguredFieldPresentationV2.PolicyOption,NewConfiguredPlayerHealthProtocol.ModeOption,NewNpcQuestStatusProtocol.Option,NewConfiguredFieldAiProtocol.ModeOption,NewConfiguredManualLevelProtocol.ModeOption,All31MotionOption,NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredAll31CombatProtocol.RegistryOption,SourceMotionOption,NewConfiguredGuide1203Protocol.ModeOption,NewConfiguredCombatProtocol.ModeOption,NewConfiguredCombatProtocol.RegistryOption,NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.PolicyOption,NewConfiguredWorldNavigationUseParser.Option,NewConfiguredNpcReadProtocol.SourceOption,"--configured-world-profile","--configured-world-config","--configured-world-population","--configured-world-token-file","--port"};
        var values=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
            if(!allowed.Contains(args[i])||i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||args[i+1].StartsWith("--",StringComparison.Ordinal)||!values.TryAdd(args[i],args[i+1]))throw new InvalidDataException("configured_world_client_option");
        string Required(string key)=>values.GetValueOrDefault(key)??throw new InvalidDataException("configured_world_client_required:"+key);
        if(Required("--configured-world-profile")!=NewConfiguredWorldContract.Profile)throw new InvalidDataException("configured_world_client_profile");
        bool lobby=values.ContainsKey(OrdinaryLobbyOption);
        string? directoryToken=values.GetValueOrDefault(DirectoryTokenFileOption);
        if(lobby?(directoryToken is null||!Path.IsPathFullyQualified(directoryToken)||values.ContainsKey("--configured-world-token-file")):directoryToken is not null)throw new InvalidDataException("ordinary_lobby_dedicated_token_required");
        string config=Required("--configured-world-config"),population=Required("--configured-world-population"),token=lobby?"":Required("--configured-world-token-file");
        if(!Path.IsPathFullyQualified(config)||!Path.IsPathFullyQualified(population)||!lobby&&!Path.IsPathFullyQualified(token))throw new InvalidDataException("configured_world_client_absolute");
        if(!int.TryParse(values.GetValueOrDefault("--port","9007"),NumberStyles.None,CultureInfo.InvariantCulture,out int port)||port is <1024 or >65535)throw new InvalidDataException("configured_world_client_port");
        string? sourceContracts=NewConfiguredMapSourceContracts.LaunchSelection(values);
        if(sourceContracts is not null&&ordinaryWarning)throw new InvalidDataException("map_source_contract_launch_native_only");
        bool execution=values.ContainsKey(NewConfiguredQuest1201Protocol.ModeOption)||values.ContainsKey(NewConfiguredQuest1201Protocol.PolicyOption);
        string? policy=null;
        if(execution){if(Required(NewConfiguredQuest1201Protocol.ModeOption)!=NewConfiguredQuest1201Protocol.Mode||!values.ContainsKey(NewConfiguredNpcReadProtocol.SourceOption))throw new InvalidDataException("quest1201_explicit_mode_source_required");policy=Required(NewConfiguredQuest1201Protocol.PolicyOption);if(!Path.IsPathFullyQualified(policy))throw new InvalidDataException("quest1201_policy_absolute");}
        bool combat=values.ContainsKey(NewConfiguredCombatProtocol.ModeOption)||values.ContainsKey(NewConfiguredCombatProtocol.RegistryOption);
        string? registry=null;
        if(combat){if(Required(NewConfiguredCombatProtocol.ModeOption)!=NewConfiguredCombatProtocol.Mode||!execution)throw new InvalidDataException("combat_explicit_quest_mode_required");registry=Required(NewConfiguredCombatProtocol.RegistryOption);if(!Path.IsPathFullyQualified(registry))throw new InvalidDataException("combat_registry_absolute");}
        bool all31=values.ContainsKey(NewConfiguredAll31CombatProtocol.ModeOption)||values.ContainsKey(NewConfiguredAll31CombatProtocol.RegistryOption);string? all31Registry=null;
        if(all31){if(combat||values.ContainsKey(NewConfiguredGuide1203Protocol.ModeOption)||!execution||Required(NewConfiguredAll31CombatProtocol.ModeOption)!=NewConfiguredAll31CombatProtocol.Mode)throw new InvalidDataException("all31_explicit_isolated_profile_required");all31Registry=Required(NewConfiguredAll31CombatProtocol.RegistryOption);if(!Path.IsPathFullyQualified(all31Registry))throw new InvalidDataException("all31_registry_absolute");}
        bool guide=values.ContainsKey(NewConfiguredGuide1203Protocol.ModeOption);if(guide&&(!combat||Required(NewConfiguredGuide1203Protocol.ModeOption)!=NewConfiguredGuide1203Protocol.Mode))throw new InvalidDataException("guide1203_explicit_new_test_mode_required");
        bool sourceMotion=values.ContainsKey(SourceMotionOption);
        if(sourceMotion&&(!combat||Required(SourceMotionOption)!=SourceMotionMode))throw new InvalidDataException("source_motion_explicit_combat_mode_required");
        bool all31Motion=values.ContainsKey(All31MotionOption);
        if(all31Motion&&(!all31||sourceMotion||Required(All31MotionOption)!=All31MotionMode))throw new InvalidDataException("all31_motion_explicit_isolated_mode_required");
        bool manual=values.ContainsKey(NewConfiguredManualLevelProtocol.ModeOption);
        if(manual&&(!all31||sourceMotion||Required(NewConfiguredManualLevelProtocol.ModeOption)!=NewConfiguredManualLevelProtocol.Mode))throw new InvalidDataException("manual_level_explicit_all31_schema5_mode_required");
        bool inventoryRead=values.ContainsKey(NewConfiguredInventoryRead.Option);
        if(inventoryRead&&(!manual||Required(NewConfiguredInventoryRead.Option)!=NewConfiguredInventoryRead.Mode))throw new InvalidDataException("inventory_read_explicit_manual_required");
        bool npcStatus=values.ContainsKey(NewNpcQuestStatusProtocol.Option);
        if(npcStatus&&(!manual||Required(NewNpcQuestStatusProtocol.Option)!=NewNpcQuestStatusProtocol.Profile))throw new InvalidDataException("npc_status_explicit_schema5_required");
        bool fieldAi=values.ContainsKey(NewConfiguredFieldAiProtocol.ModeOption);
        bool fieldV2=fieldAi&&Required(NewConfiguredFieldAiProtocol.ModeOption)==NewConfiguredFieldPresentationV2.Mode;
        bool fieldV3=fieldAi&&Required(NewConfiguredFieldAiProtocol.ModeOption)==NewConfiguredFieldPresentationV3.Mode;
        bool fieldV4=fieldAi&&Required(NewConfiguredFieldAiProtocol.ModeOption)==NewConfiguredMapScopedFieldPresentation.Mode;
        if(fieldAi&&(!manual||!all31||!fieldV2&&!fieldV3&&!fieldV4&&Required(NewConfiguredFieldAiProtocol.ModeOption)!=NewConfiguredFieldAiProtocol.Mode))throw new InvalidDataException("field_ai_explicit_manual_all31_mode_required");
        string? fieldPolicy=values.GetValueOrDefault(NewConfiguredFieldPresentationV2.PolicyOption);
        if((fieldV2||fieldV3||fieldV4)?(fieldPolicy is null||!Path.IsPathFullyQualified(fieldPolicy)):fieldPolicy is not null)throw new InvalidDataException("field_v2_explicit_absolute_policy_only");
        bool playerHealth=values.ContainsKey(NewConfiguredPlayerHealthProtocol.ModeOption);
        if(playerHealth&&(!fieldAi||Required(NewConfiguredPlayerHealthProtocol.ModeOption)!=(fieldV4?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode)))throw new InvalidDataException("player_health_explicit_field_mode_required");
        bool windupPresentation=values.ContainsKey(NewFieldWindupPresentation.Option);
        if(windupPresentation&&(!fieldV4||!playerHealth||Required(NewFieldWindupPresentation.Option)!=NewFieldWindupPresentation.Mode))throw new InvalidDataException("windup_presentation_explicit_v4_health_required");
        bool windupFeedback=values.ContainsKey(NewFieldWindupFeedback.Option);
        if(windupFeedback&&(!fieldV4||!playerHealth||Required(NewFieldWindupFeedback.Option)!=NewFieldWindupFeedback.Mode))throw new InvalidDataException("windup_feedback_explicit_v4_health_required");
        bool generic=values.ContainsKey(NewConfiguredKillTaskTransport.SourceOption)||values.ContainsKey(NewGenericTalk1204Protocol.ModeOption)||values.ContainsKey(NewGenericTalk1204Protocol.DeploymentOption)||values.ContainsKey(NewGenericTalk1204Protocol.DialogueOption);string? genericDeployment=null,genericDialogue=null,genericMode=null;
        if(generic){genericMode=Required(NewGenericTalk1204Protocol.ModeOption);if(!manual||fieldAi||playerHealth||genericMode is not (NewGenericTalk1204Protocol.Mode or NewConfiguredTalkFamily.Mode or NewConfiguredKillTask.Mode))throw new InvalidDataException("generic_explicit_manual_nonfield_mode");genericDeployment=Required(NewGenericTalk1204Protocol.DeploymentOption);genericDialogue=Required(NewGenericTalk1204Protocol.DialogueOption);if(!Path.IsPathFullyQualified(genericDeployment)||!Path.IsPathFullyQualified(genericDialogue))throw new InvalidDataException("generic1204_absolute_inputs");}
        string? killSource=values.GetValueOrDefault(NewConfiguredKillTaskTransport.SourceOption);
        if(genericMode==NewConfiguredKillTask.Mode){if(killSource is null||!Path.IsPathFullyQualified(killSource))throw new InvalidDataException("kill_task_absolute_source_required");}
        else if(killSource is not null)throw new InvalidDataException("kill_task_source_requires_explicit_mode");
        if(lobby&&(!manual||!all31||generic||Required(OrdinaryLobbyOption)!=NewOrdinaryCharacterLobbyProtocol.Mode))throw new InvalidDataException("ordinary_lobby_normal_all31_required");
        if(ordinaryWarning&&(!manual||!all31||fieldAi||generic||playerHealth))throw new InvalidDataException("ordinary_warning_normal_all31_required");
        if(backgroundNativeMap&&(!lobby||!manual||!all31||fieldAi||playerHealth||combat||generic||sourceContracts is not null))throw new InvalidDataException("background_native_map_explicit_ordinary_required");
        bool travelResult=values.TryGetValue(NewConfiguredTravelResultProtocol.Option,out var travelMode);
        if(travelResult&&(travelMode!=NewConfiguredTravelResultProtocol.Mode||!lobby||!manual||!all31||fieldAi||playerHealth||combat||generic||sourceContracts is not null))throw new InvalidDataException("travel_result_explicit_ordinary_required");
        bool preparedStrike=values.TryGetValue("--configured-world-prepared-strike",out var preparedMode);
        if(preparedStrike&&(preparedMode!=NewConfiguredPreparedStrikeProtocol.Mode||!lobby||!manual||!all31||fieldAi||playerHealth))throw new InvalidDataException("prepared_client_explicit_ordinary_mode");
        bool observedPreparedStrike=values.TryGetValue(ObservedPreparedStrikeOption,out var observedMode);
        if(observedPreparedStrike&&(preparedStrike||observedMode!=NewConfiguredObservedPreparedStrikeProtocol.Mode||!lobby||!manual||!all31||fieldAi||playerHealth||generic))throw new InvalidDataException("observed_prepared_client_explicit_ordinary_mode");
        bool killExperience=values.ContainsKey(NewKillExperienceLaunch.Option);
        if(killExperience&&(backgroundNativeMap||!lobby||!manual||!all31||fieldAi||generic||playerHealth||combat||sourceContracts is not null||preparedStrike||observedPreparedStrike||travelResult||ordinaryWarning||Required(NewKillExperienceLaunch.Option)!=NewKillExperienceLaunch.Mode))throw new InvalidDataException("kill_experience_explicit_isolated_fresh_directory_only");
        return new(config,population,token,port,NewConfiguredWorldNavigationUseParser.Parse(values.GetValueOrDefault(NewConfiguredWorldNavigationUseParser.Option)),values.TryGetValue(NewConfiguredNpcReadProtocol.SourceOption,out var source)?Path.IsPathFullyQualified(source)?source:throw new InvalidDataException("configured_npc_source_absolute"):null,policy,combat,registry,guide||all31,sourceMotion,all31,all31Registry,all31Motion,manual){StagedNativeMapPreparationEnabled=stagedNativeMap,BackgroundNativeMapPreparationEnabled=backgroundNativeMap,KillExperience=killExperience?NewKillExperienceAgreement.Current:null,TravelResultEnabled=travelResult,ObservedPreparedStrikeEnabled=observedPreparedStrike,PreparedStrikeEnabled=preparedStrike,SourceContracts=sourceContracts,WindupPresentationEnabled=windupPresentation,WindupFeedbackEnabled=windupFeedback,OrdinaryWarningEnabled=ordinaryWarning,DirectoryTokenFile=directoryToken,OrdinaryLobbyEnabled=lobby,InventoryReadEnabled=inventoryRead,KillSource=killSource,GenericTalkMode=genericMode,GenericDeployment=genericDeployment,GenericDialogue=genericDialogue,FieldAiEnabled=fieldAi,FieldAiV2Enabled=fieldV2,FieldAiV3Enabled=fieldV3,FieldAiV4Enabled=fieldV4,FieldAiPolicyFile=fieldPolicy,NpcStatusEnabled=npcStatus,PlayerHealthEnabled=playerHealth};
    }
}
