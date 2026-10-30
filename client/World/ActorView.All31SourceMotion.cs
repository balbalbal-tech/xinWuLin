using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 private readonly All31DeathPlaybackState _all31Death=new();
 private AnimationMixer.AnimationFinishedEventHandler? _all31Finished;
 private string _all31Clip="";private long _all31Life;private bool _all31NaturalFinishQueued;
 internal string All31SourceMotionDiagnostic{get;private set;}="not_requested";
 internal void RecordAll31SourceMotionScope(MotionCue cue)
 {SetMeta("all31_motion_map",cue.Scope.MapId);SetMeta("all31_motion_runtime_map",cue.Scope.RuntimeMapId);SetMeta("all31_motion_instance",cue.Scope.InstanceId);SetMeta("all31_motion_life",cue.LifeId);SetMeta("all31_motion_checkpoint",cue.Checkpoint);}
 internal bool PlayAll31TargetReceipt(MotionCue cue)
 {
  bool retainedBody=HasConfiguredRetainedBody();
  if(!NativePresentation||!retainedBody&&!AllowsConfiguredWulaiFallback()||EntityId!=cue.EntityId||_newConfiguredCombatLife!=cue.Generation||Dead!=cue.Death||_model is null||_anim is null||!IsInsideTree())
  {All31SourceMotionDiagnostic="fallback_target_source_or_life_unavailable";return false;}
  string clip=cue.Death?"death":"hurt";
  if(retainedBody&&!HasConfiguredRetainedBodyRole(clip))
  {
   // Missing source role does not replace the body or fabricate a foreign clip.
   // Authoritative HP/death was already applied; hero receipt remains independent.
   CancelAll31SourceMotion(); // Retire any prior receipt callback before the missing-role fallback.
   if(cue.Death)Visible=false;
   SetMeta("new_world_motion_optional_role_missing",clip);
   All31SourceMotionDiagnostic="original_body_kept_optional_"+clip+"_unavailable";return false;
  }
  string actual=TrainingClip(clip);var animation=_anim.GetAnimation(actual);
  var tracks=Enumerable.Range(0,animation.GetTrackCount()).Select(i=>new NewWorldImportedMotionContract.Track((int)animation.TrackGetType(i),animation.TrackGetPath(i).ToString(),animation.TrackGetKeyCount(i))).ToArray();
  var times=Enumerable.Range(0,animation.GetTrackCount()).Select(i=>Enumerable.Range(0,animation.TrackGetKeyCount(i)).Select(k=>animation.TrackGetKeyTime(i,k)).ToArray()).ToArray();
  if(retainedBody?!HasConfiguredRetainedBodyRole(clip):!NewWorldImportedMotionContract.Validate(clip,animation.Length,tracks,times)){All31SourceMotionDiagnostic="fallback_exact_import_contract";return false;}
  // Reject foreign/stale ownership before cleanup can stop the current player.
  CancelAll31SourceMotion();
  _all31Clip=actual;_all31Life=cue.Generation;_trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=cue.Death?999:animation.Length;_playing=clip;_playingSpeed=1;
  RecordAll31SourceMotionScope(cue);SetMeta("new_world_motion_source",retainedBody?ConfiguredRetainedRoleSource(clip):(cue.Death?"die_267":"hit_181"));if(retainedBody)RemoveMeta("new_world_motion_source_channels");else SetMeta("new_world_motion_source_channels",99);SetMeta("new_world_motion_bound_tracks",animation.GetTrackCount());SetMeta("new_world_motion_request",cue.RequestSequence);SetMeta("new_world_motion_combat_revision",cue.CombatRevision);SetMeta("new_world_motion_target_life",cue.Generation);SetMeta("new_world_motion_map_epoch",cue.Scope.MapEpoch);SetMeta("new_world_motion_connection",cue.Scope.ConnectionGeneration);SetMeta("new_world_motion_cancelled",false);SetMeta("all31_motion_natural_finished",false);
  if(cue.Death)
  {
   var player=_anim;var owner=_all31Death.Begin(cue,actual,GetInstanceId(),player.GetInstanceId());
   _all31Finished=(StringName finished)=>
   {
    if(retainedBody&&!HasConfiguredRetainedBody()||_all31Death.Owner!=owner||finished.ToString()!=actual||!Dead||_newConfiguredCombatLife!=owner.Generation||!Visible||_all31NaturalFinishQueued)return;
    _all31NaturalFinishQueued=true;
    // Signal observer sees the same dead, visible actor. Defer hide until all real signal observers ran.
    SetMeta("all31_motion_natural_finished",true);
    Callable.From(()=>
    {
     if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!GodotObject.IsInstanceValid(player))return;
     if(retainedBody&&!HasConfiguredRetainedBody()||_all31Death.Owner!=owner||!Dead||_newConfiguredCombatLife!=owner.Generation)return;
     if(_all31Death.AnimationFinished(owner,finished.ToString(),GetInstanceId(),player.GetInstanceId()))
     {Visible=false;All31SourceMotionDiagnostic="server_dead_source_animation_finished_no_gameplay_event";DisconnectAll31Finished();}
    }).CallDeferred();
   };
   player.AnimationFinished+=_all31Finished;Visible=true;
  }
  WakeConfiguredIdleAnimation();
  animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(actual,0,1);_anim.Advance(0);
  All31SourceMotionDiagnostic=retainedBody?(cue.Death?$"NEW_server_dead_retained_{ConfiguredRetainedRoleSource(clip).Replace("_", "")}_wait_actual_finished":$"NEW_retained_{ConfiguredRetainedRoleSource(clip).Replace("_", "")}_receipt_delayed"):(cue.Death?"NEW_server_dead_original_die267_wait_actual_finished":"NEW_original_hit181_receipt_delayed");return true;
 }
 private void DisconnectAll31Finished(){if(_all31Finished is not null&&_anim is not null&&GodotObject.IsInstanceValid(_anim))_anim.AnimationFinished-=_all31Finished;_all31Finished=null;}
 internal void ReconcileAll31SourceMotion(MotionScope scope,NewConfiguredAll31HealthRow row)
 {
  if(_all31Death.Owner is null)return;
  if(_anim is null||!_all31Death.Reconcile(scope,row,Dead,GetInstanceId(),_anim.GetInstanceId()))CancelAll31SourceMotion();else Visible=true;
 }
 internal void TickAll31SourceMotion()
 {
  if(_all31Death.Owner is not{} owner)return;
  if(_configuredRetainedBodyWasBound&&!HasConfiguredRetainedBody()||!Dead||_newConfiguredCombatLife!=owner.Generation||_anim is null||_anim.GetInstanceId()!=owner.AnimationPlayerInstanceId){CancelAll31SourceMotion();return;}
  Visible=true; // Complete unrelated server HP refresh cannot prematurely hide this owned death playback.
 }
 // Reads existing receipt ownership only: never starts/restarts a death or
 // interprets elapsed time as AnimationFinished.
 internal bool RetainAll31DeathForInteraction(uint prototype,uint model,MotionScope scope,long generation)
 {
  bool live=NativePresentation&&_newConfiguredCombatLife==generation&&IsInsideTree()&&!IsQueuedForDeletion()&&Visible&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&AllowsConfiguredWulaiFallback();
  bool clip=live&&_all31Death.Owner is{} held&&_all31Clip==held.ImportedClipPath&&_all31Life==generation&&
   (_all31NaturalFinishQueued||_anim!.IsPlaying()&&_anim.CurrentAnimation.ToString()==held.ImportedClipPath);
  return NewAll31DeathInteractionGate.ShouldPreserve(prototype,model,scope,EntityId,generation,_all31Death.Owner,GetInstanceId(),live?_anim!.GetInstanceId():0,Dead,live,clip);
 }
 internal void CancelAll31SourceMotion()
 {
  DisconnectAll31Finished();_all31Death.Cancel();_all31NaturalFinishQueued=false;
  if(_all31Clip.Length>0&&_anim is not null&&GodotObject.IsInstanceValid(_anim)&&_anim.CurrentAnimation==_all31Clip&&_all31Life==_newConfiguredCombatLife)
  {_anim.Stop();_actionTime=Dead?999:0;_playing="";if(!Dead)Play(_moving?"run":"idle");}
  _all31Clip="";Visible=!Dead;SetMeta("new_world_motion_cancelled",true);All31SourceMotionDiagnostic="cancelled_not_natural_finish_no_gameplay_write";
 }
}
