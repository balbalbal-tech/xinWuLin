namespace XinWuLin.All31Combat;

// NEW deterministic training rule, not original GS attack math. Source identity policy stays unchanged.
public static class NewTrainingDamagePolicy
{
 public const string Id="NEW-ordinary-training-damage-25-27-v1";
 public const string ItemKey="NEW-mobile-item-v1:1009";
 public const int UnarmedDamage=25,EquippedDamage=27,SourceMinimum=18,SourceMaximum=36;
 public static string Sha256=>NewCombatPolicy.Hash(new{Id,UnarmedDamage,EquippedDamage,ItemKey,SourceMinimum,SourceMaximum,SourceFileSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",SourceRowSha256="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624",Formula="NEW-midpoint-replaces-base-clipped-to-target-hp",MaximumHp=100,CooldownMilliseconds=750,EnemyRetaliationDamage=25});
 public static bool BindingShape(TrainingDamageBinding? b)=>b is not null&&b.PolicyId==Id&&b.PolicySha256==Sha256&&b.BeforeStoreRevision>=0&&Hex(b.BeforeAggregateSha256)&&Hex(b.EquipmentSha256)&&b.BaseDamage is UnarmedDamage or EquippedDamage;
 public static bool MutationShape(CombatMutation p,bool enabled)=>p.Kind=="Damage"&&enabled?BindingShape(p.DamageBinding)&&p.Damage>0&&p.Damage<=p.DamageBinding!.BaseDamage:p.DamageBinding is null;
 private static bool Hex(string? s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
public sealed record TrainingDamageBinding(string PolicyId,string PolicySha256,long BeforeStoreRevision,string BeforeAggregateSha256,string EquipmentSha256,int BaseDamage);
// Trusted Store-owned recovery journal only. Implementations must validate the complete adjacent-root history before exposure.
public interface ITrainingDamageCombatJournal:IOrdinaryPoseCombatJournal
{
 bool UsesTrainingDamage {get;}
 TrainingDamageBinding CaptureDamageBinding(RuntimeTargetPoseQuery query);
}
