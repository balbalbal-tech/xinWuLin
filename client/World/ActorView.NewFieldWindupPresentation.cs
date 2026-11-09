using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
 private sealed record WindupVisual(NewFieldMapScopedScope Scope,long Generation,long PlayerLife,long IntentId,long Cue,int Duration,string Clip,double Deadline,long TargetRevision,long PoseRevision);
 private ActorWindupProgressBar? _windupProgress;
 internal bool HasCurrentWindupProgress=>_windupVisual is{} w&&!_windupNeedsFresh&&!WindupReceiptPlaying()&&_newConfiguredCombatLife==w.Generation&&_fieldV4Scope==w.Scope&&_fieldV4Generation==w.Generation&&_fieldV4TargetRevision==w.TargetRevision&&_fieldV4PoseRevision==w.PoseRevision&&_overheadHealth?.State is{} hp&&hp.Generation==w.Generation&&hp.Revision==w.TargetRevision&&hp.Hp>0;
 private void HideNewWindupProgress()=>_windupProgress?.SetRemaining(0);
 private void ShowNewWindupProgress(double remaining,int duration)
 {if(_windupProgress is null){_windupProgress=new(this);AddChild(_windupProgress);}_windupProgress.SetRemaining(Math.Clamp(remaining/duration,0,1));}
 private WindupVisual? _windupVisual;private bool _windupNeedsFresh;private double _windupTime=-1;
 internal bool PlayNewFieldWindupStart(NewFieldMapScopedScope scope,long playerLife,NewFieldMapScopedCue cue,NewFieldWindupPresentationRow? fact,double now,Vector3 target)
 {
  if(fact is null){CancelNewFieldAiV4Presentation();return false;}NewFieldWindupPresentation.Validate(fact);
  if(fact.PlayerLife!=playerLife||fact.EntityId!=cue.EntityId||fact.Generation!=cue.Generation||fact.StartCueSequence!=cue.Sequence||fact.TargetRevision!=cue.TargetRevision||fact.PoseRevision!=cue.PoseRevision||fact.ElapsedMilliseconds+fact.RemainingMilliseconds!=cue.WindupMilliseconds||!double.IsFinite(now)||now<0){CancelNewFieldAiV4Presentation();return false;}
  if(!PlayNewFieldAiV4Attack(scope,cue,target))return false;
  if(BeginNewFieldWindupPresentation(scope,playerLife,cue,fact,now))return true;
  CancelNewFieldAiV4Presentation();return false;
 }
 private bool BeginNewFieldWindupPresentation(NewFieldMapScopedScope scope,long playerLife,NewFieldMapScopedCue cue,NewFieldWindupPresentationRow fact,double now)
 {
  NewFieldWindupPresentation.Validate(fact);
  if(!double.IsFinite(now)||now<0||fact.EntityId!=EntityId||fact.PlayerLife!=playerLife||fact.Generation!=cue.Generation||fact.StartCueSequence!=cue.Sequence||fact.TargetRevision!=cue.TargetRevision||fact.PoseRevision!=cue.PoseRevision||fact.ElapsedMilliseconds+fact.RemainingMilliseconds!=cue.WindupMilliseconds||_fieldV4Cue!=cue.Sequence||_fieldV4Scope!=scope||_fieldV4AttackClip.Length==0||_anim is null||_anim.CurrentAnimation!=_fieldV4AttackClip)return false;
  _windupTime=now;_windupVisual=new(scope,fact.Generation,playerLife,fact.IntentId,cue.Sequence,fact.ElapsedMilliseconds+fact.RemainingMilliseconds,_fieldV4AttackClip,now+fact.RemainingMilliseconds,fact.TargetRevision,fact.PoseRevision);_windupNeedsFresh=false;var animation=_anim.GetAnimation(_fieldV4AttackClip);_anim.Play(_fieldV4AttackClip,0,(float)(animation.Length*1000/(fact.ElapsedMilliseconds+fact.RemainingMilliseconds)));_anim.Seek(animation.Length*fact.ElapsedMilliseconds/(fact.ElapsedMilliseconds+fact.RemainingMilliseconds),true);AdvanceNewFieldWindupPresentation(scope,playerLife,now);return _windupVisual is not null;
 }
 internal bool OwnsNewFieldWindupScope(NewFieldMapScopedScope scope,long generation)=>_windupVisual is{} w&&w.Scope==scope&&w.Generation==generation;
 private bool WindupReceiptPlaying()
 {
  if(_anim is null)return true;string current=_anim.CurrentAnimation.ToString();
  return _trainingPlayback||((_all31Life==_newConfiguredCombatLife&&_all31Clip.Length>0&&current==_all31Clip)||(_newWorldMotionLife==_newConfiguredCombatLife&&_newWorldTargetClip.Length>0&&current==_newWorldTargetClip))&&_anim.IsPlaying();
 }
 internal void SuspendNewFieldWindupPresentation(NewFieldMapScopedScope scope,long playerLife,double now)
 {
  if(_windupVisual is not{} w||w.Scope!=scope||w.PlayerLife!=playerLife||!double.IsFinite(now)||now<_windupTime||now>=w.Deadline){CancelNewFieldAiV4Presentation();return;}
  _windupTime=now;_windupNeedsFresh=true;CancelNewFieldAiV4Presentation(false);
 }
 internal void AcceptNewFieldWindupPresentation(NewFieldMapScopedScope scope,long playerLife,NewFieldWindupPresentationRow? fact,double now)
 {
  if(_windupVisual is not{} w)return; // A snapshot cannot create an animation lease or replay a consumed cue.
  if(fact is null){CancelNewFieldAiV4Presentation();return;}NewFieldWindupPresentation.Validate(fact);
  if(w.Scope!=scope||w.PlayerLife!=playerLife||fact.PlayerLife!=playerLife||fact.EntityId!=EntityId||fact.Generation!=w.Generation||fact.IntentId!=w.IntentId||fact.StartCueSequence!=w.Cue||fact.ElapsedMilliseconds+fact.RemainingMilliseconds!=w.Duration||!double.IsFinite(now)||now<_windupTime||now>=w.Deadline){CancelNewFieldAiV4Presentation();return;}
  // Use the earlier bound only. Network jitter or a malformed newer duration cannot extend life.
  double deadline=Math.Min(w.Deadline,now+fact.RemainingMilliseconds);
  _windupVisual=w with{Deadline=deadline,TargetRevision=fact.TargetRevision,PoseRevision=fact.PoseRevision};_windupNeedsFresh=WindupReceiptPlaying();AdvanceNewFieldWindupPresentation(scope,playerLife,now);
  // Only a newly tightened authoritative bound corrects an already playing clip.
  // Normal frame processing and duplicate snapshots never seek; never rewind a clip
  // that AnimationPlayer has already advanced, or steal a hurt/training owner.
  if(deadline<w.Deadline&&_windupVisual is{} current&&!_windupNeedsFresh&&!WindupReceiptPlaying()&&_fieldV4Scope==scope&&_fieldV4Generation==current.Generation&&_fieldV4TargetRevision==current.TargetRevision&&_fieldV4PoseRevision==current.PoseRevision&&_overheadHealth?.State is{} hp&&hp.Generation==current.Generation&&hp.Revision==current.TargetRevision&&hp.Hp>0&&_anim is not null&&_anim.CurrentAnimation==current.Clip&&_anim.IsPlaying())
  {
   var animation=_anim.GetAnimation(current.Clip);
   double phase=animation.Length*Math.Clamp(1-(current.Deadline-now)/current.Duration,0,1);
   if(phase>_anim.CurrentAnimationPosition)_anim.Seek(phase,true);
  }
 }
 internal void AdvanceNewFieldWindupPresentation(NewFieldMapScopedScope scope,long playerLife,double now)
 {
  HideNewWindupProgress();
  if(_windupVisual is not{} w)return;
  if(!double.IsFinite(now)||now<_windupTime||now>=w.Deadline||w.Scope!=scope||w.PlayerLife!=playerLife||Dead||!IsInsideTree()||IsQueuedForDeletion()||_newConfiguredCombatLife!=w.Generation){CancelNewFieldAiV4Presentation();return;}_windupTime=now;
  if(WindupReceiptPlaying()){_windupNeedsFresh=true;return;}
  if(_windupNeedsFresh||_fieldV4Scope!=scope||_fieldV4Generation!=w.Generation||_fieldV4TargetRevision!=w.TargetRevision||_fieldV4PoseRevision!=w.PoseRevision||_overheadHealth?.State is not{} hp||hp.Generation!=w.Generation||hp.Revision!=w.TargetRevision||hp.Hp<=0||_anim is null)return;
  var animation=_anim.GetAnimation(w.Clip);if(animation is null||animation.Length<=0){CancelNewFieldAiV4Presentation();return;}
  double remaining=w.Deadline-now,phase=Math.Clamp(1-remaining/w.Duration,0,1);float speed=(float)(animation.Length*1000/w.Duration);
  // NEW display timing: original clip mapped onto confirmed windup duration, never damage authority.
  if(_anim.CurrentAnimation!=w.Clip||!_anim.IsPlaying()){_anim.Play(w.Clip,0,speed);_anim.Seek(animation.Length*phase,true);}
  _fieldV4AttackClip=w.Clip;_actionTime=remaining/1000;_playing="attack";_playingSpeed=speed;ShowNewWindupProgress(remaining,w.Duration);
 }
}
