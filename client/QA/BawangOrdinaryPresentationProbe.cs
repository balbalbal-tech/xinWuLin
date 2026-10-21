using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Bawang;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;
// Synthetic admitted receipts through the actual AdventureView owner forwarding
// seam. This proves presentation plumbing, not network admission or settlement.
public partial class BawangOrdinaryPresentationProbe:Node3D
{
 private int _checks;private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);_checks++;GD.Print("PASS BAWANG_ORDINARY "+name);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var v in Nodes(c))yield return v;}
 private static int AudioCount(Node n)
 {
  using var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),BawangPresentationProfile.DamageSoundPath,default,100_000));
  return Nodes(n).OfType<AudioStreamPlayer>().Count(p=>{if(!GodotObject.IsInstanceValid(p)||p.IsQueuedForDeletion())return false;using var actual=p.Stream;return actual is not null&&Math.Abs(actual.GetLength()-expected.GetLength())<1e-8;});
 }
 public override async void _Ready()
 {
  try
  {
   var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
   actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
   var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
   var camera=new Camera3D{Position=new Vector3(0,2,4),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,1,0),Vector3.Up);
   var d=MobileBawangRootContract.Definition();var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
   Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d)&&d.Requirement is{WeaponType:1005,CostKind:"mp",Amount:4},"exact_new_recovery_identity_glove_MP4");
   TumoDemoVisualIdentity Bind(long owner,bool stages=true)
   {
    visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),d,true);
    if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("bind188");
    if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,566)||!visual.Observe(owner,id,3,195,333)))throw new InvalidDataException("bind193_195");return id;
   }
   bool Forward(long owner,TumoDemoVisualIdentity id,long sequence,int result,long damage,out bool shown,Func<bool>? current=null,int ordinal=1)
    =>AdventureView.ForwardMobileBladeRootConfirmedDamage(11793,visual,owner,id,sequence,result,damage,target,current??(()=>true),ordinal,out shown);
   var one=Bind(1,false);Check(visual.ActionCount==0&&visual.BawangImpactCount==0,"accepted188_no_predicted_action_or_hit");
   Check(visual.Observe(1,one,1,193)&&actor.CurrentClip=="skill_gb_1010_m1"&&visual.ActionCount==1,"193_exact_original_Bawang_action");
   var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
   Check(sampler.BoundTrackCount==126&&!visual.Observe(1,one,1,193),"all126_original_tracks_duplicate193_denied");
   Check(visual.ReadyStartCount==0&&!Nodes(visual).OfType<MeshInstance3D>().Any()&&BawangPresentationProfile.ReadyStatus.Contains("disabled"),"unclosed_original_dual_hand_Ready_disabled_no_substitute");
   Check(Forward(1,one,2,2,50,out bool shown)&&!shown,"actual_Adventure_seam_routes_but_pre195_does_not_present");
   Check(visual.Observe(1,one,2,194,566)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0,"source_empty_Channel_no_borrowed_sound");
   Check(visual.Observe(1,one,3,195,333)&&visual.ActionCount==1&&visual.BawangImpactCount==0,"195_no_action_replay_no_predicted_damage");
   Check(!AdventureView.ForwardMobileBladeRootConfirmedDamage(11069,visual,1,one,4,2,50,target,()=>true,1,out _),"wrong_actual_display_rejected_by_real_forwarding_seam");
   Check(!Forward(1,one with{Definition=d with{ConfigurationDigest=new string('0',64)}},4,2,50,out _),"forged64_definition_not_routed");
   Check(Forward(1,one with{TargetCreation=new object()},4,2,50,out shown)&&!shown,"wrong_target_creation_not_presented");
   Check(Forward(1,one,4,2,50,out shown)&&shown&&visual.BawangImpactCount==1&&visual.BawangHitSoundCount==1&&AudioCount(visual)==1,"positive176_original_Sphere_and_exact_bwqC");
   var effect=Nodes(target).OfType<BawangSphereHitEffect>().Single(x=>!x.Finished);
   Check(effect.MaterialsForInspection.Count==1&&effect.AllocatedParticleCount==11&&effect.DisplaysForInspection.All(p=>p.Layer==3),"one_original_Sphere_layer_NO_Shape19_fallback");
   Check(Forward(1,one,5,2,50,out shown)&&!shown&&Forward(1,one,5,2,50,out shown,ordinal:2)&&!shown&&AudioCount(visual)==1,"duplicate_or_child_ordinal_never_replays_audio_hit");
   visual.Advance(.9);Check(visual.Active&&actor.CurrentClip=="skill_gb_1010_m1","full_point90000004_keytail_not_cropped_to_stage899");
   Check(visual.Observe(1,one,6,197)&&actor.CurrentClip=="idle","ordinary197_releases_action");
   var zero=Bind(2);int hits=visual.BawangImpactCount;Check(Forward(2,zero,4,2,0,out shown)&&!shown&&Forward(2,zero,5,2,50,out shown)&&!shown&&visual.BawangImpactCount==hits,"zero_consumes_ordinal_no_reinterpretation");
   var miss=Bind(3);Check(Forward(3,miss,4,1,0,out shown)&&!shown&&visual.BawangImpactCount==hits,"miss_no_source_hit_or_audio");
   var cancel=Bind(4);Forward(4,cancel,4,2,50,out _);Check(visual.Observe(4,cancel,5,197,isCanceled:true)&&visual.BawangTailCount==0&&AudioCount(visual)==0&&actor.CurrentClip=="idle","cancel_cleans_owned_action_hit_audio");
   Check(Forward(4,cancel,6,2,50,out shown)&&!shown,"late176_after_cancel_not_presented");
   var reborn=Bind(5);bool current=true;Forward(5,reborn,4,2,50,out _,()=>current);current=false;visual.Advance(0);Check(visual.BawangTailCount==0,"target_lifetime_replacement_cleans_owned_tail");
   var leaving=Bind(6);Forward(6,leaving,4,2,50,out _);RemoveChild(target);Check(visual.BawangTailCount==0,"target_tree_exit_immediate_cleanup");target.QueueFree();visual.Retire();
   Check(!visual.Active&&visual.PlayingSoundCount==0&&actor.CurrentClip=="idle","scope_retire_complete");visual.QueueFree();actor.QueueFree();camera.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);
   GD.Print("BAWANG_ORDINARY_PRESENTATION_PASS "+_checks);GetTree().Quit(0);
  }catch(Exception e){GD.PushError("BAWANG_ORDINARY_PRESENTATION_FAIL "+e);GetTree().Quit(1);}
 }
}
