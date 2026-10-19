using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;
using Jianxia2.Client.SkillVisual.Tumo;
namespace Jianxia2.Client.QA;

// Original native actors and exact source geometry/audio. Receipts here are
// synthetic already-admitted inputs, not a damage formula or Core-time oracle.
public partial class BladeWeituoPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS BLADE_WEITUO "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            int bodyCount=actor.SourceMeshCount;actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            Check(bodyCount==4&&actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0,"real1005_hand0_keeps_body_without_fake_geometry");
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);target.SetSourceHeading(0);
            Check(target.SourceMeshCount>0&&target.ResolveSourceSocket(WeituoHitSourceData.HitSocket) is not null,"original_source1183_and_exact_hit0_socket");
            var source=WeituoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WeituoSourceData.Root+"weituo-ready-source.json",default,1_500_000));
            var hit=WeituoHitSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WeituoHitSourceData.Root+"weituo-hit-source.json",default,1_500_000));
            Check(source.Tracks.Count==123&&source.Vertices.Count==48&&source.Indices.Count==117&&WeituoSourceData.KeyExtent==.6&&WeituoSourceData.SerializedStopTime==1,"original123_tracks_and_true_ready_mesh");
            Check(hit.Layers.Count==8&&hit.Layers[0].Clock.Capacity==0&&hit.Layers.Skip(1).All(x=>x.Clock.Capacity==1)&&hit.Meshes.Select(x=>(x.Vertices.Length,x.Indices.Length)).SequenceEqual(new[]{(16,39),(24,36),(66,66)}),"zero_capacity_layer_and_seven_layers_three_exact_meshes");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.WeituoDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=38,DisplaySkillId=11072,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
            definition=definition with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(definition.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId)};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&definition.Requirement is{WeaponType:1005,CostKind:"gas",Amount:2}&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==1,"exact38_Gas2_single_main_without182183");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,bool stages=true)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
                if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("root_fixture");
                if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,166)||!visual.Observe(owner,id,3,195,300)))throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first=Root(1,false);bool current=true;
            Check(visual.ActionCount==0&&visual.WeituoActiveCount==0,"accepted188_does_not_predict_action_ready_hit");
            Check(visual.Observe(1,first,1,193)&&visual.ActionCount==1&&actor.CurrentClip==WeituoSourceData.ClipName&&visual.WeituoReadyCount==1,"actual193_starts_independent3008_and_originalReady_once");
            var sampler=Nodes(actor).OfType<WeituoSourceAnimation>().Single(n=>!n.Finished);
            var ready=Nodes(visual).OfType<WeituoReadyEffect>().Single(n=>!n.Finished);
            Check(sampler.BoundTrackCount==123&&ready.ParticleVisible&&!visual.Observe(1,first,1,193),"source_binding_ready_visible_and_duplicate193_suppression");
            visual.Advance(.166);
            Check(visual.Observe(1,first,2,194,166)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0,"actual194_original_channel_empty_is_silent");
            Check(!visual.ObserveConfirmedDamage(1,first,3,2,23,target,()=>current),"176_cannot_precede195");
            Check(visual.Observe(1,first,3,195,300)&&visual.WeituoImpactCount==0&&visual.WeituoHitSoundCount==0&&!ready.Finished,"actual195_unboundGo_does_not_replaceReady_or_predictHit");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,23,target,()=>current),"wrong_creation_cannot_arm_effect");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>current)&&visual.WeituoImpactCount==1&&visual.WeituoHitSoundCount==1,"exact_positive176_starts_original_Hit_and_wtq_once");
            var impact=Nodes(target).OfType<WeituoMeshImpact>().Single(n=>!n.Finished);
            Check(impact.AllocatedParticleCount==7&&impact.VisibleCount==3&&impact.GetParent()==target.ResolveSourceSocket("$hit/0")&&impact.Position==Vector3.Zero,"source_seven_particles_three_initial_bursts_at_exact_hit0");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WeituoUnityVisuals.HitSoundPath,default,20000)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_sound_stream_uses_exact_original_wtq");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current)&&!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current,2),"duplicate_main_and_unknown_extra_ordinal_do_not_replay");
            visual.Advance(.05);Check(impact.VisibleCount==7&&!impact.Finished,"original_delayed_four_layers_appear_without_new_damage");
            visual.Advance(.384);
            var track=source.Tracks.First(t=>t.Kind=="Rotation"&&t.BoneName=="Bip001 L UpperArm");var pose=sampler.ReadBoundPose(track.Path);var q=track.Rotation(WeituoSourceData.KeyExtent);
            Check(!sampler.Finished&&pose is not null&&Math.Abs(pose.Rotation.Dot(new Quaternion(q.X,q.Y,q.Z,q.W)))>.99999f&&Math.Abs(sampler.Age-.6)<1e-8,"original_last_key_sampled_while_serialized_envelope_remains");
            Check(!ready.ParticleVisible&&!ready.Finished&&Math.Abs(ready.Age-.6)<1e-8,"Ready_particle_0_3_and_root1_5_lifetimes_are_distinct");
            visual.Advance(.4);
            Check(sampler.Completed&&sampler.Finished&&actor.CurrentClip=="idle"&&visual.Active&&!ready.Finished,"natural1s_action_end_does_not_synthesize197_or_cutReady");
            Check(visual.Observe(1,first,6,197)&&!visual.Active&&!ready.Finished&&!impact.Finished,"normal197_does_not_truncate_independentReady_or_confirmedHit");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,23,target,()=>current),"ended_root_cannot_add_new_effect");
            visual.Advance(.5);Check(ready.Finished&&!impact.Finished,"originalReady_ends1_5_from193_Hit_retains_its_later_start");
            visual.Advance(.1660001);Check(impact.Finished,"originalHit_ends1_5_from176");
            var zero=Root(2);int count=visual.WeituoImpactCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,23,target,()=>true)&&visual.WeituoImpactCount==count,"zero_consumes_main_without_mesh_audio_or_replay");
            var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.WeituoImpactCount==count,"real_dodge_is_silent_and_no_hit_geometry");
            var canceled=Root(4);var canceledReady=Nodes(visual).OfType<WeituoReadyEffect>().Single(n=>!n.Finished);
            Check(visual.Observe(4,canceled,4,197,isCanceled:true)&&canceledReady.Finished&&!visual.ObserveConfirmedDamage(4,canceled,5,2,23,target,()=>true)&&visual.WeituoImpactCount==count,"matching_cancel_clearsReady_and_prevents_fakeHit");
            var replaced=Root(5);current=true;visual.ObserveConfirmedDamage(5,replaced,4,2,23,target,()=>current);
            var old=Nodes(target).OfType<WeituoMeshImpact>().Single(n=>!n.Finished);var oldReady=Nodes(visual).OfType<WeituoReadyEffect>().Single(n=>!n.Finished);
            current=false;visual.Advance(0);Check(old.Finished&&oldReady.Finished,"83_newcreation_closure_clearsReady_Hit_audio");
            var fatal=Root(6);target.UpdateState(Vector3.Zero,false,true,true);string death=target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(6,fatal,4,2,23,target,()=>true)&&target.Dead&&target.CurrentClip==death,"same_creation_fatal_feedback_does_not_overrideDeath");
            var fatalImpact=Nodes(target).OfType<WeituoMeshImpact>().Single(n=>!n.Finished);
            RemoveChild(target);Check(fatalImpact.Finished,"actual_target_tree_exit_clears_confirmed_geometry_immediately");target.QueueFree();
            visual.Retire();Check(!visual.Active&&visual.WeituoActiveCount==0,"scope_retirement_clears_all_source_visuals");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_WEITUO {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL BLADE_WEITUO "+error);GetTree().Quit(1);}
    }
}
