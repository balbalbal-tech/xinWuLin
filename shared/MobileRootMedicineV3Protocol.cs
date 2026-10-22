using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;
// Explicit NEW adapter. Source grade is metadata, original cooldown units are unknown.
public sealed record ConfiguredMedicineGrantV3(string OperationId,string RequestHash,uint CharacterId,int Generation,
 string MovementSession,int MapId,long AcceptedMs,long RevisionBefore,long RevisionAfter,long PlayerRevision,long ActorRevision,long MetricRevision,
 string PolicySha256,MobileRootMedicineItem Item,MobileMedicineExecution Execution,string Name,int Weight,int MaximumStack,int SourceGrade,int SourceCooldown,int SourceEffect);
public static class MobileRootMedicineV3Contract
{
 public const string PolicyId="NEW-trusted-root-percent-single-lifetime-v3";
 public const string Mechanism="NEW-nonPK-noOverride-gradeMetadata-noOriginalCooldown-singleLifetime-multiplyDivideClamp-v1";
 public static string Digest(MobileMedicineExecution d)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
  MobileRootMedicineV2Contract.Digest(d)+"|v3|"+d.MechanismSignature+"|"+d.AuthorizationSha256))).ToLowerInvariant();
 public static bool Valid(MobileMedicineExecution? d)=>d is not null&&d.Genre==1&&d.Detail==0&&d.Particular>0&&d.Effect is "life_percent" or "mana_percent"&&
  d.Percent is>=1 and<=100&&d.Formula==MobileRootMedicineV2Contract.Formula&&d.SourceKind is "GS" or "NEW"&&d.MaxHp==105&&d.MaxMp==110&&
  MobileRootMedicineContract.Hash(d.SourceSha256)&&MobileRootMedicineContract.Hash(d.RowSha256)&&MobileRootMedicineContract.Hash(d.AuthorizationSha256)&&
  d.MechanismSignature==Mechanism&&d.DefinitionSha256==Digest(d);
 public static bool IsHp(MobileMedicineExecution d)=>Valid(d)?d.Effect=="life_percent":throw new InvalidDataException("configured_medicine_execution");
 public static (int Hp,int Mp) Apply(MobileMedicineExecution d,int hp,int mp)
 {
  if(!Valid(d)||hp is<1 or>105||mp is<0 or>110)throw new InvalidDataException("configured_medicine_resources");
  bool life=IsHp(d);int before=life?hp:mp,max=life?105:110;
  int after=checked(before+Math.Min(checked(max*d.Percent)/100,max-before));
  if(after<=before)throw new InvalidOperationException("root_medicine_full_or_no_effect");return life?(after,mp):(hp,after);
 }
 public static uint Wire(uint character)=>character is>0 and<=0x00ffffff?0x6d000000u|character:throw new ArgumentOutOfRangeException();
 public static bool DynamicItem(MobileRootMedicineItem? i,uint character)=>character is>0 and<=0x00ffffff&&i is not null&&i.SourceInstanceId is>=10 and<int.MaxValue&&i.SourceGeneration==1&&
  i.WireGuid==Wire(character)&&i.SerialNumber==i.WireGuid&&i.Storage==1&&i.Slot<64&&i.Count==1&&i.DisplayTypeId is>=900000 and<=999999;
 public static bool GrantValid(ConfiguredMedicineGrantV3? g)=>g is not null&&MobileRootMedicineContract.Hash(g.OperationId)&&MobileRootMedicineContract.Hash(g.RequestHash)&&
  MobileRootMedicineContract.Scope(g.CharacterId,g.Generation,g.MovementSession,g.MapId)&&g.AcceptedMs>=0&&g.RevisionBefore>=1&&g.RevisionAfter==g.RevisionBefore+1&&
  g.PlayerRevision>1&&g.ActorRevision>1&&g.MetricRevision>1&&DynamicItem(g.Item,g.CharacterId)&&Valid(g.Execution)&&g.PolicySha256==g.Execution.AuthorizationSha256&&
  g.Name is{Length:>=1 and<=128}&&!g.Name.Any(char.IsControl)&&g.Weight is>=0 and<=1000000&&g.MaximumStack>=1&&g.SourceGrade>=0&&g.SourceCooldown>=0&&g.SourceEffect>=0;
 public static bool Matches(MobileMedicineExecution? d,MobileRootMedicineItem? i,uint character,ConfiguredMedicineGrantV3? g)=>Valid(d)&&GrantValid(g)&&d!.AuthorizationSha256==g!.PolicySha256&&i is not null&&
  (i.SourceInstanceId is>=4 and<=7?MobileRootMedicineContract.IsItemValid(i,character)&&d!.Particular==(MobileRootMedicineContract.IsHp(i.SourceInstanceId)?42:45)&&d.Effect==(MobileRootMedicineContract.IsHp(i.SourceInstanceId)?"life_percent":"mana_percent"):
   GrantValid(g)&&i==g!.Item&&d==g.Execution);
 public static bool IsUseValid(MobileRootMedicineUseReceipt? r)
 {
  if(r is null||r.PolicyId!=PolicyId||r.PolicyVersion!=3||!Valid(r.Execution)||!MobileRootMedicineContract.Hash(r.OperationId)||!MobileRootMedicineContract.Hash(r.RequestHash)||
   !MobileRootMedicineContract.Scope(r.CharacterId,r.Generation,r.MovementSession,r.MapId)||r.Sequence is<2 or>202||r.RevisionBefore!=r.Sequence||r.RevisionAfter!=r.RevisionBefore+1||
   r.AcceptedMs<0||r.PlayerRevision<=1||r.ActorRevision<=1||r.MetricRevision<=1||r.MaxHp!=105||r.MaxMp!=110||
   !(MobileRootMedicineContract.IsItemValid(r.ItemBefore,r.CharacterId)||DynamicItem(r.ItemBefore,r.CharacterId))||
   (r.ItemBefore.Count==1?r.ItemAfter is not null:r.ItemAfter!=(r.ItemBefore with{Count=r.ItemBefore.Count-1})))return false;
  if(r.ItemBefore.SourceInstanceId is>=4 and<=7&&(r.Execution!.Particular!=(MobileRootMedicineContract.IsHp(r.ItemBefore.SourceInstanceId)?42:45)||r.Execution.Effect!=(MobileRootMedicineContract.IsHp(r.ItemBefore.SourceInstanceId)?"life_percent":"mana_percent")))return false;
  try{return Apply(r.Execution!,r.HpBefore,r.MpBefore)==(r.HpAfter,r.MpAfter);}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or OverflowException){return false;}
 }
 public static bool StateValid(MobileRootMedicineState? s)
 {
  if(s is null||s.Items is null||s.Items.Any(i=>i is null)||s.Items.Select(i=>i.Slot).Distinct().Count()!=s.Items.Length||s.PolicyId!=PolicyId||s.PolicyVersion!=3||s.ExecutionDefinitions is not{} ds||
   s.ExecutionOwnerVersion is<0 or>3||s.Granted!=(s.ExecutionOwnerVersion!=0))return false;
  var g=s.ConfiguredGrant;var dynamic=s.Items.Where(i=>i.SourceInstanceId>=10).ToArray();
  if(s.ExecutionPhase=="legacy")
  {
   if(s.ExecutionOwnerVersion==3||s.ExecutionEpoch!=0||g is not null||s.ConfiguredUsed!=0||dynamic.Length!=0||ds.Length!=2||!ds.All(MobileRootMedicineV2Contract.Valid)||
    ds.Select(d=>d.Particular).Distinct().Count()!=2||!Valid(s.ConfiguredOffer))return false;
  }
  else if(s.ExecutionPhase=="configured")
  {
   if(s.ExecutionOwnerVersion!=3||!GrantValid(g)||g!.CharacterId!=s.CharacterId||g.Generation!=s.Generation||s.ExecutionEpoch!=g.RevisionAfter||s.Revision<s.ExecutionEpoch||
    s.ConfiguredOffer is not null||s.CanSupplyConfigured||s.ConfiguredUsed is<0 or>1||dynamic.Length!=1-s.ConfiguredUsed||dynamic.Any(i=>i!=g.Item)||
    ds.Length!=3||!ds.All(Valid)||ds.Select(d=>d.Particular).Distinct().Count()!=3||!ds.Contains(g.Execution)||ds.Any(d=>d.AuthorizationSha256!=g.PolicySha256))return false;
  }
  else return false;
  if(s.CanSupplyConfigured&&(!s.Granted||!s.Saved||s.Busy||s.Hp<=0))return false;
  var legacy=s.Items.Where(i=>i.SourceInstanceId<10).ToArray();
  return MobileRootMedicineContract.IsStateValid(s with{PolicyId=MobileRootMedicineContract.PolicyId,PolicyVersion=1,ExecutionDefinitions=null,
    ExecutionPhase=null,ExecutionOwnerVersion=0,ExecutionEpoch=0,ConfiguredOffer=null,
    ConfiguredGrant=null,ConfiguredUsed=0,CanSupplyConfigured=false,Items=legacy,Revision=s.Revision-(g is null?0:1+s.ConfiguredUsed)});
 }
 // The phase is a persisted-owner boundary, not inferred from missing optional fields.
 public static bool Monotonic(MobileRootMedicineState? prior,MobileRootMedicineState next)
 {
  if(!StateValid(next))return false;
  if(prior is null||prior.PolicyVersion!=3)return true;
  if(prior.CharacterId!=next.CharacterId||prior.Generation!=next.Generation)return false;
  return next.Revision>=prior.Revision&&next.ExecutionOwnerVersion>=prior.ExecutionOwnerVersion&&next.ExecutionEpoch>=prior.ExecutionEpoch&&
   (prior.ExecutionPhase!="configured"||next.ExecutionPhase=="configured"&&next.ConfiguredGrant==prior.ConfiguredGrant&&next.ExecutionEpoch==prior.ExecutionEpoch);
 }
}
