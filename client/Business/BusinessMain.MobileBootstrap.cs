using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

internal enum BusinessWorldProfile { Legacy, MobileDecompressedBootstrapV1 }

public partial class BusinessMain
{
    internal const string MobileWorldProfileFlag = "mobile-decompressed-bootstrap-v1";
    internal BusinessWorldProfile? WorldProfileOverride { get; init; }
    private BusinessWorldProfile _worldProfile;
    private bool _worldProfileConfigured, _worldProfileRejected, _mobileExiting, _mobileConnecting;
    private int _mobileTaskFlowVersion;
    private bool _mobileRegisteredSkillTargetsEnabled;
    private bool _mobileOnePathEnabled;
    private bool _mobileRepeatedEnabled;
    private bool _mobileOwnerHpFixtureEnabled;
    private bool _mobileOrdinaryCreatureEnabled;
    private bool _mobileTwoPlayerEnabled;
    private bool _mobileEquipmentPreviewEnabled;
    private bool _mobileEquipmentCrossMapEnabled;
    private bool _mobileNpcDialogueEnabled;
    private bool _mobileManualLevelUpEnabled;
    private bool _mobileStarter261Enabled;
    private bool _mobileCombatPracticeEnabled;
    private bool _mobileCombatDensityEnabled;
    private bool _mobileCombatSecondEnabled;
    private bool _mobileCombatFuhuEnabled;
    private bool _mobileCombatFuhuTimingEnabled;
    private bool _mobileCombatLuohanTimingEnabled;
    private bool _mobileCombatLuohanStopEnabled;
    private bool _mobileCombatJiayeStopEnabled, _mobileCombatFuhuStopEnabled;
    private bool _mobileCombatJiayeTimingEnabled;
    private bool _mobileCombatBasicAttackEnabled;
    private bool _mobileGsNpcHealthV2Enabled;
    private Jianxia2.Client.Networking.OrdinaryObjects.SourceNpcClientConfiguration? _mobileSourceWorldConfiguration;
    private bool _mobileRemoteCombatPreviewEnabled;
    private bool _mobileRemoteCombatJiayePreviewEnabled;
    private bool _mobileRemoteCombatFuhuPreviewEnabled;
    private bool _mobileCombatWenshuEnabled;
    private bool _mobileCombatWeituoEnabled;
    private bool _mobileCombatDaxumiEnabled;
    private bool _mobileIronSpearEnabled, _mobileWeaponSupplyEnabled, _mobileWeaponInstanceEnabled, _mobileEquipmentCombatEnabled;
    private bool _mobileCombatMedicineEnabled;
    private bool _mobileCombatHpMedicineEnabled;
    private bool _mobileCombatWanderEnabled;
    private bool _mobileCombatDensityWanderEnabled;
    private bool _mobileCombatFieldWanderEnabled;
    private bool _mobileCombatChaseEnabled;
    private bool _mobileCombatDensityChaseEnabled;
    private bool _mobileCombatMedicineShortcutEnabled;
    private bool _mobileCombatHpMedicineShortcutEnabled;
    private bool _mobileCombatFieldEnabled;
    private bool _mobileCombatRetaliationEnabled;
    private bool _mobileCombatReviveEnabled;
    private bool _mobileCombatRemoteLifeEnabled;
    private bool _mobileTaskValueNotificationsEnabled;
    private bool _mobileTwoPlayerCrossMapEnabled;
    private bool _mobileCrossMapEnabled;
    private bool _mobileNpcWalkEnabled;
    private bool _mobileMultiCornerPathEnabled;
    private bool _mobileBladeActionDemoEnabled;
    private bool _mobileBladeRootCombatEnabled;
    private bool _mobileBladeRootFieldEnabled;
    private bool _mobileBladeRootEnduranceEnabled;
    private bool _mobileFemaleProfileEnabled;
    private bool _mobileFemaleEquipmentEnabled;
    private bool _mobileFemaleTwoPlayerEnabled;
    private MobileRepeatedPathState? _mobileRepeatedNavigationOwner;
    private long _mobileMotionTime;
    private MobileOnePathState? _mobileNavigationOwner;
    private bool MobileBootstrapEnabled => _worldProfileConfigured && _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1;
    private bool LegacyGameplayEnabled => _worldProfileConfigured && !_worldProfileRejected && _worldProfile == BusinessWorldProfile.Legacy;
    private MobileBootstrapClient? _mobile;
    // These tokens express UI intent only. Network correlation belongs solely to the facade.
    private string? _mobileAuthIntent, _mobileSelectIntent, _mobileListIntent, _mobileCatalogIntent,
        _mobileCreateIntent, _mobileLeaveIntent, _mobileLogoutIntent;
    private uint _mobileSelectingCharacter;
    private string _mobileAccount = "";
    private AdventureCreationCatalog? _mobileCatalog;
    private MobileCreationIntent? _mobileCreation;
    private MobileMapPresentation? _mobileShownMap;
    private long _mobileLoadStarted;
    private sealed record MobileCreationIntent(string Account, string Name, string Policy, int PolicyVersion, string Id);
    // NEW UI timeout, not source GS timing. NPC receipt is deliberately excluded.
    private const long MobileLoadTimeoutMilliseconds = 120_000;

    internal static BusinessWorldProfile ParseWorldProfile(string[] args, BusinessWorldProfile? explicitProfile = null)
    {
        BusinessWorldProfile? parsed = null;
        for (int i = 0; i < args.Length; i++)
        {
            if (!args[i].StartsWith("--business-world-profile", StringComparison.Ordinal)) continue;
            if (args[i] != "--business-world-profile" || parsed is not null || ++i >= args.Length)
                throw new InvalidDataException("business_world_profile_flag_invalid");
            parsed = args[i] switch
            {
                "legacy" => BusinessWorldProfile.Legacy,
                MobileWorldProfileFlag => BusinessWorldProfile.MobileDecompressedBootstrapV1,
                _ => throw new InvalidDataException("business_world_profile_unknown")
            };
        }
        if (explicitProfile is not null && parsed is not null && explicitProfile != parsed)
            throw new InvalidDataException("business_world_profile_conflict");
        return parsed ?? explicitProfile ?? BusinessWorldProfile.Legacy;
    }

