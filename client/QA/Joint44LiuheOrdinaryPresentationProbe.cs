using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Liuhe;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;
// Synthetic admitted receipts through the actual AdventureView seam. It is
// deliberately separate from authority/TCP. Unclosed original Go/Hit are absent.
public partial class Joint44LiuheOrdinaryPresentationProbe:Node3D
{
 private int _checks;private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);_checks++;GD.Print("PASS JOINT44_LIUHE_ORDINARY "+name);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var v in Nodes(c))yield return v;}
 private static int AudioCount(Node n,string path)
 {
  using var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,100_000));
  return Nodes(n).OfType<AudioStreamPlayer>().Count(p=>{if(!GodotObject.IsInstanceValid(p)||p.IsQueuedForDeletion())return false;using var actual=p.Stream;return actual is not null&&Math.Abs(actual.GetLength()-expected.GetLength())<1e-8;});
 }
 public override async void _Ready()
 {
  try
  {
   var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
   actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
   var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
   var d=MobileLiuheRootContract.Definition();var profile=LiuhePresentationProfile.Load(d);
   Check(profile.Tracks.Count==126&&profile.SourceKeyExtent==.86666673&&profile.PlaybackDurationSeconds==1,"full126_tracks831_keys_checked_by_pinned_profile_no_resampling");
   var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
   Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d)&&d.Requirement is{WeaponType:1005,CostKind:"mp",Amount:5},"exact110_recovery_identity_glove_MP5");
   TumoDemoVisualIdentity Bind(long owner,bool stages=true)
   {
    visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),d,true);
    if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("bind188");
    if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,566)||!visual.Observe(owner,id,3,195,300)))throw new InvalidDataException("bind193_195");return id;
   }
   bool Forward(long owner,TumoDemoVisualIdentity id,long sequence,int result,long damage,out bool shown,Func<bool>? current=null,int ordinal=1)
    =>AdventureView.ForwardMobileBladeRootConfirmedDamage(11798,visual,owner,id,sequence,result,damage,target,current??(()=>true),ordinal,out shown);
   int A()=>AudioCount(visual,LiuhePresentationProfile.ChannelSoundPath);int C()=>AudioCount(visual,LiuhePresentationProfile.DamageSoundPath);
   var one=Bind(1,false);Check(visual.ActionCount==0&&visual.PlayingSoundCount==0,"accepted188_no_prediction");
   Check(visual.Observe(1,one,1,193)&&actor.CurrentClip=="skill_gb_1008_m1"&&visual.ActionCount==1,"193_exact_original_Liuhe_action");
   var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
   Check(sampler.BoundTrackCount==126&&!visual.Observe(1,one,1,193),"all126_original_tracks_duplicate193_denied");
   Check(visual.ReadyStartCount==0&&LiuhePresentationProfile.ReadyStatus=="original_Ready_null"&&!Nodes(visual).OfType<MeshInstance3D>().Any(),"original_null_Ready_not_borrowed");
   Check(Forward(1,one,2,2,50,out bool shown)&&!shown,"actual_seam_pre195_no_predicted_hit");
   Check(visual.Observe(1,one,2,194,566)&&visual.ChannelSoundCount==1&&A()==1&&C()==0,"194_lhqfA_exact_one_selected_size_group_not_four_mix");
   Check(!visual.Observe(1,one,2,194,566)&&visual.ChannelSoundCount==1&&A()==1,"duplicate194_does_not_replay_original_audio");
   Check(visual.Observe(1,one,3,195,300)&&visual.ActionCount==1&&A()==1&&C()==0,"195_no_action_audio_replay");
   Check(LiuhePresentationProfile.GoStatus.Contains("disabled",StringComparison.Ordinal)&&LiuhePresentationProfile.HitStatus.Contains("disabled",StringComparison.Ordinal)&&!Nodes(visual).OfType<MeshInstance3D>().Any(),"unclosed_Go_Hit_named_disabled_no_substitute");
   Check(!AdventureView.ForwardMobileBladeRootConfirmedDamage(11793,visual,1,one,4,2,50,target,()=>true,1,out _),"wrong_actual_display_rejected");
   Check(!Forward(1,one with{Definition=d with{ConfigurationDigest=new string('0',64)}},4,2,50,out _),"forged64_definition_not_routed");
   Check(Forward(1,one with{TargetCreation=new object()},4,2,50,out shown)&&!shown,"wrong_target_creation_not_presented");
   int before=visual.DamageSoundCount;
   Check(Forward(1,one,4,2,50,out shown)&&shown&&visual.DamageSoundCount==before+1&&A()==1&&C()==1,"positive176_exact_lhqfC_not_other_root_Hit");
   Check(Forward(1,one,5,2,50,out shown)&&!shown&&Forward(1,one,5,2,50,out shown,ordinal:2)&&!shown&&C()==1,"duplicate_and_child239_never_replay");
   visual.Advance(.86666673);Check(visual.Active&&actor.CurrentClip=="skill_gb_1008_m1","full_keytail_no_automatic195_or197");
   Check(visual.Observe(1,one,6,197)&&actor.CurrentClip=="idle"&&A()==1&&C()==1,"normal197_releases_action_preserves_confirmed_one_shots");
   var zero=Bind(2);before=visual.DamageSoundCount;Check(Forward(2,zero,4,2,0,out shown)&&!shown&&Forward(2,zero,5,2,50,out shown)&&!shown&&visual.DamageSoundCount==before&&C()==0,"zero_consumed_no_later_reinterpretation");
   var miss=Bind(3);Check(Forward(3,miss,4,1,0,out shown)&&!shown&&visual.DamageSoundCount==before&&C()==0&&A()==1,"miss_no_damage_sound_preserves_real_Channel");
   var cancel=Bind(4);Forward(4,cancel,4,2,50,out _);
   Check(visual.Observe(4,cancel,5,197,isCanceled:true)&&C()==0&&A()==1&&actor.CurrentClip=="idle","cancel197_cleans_owned_damage_tail_not_Channel_one_shot");
   Check(Forward(4,cancel,6,2,50,out shown)&&!shown&&C()==0,"late176_after_cancel_not_presented");
   var reborn=Bind(5);bool current=true;Forward(5,reborn,4,2,50,out _,()=>current);current=false;visual.Advance(0);Check(C()==0&&A()==1,"target_lifetime_replacement_cleans_only_damage_tail");
   var leaving=Bind(6);Forward(6,leaving,4,2,50,out _);RemoveChild(target);Check(C()==0,"target_tree_exit_immediate_damage_cleanup");target.QueueFree();visual.Retire();
   Check(!visual.Active&&visual.PlayingSoundCount==0&&A()==0&&C()==0&&actor.CurrentClip=="idle","scope_Retire_clears_all_owned_audio");
   Bind(7);RemoveChild(actor);Check(!visual.Active&&visual.PlayingSoundCount==0&&A()==0,"caster_exit_clears_Channel_owned_audio");actor.QueueFree();visual.QueueFree();
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);
   GD.Print("JOINT44_LIUHE_ORDINARY_PRESENTATION_PASS "+_checks);GetTree().Quit(0);
  }catch(Exception e){GD.PushError("JOINT44_LIUHE_ORDINARY_PRESENTATION_FAIL "+e);GetTree().Quit(1);}
 }
}
