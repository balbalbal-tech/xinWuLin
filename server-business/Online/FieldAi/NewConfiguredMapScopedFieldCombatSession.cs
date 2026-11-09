using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Constructed by Serve ONLY after actual access-token authorization, and only for explicit NEW save profile.
// Session has no client-created authority fields. Roster completion is called after every real ACK.
internal sealed class NewConfiguredMapScopedFieldCombatSession:INewConfiguredFieldRuntimeSession,INewConfiguredInventoryReaderFactory
{
 readonly object gate;readonly NewConfiguredManualLevelWorldSave save;readonly NewConfiguredWorldCatalog catalog;
 readonly Func<NewConfiguredWorldPosition> position;readonly WorldCombatCore core;readonly WorldCombatCore.OwnerHandle owner;
 readonly MapJournal journal;readonly AggregateLease lease;readonly long connection,epoch;readonly string character;
 readonly NewMapScopedFieldRuntimePoseSource poseSource;readonly NewMapScopedFieldPolicySet configuration;readonly TimeProvider time;
 readonly uint mapId;readonly bool windupPresentationEnabled;
 NewConfiguredPopulationSession? acknowledgedRoster;NewMapScopedFieldAiController? ai;NewMapScopedFieldSkillDispatch? dispatch;
 NewMapScopedPlayerHealthAuthority? playerHealth;readonly Queue<NewFieldPlayerContact> playerContacts=new();
 readonly Dictionary<uint,(NewMapScopedFieldAiController.WindupIntent Intent,long Sequence)> windupCueBindings=new();
 readonly Dictionary<uint,(long Sequence,NewFieldMonsterSkillCue Cue)> cues=new();readonly HashSet<uint> moving=new();
 // Client observation is a recent-presentation fence, never the geometry used for damage.
 const int PublishedPoseWindowMilliseconds=750,MaximumPublishedPosesPerEntity=16;
 sealed record PublishedPose(long Generation,long TargetRevision,long PoseRevision,long Timestamp);
 readonly Dictionary<uint,List<PublishedPose>> published=new();
 long lastRequest,lastPoll,frameSequence,cueSequence,lastPublicationTimestamp;bool disposed;

