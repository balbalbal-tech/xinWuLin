using System.Collections.Immutable;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using System.Buffers.Binary;
using XinWuLin.All31Combat;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

// NEW training-only ownership reservation. Not original GS rewards, equipment stats or appearance.
public sealed record TrainingEquipmentOperation(string OperationId,string Kind,string CharacterId,long StoreRevision,string BeforeAggregateSha256,string PolicySha256,string ReceiptSha256);
public sealed record TrainingEquipmentState(long Revision,TrainingEquipmentOperation? ClaimReceipt,string? WeaponItemKey,ImmutableArray<TrainingEquipmentOperation> Operations)
{
 public OwnedTrainingWeapon? Instance {get;init;}
 public static TrainingEquipmentState Fresh=>new(0,null,null,ImmutableArray<TrainingEquipmentOperation>.Empty);
 [JsonIgnore]public bool Equipped=>WeaponItemKey is not null;
 [JsonIgnore]public TrainingEquipmentOperation? LastOperationReceipt=>Operations.IsDefaultOrEmpty?null:Operations[^1];
}
public sealed partial class FreshCombatQuestStore
{
 public const string TrainingEquipmentProfile="NEW-all31-ordinary-training-equipment-fresh-v1";
 public const string TrainingWeaponItemKey="NEW-mobile-item-v1:1009";
 public const int MaximumTrainingEquipmentOperations=4096;
 public static string TrainingEquipmentPolicySha256=>Codec.Hash(Bytes(new{Version="NEW-training-weapon-owned-instance-v2",Instance=NewOwnedTrainingWeaponPolicy.Sha256,ItemKey=TrainingWeaponItemKey,SourceTuple="0/5/29",SourceFileSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",SourceRowSha256="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624",Quantity=1,Slot="Weapon",Inventory="total-owned",Claim="once-per-character",Effects="NEW-base25-plus-source-instance-contribution"}));
 public bool IsTrainingEquipmentProfile=>marker.Profile==TrainingEquipmentProfile;
 private static bool IsOrdinaryLifeProfile(string profile)=>profile is KillExperienceProfile or OrdinaryGroundProfile or Default1267Profile or OrdinaryPlayerLifeProfile or TrainingEquipmentProfile or TrainingDamageProfile or MultiPartEquipmentProfile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile or GsFreshBootstrapProfile;
 public static FreshCombatQuestStore CreateTrainingEquipmentGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true);}
 public static FreshCombatQuestStore OpenTrainingEquipmentGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true);}
 // Host owns authenticated NPC proximity, prompt expiry and source/menu capability. These methods are server-only.
 public CombatQuestSnapshot ClaimTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId)=>MutateTrainingEquipment(owner,expected,operationId,"Claim");
 public CombatQuestSnapshot EquipTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId)=>MutateTrainingEquipment(owner,expected,operationId,"Equip");
 public CombatQuestSnapshot UnequipTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId)=>MutateTrainingEquipment(owner,expected,operationId,"Unequip");
 private CombatQuestSnapshot MutateTrainingEquipment(AggregateLease owner,CombatQuestSnapshot expected,string operationId,string kind)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);_=RequireGenericMapOwner(owner);
   if(!HasTrainingEquipmentProfile(marker.Profile)||current.PlayerLife?.Hp is not >0)throw Conflict("training_equipment_profile_or_dead");
   var before=current.Equipment??throw Conflict("training_equipment_missing");
   if(!Id(operationId)||before.Operations.Length>=MaximumTrainingEquipmentOperations||before.Operations.Any(o=>o.OperationId==operationId))throw Conflict("training_equipment_operation_replay_or_budget");
   var inventory=current.Inventory;
   if(kind=="Claim")
   {if(before.ClaimReceipt is not null||inventory.ContainsKey(TrainingWeaponItemKey))throw Conflict("training_equipment_already_claimed");inventory=CheckedInventory(inventory.Add(TrainingWeaponItemKey,1));}
   else if(before.ClaimReceipt is null||inventory.GetValueOrDefault(TrainingWeaponItemKey)!=1||(kind=="Equip"?before.Equipped:!before.Equipped))throw Conflict("training_equipment_reservation_state");
   var op=new TrainingEquipmentOperation(operationId,kind,current.CharacterId,checked(current.StoreRevision+1),current.AggregateSha256,TrainingEquipmentPolicySha256,"");op=op with{ReceiptSha256=EquipmentReceiptHash(op)};
   var after=new TrainingEquipmentState(checked(before.Revision+1),kind=="Claim"?op:before.ClaimReceipt,kind=="Equip"?TrainingWeaponItemKey:null,before.Operations.Add(op)){Instance=kind=="Claim"?NewOwnedTrainingWeaponPolicy.Create(current.CharacterId,op.ReceiptSha256,BinaryPrimitives.ReadUInt32LittleEndian(RandomNumberGenerator.GetBytes(4)),checked((uint)submitClock.GetUtcNow().ToUnixTimeSeconds())):before.Instance};
   return Commit(current.Position,inventory,current.Quest,current.Combat,current.KillQuest,equipment:after);
  }
 }
 private static string EquipmentReceiptHash(TrainingEquipmentOperation operation)=>Codec.Hash(Bytes(operation with{ReceiptSha256=""}));
 private static bool SameEquipment(TrainingEquipmentState? a,TrainingEquipmentState? b)=>Bytes(a).AsSpan().SequenceEqual(Bytes(b));
 private static void ValidateEquipmentShape(Aggregate a)
 {
  var e=a.Equipment;
  if(!HasTrainingEquipmentProfile(a.Profile)){if(e is not null)throw Conflict("training_equipment_foreign_profile");return;}
  if(a.SchemaVersion!=SchemaFor(a.Profile,true)||e is null||e.Operations.IsDefault||e.Operations.Length>MaximumTrainingEquipmentOperations||e.Revision!=e.Operations.Length)throw Conflict("training_equipment_shape");
  var ids=new HashSet<string>(StringComparer.Ordinal);long last=0;bool claimed=false,equipped=false;
  foreach(var op in e.Operations)
  {
   if(op is null||!Id(op.OperationId)||!ids.Add(op.OperationId)||op.CharacterId!=a.CharacterId||op.StoreRevision<=last||op.StoreRevision>a.StoreRevision||!Hash(op.BeforeAggregateSha256)||op.PolicySha256!=TrainingEquipmentPolicySha256||op.ReceiptSha256!=EquipmentReceiptHash(op))throw Conflict("training_equipment_receipt_binding");
   switch(op.Kind)
   {
    case "Claim":if(claimed||op!=e.ClaimReceipt)throw Conflict("training_equipment_claim_once");claimed=true;break;
    case "Equip":if(!claimed||equipped)throw Conflict("training_equipment_equip_transition");equipped=true;break;
    case "Unequip":if(!claimed||!equipped)throw Conflict("training_equipment_unequip_transition");equipped=false;break;
    default:throw Conflict("training_equipment_operation_kind");
   }
   last=op.StoreRevision;
  }
  if(claimed)NewOwnedTrainingWeaponPolicy.Validate(e.Instance,a.CharacterId,e.ClaimReceipt!.ReceiptSha256);
  else if(e.Instance is not null)throw Conflict("training_instance_without_claim");
  if(claimed!=(e.ClaimReceipt is not null)||e.WeaponItemKey!=(equipped?TrainingWeaponItemKey:null)||a.Inventory.GetValueOrDefault(TrainingWeaponItemKey)!=(claimed?1:0))throw Conflict("training_equipment_owned_reservation");
 }
 private static string EquipmentPreservedHash(Aggregate a)
 {var n=JsonNode.Parse(Bytes(a))!.AsObject();n.Remove("storeRevision");n.Remove("equipment");n.Remove("inventory");return Codec.Hash(System.Text.Encoding.UTF8.GetBytes(n.ToJsonString()));}
 private static void ValidateEquipmentTransition(Aggregate? before,Aggregate after)
 {
  ValidateEquipmentShape(after);if(!HasTrainingEquipmentProfile(after.Profile))return;
  var e=after.Equipment!;
  if(before is null)
  {if(after.StoreRevision!=0||!SameEquipment(e,TrainingEquipmentState.Fresh)||after.Inventory.Count!=0)throw Conflict("training_equipment_genesis");return;}
  if(before.Profile!=after.Profile||before.SchemaVersion!=after.SchemaVersion||before.CharacterId!=after.CharacterId||after.StoreRevision!=before.StoreRevision+1)throw Conflict("training_equipment_history_scope");
  var b=before.Equipment??throw Conflict("training_equipment_predecessor_missing");
  if(SameEquipment(b,e))return; // unrelated mutations must carry this exact partition
  if(before.PlayerLife?.Hp is not >0||e.Revision!=b.Revision+1||e.Operations.Length!=b.Operations.Length+1||!e.Operations.Take(b.Operations.Length).SequenceEqual(b.Operations)||EquipmentPreservedHash(before)!=EquipmentPreservedHash(after))throw Conflict("training_equipment_atomic_preservation");
  var op=e.Operations[^1];
  if(op.StoreRevision!=after.StoreRevision||op.BeforeAggregateSha256!=Codec.Hash(Bytes(before)))throw Conflict("training_equipment_root_cas_receipt");
  var expected=before.Inventory;
  if(op.Kind=="Claim")
  {if(b.ClaimReceipt is not null||expected.ContainsKey(TrainingWeaponItemKey))throw Conflict("training_equipment_claim_replay");expected=expected.Add(TrainingWeaponItemKey,1);}
  else if(e.Instance!=b.Instance)throw Conflict("training_instance_changed_without_claim");
  else if(e.ClaimReceipt!=b.ClaimReceipt)throw Conflict("training_equipment_claim_receipt_changed");
  if(!expected.SequenceEqual(after.Inventory))throw Conflict("training_equipment_inventory_delta");
 }
 private static void ValidateEquipmentHistory(string directory,Marker marker)
 {
  if(!HasTrainingEquipmentProfile(marker.Profile))return;
  Aggregate? previous=null;
  foreach(var path in Directory.EnumerateFiles(directory).Where(p=>CommitPattern.IsMatch(Path.GetFileName(p))).Order(StringComparer.Ordinal))
  {
   var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(path),4096));var bytes=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
   if(Codec.Hash(bytes)!=record.AggregateSha256)throw Conflict("training_equipment_history_hash");var a=Parse<Aggregate>(bytes);
   if(a.StoreRevision!=record.Sequence||a.Profile!=marker.Profile||a.CharacterId!=marker.CharacterId)throw Conflict("training_equipment_history_binding");
   ValidateEquipmentTransition(previous,a);previous=a;
  }
 }
}
