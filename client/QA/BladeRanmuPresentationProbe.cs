using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Ranmu;
namespace Jianxia2.Client.QA;

// Original actor/knife/curves/Ready with synthetic admitted identities. No Host or GUI claim.
public partial class BladeRanmuPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS RANMU_PRESENTATION "+label);}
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
            Check(actor.EquippedAppearanceAttachmentCount==1&&ReferenceEquals(weapon.GetParent(),actor.ResolveSourceSocket("$youshou"))&&weapon.Transform==Transform3D.Identity,"original_blade3009_on_actual_right_socket");
            var source=RanmuPresentationProfile.Load();
            Check(source.IsRanmu&&source.ClipName=="skill_sl_1009_m1"&&source.Tracks.Count==123&&source.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1072,"original_ranmu_123tracks1072keys");
            Check(source.SourceKeyExtent==1.0333334&&source.PlaybackDurationSeconds==1.0333334&&source.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"full_key_extent_and_serialized_stop_are_distinct");
            Check(source.Tracks.All(t=>t.Original.GetProperty("Keys").EnumerateArray().Last()[0].GetDouble()==(t.Kind=="Position"?1.0333333:1.0333334)),"all123_original_last_keys_beyond_one_second_preserved");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=27,DisplaySkillId=11037,Level=1,ManaCost=5,ChantMilliseconds=0,ChannelMilliseconds=666,CastMilliseconds=333,NormalStopMilliseconds=1034};
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            var identity=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,101,definition,true);
            Check(visual.BindAccepted188(1,identity,actor)&&visual.ActionCount==0&&visual.ReadyStartCount==0,"188_alone_starts_no_action_or_Ready");
            Check(visual.Observe(1,identity,1,193),"actual193_starts_ranmu");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            var trail=Nodes(visual).OfType<ZhanmoWeaponTrail>().Single(t=>!t.Finished);
            Check(sampler.BoundTrackCount==123&&actor.CurrentClip=="skill_sl_1009_m1"&&visual.ActionCount==1,"all_original_tracks_bound_without_alias");
            Check(trail.VertexCount==90&&trail.IndexCount==348&&trail.DurationMilliseconds==1033&&trail.ReadyScale==.8f&&visual.ReadyStartCount==1,"original_Xft_Ready1033ms_point8_scale");
            Check(trail.TopLevel&&trail.GlobalTransform==Transform3D.Identity&&trail.StartWorld.IsFinite()&&trail.EndWorld.IsFinite(),"original_world_space_hand_endpoints");
            actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip=="skill_sl_1009_m1","idle_does_not_replace_admitted_source_action");
            var oldEnd=trail.EndWorld;visual.Advance(.4);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);visual.Advance(0);
            Check(Math.Abs(sampler.Age-.4)<1e-8&&Math.Abs(trail.Age-.4)<1e-8&&trail.Snapshot().RecordedSamples==1&&trail.EndWorld.DistanceTo(oldEnd)>1e-6,"Ready_follows_actual_engine_updated_hand_without_advancing_clock");
            Check(visual.Observe(1,identity,2,194,666)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0&&!Nodes(visual).OfType<AudioStreamPlayer>().Any(),"actual194_consumed_with_original_empty_sound_no_zmdf_or_rmdf");
            Check(!visual.Observe(1,identity,2,194,666)&&visual.ChannelSoundCount==0,"duplicate194_cannot_invent_sound");
            Check(visual.Observe(1,identity,3,195,333)&&visual.ActionCount==1&&visual.ReadyStartCount==1&&sampler.Age==.4,"actual195_no_Go_restart_or_local_hit");
            Check(!Nodes(actor).Concat(Nodes(visual)).Any(n=>n is ZhanmoUnityVisuals||n.GetType().Name.Contains("HitEffect",StringComparison.Ordinal)||n.GetType().Name.Contains("HitTimeline",StringComparison.Ordinal)),"no_legacy_castpoint_Hit_or_missile_nodes");
            visual.Advance(.6);Check(!sampler.Finished&&!trail.Finished&&sampler.Age==1&&actor.CurrentClip==source.ClipName,"one_second_does_not_truncate_original_tail");
            visual.Advance(.032);Check(!sampler.Finished&&!trail.Finished,"1032ms_both_original_action_and_Ready_live");
            visual.Advance(.001);Check(!sampler.Finished&&trail.Finished&&Math.Abs(sampler.Age-1.033)<1e-8,"Ready1033ms_retires_without_clipping_action_final_key");
            // Sample the exact preserved final key while the source lease is still held;
            // normal Advance below then proves its actual full-extent cleanup path.
            sampler.Sample(source.SourceKeyExtent);
            bool exact=source.Tracks.All(t=>
            {
                var p=sampler.ReadBoundPose(t.Path);if(p is null)return false;
                return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(source.SourceKeyExtent)))<1e-5f,
                    "Scale"=>p.Scale.DistanceTo(t.Vector(source.SourceKeyExtent))<1e-5f,
                    "Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(source.SourceKeyExtent)))>.99999f,_=>false};
            });
            Check(exact,"actual_all123_bound_final_key_poses_sampled_at_1point0333334");
            visual.Advance(.001);Check(sampler.Finished&&sampler.Completed&&sampler.Age==source.SourceKeyExtent&&actor.CurrentClip=="idle"&&visual.Active,"full_key_extent_restores_idle_without_fabricating197");
            var position=actor.Position;var heading=actor.SourceHeadingDegrees;
            Check(visual.Observe(1,identity,4,197)&&!visual.Active&&visual.PlayingSoundCount==0&&actor.Position==position&&actor.SourceHeadingDegrees==heading,"matching197_retires_root_without_Hero_pose_write");
            var second=identity with{Serial=2,Instance=102};
            Check(visual.BindAccepted188(2,second,actor)&&visual.Observe(2,second,5,193),"second_root_gets_independent_original_Ready");
            var nextSampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);var nextTrail=Nodes(visual).OfType<ZhanmoWeaponTrail>().Single(t=>!t.Finished);
            Check(!visual.Observe(1,identity,6,197)&&!nextSampler.Finished&&!nextTrail.Finished,"late_old197_cannot_stop_new_ranmu");
            Check(!visual.Observe(2,second with{TargetCreation=new object()},6,197,isCanceled:true)&&!nextTrail.Finished,"wrong_target_creation_cannot_retire_held_Ready");
            visual.Advance(.2);Check(visual.Observe(2,second,6,197,isCanceled:true)&&nextSampler.Finished&&nextTrail.Finished&&!visual.Active,"matching_cancel197_clears_action_and_Ready");
            var third=second with{Serial=3,Instance=103};
            Check(visual.BindAccepted188(3,third,actor)&&visual.Observe(3,third,7,193),"root_prepared_for_scope_retirement");
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0&&Nodes(visual).OfType<ZhanmoWeaponTrail>().All(t=>t.Finished)&&Nodes(actor).OfType<ZhanmoSourceAnimation>().All(a=>a.Finished),"scope_retirement_clears_exact_action_and_Ready");
            Check(!visual.Observe(3,third,8,194,666),"old_scope_cannot_consume_late_channel");
            var zhanmo=definition with{DefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId,SourceSkillId=24,DisplaySkillId=11036,ManaCost=2,NormalStopMilliseconds=1000};
            var previous=third with{Serial=4,Instance=104,Definition=zhanmo};
            Check(visual.BindAccepted188(4,previous,actor)&&visual.Observe(4,previous,9,193)&&Nodes(visual).OfType<ZhanmoWeaponTrail>().Single(t=>!t.Finished).DurationMilliseconds==1000,"previous_zhanmo_retains_original_one_second_Ready");
            Check(visual.Observe(4,previous,10,194,666)&&visual.ChannelSoundCount==1&&visual.PlayingSoundCount==1,"previous_zhanmo_actual194_still_one_original_zmdf");
            visual.Retire();Check(!visual.BindAccepted188(5,third with{RootCombat=false},actor),"demo22_does_not_admit_ranmu");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS RANMU_PRESENTATION {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL RANMU_PRESENTATION "+error);GetTree().Quit(1);}
    }
}
