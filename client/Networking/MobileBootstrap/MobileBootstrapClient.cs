using Jianxia2.Shared.SourceWorld;
using System.Collections.Concurrent;
using System.Globalization;
using System.Collections.ObjectModel;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
using LegacyPacket = Jianxia2.Shared.Packet;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileBootstrapPhase { Disconnected, Connected, Authenticated, Selecting, Loading, AwaitingEnter, InMap, AwaitingLoad, Leaving, Failed }

/// <summary>Already decoded and correlated by the facade. Never replay through a legacy Packet handler.</summary>
public sealed record MobileControlReply(ushort Opcode, ushort RequestOpcode, Versioned Value)
{
    public string RequestId => Value.RequestId;
}

/// <summary>Production, Godot-free sole socket/control/world owner for the explicit
/// NEW decompressed mobile profile. The renderer profile is immutable for its lifetime.</summary>
public sealed partial class MobileBootstrapClient : IDisposable
{
    public const string ExpectedRuntimeMode = "gs-business-lua55-mobile-decompressed-bootstrap-v1";
    // Separate prepared, negotiated single-map domain. It never extends the old25/8 resolver.
    public SourceSingleMapDisplayPlan? SingleMapPlan { get; }
    public SourceSingleMapPlayerIdentity? SingleMapPlayerIdentity { get; }
    public bool EnableSingleMapPlayer => SingleMapPlan is not null;
    public bool EnableSingleMapOwnerProgress => SourceSingleMapPlayerContract.IsProgress(SingleMapPlayerIdentity);
    public bool EnableSingleMapOwnerMotion => SourceSingleMapPlayerContract.IsAuthoritative(SingleMapPlayerIdentity);
    public bool SingleMapPlayerAccepted { get; private set; }
    private readonly NavigationMesh? _singleMapNavigation;

