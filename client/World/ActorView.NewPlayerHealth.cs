using Godot;
using Jianxia2.Client.SkillVisual.Unarmed;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 private long _playerHealthLocalConnection,_playerHealthLife,_playerHealthRevision;private NewPlayerHealthScope? _playerHealthVisualScope;
 // Only Main's admitted ContactDamage event calls this; never a monster cue, timer,
 // request, or HP mutation. Imported male1011 k_hit_m1 hurt is a display fallback, not GS timing.
 internal bool TryPlayNewPlayerHealthContact(long localConnection,NewPlayerHealthState state)
 {
  NewConfiguredPlayerHealthProtocol.Validate(state);return PlayNewPlayerHealthContactCore(localConnection,state);
 }
 internal bool TryPlayNewMapOwnedPlayerHealthContact(long localConnection,NewPlayerHealthState state)
 {NewConfiguredMapOwnedPlayerHealthProtocol.Validate(state);return PlayNewPlayerHealthContactCore(localConnection,state);}
 private bool PlayNewPlayerHealthContactCore(long localConnection,NewPlayerHealthState state)
 {
  if(localConnection<1||localConnection<_playerHealthLocalConnection||state.Hp<=0||state.Cause is null||Dead||!NativePresentation||ModelPath!=UnarmedSourceData.ModelPath||_model is null||_anim is null||!IsInsideTree()||IsQueuedForDeletion()||!NewWorldSourceMotionAssets.ExactHero(_model))return false;
  if(localConnection==_playerHealthLocalConnection&&_playerHealthVisualScope is{} previous)
  {if(state.Scope.ConnectionGeneration!=previous.ConnectionGeneration||state.Scope.MapEpoch<previous.MapEpoch||state.Scope.MapEpoch==previous.MapEpoch&&state.Scope!=previous)return false;if(state.Scope==previous&&(state.LifeSequence<_playerHealthLife||state.LifeSequence==_playerHealthLife&&state.HealthRevision<=_playerHealthRevision))return false;}
  _playerHealthLocalConnection=localConnection;_playerHealthVisualScope=state.Scope;_playerHealthLife=state.LifeSequence;_playerHealthRevision=state.HealthRevision;
  string actual;try{actual=TrainingClip("hurt");}catch(InvalidDataException){SetMeta("new_player_health_visual","hurt_unavailable_HP_unchanged");return false;}
  var animation=_anim.GetAnimation(actual);
  if(!double.IsFinite(animation.Length)||animation.Length is <=0 or >30||animation.GetTrackCount() is <1 or >512)return false;
  for(int i=0;i<animation.GetTrackCount();i++)if(animation.TrackGetType(i) is not (Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)||animation.TrackGetKeyCount(i) is <1 or >10000)return false;
  WakeConfiguredIdleAnimation();_trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=animation.Length;_playing="hurt";_playingSpeed=1;
  animation.LoopMode=Animation.LoopModeEnum.None;_anim.Stop();_anim.Play(actual,0,1);_anim.Advance(0);
  SetMeta("new_player_health_visual","NEW_authoritative_contact_imported_hurt_no_HP_write");SetMeta("new_player_health_visual_revision",state.HealthRevision);return true;
 }
}
