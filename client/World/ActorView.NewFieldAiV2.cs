using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
 private NewFieldV2Scope? _fieldV2Scope,_fieldV2RememberedScope;private NewFieldV2Actor? _fieldV2Source;private long _fieldV2Generation,_fieldV2TargetRevision,_fieldV2PoseRevision,_fieldV2Cue;private string _fieldV2AttackClip="";
 internal bool ApplyNewFieldAiV2Pose(NewFieldV2Scope scope,NewFieldV2Actor expected,NewConfiguredEntityPresentation actualSource,NewFieldV2Pose pose,Vector3 renderedPosition)
 {
  if(!NativePresentation||EntityId!=pose.EntityId||actualSource.EntityId!=EntityId||expected.EntityId!=EntityId||actualSource.ClientMapId!=scope.MapId||actualSource.PrototypeId!=expected.PrototypeId||actualSource.ModelId!=expected.SourceModelId||pose.PrototypeId!=expected.PrototypeId||pose.SourceModelId!=expected.SourceModelId||pose.PresentationKind!=expected.PresentationKind||_newConfiguredCombatLife!=pose.Generation||Dead||_overheadHealth?.State is not{} health||health.Generation!=pose.Generation||health.Revision!=pose.TargetRevision||health.Hp<=0||!renderedPosition.IsFinite()||!IsInsideTree()||IsQueuedForDeletion())return false;
  // Use the same real mounted-source resolver; a fallback never changes source4050 to4058.
  var choice=NewConfiguredPresentationPolicy.Resolve(actualSource);
  if(ModelPath!=choice.ModelPath||ModelPath!=NewWorldSourceMotionAssets.WulaiModel||expected.PresentationKind=="SourceBoundOriginal"&&choice.IsFallback||expected.PresentationKind=="NEW-Wulai-placeholder"&&!choice.IsFallback)return false;
  if(_fieldV2Scope!=scope||_fieldV2Generation!=pose.Generation)CancelNewFieldAiV2Presentation();if(_fieldV2Scope==scope&&_fieldV2Generation==pose.Generation&&pose.PoseRevision<_fieldV2PoseRevision)return false;if(_fieldV2RememberedScope!=scope){_fieldV2Cue=0;_fieldV2RememberedScope=scope;}
  _fieldV2Scope=scope;_fieldV2Source=expected;_fieldV2Generation=pose.Generation;_fieldV2TargetRevision=pose.TargetRevision;_fieldV2PoseRevision=pose.PoseRevision;
  if(pose.Moving||Position!=renderedPosition)WakeConfiguredIdleAnimation();if(pose.Moving)FacePoint(renderedPosition);UpdateState(renderedPosition,pose.Moving,false,snap:true);
  SetMeta("new_field_v2_source_model",actualSource.ModelId);SetMeta("new_field_v2_presentation",expected.PresentationKind);return true;
 }
 internal bool PlayNewFieldAiV2Attack(NewFieldV2Scope scope,NewFieldV2Cue cue,Vector3 target)
 {
  if(_fieldV2Source is not{} source||_fieldV2Scope!=scope||_fieldV2Generation!=cue.Generation||_newConfiguredCombatLife!=cue.Generation||_fieldV2TargetRevision!=cue.TargetRevision||_fieldV2PoseRevision!=cue.PoseRevision||cue.EntityId!=EntityId||cue.Sequence<=_fieldV2Cue||cue.DisplaySpellId!=source.DisplaySpellId||cue.SourceLevelRecordId!=source.SourceLevelRecordId||cue.SourceAnimation!=source.SourceAnimation||cue.PresentationKind!=source.PresentationKind||!target.IsFinite()||Dead||_overheadHealth?.State is not{} hp||hp.Generation!=cue.Generation||hp.Revision!=cue.TargetRevision||hp.Hp<=0||!Visible||!IsInsideTree()||IsQueuedForDeletion()||_model is null||_anim is null||!NewWorldSourceMotionAssets.ExactWulai(_model))return false;
  _fieldV2Cue=cue.Sequence;
  // NEW presentation priority: consume/drop this cue rather than replacing an active
  // server-receipt hurt/death clip or a separate training owner. Never queue a stale attack.
  string current=_anim.CurrentAnimation.ToString();
  bool ownedReceipt=(_all31Life==_newConfiguredCombatLife&&_all31Clip.Length>0&&current==_all31Clip)||(_newWorldMotionLife==_newConfiguredCombatLife&&_newWorldTargetClip.Length>0&&current==_newWorldTargetClip);
  if(_trainingPlayback||ownedReceipt&&_anim.IsPlaying()){SetMeta("new_field_v2_suppressed","active_receipt_or_training_owner");return false;}
  string clip=TrainingClip("attack");var animation=_anim.GetAnimation(clip);if(!double.IsFinite(animation.Length)||animation.Length is <=0 or >30||animation.GetTrackCount() is <1 or >512)return false;for(int i=0;i<animation.GetTrackCount();i++)if(animation.TrackGetType(i) is not(Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)||animation.TrackGetKeyCount(i) is <1 or >10000)return false;
  FacePoint(target);WakeConfiguredIdleAnimation();_fieldV2AttackClip=clip;_trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=animation.Length;_playing="attack";_playingSpeed=1;animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(clip,0,1);_anim.Advance(0);
  SetMeta("new_field_v2_display_animation","act_274");SetMeta("new_field_v2_presentation",source.PresentationKind);SetMeta("new_field_v2_health_mutation",false);return true;
 }
 internal void ReconcileNewFieldAiV2Health(NewFieldV2Scope scope,long generation,long revision,bool alive)
 {if(_fieldV2Scope is not null&&(_fieldV2Scope!=scope||_fieldV2Generation!=generation||_fieldV2TargetRevision!=revision||!alive))CancelNewFieldAiV2Presentation();}
 internal void CancelNewFieldAiV2Presentation()
 {if(_fieldV2AttackClip.Length>0&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&_anim.CurrentAnimation==_fieldV2AttackClip){WakeConfiguredIdleAnimation();_anim.Stop();_actionTime=Dead?999:0;_playing="";if(!Dead)Play(_moving?"run":"idle");}if(_fieldV2Scope is not null)UpdateState(Position,false,Dead,snap:true);_fieldV2Scope=null;_fieldV2Source=null;_fieldV2Generation=_fieldV2TargetRevision=_fieldV2PoseRevision=0;_fieldV2AttackClip="";}
}