    private bool ConfigureWorldProfile(string[] args)
    {
        try
        {
            _mobileTaskFlowVersion=MobileTaskFlowContract.ParseLaunchArguments(args);
            _mobileRegisteredSkillTargetsEnabled=RegisteredSkillTargetsLaunch.ParseArguments(args);
            _worldProfile = ParseWorldProfile(args, WorldProfileOverride);
            _mobileSourceWorldConfiguration = MobileSourceWorldLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1);
            _mobileRepeatedEnabled = args.Contains("--mobile-repeated-v1", StringComparer.Ordinal);
            if (_mobileRepeatedEnabled && (_worldProfile != BusinessWorldProfile.MobileDecompressedBootstrapV1 || args.Count(a => a == "--mobile-repeated-v1") != 1 || args.Contains("--mobile-one-path-v1")))
                throw new InvalidDataException("mobile_repeated_profile_conflict");
            _mobileOnePathEnabled = args.Contains("--mobile-one-path-v1", StringComparer.Ordinal);
            if (_mobileOnePathEnabled && (_worldProfile != BusinessWorldProfile.MobileDecompressedBootstrapV1 || args.Count(a => a == "--mobile-one-path-v1") != 1))
                throw new InvalidDataException("mobile_one_path_profile_invalid");
            _mobileOwnerHpFixtureEnabled = args.Contains("--mobile-owner-hp-fixture-v1", StringComparer.Ordinal);
            if (_mobileOwnerHpFixtureEnabled && (_worldProfile != BusinessWorldProfile.MobileDecompressedBootstrapV1 ||
                _mobileOnePathEnabled || _mobileRepeatedEnabled || args.Count(a => a == "--mobile-owner-hp-fixture-v1") != 1))
                throw new InvalidDataException("mobile_owner_hp_profile_conflict");
            // Combining the two existing opt-ins selects an exact distinct authenticated profile.
            // It never upgrades the static ordinary-v1 save or wire contract implicitly.
            _mobileOrdinaryCreatureEnabled = args.Contains("--mobile-ordinary-creature-v1", StringComparer.Ordinal);
            if (_mobileOrdinaryCreatureEnabled && (_worldProfile != BusinessWorldProfile.MobileDecompressedBootstrapV1 ||
                _mobileOnePathEnabled || _mobileOwnerHpFixtureEnabled ||
                args.Count(a => a == "--mobile-ordinary-creature-v1") != 1))
                throw new InvalidDataException("mobile_ordinary_profile_conflict");
            _mobileCrossMapEnabled = args.Contains("--mobile-crossmap-v1", StringComparer.Ordinal);
            if (_mobileCrossMapEnabled && (!_mobileOrdinaryCreatureEnabled || !_mobileRepeatedEnabled ||
                args.Count(a => a == "--mobile-crossmap-v1") != 1))
                throw new InvalidDataException("mobile_crossmap_profile_conflict");
            _mobileEquipmentCrossMapEnabled=args.Contains("--mobile-equipment-crossmap-v1",StringComparer.Ordinal);
            if(_mobileEquipmentCrossMapEnabled && (!_mobileOrdinaryCreatureEnabled||!_mobileRepeatedEnabled||_mobileCrossMapEnabled||_mobileOwnerHpFixtureEnabled||_mobileOnePathEnabled||args.Contains("--mobile-equipment-preview-v1")||args.Contains("--mobile-two-player-v1")||args.Contains("--mobile-two-player-crossmap-v1")||args.Contains("--mobile-npc-walk-demo-v1")||args.Count(x=>x=="--mobile-equipment-crossmap-v1")!=1))throw new InvalidDataException("mobile_equipment_crossmap_profile_conflict");
            _mobileEquipmentPreviewEnabled=args.Contains("--mobile-equipment-preview-v1",StringComparer.Ordinal);
            if(_mobileEquipmentPreviewEnabled && (!_mobileOrdinaryCreatureEnabled||!_mobileRepeatedEnabled||_mobileCrossMapEnabled||_mobileOwnerHpFixtureEnabled||_mobileOnePathEnabled||args.Contains("--mobile-two-player-v1")||args.Contains("--mobile-two-player-crossmap-v1")||args.Contains("--mobile-npc-walk-demo-v1")||args.Count(x=>x=="--mobile-equipment-preview-v1")!=1))throw new InvalidDataException("mobile_equipment_profile_conflict");
            _mobileNpcWalkEnabled=args.Contains("--mobile-npc-walk-demo-v1",StringComparer.Ordinal);
            _mobileTwoPlayerEnabled=args.Contains("--mobile-two-player-v1",StringComparer.Ordinal);
            _mobileTwoPlayerCrossMapEnabled=args.Contains("--mobile-two-player-crossmap-v1",StringComparer.Ordinal);
            if(_mobileTwoPlayerCrossMapEnabled && (!_mobileOrdinaryCreatureEnabled || !_mobileRepeatedEnabled || _mobileTwoPlayerEnabled || _mobileCrossMapEnabled || _mobileNpcWalkEnabled || _mobileOwnerHpFixtureEnabled || _mobileOnePathEnabled || args.Count(a=>a=="--mobile-two-player-crossmap-v1")!=1))throw new InvalidOperationException("mobile_two_player_crossmap_cli_conflict");
            if(_mobileTwoPlayerEnabled&&(!_mobileOrdinaryCreatureEnabled||!_mobileRepeatedEnabled||_mobileCrossMapEnabled||_mobileNpcWalkEnabled||_mobileOwnerHpFixtureEnabled||args.Count(a=>a=="--mobile-two-player-v1")!=1))throw new InvalidOperationException("mobile_two_player_cli_conflict");
            if(_mobileNpcWalkEnabled && (!_mobileOrdinaryCreatureEnabled || !_mobileRepeatedEnabled || _mobileCrossMapEnabled || args.Count(a=>a=="--mobile-npc-walk-demo-v1")!=1))
                throw new InvalidDataException("mobile_npc_walk_profile_conflict");
            _mobileFemaleProfileEnabled=MobileFemaleProfileLaunchOptions.Parse(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileRepeatedEnabled);
            _mobileFemaleEquipmentEnabled=MobileFemaleProfileLaunchOptions.Equipment(args,_mobileFemaleProfileEnabled);
            _mobileFemaleTwoPlayerEnabled=MobileFemaleProfileLaunchOptions.TwoPlayer(args,_mobileFemaleEquipmentEnabled);
            _mobileMultiCornerPathEnabled=MobileMultiCornerPathLaunchOptions.Parse(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileRepeatedEnabled);
            _mobileBladeActionDemoEnabled=MobileTumoDemoLaunchOptions.Parse(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileRepeatedEnabled);
            _mobileBladeRootCombatEnabled=MobileBladeRootCombatLaunchOptions.Parse(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileRepeatedEnabled);
            _mobileBladeRootFieldEnabled=MobileBladeRootFieldLaunchOptions.Parse(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileRepeatedEnabled);
            _mobileBladeRootEnduranceEnabled=MobileBladeRootEnduranceLaunchOptions.Parse(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileRepeatedEnabled);
            if(_mobileBladeRootCombatEnabled||_mobileBladeRootFieldEnabled||_mobileBladeRootEnduranceEnabled)
            {
                // External data is deliberately not loaded from a compiled fallback or Lua.
                // Works with Godot byte-loaded assemblies and exported projects alike.
                // GlobalizePath(res://) is not an exported-file path. Keep this data external.
                string costPath=OS.HasFeature("editor")?ProjectSettings.GlobalizePath("res://config/runtime-skill-costs.json"):Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!,MobileSkillRuntimeConfiguration.RelativePath);
                try
                {
                    if(MobileSkillRuntimeConfiguration.IsInitialized)throw new InvalidDataException("skill_cost_configuration_loaded_before_godot_bootstrap");
                    MobileSkillRuntimeConfiguration.InitializeFromFile(costPath);
                }
                catch(Exception error) when(error is IOException or InvalidDataException or UnauthorizedAccessException)
                {GD.PushError("SKILL_COST_CONFIGURATION_FAILED path="+costPath+" reason="+error.Message);throw new InvalidDataException("skill_cost_configuration_unavailable:"+error.Message,error);}
                GD.Print("SKILL_COST_CONFIGURATION identity="+MobileSkillRuntimeConfiguration.Current.Identity+" source="+MobileSkillRuntimeConfiguration.Current.SourceProfile+" firstExplicitBootstrap=true path="+costPath);
            }
            _configuredEquipmentCombatLaunchEnabled=Jianxia2.Shared.ConfiguredWeaponCombatLaunch.ClientEnabled(args,_worldProfile==BusinessWorldProfile.MobileDecompressedBootstrapV1,_mobileBladeRootEnduranceEnabled&&_mobileEquipmentCrossMapEnabled&&_mobileRepeatedEnabled&&_mobileMultiCornerPathEnabled,ConfiguredEquipmentCombatEnabled);
            _mobileTaskValueNotificationsEnabled = MobileTaskValueNotificationLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1);
            if (_mobileTaskValueNotificationsEnabled) GD.Print("NEW task-value notifications requested; requires an explicitly enabled compatible server and authentication acceptance. Unsupported versions are not downgraded automatically.");
            _mobileNpcDialogueEnabled = MobileNpcDialogueLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileEquipmentCrossMapEnabled);
            if (_mobileNpcDialogueEnabled) GD.Print("NEW NPC network test enabled: explicit rendered Li Fengshou click or facade calls with the retained NPC menu; no automatic RPC. Host must separately enable bounded NPC dialogue.");
            _mobileManualLevelUpEnabled = MobileManualLevelUpLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileEquipmentCrossMapEnabled);
            if (_mobileManualLevelUpEnabled) GD.Print("NEW manual level-up requested: original role button sends 622; bounded equipment-crossmap Host must explicitly accept. Server attributes alone establish progression.");
            _mobileStarter261Enabled = MobileStarter261LaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileEquipmentCrossMapEnabled, _mobileManualLevelUpEnabled);
            if (_mobileStarter261Enabled) GD.Print("NEW finite Starter261 requested: click the actual nearby Ye Sou; only accepted server receipts and own attributes establish task reward and progress.");
            _mobileCombatPracticeEnabled = MobileCombatPracticeLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileEquipmentCrossMapEnabled, _mobileManualLevelUpEnabled, _mobileStarter261Enabled);
            if (_mobileCombatPracticeEnabled) GD.Print("NEW explicit combat practice requested; actual Ye Sou lesson receipt is required before original skill input can cast.");
            _mobileCombatDensityEnabled = MobileCombatDensityLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            if (_mobileCombatDensityEnabled) GD.Print("NEW combat density requested: three original humanoid spawn identities require exact server acceptance; each target retains independent creation and death state.");
            _mobileCombatSecondEnabled = MobileCombatSecondLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            if (_mobileCombatSecondEnabled) GD.Print("NEW second combat lesson requested; original Jiaye presentation remains gated by actual server learning and cast receipts.");
            _mobileCombatFuhuEnabled = MobileCombatFuhuLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileCombatFuhuTimingEnabled = MobileCombatFuhuTimingLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled, _mobileCombatFuhuEnabled);
            _mobileCombatLuohanTimingEnabled = MobileCombatLuohanTimingLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileCombatLuohanStopEnabled = MobileCombatLuohanStopLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled, _mobileCombatLuohanTimingEnabled);
            _mobileCombatJiayeTimingEnabled = MobileCombatJiayeTimingLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled, _mobileCombatSecondEnabled);
            _mobileCombatJiayeStopEnabled = MobileCombatJiayeStopLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled, _mobileCombatJiayeTimingEnabled);
            _mobileCombatFuhuStopEnabled = MobileCombatFuhuStopLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled, _mobileCombatFuhuTimingEnabled);
            _mobileCombatBasicAttackEnabled = MobileCombatBasicAttackLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileGsNpcHealthV2Enabled = MobileGsNpcHealthLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatBasicAttackEnabled);
            _mobileRemoteCombatPreviewEnabled = MobileRemoteCombatPreviewLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileRemoteCombatJiayePreviewEnabled = MobileRemoteCombatJiayePreviewLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileRemoteCombatPreviewEnabled);
            _mobileRemoteCombatFuhuPreviewEnabled = MobileRemoteCombatFuhuPreviewLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileRemoteCombatPreviewEnabled);
            if (_mobileCombatFuhuEnabled) GD.Print("NEW Fuhu practice requested: real learned46 and MP85 gate the original third HUD slot. Original animation is supported; Hit Sprite19 remains unresolved.");
            _mobileIronSpearEnabled = MobileIronSpearLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileEquipmentCrossMapEnabled, _mobileStarter261Enabled, _mobileCombatPracticeEnabled);
            _mobileWeaponSupplyEnabled = MobileWeaponSupplyLaunchOptions.Parse(args, _mobileIronSpearEnabled);
            _mobileWeaponInstanceEnabled = MobileWeaponInstanceLaunchOptions.Parse(args, _mobileWeaponSupplyEnabled);
            _mobileEquipmentCombatEnabled = MobileEquipmentCombatLaunchOptions.Parse(args, _mobileWeaponInstanceEnabled, _mobileCombatPracticeEnabled);
            if(_mobileEquipmentCombatEnabled) GD.Print("NEW fresh EquipmentCombat: explicit five10, source stat projection, GS35 magic branch only. Spear/bow physical stats change, GS35 damage does not. Other skills and BasicAttack unavailable.");
            _mobileCombatWeituoEnabled = MobileCombatWeituoLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileCombatDaxumiEnabled = MobileCombatDaxumiLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled, _mobileCombatWeituoEnabled);
            _mobileCombatWenshuEnabled = MobileCombatWenshuLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            if (_mobileCombatWenshuEnabled) GD.Print("NEW Wenshu practice requested: saved39 gates the original fourth HUD slot; each actual authorized hit owns its own source effect.");
            _mobileCombatMedicineEnabled = MobileCombatMedicineLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileCombatHpMedicineEnabled = MobileCombatHpMedicineLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatMedicineEnabled);
            if (_mobileCombatHpMedicineEnabled) GD.Print("NEW HP medicine requested: actual server HP and slot7 inventory only; original single-use88.");
            if (_mobileCombatMedicineEnabled) GD.Print("NEW practice medicine requested: real receipt inventory and MP only; original single-use88.");
            _mobileCombatWanderEnabled = MobileCombatWanderLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            _mobileCombatDensityWanderEnabled = MobileCombatDensityWanderLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatWanderEnabled, _mobileCombatDensityEnabled);
            _mobileCombatMedicineShortcutEnabled = MobileMedicineShortcutLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatMedicineEnabled);
            if (_mobileCombatMedicineShortcutEnabled) GD.Print("NEW medicine shortcut1 requested: actual433/434 configuration and real2900-to88 use only.");
            _mobileCombatHpMedicineShortcutEnabled = MobileHpMedicineShortcutLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatHpMedicineEnabled, _mobileCombatMedicineShortcutEnabled);
            if (_mobileCombatHpMedicineShortcutEnabled) GD.Print("NEW fixed HP shortcut2 requested: original item2/slot31 manual mapping, original433/434, real single-use88; confirmed exhaustion clears HP binding.");
            _mobileCombatFieldEnabled = MobileCombatFieldLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatDensityEnabled);
            if (_mobileCombatFieldEnabled) GD.Print("NEW combat field requested: 29 exact original humanoid spawn identities require server acceptance; actual per-object creation, HP and death remain authoritative.");
            _mobileCombatFieldWanderEnabled = MobileCombatFieldWanderLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatDensityWanderEnabled, _mobileCombatFieldEnabled);
            if (_mobileCombatWanderEnabled) GD.Print(_mobileCombatFieldWanderEnabled ? "NEW field wander requested: 29 actual source owners drive215/217; private occupancy is nonblocking, no mutual avoidance." : _mobileCombatDensityWanderEnabled ? "NEW density wander requested: actual28732/28733/28734 received215/217 drives existing source locomotion; other Field targets stay static." : "NEW single-target wander requested: only actual28732 received215/217 drives existing source locomotion.");
            _mobileCombatRetaliationEnabled = MobileCombatRetaliationLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatPracticeEnabled);
            if (_mobileCombatRetaliationEnabled) GD.Print("NEW nonlethal combat retaliation requested: server damage receipts drive completion feedback; actual85 alone updates displayed HP.");
            _mobileCombatChaseEnabled = MobileCombatChaseLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatWanderEnabled, _mobileCombatRetaliationEnabled);
            if (_mobileCombatChaseEnabled) GD.Print("NEW bounded received-hit chase requested: single actual28732, first positive-hit owner, same-map 20s expiry.");
            _mobileCombatDensityChaseEnabled = MobileCombatDensityChaseLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatChaseEnabled, _mobileCombatDensityWanderEnabled);
            if (_mobileCombatDensityChaseEnabled) GD.Print("NEW exact three-target received-hit chase requested: actual28732/28733/28734; actor and NPC ownership remain exclusive.");
            _mobileCombatReviveEnabled = MobileCombatReviveLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatRetaliationEnabled);
            if (_mobileCombatReviveEnabled) GD.Print("NEW finite Hero death and same-place practice revive requested; original159 requests and actual172 plus positive85 alone restore input.");
            _mobileCombatRemoteLifeEnabled = MobileCombatRemoteLifeLaunchOptions.Parse(args, _worldProfile == BusinessWorldProfile.MobileDecompressedBootstrapV1, _mobileCombatReviveEnabled);
            if (_mobileCombatRemoteLifeEnabled) GD.Print("NEW same-map remote Player life requested: current known171/172 drives original death/idle; actual85 alone updates observer health. Server acceptance is required.");
            if (_mobileOwnerHpFixtureEnabled) GD.Print("HP同步测试数据 / fixture: no combat or saved progress mutation.");
            var ports = args.Select((value, index) => (value, index)).Where(x => x.value == "--business-port").ToArray();
            if (ports.Length > 1 || ports.Length == 1 && (ports[0].index + 1 >= args.Length ||
                !int.TryParse(args[ports[0].index + 1], out _port) || _port is < 1 or > 65535))
                throw new InvalidDataException("business_port_flag_invalid");
            if(_mobileTaskFlowVersion!=0&&(_worldProfile!=BusinessWorldProfile.MobileDecompressedBootstrapV1||
                !_mobileEquipmentCrossMapEnabled||!_mobileStarter261Enabled||!_mobileManualLevelUpEnabled||
                _mobileCombatPracticeEnabled||_mobileCombatBasicAttackEnabled||_mobileCombatMedicineEnabled||_mobileCombatHpMedicineEnabled||
                _mobileWeaponSupplyEnabled||_mobileWeaponInstanceEnabled||_mobileEquipmentCombatEnabled||_mobileBladeActionDemoEnabled||
                _mobileBladeRootCombatEnabled||_mobileBladeRootFieldEnabled||_mobileBladeRootEnduranceEnabled))
                throw new InvalidDataException("mobile_task_v3_profile_combination_unsupported");
            if(_mobileRegisteredSkillTargetsEnabled&&(_worldProfile!=BusinessWorldProfile.MobileDecompressedBootstrapV1||
                !_mobileBladeRootEnduranceEnabled||!_mobileEquipmentCrossMapEnabled||!_mobileRepeatedEnabled||!_mobileMultiCornerPathEnabled||
                _mobileGsNpcHealthV2Enabled||_mobileTaskFlowVersion!=0))
                throw new InvalidDataException("registered_targets_require_isolated_endurance");
            if (_mobileSourceWorldConfiguration is not null)
            {
                _mobileRepeatedEnabled = true; _mobileOrdinaryCreatureEnabled = true; _mobileTwoPlayerCrossMapEnabled = true;
                GD.Print(MobileSourceWorldLaunchOptions.Notice + "；仅完整服务器实际名单可显示，不启用普通攻击、技能、AI、掉落或复活。");
            }
            _worldProfileConfigured = true;
            return true;
        }
        catch (InvalidDataException error)
        {
            _worldProfileRejected = true;
            SetPhysicsProcess(false); // Rejected startup has no world/presentation owner.
            _ui = new() { BusinessUiEnabled = true, AdventureUiEnabled = true }; AddChild(_ui);
            _ui.ShowBusinessLogin("启动参数无效，未连接服务器：" + (error.Message == MobileBladeActionContract.LegacyReplacementError ? MobileTumoDemoView.LegacyNotice : error.Message));
            return false;
        }
    }

    private void InitializeMobileBootstrap()
    {
        _ui = new() { BusinessUiEnabled = true, AdventureUiEnabled = true, MobileBootstrapUiEnabled = true, MobileOnePathUiEnabled = _mobileOnePathEnabled, MobileRepeatedUiEnabled = _mobileRepeatedEnabled, MobileOwnerHpFixtureEnabled = _mobileOwnerHpFixtureEnabled, MobileFemaleProfileUiEnabled = _mobileFemaleProfileEnabled }; AddChild(_ui);
        _adventure = new(); AddChild(_adventure);
        InitializeMobileEquipment();
        InitializeMobileLifeSkillJournal();
        InitializeMobileTaskJournal();
        InitializeMobilePortalWalk();
        InitializeMobileCombat();
        InitializeMobileTumoDemoUi();
        _ui.Authenticate += Authenticate; _ui.Logout += Logout; _ui.Request += OnRequest;
        _ui.Reconnect += RetryMobileReconnect;
        _ui.BusinessAuthenticationCancelled += CancelPendingAuthentication;
        _ui.AdventureCreateRequested += MobileCreateCharacter;
        _ui.AdventureCreationCancelled += MobileCancelCreation;
        _ui.AdventureLeaveRequested += LeaveCharacter;
        _adventure.MobileGeometryLoaded += MobileGeometryLoaded;
        _adventure.Changed += MobilePresentationChanged;
        _ui.ShowBusinessLogin(_mobileSourceWorldConfiguration is not null ? MobileSourceWorldLaunchOptions.Notice + " · 独立测试档；仅显示服务器成功建立的原GS配置实例；不是完整原版战斗。" : _mobileBladeRootEnduranceEnabled ? "NEW 单个耐打目标试验 · 独立新档；I装本档戒刀，图8手动选无赖，K选刀法、1提交；测试血量策略待服务器确认" : _mobileBladeRootFieldEnabled ? "NEW 野外29人形怪单主根试验 · 独立新档；I装本档戒刀，K选刀法；图8手动选当前目标、1提交。原机制未完整" : _mobileBladeRootCombatEnabled ? "NEW 两刀单主根试验战斗 · 独立新档；先I装备真戒刀，K选刀法、1提交；真实耗蓝与目标生命，原机制未完整" : _mobileBladeActionDemoEnabled ? "NEW 刀法动作演示v2 · 新档真戒刀；K明确选择屠魔或无怖、1提交；真实耗蓝，无伤害" : _mobileFemaleTwoPlayerEnabled ? "NEW 双女侠外观互看 · 两个不同账号/角色；泉州野叟领三武器；仅一位远端，无战斗" : _mobileFemaleEquipmentEnabled ? "NEW 女侠三武器外观测试 · 新档泉州；点击野叟领取，I键打开背包装备；不启用战斗" : _mobileFemaleProfileEnabled ? "NEW 女侠10212展示与移动 · 仅新建女角色/泉州；空格停止。无任务、战斗或装备领取" : _mobileOwnerHpFixtureEnabled ? "HP同步测试数据 / fixture：非真实战斗，不修改保存进度" : _mobileRepeatedEnabled ? "NEW 连续点击有限验证 · 空格停止；预测位置可能偏离服务端" : _mobileOnePathEnabled ? "移动包单路径验证 · 每次选角可点击移动一次；空格主动停止" : "移动包静态引导 · 注册或登录后创建男侠1011；暂未开放移动与战斗");
    }

    private readonly MobileSelectionRejectionNotice _mobileSelectionRejectionNotice = new();

    private void MobileRetireConnection(bool preserveReconnect = false)
    {
        _mobileSelectionRejectionNotice.Clear();
        CancelMobileNpcApproach(); ResetMobileTumoDemoUi(); ResetMobileCombat(endShortcutSession: true); ResetMobileHeroLife(); ResetMobileMedicine(); CloseMobileIronSpearClaim(); CloseMobileFemaleEquipment();
        if (!preserveReconnect) _mobileReconnect.Clear();
        CloseMobileTaskJournal();
        var retired = _mobile; _mobile = null;
        _connectionGeneration++; _authenticationGeneration++;
        // Retire protocol ownership before hiding or cancelling the renderer.
        retired?.Dispose(); _connection = null!;
        // Retired map navigation must not survive a failed transfer or reconnect.
        _mobileNavigationOwner = null; _mobileRepeatedNavigationOwner = null; _mobileMotionTime = 0;
        _ui.ResetMobileEquipment();
        _adventure?.Clear(false); _mobileShownMap = null; _mobileLoadStarted = 0;
        _mobileAuthIntent = _mobileSelectIntent = _mobileListIntent = _mobileCatalogIntent =
            _mobileCreateIntent = _mobileLeaveIntent = _mobileLogoutIntent = null;
        _mobileSelectingCharacter = _selected = 0;
        _authPending = _authenticated = _leaving = _logoutPending = _mobileConnecting = false;
        _mobileCatalog = null; _ui?.ResetAdventureCreation(); _ui?.ResetBusinessUi();
    }

    private async void MobileAuthenticate(string user, string password, bool register)
    {
        if (_mobileExiting || _authPending || _authenticated || _logoutPending) return;
        MobileRetireConnection(); _authPending = _mobileConnecting = true;
        var owner = CreateMobileClient();
        _mobile = owner; _connection = owner.Connection; // diagnostic-only reference in this profile
        long generation = _connectionGeneration;
        _ui.ClearBusinessPassword();
        bool connected = await owner.ConnectAsync("127.0.0.1", _port);
        if (_mobileExiting || !ReferenceEquals(owner, _mobile) || generation != _connectionGeneration) return;
        _mobileConnecting = false;
        if (!connected) { MobileConnectionLost("无法连接本机移动包引导服务器"); return; }
        _mobileAuthIntent = MobileSend(register ? Op.AuthRegister : Op.AuthLogin,
            new AuthRequest { Username = user, Password = password });
    }

    private string? MobileSend(ushort opcode, Versioned request)
    {
        if (_mobileExiting || _mobile is not { } owner) return null;
        try { return owner.SendControl(opcode, request); }
        catch (InvalidOperationException) { MobileConnectionLost("移动包引导请求未能发送，请重新登录"); return null; }
    }

    private void MobileOnRequest(ushort opcode, object request)
    {
        if (!_authenticated || _leaving || _logoutPending || _mobile is not { Phase: MobileBootstrapPhase.Authenticated }) return;
        if (opcode == Op.CharacterSelect && request is CharacterSelectRequest selection && selection.CharacterId != 0 &&
            _mobileSelectIntent is null && _mobileCreateIntent is null)
        {
            _mobileSelectionRejectionNotice.Clear(); _ui.ClearMobileLoginNotice();
            _mobileSelectingCharacter = selection.CharacterId;
            _mobileReconnect.RememberCharacter(selection.CharacterId);
            _mobileListIntent = _mobileCatalogIntent = null; _mobileCatalog = null; _ui.ResetAdventureCreation();
            _mobileSelectIntent = MobileSend(opcode, selection);
            _ui.SetBusinessBusy(_mobileSelectIntent is not null);
        }
        else if (opcode == Op.CharacterList && request is EmptyRequest) MobileRequestList();
        // Every other legacy/UI request is outside this static capability set.
    }

    private void MobileRequestList()
    {
        if (_authenticated && !_leaving && !_logoutPending && _mobileListIntent is null &&
            _mobile is { Phase: MobileBootstrapPhase.Authenticated })
            _mobileListIntent = MobileSend(Op.CharacterList, new EmptyRequest());
    }
    private void MobileRequestCatalog(string? selectionRejection = null, uint rejectedCharacter = 0)
    {
        if (_authenticated && !_leaving && !_logoutPending && _mobileCatalogIntent is null && _mobileCreateIntent is null &&
            _mobile is { Phase: MobileBootstrapPhase.Authenticated } catalogOwner)
        {
            _mobileCatalogIntent = MobileSend(AdventureOp.CreationCatalogRequest, new EmptyRequest());
            _mobileSelectionRejectionNotice.Bind(new(catalogOwner.InstanceId, catalogOwner.ConnectionGeneration,
                catalogOwner.AuthenticationGeneration, rejectedCharacter), _mobileCatalogIntent, selectionRejection);
            _ui.SetAdventureCreationBusy(_mobileCatalogIntent is not null);
        }
    }

    private void MobileCreateCharacter(string name, uint appearance, string gender)
    {
        name = name.Trim();
        if (!_authenticated || _leaving || _logoutPending || _mobileCreateIntent is not null ||
            _mobile is not { Phase: MobileBootstrapPhase.Authenticated } || _mobileCatalog is not { Enabled: true, CanCreate: true } catalog ||
            !MobileCreationProfile.Matches(appearance,gender,_mobile.FemaleProfileAccepted) || name.Length is < 2 or > 16 ||
            catalog.Choices.Count(c => MobileCreationProfile.Matches(c.AppearanceId,c.Gender,_mobile.FemaleProfileAccepted)) != 1) return;
        var choice = catalog.Choices.Single(c => MobileCreationProfile.Matches(c.AppearanceId,c.Gender,_mobile.FemaleProfileAccepted));
        var policy = AdventureEnvelope.ChoicePolicy(catalog, choice);
        if (_mobileCreation is not { } prior || prior.Account != _mobileAccount || prior.Name != name ||
            prior.Policy != policy.Id || prior.PolicyVersion != policy.Version)
            _mobileCreation = new(_mobileAccount, name, policy.Id, policy.Version, Guid.NewGuid().ToString("N"));
        var intent = _mobileCreation;
        _mobileCreateIntent = MobileSend(AdventureOp.Create, new AdventureCreateRequest {
            CreationId = intent.Id, Name = name, AppearanceId = appearance, Gender = gender,
            PolicyId = intent.Policy, PolicyVersion = intent.PolicyVersion });
        _ui.SetAdventureCreationBusy(_mobileCreateIntent is not null);
    }

    private void MobileCancelCreation()
    {
        // Cancellation retires UI intent only. An accepted server create survives;
        // the new list request observes authoritative state after that request.
        _mobileSelectionRejectionNotice.Clear();
        _mobileCreateIntent = _mobileCatalogIntent = null; _mobileCatalog = null;
        _ui.ResetAdventureCreation(); MobileRequestList();
    }

    private void MobileLeaveCharacter()
    {
        if (!_authenticated || _leaving || _logoutPending || _mobile is not { } owner ||
            owner.Phase is not (MobileBootstrapPhase.Selecting or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter or MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad)) return;
        _mobileReconnect.ForgetCharacter();
        _leaving = true; ResetMobileTumoDemoUi();
        _mobileLeaveIntent = MobileSend(Op.CharacterLeave, new EmptyRequest()); // retires facade scope first
        if (_mobileLeaveIntent is null) return;
        _ui.ResetMobileEquipment(); ResetMobileHeroLife();
        _adventure.Clear(false); _mobileShownMap = null; _mobileLoadStarted = 0;
        _mobileSelectIntent = null; _mobileSelectingCharacter = _selected = 0;
        _ui.SetBusinessBusy(true); _ui.SetStatus("正在返回角色列表…");
    }

    private void MobileLogout()
    {
        _mobileReconnect.Clear();
        if (_logoutPending) return;
        if (!_authenticated || _mobile is null) { MobileConnectionLost("已取消登录"); return; }
        _logoutPending = true; ResetMobileTumoDemoUi();
        _mobileLogoutIntent = MobileSend(Op.Logout, new EmptyRequest()); // retires facade scope first
        if (_mobileLogoutIntent is null) return;
        _ui.ResetMobileEquipment();
        _adventure.Clear(false); _mobileShownMap = null; _mobileLoadStarted = 0;
        _mobileSelectIntent = _mobileListIntent = _mobileCatalogIntent = _mobileCreateIntent = _mobileLeaveIntent = null;
        _selected = _mobileSelectingCharacter = 0;
        _ui.ResetBusinessUi(); _ui.ShowBusinessLogin("正在退出登录…");
    }
    private void MobileConnectionLost(string message)
    {
        MobileRetireConnection();
        if (!_mobileExiting) _ui.ShowBusinessLogin(message);
    }

    private void ProcessMobileBootstrap(double delta)
    {
        try { ProcessMobileBootstrapCore(delta); }
        catch (Exception error)
        {
            // Capture only bounded state before failure retires the presentation scope.
            var failurePhase = _mobile?.Phase.ToString() ?? "none";
            var failureMap = _mobile?.Presentation.Map?.ResourceMapId ?? 0;
            // Exception messages from resource parsers can contain paths or payload data.
            // Only exact, application-owned reason codes may cross this diagnostic boundary.
            var failureReason = error.Message switch
            {
                "mobile_navigation_identity" => "mobile_navigation_identity",
                "mobile_navigation_map_missing" => "mobile_navigation_map_missing",
                "navigation_payload_too_large" => "navigation_payload_too_large",
                "navigation_expansion_limit" => "navigation_expansion_limit",
                "invalid_navigation_vertices" => "invalid_navigation_vertices",
                "invalid_navigation_coordinate" => "invalid_navigation_coordinate",
                "navigation_polygon_limit" => "navigation_polygon_limit",
                "invalid_native_polygon" => "invalid_native_polygon",
                "navigation_index_limit" => "navigation_index_limit",
                "empty_navigation" => "empty_navigation",
                "degenerate_navigation_polygon" => "degenerate_navigation_polygon",
                "nonconvex_navigation_polygon" => "nonconvex_navigation_polygon",
                "navigation_spatial_limit" => "navigation_spatial_limit",
                "navigation_portal_limit" => "navigation_portal_limit",
                "invalid_navigation_portal" => "invalid_navigation_portal",
                "invalid_portal_index" => "invalid_portal_index",
                "portal_outside_polygons" => "portal_outside_polygons",
                "invalid_navigation_index" => "invalid_navigation_index",
                "nonmanifold_navigation_edge" => "nonmanifold_navigation_edge",
                "mobile_render_position_nonfinite" => "mobile_render_position_nonfinite",
                _ => "redacted"
            };
            _mobile?.FailPresentation("mobile_ui_presentation_failure");
            GD.PushError($"MOBILE_UI_FAILED kind={error.GetType().Name} reason={failureReason} phase={failurePhase} map={failureMap}");
            MobileRetireConnection();
            try { _ui.ShowBusinessLogin("移动包界面或资源载入失败，连接已关闭"); }
            catch (Exception loginError) { GD.PushError("MOBILE_LOGIN_UI_FAILED kind=" + loginError.GetType().Name); }
        }
    }
    private void ProcessMobileBootstrapCore(double delta)
    {
        ProcessMobileReconnect();
        if (_mobile is not { } owner || _mobileExiting || _mobileConnecting) return;
        owner.Pump(); // Sole receive queue and keepalive driver, including asset loading.
        ProcessMobileHeroLifeGate(owner);
        ProcessMobileMedicine();
        ProcessMobileIronSpear();
        ProcessMobileTaskJournal();
        if (!MobileHeroActionsBlocked)
        { ProcessMobileEquipment(); ProcessMobileLifeSkillJournal(); ProcessMobileFemaleEquipment(); ProcessMobileRootWeapons(); }
        if (!ReferenceEquals(owner, _mobile)) return;
        if (owner.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)
        { if (!TryMobileReconnect(owner)) MobileConnectionLost("移动包引导连接已关闭：" + BoundedMobileReason(owner.Failure)); return; }
        if (!MobileHeroActionsBlocked) ProcessMobileNpcDialogue(); // Completed RPC view only; never drains receive queues.
        _ui.UpdateMobileSystemChat(owner.Phase == MobileBootstrapPhase.InMap && !_leaving && !_logoutPending ? owner.SystemAnnouncementSnapshot : null);
        while (ReferenceEquals(owner, _mobile) && owner.ControlReplies.TryDequeue(out var reply)) MobileHandleControl(reply);
        if (!ReferenceEquals(owner, _mobile)) return;
        long now = System.Environment.TickCount64;
        if (owner.OnePath is { } motion)
        {
            if (!ReferenceEquals(_mobileNavigationOwner, motion))
            {
                var definition = (owner.Presentation.Map ?? throw new InvalidDataException("mobile_navigation_map_missing")).Definition;
                motion.SetNavigation(MobileOnePathState.LoadNavigation(ProjectSettings.GlobalizePath(definition.ResourceDirectory + "/navigation.json.gz"), definition));
                _mobileNavigationOwner = motion; _mobileMotionTime = now;
            }
            owner.AdvanceOnePath(Math.Max(0, now - _mobileMotionTime) / 1000d);
        }
        if (owner.RepeatedPath is { } repeated)
        {
            if (!ReferenceEquals(_mobileRepeatedNavigationOwner, repeated))
            {
                var definition = (owner.Presentation.Map ?? throw new InvalidDataException("mobile_navigation_map_missing")).Definition;
                repeated.SetNavigation(MobileOnePathState.LoadNavigation(ProjectSettings.GlobalizePath(definition.ResourceDirectory + "/navigation.json.gz"), definition));
                _mobileRepeatedNavigationOwner = repeated; _mobileMotionTime = now;
            }
            owner.AdvanceRepeated(delta);
        }
        if (!MobileHeroActionsBlocked) ProcessMobileNpcApproach(); // Exact reached operation, after its ordered49 is queued.
        _mobileMotionTime = now;
        var snapshot = owner.Presentation;
        if (snapshot.Map is { } map)
        {
            if (_mobileShownMap != map)
            {
                _mobileShownMap = map; _mobileLoadStarted = System.Environment.TickCount64;
                _ui.ShowMobileBootstrapWorld(map);
            }
            _adventure.ApplyMobileBootstrap(snapshot);
            // Presentation callbacks may synchronously close this connection.
            // Do not repopulate the cleared scene/UI with its retired snapshot.
            if (!ReferenceEquals(owner, _mobile)) return;
            _adventure.ApplyMobileHeroLife(owner);
            if(owner.EquipmentInventoryEnabled && owner.EquipmentState is {} equipment && _adventure.MobileBinding is {} equipmentBinding)
                _adventure.ApplyMobileEquipment(equipmentBinding,equipment);
            _adventure.ApplyMobileWalkPortal(owner.EnableCrossMap);
            if (owner.HasOrdinaryNpcPresentation && owner.OrdinaryScope is { } ordinary && _adventure.GeometryReady)
            {
                try
                {
                    if (_adventure.ReconcileOrdinaryObjects(ordinary) is not null)
                        throw new InvalidDataException("mobile_ordinary_asset_failure");
                }
                catch (Exception error) when (error is InvalidOperationException or InvalidDataException)
                {
                    if (ReferenceEquals(owner, _mobile) && ReferenceEquals(owner.OrdinaryScope, ordinary))
                    { owner.FailPresentation("mobile_ordinary_presentation_failure"); MobileConnectionLost("普通场景对象载入失败，请重新登录后重试"); }
                    return;
                }
            }
            var presentationMotion = owner.TransitionMotion ?? (owner.RepeatedPath is { } rp
                ? new MobileMotionPresentation(rp.Motion.Position, rp.Motion.Direction, rp.Motion.Moving) : owner.OnePath?.Motion);
            _adventure.ApplyMobileMotion(presentationMotion);
            if(owner.RemotePlayerScope is { } remote && _adventure.GeometryReady)
            {
                try { if(_adventure.ReconcileRemotePlayers(remote) is not null)throw new InvalidDataException("remote_actor_failed"); }
                catch(Exception error) when(error is InvalidOperationException or InvalidDataException) { if(ReferenceEquals(owner,_mobile)&&ReferenceEquals(owner.RemotePlayerScope,remote)){ owner.FailPresentation("mobile_remote_presentation_failure"); MobileConnectionLost("远端玩家载入失败，请重新登录后重试"); } return; }
            }
            ProcessRemoteCombatPreview(owner);
            ProcessMobileTumoDemoUi();
            if (!MobileHeroActionsBlocked) ProcessMobileCombat();
            else DiscardMobileDeadCombatReceipts(owner, presentCompletion: true);
            ShowMobileHeroLife(owner);
            _ui.UpdateMobileBootstrapWorld(snapshot, _adventure.GeometryReady, _adventure.HeroReady, owner.HasOrdinaryNpcPresentation ? _adventure.OrdinaryNpcStatus : _adventure.MobileNpcStatus, owner.ClockPresentation, owner.ReadMapTravelGuide, owner.NextLevelExperienceCost, owner.ManualLevelUpAccepted,
                presentationMotion, owner.Phase == MobileBootstrapPhase.InMap && owner.Connection.Connected && owner.TransitionMotion is null &&
                (owner.RepeatedPath is { IsRetired: false } currentPath && currentPath.HeroGuid == snapshot.Hero?.Guid ||
                 owner.OnePath is { Ready: true } currentOne && currentOne.HeroGuid == snapshot.Hero?.Guid), owner.TaskFlowDomain);
            if (owner.Phase != MobileBootstrapPhase.AwaitingLoad && !_adventure.HeroReady && System.Environment.TickCount64 - _mobileLoadStarted > MobileLoadTimeoutMilliseconds)
            { owner.FailPresentation("mobile_ui_loading_timeout"); MobileConnectionLost("静态场景载入超时，请重新登录后重试"); }
        }
        else if (_mobileShownMap is not null && owner.Phase != MobileBootstrapPhase.AwaitingLoad)
        {
            ResetMobileTumoDemoUi(); ResetMobileCombat(); ResetMobileHeroLife();
            _ui.ResetMobileEquipment();
        _adventure.Clear(false); _mobileShownMap = null; _mobileLoadStarted = 0; _selected = 0;
            if (!_leaving && !_logoutPending) MobileRequestList();
        }
    }

    private void MobileHandleControl(MobileControlReply reply)
    {
        // Values are already decoded, envelope-validated and correlated by the facade.
        // No call to Handle/HandleAction/Json and no secondary network pending map.
        if (!MobileControlShapeValid(reply.Value,_mobile?.FemaleProfileAccepted == true))
        { _mobile?.FailPresentation("mobile_ui_control_shape_invalid"); MobileConnectionLost("服务器控制结果无效，请重新登录核对状态"); return; }
        switch (reply.Value)
        {
            case AuthResult auth when auth.RequestId == _mobileAuthIntent:
                _mobileAuthIntent = null; _authPending = false;
                if (HandleMobileResumeAuth(auth)) return;
                if (!auth.Success) { _ui.SetStatus(BoundedMobileReason(auth.Error), true); return; }
                _authenticated = true; _mobileAccount = auth.Username;
                _mobileReconnect.RememberLogin(auth.Username, auth.Token);
                _ui.BeginAdventureAccount(); _ui.ShowCharacters(auth.Characters, _mobileAccount); MobileRequestCatalog(); return;
            case CharacterListResult list when list.RequestId == _mobileListIntent && _mobile is { Phase: MobileBootstrapPhase.Authenticated }:
                _mobileListIntent = null;
                if (!list.Success) { _ui.SetStatus(BoundedMobileReason(list.Error), true); return; }
                _ui.ResetBusinessUi(); _ui.ShowCharacters(list.Characters, _mobileAccount); MobileRequestCatalog(); return;
            case AdventureCreationCatalog catalog when catalog.RequestId == _mobileCatalogIntent && _mobile is { Phase: MobileBootstrapPhase.Authenticated } catalogOwner:
                string? selectionNotice = _mobileSelectionRejectionNotice.Consume(new(catalogOwner.InstanceId,
                    catalogOwner.ConnectionGeneration, catalogOwner.AuthenticationGeneration, _ui.MobileSelectedCharacter), catalog.RequestId);
                _mobileCatalogIntent = null;
                if (catalog.Choices is null || catalog.Choices.Count > 1 || catalog.Choices.Any(c => c is null || !MobileCreationProfile.Matches(c.AppearanceId,c.Gender,catalogOwner.FemaleProfileAccepted)) ||
                    catalog.Enabled && catalog.CanCreate && catalog.Choices.Count != 1)
                { _mobile?.FailPresentation("mobile_ui_creation_catalog_unsupported"); MobileConnectionLost("服务器创建目录不符合静态引导协议"); return; }
                _mobileCatalog = catalog; _ui.SetAdventureCreationCatalog(catalog);
                // The confirmed catalog rebuild hides the old source notice.
                if (selectionNotice is not null) _ui.SetStatus(selectionNotice, true);
                return;
            case AdventureCreateResult created when created.RequestId == _mobileCreateIntent && _mobile is { Phase: MobileBootstrapPhase.Authenticated }:
                _mobileCreateIntent = null; _ui.SetAdventureCreationBusy(false);
                if (!created.Accepted) { _ui.SetStatus("创建未完成：" + BoundedMobileReason(created.Code), true); return; }
                if (!created.Saved || created.CharacterId == 0 || created.Characters is null || !created.Characters.Any(c => c.Id == created.CharacterId))
                { _mobile?.FailPresentation("mobile_ui_create_result_invalid"); MobileConnectionLost("服务器创建结果无效，请重新登录核对角色列表"); return; }
                _mobileCreation = null; _ui.ShowCharacters(created.Characters, _mobileAccount);
                _ui.SelectAdventureCreatedCharacter(created.CharacterId); MobileRequestCatalog(); return;
            case ActionResult action:
                MobileHandleAction(action); return;
        }
    }

    private static bool MobileCharactersValid(IReadOnlyList<CharacterSummary>? characters) =>
        characters is not null && characters.Count <= 4 && characters.All(c => c is not null && c.Id != 0 && !c.Archived &&
            c.Name is { Length: > 0 and <= 64 } && !c.Name.Any(char.IsControl) && c.Level is >= 1 and <= 10000 &&
            c.Gender is "male" or "female" && c.Archetype is { Length: <= 64 }) &&
        characters.Select(c => c.Id).Distinct().Count() == characters.Count;
    private static bool MobileControlShapeValid(Versioned value, bool femaleProfile = false) => value switch
    {
        AuthResult a => a.Username is { Length: <= 64 } && (!a.Success || a.Username.Length > 0) && a.Error is { Length: <= 1024 } && MobileCharactersValid(a.Characters),
        CharacterListResult l => l.Error is { Length: <= 1024 } && MobileCharactersValid(l.Characters),
        AdventureCreationCatalog c => MobileCatalogValid(c,femaleProfile),
        AdventureCreateResult c => c.Code is { Length: <= 1024 } && MobileCharactersValid(c.Characters),
        ActionResult a => a.Error is { Length: <= 1024 },
        _ => false
    };

    private static bool MobileCatalogValid(AdventureCreationCatalog c, bool femaleProfile = false) =>
        MobileCreationProfile.CatalogValid(c,femaleProfile);

    private void MobileHandleAction(ActionResult action)
    {
        if (action.RequestOpcode == Op.CharacterSelect && action.RequestId == _mobileSelectIntent)
        {
            _mobileSelectIntent = null; _ui.SetBusinessBusy(false);
            if (action.Success) { _selected = _mobileSelectingCharacter; _mobileReconnect.SelectionComplete(); }
            else if (_mobileReconnect.Current == NewMobileReconnectState.Stage.Selecting)
            { MobileConnectionLost("原角色恢复未获确认，请重新登录"); return; }
            else
            {
                uint rejectedCharacter = _mobileSelectingCharacter; _mobileSelectingCharacter = 0;
                string notice = "选择角色未完成：" + BoundedMobileReason(action.Error);
                if (_ui.MobileSelectedCharacter == rejectedCharacter) _ui.SetStatus(notice, true);
                MobileRequestCatalog(notice, rejectedCharacter);
            }
        }
        else if (action.RequestOpcode == Op.CharacterLeave && action.RequestId == _mobileLeaveIntent)
        {
            _mobileLeaveIntent = null;
            if (!action.Success) { MobileConnectionLost("退出角色未获确认，请重新登录核对状态"); return; }
            _leaving = false; _ui.SetBusinessBusy(false); MobileRequestList();
        }
        else if (action.RequestOpcode == Op.Logout && action.RequestId == _mobileLogoutIntent)
        { MobileConnectionLost(action.Success ? "已退出登录" : "退出登录未获确认，连接已关闭"); }
        else if (action.RequestId == _mobileCreateIntent || action.RequestId == _mobileCatalogIntent)
        {
            if (action.RequestId == _mobileCreateIntent) _mobileCreateIntent = null;
            if (action.RequestId == _mobileCatalogIntent) { _mobileCatalogIntent = null; _mobileSelectionRejectionNotice.Clear(); }
            _ui.SetAdventureCreationBusy(false); _ui.SetStatus("创建入口暂不可用：" + BoundedMobileReason(action.Error), true);
        }
        else if (action.RequestId == _mobileListIntent)
        { _mobileListIntent = null; _ui.SetStatus("角色列表未取得：" + BoundedMobileReason(action.Error), true); }
        else if (action.RequestId == _mobileAuthIntent)
        { _mobileAuthIntent = null; _authPending = false; _ui.SetStatus("认证未完成：" + BoundedMobileReason(action.Error), true); }
    }

    private void MobileGeometryLoaded(MobileBootstrapViewBinding binding)
    {
        if (_mobileExiting || _leaving || _logoutPending || _mobile is not { } owner ||
            owner.InstanceId != binding.FacadeId || owner.ConnectionGeneration != binding.ConnectionGeneration ||
            owner.ScopeEpoch != binding.ScopeEpoch || owner.Presentation.Map is not { } map ||
            map.HeroGuid != binding.HeroGuid || map.InstanceGuid != binding.InstanceGuid ||
            _adventure.MobileBinding != binding || !_adventure.MobileReadyFor(binding)) return;
        if (owner.HasOrdinaryNpcPresentation && map.Definition.AllowsOrdinaryCreature)
        {
            if (owner.OrdinaryScope is not { } scope || !scope.Registry.Active) return;
            long authentication = owner.AuthenticationGeneration;
            _adventure.AttachOrdinaryObjects(scope, () => ReferenceEquals(_mobile, owner) &&
                owner.Connection.Connected && owner.ConnectionGeneration == binding.ConnectionGeneration &&
                owner.AuthenticationGeneration == authentication && owner.ScopeEpoch == binding.ScopeEpoch &&
                ReferenceEquals(owner.OrdinaryScope, scope));
        }
        if(owner.RemotePlayerScope is { } remote)
            _adventure.AttachRemotePlayers(remote,()=>ReferenceEquals(_mobile,owner)&&owner.Connection.Connected&&ReferenceEquals(owner.RemotePlayerScope,remote)&&owner.Presentation.Map==map);
        owner.CompleteMapLoad(binding.ScopeEpoch); // Idempotent; empty45 on this exact owner only.
    }
    private void MobilePresentationChanged(string phase, string message)
    {
        if (!MobileBootstrapEnabled || _mobile is null || _mobileExiting) return;
        if (phase == "failed")
        { _mobile.FailPresentation("mobile_ui_asset_failure"); MobileConnectionLost("原场景资源加载失败，请修复资源后重试"); return; }
        if (_ui.Page == "adventure") _ui.SetMobileBootstrapNotice(message);
    }
    private void MobileUnhandledInput(InputEvent e)
    {
        if (MobileHeroLifeInput(e)) return;
        if (MobileTumoDemoInput(e)) return;
        if(MobileCombatInput(e))return;
        if(MobileLifeSkillJournalInput(e))return;
        if(MobileTaskJournalInput(e))return;
        if(MobileEquipmentInput(e))return;
        if(MobileNpcInput(e))return;
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        {
            if (_mobile?.Phase is MobileBootstrapPhase.Selecting or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter or MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad)
                MobileLeaveCharacter();
            else if (_ui.ModalOpen) _ui.CloseModal();
            GetViewport().SetInputAsHandled();
        }
        if ((!_mobileOnePathEnabled && !_mobileRepeatedEnabled) || _ui.ModalOpen || _mobile?.Phase != MobileBootstrapPhase.InMap || !_adventure.HeroReady) return;
        if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click &&
            _adventure.TryMobileDestination(click.Position, out var destination))
        {
            CancelMobileNpcApproach();
            if (_mobileRepeatedEnabled ? _mobile.RequestRepeatedPath(new(destination.X, 0, destination.Z)) : _mobile.RequestOnePath(new(destination.X, 0, destination.Z))) GetViewport().SetInputAsHandled();
        }
        else if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Space })
        {
            CancelMobileNpcApproach();
            if (_mobileRepeatedEnabled ? _mobile.RequestRepeatedStop() : _mobile.RequestOnePathStop()) GetViewport().SetInputAsHandled();
        }
    }
    private static string BoundedMobileReason(string? reason) => reason is MobileBladeActionContract.LegacyReplacementError or MobileBladeActionContract.LegacySaveError ? MobileTumoDemoView.LegacyNotice : MobileLoginFeedback.Describe(reason);
}
