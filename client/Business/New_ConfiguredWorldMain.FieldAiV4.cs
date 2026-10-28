using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
 private NewMapScopedFieldPolicySet? fieldAiV4Policy;private readonly NewFieldMapScopedSnapshotAssembler fieldAiV4=new();private NewFieldMapScopedScope? fieldAiV4Scope;private double fieldAiV4PollAt=-1;
 private readonly Dictionary<uint,ActorView> fieldAiV4Actors=new();
 // Four exact map93 source associations; all remain explicit Wulai placeholders.
 // No original AI assignment or damage formula is inferred from cover metadata.
 private uint ActiveFieldMapId=>options?.FieldAiV4Enabled==true?93u:3u;
 private string ActiveFieldMapRestrictionNotice=>options?.FieldAiV4Enabled==true?(PlayerHealthEnabled?"NEW 会宁府 map93实验：会话生命100 / 接触伤害由服务器按原型配置（默认10）；跨图已禁用":"NEW 会宁府 map93实验：跨图已禁用；当前测试未启用受伤"):FieldMapRestrictionNotice;
 private static NewFieldMapScopedActor MapScopedWireActor(NewMapScopedFieldActor source)
 {var a=source.Attack;return new(source.EntityId,source.PrototypeId,source.SourceModelId,source.SourceX,source.SourceZ,source.SourceRespawn,source.MotionKind,source.PresentationKind,a is null?null:new(a.DisplaySpellId,a.SourceLevelRecordId,a.AnimationKey,a.SourceAnimation));}
 private void ConfigureFieldAiV4()
 {
  ClearFieldAiV4Map();fieldAiV4Policy=null;if(options?.FieldAiV4Enabled!=true)return;
  if(all31Registry is null||options.FieldAiPolicyFile is not{} path||!Path.IsPathFullyQualified(path)||(System.IO.File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_map_scoped_policy_file");
  using var f=new FileStream(path,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read);if(f.Length is <1 or >NewMapScopedFieldPolicySet.MaximumBytes)throw new InvalidDataException("field_map_scoped_policy_budget");var bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("field_map_scoped_policy_changed");
  var policy=NewMapScopedFieldPolicySet.Parse(bytes,all31Registry,NewMapScopedFieldPolicySet.RetainedBindings());
  // Generic format supports additional retained scopes; current fresh runtime profile is map93 only.
  if(!policy.Enabled||policy.MapId!=93)throw new InvalidDataException("field_map_scoped_explicit_enabled_current_map93_required");fieldAiV4Policy=policy;_=CreateFieldAiV4CombatRegistry();
 }
 private NewAll31ClientMapRegistry CreateFieldAiV4CombatRegistry()
 {
  if(fieldAiV4Policy is null||all31Registry is null)throw new InvalidDataException("field_map_scoped_registry_policy_missing");
  return NewAll31ClientMapRegistry.ForMapScopedFieldV4(all31Registry,NewConfiguredMapScopedFieldPresentation.Mode,fieldAiV4Policy);
 }
 private void AdmitFieldAiV4Join(NewConfiguredWorldJoinResult value)
 {
  if((value.PlayerHealthMode??"")!=(PlayerHealthEnabled?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:"")||fieldAiV4Policy is null||value.FieldAiMode!=NewConfiguredMapScopedFieldPresentation.Mode||value.FieldAiPolicyIdentity!=fieldAiV4Policy.Identity||value.FieldAiConnectionGeneration is null or <=0||value.Position?.ClientMapId!=fieldAiV4Policy.MapId)throw new InvalidDataException("field_map_scoped_join_policy_not_mutual");fieldAiServerGeneration=value.FieldAiConnectionGeneration.Value;
 }
 private NewFieldMapScopedScope? CurrentFieldAiV4Scope=>options?.FieldAiV4Enabled==true&&fieldAiV4Policy is not null&&fieldAiServerGeneration>0&&ready&&combatJoined&&!travelSent&&position?.ClientMapId==fieldAiV4Policy.MapId&&all31Client.HasPublished&&all31Client.InstanceId.Length==32?new(fieldAiServerGeneration,position.ClientMapId,position.RuntimeMapId,position.MapEpoch,all31Client.InstanceId,fieldAiV4Policy.Identity):null;
 private void ObserveFieldAiV4Health()
 {
  if(CurrentFieldAiV4Scope is not{} scope||fieldAiV4Policy is null){ClearFieldAiV4Map();return;}
  if(fieldAiV4Scope!=scope){ClearFieldAiV4Map();fieldAiV4.Bind(generation,scope,fieldAiV4Policy.Actors.Values.Select(x=>MapScopedWireActor(x.Presentation)).ToArray());fieldAiV4Scope=scope;}
  fieldAiV4.ObserveHealth(generation,scope,all31Client.Published.Values.Select(x=>new NewFieldMapScopedLife(x.EntityId,x.Generation,x.TargetRevision,x.Hp>0)).ToArray());
  foreach(var pair in fieldAiV4Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV4Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)){pair.Value.CancelNewFieldAiV4Presentation();fieldAiV4Actors.Remove(pair.Key);continue;}pair.Value.ReconcileNewFieldAiV4Health(scope,life.Generation,life.TargetRevision,life.Hp>0);}
 }
 private void TickFieldAiV4()
 {
  if(!PlayerHealthAllowsAction||CurrentFieldAiV4Scope is not{} scope||position is null){if(fieldAiV4Scope is not null)ClearFieldAiV4Map();return;}
  if(fieldAiV4Scope!=scope)ObserveFieldAiV4Health();if(fieldAiV4Scope!=scope)return;double now=FieldAiNow;
  foreach(var pair in fieldAiV4Actors.ToArray()){if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiV4Actors.Remove(pair.Key);continue;}if(!all31Client.Published.TryGetValue(pair.Key,out var life)||!fieldAiV4.TryPose(generation,scope,pair.Key,life.Generation,life.TargetRevision,now,out _))pair.Value.CancelNewFieldAiV4Presentation();}
  if(fieldAiV4PollAt>=0&&now-fieldAiV4PollAt<100)return;var poll=fieldAiV4.BeginPoll(generation,scope,position.Revision,now);if(poll is not null){fieldAiV4PollAt=now;_=connection.SendAsync(NewConfiguredMapScopedFieldPresentation.PollOpcode,poll);}
 }
 private void AcceptFieldAiV4Part(ReadOnlyMemory<byte> raw)
 {
  if(options?.FieldAiV4Enabled!=true||fieldAiServerGeneration<1||fieldAiV4Policy is null)throw new InvalidDataException("field_map_scoped_part_without_negotiation");
  if(!PlayerHealthAllowsAction||CurrentFieldAiV4Scope is not{} scope||fieldAiV4Scope!=scope||position is null||presentation is null||map is null){_=NewConfiguredMapScopedFieldPresentation.Decode(raw);return;} // stale/dead presentation is ignored, malformed wire is not
  var batch=fieldAiV4.Accept(generation,scope,position.Revision,raw,FieldAiNow);if(batch is null)return; // no actor movement before both parts / 55 source identities close
  foreach(var pose in batch.Poses)
  {
   var actor=presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId);var source=presentation.CurrentEntity(pose.EntityId);
   if(actor is null||source is null||!fieldAiV4Policy.Actors.TryGetValue(pose.EntityId,out var selection)||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion())continue;
   if(fieldAiV4Actors.TryGetValue(pose.EntityId,out var previous)&&previous!=actor&&GodotObject.IsInstanceValid(previous))previous.CancelNewFieldAiV4Presentation();
   try{if(actor.ApplyNewFieldAiV4Pose(scope,MapScopedWireActor(selection.Presentation),source,pose,map.RenderConfiguredActorPosition(pose.X,pose.Z)))fieldAiV4Actors[pose.EntityId]=actor;}
   catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV4Presentation();SetMeta("field_map_scoped_visual_fallback",e.GetType().Name);}
  }
  foreach(var cue in batch.Cues)if(fieldAiV4Actors.TryGetValue(cue.EntityId,out var actor)&&GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())try{actor.PlayNewFieldAiV4Attack(scope,cue,map.RenderConfiguredActorPosition(position.X,position.Z));}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiV4Presentation();SetMeta("field_map_scoped_visual_fallback",e.GetType().Name);}
 }
 private bool FieldAiV4AttackPose(uint entity,out long? revision)
 {
  revision=null;if(fieldAiV4Policy is null||!fieldAiV4Policy.Actors.ContainsKey(entity))return false;
  // Echo only a fresh complete-frame revision; never send client coordinates.
  if(CurrentFieldAiV4Scope is not{} scope||fieldAiV4Scope!=scope||!all31Client.Published.TryGetValue(entity,out var life)||!fieldAiV4.TryPose(generation,scope,entity,life.Generation,life.TargetRevision,FieldAiNow,out long current))return false;revision=current;return true;
 }
 private void ClearFieldAiV4Map()
 {foreach(var actor in fieldAiV4Actors.Values)if(GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())actor.CancelNewFieldAiV4Presentation();fieldAiV4Actors.Clear();fieldAiV4.Clear();fieldAiV4Scope=null;fieldAiV4PollAt=-1;}
}
