namespace Jianxia2.Shared.ConfiguredWorld;
// Explicit NEW opt-in contract, not client authority or original monster XP rules.
// The server separately binds the exact root manifest and authenticated directory selection.
public sealed record NewKillExperienceAgreement(int Version,string Mode,int Schema,string Profile,string RewardPolicy,string SourceScope)
{
 public static NewKillExperienceAgreement Current {get;}=new(1,NewKillExperienceLaunch.Mode,24,"NEW-ordinary-kill-experience25-fresh-v1","NEW-ordinary-enemy-kill-experience-25-v1","finite-map1-prototype1087-210-v1");
 public static bool Shape(NewKillExperienceAgreement? value)=>value==Current;
}
public static class NewKillExperienceLaunch
{
 public const string Option="--configured-world-kill-experience",Mode="NEW-ordinary-kill-experience25-fresh-v1";
 public const string EquipmentMode="NEW-kill-experience25-training-equipment-v1";
 public const string DirectoryName="ordinary-kill-experience25-schema24-v1";
 public const string LedgerUiContract="NEW-kill-experience25-manual-level-ledger-v1";
 public const string Notice="NEW测试规则：独立schema24新档；限定地图1的210个1087来源实例，每次有效已提交击杀25经验，与任务经验共用账本并手动逐级扣除。不是原版掉经验规则，不导入旧档或旧击杀。";
}
