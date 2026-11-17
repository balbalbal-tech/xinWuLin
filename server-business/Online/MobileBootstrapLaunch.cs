using System.Text.Json;
using Jianxia2.Shared;
using System.Text.Json.Serialization;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

/// <summary>NEW finite launch contract. It admits a static presentation only;
/// it does not change the GS map, wire profile, authority, or original source tables.</summary>
public static partial class MobileBootstrapLaunch
{
    public const string FemaleProfile="new-mobile-female-map25-v1";
    public const string FemaleEquipmentProfile=Jianxia2.Shared.MobileFemaleEquipmentCatalog.RuntimeMode;
    public const string FemaleEquipmentTwoPlayerProfile=MobileFemaleProfilePolicy.TwoPlayerEquipmentId;
    public const string Profile="godot-static-bootstrap-v1";
    public const string OrdinaryCreatureProfile=New_CanonicalCreatureState.Profile;
    public const string OrdinaryCreatureRepeatedProfile="new-mobile-ordinary-creature-repeated-v1";
    public const string NpcWalkDemoProfile="new-mobile-ordinary-creature-walk-demo-v1";
    public const string TwoPlayerCrossMapProfile="new-mobile-two-player-crossmap-v1";
    public const string EquipmentCrossMapProfile="new-mobile-two-player-equipment-crossmap-v1";
    public const string EquipmentPreviewProfile="new-mobile-two-player-equipment-preview-v1";
    public const string TwoPlayerProfile="new-mobile-two-player-repeated-v1";
    public const string CrossMapProfile="new-mobile-ordinary-creature-repeated-crossmap-v1";
    public const string RepeatedProfile="new-mobile-repeated-v1";
    public const string MetricProfile="new-mobile-metric-v1";
    public const string IdleProfile="godot-single-hero-idle-admission-v1";
    public const string ProjectionSchema="mobile-bootstrap-godot-source-projection-v1";
    public const string SaveSchema="mobile-bootstrap-separate-save-v1";
    public const string SaveMarker="mobile-bootstrap-save.json";
    public const string HeroPrototypePolicy="new-test-diagnostic-unused-by-godot-not-a-verified-unity-row-v1";
    public const string DisplaySourceSha256="84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e";
    public const string DisplaySourceUrl="https://github.com/balbalbal-tech/xinWuLin/blob/27cd15ba1adeef5496294d77d6510d0cea66aae7/tests/MobileBootstrapHost/projection/display-projection.json";
    public const string SpawnSourceUrl="https://github.com/balbalbal-tech/xinWuLin/blob/4478d39d2cbd7e628f10d76b64909dc1b8dceaa8/server/data/unity_npcs.json#L3488-L3641";
    public const string AvatarSourceUrl="https://github.com/balbalbal-tech/xinWuLin/blob/27cd15ba1adeef5496294d77d6510d0cea66aae7/client/Business/AdventureAvatarAssets.cs";
    private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,
        NumberHandling=JsonNumberHandling.Strict,PropertyNameCaseInsensitive=false,MaxDepth=12
    };

    /// <summary>Read-only preflight, called before imports, save mutation or socket startup.
    /// Absence of all mobile options preserves the existing ordinary CLI.</summary>
    public static MobileBootstrapOptions? Parse(string[] args)
    {
        if(args.Contains("--mobile-source-world-config")||args.Contains(Jianxia2.Shared.SourceWorld.SourceWorldWire.Profile))return ParseSourceWorld(args);
        int taskFlowVersion=MobileTaskFlowContract.ParseLaunchArguments(args);
        bool registeredTargets=RegisteredSkillTargetsLaunch.ParseArguments(args);
        bool Requested(string flag)=>args.Select((x,i)=>(x,i)).Any(p=>p.x==flag&&p.i+1<args.Length&&args[p.i+1]=="true");
        if(Requested("--mobile-equipment-combat")&&Requested("--mobile-combat-basic-attack"))throw new ArgumentException("mobile_equipment_combat_basic_attack_incompatible");
        if(!args.Any(a=>a.StartsWith("--mobile-bootstrap",StringComparison.Ordinal)||a is "--mobile-map" or "--mobile-navigation" or "--mobile-npc-stop-after-steps" or "--mobile-npc-face-owner-after-stop" or "--mobile-bounded-portal-lifetime" or "--mobile-npc-dialogue-test" or "--mobile-task-value-notifications" or "--mobile-original-npc-dialogue" or "--mobile-original-npc-realm" or "--mobile-manual-level-up" or "--mobile-starter-261" or "--mobile-task-experience-rules-version" or "--mobile-task-flow-version" or "--mobile-combat-practice" or "--mobile-combat-density" or "--mobile-combat-second" or "--mobile-combat-field" or "--mobile-combat-retaliation" or "--mobile-combat-revive" or "--mobile-combat-remote-life" or "--mobile-combat-fuhu" or "--mobile-combat-fuhu-timing" or "--mobile-combat-luohan-timing" or "--mobile-combat-luohan-stop" or "--mobile-combat-jiaye-stop" or "--mobile-combat-fuhu-stop" or "--mobile-remote-combat-preview" or "--mobile-remote-combat-jiaye-preview" or "--mobile-remote-combat-fuhu-preview" or "--mobile-combat-jiaye-timing" or "--mobile-combat-wenshu" or "--mobile-combat-weituo" or "--mobile-combat-daxumi" or "--mobile-iron-spear" or "--mobile-weapon-supply" or "--mobile-weapon-instance" or "--mobile-equipment-combat" or "--mobile-source-movement-buffer" or "--mobile-tumo-demo" or "--mobile-blade-action-demo" or "--mobile-blade-root-combat" or "--mobile-blade-root-field" or "--mobile-blade-root-endurance" or "--mobile-qiongtu-survival-cap" or "--mobile-wuchang-knockback" or "--mobile-multicorner-path" or "--mobile-source-loop" or "--mobile-jingang-subskill-profile" or "--mobile-registered-skill-targets" or "--mobile-gs-npc-health-v2" or "--mobile-combat-basic-attack" or "--mobile-combat-medicine" or "--mobile-combat-wander" or "--mobile-combat-density-wander" or "--mobile-combat-field-wander" or "--mobile-combat-hp-medicine" or "--mobile-combat-chase" or "--mobile-combat-density-chase" or "--mobile-medicine-shortcut" or "--mobile-hp-medicine-shortcut"))return null;
        string[] allowed=["--configured-equipment-combat-admission","--mobile-bootstrap-profile","--mobile-bootstrap-projection","--business-data","--maps","--data-dir","--adventure-navigation","--port","--mobile-map","--mobile-navigation","--mobile-npc-stop-after-steps","--mobile-npc-face-owner-after-stop","--mobile-bounded-portal-lifetime","--mobile-npc-dialogue-test","--mobile-task-value-notifications","--mobile-original-npc-dialogue","--mobile-original-npc-realm","--mobile-manual-level-up","--ordinary-growth-data","--ordinary-growth-experience-data","--mobile-starter-261","--mobile-task-experience-rules-version","--mobile-task-flow-version","--mobile-combat-practice","--mobile-combat-density","--mobile-combat-second","--mobile-combat-field","--mobile-combat-retaliation","--mobile-combat-revive","--mobile-combat-remote-life","--mobile-combat-fuhu","--mobile-combat-fuhu-timing","--mobile-combat-luohan-timing","--mobile-combat-luohan-stop","--mobile-combat-jiaye-stop","--mobile-combat-fuhu-stop","--mobile-remote-combat-preview","--mobile-remote-combat-jiaye-preview","--mobile-remote-combat-fuhu-preview","--mobile-combat-jiaye-timing","--mobile-combat-wenshu","--mobile-combat-weituo","--mobile-combat-daxumi","--mobile-iron-spear","--mobile-weapon-supply","--mobile-weapon-instance","--mobile-equipment-combat","--mobile-source-movement-buffer","--mobile-tumo-demo","--mobile-blade-action-demo","--mobile-blade-root-combat","--mobile-blade-root-field","--mobile-blade-root-endurance","--mobile-qiongtu-survival-cap","--mobile-wuchang-knockback","--mobile-multicorner-path","--mobile-source-loop","--mobile-jingang-subskill-profile","--mobile-registered-skill-targets","--mobile-gs-npc-health-v2","--mobile-combat-basic-attack","--mobile-combat-medicine","--mobile-combat-wander","--mobile-combat-density-wander","--mobile-combat-field-wander","--mobile-combat-hp-medicine","--mobile-combat-chase","--mobile-combat-density-chase","--mobile-medicine-shortcut","--mobile-hp-medicine-shortcut","--starter-story-data"];
        var values=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
        {
            string key=args[i];
            if(!allowed.Contains(key,StringComparer.Ordinal))throw new ArgumentException("mobile_bootstrap_incompatible_option:"+key);
            if(i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||args[i+1].StartsWith("--",StringComparison.Ordinal))
                throw new ArgumentException("missing_option_value:"+key);
            if(!values.TryAdd(key,args[i+1]))throw new ArgumentException("duplicate_option:"+key);
        }
        foreach(string key in allowed.Where(k=>k is not ("--configured-equipment-combat-admission" or "--port" or "--mobile-map" or "--mobile-navigation" or "--mobile-npc-stop-after-steps" or "--mobile-npc-face-owner-after-stop" or "--mobile-bounded-portal-lifetime" or "--mobile-npc-dialogue-test" or "--mobile-task-value-notifications" or "--mobile-original-npc-dialogue" or "--mobile-original-npc-realm" or "--mobile-manual-level-up" or "--ordinary-growth-data" or "--ordinary-growth-experience-data" or "--mobile-starter-261" or "--mobile-task-experience-rules-version" or "--mobile-task-flow-version" or "--mobile-combat-practice" or "--mobile-combat-density" or "--mobile-combat-second" or "--mobile-combat-field" or "--mobile-combat-retaliation" or "--mobile-combat-revive" or "--mobile-combat-remote-life" or "--mobile-combat-fuhu" or "--mobile-combat-fuhu-timing" or "--mobile-combat-luohan-timing" or "--mobile-combat-luohan-stop" or "--mobile-combat-jiaye-stop" or "--mobile-combat-fuhu-stop" or "--mobile-remote-combat-preview" or "--mobile-remote-combat-jiaye-preview" or "--mobile-remote-combat-fuhu-preview" or "--mobile-combat-jiaye-timing" or "--mobile-combat-wenshu" or "--mobile-combat-weituo" or "--mobile-combat-daxumi" or "--mobile-iron-spear" or "--mobile-weapon-supply" or "--mobile-weapon-instance" or "--mobile-equipment-combat" or "--mobile-source-movement-buffer" or "--mobile-tumo-demo" or "--mobile-blade-action-demo" or "--mobile-blade-root-combat" or "--mobile-blade-root-field" or "--mobile-blade-root-endurance" or "--mobile-qiongtu-survival-cap" or "--mobile-wuchang-knockback" or "--mobile-multicorner-path" or "--mobile-source-loop" or "--mobile-jingang-subskill-profile" or "--mobile-registered-skill-targets" or "--mobile-gs-npc-health-v2" or "--mobile-combat-basic-attack" or "--mobile-combat-medicine" or "--mobile-combat-wander" or "--mobile-combat-density-wander" or "--mobile-combat-field-wander" or "--mobile-combat-hp-medicine" or "--mobile-combat-chase" or "--mobile-combat-density-chase" or "--mobile-medicine-shortcut" or "--mobile-hp-medicine-shortcut" or "--starter-story-data")))
            if(!values.ContainsKey(key))throw new ArgumentException("mobile_bootstrap_required_option:"+key);
        if(values["--mobile-bootstrap-profile"] is not (FemaleEquipmentTwoPlayerProfile or FemaleEquipmentProfile or FemaleProfile or EquipmentCrossMapProfile or EquipmentPreviewProfile or Profile or IdleProfile or MetricProfile or RepeatedProfile or OrdinaryCreatureProfile or OrdinaryCreatureRepeatedProfile or CrossMapProfile or NpcWalkDemoProfile or TwoPlayerProfile or TwoPlayerCrossMapProfile))throw new ArgumentException("mobile_bootstrap_unknown_profile");
        if(values.TryGetValue("--port",out string? port)&&(!int.TryParse(port,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int parsed)||parsed is <0 or >65535))
            throw new ArgumentException("mobile_bootstrap_invalid_port");
        uint map=values.TryGetValue("--mobile-map",out var selectedMap)?selectedMap switch {"25"=>25u,"8"=>8u,_=>throw new ArgumentException("mobile_map_unsupported")}:25u;
        _=MobileMapDefinition.Resolve(map);
        int? stopSteps=null;
        if(values.TryGetValue("--mobile-npc-stop-after-steps",out var stopText))
        {
            if(stopText!="2" || values["--mobile-bootstrap-profile"]!=NpcWalkDemoProfile || map!=25)throw new ArgumentException("mobile_npc_stop_requires_walk_demo_steps2");
            stopSteps=2;
        }
        bool faceOwner=values.TryGetValue("--mobile-npc-face-owner-after-stop",out var faceText);
        if(faceOwner&&(faceText!="true"||stopSteps!=2))throw new ArgumentException("mobile_npc_face_requires_walk_demo_stop2");
        bool boundedLifetime=false;
        if(values.TryGetValue("--mobile-bounded-portal-lifetime",out var boundedText))
        {
            if(values["--mobile-bootstrap-profile"]!=EquipmentCrossMapProfile)
                throw new ArgumentException("mobile_bounded_portal_requires_equipment_crossmap");
            boundedLifetime=boundedText switch { "true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_bounded_portal_expected_true_or_false") };
        }
        bool npcDialogue=false;
        if(values.TryGetValue("--mobile-npc-dialogue-test",out var dialogueText))
        {
            npcDialogue=dialogueText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_npc_dialogue_expected_true_or_false")};
            if(npcDialogue&&!boundedLifetime)throw new ArgumentException("mobile_npc_dialogue_requires_bounded_test");
        }
        bool taskNotifications=false;
        if(values.TryGetValue("--mobile-task-value-notifications",out var taskText))
        {
            taskNotifications=taskText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_task_notifications_expected_true_or_false")};
            if(taskNotifications&&values["--mobile-bootstrap-profile"] is (Profile or IdleProfile))
                throw new ArgumentException("mobile_task_notifications_require_metric_profile");
        }
        bool originalNpc=false;
        if(values.TryGetValue("--mobile-original-npc-dialogue",out var originalText))
            originalNpc=originalText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_original_npc_expected_true_or_false")};
        string? originalRealm=values.GetValueOrDefault("--mobile-original-npc-realm");
        if(originalNpc)
        {
            if(!npcDialogue||!boundedLifetime||values["--mobile-bootstrap-profile"]!=EquipmentCrossMapProfile)
                throw new ArgumentException("mobile_original_npc_requires_bounded_equipment_dialogue");
            if(string.IsNullOrWhiteSpace(originalRealm)||!File.Exists(originalRealm))
                throw new ArgumentException("mobile_original_npc_realm_file_required");
            originalRealm=Path.GetFullPath(originalRealm);
        }
        else if(originalRealm is not null)throw new ArgumentException("mobile_original_npc_realm_requires_enabled_mode");
        bool manualLevel=false;
        if(values.TryGetValue("--mobile-manual-level-up",out var manualText))
            manualLevel=manualText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_manual_level_expected_true_or_false")};
        bool hasGrowth=values.ContainsKey("--ordinary-growth-data"),hasExperience=values.ContainsKey("--ordinary-growth-experience-data");
        if(manualLevel)
        {
            if(!boundedLifetime||values["--mobile-bootstrap-profile"]!=EquipmentCrossMapProfile||!hasGrowth||!hasExperience)
                throw new ArgumentException("mobile_growth_requires_bounded_equipment_and_sources");
            if(!Directory.Exists(values["--ordinary-growth-data"])||!Directory.Exists(values["--ordinary-growth-experience-data"]))
                throw new ArgumentException("mobile_growth_source_directory_required");
        }
        else if(hasGrowth||hasExperience)throw new ArgumentException("mobile_growth_sources_require_enabled_mode");
        bool starter261=false;
        if(values.TryGetValue("--mobile-starter-261",out var starterText))
            starter261=starterText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_starter261_expected_true_or_false")};
        if(starter261&&(!manualLevel||!values.TryGetValue("--starter-story-data",out var storyRoot)||!Directory.Exists(storyRoot)))
            throw new ArgumentException("mobile_starter261_requires_growth_and_source");
        if(!starter261&&values.ContainsKey("--starter-story-data"))throw new ArgumentException("mobile_starter261_source_requires_enabled_mode");
        bool combatPractice=false;
        if(values.TryGetValue("--mobile-combat-practice",out var practiceText))
            combatPractice=practiceText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_practice_expected_true_or_false")};
        if(combatPractice&&(!manualLevel||!starter261))throw new ArgumentException("mobile_combat_practice_requires_manual_growth");
        bool remoteCombatPreview=false;
        if(values.TryGetValue("--mobile-remote-combat-preview",out var remotePreviewText))
            remoteCombatPreview=remotePreviewText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_remote_combat_preview_expected_true_or_false")};
        if(remoteCombatPreview&&(!combatPractice||values["--mobile-bootstrap-profile"] is not (TwoPlayerCrossMapProfile or EquipmentCrossMapProfile)))
            throw new ArgumentException("mobile_remote_combat_preview_requires_two_player_crossmap_practice");
        bool remoteCombatJiayePreview=false;
        if(values.TryGetValue("--mobile-remote-combat-jiaye-preview",out var remoteJiayeText))
            remoteCombatJiayePreview=remoteJiayeText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_remote_combat_jiaye_preview_expected_true_or_false")};
        if(remoteCombatJiayePreview&&!remoteCombatPreview)throw new ArgumentException("mobile_remote_combat_jiaye_preview_requires_remote_preview");
        bool remoteCombatFuhuPreview=false;
        if(values.TryGetValue("--mobile-remote-combat-fuhu-preview",out var remoteFuhuText))
            remoteCombatFuhuPreview=remoteFuhuText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_remote_combat_fuhu_preview_expected_true_or_false")};
        if(remoteCombatFuhuPreview&&!remoteCombatPreview)throw new ArgumentException("mobile_remote_combat_fuhu_preview_requires_remote_preview");
        bool gsNpcHealthV2=values.TryGetValue("--mobile-gs-npc-health-v2",out var gsHealthText)?gsHealthText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_gs_npc_health_boolean_required")}:false;
        bool combatBasicAttack=false;
        if(values.TryGetValue("--mobile-combat-basic-attack",out var basicText))
            combatBasicAttack=basicText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_basic_attack_expected_true_or_false")};
        if(combatBasicAttack&&!combatPractice)throw new ArgumentException("mobile_basic_attack_requires_practice");
        bool combatDensity=false;
        if(values.TryGetValue("--mobile-combat-density",out var densityText))
            combatDensity=densityText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_density_expected_true_or_false")};
        if(combatDensity&&!combatPractice)throw new ArgumentException("mobile_combat_density_requires_practice");
        bool combatSecond=false;
        if(values.TryGetValue("--mobile-combat-second",out var secondText))
            combatSecond=secondText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_second_expected_true_or_false")};
        if(combatSecond&&!combatPractice)throw new ArgumentException("mobile_combat_second_requires_practice");
        bool combatField=false;
        if(values.TryGetValue("--mobile-combat-field",out var fieldText))
            combatField=fieldText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_field_expected_true_or_false")};
        if(combatField&&!combatDensity)throw new ArgumentException("mobile_combat_field_requires_density");
        bool combatRetaliation=false;
        if(values.TryGetValue("--mobile-combat-retaliation",out var retaliationText))
            combatRetaliation=retaliationText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_retaliation_expected_true_or_false")};
        if(combatRetaliation&&!combatPractice)throw new ArgumentException("mobile_combat_retaliation_requires_practice");
        bool combatRevive=false;
        if(values.TryGetValue("--mobile-combat-revive",out var reviveText))
            combatRevive=reviveText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_revive_expected_true_or_false")};
        if(combatRevive&&!combatRetaliation)throw new ArgumentException("mobile_combat_revive_requires_retaliation");
        bool combatRemoteLife=false;
        if(values.TryGetValue("--mobile-combat-remote-life",out var remoteLifeText))
            combatRemoteLife=remoteLifeText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_remote_life_expected_true_or_false")};
        if(combatRemoteLife&&!combatRevive)throw new ArgumentException("mobile_combat_remote_life_requires_revive");
        bool combatFuhu=false;
        if(values.TryGetValue("--mobile-combat-fuhu",out var fuhuText))
            combatFuhu=fuhuText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_fuhu_expected_true_or_false")};
        if(combatFuhu&&!combatPractice)throw new ArgumentException("mobile_combat_fuhu_requires_practice");
        bool ironSpear=false;
        if(values.TryGetValue("--mobile-iron-spear",out var ironText))
            ironSpear=ironText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_iron_spear_expected_true_or_false")};
        if(ironSpear&&(!combatPractice||!starter261||values["--mobile-bootstrap-profile"]!=EquipmentCrossMapProfile))throw new ArgumentException("mobile_iron_spear_requires_equipment_practice_starter");
        bool equipmentCombat=false;
        if(values.TryGetValue("--mobile-equipment-combat",out var equipmentCombatText))equipmentCombat=equipmentCombatText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_equipment_combat_expected_true_or_false")};
        bool weaponInstance=false;
        if(values.TryGetValue("--mobile-weapon-instance",out var instanceText))weaponInstance=instanceText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_weapon_instance_expected_true_or_false")};
        bool weaponSupply=false;
        if(values.TryGetValue("--mobile-weapon-supply",out var supplyText))weaponSupply=supplyText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_weapon_supply_expected_true_or_false")};
        if(weaponInstance&&!weaponSupply)throw new ArgumentException("mobile_weapon_instance_requires_weapon_supply");
        if(equipmentCombat&&(!weaponInstance||!combatPractice))throw new ArgumentException("mobile_equipment_combat_requires_weapon_instance_practice");
        if(weaponSupply&&!ironSpear)throw new ArgumentException("mobile_weapon_supply_requires_iron_spear");
        bool combatFuhuTiming=false;
        if(values.TryGetValue("--mobile-combat-fuhu-timing",out var fuhuTimingText))
            combatFuhuTiming=fuhuTimingText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile-combat-fuhu-timing must be true or false")};
        if(combatFuhuTiming&&(!combatPractice||!combatFuhu))throw new ArgumentException("mobile-combat-fuhu-timing requires mobile-combat-practice and mobile-combat-fuhu");
        bool combatLuohanTiming=false;
        if(values.TryGetValue("--mobile-combat-luohan-timing",out var luohanTimingText))
            combatLuohanTiming=luohanTimingText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile-combat-luohan-timing must be true or false")};
        if(combatLuohanTiming&&!combatPractice)throw new ArgumentException("mobile-combat-luohan-timing requires mobile-combat-practice");
        bool combatLuohanStop=false;
        if(values.TryGetValue("--mobile-combat-luohan-stop",out var luohanStopText))
            combatLuohanStop=luohanStopText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_luohan_stop_expected_true_or_false")};
        if(combatLuohanStop&&!combatLuohanTiming)throw new ArgumentException("mobile_combat_luohan_stop_requires_timing");
        bool combatFuhuStop=false;
        if(values.TryGetValue("--mobile-combat-fuhu-stop",out var fuhuStopText))
            combatFuhuStop=fuhuStopText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_fuhu_stop_expected_true_or_false")};
        if(combatFuhuStop&&!combatFuhuTiming)throw new ArgumentException("mobile_combat_fuhu_stop_requires_timing");
        bool combatJiayeTiming=false;
        if(values.TryGetValue("--mobile-combat-jiaye-timing",out var jiayeTimingText))
            combatJiayeTiming=jiayeTimingText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile-combat-jiaye-timing must be true or false")};
        if(combatJiayeTiming&&(!combatPractice||!combatSecond))throw new ArgumentException("mobile-combat-jiaye-timing requires mobile-combat-practice and mobile-combat-second");
        bool combatJiayeStop=false;
        if(values.TryGetValue("--mobile-combat-jiaye-stop",out var jiayeStopText))
            combatJiayeStop=jiayeStopText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_jiaye_stop_expected_true_or_false")};
        if(combatJiayeStop&&!combatJiayeTiming)throw new ArgumentException("mobile_combat_jiaye_stop_requires_timing");
        bool combatWeituo=false;
        if(values.TryGetValue("--mobile-combat-weituo",out var weituoText))
            combatWeituo=weituoText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_weituo_expected_true_or_false")};
        if(combatWeituo&&!combatPractice)throw new ArgumentException("mobile_combat_weituo_requires_practice");
        bool combatDaxumi=false;
        if(values.TryGetValue("--mobile-combat-daxumi",out var daxumiText))
            combatDaxumi=daxumiText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile-combat-daxumi must be true or false")};
        if(combatDaxumi&&(!combatPractice||!combatWeituo))throw new ArgumentException("mobile-combat-daxumi requires mobile-combat-practice and mobile-combat-weituo");
        bool combatWenshu=false;
        if(values.TryGetValue("--mobile-combat-wenshu",out var wenshuText))
            combatWenshu=wenshuText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_wenshu_expected_true_or_false")};
        if(combatWenshu&&!combatPractice)throw new ArgumentException("mobile_combat_wenshu_requires_practice");
        bool combatWander=false;
        if(values.TryGetValue("--mobile-combat-wander",out var wanderText))
            combatWander=wanderText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_wander_expected_true_or_false")};
        if(combatWander&&!combatPractice)throw new ArgumentException("mobile_combat_wander_requires_practice");
        bool combatDensityWander=false;
        if(values.TryGetValue("--mobile-combat-density-wander",out var densityWanderText))
            combatDensityWander=densityWanderText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_density_wander_expected_true_or_false")};
        if(combatDensityWander&&(!combatWander||!combatDensity))throw new ArgumentException("mobile_combat_density_wander_requires_wander_and_density");
        bool combatFieldWander=false;
        if(values.TryGetValue("--mobile-combat-field-wander",out var fieldWanderText))
            combatFieldWander=fieldWanderText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_field_wander_expected_true_or_false")};
        if(combatFieldWander&&(!combatDensityWander||!combatField))throw new ArgumentException("mobile_combat_field_wander_requires_density_wander_and_field");
        bool combatChase=false;
        if(values.TryGetValue("--mobile-combat-chase",out var chaseText))
            combatChase=chaseText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_chase_expected_true_or_false")};
        if(combatChase&&(!combatWander||!combatRetaliation))throw new ArgumentException("mobile_combat_chase_requires_wander_retaliation");
        bool combatDensityChase=false;
        if(values.TryGetValue("--mobile-combat-density-chase",out var densityChaseText))
            combatDensityChase=densityChaseText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_density_chase_expected_true_or_false")};
        if(combatDensityChase&&(!combatChase||!combatDensityWander))throw new ArgumentException("mobile_combat_density_chase_requires_chase_density_wander");
        bool combatMedicine=false;
        if(values.TryGetValue("--mobile-combat-medicine",out var medicineText))
            combatMedicine=medicineText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_combat_medicine_expected_true_or_false")};
        if(combatMedicine&&!combatPractice)throw new ArgumentException("mobile_combat_medicine_requires_practice");
        bool hpMedicine=false;
        if(values.TryGetValue("--mobile-combat-hp-medicine",out var hpMedicineText))
            hpMedicine=hpMedicineText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_hp_medicine_expected_true_or_false")};
        if(hpMedicine&&!combatMedicine)throw new ArgumentException("mobile_hp_medicine_requires_medicine");
        bool medicineShortcut=false;
        if(values.TryGetValue("--mobile-medicine-shortcut",out var shortcutText))
            medicineShortcut=shortcutText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_medicine_shortcut_expected_true_or_false")};
        if(medicineShortcut&&!combatMedicine)throw new ArgumentException("mobile_medicine_shortcut_requires_medicine");
        bool hpMedicineShortcut=false;
        if(values.TryGetValue("--mobile-hp-medicine-shortcut",out var hpShortcutText))
            hpMedicineShortcut=hpShortcutText switch {"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_hp_medicine_shortcut_expected_true_or_false")};
        if(hpMedicineShortcut&&(!hpMedicine||!medicineShortcut))throw new ArgumentException("mobile_hp_medicine_shortcut_requires_hp_and_shortcut");
        string? navigation=values.GetValueOrDefault("--mobile-navigation");
        if(map==8 && (values["--mobile-bootstrap-profile"] is not (RepeatedProfile or OrdinaryCreatureRepeatedProfile or CrossMapProfile or TwoPlayerCrossMapProfile or EquipmentCrossMapProfile)||string.IsNullOrWhiteSpace(navigation)))throw new ArgumentException("mobile_map8_repeated_navigation_required");
        if(values["--mobile-bootstrap-profile"] is (CrossMapProfile or TwoPlayerCrossMapProfile or EquipmentCrossMapProfile)&&string.IsNullOrWhiteSpace(navigation))throw new ArgumentException("mobile_portal_both_navigation_required");
        if(values["--mobile-bootstrap-profile"] is not (CrossMapProfile or TwoPlayerCrossMapProfile or EquipmentCrossMapProfile)&&map==25&&navigation is not null)throw new ArgumentException("mobile_map25_navigation_override_forbidden");
        bool tumoDemo=values.TryGetValue("--mobile-tumo-demo",out var tumoText)?tumoText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_tumo_demo_expected_true_or_false")}:false;
        if(tumoDemo)throw new ArgumentException(MobileBladeActionContract.LegacyReplacementError);
        bool bladeActionDemo=values.TryGetValue("--mobile-blade-action-demo",out var bladeText)?bladeText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_blade_action_demo_expected_true_or_false")}:false;
        bool bladeRootCombat=values.TryGetValue("--mobile-blade-root-combat",out var rootText)?rootText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_blade_root_combat_expected_true_or_false")}:false;
        bool bladeRootField=values.TryGetValue("--mobile-blade-root-field",out var bladeRootFieldText)?bladeRootFieldText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_blade_root_field_expected_true_or_false")}:false;
        bool bladeRootEndurance=values.TryGetValue("--mobile-blade-root-endurance",out var bladeRootEnduranceText)?bladeRootEnduranceText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_blade_root_endurance_expected_true_or_false")}:false;
        bool qiongtuSurvivalCap=values.TryGetValue("--mobile-qiongtu-survival-cap",out var qiongtuSurvivalText)?qiongtuSurvivalText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_qiongtu_survival_expected_true_or_false")}:false;
        bool wuchangKnockback=values.TryGetValue("--mobile-wuchang-knockback",out var wuchangText)?wuchangText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_wuchang_knockback_expected_true_or_false")}:false;
        if(qiongtuSurvivalCap&&!bladeRootEndurance)throw new ArgumentException("qiongtu_survival_cap_requires_endurance");
        if(wuchangKnockback&&(!bladeRootEndurance||qiongtuSurvivalCap))throw new ArgumentException("wuchang_knockback_requires_endurance_profile");
        if(new[]{bladeRootCombat,bladeActionDemo,bladeRootField,bladeRootEndurance}.Count(x=>x)>1)throw new ArgumentException("mobile_blade_action_profiles_mutually_exclusive");
        bool multiCornerPath=false;
        if(values.TryGetValue("--mobile-multicorner-path",out var multiCornerText))
            multiCornerPath=multiCornerText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile_multicorner_path_expected_true_or_false")};
        if((bladeActionDemo||bladeRootCombat||bladeRootField||bladeRootEndurance)&&(map!=25||values["--mobile-bootstrap-profile"]!=EquipmentCrossMapProfile||!boundedLifetime||!multiCornerPath||
            values.Any(p=>p.Key.StartsWith("--mobile-",StringComparison.Ordinal)&&p.Value=="true"&&p.Key is not("--mobile-blade-action-demo" or "--mobile-blade-root-combat" or "--mobile-blade-root-field" or "--mobile-blade-root-endurance" or "--mobile-qiongtu-survival-cap" or "--mobile-wuchang-knockback" or "--mobile-multicorner-path" or "--mobile-bounded-portal-lifetime" or "--mobile-registered-skill-targets"))))
            throw new ArgumentException("mobile_tumo_demo_fresh_bounded_equipment25_8_only");
        bool multiCornerSingle=map==25&&values["--mobile-bootstrap-profile"]==RepeatedProfile;
        bool multiCornerEquipment=map is 25 or 8&&values["--mobile-bootstrap-profile"]==EquipmentCrossMapProfile&&boundedLifetime;
        if(multiCornerPath&&!multiCornerSingle&&!multiCornerEquipment)
            throw new ArgumentException("mobile_multicorner_path_single25_or_bounded_equipment25_8_required");
        bool sourceLoop=false;
        if(values.TryGetValue("--mobile-source-loop",out var sourceLoopText))
            sourceLoop=sourceLoopText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile-source-loop must be true or false")};
        bool sourceBuffer=false;
        if(values.TryGetValue("--mobile-source-movement-buffer",out var sourceBufferText))
            sourceBuffer=sourceBufferText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("mobile-source-movement-buffer must be true or false")};
        bool sourceWalkDemo=map==25&&values["--mobile-bootstrap-profile"]==NpcWalkDemoProfile;
        bool sourceWander=map is 25 or 8&&values["--mobile-bootstrap-profile"]==EquipmentCrossMapProfile&&combatPractice&&combatWander&&
            combatDensity==combatDensityWander&&combatField==combatFieldWander&&(!combatField||combatDensity)&&!combatChase&&!combatDensityChase;
        bool sourceSingleChase=map is 25 or 8&&values["--mobile-bootstrap-profile"]==EquipmentCrossMapProfile&&
            combatPractice&&combatWander&&combatRetaliation&&combatChase&&!combatDensity&&!combatDensityWander&&
            !combatField&&!combatFieldWander&&!combatDensityChase;
        if(sourceBuffer&&(!sourceLoop||!sourceWalkDemo&&!sourceWander&&!sourceSingleChase))
            throw new ArgumentException("mobile_source_movement_buffer_requires_source_loop_walk_demo25_bounded_wander_or_single_chase");
        if(values["--mobile-bootstrap-profile"] is (FemaleProfile or FemaleEquipmentProfile or FemaleEquipmentTwoPlayerProfile) && values.Any(pair=>pair.Key.StartsWith("--mobile-",StringComparison.Ordinal) && pair.Key is not ("--mobile-bootstrap-profile" or "--mobile-bootstrap-projection" or "--mobile-map")))throw new ArgumentException("mobile_female_profile_map25_basic_only");
        if(registeredTargets&&(!bladeRootEndurance||gsNpcHealthV2))throw new ArgumentException("registered_targets_isolated_endurance");
        bool subSkill=values.TryGetValue("--mobile-jingang-subskill-profile",out var subSkillText)?subSkillText switch{"true"=>true,"false"=>false,_=>throw new ArgumentException("sub_skill_profile_boolean")}:false;
        if(subSkill&&(!(bladeRootCombat||bladeRootField||bladeRootEndurance)||registeredTargets))throw new ArgumentException("sub_skill_profile_root_world_required");
        var result=new MobileBootstrapOptions(ReadProjection(values["--mobile-bootstrap-projection"]),EnableJingangSubSkillProfile:subSkill,EnableRegisteredSkillTargets:registeredTargets,EnableGsNpcHealthV2:gsNpcHealthV2,TaskExperienceRulesVersion:values.TryGetValue("--mobile-task-experience-rules-version",out var taskExpRules)?int.Parse(taskExpRules,System.Globalization.CultureInfo.InvariantCulture):1,TaskFlowVersion:taskFlowVersion,EnableManualLevelUp:manualLevel,EnableStarter261:starter261,EnableCombatPractice:combatPractice,EnableCombatDensity:combatDensity,EnableCombatSecond:combatSecond,EnableCombatField:combatField,EnableCombatRetaliation:combatRetaliation,EnableCombatRevive:combatRevive,EnableCombatRemoteLife:combatRemoteLife,EnableCombatFuhu:combatFuhu,EnableCombatFuhuTiming:combatFuhuTiming,EnableCombatLuohanTiming:combatLuohanTiming,EnableCombatLuohanStop:combatLuohanStop,EnableCombatJiayeStop:combatJiayeStop,EnableCombatFuhuStop:combatFuhuStop,EnableRemoteCombatPreview:remoteCombatPreview,EnableRemoteCombatJiayePreview:remoteCombatJiayePreview,EnableRemoteCombatFuhuPreview:remoteCombatFuhuPreview,EnableCombatJiayeTiming:combatJiayeTiming,EnableCombatWenshu:combatWenshu,EnableCombatWeituo:combatWeituo,EnableCombatDaxumi:combatDaxumi,EnableIronSpear:ironSpear,EnableWeaponSupply:weaponSupply,EnableWeaponInstance:weaponInstance,EnableEquipmentCombat:equipmentCombat,EnableTumoDemo:false,EnableBladeActionDemo:bladeActionDemo,EnableBladeRootCombat:bladeRootCombat,EnableBladeRootField:bladeRootField,EnableBladeRootEndurance:bladeRootEndurance,EnableQiongtuSurvivalCap:qiongtuSurvivalCap,EnableWuchangKnockback:wuchangKnockback,EnableMultiCornerPath:multiCornerPath,EnableSourceLoop:sourceLoop,EnableSourceMovementBuffer:sourceBuffer,EnableCombatBasicAttack:combatBasicAttack,EnableCombatMedicine:combatMedicine,EnableCombatHpMedicine:hpMedicine,EnableCombatHpMedicineShortcut:hpMedicineShortcut,EnableCombatMedicineShortcut:medicineShortcut,EnableCombatWander:combatWander,EnableCombatDensityWander:combatDensityWander,EnableCombatFieldWander:combatFieldWander,EnableCombatChase:combatChase,EnableCombatDensityChase:combatDensityChase,EnableNpcDialogueTest:npcDialogue,EnableOriginalNpcDialogue:originalNpc,OriginalNpcRealmPath:originalRealm,EnableTaskValueNotifications:taskNotifications,EnableBoundedPortalLifetimeTransfer:boundedLifetime,MobileMapId:map,MobileNavigationPath:navigation,NpcStopAfterSteps:stopSteps,NpcFaceOwnerAfterStop:faceOwner,Audience:values["--mobile-bootstrap-profile"]==FemaleEquipmentTwoPlayerProfile?MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission:values["--mobile-bootstrap-profile"]==FemaleEquipmentProfile?MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission:values["--mobile-bootstrap-profile"]==FemaleProfile?MobileBootstrapAudience.GodotFemaleMap25Admission:values["--mobile-bootstrap-profile"]==EquipmentCrossMapProfile?MobileBootstrapAudience.GodotEquipmentCrossMapAdmission:values["--mobile-bootstrap-profile"]==EquipmentPreviewProfile?MobileBootstrapAudience.GodotEquipmentPreviewAdmission:values["--mobile-bootstrap-profile"]==TwoPlayerCrossMapProfile?MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission:values["--mobile-bootstrap-profile"]==TwoPlayerProfile?MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission:values["--mobile-bootstrap-profile"]==NpcWalkDemoProfile?MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission:values["--mobile-bootstrap-profile"]==CrossMapProfile?MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission:values["--mobile-bootstrap-profile"]==OrdinaryCreatureRepeatedProfile?MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission:values["--mobile-bootstrap-profile"]==OrdinaryCreatureProfile?MobileBootstrapAudience.GodotCanonicalCreatureAdmission:values["--mobile-bootstrap-profile"]==RepeatedProfile?MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission:values["--mobile-bootstrap-profile"]==MetricProfile?MobileBootstrapAudience.GodotSingleHeroMetricAdmission:values["--mobile-bootstrap-profile"]==IdleProfile?MobileBootstrapAudience.GodotSingleHeroIdleAdmission:MobileBootstrapAudience.GodotStaticBootstrap);
        BusinessServer.ValidateRegisteredTargetOptions(result);
        BusinessServer.ValidateMobileGsNpcHealthOptions(result);
        BusinessServer.ValidateMobileTaskFlowOptions(result,values.ContainsKey("--starter-story-data"),false);
        return result;
    }

    public static MobileBootstrapProjection ReadProjection(string path)
    {
        var bytes=BoundedFile.Read(path,32*1024);
        using var parsed=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});
        RejectDuplicates(parsed.RootElement);
        if(parsed.RootElement.ValueKind!=JsonValueKind.Object||!parsed.RootElement.TryGetProperty("projection",out var payload)||payload.ValueKind!=JsonValueKind.Object)
            throw new InvalidDataException("mobile_bootstrap_projection_missing");
        string[] required=["heroCreateConfigId","heroPrototypeId","heroModelId","creatureSpawnId","creaturePrototypeId","creatureModelId","creatureName","creaturePosition","creatureDirection","nativeX","nativeY","nativeDirection64","instanceType","sourceSha256","creatureLevel"];
        foreach(string field in required)if(!payload.TryGetProperty(field,out _))throw new InvalidDataException("mobile_bootstrap_projection_missing_field:"+field);
        foreach(string field in new[]{"creaturePosition","creatureDirection"})
        {
            var vector=payload.GetProperty(field);
            if(vector.ValueKind!=JsonValueKind.Object||!vector.TryGetProperty("x",out _)||!vector.TryGetProperty("y",out _)||!vector.TryGetProperty("z",out _))
                throw new InvalidDataException("mobile_bootstrap_projection_vector_required");
        }
        var document=JsonSerializer.Deserialize<ProjectionDocument>(bytes,Json)??throw new InvalidDataException("mobile_bootstrap_projection_missing");
        if(document.Schema!=ProjectionSchema||document.Profile!=Profile||document.GsMapId!=100||document.MobileMapId!=25||
            document.GodotResourceMapId!=10025||document.HeroPrototypePolicy!=HeroPrototypePolicy||document.Projection is null||
            document.DisplaySource is null||document.DisplaySource.Url!=DisplaySourceUrl||document.DisplaySource.Sha256!=DisplaySourceSha256||
            document.SpawnSourceUrl!=SpawnSourceUrl||document.AvatarSourceUrl!=AvatarSourceUrl)
            throw new InvalidDataException("mobile_bootstrap_projection_metadata_mismatch");
        ValidateGodotProjection(document.Projection);
        return document.Projection;
    }

    internal static void ValidateGodotProjection(MobileBootstrapProjection p)
    {
        p.Validate();
        if(p.InstanceType!=1||p.CreatureSpawnId!=24849||p.CreaturePrototypeId!=1116||p.CreatureModelId!=4075||
            p.CreatureName!="野叟"||p.CreaturePosition!=new Vector3f(74.41600036621094f,0,79.4822998046875f)||
            p.CreatureDirection!=new Vector3f(0,0,1)||p.NativeX!=1447||p.NativeY!=2800||p.NativeDirection64!=0||
            p.CreatureLevel!=80||p.SourceSha256!=DisplaySourceSha256)
            throw new InvalidDataException("mobile_bootstrap_godot_display_tuple_mismatch");
        // HeroPrototypeId is a nonzero caller-supplied test diagnostic. The Godot
        // appearance route uses CreateConfigId1011, never this prototype or a Unity table.
    }

    /// <summary>The mobile CLI may create a fresh separate directory or reopen one
    /// bearing this exact profile marker. It never adopts, imports or rewrites a save.</summary>
    public static void PrepareSaveDirectory(string path,MobileBootstrapAudience audience=MobileBootstrapAudience.GodotStaticBootstrap,uint mobileMapId=25,bool tumoDemo=false,bool bladeActionDemo=false,bool bladeRootCombat=false,bool bladeRootField=false,bool bladeRootEndurance=false,bool qiongtuSurvivalCap=false,bool wuchangKnockback=false)
    {
        if(tumoDemo)throw new ArgumentException(MobileBladeActionContract.LegacyReplacementError);
        _=MobileMapDefinition.Resolve(mobileMapId);
        if(mobileMapId==8 && audience is not (MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission))throw new ArgumentException("mobile_map8_repeated_required");
        string profile=audience==MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission?FemaleEquipmentTwoPlayerProfile:audience==MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission?FemaleEquipmentProfile:audience==MobileBootstrapAudience.GodotFemaleMap25Admission?FemaleProfile:audience==MobileBootstrapAudience.GodotEquipmentCrossMapAdmission?EquipmentCrossMapProfile:audience==MobileBootstrapAudience.GodotEquipmentPreviewAdmission?EquipmentPreviewProfile:audience==MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission?TwoPlayerCrossMapProfile:audience==MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission?TwoPlayerProfile:audience==MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission?NpcWalkDemoProfile:audience==MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission?CrossMapProfile:audience==MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission?OrdinaryCreatureRepeatedProfile:audience==MobileBootstrapAudience.GodotCanonicalCreatureAdmission?OrdinaryCreatureProfile:audience==MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission?RepeatedProfile:audience==MobileBootstrapAudience.GodotSingleHeroMetricAdmission?MetricProfile:audience==MobileBootstrapAudience.GodotSingleHeroIdleAdmission?IdleProfile:Profile;
        if(audience is MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission)profile+="/portal25-8-radius2-v1";
        else if(mobileMapId==8)profile+="/fresh-mobile8-scene8-resource10008-gs105-v1";
        if(qiongtuSurvivalCap&&!bladeRootEndurance)throw new ArgumentException("qiongtu_survival_cap_requires_endurance");
        if(wuchangKnockback&&(!bladeRootEndurance||qiongtuSurvivalCap))throw new ArgumentException("wuchang_knockback_requires_endurance_profile");
        if(new[]{bladeActionDemo,bladeRootCombat,bladeRootField,bladeRootEndurance}.Count(x=>x)>1)throw new ArgumentException("mobile_blade_action_profiles_mutually_exclusive");
        if(bladeActionDemo||bladeRootCombat||bladeRootField||bladeRootEndurance)
        {if(audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission||mobileMapId!=25)throw new ArgumentException("mobile_tumo_demo_fresh25_required");profile=wuchangKnockback?MobileBladeRootEnduranceContract.RuntimeMode+"/"+MobileWuchangKnockbackProfileContract.PolicyId:qiongtuSurvivalCap?MobileBladeRootEnduranceContract.RuntimeMode+"/"+MobileQiongtuSurvivalProfileContract.PolicyId:bladeRootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:bladeRootField?MobileBladeRootFieldContract.RuntimeMode:bladeRootCombat?MobileBladeRootCombatContract.RuntimeMode:MobileBladeActionContract.RuntimeMode;}
        if(!Path.IsPathRooted(path))throw new ArgumentException("mobile_bootstrap_absolute_separate_save_required");
        path=Path.GetFullPath(path);
        string marker=Path.Combine(path,SaveMarker);
        if(Directory.Exists(path))
        {
            if(!File.Exists(marker))throw new InvalidDataException("mobile_bootstrap_existing_save_not_admitted");
            var bytes=BoundedFile.Read(marker,4096);
            using var parsed=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=4});
            RejectDuplicates(parsed.RootElement);
            var saved=JsonSerializer.Deserialize<SaveProfile>(bytes,Json);
            if(wuchangKnockback&&saved?.Profile!=MobileBladeRootEnduranceContract.RuntimeMode+"/"+MobileWuchangKnockbackProfileContract.PolicyId)throw new InvalidDataException("wuchang_knockback_requires_separate_fresh_save");
            if(qiongtuSurvivalCap&&saved?.Profile!=MobileBladeRootEnduranceContract.RuntimeMode+"/"+MobileQiongtuSurvivalProfileContract.PolicyId)throw new InvalidDataException("qiongtu_survival_cap_requires_separate_fresh_save");
            if(bladeRootEndurance&&saved?.Profile!=MobileBladeRootEnduranceContract.RuntimeMode&&saved?.Profile!=MobileBladeRootEnduranceContract.RuntimeMode+"/"+MobileQiongtuSurvivalProfileContract.PolicyId&&saved?.Profile!=MobileBladeRootEnduranceContract.RuntimeMode+"/"+MobileWuchangKnockbackProfileContract.PolicyId)throw new InvalidDataException("blade_root_endurance_requires_separate_fresh_save");
            if(bladeRootField&&saved?.Profile!=MobileBladeRootFieldContract.RuntimeMode)throw new InvalidDataException("blade_root_field_requires_separate_fresh_save");
            if(bladeRootCombat&&saved?.Profile is MobileTumoDemoContract.RuntimeMode or MobileBladeActionContract.RuntimeMode)throw new InvalidDataException("blade_root_combat_requires_separate_fresh_save");
            if(bladeActionDemo&&saved?.Profile==MobileTumoDemoContract.RuntimeMode)throw new InvalidDataException(MobileBladeActionContract.LegacySaveError);
            if(saved is null||saved.Schema!=SaveSchema||!(saved.Profile==profile||audience==MobileBootstrapAudience.GodotSingleHeroMetricAdmission&&saved.Profile==IdleProfile)||saved.SourceSha256!=DisplaySourceSha256)
                throw new InvalidDataException("mobile_bootstrap_save_profile_mismatch");
            // Metric opt-in may read an existing dedicated idle marker for the
            // named in-store migration. Do not rewrite marker before store validation.
            return;
        }
        Directory.CreateDirectory(path);
        if(Directory.EnumerateFileSystemEntries(path).Any())throw new IOException("mobile_bootstrap_save_appeared_during_startup");
        using var stream=new FileStream(marker,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        JsonSerializer.Serialize(stream,new SaveProfile{Schema=SaveSchema,Profile=profile,SourceSha256=DisplaySourceSha256},Json);
    }

    private static void RejectDuplicates(JsonElement node)
    {
        if(node.ValueKind==JsonValueKind.Object)
        {
            var keys=new HashSet<string>(StringComparer.Ordinal);
            foreach(var p in node.EnumerateObject())
            {
                if(!keys.Add(p.Name))throw new InvalidDataException("mobile_bootstrap_duplicate_json_property");
                RejectDuplicates(p.Value);
            }
        }
        else if(node.ValueKind==JsonValueKind.Array)foreach(var value in node.EnumerateArray())RejectDuplicates(value);
    }
    private sealed record SourceReference
    {
        public required string Url{get;init;}
        public required string Sha256{get;init;}
    }
    private sealed record ProjectionDocument
    {
        public required string Schema{get;init;}
        public required string Profile{get;init;}
        public required int GsMapId{get;init;}
        public required int MobileMapId{get;init;}
        public required int GodotResourceMapId{get;init;}
        public required string HeroPrototypePolicy{get;init;}
        public required SourceReference DisplaySource{get;init;}
        public required string SpawnSourceUrl{get;init;}
        public required string AvatarSourceUrl{get;init;}
        public required MobileBootstrapProjection Projection{get;init;}
    }
    private sealed record SaveProfile
    {
        public required string Schema{get;init;}
        public required string Profile{get;init;}
        public required string SourceSha256{get;init;}
    }
}
