using Godot;
using System.Text;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Jinzhong;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.QA;

// Actual Godot actor/animation/audio engine, synthetic previously validated self receipts.
// This does not claim full TCP→GUI or audible output under the dummy driver.
public partial class JinzhongPresentationProbe:Node3D
{
    private int _checks;
    private void Check(bool b,string s){if(!b)throw new InvalidDataException(s);_checks++;GD.Print("PASS JINZHONG "+s);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private void Reject(byte[] b,string s){try{ZhanmoSourceData.ParseJinzhong(b);throw new Exception("accepted "+s);}catch(InvalidDataException){Check(true,s);}}
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);
            actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            Check(actor.SourceMeshCount==4&&actor.CurrentClip=="idle","actual_m1_actor_loaded");
            var source=JinzhongPresentationProfile.Load();
            Check(source.ClipName=="skill_sl_1010_m1"&&source.Tracks.Count==123&&source.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1333,"exact_original_123_tracks_1333_keys");
            Check(source.SourceKeyExtent==1.9000001&&source.PlaybackDurationSeconds==1.9000001&&source.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"full_tail_separate_from_serialized_stop");
            string json=Encoding.UTF8.GetString(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),JinzhongPresentationProfile.ProfilePath,default,1_500_000));
            Reject(Encoding.UTF8.GetBytes(json.Replace("\"GsRootId\":26","\"GsRootId\":25")),"foreign_skill_rejected");
            Reject(Encoding.UTF8.GetBytes(json.Replace("\"AppearanceId\":1011","\"AppearanceId\":10212")),"unverified_body_rejected");
            var visual=new JinzhongReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            object hero=new();long seq=0;MobileSelfSupportVisualEvent E(uint serial,ushort op,bool cancelled=false)=>new(++seq,1,hero,new ObjGuid(42),serial,1000+serial,op,cancelled);
            var first=E(1,193);
            Check(!visual.Observe(first with{Opcode=194},actor)&&visual.ActionCount==0&&visual.SoundCount==0,"no_unadmitted_channel");
            Check(visual.Observe(first,actor)&&visual.ActionCount==1,"actual193_starts_original_action");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            Check(sampler.BoundTrackCount==123&&actor.CurrentClip=="skill_sl_1010_m1","all_original_bones_bound_without_alias");
            Check(!visual.Observe(first,actor)&&visual.ActionCount==1,"duplicate193_not_replayed");
            visual.Advance(.4);Check(sampler.Age==.4&&!sampler.Finished,"original_one_x_sampling");
            var ch=E(1,194);Check(visual.Observe(ch,actor)&&visual.SoundCount==1,"actual194_one_jzzA");
            var audio=Nodes(visual).OfType<AudioStreamPlayer>().Single();
            Check(audio.Stream is AudioStreamOggVorbis&&audio.Stream.GetLength()>0&&audio.Playing,"native_original_ogg_decodes_and_plays");
            Check(!visual.Observe(ch,actor)&&visual.SoundCount==1,"duplicate194_no_audio_replay");
            Check(visual.Observe(E(1,195),actor)&&visual.ActionCount==1&&sampler.Age==.4,"195_empty_go_animation_no_restart");
            Check(!Nodes(visual).Any(n=>n is MeshInstance3D||n is GpuParticles3D)&&Nodes(visual).OfType<AudioStreamPlayer>().Count()==1,"no_fabricated_particles_or_jzzB");
            visual.Advance(.6);Check(!sampler.Finished&&sampler.Age==1,"tail_not_truncated_at_stop_one");
            visual.Advance(.899);Check(!sampler.Finished&&Math.Abs(sampler.Age-1.899)<1e-8,"original_tail_preserved");
            sampler.Sample(source.SourceKeyExtent);
            Check(source.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(source.SourceKeyExtent)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(source.SourceKeyExtent))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(source.SourceKeyExtent)))>.99999f,_=>false});}),"all123_exact_final_key_poses");
            visual.Advance(.002);Check(sampler.Finished&&sampler.Completed&&actor.CurrentClip=="idle"&&visual.Active,"animation_end_does_not_forge_197");
            var pos=actor.Position;Check(visual.Observe(E(1,197),actor)&&!visual.Active&&actor.Position==pos,"normal197_no_position_write");
            Check(audio.Playing,"normal197_preserves_original_audio_tail");
            var second=E(2,193);Check(visual.Observe(second,actor)&&visual.Observe(E(2,194),actor)&&visual.Observe(E(2,195),actor),"second_cast_independent_ownership");
            var secondSampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            Check(!visual.Observe(E(1,197),actor)&&!secondSampler.Finished,"late_previous_stop_cannot_cancel_new_action");
            Check(!visual.Observe(E(2,197) with{Hero=new object()},actor)&&!secondSampler.Finished,"wrong_creation_cannot_cancel");
            Check(visual.Observe(E(2,197,true),actor)&&secondSampler.Finished&&!visual.Active,"matching_cancel_stops_action");
            Check(Nodes(visual).OfType<AudioStreamPlayer>().All(s=>!s.Playing),"matching_cancel_stops_audio");
            Check(visual.Observe(E(3,193),actor)&&visual.Observe(E(3,194),actor),"third_cast_for_scope_exit");
            visual.Retire();Check(!visual.Active&&Nodes(actor).OfType<ZhanmoSourceAnimation>().All(s=>s.Finished)&&Nodes(visual).OfType<AudioStreamPlayer>().All(s=>!s.Playing),"scope_retirement_clears_all_owned_resources");
            Check(!visual.Observe(E(3,195),actor),"late_scope_receipt_not_rebound");
            Check(visual.Observe(E(4,193),actor)&&visual.Observe(E(4,194),actor),"fourth_cast_for_caster_exit");
            RemoveChild(actor);actor.QueueFree();Check(!visual.Active&&Nodes(visual).OfType<AudioStreamPlayer>().All(s=>!s.Playing),"caster_exit_clears_owned_action_and_audio");
            visual.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();GD.Print("JINZHONG_PRESENTATION_FINALPASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("JINZHONG_PRESENTATION_FAIL "+e);GetTree().Quit(1);}
    }
}