 // NEW readonly inventory factory. Never exposes the owned journal/lease or item writer.
 NewConfiguredInventoryReadAdapter INewConfiguredInventoryReaderFactory.CreateInventoryReader(object expectedHostGate,Func<NewConfiguredInventoryOwner> currentOwner)
 {
  lock(gate)
  {
   if(!ReferenceEquals(gate,expectedHostGate)||IsFaulted||!CurrentOwner()||!RosterReady)throw new InvalidOperationException("inventory_actual_combat_owner_required");
   return new NewConfiguredInventoryReadAdapter(gate,save.Aggregate,lease,journal,currentOwner);
  }
 }
 public bool IsFaulted=>core.IsFaulted||save.IsFaulted||ai?.IsRetired==true||playerHealth?.IsRetired==true;
 public string InstanceId=>core.Snapshot().InstanceId;public string MapSubsetSha256=>core.Snapshot().MapSubsetSha256;
 internal bool RosterReady=>acknowledgedRoster is not null&&!acknowledgedRoster.IsClosed&&ai is not null&&!disposed;
 internal NewConfiguredMapScopedFieldCombatSession(object gate,NewConfiguredManualLevelWorldSave save,NewConfiguredWorldCatalog catalog,
  NewConfiguredPopulationCatalog population,Func<NewConfiguredWorldPosition> position,NewConfiguredWorldPosition entry,TimeProvider? time=null,bool windupPresentationEnabled=false)
 {
  mapId=entry.ClientMapId;
  if(!Monitor.IsEntered(gate))throw new InvalidOperationException("field_session_shared_host_gate_required");
  if(!save.IsRuntimeMapScopedProfile||save.OwnerLease is null||save.ConnectionGeneration<1||entry.ClientMapId!=mapId||catalog.RequirePlayable(mapId).ExperimentalNavigation is not null)throw new InvalidOperationException("field_real_authorized_fresh_profile_required");
  configuration=save.MapScopedFieldConfiguration?.RequireMap(mapId)??throw new InvalidOperationException("field_explicit_configuration_required");if(!configuration.Enabled)throw new InvalidOperationException("field_disabled");
  if(windupPresentationEnabled&&save.PlayerHealthConfiguration?.HitInterruptEnabled!=true)throw new InvalidOperationException("windup_presentation_session_policy");this.windupPresentationEnabled=windupPresentationEnabled;
  this.gate=gate;this.save=save;this.catalog=catalog;this.position=position;this.time=time??TimeProvider.System;
  lease=save.OwnerLease;connection=save.ConnectionGeneration;epoch=entry.MapEpoch;var previous=save.Aggregate.Read();character=previous.CharacterId;
  bool entering=true;NewConfiguredWorldPosition Current()=>entering?entry:position();
  var scoped=CombatMapRegistry.ForRuntimePrototypeFieldMap(save.Registry,save.Aggregate.RuntimeMapPolicies!.RequireMap(mapId));var geometry=new Geometry(catalog,Current);poseSource=new(gate);
  journal=save.Aggregate.PrepareRuntimeFieldMapEntry(lease,previous,()=>new(character,connection,NewConfiguredQuest1201Save.Stored(Current()),!disposed),geometry,poseSource);
  try
  {
   if(previous.Maps.ContainsKey(mapId))core=WorldCombatCore.RestoreRuntimePrototypeField(scoped,character,epoch,journal,geometry,poseSource,this.time);
   else
   {
    var all=population.GetMap(mapId).ToDictionary(x=>x.EntityId);var roster=scoped.Monsters.Values.Select(row=>{
     if(!all.TryGetValue(row.EntityId,out var e)||!Matches(e,row))throw new InvalidDataException("field_source_roster_mismatch");return new RuntimeMonsterObservation(row,1,true);
    }).ToArray();core=WorldCombatCore.CreateRuntimePrototypeField(scoped,roster,epoch,character,journal,geometry,poseSource,this.time);
   }
   owner=core.BindAuthenticatedOwner(character);if(!core.UpdateOwner(owner,mapId,epoch,entry.Revision,entry.X,entry.Z,true))throw new InvalidOperationException("field_initial_owner_pose");entering=false;
  }catch{journal.Dispose();throw;}
 }
 static bool Matches(NewConfiguredEntity e,MonsterRow r)=>e.IsMonster&&e.EntityId==r.EntityId&&e.SourceId==r.SpawnId&&e.ClientMapId==r.MapId&&e.PrototypeId==r.PrototypeId&&e.ModelId==r.ModelId&&e.SourceTable==r.SourceTable&&e.Role==r.Role&&e.SourceMapType==r.SourceMapType&&e.SourceElite==r.SourceCharElite&&e.SourceRace==r.SourceCharRace&&e.Respawn==r.Respawn&&e.Heading==r.Heading&&e.SourceRecordSha256==r.BinarySpawnRowSha256&&e.X==r.X&&e.Y==r.Y&&e.Z==r.Z;
 bool CurrentOwner()=>!disposed&&ReferenceEquals(save.OwnerLease,lease)&&save.ConnectionGeneration==connection&&save.Aggregate.IsCurrentMapOwner(lease,journal,character,connection,mapId,epoch);
 NewFieldAiOwner OwnerFrame()
 {
  if(!Monitor.IsEntered(gate))throw new InvalidOperationException("field_provider_host_gate");var p=position();
  return new(lease,connection,character,p,!disposed,CurrentOwner(),acknowledgedRoster is not null&&!acknowledgedRoster.IsClosed&&acknowledgedRoster.ClientMapId==mapId&&acknowledgedRoster.MapEpoch==epoch,playerHealth?.IsAlive??true);
 }
 internal void CompleteRosterAcknowledgement(NewConfiguredPopulationSession actors)
 {
  lock(gate)
  {
   if(disposed||acknowledgedRoster is not null||!CurrentOwner()||actors.IsClosed||actors.ClientMapId!=mapId||actors.MapEpoch!=epoch)throw new InvalidOperationException("field_full_roster_ack_scope_once");
   _=ProjectRoster(actors.Snapshot().Entities);acknowledgedRoster=actors;
   try{ai=new(gate,core,owner,catalog,lease,connection,OwnerFrame,configuration,time);poseSource.Attach(ai);dispatch=new(ai,configuration);}
   catch{disposed=true;ai?.Dispose();core.Dispose();journal.Dispose();throw;}
  }
 }
 // Optional explicitly negotiated NEW map-owned session health; absence remains cue-only.
 internal void EnablePlayerHealth(NewFieldPlayerHealthConfiguration policy,long lifeSequence=1)=>EnablePlayerHealth(policy,lifeSequence,0);
 internal void EnablePlayerHealth(NewFieldPlayerHealthConfiguration policy,long lifeSequence,long transferSequence)
 {lock(gate){Ready();if(playerHealth is not null)throw new InvalidOperationException("player_health_enable_once");policy.RequireBundle(save.MapScopedFieldConfiguration!);playerHealth=new(gate,ai!,configuration,policy,lifeSequence,transferSequence);BindProactiveAfterHealth();}}
 void BindProactiveAfterHealth()
 {if(save.ProactiveConfiguration is {} config)ai!.ConfigureProactive(gate,configuration,config.ForMember(configuration));}
 internal NewPlayerHealthState? PlayerHealthSnapshot(){lock(gate){Ready();return playerHealth?.Snapshot();}}
 internal bool PlayerAlive{get{lock(gate)return playerHealth?.IsAlive??(save.PlayerHealthConfiguration is null);}}
 internal NewFieldPlayerContact[] DrainPlayerContacts(){lock(gate){Ready();var all=playerContacts.ToArray();playerContacts.Clear();return all;}}
 internal bool TryBeginPlayerRevive(NewPlayerHealthReviveRequest request,out NewFieldPlayerReviveIntent? intent)
 {lock(gate){intent=null;Ready();return playerHealth is not null&&playerHealth.TryBeginRevive(request,out intent);}}
 internal void RetirePlayerAfterReviveEntry(NewFieldPlayerReviveIntent intent,NewConfiguredMapScopedFieldCombatSession next)
 {
  lock(gate)
  {
   if(playerHealth is null||!playerHealth.OwnsPendingRevive(intent)||next is null||ReferenceEquals(next,this)||!ReferenceEquals(next.gate,gate)||!ReferenceEquals(next.save,save)||!ReferenceEquals(next.lease,lease)||next.connection!=connection||next.mapId!=mapId||!ReferenceEquals(next.configuration,configuration)||epoch==long.MaxValue||next.epoch!=epoch+1||!next.RosterReady||!next.CurrentOwner())throw new InvalidOperationException("player_health_real_revive_entry_required");
   var p=next.position();var expected=catalog.Entry(mapId,next.epoch,checked(intent.Proof.PreviousWorldRevision+1));var hp=next.playerHealth?.Snapshot();
   if(p!=expected||save.Position!=expected||hp is null||hp.Scope.MapId!=mapId||hp.Scope.RuntimeMapId!=1_000_000+mapId||hp.Scope.ConnectionGeneration!=connection||hp.Scope.InstanceId!=intent.Proof.PreviousScope.InstanceId||hp.Scope.MapEpoch!=next.epoch||hp.LifeSequence!=intent.NextLifeSequence||hp.HealthRevision!=1||hp.Hp!=100||hp.DeathNonce!="")throw new InvalidOperationException("player_health_revive_safe_entry_and_life");
   playerHealth.RetireAfterReviveEntry(intent);
  }
 }
 void Ready()
 {
  var p=position();if(!RosterReady||!CurrentOwner()||IsFaulted||p.ClientMapId!=mapId||p.RuntimeMapId!=(1_000_000+mapId)||p.MapEpoch!=epoch)throw new InvalidOperationException("field_current_owner_ack_required");
 }
 internal void RequireTravelOwner(NewConfiguredWorldPosition expected,bool allowPlayerHealth=false)
 {lock(gate){Ready();if(position()!=expected||playerHealth is not null&&(!allowPlayerHealth||!PlayerAlive)||allowPlayerHealth&&playerHealth is null)throw new InvalidOperationException("field_travel_current_pair_health_owner_required");}}
 internal NewMapScopedPlayerHealthAuthority.TransferTicket BeginPlayerTransfer(NewConfiguredWorldTravelProposal proposal,long sequence)
 {
  lock(gate){Ready();if(playerHealth is null||playerContacts.Count!=0||position()!=proposal.Before)throw new InvalidOperationException("player_health_transfer_published_source_required");var bundle=save.MapScopedFieldConfiguration!;return playerHealth.BeginTransfer(bundle,bundle.RequireMap(proposal.After.ClientMapId),proposal,sequence);}
 }
 internal NewPlayerHealthMessage CompletePlayerTransfer(NewMapScopedPlayerHealthAuthority.TransferTicket ticket)
 {
  lock(gate)
  {
   Ready();if(playerHealth is not null||save.PlayerHealthConfiguration is not{} policy||!ReferenceEquals(ticket.Bundle,save.MapScopedFieldConfiguration)||!ReferenceEquals(ticket.Lease,lease)||position()!=ticket.Proposal.After||save.Position!=ticket.Proposal.After)throw new InvalidOperationException("player_health_transfer_real_committed_target_required");
   playerHealth=NewMapScopedPlayerHealthAuthority.AdoptTransfer(gate,ai!,configuration,policy,ticket,out var message);BindProactiveAfterHealth();return message;
  }
 }
 internal void RequirePreparedTravelEntry(object expectedGate,NewConfiguredManualLevelWorldSave expectedSave,NewConfiguredWorldPosition entry)
 {lock(gate){if(!ReferenceEquals(gate,expectedGate)||!ReferenceEquals(save,expectedSave)||disposed||RosterReady||IsFaulted||entry.ClientMapId!=mapId||entry.MapEpoch!=epoch||!CurrentOwner())throw new InvalidOperationException("field_travel_owned_unacknowledged_entry_required");}}
 public NewConfiguredAll31AttackResult Attack(NewConfiguredAll31Attack r)
 {
  lock(gate)
  {
   var p=position();NewConfiguredAll31AttackResult Result(string c)=>new(1,r.RequestSequence,p.ClientMapId,p.MapEpoch,p.Revision,c,InstanceId,core.Snapshot().Revision,core.Checkpoint);
   if(!RosterReady||!CurrentOwner()||IsFaulted)return Result("Rejected:field_owner_ack");
   if(!PlayerAlive)return Result("Rejected:player_dead");
   if(r.Version!=1||r.RequestSequence<=lastRequest||r.RequestSequence<=0)return Result("Rejected:request");lastRequest=r.RequestSequence;
   if(r.MapId!=mapId||r.MapEpoch!=epoch||r.WorldRevision!=p.Revision)return Result("Rejected:scope");
   if(r.RuntimePoseRevision is null or <1)return Result("Rejected:runtime_pose_required");
   var target=ai!.Snapshot().SingleOrDefault(x=>x.EntityId==r.EntityId);
   if(target is null||target.Generation!=r.Generation||target.TargetRevision!=r.TargetRevision)return Result("Rejected:life_revision");
   if(r.RuntimePoseRevision>target.PoseRevision||!WasRecentlyPublished(r.EntityId,r.Generation,r.TargetRevision,r.RuntimePoseRevision.Value))return Result("Rejected:runtime_pose_observation");
   // Persist the actual live owner before Core/journal validation; never fake or snap owner coordinates.
   save.Commit(p);var outcome=ai!.PlayerAttack(new(r.RequestSequence,r.MapId,r.MapEpoch,r.WorldRevision,r.EntityId,r.Generation,r.TargetRevision),target.PoseRevision,out var feedback);
   return Result(outcome.Code) with{WindupFeedback=feedback};
  }
 }
 // Called once each actual Host movement loop, even while the player's live pose differs from the saved root.
 internal void TickRuntime()
 {
  lock(gate)
  {
   Ready();if(save.PlayerHealthConfiguration is not null&&playerHealth is null)return;var before=ai!.Snapshot().ToDictionary(x=>x.EntityId);ai.Tick();if(ai.IsRetired)throw new InvalidOperationException("field_owner_retired");
   var after=ai.Snapshot();moving.Clear();foreach(var pose in after)if(before.TryGetValue(pose.EntityId,out var old)&&(pose.X!=old.X||pose.Z!=old.Z))moving.Add(pose.EntityId);
   bool windup=save.PlayerHealthConfiguration?.WindupImpactEnabled==true&&playerHealth is not null;
   if(windup)
   {
    // Resolve due exact intents first. Pending start cues never produce fake health events.
    foreach(var intent in ai.PendingWindupIntents())
     if(playerHealth!.TryWindupImpact(intent,out var impact)&&EnqueuePlayerContact(impact!,false))break;
   }
   foreach(var pose in after)
   {
    if(playerHealth is not null&&!playerHealth.IsAlive)break;
    var permit=ai.TryIssueStrike(pose.EntityId);if(permit is null)continue;
    if(playerHealth is null){if(dispatch!.TryCreateCue(permit,out var cue))cues[pose.EntityId]=(checked(++cueSequence),cue!);}
    else if(windup)
    {
     if(playerHealth.TryBeginWindup(permit,out var intent,out var cue))
     {
      cues[pose.EntityId]=(checked(++cueSequence),cue!);
      if(windupPresentationEnabled)windupCueBindings[pose.EntityId]=(intent!,cueSequence);
      // A configured zero windup can resolve this tick; ordinary positive delay cannot.
      if(playerHealth.TryWindupImpact(intent!,out var contact)&&EnqueuePlayerContact(contact!,false))break;
     }
    }
    else if(playerHealth.TryContact(permit,out var contact)&&EnqueuePlayerContact(contact!,true))break;
   }
   if(windupPresentationEnabled){var pending=ai.PendingWindupIntents();foreach(var id in windupCueBindings.Keys.ToArray())if(!pending.Any(x=>ReferenceEquals(x,windupCueBindings[id].Intent)))windupCueBindings.Remove(id);}
   Prune(after,position());
  }
 }
 // Return true on lethal damage; exact Host drain sends only actual impact After states.
 bool EnqueuePlayerContact(NewFieldPlayerContact contact,bool publishInstantCue)
 {
  if(playerContacts.Count>=16)throw new InvalidOperationException("player_health_event_budget");playerContacts.Enqueue(contact);
  if(contact.Died){cues.Clear();windupCueBindings.Clear();published.Clear();moving.Clear();_=ai!.TryObserveHealthOwner(out _);return true;}
  if(publishInstantCue)cues[contact.Cue.ServerObservation.EntityId]=(checked(++cueSequence),contact.Cue);
  return false;
 }
 void Prune(NewFieldAiPose[] poses,NewConfiguredWorldPosition p)
 {
  var current=poses.ToDictionary(x=>x.EntityId);
  foreach(var id in cues.Keys.ToArray())
  {
   var c=cues[id].Cue.ServerObservation;
   if(!current.TryGetValue(id,out var t)||c.InstanceId!=InstanceId||c.MapId!=mapId||c.MapEpoch!=epoch||c.ConnectionGeneration!=connection||c.WorldRevision!=p.Revision||c.Generation!=t.Generation||c.TargetRevision!=t.TargetRevision||c.PoseRevision!=t.PoseRevision||!ai!.TryGetCueAgeMilliseconds(c,out _))cues.Remove(id);
  }
 }
 internal NewFieldMapScopedFramePart[] Poll(NewFieldMapScopedPoll poll,bool windupPresentation=false)
 {
  lock(gate)
  {
   NewConfiguredMapScopedFieldPresentation.Validate(poll);Ready();if(windupPresentation!=windupPresentationEnabled)throw new InvalidOperationException("windup_presentation_session_not_mutual");var p=position();var scope=poll.Scope;
   if(poll.RequestId<=lastPoll||scope.ConnectionGeneration!=connection||scope.MapId!=mapId||scope.RuntimeMapId!=p.RuntimeMapId||scope.MapEpoch!=epoch||poll.WorldRevision!=p.Revision||scope.InstanceId!=InstanceId||scope.PolicyIdentity!=configuration.Identity||poll.AfterCueSequence>cueSequence)throw new InvalidOperationException("field_map_scoped_poll_stale_scope");
   lastPoll=poll.RequestId;NewMapScopedFieldAiController.WindupPresentationObservation[]? observed=null;
   if(windupPresentation){if(save.PlayerHealthConfiguration?.HitInterruptEnabled!=true||!ai!.TryObserveWindupPresentation(out observed))throw new InvalidOperationException("windup_presentation_observation_failed");}
   var poses=ai!.Snapshot();Prune(poses,p);if(ai.IsRetired)throw new InvalidOperationException("field_owner_retired");
   var wire=poses.Select(t=>{var selected=configuration.Actors[t.EntityId];return new NewFieldMapScopedPose(t.EntityId,selected.Identity.PrototypeId,selected.Identity.ModelId,t.Generation,t.TargetRevision,t.PoseRevision,t.X,t.Z,moving.Contains(t.EntityId),selected.Presentation.MotionKind,selected.Presentation.PresentationKind);}).ToArray();
   var visible=new List<NewFieldMapScopedCue>();foreach(var saved in cues.Values.OrderBy(x=>x.Sequence))
   {
    var c=saved.Cue;if(saved.Sequence<=poll.AfterCueSequence||!ai.TryGetCueAgeMilliseconds(c.ServerObservation,out int age))continue;
    var o=c.ServerObservation;var selected=configuration.Actors[o.EntityId];visible.Add(new(saved.Sequence,o.EntityId,o.Generation,o.TargetRevision,o.PoseRevision,c.DisplaySpellId,c.SourceLevelRecordId,c.Animation,selected.Presentation.PresentationKind,age,c.NewWindupMilliseconds,c.NewRecoveryMilliseconds));
   }
   NewFieldWindupPresentationRow[]? windups=null;
   if(observed is not null){windups=observed.Select(o=>{var id=o.Intent.Start.EntityId;if(!windupCueBindings.TryGetValue(id,out var b)||!ReferenceEquals(b.Intent,o.Intent))throw new InvalidOperationException("windup_presentation_start_binding");var pose=wire.Single(x=>x.EntityId==id);if(pose.Generation!=o.Pose.Generation||pose.TargetRevision!=o.Pose.TargetRevision||pose.PoseRevision!=o.Pose.PoseRevision)throw new InvalidOperationException("windup_presentation_atomic_pose");return new NewFieldWindupPresentationRow(id,pose.Generation,pose.TargetRevision,pose.PoseRevision,o.Intent.PlayerLife,o.Intent.IntentId,b.Sequence,o.ElapsedMilliseconds,o.RemainingMilliseconds);}).ToArray();foreach(var id in windupCueBindings.Keys.Except(windups.Select(x=>x.EntityId)).ToArray())windupCueBindings.Remove(id);}
   var parts=NewConfiguredMapScopedFieldPresentation.Split(poll,checked(++frameSequence),wire,visible,windups);RecordPublished(poses);return parts;
  }
 }
 long PublicationTimestamp()
 {
  long now=time.GetTimestamp();if(now<lastPublicationTimestamp)throw new InvalidOperationException("field_publication_clock_backwards");lastPublicationTimestamp=now;return now;
 }
 bool Recent(long timestamp,long now)
 {double elapsed=time.GetElapsedTime(timestamp,now).TotalMilliseconds;return double.IsFinite(elapsed)&&elapsed>=0&&elapsed<=PublishedPoseWindowMilliseconds;}
 bool WasRecentlyPublished(uint entity,long generation,long targetRevision,long poseRevision)
 {
  long now=PublicationTimestamp();return published.TryGetValue(entity,out var rows)&&rows.Any(x=>x.Generation==generation&&x.TargetRevision==targetRevision&&x.PoseRevision==poseRevision&&Recent(x.Timestamp,now));
 }
 void RecordPublished(NewFieldAiPose[] poses)
 {
  long now=PublicationTimestamp();foreach(var p in poses)
  {
   if(!published.TryGetValue(p.EntityId,out var rows))published[p.EntityId]=rows=new();
   rows.RemoveAll(x=>x.Generation!=p.Generation||x.TargetRevision!=p.TargetRevision||x.PoseRevision==p.PoseRevision||!Recent(x.Timestamp,now));
   rows.Add(new(p.Generation,p.TargetRevision,p.PoseRevision,now));if(rows.Count>MaximumPublishedPosesPerEntity)rows.RemoveRange(0,rows.Count-MaximumPublishedPosesPerEntity);
  }
 }
 public bool Tick(){lock(gate){Ready();var p=position();return core.Tick(p.MapEpoch).Code=="Committed";}}
 public NewConfiguredAll31HealthPage[] Health()
 {
  lock(gate){if(IsFaulted||disposed)throw new InvalidOperationException("field_faulted_no_view");var s=core.Snapshot();var p=position();if(s.MapId!=p.ClientMapId||s.MapEpoch!=p.MapEpoch)throw new InvalidOperationException("field_health_scope");
   var rows=s.Targets.Select(t=>new NewConfiguredAll31HealthRow(t.Identity.EntityId,t.Generation,$"{s.InstanceId}:{t.Identity.EntityId}:{t.Generation}",t.Revision,t.Hp,100)).ToArray();
   var whole=new NewConfiguredAll31HealthSnapshot(1,s.MapId,s.RuntimeMapId,s.MapEpoch,p.Revision,s.InstanceId,s.Revision,s.RegistrySha256,s.MapSubsetSha256,core.Checkpoint,rows);string sha=NewConfiguredAll31CombatProtocol.Hash(whole);int pages=Math.Max(1,(rows.Length+31)/32);
   if(pages>30||rows.Length>save.Registry.Budgets[s.MapId].MaximumRuntimeTargets)throw new InvalidDataException("field_health_budget");
   return Enumerable.Range(0,pages).Select(i=>new NewConfiguredAll31HealthPage(1,s.MapId,s.RuntimeMapId,s.MapEpoch,p.Revision,s.InstanceId,s.Revision,s.RegistrySha256,s.MapSubsetSha256,core.Checkpoint,sha,i,pages,rows.Length,rows.Skip(i*32).Take(32).ToArray())).ToArray();}
 }
 public NewConfiguredEntityState[] ProjectRoster(NewConfiguredEntityState[] source)
 {
  lock(gate){var targets=core.Snapshot().Targets.ToDictionary(x=>x.Identity.EntityId);int seen=0;var result=source.Select(x=>{if(!targets.TryGetValue(x.Entity.EntityId,out var t))return x;if(!Matches(x.Entity,t.Identity))throw new InvalidDataException("field_roster_identity");seen++;return new NewConfiguredEntityState(x.Entity,t.Generation,t.Hp>0);}).ToArray();if(seen!=targets.Count)throw new InvalidDataException("field_roster_missing");return result;}
 }
 public void Dispose(){lock(gate){if(disposed)return;disposed=true;cues.Clear();windupCueBindings.Clear();moving.Clear();published.Clear();playerContacts.Clear();playerHealth?.Dispose();ai?.Dispose();core.Dispose();journal.Dispose();}}
 sealed class Geometry(NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition> position):IServerHitGeometry
 {public bool Admits(HitSegment s){var p=position();return p.ClientMapId==s.MapId&&p.RuntimeMapId==1_000_000+s.MapId&&p.MapEpoch==s.MapEpoch&&p.X==s.OwnerX&&p.Z==s.OwnerZ&&catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}}
 bool INewConfiguredFieldRuntimeSession.RosterReady=>RosterReady;
 bool INewConfiguredFieldRuntimeSession.PlayerAlive=>PlayerAlive;
 void INewConfiguredFieldRuntimeSession.CompleteRosterAcknowledgement(NewConfiguredPopulationSession actors)=>CompleteRosterAcknowledgement(actors);
 void INewConfiguredFieldRuntimeSession.EnablePlayerHealth(NewFieldPlayerHealthConfiguration policy,long lifeSequence)=>EnablePlayerHealth(policy,lifeSequence);
 NewPlayerHealthState? INewConfiguredFieldRuntimeSession.PlayerHealthSnapshot()=>PlayerHealthSnapshot();
 NewFieldPlayerContact[] INewConfiguredFieldRuntimeSession.DrainPlayerContacts()=>DrainPlayerContacts();
 bool INewConfiguredFieldRuntimeSession.TryBeginPlayerRevive(NewPlayerHealthReviveRequest request,out NewFieldPlayerReviveIntent? intent)=>TryBeginPlayerRevive(request,out intent);
 void INewConfiguredFieldRuntimeSession.RetirePlayerAfterReviveEntry(NewFieldPlayerReviveIntent intent,INewConfiguredFieldRuntimeSession next)=>RetirePlayerAfterReviveEntry(intent,next as NewConfiguredMapScopedFieldCombatSession??throw new InvalidOperationException("field_revive_runtime_variant_changed"));
 void INewConfiguredFieldRuntimeSession.TickRuntime()=>TickRuntime();

}
