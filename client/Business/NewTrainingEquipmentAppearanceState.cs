using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Created only after the existing tracked-flight snapshot/operation validation.
public sealed record NewTrainingEquipmentVerifiedSnapshot(long Sequence,NewTrainingEquipmentClientContext RequestContext,NewTrainingEquipmentOperation Operation,NewTrainingEquipmentSnapshot State);
// Cosmetic last-confirmed projection only. It never authorizes a mutation or changes the exact UI owner fence.
public sealed class NewTrainingEquipmentAppearanceState
{
 private NewTrainingEquipmentClientContext? current,session;
 private object? actor;
 private NewTrainingEquipmentSnapshot? floor;
 private long observation;
 public long Generation{get;private set;}
 public bool ReadAttempted{get;private set;}
 public bool Locked{get;private set;}
 public bool Suspended{get;private set;}
 public NewTrainingEquipmentSnapshot? Snapshot{get;private set;}
 public bool Active=>current is not null&&actor is not null;
 public bool NeedsRead=>Active&&!Locked&&!ReadAttempted&&Snapshot is null;
 public bool Equipped=>Active&&!Locked&&!Suspended&&Snapshot is{Claimed:true,OwnedQuantity:1,Equipped:true};
 public static bool SameSession(NewTrainingEquipmentClientContext a,NewTrainingEquipmentClientContext b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.Owner.CharacterId==b.Owner.CharacterId&&a.Owner.Connection==b.Owner.Connection&&a.Default1267==b.Default1267&&a.KillExperience==b.KillExperience;
 public static bool SameEntry(NewTrainingEquipmentClientContext a,NewTrainingEquipmentClientContext b)=>SameSession(a,b)&&a.Owner.Map==b.Owner.Map&&a.Owner.Epoch==b.Owner.Epoch&&a.Owner.LifeSequence==b.Owner.LifeSequence;
 public void Bind(NewTrainingEquipmentClientContext? value,object? hero,bool unknown,bool confirmPending,long retireObservationsThrough)
 {
  if(value is not null&&(session is null||!SameSession(session,value))){session=value;floor=null;Locked=false;observation=0;}
  bool changed=value is null||hero is null?Active:current is null||!SameEntry(current,value)||!ReferenceEquals(actor,hero);
  if(changed){Generation=checked(Generation+1);Snapshot=null;ReadAttempted=false;observation=Math.Max(observation,retireObservationsThrough);}
  current=value;actor=value is null?null:hero;Suspended=confirmPending;
  if(unknown){if(!Locked)Generation=checked(Generation+1);Locked=true;Snapshot=null;}
 }
 // Confirmed presentation only, never an attack or equipment capability.
 public NewTrainingEquipmentSnapshot? ConfirmedFor(NewTrainingEquipmentClientContext? context)=>Active&&!Locked&&!Suspended&&current is not null&&context is not null&&SameEntry(current,context)&&Snapshot is{} s&&s.Owner.CharacterId==context.Owner.CharacterId&&s.Owner.Connection==context.Owner.Connection&&s.Owner.Map==context.Owner.Map&&s.Owner.Epoch==context.Owner.Epoch&&s.Owner.LifeSequence==context.Owner.LifeSequence&&s.Owner.WorldRevision<=context.Owner.WorldRevision&&NewTrainingEquipmentProtocol.SnapshotShape(s,context.Default1267,context.KillExperience)?s:null;
 public bool MarkReadStarted(){if(!NeedsRead||Suspended)return false;ReadAttempted=true;return true;}
 public void RequestSettledRefresh(){if(!Active||Locked)return;Snapshot=null;ReadAttempted=false;Generation=checked(Generation+1);}
 private static bool SameData(NewTrainingEquipmentSnapshot a,NewTrainingEquipmentSnapshot b)=>a.Default1267==b.Default1267&&a.KillExperience==b.KillExperience&&a.StorageSchemaVersion==b.StorageSchemaVersion&&a.StorageProfile==b.StorageProfile&&a.PolicySha256==b.PolicySha256&&a.AggregateSha256==b.AggregateSha256&&a.InventorySha256==b.InventorySha256&&a.RawKey==b.RawKey&&a.DisplayItemType==b.DisplayItemType&&a.OwnedQuantity==b.OwnedQuantity&&a.Claimed==b.Claimed&&a.Equipped==b.Equipped&&a.ClaimReceiptSha256==b.ClaimReceiptSha256&&a.LastOperationReceiptSha256==b.LastOperationReceiptSha256&&a.DamagePolicySha256==b.DamagePolicySha256&&a.BaseDamage==b.BaseDamage&&a.SourceWeaponMinimum==b.SourceWeaponMinimum&&a.SourceWeaponMaximum==b.SourceWeaponMaximum;
 public bool Observe(NewTrainingEquipmentVerifiedSnapshot proof)
 {
  if(!Active||Locked||Suspended||proof.Sequence<=observation||current is null)return false;
  var s=proof.State;
  if(!SameEntry(proof.RequestContext,current)||s.Owner!=proof.RequestContext.Owner||s.Owner.WorldRevision>current.Owner.WorldRevision||!NewTrainingEquipmentProtocol.SnapshotShape(s,current.Default1267,current.KillExperience))return false;
  observation=proof.Sequence;
  if(floor is{} before)
  {
   if(s.StoreRevision<before.StoreRevision)return false; // Late older read cannot erase a newer confirmed appearance.
   if(s.StoreRevision==before.StoreRevision&&!SameData(s,before))
   {Locked=true;Snapshot=null;ReadAttempted=true;Generation=checked(Generation+1);return false;}
  }
  if(Snapshot?.Equipped!=s.Equipped)Generation=checked(Generation+1);
  floor=s;Snapshot=s;return true;
 }
}
