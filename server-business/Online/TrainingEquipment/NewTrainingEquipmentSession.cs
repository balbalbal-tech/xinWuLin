using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One authenticated ordinary owner. Source NPC read tokens are NEVER equipment capabilities.
// Prepare may persist only the actual server pose through the existing save chain; its cap is in-memory.
// Confirm alone mutates equipment in one Store CAS. Reads never write; no path clear or implicit grant.
internal sealed class NewTrainingEquipmentSession:IDisposable
{
 readonly NewDefault1267WorldSelection? selection;readonly NewDefault1267Agreement? agreement;
 internal NewDefault1267Agreement? Default1267=>agreement;
 internal NewKillExperienceAgreement? KillExperience {get;}
 internal string Mode=>NewTrainingEquipmentProtocol.ModeFor(agreement,KillExperience);
 readonly object gate;readonly NewConfiguredManualLevelWorldSave save;readonly AggregateLease lease;
 readonly Func<NewConfiguredWorldPosition> position;readonly Func<NewOrdinaryPlayerLifeState> life;
 readonly Func<NewConfiguredPopulationSnapshot> roster;readonly Func<bool> active;readonly Func<long> clock;
 readonly NewConfiguredNpcSourceCatalog npcSource;readonly string character;readonly long connection;
 bool closed,busy,faulted;long sequence,lastClock;Pending? pending;
 sealed record Pending(Guid Ticket,NewTrainingEquipmentAction Action,NewTrainingEquipmentOwner Owner,CombatQuestSnapshot Root,uint NpcEntity,long NpcGeneration,long Expires);
 internal NewTrainingEquipmentSession(object hostGate,NewConfiguredManualLevelWorldSave save,Func<NewConfiguredWorldPosition> position,Func<NewOrdinaryPlayerLifeState> life,Func<NewConfiguredPopulationSnapshot> roster,Func<bool> active,NewConfiguredNpcSourceCatalog source,Func<long>? milliseconds=null,NewDefault1267WorldSelection? default1267=null,NewKillExperienceAgreement? killExperience=null)
 {
  gate=hostGate;this.save=save;this.position=position;this.life=life;this.roster=roster;this.active=active;npcSource=source;clock=milliseconds??(()=>Environment.TickCount64);
  lease=save.OwnerLease??throw new InvalidOperationException("training_equipment_actual_owner_required");var s=save.Aggregate.Read();character=s.CharacterId;connection=save.ConnectionGeneration;
  selection=default1267;
  if(killExperience is not null&&(!NewKillExperienceAgreement.Shape(killExperience)||default1267 is not null||!save.Aggregate.IsKillExperienceProfile))throw new InvalidOperationException("training_equipment_kill_experience_root");
  KillExperience=killExperience;
  if(selection is not null)
  {
   if(!selection.Matches(save))throw new InvalidOperationException("training_equipment_default1267_selection");
   agreement=new(1,NewDefault1267Protocol.Mode,FreshCombatQuestStore.Default1267Schema,FreshCombatQuestStore.Default1267Profile,FreshCombatQuestStore.Default1267Manifest,selection.Identity);
  }
  if(!NewTrainingEquipmentProtocol.AgreementShape(agreement,KillExperience)||!save.Aggregate.IsTrainingDamageProfile||s.Equipment is null||FreshCombatQuestStore.TrainingDamagePolicySha256!=NewTrainingEquipmentProtocol.DamagePolicySha256||FreshCombatQuestStore.TrainingEquipmentPolicySha256!=NewTrainingEquipmentProtocol.PolicySha256||save.Aggregate.StorageSchemaVersion!=NewTrainingEquipmentProtocol.SchemaFor(agreement,KillExperience)||save.Aggregate.StorageProfileId!=NewTrainingEquipmentProtocol.ProfileFor(agreement,KillExperience))throw new InvalidOperationException("training_equipment_policy_profile");
 }
 internal bool IsFaulted=>faulted||save.IsFaulted;
 void RequireCurrent(){if(closed||IsFaulted||!active()||!ReferenceEquals(save.OwnerLease,lease)||save.ConnectionGeneration!=connection||selection is not null&&!selection.Matches(save)||save.Aggregate.StorageSchemaVersion!=NewTrainingEquipmentProtocol.SchemaFor(agreement,KillExperience)||save.Aggregate.StorageProfileId!=NewTrainingEquipmentProtocol.ProfileFor(agreement,KillExperience))throw new InvalidOperationException("owner_retired");}
 (CombatQuestSnapshot Root,NewConfiguredWorldPosition Position,NewOrdinaryPlayerLifeState Life,NewTrainingEquipmentSnapshot View) Capture()
 {
  RequireCurrent();var root=save.Aggregate.Read();var p=position();var l=life();var e=root.Equipment??throw new InvalidOperationException("missing_partition");
  if(root.CharacterId!=character||root.ConnectionGeneration!=connection||root.Position.MapId!=p.ClientMapId||root.Position.MapEpoch!=p.MapEpoch||root.Position.Revision>p.Revision||l.Scope.CharacterId!=character||l.Scope.ConnectionGeneration!=connection||l.Scope.MapId!=p.ClientMapId||l.Scope.MapEpoch!=p.MapEpoch||l.WorldRevision!=p.Revision||l.StoreRevision!=root.StoreRevision||l.AggregateSha256!=root.AggregateSha256)throw new InvalidOperationException("actual_owner_scope");
  var view=new NewTrainingEquipmentSnapshot(new(character,connection,p.ClientMapId,p.MapEpoch,p.Revision,l.LifeSequence),save.Aggregate.StorageSchemaVersion,save.Aggregate.StorageProfileId,FreshCombatQuestStore.TrainingEquipmentPolicySha256,root.StoreRevision,root.AggregateSha256,root.InventorySha256,NewTrainingEquipmentProtocol.RawKey,NewTrainingEquipmentProtocol.DisplayItemType,root.Inventory.GetValueOrDefault(NewTrainingEquipmentProtocol.RawKey),e.ClaimReceipt is not null,e.Equipped,e.ClaimReceipt?.ReceiptSha256??"",e.LastOperationReceipt?.ReceiptSha256??"",FreshCombatQuestStore.TrainingDamagePolicySha256,save.Aggregate.CurrentTrainingBaseDamage,save.Aggregate.CurrentTrainingAttackRange.Minimum,save.Aggregate.CurrentTrainingAttackRange.Maximum){Default1267=agreement,KillExperience=KillExperience};
  RequireCurrent();if(!ReferenceEquals(save.Aggregate.Read(),root)||position()!=p||life()!=l||!NewTrainingEquipmentProtocol.SnapshotShape(view,agreement,KillExperience))throw new InvalidOperationException("snapshot_changed");return(root,p,l,view);
 }
 long Now(){long n=clock();if(n<0||n<lastClock)throw new InvalidOperationException("clock_regression");lastClock=n;return n;}
 long RequireClaimContact(NewConfiguredWorldPosition p,uint entity,long? expectedGeneration=null)
 {
  if(entity!=NewTrainingEquipmentProtocol.TrainingNpcEntity||p.ClientMapId!=NewTrainingEquipmentProtocol.TrainingNpcMap)throw new InvalidOperationException("claim_npc");
  var pop=roster();if(pop.ClientMapId!=p.ClientMapId||pop.MapEpoch!=p.MapEpoch)throw new InvalidOperationException("claim_roster");
  var actor=pop.Entities.SingleOrDefault(x=>x.Entity.EntityId==entity);if(actor is null||!actor.Alive||actor.Generation<1||expectedGeneration.HasValue&&actor.Generation!=expectedGeneration.Value)throw new InvalidOperationException("claim_generation");
  var e=actor.Entity;npcSource.RequireEntity(e);
  if(e.ClientMapId!=NewTrainingEquipmentProtocol.TrainingNpcMap||e.SourceId!=NewTrainingEquipmentProtocol.TrainingNpcSpawn||e.PrototypeId!=NewTrainingEquipmentProtocol.TrainingNpcPrototype||e.SourceRecordSha256!=NewTrainingEquipmentProtocol.TrainingNpcSourceRowSha256||!e.IsNpc)throw new InvalidOperationException("claim_source");
  double dx=p.X-e.X,dz=p.Z-e.Z;if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>NewTrainingEquipmentProtocol.TrainingNpcContactDistance*NewTrainingEquipmentProtocol.TrainingNpcContactDistance)throw new InvalidOperationException("claim_contact");return actor.Generation;
 }
 static bool SameEquipment(TrainingEquipmentState? a,TrainingEquipmentState? b)=>a is not null&&b is not null&&a.Revision==b.Revision&&a.ClaimReceipt==b.ClaimReceipt&&a.WeaponItemKey==b.WeaponItemKey&&a.Instance==b.Instance&&!a.Operations.IsDefault&&!b.Operations.IsDefault&&a.Operations.SequenceEqual(b.Operations);
 static void RequireAction(NewTrainingEquipmentAction action,NewTrainingEquipmentSnapshot s)
 {
  if(action==NewTrainingEquipmentAction.Claim?s.Claimed||s.OwnedQuantity!=0:!s.Claimed||s.OwnedQuantity!=1||(action==NewTrainingEquipmentAction.Equip?s.Equipped:!s.Equipped))throw new InvalidOperationException("already_or_not_owned");
 }
 NewTrainingEquipmentReply Reject(long id,string code,NewTrainingEquipmentSnapshot? s=null)=>new(1,Mode,id,false,"Rejected:"+code,s){Default1267=agreement,KillExperience=KillExperience};
 internal NewTrainingEquipmentReply Handle(NewTrainingEquipmentRequest r)
 {
  lock(gate)
  {
   if(!NewTrainingEquipmentProtocol.Shape(r,agreement,KillExperience))throw new InvalidDataException("training_equipment_wire_shape");
   if(busy||closed||IsFaulted)return Reject(r.RequestId,"closed_or_unknown");busy=true;bool publishing=false;
   try
   {
    var c=Capture();
    // Wrong-owner high sequences do not poison the live owner's watermark or ticket.
    if(r.Owner!=c.View.Owner)return Reject(r.RequestId,"owner_scope");
    if(r.RequestId<=sequence)return Reject(r.RequestId,"request_replay",c.View);sequence=r.RequestId;
    if(r.Operation==NewTrainingEquipmentOperation.Read)return new(1,Mode,r.RequestId,true,"state",c.View){Default1267=agreement,KillExperience=KillExperience};
    if(r.Operation==NewTrainingEquipmentOperation.Cancel){pending=null;return new(1,Mode,r.RequestId,true,"cancelled",c.View){Default1267=agreement,KillExperience=KillExperience};}
    if(c.Life.Hp<=0){pending=null;return Reject(r.RequestId,"player_dead",c.View);}
    if(r.ExpectedStoreRevision!=c.Root.StoreRevision||r.ExpectedAggregateSha!=c.Root.AggregateSha256){pending=null;return Reject(r.RequestId,"root_or_pose_stale",c.View);}
    RequireAction(r.Action,c.View);
    if(r.Operation==NewTrainingEquipmentOperation.Prepare)
    {
     pending=null;long generation=r.Action==NewTrainingEquipmentAction.Claim?RequireClaimContact(c.Position,r.NpcEntity):0;
     // NPC Open can stop a normal path before its final arrival commit. Only an explicit
     // validated Prepare may checkpoint that actual pose; never trust client coordinates.
     if(c.Root.Position!=NewConfiguredQuest1201Save.Stored(c.Position))
     {
      var before=c;publishing=true;save.Commit(c.Position);c=Capture();
      if(c.View.Owner!=before.View.Owner||c.Root.Position!=NewConfiguredQuest1201Save.Stored(c.Position)||c.Root.StoreRevision!=checked(before.Root.StoreRevision+1)||c.Root.InventorySha256!=before.Root.InventorySha256||!SameEquipment(c.Root.Equipment,before.Root.Equipment))throw new InvalidOperationException("pose_commit_uncertain");
      publishing=false;RequireAction(r.Action,c.View);
      if(r.Action==NewTrainingEquipmentAction.Claim)_=RequireClaimContact(c.Position,r.NpcEntity,generation);
     }
     long expires=checked(Now()+NewTrainingEquipmentProtocol.CapabilityLifetimeMilliseconds);var ticket=Guid.NewGuid();pending=new(ticket,r.Action,r.Owner,c.Root,r.NpcEntity,generation,expires);
     if(Capture().View!=c.View){pending=null;return Reject(r.RequestId,"prepare_changed");}
     return new(1,Mode,r.RequestId,true,"prepared",c.View,new(ticket,r.Action,NewTrainingEquipmentProtocol.CapabilityLifetimeMilliseconds,NewTrainingEquipmentProtocol.Notice)){Default1267=agreement,KillExperience=KillExperience};
    }
    if(c.Root.Position!=NewConfiguredQuest1201Save.Stored(c.Position)){pending=null;return Reject(r.RequestId,"pose_stale",c.View);}
    var cap=pending;pending=null;
    if(cap is null||cap.Ticket!=r.Ticket||cap.Action!=r.Action||cap.Owner!=r.Owner||cap.NpcEntity!=r.NpcEntity||!ReferenceEquals(cap.Root,c.Root)||Now()>=cap.Expires)return Reject(r.RequestId,"ticket_stale_or_expired",c.View);
    if(r.Action==NewTrainingEquipmentAction.Claim)_=RequireClaimContact(c.Position,r.NpcEntity,cap.NpcGeneration);
    if(Capture().View!=c.View||Now()>=cap.Expires)return Reject(r.RequestId,"confirm_changed");
    string operation=Guid.NewGuid().ToString("N");publishing=true;
    var after=r.Action switch{NewTrainingEquipmentAction.Claim=>save.Aggregate.ClaimTrainingWeapon(lease,c.Root,operation),NewTrainingEquipmentAction.Equip=>save.Aggregate.EquipTrainingWeapon(lease,c.Root,operation),NewTrainingEquipmentAction.Unequip=>save.Aggregate.UnequipTrainingWeapon(lease,c.Root,operation),_=>throw new InvalidOperationException("action")};
    var committed=Capture();var receipt=after.Equipment?.LastOperationReceipt;
    if(!ReferenceEquals(after,committed.Root)||committed.View.Owner!=c.View.Owner||after.StoreRevision!=checked(c.Root.StoreRevision+1)||after.AggregateSha256==c.Root.AggregateSha256||receipt?.OperationId!=operation||receipt.BeforeAggregateSha256!=c.Root.AggregateSha256||receipt.Kind!=r.Action.ToString()||receipt.StoreRevision!=after.StoreRevision)throw new InvalidOperationException("commit_uncertain");
    publishing=false;return new(1,Mode,r.RequestId,true,"committed",committed.View){Default1267=agreement,KillExperience=KillExperience};
   }
   catch(QuestStoreConflictException){pending=null;if(publishing&&save.IsFaulted){faulted=true;return Reject(r.RequestId,"outcome_unknown");}return Reject(r.RequestId,"root_conflict");}
   catch(InvalidOperationException){pending=null;if(publishing){faulted=true;return Reject(r.RequestId,"outcome_unknown");}return Reject(r.RequestId,"not_ready_or_ineligible");}
   catch{pending=null;faulted=true;return Reject(r.RequestId,"outcome_unknown");}
   finally{busy=false;}
  }
 }
 internal void Invalidate(){lock(gate){pending=null;}}
 public void Dispose(){lock(gate){pending=null;closed=true;}}
}
