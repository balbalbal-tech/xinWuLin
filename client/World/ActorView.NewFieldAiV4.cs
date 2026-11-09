using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
 private NewFieldMapScopedScope? _fieldV4Scope,_fieldV4RememberedScope;private NewFieldMapScopedActor? _fieldV4Source;private long _fieldV4Generation,_fieldV4TargetRevision,_fieldV4PoseRevision,_fieldV4Cue;private string _fieldV4AttackClip="";
 internal bool ApplyNewFieldAiV4Pose(NewFieldMapScopedScope scope,NewFieldMapScopedActor expected,NewConfiguredEntityPresentation actualSource,NewFieldMapScopedPose pose,Vector3 renderedPosition)
 {
  if(!NativePresentation||EntityId!=pose.EntityId||actualSource.EntityId!=EntityId||expected.EntityId!=EntityId||actualSource.ClientMapId!=scope.MapId||actualSource.PrototypeId!=expected.PrototypeId||actualSource.ModelId!=expected.SourceModelId||pose.PrototypeId!=expected.PrototypeId||pose.SourceModelId!=expected.SourceModelId||pose.PresentationKind!=expected.PresentationKind||pose.MotionKind!=expected.MotionKind||expected.MotionKind=="Static"&&(pose.X!=expected.SourceX||pose.Z!=expected.SourceZ||pose.Moving||pose.PoseRevision!=1||expected.Attack is not null)||_newConfiguredCombatLife!=pose.Generation||Dead||_overheadHealth?.State is not{} health||health.Generation!=pose.Generation||health.Revision!=pose.TargetRevision||health.Hp<=0||!renderedPosition.IsFinite()||!IsInsideTree()||IsQueuedForDeletion())return false;
  // Use the actual mounted-source resolver; an explicit Wulai fallback never changes
  // any original prototype/model identity. Static no-cover rows remain cue-ineligible.
  var choice=NewConfiguredPresentationPolicy.Resolve(actualSource);
  if(!AllowsConfiguredFieldModel(actualSource,choice,expected.PresentationKind)&&
     !AllowsConfiguredStaticFieldPose(actualSource,choice,expected.PresentationKind,expected.MotionKind,expected.Attack is null,expected.SourceX,expected.SourceZ))return false;
  if(_fieldV4Scope!=scope||_fieldV4Generation!=pose.Generation)CancelNewFieldAiV4Presentation(!OwnsNewFieldWindupScope(scope,pose.Generation));if(_fieldV4Scope==scope&&_fieldV4Generation==pose.Generation&&pose.PoseRevision<_fieldV4PoseRevision)return false;if(_fieldV4RememberedScope!=scope){_fieldV4Cue=0;_fieldV4RememberedScope=scope;}
  _fieldV4Scope=scope;_fieldV4Source=expected;_fieldV4Generation=pose.Generation;_fieldV4TargetRevision=pose.TargetRevision;_fieldV4PoseRevision=pose.PoseRevision;
  if(pose.Moving||Position!=renderedPosition)WakeConfiguredIdleAnimation();if(pose.Moving)FacePoint(renderedPosition);UpdateState(renderedPosition,pose.Moving,false,snap:true);
  SetMeta("new_field_v4_source_model",actualSource.ModelId);SetMeta("new_field_v4_motion",expected.MotionKind);SetMeta("new_field_v4_source_attack",expected.Attack?.OriginalConvertedAttack??"None");SetMeta("new_field_v4_presentation",expected.PresentationKind);return true;
 }
 internal bool PlayNewFieldAiV4Attack(NewFieldMapScopedScope scope,NewFieldMapScopedCue cue,Vector3 target)
 {
  if(_fieldV4Source is not{} source||source.MotionKind!="NEW-Chase"||source.Attack is not{} attack||_fieldV4Scope!=scope||_fieldV4Generation!=cue.Generation||_newConfiguredCombatLife!=cue.Generation||_fieldV4TargetRevision!=cue.TargetRevision||_fieldV4PoseRevision!=cue.PoseRevision||cue.EntityId!=EntityId||cue.Sequence<=_fieldV4Cue||cue.DisplaySpellId!=attack.DisplaySpellId||cue.SourceLevelRecordId!=attack.SourceLevelRecordId||cue.SourceAnimation!=attack.SourceAnimation||cue.PresentationKind!=source.PresentationKind||!target.IsFinite()||Dead||_overheadHealth?.State is not{} hp||hp.Generation!=cue.Generation||hp.Revision!=cue.TargetRevision||hp.Hp<=0||!Visible||!IsInsideTree()||IsQueuedForDeletion()||_model is null||_anim is null||!(HasConfiguredRetainedBody()||AllowsConfiguredWulaiFallback()))return false;
  _fieldV4Cue=cue.Sequence;
  // NEW presentation priority: consume/drop this cue rather than replacing an active
  // server-receipt hurt/death clip or a separate training owner. Never queue a stale attack.
  string current=_anim.CurrentAnimation.ToString();
  bool ownedReceipt=(_all31Life==_newConfiguredCombatLife&&_all31Clip.Length>0&&current==_all31Clip)||(_newWorldMotionLife==_newConfiguredCombatLife&&_newWorldTargetClip.Length>0&&current==_newWorldTargetClip);
  if(_trainingPlayback||ownedReceipt&&_anim.IsPlaying()){SetMeta("new_field_v4_suppressed","active_receipt_or_training_owner");return false;}
  if(HasConfiguredRetainedBody()&&!HasConfiguredRetainedBodyRole("attack"))return false;
  string clip=TrainingClip("attack");var animation=_anim.GetAnimation(clip);if(!double.IsFinite(animation.Length)||animation.Length is <=0 or >30||animation.GetTrackCount() is <1 or >512)return false;for(int i=0;i<animation.GetTrackCount();i++)if(animation.TrackGetType(i) is not(Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)||animation.TrackGetKeyCount(i) is <1 or >10000)return false;
  FacePoint(target);WakeConfiguredIdleAnimation();_fieldV4AttackClip=clip;_trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=animation.Length;_playing="attack";_playingSpeed=1;animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(clip,0,1);_anim.Advance(0);
  SetMeta("new_field_v4_display_animation",HasConfiguredRetainedBody()?ConfiguredRetainedRoleSource("attack"):"act_274");SetMeta("new_field_v4_local_model",ModelPath);SetMeta("new_field_v4_presentation",source.PresentationKind);SetMeta("new_field_v4_health_mutation",false);return true;
 }
 internal void ReconcileNewFieldAiV4Health(NewFieldMapScopedScope scope,long generation,long revision,bool alive)
 {if(_fieldV4Scope is not null&&(_fieldV4Scope!=scope||_fieldV4Generation!=generation||_fieldV4TargetRevision!=revision||!alive))CancelNewFieldAiV4Presentation(!alive||!OwnsNewFieldWindupScope(scope,generation));}
 internal void CancelNewFieldAiV4Presentation(bool retireWindup=true)
 {HideNewWindupProgress();if(retireWindup){_windupVisual=null;_windupNeedsFresh=false;_windupTime=-1;}else _windupNeedsFresh=true;if(_fieldV4AttackClip.Length>0&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&_anim.CurrentAnimation==_fieldV4AttackClip){WakeConfiguredIdleAnimation();_anim.Stop();_actionTime=Dead?999:0;_playing="";if(!Dead)Play(_moving?"run":"idle");}if(_fieldV4Scope is not null)UpdateState(Position,false,Dead,snap:true);_fieldV4Scope=null;_fieldV4Source=null;_fieldV4Generation=_fieldV4TargetRevision=_fieldV4PoseRevision=0;_fieldV4AttackClip="";}
}
