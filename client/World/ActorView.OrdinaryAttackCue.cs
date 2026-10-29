using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class ActorView
{
 private int _ordinaryAttackConnection;
 private NewOrdinaryPlayerLifeScope? _ordinaryAttackScope;
 private long _ordinaryAttackPlayerLife,_ordinaryAttackSequence;
 // NEW post-result presentation, not a windup, damage permit, or original GS timing.
 // Called only for an already accepted Damaged message and the current mounted source.
 internal bool PlayOrdinaryAttackCue(int localConnection,NewOrdinaryPlayerLifeScope scope,long playerLife,
  NewOrdinaryPlayerDamageProof proof,NewConfiguredEntityPresentation source,NewConfiguredMeshChoice choice)
 {
  try { NewConfiguredOrdinaryPlayerLifeProtocol.Validate(scope);NewConfiguredOrdinaryPlayerLifeProtocol.Validate(proof); }
  catch(InvalidDataException){return false;}
  if(localConnection<1||playerLife<1||localConnection<_ordinaryAttackConnection||
   source.EntityId!=EntityId||proof.AttackerEntityId!=EntityId||source.ClientMapId!=scope.MapId||
   source.Role!="Monster"||!source.CombatEnabled||!source.ModelBindingVerified||choice.IsFallback||
   choice.ModelPath!=ModelPath||choice.ResourceName!=source.ResourceName||
   NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(source)||
   _configuredNpcIdleWasBound||_configuredNpcIdleOwner is not null||_npcFacingOwner is not null||
   !NativePresentation||Dead||!Visible||!IsVisibleInTree()||!IsInsideTree()||IsQueuedForDeletion()||
   _model is null||_anim is null||_newConfiguredCombatLife!=proof.AttackerGeneration||
   _overheadHealth?.State is not{HasValue:true} hp||hp.EntityId!=EntityId||hp.Generation!=proof.AttackerGeneration||
   hp.Revision!=proof.AttackerRevision||hp.Hp<=0||!GodotObject.IsInstanceValid(_facing)||!IsAncestorOf(_facing))return false;
  if(localConnection==_ordinaryAttackConnection&&_ordinaryAttackScope is{} old&&
   (scope.CharacterId!=old.CharacterId||scope.ConnectionGeneration!=old.ConnectionGeneration||
    scope.MapEpoch<old.MapEpoch||scope.MapEpoch==old.MapEpoch&&scope!=old||
    playerLife<_ordinaryAttackPlayerLife||proof.EventSequence<=_ordinaryAttackSequence))return false;
  bool retained=HasConfiguredRetainedBody();
  bool originalWulai=source.ModelId==NewConfiguredPresentationPolicy.WulaiModelId&&
   source.ResourceName==NewConfiguredPresentationPolicy.WulaiResource&&AllowsConfiguredWulaiFallback();
  if(!retained&&!originalWulai)return false;
  // Consume even suppressed/missing-role cues: never replay an old hit after hurt ends.
  _ordinaryAttackConnection=localConnection;_ordinaryAttackScope=scope;
  _ordinaryAttackPlayerLife=playerLife;_ordinaryAttackSequence=proof.EventSequence;
  string current=_anim.CurrentAnimation.ToString();
  bool receipt=(_all31Life==_newConfiguredCombatLife&&_all31Clip.Length>0&&current==_all31Clip)||
   (_newWorldMotionLife==_newConfiguredCombatLife&&_newWorldTargetClip.Length>0&&current==_newWorldTargetClip);
  if(_trainingPlayback||SourceSkillHoldsAnimation||_predictedMotion is not null||_snapshotMotion is not null||
   receipt&&_anim.IsPlaying()||_actionTime>0&&_playing is "hurt" or "death"||retained&&!HasConfiguredRetainedBodyRole("attack"))return false;
  string? clip=_anim.GetAnimationList().FirstOrDefault(x=>x=="attack"||x.EndsWith("/attack",StringComparison.Ordinal));
  if(string.IsNullOrEmpty(clip))return false;
  var animation=_anim.GetAnimation(clip);
  if(animation.LoopMode!=Animation.LoopModeEnum.None||!double.IsFinite(animation.Length)||
   animation.Length is <=0 or >30||animation.GetTrackCount() is <1 or >512)return false;
  for(int i=0;i<animation.GetTrackCount();i++)
   if(animation.TrackGetType(i) is not(Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)||
    animation.TrackGetKeyCount(i) is <1 or >10000)return false;
  if(proof.DirectionX is{} x&&proof.DirectionZ is{} z)_desiredHeading=Mathf.Atan2(-(float)x,(float)z);
  WakeConfiguredIdleAnimation();_actionTime=animation.Length;_playing="attack";_playingSpeed=1;
  _anim.Stop();_anim.Play(clip,0,1);_anim.Advance(0);
  SetMeta("ordinary_attack_cue_sequence",proof.EventSequence);
  SetMeta("ordinary_attack_cue_source",retained?ConfiguredRetainedRoleSource("attack"):"act_274");
  SetMeta("ordinary_attack_cue_mode","NEW-post-damage-original-role");
  return true;
 }
}
