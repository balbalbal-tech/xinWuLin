using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.SkillVisual.Tumo;
namespace Jianxia2.Client.QA;

// Exact native source actors with synthetic already-admitted receipts. This is
// not a damage formula, original combo, multi-hit or accepted-Core clock oracle.
public partial class BladeWenshuPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS BLADE_WENSHU "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            int body=actor.SourceMeshCount;actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            Check(body==4&&actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0,"real1005_hand0_keeps_original_body_without_fake_geometry");
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);target.SetSourceHeading(0);
            Check(target.SourceMeshCount>0&&target.ResolveSourceSocket(WenshuSourceData.HitSocket) is not null,"source1183_and_exact_hit1_anchor");
            var source=WenshuSourceData.Load();
            Check(source.Tracks.Count==123&&WenshuSourceData.KeyExtent==.43333337&&WenshuSourceData.SerializedClipStopTime==1,"independent3007_original123_tracks_and_two_distinct_endpoints");
            Check(source.Layers.Count==5&&source.Layers[0].Capacity==0&&source.Layers.Skip(1).All(x=>x.Capacity==1&&x.Delay==.05)&&source.Meshes.Select(x=>(x.Vertices.Length,x.Indices.Length)).SequenceEqual(new[]{(24,36),(66,66)}),"four_live_layers_two_true_meshes_no_Shape19_substitute");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.WenshuDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=39,DisplaySkillId=11073,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
            definition=definition with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(definition.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId)};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&definition.Requirement is{WeaponType:1005,CostKind:"gas",Amount:2}&&definition.Cooldown is{DurationMs:3500}&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==1,"exact39_Gas2_CD3500_one_main_without184185");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,bool stages=true)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
                if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("root_fixture");
                if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,166)||!visual.Observe(owner,id,3,195,300)))throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first=Root(1,false);bool current=true;
            Check(visual.ActionCount==0&&visual.WenshuActiveCount==0,"accepted188_does_not_predict_source_action_or_hit");
            Check(visual.Observe(1,first,1,193)&&visual.ActionCount==1&&actor.CurrentClip==WenshuSourceData.ClipName&&visual.ReadyStartCount==0,"actual193_starts3007_with_original_Ready_empty");
            var sampler=Nodes(actor).OfType<WenshuSourceAnimation>().Single(n=>!n.Finished);
            Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,1,193),"all123_actual_tracks_and_duplicate193_suppression");
            visual.Advance(.166);
            Check(visual.Observe(1,first,2,194,166)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0,"actual194_original_Channel_empty_is_silent");
            Check(!visual.ObserveConfirmedDamage(1,first,3,2,23,target,()=>current),"176_cannot_precede195");
            Check(visual.Observe(1,first,3,195,300)&&visual.WenshuImpactCount==0&&visual.WenshuHitSoundCount==0,"actual195_emptyGo_cannot_predictHit_or_sound");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,23,target,()=>current),"wrong_creation_cannot_arm_effect");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>current)&&visual.WenshuImpactCount==1&&visual.WenshuHitSoundCount==1,"exact_positive176_starts_true_Hit_and_wscyt_once");
            var impact=Nodes(target).OfType<WenshuMeshImpact>().Single(n=>!n.Finished);
            Check(impact.AllocatedParticleCount==4&&impact.VisibleCount==0&&impact.GetParent()==target.ResolveSourceSocket("$hit/1")&&impact.Position==Vector3.Zero,"four_owned_particles_wait_original50ms_at_raw_hit1");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WenshuUnityVisuals.HitSoundPath,default,32768)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_original_wscyt_stream_identity");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current)&&!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current,2),"duplicate_main_and_unimplemented_child_ordinal_cannot_replay");
            visual.Advance(.05);Check(impact.VisibleCount==4&&!impact.Finished,"original50ms_delayed_four_bursts_are_not_extra_damage");
            target.Position=new Vector3(.1f,0,0);target.SetSourceHeading(90);visual.Advance(0);
            Check(!impact.Finished&&impact.GetParent()==target.ResolveSourceSocket("$hit/1"),"confirmed_effect_follows_same_creation_move_and_turn");
            visual.Advance(WenshuSourceData.KeyExtent-.216);
            var track=source.Tracks.First(t=>t.Kind=="Rotation"&&t.BoneName=="Bip001 L UpperArm");var pose=sampler.ReadBoundPose(track.Path);
            Check(!sampler.Finished&&pose is not null&&Math.Abs(pose.Rotation.Dot(track.Rotation(WenshuSourceData.KeyExtent)))>.99999f&&Math.Abs(sampler.Age-WenshuSourceData.KeyExtent)<1e-8,"original433ms_tail_sampled_without_compressing_serialized1s");
            visual.Advance(.6);
            Check(sampler.Finished&&actor.CurrentClip=="idle"&&visual.Active&&!impact.Finished,"natural_animation_end_neither_synthesizes197_nor_cutsHit");
            Check(visual.Observe(1,first,6,197)&&!visual.Active&&!impact.Finished,"normal197_keeps_confirmed_original1_5s_tail");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,23,target,()=>current),"ended_root_cannot_add_new_effect");
            visual.Advance(.7);Check(impact.Finished&&Math.Abs(impact.Age-1.5)<1e-8,"original_Hit_root_finishes1_5s_from176");
            var zero=Root(2);int count=visual.WenshuImpactCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,23,target,()=>true)&&visual.WenshuImpactCount==count,"zero_consumes_main_without_mesh_or_audio_replay");
            var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.WenshuImpactCount==count,"real_dodge_has_no_Hit_or_sound");
            var canceled=Root(4);
            Check(visual.Observe(4,canceled,4,197,isCanceled:true)&&!visual.ObserveConfirmedDamage(4,canceled,5,2,23,target,()=>true)&&visual.WenshuImpactCount==count,"matching_cancel_before_hit_prevents_local_fakeHit");
            var replaced=Root(5);current=true;visual.ObserveConfirmedDamage(5,replaced,4,2,23,target,()=>current);
            var old=Nodes(target).OfType<WenshuMeshImpact>().Single(n=>!n.Finished);current=false;visual.Advance(0);
            Check(old.Finished&&visual.PlayingSoundCount==0,"83_newcreation_closure_clears_old_Hit_and_audio");
            var cancelTail=Root(6);visual.ObserveConfirmedDamage(6,cancelTail,4,2,23,target,()=>true);
            var canceledImpact=Nodes(target).OfType<WenshuMeshImpact>().Single(n=>!n.Finished);
            Check(visual.Observe(6,cancelTail,5,197,isCanceled:true)&&canceledImpact.Finished&&visual.PlayingSoundCount==0,"matching_cancel_after_true_hit_retires_its_owned_tail");
            var fatal=Root(7);target.UpdateState(Vector3.Zero,false,true,true);string death=target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(7,fatal,4,2,23,target,()=>true)&&target.Dead&&target.CurrentClip==death,"same_creation_fatal_feedback_never_overwritesDeath");
            var fatalImpact=Nodes(target).OfType<WenshuMeshImpact>().Single(n=>!n.Finished);
            RemoveChild(target);Check(fatalImpact.Finished,"actual_target_tree_exit_immediately_retires_Hit");target.QueueFree();
            visual.Retire();Check(!visual.Active&&visual.WenshuActiveCount==0,"scope_retirement_clears_all_owned_visuals");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_WENSHU {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL BLADE_WENSHU "+error);GetTree().Quit(1);}
    }
}
