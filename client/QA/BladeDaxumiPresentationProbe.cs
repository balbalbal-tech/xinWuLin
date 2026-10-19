using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Daxumi;
using Jianxia2.Client.SkillVisual.Tumo;
namespace Jianxia2.Client.QA;

// Synthetic admitted identities on original native actors. No formula, source
// combo/Former38,186187,missile48 or original server clock is inferred here.
public partial class BladeDaxumiPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS BLADE_DAXUMI "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            int body=actor.SourceMeshCount;actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            Check(body==4&&actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0,"real1005_hand0_without_blade_geometry");
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);target.SetSourceHeading(0);
            Check(target.SourceMeshCount>0&&target.TrainingClipTrackCount("hurt")>0,"original_source1183_target_and_hurt_animation");
            var source=DaxumiPresentationProfile.Load();
            Check(source.ClipName=="skill_sl_3014_m1"&&source.Tracks.Count==123&&source.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==866,"independent3014_original123_tracks866keys");
            Check(source.SourceKeyExtent==.70000005&&source.PlaybackDurationSeconds==1&&source.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"original700ms_key_tail_and_serialized1s_are_distinct");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.DaxumiDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=41,DisplaySkillId=11075,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=433,CastMilliseconds=266,NormalStopMilliseconds=1000};
            definition=definition with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(definition.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId)};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&definition.Requirement is{WeaponType:1005,CostKind:"gas",Amount:2}&&definition.Cooldown is{DurationMs:4000}&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==1,"exact41_Gas2_CD4000_single_main_without186187");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,bool stages=true)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
                if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("root_fixture");
                if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,433)||!visual.Observe(owner,id,3,195,266)))throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first=Root(1,false);bool current=true;
            Check(visual.ActionCount==0&&visual.PlayingSoundCount==0,"accepted188_does_not_predict_action_or_sound");
            Check(visual.Observe(1,first,1,193)&&visual.ActionCount==1&&actor.CurrentClip==DaxumiPresentationProfile.ClipName&&visual.ReadyStartCount==0,"actual193_independent3014_and_originalReady_empty");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n=>!n.Finished);
            Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,1,193),"all123_real_tracks_and_duplicate193_suppression");
            actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip==DaxumiPresentationProfile.ClipName,"idle_sampler_cannot_overwrite_confirmed_action");
            visual.Advance(.433);
            Check(visual.Observe(1,first,2,194,433)&&visual.ChannelSoundCount==1&&visual.PlayingSoundCount==1,"actual194_plays_single_original_dxmzA");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"assets/audio/dxmzA.ogg",default,32768)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_Channel_stream_matches_original_dxmzA");
            Check(!visual.Observe(1,first,2,194,433)&&visual.ChannelSoundCount==1,"duplicate194_does_not_repeat_Channel");
            Check(!visual.ObserveConfirmedDamage(1,first,3,2,23,target,()=>current),"176_cannot_precede_actual195");
            Check(visual.Observe(1,first,3,195,266)&&visual.DamageSoundCount==0&&visual.ActionCount==1&&visual.ReadyStartCount==0,"195_does_not_restart_action_or_forge_unboundGo_Hit");
            Check(!Nodes(visual).OfType<MeshInstance3D>().Any()&&!Nodes(visual).Any(n=>n is MobileDaxumiVisuals or ZhanmoUnityVisuals),"no_legacy195_combo_or_substitute_particle_nodes");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,23,target,()=>current),"wrong_target_creation_cannot_play_damage_sound");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>current)&&visual.DamageSoundCount==1&&visual.PlayingSoundCount==2,"exact_positive176_plays_original_lhq_once");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"assets/audio/lhq.ogg",default,32768)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_damage_stream_matches_original_lhq");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current)&&!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current,2),"duplicate_main_and_unimplemented186187_cannot_replay_sound");
            visual.Advance(source.SourceKeyExtent-.433);
            bool all=source.Tracks.All(t=>
            {
                var p=sampler.ReadBoundPose(t.Path);if(p is null)return false;
                return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(source.SourceKeyExtent)))<1e-5f,
                    "Scale"=>p.Scale.DistanceTo(t.Vector(source.SourceKeyExtent))<1e-5f,
                    "Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(source.SourceKeyExtent)))>.99999f,_=>false};
            });
            Check(!sampler.Finished&&all&&Math.Abs(sampler.Age-.70000005)<1e-8,"all123_original700ms_last_key_poses_preserved");
            visual.Advance(.3);
            Check(sampler.Completed&&sampler.Finished&&actor.CurrentClip=="idle"&&visual.Active,"natural1s_action_end_does_not_fabricate197");
            var position=actor.Position;var heading=actor.SourceHeadingDegrees;
            Check(visual.Observe(1,first,6,197)&&!visual.Active&&visual.PlayingSoundCount==2&&actor.Position==position&&actor.SourceHeadingDegrees==heading,"normal197_keeps_confirmed_sound_tails_and_current_pose");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,23,target,()=>current),"stopped_root_cannot_issue_new_sound");
            current=false;visual.Advance(0);Check(visual.PlayingSoundCount==1,"new_creation_retires_lhq_not_unrelated_Channel_tail");
            var zero=Root(2);int count=visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,23,target,()=>true)&&visual.DamageSoundCount==count,"zero_consumes_main_silently_without_later_replay");
            var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.DamageSoundCount==count,"dodge_never_plays_damage_sound");
            var canceled=Root(4);Check(visual.Observe(4,canceled,4,197,isCanceled:true)&&!visual.ObserveConfirmedDamage(4,canceled,5,2,23,target,()=>true),"matching_cancel_before_damage_has_no_fakeHit");
            var cancelTail=Root(5);visual.ObserveConfirmedDamage(5,cancelTail,4,2,23,target,()=>true);
            Check(visual.Observe(5,cancelTail,5,197,isCanceled:true)&&visual.PlayingSoundCount==1,"matching41_cancel_clears_its_confirmed_damage_tail");
            var fatal=Root(6);target.UpdateState(Vector3.Zero,false,true,true);string death=target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(6,fatal,4,2,23,target,()=>true)&&target.Dead&&target.CurrentClip==death,"fatal_same_creation_sound_never_overwritesDeath");
            RemoveChild(target);Check(visual.PlayingSoundCount==1,"actual83_target_tree_exit_retires_lhq_immediately");target.QueueFree();
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0,"scope_retirement_clears_both_audio_lanes");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_DAXUMI {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL BLADE_DAXUMI "+error);GetTree().Quit(1);}
    }
}
