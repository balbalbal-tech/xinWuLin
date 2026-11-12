namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private bool AdmitCombatSkill(int skillId)=>skillId==35||!EnableEquipmentCombat&&(skillId==36&&CanUseCombatSecond||skillId==46&&CanUseCombatFuhu||skillId==39&&CanUseCombatWenshu||skillId==38&&CanUseCombatWeituo||skillId==41&&CanUseCombatDaxumi);
    private bool OwnsCombatSkill(int skillId)=>CanMutateLivingHero&&AdmitCombatSkill(skillId)&&_combatLesson?.Learned.Any(s=>s.Id==skillId&&s.BaseLevel==1&&s.EffectiveLevel==1)==true;
    private bool IsCombatPracticeTarget(ObjGuid guid)=>guid.TypeId==10&&guid.ServerId==0&&(EnableGsNpcHealthV2?IsConfiguredBasicTarget(guid):MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,guid.Uid,EnableCombatDensity&&_combatDensityAccepted,EnableCombatField&&_combatFieldAccepted));
}
