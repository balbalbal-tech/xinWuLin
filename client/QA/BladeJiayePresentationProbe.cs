using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
namespace Jianxia2.Client.QA;

// Original actor/glove-with-no-hand-model and mesh/texture/audio; synthetic
// already-admitted receipts. No damage formula, original server clock or pixels claim.
public partial class BladeJiayePresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS BLADE_JIAYE "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            int bodyCount=actor.SourceMeshCount;actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            Check(bodyCount==4&&actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0,"real1005_hand0_keeps_body_without_fake_weapon_geometry");
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);target.SetSourceHeading(0);
            Check(target.SourceMeshCount>0&&target.ResolveSourceSocket(JiayeSourceData.HitSocket) is not null,"original_source1183_model_and_exact_hit0_socket");
            var source=JiayeSourceData.Load();
            Check(source.Tracks.Count==123&&source.Layers.Count==4&&source.Vertices.Length==24&&source.Indices.Length==36&&JiayeSourceData.ClipDuration==.6&&JiayeSourceData.SerializedClipStopTime==1,"original123_tracks_mesh_and_distinct_keytail_serialized_envelope");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.JiayeDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=36,DisplaySkillId=11070,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
            definition=definition with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(definition.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId)};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==1,"exact36_Gas1_definition_without179180");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,bool stages=true)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
                if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("root_fixture");
                if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,166)||!visual.Observe(owner,id,3,195,300)))throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first=Root(1,false);bool current=true;
            Check(visual.ActionCount==0&&visual.JiayeActiveCount==0,"accepted188_alone_does_not_animate_or_hit");
            Check(visual.Observe(1,first,1,193)&&visual.ActionCount==1&&actor.CurrentClip==JiayeSourceData.ClipName,"actual193_starts_original3010_once");
            var sampler=Nodes(actor).OfType<JiayeSourceAnimation>().Single(n=>!n.Finished);
            Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,1,193),"full_original_binding_and_duplicate193_suppression");
            visual.Advance(.166);
            Check(visual.Observe(1,first,2,194,166)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0&&visual.JiayeHitSoundCount==0,"actual194_empty_original_channel_is_silent");
            Check(!visual.ObserveConfirmedDamage(1,first,3,2,23,target,()=>current),"176_cannot_precede195");
            Check(visual.Observe(1,first,3,195,300)&&visual.JiayeImpactCount==0&&visual.JiayeHitSoundCount==0,"actual195_does_not_infer_hit_or_sound");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,23,target,()=>current),"wrong_target_creation_does_not_arm_effect");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>current)&&visual.JiayeImpactCount==1&&visual.JiayeHitSoundCount==1,"matching_positive176_starts_original_mesh_and_jyt_once");
            var impact=Nodes(target).OfType<JiayeMeshImpact>().Single(n=>!n.Finished);
            Check(impact.AllocatedParticleCount==6&&impact.ZeroCapacityEmitterCount==1&&impact.VisibleCount==2&&impact.GetParent()==target.ResolveSourceSocket("$hit/1"),"four_original_layers_six_mesh_particles_at_exact_socket");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/JiayeSource/jyt.ogg",default,20000)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_audio_stream_uses_original_jyt");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current)&&!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current,2),"duplicate_main_and_unknown_ordinal2_do_not_replay");
            target.SetSourceHeading(90);visual.Advance(.05);
            Check(!impact.Finished&&impact.VisibleCount>0&&impact.Position==Vector3.Zero,"same_creation_turn_keeps_original_local_hit_geometry");
            visual.Advance(JiayeSourceData.ClipDuration-.216);
            var track=source.Tracks.First(t=>t.Kind=="Rotation"&&t.BoneName=="Bip001 L UpperArm");
            var pose=sampler.ReadBoundPose(track.Path);
            Check(sampler.Finished&&Math.Abs(sampler.Age-JiayeSourceData.ClipDuration)<1e-8&&pose is not null&&Math.Abs(pose.Rotation.Dot(track.Rotation(JiayeSourceData.ClipDuration)))>.99999f,"natural_original_last_key_sampled_before_idle");
            Check(visual.Active&&actor.CurrentClip=="idle"&&visual.ChannelSoundCount==0,"key_tail_does_not_synthesize197_or_channel_audio");
            visual.Advance(.4);
            Check(visual.Observe(1,first,6,197)&&!visual.Active&&!impact.Finished,"matching1000ms197_keeps_confirmed1_5s_hit_tail");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,23,target,()=>current),"ended_root_cannot_add_new_effect");
            visual.Advance(.6660001);Check(impact.Finished,"source_hit_duration_finishes_from_actual176_age");
            var zero=Root(2);int count=visual.JiayeImpactCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,23,target,()=>true)&&visual.JiayeImpactCount==count,"zero_consumes_main_without_effect_or_replay");
            var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.JiayeImpactCount==count,"real_dodge_does_not_play_hit");
            var canceled=Root(4);Check(visual.Observe(4,canceled,4,197,isCanceled:true)&&!visual.ObserveConfirmedDamage(4,canceled,5,2,23,target,()=>true)&&visual.JiayeImpactCount==count,"cancel_before_impact_stops_sampler_without_fake_hit");
            var replaced=Root(5);current=true;visual.ObserveConfirmedDamage(5,replaced,4,2,23,target,()=>current);
            var old=Nodes(target).OfType<JiayeMeshImpact>().Single(n=>!n.Finished);
            current=false;visual.Advance(0);Check(old.Finished&&visual.JiayeActiveCount<=1,"83_newcreation_closure_clears_confirmed_mesh_audio");
            var fatal=Root(6);target.UpdateState(Vector3.Zero,false,true,true);string death=target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(6,fatal,4,2,23,target,()=>true)&&target.Dead&&target.CurrentClip==death,"same_creation_fatal_feedback_never_overwrites_Death");
            var fatalImpact=Nodes(target).OfType<JiayeMeshImpact>().Single(n=>!n.Finished);
            RemoveChild(target);Check(fatalImpact.Finished,"actual_actor_tree_exit_immediately_retires_hit");target.QueueFree();
            visual.Retire();Check(!visual.Active&&visual.JiayeActiveCount==0,"scope_retirement_clears_all_source_visuals");
            // Local motion must retire every original action owner, including
            // Jiaye. It does not synthesize a stop receipt, hit or new cast.
            int impactsBeforeMovement = visual.JiayeImpactCount;
            var moving = Root(7);
            var movingSampler = Nodes(actor).OfType<JiayeSourceAnimation>().Single(n => !n.Finished);
            actor.SetMobileBladeIdleHeading(visual, 0);
            actor.UpdateState(Vector3.Zero, true, false, true);
            actor.SetMobileMotionHeading(90, true);
            Check(movingSampler.Finished && actor.CurrentClip == "run" && visual.Active,
                "movement_retires_original_jiaye_sampler_without_synthesizing197");
            visual.Advance(.05);
            Check(actor.CurrentClip == "run" && visual.JiayeImpactCount == impactsBeforeMovement,
                "old_jiaye_tick_cannot_reclaim_run_or_infer_an_impact");
            Check(visual.Observe(7, moving, 4, 197, isCanceled: true) && !visual.Active && actor.CurrentClip == "run",
                "later_matching197_completes_without_overwriting_movement");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_JIAYE {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL BLADE_JIAYE "+error);GetTree().Quit(1);}
    }
}
