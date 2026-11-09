using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
 private readonly NewConfiguredFieldManualEntryGate fieldManualEntry=new();
 private NewConfiguredFieldManualEntryOwner? FieldManualOwner=>options?.FieldAiV4Enabled==true&&position is{} p&&guideServerGeneration>0?new(generation,connection,guideServerGeneration,p.ClientMapId,p.MapEpoch):null;
 private bool FieldManualEntryAllowsIssue=>options?.FieldAiV4Enabled!=true||FieldManualOwner is{} owner&&ready&&!travelSent&&fieldManualEntry.CanIssue(owner);
 private void BeginFieldManualEntry(){if(FieldManualOwner is{} owner)fieldManualEntry.Enter(owner);}
 private void AcknowledgeFieldManualEntry(){if(FieldManualOwner is{} owner)fieldManualEntry.Acknowledge(owner);}
 private void ClearFieldManualEntry(){fieldManualEntry.Clear();if(options?.FieldAiV4Enabled==true)manualLevel?.SuspendWorldEntryReads();}
 private bool BeginFieldManualTravel()
 {
  if(options?.FieldAiV4Enabled!=true)return true;
  if(FieldManualOwner is not{} owner||position is null||!manualLevel.CanEnterWorld||!fieldManualEntry.BeginTravel(owner,position.Revision))return false;
  manualLevel.SuspendWorldEntryReads();return true;
 }
 private string FieldManualRecoveryNotice=>fieldManualEntry.RecoveryRequired?"；旅行结果未能归属，操作仍锁定；请显式重连读取权威位置":"";
 private bool ObserveFieldManualRejection(NewConfiguredWorldRejected rejected)
 {
  if(options?.FieldAiV4Enabled!=true||!fieldManualEntry.Travelling)return true;
  return FieldManualOwner is{} owner&&rejected.NpcRequestId is null&&rejected.MapEpoch==owner.MapEpoch&&fieldManualEntry.Reject(owner,rejected.Revision,rejected.Code);
 }
 private void ObserveFieldManualPosition()
 {if(FieldManualOwner is{} owner&&position is{} p&&fieldManualEntry.ObserveState(owner,p.Revision))manualLevel.RequestRefresh();}
 private NewMapScopedFieldPolicyBundle? fieldAiV4Bundle;
 private NewMapScopedFieldPolicySet? fieldAiV4Policy=>position is{} p&&fieldAiV4Bundle is{} b&&b.Maps.TryGetValue(p.ClientMapId,out var member)?member:null;private readonly NewFieldMapScopedSnapshotAssembler fieldAiV4=new();private NewFieldMapScopedScope? fieldAiV4Scope;private double fieldAiV4PollAt=-1;
 private readonly Dictionary<uint,ActorView> fieldAiV4Actors=new();
 // Bundle identity negotiates configuration; each active scope binds its exact local member.
 private uint ActiveFieldMapId=>options?.FieldAiV4Enabled==true?position?.ClientMapId??93u:3u;
 private bool FieldMapAllowed(uint id)=>options?.FieldAiEnabled!=true||(options.FieldAiV4Enabled?fieldAiV4Bundle?.Maps.ContainsKey(id)==true:id==3);
 private bool FieldPortalTravelAllowed=>options?.FieldAiEnabled!=true||options.FieldAiV4Enabled&&(!PlayerHealthEnabled||PlayerHealthTransferEnabled)&&fieldAiV4Bundle?.Enabled==true;
 private uint[] AllowedFieldMapIds=>options?.FieldAiV4Enabled==true?(fieldAiV4Bundle?.Maps.Keys.Order().ToArray()??new uint[]{93}):new uint[]{3};
 private string ActiveFieldMapRestrictionNotice=>options?.FieldAiV4Enabled==true?(PlayerHealthEnabled?"NEW 配置野外生命实验：接触伤害按原型配置；传送保留当前生命，须完整目的入场后才解锁":"NEW 配置野外范围："+string.Join(" / ",AllowedFieldMapIds.Select(id=>"map"+id))+"；须到传送NPC并由服务器确认，未启用玩家受伤"):FieldMapRestrictionNotice;
 private bool FieldPortalMemberAllowed(NewConfiguredPortal portal)=>FieldPortalTravelAllowed&&FieldMapAllowed(portal.SourceClientMapId)&&FieldMapAllowed(portal.TargetClientMapId)&&(!PlayerHealthTransferEnabled||portal.SourceClientMapId!=portal.TargetClientMapId);
 private void ValidateFieldRosterScope(NewConfiguredWorldRosterPage page)
 {
  if(options?.FieldAiEnabled!=true)return;
  if(page.Page==0&&!page.PlayableMapIds.SequenceEqual(AllowedFieldMapIds))throw new InvalidDataException("field_configured_playable_members_mismatch");
  if(!FieldPortalTravelAllowed&&page.Portals.Length!=0||page.Portals.Any(p=>p is null||p.Portal is null||p.Portal.SourceClientMapId!=position?.ClientMapId||!FieldPortalMemberAllowed(p.Portal)))throw new InvalidDataException("field_configured_portal_members_mismatch");
 }
 private static NewFieldMapScopedActor MapScopedWireActor(NewMapScopedFieldActor source)
 {var a=source.Attack;return new(source.EntityId,source.PrototypeId,source.SourceModelId,source.SourceX,source.SourceZ,source.SourceRespawn,source.MotionKind,source.PresentationKind,a is null?null:new(a.DisplaySpellId,a.SourceLevelRecordId,a.AnimationKey,a.SourceAnimation));}
 private void ConfigureFieldAiV4()
 {
  ClearFieldAiV4Map();fieldAiV4Bundle=null;if(options?.FieldAiV4Enabled!=true)return;
  if(all31Registry is null||options.FieldAiPolicyFile is not{} path||!Path.IsPathFullyQualified(path)||(System.IO.File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_map_scoped_policy_file");
  using var f=new FileStream(path,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read);if(f.Length is <1 or >NewMapScopedFieldPolicyBundle.MaximumBytes)throw new InvalidDataException("field_map_scoped_policy_budget");var bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("field_map_scoped_policy_changed");
  var bundle=NewMapScopedFieldPolicyBundle.Parse(bytes,all31Registry);
  if(!bundle.Enabled||options.GenericTalkEnabled||!bundle.OwnsRegistry(all31Registry))throw new InvalidDataException("field_bundle_explicit_enabled_non_generic_required");
  foreach(var member in bundle.Maps.Values)
  {
   var row=configuration?.Maps.SingleOrDefault(x=>x.ClientMapId==member.MapId)??throw new InvalidDataException("field_bundle_member_not_local_catalog");
   NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,options.NavigationUse);
   if(!navigationIdentities.ContainsKey(member.MapId))throw new InvalidDataException("field_bundle_member_navigation_missing");
   _=NewAll31ClientMapRegistry.ForMapScopedFieldV4(all31Registry,NewConfiguredMapScopedFieldPresentation.Mode,member);
  }
  fieldAiV4Bundle=bundle;
 }
 private NewAll31ClientMapRegistry CreateFieldAiV4CombatRegistry()
 {
  if(fieldAiV4Policy is null||all31Registry is null)throw new InvalidDataException("field_map_scoped_registry_policy_missing");
  return NewAll31ClientMapRegistry.ForMapScopedFieldV4(all31Registry,NewConfiguredMapScopedFieldPresentation.Mode,fieldAiV4Policy);
 }
 private void AdmitFieldAiV4Join(NewConfiguredWorldJoinResult value)
 {
  if((value.PlayerHealthMode??"")!=(PlayerHealthEnabled?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:"")||fieldAiV4Bundle is null||value.FieldAiMode!=NewConfiguredMapScopedFieldPresentation.Mode||value.FieldAiPolicyIdentity!=fieldAiV4Bundle.Identity||value.FieldAiConnectionGeneration is null or <=0||value.Position is null||!FieldMapAllowed(value.Position.ClientMapId))throw new InvalidDataException("field_map_scoped_join_policy_not_mutual");fieldAiServerGeneration=value.FieldAiConnectionGeneration.Value;
 }
 private NewFieldMapScopedScope? CurrentFieldAiV4Scope=>options?.FieldAiV4Enabled==true&&fieldAiV4Policy is not null&&fieldAiServerGeneration>0&&ready&&combatJoined&&!travelSent&&position?.ClientMapId==fieldAiV4Policy.MapId&&all31Client.HasPublished&&all31Client.Ready&&all31Client.InstanceId.Length==32?new(fieldAiServerGeneration,position.ClientMapId,position.RuntimeMapId,position.MapEpoch,all31Client.InstanceId,fieldAiV4Policy.Identity):null;
 private long fieldWindupPlayerLife;
 private void ObserveFieldAiV4Health()
 {
  if(windupPresentationNegotiated&&!PlayerHealthAllowsAction){ClearFieldAiV4Map();return;}
  if(CurrentFieldAiV4Scope is not{} scope||fieldAiV4Policy is null){ClearFieldAiV4Map();return;}
  long currentPlayerLife=windupPresentationNegotiated?playerHealth.State?.LifeSequence??0:0;
  if(fieldAiV4Scope!=scope||fieldWindupPlayerLife!=currentPlayerLife){ClearFieldAiV4Map();fieldAiV4.Bind(generation,scope,fieldAiV4Policy,windupPresentationNegotiated,currentPlayerLife);fieldAiV4Scope=scope;fieldWindupPlayerLife=currentPlayerLife;}
  fieldAiV4.ObserveHealth(generation,scope,all31Client.Published.Values.Select(x=>new NewFieldMapScopedLife(x.EntityId,x.Generation,x.TargetRevision,x.Hp>0)).ToArray());
  foreach(var pair in fieldAiV4Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV4Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)){pair.Value.CancelNewFieldAiV4Presentation();fieldAiV4Actors.Remove(pair.Key);continue;}pair.Value.ReconcileNewFieldAiV4Health(scope,life.Generation,life.TargetRevision,life.Hp>0);}
 }
 private void TickFieldAiV4()
 {
  if(!PlayerHealthAllowsAction||CurrentFieldAiV4Scope is not{} scope||position is null){if(fieldAiV4Scope is not null)ClearFieldAiV4Map();return;}
  if(fieldAiV4Scope!=scope||windupPresentationNegotiated&&fieldWindupPlayerLife!=(playerHealth.State?.LifeSequence??0))ObserveFieldAiV4Health();if(fieldAiV4Scope!=scope)return;double now=FieldAiNow;
  foreach(var pair in fieldAiV4Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV4Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)||!fieldAiV4.TryPose(generation,scope,pair.Key,life.Generation,life.TargetRevision,now,out _)){if(windupPresentationNegotiated)pair.Value.SuspendNewFieldWindupPresentation(scope,fieldWindupPlayerLife,now);else pair.Value.CancelNewFieldAiV4Presentation();}else if(windupPresentationNegotiated)pair.Value.AdvanceNewFieldWindupPresentation(scope,fieldWindupPlayerLife,now);}
  if(fieldAiV4PollAt>=0&&now-fieldAiV4PollAt<100)return;var poll=fieldAiV4.BeginPoll(generation,scope,position.Revision,now);if(poll is not null){fieldAiV4PollAt=now;_=connection.SendAsync(NewConfiguredMapScopedFieldPresentation.PollOpcode,poll);}
 }
 private void AcceptFieldAiV4Part(ReadOnlyMemory<byte> raw)
 {
  if(options?.FieldAiV4Enabled!=true||fieldAiServerGeneration<1||fieldAiV4Policy is null)throw new InvalidDataException("field_map_scoped_part_without_negotiation");
  var decoded=NewConfiguredMapScopedFieldPresentation.Decode(raw);if((decoded.Windups is not null)!=windupPresentationNegotiated)throw new InvalidDataException("windup_presentation_frame_not_mutual");
  if(!PlayerHealthAllowsAction||CurrentFieldAiV4Scope is not{} scope||fieldAiV4Scope!=scope||position is null||presentation is null||map is null)return; // stale/dead presentation is ignored, malformed wire is not
  if(windupPresentationNegotiated&&fieldWindupPlayerLife!=(playerHealth.State?.LifeSequence??0)){ClearFieldAiV4Map();return;}
  var batch=fieldAiV4.Accept(generation,scope,position.Revision,raw,FieldAiNow);if(batch is null)return; // no actor movement before every owned-member part / full source identity closes
  foreach(var pose in batch.Poses)
  {
   if(!fieldAiV4Policy.Actors.TryGetValue(pose.EntityId,out var selection))continue;
   var actor=selection.Presentation.MotionKind=="Static"&&selection.Presentation.Attack is null
    ?presentation.ResolveStaticFieldTarget(scope.MapEpoch,pose.EntityId)??presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId)
    :presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId);var source=presentation.CurrentEntity(pose.EntityId);
   if(actor is null||source is null||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion())continue;
   if(fieldAiV4Actors.TryGetValue(pose.EntityId,out var previous)&&previous!=actor&&GodotObject.IsInstanceValid(previous))previous.CancelNewFieldAiV4Presentation();
   try{if(actor.ApplyNewFieldAiV4Pose(scope,MapScopedWireActor(selection.Presentation),source,pose,map.RenderConfiguredActorPosition(pose.X,pose.Z)))fieldAiV4Actors[pose.EntityId]=actor;}
   catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV4Presentation();SetMeta("field_map_scoped_visual_fallback",e.GetType().Name);}
  }
  foreach(var cue in batch.Cues)if(fieldAiV4Actors.TryGetValue(cue.EntityId,out var actor)&&GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())try{if(windupPresentationNegotiated)actor.PlayNewFieldWindupStart(scope,fieldWindupPlayerLife,cue,batch.Windups?.SingleOrDefault(w=>w.EntityId==cue.EntityId),FieldAiNow,map.RenderConfiguredActorPosition(position.X,position.Z));else actor.PlayNewFieldAiV4Attack(scope,cue,map.RenderConfiguredActorPosition(position.X,position.Z));}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV4Presentation();SetMeta("field_map_scoped_visual_fallback",e.GetType().Name);}
  if(windupPresentationNegotiated&&batch.Windups is{} facts)foreach(var actor in fieldAiV4Actors.Values)actor.AcceptNewFieldWindupPresentation(scope,fieldWindupPlayerLife,facts.SingleOrDefault(w=>w.EntityId==actor.EntityId),FieldAiNow);
 }
 private bool FieldAiV4AttackPose(uint entity,out long? revision)
 {
  revision=null;if(fieldAiV4Policy is null||!fieldAiV4Policy.Actors.ContainsKey(entity))return false;
  // Echo only a fresh complete-frame revision; never send client coordinates.
  if(CurrentFieldAiV4Scope is not{} scope||fieldAiV4Scope!=scope||!all31Client.Published.TryGetValue(entity,out var life)||!fieldAiV4.TryPose(generation,scope,entity,life.Generation,life.TargetRevision,FieldAiNow,out long current))return false;revision=current;return true;
 }
 private void ClearFieldAiV4Map()
 {foreach(var actor in fieldAiV4Actors.Values)if(GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())actor.CancelNewFieldAiV4Presentation();fieldAiV4Actors.Clear();fieldAiV4.Clear();fieldAiV4Scope=null;fieldAiV4PollAt=-1;fieldWindupPlayerLife=0;}
}
