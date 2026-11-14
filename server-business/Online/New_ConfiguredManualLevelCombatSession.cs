using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public sealed partial class NewConfiguredManualLevelCombatSession:INewConfiguredAll31CombatSession,INewConfiguredInventoryReaderFactory
{
 readonly object gate;readonly NewConfiguredManualLevelWorldSave save;readonly Func<NewConfiguredWorldPosition> position;
 readonly NewConfiguredWorldCatalog catalog;
 readonly WorldCombatCore core;readonly WorldCombatCore.OwnerHandle owner;readonly MapJournal journal;long lastRequest;
 // Internal exact owned journal, not a client-supplied authorization DTO.
 internal MapJournal TalkFamilyOwnedJournal
 {get{lock(gate){var s=save.Aggregate.Read();if(save.OwnerLease is null||!save.Aggregate.IsCurrentMapOwner(save.OwnerLease,journal,s.CharacterId,save.ConnectionGeneration,(uint)s.Position.MapId,s.Position.MapEpoch))throw new InvalidOperationException("talk_family_actual_map_owner_required");return journal;}}}

 // NEW readonly inventory factory. Never exposes the owned journal/lease or item writer.
 NewConfiguredInventoryReadAdapter INewConfiguredInventoryReaderFactory.CreateInventoryReader(object expectedHostGate,Func<NewConfiguredInventoryOwner> currentOwner)
 {
  lock(gate)
  {
   if(!ReferenceEquals(gate,expectedHostGate)||IsFaulted)throw new InvalidOperationException("inventory_actual_combat_owner_required");
   return new NewConfiguredInventoryReadAdapter(gate,save.Aggregate,save.OwnerLease??throw new InvalidOperationException("inventory_actual_owner_lease_required"),journal,currentOwner);
  }
 }
 bool OwnerAlive=>save.Aggregate.Read().PlayerLife is not {Hp:0};
 public bool IsFaulted=>observedPreparedOutcomeUnknown||preparedOutcomeUnknown||ordinarySchedulerFaulted||core.IsFaulted||save.IsFaulted;
 internal string OrdinaryLifeCheckpoint{get{lock(gate)return core.Checkpoint;}}
 public string InstanceId=>core.Snapshot().InstanceId;public string MapSubsetSha256=>core.Snapshot().MapSubsetSha256;
 public NewConfiguredManualLevelCombatSession(object gate,NewConfiguredManualLevelWorldSave save,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,Func<NewConfiguredWorldPosition> position,NewConfiguredWorldPosition entry,bool ordinaryWarningEnabled=false)
  :this(gate,save,catalog,population,position,entry,ordinaryWarningEnabled,null){}
 internal NewConfiguredManualLevelCombatSession(object gate,NewConfiguredManualLevelWorldSave save,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,Func<NewConfiguredWorldPosition> position,NewConfiguredWorldPosition entry,bool ordinaryWarningEnabled,NewConfiguredTravelAttempt? travelAttempt)
 {
  this.ordinaryWarningEnabled=ordinaryWarningEnabled;this.gate=gate;this.catalog=catalog;this.save=save;this.position=position;bool entering=true;
  NewConfiguredWorldPosition Current()=>entering?entry:position();
  var previous=save.Aggregate.Read();var scoped=CombatMapRegistry.ForMap(save.Registry,entry.ClientMapId);
  var geometry=new Geometry(catalog,Current);
  journal=save.Aggregate.PrepareMapEntry(save.OwnerLease!,previous,()=>new(previous.CharacterId,save.ConnectionGeneration,NewConfiguredQuest1201Save.Stored(Current()),OwnerAlive),geometry);
  travelAttempt?.Attach(journal,previous.Maps.ContainsKey(entry.ClientMapId)?"Resume":"Genesis",entry);
  try{
   if(previous.Maps.ContainsKey(entry.ClientMapId))core=WorldCombatCore.RestoreCommitted(scoped,previous.CharacterId,entry.MapEpoch,journal,geometry);
   else{
    var all=population.GetMap(entry.ClientMapId).ToDictionary(x=>x.EntityId);
    var roster=scoped.Monsters.Values.Select(row=>{
     if(!all.TryGetValue(row.EntityId,out var e)||!Matches(e,row))throw new InvalidDataException("all31_source_roster_mismatch");return new RuntimeMonsterObservation(row,1,true);
    }).ToArray();
    core=WorldCombatCore.CreateFresh(scoped,roster,entry.MapEpoch,previous.CharacterId,journal,geometry);
   }
   owner=core.BindAuthenticatedOwner(previous.CharacterId);if(!core.UpdateOwner(owner,entry.ClientMapId,entry.MapEpoch,entry.Revision,entry.X,entry.Z,OwnerAlive))throw new InvalidDataException("all31_initial_pose");
   entering=false;
  }catch{journal.Dispose();throw;}
 }
 static bool Matches(NewConfiguredEntity e,MonsterRow r)=>e.IsMonster&&e.EntityId==r.EntityId&&e.SourceId==r.SpawnId&&e.ClientMapId==r.MapId&&e.PrototypeId==r.PrototypeId&&e.ModelId==r.ModelId&&e.SourceTable==r.SourceTable&&e.Role==r.Role&&e.SourceMapType==r.SourceMapType&&e.SourceElite==r.SourceCharElite&&e.SourceRace==r.SourceCharRace&&e.Respawn==r.Respawn&&e.Heading==r.Heading&&e.SourceRecordSha256==r.BinarySpawnRowSha256&&e.X==r.X&&e.Y==r.Y&&e.Z==r.Z;
 void Refresh(){var p=position();if(!core.UpdateOwner(owner,p.ClientMapId,p.MapEpoch,p.Revision,p.X,p.Z,OwnerAlive)&&!core.RefreshOwnerPose(owner,p.ClientMapId,p.MapEpoch,p.Revision,p.X,p.Z,OwnerAlive))throw new InvalidOperationException("all31_owner_pose");}
 NewConfiguredOrdinaryReaction? pendingReaction;
 // NEW ordinary scheduling, not recovered GS multi-aggro rules. No identity whitelist.
 const int OrdinaryBatchBudget=16;
 sealed class OrdinaryRetaliator(uint entity,long generation,long playerLife,long nextAttack,long nextChase,bool proximity=false)
 {
  internal readonly bool Proximity=proximity;internal bool ReturnEligible=proximity;internal readonly uint EntityId=entity;internal readonly long Generation=generation,PlayerLife=playerLife;
  internal long NextAt=nextAttack,NextChaseAt=nextChase,LastAttackCheckOrder;
  internal readonly NewConfiguredOrdinaryChaseRoute Route=new();
 }
 sealed record OrdinaryScope(long Connection,uint Map,long Epoch,string Instance,long Life);
 readonly Dictionary<uint,OrdinaryRetaliator> retaliators=new();
 long nextOrdinaryBatchAt,ordinaryAttackCheckOrder;
 OrdinaryScope? ordinaryScope;bool ordinarySchedulerFaulted,ordinaryDispatching;
 void ClearOrdinaryRetaliators(){CancelOrdinaryWarning(Environment.TickCount64);foreach(var entry in retaliators.Values)entry.Route.Reset();retaliators.Clear();ordinaryScope=null;nextOrdinaryBatchAt=0;ordinaryAttackCheckOrder=0;ordinaryProximity.Reset();ordinaryReturn=null;ordinaryReturnStop=null;}
 void RetireOrdinary(uint entity,long? now=null){if(retaliators.Remove(entity,out var entry)){CancelOrdinaryWarning(now??Environment.TickCount64,entity);entry.Route.Reset();if(entry.Proximity)ordinaryProximity.Retire(entity,entry.Generation,entry.PlayerLife,now??Environment.TickCount64);}}
 bool ValidateOrdinaryScope()
 {
  var player=save.Aggregate.Read().PlayerLife;var p=position();var s=core.Snapshot();
  if(player is null||player.Hp<=0||s.MapId!=p.ClientMapId||s.MapEpoch!=p.MapEpoch){ClearOrdinaryRetaliators();return false;}
  var current=new OrdinaryScope(save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,s.InstanceId,player.LifeSequence);
  if(ordinaryScope is not null&&ordinaryScope!=current){ClearOrdinaryRetaliators();return false;}
  ordinaryScope=current;return true;
 }
 internal NewOrdinaryPlayerLifeMessage[] TryOrdinaryRetaliation(NewConfiguredOrdinaryPlayerLifeSession life,long monotonicMilliseconds)
 {
  lock(gate)
  {
   if(IsFaulted||!ValidateOrdinaryScope())return [];
   if(ordinaryWarningEnabled)WarningEnd(ordinaryWarning.Advance(monotonicMilliseconds));
   if(ordinaryDispatching)throw new InvalidOperationException("ordinary_retaliation_reentry");
   ordinaryDispatching=true;var messages=new List<NewOrdinaryPlayerLifeMessage>();
   try
   {
    foreach(var selected in retaliators.Values.Where(x=>x.NextAt<=monotonicMilliseconds||WarningCandidate(x)).OrderBy(x=>x.LastAttackCheckOrder).ThenBy(x=>x.EntityId).Take(OrdinaryBatchBudget).ToArray())
    {
     selected.LastAttackCheckOrder=ordinaryAttackCheckOrder=checked(ordinaryAttackCheckOrder+1);
     // Re-read after every previous damage commit: neither root nor target revision is reused.
     var root=save.Aggregate.Read();var player=root.PlayerLife;var p=position();var snapshot=core.Snapshot();
     if(player is null||player.Hp<=0||player.LifeSequence!=selected.PlayerLife){ClearOrdinaryRetaliators();break;}
     var target=snapshot.Targets.SingleOrDefault(t=>t.Identity.EntityId==selected.EntityId);
     if(target is null||target.Hp<=0||target.Generation!=selected.Generation||!NewConfiguredOrdinaryReactionSource.Eligible(target.Identity)){RetireOrdinary(selected.EntityId,monotonicMilliseconds);continue;}
     if(monotonicMilliseconds<selected.NextAt&&!WarningCandidate(selected))continue;
     var pose=HasOrdinaryPose?OrdinaryPose(target):new OrdinaryTargetPose(target.Identity.EntityId,target.Generation,target.Identity.X,target.Identity.Y,target.Identity.Z,target.Identity.Heading,false);
     var policy=NewConfiguredOrdinaryRetaliationPolicy.Current;double dx=pose.X-p.X,dz=pose.Z-p.Z;
     if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>policy.MaximumRange*policy.MaximumRange||!catalog.ContainsSegment(p.ClientMapId,pose.X,pose.Z,p.X,p.Z)){CancelOrdinaryWarning(monotonicMilliseconds,selected.EntityId);continue;}
     if(!WarningReady(selected,target,monotonicMilliseconds))continue;
     _=TalkFamilyOwnedJournal;save.Commit(p);
     double? directionX=null,directionZ=null;
     if(NewConfiguredOrdinaryReactionSource.TryDirection(pose.X,pose.Z,p.X,p.Z,out var facingX,out var facingZ)){directionX=facingX;directionZ=facingZ;}
     var permit=new NewOrdinaryRetaliationPermit(p.ClientMapId,p.MapEpoch,p.Revision,snapshot.InstanceId,player.LifeSequence,target.Identity.EntityId,target.Generation,target.Revision,policy.Damage,directionX,directionZ);
     var message=life.Damage(permit);messages.Add(message);
     if(WarningCandidate(selected)&&ordinaryWarning.Active is{} consumed)WarningEnd(ordinaryWarning.Consume(consumed,monotonicMilliseconds));
     if(message.State.Hp==0){ClearOrdinaryRetaliators();break;}
     if(!retaliators.TryGetValue(selected.EntityId,out var current)||!ReferenceEquals(current,selected)||!ValidateOrdinaryScope())throw new InvalidOperationException("ordinary_retaliation_mutated");
     selected.NextAt=checked(monotonicMilliseconds+policy.CooldownMilliseconds);
    }
    return messages.ToArray();
   }
   catch{ordinarySchedulerFaulted=true;ClearOrdinaryRetaliators();throw;}
   finally{ordinaryDispatching=false;}
  }
 }

 public NewConfiguredOrdinaryReaction? TakeOrdinaryReaction()
 {
  lock(gate){var r=pendingReaction;pendingReaction=null;if(r is null||IsFaulted)return null;var p=position();var s=core.Snapshot();
   if(r.MapId!=p.ClientMapId||r.MapEpoch!=p.MapEpoch||r.WorldRevision!=p.Revision||r.CombatInstanceId!=s.InstanceId||r.CombatRevision!=s.Revision||r.Checkpoint!=core.Checkpoint)return null;
   return r;
  }
 }
 public NewConfiguredAll31AttackResult Attack(NewConfiguredAll31Attack r)
 {
  lock(gate)
  {
   if(IsFaulted)throw new InvalidOperationException("ordinary_scheduler_faulted");
   if(PreparedStrikeBlocksOrdinaryAttack)return PreparedOrdinaryRejected(r);
   if(ObservedPreparedStrikeBlocksOrdinaryAttack)return ObservedPreparedOrdinaryRejected(r);
   return AttackOwned(r);
  }
 }
 private NewConfiguredAll31AttackResult AttackOwned(NewConfiguredAll31Attack r,ObservedCommitContext? observedContext=null)
 {
  lock(gate){if(IsFaulted)throw new InvalidOperationException("ordinary_scheduler_faulted");pendingReaction=null;var p=position();if(r.Version!=1||r.RequestSequence<=lastRequest||r.RequestSequence<=0)return Result("Rejected:request");lastRequest=r.RequestSequence;
   if(r.MapId!=p.ClientMapId||r.MapEpoch!=p.MapEpoch||r.WorldRevision!=p.Revision)return Result("Rejected:scope");
   if(!OwnerAlive)return Result("Rejected:player_dead");
   if(HasOrdinaryPose&&r.RuntimePoseRevision is not >0)return Result("Rejected:ordinary_pose_required");
   save.Commit(p);Refresh();var intent=new AttackIntent(r.RequestSequence,r.MapId,r.MapEpoch,r.WorldRevision,r.EntityId,r.Generation,r.TargetRevision);
   AttackOutcome outcome;
   if(observedContext is null)outcome=HasOrdinaryPose?core.AttackAtRuntimePose(owner,intent,r.RuntimePoseRevision!.Value):core.Attack(owner,intent);
   else
   {
    ObservedAttackRequest settlement;
    try{settlement=save.Aggregate.BindObservedSettlement(observedContext,save.OwnerLease!,TalkFamilyOwnedJournal,save.Aggregate.Read());}
    catch(XinWuLin.NewQuest1201.Persistence.QuestStoreConflictException){return Result("Rejected:observed_context");}
    if(observedContext.Original.Intent!=intent)return Result("Rejected:observed_intent");
    outcome=core.AttackObservedAtRuntimePose(owner,observedContext.Original,settlement,observedContext);
   }
   // Manual positive damage owns intent priority without resetting an existing retaliation cooldown.
   if(outcome.Code=="Committed"&&outcome.Damage>0)
   {
    CancelOrdinaryReturn(Environment.TickCount64,stop:true);
    if(retaliators.TryGetValue(r.EntityId,out var manuallyHit)&&manuallyHit.Generation==r.Generation)manuallyHit.ReturnEligible=EligibleOrdinaryHitReturn(outcome.Target);
   }
   // The journal has committed actual positive damage; rejected, zero-damage and lethal hits never produce facing.
   if(outcome.Code=="Committed"&&outcome.Damage>0&&outcome.Target is {Hp:>0} target&&NewConfiguredOrdinaryReactionSource.Eligible(target.Identity))
   {
    var player=save.Aggregate.Read().PlayerLife;
    if(player is {Hp:>0}&&ValidateOrdinaryScope()&&(!retaliators.TryGetValue(target.Identity.EntityId,out var existing)||existing.Generation!=target.Generation||existing.PlayerLife!=player.LifeSequence))
    {
     RetireOrdinary(target.Identity.EntityId);
     long now=Environment.TickCount64;
     retaliators[target.Identity.EntityId]=new(target.Identity.EntityId,target.Generation,player.LifeSequence,checked(now+NewConfiguredOrdinaryRetaliationPolicy.Current.FirstDelayMilliseconds),checked(now+OrdinaryChaseTickMilliseconds)){ReturnEligible=EligibleOrdinaryHitReturn(target)};
    }
    var snapshot=core.Snapshot();
    // This world owns exactly one authenticated character. No client chooses a target or supplies its coordinates.
    var pose=HasOrdinaryPose?OrdinaryPose(target):new OrdinaryTargetPose(target.Identity.EntityId,target.Generation,target.Identity.X,target.Identity.Y,target.Identity.Z,target.Identity.Heading,false);
    if(NewConfiguredOrdinaryReactionSource.TryDirection(pose.X,pose.Z,p.X,p.Z,out var dx,out var dz))pendingReaction=new(1,save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,snapshot.InstanceId,snapshot.Revision,core.Checkpoint,target.Identity.EntityId,target.Generation,target.Revision,target.Hp,r.RequestSequence,snapshot.CharacterId,dx,dz);
   }
   return Result(outcome.Code) with{SourceDamageOutcome=outcome.SourceDamageOutcome};
   NewConfiguredAll31AttackResult Result(string code)=>new(1,r.RequestSequence,p.ClientMapId,p.MapEpoch,p.Revision,code,core.Snapshot().InstanceId,core.Snapshot().Revision,core.Checkpoint);
  }
 }
 internal bool HasDueOrdinaryRespawn(){lock(gate)return !IsFaulted&&core.HasDueOrdinaryRespawn(position().MapEpoch);}
 public bool Tick(){lock(gate){var p=position();return core.Tick(p.MapEpoch).Code=="Committed";}}
 public NewConfiguredAll31HealthPage[] Health()
 {
  lock(gate){if(IsFaulted)throw new InvalidOperationException("all31_faulted_no_view");var s=core.Snapshot();var p=position();if(s.MapId!=p.ClientMapId||s.MapEpoch!=p.MapEpoch)throw new InvalidOperationException("all31_health_scope");
   var rows=s.Targets.Select(t=>new NewConfiguredAll31HealthRow(t.Identity.EntityId,t.Generation,$"{s.InstanceId}:{t.Identity.EntityId}:{t.Generation}",t.Revision,t.Hp,100)).ToArray();
   var whole=new NewConfiguredAll31HealthSnapshot(1,s.MapId,s.RuntimeMapId,s.MapEpoch,p.Revision,s.InstanceId,s.Revision,s.RegistrySha256,s.MapSubsetSha256,core.Checkpoint,rows);string sha=NewConfiguredAll31CombatProtocol.Hash(whole);int pages=Math.Max(1,(rows.Length+31)/32);
   if(pages>30||rows.Length>save.Registry.Budgets[s.MapId].MaximumRuntimeTargets)throw new InvalidDataException("all31_health_budget");
   return Enumerable.Range(0,pages).Select(i=>new NewConfiguredAll31HealthPage(1,s.MapId,s.RuntimeMapId,s.MapEpoch,p.Revision,s.InstanceId,s.Revision,s.RegistrySha256,s.MapSubsetSha256,core.Checkpoint,sha,i,pages,rows.Length,rows.Skip(i*32).Take(32).ToArray())).ToArray();
  }
 }
 public NewConfiguredEntityState[] ProjectRoster(NewConfiguredEntityState[] source)
 {
  lock(gate){var s=core.Snapshot();var targets=s.Targets.ToDictionary(x=>x.Identity.EntityId);int seen=0;var result=source.Select(x=>{
   if(!targets.TryGetValue(x.Entity.EntityId,out var t))return x;if(!Matches(x.Entity,t.Identity))throw new InvalidDataException("all31_roster_identity");seen++;return new NewConfiguredEntityState(x.Entity,t.Generation,t.Hp>0);
  }).ToArray();if(seen!=targets.Count)throw new InvalidDataException("all31_roster_missing");return result;}
 }
 public void Dispose(){lock(gate){RetirePreparedStrike("disposed");RetireObservedPreparedStrike("disposed");ClearOrdinaryRetaliators();ordinarySchedulerFaulted=true;core.Dispose();journal.Dispose();}}
 sealed class Geometry(NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition> position):IServerHitGeometry,IServerOrdinaryMovementGeometry
 {
  public bool AdmitsOrdinaryStep(HitSegment s){var p=position();return p.ClientMapId==s.MapId&&p.RuntimeMapId==1_000_000+s.MapId&&p.MapEpoch==s.MapEpoch&&catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}
  public bool Admits(HitSegment s){var p=position();if(p.ClientMapId!=s.MapId||p.RuntimeMapId!=1_000_000+s.MapId||p.MapEpoch!=s.MapEpoch||p.X!=s.OwnerX||p.Z!=s.OwnerZ)return false;return catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}
 }
}
