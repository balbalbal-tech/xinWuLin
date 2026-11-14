using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW training-only owned-item reservation, not original GS equipment authority.
public enum NewTrainingEquipmentOperation:byte { Read,Prepare,Confirm,Cancel }
public enum NewTrainingEquipmentAction:byte { None,Claim,Equip,Unequip }
public static class NewTrainingEquipmentProtocol
{
 public const ushort Request=63065,Reply=63066;
 public const string Mode="NEW-ordinary-instance-damage-v3";
 public const string Default1267Mode="NEW-default1267-training-equipment-same-owner-v1";
 public static bool AgreementShape(NewDefault1267Agreement? a,NewKillExperienceAgreement? xp=null)=>(a is null||NewDefault1267Agreement.Shape(a))&&(xp is null||NewKillExperienceAgreement.Shape(xp))&&(a is null||xp is null);
 public static string ModeFor(NewDefault1267Agreement? a,NewKillExperienceAgreement? xp=null)=>AgreementShape(a,xp)?xp is not null?NewKillExperienceLaunch.EquipmentMode:a is null?Mode:Default1267Mode:throw new InvalidDataException("training_equipment_agreement");
 public static int SchemaFor(NewDefault1267Agreement? a,NewKillExperienceAgreement? xp=null)=>AgreementShape(a,xp)?xp is not null?24:a is null?SchemaVersion:NewDefault1267Protocol.Schema:throw new InvalidDataException("training_equipment_agreement");
 public static string ProfileFor(NewDefault1267Agreement? a,NewKillExperienceAgreement? xp=null)=>AgreementShape(a,xp)?xp is not null?NewKillExperienceAgreement.Current.Profile:a is null?StorageProfile:NewDefault1267Protocol.Profile:throw new InvalidDataException("training_equipment_agreement");
 public const int Version=1,SchemaVersion=14,CapabilityLifetimeMilliseconds=10000;
 public const string StorageProfile="NEW-all31-ordinary-instance-damage-fresh-v3";
 public const string LedgerUiContract="NEW-ordinary-training-damage-manual-level-ledger-v1";
 public const string DamagePolicyId="NEW-ordinary-training-owned-instance-v3",DamagePolicySha256="4321d22e7104922d82d4012256fec6018af346598305f516695ee14d4cbda732";
 public const int UnarmedBaseDamage=25,EquippedBaseDamage=27,SourceWeaponMinimum=18,SourceWeaponMaximum=36;
 public const string RawKey="NEW-mobile-item-v1:1009";
 public const uint DisplayItemType=1009,TrainingNpcEntity=100024849,TrainingNpcSpawn=24849,TrainingNpcPrototype=1116,TrainingNpcMap=25;
 public const double TrainingNpcContactDistance=2;
 public const string TrainingNpcSourceRowSha256="921dc59a07fc4b3c8700f31fa61e2cc940747e59455eaaf65b10473479866b5f";
 public const string PolicySha256="b6ee757122b09019b0397e0bfe0b570346591c3ae8cf85749152bc32e8fa1107";
 public const string SourceFileSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",SourceRowSha256="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624";
 public const string TrainingLedgerNotice="NEW测试规则：真实任务回执经验手动逐级扣除；训练伤害普通新建存档schema14。空手NEW攻击输入25，使用有序公式及命中判定；装备以原构造实例区间加NEW基础25，随机命中/伤害；不改变等级、HP，不导入旧存档。";
 public const string Notice="NEW训练装备：领取一件水火棍，单个武器位；NEW空手攻击输入25、临时防御0/命中参数，经恢复的有序公式计算并可能未命中；装备为原构造/原武器贡献区间加NEW基础25；区间上端不含，完整原角色重算/双采样未恢复；不代表原角色属性已恢复。";
 private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=16};
 public static bool Hex(string? s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
 public static bool OwnerShape(NewTrainingEquipmentOwner? o)=>o is not null&&o.CharacterId is{Length:>0 and <=128}&&!string.IsNullOrWhiteSpace(o.CharacterId)&&o.Connection>0&&o.Map>0&&o.Epoch>0&&o.WorldRevision>0&&o.LifeSequence>0;
 public static bool Shape(NewTrainingEquipmentRequest? r)=>Shape(r,null);
 public static bool Shape(NewTrainingEquipmentRequest? r,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null)
 {
  if(!AgreementShape(agreement,xp)||r is null||r.Default1267!=agreement||r.KillExperience!=xp||r.Version!=Version||r.Mode!=ModeFor(agreement,xp)||r.RequestId<=0||!OwnerShape(r.Owner)||!Enum.IsDefined(r.Operation)||!Enum.IsDefined(r.Action))return false;
  if(r.Operation is NewTrainingEquipmentOperation.Read or NewTrainingEquipmentOperation.Cancel)return r.Action==NewTrainingEquipmentAction.None&&r.ExpectedStoreRevision==-1&&r.ExpectedAggregateSha==""&&r.Ticket==Guid.Empty&&r.NpcEntity==0;
  return (r.Action is NewTrainingEquipmentAction.Claim or NewTrainingEquipmentAction.Equip or NewTrainingEquipmentAction.Unequip)&&r.ExpectedStoreRevision>=0&&Hex(r.ExpectedAggregateSha)&&(r.Operation==NewTrainingEquipmentOperation.Confirm?r.Ticket!=Guid.Empty:r.Ticket==Guid.Empty)&&(r.Action==NewTrainingEquipmentAction.Claim?r.NpcEntity>0:r.NpcEntity==0);
 }
 public static bool AttackRangeShape(bool equipped,int basis,int minimum,int maximum)=>basis==minimum&&minimum>=25&&maximum>=minimum&&maximum<=1000&&(equipped||minimum==25&&maximum==25);
 public static bool SnapshotShape(NewTrainingEquipmentSnapshot? s)=>SnapshotShape(s,null);
 public static bool SnapshotShape(NewTrainingEquipmentSnapshot? s,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null)=>AgreementShape(agreement,xp)&&s is not null&&s.Default1267==agreement&&s.KillExperience==xp&&OwnerShape(s.Owner)&&s.StorageSchemaVersion==SchemaFor(agreement,xp)&&s.StorageProfile==ProfileFor(agreement,xp)&&s.PolicySha256==PolicySha256&&s.DamagePolicySha256==DamagePolicySha256&&AttackRangeShape(s.Equipped,s.BaseDamage,s.SourceWeaponMinimum,s.SourceWeaponMaximum)&&s.RawKey==RawKey&&s.DisplayItemType==DisplayItemType&&s.StoreRevision>=0&&Hex(s.AggregateSha256)&&Hex(s.InventorySha256)&&(s.OwnedQuantity is 0 or 1)&&s.Claimed==(s.OwnedQuantity==1)&&(!s.Equipped||s.Claimed)&&(s.Claimed?Hex(s.ClaimReceiptSha256):s.ClaimReceiptSha256=="")&&(s.LastOperationReceiptSha256==""||Hex(s.LastOperationReceiptSha256));
 public static bool ReplyShape(NewTrainingEquipmentReply? r)=>ReplyShape(r,null);
 public static bool ReplyShape(NewTrainingEquipmentReply? r,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null)
 {
  if(!AgreementShape(agreement,xp)||r is null||r.Default1267!=agreement||r.KillExperience!=xp||r.Version!=Version||r.Mode!=ModeFor(agreement,xp)||r.RequestId<=0||r.Code is not{Length:>0 and <=160}||(r.State is not null&&!SnapshotShape(r.State,agreement,xp)))return false;
  if(!r.Accepted)return r.Code.StartsWith("Rejected:",StringComparison.Ordinal)&&r.Prompt is null;
  if(r.State is null||r.Code is not("state" or "prepared" or "committed" or "cancelled")||(r.Code=="prepared")!=(r.Prompt is not null))return false;
  return r.Prompt is null||r.Prompt.Ticket!=Guid.Empty&&(r.Prompt.Action is NewTrainingEquipmentAction.Claim or NewTrainingEquipmentAction.Equip or NewTrainingEquipmentAction.Unequip)&&r.Prompt.ExpiresAfterMilliseconds is >0 and <=CapabilityLifetimeMilliseconds&&r.Prompt.Notice==Notice;
 }

 private static T Decode<T>(ReadOnlyMemory<byte> bytes,bool allowDefault1267=false,bool allowKillExperience=false)
 {
  if(bytes.Length is <1 or >16384)throw new InvalidDataException("training_equipment_wire_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("training_equipment_wire_object");
  void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!allowKillExperience&&p.Name.Equals("killExperience",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("training_equipment_unnegotiated_xp");if(!allowDefault1267&&p.Name.Equals("default1267",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("training_equipment_legacy_extension");if(!keys.Add(p.Name))throw new InvalidDataException("training_equipment_duplicate_key");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
  Unique(doc.RootElement);return JsonSerializer.Deserialize<T>(bytes.Span,Json)??throw new InvalidDataException("training_equipment_null");
 }
 // Default overloads remain exact schema14. Extended callers must pass the exact already-admitted22 or24 agreement, never both.
 public static NewTrainingEquipmentRequest DecodeRequest(ReadOnlyMemory<byte> bytes)=>DecodeRequest(bytes,null);
 public static NewTrainingEquipmentRequest DecodeRequest(ReadOnlyMemory<byte> bytes,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null){var r=Decode<NewTrainingEquipmentRequest>(bytes,agreement is not null,xp is not null);return Shape(r,agreement,xp)?r:throw new InvalidDataException("training_equipment_request_shape");}
 public static NewTrainingEquipmentReply DecodeReply(ReadOnlyMemory<byte> bytes)=>DecodeReply(bytes,null);
 public static NewTrainingEquipmentReply DecodeReply(ReadOnlyMemory<byte> bytes,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null){var r=Decode<NewTrainingEquipmentReply>(bytes,agreement is not null,xp is not null);return ReplyShape(r,agreement,xp)?r:throw new InvalidDataException("training_equipment_reply_shape");}
 public static byte[] EncodeRequest(NewTrainingEquipmentRequest r)=>EncodeRequest(r,null);
 public static byte[] EncodeRequest(NewTrainingEquipmentRequest r,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null)=>Shape(r,agreement,xp)?JsonSerializer.SerializeToUtf8Bytes(r,Json):throw new InvalidDataException("training_equipment_request_shape");
 public static byte[] EncodeReply(NewTrainingEquipmentReply r)=>EncodeReply(r,null);
 public static byte[] EncodeReply(NewTrainingEquipmentReply r,NewDefault1267Agreement? agreement,NewKillExperienceAgreement? xp=null)=>ReplyShape(r,agreement,xp)?JsonSerializer.SerializeToUtf8Bytes(r,Json):throw new InvalidDataException("training_equipment_reply_shape");
}
public sealed record NewTrainingEquipmentOwner(string CharacterId,long Connection,uint Map,long Epoch,long WorldRevision,long LifeSequence);
public sealed record NewTrainingEquipmentRequest(int Version,string Mode,long RequestId,NewTrainingEquipmentOwner Owner,NewTrainingEquipmentOperation Operation,NewTrainingEquipmentAction Action,long ExpectedStoreRevision,string ExpectedAggregateSha,Guid Ticket,uint NpcEntity)
{ [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewDefault1267Agreement? Default1267 {get;init;} [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewKillExperienceAgreement? KillExperience {get;init;} }
public sealed record NewTrainingEquipmentSnapshot(NewTrainingEquipmentOwner Owner,int StorageSchemaVersion,string StorageProfile,string PolicySha256,long StoreRevision,string AggregateSha256,string InventorySha256,string RawKey,uint DisplayItemType,int OwnedQuantity,bool Claimed,bool Equipped,string ClaimReceiptSha256,string LastOperationReceiptSha256,string DamagePolicySha256="",int BaseDamage=0,int SourceWeaponMinimum=0,int SourceWeaponMaximum=0)
{ [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewDefault1267Agreement? Default1267 {get;init;} [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewKillExperienceAgreement? KillExperience {get;init;} }
public sealed record NewTrainingEquipmentPrompt(Guid Ticket,NewTrainingEquipmentAction Action,int ExpiresAfterMilliseconds,string Notice);
public sealed record NewTrainingEquipmentReply(int Version,string Mode,long RequestId,bool Accepted,string Code,NewTrainingEquipmentSnapshot? State=null,NewTrainingEquipmentPrompt? Prompt=null)
{ [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewDefault1267Agreement? Default1267 {get;init;} [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NewKillExperienceAgreement? KillExperience {get;init;} }
