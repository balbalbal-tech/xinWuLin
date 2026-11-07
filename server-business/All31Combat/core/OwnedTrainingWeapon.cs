using System.Security.Cryptography;
using System.Text;
using XinWuLin.All31Combat.InstanceSource;
namespace XinWuLin.All31Combat;

// NEW single owned item identity/seed/time policy; construction and contribution use recovered source arithmetic.
public sealed record OwnedTrainingWeapon(string Policy,string SourceRowSha256,string InstanceId,string CharacterId,string ClaimReceiptSha256,int Generation,uint Seed,uint CreationTime,int PhysicalPacked,int MagicPacked,int Series,ushort MaximumDurability,ushort CurrentDurability,uint ConstructionFinalSeed,int ConstructionDraws);
public static class NewOwnedTrainingWeaponPolicy
{
 public const string Id="NEW-all31-owned-waterfire-instance-v1";
 public const string RowSha256="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624";
 public const string FileSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
 public const string Rules="source-row-68-0/5/29;recovered-RebuildOrdinaryWeapon;NEW-random32-seed-claim-UTC-seconds;NEW-claim-derived-instance-id-generation1;full-durability-no-wear;NEW-base25-plus-recovered-zero-modifier-physical-contribution;not-full-original-actor-recompute-or-dual-sampler";
 public static string Sha256=>NewCombatPolicy.Hash(new{Id,RowSha256,FileSha256,Rules});
 private static readonly WeaponTemplate Template=ReadTemplate();
 private static WeaponTemplate ReadTemplate()
 {
  using var s=typeof(NewOwnedTrainingWeaponPolicy).Assembly.GetManifestResourceStream("All31.Weapon1009.Row")??throw new InvalidDataException("instance_source_resource_missing");
  using var ms=new MemoryStream();s.CopyTo(ms);var b=ms.ToArray();if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=RowSha256)throw new InvalidDataException("instance_source_row_hash");
  var c=Encoding.ASCII.GetString(b).Split('\t');
  if(c.Length<24||c[1]!="0"||c[2]!="5"||c[3]!="29"||c[6]!="0"||c[7]!="70"||c[9]!="18;36"||c[10]!=""||c[13]!=""||c[23]!="")throw new InvalidDataException("instance_source_finite_row");
  return new(0,5,0,70,EquipmentAttackSource.ParseSourceCell(c[9]),EquipmentAttackSource.ParseSourceCell(c[10]));
 }
 public static OwnedTrainingWeapon Create(string character,string claim,uint seed,uint time)
 {
  if(string.IsNullOrWhiteSpace(character)||!Hex(claim))throw new InvalidDataException("instance_owner_claim");
  var r=EquipmentAttackSource.RebuildOrdinaryWeapon(Template,seed,time);
  return new(Id,RowSha256,NewCombatPolicy.Hash(new{Id,character,claim}),character,claim,1,seed,time,r.PhysicalPacked,r.MagicPacked,r.Series,r.MaximumDurability,r.MaximumDurability,r.LocalFinalSeed,r.LcgDraws);
 }
 public static void Validate(OwnedTrainingWeapon? item,string character,string claim)
 {if(item is null||item!=Create(character,claim,item.Seed,item.CreationTime))throw new InvalidDataException("instance_owned_rebuild_mismatch");}
 public static AttackPair Attack(OwnedTrainingWeapon item)
 {
  Validate(item,item.CharacterId,item.ClaimReceiptSha256);
  var contribution=EquipmentAttackSource.ProjectWeaponContribution(new(true,1,true,5,item.CurrentDurability,1,item.PhysicalPacked,item.MagicPacked),new(0,0,0,0,0,0));
  if(!contribution.Eligible)throw new InvalidDataException("instance_contribution_not_active");
  return new(checked(25+contribution.Physical.Minimum),checked(25+contribution.Physical.Maximum));
 }
 private static bool Hex(string s)=>s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
