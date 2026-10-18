using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Original actor/weapon/curves/Ready/Ogg with synthetic admitted receipt identities.
// No live Host, damage formula, Go/Hit asset resolution or GUI visual acceptance.
public partial class BladeZhanmoPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS ZHANMO_PRESENTATION "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);
            actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            Check(actor.SourceMeshCount==4&&actor.CurrentClip=="idle","original_male_actor_loaded");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade);actor._Process(.01);
            var weapon=Nodes(actor).OfType<Node3D>().Single(n=>n.Name.ToString()=="ServerEquippedWeapon");
            Check(actor.EquippedAppearanceAttachmentCount==1&&ReferenceEquals(weapon.GetParent(),actor.ResolveSourceSocket("$youshou"))&&weapon.Transform==Transform3D.Identity,"actual_blade3009_on_original_right_socket");
            var source=ZhanmoSourceData.Load(1011);
            Check(source.ClipName=="act_j2_m1"&&source.Tracks.Count==123&&source.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==863&&source.SourceKeyExtent==1&&source.PlaybackDurationSeconds==1,"original_act_j2_123tracks863keys_exact_one_second");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=24,DisplaySkillId=11036,Level=1,ManaCost=2,ChantMilliseconds=0,ChannelMilliseconds=666,CastMilliseconds=333,NormalStopMilliseconds=1000};
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            var identity=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,101,definition,true);
            Check(visual.BindAccepted188(1,identity,actor)&&visual.ActionCount==0&&visual.ReadyStartCount==0,"accepted188_alone_starts_neither_action_nor_Ready");
            Check(visual.Observe(1,identity,1,193),"actual193_starts_third_definition");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            var trail=Nodes(visual).OfType<ZhanmoWeaponTrail>().Single(t=>!t.Finished);
            Check(sampler.BoundTrackCount==123&&actor.CurrentClip=="act_j2_m1"&&visual.ActionCount==1,"exact_original_tracks_bound_without_attack_alias");
            Check(trail.VertexCount==90&&trail.IndexCount==348&&trail.DurationMilliseconds==1000&&trail.ReadyScale==.8f&&visual.ReadyStartCount==1,"original_Xft_ready_geometry_duration_and_scale");
            Check(trail.TopLevel&&trail.GlobalTransform==Transform3D.Identity&&trail.StartWorld.IsFinite()&&trail.EndWorld.IsFinite()&&trail.StartWorld.DistanceTo(trail.EndWorld)>0,"Ready_uses_finite_world_space_real_hand_endpoints");
            actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip=="act_j2_m1","idle_sampler_does_not_replace_active_source_skill");
            var oldEnd=trail.EndWorld;visual.Advance(.4);
            GD.Print($"ZHANMO_HAND_IMMEDIATE sampler={sampler.Age:R} trail={trail.Age:R} samples={trail.Snapshot().RecordedSamples} delta={trail.EndWorld.DistanceTo(oldEnd):R}");
            // BoneAttachment3D copies its bone during the engine skeleton update.
            // Let that actual update run; manual source/Ready clocks remain frozen.
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            visual.Advance(0);
            GD.Print($"ZHANMO_HAND_AFTER_ENGINE_UPDATE sampler={sampler.Age:R} trail={trail.Age:R} samples={trail.Snapshot().RecordedSamples} delta={trail.EndWorld.DistanceTo(oldEnd):R}");
            Check(Math.Abs(sampler.Age-.4)<1e-8&&Math.Abs(trail.Age-.4)<1e-8&&trail.Snapshot().RecordedSamples==1&&trail.EndWorld.DistanceTo(oldEnd)>1e-6,"Ready_samples_original_hand_after_engine_pose_update");
            Check(visual.ChannelSoundCount==0&&visual.ActionCount==1&&visual.Active,"elapsed_time_does_not_invent_channel_cast_or_stop");
            Check(visual.Observe(1,identity,2,194,666)&&visual.ChannelSoundCount==1&&visual.PlayingSoundCount==1,"actual194_decodes_one_original_zmdf");
            Check(!visual.Observe(1,identity,2,194,666)&&visual.ChannelSoundCount==1,"duplicate194_does_not_replay_audio");
            Check(visual.Observe(1,identity,3,195,333)&&visual.ActionCount==1&&visual.ReadyStartCount==1&&sampler.Age==.4,"actual195_does_not_restart_action_Ready_or_local_hit");
            Check(!Nodes(actor).Concat(Nodes(visual)).Any(n=>n is ZhanmoUnityVisuals||n.GetType().Name.Contains("HitEffect",StringComparison.Ordinal)||n.GetType().Name.Contains("HitTimeline",StringComparison.Ordinal)),"legacy_local_castpoint_and_unknown_Go_Hit_nodes_not_instantiated");
            visual.Advance(.599);Check(!sampler.Finished&&!trail.Finished&&Math.Abs(sampler.Age-.999)<1e-8,"NEW_999_stage_sum_does_not_cut_original_one_second_tail");
            visual.Advance(.002);Check(sampler.Finished&&sampler.Completed&&sampler.Age==1&&trail.Finished&&visual.Active,"natural_action_and_Ready_endpoint_never_fabricates197");
            var position=actor.Position;var heading=actor.SourceHeadingDegrees;
            Check(visual.Observe(1,identity,4,197)&&!visual.Active&&visual.PlayingSoundCount==1,"matching_normal197_retires_root_but_preserves_one_shot_audio");
            Check(actor.Position==position&&actor.SourceHeadingDegrees==heading&&!actor.Dead,"Hero197_does_not_apply_remote_pose_or_life");
            var second=identity with{Serial=2,Instance=102};
            Check(visual.BindAccepted188(2,second,actor)&&visual.Observe(2,second,5,193),"second_real_root_gets_independent_Ready");
            var nextSampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);var nextTrail=Nodes(visual).OfType<ZhanmoWeaponTrail>().Single(t=>!t.Finished);
            Check(!visual.Observe(1,identity,6,197)&&!nextSampler.Finished&&!nextTrail.Finished,"late_old197_cannot_stop_new_action_or_Ready");
            Check(!visual.Observe(2,second with{TargetCreation=new object()},6,197,isCanceled:true)&&!nextTrail.Finished,"different_target_creation_cannot_retire_held_Ready");
            visual.Advance(.2);Check(visual.Observe(2,second,6,197,isCanceled:true)&&nextSampler.Finished&&nextTrail.Finished&&!visual.Active,"actual_cancel197_clears_matching_action_and_Ready");
            var third=second with{Serial=3,Instance=103};
            Check(visual.BindAccepted188(3,third,actor)&&visual.Observe(3,third,7,193),"third_root_prepared_for_scope_retirement");
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0&&Nodes(visual).OfType<ZhanmoWeaponTrail>().All(t=>t.Finished)&&Nodes(actor).OfType<ZhanmoSourceAnimation>().All(a=>a.Finished),"scope_retirement_clears_original_action_Ready_and_audio");
            Check(!visual.Observe(3,third,8,194,666)&&visual.ChannelSoundCount==1,"retired_scope_cannot_play_late_sound");
            Check(!visual.BindAccepted188(4,third with{RootCombat=false},actor),"old_demo22_renderer_cannot_admit_third_root");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS ZHANMO_PRESENTATION {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL ZHANMO_PRESENTATION "+error);GetTree().Quit(1);}
    }
}
