using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
 private NewFieldV3PolicySet? fieldAiV3Policy;private readonly NewFieldV3SnapshotAssembler fieldAiV3=new();private NewFieldV3Scope? fieldAiV3Scope;private double fieldAiV3PollAt=-1;
 private readonly Dictionary<uint,ActorView> fieldAiV3Actors=new();
 // The retained eight-prototype classifier was proven against actual source tables.
 // No source skill is invented for the static no-cover wooden dummies.
 private void ConfigureFieldAiV3()
 {
  ClearFieldAiV3Map();fieldAiV3Policy=null;if(options?.FieldAiV3Enabled!=true)return;
  if(all31Registry is null||options.FieldAiPolicyFile is not{} path||!Path.IsPathFullyQualified(path)||(System.IO.File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_v3_policy_file");
  using var f=new FileStream(path,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read);if(f.Length is <1 or >NewFieldV3PolicySet.MaximumBytes)throw new InvalidDataException("field_v3_policy_budget");var bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("field_v3_policy_changed");
  var policy=NewFieldV3PolicySet.Parse(bytes,all31Registry,NewFieldV3PolicySet.RetainedBindings());
  // Generic format supports additional retained scopes; current fresh runtime profile is map3 only.
  if(!policy.Enabled||policy.MapId!=3)throw new InvalidDataException("field_v3_explicit_enabled_current_map3_required");fieldAiV3Policy=policy;_=CreateFieldAiV3CombatRegistry();
 }
 private NewAll31ClientMapRegistry CreateFieldAiV3CombatRegistry()
 {
  if(fieldAiV3Policy is null||all31Registry is null)throw new InvalidDataException("field_v3_registry_policy_missing");
  return NewAll31ClientMapRegistry.ForFullRosterFieldV3(all31Registry,NewConfiguredFieldPresentationV3.Mode,fieldAiV3Policy);
 }
 private void AdmitFieldAiV3Join(NewConfiguredWorldJoinResult value)
 {
  if(fieldAiV3Policy is null||value.FieldAiMode!=NewConfiguredFieldPresentationV3.Mode||value.FieldAiPolicyIdentity!=fieldAiV3Policy.Identity||value.FieldAiConnectionGeneration is null or <=0||value.Position?.ClientMapId!=fieldAiV3Policy.MapId)throw new InvalidDataException("field_v3_join_policy_not_mutual");fieldAiServerGeneration=value.FieldAiConnectionGeneration.Value;
 }
 private NewFieldV3Scope? CurrentFieldAiV3Scope=>options?.FieldAiV3Enabled==true&&fieldAiV3Policy is not null&&fieldAiServerGeneration>0&&ready&&combatJoined&&!travelSent&&position?.ClientMapId==fieldAiV3Policy.MapId&&all31Client.HasPublished&&all31Client.InstanceId.Length==32?new(fieldAiServerGeneration,position.ClientMapId,position.RuntimeMapId,position.MapEpoch,all31Client.InstanceId,fieldAiV3Policy.Identity):null;
 private void ObserveFieldAiV3Health()
 {
  if(CurrentFieldAiV3Scope is not{} scope||fieldAiV3Policy is null){ClearFieldAiV3Map();return;}
  if(fieldAiV3Scope!=scope){ClearFieldAiV3Map();fieldAiV3.Bind(generation,scope,fieldAiV3Policy.Actors.Values.Select(x=>x.Presentation).ToArray());fieldAiV3Scope=scope;}
  fieldAiV3.ObserveHealth(generation,scope,all31Client.Published.Values.Select(x=>new NewFieldV3Life(x.EntityId,x.Generation,x.TargetRevision,x.Hp>0)).ToArray());
  foreach(var pair in fieldAiV3Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV3Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)){pair.Value.CancelNewFieldAiV3Presentation();fieldAiV3Actors.Remove(pair.Key);continue;}pair.Value.ReconcileNewFieldAiV3Health(scope,life.Generation,life.TargetRevision,life.Hp>0);}
 }
 private void TickFieldAiV3()
 {
  if(!PlayerHealthAllowsAction||CurrentFieldAiV3Scope is not{} scope||position is null){if(fieldAiV3Scope is not null)ClearFieldAiV3Map();return;}
  if(fieldAiV3Scope!=scope)ObserveFieldAiV3Health();if(fieldAiV3Scope!=scope)return;double now=FieldAiNow;
  foreach(var pair in fieldAiV3Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV3Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)||!fieldAiV3.TryPose(generation,scope,pair.Key,life.Generation,life.TargetRevision,now,out _))pair.Value.CancelNewFieldAiV3Presentation();}
  if(fieldAiV3PollAt>=0&&now-fieldAiV3PollAt<100)return;var poll=fieldAiV3.BeginPoll(generation,scope,position.Revision,now);if(poll is not null){fieldAiV3PollAt=now;_=connection.SendAsync(NewConfiguredFieldPresentationV3.PollOpcode,poll);}
 }
 private void AcceptFieldAiV3Part(ReadOnlyMemory<byte> raw)
 {
  if(options?.FieldAiV3Enabled!=true||fieldAiServerGeneration<1||fieldAiV3Policy is null)throw new InvalidDataException("field_v3_part_without_negotiation");
  if(!PlayerHealthAllowsAction||CurrentFieldAiV3Scope is not{} scope||fieldAiV3Scope!=scope||position is null||presentation is null||map is null){_=NewConfiguredFieldPresentationV3.Decode(raw);return;} // stale/dead presentation is ignored, malformed wire is not
  var batch=fieldAiV3.Accept(generation,scope,position.Revision,raw,FieldAiNow);if(batch is null)return; // no actor movement before all six parts / 164 source identities close
  foreach(var pose in batch.Poses)
  {
   if(!fieldAiV3Policy.Actors.TryGetValue(pose.EntityId,out var selection))continue;
   var actor=selection.Presentation.MotionKind=="Static"&&selection.Presentation.Attack is null
    ?presentation.ResolveStaticFieldTarget(scope.MapEpoch,pose.EntityId)??presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId)
    :presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId);var source=presentation.CurrentEntity(pose.EntityId);
   if(actor is null||source is null||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion())continue;
   if(fieldAiV3Actors.TryGetValue(pose.EntityId,out var previous)&&previous!=actor&&GodotObject.IsInstanceValid(previous))previous.CancelNewFieldAiV3Presentation();
   try{if(actor.ApplyNewFieldAiV3Pose(scope,selection.Presentation,source,pose,map.RenderConfiguredActorPosition(pose.X,pose.Z)))fieldAiV3Actors[pose.EntityId]=actor;}
   catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV3Presentation();SetMeta("field_v3_visual_fallback",e.GetType().Name);}
  }
  foreach(var cue in batch.Cues)if(fieldAiV3Actors.TryGetValue(cue.EntityId,out var actor)&&GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())try{actor.PlayNewFieldAiV3Attack(scope,cue,map.RenderConfiguredActorPosition(position.X,position.Z));}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV3Presentation();SetMeta("field_v3_visual_fallback",e.GetType().Name);}
 }
 private bool FieldAiV3AttackPose(uint entity,out long? revision)
 {
  revision=null;if(fieldAiV3Policy is null||!fieldAiV3Policy.Actors.ContainsKey(entity))return false;
  // Static sources also echo their fresh published pose revision (always 1). They
  // remain source-position hit targets, never dynamic or strike-authorized actors.
  if(CurrentFieldAiV3Scope is not{} scope||fieldAiV3Scope!=scope||!all31Client.Published.TryGetValue(entity,out var life)||!fieldAiV3.TryPose(generation,scope,entity,life.Generation,life.TargetRevision,FieldAiNow,out long current))return false;revision=current;return true;
 }
 private void ClearFieldAiV3Map()
 {foreach(var actor in fieldAiV3Actors.Values)if(GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())actor.CancelNewFieldAiV3Presentation();fieldAiV3Actors.Clear();fieldAiV3.Clear();fieldAiV3Scope=null;fieldAiV3PollAt=-1;}
}
