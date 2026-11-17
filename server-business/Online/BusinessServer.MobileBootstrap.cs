using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileMetric;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
using LegacyPacket = Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

/// <summary>Explicit NEW source-table projection for a restricted bootstrap.
/// Source IDs must come from verified rows; no model ID is inferred from a filename.
/// Native sample inputs and fixed-region membership remain declared fixture policy.</summary>
public sealed record MobileBootstrapProjection(uint HeroCreateConfigId,uint HeroPrototypeId,uint HeroModelId,
    uint CreatureSpawnId,uint CreaturePrototypeId,uint CreatureModelId,string CreatureName,
    Vector3f CreaturePosition,Vector3f CreatureDirection,int NativeX,int NativeY,byte NativeDirection64,
    ushort InstanceType,string SourceSha256,int CreatureLevel=80)
{
    internal void Validate()
    {
        if(HeroCreateConfigId!=1011||HeroPrototypeId==0||HeroModelId!=0||CreatureSpawnId==0||
            CreaturePrototypeId==0||CreatureModelId==0||string.IsNullOrWhiteSpace(CreatureName)||
            !Finite(CreaturePosition)||!Finite(CreatureDirection)||NativeDirection64>63||
            CreatureLevel<1||SourceSha256 is not{Length:64}||!SourceSha256.All(char.IsAsciiHexDigit))
            throw new InvalidDataException("mobile_bootstrap_source_projection_required");
    }
    private static bool Finite(Vector3f v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
}
public enum MobileBootstrapAudience { HeadlessFixture, GodotStaticBootstrap, GodotSingleHeroIdleAdmission, GodotSingleHeroMetricAdmission, GodotSingleHeroRepeatedAdmission, GodotCanonicalCreatureAdmission, GodotCanonicalCreatureRepeatedAdmission, GodotCanonicalCreatureRepeatedCrossMapAdmission, GodotCanonicalCreatureWalkDemoAdmission, GodotTwoPlayerRepeatedAdmission, GodotTwoPlayerCrossMapAdmission, GodotEquipmentPreviewAdmission, GodotEquipmentCrossMapAdmission, GodotFemaleMap25Admission, GodotFemaleEquipmentMap25Admission, GodotFemaleEquipmentTwoPlayerMap25Admission }
public sealed record MobileBootstrapOptions(MobileBootstrapProjection Projection,int PollMilliseconds=5,
    MobileBootstrapAudience Audience=MobileBootstrapAudience.HeadlessFixture,bool EnableOwnerHpAdmission=false,uint MobileMapId=25,string? MobileNavigationPath=null,int? NpcStopAfterSteps=null,bool NpcFaceOwnerAfterStop=false,bool EnableBoundedPortalLifetimeTransfer=false,bool EnableNpcDialogueTest=false,bool EnableTaskValueNotifications=false,bool EnableOriginalNpcDialogue=false,string? OriginalNpcRealmPath=null,bool EnableManualLevelUp=false,bool EnableStarter261=false,bool EnableCombatPractice=false,bool EnableCombatDensity=false,bool EnableCombatSecond=false,bool EnableCombatField=false,bool EnableCombatRetaliation=false,bool EnableCombatRevive=false,bool EnableCombatRemoteLife=false,bool EnableCombatFuhu=false,bool EnableCombatWenshu=false,bool EnableCombatMedicine=false,bool EnableCombatWander=false,bool EnableCombatMedicineShortcut=false,bool EnableCombatDensityWander=false,bool EnableCombatHpMedicine=false,bool EnableCombatChase=false,bool EnableCombatFieldWander=false,bool EnableCombatHpMedicineShortcut=false,bool EnableCombatDensityChase=false,bool EnableCombatWeituo=false,bool EnableIronSpear=false,bool EnableCombatDaxumi=false,bool EnableWeaponSupply=false,bool EnableCombatFuhuTiming=false,bool EnableCombatLuohanTiming=false,bool EnableCombatJiayeTiming=false,bool EnableWeaponInstance=false,bool EnableSourceLoop=false,bool EnableCombatBasicAttack=false,bool EnableEquipmentCombat=false,bool EnableRemoteCombatPreview=false,bool EnableRemoteCombatJiayePreview=false,bool EnableRemoteCombatFuhuPreview=false,bool EnableCombatLuohanStop=false,bool EnableCombatJiayeStop=false,bool EnableCombatFuhuStop=false,bool EnableSourceMovementBuffer=false,bool EnableMultiCornerPath=false,bool EnableTumoDemo=false,bool EnableBladeActionDemo=false,bool EnableBladeRootCombat=false,bool EnableBladeRootField=false,bool EnableBladeRootEndurance=false,bool EnableGsNpcHealthV2=false,int TaskFlowVersion=0,int TaskExperienceRulesVersion=1,bool EnableRegisteredSkillTargets=false,SourceWorldStartup? SourceWorld=null,string? SourceWorldContractOutputPath=null,SourceSingleMapStartup? SingleMap=null,bool EnableJingangSubSkillProfile=false,SourceSingleMapPlayerIdentity? SingleMapPlayer=null,bool EnableQiongtuSurvivalCap=false,bool EnableWuchangKnockback=false);

public sealed partial class BusinessServer
{
    public const string MobileBootstrapRuntimeMode="gs-business-lua55-mobile-decompressed-bootstrap-v1";
    private MobileBootstrapOptions? _mobileOptions;
    private NewMobileRuntimeRegistry.SharedPlayerPool? _mobilePortalPlayerPool;
    // Tumo-named private hooks are the shared v2 executor; old v1 flag is rejected.
    private bool MobileBladeRootCombatSingleEnabled=>_mobileOptions?.EnableBladeRootCombat==true;
    private bool MobileBladeRootFieldEnabled=>_mobileOptions?.EnableBladeRootField==true;
    private bool MobileBladeRootEnduranceEnabled=>_mobileOptions?.EnableBladeRootEndurance==true;
    private bool MobileQiongtuSurvivalCapEnabled=>_mobileOptions?.EnableQiongtuSurvivalCap==true;
    private bool MobileWuchangKnockbackEnabled=>_mobileOptions?.EnableWuchangKnockback==true;
    private bool MobileBladeRootCombatEnabled=>MobileBladeRootCombatSingleEnabled||MobileBladeRootFieldEnabled||MobileBladeRootEnduranceEnabled;
    private bool MobileCombatPopulationDensityEnabled=>MobileCombatDensityEnabled||MobileBladeRootFieldEnabled;
    private bool MobileCombatPopulationFieldEnabled=>MobileCombatFieldEnabled||MobileBladeRootFieldEnabled;
    private bool MobileBladeActionDemoEnabled=>_mobileOptions?.EnableBladeActionDemo==true;
    private bool MobileTumoDemoEnabled=>MobileBladeActionDemoEnabled||MobileBladeRootCombatEnabled;
    private bool MobileMultiCornerPathEnabled=>_mobileOptions?.EnableMultiCornerPath==true;
    // Only this bounded two-player audience admits a legacy observer alongside
    // an opted-in mover. Single-player25 retains exact capability matching.
    private bool MobileMultiCornerPathMixedAudience=>_mobileOptions is {EnableMultiCornerPath:true,
        Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,EnableBoundedPortalLifetimeTransfer:true,MobileMapId:25 or 8};
    private bool MobileMultiCornerPathRequestAllowed(bool requested)=>requested==MobileMultiCornerPathEnabled||
        !requested&&MobileMultiCornerPathMixedAudience&&!MobileTumoDemoEnabled;
    private bool MobileMultiCornerPathScopeSupported(MobileSelection scope)=>
        MobileMultiCornerPathMixedAudience?scope.Map.AllowsPortalTravel&&scope.Map.MobileMapId is 25 or 8:
        _mobileOptions?.Audience==MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission&&scope.Map.MobileMapId==25&&!scope.Map.AllowsPortalTravel;
    private bool MobileBoundedPortalLifetimeEnabled=>_mobileOptions?.EnableBoundedPortalLifetimeTransfer==true;
    private MobileMapDefinition? _mobileActiveMap;
    private bool MobileTwoPlayerCrossMapEnabled => _mobileOptions?.Audience is MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission;
    private bool MobileEquipmentPreviewEnabled => !SourceWorldEnabled&&(_mobileOptions?.Audience is MobileBootstrapAudience.GodotEquipmentPreviewAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
    private bool MobileTwoPlayersEnabled => MobileFemaleTwoPlayersEnabled||MobileEquipmentPreviewEnabled|| MobileTwoPlayerCrossMapEnabled||_mobileOptions?.Audience==MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission;
    private bool MobileCrossMapEnabled => MobileTwoPlayerCrossMapEnabled||_mobileOptions?.Audience==MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission;
    private MobileMapDefinition MobileMap => _mobileActiveMap??MobileMapDefinition.Resolve(_mobileOptions?.MobileMapId??25,MobileCrossMapEnabled);
    private StableCurrentRegionSampler? _mobileSampler;
    private KCoreServerShell? _mobileCore;
    private IFrameClock? _mobileClock;
    private Task? _mobileLoop;
    private bool _mobileStaticRetired;
    private bool _mobileOrdinaryFacePending;
    private long _mobileAcceptedFrames,_mobileRejectedPolls,_mobileSamples,_mobileNpcUpdates;
    private bool MobileIdleEnabled => _mobileOptions?.Audience==MobileBootstrapAudience.GodotSingleHeroIdleAdmission;
    private bool MobileNpcWalkDemoEnabled => _mobileOptions?.Audience==MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission;
    private bool MobileOrdinaryCreatureRepeatedEnabled => MobileTwoPlayersEnabled||MobileNpcWalkDemoEnabled||MobileCrossMapEnabled||_mobileOptions?.Audience==MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission;
    private bool MobileRepeatedEnabled => SingleMapPlayerEnabled || MobileFemaleProfileEnabled || MobileOrdinaryCreatureRepeatedEnabled || _mobileOptions?.Audience==MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission;
    private bool MobileOrdinaryCreatureEnabled => MobileFemaleEquipmentEnabled || MobileOrdinaryCreatureRepeatedEnabled || _mobileOptions?.Audience==MobileBootstrapAudience.GodotCanonicalCreatureAdmission;
    private bool MobileMovementEnabled => MobileRepeatedEnabled || _mobileOptions?.Audience==MobileBootstrapAudience.GodotSingleHeroMetricAdmission;
    private New_CanonicalCreatureState? _mobileOrdinaryCreature;
    private object? _mobileOrdinaryRegionOwner;
    private StableSourceSubject? _mobileOrdinarySubject;
    private bool MobileMetricEnabled => MobileOrdinaryCreatureEnabled || MobileRepeatedEnabled || _mobileOptions?.Audience==MobileBootstrapAudience.GodotSingleHeroMetricAdmission;
    private bool MobileRuntimeEnabled => MobileIdleEnabled||MobileMetricEnabled;
    private MetricNavigation? _mobileMetricNavigation;
    private uint _mobileNextSpeedEpoch;
    private MobileOrdinaryMapEntries? _mobileOrdinaryMaps;
    private NewMobileRuntimeRegistry? _mobileRegistry;
    internal NewMobileMetricHeartbeatResult? MobileLastMetricHeartbeatResult { get; private set; }
    // Internal deterministic test seam only, default null. Runs inside the same
    // Host gate after this Ready adds its subject, before receiver admission.
    internal Action? AfterMobileReadySubjectAdmissionForTest { get; set; }
    private long _mobileHeartbeats,_mobileLastHeartbeatFrame,_mobileSampleReads,_mobileLastSampleFrame;
    private string? _mobileLastFailure;
    internal FiniteHeartbeatResult? MobileLastHeartbeatResult { get; private set; }
    internal int? MobileLastSampleCounter18D4 { get; private set; }
    private string AuthenticationRuntimeMode=>SingleMapPlayerEnabled?_mobileOptions!.SingleMapPlayer!.Profile:SourceWorldEnabled?Jianxia2.Shared.SourceWorld.SourceWorldWire.Profile:_mobileOptions?.EnableOwnerHpAdmission==true?"new-mobile-owner-hp-fixture-v1":_mobileOptions is null?BusinessStore.Mode:MobileBladeRootEnduranceEnabled?MobileBladeRootEnduranceContract.RuntimeMode:MobileBladeRootFieldEnabled?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatEnabled?MobileBladeRootCombatContract.RuntimeMode:MobileTumoDemoEnabled?MobileBladeActionContract.RuntimeMode:MobileFemaleTwoPlayersEnabled?MobileBootstrapLaunch.FemaleEquipmentTwoPlayerProfile:MobileFemaleEquipmentEnabled?MobileBootstrapLaunch.FemaleEquipmentProfile:MobileFemaleProfileEnabled?MobileBootstrapLaunch.FemaleProfile:MobileEquipmentPreviewEnabled?(MobileCrossMapEnabled?MobileBootstrapLaunch.EquipmentCrossMapProfile:MobileEquipmentPreviewPolicy.Profile):MobileTwoPlayerCrossMapEnabled?MobileBootstrapLaunch.TwoPlayerCrossMapProfile:MobileTwoPlayersEnabled?MobileBootstrapLaunch.TwoPlayerProfile:MobileNpcWalkDemoEnabled?MobileBootstrapLaunch.NpcWalkDemoProfile:MobileCrossMapEnabled?MobileBootstrapLaunch.CrossMapProfile:MobileOrdinaryCreatureRepeatedEnabled?MobileBootstrapLaunch.OrdinaryCreatureRepeatedProfile:MobileOrdinaryCreatureEnabled?New_CanonicalCreatureState.Profile:MobileRepeatedEnabled?"new-mobile-repeated-v1":MobileMetricEnabled?"new-mobile-metric-v1":MobileIdleEnabled?"new-mobile-single-hero-idle-host-v1":MobileBootstrapRuntimeMode;
    private sealed class MobileSelection(uint character,ObjGuid hero,InstGuid instance,Vector3f position)
    {
        internal readonly uint Character=character;
        internal MobileMapDefinition Map=null!;
        internal NewMobileRuntimeRegistry Registry=null!;
        internal MetricNavigation Navigation=null!;
        internal MobilePlayerPreCheckerAdmission? PreCheckerAdmission;
        internal readonly ObjGuid Hero=hero;
        internal readonly InstGuid Instance=instance;
        internal Vector3f Position=position;
        internal Vector3f Direction=new(0,0,1);
        internal uint SpeedEpoch,AckKey;
        internal uint? PreviousPortalSpeedEpoch,PreviousPortalAckKey;
        internal bool SpeedReady,PathAccepted,StopQueued;
        internal ulong LastTerminalIdentity;
        internal bool Ready,OrdinaryCreatureMotion;
        internal SourceRosterDelivery? SourceRoster;
        internal MobileInitialNpcSnapshotQueue? InitialSnapshots;
        private readonly Dictionary<uint,object> knownCreatures = new();
        internal bool CreatureKnown => knownCreatures.Count!=0; // Legacy singleton walk profile only.
        internal bool Knows(uint sourceId,object creation) => knownCreatures.TryGetValue(sourceId,out var prior)&&ReferenceEquals(prior,creation);
        internal void MarkKnown(uint sourceId,object creation)
        {
            if(knownCreatures.TryGetValue(sourceId,out var prior))
            {if(!ReferenceEquals(prior,creation))throw new InvalidOperationException("ordinary_known_creation_conflict");return;}
            if(knownCreatures.Count>=Math.Max(1,OrdinaryEntries.Count))throw new InvalidOperationException("ordinary_known_capacity");
            knownCreatures.Add(sourceId,creation);
        }
        internal void Forget(uint sourceId)=>knownCreatures.Remove(sourceId);
        internal bool RemotePlayers,EquipmentPreview,NpcDialogueTest;
        internal readonly Dictionary<uint,MobileSelection> KnownPlayers=new();
        internal bool OwnerHpAdmission;
        internal bool OrdinaryCreatureAttributes;
        internal IReadOnlyList<MobileOrdinaryMapEntry> OrdinaryEntries = Array.Empty<MobileOrdinaryMapEntry>();
        internal StableCurrentRegionSampler Sampler = null!; // Captured at selection, never inferred during retirement.
        internal MobileRegionPlayerMember? PlayerMember;
        internal int ReceiverIndex;
        internal NewMobileRuntimeHandle? Runtime;
        internal MobilePlayerSenderLease? PlayerConnection;
        internal StableSourceSubject? Subject;
    }
    private sealed class MobileFrameClock(TimeProvider time):IFrameClock
    {
        private readonly long _origin=time.GetTimestamp();
        public long ElapsedMilliseconds=>checked((long)time.GetElapsedTime(_origin,time.GetTimestamp()).TotalMilliseconds);
        public long WallClockSeconds=>time.GetUtcNow().ToUnixTimeSeconds();
    }
    private static void ValidateMobileBootstrapOptions(BusinessServerOptions o)
    {
        if(o.MobileBootstrap is not{} mobile)return;
        if(mobile.SingleMapPlayer is not null&&mobile.SingleMap is null)throw new InvalidDataException("single_map_player_requires_prepared_domain");
        if(mobile.SingleMap is not null){ValidateSingleMapOptions(o);return;}
        if(mobile.SourceWorld is not null)ValidateSourceWorldOptions(mobile);
        ValidateMobileFemaleProfileOptions(mobile);
        ValidateMobileTumoOptions(mobile);
        bool multiCornerSingle=mobile.Audience==MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission&&mobile.MobileMapId==25;
        bool multiCornerEquipment=mobile.Audience==MobileBootstrapAudience.GodotEquipmentCrossMapAdmission&&mobile.MobileMapId is 25 or 8&&mobile.EnableBoundedPortalLifetimeTransfer;
        if(mobile.EnableMultiCornerPath && (mobile.EnableOwnerHpAdmission||!multiCornerSingle&&!multiCornerEquipment))
            throw new ArgumentException("mobile_multicorner_path_single25_or_bounded_equipment25_8_required");
        bool sourceWalkDemo=mobile.MobileMapId==25&&mobile.Audience==MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission;
        if(mobile.EnableSourceMovementBuffer&&(!mobile.EnableSourceLoop||!sourceWalkDemo&&!SourceMovementPracticeProfile(mobile)))
            throw new ArgumentException("mobile_source_movement_buffer_requires_source_loop_walk_demo25_bounded_wander_or_single_chase");
        if(mobile.EnableEquipmentCombat&&mobile.EnableCombatBasicAttack)throw new ArgumentException("mobile_equipment_combat_basic_attack_incompatible");
        if(mobile.Projection is null)throw new InvalidDataException("mobile_bootstrap_source_projection_required");
        mobile.Projection.Validate();
        if(mobile.EnableCombatHpMedicineShortcut&&(!mobile.EnableCombatHpMedicine||!mobile.EnableCombatMedicineShortcut))throw new ArgumentException("mobile_hp_medicine_shortcut_requires_hp_and_shortcut");
        if(mobile.EnableCombatHpMedicine&&!mobile.EnableCombatMedicine)throw new ArgumentException("mobile_hp_medicine_requires_medicine");
        if(mobile.EnableCombatMedicineShortcut&&!mobile.EnableCombatMedicine)throw new ArgumentException("mobile_medicine_shortcut_requires_medicine");
        if(mobile.EnableCombatFieldWander&&(!mobile.EnableCombatDensityWander||!mobile.EnableCombatField))throw new ArgumentException("mobile_combat_field_wander_requires_density_wander_and_field");
        if(mobile.EnableCombatDensityWander&&(!mobile.EnableCombatWander||!mobile.EnableCombatDensity))throw new ArgumentException("mobile_combat_density_wander_requires_wander_and_density");
        if(mobile.EnableCombatChase&&(!mobile.EnableCombatWander||!mobile.EnableCombatRetaliation))throw new ArgumentException("mobile_combat_chase_requires_wander_retaliation");
        if(mobile.EnableCombatDensityChase&&(!mobile.EnableCombatChase||!mobile.EnableCombatDensityWander))throw new ArgumentException("mobile_combat_density_chase_requires_chase_density_wander");
        if(mobile.EnableCombatWander&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_wander_requires_practice");
        if(mobile.EnableCombatMedicine&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_medicine_requires_practice");
        if(mobile.EnableCombatWenshu&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_wenshu_requires_practice");
        if(mobile.EnableIronSpear&&(!mobile.EnableCombatPractice||!mobile.EnableStarter261||mobile.Audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission))throw new ArgumentException("mobile_iron_spear_requires_equipment_practice_starter");
        if(mobile.EnableWeaponInstance&&!mobile.EnableWeaponSupply)throw new ArgumentException("mobile_weapon_instance_requires_weapon_supply");
        if(mobile.EnableEquipmentCombat&&(!mobile.EnableWeaponInstance||!mobile.EnableCombatPractice))throw new ArgumentException("mobile_equipment_combat_requires_weapon_instance_practice");
        if(mobile.EnableWeaponSupply&&!mobile.EnableIronSpear)throw new ArgumentException("mobile_weapon_supply_requires_iron_spear");
        if(mobile.EnableCombatWeituo&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_weituo_requires_practice");
        if(mobile.EnableCombatDaxumi&&(!mobile.EnableCombatPractice||!mobile.EnableCombatWeituo))throw new ArgumentException("mobile-combat-daxumi requires mobile-combat-practice and mobile-combat-weituo");
        if(mobile.EnableCombatFuhuTiming&&(!mobile.EnableCombatPractice||!mobile.EnableCombatFuhu))throw new ArgumentException("mobile-combat-fuhu-timing requires mobile-combat-practice and mobile-combat-fuhu");
        if(mobile.EnableRemoteCombatFuhuPreview&&!mobile.EnableRemoteCombatPreview)throw new ArgumentException("mobile_remote_combat_fuhu_preview_requires_remote_preview");
        if(mobile.EnableRemoteCombatJiayePreview&&!mobile.EnableRemoteCombatPreview)throw new ArgumentException("mobile_remote_combat_jiaye_preview_requires_remote_preview");
        if(mobile.EnableRemoteCombatPreview&&(!mobile.EnableCombatPractice||mobile.Audience is not (MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission)))
            throw new ArgumentException("mobile_remote_combat_preview_requires_two_player_crossmap_practice");
        if(mobile.EnableCombatLuohanTiming&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile-combat-luohan-timing requires mobile-combat-practice");
        if(mobile.EnableCombatLuohanStop&&!mobile.EnableCombatLuohanTiming)throw new ArgumentException("mobile_combat_luohan_stop_requires_timing");
        if(mobile.EnableCombatJiayeStop&&!mobile.EnableCombatJiayeTiming)throw new ArgumentException("mobile_combat_jiaye_stop_requires_timing");
        if(mobile.EnableCombatFuhuStop&&!mobile.EnableCombatFuhuTiming)throw new ArgumentException("mobile_combat_fuhu_stop_requires_timing");
        if(mobile.EnableCombatJiayeTiming&&(!mobile.EnableCombatPractice||!mobile.EnableCombatSecond))throw new ArgumentException("mobile-combat-jiaye-timing requires mobile-combat-practice and mobile-combat-second");
        if(mobile.EnableCombatFuhu&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_fuhu_requires_practice");
        if(mobile.EnableCombatRemoteLife&&!mobile.EnableCombatRevive)throw new ArgumentException("mobile_combat_remote_life_requires_revive");
        if(mobile.EnableCombatRevive&&!mobile.EnableCombatRetaliation)throw new ArgumentException("mobile_combat_revive_requires_retaliation");
        if(mobile.EnableCombatRetaliation&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_retaliation_requires_practice");
        if(mobile.EnableCombatField&&!mobile.EnableCombatDensity)throw new ArgumentException("mobile_combat_field_requires_density");
        if(mobile.EnableCombatSecond&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_second_requires_practice");
        if(mobile.EnableCombatDensity&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_combat_density_requires_practice");
        if(mobile.EnableCombatBasicAttack&&!mobile.EnableCombatPractice)throw new ArgumentException("mobile_basic_attack_requires_practice");
        if(mobile.EnableCombatPractice&&(!mobile.EnableManualLevelUp||!mobile.EnableStarter261))throw new ArgumentException("mobile_combat_practice_requires_growth");
        if(mobile.EnableStarter261&&(!mobile.EnableManualLevelUp||o.StarterStoryRoot is null))
            throw new InvalidDataException("mobile_starter261_requires_growth_and_source");
        if(mobile.EnableManualLevelUp&&(mobile.Audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission||!mobile.EnableBoundedPortalLifetimeTransfer||
            o.OrdinaryGrowthRoot is null||o.OrdinaryGrowthExperienceRoot is null))
            throw new InvalidDataException("mobile_growth_requires_bounded_equipment_and_sources");
        if(mobile.EnableOriginalNpcDialogue&&(!mobile.EnableNpcDialogueTest||!mobile.EnableBoundedPortalLifetimeTransfer||
            mobile.Audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission||
            string.IsNullOrWhiteSpace(mobile.OriginalNpcRealmPath)||!File.Exists(mobile.OriginalNpcRealmPath)))
            throw new InvalidDataException("mobile_original_npc_requires_bounded_dialogue_and_realm_file");
        if(!mobile.EnableOriginalNpcDialogue&&mobile.OriginalNpcRealmPath is not null)
            throw new InvalidDataException("mobile_original_npc_realm_requires_enabled_mode");
        if(mobile.EnableNpcDialogueTest&&!mobile.EnableBoundedPortalLifetimeTransfer)throw new InvalidDataException("mobile_npc_dialogue_requires_bounded_test");
        if(mobile.Audience is (MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission or MobileBootstrapAudience.GodotEquipmentPreviewAdmission) && mobile.Projection.HeroPrototypeId!=900)
            throw new InvalidDataException("mobile_two_player_prototype_900_required");
        if(mobile.NpcFaceOwnerAfterStop && (mobile.NpcStopAfterSteps!=2 || mobile.Audience!=MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission || mobile.MobileMapId!=25))
            throw new InvalidDataException("mobile_npc_face_requires_walk_demo_stop2");
        if(mobile.NpcStopAfterSteps is not null && (mobile.NpcStopAfterSteps!=2 || mobile.Audience!=MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission || mobile.MobileMapId!=25))
            throw new InvalidDataException("mobile_npc_stop_requires_walk_demo_steps2");
        if(mobile.Audience==MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission&&(mobile.MobileMapId!=25||mobile.EnableOwnerHpAdmission||mobile.NpcStopAfterSteps is not null||mobile.NpcFaceOwnerAfterStop))throw new InvalidDataException("mobile_two_player_profile_contract");
        bool cross=mobile.Audience is MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission;
        if(mobile.Audience is (MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission)&&(mobile.Projection.HeroPrototypeId!=900||mobile.EnableOwnerHpAdmission||mobile.NpcStopAfterSteps is not null||mobile.NpcFaceOwnerAfterStop))throw new InvalidDataException("mobile_two_player_crossmap_contract");
        if(mobile.EnableBoundedPortalLifetimeTransfer && mobile.Audience is not (MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission))
            throw new InvalidDataException("bounded_portal_lifetime_requires_network_only_two_player_crossmap");
        var map=MobileMapDefinition.Resolve(mobile.MobileMapId,cross);
        if(map.MobileMapId==8 && (mobile.Audience is not (MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission)||string.IsNullOrWhiteSpace(mobile.MobileNavigationPath)))throw new InvalidDataException("mobile_map8_repeated_navigation_required");
        if(cross&&string.IsNullOrWhiteSpace(mobile.MobileNavigationPath))throw new InvalidDataException("mobile_portal_both_navigation_required");
        if(!cross&&map.MobileMapId==25 && mobile.MobileNavigationPath is not null)throw new InvalidDataException("mobile_map25_navigation_override_forbidden");
        if(mobile.EnableOwnerHpAdmission&&mobile.Audience is not (MobileBootstrapAudience.HeadlessFixture or MobileBootstrapAudience.GodotStaticBootstrap))
            throw new InvalidDataException("owner_hp_fixture_requires_independent_static_profile");
        if(mobile.Audience is not (MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleMap25Admission or MobileBootstrapAudience.GodotEquipmentPreviewAdmission or MobileBootstrapAudience.HeadlessFixture or MobileBootstrapAudience.GodotStaticBootstrap or MobileBootstrapAudience.GodotSingleHeroIdleAdmission or MobileBootstrapAudience.GodotSingleHeroMetricAdmission or MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission or MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission))
            throw new InvalidDataException("mobile_bootstrap_unknown_audience");
        if(mobile.Audience is MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission or MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission or MobileBootstrapAudience.GodotFemaleMap25Admission or MobileBootstrapAudience.GodotEquipmentPreviewAdmission or MobileBootstrapAudience.GodotStaticBootstrap or MobileBootstrapAudience.GodotSingleHeroIdleAdmission or MobileBootstrapAudience.GodotSingleHeroMetricAdmission or MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission or MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission or MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission or MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission or MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission or MobileBootstrapAudience.GodotEquipmentCrossMapAdmission)MobileBootstrapLaunch.ValidateGodotProjection(mobile.Projection);
        if(mobile.PollMilliseconds is <1 or >1000||o.AdventureNavigationPath is null||
            o.WantedSourceRoot is not null||o.WantedCatalogRoot is not null||o.WantedTurnInRoot is not null||
            o.WantedLifecycleRoot is not null||o.WantedCombatConfig is not null||o.WantedDeathSourceRoot is not null||
            o.WantedExperienceRoot is not null||o.WantedWarrantRoot is not null||o.WantedRecoveryEnabled||o.PlayerGrowthRoot is not null||
            (!mobile.EnableStarter261&&(o.StarterStoryRoot is not null||o.StarterStoryEnabled))||o.CityTourRoot is not null||o.CombatSkillRoot is not null||
            o.CombatIsolatedQaEnabled||o.CombatQaInitialSeed is not null||o.ActiveSkillQaEnabled||o.ActiveSkillQaInitialSeed is not null||
            o.StarterTrainingRoot is not null||o.StarterTownRoot is not null||o.StarterTownTeacherGuardPolicy is not null||
            (!mobile.EnableManualLevelUp&&(o.OrdinaryGrowthRoot is not null||o.OrdinaryGrowthExperienceRoot is not null))||o.NoviceHuntingRoot is not null||
            o.OrdinaryCraftingRoot is not null||o.OrdinaryStorageEnabled||o.OrdinaryCombatEnabled||o.AdventurePathEnabled||
            o.FactionTravelEnabled||o.ShaolinNavigationPath is not null||o.Quest283Enabled||o.CombatTestEnabled||
            o.CombatTestMapRoot is not null||o.CombatTestItemRoot is not null||o.CombatTestRulesPath is not null)
            throw new InvalidDataException("mobile_bootstrap_requires_bounded_map100_profile");
    }
    private static NewMobileRuntimeRegistry RequireMobileQueuedSuffixRegistry(NewMobileRuntimeRegistry registry)
    {
        if(!registry.HasQueuedSourceSuffixProvider)throw new InvalidOperationException("mobile_queued_source_suffix_provider_required");
        return registry;
    }
    private void InitializeMobileBootstrap(MobileBootstrapOptions? options,string? navigationPath,string mapsPackage)
    {
        _mobileOptions=options;if(options is null)return;
        if(options.SingleMap is not null){InitializeSingleMapBootstrap(options.SingleMap);return;}
        ValidateMobileGsNpcHealthOptions(options);
        InitializeMobileTumoDemo();
        ValidateRegisteredTargetOptions(_mobileOptions!);
        InitializeConfiguredSpawnDescriptors();
        if(options.EnableOwnerHpAdmission)Console.WriteLine("NEW owner-HP wire admission: explicit server-only test fixture; no live Player scheduling or combat HP.");
        var projection=options.Projection;
        if(MobileCrossMapEnabled)
        {
            int capacity=MobileTwoPlayersEnabled?2:1;
            if(MobileBoundedPortalLifetimeEnabled)
            {
                _mobilePortalPlayerPool=SourceWorldEnabled?new NewMobileRuntimeRegistry.SharedPlayerPool(_sourceWorldStartup!.Budget()):new NewMobileRuntimeRegistry.SharedPlayerPool(capacity,ordinaryNpcCapacity:MobileOrdinaryDefinitions.ForMap(25,true,true).Count+MobileOrdinaryDefinitions.ForMap(8,true,true,(MobileCombatPracticeEnabled||MobileTumoDemoEnabled)&&!MobileConfiguredPoolEnabled,MobileCombatPopulationDensityEnabled,MobileCombatPopulationFieldEnabled).Count+_mobileConfiguredSpawns.Count+(MobileBladeRootEnduranceEnabled&&!RegisteredTargetsEnabled?MobileBladeEnduranceCampContract.CampTargets:0));
                Console.WriteLine("EXPERIMENTAL bounded portal lifetime: known idle network-only transfer; same Player/NPC data; original immediate13 and gameplay map events deferred.");
            }
            foreach(var (id,nav) in _mobilePortalNavigations!)_mobilePortalRegistries.Add(id,RequireMobileQueuedSuffixRegistry(_mobilePortalPlayerPool is{} pool
                ?pool.CreateRegistry(nav,rootCapacity:capacity,readSaveOwnerFrame:ReadMobileSaveOwnerFrame)
                :new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,capacity:MobileTwoPlayersEnabled?2:1,readSaveOwnerFrame:ReadMobileSaveOwnerFrame)));
            InitializeMobileTypedRegions(mapsPackage);
            ActivateMobilePortalMap(options.MobileMapId);
        }
        else if(MobileFemaleEquipmentEnabled)
        {
            int capacity=MobileFemaleTwoPlayersEnabled?2:1;
            _mobilePortalPlayerPool=new NewMobileRuntimeRegistry.SharedPlayerPool(capacity,ordinaryNpcCapacity:1);
            _mobileRegistry=RequireMobileQueuedSuffixRegistry(_mobilePortalPlayerPool.CreateRegistry(_mobileMetricNavigation!,rootCapacity:capacity,readSaveOwnerFrame:ReadMobileSaveOwnerFrame));
            InitializeMobileTypedRegions(mapsPackage);
        }
        else if(MobileMetricEnabled){_mobileMetricNavigation??=MetricNavigation.Load(options.MobileNavigationPath??navigationPath!,MobileMap);_mobileRegistry=RequireMobileQueuedSuffixRegistry(new NewMobileRuntimeRegistry(_mobileMetricNavigation,MobileRepeatedEnabled?NewMobileAdmissionMode.MetricRepeatedV1:NewMobileAdmissionMode.MetricV1,capacity:MobileTwoPlayersEnabled?2:1,readSaveOwnerFrame:ReadMobileSaveOwnerFrame));}
        else if(MobileIdleEnabled)_mobileRegistry=new NewMobileRuntimeRegistry();
        // Static fixture remains first. The opt-in idle player is appended only
        // between visits; no neighbor AOI, AI or alternate NPC update stage.
        var subject=new StableSourceSubject(projection.CreatureSpawnId,0,()=>new SourceSubjectState(
            0,_mobileStaticRetired?2:0,0,0,0,new(projection.NativeX,projection.NativeY,projection.NativeDirection64,0,255)));
        if(MobileOrdinaryCreatureEnabled && (MobileMap.AllowsOrdinaryCreature||MobileCrossMapEnabled))
        {
            Console.WriteLine(RegisteredTargetsEnabled ? "NEW registered root targets: canonical24 source144 HP; GS3/24/27/107/110 primary only; exact roster epoch/instance/generation; native540 respawn, no area/child restoration." : MobileConfiguredPoolEnabled ? "NEW configured west pool: 24 stationary source-bound monsters; 1 Unity unit=1 test-meter; basic selected-target only; GS540 accepted-frame respawn, no root-skill admission." : MobileBladeRootEnduranceEnabled ? "NEW menu25 EnduranceCamp: original28732 plus twenty-eight near-portal passive targets, GS source-bound HP without multiplier and540 deadline; fresh source-health domain, no aggressive swarm." : MobileBladeRootFieldEnabled ? "NEW single-player Field29 root-combat: existing29 source1183 spawn positions, current-known explicit targets and original540 deadline plus NEW replacement; no AI or concurrency claim." : MobileBladeRootCombatEnabled ? "NEW bounded root-combat test2359/1038+2360/11027: one real blade, MP1, one sampled main-root impact, explicit test attributes and private RNG; no child skill chain." : MobileTumoDemoEnabled ? "NEW bounded blade actions2359/1038 and2360/11027: one real blade, source MP1, no damage; freshv2 25/8 and exact stage receipts." : MobileFemaleTwoPlayersEnabled ? "NEW two-female equipment map25: two distinct accounts, true female10212 roots, exact-known Player82/83 and committed equipment417; independent once inventories, no combat or cross-map." : MobileFemaleEquipmentEnabled ? "NEW female equipment map25: one true female Hero with repeated movement, actual canonical elder24849 and independent three-item once inventory; no combat or old six-item preview." : MobileCombatPracticeEnabled ? "NEW bounded mobile practice GS35: explicit level2 lesson, independent Gas10, source-formula damage against actual map8 humanoid28732; preview equipment remains appearance-only." : MobileEquipmentPreviewEnabled&&MobileCrossMapEnabled ? "NEW equipment crossmap preview v1: six persistent appearance-only items; two players/map25+8; no combat." : MobileEquipmentPreviewEnabled ? "NEW equipment preview v1: six persistent appearance-only items; two players/map25, no combat attributes or original equip-level policy." : MobileTwoPlayerCrossMapEnabled ? "NEW two-player crossmap25/8: per-map authority, total two accounts, serial durable portal transitions." : MobileTwoPlayersEnabled ? "NEW two-player repeated v1: two distinct accounts, map25, independent real Player roots and leases, remote Player82/83/47/48/49; no combat or cross-map." : MobileCrossMapEnabled ? "NEW cross-map ordinary NPCs: two configured map25 instances and one map8 instance; private per-NPC runtime pools, per-map sampler; no combat or original GS identity claim." : MobileNpcWalkDemoEnabled
                ? $"NEW NPC walk-demo: actual nav/FIFO one westward metre; metric4/18 policy, fixed HP, no native occupancy or native speed conversion; map25 only. Stop scenario: {(options.NpcStopAfterSteps==2 ? "queue command1 after two committed movement callbacks" : "disabled, complete route")}."
                : MobileOrdinaryCreatureRepeatedEnabled
                ? "NEW ordinary Creature repeated v1: one Hero with bounded repeated clear-segment movement, one stationary runtime-owned Creature; no automatic correction or combat; no original spawn-default claim."
                : "NEW ordinary Creature v1: one static Hero, one runtime-owned Creature; movement/combat disabled; no original spawn-default claim.");
            var template=New_CanonicalCreatureState.ReadTemplate(Path.Combine(AppContext.BaseDirectory,"Adventure","Resources",New_CanonicalCreatureState.TemplateFile));
            if(MobileFemaleEquipmentEnabled)
            {
                var entry=MobileOrdinaryMapEntry.CreateProjected(template,InstGuid.Create(1,25,1),_time,48,_mobileRegistry!,_mobileTypedMembers[25].World);
                try{_mobileOrdinaryMaps=new([entry]);}catch{entry.Dispose();throw;}
                _mobileOrdinaryCreature=entry.Creature;_mobileOrdinaryRegionOwner=entry.RegionOwner;subject=_mobileOrdinarySubject=entry.Subject;
            }
            else if(MobileCrossMapEnabled)
            {
                var entries=new List<MobileOrdinaryMapEntry>();
                if(UsesSharedFixedProfile)_sharedStartupEntries=entries;
                try
                {
                    entries.Add(MobileBoundedPortalLifetimeEnabled?MobileOrdinaryMapEntry.CreateProjected(template,InstGuid.Create(1,25,1),_time,projection.NativeDirection64,_mobilePortalRegistries[25],_mobileTypedMembers[25].World):MobileOrdinaryMapEntry.Create(template,InstGuid.Create(1,25,1),_time,projection.NativeX,projection.NativeY,projection.NativeDirection64,_mobilePortalRegistries[25]));
                    var second=New_CanonicalCreatureState.ReadTemplate(Path.Combine(AppContext.BaseDirectory,"Adventure","Resources",New_CanonicalCreatureState.SecondTemplateFile),25,24848);
                    var secondPoint=new MetricPoint(second.X,second.Z);
                    if(!_mobilePortalNavigations![25].Contains(secondPoint))throw new InvalidDataException("ordinary_second_spawn_navigation");
                    var secondMirror=MobileMetricStorePolicy.Mirror(secondPoint,MobileMapDefinition.Resolve(25,true));
                    entries.Add(MobileBoundedPortalLifetimeEnabled?MobileOrdinaryMapEntry.CreateProjected(second,InstGuid.Create(1,25,1),_time,32,_mobilePortalRegistries[25],_mobileTypedMembers[25].World):MobileOrdinaryMapEntry.Create(second,InstGuid.Create(1,25,1),_time,checked((int)secondMirror.ScriptX),checked((int)secondMirror.ScriptY),32,_mobilePortalRegistries[25]));
                    var west=New_CanonicalCreatureState.ReadTemplate(Path.Combine(AppContext.BaseDirectory,"Adventure","Resources",New_CanonicalCreatureState.Map8TemplateFile),8);
                    var point=new MetricPoint(west.X,west.Z);
                    if(!_mobilePortalNavigations![8].Contains(point))throw new InvalidDataException("ordinary_map8_spawn_navigation");
                    // NEW business bridge for the bounded backing root, not an original GS105 NPC identity.
                    var mirror=MobileMetricStorePolicy.Mirror(point,MobileMapDefinition.Resolve(8,true));
                    entries.Add(MobileBoundedPortalLifetimeEnabled?MobileOrdinaryMapEntry.CreateProjected(west,InstGuid.Create(1,8,1),_time,32,_mobilePortalRegistries[8],_mobileTypedMembers[8].World):MobileOrdinaryMapEntry.Create(west,InstGuid.Create(1,8,1),_time,checked((int)mirror.ScriptX),checked((int)mirror.ScriptY),32,_mobilePortalRegistries[8]));
                    if(MobileBoundedPortalLifetimeEnabled)
                    {
                        var learning=New_CanonicalCreatureState.ReadTemplate(Path.Combine(AppContext.BaseDirectory,"Adventure","Resources",New_CanonicalCreatureState.LearningTemplateFile),25,24860);
                        entries.Add(MobileOrdinaryMapEntry.CreateProjected(learning,InstGuid.Create(1,25,1),_time,48,_mobilePortalRegistries[25],_mobileTypedMembers[25].World));
                    }
                    foreach(var descriptor in _mobileConfiguredSpawns.Where(d=>d.Role==MobileConfiguredSpawnRole.NonCombatNpc))
                        entries.Add(MobileOrdinaryMapEntry.CreateConfigured(descriptor,InstGuid.Create(1,checked((ushort)descriptor.MapId),1),_time,_mobilePortalRegistries[descriptor.MapId],_mobileTypedMembers[descriptor.MapId].World));
                    if(SourceWorldEnabled)
                    {
                        if(entries.Count!=SourceWorldStartup.RetainedFixtureCount)throw new InvalidOperationException("source_retained_fixture_count");
                        uint sourceMapId=_sourceWorldStartup!.RuntimeMapBinding.MobileMapId;
                        _sourceWorldPopulation=SourceWorldPopulation.Create(_sourceWorldStartup,_time,_mobilePortalRegistries[sourceMapId],_mobileTypedMembers[sourceMapId].World,
                            entries.Select(e=>e.Subject.SourceNpcId).Concat(_store.State.Characters.Keys),population=>_sourceWorldPopulation=population);
                        entries.AddRange(_sourceWorldPopulation.Entries);
                    }
                    if(MobileConfiguredPoolEnabled)
                    {
                        var life=MobileGsNpcLifecycleDomain??throw new InvalidDataException("configured_pool_requires_lifecycle");
                        if(life.RespawnFrames!=540||life.NewScaleDenominator!=1)throw new InvalidDataException("configured_pool_source540_required");
                        entries.AddRange(ConfiguredOrdinaryPopulation.Create(MobileConfiguredSpawnCatalog.Monsters,InstGuid.Create(1,8,1),_time,_mobilePortalRegistries[8],_mobileTypedMembers[8].World,MobileGsNpcHealthDomain!,life,entries.Select(e=>e.Subject.SourceNpcId).Concat(_store.State.Characters.Keys).Concat(new uint[]{1,2,115,234,283})));
                    }
                    if((MobileCombatPracticeEnabled||MobileTumoDemoEnabled)&&!MobileConfiguredPoolEnabled)
                    {
                        if(!MobileBoundedPortalLifetimeEnabled)throw new InvalidOperationException("combat_npc_requires_bounded_owner");
                        var combat=New_CanonicalCreatureState.ReadTemplate(Path.Combine(AppContext.BaseDirectory,"Adventure","Resources",New_CanonicalCreatureState.CombatTemplateFile),8,28732);
                        foreach(var definition in MobileOrdinaryDefinitions.ForMap(8,true,true,true,MobileCombatPopulationDensityEnabled,MobileCombatPopulationFieldEnabled).Where(d=>MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,d.SpawnId,MobileCombatPopulationDensityEnabled,MobileCombatPopulationFieldEnabled)))
                        {
                            var selected=New_CanonicalCreatureState.SelectCombatSpawn(combat,definition.SpawnId,MobileCombatPopulationDensityEnabled,MobileCombatPopulationFieldEnabled);
                            entries.Add(MobileOrdinaryMapEntry.CreateProjected(selected,InstGuid.Create(1,8,1),_time,New_CanonicalCreatureState.CombatDirection(selected),_mobilePortalRegistries[8],_mobileTypedMembers[8].World,MobileCombatWanderTarget(selected.SpawnId),MobileBladeRootEnduranceEnabled&&selected.SpawnId==28732?MobileBladeRootEnduranceContract.TargetHealth:null,MobileBladeRootCombatEnabled&&selected.SpawnId==28732,gsHealthDomain:MobileGsNpcHealthDomain,gsLifecycleDomain:MobileGsNpcLifecycleDomain));
                        }
                    }
                    if(MobileBladeRootEnduranceEnabled&&!RegisteredTargetsEnabled)
                    {
                        var verified=New_CanonicalCreatureState.ReadTemplate(Path.Combine(AppContext.BaseDirectory,"Adventure","Resources",New_CanonicalCreatureState.CombatTemplateFile),8,28732);
                        foreach(var definition in MobileBladeEnduranceCampContract.TargetCatalog)
                        {
                            var selected=New_CanonicalCreatureState.SelectEnduranceCampSpawn(verified,definition.SpawnId);
                            if(!_mobilePortalNavigations![8].Contains(new MetricPoint(selected.X,selected.Z)))throw new InvalidDataException("endurance_camp_spawn_navigation");
                            entries.Add(MobileOrdinaryMapEntry.CreateProjected(selected,InstGuid.Create(1,8,1),_time,New_CanonicalCreatureState.CombatDirection(selected),_mobilePortalRegistries[8],_mobileTypedMembers[8].World,targetHealth:MobileBladeRootEnduranceContract.TargetHealth));
                        }
                    }
                    _mobileOrdinaryMaps=new(entries,includeCombatNpc:MobileCombatPracticeEnabled||MobileTumoDemoEnabled,includeCombatDensity:MobileCombatPopulationDensityEnabled,includeCombatField:MobileCombatPopulationFieldEnabled,includeEnduranceCamp:MobileBladeRootEnduranceEnabled&&!RegisteredTargetsEnabled,configuredSpawns:_mobileConfiguredSpawns.Count>0?_mobileConfiguredSpawns:null,sourcePlan:_sourceWorldStartup?.Plan,sourceBinding:_sourceWorldStartup?.RuntimeMapBinding,fixedPlan:_sourceWorldStartup?.PlanV2?.FixedPart);
                    _sourceWorldPopulation?.CommitMembership();
                    if(_sourceWorldPopulation is not null)Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(_sourceWorldPopulation.Diagnostics()));
                }
                catch(Exception error) {if(!UsesSharedFixedProfile)SourceWorldPopulation.CleanupAfterStartupFailure(entries,error);throw;}
                var east=_mobileOrdinaryMaps.Find(25)!;
                _mobileOrdinaryCreature=east.Creature;_mobileOrdinaryRegionOwner=east.RegionOwner;_mobileOrdinarySubject=east.Subject;
                subject=_mobileOrdinaryMaps.Find(MobileMap.MobileMapId)!.Subject;
            }
            else
            {
                _mobileOrdinaryRegionOwner=new object();
                _mobileOrdinaryCreature=new(template,InstGuid.Create(1,25,projection.InstanceType),_mobileOrdinaryRegionOwner,_time,
                    projection.NativeX,projection.NativeY,projection.NativeDirection64,playerRegistry:_mobileRegistry,walkNavigation:MobileNpcWalkDemoEnabled?_mobileMetricNavigation:null,stopAfterSteps:options.NpcStopAfterSteps);
                subject=_mobileOrdinarySubject=new StableSourceSubject(template.SpawnId,0,_mobileOrdinaryCreature.ReadSamplingState);
            }
        }
        _mobileSampler=_mobileOrdinaryMaps?.Find(MobileMap.MobileMapId)?.Sampler??new(0,0,0,0,0,MobileMap.AllowsOrdinaryCreature&&!MobileFemaleProfileEnabled?[subject]:Array.Empty<StableSourceSubject>());
        if(MobileCrossMapEnabled)Console.WriteLine("NEW mobile portal25/8 radius2 gameplay: source portal endpoints, durable cross-map save, no original Script16 implementation claim.");
        else if(MobileMap.MobileMapId==8)Console.WriteLine("NEW mobile fresh map8 / scene8 / resource10008 / GS105 business bridge: Hero repeated movement, no ordinary NPC; no runtime cross-map travel.");
        _mobileClock=CreateMobileFrameClock(options);
        // Empty legacy world set: each accepted core event visits only the bounded
        // sampler below, so no NPC receives two updates from two region loops.
        _mobileCore=new(_mobileClock,new NewMobileRegionCoreStage(this),enableSourceBaselineReset:true,sourceGate:_mobileSourceClock);
    }
    // Read lazily at actual Prepare, after Start initialized Core and before accept.
    private uint ReadMobileSaveOwnerFrame()=>checked((uint)(_mobileCore??throw new InvalidOperationException("mobile_core_not_initialized")).Frame);
    // NEW internal validation entry. No listener, timer, identity or scheduler injection.
    // Deliberately restricted to the existing GS100/client25 shared source profile;
    // a future single-map merge must additionally reject its activation mode here.
    private bool _offlineMobileCoreAttempted,_offlineMobileCoreInitialized;
    internal void InitializeMobileCoreForOfflineTransportTest()
    {
        lock(_gate)
        {
            if(_singleMapStartup is not null||!_initializationComplete||_started||_disposed||_stop.IsCancellationRequested||_peers.Count!=0||_offlineMobileCoreAttempted||
                _mobileCore is null||_mobileOptions is not{MobileMapId:25,EnableSourceMovementBuffer:false}||!UsesSharedFixedProfile||
                _sourceWorldStartup?.TextPreview is null||_sourceWorldStartup.RuntimeMapBinding.SourceGsMapId!=100||
                _sourceWorldStartup.RuntimeMapBinding.MobileMapId!=25)
                throw new InvalidOperationException("offline_mobile_core_scope");
            _offlineMobileCoreAttempted=true;
            try{_mobileCore.Init();_offlineMobileCoreInitialized=true;}
            catch{_initializationComplete=false;_stop.Cancel();throw;}
        }
    }
    private void StartMobileBootstrapLoop()
    {
        if(_offlineMobileCoreAttempted)throw new InvalidOperationException("offline_mobile_core_cannot_start_scheduler");
        if(_mobileCore is null)return;
        _mobileCore.Init();_mobileLoop=Task.Run(MobileBootstrapLoop);
    }
    private async Task MobileBootstrapLoop()
    {
        try
        {
            if(_mobileOptions!.EnableSourceLoop){RunMobileSourceLoop();return;}
            using var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(_mobileOptions.PollMilliseconds),_time);
            while(await timer.WaitForNextTickAsync(_stop.Token))lock(_gate)
            {
                if(_disposed)break;
                PollMobileBootstrapCore();
            }
        }
        catch(OperationCanceledException)when(_stop.IsCancellationRequested){}
        catch
        {
            // A failed source gate cannot leave a live server pretending the
            // selected profile is healthy. Preserve its fault for Dispose/Wait.
            _stop.Cancel();_listener.Stop();throw;
        }
    }
    // Both production timer and controlled-clock tests use this one Breathe path.
    internal void PollMobileBootstrapOnce() { lock(_gate) { if(_offlineMobileCoreAttempted&&!_offlineMobileCoreInitialized)throw new InvalidOperationException("offline_mobile_core_faulted");if(_mobileOptions?.EnableSourceMovementBuffer==true)throw new InvalidOperationException("source_buffer_requires_single_production_scheduler");if(!_disposed)PollMobileBootstrapCore(); } }
    private void PollMobileBootstrapCore()
    {
        if(!PrepareMobileCoreStep())return;
        var result=AdvanceMobileCoreStep();
        if(result.Advanced)CompleteMobileCoreStep(result);
    }
    private bool PrepareMobileCoreStep()
    {
        DrainMobileReceivePhase();
        if(ObserveUnpublishedRecovery())return false;
        TickMobileManualGrowth();
        TickMobilePractice();
        TickMobileTumoDemo();
        TickMobileBasicAttack(false);
        if(ObserveUnpublishedRecovery()||!AllBusinessSaved)return false;
        // Closing and expired/revoked selections retire before entering Visit.
        // Close only signals transport shutdown; it does not revoke authority.
        // Cancel exact durable roots while their captured scope is still held.
        foreach(var peer in _peers.Values.ToArray())
            if(peer.MobileWorld?.Runtime is not null&&(peer.IsClosing||!MobileAuthority(peer)))
            {CommitMobilePracticeDeparture(peer);CommitMobileBladeRootDeparture(peer);RetireMobileSelection(peer);peer.Close();if(ObserveUnpublishedRecovery())return false;}
        return true;
    }
    private CoreBreatheResult AdvanceMobileCoreStep()
    {
        var result=_mobileCore!.Breathe();
        if(!result.Advanced)_mobileRejectedPolls++;
        return result;
    }
    private void CompleteMobileCoreStep(CoreBreatheResult result)
    {
        RefreshMobileTypedRegions(); // Actual accepted tick has committed all current Metric positions.
        // Portal membership changes occur only after every region Visit has completed.
        CompletePendingMobilePortal();
        CompleteMobileCombatAutomaticRebuild();
        CompleteMobileRetaliations();
        bool knockbackOwnsMovement=CompleteMobileWuchangKnockback();
        if(!knockbackOwnsMovement){CompleteMobileRootEnemyCombat();CompleteMobileRootEnemyReturnHome();}
        CompleteMobileWenshu();
        TickMobileBasicAttack(true);
        TickMobileRootBasicAttack();
        TickMobileCombatWander();
        PublishSourceMovementMainTail(result);
        if(result.Advanced)DrainSourceWorldSnapshots(result.Frame);
    }
    private void VisitMobileRegion(StableCurrentRegionSampler sampler,AcceptedCoreFrame frame)
    {
        sampler.Visit(frame,sample=>PublishMobileSample(sampler,sample),(subject,_)=>
        {
            _mobileNpcUpdates++;
            if(_mobileOrdinaryMaps?.Find(subject) is {} ordinaryEntry)
            {
                ordinaryEntry.Creature.ContinueHeartbeat(frame,PublishMobileOrdinaryDeath,ordinaryEntry.Creature.RootEnemyChaseEnabled?PublishMobileRootEnemyChaseWalk:ordinaryEntry.Creature.PracticeWanderEnabled?PublishMobileCombatWanderWalk:null);
                return;
            }
            if(ReferenceEquals(subject,_mobileOrdinarySubject))
            {
                _mobileOrdinaryCreature!.ContinueHeartbeat(frame,PublishMobileOrdinaryDeath,PublishMobileOrdinaryWalk);
                TryFaceMobileOrdinaryOwnerAfterStop(frame);
                return;
            }
            var peer=_peers.Values.SingleOrDefault(p=>ReferenceEquals(p.MobileWorld?.Subject,subject));
            if(peer?.MobileWorld is not{Runtime:{} runtime} scope)return;
            if(!MobileAuthority(peer)||!scope.Registry.IsLive(runtime))throw new InvalidOperationException("mobile_runtime_stale_subject");
            if(MobileMetricEnabled){ContinueMobileMetric(peer,scope,runtime,frame,frame.Context.Frame);return;}
            var heartbeat=scope.Registry.ContinueIdle(runtime,frame);
            MobileLastHeartbeatResult=heartbeat;
            _mobileHeartbeats++;_mobileLastHeartbeatFrame=frame.Context.Frame;
            if(heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||heartbeat.BoundaryPc!=0x5aaec4)
            {
                _mobileLastFailure=heartbeat.Reason;
                // Invalidate now; membership cleanup happens only between visits.
                scope.Registry.Retire(runtime);scope.Runtime=null;peer.Close();
                throw new InvalidOperationException("mobile_idle_heartbeat_refused:"+heartbeat.Reason);
            }
        });
    }
    internal (bool Live,long Heartbeats,long LastFrame,string? LastFailure,NewMobileRuntimeHandle? Handle,long SampleReads,long LastSampleFrame) MobileAdmissionDiagnostics
    {
        get { lock(_gate) { var selected=_peers.Values.Select(p=>p.MobileWorld).FirstOrDefault(s=>s?.Runtime is not null);var h=selected?.Runtime;
            return(h is not null&&selected!.Registry.IsLive(h),_mobileHeartbeats,_mobileLastHeartbeatFrame,_mobileLastFailure,h,_mobileSampleReads,_mobileLastSampleFrame); } }
    }
    private static bool MobileControlInbound(ushort op)=>op is Op.AuthRegister or Op.AuthLogin or Op.AuthResume or
        Op.Logout or Op.CharacterList or Op.CharacterSelect or Op.CharacterLeave or Op.Ping or
        AdventureOp.CreationCatalogRequest or AdventureOp.Create;
    private static bool MobileOutboundAllowed(ushort op,bool metric,bool ownerHpAdmission=false,bool ordinaryCreatureAttributes=false,bool ordinaryCreatureMotion=false,bool remotePlayers=false,bool equipmentPreview=false,bool npcDialogueTest=false,bool manualGrowth=false,bool starter261=false,bool practice=false,bool revive=false,bool medicine=false,bool wander=false,bool medicineShortcut=false,bool ironSpear=false,bool fuhuTiming=false,bool luohanTiming=false,bool jiayeTiming=false,bool basicAttack=false,bool remoteCombatPreview=false,bool luohanStop=false,bool femaleEquipment=false,bool tumoDemo=false,bool bladeRootCombat=false,bool bladeRootObserver=false,bool rootEnemyCombat=false,bool rootEnemyChase=false,bool rootMedicine=false,bool rootWeaponSupply=false)=>(rootWeaponSupply&&op is(102 or MobileRootWeaponSupplyContract.Reply))||(rootMedicine&&op is(85 or 89 or 102 or 103 or 109 or MobileRootMedicineContract.State or MobileRootMedicineContract.Reply))||(rootEnemyChase&&op is(215 or 217))||(rootEnemyCombat&&op is(63 or MobileBladeEnemyCombatContract.Impact or 171 or 172))||(bladeRootObserver&&op is(MobileBladeObserverContract.Start or MobileBladeObserverContract.Impact))||(bladeRootCombat&&op is(176 or MobileBladeGasSupplyContract.Reply))||(tumoDemo&&op is(188 or 193 or 194 or 195 or 197 or 2961))||(femaleEquipment&&op is(102 or 2943 or 2944))||(luohanStop&&op==197)||(remoteCombatPreview&&op is (193 or 194 or 195 or 176 or 197))||((fuhuTiming||luohanTiming||jiayeTiming||basicAttack)&&op is (193 or 194))||(ironSpear&&op is (102 or 2933 or 2934))||(medicineShortcut&&op==434)||(wander&&op is (215 or 217))||(medicine&&op is (89 or 102 or 103 or 109 or 2903 or 2904))||(revive&&op is (171 or 172))||(practice&&op is (188 or 195 or 176 or 2431 or 2434 or 2435))||(starter261&&op==StarterStoryOp.Reply)||(manualGrowth&&op is (84 or 85))||(npcDialogueTest&&op is (41 or 228 or 229 or 230 or 242 or 243))||(equipmentPreview&&op is (99 or 101 or 106 or 417))||(remotePlayers&&op is (47 or 48 or 51))||(ordinaryCreatureMotion&&op is (64 or 215 or 216 or 217))||((ownerHpAdmission||ordinaryCreatureAttributes)&&op==85)||(ordinaryCreatureAttributes&&op==171)||(metric&&op is (41 or 49 or 56 or 75 or MobileGsLifeSkillJournalContract.Reply))||op is Op.AuthResult or Op.Result or Op.CharacterListResult or
        Op.Pong or AdventureOp.CreationCatalog or AdventureOp.CreateResult or 4 or 42 or 43 or 44 or 82 or 83;
    private bool TryHandleMobileProfile(Peer peer,LegacyPacket packet)
    {
        if(!peer.MobileBootstrap)return false;
        if(SingleMapPlayerEnabled&&!MobileControlInbound(packet.Opcode)&&packet.Opcode is not(3 or 45 or 47 or 49 or 51 or 57)&&!(SingleMapOwnerMotionEnabled&&packet.Opcode==SourceOwnerMotionWire.Command)){peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        // Recognized even when preview config is absent: typed local refusal, never old241/unknown-op.
        if(packet.Opcode is SourceFixedShopPreviewWire.CapabilitiesRequest or SourceFixedShopPreviewWire.OpenOrPage or SourceFixedShopPreviewWire.Close)
            return HandleFixedShopPreview(peer,packet);
        if(packet.Opcode is SourceFixedTextPreviewWire.CapabilitiesRequest or SourceFixedTextPreviewWire.Open or SourceFixedTextPreviewWire.Close)
            return HandleFixedTextPreview(peer,packet);
        if(IsChanyuanTypedEnvelope(packet))
        {if(MobileBladeRootCombatEnabled&&peer.ChanyuanAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(MobileRootWeaponSupplyContract.IsRequestOpcode(packet.Opcode))
        {if(MobileBladeRootCombatEnabled&&peer.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256)return false;
            // Mobile Root never falls through to legacy CombatTest schema.
            peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(packet.Opcode==MobileRootMedicineContract.Request)
        {if(MobileBladeRootCombatEnabled&&peer.BladeRootMedicineAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(packet.Opcode==88&&peer.BladeRootMedicineAccepted)return HandleRootMedicineUse(peer,packet);
        if(packet.Opcode==159)return peer.BladeRootEnemyCombatAccepted?HandleMobileRootEnemyRevive(peer,packet):HandleMobilePlayerRevive(peer,packet);
        // NEW dead domain: keep handshake, read-only transport and leave alive;
        // all world mutations, including already-written movement, are refused.
        if(MobilePlayerIsDead(peer)&&!MobileControlInbound(packet.Opcode)&&packet.Opcode is not (3 or 45 or 57 or MobileTumoDemoOp.StateRequest))
        {SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("mobile_player_dead"));return true;}
        if(packet.Opcode is StarterStoryOp.StateRequest or StarterStoryOp.Open or StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Close ||
            packet.Opcode is StarterStoryOp.Equip or StarterStoryOp.Unequip && HasMobileTaskFlow(peer)&&_mobileTaskFlowV2Catalog?.EquipmentEnabled==true)
        {if(MobileStarter261Enabled&&peer.Starter261Accepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(packet.Opcode is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or OrdinaryCombatOp.Supply or OrdinaryCombatOp.Rebuild)
        {if(MobileCombatPracticeEnabled&&peer.CombatPracticeAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(MobileFemaleEquipmentOpcode(packet.Opcode))
        {if(MobileFemaleEquipmentEnabled&&peer.FemaleEquipmentAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(MobileIronSpearOpcode(packet.Opcode))
        {if(MobileIronSpearEnabled&&peer.IronSpearAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(MobileMedicineOpcode(packet.Opcode))
        {if(MobileCombatMedicineEnabled&&peer.CombatMedicineAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(packet.Opcode==88)return HandleMobileMedicineUse(peer,packet);
        if(packet.Opcode==433)return HandleMobileMedicineShortcut(peer,packet);
        if(packet.Opcode==187)return MobileTumoDemoEnabled?HandleMobileTumoCast(peer,packet):HandleMobilePracticeCast(peer,packet);
        if(packet.Opcode==MobileBladeGasSupplyContract.Request)
        {if(MobileBladeRootCombatEnabled&&peer.TumoDemoAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(packet.Opcode==MobileTumoDemoOp.StateRequest)
        {if(MobileTumoDemoEnabled&&peer.TumoDemoAccepted)return false;peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(packet.Opcode==622)return HandleMobileManualLevelUp(peer,packet);
        if(packet.Opcode==603)return HandleMobileLifeSkillInfo(peer,packet);
        if(packet.Opcode==MobileGsLifeSkillJournalContract.Request)return HandleMobileGsLifeSkillJournal(peer,packet);
        if(packet.Opcode is 240 or 241)
        {
            if(_mobileOptions?.EnableNpcDialogueTest==true)return HandleMobileNpcDialogue(peer,packet);
            if(!peer.IsClosing)
            {
                try { Console.WriteLine("NPC RPC request rejected: server test adapter is disabled. Use the bounded equipment cross-map server with --mobile-npc-dialogue-test true (Windows JSON MobileNpcDialogueTest=true). Client configuration alone does not enable the server."); }
                catch(IOException) { } // Console failure must not replace the original close policy.
                catch(ObjectDisposedException) { }
            }
            peer.Close(MobileCloseReason.ProtocolInvalid);
            return true;
        }
        if(MobileFemaleEquipmentEnabled && packet.Opcode is 98 or 100)return HandleMobileFemaleEquipmentExchange(peer,packet);
        if(MobileTumoDemoEnabled&&packet.Opcode is 98 or 100)return HandleMobileTumoEquipment(peer,packet);
        if(MobileEquipmentPreviewEnabled && packet.Opcode is 98 or 100)return HandleMobileEquipmentPreview(peer,packet);
        if(packet.Opcode==3)
        {
            // NEW hybrid-profile permission: source client starts probing at
            // connection, before auth/map. This reveals only server wall time.
            try
            {
                MobileWorldCodec.DecodePing(new(3,packet.Payload));
                SendMobile(peer,MobileWorldCodec.EncodePong(new(_time.GetUtcNow().ToUnixTimeMilliseconds())));
            }
            catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
            return true;
        }
        if(MobileControlInbound(packet.Opcode))return false; // Its one parser is existing strict JSON.
        if(packet.Opcode==SourceOwnerMotionWire.Command)return HandleSourceOwnerMotionPacket(peer,packet);
        if(peer.SourceOwnerMotionAccepted&&packet.Opcode is 47 or 49){peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        if(MobileMovementEnabled&&packet.Opcode is 47 or 49 or 51 or 57)return HandleMobileMetricInput(peer,packet);
        if(packet.Opcode!=45){peer.Close(MobileCloseReason.ProtocolInvalid);return true;} // No alternate parser or unsupported gameplay.
        try
        {
            MobileWorldCodec.DecodeLoadMapFinish(new(45,packet.Payload));
            if(!MobileAuthority(peer)||peer.MobileWorld is not{} selected){peer.Close(MobileCloseReason.ScopeExpired);return true;}
            if(selected.Ready)return true; // NEW bounded duplicate-Ready policy: no republish/no cursor reset.
            int index=Enumerable.Range(1,1799).First(i=>!_peers.Values.Any(p=>p.MobileWorld?.ReceiverIndex==i));
            int receiverLink;
            MobilePlayerSenderLease? readyLease=null;
            if(MobileMetricEnabled)
            {
                var lease=readyLease=selected.PlayerConnection??throw new InvalidOperationException("mobile_player_receiver_unregistered");
                if(!TryValidateMobilePlayerSender(lease,out var receiverPeer,requireReady:false))return true;
                if(!ReferenceEquals(receiverPeer,peer))throw new InvalidOperationException("mobile_player_receiver_identity");
                receiverLink=lease.Link; // source-link domain, never narrow signed64 Peer.Id
            }
            else receiverLink=checked((int)peer.Id); // unchanged legacy idle/static profile
            MobileRegionPlayerMember? playerMember=MobileMetricEnabled?PrepareMobileRegionPlayer(selected,readyLease!):null;
            bool receiverAddedHere=false;
            StableSourceSubject? addedHere=null;
            try
            {
                if(MobileMetricEnabled)
                {
                    var subject=selected.Subject??throw new InvalidOperationException("mobile_ready_subject_missing");
                    if(!selected.Sampler.TryAddSubject(subject))throw new InvalidOperationException("mobile_subject_admission_failed");
                    addedHere=subject; // Only this invocation's successful add is owned.
                    AfterMobileReadySubjectAdmissionForTest?.Invoke();
                    // Cancellation can begin without the Host gate. A valid owner
                    // closing in this interval is not a source-invariant failure.
                    if(!TryValidateMobilePlayerSender(readyLease!,out var readyPeer,requireReady:false))return true;
                    if(!ReferenceEquals(readyPeer,peer))throw new InvalidOperationException("mobile_player_receiver_identity");
                }
                if(!selected.Sampler.TryAttachReceiver(new(index,selected.Runtime?.SourceId??selected.Character,receiverLink,false)))
                    throw new InvalidOperationException("mobile_receiver_attach_failed");
                receiverAddedHere=true;
                if(playerMember is not null){playerMember.Owner.Attach(playerMember);selected.PlayerMember=playerMember;}
                AttachMobileTypedRegion(selected);
                selected.ReceiverIndex=index;selected.Ready=true; // NEW coupled membership commit point.
            }
            finally
            {
                // Compensate only the NEW subject admission before commit. Do not
                // rewind shared cursor/activation or remove a competing receiver.
                // A post-commit send/close retains the normal retirement prefix.
                if(!selected.Ready)
                {
                    try {RetireMobileTypedRegion(selected);if(playerMember is not null)playerMember.Owner.Remove(playerMember); }
                    finally {try {if(receiverAddedHere)selected.Sampler.TryDetachReceiver(index);}
                        finally {if(addedHere is not null)selected.Sampler.TryRemoveSubject(addedHere);}}
                }
            }
            selected.OwnerHpAdmission=_mobileOptions!.EnableOwnerHpAdmission;
            SendMobile(peer,MobileWorldCodec.EncodeEnterMap(new(selected.Hero,selected.Instance,selected.Position,selected.Direction)));
            SendMobile(peer,MobileWorldCodec.EncodeCreateObject(new(selected.Hero,BuildOwnMobileHero(selected)),selected.Hero));
            PublishMobileMedicineShortcut(peer);
            if(peer.SourceOwnerMotionAccepted)
            {
                var ownerScope=BeginSourceOwnerMotion(peer,selected);
                SendSourceOwnerControl(peer,selected,SourceOwnerMotionWire.Scope,SourceOwnerMotionCodec.EncodeScope(ownerScope));
            }
            if(MobileMovementEnabled)SendMobile(peer,MobileWorldCodec.EncodeSpeedSettings(new(selected.SpeedEpoch,selected.AckKey,4)));
            if(MobileTwoPlayersEnabled)PublishReadyRemotePlayers(peer,selected);
            if(!SingleMapPlayerEnabled)BeginSourceWorldRoster(peer,selected);
            // Legacy Creature discovery remains exclusively an accepted source sample event.
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
        return true;
    }
    private bool MobileAuthority(Peer peer)=>peer.MobileBootstrap&&_mobileOptions is not null&&
        !peer.TravelTerminal&&(PortalPublicationAuthority(peer)||!ObserveUnpublishedRecovery()&&AllBusinessSaved)&&HasLiveIdentity(peer)&&
        peer.Character is uint id&&_selected.TryGetValue(id,out var owner)&&owner==peer.Id&&
        _store.State.AdventurePlayers.TryGetValue(id,out var player)&&(MobileCrossMapEnabled?MobileMetricStorePolicy.PortalBinding(_store.State,id):player.Position.Map==MobileMap.SourceGsMapId);
    private bool MobileSelectionSupported(Peer peer,uint id,out string rejection)
    {
        rejection=MobileSelectionAdmission.Unsupported;
        if(!ConfiguredEquipmentSelectionCompatible(peer,id)){rejection="configured_equipment_observer_capability_required";return false;}
        if(!peer.MobileBootstrap)return true;
        if(MobileFemaleProfileEnabled && (!peer.FemaleProfileAccepted||MobileFemaleEquipmentEnabled&&!peer.FemaleEquipmentAccepted||!MobileFemaleProfilePolicy.Eligible(_store.State,id)))return false;
        if((MobileEquipmentPreviewEnabled&&!MobileTumoDemoEnabled)!=_store.State.MobileEquipmentPreviews.ContainsKey(id))return false;
        if(MobileTumoDemoEnabled&&(!peer.TumoDemoAccepted||!MobileTumoDemoPolicy.Eligible(_store.State,id)))return false;
        if(MobileMetricEnabled)
        {
            if(_store.State.MobileTumoWeapons?.GetValueOrDefault(id)?.RootWeaponExtension is not null&&peer.RootWeaponSupplySha256!=MobileRootWeaponSupplyContract.Sha256)
            {rejection="root_weapon_supply_capability_required";return false;}
            if(!RootWeaponSupplySelectionCompatible(peer,id)){rejection="root_weapon_supply_observer_capability_required";return false;}

            if(MobileRootMedicinePolicy.Find(_store.State,id)?.Version==3&&!RootMedicineV3(peer))
            {rejection="root_medicine_v3_required";return false;}
            if(MobileRootMedicinePolicy.Find(_store.State,id)?.Version==2&&!RootMedicineV2(peer))
            {rejection="root_medicine_v2_required";return false;}
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var rootMedicineSaved)&&rootMedicineSaved.RootMedicine is not null&&!peer.BladeRootMedicineAccepted)
            {rejection="root_medicine_capability_required";return false;}
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var basicSaved)&&basicSaved.BasicAttack is not null&&(!MobileCombatBasicAttackEnabled||!peer.CombatBasicAttackAccepted))return false;
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var hpShortcutSaved)&&hpShortcutSaved.HpMedicineShortcut is not null&&
                (!MobileCombatHpMedicineShortcutEnabled||!peer.CombatHpMedicineShortcutAccepted))return false;
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var hpMedicineSaved)&&hpMedicineSaved.HpMedicine is not null&&
                (!MobileCombatHpMedicineEnabled||!peer.CombatHpMedicineAccepted))return false;
            if(MobileCombatDensityChaseEnabled&&!peer.CombatDensityChaseAccepted&&_store.State.MobileMetricRecords.TryGetValue(id,out var densityChaseSaved)&&MobileMetricStorePolicy.MapOf(densityChaseSaved).MobileMapId==8)return false;
            if(MobileCombatChaseEnabled&&!peer.CombatChaseAccepted&&_store.State.MobileMetricRecords.TryGetValue(id,out var chaseSaved)&&MobileMetricStorePolicy.MapOf(chaseSaved).MobileMapId==8)return false;
            if(MobileCombatWanderEnabled&&(!peer.CombatWanderAccepted||MobileCombatDensityWanderEnabled&&!peer.CombatDensityWanderAccepted||MobileCombatFieldWanderEnabled&&!peer.CombatFieldWanderAccepted)&&_store.State.MobileMetricRecords.TryGetValue(id,out var wanderSaved)&&MobileMetricStorePolicy.MapOf(wanderSaved).MobileMapId==8)return false;
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var rootLifeRecord)&&MobileRootEnemyCombatPolicy.IsDead(rootLifeRecord)&&!peer.BladeRootEnemyCombatAccepted)return false;
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var lifeRecord)&&lifeRecord.PlayerDeath is not null&&(!MobileCombatReviveEnabled||!peer.CombatReviveAccepted))return false;
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var growthRecord)&&growthRecord.GrowthPolicy is not null&&(!MobileManualLevelUpEnabled||!peer.ManualLevelUpAccepted))return false;
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var skillRecord)&&skillRecord.PracticeSkill?.SecondLearning is not null&&(!MobileCombatSecondEnabled||!peer.CombatSecondAccepted))return false;
            if(!AllBusinessSaved||!MobileMetricStorePolicy.Eligible(_store.State,id))return false;
            if(MobilePlayerAdmissionRejection(peer,id) is {} admissionRejection)
            {rejection=admissionRejection;return false;}
            if(_store.State.MobileMetricRecords.TryGetValue(id,out var saved))return (MobileCrossMapEnabled?MobileMetricStorePolicy.PortalBinding(_store.State,id):saved.WorldPolicy==MobileMap.WorldPolicy)&&saved.Policy==(MobileRepeatedEnabled?NewMobileRepeatedMetricProfile.PolicyId:NewMobileMetricProfile.PolicyId)&&(MobileCrossMapEnabled?_mobilePortalNavigations![MobileMetricStorePolicy.MapOf(saved).MobileMapId]:_mobileMetricNavigation!).Contains(MobileMetricStorePolicy.Point(saved));
            return (!MobileRepeatedEnabled&&_store.State.MobileRuntimeRecords.ContainsKey(id))||(!_store.State.MobileRuntimeRecords.ContainsKey(id)&&_store.State.AdventurePlayers[id].Position==AdventureInitialPolicy.Spawn);
        }
        if(MobileIdleEnabled)
        {
            if(!AllBusinessSaved||!MobileRuntimePolicy.BaseEligible(_store.State,id)||!_adventureNavigation!.Contains(_store.State.AdventurePlayers[id].Position))return false;
            if(_peers.Values.Any(p=>p!=peer&&p.MobileWorld?.Runtime is{} h&&h.Input.CharacterId!=id.ToString(System.Globalization.CultureInfo.InvariantCulture)))return false;
            return _store.State.MobileRuntimeRecords.ContainsKey(id)||_store.State.AdventurePlayers[id].Position==AdventureInitialPolicy.Spawn;
        }
        // Empty/full-state projection is truthful only for this initial policy;
        // never erase an existing developed character's owned inventory/skills.
        if(!_store.State.AdventurePlayers.TryGetValue(id,out var p)||!_store.State.Gameplay.Actors.TryGetValue(id,out var a))return false;
        return AdventureInitialPolicy.ProfileValid(p)&&p.Position==AdventureInitialPolicy.Spawn&&p.AppearanceId==1011&&p.Gender=="male"&&
            p.Experience==0&&p.Sect==0&&p.Route==0&&p.Hp==100&&p.MaxHp==100&&a.Level==1&&a.Skills.Count==0&&
            p.Inventory.Items.Count==0&&p.Inventory.Equipment.Count==0&&p.Inventory.BagSlots.All(v=>v==0)&&
            p.CombatResources is null&&p.OrdinaryGrowth is null&&p.NoviceHunting is null&&p.OrdinaryCrafting is null&&
            p.OrdinaryProgression is null&&p.OrdinaryStorage is null&&p.HeadgearUse is null&&p.Quest283 is null&&
            p.FactionTravel is null&&p.CityTour is null&&p.StarterTraining is null&&p.StarterTown is null&&AllBusinessSaved;
    }
    private void BeginMobileSelection(Peer peer,uint id,NewMobileRuntimeHandle? preparedRuntime=null)
    {
        if(MobileMetricEnabled&&_mobilePlayerPreparing)throw new InvalidOperationException("mobile_player_preparation_reentry");
        if(MobileMetricEnabled)_mobilePlayerPreparing=true;
        try
        {
        var map=MobileCrossMapEnabled?MobileMetricStorePolicy.MapOf(_store.State.MobileMetricRecords[id]):MobileMap;
        if(MobileCombatDensityChaseEnabled&&map.MobileMapId==8&&!peer.CombatDensityChaseAccepted)throw new InvalidOperationException("mobile_density_chase_map_requires_capability");
        if(MobileCombatChaseEnabled&&map.MobileMapId==8&&!peer.CombatChaseAccepted)throw new InvalidOperationException("mobile_chase_map_requires_capability");
        if(MobileCombatWanderEnabled&&map.MobileMapId==8&&(!peer.CombatWanderAccepted||MobileCombatDensityWanderEnabled&&!peer.CombatDensityWanderAccepted||MobileCombatFieldWanderEnabled&&!peer.CombatFieldWanderAccepted))throw new InvalidOperationException("mobile_wander_map_requires_capability");
        var registryForScope=MobileCrossMapEnabled?_mobilePortalRegistries[map.MobileMapId]:_mobileRegistry;
        var navigationForScope=MobileCrossMapEnabled?_mobilePortalNavigations![map.MobileMapId]:_mobileMetricNavigation;
        var samplerForScope=MobileCrossMapEnabled?_mobileOrdinaryMaps!.Find(map.MobileMapId)!.Sampler:_mobileSampler!;
        if(!MobileAuthority(peer))throw new InvalidOperationException("mobile_selection_authority");
        var p=_store.State.AdventurePlayers[id];var pos=!SingleMapPlayerEnabled&&map.MobileMapId==25?AdventureNavigation.Project(p.Position):new Vec3((float)map.SpawnX,0,(float)map.SpawnZ);
        // NEW finite GUID bridge: existing character ID and source spawn ID occupy
        // their proper distinct mobile type domains. Instance UID1 is explicit
        // fixed-map scope policy, not recovered original server allocation.
        var scope=new MobileSelection(id,ObjGuid.Create(id,11),InstGuid.Create(1,checked((ushort)map.MobileMapId),map.InstanceType),new(pos.X,pos.Y,pos.Z)){NpcDialogueTest=_mobileOptions?.EnableNpcDialogueTest==true,EquipmentPreview=MobileEquipmentPreviewEnabled||MobileFemaleEquipmentEnabled,RemotePlayers=MobileTwoPlayersEnabled,OrdinaryCreatureAttributes=MobileOrdinaryCreatureEnabled&&map.AllowsOrdinaryCreature,OrdinaryEntries=SingleMapPlayerEnabled?Array.Empty<MobileOrdinaryMapEntry>():_mobileOrdinaryMaps?.ForMap(map.MobileMapId).Where(e=>SourceWorldEnabled?e.SourceDisplayOnly&&(e.Creature.SourceFixed is null||peer.SourceFixedAccepted is not null):e.Role==MobileConfiguredSpawnRole.NonCombatNpc||(MobileConfiguredPoolEnabled&&MobileBasicTargetAllowed(peer,e.Subject.SourceNpcId))||(!MobileConfiguredPoolEnabled&&!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,e.Subject.SourceNpcId,true,true))||(peer.TumoDemoAccepted&&MobileTumoDemoEnabled&&TumoTargetAllowed(e.Subject.SourceNpcId))||(peer.CombatPracticeAccepted&&MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,e.Subject.SourceNpcId,peer.CombatDensityAccepted,peer.CombatFieldAccepted))).ToArray()??Array.Empty<MobileOrdinaryMapEntry>(),OrdinaryCreatureMotion=MobileNpcWalkDemoEnabled,Sampler=samplerForScope,Map=map,Registry=registryForScope!,Navigation=navigationForScope!};
        if(MobileRuntimeEnabled)
        {
            var registry=registryForScope??throw new InvalidOperationException("mobile_registry_missing");
            if(SingleMapPlayerEnabled){var point=MobileMetricStorePolicy.Point(_store.State.MobileMetricRecords[id]);if(!SingleMapPlayerSegmentAllowed(point,point))throw new InvalidDataException("single_map_player_entry_occupied_or_invalid");}
            NewMobileRuntimeHandle runtime;
            if(MobileMetricEnabled)
            {
                if(_mobileNextSpeedEpoch==uint.MaxValue)throw new InvalidOperationException("metric_speed_epoch_exhausted");
                scope.SpeedEpoch=preparedRuntime is null?++_mobileNextSpeedEpoch:_mobileNextSpeedEpoch;
                scope.AckKey=BitConverter.ToUInt32(System.Security.Cryptography.RandomNumberGenerator.GetBytes(4)); // Random challenge paired with nonreused epoch.
                var record=_store.EnrollMobileMetric(id,MobileRepeatedEnabled);var point=MobileMetricStorePolicy.Point(record);var facing=MobileMetricStorePolicy.Facing(record);
                var position=MobileMetricStorePolicy.Mirror(point,map);
                scope.Position=MetricWire(point);scope.Direction=MetricWire(facing);
                var input=new NewMobileAdmissionInput(peer.Account!,id.ToString(System.Globalization.CultureInfo.InvariantCulture),p.CharacterGeneration,
                    peer.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),peer.WholeSelectionEpoch,record.Resources.Hp,record.Resources.MaxHp,position.XQ16,position.YQ16);
                runtime=preparedRuntime??(MobileRootEnemyCombatPolicy.IsDead(record)
                    ?registry.PrepareRootEnemyDeadMetric(input,point,facing,scope.SpeedEpoch,record.Resources.ToRuntime())
                    :registry.PrepareMetric(input,point,facing,scope.SpeedEpoch,record.Resources.ToRuntime(),practiceDead:MobilePlayerDeathPolicy.IsDead(record)));
            }
            else
            {
                var record=_store.EnrollMobileRuntime(id);var position=MobileRuntimePolicy.Mirror(record);
                runtime=registry.Prepare(new(peer.Account!,id.ToString(System.Globalization.CultureInfo.InvariantCulture),p.CharacterGeneration,
                    peer.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),peer.WholeSelectionEpoch,checked((int)p.Hp),checked((int)p.MaxHp),position.XQ16,position.YQ16));
            }
            bool loginHistoryCommitted=false;
            try
            {
                if(MobileMetricEnabled)
                {
                    scope.PlayerConnection=RegisterMobilePlayerConnection(peer,scope,runtime);
                    BindMobilePlayerTasks(peer,scope,registry,runtime);
                }
                var subject=new StableSourceSubject(runtime.SourceId,1,()=>
                {
                    if(!ReferenceEquals(peer.MobileWorld,scope)||!MobileAuthority(peer)||!registry.IsLive(runtime))
                        throw new InvalidOperationException("mobile_sample_stale_lifetime");
                    _mobileSampleReads++;_mobileLastSampleFrame=_mobileAcceptedFrames;
                    var state=MobileMetricEnabled?registry.ReadMetricSampleState(runtime):registry.ReadSampleState(runtime);
                    MobileLastSampleCounter18D4=registry.Inspect(runtime).SourceCounter18D4;
                    return state;
                });
                if(MobileMetricEnabled)BeforeMobilePlayerPublishForTest?.Invoke(registry,runtime);
                if(MobileMetricEnabled) loginHistoryCommitted=CommitMobileLoginHistory(peer,scope,registry,runtime);
                registry.Publish(runtime);
                // Metric selection reserves the real root/Player/lease now, but
                // joins the sampler only at Ready. Residual region activation
                // from a former receiver must not tick an unready replacement.
                // Idle retains its existing admission behavior.
                if(!MobileMetricEnabled&&!scope.Sampler.TryAddSubject(subject))throw new InvalidOperationException("mobile_subject_admission_failed");
                scope.Runtime=runtime;scope.Subject=subject;
            }
            catch {if(loginHistoryCommitted)peer.Close();try {RetireMobilePlayerConnection(scope);}finally {if(preparedRuntime is null)registry.Retire(runtime);}throw;}
        }
        peer.MobileWorld=scope;
        if(MobileMetricEnabled)scope.PreCheckerAdmission=InspectMobilePlayerPreCheckerAdmission(scope.Character);
        }
        finally {if(MobileMetricEnabled)_mobilePlayerPreparing=false;}
    }
    private void SendMobileSelectionLoad(Peer peer)
    {
        var scope=peer.MobileWorld!;var pos=scope.Position;
        SendMobile(peer,MobileWorldCodec.EncodeLoadMap(new(scope.Hero,scope.Instance,new(pos.X,pos.Y,pos.Z,0))));
    }
    private void RetireMobileSelection(Peer peer,List<RemoteMotionDelivery>? deferredDepartures=null,bool preserveRuntime=false)
    {
        peer.FixedShopPreview=null;
        peer.MobileWorld?.InitialSnapshots?.Retire();
        if(peer.MobileWorld is{} retiringSource){RetireSourceOwnerMotion(retiringSource);retiringSource.SourceRoster=null;}
        RetireMobileRootEnemyCombat(peer);
        RetireMobileNpcDialogue(peer);
        RetireMobilePortalIntent(peer);
        RetireMobileTumoDemo(peer);
        RetireMobilePractice(peer);
        RetireMobileMedicine(peer);
        RetireRootMedicine(peer);
        RetireMobileRootWeaponSupply(peer);
        RetireMobileIronSpear(peer);
        RetireMobileFemaleEquipment(peer);
        if(peer.MobileWorld is not{} scope)return;
        try {if(MobileTwoPlayersEnabled)PublishRemotePlayerDeparture(scope,deferredDepartures);}
        finally
        {
        try {RetireMobileTypedRegion(scope);if(scope.PlayerMember is{} member){member.Owner.Remove(member);scope.PlayerMember=null;}}
        finally
        {
        try {RetireMobilePlayerConnection(scope);}
        finally {if(scope.Runtime is{} runtime){if(!preserveRuntime)scope.Registry.Retire(runtime);scope.Runtime=null;}}
        if(scope.Subject is{} subject)scope.Sampler.TryRemoveSubject(subject);
        if(scope.ReceiverIndex!=0)scope.Sampler.TryDetachReceiver(scope.ReceiverIndex);
        // Leaving receiver must not remove the shared static creature from any
        // other observer. Client retires its own scope on leave/reconnect.
        peer.MobileWorld=null;
        }
        }
    }
    private HeroCreateBody BuildMobileHero(MobileSelection scope)
    {
        var projection=_mobileOptions!.Projection;var player=_store.State.AdventurePlayers[scope.Character];
        var actor=_store.State.Gameplay.Actors[scope.Character];
        var body=new HeroCreateBody
        {
            Locatable=new(){InstanceGuidConsumedDiscarded=scope.Instance,Position=scope.Position,Direction=scope.Direction,ModelId=projection.HeroModelId},
            Unit=new(){CharPrototypeId=projection.HeroPrototypeId,IsDead=player.Hp<=0},
            Player=new(){Name=_store.State.Characters[scope.Character].Name,CreateConfigId=MobileFemaleProfileEnabled?player.AppearanceId:projection.HeroCreateConfigId},
            Hero=new(){Inventory=new(){BagCapacity=checked((uint)(player.Inventory.Width*player.Inventory.Height))}}
        };
        if(MobileTwoPlayersEnabled){body.Values32[9]=BitConverter.SingleToInt32Bits((float)MetricAction.Speed);body.Values32[10]=0;} // Explicit NEW metric4 / instant-facing presentation contract.
        body.Values32[4]=actor.Level; // jian2Code Unit.Level.
        // HeroModel0 is the source-defined PlayerController equipment assembly sentinel.
        body.Values64[3]=player.Hp;body.Values64[4]=player.MaxHp;body.Values64[22]=player.Experience;
        // Remaining arrays/empty nested containers are declared NEW restricted
        // bootstrap defaults, not an assertion of complete original player state.
        if(MobileEquipmentPreviewEnabled&&!MobileTumoDemoEnabled)
        {
            body.Player.VisibleEquipment=MobileIronSpearPolicy.Equipped(_store.State,scope.Character);
            body.Hero.Inventory.Equipment=MobileIronSpearPolicy.Equipped(_store.State,scope.Character);
            body.Hero.Inventory.Bag=MobileIronSpearPolicy.Bag(_store.State,scope.Character);
        }
        if(MobileTumoDemoEnabled)
        {
            body.Player.VisibleEquipment=MobileTumoEquipmentPolicy.Equipped(_store.State,scope.Character);
            body.Hero.Inventory.Equipment=MobileTumoEquipmentPolicy.Equipped(_store.State,scope.Character);
            body.Hero.Inventory.Bag=MobileTumoEquipmentPolicy.Bag(_store.State,scope.Character);
        }
        if(MobileFemaleEquipmentEnabled)
        {
            body.Player.VisibleEquipment=MobileFemaleEquipmentPolicy.Equipped(_store.State,scope.Character);
            body.Hero.Inventory.Equipment=MobileFemaleEquipmentPolicy.Equipped(_store.State,scope.Character);
            body.Hero.Inventory.Bag=MobileFemaleEquipmentPolicy.Bag(_store.State,scope.Character);
        }
        return body;
    }
    private CreatureCreateBody BuildMobileCreature(MobileSelection scope)
    {
        var p=_mobileOptions!.Projection;
        var body=new CreatureCreateBody
        {
            Locatable=new(){InstanceGuidConsumedDiscarded=scope.Instance,Position=p.CreaturePosition,Direction=p.CreatureDirection,ModelId=p.CreatureModelId},
            Unit=new(){CharPrototypeId=p.CreaturePrototypeId},
            Creature=new(){SpawnId=p.CreatureSpawnId,NameOverride=p.CreatureName}
            // No absolute HP is invented from the source's lossy HP byte.
        };
        body.Values32[4]=p.CreatureLevel;return body;
    }
    private void PublishMobileSample(StableCurrentRegionSampler sampler,ObjectSampleForRecipient sample)
    {
        _mobileSamples++;
        if(MobileTwoPlayersEnabled&&PublishRemotePlayerSample(sampler,sample))return;
        if(PublishSourceWorldSample(sampler,sample))return;

        var entry=_mobileOrdinaryMaps?.FindSource(sample.SourceNpcId);
        if(_mobileOrdinaryMaps is not null&&entry is null)return;
        var creature=entry?.Creature??_mobileOrdinaryCreature;var regionOwner=entry?.RegionOwner??_mobileOrdinaryRegionOwner;
        if((MobileOrdinaryCreatureEnabled?creature is not{Live:true}:_mobileStaticRetired)||
            sample.SourceNpcId!=(entry?.Subject.SourceNpcId??_mobileOptions!.Projection.CreatureSpawnId))return;
        var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==sample.RecipientPlayerIndex&&ReferenceEquals(p.MobileWorld.Sampler,sampler));
        if(peer is null||!MobileAuthority(peer)||peer.MobileWorld is not{Ready:true} scope||(scope.CreatureKnown&&!MobileOrdinaryCreatureEnabled))return;
        if(entry is not null&&(!scope.OrdinaryEntries.Any(e=>ReferenceEquals(e,entry))||scope.Instance!=entry.Instance))return;
        if(MobileMetricEnabled)
        {
            var lease=scope.PlayerConnection;
            if(lease is null||lease.Link!=sample.RecipientLink)return;
            BeforeMobilePlayerSampleValidationForTest?.Invoke();
            if(!TryValidateMobilePlayerSender(lease,out var samplePeer)||!ReferenceEquals(samplePeer,peer))return;
        }
        else if(peer.Id!=sample.RecipientLink)return; // unchanged legacy link domain
        if(scope.Knows(sample.SourceNpcId,creature?.CreationIdentity??scope))
        {
            // Source opportunity: 6ce986 -> 64a1ae -> 6d1478, before NPC update.
            // NEW PC/mobile payload bridge: absolute stored HP, never an inverse
            // of the lossy PC percent. Known-object filtering is Host safety,
            // not a recovered GS known-set or Player-checker dirty mechanism.
            var current=creature!.Capture();
            if(!current.Live||!ReferenceEquals(current.RegionOwner,regionOwner)||current.Instance!=scope.Instance)return;
            var update=AttributeCodec.CreateMasked(85,current.Guid,ObjectPropertyType.Creature,
                [new(3,checked((ulong)current.ResourceState.Hp)),new(4,checked((ulong)current.ResourceState.MaxHp))]);
            SendMobile(peer,AttributeCodec.Encode(update));
            PublishMobileOrdinaryPathSample(peer,scope,current);
            return;
        }
        CreatureCreateBody body;
        if(MobileOrdinaryCreatureEnabled && (MobileMap.AllowsOrdinaryCreature||MobileCrossMapEnabled))
        {
            if(!creature!.TryBuildCreate(regionOwner!,scope.Instance,out var current,out _))
            {peer.Close();return;} // finite wire-domain refusal, not a whole-server timer fault
            body=current!;
        }
        else body=BuildMobileCreature(scope);
        SendMobile(peer,MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(sample.SourceNpcId,10),body),scope.Hero));
        scope.MarkKnown(sample.SourceNpcId,creature?.CreationIdentity??scope);
        if(MobileConfiguredPoolEnabled&&creature?.Role==MobileConfiguredSpawnRole.CombatMonster){if(peer.CombatBasicAttackAccepted)PracticeChanged(peer);if(RegisteredTargetsEnabled&&peer.RegisteredTargetsAccepted)PublishMobileTumoState(peer);}
        // NEW opt-in gameplay intent, queued once on the actual root FIFO. The
        // following accepted NPC update owns dispatch and the 215 source event.
        if(MobileNpcWalkDemoEnabled)_mobileOrdinaryCreature!.QueueWalkDemoAfterDiscovery();
    }
    private static void SendMobile(Peer peer,MobilePacket packet)
    {
        if(!peer.MobileBootstrap)throw new InvalidOperationException("mobile_outbound_profile_mismatch");
        // No request replay capture. World frames retain exact-ticket/selection
        // authorization; native4 is explicitly connection-only for mobile peers.
        peer.Enqueue(FrameCodec.Encode(packet.Opcode,packet.Payload));
    }
    // NEW explicit authoritative fixture-retirement boundary, not an emulated
    // source expiry/removal producer. It does not mutate the immutable main chain.
    internal void RetireMobileBootstrapObject()
    {
        lock(_gate)
        {
            if(_mobileOptions is null)return;
            if(MobileOrdinaryCreatureEnabled)
            {
                if(_mobileOrdinaryCreature is not{Live:true} creature)return;
                creature.Retire();
                if(_mobileOrdinarySubject is{} subject)(_mobileOrdinaryMaps?.Find(25)?.Sampler??_mobileSampler!).TryRemoveSubject(subject);
                foreach(var peer in _peers.Values)
                    if(MobileAuthority(peer)&&peer.MobileWorld is{Ready:true,PlayerConnection:{} lease} current&&current.Instance.MapId==25&&current.Knows(creature.Guid.Uid,creature.CreationIdentity)&&
                        TryValidateMobilePlayerSender(lease,out var recipient)&&ReferenceEquals(recipient,peer))
                    {SendMobile(peer,MobileWorldCodec.EncodeRemoveObject(creature.Guid));current.Forget(creature.Guid.Uid);}
                return;
            }
            if(_mobileStaticRetired)return;
            _mobileStaticRetired=true;
            foreach(var peer in _peers.Values)
                if(MobileAuthority(peer)&&peer.MobileWorld is{CreatureKnown:true} scope)
                {SendMobile(peer,MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(_mobileOptions.Projection.CreatureSpawnId,10)));scope.Forget(_mobileOptions.Projection.CreatureSpawnId);}
        }
    }
    internal OrdinaryNpcInspection InspectOrdinaryNpcRuntime()
    {lock(_gate)return (_mobileOrdinaryCreature??throw new InvalidOperationException("ordinary_creature_profile_required")).InspectRuntime();}
    internal New_CanonicalCreatureState.Snapshot CaptureOrdinaryCreature(uint mapId,uint sourceId=0)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            return ((sourceId==0?_mobileOrdinaryMaps?.Find(mapId):_mobileOrdinaryMaps?.Find(mapId,sourceId))?.Creature??throw new InvalidOperationException("ordinary_map_not_configured")).Capture();
        }
    }
    internal New_CanonicalCreatureState.Snapshot CaptureOrdinaryCreature()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            return (_mobileOrdinaryCreature??throw new InvalidOperationException("ordinary_creature_profile_required")).Capture();
        }
    }
    internal void SetOrdinaryCreatureHealth(object creation,long expectedRevision,long hp,long maxHp)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            (_mobileOrdinaryCreature??throw new InvalidOperationException("ordinary_creature_profile_required")).SetHealth(creation,expectedRevision,hp,maxHp);
            // No send or sample-loop call: the current known receiver remains
            // known. Only a later qualified source sample can publish its current
            // HP values; mutation/revision alone never starts a send or visit.
        }
    }
    internal (long Accepted,long Rejected,long Samples,long NpcUpdates,int Cursor,int Receivers,bool LegacyTickerActive) MobileBootstrapDiagnostics
    { get{lock(_gate)return(_mobileAcceptedFrames,_mobileRejectedPolls,_mobileSamples,_mobileNpcUpdates,_mobileSampler?.SharedCursor??0,_mobileSampler?.LinkedReceiverCount??0,_lifecycleTick is not null);} }
}



