using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
 private NewFieldV3Scope? _fieldV3Scope,_fieldV3RememberedScope;private NewFieldV3Actor? _fieldV3Source;private long _fieldV3Generation,_fieldV3TargetRevision,_fieldV3PoseRevision,_fieldV3Cue;private string _fieldV3AttackClip="";
 internal bool ApplyNewFieldAiV3Pose(NewFieldV3Scope scope,NewFieldV3Actor expected,NewConfiguredEntityPresentation actualSource,NewFieldV3Pose pose,Vector3 renderedPosition)
 {
  if(!NativePresentation||EntityId!=pose.EntityId||actualSource.EntityId!=EntityId||expected.EntityId!=EntityId||actualSource.ClientMapId!=scope.MapId||actualSource.PrototypeId!=expected.PrototypeId||actualSource.ModelId!=expected.SourceModelId||pose.PrototypeId!=expected.PrototypeId||pose.SourceModelId!=expected.SourceModelId||pose.PresentationKind!=expected.PresentationKind||pose.MotionKind!=expected.MotionKind||expected.MotionKind=="Static"&&(pose.X!=expected.SourceX||pose.Z!=expected.SourceZ||pose.Moving||pose.PoseRevision!=1)||_newConfiguredCombatLife!=pose.Generation||Dead||_overheadHealth?.State is not{} health||health.Generation!=pose.Generation||health.Revision!=pose.TargetRevision||health.Hp<=0||!renderedPosition.IsFinite()||!IsInsideTree()||IsQueuedForDeletion())return false;
  // Use the actual mounted-source resolver; an explicit Wulai fallback never changes
  // any original prototype/model identity. Static no-cover rows remain cue-ineligible.
  var choice=NewConfiguredPresentationPolicy.Resolve(actualSource);
  if(!AllowsConfiguredFieldModel(actualSource,choice,expected.PresentationKind))return false;
  if(_fieldV3Scope!=scope||_fieldV3Generation!=pose.Generation)CancelNewFieldAiV3Presentation();if(_fieldV3Scope==scope&&_fieldV3Generation==pose.Generation&&pose.PoseRevision<_fieldV3PoseRevision)return false;if(_fieldV3RememberedScope!=scope){_fieldV3Cue=0;_fieldV3RememberedScope=scope;}
  _fieldV3Scope=scope;_fieldV3Source=expected;_fieldV3Generation=pose.Generation;_fieldV3TargetRevision=pose.TargetRevision;_fieldV3PoseRevision=pose.PoseRevision;
  if(pose.Moving||Position!=renderedPosition)WakeConfiguredIdleAnimation();if(pose.Moving)FacePoint(renderedPosition);UpdateState(renderedPosition,pose.Moving,false,snap:true);
  SetMeta("new_field_v3_source_model",actualSource.ModelId);SetMeta("new_field_v3_motion",expected.MotionKind);SetMeta("new_field_v3_source_attack",expected.Attack?.OriginalConvertedAttack??"None");SetMeta("new_field_v3_presentation",expected.PresentationKind);return true;
 }
 internal bool PlayNewFieldAiV3Attack(NewFieldV3Scope scope,NewFieldV3Cue cue,Vector3 target)
 {
  if(_fieldV3Source is not{} source||source.MotionKind!="NEW-Chase"||source.Attack is not{} attack||_fieldV3Scope!=scope||_fieldV3Generation!=cue.Generation||_newConfiguredCombatLife!=cue.Generation||_fieldV3TargetRevision!=cue.TargetRevision||_fieldV3PoseRevision!=cue.PoseRevision||cue.EntityId!=EntityId||cue.Sequence<=_fieldV3Cue||cue.DisplaySpellId!=attack.DisplaySpellId||cue.SourceLevelRecordId!=attack.SourceLevelRecordId||cue.SourceAnimation!=attack.SourceAnimation||cue.PresentationKind!=source.PresentationKind||!target.IsFinite()||Dead||_overheadHealth?.State is not{} hp||hp.Generation!=cue.Generation||hp.Revision!=cue.TargetRevision||hp.Hp<=0||!Visible||!IsInsideTree()||IsQueuedForDeletion()||_model is null||_anim is null||!(HasConfiguredRetained1184Body()||_configuredRetained1184 is null&&ModelPath==NewWorldSourceMotionAssets.WulaiModel&&GodotObject.IsInstanceValid(_model)&&!_model.IsQueuedForDeletion()&&GodotObject.IsInstanceValid(_anim)&&!_anim.IsQueuedForDeletion()&&_model.IsAncestorOf(_anim)&&NewWorldSourceMotionAssets.ExactWulai(_model)))return false;
  _fieldV3Cue=cue.Sequence;
  // NEW presentation priority: consume/drop this cue rather than replacing an active
  // server-receipt hurt/death clip or a separate training owner. Never queue a stale attack.
  string current=_anim.CurrentAnimation.ToString();
  bool ownedReceipt=(_all31Life==_newConfiguredCombatLife&&_all31Clip.Length>0&&current==_all31Clip)||(_newWorldMotionLife==_newConfiguredCombatLife&&_newWorldTargetClip.Length>0&&current==_newWorldTargetClip);
  if(_trainingPlayback||ownedReceipt&&_anim.IsPlaying()){SetMeta("new_field_v3_suppressed","active_receipt_or_training_owner");return false;}
  if(HasConfiguredRetained1184Body()&&!HasConfiguredRetained1184Role("attack"))return false;
  string clip=TrainingClip("attack");var animation=_anim.GetAnimation(clip);if(!double.IsFinite(animation.Length)||animation.Length is <=0 or >30||animation.GetTrackCount() is <1 or >512)return false;for(int i=0;i<animation.GetTrackCount();i++)if(animation.TrackGetType(i) is not(Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)||animation.TrackGetKeyCount(i) is <1 or >10000)return false;
  FacePoint(target);WakeConfiguredIdleAnimation();_fieldV3AttackClip=clip;_trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=animation.Length;_playing="attack";_playingSpeed=1;animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(clip,0,1);_anim.Advance(0);
  SetMeta("new_field_v3_display_animation",HasConfiguredRetained1184Body()?"act_280":"act_274");SetMeta("new_field_v3_local_model",ModelPath);SetMeta("new_field_v3_presentation",source.PresentationKind);SetMeta("new_field_v3_health_mutation",false);return true;
 }
 internal void ReconcileNewFieldAiV3Health(NewFieldV3Scope scope,long generation,long revision,bool alive)
 {if(_fieldV3Scope is not null&&(_fieldV3Scope!=scope||_fieldV3Generation!=generation||_fieldV3TargetRevision!=revision||!alive))CancelNewFieldAiV3Presentation();}
 internal void CancelNewFieldAiV3Presentation()
 {if(_fieldV3AttackClip.Length>0&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&_anim.CurrentAnimation==_fieldV3AttackClip){WakeConfiguredIdleAnimation();_anim.Stop();_actionTime=Dead?999:0;_playing="";if(!Dead)Play(_moving?"run":"idle");}if(_fieldV3Scope is not null)UpdateState(Position,false,Dead,snap:true);_fieldV3Scope=null;_fieldV3Source=null;_fieldV3Generation=_fieldV3TargetRevision=_fieldV3PoseRevision=0;_fieldV3AttackClip="";}
}
