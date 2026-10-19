using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using System.Text.Json;
using Jianxia2.Client.SkillVisual.Fuhu;
using Jianxia2.Client.SkillVisual.Tumo;
namespace Jianxia2.Client.QA;

// Synthetic admitted identities on original native actors. No formula, source
// native UseAR0,195196,missile4 or unresolved SpriteShape19 geometry is inferred here.
public partial class BladeFuhuPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS BLADE_FUHU "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            Check(actor.SourceMeshCount==4,"original_male_body_four_meshes_before_equipment");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff);actor._Process(.01);
            Check(actor.SourceMeshCount==5&&actor.EquippedAppearanceAttachmentCount==1&&actor.EquippedAppearanceResource=="wea_spear_10","exact1010_original_staff_mesh_and_right_hand_attachment");
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);target.SetSourceHeading(0);
            Check(target.SourceMeshCount>0&&target.TrainingClipTrackCount("hurt")>0,"original_source1183_target_and_hurt_animation");
            var source=FuhuSourceData.Load();
            using(var profile=JsonDocument.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),FuhuSourceData.Root+"fuhu-source.json",default,250000)))
                Check(source.Tracks.Count==123&&profile.RootElement.GetProperty("Tracks").EnumerateArray().Sum(t=>t.GetProperty("Keys").GetArrayLength())==1103,"independent2001_original123_tracks1103keys_load_full_extent");
            Check(FuhuSourceData.KeyExtent==1.0666667&&FuhuSourceData.SerializedClipStopTime==1,"original1066ms_key_tail_and_serialized1s_are_distinct");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.FuhuDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=46,DisplaySkillId=11046,Level=1,ManaCost=8,ChantMilliseconds=633,ChannelMilliseconds=0,CastMilliseconds=433,NormalStopMilliseconds=1067};
            definition=definition with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(definition.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId)};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&definition.Requirement is{WeaponType:1010,CostKind:"mp",Amount:8}&&definition.Cooldown is{DurationMs:4500}&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==1,"exact46_staff_MP8_CD4500_single_main_without195196");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,bool stages=true)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
                if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("root_fixture");
                if(stages&&(!visual.Observe(owner,id,1,193,633)||!visual.Observe(owner,id,2,194,0)||!visual.Observe(owner,id,3,195,433)))throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first=Root(1,false);bool current=true;
            Check(visual.ActionCount==0&&visual.PlayingSoundCount==0,"accepted188_does_not_predict_action_or_sound");
            Check(!visual.Observe(1,first,1,193,0)&&visual.ActionCount==0,"old_zero_Chant_cannot_start46");
            Check(visual.Observe(1,first,1,193,633)&&visual.ActionCount==1&&actor.CurrentClip==FuhuSourceData.ClipName&&visual.ReadyStartCount==0,"actual193633_independent2001_and_originalReady_empty");
            var sampler=Nodes(actor).OfType<FuhuSourceAnimation>().Single(n=>!n.Finished);
            Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,1,193,633),"all123_real_tracks_and_duplicate193_suppression");
            actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip==FuhuSourceData.ClipName,"idle_sampler_cannot_overwrite_confirmed_action");
            visual.Advance(.633);
            Check(visual.Observe(1,first,2,194,0)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0,"actual194_empty_Channel_stays_silent_no_missile_fhqgA");
            Check(!visual.Observe(1,first,2,194,0)&&visual.ChannelSoundCount==0,"duplicate194_does_not_invent_audio");
            Check(!visual.ObserveConfirmedDamage(1,first,3,2,23,target,()=>current),"176_cannot_precede_actual195");
            Check(visual.Observe(1,first,3,195,433)&&visual.DamageSoundCount==0&&visual.ActionCount==1&&visual.ReadyStartCount==0,"195_does_not_restart_action_or_forge_unboundGo_Hit");
            Check(!Nodes(visual).OfType<MeshInstance3D>().Any()&&!Nodes(visual).Any(n=>n is FuhuUnityVisuals),"no_legacy_fence_or_Shape19_substitute_geometry");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,23,target,()=>current),"wrong_target_creation_cannot_play_damage_sound");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>current)&&visual.DamageSoundCount==1&&visual.PlayingSoundCount==1,"exact_positive176_plays_original_bwqC_once");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),FuhuSourceData.Root+"bwqC.ogg",default,32768)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_damage_stream_matches_original_bwqC");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current)&&!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current,2),"duplicate_main_and_unimplemented195196_cannot_replay_sound");
            visual.Advance(.367);Check(!sampler.Finished&&Math.Abs(sampler.Age-1)<1e-8,"serialized1s_does_not_truncate_original_later_keys");
            // Directly verify every endpoint transform before natural retirement restores idle.
            // A server elapsed threshold alone cannot establish local sampling completion.
            sampler.Sample(FuhuSourceData.KeyExtent);
            bool all=source.Tracks.All(t=>
            {
                var p=sampler.ReadBoundPose(t.Path);if(p is null)return false;
                return t.Kind switch{"Position"=>p.Position.DistanceTo(FuhuSourceData.Reflect(t.Vector(FuhuSourceData.KeyExtent)))<1e-5f,
                    "Scale"=>p.Scale.DistanceTo(t.Vector(FuhuSourceData.KeyExtent))<1e-5f,
                    "Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(FuhuSourceData.KeyExtent)))>.99999f,_=>false};
            });
            Check(all,"all123_original1066ms_endpoint_poses_sampled");
            visual.Advance(FuhuSourceData.KeyExtent-1);
            Check(sampler.Finished&&actor.CurrentClip=="idle"&&visual.Active,"natural_full_tail_end_does_not_fabricate197");
            var position=actor.Position;var heading=actor.SourceHeadingDegrees;
            Check(visual.Observe(1,first,6,197)&&!visual.Active&&visual.PlayingSoundCount==1&&actor.Position==position&&actor.SourceHeadingDegrees==heading,"normal197_keeps_confirmed_sound_tails_and_current_pose");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,23,target,()=>current),"stopped_root_cannot_issue_new_sound");
            current=false;visual.Advance(0);Check(visual.PlayingSoundCount==0,"new_creation_retires_confirmed_damage_tail");
            var zero=Root(2);int count=visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,23,target,()=>true)&&visual.DamageSoundCount==count,"zero_consumes_main_silently_without_later_replay");
            var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.DamageSoundCount==count,"dodge_never_plays_damage_sound");
            var canceled=Root(4,false);visual.Observe(4,canceled,1,193,633);
            Check(visual.Observe(4,canceled,2,197,isCanceled:true)&&actor.CurrentClip=="idle"&&!visual.Observe(4,canceled,3,194,0)&&!visual.ObserveConfirmedDamage(4,canceled,4,2,23,target,()=>true),"matching_cancel_during633_Chant_clears_action_without194_or_Hit");
            var cancelTail=Root(5);visual.ObserveConfirmedDamage(5,cancelTail,4,2,23,target,()=>true);
            Check(visual.Observe(5,cancelTail,5,197,isCanceled:true)&&visual.PlayingSoundCount==0,"matching46_cancel_clears_its_confirmed_damage_tail");
            var fatal=Root(6);target.UpdateState(Vector3.Zero,false,true,true);string death=target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(6,fatal,4,2,23,target,()=>true)&&target.Dead&&target.CurrentClip==death,"fatal_same_creation_sound_never_overwritesDeath");
            RemoveChild(target);Check(visual.PlayingSoundCount==0,"actual83_target_tree_exit_retires_bwqC_immediately");target.QueueFree();
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0,"scope_retirement_clears_both_audio_lanes");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);
            Check(actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0,"true_hand0_swap_removes_original_staff_geometry");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_FUHU {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL BLADE_FUHU "+error);GetTree().Quit(1);}
    }
}
