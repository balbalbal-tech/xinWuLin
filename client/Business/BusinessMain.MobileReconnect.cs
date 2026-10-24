using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly NewMobileReconnectState _mobileReconnect = new();
    private static long MobileReconnectNow => System.Environment.TickCount64;
    private MobileBootstrapClient CreateMobileClient() => new(requireGodotPresentation: true,
        enableOnePath: _mobileOnePathEnabled, enableRepeatedPath: _mobileRepeatedEnabled, enableNativeClock: true,
        enableOwnerHpAdmission: _mobileOwnerHpFixtureEnabled, enableOrdinaryCreature: _mobileOrdinaryCreatureEnabled,
        enableCrossMap: _mobileCrossMapEnabled, enableNpcWalk: _mobileNpcWalkEnabled, enableTwoPlayer: _mobileTwoPlayerEnabled,
        enableTwoPlayerCrossMap: _mobileTwoPlayerCrossMapEnabled, enableEquipmentPreview: _mobileEquipmentPreviewEnabled,
        enableEquipmentCrossMap: _mobileEquipmentCrossMapEnabled, enableNpcDialogue: _mobileNpcDialogueEnabled,
        enableTaskValueNotifications: _mobileTaskValueNotificationsEnabled, enableManualLevelUp: _mobileManualLevelUpEnabled, enableStarter261: _mobileStarter261Enabled, enableCombatPractice: _mobileCombatPracticeEnabled, enableCombatDensity: _mobileCombatDensityEnabled, enableCombatSecond: _mobileCombatSecondEnabled, enableCombatField: _mobileCombatFieldEnabled, enableCombatRetaliation: _mobileCombatRetaliationEnabled, enableCombatRevive: _mobileCombatReviveEnabled, enableCombatRemoteLife: _mobileCombatRemoteLifeEnabled, enableCombatFuhu: _mobileCombatFuhuEnabled, enableCombatFuhuTiming: _mobileCombatFuhuTimingEnabled, enableCombatLuohanTiming: _mobileCombatLuohanTimingEnabled, enableCombatLuohanStop: _mobileCombatLuohanStopEnabled, enableCombatJiayeStop: _mobileCombatJiayeStopEnabled, enableCombatFuhuStop: _mobileCombatFuhuStopEnabled, enableCombatJiayeTiming: _mobileCombatJiayeTimingEnabled, enableCombatBasicAttack: _mobileCombatBasicAttackEnabled, enableGsNpcHealthV2: _mobileGsNpcHealthV2Enabled, enableCombatWenshu: _mobileCombatWenshuEnabled, enableCombatWeituo: _mobileCombatWeituoEnabled, enableCombatDaxumi: _mobileCombatDaxumiEnabled, enableCombatMedicine: _mobileCombatMedicineEnabled, enableCombatWander: _mobileCombatWanderEnabled, enableCombatMedicineShortcut: _mobileCombatMedicineShortcutEnabled, enableCombatDensityWander: _mobileCombatDensityWanderEnabled, enableCombatHpMedicine: _mobileCombatHpMedicineEnabled, enableCombatChase: _mobileCombatChaseEnabled, enableCombatFieldWander: _mobileCombatFieldWanderEnabled, enableCombatHpMedicineShortcut: _mobileCombatHpMedicineShortcutEnabled, enableCombatDensityChase: _mobileCombatDensityChaseEnabled, enableIronSpear: _mobileIronSpearEnabled, enableWeaponInstance: _mobileWeaponInstanceEnabled, enableEquipmentCombat: _mobileEquipmentCombatEnabled, enableRemoteCombatPreview: _mobileRemoteCombatPreviewEnabled, enableRemoteCombatJiayePreview: _mobileRemoteCombatJiayePreviewEnabled, enableRemoteCombatFuhuPreview: _mobileRemoteCombatFuhuPreviewEnabled, enableWeaponSupply: _mobileWeaponSupplyEnabled, enableMultiCornerPath: _mobileMultiCornerPathEnabled, femaleProfile: _mobileFemaleProfileEnabled, femaleEquipment: _mobileFemaleEquipmentEnabled, femaleTwoPlayer: _mobileFemaleTwoPlayerEnabled, enableBladeActionDemo: _mobileBladeActionDemoEnabled, enableBladeRootCombat: _mobileBladeRootCombatEnabled, enableBladeRootField: _mobileBladeRootFieldEnabled, enableBladeRootEndurance: _mobileBladeRootEnduranceEnabled, taskFlowVersion: _mobileTaskFlowVersion, enableRegisteredSkillTargets: _mobileRegisteredSkillTargetsEnabled, sourceWorldConfiguration: _mobileSourceWorldConfiguration, sourceFixedConfiguration: _mobileSourceFixedConfiguration, fixedShopPreviewConfiguration: _mobileFixedShopPreviewConfiguration, fixedTextPreviewConfiguration: _mobileFixedTextPreviewConfiguration, fixedTaskAdapter: _mobileFixedTaskAdapter){EnableConfiguredWeaponCombat=_configuredEquipmentCombatLaunchEnabled};

    private bool TryMobileReconnect(MobileBootstrapClient owner)
    {
        if (_mobileExiting || _logoutPending || _leaving || !ReferenceEquals(owner, _mobile)) return false;
        if (!NewMobileReconnectState.Recoverable(owner.Failure)) return false;
        if (_mobileReconnect.Active) { FailMobileReconnect(); return true; }
        if (!_mobileReconnect.Begin(MobileReconnectNow, owner.Failure)) return false;
        owner.ObserveSourceReconnect(connected: false);
        MobileRetireConnection(preserveReconnect: true);
        _ui.ShowMobileReconnect(failed: false); return true;
    }
    private void RetryMobileReconnect()
    {
        if (_mobileExiting || !_mobileReconnect.Retry(MobileReconnectNow)) return;
        _ui.ShowMobileReconnect(failed: false);
    }
    private void ProcessMobileReconnect()
    {
        if (_mobileExiting) return;
        if (_mobileReconnect.Expired(MobileReconnectNow)) { FailMobileReconnect(); return; }
        if (_mobileReconnect.StartDue(MobileReconnectNow)) StartMobileReconnect();
    }
    private async void StartMobileReconnect()
    {
        var owner = CreateMobileClient(); _mobile = owner; _connection = owner.Connection;
        _authPending = _mobileConnecting = true;
        long generation = _connectionGeneration;
        bool connected = await owner.ConnectAsync("127.0.0.1", _port);
        if (_mobileExiting || !ReferenceEquals(owner, _mobile) || generation != _connectionGeneration) return;
        _mobileConnecting = false;
        if (!connected || _mobileReconnect.Expired(MobileReconnectNow)) { FailMobileReconnect(); return; }
        owner.ObserveSourceReconnect(connected: true);
        // Existing NEW control ticket only; never substitute an original GS or map token.
        _mobileAuthIntent = MobileSend(Op.AuthResume, new ResumeRequest { Token = _mobileReconnect.TicketForAuthentication });
    }
    private void FailMobileReconnect()
    {
        _mobileReconnect.Failed();
        MobileRetireConnection(preserveReconnect: true);
        if (!_mobileExiting) _ui.ShowMobileReconnect(failed: true);
    }
    private bool HandleMobileResumeAuth(AuthResult auth)
    {
        if (_mobileReconnect.Current != NewMobileReconnectState.Stage.Authenticating) return false;
        if (!auth.Success) { MobileConnectionLost("会话恢复未获服务器确认，请重新登录"); return true; }
        uint previous = _mobileReconnect.CharacterId;
        if (!_mobileReconnect.AcceptAuthentication(auth.Username, auth.Token,
                previous == 0 || auth.Characters.Any(c => c.Id == previous)))
        { MobileConnectionLost("恢复账号或角色与原会话不符，请重新登录"); return true; }
        _authenticated = true; _mobileAccount = auth.Username;
        _ui.BeginAdventureAccount(); _ui.CloseMobileReconnect();
        if (previous == 0)
        { _ui.ShowCharacters(auth.Characters, _mobileAccount); MobileRequestCatalog(); return true; }
        _mobileSelectingCharacter = previous;
        _mobileSelectIntent = MobileSend(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = previous });
        _ui.SetBusinessBusy(_mobileSelectIntent is not null);
        return true;
    }
}
