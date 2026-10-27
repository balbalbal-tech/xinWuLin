using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
 private NewFieldV2PolicySet? fieldAiV2Policy;private readonly NewFieldV2SnapshotAssembler fieldAiV2=new();private NewFieldV2Scope? fieldAiV2Scope;private double fieldAiV2PollAt=-1;
 private readonly Dictionary<uint,ActorView> fieldAiV2Actors=new();
 // Source joins retained from WorldDB/ResourceModel and converted manifest. The 1184
 // original model is not locally available; only its explicitly labelled fallback is allowed.
 private static readonly NewFieldSourceBinding[] FieldV2RetainedBindings=[new(1183,4058,"monster_10019",11971,11989,"act","act_274",true),new(1184,4050,"monster_10011",11971,11989,"act","act_280",false)];
 private void ConfigureFieldAiV2()
 {
  ClearFieldAiV2Map();fieldAiV2Policy=null;if(options?.FieldAiV2Enabled!=true)return;
  if(all31Registry is null||options.FieldAiPolicyFile is not{} path||!Path.IsPathFullyQualified(path)||(System.IO.File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_v2_policy_file");
  using var f=new FileStream(path,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read);if(f.Length is <1 or >NewFieldV2PolicySet.MaximumBytes)throw new InvalidDataException("field_v2_policy_budget");var bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("field_v2_policy_changed");
  var policy=NewFieldV2PolicySet.Parse(bytes,all31Registry,FieldV2RetainedBindings);
  // Generic format supports additional retained scopes; current fresh runtime profile is map3 only.
  if(!policy.Enabled||policy.MapId!=3)throw new InvalidDataException("field_v2_explicit_enabled_current_map3_required");fieldAiV2Policy=policy;_=CreateFieldAiV2CombatRegistry();
 }
 private NewAll31ClientMapRegistry CreateFieldAiV2CombatRegistry()
 {
  if(fieldAiV2Policy is null||all31Registry is null)throw new InvalidDataException("field_v2_registry_policy_missing");
  var rules=fieldAiV2Policy.Actors.Values.Select(x=>x.Rule).Distinct().Select(x=>new NewAll31ClientPrototypeRuntimeRule(x.PrototypeId,x.SourceModelId,x.LeashRange)).ToArray();
  return NewAll31ClientMapRegistry.ForConfiguredField(all31Registry,fieldAiV2Policy.MapId,NewConfiguredFieldPresentationV2.Mode,fieldAiV2Policy.Identity,rules);
 }
 private void AdmitFieldAiV2Join(NewConfiguredWorldJoinResult value)
 {
  if(fieldAiV2Policy is null||value.FieldAiMode!=NewConfiguredFieldPresentationV2.Mode||value.FieldAiPolicyIdentity!=fieldAiV2Policy.Identity||value.FieldAiConnectionGeneration is null or <=0||value.Position?.ClientMapId!=fieldAiV2Policy.MapId)throw new InvalidDataException("field_v2_join_policy_not_mutual");fieldAiServerGeneration=value.FieldAiConnectionGeneration.Value;
 }
 private NewFieldV2Scope? CurrentFieldAiV2Scope=>options?.FieldAiV2Enabled==true&&fieldAiV2Policy is not null&&fieldAiServerGeneration>0&&ready&&combatJoined&&!travelSent&&position?.ClientMapId==fieldAiV2Policy.MapId&&all31Client.HasPublished&&all31Client.InstanceId.Length==32?new(fieldAiServerGeneration,position.ClientMapId,position.RuntimeMapId,position.MapEpoch,all31Client.InstanceId,fieldAiV2Policy.Identity):null;
 private void ObserveFieldAiV2Health()
 {
  if(CurrentFieldAiV2Scope is not{} scope||fieldAiV2Policy is null){ClearFieldAiV2Map();return;}
  if(fieldAiV2Scope!=scope){ClearFieldAiV2Map();fieldAiV2.Bind(generation,scope,fieldAiV2Policy.Actors.Values.Select(x=>x.Presentation).ToArray());fieldAiV2Scope=scope;}
  foreach(var pair in fieldAiV2Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV2Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)){pair.Value.CancelNewFieldAiV2Presentation();fieldAiV2Actors.Remove(pair.Key);continue;}pair.Value.ReconcileNewFieldAiV2Health(scope,life.Generation,life.TargetRevision,life.Hp>0);}
  fieldAiV2.ObserveHealth(generation,scope,all31Client.Published.Values.Select(x=>new NewFieldV2Life(x.EntityId,x.Generation,x.TargetRevision,x.Hp>0)).ToArray());
 }
 private void TickFieldAiV2()
 {
  if(!PlayerHealthAllowsAction||CurrentFieldAiV2Scope is not{} scope||position is null){if(fieldAiV2Scope is not null)ClearFieldAiV2Map();return;}
  if(fieldAiV2Scope!=scope)ObserveFieldAiV2Health();if(fieldAiV2Scope!=scope)return;double now=FieldAiNow;
  foreach(var pair in fieldAiV2Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV2Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)||!fieldAiV2.TryPose(generation,scope,pair.Key,life.Generation,life.TargetRevision,now,out _))pair.Value.CancelNewFieldAiV2Presentation();}
  if(fieldAiV2PollAt>=0&&now-fieldAiV2PollAt<100)return;var poll=fieldAiV2.BeginPoll(generation,scope,position.Revision,now);if(poll is not null){fieldAiV2PollAt=now;_=connection.SendAsync(NewConfiguredFieldPresentationV2.PollOpcode,poll);}
 }
 private void AcceptFieldAiV2Part(NewFieldV2FramePart part)
 {
  if(options?.FieldAiV2Enabled!=true||fieldAiServerGeneration<1||fieldAiV2Policy is null)throw new InvalidDataException("field_v2_part_without_negotiation");
  if(!PlayerHealthAllowsAction||CurrentFieldAiV2Scope is not{} scope||fieldAiV2Scope!=scope||position is null||presentation is null||map is null)return;
  var batch=fieldAiV2.Accept(generation,scope,position.Revision,part,FieldAiNow);if(batch is null)return; // no actor movement from partial parts
  foreach(var pose in batch.Poses)
  {
   var actor=presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId);var source=presentation.CurrentEntity(pose.EntityId);
   if(actor is null||source is null||!fieldAiV2Policy.Actors.TryGetValue(pose.EntityId,out var selection)||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion())continue;
   if(fieldAiV2Actors.TryGetValue(pose.EntityId,out var previous)&&previous!=actor&&GodotObject.IsInstanceValid(previous))previous.CancelNewFieldAiV2Presentation();
   try{if(actor.ApplyNewFieldAiV2Pose(scope,selection.Presentation,source,pose,map.RenderConfiguredActorPosition(pose.X,pose.Z)))fieldAiV2Actors[pose.EntityId]=actor;}
   catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV2Presentation();SetMeta("field_v2_visual_fallback",e.GetType().Name);}
  }
  foreach(var cue in batch.Cues)if(fieldAiV2Actors.TryGetValue(cue.EntityId,out var actor)&&GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())try{actor.PlayNewFieldAiV2Attack(scope,cue,map.RenderConfiguredActorPosition(position.X,position.Z));}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV2Presentation();SetMeta("field_v2_visual_fallback",e.GetType().Name);}
 }
 private bool FieldAiV2AttackPose(uint entity,out long? revision)
 {
  revision=null;if(fieldAiV2Policy is null)return false;if(!fieldAiV2Policy.Actors.ContainsKey(entity))return true;
  if(CurrentFieldAiV2Scope is not{} scope||fieldAiV2Scope!=scope||!all31Client.Published.TryGetValue(entity,out var life)||!fieldAiV2.TryPose(generation,scope,entity,life.Generation,life.TargetRevision,FieldAiNow,out long current))return false;revision=current;return true;
 }
 private void ClearFieldAiV2Map()
 {foreach(var actor in fieldAiV2Actors.Values)if(GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())actor.CancelNewFieldAiV2Presentation();fieldAiV2Actors.Clear();fieldAiV2.Clear();fieldAiV2Scope=null;fieldAiV2PollAt=-1;}
}