    private static NavigationMesh PrepareSingleMapNavigation(SourceSingleMapDisplayPlan plan, ReadOnlyMemory<byte> navigation)
    {
        if (navigation.Length is < 1 or > SourceSingleMapDisplayProfile.MaximumNavigationBytes)
            throw new InvalidDataException("single_map_player_navigation_budget");
        byte[] bytes = navigation.ToArray();
        string rawSha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
        if (rawSha != plan.Identity.NavigationSha256 && SourceSingleMapDisplayProfile.NavigationIdentity(bytes) != plan.Identity.NavigationSha256)
            throw new InvalidDataException("single_map_player_navigation_pin");
        using var document = System.Text.Json.JsonDocument.Parse(Jianxia2.Shared.ConfiguredWorld.NewConfiguredJsonInput.Snapshot(NavigationMesh.DecodePayload(bytes, true)));
        var mesh = NavigationMesh.FromJson(document.RootElement.GetProperty("navigation"));
        if (!mesh.IsNative || !mesh.Contains((float)plan.Definition.SpawnX, (float)plan.Definition.SpawnZ))
            throw new InvalidDataException("single_map_player_navigation_entry");
        return mesh;
    }
    private Versioned PrepareSingleMapPlayerAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is not (Op.AuthLogin or Op.AuthRegister or Op.AuthResume)) return value;
        return value switch
        {
            AuthRequest auth when auth.SingleMapPlayer is null || auth.SingleMapPlayer == SingleMapPlayerIdentity
                => auth with { SingleMapPlayer = SingleMapPlayerIdentity },
            ResumeRequest resume when resume.SingleMapPlayer is null || resume.SingleMapPlayer == SingleMapPlayerIdentity
                => resume with { SingleMapPlayer = SingleMapPlayerIdentity },
            _ => throw new InvalidDataException("single_map_player_auth_request")
        };
    }
    private void ValidateSingleMapPlayerAuthentication(AuthResult auth)
    {
        if (auth.SingleMapPlayerAccepted != SingleMapPlayerIdentity || EnableSingleMapPlayer && auth.SourceOwnerMotionVersionAccepted != (EnableSingleMapOwnerProgress ? 2 : EnableSingleMapOwnerMotion ? 1 : 0))
            throw new InvalidDataException("single_map_player_not_accepted");
        if (auth.SingleMapPlayerAccepted is { } identity) SourceSingleMapPlayerContract.Validate(identity);
    }
    private void ResetSingleMapPlayerAuthentication() => SingleMapPlayerAccepted = false;

    public Guid InstanceId { get; } = Guid.NewGuid();
    public bool RequireGodotPresentation { get; }
    public bool EnableOnePath { get; }
    public bool EnableRepeatedPath { get; }
    public bool EnableNativeClock { get; }
    public bool EnableOwnerHpAdmission { get; }
    public const string OrdinaryCreatureRuntimeMode = "new-mobile-ordinary-creature-v1";
    public const string OrdinaryCreatureRepeatedRuntimeMode = "new-mobile-ordinary-creature-repeated-v1";
    public const string CrossMapRuntimeMode = "new-mobile-ordinary-creature-repeated-crossmap-v1";
    public const string NpcWalkRuntimeMode="new-mobile-ordinary-creature-walk-demo-v1";
    public bool EnableNpcWalk { get; }
    public bool EnableTwoPlayer { get; }
    public bool EnableTwoPlayerCrossMap { get; }
    public const string TwoPlayerCrossMapRuntimeMode = "new-mobile-two-player-crossmap-v1";
    public const string TwoPlayerRuntimeMode="new-mobile-two-player-repeated-v1";
    public New_OrdinaryRenderScope? RemotePlayerScope {get;private set;}
    public bool EnableCrossMap { get; }
    public bool EnableOrdinaryCreature { get; }
    public New_OrdinaryRenderScope? OrdinaryScope { get; private set; }
    public bool EnableEquipmentPreview {get;}
    public bool EnableEquipmentCrossMap {get;}
    public MobileEquipmentState? EquipmentState {get;private set;}
    private long _equipmentRequestedAt;
    public MobileAttributeState? HeroAttributes { get; private set; }
    private readonly Dictionary<ObjGuid, MobileObjectName> _renamedObjects = new();
    public MobileNativeClock NativeClock { get; } = new();
    public MobileNativeClockPresentation ClockPresentation => NativeClock.Snapshot(_unixMilliseconds());
    private readonly Func<long> _unixMilliseconds;
    public MobileRepeatedPathState? RepeatedPath { get; private set; }
    public long NoPendingProofBarriers { get; private set; }
    private bool MovementEnabled => EnableOnePath || EnableRepeatedPath;
    private bool DynamicMovementAttributes => RequireGodotPresentation && MovementEnabled;
    public MobileOnePathState? OnePath { get; private set; }
    private CancellationTokenSource _movementScope = new();
    private Task _movementTail = Task.CompletedTask;
    private bool _movementInitialized;
    public long ConnectionGeneration { get; private set; }
    public long AuthenticationGeneration { get; private set; }
    // Diagnostics only in UI mode: external callers must not drain or write it.
    public GameConnection Connection { get; }
    public MobileBootstrapPhase Phase { get; private set; } = MobileBootstrapPhase.Disconnected;
    public string Failure { get; private set; } = "";
    public long ScopeEpoch { get; private set; }
    public PlayerLoadMap? LoadingMap { get; private set; }
    public PlayerEnterMap? EnteredMap { get; private set; }
    public ObjGuid HeroGuid => EnteredMap?.HeroGuid ?? default;
    // Legacy headless inspection surface. Renderers consume immutable Presentation only.
    public IReadOnlyDictionary<ObjGuid, CreateObjectMessage> Objects => _objects;
    public readonly ConcurrentQueue<MobileControlReply> ControlReplies = new();
    public IReadOnlyList<ushort> ObservedOpcodes => _observed;
    private MobileBootstrapSnapshot _presentation=MobileBootstrapSnapshot.Empty;
    public MobileBootstrapSnapshot Presentation {get=>_taskCashHero is not null&&ReferenceEquals(_taskCashHero,_presentation.Hero)?_presentation with{TaskCash=_taskCurrentCash}:_presentation;private set=>_presentation=value;}
    public long CreateCount { get; private set; }
    public long RemoveCount { get; private set; }
    public long LoadCount { get; private set; }
    public long ControlDecodeCount { get; private set; }
    public long KeepaliveSentCount => _keepalive.SentCount;
    public long KeepaliveAckCount => _keepalive.AckCount;
    public int KeepaliveAttempts => _keepalive.Attempts;
    public string? KeepalivePendingRequestId => _keepalive.Pending?.RequestId;
    private readonly Dictionary<ObjGuid, CreateObjectMessage> _objects = [];
    private readonly Dictionary<string, ushort> _pending = [];
    private readonly MobileControlDeadline _controlDeadline = new();
    private readonly MobilePhaseDeadline _phaseDeadline = new();
    private readonly List<ushort> _observed = [];
    private readonly Dictionary<ObjGuid, MobileNpcPresentation> _npcs = [];
    private readonly ConnectionKeepalive _keepalive = new();
    private readonly Func<long> _milliseconds;
    private uint _selectingCharacter;
    private bool _selectionAccepted;
    private sealed record SelectedWorldOwner(Guid Facade, long Connection, long Authentication, ObjGuid Hero);
    private SelectedWorldOwner? _worldOwner;
    public MobileMotionPresentation? TransitionMotion { get; private set; }
    private bool WorldOwnerCurrent => _worldOwner is { } owner && owner.Facade == InstanceId &&
        owner.Connection == ConnectionGeneration && owner.Authentication == AuthenticationGeneration;

    public MobileBootstrapClient(bool requireGodotPresentation = false, Func<long>? monotonicMilliseconds = null, bool enableOnePath = false, bool enableRepeatedPath = false, bool enableNativeClock = false, Func<long>? unixMilliseconds = null, bool enableOwnerHpAdmission = false, bool enableOrdinaryCreature = false, bool enableCrossMap = false, bool enableNpcWalk = false, bool enableTwoPlayer = false, bool enableTwoPlayerCrossMap = false, bool enableEquipmentPreview = false, bool enableEquipmentCrossMap = false, bool enableNpcDialogue = false, bool enableTaskValueNotifications = false, bool enableManualLevelUp = false, bool enableStarter261 = false, bool enableCombatPractice = false, bool enableCombatDensity = false, bool enableCombatSecond = false, bool enableCombatField = false, bool enableCombatRetaliation = false, bool enableCombatRevive = false, bool enableCombatRemoteLife = false, bool enableCombatFuhu = false, bool enableCombatWenshu = false, bool enableCombatMedicine = false, bool enableCombatWander = false, bool enableCombatMedicineShortcut = false, bool enableCombatDensityWander = false, bool enableCombatHpMedicine = false, bool enableCombatChase = false, bool enableCombatFieldWander = false, bool enableCombatHpMedicineShortcut = false, bool enableCombatDensityChase = false, bool enableCombatWeituo = false, bool enableIronSpear = false, bool enableCombatDaxumi = false, bool enableWeaponSupply = false, bool enableCombatFuhuTiming = false, bool enableCombatLuohanTiming = false, bool enableCombatJiayeTiming = false, bool enableWeaponInstance = false, bool enableCombatBasicAttack = false, bool enableEquipmentCombat = false, bool enableRemoteCombatPreview = false, bool enableRemoteCombatJiayePreview = false, bool enableRemoteCombatFuhuPreview = false, bool enableCombatLuohanStop = false, bool enableCombatJiayeStop = false, bool enableCombatFuhuStop = false, bool enableMultiCornerPath = false, bool femaleProfile = false, bool femaleEquipment = false, bool femaleTwoPlayer = false, bool enableTumoDemo = false, bool enableBladeActionDemo = false, bool enableBladeRootCombat = false, bool enableBladeRootField = false, bool enableBladeRootEndurance = false, bool enableGsNpcHealthV2 = false, int taskFlowVersion = 0, bool enableRegisteredSkillTargets = false, SourceNpcClientConfiguration? sourceWorldConfiguration = null, SourceFixedClientConfiguration? sourceFixedConfiguration = null, MobileFixedShopPreviewConfiguration? fixedShopPreviewConfiguration = null, MobileFixedTextPreviewConfiguration? fixedTextPreviewConfiguration = null
, SourceSingleMapDisplayPlan? singleMapPlan = null, SourceSingleMapPlayerIdentity? singleMapPlayerIdentity = null, ReadOnlyMemory<byte>? singleMapNavigation = null, SourceFixedTaskAdapterIdentity? fixedTaskAdapter = null
)
    {

        if (singleMapPlan is not null || singleMapPlayerIdentity is not null || singleMapNavigation is not null)
        {
            if (singleMapPlan is null || singleMapPlayerIdentity is null || singleMapNavigation is null)
                throw new ArgumentException("single_map_player_prepared_inputs_required");
            SourceSingleMapPlayerContract.Validate(singleMapPlayerIdentity);
            if (singleMapPlayerIdentity.Domain != singleMapPlan.Identity)
                throw new InvalidDataException("single_map_player_domain_mismatch");
            if (enableOnePath || enableOwnerHpAdmission || enableOrdinaryCreature || enableCrossMap || enableNpcWalk || enableTwoPlayer || enableTwoPlayerCrossMap || enableEquipmentPreview || enableEquipmentCrossMap || enableNpcDialogue || enableTaskValueNotifications || enableManualLevelUp || enableStarter261 || enableCombatPractice || enableCombatDensity || enableCombatSecond || enableCombatField || enableCombatRetaliation || enableCombatRevive || enableCombatRemoteLife || enableCombatFuhu || enableCombatWenshu || enableCombatMedicine || enableCombatWander || enableCombatMedicineShortcut || enableCombatDensityWander || enableCombatHpMedicine || enableCombatChase || enableCombatFieldWander || enableCombatHpMedicineShortcut || enableCombatDensityChase || enableCombatWeituo || enableIronSpear || enableCombatDaxumi || enableWeaponSupply || enableCombatFuhuTiming || enableCombatLuohanTiming || enableCombatJiayeTiming || enableWeaponInstance || enableCombatBasicAttack || enableEquipmentCombat || enableRemoteCombatPreview || enableRemoteCombatJiayePreview || enableRemoteCombatFuhuPreview || enableCombatLuohanStop || enableCombatJiayeStop || enableCombatFuhuStop || enableMultiCornerPath || femaleProfile || femaleEquipment || femaleTwoPlayer || enableTumoDemo || enableBladeActionDemo || enableBladeRootCombat || enableBladeRootField || enableBladeRootEndurance || enableGsNpcHealthV2 || enableRegisteredSkillTargets || taskFlowVersion != 0 || sourceWorldConfiguration is not null || sourceFixedConfiguration is not null || fixedShopPreviewConfiguration is not null || fixedTextPreviewConfiguration is not null || fixedTaskAdapter is not null)
                throw new ArgumentException("single_map_player_isolated_client_profile");
            SingleMapPlan = singleMapPlan;
            SingleMapPlayerIdentity = singleMapPlayerIdentity;
            _singleMapNavigation = PrepareSingleMapNavigation(singleMapPlan, singleMapNavigation.Value);
            requireGodotPresentation = true; enableRepeatedPath = true; enableNativeClock = true;
        }
        SourceWorldConfiguration = sourceWorldConfiguration;
        SourceFixedConfiguration = sourceFixedConfiguration;
        if(fixedTaskAdapter is not null)
        {
            SourceFixedTaskAdapterContract.ValidateIdentity(fixedTaskAdapter);
            if(sourceWorldConfiguration?.Identity!=fixedTaskAdapter.SourceWorld||sourceFixedConfiguration?.Identity!=fixedTaskAdapter.SourceFixed||
                taskFlowVersion!=MobileTaskFlowContract.Version||!enableStarter261||!enableManualLevelUp)
                throw new ArgumentException("fixed_task_client_options");
        }
        FixedTaskAdapter=fixedTaskAdapter;
        if(fixedShopPreviewConfiguration is not null&&(sourceFixedConfiguration is null||fixedShopPreviewConfiguration.Identity.Fixed!=sourceFixedConfiguration.Identity))
            throw new InvalidDataException("fixed_preview_requires_matching_fixed_configuration");
        FixedShopPreviewConfiguration=fixedShopPreviewConfiguration;
        if(fixedTextPreviewConfiguration is not null&&(sourceFixedConfiguration is null||fixedTextPreviewConfiguration.Identity.Fixed!=sourceFixedConfiguration.Identity))
            throw new InvalidDataException("fixed_text_preview_fixed_identity");
        FixedTextPreviewConfiguration=fixedTextPreviewConfiguration;
        if (sourceFixedConfiguration is not null && sourceWorldConfiguration is null) throw new ArgumentException("fixed_requires_source_world");
        if (sourceWorldConfiguration?.RequiredFixedIdentity is { } requiredFixed && sourceFixedConfiguration?.Identity != requiredFixed)
            throw new ArgumentException("fixed_world_configuration_required");
        if (sourceWorldConfiguration is not null)
        {
            if (fixedTaskAdapter is null && taskFlowVersion != 0 || enableOnePath || enableOwnerHpAdmission || enableCrossMap || enableNpcWalk || enableTwoPlayer || enableEquipmentPreview || enableEquipmentCrossMap || enableNpcDialogue || enableTaskValueNotifications || fixedTaskAdapter is null && (enableManualLevelUp || enableStarter261) || enableCombatPractice || enableCombatDensity || enableCombatSecond || enableCombatField || enableCombatRetaliation || enableCombatRevive || enableCombatRemoteLife || enableCombatFuhu || enableCombatWenshu || enableCombatMedicine || enableCombatWander || enableCombatMedicineShortcut || enableCombatDensityWander || enableCombatHpMedicine || enableCombatChase || enableCombatFieldWander || enableCombatHpMedicineShortcut || enableCombatDensityChase || enableCombatWeituo || enableIronSpear || enableCombatDaxumi || enableWeaponSupply || enableCombatFuhuTiming || enableCombatLuohanTiming || enableCombatJiayeTiming || enableWeaponInstance || enableCombatBasicAttack || enableEquipmentCombat || enableRemoteCombatPreview || enableRemoteCombatJiayePreview || enableRemoteCombatFuhuPreview || enableCombatLuohanStop || enableCombatJiayeStop || enableCombatFuhuStop || enableMultiCornerPath || femaleProfile || femaleEquipment || femaleTwoPlayer || enableTumoDemo || enableBladeActionDemo || enableBladeRootCombat || enableBladeRootField || enableBladeRootEndurance || enableGsNpcHealthV2 || enableRegisteredSkillTargets) throw new ArgumentException("source_world_isolated_client_profile");
            requireGodotPresentation = true; enableRepeatedPath = true; enableNativeClock = true;
            enableOrdinaryCreature = true; enableTwoPlayerCrossMap = true;
        }
        if(taskFlowVersion is not(0 or MobileTaskFlowContract.Version)||taskFlowVersion!=0&&(!enableStarter261||!enableManualLevelUp))throw new ArgumentException("mobile_task_flow_options");
        TaskFlowVersion=taskFlowVersion;
        if (enableTumoDemo) throw new ArgumentException(MobileBladeActionContract.LegacyReplacementError);
        EnableRegisteredSkillTargets=enableRegisteredSkillTargets;
        if(enableRegisteredSkillTargets&&(!enableBladeRootEndurance||enableGsNpcHealthV2))throw new ArgumentException("registered_targets_require_isolated_endurance");
        EnableBladeActionDemo = enableBladeActionDemo; EnableBladeRootCombat = enableBladeRootCombat; EnableBladeRootField = enableBladeRootField; EnableBladeRootEndurance = enableBladeRootEndurance;
        if ((enableBladeActionDemo ? 1 : 0) + (enableBladeRootCombat ? 1 : 0) + (enableBladeRootField ? 1 : 0) + (enableBladeRootEndurance ? 1 : 0) > 1) throw new ArgumentException("mobile_blade_modes_are_mutually_exclusive");
        if ((enableBladeActionDemo || enableBladeRootCombat || enableBladeRootField || enableBladeRootEndurance) && (!requireGodotPresentation || !enableRepeatedPath || !enableNativeClock || !enableOrdinaryCreature || !enableEquipmentCrossMap || !enableMultiCornerPath || enableOnePath || enableOwnerHpAdmission || enableCrossMap || enableNpcWalk || enableTwoPlayer || enableTwoPlayerCrossMap || enableEquipmentPreview || enableNpcDialogue || enableTaskValueNotifications || enableManualLevelUp || enableStarter261 || enableCombatPractice || enableCombatDensity || enableCombatSecond || enableCombatField || enableCombatRetaliation || enableCombatRevive || enableCombatRemoteLife || enableCombatFuhu || enableCombatWenshu || enableCombatMedicine || enableCombatWander || enableCombatMedicineShortcut || enableCombatDensityWander || enableCombatHpMedicine || enableCombatChase || enableCombatFieldWander || enableCombatHpMedicineShortcut || enableCombatDensityChase || enableCombatWeituo || enableIronSpear || enableCombatDaxumi || enableWeaponSupply || enableCombatFuhuTiming || enableCombatLuohanTiming || enableCombatJiayeTiming || enableWeaponInstance || enableCombatBasicAttack || enableEquipmentCombat || enableRemoteCombatPreview || enableRemoteCombatJiayePreview || enableRemoteCombatFuhuPreview || enableCombatLuohanStop || enableCombatJiayeStop || enableCombatFuhuStop || femaleProfile || femaleEquipment || femaleTwoPlayer))
            throw new ArgumentException("mobile_blade_action_demo_isolated_profile_required");
        FemaleProfile = femaleProfile; EnableFemaleEquipment = femaleEquipment; FemaleTwoPlayer = femaleTwoPlayer;
        if(femaleTwoPlayer && (!femaleProfile || !femaleEquipment))throw new ArgumentException("mobile_two_female_equipment_profile_required");
        if(femaleEquipment && !femaleProfile)throw new ArgumentException("mobile_female_equipment_requires_female_profile");
        if (femaleProfile && (!requireGodotPresentation || !enableRepeatedPath || enableOnePath || enableOwnerHpAdmission ||
            enableOrdinaryCreature || enableCrossMap || enableNpcWalk || enableTwoPlayer || enableTwoPlayerCrossMap ||
            enableEquipmentPreview || enableEquipmentCrossMap || enableNpcDialogue || enableTaskValueNotifications ||
            enableManualLevelUp || enableStarter261 || enableCombatPractice || enableMultiCornerPath))
            throw new ArgumentException("mobile_female_profile_isolated_map25_required");
        if(enableEquipmentCombat&&enableCombatBasicAttack)throw new ArgumentException("mobile_equipment_combat_basic_attack_incompatible");
        if(enableManualLevelUp && !enableEquipmentCrossMap && fixedTaskAdapter is null)throw new ArgumentException("mobile_manual_level_profile_conflict");
        if(enableStarter261&&!enableManualLevelUp)throw new ArgumentException("mobile_starter261_profile_conflict");
        EnableStarter261=enableStarter261;
        if(enableCombatPractice&&!enableStarter261)throw new ArgumentException("mobile_combat_profile_conflict");
        EnableCombatPractice=enableCombatPractice;
        if (enableRemoteCombatPreview && (!enableCombatPractice || !(enableEquipmentCrossMap || enableTwoPlayerCrossMap)))
            throw new ArgumentException("mobile_remote_combat_preview_profile_conflict");
        EnableRemoteCombatPreview = enableRemoteCombatPreview;
        if (enableRemoteCombatJiayePreview && !enableRemoteCombatPreview)
            throw new ArgumentException("mobile_remote_combat_jiaye_preview_profile_conflict");
        EnableRemoteCombatJiayePreview = enableRemoteCombatJiayePreview;
        if (enableRemoteCombatFuhuPreview && !enableRemoteCombatPreview)
            throw new ArgumentException("mobile_remote_combat_fuhu_preview_profile_conflict");
        EnableRemoteCombatFuhuPreview = enableRemoteCombatFuhuPreview;
        if(enableCombatDensity&&!enableCombatPractice)throw new ArgumentException("mobile_combat_density_profile_conflict");
        EnableCombatDensity=enableCombatDensity;
        if(enableCombatSecond&&!enableCombatPractice)throw new ArgumentException("mobile_combat_second_profile_conflict");
        EnableCombatSecond=enableCombatSecond;
        if(enableCombatFuhu&&!enableCombatPractice)throw new ArgumentException("mobile_combat_fuhu_profile_conflict");
        EnableCombatFuhu=enableCombatFuhu;
        if(enableCombatWenshu&&!enableCombatPractice)throw new ArgumentException("mobile_combat_wenshu_profile_conflict");
        EnableCombatWenshu=enableCombatWenshu;
        if(enableCombatWeituo&&!enableCombatPractice)throw new ArgumentException("mobile_combat_weituo_profile_conflict");
        EnableCombatWeituo=enableCombatWeituo;
        if(enableCombatDaxumi&&(!enableCombatPractice||!enableCombatWeituo))throw new ArgumentException("mobile_combat_daxumi_profile_conflict");
        EnableCombatDaxumi=enableCombatDaxumi;
        if(enableCombatFuhuTiming&&(!enableCombatPractice||!enableCombatFuhu))throw new ArgumentException("mobile_combat_fuhu_timing_profile_conflict");
        EnableCombatFuhuTiming=enableCombatFuhuTiming;
        if(enableCombatLuohanTiming&&!enableCombatPractice)throw new ArgumentException("mobile_combat_luohan_timing_profile_conflict");
        EnableCombatLuohanTiming=enableCombatLuohanTiming;
        if(enableCombatLuohanStop&&(!enableCombatPractice||!enableCombatLuohanTiming))throw new ArgumentException("mobile_combat_luohan_stop_profile_conflict");
        // Raw ctor shape: either standalone repeated, or exact equipment-cross-map.
        // Its server-only bounded-lifetime requirement is proved by Auth Accepted,
        // not by inventing a client flag for a setting the client never receives.
        if(enableMultiCornerPath && (!requireGodotPresentation || !enableRepeatedPath || enableOnePath || enableOwnerHpAdmission || enableCrossMap || enableNpcWalk || enableTwoPlayer || enableTwoPlayerCrossMap || enableEquipmentPreview || enableOrdinaryCreature != enableEquipmentCrossMap))
            throw new ArgumentException("mobile_multicorner_path_profile_required");
        EnableMultiCornerPath=enableMultiCornerPath;
        EnableCombatLuohanStop=enableCombatLuohanStop;
        if(enableCombatJiayeTiming&&(!enableCombatPractice||!enableCombatSecond))throw new ArgumentException("mobile_combat_jiaye_timing_profile_conflict");
        EnableCombatJiayeTiming=enableCombatJiayeTiming;
        if(enableCombatJiayeStop&&(!enableCombatPractice||!enableCombatJiayeTiming))throw new ArgumentException("mobile_combat_jiaye_stop_profile_conflict");
        EnableCombatJiayeStop=enableCombatJiayeStop;
        if(enableCombatFuhuStop&&(!enableCombatPractice||!enableCombatFuhuTiming))throw new ArgumentException("mobile_combat_fuhu_stop_profile_conflict");
        EnableCombatFuhuStop=enableCombatFuhuStop;
        if(enableCombatBasicAttack&&!enableCombatPractice)throw new ArgumentException("mobile_combat_basic_attack_profile_conflict");
        EnableCombatBasicAttack=enableCombatBasicAttack;
        EnableGsNpcHealthV2=enableGsNpcHealthV2;ValidateGsNpcHealthClientOptions(enableGsNpcHealthV2,(nameof(requireGodotPresentation),requireGodotPresentation),(nameof(enableOnePath),enableOnePath),(nameof(enableRepeatedPath),enableRepeatedPath),(nameof(enableNativeClock),enableNativeClock),(nameof(enableOwnerHpAdmission),enableOwnerHpAdmission),(nameof(enableOrdinaryCreature),enableOrdinaryCreature),(nameof(enableCrossMap),enableCrossMap),(nameof(enableNpcWalk),enableNpcWalk),(nameof(enableTwoPlayer),enableTwoPlayer),(nameof(enableTwoPlayerCrossMap),enableTwoPlayerCrossMap),(nameof(enableEquipmentPreview),enableEquipmentPreview),(nameof(enableEquipmentCrossMap),enableEquipmentCrossMap),(nameof(enableNpcDialogue),enableNpcDialogue),(nameof(enableTaskValueNotifications),enableTaskValueNotifications),(nameof(enableManualLevelUp),enableManualLevelUp),(nameof(enableStarter261),enableStarter261),(nameof(enableCombatPractice),enableCombatPractice),(nameof(enableCombatDensity),enableCombatDensity),(nameof(enableCombatSecond),enableCombatSecond),(nameof(enableCombatField),enableCombatField),(nameof(enableCombatRetaliation),enableCombatRetaliation),(nameof(enableCombatRevive),enableCombatRevive),(nameof(enableCombatRemoteLife),enableCombatRemoteLife),(nameof(enableCombatFuhu),enableCombatFuhu),(nameof(enableCombatWenshu),enableCombatWenshu),(nameof(enableCombatMedicine),enableCombatMedicine),(nameof(enableCombatWander),enableCombatWander),(nameof(enableCombatMedicineShortcut),enableCombatMedicineShortcut),(nameof(enableCombatDensityWander),enableCombatDensityWander),(nameof(enableCombatHpMedicine),enableCombatHpMedicine),(nameof(enableCombatChase),enableCombatChase),(nameof(enableCombatFieldWander),enableCombatFieldWander),(nameof(enableCombatHpMedicineShortcut),enableCombatHpMedicineShortcut),(nameof(enableCombatDensityChase),enableCombatDensityChase),(nameof(enableCombatWeituo),enableCombatWeituo),(nameof(enableIronSpear),enableIronSpear),(nameof(enableCombatDaxumi),enableCombatDaxumi),(nameof(enableWeaponSupply),enableWeaponSupply),(nameof(enableCombatFuhuTiming),enableCombatFuhuTiming),(nameof(enableCombatLuohanTiming),enableCombatLuohanTiming),(nameof(enableCombatJiayeTiming),enableCombatJiayeTiming),(nameof(enableWeaponInstance),enableWeaponInstance),(nameof(enableCombatBasicAttack),enableCombatBasicAttack),(nameof(enableEquipmentCombat),enableEquipmentCombat),(nameof(enableRemoteCombatPreview),enableRemoteCombatPreview),(nameof(enableRemoteCombatJiayePreview),enableRemoteCombatJiayePreview),(nameof(enableRemoteCombatFuhuPreview),enableRemoteCombatFuhuPreview),(nameof(enableCombatLuohanStop),enableCombatLuohanStop),(nameof(enableCombatJiayeStop),enableCombatJiayeStop),(nameof(enableCombatFuhuStop),enableCombatFuhuStop),(nameof(enableMultiCornerPath),enableMultiCornerPath),(nameof(femaleProfile),femaleProfile),(nameof(femaleEquipment),femaleEquipment),(nameof(femaleTwoPlayer),femaleTwoPlayer),(nameof(enableTumoDemo),enableTumoDemo),(nameof(enableBladeActionDemo),enableBladeActionDemo),(nameof(enableBladeRootCombat),enableBladeRootCombat),(nameof(enableBladeRootField),enableBladeRootField),(nameof(enableBladeRootEndurance),enableBladeRootEndurance),(nameof(enableGsNpcHealthV2),enableGsNpcHealthV2));
        if(enableIronSpear&&(!enableEquipmentCrossMap||!enableStarter261||!enableCombatPractice))throw new ArgumentException("mobile_iron_spear_profile_conflict");
        EnableIronSpear=enableIronSpear;
        if(enableWeaponSupply&&!enableIronSpear)throw new ArgumentException("mobile_weapon_supply_requires_iron_spear");
        EnableWeaponSupply=enableWeaponSupply;
        if(enableWeaponInstance&&!enableWeaponSupply)throw new ArgumentException("mobile_weapon_instance_requires_weapon_supply");
        EnableWeaponInstance=enableWeaponInstance;
        if(enableEquipmentCombat&&(!enableWeaponInstance||!enableCombatPractice))throw new ArgumentException("mobile_equipment_combat_requires_weapon_instance_practice");
        EnableEquipmentCombat=enableEquipmentCombat;
        if(enableCombatMedicine&&!enableCombatPractice)throw new ArgumentException("mobile_medicine_profile_conflict");
        EnableCombatMedicine=enableCombatMedicine;
        if(enableCombatHpMedicine&&!enableCombatMedicine)throw new ArgumentException("mobile_hp_medicine_profile_conflict");
        EnableCombatHpMedicine=enableCombatHpMedicine;
        if(enableCombatWander&&!enableCombatPractice)throw new ArgumentException("mobile_combat_wander_profile_conflict");
        EnableCombatWander=enableCombatWander;
        if(enableCombatDensityWander&&(!enableCombatWander||!enableCombatDensity))throw new ArgumentException("mobile_combat_density_wander_profile_conflict");
        EnableCombatDensityWander=enableCombatDensityWander;
        if(enableCombatFieldWander&&(!enableCombatDensityWander||!enableCombatField))throw new ArgumentException("mobile_combat_field_wander_profile_conflict");
        EnableCombatFieldWander=enableCombatFieldWander;
        if(enableCombatChase&&(!enableCombatWander||!enableCombatRetaliation))throw new ArgumentException("mobile_combat_chase_profile_conflict");
        EnableCombatChase=enableCombatChase;
        if(enableCombatDensityChase&&(!enableCombatChase||!enableCombatDensityWander))throw new ArgumentException("mobile_combat_density_chase_profile_conflict");
        EnableCombatDensityChase=enableCombatDensityChase;
        if(enableCombatMedicineShortcut&&!enableCombatMedicine)throw new ArgumentException("mobile_medicine_shortcut_profile_conflict");
        EnableCombatMedicineShortcut=enableCombatMedicineShortcut;
        if(enableCombatHpMedicineShortcut&&(!enableCombatHpMedicine||!enableCombatMedicineShortcut))throw new ArgumentException("mobile_hp_medicine_shortcut_profile_conflict");
        EnableCombatHpMedicineShortcut=enableCombatHpMedicineShortcut;
        if(enableCombatField&&!enableCombatDensity)throw new ArgumentException("mobile_combat_field_profile_conflict");
        EnableCombatField=enableCombatField;
        if(enableCombatRetaliation&&!enableCombatPractice)throw new ArgumentException("mobile_combat_retaliation_profile_conflict");
        EnableCombatRetaliation=enableCombatRetaliation;
        if(enableCombatRevive&&!enableCombatRetaliation)throw new ArgumentException("mobile_combat_revive_profile_conflict");
        EnableCombatRevive=enableCombatRevive;
        if(enableCombatRemoteLife&&!enableCombatRevive)throw new ArgumentException("mobile_combat_remote_life_profile_conflict");
        EnableCombatRemoteLife=enableCombatRemoteLife;
        EnableManualLevelUp=enableManualLevelUp;
        EnableTaskValueNotifications = enableTaskValueNotifications;
        if(enableEquipmentCrossMap && (enableEquipmentPreview||enableTwoPlayer||enableTwoPlayerCrossMap||enableCrossMap||enableNpcWalk||!enableOrdinaryCreature||!enableRepeatedPath||!requireGodotPresentation||enableOwnerHpAdmission||enableOnePath))throw new ArgumentException("mobile_equipment_crossmap_profile_conflict");
        EnableEquipmentCrossMap=enableEquipmentCrossMap;
        if(enableEquipmentPreview && (enableTwoPlayer||enableTwoPlayerCrossMap||enableCrossMap||enableNpcWalk||!enableOrdinaryCreature||!enableRepeatedPath||!requireGodotPresentation||enableOwnerHpAdmission||enableOnePath))throw new ArgumentException("mobile_equipment_profile_conflict");
        EnableEquipmentPreview=enableEquipmentPreview||enableEquipmentCrossMap;enableTwoPlayer|=enableEquipmentPreview;
        enableTwoPlayerCrossMap|=enableEquipmentCrossMap;
        if(enableTwoPlayerCrossMap && (enableTwoPlayer || enableCrossMap || !enableOrdinaryCreature || !enableRepeatedPath || !requireGodotPresentation || enableNpcWalk || enableOwnerHpAdmission || enableOnePath))
            throw new ArgumentException("mobile_two_player_crossmap_conflict");
        EnableTwoPlayerCrossMap=enableTwoPlayerCrossMap;
        enableTwoPlayer |= enableTwoPlayerCrossMap; enableCrossMap |= enableTwoPlayerCrossMap;
        if(enableTwoPlayer&&(!enableOrdinaryCreature||!enableRepeatedPath||enableCrossMap&&!enableTwoPlayerCrossMap||enableNpcWalk||enableOwnerHpAdmission||enableOnePath))throw new ArgumentException("mobile_two_player_conflict"); EnableTwoPlayer=enableTwoPlayer||femaleTwoPlayer; if(enableNpcWalk && (!enableOrdinaryCreature||!enableRepeatedPath||enableCrossMap))throw new ArgumentException("mobile_npc_walk_conflict"); EnableNpcWalk=enableNpcWalk; if (enableCrossMap && (!enableOrdinaryCreature || !enableRepeatedPath || !requireGodotPresentation || enableOnePath || enableOwnerHpAdmission)) throw new ArgumentException("mobile_crossmap_profile_conflict"); EnableCrossMap = enableCrossMap; if(enableNpcDialogue && !EnableCrossMap)throw new ArgumentException("mobile_npc_dialogue_profile_conflict"); EnableNpcDialogue=enableNpcDialogue; if (enableOrdinaryCreature && (!requireGodotPresentation || enableOwnerHpAdmission || enableOnePath)) throw new ArgumentException("mobile_ordinary_profile_conflict"); EnableOrdinaryCreature = enableOrdinaryCreature; if (enableOwnerHpAdmission && (!requireGodotPresentation || enableOnePath || enableRepeatedPath)) throw new ArgumentException("mobile_owner_hp_profile_conflict"); EnableOwnerHpAdmission = enableOwnerHpAdmission; if (enableOnePath && enableRepeatedPath) throw new ArgumentException("mobile_movement_profiles_conflict"); EnableNativeClock = enableNativeClock; _unixMilliseconds = unixMilliseconds ?? (() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()); EnableRepeatedPath = enableRepeatedPath; EnableOnePath = enableOnePath; RequireGodotPresentation = requireGodotPresentation; _milliseconds = monotonicMilliseconds ?? (() => Environment.TickCount64); Connection = new(_milliseconds); }

    public bool RequestEquipment(MobileEquipmentState expected,MobileEquipmentItem item)
    {
        if(_rootWeaponOperation is not null||TumoDemoAdmitted&&(!TumoIdle||TumoPending)||_ironSpearPending is not null||!CanMutateLivingHero||!EquipmentInventoryEnabled||_femaleEquipmentPending is not null||FemaleEquipmentAccepted&&!FemaleEquipmentIdle||!WorldOwnerCurrent||Phase!=MobileBootstrapPhase.InMap||!ReferenceEquals(expected,EquipmentState)||!expected.Active||expected.Busy||!Connection.Connected||!_objects.TryGetValue(HeroGuid,out var currentHero)||currentHero.Body is not HeroCreateBody)return false;
        var packet=expected.Begin(item);_equipmentRequestedAt=_milliseconds();
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_movementScope.Token);return true;
    }
    private readonly object _connectionLifecycle=new();
    private bool _disposed;
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Stream,object> _ownedFacadeStreams=new();
    // Shared setup/completion for TCP and the internal, unauthenticated Stream test entry.
    private long BeginConnection(bool ownedStream=false)
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        if (EnableSingleMapPlayer&&!ownedStream) throw new InvalidOperationException("single_map_player_owned_stream_only");
        ResetAuthenticationCapabilities(); ResetFixedTaskAuthentication(); ResetSourceWorldAuthentication(); ResetSingleMapPlayerAuthentication();
        NativeClock.Retire(); RetireScope(); _pending.Clear(); _controlDeadline.Clear(); ClearControlReplies(); Failure = "";
        ResetNpcDialogueConnection(); ResetLifeSkillConnection();
        ObjectDisposedException.ThrowIf(_disposed,this);
        AuthenticationGeneration++;return ++ConnectionGeneration;
    }
    private bool CompleteConnection(long generation,bool result)
    {
        if(_disposed||generation!=ConnectionGeneration)return false;
        Phase=result?MobileBootstrapPhase.Connected:MobileBootstrapPhase.Disconnected;
        if(result&&EnableNativeClock)NativeClock.Bind(generation);
        DriveNativeClock();DriveKeepalive();return result&&!_disposed&&generation==ConnectionGeneration&&Connection.Connected;
    }
    public async Task<bool> ConnectAsync(string host,int port)
    {
        long generation;Task<bool> connect;
        lock(_connectionLifecycle){generation=BeginConnection();connect=Connection.ConnectAsync(host,port);}
        bool result=await connect;
        lock(_connectionLifecycle)return CompleteConnection(generation,result);
    }
    internal void AttachOwnedStream(Stream transport)
    {
        ArgumentNullException.ThrowIfNull(transport);
        lock(_connectionLifecycle)
        {
            lock(_ownedFacadeStreams){if(_ownedFacadeStreams.TryGetValue(transport,out _))throw new InvalidOperationException("transport_already_owned");_ownedFacadeStreams.Add(transport,new object());}
            long generation;
            try{generation=BeginConnection(ownedStream:true);}catch{transport.Dispose();throw;}
            Connection.AttachOwnedStream(transport);
            if(!CompleteConnection(generation,Connection.Connected)&&_disposed)
            {Connection.Disconnect(false);throw new ObjectDisposedException(nameof(MobileBootstrapClient));}
        }
    }

    public string SendControl(ushort opcode, Versioned value)
    {
        if (!Connection.Connected || Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)
            throw new InvalidOperationException("mobile_client_not_connected");
        if (!ControlInboundRequest(opcode) || (RequireGodotPresentation && opcode == Op.Ping))
            throw new InvalidOperationException("mobile_client_profile_forbids_request");
        if (_pending.Count >= 32 && opcode is not (Op.CharacterLeave or Op.Logout)) throw new InvalidOperationException("mobile_client_pending_capacity");
        if (value is null || value.Version != 1 || !ValidRequestId(value.RequestId))
            throw new InvalidOperationException("mobile_control_metadata_invalid");
        if (RequireGodotPresentation && !AdmitPresentationControl(opcode, value))
            throw new InvalidOperationException("mobile_client_control_phase_or_shape");
        var femaleLeavingPrefix = opcode is Op.CharacterLeave or Op.Logout ? CaptureFemaleEquipmentLeavingPrefix() : null;
        var tumoLeavingPrefix = opcode is Op.CharacterLeave or Op.Logout ? CaptureTumoLeavingPrefix() : null;
        var chanyuanLeavingPrefix = opcode is Op.CharacterLeave or Op.Logout ? CaptureChanyuanLeavingPrefix() : null;
        var rootWeaponLeavingPrefix = opcode is Op.CharacterLeave or Op.Logout ? CaptureRootWeaponLeavingPrefix() : null;
        var rootMedicineLeavingPrefix = opcode is Op.CharacterLeave or Op.Logout ? CaptureRootMedicineLeavingPrefix() : null;
        value = PrepareSourceWorldAuthentication(opcode,value);
        value = PrepareSingleMapPlayerAuthentication(opcode,value);
        value = PrepareTumoDemoAuthentication(opcode,value);
        value = PrepareFemaleProfileAuthentication(opcode,value);
        value = PrepareFemaleEquipmentAuthentication(opcode,value);
        value = PrepareMultiCornerPathAuthentication(opcode,value);
        value = PrepareTaskNotificationRequest(opcode, value);
        value = PrepareManualLevelUpAuthentication(opcode,value);
        value = PrepareStarter261Authentication(opcode,value);
        value = PrepareFixedTaskAuthentication(opcode,value);
        value = PrepareCombatPracticeAuthentication(opcode,value);
        value = PrepareCombatLuohanStopAuthentication(opcode,value);
        value = PrepareRemoteCombatPreviewAuthentication(opcode,value);
        value = PrepareMedicineAuthentication(opcode,value);
        value = PrepareRootMedicineAuthentication(opcode,value);
        value = PrepareRootWeaponAuthentication(opcode,value);
        value = PrepareConfiguredEquipmentAuthentication(opcode,value);
        value = PrepareConfiguredCombatAuthentication(opcode,value);
        value = PrepareChanyuanAuthentication(opcode,value);
        value = PrepareIronSpearAuthentication(opcode,value);
        value = PrepareWanderAuthentication(opcode,value);
        value = PrepareChaseAuthentication(opcode,value);
        value = PrepareDensityChaseAuthentication(opcode,value);
        value = PrepareMedicineShortcutAuthentication(opcode,value);
        string id = value.RequestId.Length == 0 ? Guid.NewGuid().ToString("N") : value.RequestId;
        if (!_pending.TryAdd(id, opcode)) throw new InvalidOperationException("mobile_client_duplicate_pending_id");
        if (opcode == Op.CharacterSelect)
        {
            if (value is not CharacterSelectRequest select || Phase != MobileBootstrapPhase.Authenticated)
            { _pending.Remove(id); _controlDeadline.Complete(id); throw new InvalidOperationException("mobile_client_selection_phase"); }
            RetireScope(); _selectingCharacter = select.CharacterId; Phase = MobileBootstrapPhase.Selecting;
        }
        else if (opcode is Op.CharacterLeave or Op.Logout)
        {
            RetireScope(); RetireOtherControls(id); Phase = MobileBootstrapPhase.Leaving;
            _femaleEquipmentRetiredPrefix = femaleLeavingPrefix;
            _tumoRetiredPrefix = tumoLeavingPrefix;
            _rootMedicineRetired = rootMedicineLeavingPrefix;
            _rootWeaponRetired = rootWeaponLeavingPrefix;
            _chanyuanRetired = chanyuanLeavingPrefix;
            if (opcode == Op.Logout) { AuthenticationGeneration++; ResetAuthenticationCapabilities(); ResetFixedTaskAuthentication(); ResetSourceWorldAuthentication(); ResetSingleMapPlayerAuthentication(); }
        }
        _controlDeadline.Begin(id, _milliseconds());
        if(opcode==MobileTumoDemoOp.StateRequest || opcode==MobileBladeGasSupplyContract.Request)
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_tumoCancellation.Token);
        else if(value is MobileChanyuanLearningRequest)
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_chanyuanCancellation.Token);
        else if(MobileRootWeaponSupplyContract.IsRequestOpcode(opcode))
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_rootWeaponCancellation.Token);
        else if(opcode==MobileRootMedicineContract.Request)
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_rootMedicineCancellation.Token);
        else if(IsFemaleEquipmentRequest(opcode))
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_femaleEquipmentCancellation.Token);
        else if(IsIronSpearRequest(opcode))
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_ironSpearCancellation.Token);
        else if(IsMedicineRequest(opcode))
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_medicineCancellation.Token);
        else if(IsCombatPracticeRequest(opcode))
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_combatCancellation.Token);
        else if(IsStarter261Request(opcode))
            _=Connection.SendPacketAsync(new(opcode,WireJson.Encode((object)(value with{RequestId=id}))),_starter261Cancellation.Token);
        else _ = Connection.SendAsync(opcode, value with { RequestId = id });
        return id;
    }

    public void Pump()
    {
        if (Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected) return;
        TickSourceWorldRoster(); TickFixedShopPreview(); TickFixedTextPreview();
        if (Phase == MobileBootstrapPhase.Failed) return;
        long pumpGeneration = ConnectionGeneration;
        if (Connection.Notices.TryDequeue(out _)) { DisconnectTransport(); return; }
        // Business/phase deadlines remain their independent NEW UX policy.
        // Keepalive below uses complete-packet receive time, not UI Pump delay.
        PruneRemoteCombatPreview();
        TickStarter261(); TickCombatPractice(); TickMedicine(); TickMedicineShortcut();
        if (_controlDeadline.IsExpired(_milliseconds())) { Fail("mobile_control_response_timeout"); return; }
        if (_phaseDeadline.IsExpired(_milliseconds())) { Fail("mobile_world_phase_timeout"); return; }
        if(EquipmentState is {Busy:true} && _milliseconds()-_equipmentRequestedAt>=120_000){Fail("mobile_equipment_timeout");return;}
        TickNpcDialogue(); TickLifeSkills();
        var receiveLease = Connection.CaptureReceiveLease();
        DriveNativeClock();
        while (pumpGeneration == ConnectionGeneration && Phase is not (MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected))
        {
            // A receive fault can arrive during the preceding packet callback.
            // Re-admit at every packet boundary, as original Session.Update's
            // IsRunning guard does. Do not drain a replacement connection from
            // this old Pump invocation, or retire that replacement owner.
            var receive = Connection.TakeIncoming(out var incoming, out var receivedAt, receiveLease.Generation);
            if (receive == ReceiveQueueStatus.OwnerChanged) return;
            if (receive == ReceiveQueueStatus.Closed) { DisconnectTransport(); return; }
            if (receive == ReceiveQueueStatus.Empty) { DriveKeepalive(); return; }
            // Never fish a Pong out of order. Dispatch only the actual FIFO's
            // deadline-before prefix before evaluating a delayed Pump timeout.
            // Late/untrusted packets cannot cross this boundary or extend it.
            if (!_keepalive.CanDrainTimelyPrefix(receivedAt, ConnectionGeneration, AuthenticationGeneration))
            {
                DriveKeepalive();
                if (Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected) return;
            }
            var packet = incoming!;
            if (_observed.Count == 4096) _observed.RemoveAt(0); _observed.Add(packet.Opcode);
            try
            {
                if (TryReceiveFixedShopPreview(packet)) continue;
                if (TryReceiveFixedTextPreview(packet)) continue;
                if (TryReceiveSourceOwnerMotion(packet)) continue;
                if (TryReceiveSourceWorldControl(packet)) continue;
                if (packet.Opcode == TaskValueNotificationCodec.Opcode) { ReceiveTaskValueNotification(packet); continue; }
                if (packet.Opcode == 75) { ReceiveSystemAnnouncement(new(packet.Opcode, packet.Payload)); continue; }
                if(TryReceiveChanyuanControl(packet))continue;
                if(TryDrainRootWeaponPacket(packet))continue;
                if(packet.Opcode==MobileRootWeaponSupplyContract.Reply){ReceiveRootWeaponControl(packet);continue;}
                if(TryDrainRootMedicinePacket(packet))continue;
                if(TryDrainRetiredTumoPacket(packet))continue;
                if(packet.Opcode==MobileTumoDemoOp.State){ReceiveTumoDemoState(packet);continue;}
                if(packet.Opcode==MobileBladeEnemyCombatContract.Impact){ReceiveBladeEnemyImpact(packet);continue;}
                if(packet.Opcode is MobileRootMedicineContract.State or MobileRootMedicineContract.Reply){ReceiveRootMedicineControl(packet);continue;}
                if(packet.Opcode==MobileBladeGasSupplyContract.Reply){ReceiveBladeGasSupplyReply(packet);continue;}
                if(TryReceiveWuxiangObserverControl(packet))continue;
                if(packet.Opcode is MobileBladeObserverContract.Start or MobileBladeObserverContract.Impact){ReceiveBladeObserverControl(packet);continue;}
                if(TryDrainRetiredFemaleEquipmentPacket(packet))continue;
                if(packet.Opcode is MobileFemaleEquipmentOp.State or MobileFemaleEquipmentOp.Reply){ReceiveFemaleEquipmentControl(packet);continue;}
                if(packet.Opcode is MobileIronSpearOp.State or MobileIronSpearOp.Reply){ReceiveIronSpearControl(packet);continue;}
                if(packet.Opcode is MobileMedicineOp.State or MobileMedicineOp.Reply){ReceiveMedicineControl(packet);continue;}
                if(packet.Opcode is OrdinaryCombatOp.State or OrdinaryCombatOp.Reply or OrdinaryCombatOp.Changed){ReceiveCombatPracticeControl(packet);continue;}
                if (ControlOutboundReply(packet.Opcode)) { HandleControl(packet, receivedAt); continue; }
                // Known mobile events may already be queued when the local scope
                // retires. Ignore only that finite set; a legacy/unknown opcode
                // remains a profile violation even while leave is in flight.
                if (Phase == MobileBootstrapPhase.Leaving && (packet.Opcode is 42 or 43 or 44 or 82 or 83 || RequireGodotPresentation && packet.Opcode == 69 || MovementEnabled && packet.Opcode is 49 or 56 || DynamicMovementAttributes && packet.Opcode is 84 or 86 || (EnableOwnerHpAdmission || EnableOrdinaryCreature) && packet.Opcode == 85 || (EnableOwnerHpAdmission || EnableOrdinaryCreature) && packet.Opcode is 86 or 87 || EnableOrdinaryCreature && packet.Opcode is 63 or 64 or 84 or 171 or 172 or 215 or 216 or 217 || EnableTwoPlayer && !FemaleTwoPlayer && packet.Opcode is 47 or 48 or 51 || EnableEquipmentPreview && packet.Opcode is 99 or 101 or 102 or 106 or 417 || (EnableNpcWalk || EnableTwoPlayer && !FemaleTwoPlayer) && packet.Opcode is 218 or 219 or 220 or 221)) continue;
                HandleWorld(new(packet.Opcode, packet.Payload));
            }
            catch (Exception e) when (e is ProtocolException or System.Text.Json.JsonException or InvalidDataException or InvalidOperationException)
            {
                // A callback can replace the connection and then throw. Its old
                // error belongs to the admitted old packet, not the new owner.
                // Preserve the old write prefix, but never Fail the replacement.
                if (pumpGeneration != ConnectionGeneration) return;
                Fail(e is ProtocolException ? "mobile_world_invalid_payload" : e.Message);
            }
        }
    }

    private void DriveNativeClock()
    {
        if(!EnableNativeClock || Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected || !Connection.Connected)return;
        if(NativeClock.TryPing(ConnectionGeneration,_milliseconds()))
        {
            var ping=MobileWorldCodec.EncodePing();
            // Connection-owned writer capture; deliberately no map cancellation token.
            _=Connection.SendPacketAsync(new(ping.Opcode,ping.Payload));
        }
    }

    private void DriveKeepalive()
    {
        if (Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected) return;
        var request = _keepalive.Update(_milliseconds(), ConnectionGeneration, AuthenticationGeneration, Connection.Connected);
        if (_keepalive.Failure.Length != 0) { Fail(_keepalive.Failure); return; }
        // Separate from ordinary pending capacity. This permits exactly one
        // identical-ID retry without weakening SendControl's duplicate guard.
        if (request is not null) _ = Connection.SendAsync(Op.Ping, request);
    }

    private T ReadControl<T>(LegacyPacket packet) where T : Versioned
    {
        ControlDecodeCount++;
        var value = EnableSourceWorld && typeof(T) == typeof(AuthResult)
            ? SourceNpcRoster.Decode<T>(packet.Payload) : packet.Json<T>();
        if (value.Version != 1 || !ValidRequestId(value.RequestId)) throw new InvalidDataException("mobile_control_metadata_invalid");
        return value;
    }
    private static bool ValidRequestId(string? id) => id is not null && id.Length <= 64 &&
        id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.');
    private bool Correlate(string id, ushort expected)
    {
        if (!_pending.TryGetValue(id, out ushort actual) || actual != expected) return false;
        _pending.Remove(id); _controlDeadline.Complete(id); return true;
    }
    private void HandleControl(LegacyPacket packet, long? receivedAt)
    {
        Versioned value; ushort requestOpcode;
        switch (packet.Opcode)
        {
            case Op.AuthResult:
                var auth = ReadControl<AuthResult>(packet);
                if (!_pending.TryGetValue(auth.RequestId, out requestOpcode) || requestOpcode is not (Op.AuthLogin or Op.AuthRegister or Op.AuthResume)) return;
                _pending.Remove(auth.RequestId); _controlDeadline.Complete(auth.RequestId);
                if (auth.RuntimeMode == MobileTumoDemoContract.RuntimeMode) { Fail(MobileBladeActionContract.LegacyReplacementError); return; }
                if (auth.RuntimeMode != (EnableSingleMapPlayer ? SingleMapPlayerIdentity!.Profile : EnableSourceWorld ? Jianxia2.Shared.SourceWorld.SourceWorldWire.Profile : EnableBladeRootEndurance ? MobileBladeRootEnduranceContract.RuntimeMode : EnableBladeRootField ? MobileBladeRootFieldContract.RuntimeMode : EnableBladeRootCombat ? MobileBladeRootCombatContract.RuntimeMode : EnableBladeActionDemo ? MobileBladeActionContract.RuntimeMode : FemaleTwoPlayer ? FemaleTwoPlayerRuntimeMode : EnableFemaleEquipment ? MobileFemaleEquipmentCatalog.RuntimeMode : FemaleProfile ? FemaleProfileRuntimeMode : EnableEquipmentCrossMap ? "new-mobile-two-player-equipment-crossmap-v1" : EnableEquipmentPreview ? "new-mobile-two-player-equipment-preview-v1" : EnableTwoPlayerCrossMap ? TwoPlayerCrossMapRuntimeMode : EnableTwoPlayer ? TwoPlayerRuntimeMode : EnableNpcWalk ? NpcWalkRuntimeMode : EnableCrossMap ? CrossMapRuntimeMode : EnableOrdinaryCreature ? (EnableRepeatedPath ? OrdinaryCreatureRepeatedRuntimeMode : OrdinaryCreatureRuntimeMode) : EnableOwnerHpAdmission ? "new-mobile-owner-hp-fixture-v1" : EnableRepeatedPath ? "new-mobile-repeated-v1" : EnableOnePath ? "new-mobile-metric-v1" : ExpectedRuntimeMode)) { Fail("mobile_runtime_profile_mismatch"); return; }
                if (auth.Success)
                {
                    ValidateSingleMapPlayerAuthentication(auth);
                    ValidateSourceWorldAuthentication(auth);
                    var authenticationDecision = PreflightAuthentication(auth);
                    RetireScope(); _pending.Clear(); _controlDeadline.Clear(); ClearControlReplies();
                    AcknowledgeNpcDialogueRetirementFence();
                    CommitAuthentication(authenticationDecision);
                    SingleMapPlayerAccepted = EnableSingleMapPlayer;
                    SourceWorldAccepted = EnableSourceWorld;
                    SourceFixedAccepted = EnableSourceFixed;
                    AuthenticationGeneration++;
                    AcceptTaskNotificationAuthentication(auth.TaskValueNotificationsAccepted);
                    AcceptGsLifeSkillJournalAuthentication(auth.GsLifeSkillJournalVersion);
                    Phase = MobileBootstrapPhase.Authenticated;
                }
                value = auth; break;
            case Op.Result:
            case Op.Pong:
                ControlDecodeCount++;
                bool configuredResult=TryDecodeConfiguredEquipmentSelection(packet,out var result,out bool staleConfiguredResult);
                if(configuredResult&&staleConfiguredResult)return;
                if ((!configuredResult&&!ConnectionKeepalive.TryDecodeResult(packet,out result)) || !ValidRequestId(result.RequestId))
                    throw new InvalidDataException("mobile_control_metadata_invalid");
                if (packet.Opcode == Op.Result && result.RequestId.Length == 0 && result.Error == "session_replaced")
                { Fail("mobile_session_replaced"); return; }
                bool keepaliveOwned = result.RequestId == _keepalive.Pending?.RequestId && result.RequestOpcode == Op.Ping;
                bool consumed = _keepalive.HandleDecoded(packet.Opcode, result, receivedAt ?? _milliseconds(), ConnectionGeneration, AuthenticationGeneration);
                if (_keepalive.Failure.Length != 0) { Fail(_keepalive.Failure); return; }
                if (keepaliveOwned || (consumed && !_pending.ContainsKey(result.RequestId))) return;
                requestOpcode = result.RequestOpcode;
                // Headless diagnostic Ping remains compatible. Godot UI cannot
                // submit a second Ping owner and consumes automatic Pongs here.
                if (packet.Opcode == Op.Pong && requestOpcode != Op.Ping) return;
                if (!Correlate(result.RequestId, requestOpcode)) return;
                if (ReceiveTumoDemoFailure(result)) return;
                if (ReceiveRootMedicineFailure(result)) return;
                if (ReceiveBladeGasSupplyFailure(result)) return;
                if (ReceiveFemaleEquipmentFailure(result)) return;
                if (requestOpcode == Op.CharacterSelect)
                {
                    if (Phase != MobileBootstrapPhase.Selecting) return;
                    if(result.Success) AcceptConfiguredEquipmentSelection(result.ConfiguredEquipment);
                    _selectionAccepted = result.Success;
                    if (result.Success) _phaseDeadline.Begin(_milliseconds());
                    if (!result.Success) { RetireScope(); Phase = MobileBootstrapPhase.Authenticated; }
                }
                if (requestOpcode is Op.CharacterLeave or Op.Logout)
                {
                    if (!result.Success) { Fail("mobile_lifecycle_control_failed"); return; }
                    RetireScope(); _pending.Clear(); _controlDeadline.Clear(); ClearControlReplies();
                    if (requestOpcode == Op.CharacterLeave) AcknowledgeNpcDialogueRetirementFence();
                    Phase = requestOpcode == Op.Logout ? MobileBootstrapPhase.Connected : MobileBootstrapPhase.Authenticated;
                }
                value = result; break;
            case Op.CharacterListResult:
                var list = ReadControl<CharacterListResult>(packet); requestOpcode = Op.CharacterList;
                if (!Correlate(list.RequestId, requestOpcode)) return; value = list; break;
            case AdventureOp.CreationCatalog:
                var catalog = ReadControl<AdventureCreationCatalog>(packet); requestOpcode = AdventureOp.CreationCatalogRequest;
                if (!Correlate(catalog.RequestId, requestOpcode)) return; value = catalog; break;
            case AdventureOp.CreateResult:
                var created = ReadControl<AdventureCreateResult>(packet); requestOpcode = AdventureOp.Create;
                if (created.RequestOpcode != requestOpcode) throw new InvalidDataException("mobile_control_request_opcode_invalid");
                if (!Correlate(created.RequestId, requestOpcode)) return; value = created; break;
            case StarterStoryOp.Reply:
                var starter=ReadControl<StarterStoryReply>(packet);
                if(!_pending.TryGetValue(starter.RequestId,out requestOpcode))return;
                if(starter.RequestOpcode!=requestOpcode||!IsStarter261Request(requestOpcode))throw new InvalidDataException("mobile_starter261_reply_opcode");
                if(!Correlate(starter.RequestId,requestOpcode))return;
                ReceiveStarter261(starter);value=starter;break;
            default: throw new InvalidDataException("mobile_control_opcode_unavailable");
        }
        if (ControlReplies.Count >= 64) throw new InvalidOperationException("mobile_control_reply_capacity");
        ControlReplies.Enqueue(new(packet.Opcode, requestOpcode, value));
    }

    private void HandleWorld(MobilePacket packet)
    {
        if (EnableSingleMapPlayer && (packet.Opcode is not (4 or 5 or 42 or 44 or 56 or 82 or 83) ||
            packet.Opcode is not (4 or 5) && !SingleMapPlayerAccepted))
            throw new InvalidDataException("single_map_player_world_scope_or_opcode");
        ValidateSourceWorldImmutablePacket(packet);
        ObserveBladeEnemyLifecycle(packet);
        if(TryReceiveBladeEnemyWorld(packet))return;
        ObserveBladeRootCombatLifecycle(packet);
        ObserveWuxiangObserverLifecycle(packet);
        if(TryReceiveWuxiangObserverWorld(packet))return;
        ObserveBladeObserverLifecycle(packet);
        if(TryReceiveBladeObserverWorld(packet))return;
        if(TryReceiveTumoDemoWorld(packet))return;
        PruneRemoteCombatPreview();
        ObserveRemoteCombatLifecycle(packet);
        if (TryReceiveRemoteCombatPreview(packet)) return;
        if(packet.Opcode==85&&FemaleEquipmentAccepted&&(!FemaleTwoPlayer||new PacketReader(packet.Payload).Guid().TypeId!=11)){ReceiveFemaleSupplierHealth(packet);return;}
        if(packet.Opcode==197){if(Phase==MobileBootstrapPhase.Leaving)return;ReceivePracticeStop(MobileWorldCodec.DecodeSpellStop(packet));return;}
        if(EnableCombatPractice&&packet.Opcode is 188 or 193 or 194 or 195 or 176){if(Phase==MobileBootstrapPhase.Leaving)return;ReceiveCombatPracticeWorld(packet);return;}
        if(TryReceiveMedicineShortcutWorld(packet))return;
        if(TryReceiveWanderWorld(packet))return;
        if(TryReceiveRootWeaponWorld(packet))return;
        if(TryReceiveRootMedicineWorld(packet))return;
        if(TryReceiveMedicineWorld(packet))return;
        if (packet.Opcode == 41 && TryHandleLifeSkillRpc(packet)) return;
        if (packet.Opcode == MobileGsLifeSkillJournalContract.Reply && TryHandleGsLifeSkillJournal(packet)) return;
        if (EnableNpcDialogue && IsNpcDialogueOpcode(packet.Opcode)) { HandleNpcDialogue(packet); return; }
        switch (packet.Opcode)
        {
            case 5 when EnableNativeClock:
                var systemTime=MobileWorldCodec.DecodeSystemTime(packet);
                NativeClock.ApplySystemTime(ConnectionGeneration,systemTime);
                return;
            case 4 when EnableNativeClock:
                var pong=MobileWorldCodec.DecodePong(packet);
                NativeClock.ApplyPong(ConnectionGeneration,_milliseconds(),_unixMilliseconds(),pong.ServerUnixMilliseconds);
                return; // Never consume a JSON pending request or acknowledge1400.
            case 44:
                var load = MobileWorldCodec.DecodeLoadMap(packet);
                if (FemaleProfile && (!FemaleProfileAccepted || load.InstanceGuid.MapId != 25)) throw new InvalidDataException("mobile_female_profile_map25_only");
                bool initialLoad = Phase == MobileBootstrapPhase.Selecting && _selectionAccepted;
                if (EnableSingleMapPlayer && (!SingleMapPlayerAccepted || !initialLoad))
                    throw new InvalidDataException("single_map_player_initial_load_required");
                bool transition = Phase is MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad;
                if ((!initialLoad && !transition) || load.HeroGuid != ObjGuid.Create(_selectingCharacter, 11) ||
                    _selectingCharacter == 0 || !MobileBootstrapPresentation.SupportedInstance(load.InstanceGuid, SingleMapPlan) || (EnableNpcWalk||EnableTwoPlayer&&!EnableTwoPlayerCrossMap) && load.InstanceGuid.MapId!=25 ||
                    transition && (!WorldOwnerCurrent || load.HeroGuid != _worldOwner!.Hero))
                    throw new InvalidDataException("mobile_load_owner_or_phase");
                // NEW bounded support: serial same-instance transitions, or explicit
                // crossmap profile25<->8. Empty45 cannot identify stale wire epochs.
                // A repeated44 while Loading/AwaitingEnter fails above. Empty45 has no wire epoch.
                if (transition && load.InstanceGuid != EnteredMap?.InstanceGuid &&
                    !(EnableCrossMap && EnteredMap is { } previous &&
                      MobileBootstrapPresentation.SupportedInstance(previous.InstanceGuid) &&
                      previous.InstanceGuid.MapId != load.InstanceGuid.MapId))
                    throw new InvalidDataException("mobile_transition_instance_unsupported");
                var projected = RequireGodotPresentation
                    ? MobileBootstrapPresentation.ProjectMap(InstanceId, ConnectionGeneration, ScopeEpoch + 1, load, _selectingCharacter, SingleMapPlan) with { PortalTravel = EnableCrossMap }
                    : null;
                RetireMapScope(); // Every44, including identical instance/position, owns a fresh local view.
                AcknowledgeNpcDialogueRetirementFence(); // Validated44 follows old-map writer retirement.
                _worldOwner = new(InstanceId, ConnectionGeneration, AuthenticationGeneration, load.HeroGuid);
                if (projected is not null)
                    Presentation = new(projected, false, null, EmptyNpcs());
                if(FemaleEquipmentAccepted)OrdinaryScope=new(load.HeroGuid,load.InstanceGuid,1,OrdinaryAdmissionPolicy.CanonicalCreatureV1);
                if (!EnableSourceWorld && EnableOrdinaryCreature && projected?.Definition.AllowsOrdinaryCreature == true) OrdinaryScope = new(load.HeroGuid, load.InstanceGuid, MobileOrdinaryDefinitions.ForMap(load.InstanceGuid.MapId,EnableCrossMap,includeLearningNpc:EnableCrossMap,includeCombatNpc:!EnableGsNpcHealthV2&&!EnableRegisteredSkillTargets&&(EnableCombatPractice&&_combatPracticeAccepted||TumoDemoAdmitted),includeCombatDensity:EnableCombatDensity&&_combatDensityAccepted||BladeRootFieldAdmitted,includeCombatField:EnableCombatField&&_combatFieldAccepted||BladeRootFieldAdmitted).Count + ConfiguredRenderSpawns(load.InstanceGuid.MapId).Count + (BladeRootEnduranceCampAdmitted && load.InstanceGuid.MapId == 8 ? MobileBladeEnduranceCampContract.TargetCatalog.Count : 0), OrdinaryAdmissionPolicy.CanonicalCreatureV1, EnableNpcWalk, EnableCrossMap && load.InstanceGuid.MapId == 8, EnableCrossMap,allowCombatNpc:EnableCombatPractice&&_combatPracticeAccepted||TumoDemoAdmitted,allowCombatDensity:EnableCombatDensity&&_combatDensityAccepted||BladeRootFieldAdmitted,allowCombatField:EnableCombatField&&_combatFieldAccepted||BladeRootFieldAdmitted,allowCombatWander:EnableCombatWander&&_combatWanderAccepted,allowCombatDensityWander:EnableCombatDensityWander&&_combatDensityWanderAccepted,allowCombatFieldWander:EnableCombatFieldWander&&_combatFieldWanderAccepted,allowBladeEnemyChase:!EnableRegisteredSkillTargets&&BladeRootMode&&_bladeRootEnemyChaseAccepted,allowBladeEnduranceCamp:BladeRootEnduranceCampAdmitted,configuredSpawns:ConfiguredRenderSpawns(load.InstanceGuid.MapId));
                if(EnableTwoPlayer)RemotePlayerScope=new(load.HeroGuid,load.InstanceGuid,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowCrossMapRemote:EnableTwoPlayerCrossMap,allowEquipment:EnableEquipmentPreview||FemaleTwoPlayer||BladeRootMode&&_bladeObserverAccepted,allowFemalePlayer:FemaleTwoPlayer);
                LoadingMap = load; Phase = MobileBootstrapPhase.Loading; BeginSourceWorldMap(load); LoadCount++; return;
            case 42:
                var enter = MobileWorldCodec.DecodeEnterMap(packet);
                if(EnableMultiCornerPath&&enter.InstanceGuid.MapId!=25&&!(EnableEquipmentCrossMap&&enter.InstanceGuid.MapId==8))throw new InvalidDataException("mobile_multicorner_path_map_domain");
                if (Phase != MobileBootstrapPhase.AwaitingEnter || LoadingMap is not { } expected ||
                    enter.HeroGuid != expected.HeroGuid || enter.InstanceGuid != expected.InstanceGuid)
                    throw new InvalidDataException("mobile_enter_owner_or_phase");
                if (RequireGodotPresentation)
                {
                    MobileBootstrapPresentation.ValidateEnter(Presentation.Map!, enter);
                    Presentation = new(Presentation.Map, true, null, EmptyNpcs());
                }
                EnteredMap = enter; Phase = MobileBootstrapPhase.InMap; _phaseDeadline.Clear();
                if (EnableSourceWorld) _sourceRosterStartedAt = _milliseconds();
                return;
            case 69 when RequireGodotPresentation:
                var rename = MobileWorldCodec.DecodeRename(packet); // Full decode precedes active-scope lookup or mutation.
                if (!WorldOwnerCurrent || Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_rename_owner_or_phase");
                if (Phase != MobileBootstrapPhase.InMap) return;
                if (EnableTwoPlayer && rename.Guid != HeroGuid && rename.Guid.TypeId == 11)
                { RemotePlayerScope?.Registry.ApplyRename(rename); return; }
                if (HasOrdinaryNpcPresentation && rename.Guid != HeroGuid)
                { OrdinaryScope?.Registry.ApplyRename(rename); return; }
                object? renameCreation = Presentation.Hero is { } namedHero && namedHero.Guid == rename.Guid
                    ? namedHero : Presentation.Npcs.GetValueOrDefault(rename.Guid);
                if (renameCreation is null || !_objects.ContainsKey(rename.Guid) || !Presentation.ContainsCreation(rename.Guid, renameCreation)) return;
                _renamedObjects[rename.Guid] = new(renameCreation, rename.Name);
                Presentation = new(Presentation.Map, true, Presentation.Hero, Presentation.Npcs, HeroAttributes, _renamedObjects);
                return;
            case 82:
                if (Phase != MobileBootstrapPhase.InMap || EnteredMap is null) throw new InvalidDataException("mobile_create_before_enter");
                // Route by the fixed GUID prefix; ordinary body validation stays in its one ingress.
                var incomingGuid = new PacketReader(packet.Payload).Guid();
                if (FemaleProfile && (!FemaleProfileAccepted || incomingGuid != HeroGuid && !FemaleEquipmentAccepted)) throw new InvalidDataException("mobile_female_profile_owner_only");
                if(EnableTwoPlayer && incomingGuid!=HeroGuid && incomingGuid.TypeId==11)
                {
                    if(!WorldOwnerCurrent||!_objects.TryGetValue(HeroGuid,out var self)||self.Body is not HeroCreateBody||RemotePlayerScope is not { } remote||!remote.Registry.Active)throw new InvalidDataException("remote_before_hero");
                    if(BladeRootMode&&_bladeObserverAccepted&&MobileWorldCodec.DecodeCreateObject(packet,HeroGuid).Body is PlayerCreateBody remoteBody)ValidateBladeObserverEquipment(incomingGuid,remoteBody.Player.VisibleEquipment);
                    bool existed=remote.Registry.FindController(incomingGuid)is not null;remote.Receive(packet);if(!existed)CreateCount++;return;
                }
                if (RequireGodotPresentation && incomingGuid != HeroGuid &&
                    Presentation.Map?.Definition.AllowsOrdinaryCreature != true &&
                    !(SourceFixedAccepted && SourceFixedRoster?.Find(incomingGuid) is not null && OrdinaryScope?.AllowsCreature(incomingGuid) == true))
                    throw new InvalidDataException("mobile_map_npc_not_configured");
                if (HasOrdinaryNpcPresentation && incomingGuid != HeroGuid)
                {
                    if (OrdinaryScope?.AllowsCreature(incomingGuid) != true || !WorldOwnerCurrent ||
                        !_objects.TryGetValue(HeroGuid, out var admittedHero) || admittedHero.Body is not HeroCreateBody ||
                        OrdinaryScope is not { } ordinary || !ordinary.Registry.Active)
                        throw new InvalidDataException("mobile_ordinary_owner_or_hero");
                    bool existed = ordinary.Registry.FindController(incomingGuid) is not null;
                    ordinary.Receive(packet);
                    if (!existed) CreateCount++;
                    return;
                }
                var obj = MobileWorldCodec.DecodeCreateObject(packet, HeroGuid);
                if (obj.Body is PlayerCreateBody && obj.Guid != HeroGuid) throw new InvalidDataException("mobile_dynamic_player_membership_unsupported");
                if (_objects.ContainsKey(obj.Guid)) throw new InvalidDataException("mobile_duplicate_create");
                if (_objects.Count >= 2) throw new InvalidDataException("mobile_bootstrap_entity_capacity");
                if (obj.Body.Locatable.InstanceGuidConsumedDiscarded != EnteredMap.InstanceGuid)
                    throw new InvalidDataException("mobile_object_instance_scope");
                if (RequireGodotPresentation)
                {
                    if (obj.Body is HeroCreateBody heroBody)
                    {
                        var inventoryBag = EnableEquipmentPreview ? ExtractRootMedicineInventory(obj.Guid,heroBody) ?? ExtractMedicineInventory(obj.Guid,heroBody) : null;
                        if(!_configuredEquipmentAccepted&&(inventoryBag??heroBody.Hero.Inventory.Bag).Concat(heroBody.Hero.Inventory.Equipment).Any(x=>ConfiguredWeaponDefinitions.FindType(x.Item.TypeId) is not null))throw new InvalidDataException("configured_equipment_capability_required");
                        var creation = MobileBootstrapPresentation.ProjectHero(EnteredMap, obj, EquipmentInventoryEnabled, MovementEnabled || EnableOrdinaryCreature,inventoryBag,IronSpearAdmitted,WeaponSupplyAdmitted,FemaleProfileAccepted,FemaleEquipmentAccepted,TumoDemoAdmitted,BladeRootMode && TumoDemoAdmitted,_rootWeaponSupplyAccepted,configuredEquipment:_configuredEquipmentView,configuredSourceAccepted:_configuredCombatAccepted,taskCashCapabilities:AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?_taskCashCapabilities:null,singleMapPlan:SingleMapPlan);
                        if(EquipmentInventoryEnabled)EquipmentState=new(obj.Guid,heroBody,inventoryBag,IronSpearAdmitted||EnableCombatMedicine&&_medicineAccepted,IronSpearAdmitted||EnableCombatHpMedicine&&_hpMedicineAccepted,IronSpearAdmitted,WeaponSupplyAdmitted,FemaleEquipmentAccepted,TumoDemoAdmitted,BladeRootMode && TumoDemoAdmitted,_rootWeaponSupplyAccepted,configuredEquipment:_configuredEquipmentView,configuredSourceAccepted:_configuredCombatAccepted);
                        if(BladeRootMode && _rootMedicineAccepted)SyncRootMedicineSlots();
                        if (EnableOwnerHpAdmission || EnableTwoPlayer || DynamicMovementAttributes)
                            if(AcceptedTaskFlowVersion==MobileTaskFlowContract.Version&&TaskFlowDomain?.Contains(heroBody.Values64[22])!=true)throw new InvalidDataException("mobile_task_flow_creation_experience");
                            HeroAttributes = new(new(InstanceId, ConnectionGeneration, ScopeEpoch, obj.Guid, creation), ObjectPropertyType.Hero, heroBody.Values64, EnableTwoPlayer || DynamicMovementAttributes ? heroBody.Values32 : null);
                        Presentation = new(Presentation.Map, true, creation, Presentation.Npcs, HeroAttributes, _renamedObjects);
                        InstallHeroLife(heroBody.Unit.IsDead);
                    }
                    else
                    {
                        _npcs.Add(obj.Guid, MobileBootstrapPresentation.ProjectNpc(EnteredMap, obj));
                        Presentation = new(Presentation.Map, true, Presentation.Hero, CopyNpcs(), HeroAttributes, _renamedObjects);
                    }
                }
                _objects.Add(obj.Guid, obj);
                if (MovementEnabled && obj.Guid == HeroGuid && obj.Body is HeroCreateBody)
                {
                    if (_movementInitialized) throw new InvalidDataException("mobile_one_path_hero_recreation");
                    _movementInitialized = true;
                    if (EnableRepeatedPath)
                    {
                        RepeatedPath = new(HeroGuid, obj.Body.Locatable.Position, obj.Body.Locatable.Direction, enableMultiCornerPath: _multiCornerPathAccepted);
                        if (EnableSingleMapPlayer) RepeatedPath.SetNavigation(_singleMapNavigation!);
                    }
                    else OnePath = new(HeroGuid, obj.Body.Locatable.Position, obj.Body.Locatable.Direction);
                }
                CreateCount++; return;
            case 218 when EnableNpcWalk || EnableTwoPlayer:
                if (!WorldOwnerCurrent || Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_move_change_scope");
                var changeGuid = new PacketReader(packet.Payload).Guid();
                var changeScope = changeGuid.TypeId == 11 && EnableTwoPlayer ? RemotePlayerScope : changeGuid.TypeId == 10 && EnableNpcWalk ? OrdinaryScope : null;
                if (changeScope is null || !changeScope.Registry.Active) throw new InvalidDataException("mobile_move_change_scope");
                changeScope.Registry.ReceiveMoveChange(packet); return;
            case 219 or 220 or 221 when EnableNpcWalk || EnableTwoPlayer:
                if(!WorldOwnerCurrent||Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_unit_turn_scope");
                var turnGuid=new PacketReader(packet.Payload).Guid();
                var turnScope=turnGuid.TypeId==11&&EnableTwoPlayer?RemotePlayerScope:turnGuid.TypeId==10&&EnableNpcWalk?OrdinaryScope:null;
                if(turnScope is null||!turnScope.Registry.Active)throw new InvalidDataException("mobile_unit_turn_scope");
                turnScope.ReceiveTurn(packet);return;
            // NEW exact current28732 only. Do not enable unrelated NPC walk/turn opcodes.
            case 215 when BladeRootMode && _bladeRootEnemyChaseAccepted:
                if(!WorldOwnerCurrent || OrdinaryScope is not { } chaseScope || !chaseScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("blade_enemy_chase_scope");
                var chasePacket=OrdinaryPathPacket.Decode(packet);
                if(!chaseScope.AllowsBladeEnemyChase(chasePacket.Guid))throw new InvalidDataException("blade_enemy_chase_target");
                if(chaseScope.Registry.FindController(chasePacket.Guid) is not { } chaseTarget || !chaseScope.Current(chaseTarget) || chaseTarget.Snapshot().Body.Unit.IsDead)return;
                chaseScope.ApplyPath(chasePacket,true);return;
            case 215 or 216 when EnableNpcWalk:
                if(!WorldOwnerCurrent || OrdinaryScope is not { } pathScope || !pathScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_creature_path_scope");
                var pathPacket=OrdinaryPathPacket.Decode(packet);pathScope.ApplyPath(pathPacket,packet.Opcode==215);return;
            case 217 when EnableOrdinaryCreature:
                if (!WorldOwnerCurrent || OrdinaryScope is not { } stopScope || !stopScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_creature_stop_scope");
                var stopReader = new PacketReader(packet.Payload);
                var stopGuid = stopReader.Guid();
                var stopPosition = stopReader.Vec3();
                var stopDirection = stopReader.Vec3();
                stopReader.EnsureEnd();
                if(BladeRootMode)
                {
                    if(!_bladeRootEnemyChaseAccepted||!stopScope.AllowsBladeEnemyChase(stopGuid))throw new InvalidDataException("blade_enemy_chase_stop_target");
                    if(stopScope.Registry.FindController(stopGuid) is not {} chaseStopTarget||!stopScope.Current(chaseStopTarget)||chaseStopTarget.Snapshot().Body.Unit.IsDead)return;
                }
                stopScope.ApplyStopCorrection(stopGuid, stopPosition, stopDirection);
                return;
            case 63 when EnableOrdinaryCreature:
                var face = MobileWorldCodec.DecodeObjectFace(packet);
                if(face.Guid==HeroGuid)throw new InvalidDataException("ordinary_face_is_self");
                if(!WorldOwnerCurrent||Phase!=MobileBootstrapPhase.InMap)throw new InvalidDataException("ordinary_face_phase");
                var faceScope = face.Guid.TypeId==11&&EnableTwoPlayer ? RemotePlayerScope : face.Guid.TypeId==10 ? OrdinaryScope : null;
                if(faceScope is null||!faceScope.Registry.Active)throw new InvalidDataException("ordinary_face_scope");
                if(BladeRootMode&&face.Guid.TypeId==10)
                {
                    // NEW committed-counter feedback. Original63 has no creation field:
                    // Host current-lease FIFO owns ordering; unknown/dead entries never turn.
                    if(!_bladeRootEnemyCombatAccepted||EnteredMap?.InstanceGuid.MapId!=8||
                        face.Guid!=ObjGuid.Create(MobileBladeEnemyCombatContract.NpcUid,10))
                        throw new InvalidDataException("blade_enemy_face_target");
                    if(faceScope.Registry.FindController(face.Guid) is not {} enemyFaceTarget||!faceScope.Current(enemyFaceTarget)||
                        enemyFaceTarget.Snapshot().Body.Unit.IsDead)return;
                    if(faceScope.Project(enemyFaceTarget).Asset!=OrdinaryAssetContract.Creature1183)
                        throw new InvalidDataException("blade_enemy_face_asset");
                    if(face.Direction.Y!=0)throw new InvalidDataException("blade_enemy_face_direction");
                }
                faceScope.Registry.ReceiveObjectFace(packet);return;
            case 64 when EnableOrdinaryCreature:
                var relocateReader = new PacketReader(packet.Payload);
                var relocateGuid = relocateReader.Guid();
                var relocatePosition = relocateReader.Vec3();
                var relocateDirection = relocateReader.Vec3();
                relocateReader.EnsureEnd();
                // Original lookup includes remote Player as well as Creature.
                // Hero's additional AutoWay stop remains outside this consumer.
                if (relocateGuid == HeroGuid) throw new InvalidDataException("ordinary_relocate_is_self");
                var relocateScope = relocateGuid.TypeId == 11 && EnableTwoPlayer ? RemotePlayerScope :
                    relocateGuid.TypeId == 10 ? OrdinaryScope : null;
                if (!WorldOwnerCurrent || relocateScope is null || !relocateScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_object_relocate_scope");
                relocateScope.ApplyRelocate(relocateGuid, relocatePosition, relocateDirection);
                return;
            case 171 or 172 when EnableOrdinaryCreature:
                if(ReceiveHeroLife(packet)){if(packet.Opcode==171){InvalidateMedicineSession();RetireRootMedicineOperation();RetireRootWeapons();RetireMedicineShortcut();RetireIronSpear();}return;}
                if(ReceiveRemotePlayerLife(packet))return;
                if (!WorldOwnerCurrent || OrdinaryScope is not { } lifeScope || !lifeScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_creature_life_scope");
                var lifeReader = new PacketReader(packet.Payload);
                var lifeGuid = lifeReader.Guid();
                if (packet.Opcode == 171)
                {
                    _ = lifeReader.String16(); // Source discards the first string.
                    if (lifeReader.Remaining != 0)
                    {
                        _ = lifeReader.Guid(); // Optional killer tuple is parsed together.
                        _ = lifeReader.String16();
                    }
                }
                lifeReader.EnsureEnd(); // NEW strict malformed/trailing guard before effects.
                lifeScope.ApplyDead(lifeGuid, packet.Opcode == 171);
                if(packet.Opcode==171)ObserveCombatDeath(lifeGuid);
                return;
            case 99 or 101 or 102 or 106 or 417 when EquipmentInventoryEnabled:
                // NEW finite transition policy: decode queued old-map equipment messages
                // but never apply them between retirement and the next map becoming active.
                if(EnableEquipmentCrossMap && WorldOwnerCurrent && Phase is (MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                {
                    if(packet.Opcode==417)_=MobileWorldCodec.DecodeEquipmentReload(packet);
                    else if(packet.Opcode==102)_=MobileWorldCodec.DecodeInventoryCreate(packet);
                    else if(packet.Opcode==106)_=MobileWorldCodec.DecodeInventorySwap(packet);
                    else new PacketReader(packet.Payload).EnsureEnd();
                    return;
                }
                if(!WorldOwnerCurrent||EquipmentState is not {Active:true} equipment||Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad))throw new InvalidDataException("mobile_equipment_scope");
                if(packet.Opcode==417)
                {
                    var equipmentUpdate=MobileWorldCodec.DecodeEquipmentReload(packet);
                    if(equipmentUpdate.Guid==HeroGuid)equipment.CheckVisible(equipmentUpdate.Equipment);
                    else if(RemotePlayerScope is {} remoteEquipment){ValidateBladeObserverEquipment(equipmentUpdate.Guid,equipmentUpdate.Equipment);remoteEquipment.ReceiveRemoteEquipment(packet);}
                    else throw new InvalidDataException("mobile_equipment_remote_scope");
                }
                else if(packet.Opcode==102)equipment.ApplyCreate(MobileWorldCodec.DecodeInventoryCreate(packet));
                else if(packet.Opcode==106)equipment.ApplySwap(MobileWorldCodec.DecodeInventorySwap(packet));
                else equipment.Acknowledge(packet);
                return;
            case 86 or 87 when (EnableTwoPlayer || EnableOwnerHpAdmission || packet.Opcode == 86 && DynamicMovementAttributes) && new PacketReader(packet.Payload).Guid() == (_worldOwner?.Hero ?? default):
                // Original single-property consumers write raw state without the
                // masked84/85 notification path. No synthetic masked packet.
                var singleUpdate = AttributeCodec.Decode(packet, ObjectPropertyType.Hero);
                if (!WorldOwnerCurrent || singleUpdate.Guid != _worldOwner!.Hero)
                    throw new InvalidDataException("mobile_hero_single_attributes_owner");
                if ((EnableTwoPlayer || DynamicMovementAttributes) && Phase is MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading) return;
                if (Phase != MobileBootstrapPhase.InMap || Presentation.Hero is not { } singleHero ||
                    HeroAttributes is not { Active: true } singleAttributes ||
                    singleAttributes.Scope.FacadeId != InstanceId || singleAttributes.Scope.ConnectionGeneration != ConnectionGeneration ||
                    singleAttributes.Scope.MapEpoch != ScopeEpoch || !ReferenceEquals(singleAttributes.Scope.CreationIdentity, singleHero) ||
                    !_objects.TryGetValue(HeroGuid, out var singleObject) || singleObject.Body is not HeroCreateBody)
                    throw new InvalidDataException("mobile_hero_single_attributes_creation");
                singleAttributes.ApplyHeroSingleLimited(singleUpdate, auraOnly: !EnableTwoPlayer && DynamicMovementAttributes);
                Presentation = new(Presentation.Map, true, singleHero, Presentation.Npcs, singleAttributes, _renamedObjects);
                return;
            case 84 or 85 when (EnableTwoPlayer || packet.Opcode == 84 && DynamicMovementAttributes) && new PacketReader(packet.Payload).Guid()==(_worldOwner?.Hero ?? default):
                var selfUpdate=AttributeCodec.Decode(packet,ObjectPropertyType.Hero);
                if(!WorldOwnerCurrent)throw new InvalidDataException("mobile_hero_attributes_owner");
                // NEW transition boundary:43 retires the previous creation's overlay.
                // Old queued attributes are decoded but cannot mutate the next map.
                if(Phase is MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading)return;
                if(Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingEnter)||
                    Presentation.Hero is not {} selfHero||HeroAttributes is not {Active:true} selfAttributes||
                    selfAttributes.Scope.FacadeId!=InstanceId||selfAttributes.Scope.ConnectionGeneration!=ConnectionGeneration||
                    selfAttributes.Scope.MapEpoch!=ScopeEpoch||!ReferenceEquals(selfAttributes.Scope.CreationIdentity,selfHero)||
                    !_objects.TryGetValue(HeroGuid,out var selfObject)||selfObject.Body is not HeroCreateBody)
                    throw new InvalidDataException("mobile_hero_attributes_creation");
                selfAttributes.ApplyPlayerLimited(selfUpdate, auraOnly: !EnableTwoPlayer, allowGrowth: EnableManualLevelUp && _manualLevelUpAccepted, allowMana: EnableCombatFuhu && _combatFuhuAccepted || EnableCombatMedicine && _medicineAccepted || TumoDemoAdmitted, taskFlowDomain: TaskFlowDomain);
                if(selfAttributes.Active&&ReferenceEquals(HeroAttributes,selfAttributes)&&ReferenceEquals(Presentation.Hero,selfHero))
                    Presentation=new(Presentation.Map,true,selfHero,Presentation.Npcs,selfAttributes,_renamedObjects);
                ObserveHeroLifeHealth(selfUpdate);
                if(packet.Opcode==85)ObserveRootMedicineHealth(selfUpdate);
                return;
            case 84 or 85 or 86 or 87 when EnableTwoPlayer && new PacketReader(packet.Payload).Guid().TypeId==11:
                if(!WorldOwnerCurrent||RemotePlayerScope is not { } playerAttributes||!playerAttributes.Registry.Active||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_remote_attributes_scope");
                playerAttributes.ReceiveRemoteAttributes(packet,allowLevel:EnableManualLevelUp&&_manualLevelUpAccepted);return;
            case 84 or 86 when EnableOrdinaryCreature:
                if (!WorldOwnerCurrent || OrdinaryScope is not { } speedScope || !speedScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_creature_speed_scope");
                var speedUpdate = AttributeCodec.Decode(packet, ObjectPropertyType.Creature);
                // NEW finite support: reject every mask bit except rawF32 slots9 and10,
                // including padding bits. Decode the whole packet before any write.
                if (speedUpdate.Mask is { } speedMaskMemory)
                {
                    var speedMask = speedMaskMemory.Span;
                    if (speedMask[0] != 0 || (speedMask[1] & ~6) != 0 || speedMask[2] != 0 || speedMask[3] != 0)
                        throw new InvalidDataException("mobile_creature_speed_mask");
                } // Original86 is one raw write and has no masked notification path.
                int? speedBits = null, turnBits = null;
                foreach (var value in speedUpdate.Values)
                {
                    int raw = unchecked((int)(uint)value.RawBits);
                    float speed = BitConverter.Int32BitsToSingle(raw);
                    if ((value.Index != 9 && value.Index != 10) || !float.IsFinite(speed) || speed < 0)
                        throw new InvalidDataException("mobile_creature_speed_value");
                    if (value.Index == 9) speedBits = raw; else turnBits = raw;
                }
                speedScope.ApplyMoveSpeed32(speedUpdate.Guid, speedBits, turnBits);
                return;
            case 85 or 87 when EnableOrdinaryCreature:
                if (!WorldOwnerCurrent || OrdinaryScope is not { } healthScope || !healthScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_creature_health_scope");
                var healthUpdate = AttributeCodec.Decode(packet, ObjectPropertyType.Creature);
                long? healthValue = null, maximumValue = null;
                foreach (var value in healthUpdate.Values)
                {
                    if (value.Index is not (3 or 4) || value.RawBits > int.MaxValue)
                        throw new InvalidDataException("mobile_creature_health_profile_payload");
                    if (value.Index == 3) healthValue = (long)value.RawBits;
                    else maximumValue = (long)value.RawBits;
                }
                // Unknown GUID is a decoded no-op, as the source lookup. Local
                // identity cannot distinguish delayed same-GUID wire updates.
                healthScope.ApplyHealth64(healthUpdate.Guid, healthValue, maximumValue);
                return;
            case 85 when EnableOwnerHpAdmission:
                if (Phase != MobileBootstrapPhase.InMap || Presentation.Hero is not { } currentHero ||
                    HeroAttributes is not { Active: true } attributes ||
                    !ReferenceEquals(attributes.Scope.CreationIdentity, currentHero) ||
                    attributes.Scope.FacadeId != InstanceId || attributes.Scope.ConnectionGeneration != ConnectionGeneration ||
                    attributes.Scope.MapEpoch != ScopeEpoch || !_objects.TryGetValue(HeroGuid, out var knownHero) || knownHero.Body is not HeroCreateBody)
                    throw new InvalidDataException("mobile_owner_hp_unknown_creation");
                var update = AttributeCodec.Decode(packet, ObjectPropertyType.Hero);
                if(update.Guid != HeroGuid || update.Values.Count != 1 || update.Values[0].Index != 3 || update.Values[0].RawBits > int.MaxValue)
                    throw new InvalidDataException("mobile_owner_hp_profile_payload");
                attributes.Apply(update);
                // Synchronous property callbacks may retire/replace the facade
                // scope. Keep the committed raw write, never republish its hero.
                if (Phase != MobileBootstrapPhase.InMap || !attributes.Active ||
                    !ReferenceEquals(HeroAttributes, attributes) || !ReferenceEquals(Presentation.Hero, currentHero) ||
                    attributes.Scope.FacadeId != InstanceId || attributes.Scope.ConnectionGeneration != ConnectionGeneration ||
                    attributes.Scope.MapEpoch != ScopeEpoch || !ReferenceEquals(attributes.Scope.CreationIdentity, currentHero)) return;
                Presentation = new(Presentation.Map, true, currentHero, Presentation.Npcs, attributes, _renamedObjects);
                return;
            case 56:
                if (EnableRepeatedPath)
                {
                    if (Phase != MobileBootstrapPhase.InMap || RepeatedPath is null) throw new InvalidDataException("repeated_speed_before_hero");
                    var combatSpeed=MobileWorldCodec.DecodeSpeedSettings(packet);
                    RepeatedPath.Install(combatSpeed);_combatSpeedEpoch=combatSpeed.SpeedEpoch;_combatHasSpeed=true;
                    QueueRepeatedBatch(); RepeatedPath.AcknowledgmentQueued(); return;
                }
                if (!EnableOnePath || Phase != MobileBootstrapPhase.InMap || OnePath is null)
                    throw new InvalidDataException("mobile_speed_before_hero_or_optin");
                QueueMovement(OnePath.Install(MobileWorldCodec.DecodeSpeedSettings(packet)));
                OnePath.AcknowledgmentQueued(); return;
            case 51 when EnableTwoPlayer:
                // Passive original Player heading; no owner/Hero control or movement authority.
                var playerTurn = MobileWorldCodec.DecodePlayerTurn(packet);
                if (playerTurn.Guid == HeroGuid) throw new InvalidDataException("remote_turn_is_self");
                if (Phase != MobileBootstrapPhase.InMap || !WorldOwnerCurrent || RemotePlayerScope is not { } turningRemote)
                    throw new InvalidDataException("remote_turn_phase");
                turningRemote.Registry.ReceivePlayerTurn(packet); return;
            case 47 or 48 when EnableTwoPlayer:
                if(Phase!=MobileBootstrapPhase.InMap||!WorldOwnerCurrent||RemotePlayerScope is not { } remoteMotion)throw new InvalidDataException("remote_motion_phase");
                if(new PacketReader(packet.Payload).Guid()==HeroGuid)throw new InvalidDataException("remote_motion_is_self");
                remoteMotion.ReceiveRemoteMotion(packet);return;
            case 49:
                if(EnableTwoPlayer && new PacketReader(packet.Payload).Guid()!=HeroGuid)
                {
                    if(Phase!=MobileBootstrapPhase.InMap||!WorldOwnerCurrent||RemotePlayerScope is not { } remoteStop)throw new InvalidDataException("remote_stop_phase");
                    remoteStop.ReceiveRemoteMotion(packet);return;
                }
                // No exceptional owner-stop producer is admitted by this bounded profile.
                // An incoming49 is a visible violation, never an ACK of the newest path.
                if (EnableRepeatedPath) throw new InvalidDataException("repeated_unexpected_owner_stop");
                if (!EnableOnePath || Phase != MobileBootstrapPhase.InMap || OnePath is null)
                    throw new InvalidDataException("mobile_stop_before_hero_or_optin");
                OnePath.ApplyStop(MobileWorldCodec.DecodeStopNotification(packet)); return;
            case 83:
                if (Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_remove_outside_map");
                var removed = MobileWorldCodec.DecodeRemoveObject(packet);
                if (removed == NpcDialogueGuid || removed == HeroGuid) RetireNpcDialogue();
                if(EnableTwoPlayer&&removed!=HeroGuid&&removed.TypeId==11)
                {
                    if(RemotePlayerScope is { } remoteRemove)remoteRemove.Receive(packet);
                    return;
                }
                if (HasOrdinaryNpcPresentation && removed != HeroGuid && OrdinaryScope is { } removing &&
                    Phase is MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad)
                {
                    // 43 retains old entities; its following83 must still retire the same creation.
                    if (removing.AllowsCreature(removed))
                    {
                        bool existed = removing.Registry.FindController(removed) is not null;
                        removing.Receive(packet); if (existed) RemoveCount++;
                    }
                    return;
                }
                if (_objects.Remove(removed))
                {
                    RemoveCount++; _npcs.Remove(removed); _renamedObjects.Remove(removed);
                    if (removed == HeroGuid) { RetireRootMedicine(); RetireRootWeapons(); EquipmentState?.Retire();EquipmentState=null; HeroAttributes?.Retire(); HeroAttributes = null; OnePath?.Retire(); OnePath = null; RepeatedPath?.Retire(); RepeatedPath = null; _movementScope.Cancel(); }
                    if (RequireGodotPresentation)
                        Presentation = new(Presentation.Map, true, removed == HeroGuid ? null : Presentation.Hero, CopyNpcs(), HeroAttributes, _renamedObjects);
                }
                return;
            case 43:
                if (EnableSourceWorld) { RetireSourceWorldMap(); OrdinaryScope?.Retire(); OrdinaryScope = null; }
                var leave = MobileWorldCodec.DecodeLeaveMap(packet);
                if (Phase != MobileBootstrapPhase.InMap || !WorldOwnerCurrent || EnteredMap is null || leave.HeroGuid != _worldOwner!.Hero || leave.InstanceGuid != EnteredMap.InstanceGuid)
                    throw new InvalidDataException("mobile_leave_scope");
                RetireTumoDemo();
        RetireRemoteCombatPreview();
        RetireHeroLife(); RetireStarter261(); RetireCombatPractice(); RetireMedicine(); RetireRootMedicine(); RetireRootWeapons(); RetireMedicineShortcut(); RetireIronSpear(); RetireFemaleEquipment();
                RetireNpcDialogue();
                // Original43 leaves the world and stops Hero movement;44 clears entities.
                TransitionMotion = RepeatedPath is { } moving
                    ? new(moving.Motion.Position, moving.Motion.Direction, false)
                    : OnePath?.Motion is { } one ? one with { Moving = false } : null;
                if(EnableEquipmentCrossMap){EquipmentState?.Retire();EquipmentState=null;}
                if(EnableTwoPlayer || DynamicMovementAttributes){HeroAttributes?.Retire();HeroAttributes=null;}
                RetireMovement(); Phase = MobileBootstrapPhase.AwaitingLoad; _phaseDeadline.Begin(_milliseconds()); return;
            default: throw new InvalidDataException("mobile_profile_forbids_world_opcode");
        }
    }

    // Renderer must additionally bind InstanceId, ConnectionGeneration and its own
    // load epoch. Equal numeric ScopeEpoch on a replacement facade is insufficient.
    public bool CompleteMapLoad(long expectedScopeEpoch)
    {
        if (Phase != MobileBootstrapPhase.Loading || LoadingMap is null || expectedScopeEpoch != ScopeEpoch) return false;
        var ready = MobileWorldCodec.EncodeLoadMapFinish(); Phase = MobileBootstrapPhase.AwaitingEnter;
        _phaseDeadline.Begin(_milliseconds());
        // A geometry completion can wait behind another socket writer. Retiring
        // this map must cancel that queued 45 before a later leave/reselect.
        _ = Connection.SendPacketAsync(new(ready.Opcode, ready.Payload), _movementScope.Token); return true;
    }
    private bool CanUseLocalPath()
    {
        // Original AutoWay.RunAutoFindWay rejects dead Heroes; ClickOnRoad also
        // rejects Unit.IsOutOfMove (mobile I32[13], not native PC flags).
        // Aura84/86 update the current overlay; death still comes only from82.
        // Do not infer death from HP or apply the start gate to terminal49.
        return CanMutateLivingHero && Phase == MobileBootstrapPhase.InMap &&
            _objects.TryGetValue(HeroGuid, out var current) && current.Body is HeroCreateBody hero &&
            (EnableCombatRevive ? _heroLife==MobileHeroLifeState.Alive : !hero.Unit.IsDead) && (unchecked((uint)(HeroAttributes is { Active: true } currentAttributes &&
                !currentAttributes.OwnerHpFixture ? currentAttributes.ReadRaw32(13) : hero.Values32[13])) & 117512160u) == 0;
    }
    public bool RequestOnePath(Vector3f target)
    {
        if (!CanUseLocalPath() || OnePath?.TryWalk(target) is not { } packet) return false;
        QueueMovement(packet); return true;
    }
    public bool RequestOnePathStop()
    {
        if (!CanMutateLivingHero || Phase != MobileBootstrapPhase.InMap || OnePath?.RequestStop() is not { } packet) return false;
        QueueMovement(packet); return true;
    }
    public bool RequestRepeatedPath(Vector3f target)
    {
        // The component's NEW server policy serializes target segments. Local idleness is
        // only prediction, never a server FIFO acknowledgment or proof of authoritative arrival.
        if (EnableSingleMapPlayer && !EnableSingleMapOwnerMotion && (RepeatedPath?.ActiveOperation is not null || !_movementTail.IsCompletedSuccessfully)) return false;
        if (!CanUseLocalPath() || RepeatedPath?.TryWalk(target) is null) return false;
        QueueRepeatedBatch(); return true;
    }
    public bool RequestRepeatedStop()
    {
        if (!CanMutateLivingHero || Phase != MobileBootstrapPhase.InMap || RepeatedPath?.RequestStop() != true) return false;
        QueueRepeatedBatch(); return true;
    }
    public void AdvanceOnePath(double seconds)
    {
        // Unit.UpdateTurnAndMove checks current aura every frame, including
        // silent86 writes. Keep the route/animation state; do not emit49.
        if (!CanUseLocalPath()) return;
        OnePath?.Advance(seconds);
    }
    public void AdvanceRepeated(double seconds)
    {
        if (!CanUseLocalPath() || RepeatedPath is null) return;
        if (EnableSingleMapOwnerProgress) RepeatedPath.AdvanceConfirmed(seconds);
        else if (RepeatedPath.ActiveOperation is { } operation) RepeatedPath.Advance(operation, seconds);
        QueueRepeatedBatch();
    }
    private void QueueRepeatedBatch()
    {
        // Synchronous owner-thread transaction: append the entire immutable batch
        // before returning to Godot input. No await/callback gap and no operation filtering.
        foreach (var action in RepeatedPath!.DrainActions())
        {
            if (action.FlushProof) { NoPendingProofBarriers++; continue; }
            QueueMovement(action.OwnerCommand is { } owner ? new MobilePacket(SourceOwnerMotionWire.Command,SourceOwnerMotionCodec.Encode(owner)) : action.Packet!);
        }
        // This profile has no proof collector and no pending proof. Barriers are
        // explicitly satisfied by that invariant, not by fabricating54 or a send.
    }
    private void QueueMovement(MobilePacket packet)
    {
        var stop = _movementScope.Token;
        _movementTail = SendMovementAfter(_movementTail, packet, stop, CaptureSourceMovementQueued(packet));
    }
    private async Task SendMovementAfter(Task prior, MobilePacket packet, CancellationToken stop, Jianxia2.Shared.SourceWorld.SourceMovementDiagnosticEvent? observation)
    {
        await prior;
        if (stop.IsCancellationRequested)
        { ObserveSourceMovementWrite(observation, GameConnection.BinaryWriteOutcome.CancelledBeforeWrite); return; }
        if (observation is null) await Connection.SendPacketAsync(new(packet.Opcode, packet.Payload), stop);
        else await SendSourceMovementObserved(packet, stop, observation);
    }
    public void FailPresentation(string reason)
    {
        if (!RequireGodotPresentation) throw new InvalidOperationException("mobile_presentation_not_enabled");
        Fail(reason is { Length: > 0 and <= 128 } && reason.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')
            ? reason : "mobile_presentation_failed");
    }
    private void DisconnectTransport()
    {
        // Capture this connection's fixed local reason before retiring its scope.
        // A TCP EOF cannot reveal the server's business-side reason.
        string reason = Connection.CloseReason;
        Failure = reason is "peer_closed" or "receive_queue_full" or "invalid_frame" or
            "receive_io_error" or "send_io_error" or "binary_send_io_error" or
            "path_send_io_error" or "connect_timeout" or "connect_failed"
            ? reason : "mobile_transport_closed";
        Disconnect();
    }
    public void Disconnect()
    {
        lock(_connectionLifecycle)
        {
            try
            {
                ResetAuthenticationCapabilities(); ResetFixedTaskAuthentication();ResetSourceWorldAuthentication();
                 ResetSingleMapPlayerAuthentication();
        NativeClock.Retire();RetireScope();_pending.Clear();_controlDeadline.Clear();ClearControlReplies();
            }
            finally
            {
                ConnectionGeneration++;AuthenticationGeneration++;
                try{Connection.Disconnect(false);}finally{Phase=MobileBootstrapPhase.Disconnected;while(Connection.Notices.TryDequeue(out _)){}}
            }
        }
    }
    private void RetireMovement()
    {
        OnePath?.Retire(); OnePath = null; RepeatedPath?.Retire(); RepeatedPath = null; _movementInitialized = false;
        _movementScope.Cancel(); _movementScope.Dispose(); _movementScope = new();
    }
    private void RetireMapScope()
    {
        RetireFixedTaskSelection();
        RetireSourceWorldMap();
        RetireTumoDemo();
        RetireRemoteCombatPreview();
        RetireHeroLife(); RetireStarter261(); RetireCombatPractice(); RetireMedicine(); RetireRootMedicine(); RetireRootWeapons(); RetireMedicineShortcut(); RetireIronSpear(); RetireFemaleEquipment();
        RetireNpcDialogue();
        _phaseDeadline.Clear(); //44 and every retirement end the previous network wait.
        OrdinaryScope?.Retire(); OrdinaryScope = null; RemotePlayerScope?.Retire(); RemotePlayerScope=null;
        EquipmentState?.Retire();EquipmentState=null;
        HeroAttributes?.Retire(); HeroAttributes = null;
        RetireMovement(); TransitionMotion = null;
        ScopeEpoch++; LoadingMap = null; EnteredMap = null; _objects.Clear(); _npcs.Clear(); _renamedObjects.Clear();
        Presentation = MobileBootstrapSnapshot.Empty;
    }
    private void RetireScope()
    {
        _configuredEquipmentView=null;
        ClearTaskNotifications(); RetireLifeSkills();
        RetireMapScope(); _worldOwner = null;
        _selectionAccepted = false; _selectingCharacter = 0; _keepalive.Retire();
    }
    private void Fail(string reason)
    { Failure = reason; ResetAuthenticationCapabilities(); ResetFixedTaskAuthentication(); ResetSourceWorldAuthentication(); ResetSingleMapPlayerAuthentication(); NativeClock.Retire(); RetireScope(); _pending.Clear(); _controlDeadline.Clear(); ClearControlReplies(); Phase = MobileBootstrapPhase.Failed; Connection.Disconnect(false); }
    private void RetireOtherControls(string keepId)
    {
        ushort opcode = _pending[keepId]; _pending.Clear(); _controlDeadline.Clear(); _pending.Add(keepId, opcode); ClearControlReplies();
    }
    private static IReadOnlyDictionary<ObjGuid, MobileNpcPresentation> EmptyNpcs() => MobileBootstrapSnapshot.Empty.Npcs;
    private IReadOnlyDictionary<ObjGuid, MobileNpcPresentation> CopyNpcs() =>
        new ReadOnlyDictionary<ObjGuid, MobileNpcPresentation>(new Dictionary<ObjGuid, MobileNpcPresentation>(_npcs));
    private void ClearControlReplies() { while (ControlReplies.TryDequeue(out _)) { } }
    private bool AdmitPresentationControl(ushort opcode, Versioned value) => opcode switch
    {
        Op.AuthLogin or Op.AuthRegister => Phase == MobileBootstrapPhase.Connected && value is AuthRequest &&
            !_pending.Values.Any(op => op is Op.AuthLogin or Op.AuthRegister or Op.AuthResume),
        Op.AuthResume => Phase == MobileBootstrapPhase.Connected && value is ResumeRequest &&
            !_pending.Values.Any(op => op is Op.AuthLogin or Op.AuthRegister or Op.AuthResume),
        Op.CharacterList or AdventureOp.CreationCatalogRequest => Phase == MobileBootstrapPhase.Authenticated && value is EmptyRequest,
        AdventureOp.Create => Phase == MobileBootstrapPhase.Authenticated && value is AdventureCreateRequest create &&
            (FemaleProfile ? FemaleProfileAccepted && create is { AppearanceId: 10212, Gender: "female" } : create is { AppearanceId: 1011, Gender: "male" }),
        Op.CharacterSelect => Phase == MobileBootstrapPhase.Authenticated && value is CharacterSelectRequest { CharacterId: > 0 },
        Op.CharacterLeave => value is EmptyRequest && Phase is MobileBootstrapPhase.Selecting or MobileBootstrapPhase.Loading or
            MobileBootstrapPhase.AwaitingEnter or MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad,
        Op.Logout => value is EmptyRequest,
        _ => AdmitChanyuanControl(opcode,value)||AdmitRootWeaponControl(opcode,value)||AdmitRootMedicineControl(opcode,value)||AdmitBladeGasSupplyControl(opcode,value)||AdmitTumoDemoControl(opcode,value)||AdmitFemaleEquipmentControl(opcode,value)||AdmitStarter261Control(opcode,value)||AdmitCombatPracticeControl(opcode,value)||AdmitMedicineControl(opcode,value)||AdmitIronSpearControl(opcode,value)
    };
    private static bool ControlInboundRequest(ushort op) => op is Op.AuthRegister or Op.AuthLogin or Op.AuthResume or Op.Logout or
        Op.CharacterList or Op.CharacterSelect or Op.CharacterLeave or Op.Ping or AdventureOp.CreationCatalogRequest or AdventureOp.Create || IsStarter261Request(op)||IsCombatPracticeRequest(op)||IsMedicineRequest(op)||IsIronSpearRequest(op)||IsFemaleEquipmentRequest(op)||op==MobileTumoDemoOp.StateRequest||op==MobileBladeGasSupplyContract.Request||op==MobileRootMedicineContract.Request||MobileRootWeaponSupplyContract.IsRequestOpcode(op);
    private static bool ControlOutboundReply(ushort op) => op is Op.AuthResult or Op.Result or Op.Pong or Op.CharacterListResult or
        AdventureOp.CreationCatalog or AdventureOp.CreateResult or StarterStoryOp.Reply;
    public void Dispose() { lock(_connectionLifecycle) { if(_disposed)return;_disposed=true;try{Disconnect();}finally{Connection.Dispose();} } }
}


public sealed record MobileNativeClockPresentation(bool Synchronized, bool Pending,
    long LatencyMilliseconds, long? ServerUnixMilliseconds)
{
    // NEW diagnostic HUD adapter. Opcode5/timezone is not enabled: label UTC.
    public string DisplayText
    {
        get
        {
            string clock="UTC 等待同步";
            if(ServerUnixMilliseconds is long value)
            {
                try { clock="UTC "+DateTimeOffset.FromUnixTimeMilliseconds(value).ToString("HH:mm:ss",CultureInfo.InvariantCulture); }
                catch(ArgumentOutOfRangeException) { clock="UTC 超出显示范围"; }
            }
            return clock+"\n"+(Pending?"延迟 ≥ ":"延迟 ")+LatencyMilliseconds.ToString(CultureInfo.InvariantCulture)+" ms";
        }
    }
}

/// <summary>Connection-owned source3/4 measurement; no retry, timeout, authority,
/// nonce or JSON acknowledgment. Pump scheduling is the NEW coroutine adapter.</summary>
public sealed class MobileNativeClock
{
    private long _generation,_lastSend,_offset;
    public bool Active { get; private set; }
    public bool Pending { get; private set; }
    public long SentCount { get; private set; }
    public long PongCount { get; private set; }
    public long LatencyMilliseconds { get; private set; }
    public long? LastServerUnixMilliseconds { get; private set; }
    public MobileSystemTime? SystemTime { get; private set; }
    public long? StartServerDayUnixSeconds { get; private set; }
    public TimeSpan? ServerTimezoneOffset { get; private set; }
    public void Bind(long connectionGeneration)
    { Retire();Active=true;_generation=connectionGeneration; } // Original ResetLatencyTime initializes lastSend=0.
    public void Retire()
    { Active=Pending=false;_generation=_lastSend=_offset=SentCount=PongCount=LatencyMilliseconds=0;LastServerUnixMilliseconds=null;SystemTime=null;StartServerDayUnixSeconds=null;ServerTimezoneOffset=null; }
    public bool ApplySystemTime(long generation,MobileSystemTime value)
    {
        if(!Active||generation!=_generation)return false;
        // AppTime.SetOffsetServerTZ negates I32 before widening; CalcServerDayTime
        // uses signed remainder and unchecked I64 arithmetic, not floor/modulo.
        long day=unchecked(value.ServerStartUnixSeconds-(value.ServerStartUnixSeconds-value.SourceTimezoneOffsetSeconds)%86400);
        var offset=new TimeSpan((long)unchecked(-value.SourceTimezoneOffsetSeconds)*10_000_000L);
        SystemTime=value;StartServerDayUnixSeconds=day;ServerTimezoneOffset=offset;
        return true; // Does not acknowledge ping or set the MoveProver clock.
    }
    public bool TryPing(long generation,long monotonicMilliseconds)
    {
        if(!Active||generation!=_generation)return false;
        long elapsed=unchecked(monotonicMilliseconds-_lastSend);
        if(Pending){LatencyMilliseconds=Math.Max(LatencyMilliseconds,elapsed);return false;}
        if(elapsed<=1000)return false; // Source strictly >1 second, not >= and not exact1Hz.
        _lastSend=monotonicMilliseconds;Pending=true;SentCount++;return true;
    }
    public bool ApplyPong(long generation,long monotonicMilliseconds,long localUnixMilliseconds,long serverUnixMilliseconds)
    {
        // NEW bounded adapter: ignore unsolicited or obsolete-connection samples.
        // Native4 has no nonce: a same-connection old4 during a later pending
        // request cannot be distinguished and is NOT claimed replay-safe.
        if(!Active||generation!=_generation||!Pending)return false;
        _offset=unchecked(serverUnixMilliseconds-localUnixMilliseconds);
        LastServerUnixMilliseconds=serverUnixMilliseconds;
        LatencyMilliseconds=unchecked(monotonicMilliseconds-_lastSend); // Full observed elapsed time, never RTT/2.
        Pending=false;PongCount++;return true;
    }
    public MobileNativeClockPresentation Snapshot(long localUnixMilliseconds)=>new(
        Active&&LastServerUnixMilliseconds.HasValue,Active&&Pending,LatencyMilliseconds,
        Active&&LastServerUnixMilliseconds.HasValue?unchecked(localUnixMilliseconds+_offset):null);
}

// NEW client response watchdog, using the existing Business scene's 120s loading
// policy. It is not GS timing or proof of delivery. No automatic business retry.
internal sealed class MobileControlDeadline
{
    internal const long TimeoutMilliseconds = 120_000;
    private readonly Dictionary<string, long> started = new(StringComparer.Ordinal);
    internal void Begin(string id, long now) => started.Add(id, now);
    internal void Complete(string id) => started.Remove(id);
    internal void Clear() => started.Clear();
    internal bool IsExpired(long now) => started.Values.Any(begin => now >= begin && now - begin >= TimeoutMilliseconds);
}

// NEW network-phase UX deadline only. Loading assets remains owned by the
// existing UI loading timeout; map43/selection success wait for44, sent45 for42.
internal sealed class MobilePhaseDeadline
{
    private long? started;
    internal void Begin(long now) => started = now;
    internal void Clear() => started = null;
    internal bool IsExpired(long now) => started is long begin && now >= begin && now - begin >= MobileControlDeadline.TimeoutMilliseconds;
}


// NEW finite equipment-preview state. Original packets retain their complete item serialization.
public sealed record MobileEquipmentItem(int Storage,uint Slot,uint SerialNumber,uint Guid,uint TypeId,uint Owner,uint Creator)
{
    public string Name => TypeId switch {1001=>"戒刀",1005=>"飞鱼手",1010=>"锡杖",2249=>"无我道人之四象法剑",2171=>"伏魔金刚之战意刀",2177=>"传经法师之禅静杖",7595=>"蓝鲸皮甲",1006=>"铁枪",_=>ConfiguredWeaponDefinitions.FindType(TypeId) is{} configured?configured.Name+" [NEW 配置装备]":MobileWeaponSupplyCatalog.FindType(TypeId)?.Name??MobileFemaleEquipmentCatalog.FindType(TypeId)?.Name??throw new InvalidDataException("equipment_type")};
    // Finite admitted inventory:7595 is the sole armor; all other declared types are weapons.
    public bool IsWeapon => TypeId!=7595;
    public uint EquipmentSlot => IsWeapon?10u:2u;
    public ItemInSlot Wire()=>new(){Slot=Slot,Item=new(){SerialNumber=SerialNumber,Guid=Guid,TypeId=TypeId,Count=1,Owner=Owner,Creator=Creator}};
}
public sealed partial class MobileEquipmentState
{
    private List<MobileEquipmentItem> items=[];
    public ObjGuid Hero {get;}
    public object Identity {get;}=new();
    public bool Active {get;private set;}=true;
    public long Revision {get;private set;}
    public bool Busy {get;private set;}
    private ushort pendingAck;private bool acknowledged;
    public IReadOnlyList<MobileEquipmentItem> Items=>items.AsReadOnly();
    private MobileEquipmentItem[] appearance=[];
    public long AppearanceRevision {get;private set;}
    public IReadOnlyList<ItemInSlot> AppearanceEquipment=>appearance.Select(x=>x.Wire()).ToArray();
    public IReadOnlyList<ItemInSlot> Equipment=>items.Where(x=>x.Storage==0).Select(x=>x.Wire()).ToArray();
    // Read/Validate already checked every type and storage-specific slot. Appearance
    // may lag102; use this inventory view. Retired is unknown, never barehanded.
    public bool? HasEquippedWeapon=>Active?items.Any(x=>x.Storage==0&&x.IsWeapon):null;
    private readonly bool reserveMedicineSlot,reserveHpMedicineSlot,allowIronSpear,allowWeaponSupply;
    private HashSet<uint> rootMedicineSlots=[];
    internal void SetRootMedicineSlots(IEnumerable<uint> slots,bool configuredMedicineV3=false)
    {
        Require(); if(!luohanRoot)throw new InvalidDataException("root_medicine_equipment_domain");
        var next=slots.ToArray(); if(next.Length>(configuredMedicineV3?5:4)||next.Any(x=>x>=64)||next.Distinct().Count()!=next.Length||
            items.Any(i=>i.Storage==1&&next.Contains(i.Slot)))throw new InvalidDataException("root_medicine_equipment_slot");
        rootMedicineSlots=next.ToHashSet();
    }
    public MobileEquipmentState(ObjGuid hero,HeroCreateBody body,IReadOnlyList<ItemInSlot>? inventoryBag=null,bool reserveMedicineSlot=false,bool reserveHpMedicineSlot=false,bool allowIronSpear=false,bool allowWeaponSupply=false,bool femaleEquipment=false,bool tumoDemo=false,bool luohanRoot=false,bool allowRootWeaponExtension=false,ConfiguredWeaponViewV2? configuredEquipment=null,bool configuredSourceAccepted=false)
    {
        if(configuredEquipment is not null)ConfiguredWeaponViewValidation.Validate(configuredEquipment,hero.Uid,configuredSourceAccepted);this.configuredView=configuredEquipment is null?null:configuredEquipment with{Items=Array.AsReadOnly(configuredEquipment.Items.ToArray())};
        this.tumoDemo=tumoDemo;this.luohanRoot=luohanRoot;this.rootWeaponExtension=allowRootWeaponExtension;
        if(allowRootWeaponExtension&&!luohanRoot)throw new InvalidDataException("root_weapon_extension_requires_root_inventory");
        if(luohanRoot&&!tumoDemo)throw new InvalidDataException("luohan_equipment_requires_root_domain");
        if(tumoDemo&&(femaleEquipment||reserveMedicineSlot||reserveHpMedicineSlot||allowIronSpear||allowWeaponSupply))throw new InvalidDataException("tumo_equipment_mixed_domain");
        this.femaleEquipment=femaleEquipment;
        if(femaleEquipment&&(reserveMedicineSlot||reserveHpMedicineSlot||allowIronSpear||allowWeaponSupply))throw new InvalidDataException("female_equipment_mixed_domain");
        if(allowWeaponSupply&&!allowIronSpear)throw new InvalidDataException("equipment_weapon_supply_requires_spear");
        Hero=hero;this.allowWeaponSupply=allowWeaponSupply;this.allowIronSpear=allowIronSpear;this.reserveMedicineSlot=reserveMedicineSlot||allowIronSpear;this.reserveHpMedicineSlot=reserveHpMedicineSlot||allowIronSpear;
        if(body.Hero.Inventory.BagCapacity!=64)throw new InvalidDataException("equipment_bag_capacity");
        var next=(inventoryBag??body.Hero.Inventory.Bag).Select(x=>Read(1,x)).Concat(body.Hero.Inventory.Equipment.Select(x=>Read(0,x))).ToList();
        ValidateConfiguredMembership(next);Validate(next);if(tumoDemo&&(luohanRoot?!MobileRootWeaponInventoryCatalog.CompleteInitialSet(LegacyTypes(next),rootWeaponExtension):next.Count!=1))throw new InvalidDataException("tumo_equipment_initial_count");if(!femaleEquipment&&!tumoDemo&&next.Count(x=>x.TypeId!=1006&&!(allowWeaponSupply&&MobileWeaponSupplyCatalog.FindType(x.TypeId) is not null))!=6)throw new InvalidDataException("equipment_initial_count");items=next;
        CheckVisible(body.Player.VisibleEquipment);
    }
    private MobileEquipmentItem Read(int storage,ItemInSlot v)
    {
        if(tumoDemo)return ReadTumo(storage,v);
        if(femaleEquipment)return ReadFemale(storage,v);
        if(storage==1&&(reserveMedicineSlot&&v.Slot==6||reserveHpMedicineSlot&&v.Slot==7))throw new InvalidDataException("equipment_reserved_medicine_slot");
        var p=v.Item;
        if(p.Status!=0||p.Count!=1||p.SerialNumber==0||p.Guid==0||p.Owner!=Hero.Uid||p.Creator!=Hero.Uid||(p.TypeId is not (1001 or 1010 or 2249 or 2171 or 2177 or 7595)&&!(allowIronSpear&&p.TypeId==1006)&&!(allowWeaponSupply&&MobileWeaponSupplyCatalog.FindType(p.TypeId) is not null)))throw new InvalidDataException("equipment_item_domain");
        if(p.TypeId==1006&&(Hero.Uid is 0 or >=0x40000000u||p.Guid!=(0x40000000u|Hero.Uid)||p.SerialNumber!=p.Guid))throw new InvalidDataException("equipment_iron_spear_identity");
        if(MobileWeaponSupplyCatalog.FindType(p.TypeId) is {} supply&&(p.Guid!=MobileWeaponSupplyCatalog.WireGuid(Hero.Uid,supply.Ordinal)||p.SerialNumber!=p.Guid))throw new InvalidDataException("equipment_weapon_supply_identity");
        return new(storage,v.Slot,p.SerialNumber,p.Guid,p.TypeId,p.Owner,p.Creator);
    }
    private void Validate(List<MobileEquipmentItem> values)
    {
        if(tumoDemo){ValidateTumo(values);return;}
        if(femaleEquipment){ValidateFemale(values);return;}
        if(values.Count>(allowIronSpear?7:6)+(allowWeaponSupply?MobileWeaponSupplyCatalog.Entries.Count:0)||values.Select(x=>(x.Storage,x.Slot)).Distinct().Count()!=values.Count||values.Select(x=>x.Guid).Distinct().Count()!=values.Count||values.Select(x=>x.SerialNumber).Distinct().Count()!=values.Count||values.Select(x=>x.TypeId).Distinct().Count()!=values.Count)throw new InvalidDataException("equipment_inventory_identity");
        if(allowWeaponSupply)MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(values.Select(x=>new MobileWeaponWireIdentity(x.Guid,x.SerialNumber)));
        foreach(var x in values)if(x.Storage is not (0 or 1)||x.Storage==1&&x.Slot>=64||x.Storage==0&&x.Slot!=x.EquipmentSlot)throw new InvalidDataException("equipment_inventory_slot");
    }
    public void ApplyCreate(InventoryCreateMessage value)
    {Require();if(tumoDemo)throw new InvalidDataException("tumo_equipment_no_runtime_grant");if(femaleEquipment&&value.Storage!=1)throw new InvalidDataException("female_equipment_create_storage");if(allowIronSpear&&(value.Storage!=1||value.Item.Item.TypeId!=1006&&!(allowWeaponSupply&&MobileWeaponSupplyCatalog.FindType(value.Item.Item.TypeId) is not null)))throw new InvalidDataException("equipment_unexpected_create");var next=new List<MobileEquipmentItem>(items){Read(value.Storage,value.Item)};Validate(next);items=next;Revision++;}
    public void ApplySwap(InventorySwapMessage value)
    {
        Require();if(value.TargetStorage==1&&rootMedicineSlots.Contains(value.TargetSlot))throw new InvalidDataException("root_medicine_equipment_slot");if(value.TargetStorage==1&&(reserveMedicineSlot&&value.TargetSlot==6||reserveHpMedicineSlot&&value.TargetSlot==7))throw new InvalidDataException("equipment_reserved_medicine_slot");if(value.SourceStorage is not (0 or 1)||value.TargetStorage is not (0 or 1)||value.SourceStorage==value.TargetStorage)throw new InvalidDataException("equipment_swap_storage");
        var a=items.SingleOrDefault(x=>x.Storage==value.SourceStorage&&x.Slot==value.SourceSlot)??throw new InvalidDataException("equipment_swap_source");
        var b=items.SingleOrDefault(x=>x.Storage==value.TargetStorage&&x.Slot==value.TargetSlot);
        var next=items.Where(x=>!ReferenceEquals(x,a)&&!ReferenceEquals(x,b)).ToList();next.Add(a with{Storage=value.TargetStorage,Slot=value.TargetSlot});if(b is not null)next.Add(b with{Storage=value.SourceStorage,Slot=value.SourceSlot});Validate(next);items=next;Revision++;
    }
    public void CheckVisible(IReadOnlyList<ItemInSlot> equipment)
    {
        Require();var actual=equipment.Select(x=>Read(0,x)).ToList();Validate(actual);
        if(!actual.OrderBy(x=>x.Slot).SequenceEqual(items.Where(x=>x.Storage==0).OrderBy(x=>x.Slot)))throw new InvalidDataException("equipment_visible_inventory_mismatch");
        if(Busy){if(!acknowledged)throw new InvalidDataException("equipment_visible_before_ack");Busy=false;pendingAck=0;acknowledged=false;Revision++;}
        appearance=actual.ToArray();AppearanceRevision++;
    }
    internal MobilePacket Begin(MobileEquipmentItem item)
    {
        Require();if(Busy||!items.Contains(item))throw new InvalidOperationException("equipment_stale_or_busy");
        bool equip=item.Storage==1;uint target=uint.MaxValue;
        if(!equip)target=Enumerable.Range(0,64).Select(x=>(uint)x).First(x=>!rootMedicineSlots.Contains(x)&&(!reserveMedicineSlot||x!=6)&&(!reserveHpMedicineSlot||x!=7)&&!items.Any(i=>i.Storage==1&&i.Slot==x));
        Busy=true;acknowledged=false;pendingAck=(ushort)(equip?99:101);Revision++;
        return MobileWorldCodec.EncodeEquipmentRequest(equip,item.Slot,target);
    }
    internal void Acknowledge(MobilePacket packet){Require();if(!Busy||packet.Opcode!=pendingAck||packet.Payload.Length!=0)throw new InvalidDataException("equipment_ack");acknowledged=true;}
    public void Retire(){Active=false;Busy=false;items=[];appearance=[];Revision++;}
    private void Require(){if(!Active)throw new InvalidOperationException("equipment_retired");}
}
