using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Mingjing;
namespace Jianxia2.Client.QA;
// Synthetic admitted receipts use the actual ordinary controller and the exact
// AdventureView owner176 forwarding seam. Separate real TCP proves admission.
public partial class MingjingOrdinaryPresentationProbe:Node3D
{
 private int _checks;
 private void Check(bool b,string s){if(!b)throw new InvalidDataException(s);_checks++;GD.Print("PASS MINGJING_RECOVERY_ORDINARY "+s);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var v in Nodes(c))yield return v;}
 private static int AudioCount(Node n)
 {
  using var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),MingjingPresentationProfile.ChannelSoundPath,default,32768));int count=0;
  foreach(var p in Nodes(n).OfType<AudioStreamPlayer>())if(GodotObject.IsInstanceValid(p)&&!p.IsQueuedForDeletion())
  {using var actual=p.Stream;if(actual is not null&&expected is not null&&Math.Abs(actual.GetLength()-expected.GetLength())<1e-8)count++;}
  return count;
 }
 public override async void _Ready()
 {
  try
  {
   var d=MobileMingjingRootContract.Definition();var source=MingjingPresentationProfile.Load(d);
   Check(MobileBladeRootCombatContract.ActionCatalogVersion==40&&MobileBladeRootCombatContract.IsDefinitionShapeValid(d)&&MobileBladeObserverContract.IsDefinitionValid(d),"exact_candidate40_owner_and_observer_contract");
   Check(source.Tracks.Count==123&&source.ClipName=="skill_sl_2003_m1"&&source.SourceKeyExtent>1.333&&source.SourceKeyExtent<1.334&&d.NormalStopMilliseconds==1334,"original123_tracks_full1333ms_keytail_no_truncation");
   var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
   uint guid=MobileFuhuWeaponCatalog.WireGuid(42);var projection=OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=1010,Guid=guid,SerialNumber=guid,Count=1,Owner=42,Creator=42}}]);
   Check(projection.UnmappedItems==0&&projection.Weapon?.UnityItem==1010,"actual_ordinary_type1010_projection_not_borrowed_blade_or_glove");
   actor.SetCombatTestEquipmentAppearance(projection.Weapon);actor._Process(.01);Check(actor.SourceMeshCount==5&&actor.EquippedAppearanceAttachmentCount==1&&actor.EquippedAppearanceResource=="wea_spear_10","actual_native1011_real_staff_model");
   var target=new ActorView();AddChild(target);target.Initialize(28733,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
   var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
   TumoDemoVisualIdentity Root(long owner,bool stages=true)
   {
    visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),d,true);
    if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("mingjing_bind188");
    if(stages&&(!visual.Observe(owner,id,1,193,0)||!visual.Observe(owner,id,2,194,checked((int)d.ChannelMilliseconds))||!visual.Observe(owner,id,3,195,checked((int)d.CastMilliseconds))))throw new InvalidDataException("mingjing_stages");return id;
   }
   bool Forward(long owner,TumoDemoVisualIdentity id,long seq,int result,long damage,int ordinal,out bool shown,Func<bool>? current=null)
    =>AdventureView.ForwardMobileBladeRootConfirmedDamage(11049,visual,owner,id,seq,result,damage,target,current??(()=>true),ordinal,out shown);
   var first=Root(1,false);Check(visual.ActionCount==0&&visual.PlayingSoundCount==0,"188_never_predicts_action_or_audio");
   Check(!visual.Observe(1,first,1,194,checked((int)d.ChannelMilliseconds)),"194_before193_rejected");
   Check(visual.Observe(1,first,2,193,0)&&visual.ActionCount==1&&actor.CurrentClip==source.ClipName,"193_original_action_once");
   var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,3,193,0),"all123_original_paths_and_duplicate193_suppression");
   actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip==source.ClipName,"idle_cannot_replace_original_lease");
   Check(Forward(1,first,4,2,9,1,out var shown)&&!shown,"production_forwarding_routes_but_rejects_early176");
   Check(!visual.Observe(1,first,4,194,502),"wrong194_time_rejected");
   Check(visual.Observe(1,first,5,194,501)&&visual.ChannelSoundCount==1&&visual.PlayingSoundCount==1&&AudioCount(visual)==1,"actual194_own_original_ytllyp_first_size_token_once");
   Check(!visual.Observe(1,first,6,194,501)&&visual.ChannelSoundCount==1&&AudioCount(visual)==1,"duplicate194_no_second_original_sound");
   Check(visual.Observe(1,first,7,195,466)&&visual.ActionCount==1&&visual.DamageSoundCount==0&&!Nodes(visual).OfType<MeshInstance3D>().Any(),"195_no_replayed_action_or_unresolved_Hit_placeholder");
   Check(!AdventureView.ForwardMobileBladeRootConfirmedDamage(11806,visual,1,first,8,2,9,target,()=>true,1,out _),"actual_Adventure_wrong_display_rejected");
   Check(!Forward(1,first with{Definition=d with{DefinitionId="unknown"}},8,2,9,1,out _),"actual_Adventure_unknown_definition_rejected");
   Check(!Forward(1,first with{RootCombat=false},8,2,9,1,out _),"actual_Adventure_nonroot_rejected");
   Check(Forward(1,first with{TargetCreation=new object()},8,2,9,1,out shown)&&!shown,"wrong_target_lifetime_no_audio");
   Check(Forward(1,first,8,2,9,1,out shown)&&shown&&visual.DamageSoundCount==0&&AudioCount(visual)==1,"actual_Adventure_positive176_source_Hit_silent_keeps_only194_audio");
   Check(Forward(1,first,9,2,9,1,out shown)&&!shown&&Forward(1,first,10,2,9,2,out shown)&&!shown&&AudioCount(visual)==1,"duplicate176_and_unimplemented_child_ordinal_rejected");
   sampler.Sample(source.SourceKeyExtent);
   Check(source.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);if(p is null)return false;var v=t.Kind=="Rotation"?Vector3.Zero:t.Vector(source.SourceKeyExtent);return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(v))<1e-5,"Scale"=>p.Scale.DistanceTo(v)<1e-5,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(source.SourceKeyExtent)))>.99999,_=>false};}),"all123_actual_endpoint_poses_match_original_tail");
   visual.Advance(source.SourceKeyExtent);Check(sampler.Completed&&actor.CurrentClip=="idle"&&visual.Active,"original_full_tail_releases_actor_without_inventing197");
   Check(visual.Observe(1,first,11,197)&&!visual.Active&&Forward(1,first,12,2,9,1,out shown)&&!shown,"real197_retires_root_future176_ignored");
   foreach(bool miss in new[]{false,true})
   {var id=Root(miss?3:2);long owner=miss?3:2;int count=visual.DamageSoundCount;Check(Forward(owner,id,4,miss?1:2,0,1,out shown)&&!shown&&Forward(owner,id,5,2,9,1,out shown)&&!shown&&visual.DamageSoundCount==count&&AudioCount(visual)==1,(miss?"miss":"zero")+"_consumes_ordinal_never_reinterpreted");}
   var cancel=Root(4,false);visual.Observe(4,cancel,1,193,0);Check(visual.Observe(4,cancel,2,197,isCanceled:true)&&actor.CurrentClip=="idle"&&!visual.Observe(4,cancel,3,194,501),"matching_cancel_releases_action_and_future194");
   var damage=Root(5);Forward(5,damage,4,2,9,1,out shown);Check(shown&&AudioCount(visual)==1,"new_root_owns_only_original194_channel_audio");
   Check(visual.Observe(5,damage,5,197,isCanceled:true)&&AudioCount(visual)==0&&visual.PlayingSoundCount==0,"cancel_retires_only_this_owner194_channel_audio");
   var stale=Root(6);Check(Forward(6,stale,4,2,9,1,out shown,()=>false)&&!shown&&AudioCount(visual)==1,"retired_scope_gate_drops176_without_borrowed_Hit");
   var exit=Root(7);Forward(7,exit,4,2,9,1,out _);RemoveChild(actor);Check(!visual.Active&&visual.PlayingSoundCount==0,"caster_tree_exit_cleans_all_owned_lifetimes");
   actor.QueueFree();target.QueueFree();visual.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0,"source_model_owned_cache_cleared");
   await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);GD.Print("MINGJING_RECOVERY_ORDINARY_PRESENTATION_PASS "+_checks);GetTree().Quit(0);
  }
  catch(Exception e){GD.PushError("MINGJING_RECOVERY_ORDINARY_PRESENTATION_FAIL "+e);GetTree().Quit(1);}
 }
}
