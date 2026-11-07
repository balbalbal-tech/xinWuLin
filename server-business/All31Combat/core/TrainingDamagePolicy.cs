namespace XinWuLin.All31Combat;

// NEW deterministic training rule, not original GS attack math. Source identity policy stays unchanged.
public static class NewTrainingDamagePolicy
{
 public const string Id="NEW-ordinary-training-owned-instance-v3";
 public const string ItemKey="NEW-mobile-item-v1:1009";
 public const int UnarmedDamage=25,SourceMinimum=18,SourceMaximum=36;
 public static string Sha256=>NewCombatPolicy.Hash(new{Id,UnarmedDamage,Instance=NewOwnedTrainingWeaponPolicy.Sha256,ItemKey,SourceMinimum,SourceMaximum,SourceFileSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",SourceRowSha256="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624",Formula=NewOrdinarySourceDamagePolicy.Sha256,MaximumHp=100,CooldownMilliseconds=750,EnemyRetaliationDamage=25});
 public static TrainingDamageBinding Capture(long revision,string rootHash,string equipmentHash,OwnedTrainingWeapon? weapon,TargetState target)
 {
  var r=NewOrdinarySourceDamagePolicy.Resolve(rootHash,target,weapon);
  return new(Id,Sha256,revision,rootHash,equipmentHash,r.Damage){Source=new(NewOrdinarySourceDamagePolicy.Id,NewOrdinarySourceDamagePolicy.Sha256,target,r){Weapon=weapon}};
 }
 public static bool BindingShape(TrainingDamageBinding? b)
 {
  if(b is null||b.PolicyId!=Id||b.PolicySha256!=Sha256||b.BeforeStoreRevision<0||!Hex(b.BeforeAggregateSha256)||!Hex(b.EquipmentSha256))return false;
  if(b.Source is null)return false;
  var w=b.Source;
  if(w.PolicyId!=NewOrdinarySourceDamagePolicy.Id||w.PolicySha256!=NewOrdinarySourceDamagePolicy.Sha256)return false;
  try{var expected=NewOrdinarySourceDamagePolicy.Resolve(b.BeforeAggregateSha256,w.TargetBefore,w.Weapon);return b.BaseDamage==expected.Damage&&NewCombatPolicy.Hash(w.Resolution)==NewCombatPolicy.Hash(expected);}
  catch(Exception e)when(e is InvalidDataException or ArgumentException or OverflowException){return false;}
 }
 public static bool MutationShape(CombatMutation p,bool enabled)=>p.Kind=="Damage"&&enabled?
  BindingShape(p.DamageBinding)&&p.Damage>=0&&p.Damage<=p.DamageBinding!.BaseDamage&&
  (p.DamageBinding.Source is null?p.Damage>0:p.Damage==p.DamageBinding.Source.Resolution.Damage):p.DamageBinding is null;
 private static bool Hex(string? s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
public sealed record TrainingDamageBinding(string PolicyId,string PolicySha256,long BeforeStoreRevision,string BeforeAggregateSha256,string EquipmentSha256,int BaseDamage)
{ [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public OrdinarySourceDamageWitness? Source{get;init;} }
// Trusted Store-owned recovery journal only. Implementations must validate the complete adjacent-root history before exposure.
public interface ITrainingDamageCombatJournal:IOrdinaryPoseCombatJournal
{
 bool UsesTrainingDamage {get;}
 TrainingDamageBinding CaptureDamageBinding(RuntimeTargetPoseQuery query);
}
