using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // This is a fully validated value, not a partially published authentication.
    // Preflight must not mutate capabilities, retire scope, or publish a reply.
    private sealed record ClientAuthenticationDecision(AuthResult Reply,
        TumoAuthenticationDecision Tumo, RootMedicineAuthenticationDecision Medicine,
        TaskFlowAuthenticationDecision TaskFlow, MobileNpcHealthDomainV2? NpcHealth,
        bool ConfiguredEquipment, bool RootWeapon, bool Chanyuan,ConfiguredCombatDecision ConfiguredCombat,string? SkillCostIdentity);

    private ClientAuthenticationDecision PreflightAuthentication(AuthResult auth)
    {
        if(auth.CombatMedicineShortcutAccepted!=EnableCombatMedicineShortcut)throw new InvalidDataException("mobile_medicine_shortcut_not_accepted");
        if(auth.CombatHpMedicineShortcutAccepted!=EnableCombatHpMedicineShortcut)throw new InvalidDataException("mobile_hp_medicine_shortcut_not_accepted");
        if(auth.CombatWanderAccepted!=EnableCombatWander)throw new InvalidDataException("mobile_combat_wander_not_accepted");
        if(auth.CombatDensityWanderAccepted!=EnableCombatDensityWander)throw new InvalidDataException("mobile_combat_density_wander_not_accepted");
        if(auth.CombatFieldWanderAccepted!=EnableCombatFieldWander)throw new InvalidDataException("mobile_combat_field_wander_not_accepted");
        if(auth.CombatChaseAccepted!=EnableCombatChase)throw new InvalidDataException("mobile_combat_chase_not_accepted");
        if(auth.CombatDensityChaseAccepted!=EnableCombatDensityChase)throw new InvalidDataException("mobile_combat_density_chase_not_accepted");
        if(auth.CombatMedicineAccepted!=EnableCombatMedicine)throw new InvalidDataException("mobile_medicine_capability_not_accepted");
        if(auth.CombatHpMedicineAccepted!=EnableCombatHpMedicine)throw new InvalidDataException("mobile_hp_medicine_capability_not_accepted");
        if(auth.CombatPracticeAccepted!=EnableCombatPractice)throw new InvalidDataException("mobile_combat_capability_not_accepted");
        if(auth.CombatDensityAccepted!=EnableCombatDensity)throw new InvalidDataException("mobile_combat_density_capability_not_accepted");
        if(auth.CombatSecondAccepted!=EnableCombatSecond)throw new InvalidDataException("mobile_combat_second_capability_not_accepted");
        if(auth.CombatFuhuAccepted!=EnableCombatFuhu)throw new InvalidDataException("mobile_combat_fuhu_capability_not_accepted");
        if(auth.CombatFuhuTimingAccepted!=EnableCombatFuhuTiming)throw new InvalidDataException("mobile_combat_fuhu_timing_capability_not_accepted");
        if(auth.CombatLuohanTimingAccepted!=EnableCombatLuohanTiming)throw new InvalidDataException("mobile_combat_luohan_timing_capability_not_accepted");
        if(auth.MultiCornerPathAccepted!=EnableMultiCornerPath)throw new InvalidDataException("mobile_multicorner_path_capability_not_accepted");
        if(auth.CombatLuohanStopAccepted!=EnableCombatLuohanStop)throw new InvalidDataException("mobile_combat_luohan_stop_capability_not_accepted");
        if(auth.CombatJiayeStopAccepted!=EnableCombatJiayeStop)throw new InvalidDataException("mobile_combat_jiaye_stop_capability_not_accepted");
        if(auth.CombatFuhuStopAccepted!=EnableCombatFuhuStop)throw new InvalidDataException("mobile_combat_fuhu_stop_capability_not_accepted");
        if(auth.CombatJiayeTimingAccepted!=EnableCombatJiayeTiming)throw new InvalidDataException("mobile_combat_jiaye_timing_capability_not_accepted");
        if(auth.CombatBasicAttackAccepted!=EnableCombatBasicAttack)throw new InvalidDataException("mobile_combat_basic_attack_capability_not_accepted");
        if(auth.CombatWenshuAccepted!=EnableCombatWenshu)throw new InvalidDataException("mobile_combat_wenshu_capability_not_accepted");
        if(auth.CombatWeituoAccepted!=EnableCombatWeituo)throw new InvalidDataException("mobile_combat_weituo_capability_not_accepted");
        if(auth.CombatDaxumiAccepted!=EnableCombatDaxumi)throw new InvalidDataException("mobile_combat_daxumi_capability_not_accepted");
        if(auth.IronSpearAccepted!=EnableIronSpear)throw new InvalidDataException("mobile_iron_spear_capability_not_accepted");
        if(auth.WeaponSupplyAcceptedVersion!=(EnableWeaponSupply?MobileWeaponSupplyCatalog.Version:0))throw new InvalidDataException("mobile_weapon_supply_capability_not_accepted");
        if(auth.WeaponInstanceAccepted!=EnableWeaponInstance)throw new InvalidDataException("mobile_weapon_instance_capability_not_accepted");
        if(auth.RemoteCombatPreviewAccepted!=EnableRemoteCombatPreview)throw new InvalidDataException("mobile_remote_combat_preview_capability_not_accepted");
        if(auth.RemoteCombatJiayePreviewAccepted!=EnableRemoteCombatJiayePreview)throw new InvalidDataException("mobile_remote_combat_jiaye_preview_capability_not_accepted");
        if(auth.RemoteCombatFuhuPreviewAccepted!=EnableRemoteCombatFuhuPreview)throw new InvalidDataException("mobile_remote_combat_fuhu_preview_capability_not_accepted");
        if(auth.EquipmentCombatAccepted!=EnableEquipmentCombat)throw new InvalidDataException("mobile_equipment_combat_capability_not_accepted");
        if(auth.CombatFieldAccepted!=EnableCombatField)throw new InvalidDataException("mobile_combat_field_capability_not_accepted");
        if(auth.CombatRetaliationAccepted!=EnableCombatRetaliation)throw new InvalidDataException("mobile_combat_retaliation_capability_not_accepted");
        if(auth.CombatReviveAccepted!=EnableCombatRevive)throw new InvalidDataException("mobile_combat_revive_capability_not_accepted");
        if(auth.CombatRemoteLifeAccepted!=EnableCombatRemoteLife)throw new InvalidDataException("mobile_combat_remote_life_capability_not_accepted");
        if(auth.Starter261Accepted!=EnableStarter261)
        throw new InvalidDataException("mobile_starter261_capability_unsupported");
        if(auth.ManualLevelUpAccepted != EnableManualLevelUp)
        throw new InvalidDataException("mobile_manual_level_capability_unsupported");
        if (auth.TaskValueNotificationsAccepted != EnableTaskValueNotifications)
        throw new InvalidDataException("mobile_task_notification_capability_unsupported");
        if(!MobileSkillCostDomains.MatchesAuthentication(BladeRootMode,auth.PlayerRootCatalogVersion,auth.SkillCostConfigurationSha256))throw new InvalidDataException("skill_cost_authentication_identity");
        var tumo = PreflightTumoAuthentication(auth);
        var medicine = PreflightRootMedicineAuthentication(auth);
        var npcHealth = ValidateGsNpcHealthAcceptance(auth);
        var taskFlow = PreflightTaskFlowAuthentication(auth);
        if(auth.RootWeaponSupplySha256 is not null&&(!BladeRootMode||auth.RootWeaponSupplySha256!=MobileRootWeaponSupplyContract.Sha256))throw new InvalidDataException("root_weapon_supply_auth_reply");
        bool rootWeapon=BladeRootMode&&auth.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256;
        bool advertised=auth.ChanyuanPolicyId is not null||auth.ChanyuanVersion!=0||auth.ChanyuanSha256 is not null;
        bool exact=MobileChanyuanLearningContract.Capability(auth.ChanyuanPolicyId,auth.ChanyuanVersion,auth.ChanyuanSha256);
        if(advertised&&(!exact||!BladeRootMode||!EnableChanyuanRecovery))throw new InvalidDataException("chanyuan_auth_reply");
        bool chanyuan=exact&&BladeRootMode&&EnableChanyuanRecovery;
        if(auth.FemaleProfileAccepted!=FemaleProfile)throw new InvalidDataException("mobile_female_profile_capability_not_accepted");
        if(auth.FemaleEquipmentAccepted!=EnableFemaleEquipment)throw new InvalidDataException("mobile_female_equipment_capability_not_accepted");
        // Keep a late domain validation to exercise failure after every earlier decision.
        var equipment = PreflightConfiguredEquipmentAuthentication(auth);
        var configuredCombat=PreflightConfiguredCombatAuthentication(auth);
        return new(auth, tumo, medicine, taskFlow, npcHealth, equipment, rootWeapon, chanyuan,configuredCombat,auth.SkillCostConfigurationSha256);
    }

    // Only assignments: all possible feature rejection belongs to PreflightAuthentication.
    private void CommitAuthentication(ClientAuthenticationDecision decision)
    {
        var auth = decision.Reply;
        _acceptedSkillCostIdentity=decision.SkillCostIdentity;
        _medicineShortcutAccepted=auth.CombatMedicineShortcutAccepted;
        _hpMedicineShortcutAccepted=auth.CombatHpMedicineShortcutAccepted;
        _combatWanderAccepted=auth.CombatWanderAccepted;
        _combatDensityWanderAccepted=auth.CombatDensityWanderAccepted;
        _combatFieldWanderAccepted=auth.CombatFieldWanderAccepted;
        _combatChaseAccepted=auth.CombatChaseAccepted;
        _combatDensityChaseAccepted=auth.CombatDensityChaseAccepted;
        _medicineAccepted=auth.CombatMedicineAccepted;
        _hpMedicineAccepted=auth.CombatHpMedicineAccepted;
        _combatPracticeAccepted=auth.CombatPracticeAccepted;
        _combatDensityAccepted=auth.CombatDensityAccepted;
        _combatSecondAccepted=auth.CombatSecondAccepted;
        _combatFuhuAccepted=auth.CombatFuhuAccepted;
        _combatFuhuTimingAccepted=auth.CombatFuhuTimingAccepted;
        _combatLuohanTimingAccepted=auth.CombatLuohanTimingAccepted;
        _multiCornerPathAccepted=auth.MultiCornerPathAccepted;
        _combatLuohanStopAccepted=auth.CombatLuohanStopAccepted;
        _combatJiayeStopAccepted=auth.CombatJiayeStopAccepted;
        _combatFuhuStopAccepted=auth.CombatFuhuStopAccepted;
        _combatJiayeTimingAccepted=auth.CombatJiayeTimingAccepted;
        _combatBasicAttackAccepted=auth.CombatBasicAttackAccepted;
        _combatWenshuAccepted=auth.CombatWenshuAccepted;
        _combatWeituoAccepted=auth.CombatWeituoAccepted;
        _combatDaxumiAccepted=auth.CombatDaxumiAccepted;
        _ironSpearAccepted=auth.IronSpearAccepted;
        _weaponSupplyAcceptedVersion=auth.WeaponSupplyAcceptedVersion;
        _remoteCombatPreviewAccepted=auth.RemoteCombatPreviewAccepted;
        _remoteCombatJiayePreviewAccepted=auth.RemoteCombatJiayePreviewAccepted;
        _remoteCombatFuhuPreviewAccepted=auth.RemoteCombatFuhuPreviewAccepted;
        _combatFieldAccepted=auth.CombatFieldAccepted;
        _combatRetaliationAccepted=auth.CombatRetaliationAccepted;
        _combatReviveAccepted=auth.CombatReviveAccepted;
        _combatRemoteLifeAccepted=auth.CombatRemoteLifeAccepted;
        _manualLevelUpAccepted=auth.ManualLevelUpAccepted;
        _starter261Accepted=auth.Starter261Accepted;
        _femaleProfileAccepted = auth.FemaleProfileAccepted;
        _femaleEquipmentAccepted = auth.FemaleEquipmentAccepted;
        _rootWeaponSupplyAccepted = decision.RootWeapon;
        _chanyuanAccepted = decision.Chanyuan;
        CommitTumoAuthentication(decision.Tumo);
        CommitRootMedicineAuthentication(decision.Medicine);
        CommitTaskFlowAuthentication(decision.TaskFlow);
        CommitConfiguredEquipmentAuthentication(decision.ConfiguredEquipment);
        CommitConfiguredCombatAuthentication(decision.ConfiguredCombat);
        _gsNpcHealthDomain = decision.NpcHealth;
    }

    // Authentication lifetime is distinct from world/map lifetime. Never call
    // this from RetireScope: selecting and portal travel retain negotiation.
    private void ResetAuthenticationCapabilities()
    {
        _medicineShortcutAccepted = false;
        _hpMedicineShortcutAccepted = false;
        _combatWanderAccepted = false;
        _combatDensityWanderAccepted = false;
        _combatFieldWanderAccepted = false;
        _combatChaseAccepted = false;
        _combatDensityChaseAccepted = false;
        _medicineAccepted = false;
        _hpMedicineAccepted = false;
        _combatPracticeAccepted = false;
        _combatDensityAccepted = false;
        _combatSecondAccepted = false;
        _combatFuhuAccepted = false;
        _combatFuhuTimingAccepted = false;
        _combatLuohanTimingAccepted = false;
        _multiCornerPathAccepted = false;
        _combatLuohanStopAccepted = false;
        _combatJiayeStopAccepted = false;
        _combatFuhuStopAccepted = false;
        _combatJiayeTimingAccepted = false;
        _combatBasicAttackAccepted = false;
        _combatWenshuAccepted = false;
        _combatWeituoAccepted = false;
        _combatDaxumiAccepted = false;
        _ironSpearAccepted = false;
        _weaponSupplyAcceptedVersion = 0;
        _remoteCombatPreviewAccepted = false;
        _remoteCombatJiayePreviewAccepted = false;
        _remoteCombatFuhuPreviewAccepted = false;
        _combatFieldAccepted = false;
        _combatRetaliationAccepted = false;
        _combatReviveAccepted = false;
        _combatRemoteLifeAccepted = false;
        _manualLevelUpAccepted = false;
        _starter261Accepted = false;
        _femaleProfileAccepted = false;
        _femaleEquipmentAccepted = false;
        _rootWeaponSupplyAccepted = false;
        _chanyuanAccepted = false;
        _rootMedicineAccepted = false;
        _configuredEquipmentAccepted = false;
        ClearConfiguredCombatAuthentication();
        _wuxiangObserverAccepted = false;
        _bladeRootStaffBasicAttackAccepted = false;
        _bladeRootGloveBasicAttackAccepted = false;
        _bladeRootBladeBasicAttackAccepted = false;
        _bladeRootBasicAttackAccepted = false;
        _bladeRootEnemyChaseAccepted = false;
        _bladeRootEnemyCombatAccepted = false;
        _bladeObserverAccepted = false;
        _bladeObserverGloveGroupAccepted = false;
        _bladeObserverCompleteAccepted = false;
        _bladeRootEnduranceCampAccepted = false;
        _acceptedRootCatalogVersion = 0;
        _acceptedSkillCostIdentity = null;
        _registeredTargetHealth=null;
        _tumoDemoAccepted = false;
        _bladeRootCombatAccepted = false;
        _bladeRootFieldAccepted = false;
        _bladeRootEnduranceAccepted = false;
        _rootMedicineVersion = 1;
        _taskFlowIdentity = null;
        _taskFlowDomain = null;
        _gsNpcHealthDomain = null;
        _configuredEquipmentView = null;
        RetireTaskNotificationAuthentication();
        _taskNotificationConnection = -1;
        _taskNotificationAuthentication = -1;
    }
}
