using Godot;
using System.Text;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Wuxiang;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.QA;
// Native actor/audio engine with synthetic previously validated owner receipts.
// Not an audible-output, UI click, TCP or other-player observer proof.
public partial class WuxiangPresentationProbe:Node3D
{
 private int _checks;
 private void Check(bool b,string s){if(!b)throw new InvalidDataException(s);_checks++;GD.Print("PASS WUXIANG "+s);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 private void Reject(byte[] b,string s){try{ZhanmoSourceData.ParseWuxiang(b);throw new Exception("accepted "+s);}catch(InvalidDataException){Check(true,s);}}
 public override async void _Ready()
 {
  try
  {
   var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);
   actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
   Check(actor.SourceMeshCount==4&&actor.CurrentClip=="idle","actual_m1_actor_loaded");
   var source=WuxiangPresentationProfile.Load();
   Check(source.ClipName=="skill_sl_2006_m1"&&source.Tracks.Count==123&&source.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==784,"exact_original123tracks784keys");
   Check(source.SourceKeyExtent==.625&&source.PlaybackDurationSeconds==.625&&source.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"actual_keys_separate_from_serialized_stop");
   var json=Encoding.UTF8.GetString(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WuxiangPresentationProfile.ProfilePath,default,1_500_000));
   Reject(Encoding.UTF8.GetBytes(json.Replace("\"GsRootId\":53","\"GsRootId\":26")),"foreign_skill_rejected");
   Reject(Encoding.UTF8.GetBytes(json.Replace("\"AppearanceId\":1011","\"AppearanceId\":10212")),"unverified_body_rejected");
   var visual=new WuxiangReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
   object hero=new();long seq=0;MobileWuxiangVisualEvent E(uint serial,ushort op,bool cancel=false)=>new(++seq,1,hero,new ObjGuid(42),serial,1000+serial,op,cancel);
   var first=E(1,193);Check(!visual.Observe(first with{Opcode=194},actor),"unadmitted194_rejected");
   Check(visual.Observe(first,actor)&&visual.ActionCount==1,"accepted193_original_action");
   var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
   Check(sampler.BoundTrackCount==123&&actor.CurrentClip=="skill_sl_2006_m1","exact123bones_without_alias");
   Check(!visual.Observe(first,actor)&&visual.ActionCount==1,"duplicate193_not_replayed");
   visual.Advance(.2);Check(sampler.Age==.25,"explicit_NEW125percent_sampling");
   Check(visual.Observe(E(1,194),actor)&&visual.SoundCount==0,"channel_has_no_source_sound");
   var go=E(1,195);Check(visual.Observe(go,actor)&&visual.SoundCount==1,"source_soundGo_once195");
   var audio=Nodes(visual).OfType<AudioStreamPlayer>().Single();
   Check(audio.Stream is AudioStreamOggVorbis&&Math.Abs(audio.Stream.GetLength()-1.9736961126327515)<1e-9&&audio.Playing,"native_original_bdmwz_decode_play");
   Check(!visual.Observe(go,actor)&&visual.SoundCount==1,"duplicate195_no_sound");
   Check(!Nodes(visual).Any(n=>n is MeshInstance3D||n is GpuParticles3D),"no_fake_shield_mesh_or_particles");
   sampler.Sample(source.SourceKeyExtent);
   Check(source.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(source.SourceKeyExtent)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(source.SourceKeyExtent))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(source.SourceKeyExtent)))>.99999f,_=>false});}),"exact_final123poses");
   visual.Advance(.301);Check(sampler.Finished&&sampler.Completed&&visual.Active,"animation_end_never_forges197");
   var position=actor.Position;Check(visual.Observe(E(1,197),actor)&&!visual.Active&&actor.Position==position&&audio.Playing,"normal197_no_position_write_audio_tail_retained");
   Check(visual.Observe(E(2,193),actor)&&visual.Observe(E(2,194),actor)&&visual.Observe(E(2,195),actor),"second_root_independent");
   Check(!visual.Observe(E(1,197),actor)&&!visual.Observe(E(2,197) with{Hero=new object()},actor),"old_stop_and_wrong_owner_fenced");
   Check(visual.Observe(E(2,197,true),actor)&&Nodes(visual).OfType<AudioStreamPlayer>().All(s=>!s.Playing),"cancel_stops_all_owned_audio");
   Check(visual.Observe(E(3,193),actor)&&visual.Observe(E(3,194),actor)&&visual.Observe(E(3,195),actor),"third_scope");
   visual.Retire();Check(!visual.Active&&Nodes(actor).OfType<ZhanmoSourceAnimation>().All(s=>s.Finished)&&Nodes(visual).OfType<AudioStreamPlayer>().All(s=>!s.Playing),"scope_retirement_stops_all_resources");
   Check(!visual.Observe(E(3,197),actor),"late_scope_receipt_not_rebound");
   Check(visual.Observe(E(4,193),actor),"fourth_owner");RemoveChild(actor);actor.QueueFree();Check(!visual.Active,"actor_exit_retires_root");
   visual.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
   GD.Print("WUXIANG_PRESENTATION_FINALPASS "+_checks);GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr("WUXIANG_PRESENTATION_FAIL "+e);GetTree().Quit(1);}
 }
}
